using System.Collections.Generic;
using GeyserGardens.Core;
using GeyserGardens.Presentation;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GeyserGardens.Runtime
{
    public enum ParkMapMode
    {
        Normal = 0,
        Steamlines = 1,
        Pollution = 2
    }

    [DefaultExecutionOrder(-500)]
    public sealed class ParkWorld : MonoBehaviour
    {
        private readonly Dictionary<int, StructureView> _structureViews =
            new Dictionary<int, StructureView>();
        private readonly Dictionary<string, RestorationParcelView> _parcelViews =
            new Dictionary<string, RestorationParcelView>();
        private readonly List<TouristAgent> _tourists = new List<TouristAgent>();

        private Transform _environmentRoot;
        private Transform _structureRoot;
        private Transform _agentRoot;
        private Transform _feedbackRoot;
        private Camera _camera;
        private GeyserView _geyserView;
        private KioskView _kioskView;
        private YellowstoneOverworldView _yellowstoneOverworld;
        private FirstMeadowView _firstMeadowView;
        private BisonAgent _bison;
        private WildlifeAgent _fox;
        private WildlifeAgent _elk;
        private Vector3[] _visitorRoute;
        private Vector3[] _platformWaypoints = new Vector3[0];
        private WorldFeedback _feedback;
        private ParkSaveService _saveService;
        private Light _mainLight;
        private IsometricCameraController _cameraController;
        private float _simulationAccumulator;
        private float _visitorAdmissionCooldown;
        private int _nextVisitorAdmissionIndex;
        private bool _initialized;

        public ParkSimulation Simulation { get; private set; }
        public IParkCommands Commands => Simulation;
        public ParkSnapshot Snapshot => Simulation.CreateSnapshot();
        public RuntimeArtFactory Art { get; private set; }
        public ParkHud Hud { get; private set; }
        public Camera GameCamera => _camera;
        public PlacementMode ActiveMode { get; private set; }
        public BuildKind ActiveBuildKind { get; private set; }
        public bool IsPaused { get; private set; }
        public float SimulationSpeed { get; private set; } = 1f;
        public int CalmVisitorsAtPlatform => CountCalmVisitorsAtPlatform();
        public int VisitorsCommittedToPlatform => CountVisitorsCommittedToPlatform();
        public bool BisonInScenicZone => _bison != null && _bison.InScenicZone;
        public bool FoxInScenicZone => _fox != null && _fox.InScenicZone;
        public bool ElkInScenicZone => _elk != null && _elk.InScenicZone;
        public bool IsParkAtlasOpen =>
            _cameraController != null && _cameraController.IsAtlasOpen;
        public ParkMapMode MapMode { get; private set; }
        public float VisitorSatisfaction => AverageVisitorSatisfaction();
        public float AverageBoredom => AverageVisitorBoredom();
        public int PanickingVisitors => CountPanickingVisitors();
        public int DayNumber => Mathf.FloorToInt(Simulation.ElapsedSeconds / 240f) + 1;
        public string DayPhase => PhaseFor(Simulation.ElapsedSeconds);
        public string WeatherName => WeatherFor(Simulation.ElapsedSeconds);

        private void Awake()
        {
            Initialize();
        }

        private void Update()
        {
            if (!_initialized)
            {
                return;
            }

            float simulationDelta = IsPaused
                ? 0f
                : Time.unscaledDeltaTime * SimulationSpeed;

            bool hasPlatform = TryGetPlatformPosition(out Vector3 platformPosition);
            bool shelterActive = HasActiveStructure(BuildKind.RestShelter);
            PublicAccessDistrictSnapshot platformAccess = hasPlatform
                ? EffectivePublicAccessRoute(platformPosition)
                : default;
            AccessPermitPlan permitPlan =
                Simulation.ControlledPublicAccess.IsAvailable
                    ? platformAccess.PermitPlan
                    : AccessPermitPlan.OpenAdmission;
            EnsureVisitorPopulation();
            int platformLimit = hasPlatform
                ? EffectivePlatformVisitorLimit(platformPosition)
                : 0;
            float admissionInterval = hasPlatform
                ? EffectiveVisitorAdmissionInterval(platformPosition)
                : ParkTuning.VisitorAdmissionInterval;
            EnforceVisitorLimit(platformLimit);
            _visitorAdmissionCooldown = Mathf.Max(
                0f,
                _visitorAdmissionCooldown - simulationDelta);
            int admittedVisitor = SelectVisitorForPlatform(
                hasPlatform,
                platformLimit,
                admissionInterval,
                permitPlan,
                Simulation.ControlledPublicAccess.IsAvailable);

            for (int i = 0; i < _tourists.Count; i++)
            {
                _tourists[i].Tick(
                    simulationDelta,
                    hasPlatform,
                    platformPosition,
                    i == admittedVisitor,
                    _platformWaypoints,
                    shelterActive,
                    permitPlan,
                    platformAccess.RouteLoad,
                    platformAccess.ServiceCoverage);
            }

            bool whistleActive = Simulation.Network.HasActiveConnectedWhistle();
            RewildingSnapshot ecology = Simulation.Rewilding;
            FirstMeadowSnapshot firstMeadow = Simulation.FirstMeadow;
            WildlifeSpeciesSnapshot bisonEcology =
                ecology.Wildlife(WildlifeSpecies.Bison);
            WildlifeSpeciesSnapshot foxEcology =
                ecology.Wildlife(WildlifeSpecies.RedFox);
            WildlifeSpeciesSnapshot elkEcology =
                ecology.Wildlife(WildlifeSpecies.Elk);
            _bison.SetEcologyTerritory(
                TerritoryCenter(
                    bisonEcology.PrimaryTerritoryId,
                    new Vector3(11f, 0f, 8f)),
                firstMeadow.HerdMemberCount >= 1 &&
                (!ecology.IsAvailable || bisonEcology.TotalPopulation >= 0.15f),
                ecology.IsAvailable && bisonEcology.IsMigrating);
            _bison.Tick(simulationDelta, whistleActive, hasPlatform, platformPosition);
            if (ecology.IsAvailable)
            {
                _bison.SetRepresentativePopulation(
                    bisonEcology.TotalPopulation,
                    bisonEcology.TotalPopulation >= 0.15f);
            }
            else
            {
                _bison.SetRepresentativeCount(1);
            }
            bool foxAvailable =
                firstMeadow.Complete &&
                Simulation.HasResearch(ResearchUpgrade.FoxCalibration) &&
                (!ecology.IsAvailable || foxEcology.TotalPopulation >= 0.15f);
            bool foxFluteActive = Simulation.Network.HasActiveConnectedLure(
                BuildKind.FoxFlute);
            _fox.SetEcologyTerritory(
                TerritoryCenter(
                    foxEcology.PrimaryTerritoryId,
                    new Vector3(-11.25f, 0f, 8.25f)),
                ecology.IsAvailable && foxEcology.IsMigrating);
            _fox.Tick(
                simulationDelta,
                foxAvailable,
                foxFluteActive,
                hasPlatform,
                platformPosition,
                Simulation.MigrationActive);
            _fox.SetRepresentativePopulation(
                ecology.IsAvailable
                    ? foxEcology.TotalPopulation
                    : 6f,
                foxAvailable);
            bool elkAvailable =
                firstMeadow.Complete &&
                Simulation.MatureHabitats > 0 &&
                (!ecology.IsAvailable || elkEcology.TotalPopulation >= 0.15f);
            _elk.SetEcologyTerritory(
                TerritoryCenter(
                    elkEcology.PrimaryTerritoryId,
                    new Vector3(12f, 0f, -8.25f)),
                ecology.IsAvailable && elkEcology.IsMigrating);
            _elk.Tick(
                simulationDelta,
                elkAvailable,
                elkAvailable,
                hasPlatform,
                platformPosition,
                Simulation.MigrationActive);
            _elk.SetRepresentativePopulation(
                ecology.IsAvailable
                    ? elkEcology.TotalPopulation
                    : 10f,
                elkAvailable);

            _simulationAccumulator += simulationDelta;
            int steps = 0;
            while (_simulationAccumulator >= ParkTuning.SimulationStep && steps < 8)
            {
                _simulationAccumulator -= ParkTuning.SimulationStep;
                Simulation.Tick(
                    ParkTuning.SimulationStep,
                    new ParkWorldSnapshot(
                        CountCalmVisitorsAtPlatform(),
                        AverageVisitorSatisfaction(),
                        AverageVisitorBoredom(),
                        CountPanickingVisitors(),
                        _bison.InScenicZone,
                        _fox.InScenicZone,
                        _elk.InScenicZone,
                        CountVisitorsCommittedToPlatform(),
                        _tourists.Count));
                steps++;
            }

            if (steps == 8)
            {
                _simulationAccumulator = Mathf.Min(
                    _simulationAccumulator,
                    ParkTuning.SimulationStep);
            }

            RefreshPresentation();
            UpdateAtmosphere();
            Art.SetPlanningOverlay(
                ActiveMode == PlacementMode.Build,
                Simulation.Network.Band != PressureBand.Stable ||
                (ActiveMode == PlacementMode.Build &&
                 ActiveBuildKind == BuildKind.ViewingPlatform));
        }

        private void OnDestroy()
        {
            if (Simulation != null)
            {
                Simulation.EventRaised -= HandleParkEvent;
            }
        }

        private void OnApplicationQuit()
        {
            SaveGame(silent: true);
        }

        public void SelectBuildTool(BuildKind kind)
        {
            ActiveBuildKind = kind;
            ActiveMode = PlacementMode.Build;
            if (kind == BuildKind.RangerStation)
            {
                Hud.ShowNotice(
                    "Ranger Station needs a working Hub and auto-vents at 82% pressure.",
                    new Color(0.35f, 0.85f, 1f),
                    4f);
            }
            else if (kind == BuildKind.SiphonTank)
            {
                Hud.ShowNotice(
                    "Siphon: click above 60% to store pressure, below 35% to release it.",
                    new Color(0.35f, 0.85f, 1f),
                    4f);
            }
            else if (kind == BuildKind.ApexReservoir)
            {
                Hud.ShowNotice(
                    "Apex charges at 55-80% with calm, satisfied guests and all species documented.",
                    new Color(0.8f, 0.35f, 1f),
                    5f);
            }
            else
            {
                Hud.ShowNotice(
                    $"{ParkTuning.DisplayName(kind)} selected. " +
                    ParkTuning.PlacementTip(kind),
                    new Color(0.35f, 0.85f, 1f),
                    4f);
            }
        }

        public void SetInteractionMode(PlacementMode mode)
        {
            ActiveMode = mode;
        }

        public void CancelTool()
        {
            ActiveMode = PlacementMode.None;
        }

        public bool TryStartFirstMeadowProject(
            FirstMeadowProjectKind project,
            out string reason)
        {
            bool started =
                Simulation.TryStartFirstMeadowProject(project, out reason);
            if (started)
            {
                FocusFirstMeadow();
            }

            return started;
        }

        public void FocusFirstMeadow()
        {
            _cameraController?.FocusOn(Vector3.zero, 42f);
        }

        public void FocusWorldTile(
            YellowstoneHexCoordinate coordinate,
            float viewSize = 62f)
        {
            _cameraController?.FocusOn(
                YellowstoneTileToWorld(coordinate),
                viewSize);
        }

        public void CycleMapMode()
        {
            MapMode = (ParkMapMode)(((int)MapMode + 1) % 3);
            CancelTool();
            string message;
            switch (MapMode)
            {
                case ParkMapMode.Steamlines:
                    message =
                        "STEAMLINES: buried geothermal routes are painted above the land.";
                    break;
                case ParkMapMode.Pollution:
                    message =
                        "POLLUTION: amber and red ground is losing habitat value. Restored land and Bloom Vents clean it.";
                    break;
                default:
                    message =
                        "LANDSCAPE: underground steamlines are hidden.";
                    break;
            }

            Hud?.ShowNotice(
                message,
                new Color(0.35f, 0.9f, 0.72f),
                3.5f);
        }

        public void OpenLivingYellowstoneSite(
            YellowstoneExpansionDirection direction,
            YellowstoneHexCoordinate coordinate)
        {
            CancelTool();
            Hud?.OpenLivingYellowstone(direction, coordinate);
        }

        public void ToggleParkAtlas()
        {
            _cameraController?.ToggleAtlas();
            CancelTool();
            if (Hud != null)
            {
                Hud.ShowNotice(
                    IsParkAtlasOpen
                        ? "Park Atlas: Yellowstone is one connected landscape. Press TAB to return."
                        : "Hayden Valley: the First Meadow is back in view.",
                    new Color(0.55f, 0.92f, 0.72f),
                    3.5f);
            }
        }

        public bool CanPlaceAt(BuildKind kind, GridCoord cell, out string reason)
        {
            return Simulation.CanBuild(kind, cell, out reason);
        }

        public bool CanPlaceOnWorldTile(
            BuildKind kind,
            YellowstoneHexCoordinate coordinate,
            out string reason)
        {
            return Simulation.CanBuildOnWorldTile(kind, coordinate, out reason);
        }

        public bool TryPlace(
            BuildKind kind,
            GridCoord cell,
            int rotationQuarterTurns,
            out string reason)
        {
            if (!CanPlaceAt(kind, cell, out reason))
            {
                return false;
            }

            bool result = Simulation.TryBuild(
                kind,
                cell,
                rotationQuarterTurns,
                out _,
                out reason);
            if (result)
            {
                SyncStructureViews();
            }

            return result;
        }

        public bool TryPlaceOnWorldTile(
            BuildKind kind,
            YellowstoneHexCoordinate coordinate,
            int rotationQuarterTurns,
            out string reason)
        {
            if (!CanPlaceOnWorldTile(kind, coordinate, out reason))
            {
                return false;
            }

            bool result = Simulation.TryBuildOnWorldTile(
                kind,
                coordinate,
                rotationQuarterTurns,
                out _,
                out reason);
            if (result)
            {
                SyncStructureViews();
            }

            return result;
        }

        public string WorldPlacementForecast(
            BuildKind kind,
            YellowstoneHexCoordinate coordinate)
        {
            return Simulation.WorldPlacementForecast(kind, coordinate);
        }

        public bool TryInteract(int structureId, out string reason)
        {
            StructureState structure = Simulation.Network.Find(structureId);
            bool result = Simulation.TryInteract(structureId, out reason);
            if (result &&
                structure != null &&
                structure.Kind == BuildKind.ViewingPlatform)
            {
                EnforceVisitorLimit(
                    TryGetPlatformPosition(out Vector3 platformPosition)
                        ? EffectivePlatformVisitorLimit(platformPosition)
                        : 0);
            }

            return result;
        }

        public bool TryDemolish(int structureId, out string reason)
        {
            bool result = Simulation.TryDemolish(structureId, out reason);
            if (result)
            {
                SyncStructureViews();
            }

            return result;
        }

        public bool TryRepair(int structureId, out string reason)
        {
            bool result = Simulation.TryRepair(structureId, out reason);
            if (result)
            {
                SyncStructureViews();
            }

            return result;
        }

        public void TogglePause()
        {
            SetPaused(!IsPaused);
        }

        public void SetPaused(bool paused, bool announce = true)
        {
            if (IsPaused == paused)
            {
                return;
            }

            IsPaused = paused;
            if (announce && Hud != null)
            {
                Hud.ShowNotice(
                    IsPaused
                        ? "Simulation paused."
                        : $"Simulation running at {SimulationSpeed:0}x.",
                    new Color(0.32f, 0.68f, 0.42f),
                    1.3f);
            }
        }

        public void SetSimulationSpeed(float speed)
        {
            SimulationSpeed = Mathf.Clamp(speed, 1f, 4f);
            IsPaused = false;
            Hud.ShowNotice(
                $"Simulation speed: {SimulationSpeed:0}x.",
                new Color(0.7f, 0.92f, 1f),
                1.2f);
        }

        public void SaveGame()
        {
            SaveGame(silent: false);
        }

        public void LoadGame()
        {
            if (!_saveService.TryLoad(out ParkSaveData data, out string error))
            {
                Hud.ShowNotice(error, new Color(1f, 0.35f, 0.2f), 3f);
                return;
            }

            Simulation.Restore(data);
            RebuildAgents();
            _bison.RestorePosition(data.BisonX, data.BisonZ);
            if (Mathf.Abs(data.FoxX) + Mathf.Abs(data.FoxZ) > 0.01f)
            {
                _fox.RestorePosition(data.FoxX, data.FoxZ);
            }

            if (Mathf.Abs(data.ElkX) + Mathf.Abs(data.ElkZ) > 0.01f)
            {
                _elk.RestorePosition(data.ElkX, data.ElkZ);
            }

            int touristCount = Mathf.Min(_tourists.Count, data.Tourists.Count);
            for (int i = 0; i < touristCount; i++)
            {
                _tourists[i].RestoreState(data.Tourists[i]);
            }

            RebuildStructureViews();
            _simulationAccumulator = 0f;
            CancelTool();
        }

        public void RestartScenario()
        {
            Scene activeScene = SceneManager.GetActiveScene();
            if (activeScene.buildIndex >= 0)
            {
                SceneManager.LoadScene(activeScene.buildIndex);
            }
            else if (SceneManager.sceneCountInBuildSettings > 0)
            {
                SceneManager.LoadScene(0);
            }
            else
            {
                SceneManager.LoadScene(activeScene.name);
            }
        }

        public void QuitGame()
        {
            SaveGame(silent: true);
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        public GridCoord WorldToGrid(Vector3 worldPosition)
        {
            return new GridCoord(
                Mathf.RoundToInt(worldPosition.x / ParkTuning.GridSize),
                Mathf.RoundToInt(worldPosition.z / ParkTuning.GridSize));
        }

        public Vector3 GridToWorld(GridCoord cell)
        {
            return new Vector3(
                cell.X * ParkTuning.GridSize,
                0f,
                cell.Z * ParkTuning.GridSize);
        }

        public YellowstoneHexCoordinate WorldToYellowstoneTile(
            Vector3 worldPosition)
        {
            return YellowstoneContinuousMap.NearestTile(
                new Vector2(worldPosition.x, worldPosition.z)).Coordinate;
        }

        public Vector3 YellowstoneTileToWorld(
            YellowstoneHexCoordinate coordinate)
        {
            Vector2 center = YellowstoneContinuousMap.HexToWorld(coordinate);
            return new Vector3(
                center.x,
                YellowstoneContinuousMap.SurfaceHeight(center),
                center.y);
        }

        public Vector3 StructureWorldPosition(StructureState structure)
        {
            return structure != null && structure.HasWorldTile
                ? YellowstoneTileToWorld(structure.WorldTile)
                : GridToWorld(structure.Cell);
        }

        public bool TryGetStructurePosition(int structureId, out Vector3 position)
        {
            StructureState structure = Simulation.Network.Find(structureId);
            if (structure == null)
            {
                position = Vector3.zero;
                return false;
            }

            position = StructureWorldPosition(structure);
            return true;
        }

        public bool TryGetPlatformPosition(out Vector3 position)
        {
            IReadOnlyList<StructureState> structures = Simulation.Network.Structures;
            StructureState selected = null;
            for (int i = 0; i < structures.Count; i++)
            {
                StructureState structure = structures[i];
                if (structure.Kind != BuildKind.ViewingPlatform ||
                    !structure.IsFunctional ||
                    (!structure.HasWorldTile &&
                     !IsParcelAccessible(structure.Cell)))
                {
                    continue;
                }

                if (selected == null || structure.Id < selected.Id)
                {
                    selected = structure;
                }
            }

            if (selected != null)
            {
                position = StructureWorldPosition(selected);
                return true;
            }

            position = Vector3.zero;
            return false;
        }

        private void Initialize()
        {
            if (_initialized || !Application.isPlaying)
            {
                return;
            }

            name = "Geyser Gardens - Yellowstone Recovery";
            Simulation = new ParkSimulation(startWithFirstMeadow: true);
            Simulation.EventRaised += HandleParkEvent;
            _saveService = new ParkSaveService();

            _environmentRoot = CreateRoot("Environment");
            _structureRoot = CreateRoot("Player Structures");
            _agentRoot = CreateRoot("Visitors & Wildlife");
            _feedbackRoot = CreateRoot("Effects & Audio");

            Art = new RuntimeArtFactory(transform);
            _yellowstoneOverworld =
                YellowstoneOverworldView.Create(
                    _environmentRoot,
                    Art.Palette);
            Art.BuildEnvironment(
                _environmentRoot,
                out _geyserView,
                out _kioskView,
                out _visitorRoute);
            _firstMeadowView =
                FirstMeadowView.Create(
                    _environmentRoot,
                    Art.Palette);
            _geyserView.Initialize(Art.Palette);
            CreateRestorationParcelViews();

            ConfigureCameraAndLighting();
            CreateAgents();

            GameObject feedbackObject = new GameObject("World Feedback");
            feedbackObject.transform.SetParent(_feedbackRoot, false);
            _feedback = feedbackObject.AddComponent<WorldFeedback>();
            _feedback.Initialize(this, Art.Palette);

            GameObject hudObject = new GameObject("HUD");
            hudObject.transform.SetParent(transform, false);
            Hud = hudObject.AddComponent<ParkHud>();
            Hud.Initialize(this);

            ParkInputController input = gameObject.AddComponent<ParkInputController>();
            input.Initialize(this, _camera);

            SyncStructureViews();
            _initialized = true;
            Hud.ShowNotice(
                "LEAD Ranger Randy here. 'Lead' is self-appointed. Buffalo Plains is not coming back on its own—start with water, forage, or shelter.",
                new Color(0.35f, 1f, 0.78f),
                9f);
        }

        private void ConfigureCameraAndLighting()
        {
            _camera = Camera.main;
            if (_camera == null)
            {
                _camera = Object.FindAnyObjectByType<Camera>();
            }

            if (_camera == null)
            {
                GameObject cameraObject = new GameObject(
                    "Main Camera",
                    typeof(Camera),
                    typeof(AudioListener));
                cameraObject.tag = "MainCamera";
                _camera = cameraObject.GetComponent<Camera>();
            }

            _camera.backgroundColor = new Color(0.055f, 0.11f, 0.16f);
            _camera.clearFlags = CameraClearFlags.SolidColor;
            _camera.allowHDR = true;
            _cameraController =
                _camera.GetComponent<IsometricCameraController>();
            if (_cameraController == null)
            {
                _cameraController =
                    _camera.gameObject.AddComponent<IsometricCameraController>();
            }

            _cameraController.Initialize(
                _camera,
                () => Hud != null && Hud.IsWorldInputBlocked);
            _yellowstoneOverworld?.TileDressing?.BindCamera(_camera);

            _mainLight = Object.FindAnyObjectByType<Light>();
            if (_mainLight == null)
            {
                GameObject lightObject = new GameObject("Directional Light", typeof(Light));
                _mainLight = lightObject.GetComponent<Light>();
            }

            _mainLight.type = LightType.Directional;
            _mainLight.color = new Color(1f, 0.88f, 0.72f);
            _mainLight.intensity = 1.35f;
            _mainLight.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
            RenderSettings.ambientLight = new Color(0.18f, 0.25f, 0.3f);
        }

        private void CreateAgents()
        {
            EnsureVisitorPopulation();
            _bison = Art.CreateBison(_agentRoot, this);
            _fox = Art.CreateFox(_agentRoot, this);
            _elk = Art.CreateElk(_agentRoot, this);
        }

        private void RebuildAgents()
        {
            for (int i = 0; i < _tourists.Count; i++)
            {
                if (_tourists[i] != null)
                {
                    Destroy(_tourists[i].gameObject);
                }
            }

            _tourists.Clear();
            _visitorAdmissionCooldown = 0f;
            _nextVisitorAdmissionIndex = 0;
            if (_bison != null)
            {
                Destroy(_bison.gameObject);
            }

            if (_fox != null)
            {
                Destroy(_fox.gameObject);
            }

            if (_elk != null)
            {
                Destroy(_elk.gameObject);
            }

            CreateAgents();
        }

        private void EnsureVisitorPopulation()
        {
            int target = Simulation == null ? 10 : Simulation.VisitorCapacity;
            while (_tourists.Count < target)
            {
                int index = _tourists.Count;
                TouristAgent tourist = Art.CreateTourist(
                    _agentRoot,
                    this,
                    index,
                    _visitorRoute[0],
                    _visitorRoute);
                _tourists.Add(tourist);
            }

            while (_tourists.Count > target)
            {
                int index = _tourists.Count - 1;
                TouristAgent tourist = _tourists[index];
                _tourists.RemoveAt(index);
                if (tourist != null)
                {
                    Destroy(tourist.gameObject);
                }
            }
        }

        private void SyncStructureViews()
        {
            HashSet<int> liveIds = new HashSet<int>();
            IReadOnlyList<StructureState> structures = Simulation.Network.Structures;
            for (int i = 0; i < structures.Count; i++)
            {
                StructureState state = structures[i];
                liveIds.Add(state.Id);
                if (_structureViews.ContainsKey(state.Id))
                {
                    continue;
                }

                StructureView view = Art.CreateStructure(
                    _structureRoot,
                    state,
                    StructureWorldPosition(state));
                _structureViews.Add(state.Id, view);
            }

            List<int> removedIds = new List<int>();
            foreach (KeyValuePair<int, StructureView> pair in _structureViews)
            {
                if (!liveIds.Contains(pair.Key))
                {
                    removedIds.Add(pair.Key);
                    Destroy(pair.Value.gameObject);
                }
            }

            for (int i = 0; i < removedIds.Count; i++)
            {
                _structureViews.Remove(removedIds[i]);
            }

            RebuildPlatformWaypoints();
        }

        private void RebuildStructureViews()
        {
            foreach (KeyValuePair<int, StructureView> pair in _structureViews)
            {
                if (pair.Value != null)
                {
                    Destroy(pair.Value.gameObject);
                }
            }

            _structureViews.Clear();
            SyncStructureViews();
        }

        private void RefreshPresentation()
        {
            FirstMeadowSnapshot firstMeadow = Simulation.FirstMeadow;
            _firstMeadowView?.Refresh(firstMeadow, Time.unscaledTime);
            if (_geyserView != null)
            {
                _geyserView.gameObject.SetActive(firstMeadow.Complete);
            }

            if (_kioskView != null)
            {
                _kioskView.gameObject.SetActive(firstMeadow.Complete);
            }

            IReadOnlyList<StructureState> structures = Simulation.Network.Structures;
            for (int i = 0; i < structures.Count; i++)
            {
                StructureState structure = structures[i];
                if (_structureViews.TryGetValue(structure.Id, out StructureView view))
                {
                    if (structure.Kind == BuildKind.Pipe)
                    {
                        bool[] connections = new bool[GridCoord.CardinalDirections.Length];
                        if (structure.HasWorldTile)
                        {
                            YellowstoneHexCoordinate[] visualDirections =
                            {
                                new YellowstoneHexCoordinate(1, 0),
                                new YellowstoneHexCoordinate(0, 1),
                                new YellowstoneHexCoordinate(-1, 0),
                                new YellowstoneHexCoordinate(0, -1)
                            };
                            YellowstoneHexCoordinate sourceCoordinate =
                                WorldToYellowstoneTile(
                                    GridToWorld(
                                        Simulation.Network.SourceCell));
                            for (int direction = 0;
                                 direction < visualDirections.Length;
                                 direction++)
                            {
                                YellowstoneHexCoordinate offset =
                                    visualDirections[direction];
                                YellowstoneHexCoordinate neighbor =
                                    new YellowstoneHexCoordinate(
                                        structure.WorldQ + offset.Q,
                                        structure.WorldR + offset.R);
                                connections[direction] =
                                    neighbor.Equals(sourceCoordinate) ||
                                    Simulation.Network
                                        .HasFunctionalConduitAtWorldTile(
                                            neighbor);
                            }
                        }
                        else
                        {
                            for (int direction = 0;
                                 direction < GridCoord.CardinalDirections.Length;
                                 direction++)
                            {
                                GridCoord neighborCell =
                                    structure.Cell +
                                    GridCoord.CardinalDirections[direction];
                                StructureState neighbor =
                                    Simulation.Network.FindAt(neighborCell);
                                connections[direction] =
                                    neighborCell ==
                                    Simulation.Network.SourceCell ||
                                    (neighbor != null &&
                                     neighbor.IsConduit &&
                                     neighbor.IsFunctional);
                            }
                        }

                        view.SetPipeConnections(connections);
                        view.SetInfrastructureOverlayVisible(
                            MapMode == ParkMapMode.Steamlines ||
                            (ActiveMode == PlacementMode.Build &&
                             ActiveBuildKind == BuildKind.Pipe));
                    }
                    else if (structure.IsVisitorWay &&
                             structure.HasWorldTile)
                    {
                        bool[] connections =
                            new bool[
                                YellowstoneContinuousMap.NeighborCount];
                        for (int direction = 0;
                             direction <
                             YellowstoneContinuousMap.NeighborCount;
                             direction++)
                        {
                            YellowstoneHexCoordinate neighbor =
                                YellowstoneContinuousMap.Neighbor(
                                    structure.WorldTile,
                                    direction);
                            StructureState neighborStructure =
                                Simulation.Network
                                    .FindSurfaceAtWorldTile(neighbor);
                            connections[direction] =
                                neighbor.Equals(
                                    LivingYellowstoneSystem
                                        .VisitorEntrance) ||
                                (neighborStructure != null &&
                                 neighborStructure.IsVisitorWay &&
                                 neighborStructure.IsFunctional);
                        }

                        view.SetVisitorWayConnections(connections);
                    }

                    view.Refresh(
                        structure,
                        Simulation.Network.Band,
                        Time.unscaledTime);
                }
            }

            _geyserView.Refresh(Simulation.Network.Pressure, Simulation.Network.Band);
            _kioskView.Refresh(
                Simulation.Network.HasWorkingHub() &&
                !Simulation.IsBlackout);

            IReadOnlyList<ParcelSnapshot> parcels = Simulation.Map.CreateSnapshot();
            FirstReopeningSnapshot reopening = Simulation.FirstReopening;
            LivingGeothermalSnapshot living = Simulation.LivingGeothermal;
            ControlledPublicAccessSnapshot access =
                Simulation.ControlledPublicAccess;
            RewildingSnapshot rewilding =
                Simulation.Rewilding;
            LivingYellowstoneSnapshot livingYellowstone =
                Simulation.LivingYellowstone;
            Art.SetLegacyVisitorPathVisible(
                !livingYellowstone.OpenPlanningEnabled);
            _yellowstoneOverworld?.SetMapMode(
                MapMode,
                livingYellowstone);
            bool foxAvailable =
                firstMeadow.Complete &&
                Simulation.HasResearch(ResearchUpgrade.FoxCalibration);
            bool elkAvailable =
                firstMeadow.Complete &&
                Simulation.MatureHabitats > 0;
            _yellowstoneOverworld?.RefreshWildlife(
                rewilding,
                firstMeadow,
                livingYellowstone,
                Simulation.AnimalLives,
                foxAvailable,
                elkAvailable,
                IsPaused ? 0f : Time.deltaTime * SimulationSpeed);
            RefreshWorldHexConstructionDressings();
            for (int i = 0; i < parcels.Count; i++)
            {
                ParcelSnapshot parcel = parcels[i];
                if (_parcelViews.TryGetValue(
                        parcel.ParcelId,
                        out RestorationParcelView parcelView))
                {
                    parcelView.Refresh(
                        parcel,
                        reopening,
                        living,
                        access,
                        rewilding,
                        Time.unscaledTime);
                }
            }
        }

        private void CreateRestorationParcelViews()
        {
            IReadOnlyList<ParcelDefinition> parcels =
                Simulation.Scenario.Map.Parcels;
            for (int i = 0; i < parcels.Count; i++)
            {
                ParcelDefinition parcel = parcels[i];
                if ((parcel.Tags & ParcelTags.Entrance) != 0)
                {
                    continue;
                }

                RestorationParcelView view =
                    Art.CreateRestorationParcelView(_environmentRoot, parcel);
                _parcelViews.Add(parcel.Id, view);
            }
        }

        private bool IsParcelAccessible(GridCoord cell)
        {
            ParcelDefinition parcel = Simulation.Scenario.Map.ParcelAt(cell);
            if (parcel == null || !Simulation.FirstReopening.IsAvailable)
            {
                return true;
            }

            if (Simulation.ControlledPublicAccess.IsEmergencyClosure)
            {
                return false;
            }

            return Simulation.Map.GetSnapshot(parcel.Id).AccessPolicy !=
                   ParcelAccessPolicy.Closed;
        }

        private int EffectivePlatformVisitorLimit(Vector3 platformPosition)
        {
            int limit = Simulation.PlatformVisitorLimit;
            if (!Simulation.FirstReopening.IsAvailable)
            {
                return limit;
            }

            ParcelDefinition parcel = Simulation.Scenario.Map.ParcelAt(
                WorldToGrid(platformPosition));
            if (parcel == null)
            {
                return limit;
            }

            ParcelAccessPolicy policy =
                Simulation.Map.GetSnapshot(parcel.Id).AccessPolicy;
            limit = policy == ParcelAccessPolicy.Restricted
                ? Mathf.Min(limit, ParkTuning.QuietPlatformVisitorLimit)
                : limit;
            ControlledPublicAccessSnapshot access =
                Simulation.ControlledPublicAccess;
            if (!access.IsAvailable)
            {
                return limit;
            }

            PublicAccessDistrictSnapshot district =
                access.District(parcel.Id);
            return Mathf.Min(limit, district.AdmissionCap);
        }

        private float EffectiveVisitorAdmissionInterval(
            Vector3 platformPosition)
        {
            ControlledPublicAccessSnapshot access =
                Simulation.ControlledPublicAccess;
            if (!access.IsAvailable)
            {
                return ParkTuning.VisitorAdmissionInterval;
            }

            ParcelDefinition parcel = Simulation.Scenario.Map.ParcelAt(
                WorldToGrid(platformPosition));
            if (parcel == null)
            {
                return Simulation.VisitorAdmissionInterval;
            }

            PublicAccessDistrictSnapshot district =
                access.District(parcel.Id);
            return district.AdmissionInterval > 0f
                ? district.AdmissionInterval
                : Simulation.VisitorAdmissionInterval;
        }

        private PublicAccessDistrictSnapshot EffectivePublicAccessRoute(
            Vector3 platformPosition)
        {
            ControlledPublicAccessSnapshot access =
                Simulation.ControlledPublicAccess;
            if (!access.IsAvailable)
            {
                return default;
            }

            ParcelDefinition parcel = Simulation.Scenario.Map.ParcelAt(
                WorldToGrid(platformPosition));
            return parcel == null
                ? access.District(ParkContentIds.VisitorRidgeParcel)
                : access.District(parcel.Id);
        }

        private int CountCalmVisitorsAtPlatform()
        {
            int count = 0;
            for (int i = 0; i < _tourists.Count; i++)
            {
                if (_tourists[i].IsCalmAtPlatform)
                {
                    count++;
                }
            }

            return count;
        }

        private int CountVisitorsCommittedToPlatform()
        {
            int count = 0;
            for (int i = 0; i < _tourists.Count; i++)
            {
                if (_tourists[i].IsCommittedToPlatform)
                {
                    count++;
                }
            }

            return count;
        }

        private int SelectVisitorForPlatform(
            bool hasPlatform,
            int platformLimit,
            float admissionInterval,
            AccessPermitPlan permitPlan,
            bool usePermitPreference)
        {
            if (!hasPlatform ||
                _platformWaypoints.Length < 2 ||
                _visitorAdmissionCooldown > 0f ||
                CountVisitorsCommittedToPlatform() >= platformLimit ||
                _tourists.Count == 0)
            {
                return -1;
            }

            int passes = usePermitPreference ? 2 : 1;
            for (int pass = 0; pass < passes; pass++)
            {
                for (int attempt = 0; attempt < _tourists.Count; attempt++)
                {
                    int index =
                        (_nextVisitorAdmissionIndex + attempt) % _tourists.Count;
                    if (!_tourists[index].CanBeginPlatformVisit ||
                        (pass == 0 &&
                         usePermitPreference &&
                         !_tourists[index].PrefersAccessPlan(permitPlan)))
                    {
                        continue;
                    }

                    _nextVisitorAdmissionIndex = (index + 1) % _tourists.Count;
                    _visitorAdmissionCooldown = admissionInterval;
                    return index;
                }
            }

            return -1;
        }

        private void EnforceVisitorLimit(int platformLimit)
        {
            int committed = CountVisitorsCommittedToPlatform();
            for (int i = _tourists.Count - 1;
                 i >= 0 && committed > platformLimit;
                 i--)
            {
                if (!_tourists[i].IsCommittedToPlatform)
                {
                    continue;
                }

                _tourists[i].LeavePlatformQueue(6f);
                committed--;
            }
        }

        private void RebuildPlatformWaypoints()
        {
            if (!TryGetPlatformPosition(out Vector3 platformPosition))
            {
                _platformWaypoints = new Vector3[0];
                return;
            }

            List<Vector3> waypoints = new List<Vector3>();
            IReadOnlyList<StructureState> structures = Simulation.Network.Structures;
            for (int i = 0; i < structures.Count; i++)
            {
                StructureState structure = structures[i];
                if (structure.Kind == BuildKind.Beacon && structure.IsFunctional)
                {
                    waypoints.Add(StructureWorldPosition(structure));
                }
            }

            waypoints.Sort(
                (left, right) =>
                    Vector3.SqrMagnitude(right - platformPosition).CompareTo(
                        Vector3.SqrMagnitude(left - platformPosition)));
            _platformWaypoints = waypoints.ToArray();
        }

        private void RefreshWorldHexConstructionDressings()
        {
            YellowstoneTileDressingLayer dressing =
                _yellowstoneOverworld?.TileDressing;
            if (dressing == null)
            {
                return;
            }

            IReadOnlyList<StructureState> structures =
                Simulation.Network.Structures;
            for (int i = 0; i < structures.Count; i++)
            {
                StructureState structure = structures[i];
                if (!structure.HasWorldTile ||
                    structure.Kind == BuildKind.Pipe)
                {
                    continue;
                }

                dressing.SetTileState(
                    structure.WorldTile,
                    YellowstoneTilePresentationState.Built,
                    YellowstoneBuiltTileKind.InfrastructureFootprint);
            }
        }

        private int CountPanickingVisitors()
        {
            int count = 0;
            for (int i = 0; i < _tourists.Count; i++)
            {
                if (_tourists[i].IsPanicking)
                {
                    count++;
                }
            }

            return count;
        }

        private float AverageVisitorSatisfaction()
        {
            if (_tourists.Count == 0)
            {
                return 60f;
            }

            float total = 0f;
            for (int i = 0; i < _tourists.Count; i++)
            {
                total += _tourists[i].Satisfaction;
            }

            return total / _tourists.Count;
        }

        private float AverageVisitorBoredom()
        {
            if (_tourists.Count == 0)
            {
                return 0f;
            }

            float total = 0f;
            for (int i = 0; i < _tourists.Count; i++)
            {
                total += _tourists[i].Boredom;
            }

            return total / _tourists.Count;
        }

        private bool HasActiveStructure(BuildKind kind)
        {
            IReadOnlyList<StructureState> structures = Simulation.Network.Structures;
            for (int i = 0; i < structures.Count; i++)
            {
                if (structures[i].Kind == kind &&
                    structures[i].Active &&
                    structures[i].IsFunctional)
                {
                    return true;
                }
            }

            return false;
        }

        private void HandleParkEvent(ParkEvent parkEvent)
        {
            _feedback?.Handle(parkEvent);

            Color noticeColor = new Color(0.72f, 0.92f, 1f);
            float duration = 2.4f;
            switch (parkEvent.Kind)
            {
                case ParkEventKind.Eruption:
                    noticeColor = new Color(1f, 0.18f, 0.55f);
                    duration = 5f;
                    for (int i = 0; i < _tourists.Count; i++)
                    {
                        _tourists[i].Panic(8f);
                    }

                    _bison.Flee(10f);
                    _fox?.Flee(10f);
                    _elk?.Flee(10f);
                    _geyserView.Burst();
                    break;
                case ParkEventKind.PerfectView:
                case ParkEventKind.WildlifeView:
                    noticeColor = new Color(1f, 0.85f, 0.22f);
                    duration = 4f;
                    Hud?.FlashPhoto();
                    for (int i = 0; i < _tourists.Count; i++)
                    {
                        _tourists[i].CelebrateView();
                    }

                    break;
                case ParkEventKind.RangerAutoVent:
                    noticeColor = new Color(0.3f, 0.78f, 1f);
                    duration = 3f;
                    break;
                case ParkEventKind.ObjectiveAdvanced:
                case ParkEventKind.BasinCertified:
                case ParkEventKind.ResearchPurchased:
                case ParkEventKind.ParkRatingChanged:
                    noticeColor = new Color(0.3f, 1f, 0.7f);
                    duration = 3.5f;
                    break;
                case ParkEventKind.BloomMatured:
                    noticeColor = new Color(0.45f, 1f, 0.35f);
                    duration = 4f;
                    break;
                case ParkEventKind.ReopeningStarted:
                case ParkEventKind.ParcelPolicyChanged:
                case ParkEventKind.FieldCrewAssigned:
                case ParkEventKind.FieldCrewCompleted:
                case ParkEventKind.SurgeResponseChanged:
                case ParkEventKind.DistrictModeChanged:
                case ParkEventKind.GeothermalCrewAssigned:
                case ParkEventKind.GeothermalAutomationChanged:
                case ParkEventKind.AccessPermitPlanChanged:
                case ParkEventKind.AccessStaffingChanged:
                case ParkEventKind.ShuttleWaveDispatched:
                case ParkEventKind.HabitatGoalChanged:
                case ParkEventKind.RestorationProjectStarted:
                case ParkEventKind.FirstMeadowProjectStarted:
                case ParkEventKind.HerdCarePlanChanged:
                case ParkEventKind.AnimalTreated:
                case ParkEventKind.BreedingWatchStarted:
                    noticeColor = new Color(0.95f, 0.72f, 0.2f);
                    duration = 4f;
                    break;
                case ParkEventKind.RestorationSurgeStarted:
                    noticeColor = new Color(1f, 0.3f, 0.12f);
                    duration = 5f;
                    break;
                case ParkEventKind.RestorationSurgeResolved:
                    noticeColor = new Color(0.35f, 0.85f, 1f);
                    duration = 4f;
                    break;
                case ParkEventKind.RestorationConsequence:
                case ParkEventKind.EmergencyReliefUsed:
                case ParkEventKind.GeothermalBudgetShortfall:
                case ParkEventKind.EmergencyClosureStarted:
                case ParkEventKind.PublicAccessBudgetShortfall:
                    noticeColor = new Color(1f, 0.24f, 0.18f);
                    duration = 6f;
                    break;
                case ParkEventKind.ReopeningCertified:
                case ParkEventKind.GeothermalOperationsStarted:
                case ParkEventKind.GeothermalCrewCompleted:
                case ParkEventKind.GeothermalDebtPaid:
                case ParkEventKind.ControlledPublicAccessStarted:
                case ParkEventKind.EmergencyClosureEnded:
                case ParkEventKind.PublicAccessDebtPaid:
                case ParkEventKind.RewildingStarted:
                case ParkEventKind.RestorationProjectCompleted:
                case ParkEventKind.WildlifeMigrated:
                case ParkEventKind.FirstMeadowProjectCompleted:
                case ParkEventKind.FirstMeadowHerdReturned:
                case ParkEventKind.FirstMeadowRestored:
                case ParkEventKind.AnimalLivesOpened:
                case ParkEventKind.AnimalBorn:
                case ParkEventKind.AnimalLifeEvent:
                    noticeColor = new Color(0.3f, 1f, 0.66f);
                    duration = 7f;
                    break;
                case ParkEventKind.AnimalDied:
                    noticeColor = new Color(0.72f, 0.78f, 0.82f);
                    duration = 8f;
                    break;
                case ParkEventKind.WildlifeTrendChanged:
                    noticeColor = new Color(0.55f, 0.9f, 0.72f);
                    duration = 4f;
                    break;
                case ParkEventKind.IncidentStarted:
                    noticeColor = new Color(1f, 0.58f, 0.15f);
                    duration = 4f;
                    break;
                case ParkEventKind.IncidentResolved:
                    noticeColor = new Color(0.38f, 0.9f, 1f);
                    duration = 4f;
                    break;
                case ParkEventKind.BlackoutChanged:
                    noticeColor = Simulation.IsBlackout
                        ? new Color(1f, 0.2f, 0.3f)
                        : new Color(0.35f, 1f, 0.65f);
                    duration = 4f;
                    break;
                case ParkEventKind.PlatformModeChanged:
                    noticeColor = Simulation.IsQuietViewing
                        ? new Color(0.8f, 0.45f, 1f)
                        : new Color(0.35f, 1f, 0.72f);
                    duration = 4.5f;
                    break;
                case ParkEventKind.Victory:
                    noticeColor = new Color(0.3f, 1f, 0.7f);
                    duration = 7f;
                    Hud?.ShowVictory();
                    break;
                case ParkEventKind.PressureBandChanged:
                    if (Simulation.Network.Band == PressureBand.Critical ||
                        Simulation.Network.Band == PressureBand.Imminent)
                    {
                        noticeColor = new Color(1f, 0.25f, 0.75f);
                        duration = 3.5f;
                    }

                    break;
            }

            Hud?.RecordEvent(parkEvent);
            Hud?.ShowNotice(parkEvent.Message, noticeColor, duration);
        }

        private void SaveGame(bool silent)
        {
            if (!_initialized || _saveService == null)
            {
                return;
            }

            ParkSaveData data = Simulation.CaptureSave();
            data.BisonX = _bison.transform.position.x;
            data.BisonZ = _bison.transform.position.z;
            data.FoxX = _fox.transform.position.x;
            data.FoxZ = _fox.transform.position.z;
            data.ElkX = _elk.transform.position.x;
            data.ElkZ = _elk.transform.position.z;
            data.Tourists.Clear();
            for (int i = 0; i < _tourists.Count; i++)
            {
                data.Tourists.Add(_tourists[i].CaptureState());
            }

            if (_saveService.TrySave(data, out string error))
            {
                if (!silent)
                {
                    Hud.ShowNotice(
                        "Bison Basin saved.",
                        new Color(0.3f, 1f, 0.72f),
                        2f);
                }
            }
            else if (!silent)
            {
                Hud.ShowNotice(
                    $"Save failed: {error}",
                    new Color(1f, 0.3f, 0.2f),
                    3.5f);
            }
        }

        private Vector3 TerritoryCenter(
            string parcelId,
            Vector3 fallback)
        {
            if (Simulation == null ||
                string.IsNullOrEmpty(parcelId) ||
                !Simulation.Scenario.Map.TryGetParcel(
                    parcelId,
                    out ParcelDefinition parcel))
            {
                return fallback;
            }

            return new Vector3(
                (parcel.MinX + parcel.MaxX) *
                ParkTuning.GridSize *
                0.5f,
                0f,
                (parcel.MinZ + parcel.MaxZ) *
                ParkTuning.GridSize *
                0.5f);
        }

        private Transform CreateRoot(string rootName)
        {
            GameObject root = new GameObject(rootName);
            root.transform.SetParent(transform, false);
            return root.transform;
        }

        private void UpdateAtmosphere()
        {
            float cycle = Mathf.Repeat(Simulation.ElapsedSeconds, 240f) / 240f;
            float daylight = Mathf.Clamp01(
                Mathf.Sin((cycle - 0.18f) * Mathf.PI * 2f) * 0.65f + 0.55f);
            Color night = new Color(0.08f, 0.12f, 0.24f);
            Color day = new Color(1f, 0.88f, 0.7f);
            _mainLight.color = Color.Lerp(night, day, daylight);
            _mainLight.intensity = Mathf.Lerp(0.28f, 1.35f, daylight);
            _mainLight.transform.rotation = Quaternion.Euler(
                Mathf.Lerp(18f, 62f, daylight),
                cycle * 360f - 80f,
                0f);
            RenderSettings.ambientLight = Color.Lerp(
                new Color(0.045f, 0.07f, 0.14f),
                new Color(0.2f, 0.28f, 0.3f),
                daylight);
            bool mist = WeatherName == "Steam Mist";
            RenderSettings.fog = true;
            RenderSettings.fogColor = Color.Lerp(
                new Color(0.08f, 0.12f, 0.18f),
                new Color(0.38f, 0.52f, 0.55f),
                daylight);
            RenderSettings.fogDensity = mist ? 0.018f : 0.006f;
            _camera.backgroundColor = Color.Lerp(
                new Color(0.025f, 0.04f, 0.11f),
                new Color(0.18f, 0.38f, 0.5f),
                daylight);
        }

        private static string PhaseFor(float elapsed)
        {
            float cycleSeconds = Mathf.Repeat(elapsed, 240f);
            if (cycleSeconds < 45f)
            {
                return "Dawn";
            }

            if (cycleSeconds < 150f)
            {
                return "Day";
            }

            if (cycleSeconds < 195f)
            {
                return "Dusk";
            }

            return "Night";
        }

        private static string WeatherFor(float elapsed)
        {
            int weatherIndex = Mathf.FloorToInt(elapsed / 80f) % 4;
            switch (weatherIndex)
            {
                case 1:
                    return "Steam Mist";
                case 2:
                    return "Rain Shower";
                case 3:
                    return "Prismatic Skies";
                default:
                    return "Clear";
            }
        }
    }
}

using System.Collections.Generic;
using GeyserGardens.Core;
using GeyserGardens.Runtime;
using UnityEngine;

namespace GeyserGardens.Presentation
{
    public sealed class RestorationParcelView : MonoBehaviour
    {
        private readonly List<Renderer> _borderRenderers = new List<Renderer>();
        private ArtPalette _palette;
        private Transform _gateBar;
        private Renderer _gateRenderer;
        private Transform _stabilityBar;
        private Transform _habitatBar;
        private Transform _disturbanceBar;
        private Renderer _healthBeacon;
        private GameObject _scar;
        private GameObject _crewMarker;
        private GameObject _commitMarker;
        private GameObject _ecologyStatus;
        private Renderer _ecologyStatusRenderer;
        private GameObject _habitatProject;
        private GameObject _bisonPresence;
        private GameObject _foxPresence;
        private GameObject _elkPresence;

        public string ParcelId { get; private set; }

        public void Initialize(
            string parcelId,
            ArtPalette palette,
            IReadOnlyList<Renderer> borderRenderers,
            Transform gateBar,
            Renderer gateRenderer,
            Transform stabilityBar,
            Transform habitatBar,
            Transform disturbanceBar,
            Renderer healthBeacon,
            GameObject scar,
            GameObject crewMarker,
            GameObject commitMarker,
            GameObject ecologyStatus,
            GameObject habitatProject,
            GameObject bisonPresence,
            GameObject foxPresence,
            GameObject elkPresence)
        {
            ParcelId = parcelId;
            _palette = palette;
            _gateBar = gateBar;
            _gateRenderer = gateRenderer;
            _stabilityBar = stabilityBar;
            _habitatBar = habitatBar;
            _disturbanceBar = disturbanceBar;
            _healthBeacon = healthBeacon;
            _scar = scar;
            _crewMarker = crewMarker;
            _commitMarker = commitMarker;
            _ecologyStatus = ecologyStatus;
            _ecologyStatusRenderer =
                ecologyStatus == null
                    ? null
                    : ecologyStatus.GetComponent<Renderer>();
            _habitatProject = habitatProject;
            _bisonPresence = bisonPresence;
            _foxPresence = foxPresence;
            _elkPresence = elkPresence;
            _borderRenderers.Clear();
            for (int i = 0; i < borderRenderers.Count; i++)
            {
                _borderRenderers.Add(borderRenderers[i]);
            }
        }

        public void Refresh(
            ParcelSnapshot parcel,
            FirstReopeningSnapshot reopening,
            LivingGeothermalSnapshot living,
            ControlledPublicAccessSnapshot access,
            RewildingSnapshot rewilding,
            float unscaledTime)
        {
            bool visible =
                reopening.IsAvailable ||
                living.IsAvailable ||
                access.IsAvailable ||
                rewilding.IsAvailable;
            if (gameObject.activeSelf != visible)
            {
                gameObject.SetActive(visible);
            }

            if (!visible)
            {
                return;
            }

            Material policyMaterial = MaterialForPolicy(parcel.AccessPolicy);
            bool committed = string.Equals(
                reopening.CommittedParcelId,
                ParcelId,
                System.StringComparison.Ordinal);
            GeothermalDistrictSnapshot geothermal =
                living.District(ParcelId);
            PublicAccessDistrictSnapshot publicRoute =
                access.District(ParcelId);
            RewildingParcelSnapshot habitat =
                rewilding.Parcel(ParcelId);
            for (int i = 0; i < _borderRenderers.Count; i++)
            {
                _borderRenderers[i].sharedMaterial =
                    BoundaryMaterial(
                        access,
                        publicRoute,
                        living,
                        geothermal,
                        committed);
            }

            _gateRenderer.sharedMaterial = access.IsAvailable
                ? MaterialForPermit(publicRoute.PermitPlan)
                : policyMaterial;
            float gateAngle = access.IsEmergencyClosure
                ? 0f
                : access.IsAvailable
                    ? publicRoute.PermitPlan == AccessPermitPlan.OpenAdmission
                        ? -72f
                        : publicRoute.PermitPlan == AccessPermitPlan.TimedEntry
                            ? -34f
                            : -18f
                    : parcel.AccessPolicy == ParcelAccessPolicy.Open
                        ? -72f
                        : parcel.AccessPolicy == ParcelAccessPolicy.Restricted
                            ? -34f
                            : 0f;
            _gateBar.localRotation = Quaternion.Euler(0f, 0f, gateAngle);

            SetMetricBar(_stabilityBar, parcel.Stability);
            SetMetricBar(
                _habitatBar,
                rewilding.IsAvailable
                    ? habitat.HabitatHealth
                    : parcel.Habitat);
            SetMetricBar(
                _disturbanceBar,
                rewilding.IsAvailable
                    ? habitat.Quiet
                    : 100f - parcel.Disturbance);
            _healthBeacon.sharedMaterial = rewilding.IsAvailable
                ? MaterialForEcologyHealth(habitat.HabitatHealth)
                : living.IsAvailable
                    ? MaterialForGeothermalRisk(geothermal.RiskBand)
                    : MaterialForHealth(parcel.HealthBand);

            _scar.SetActive(parcel.HistoricalScars > 0);
            Renderer scarRenderer = _scar.GetComponent<Renderer>();
            if (scarRenderer != null)
            {
                scarRenderer.sharedMaterial = parcel.ScarSeverity > 0
                    ? _palette.Damaged
                    : _palette.Basalt;
            }

            bool crewHere =
                (reopening.CrewTask != FieldCrewTaskKind.None &&
                 string.Equals(
                     reopening.CrewParcelId,
                     ParcelId,
                     System.StringComparison.Ordinal)) ||
                (living.CrewTask != DistrictCrewTaskKind.None &&
                 string.Equals(
                     living.CrewParcelId,
                     ParcelId,
                     System.StringComparison.Ordinal)) ||
                (rewilding.IsCrewBusy &&
                 string.Equals(
                     rewilding.ProjectParcelId,
                     ParcelId,
                     System.StringComparison.Ordinal));
            _crewMarker.SetActive(crewHere);
            if (crewHere)
            {
                Vector3 local = _crewMarker.transform.localPosition;
                local.y = 0.8f + Mathf.Sin(unscaledTime * 4f) * 0.12f;
                _crewMarker.transform.localPosition = local;
            }

            _commitMarker.SetActive(committed);
            if (committed)
            {
                _commitMarker.transform.localRotation =
                    Quaternion.Euler(0f, unscaledTime * 45f, 0f);
            }

            RefreshEcology(rewilding, habitat, unscaledTime);
        }

        private void RefreshEcology(
            RewildingSnapshot rewilding,
            RewildingParcelSnapshot habitat,
            float unscaledTime)
        {
            bool active = rewilding.IsAvailable;
            _ecologyStatus.SetActive(active);
            if (!active)
            {
                _habitatProject.SetActive(false);
                _bisonPresence.SetActive(false);
                _foxPresence.SetActive(false);
                _elkPresence.SetActive(false);
                return;
            }

            if (_ecologyStatusRenderer != null)
            {
                _ecologyStatusRenderer.sharedMaterial =
                    MaterialForEcologyHealth(habitat.HabitatHealth);
            }

            float healthScale =
                Mathf.Lerp(0.65f, 1.15f, habitat.HabitatHealth / 100f);
            _ecologyStatus.transform.localScale =
                new Vector3(healthScale, 0.05f, healthScale);
            _ecologyStatus.transform.localRotation =
                Quaternion.Euler(0f, unscaledTime * 24f, 0f);

            bool projectHere =
                rewilding.ActiveProject != RestorationProjectKind.None &&
                string.Equals(
                    rewilding.ProjectParcelId,
                    ParcelId,
                    System.StringComparison.Ordinal);
            _habitatProject.SetActive(projectHere);
            if (projectHere)
            {
                float pulse =
                    1f + Mathf.Sin(unscaledTime * 5f) * 0.12f;
                _habitatProject.transform.localScale =
                    new Vector3(
                        1.15f * pulse,
                        0.05f,
                        1.15f * pulse);
                _habitatProject.transform.localRotation =
                    Quaternion.Euler(
                        0f,
                        unscaledTime * Mathf.Lerp(
                            45f,
                            110f,
                            rewilding.ProjectProgress),
                        0f);
            }

            RefreshWildlifePresence(
                _bisonPresence,
                rewilding.Wildlife(WildlifeSpecies.Bison)
                    .Territory(ParcelId)
                    .Population,
                unscaledTime,
                0f);
            RefreshWildlifePresence(
                _foxPresence,
                rewilding.Wildlife(WildlifeSpecies.RedFox)
                    .Territory(ParcelId)
                    .Population,
                unscaledTime,
                1.8f);
            RefreshWildlifePresence(
                _elkPresence,
                rewilding.Wildlife(WildlifeSpecies.Elk)
                    .Territory(ParcelId)
                    .Population,
                unscaledTime,
                3.6f);
        }

        private static void RefreshWildlifePresence(
            GameObject marker,
            float population,
            float unscaledTime,
            float phase)
        {
            bool present = population >= 0.15f;
            marker.SetActive(present);
            if (!present)
            {
                return;
            }

            float height = Mathf.Clamp(0.5f + population * 0.12f, 0.55f, 1.35f);
            float breathe =
                1f + Mathf.Sin(unscaledTime * 2.5f + phase) * 0.08f;
            marker.transform.localScale =
                new Vector3(0.42f, height * breathe, 0.42f);
        }

        private Material MaterialForPolicy(ParcelAccessPolicy policy)
        {
            switch (policy)
            {
                case ParcelAccessPolicy.Open:
                    return _palette.SteamStable;
                case ParcelAccessPolicy.Restricted:
                    return _palette.SteamWarm;
                default:
                    return _palette.Damaged;
            }
        }

        private Material MaterialForHealth(ParcelHealthBand band)
        {
            switch (band)
            {
                case ParcelHealthBand.Ready:
                    return _palette.SteamStable;
                case ParcelHealthBand.Recovering:
                    return _palette.Bloom;
                case ParcelHealthBand.AtRisk:
                    return _palette.SteamWarm;
                default:
                    return _palette.Damaged;
            }
        }

        private Material BoundaryMaterial(
            ControlledPublicAccessSnapshot access,
            PublicAccessDistrictSnapshot publicRoute,
            LivingGeothermalSnapshot living,
            GeothermalDistrictSnapshot geothermal,
            bool committed)
        {
            if (access.IsAvailable &&
                publicRoute.LoadBand >= RouteLoadBand.Crowded)
            {
                return MaterialForRouteLoad(publicRoute.LoadBand);
            }

            if (living.IsAvailable &&
                geothermal.RiskBand >= GeothermalRiskBand.High)
            {
                return MaterialForGeothermalRisk(geothermal.RiskBand);
            }

            return committed
                ? _palette.Prismatic
                : _palette.RegionalGrid;
        }

        private Material MaterialForGeothermalRisk(GeothermalRiskBand band)
        {
            switch (band)
            {
                case GeothermalRiskBand.Critical:
                    return _palette.Damaged;
                case GeothermalRiskBand.High:
                    return _palette.SteamWarm;
                case GeothermalRiskBand.Watch:
                    return _palette.Bloom;
                default:
                    return _palette.SteamStable;
            }
        }

        private Material MaterialForEcologyHealth(float health)
        {
            if (health < 35f)
            {
                return _palette.Damaged;
            }

            if (health < 55f)
            {
                return _palette.SteamWarm;
            }

            if (health < 75f)
            {
                return _palette.Bloom;
            }

            return _palette.SteamStable;
        }

        private Material MaterialForRouteLoad(RouteLoadBand band)
        {
            switch (band)
            {
                case RouteLoadBand.Gridlocked:
                    return _palette.Damaged;
                case RouteLoadBand.Crowded:
                    return _palette.SteamCritical;
                case RouteLoadBand.Busy:
                    return _palette.SteamWarm;
                default:
                    return _palette.SteamStable;
            }
        }

        private Material MaterialForPermit(AccessPermitPlan plan)
        {
            switch (plan)
            {
                case AccessPermitPlan.TimedEntry:
                    return _palette.SteamWarm;
                case AccessPermitPlan.ConservationPass:
                    return _palette.Bloom;
                default:
                    return _palette.SteamStable;
            }
        }

        private static void SetMetricBar(Transform bar, float value)
        {
            Vector3 scale = bar.localScale;
            scale.y = Mathf.Lerp(0.15f, 1.8f, Mathf.Clamp01(value / 100f));
            bar.localScale = scale;
            Vector3 position = bar.localPosition;
            position.y = scale.y * 0.5f + 0.12f;
            bar.localPosition = position;
        }
    }

    public sealed class StructureView : MonoBehaviour
    {
        private readonly List<Renderer> _accentRenderers = new List<Renderer>();
        private readonly List<GameObject> _pipeArms = new List<GameObject>();
        private readonly List<GameObject> _visitorWayBranches =
            new List<GameObject>();
        private ArtPalette _palette;
        private Transform _animatedPart;
        private Light _indicator;
        private bool _indicatorConnectionBound = true;
        private Vector3 _animatedPartBaseScale;

        public int StructureId { get; private set; }
        public BuildKind Kind { get; private set; }

        public void Initialize(int structureId, BuildKind kind, ArtPalette palette)
        {
            StructureId = structureId;
            Kind = kind;
            _palette = palette;
        }

        public void AddAccentRenderer(Renderer renderer)
        {
            if (renderer != null)
            {
                _accentRenderers.Add(renderer);
            }
        }

        public void AddPipeArm(GameObject arm)
        {
            if (arm != null)
            {
                _pipeArms.Add(arm);
            }
        }

        public void SetPipeConnections(bool[] connections)
        {
            int count = Mathf.Min(_pipeArms.Count, connections.Length);
            for (int i = 0; i < count; i++)
            {
                _pipeArms[i].SetActive(connections[i]);
            }
        }

        public void AddVisitorWayBranch(GameObject branch)
        {
            if (branch != null)
            {
                _visitorWayBranches.Add(branch);
            }
        }

        public void SetVisitorWayConnections(bool[] connections)
        {
            int count = Mathf.Min(
                _visitorWayBranches.Count,
                connections.Length);
            for (int i = 0; i < count; i++)
            {
                _visitorWayBranches[i].SetActive(connections[i]);
            }
        }

        public void SetInfrastructureOverlayVisible(bool visible)
        {
            if (Kind != BuildKind.Pipe)
            {
                return;
            }

            Renderer[] renderers =
                GetComponentsInChildren<Renderer>(includeInactive: true);
            for (int i = 0; i < renderers.Length; i++)
            {
                renderers[i].enabled = visible;
            }
        }

        public void SetAnimatedPart(Transform animatedPart)
        {
            _animatedPart = animatedPart;
            if (_animatedPart != null)
            {
                _animatedPartBaseScale = _animatedPart.localScale;
            }
        }

        public void CreateIndicator(Vector3 localPosition, bool connectionBound = true)
        {
            GameObject indicator = new GameObject("Status Light");
            indicator.transform.SetParent(transform, false);
            indicator.transform.localPosition = localPosition;
            _indicator = indicator.AddComponent<Light>();
            _indicator.type = LightType.Point;
            _indicator.range = 4.5f;
            _indicator.intensity = 1.4f;
            _indicator.color = new Color(0.1f, 1f, 0.85f);
            _indicatorConnectionBound = connectionBound;
        }

        public void ConfigureCollider(Vector3 size, Vector3 center)
        {
            BoxCollider collider = gameObject.AddComponent<BoxCollider>();
            collider.size = size;
            collider.center = center;
        }

        public void Refresh(StructureState state, PressureBand band, float time)
        {
            bool healthy = state.IsFunctional;
            bool visiblyDamaged = state.Condition < 80f;
            bool requiresActiveState =
                Kind == BuildKind.BisonWhistle ||
                Kind == BuildKind.FoxFlute ||
                Kind == BuildKind.RangerStation ||
                Kind == BuildKind.BloomVent ||
                Kind == BuildKind.VisitorCenter ||
                Kind == BuildKind.RestShelter ||
                Kind == BuildKind.ApexReservoir;
            bool activeStateSatisfied = !requiresActiveState || state.Active;
            bool accentAvailable =
                (!state.IsConduit || state.Connected) &&
                activeStateSatisfied;
            Material accent = visiblyDamaged
                ? _palette.Damaged
                : !accentAvailable
                    ? _palette.Metal
                    : MaterialForBand(band);

            for (int i = 0; i < _accentRenderers.Count; i++)
            {
                _accentRenderers[i].sharedMaterial = accent;
            }

            if (_indicator != null)
            {
                bool indicatorActive = healthy &&
                                       (!_indicatorConnectionBound || state.Connected) &&
                                       activeStateSatisfied;
                _indicator.enabled = indicatorActive;
                if (indicatorActive)
                {
                    _indicator.color =
                        Kind == BuildKind.ViewingPlatform && state.QuietViewing
                            ? new Color(0.8f, 0.35f, 1f)
                            : ColorForBand(band);
                    _indicator.intensity = 1.25f + Mathf.Sin(time * 5f) * 0.25f;
                }
            }

            if (_animatedPart != null)
            {
                bool animated = healthy &&
                                (!state.IsConduit || state.Connected) &&
                                activeStateSatisfied;
                if (animated)
                {
                    if (Kind == BuildKind.PowerHub)
                    {
                        _animatedPart.Rotate(Vector3.up, 90f * Time.unscaledDeltaTime, Space.Self);
                    }
                    else if (Kind == BuildKind.BloomVent)
                    {
                        float growth = 0.45f + state.GrowthProgress / 100f * 0.55f;
                        float pulse = 1f + Mathf.Sin(time * 3f) * 0.035f;
                        _animatedPart.localScale =
                            _animatedPartBaseScale * growth * pulse;
                    }
                    else if (Kind == BuildKind.SiphonTank)
                    {
                        float fill = 0.45f +
                                     state.StoredPressure /
                                     ParkTuning.SiphonCapacity *
                                     0.55f;
                        _animatedPart.localScale =
                            new Vector3(
                                _animatedPartBaseScale.x * fill,
                                _animatedPartBaseScale.y,
                                _animatedPartBaseScale.z);
                    }
                    else if (Kind == BuildKind.ApexReservoir)
                    {
                        _animatedPart.Rotate(
                            new Vector3(0.2f, 1f, 0.15f),
                            48f * Time.unscaledDeltaTime,
                            Space.Self);
                        float charge = 0.55f +
                                       state.GrowthProgress / 100f *
                                       0.45f;
                        _animatedPart.localScale =
                            _animatedPartBaseScale * charge;
                    }
                    else
                    {
                        float pulse = 1f + Mathf.Sin(time * 4f) * 0.08f;
                        _animatedPart.localScale = _animatedPartBaseScale * pulse;
                    }
                }
                else
                {
                    _animatedPart.localScale = _animatedPartBaseScale;
                }
            }
        }

        private Material MaterialForBand(PressureBand band)
        {
            switch (band)
            {
                case PressureBand.Stable:
                    return _palette.SteamStable;
                case PressureBand.Warm:
                    return _palette.SteamWarm;
                case PressureBand.Critical:
                case PressureBand.Imminent:
                    return _palette.SteamCritical;
                default:
                    return _palette.SteamStable;
            }
        }

        private static Color ColorForBand(PressureBand band)
        {
            switch (band)
            {
                case PressureBand.Stable:
                    return new Color(0.05f, 1f, 0.85f);
                case PressureBand.Warm:
                    return new Color(1f, 0.4f, 0.05f);
                default:
                    return new Color(0.85f, 0.1f, 1f);
            }
        }
    }

    public sealed class TouristAgent : MonoBehaviour
    {
        private ParkWorld _world;
        private Vector3[] _route;
        private int _routeIndex;
        private float _spawnDelay;
        private float _platformVisitTimer;
        private float _platformCooldown;
        private float _panicTimer;
        private bool _goingToPlatform;
        private Vector3 _platformTarget;
        private Vector3[] _platformWaypoints;
        private int _platformWaypointIndex;
        private int _variationIndex;
        private float _boredomRate;

        public bool IsCalmAtPlatform => _platformVisitTimer > 0f && _panicTimer <= 0f;
        public bool IsPanicking => _panicTimer > 0f;
        public bool IsCommittedToPlatform => _goingToPlatform || _platformVisitTimer > 0f;
        public bool CanBeginPlatformVisit =>
            _spawnDelay <= 0f &&
            _panicTimer <= 0f &&
            _platformVisitTimer <= 0f &&
            !_goingToPlatform &&
            _platformCooldown <= 0f;
        public float Satisfaction { get; private set; } = 60f;
        public float Boredom { get; private set; } = 20f;
        public string ArchetypeName { get; private set; }

        public bool PrefersAccessPlan(AccessPermitPlan plan)
        {
            switch (_variationIndex % 3)
            {
                case 0:
                    return plan == AccessPermitPlan.OpenAdmission;
                case 1:
                    return plan == AccessPermitPlan.TimedEntry;
                default:
                    return plan == AccessPermitPlan.ConservationPass;
            }
        }

        public void Initialize(ParkWorld world, int index, Vector3[] route)
        {
            _world = world;
            _route = route;
            _routeIndex = 1;
            _spawnDelay = index * 0.65f;
            _variationIndex = index;
            switch (index % 3)
            {
                case 0:
                    ArchetypeName = "Family";
                    _boredomRate = 1.05f;
                    Satisfaction = 64f;
                    break;
                case 1:
                    ArchetypeName = "Photographer";
                    _boredomRate = 1.8f;
                    Satisfaction = 58f;
                    break;
                default:
                    ArchetypeName = "Naturalist";
                    _boredomRate = 1.3f;
                    Satisfaction = 62f;
                    break;
            }
        }

        public void Tick(
            float deltaTime,
            bool hasPlatform,
            Vector3 platformPosition,
            bool admitToPlatform,
            Vector3[] platformWaypoints,
            bool shelterActive,
            AccessPermitPlan permitPlan = AccessPermitPlan.OpenAdmission,
            float routeLoad = 0f,
            float serviceCoverage = 100f)
        {
            if (_spawnDelay > 0f)
            {
                _spawnDelay -= deltaTime;
                return;
            }

            _platformCooldown = Mathf.Max(0f, _platformCooldown - deltaTime);
            Boredom = Mathf.Clamp(
                Boredom + _boredomRate * deltaTime,
                0f,
                100f);
            Satisfaction = Mathf.MoveTowards(
                Satisfaction,
                Boredom >= 85f ? 42f : 60f,
                deltaTime * 0.35f);
            if (shelterActive && !_goingToPlatform)
            {
                Boredom = Mathf.Max(0f, Boredom - deltaTime * 1.35f);
                Satisfaction = Mathf.Min(100f, Satisfaction + deltaTime * 0.18f);
            }

            float crowdTolerance = _variationIndex % 3 == 0
                ? 72f
                : _variationIndex % 3 == 1
                    ? 82f
                    : 48f;
            if (routeLoad > crowdTolerance)
            {
                Satisfaction = Mathf.Max(
                    0f,
                    Satisfaction -
                    (routeLoad - crowdTolerance) * 0.018f * deltaTime);
                Boredom = Mathf.Min(
                    100f,
                    Boredom + 0.45f * deltaTime);
            }

            if (serviceCoverage < 55f && _variationIndex % 3 == 0)
            {
                Satisfaction = Mathf.Max(
                    0f,
                    Satisfaction - 0.7f * deltaTime);
            }
            else if (PrefersAccessPlan(permitPlan))
            {
                Satisfaction = Mathf.Min(
                    100f,
                    Satisfaction + 0.12f * deltaTime);
            }

            if (_panicTimer > 0f)
            {
                _panicTimer -= deltaTime;
                _platformVisitTimer = 0f;
                _goingToPlatform = false;
                MoveToward(_route[0], deltaTime, 2.8f);
                return;
            }

            if (_platformVisitTimer > 0f)
            {
                _platformVisitTimer -= deltaTime;
                Boredom = Mathf.Max(0f, Boredom - deltaTime * 7f);
                Satisfaction = Mathf.Min(100f, Satisfaction + deltaTime * 1.2f);
                transform.Rotate(Vector3.up, 18f * deltaTime, Space.World);
                if (_platformVisitTimer <= 0f)
                {
                    _platformCooldown = 11f;
                    _goingToPlatform = false;
                }

                return;
            }

            if (hasPlatform && admitToPlatform && CanBeginPlatformVisit)
            {
                _goingToPlatform = true;
                _platformTarget = platformPosition + new Vector3(
                    (_variationIndex % 3 - 1) * 0.65f,
                    0f,
                    ((_variationIndex / 3) % 3 - 1) * 0.65f);
                _platformWaypoints = platformWaypoints;
                // Finish the current trail segment before following the beacon line.
                _platformWaypointIndex = -1;
            }

            if (_goingToPlatform)
            {
                Vector3 target = _platformWaypointIndex < 0
                    ? _route[_routeIndex]
                    : _platformWaypoints != null &&
                      _platformWaypointIndex < _platformWaypoints.Length
                        ? _platformWaypoints[_platformWaypointIndex]
                        : _platformTarget;
                if (MoveToward(target, deltaTime, 1.3f))
                {
                    _platformWaypointIndex++;
                    if (_platformWaypoints == null ||
                        _platformWaypointIndex > _platformWaypoints.Length)
                    {
                        _platformVisitTimer = 4.25f;
                    }
                }

                return;
            }

            if (MoveToward(_route[_routeIndex], deltaTime, 1.25f))
            {
                _routeIndex = (_routeIndex + 1) % _route.Length;
            }
        }

        public void Panic(float duration)
        {
            _panicTimer = Mathf.Max(_panicTimer, duration);
            _platformVisitTimer = 0f;
            _goingToPlatform = false;
            Satisfaction = Mathf.Max(0f, Satisfaction - 20f);
            Boredom = Mathf.Min(100f, Boredom + 15f);
        }

        public void LeavePlatformQueue(float cooldown)
        {
            if (!IsCommittedToPlatform)
            {
                return;
            }

            _platformVisitTimer = 0f;
            _goingToPlatform = false;
            _platformWaypoints = null;
            _platformCooldown = Mathf.Max(_platformCooldown, cooldown);
        }

        public void CelebrateView()
        {
            Boredom = Mathf.Max(0f, Boredom - 60f);
            Satisfaction = Mathf.Min(100f, Satisfaction + 18f);
        }

        public TouristSaveState CaptureState()
        {
            return new TouristSaveState
            {
                X = transform.position.x,
                Z = transform.position.z,
                Satisfaction = Satisfaction,
                Boredom = Boredom,
                RouteIndex = _routeIndex,
                SpawnDelay = _spawnDelay,
                PlatformVisitTimer = _platformVisitTimer,
                PlatformCooldown = _platformCooldown,
                PanicTimer = _panicTimer,
                GoingToPlatform = _goingToPlatform,
                PlatformTargetX = _platformTarget.x,
                PlatformTargetZ = _platformTarget.z,
                PlatformWaypointIndex = _platformWaypointIndex
            };
        }

        public void RestoreState(TouristSaveState state)
        {
            if (state == null)
            {
                return;
            }

            transform.position = new Vector3(state.X, 0f, state.Z);
            Satisfaction = Mathf.Clamp(state.Satisfaction, 0f, 100f);
            Boredom = Mathf.Clamp(state.Boredom, 0f, 100f);
            _routeIndex = Mathf.Clamp(state.RouteIndex, 0, _route.Length - 1);
            _spawnDelay = Mathf.Max(0f, state.SpawnDelay);
            _platformVisitTimer = Mathf.Max(0f, state.PlatformVisitTimer);
            _platformCooldown = Mathf.Max(0f, state.PlatformCooldown);
            _panicTimer = Mathf.Max(0f, state.PanicTimer);
            _goingToPlatform =
                state.GoingToPlatform && _platformVisitTimer <= 0f;
            _platformTarget = new Vector3(
                state.PlatformTargetX,
                0f,
                state.PlatformTargetZ);
            _platformWaypointIndex = state.PlatformWaypointIndex;
            _platformWaypoints = null;
        }

        private bool MoveToward(Vector3 target, float deltaTime, float speed)
        {
            Vector3 flatTarget = new Vector3(target.x, 0f, target.z);
            Vector3 delta = flatTarget - transform.position;
            delta.y = 0f;
            float distance = delta.magnitude;
            if (distance <= 0.12f)
            {
                transform.position = flatTarget;
                return true;
            }

            Vector3 direction = delta / distance;
            transform.position += direction * Mathf.Min(distance, speed * deltaTime);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(direction, Vector3.up),
                deltaTime * 7f);
            float bob = Mathf.Sin(Time.unscaledTime * 9f + _variationIndex) * 0.035f;
            transform.position = new Vector3(transform.position.x, bob, transform.position.z);
            return false;
        }
    }

    public sealed class BisonAgent : MonoBehaviour
    {
        private static readonly Vector3[] RoamTargets =
        {
            new Vector3(11f, 0f, 7f),
            new Vector3(15f, 0f, 10f),
            new Vector3(9f, 0f, 12f),
            new Vector3(7f, 0f, 6f),
            new Vector3(14f, 0f, 4f)
        };

        private ParkWorld _world;
        private Transform _body;
        private Transform _shoulder;
        private Transform _head;
        private Vector3 _bodyBaseScale;
        private Vector3 _shoulderBaseScale;
        private Renderer[] _renderers;
        private RepresentativeWildlifeHerd _herd;
        private int _roamIndex;
        private float _fleeTimer;
        private Vector3 _territoryOffset;
        private bool _ecologyAvailable = true;
        private bool _ecologyMigration;

        private static readonly Vector3 DefaultTerritoryCenter =
            new Vector3(11f, 0f, 8f);

        public bool InScenicZone { get; private set; }
        public int RepresentativeMemberCount =>
            _herd == null ? 1 : _herd.VisibleMemberCount;

        public void Initialize(
            ParkWorld world,
            Transform body,
            Transform shoulder,
            Transform head)
        {
            _world = world;
            _body = body;
            _shoulder = shoulder;
            _head = head;
            _bodyBaseScale = body == null ? Vector3.one : body.localScale;
            _shoulderBaseScale =
                shoulder == null ? Vector3.one : shoulder.localScale;
            _herd = GetComponent<RepresentativeWildlifeHerd>();
            _renderers = GetComponentsInChildren<Renderer>(includeInactive: true);
        }

        public void SetRepresentativePopulation(
            float population,
            bool herdAvailable)
        {
            if (_herd != null)
            {
                _herd.SetPopulation(population, herdAvailable);
            }
        }

        public void SetRepresentativeCount(int count)
        {
            _herd?.SetVisibleCount(count);
        }

        public void SetEcologyTerritory(
            Vector3 center,
            bool available,
            bool migrating)
        {
            _territoryOffset =
                new Vector3(
                    center.x - DefaultTerritoryCenter.x,
                    0f,
                    center.z - DefaultTerritoryCenter.z);
            _ecologyMigration = migrating;
            if (_ecologyAvailable == available)
            {
                return;
            }

            _ecologyAvailable = available;
            for (int i = 0; i < _renderers.Length; i++)
            {
                _renderers[i].enabled = available;
            }
        }

        public void Tick(
            float deltaTime,
            bool whistleActive,
            bool hasPlatform,
            Vector3 platformPosition)
        {
            if (!_ecologyAvailable)
            {
                InScenicZone = false;
                return;
            }

            Vector3 target;
            float speed;

            if (_fleeTimer > 0f)
            {
                _fleeTimer -= deltaTime;
                target = new Vector3(22f, 0f, 17f) + _territoryOffset;
                speed = 3.1f;
                InScenicZone = false;
            }
            else if (whistleActive && hasPlatform)
            {
                target = platformPosition + new Vector3(2.1f, 0f, 1.2f);
                speed = 1.4f;
                InScenicZone = Vector3.Distance(
                    new Vector3(transform.position.x, 0f, transform.position.z),
                    new Vector3(platformPosition.x, 0f, platformPosition.z)) <= 5.2f;
            }
            else
            {
                target = RoamTargets[_roamIndex] + _territoryOffset;
                speed = 0.72f;
                InScenicZone = false;
            }

            if (_ecologyMigration)
            {
                speed *= 1.5f;
            }

            if (MoveToward(target, deltaTime, speed) && _fleeTimer <= 0f && !whistleActive)
            {
                _roamIndex = (_roamIndex + 1) % RoamTargets.Length;
            }

            float breathing = 1f + Mathf.Sin(Time.unscaledTime * 2.1f) * 0.025f;
            _body.localScale = new Vector3(
                _bodyBaseScale.x,
                _bodyBaseScale.y * breathing,
                _bodyBaseScale.z);
            _shoulder.localScale = new Vector3(
                _shoulderBaseScale.x,
                _shoulderBaseScale.y * breathing,
                _shoulderBaseScale.z);
            _head.localRotation = Quaternion.Euler(
                Mathf.Sin(Time.unscaledTime * 1.6f) * 5f,
                0f,
                0f);
        }

        public void Flee(float duration)
        {
            _fleeTimer = Mathf.Max(_fleeTimer, duration);
            InScenicZone = false;
        }

        public void RestorePosition(float x, float z)
        {
            transform.position = new Vector3(x, 0f, z);
        }

        private bool MoveToward(Vector3 target, float deltaTime, float speed)
        {
            Vector3 delta = target - transform.position;
            delta.y = 0f;
            float distance = delta.magnitude;
            if (distance <= 0.15f)
            {
                return true;
            }

            Vector3 direction = delta / distance;
            transform.position += direction * Mathf.Min(distance, speed * deltaTime);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(direction, Vector3.up),
                deltaTime * 4f);
            return false;
        }
    }

    public sealed class WildlifeAgent : MonoBehaviour
    {
        private ParkWorld _world;
        private WildlifeSpecies _species;
        private Vector3[] _roamTargets;
        private Renderer[] _renderers;
        private RepresentativeWildlifeHerd _herd;
        private int _roamIndex;
        private float _fleeTimer;
        private float _phase;
        private Vector3 _defaultTerritoryCenter;
        private Vector3 _territoryOffset;
        private bool _ecologyMigration;

        public WildlifeSpecies Species => _species;
        public bool InScenicZone { get; private set; }
        public bool IsAvailable { get; private set; }
        public int RepresentativeMemberCount =>
            _herd == null ? (IsAvailable ? 1 : 0) : _herd.VisibleMemberCount;

        public void Initialize(
            ParkWorld world,
            WildlifeSpecies species,
            Vector3[] roamTargets)
        {
            _world = world;
            _species = species;
            _roamTargets = roamTargets;
            _herd = GetComponent<RepresentativeWildlifeHerd>();
            _renderers = GetComponentsInChildren<Renderer>(includeInactive: true);
            _phase = species == WildlifeSpecies.RedFox ? 1.7f : 4.2f;
            int homeTargetCount = Mathf.Max(1, roamTargets.Length - 1);
            for (int i = 0; i < homeTargetCount; i++)
            {
                _defaultTerritoryCenter += roamTargets[i];
            }

            _defaultTerritoryCenter /= homeTargetCount;
            for (int i = 0; i < _renderers.Length; i++)
            {
                _renderers[i].enabled = false;
            }
        }

        public void SetRepresentativePopulation(
            float population,
            bool herdAvailable)
        {
            if (_herd != null)
            {
                _herd.SetPopulation(population, herdAvailable);
            }
        }

        public void SetEcologyTerritory(
            Vector3 center,
            bool migrating)
        {
            _territoryOffset =
                new Vector3(
                    center.x - _defaultTerritoryCenter.x,
                    0f,
                    center.z - _defaultTerritoryCenter.z);
            _ecologyMigration = migrating;
        }

        public void Tick(
            float deltaTime,
            bool available,
            bool attracted,
            bool hasPlatform,
            Vector3 platformPosition,
            bool migrationActive)
        {
            SetAvailable(available);
            if (!available || deltaTime <= 0f)
            {
                InScenicZone = false;
                return;
            }

            Vector3 target;
            float speed;
            if (_fleeTimer > 0f)
            {
                _fleeTimer -= deltaTime;
                target =
                    _roamTargets[_roamTargets.Length - 1] +
                    _territoryOffset;
                speed = _species == WildlifeSpecies.RedFox ? 3.5f : 3f;
                InScenicZone = false;
            }
            else if (attracted && hasPlatform)
            {
                Vector3 offset = _species == WildlifeSpecies.RedFox
                    ? new Vector3(-2.2f, 0f, 1.4f)
                    : new Vector3(2.8f, 0f, -1.8f);
                target = platformPosition + offset;
                speed = _species == WildlifeSpecies.RedFox ? 1.9f : 1.25f;
                InScenicZone = Vector3.Distance(
                    new Vector3(transform.position.x, 0f, transform.position.z),
                    new Vector3(platformPosition.x, 0f, platformPosition.z)) <=
                    (_species == WildlifeSpecies.RedFox ? 4f : 5.2f);
            }
            else
            {
                target = _roamTargets[_roamIndex] + _territoryOffset;
                speed = _species == WildlifeSpecies.RedFox ? 1.05f : 0.78f;
                InScenicZone = false;
            }

            if (migrationActive || _ecologyMigration)
            {
                speed *= 1.5f;
            }

            if (MoveToward(target, deltaTime, speed) &&
                _fleeTimer <= 0f &&
                !attracted)
            {
                _roamIndex = (_roamIndex + 1) % _roamTargets.Length;
            }

            float breathe = 1f + Mathf.Sin(Time.unscaledTime * 2.4f + _phase) * 0.025f;
            transform.localScale = new Vector3(1f, breathe, 1f);
        }

        public void Flee(float duration)
        {
            _fleeTimer = Mathf.Max(_fleeTimer, duration);
            InScenicZone = false;
        }

        public void RestorePosition(float x, float z)
        {
            transform.position = new Vector3(x, 0f, z);
        }

        private void SetAvailable(bool available)
        {
            if (IsAvailable == available)
            {
                return;
            }

            IsAvailable = available;
            for (int i = 0; i < _renderers.Length; i++)
            {
                _renderers[i].enabled = available;
            }
        }

        private bool MoveToward(Vector3 target, float deltaTime, float speed)
        {
            Vector3 delta = target - transform.position;
            delta.y = 0f;
            float distance = delta.magnitude;
            if (distance <= 0.12f)
            {
                return true;
            }

            Vector3 direction = delta / distance;
            transform.position += direction * Mathf.Min(distance, speed * deltaTime);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(direction, Vector3.up),
                deltaTime * 6f);
            return false;
        }
    }

    public sealed class GeyserView : MonoBehaviour
    {
        private Renderer _poolRenderer;
        private ParticleSystem _particles;
        private ArtPalette _palette;

        public void SetPoolRenderer(Renderer poolRenderer)
        {
            _poolRenderer = poolRenderer;
        }

        public void SetParticles(ParticleSystem particles)
        {
            _particles = particles;
        }

        public void Initialize(ArtPalette palette)
        {
            _palette = palette;
        }

        public void Refresh(float pressure, PressureBand band)
        {
            if (_poolRenderer != null)
            {
                switch (band)
                {
                    case PressureBand.Stable:
                        _poolRenderer.sharedMaterial = _palette.Water;
                        break;
                    case PressureBand.Warm:
                        _poolRenderer.sharedMaterial = _palette.SteamWarm;
                        break;
                    default:
                        _poolRenderer.sharedMaterial = _palette.SteamCritical;
                        break;
                }
            }

            if (_particles != null)
            {
                ParticleSystem.EmissionModule emission = _particles.emission;
                emission.rateOverTime = 3f + pressure * 0.13f;
                ParticleSystem.MainModule main = _particles.main;
                main.startSpeed = 1.4f + pressure * 0.045f;
                main.startSize = 0.32f + pressure * 0.003f;
                main.startColor = band == PressureBand.Stable
                    ? new Color(0.65f, 1f, 1f, 0.85f)
                    : band == PressureBand.Warm
                        ? new Color(1f, 0.55f, 0.15f, 0.9f)
                        : new Color(0.9f, 0.2f, 1f, 0.95f);
            }
        }

        public void Burst()
        {
            _particles?.Emit(90);
        }
    }

    public sealed class KioskView : MonoBehaviour
    {
        private Renderer _sign;
        private ArtPalette _palette;
        private Vector3 _baseScale;

        public void Initialize(Renderer sign, ArtPalette palette)
        {
            _sign = sign;
            _palette = palette;
            _baseScale = sign.transform.localScale;
        }

        public void Refresh(bool powered)
        {
            if (_sign == null)
            {
                return;
            }

            _sign.sharedMaterial = powered ? _palette.SteamStable : _palette.Metal;
            float pulse = powered ? 1f + Mathf.Sin(Time.unscaledTime * 4f) * 0.04f : 1f;
            _sign.transform.localScale = _baseScale * pulse;
        }
    }
}

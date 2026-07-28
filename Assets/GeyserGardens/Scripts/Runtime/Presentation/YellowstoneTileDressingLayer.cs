using System;
using System.Collections.Generic;
using GeyserGardens.Core;
using GeyserGardens.Runtime;
using UnityEngine;

namespace GeyserGardens.Presentation
{
    public enum YellowstoneTilePresentationState
    {
        Natural,
        Restoring,
        Built,
        Damaged
    }

    public enum YellowstoneBuiltTileKind
    {
        None,
        RangerFieldStation,
        ScreenedTrailhead,
        QuietViewingShelter,
        InfrastructureFootprint
    }

    [DisallowMultipleComponent]
    public sealed class YellowstoneTileDressingLayer : MonoBehaviour
    {
        private const string ResourceRoot = "YellowstoneTileArt/";
        private const float LocalOrthographicThreshold = 56f;
        private const float AtlasOrthographicThreshold = 110f;
        private const float LocalDetailRadius = 86f;
        private const float TravelDetailRadius = 118f;
        private const float StreamingRefreshInterval = 0.15f;
        private const float StreamingFocusThreshold = 8f;
        private const float ForestSampleSpacing = 6.8f;
        private const float ForestSampleJitter = 2.15f;

        private sealed class TilePresentation
        {
            public YellowstoneWorldTile Tile;
            public bool NaturalSelected;
            public YellowstoneTilePresentationState State;
            public YellowstoneBuiltTileKind BuiltKind;
            public GameObject Instance;
            public bool UsesAuthoredModel;
            public string ActiveAssetName;
        }

        private sealed class ForestMeshPart
        {
            public Mesh Mesh;
            public int SubMeshIndex;
            public Material Material;
            public Matrix4x4 LocalMatrix;
        }

        private sealed class ForestSource
        {
            public readonly List<ForestMeshPart> Parts =
                new List<ForestMeshPart>();

            public bool IsValid => Parts.Count > 0;
        }

        private readonly Dictionary<YellowstoneHexCoordinate, TilePresentation>
            _tiles =
                new Dictionary<YellowstoneHexCoordinate, TilePresentation>();
        private readonly Dictionary<string, GameObject> _authored =
            new Dictionary<string, GameObject>(StringComparer.Ordinal);
        private readonly Dictionary<string, Stack<GameObject>> _naturalPool =
            new Dictionary<string, Stack<GameObject>>(StringComparer.Ordinal);
        private readonly List<GameObject> _forestBatches =
            new List<GameObject>();
        private readonly List<Mesh> _forestMeshes = new List<Mesh>();

        private ArtPalette _palette;
        private Camera _camera;
        private IsometricCameraController _cameraController;
        private GameObject _forestRoot;
        private ForestSource _matureForestSource;
        private ForestSource _youngForestSource;
        private ForestSource _weatheredForestSource;
        private bool _hasCohesiveForestSource;
        private bool _forestDirty;
        private Vector2 _streamingFocus;
        private float _streamingRadius;
        private Vector2 _lastStreamingFocus =
            new Vector2(float.PositiveInfinity, float.PositiveInfinity);
        private int _lastStreamingBand = -1;
        private float _nextStreamingRefreshAt;

        public int NaturalDressingCount { get; private set; }
        public int BuiltDressingCount { get; private set; }
        public int AuthoredInstanceCount { get; private set; }
        public int NaturalCandidateCount { get; private set; }
        public int PooledNaturalCount { get; private set; }
        public int StreamingRefreshCount { get; private set; }
        public int CohesiveForestTreeCount { get; private set; }
        public int CohesiveForestTileCount { get; private set; }
        public int CohesiveForestBatchCount { get; private set; }

        public static YellowstoneTileDressingLayer Create(
            Transform parent,
            ArtPalette palette)
        {
            GameObject root = new GameObject("Yellowstone Tile Dressing");
            root.transform.SetParent(parent, false);
            YellowstoneTileDressingLayer layer =
                root.AddComponent<YellowstoneTileDressingLayer>();
            layer.Build(palette);
            return layer;
        }

        public void BindCamera(Camera targetCamera)
        {
            _camera = targetCamera;
            _cameraController =
                _camera != null
                    ? _camera.GetComponent<IsometricCameraController>()
                    : null;
            _lastStreamingBand = -1;
            _lastStreamingFocus =
                new Vector2(float.PositiveInfinity, float.PositiveInfinity);
            RefreshStreaming(force: true);
            RefreshCohesiveForest(force: true);
        }

        public bool SetTileState(
            YellowstoneHexCoordinate coordinate,
            YellowstoneTilePresentationState state,
            YellowstoneBuiltTileKind builtKind =
                YellowstoneBuiltTileKind.None)
        {
            if (!_tiles.TryGetValue(
                    coordinate,
                    out TilePresentation presentation))
            {
                return false;
            }

            YellowstoneBuiltTileKind normalizedKind =
                state == YellowstoneTilePresentationState.Built
                    ? builtKind
                    : YellowstoneBuiltTileKind.None;
            if (presentation.State == state &&
                presentation.BuiltKind == normalizedKind)
            {
                return true;
            }

            ApplyState(presentation, state, builtKind);
            RefreshStreaming(force: true);
            return true;
        }

        public bool SetTileStateAtWorld(
            Vector3 worldPosition,
            YellowstoneTilePresentationState state,
            YellowstoneBuiltTileKind builtKind =
                YellowstoneBuiltTileKind.None)
        {
            return SetTileState(
                NearestCoordinate(new Vector2(worldPosition.x, worldPosition.z)),
                state,
                builtKind);
        }

        public bool TryGetTileState(
            YellowstoneHexCoordinate coordinate,
            out YellowstoneTilePresentationState state,
            out YellowstoneBuiltTileKind builtKind)
        {
            if (_tiles.TryGetValue(
                    coordinate,
                    out TilePresentation presentation))
            {
                state = presentation.State;
                builtKind = presentation.BuiltKind;
                return true;
            }

            state = YellowstoneTilePresentationState.Natural;
            builtKind = YellowstoneBuiltTileKind.None;
            return false;
        }

        public YellowstoneHexCoordinate NearestCoordinate(Vector2 worldPoint)
        {
            YellowstoneHexCoordinate closest = default;
            float closestDistance = float.MaxValue;
            foreach (
                KeyValuePair<YellowstoneHexCoordinate, TilePresentation> pair
                in _tiles)
            {
                float distance =
                    (pair.Value.Tile.WorldCenter - worldPoint).sqrMagnitude;
                if (distance >= closestDistance)
                {
                    continue;
                }

                closestDistance = distance;
                closest = pair.Key;
            }

            return closest;
        }

        private void LateUpdate()
        {
            RefreshStreaming(force: false);
            RefreshCohesiveForest(force: false);
        }

        private void Build(ArtPalette palette)
        {
            _palette = palette;
            LoadAuthoredModels();
            LoadCohesiveForestSources();
            IReadOnlyList<YellowstoneWorldTile> worldTiles =
                YellowstoneContinuousMap.Tiles;
            for (int i = 0; i < worldTiles.Count; i++)
            {
                YellowstoneWorldTile tile = worldTiles[i];
                if (tile.Biome == YellowstoneTileBiome.Lake)
                {
                    continue;
                }

                TilePresentation presentation = new TilePresentation
                {
                    Tile = tile,
                    NaturalSelected = true,
                    State = YellowstoneTilePresentationState.Natural,
                    BuiltKind = YellowstoneBuiltTileKind.None
                };
                _tiles.Add(tile.Coordinate, presentation);
                if (presentation.NaturalSelected)
                {
                    NaturalCandidateCount++;
                }
            }

            ApplyLandmark(
                "mammoth",
                YellowstoneBuiltTileKind.RangerFieldStation);
            ApplyLandmark(
                "lamar-valley",
                YellowstoneBuiltTileKind.ScreenedTrailhead);
            ApplyLandmark(
                "hayden-valley",
                YellowstoneBuiltTileKind.QuietViewingShelter);
            RefreshStreaming(force: true);
        }

        private void LoadAuthoredModels()
        {
            LoadAuthored("Tile_MeadowNatural");
            LoadAuthored("Tile_PineGroveNatural");
            LoadAuthored("Tile_ThermalNatural");
            LoadAuthored("Tile_RangerFieldStation");
            LoadAuthored("Tile_ScreenedTrailhead");
            LoadAuthored("Tile_QuietViewingShelter");
        }

        private void LoadAuthored(string assetName)
        {
            GameObject model =
                Resources.Load<GameObject>($"{ResourceRoot}{assetName}");
            if (model != null)
            {
                _authored.Add(assetName, model);
            }
        }

        private void LoadCohesiveForestSources()
        {
            _forestRoot = new GameObject("Cohesive Forest Canopy");
            _forestRoot.transform.SetParent(transform, false);
            _matureForestSource = LoadForestSource(
                "FirstMeadowArt/LodgepolePine_Mature_Optimized_Prefab");
            _youngForestSource = LoadForestSource(
                "FirstMeadowArt/LodgepolePine_Young_Prefab");
            _weatheredForestSource = LoadForestSource(
                "FirstMeadowArt/LodgepolePine_WindScoured_Prefab");
            _hasCohesiveForestSource =
                _matureForestSource != null &&
                _matureForestSource.IsValid;
            if (!_hasCohesiveForestSource)
            {
                return;
            }

            if (_youngForestSource == null ||
                !_youngForestSource.IsValid)
            {
                _youngForestSource = _matureForestSource;
            }

            if (_weatheredForestSource == null ||
                !_weatheredForestSource.IsValid)
            {
                _weatheredForestSource = _matureForestSource;
            }

            _forestDirty = true;
        }

        private ForestSource LoadForestSource(string resourcePath)
        {
            GameObject prefab = Resources.Load<GameObject>(resourcePath);
            if (prefab == null)
            {
                return null;
            }

            ForestSource source = new ForestSource();
            MeshFilter[] filters =
                prefab.GetComponentsInChildren<MeshFilter>(true);
            for (int filterIndex = 0;
                 filterIndex < filters.Length;
                 filterIndex++)
            {
                MeshFilter filter = filters[filterIndex];
                Mesh mesh = filter.sharedMesh;
                MeshRenderer renderer =
                    filter.GetComponent<MeshRenderer>();
                if (mesh == null ||
                    !mesh.isReadable ||
                    renderer == null)
                {
                    continue;
                }

                Material[] materials = renderer.sharedMaterials;
                Matrix4x4 localMatrix =
                    RelativeMatrix(filter.transform, prefab.transform);
                for (int subMeshIndex = 0;
                     subMeshIndex < mesh.subMeshCount;
                     subMeshIndex++)
                {
                    Material material =
                        materials.Length > 0
                            ? materials[
                                Mathf.Min(
                                    subMeshIndex,
                                    materials.Length - 1)]
                            : _palette.Pine;
                    source.Parts.Add(
                        new ForestMeshPart
                        {
                            Mesh = mesh,
                            SubMeshIndex = subMeshIndex,
                            Material = material != null
                                ? material
                                : _palette.Pine,
                            LocalMatrix = localMatrix
                        });
                }
            }

            return source;
        }

        private void ApplyLandmark(
            string regionId,
            YellowstoneBuiltTileKind builtKind)
        {
            TilePresentation closest = null;
            Vector3 regionPosition = default;
            IReadOnlyList<YellowstoneRegionDefinition> regions =
                YellowstoneWorldLayout.Regions;
            for (int i = 0; i < regions.Count; i++)
            {
                if (!string.Equals(
                        regions[i].Id,
                        regionId,
                        StringComparison.Ordinal))
                {
                    continue;
                }

                regionPosition = regions[i].WorldPosition;
                break;
            }

            float closestDistance = float.MaxValue;
            foreach (TilePresentation presentation in _tiles.Values)
            {
                if (!string.Equals(
                        presentation.Tile.RegionId,
                        regionId,
                        StringComparison.Ordinal))
                {
                    continue;
                }

                Vector2 center = presentation.Tile.WorldCenter;
                float distance =
                    (center - new Vector2(
                        regionPosition.x,
                        regionPosition.z)).sqrMagnitude;
                if (distance >= closestDistance)
                {
                    continue;
                }

                closestDistance = distance;
                closest = presentation;
            }

            if (closest != null)
            {
                ApplyState(
                    closest,
                    YellowstoneTilePresentationState.Built,
                    builtKind);
            }
        }

        private void ApplyState(
            TilePresentation presentation,
            YellowstoneTilePresentationState state,
            YellowstoneBuiltTileKind builtKind)
        {
            if (presentation.Instance != null)
            {
                ReleaseInstance(presentation);
            }

            presentation.State = state;
            presentation.BuiltKind =
                state == YellowstoneTilePresentationState.Built
                    ? builtKind
                    : YellowstoneBuiltTileKind.None;
            presentation.ActiveAssetName = string.Empty;
            if (YellowstoneContinuousMap.LandscapeFeatureFor(
                    presentation.Tile.Biome) ==
                YellowstoneLandscapeFeature.Woodland)
            {
                _forestDirty = true;
            }

            if (state == YellowstoneTilePresentationState.Built)
            {
                EnsureInstance(presentation);
            }
        }

        private void EnsureInstance(TilePresentation presentation)
        {
            if (presentation.Instance != null)
            {
                return;
            }

            string assetName = AssetName(presentation);
            if (string.IsNullOrEmpty(assetName))
            {
                return;
            }

            GameObject instance = null;
            bool pooledNatural =
                presentation.State != YellowstoneTilePresentationState.Built &&
                TryTakePooled(assetName, out instance);
            if (pooledNatural)
            {
                presentation.UsesAuthoredModel =
                    _authored.ContainsKey(assetName);
            }
            else if (_authored.TryGetValue(
                         assetName,
                         out GameObject authored))
            {
                instance = Instantiate(authored, transform, false);
                presentation.UsesAuthoredModel = true;
            }
            else
            {
                instance = BuildFallback(assetName);
                presentation.UsesAuthoredModel = false;
            }

            instance.SetActive(true);
            YellowstoneWorldTile tile = presentation.Tile;
            instance.name =
                $"{assetName} [{tile.Coordinate.Q},{tile.Coordinate.R}]";
            instance.transform.localPosition =
                new Vector3(
                    tile.WorldCenter.x,
                    YellowstoneContinuousMap.SurfaceHeight(tile.WorldCenter) +
                    0.045f,
                    tile.WorldCenter.y);
            int hash = StableHash(tile.Coordinate);
            instance.transform.localRotation =
                Quaternion.Euler(0f, Mathf.Abs(hash % 6) * 60f, 0f);
            float naturalScale =
                0.88f + Mathf.Abs((hash / 7) % 15) * 0.01f;
            float stateScale =
                presentation.State ==
                YellowstoneTilePresentationState.Restoring
                    ? 0.92f
                    : presentation.State ==
                      YellowstoneTilePresentationState.Damaged
                        ? 0.84f
                        : 1f;
            instance.transform.localScale =
                Vector3.one * naturalScale * stateScale;
            if (presentation.State == YellowstoneTilePresentationState.Built)
            {
                MarkStatic(instance.transform);
            }

            presentation.Instance = instance;
            presentation.ActiveAssetName = assetName;
            if (presentation.UsesAuthoredModel)
            {
                AuthoredInstanceCount++;
            }

            if (presentation.State != YellowstoneTilePresentationState.Built)
            {
                NaturalDressingCount++;
            }
            else
            {
                BuiltDressingCount++;
            }
        }

        private void ReleaseInstance(TilePresentation presentation)
        {
            if (presentation.Instance == null)
            {
                return;
            }

            if (presentation.UsesAuthoredModel)
            {
                AuthoredInstanceCount--;
            }

            if (presentation.State == YellowstoneTilePresentationState.Built)
            {
                BuiltDressingCount--;
                Destroy(presentation.Instance);
            }
            else
            {
                NaturalDressingCount--;
                string assetName = presentation.ActiveAssetName;
                presentation.Instance.SetActive(false);
                if (!_naturalPool.TryGetValue(
                        assetName,
                        out Stack<GameObject> pool))
                {
                    pool = new Stack<GameObject>();
                    _naturalPool.Add(assetName, pool);
                }

                pool.Push(presentation.Instance);
                PooledNaturalCount++;
            }

            presentation.Instance = null;
            presentation.ActiveAssetName = string.Empty;
        }

        private bool TryTakePooled(
            string assetName,
            out GameObject instance)
        {
            instance = null;
            if (!_naturalPool.TryGetValue(
                    assetName,
                    out Stack<GameObject> pool))
            {
                return false;
            }

            while (pool.Count > 0)
            {
                instance = pool.Pop();
                PooledNaturalCount--;
                if (instance != null)
                {
                    return true;
                }
            }

            return false;
        }

        private string AssetName(TilePresentation presentation)
        {
            if (presentation.State ==
                YellowstoneTilePresentationState.Built)
            {
                switch (presentation.BuiltKind)
                {
                    case YellowstoneBuiltTileKind.RangerFieldStation:
                        return "Tile_RangerFieldStation";
                    case YellowstoneBuiltTileKind.ScreenedTrailhead:
                        return "Tile_ScreenedTrailhead";
                    case YellowstoneBuiltTileKind.QuietViewingShelter:
                        return "Tile_QuietViewingShelter";
                    case YellowstoneBuiltTileKind.InfrastructureFootprint:
                        return "Tile_InfrastructureFootprint";
                    default:
                        return string.Empty;
                }
            }

            switch (presentation.Tile.Biome)
            {
                case YellowstoneTileBiome.Forest:
                case YellowstoneTileBiome.Highlands:
                    return _hasCohesiveForestSource
                        ? string.Empty
                        : "Tile_PineGroveNatural";
                case YellowstoneTileBiome.Thermal:
                    return IsClusterCentroidAnchor(presentation)
                        ? "Tile_ThermalNatural"
                        : string.Empty;
                case YellowstoneTileBiome.Meadow:
                case YellowstoneTileBiome.Canyon:
                    return "Tile_MeadowNatural";
                default:
                    return string.Empty;
            }
        }

        private static bool IsClusterCentroidAnchor(
            TilePresentation presentation)
        {
            if (!YellowstoneContinuousMap.TryGetLandscapeCluster(
                    presentation.Tile.Coordinate,
                    out YellowstoneLandscapeCluster cluster))
            {
                return true;
            }

            Vector2 centroid = Vector2.zero;
            int validCoordinates = 0;
            for (int i = 0; i < cluster.Coordinates.Count; i++)
            {
                if (!YellowstoneContinuousMap.TryGetTile(
                        cluster.Coordinates[i],
                        out YellowstoneWorldTile tile))
                {
                    continue;
                }

                centroid += tile.WorldCenter;
                validCoordinates++;
            }

            if (validCoordinates == 0)
            {
                return true;
            }

            centroid /= validCoordinates;
            YellowstoneHexCoordinate closest =
                presentation.Tile.Coordinate;
            float closestDistance = float.MaxValue;
            for (int i = 0; i < cluster.Coordinates.Count; i++)
            {
                YellowstoneHexCoordinate coordinate =
                    cluster.Coordinates[i];
                if (!YellowstoneContinuousMap.TryGetTile(
                        coordinate,
                        out YellowstoneWorldTile tile))
                {
                    continue;
                }

                float distance =
                    (tile.WorldCenter - centroid).sqrMagnitude;
                if (distance >= closestDistance)
                {
                    continue;
                }

                closest = coordinate;
                closestDistance = distance;
            }

            return closest.Equals(presentation.Tile.Coordinate);
        }

        private GameObject BuildFallback(string assetName)
        {
            GameObject root = new GameObject($"{assetName} Fallback");
            root.transform.SetParent(transform, false);
            PrimitiveType primitive =
                assetName == "Tile_PineGroveNatural"
                    ? PrimitiveType.Cylinder
                    : PrimitiveType.Cube;
            GameObject body = GameObject.CreatePrimitive(primitive);
            body.name = "Palette-driven fallback";
            body.transform.SetParent(root.transform, false);
            body.transform.localPosition =
                assetName == "Tile_PineGroveNatural"
                    ? new Vector3(0f, 1.25f, 0f)
                    : new Vector3(0f, 0.22f, 0f);
            body.transform.localScale =
                assetName == "Tile_PineGroveNatural"
                    ? new Vector3(2f, 2.5f, 2f)
                    : assetName == "Tile_InfrastructureFootprint"
                        ? new Vector3(7.6f, 0.18f, 6.4f)
                        : new Vector3(4.2f, 0.36f, 3.4f);
            body.GetComponent<Renderer>().sharedMaterial =
                assetName == "Tile_InfrastructureFootprint"
                    ? _palette.Path
                    : assetName == "Tile_ThermalNatural"
                    ? _palette.RegionalThermal
                    : assetName == "Tile_PineGroveNatural"
                        ? _palette.RegionalForest
                        : _palette.RegionalMeadow;
            Collider collider = body.GetComponent<Collider>();
            if (collider != null)
            {
                Destroy(collider);
            }

            return root;
        }

        private void RefreshStreaming(bool force)
        {
            if (_camera == null)
            {
                _camera = Camera.main;
            }

            if (_camera == null)
            {
                return;
            }

            if (_cameraController == null)
            {
                _cameraController =
                    _camera.GetComponent<IsometricCameraController>();
            }

            float viewSize = _camera.orthographic
                ? _camera.orthographicSize
                : 20f;
            int band = viewSize >= AtlasOrthographicThreshold
                ? 2
                : viewSize >= LocalOrthographicThreshold
                    ? 1
                    : 0;
            Vector3 focus3 = _cameraController != null
                ? _cameraController.WorldFocus
                : GroundFocus(_camera);
            Vector2 focus = new Vector2(focus3.x, focus3.z);
            float focusDelta =
                (focus - _lastStreamingFocus).sqrMagnitude;
            if (!force &&
                band == _lastStreamingBand &&
                focusDelta <
                StreamingFocusThreshold * StreamingFocusThreshold)
            {
                return;
            }

            if (!force &&
                Time.unscaledTime < _nextStreamingRefreshAt)
            {
                return;
            }

            _lastStreamingBand = band;
            _lastStreamingFocus = focus;
            _nextStreamingRefreshAt =
                Time.unscaledTime + StreamingRefreshInterval;
            StreamingRefreshCount++;
            float radius = band == 0
                ? LocalDetailRadius
                : band == 1
                    ? TravelDetailRadius
                    : 0f;
            if ((_streamingFocus - focus).sqrMagnitude > 0.001f ||
                !Mathf.Approximately(_streamingRadius, radius))
            {
                _streamingFocus = focus;
                _streamingRadius = radius;
                _forestDirty = true;
            }

            float radiusSquared = radius * radius;
            foreach (TilePresentation presentation in _tiles.Values)
            {
                if (presentation.State ==
                    YellowstoneTilePresentationState.Built)
                {
                    EnsureInstance(presentation);
                    continue;
                }

                bool hasNaturalPresentation =
                    presentation.NaturalSelected ||
                    presentation.State !=
                    YellowstoneTilePresentationState.Natural;
                bool visible =
                    hasNaturalPresentation &&
                    radius > 0f &&
                    (presentation.Tile.WorldCenter - focus).sqrMagnitude <=
                    radiusSquared;
                if (visible)
                {
                    EnsureInstance(presentation);
                }
                else if (presentation.Instance != null)
                {
                    ReleaseInstance(presentation);
                }
            }
        }

        private void RefreshCohesiveForest(bool force)
        {
            if (!_hasCohesiveForestSource ||
                (!force && !_forestDirty))
            {
                return;
            }

            _forestDirty = false;
            ClearForestBatches();
            if (_streamingRadius <= 0f)
            {
                return;
            }

            Dictionary<Material, List<CombineInstance>> materialParts =
                new Dictionary<Material, List<CombineInstance>>();
            HashSet<YellowstoneHexCoordinate> occupiedTiles =
                new HashSet<YellowstoneHexCoordinate>();
            float radiusSquared = _streamingRadius * _streamingRadius;
            int minimumX = Mathf.FloorToInt(
                (_streamingFocus.x - _streamingRadius) /
                ForestSampleSpacing);
            int maximumX = Mathf.CeilToInt(
                (_streamingFocus.x + _streamingRadius) /
                ForestSampleSpacing);
            int minimumZ = Mathf.FloorToInt(
                (_streamingFocus.y - _streamingRadius) /
                ForestSampleSpacing);
            int maximumZ = Mathf.CeilToInt(
                (_streamingFocus.y + _streamingRadius) /
                ForestSampleSpacing);
            for (int gridX = minimumX; gridX <= maximumX; gridX++)
            {
                for (int gridZ = minimumZ; gridZ <= maximumZ; gridZ++)
                {
                    Vector2 point = new Vector2(
                        gridX * ForestSampleSpacing +
                        (Sample01(gridX, gridZ, 1) - 0.5f) *
                        ForestSampleJitter * 2f,
                        gridZ * ForestSampleSpacing +
                        (Sample01(gridX, gridZ, 2) - 0.5f) *
                        ForestSampleJitter * 2f);
                    if ((point - _streamingFocus).sqrMagnitude >
                        radiusSquared)
                    {
                        continue;
                    }

                    YellowstoneHexCoordinate coordinate =
                        YellowstoneContinuousMap.WorldToHex(point);
                    if (!_tiles.TryGetValue(
                            coordinate,
                            out TilePresentation presentation) ||
                        YellowstoneContinuousMap.LandscapeFeatureFor(
                            presentation.Tile.Biome) !=
                        YellowstoneLandscapeFeature.Woodland ||
                        presentation.State ==
                        YellowstoneTilePresentationState.Built)
                    {
                        continue;
                    }

                    float density = ForestDensity(presentation.State);
                    if (Sample01(gridX, gridZ, 3) > density)
                    {
                        continue;
                    }

                    ForestSource source =
                        ForestSourceFor(presentation.State);
                    if (source == null || !source.IsValid)
                    {
                        continue;
                    }

                    float scale =
                        0.72f + Sample01(gridX, gridZ, 4) * 0.42f;
                    if (presentation.Tile.Biome ==
                        YellowstoneTileBiome.Highlands)
                    {
                        scale *= 0.86f;
                    }

                    if (presentation.State ==
                        YellowstoneTilePresentationState.Restoring)
                    {
                        scale *= 0.84f;
                    }

                    Vector3 worldPosition = new Vector3(
                        point.x,
                        YellowstoneContinuousMap.SurfaceHeight(point) +
                        0.025f,
                        point.y);
                    Matrix4x4 treeWorld = Matrix4x4.TRS(
                        worldPosition,
                        Quaternion.Euler(
                            0f,
                            Sample01(gridX, gridZ, 5) * 360f,
                            0f),
                        Vector3.one * scale);
                    Matrix4x4 treeLocal =
                        _forestRoot.transform.worldToLocalMatrix *
                        treeWorld;
                    for (int partIndex = 0;
                         partIndex < source.Parts.Count;
                         partIndex++)
                    {
                        ForestMeshPart part = source.Parts[partIndex];
                        if (!materialParts.TryGetValue(
                                part.Material,
                                out List<CombineInstance> combines))
                        {
                            combines = new List<CombineInstance>();
                            materialParts.Add(part.Material, combines);
                        }

                        combines.Add(
                            new CombineInstance
                            {
                                mesh = part.Mesh,
                                subMeshIndex = part.SubMeshIndex,
                                transform =
                                    treeLocal * part.LocalMatrix
                            });
                    }

                    occupiedTiles.Add(coordinate);
                    CohesiveForestTreeCount++;
                }
            }

            CohesiveForestTileCount = occupiedTiles.Count;
            foreach (
                KeyValuePair<Material, List<CombineInstance>> materialBatch
                in materialParts)
            {
                if (materialBatch.Value.Count == 0)
                {
                    continue;
                }

                GameObject batch = new GameObject(
                    $"Flowing Forest - {materialBatch.Key.name}");
                batch.transform.SetParent(_forestRoot.transform, false);
                MeshFilter filter = batch.AddComponent<MeshFilter>();
                MeshRenderer renderer = batch.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = materialBatch.Key;
                Mesh mesh = new Mesh
                {
                    name = $"Flowing Forest {materialBatch.Key.name}",
                    indexFormat =
                        UnityEngine.Rendering.IndexFormat.UInt32
                };
                mesh.CombineMeshes(
                    materialBatch.Value.ToArray(),
                    mergeSubMeshes: true,
                    useMatrices: true,
                    hasLightmapData: false);
                mesh.RecalculateBounds();
                filter.sharedMesh = mesh;
                _forestBatches.Add(batch);
                _forestMeshes.Add(mesh);
            }

            CohesiveForestBatchCount = _forestBatches.Count;
        }

        private ForestSource ForestSourceFor(
            YellowstoneTilePresentationState state)
        {
            switch (state)
            {
                case YellowstoneTilePresentationState.Restoring:
                    return _youngForestSource;
                case YellowstoneTilePresentationState.Damaged:
                    return _weatheredForestSource;
                default:
                    return _matureForestSource;
            }
        }

        private static float ForestDensity(
            YellowstoneTilePresentationState state)
        {
            switch (state)
            {
                case YellowstoneTilePresentationState.Restoring:
                    return 0.64f;
                case YellowstoneTilePresentationState.Damaged:
                    return 0.34f;
                default:
                    return 0.88f;
            }
        }

        private void ClearForestBatches()
        {
            for (int i = 0; i < _forestBatches.Count; i++)
            {
                GameObject batch = _forestBatches[i];
                if (batch == null)
                {
                    continue;
                }

                batch.SetActive(false);
                Destroy(batch);
            }

            for (int i = 0; i < _forestMeshes.Count; i++)
            {
                if (_forestMeshes[i] != null)
                {
                    Destroy(_forestMeshes[i]);
                }
            }

            _forestBatches.Clear();
            _forestMeshes.Clear();
            CohesiveForestTreeCount = 0;
            CohesiveForestTileCount = 0;
            CohesiveForestBatchCount = 0;
        }

        private void OnDestroy()
        {
            ClearForestBatches();
        }

        private static Matrix4x4 RelativeMatrix(
            Transform target,
            Transform root)
        {
            Matrix4x4 matrix = Matrix4x4.identity;
            Transform current = target;
            while (current != null && current != root)
            {
                matrix =
                    Matrix4x4.TRS(
                        current.localPosition,
                        current.localRotation,
                        current.localScale) *
                    matrix;
                current = current.parent;
            }

            return matrix;
        }

        private static float Sample01(int x, int z, int salt)
        {
            unchecked
            {
                uint value =
                    (uint)(x * 73856093) ^
                    (uint)(z * 19349663) ^
                    (uint)(salt * 83492791);
                value ^= value >> 16;
                value *= 2246822519u;
                value ^= value >> 13;
                return (value & 0x00ffffffu) / 16777215f;
            }
        }

        private static Vector3 GroundFocus(Camera camera)
        {
            Vector3 direction = camera.transform.forward;
            if (Mathf.Abs(direction.y) < 0.0001f)
            {
                return camera.transform.position;
            }

            float distance = -camera.transform.position.y / direction.y;
            return camera.transform.position + direction * distance;
        }

        private static int StableHash(YellowstoneHexCoordinate coordinate)
        {
            unchecked
            {
                return coordinate.Q * 73856093 ^
                       coordinate.R * 19349663;
            }
        }

        private static void MarkStatic(Transform root)
        {
            root.gameObject.isStatic = true;
            for (int i = 0; i < root.childCount; i++)
            {
                MarkStatic(root.GetChild(i));
            }
        }
    }
}

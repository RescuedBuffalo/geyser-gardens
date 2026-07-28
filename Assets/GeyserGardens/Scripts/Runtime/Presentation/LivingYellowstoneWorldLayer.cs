using System.Collections.Generic;
using GeyserGardens.Core;
using UnityEngine;

namespace GeyserGardens.Presentation
{
    [DisallowMultipleComponent]
    public sealed class LivingYellowstoneTileView : MonoBehaviour
    {
        public YellowstoneExpansionDirection Direction { get; private set; }
        public YellowstoneRegionalApproach RegionalApproach
        {
            get;
            private set;
        }
        public YellowstoneHexCoordinate Coordinate { get; private set; }
        public int PathIndex { get; private set; }

        public void Initialize(
            YellowstoneExpansionDirection direction,
            YellowstoneHexCoordinate coordinate,
            int pathIndex)
        {
            Direction = direction;
            RegionalApproach = YellowstoneRegionalApproach.None;
            Coordinate = coordinate;
            PathIndex = pathIndex;
        }

        public void Initialize(
            YellowstoneRegionalApproach approach,
            YellowstoneHexCoordinate coordinate,
            int pathIndex)
        {
            Direction = YellowstoneExpansionDirection.None;
            RegionalApproach = approach;
            Coordinate = coordinate;
            PathIndex = pathIndex;
        }
    }

    [DisallowMultipleComponent]
    public sealed class LivingYellowstoneWorldLayer : MonoBehaviour
    {
        private sealed class SitePresentation
        {
            public YellowstoneExpansionDirection Direction;
            public YellowstoneRegionalApproach RegionalApproach;
            public YellowstoneHexCoordinate Coordinate;
            public int PathIndex;
            public GameObject Root;
            public Renderer Marker;
            public TextMesh Label;
        }

        private sealed class RoutePresentation
        {
            public YellowstoneExpansionDirection Direction;
            public readonly List<SitePresentation> Sites =
                new List<SitePresentation>();
            public readonly List<Renderer> Segments =
                new List<Renderer>();
        }

        private sealed class RegionalRoutePresentation
        {
            public YellowstoneRegionalApproach Approach;
            public readonly List<SitePresentation> Sites =
                new List<SitePresentation>();
            public readonly List<Renderer> Segments =
                new List<Renderer>();
        }

        private readonly Dictionary<YellowstoneExpansionDirection,
            RoutePresentation> _routes =
                new Dictionary<YellowstoneExpansionDirection,
                    RoutePresentation>();
        private readonly List<GameObject> _visitorGroups =
            new List<GameObject>();
        private readonly Dictionary<YellowstoneRegionalApproach,
            RegionalRoutePresentation> _regionalRoutes =
                new Dictionary<YellowstoneRegionalApproach,
                    RegionalRoutePresentation>();
        private ArtPalette _palette;
        private YellowstoneTileDressingLayer _dressing;
        private float _visitorProgress;

        public static LivingYellowstoneWorldLayer Create(
            Transform parent,
            ArtPalette palette,
            YellowstoneTileDressingLayer dressing)
        {
            GameObject root = new GameObject("Living Yellowstone Range");
            root.transform.SetParent(parent, false);
            LivingYellowstoneWorldLayer layer =
                root.AddComponent<LivingYellowstoneWorldLayer>();
            layer.Build(palette, dressing);
            return layer;
        }

        public void Refresh(
            LivingYellowstoneSnapshot snapshot,
            float deltaTime)
        {
            if (!snapshot.IsAvailable)
            {
                gameObject.SetActive(false);
                return;
            }

            gameObject.SetActive(true);
            if (snapshot.OpenPlanningEnabled)
            {
                SetAuthoredRoutesVisible(false);
            }
            else
            {
                SetAuthoredRoutesVisible(true);
                RefreshRoute(
                    _routes[
                        YellowstoneExpansionDirection
                            .NorthWildlifeCorridor],
                    snapshot);
                RefreshRoute(
                    _routes[
                        YellowstoneExpansionDirection.SouthWetlandRoute],
                    snapshot);
                RefreshRegionalRoute(
                    _regionalRoutes[
                        YellowstoneRegionalApproach.ScenicRim],
                    snapshot);
                RefreshRegionalRoute(
                    _regionalRoutes[
                        YellowstoneRegionalApproach.QuietPassage],
                    snapshot);
                RefreshDressing(snapshot);
            }

            RefreshVisitorGroups(snapshot, deltaTime);
        }

        private void SetAuthoredRoutesVisible(bool visible)
        {
            foreach (RoutePresentation route in _routes.Values)
            {
                for (int i = 0; i < route.Segments.Count; i++)
                {
                    route.Segments[i].enabled = visible;
                }

                for (int i = 0; i < route.Sites.Count; i++)
                {
                    route.Sites[i].Root.SetActive(visible);
                }
            }

            foreach (RegionalRoutePresentation route in
                     _regionalRoutes.Values)
            {
                for (int i = 0; i < route.Segments.Count; i++)
                {
                    route.Segments[i].enabled = visible;
                }

                for (int i = 0; i < route.Sites.Count; i++)
                {
                    route.Sites[i].Root.SetActive(visible);
                }
            }
        }

        private void Build(
            ArtPalette palette,
            YellowstoneTileDressingLayer dressing)
        {
            _palette = palette;
            _dressing = dressing;
            BuildRoute(
                YellowstoneExpansionDirection.NorthWildlifeCorridor);
            BuildRoute(
                YellowstoneExpansionDirection.SouthWetlandRoute);
            BuildRegionalRoute(
                YellowstoneRegionalApproach.ScenicRim);
            BuildRegionalRoute(
                YellowstoneRegionalApproach.QuietPassage);
            BuildVisitorGroups();
            gameObject.SetActive(false);
        }

        private void BuildRoute(YellowstoneExpansionDirection direction)
        {
            RoutePresentation route = new RoutePresentation
            {
                Direction = direction
            };
            IReadOnlyList<YellowstoneCorridorSiteDefinition> definitions =
                LivingYellowstoneSystem.CandidateSites(direction);
            Vector3 previous = Vector3.zero;
            for (int i = 1; i < definitions.Count; i++)
            {
                YellowstoneCorridorSiteDefinition definition =
                    definitions[i];
                Vector3 position = WorldPosition(definition.Coordinate);
                if (i == 1)
                {
                    previous = WorldPosition(definitions[0].Coordinate);
                }

                route.Segments.Add(
                    CreateSegment(
                        $"{LivingYellowstoneSystem.DirectionDisplayName(direction)} " +
                        $"Path {i}",
                        previous,
                        position,
                        direction == YellowstoneExpansionDirection
                            .NorthWildlifeCorridor
                                ? _palette.RegionalBorder
                                : _palette.RegionalWater));
                route.Sites.Add(
                    CreateSitePresentation(definition));
                previous = position;
            }

            _routes.Add(direction, route);
        }

        private void BuildRegionalRoute(
            YellowstoneRegionalApproach approach)
        {
            RegionalRoutePresentation route =
                new RegionalRoutePresentation
                {
                    Approach = approach
                };
            IReadOnlyList<YellowstoneRegionalSiteDefinition> definitions =
                ConnectedRegionCatalog.CandidateSites(approach);
            Vector3 previous = WorldPosition(
                new YellowstoneHexCoordinate(0, 0));
            for (int i = 0; i < definitions.Count; i++)
            {
                YellowstoneRegionalSiteDefinition definition =
                    definitions[i];
                Vector3 position = WorldPosition(definition.Coordinate);
                route.Segments.Add(
                    CreateSegment(
                        $"{ConnectedRegionCatalog.DisplayName(approach)} Path {i + 1}",
                        previous,
                        position,
                        approach ==
                            YellowstoneRegionalApproach.ScenicRim
                                ? _palette.SteamWarm
                                : _palette.RegionalWater));
                route.Sites.Add(
                    CreateRegionalSitePresentation(definition));
                previous = position;
            }

            _regionalRoutes.Add(approach, route);
        }

        private SitePresentation CreateSitePresentation(
            YellowstoneCorridorSiteDefinition definition)
        {
            GameObject root = new GameObject(
                $"{definition.DisplayName} Living Range Site");
            root.transform.SetParent(transform, false);
            root.transform.localPosition =
                WorldPosition(definition.Coordinate);
            LivingYellowstoneTileView view =
                root.AddComponent<LivingYellowstoneTileView>();
            view.Initialize(
                definition.Direction,
                definition.Coordinate,
                definition.PathIndex);

            GameObject marker = GameObject.CreatePrimitive(
                PrimitiveType.Cylinder);
            marker.name = "Range Site Marker";
            marker.transform.SetParent(root.transform, false);
            marker.transform.localPosition = new Vector3(0f, 0.08f, 0f);
            marker.transform.localScale =
                new Vector3(5.4f, 0.08f, 5.4f);
            Renderer renderer = marker.GetComponent<Renderer>();
            renderer.sharedMaterial =
                definition.Direction ==
                YellowstoneExpansionDirection.NorthWildlifeCorridor
                    ? _palette.GhostValid
                    : _palette.RegionalWater;

            GameObject labelObject = new GameObject("Site Name");
            labelObject.transform.SetParent(root.transform, false);
            labelObject.transform.localPosition =
                new Vector3(0f, 0.22f, -4.9f);
            labelObject.transform.localRotation =
                Quaternion.Euler(90f, 0f, 0f);
            TextMesh label = labelObject.AddComponent<TextMesh>();
            label.text = definition.DisplayName.ToUpperInvariant();
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.fontSize = 34;
            label.characterSize = 0.13f;
            label.color = new Color(0.94f, 0.97f, 0.84f, 0.95f);

            return new SitePresentation
            {
                Direction = definition.Direction,
                RegionalApproach =
                    YellowstoneRegionalApproach.None,
                Coordinate = definition.Coordinate,
                PathIndex = definition.PathIndex,
                Root = root,
                Marker = renderer,
                Label = label
            };
        }

        private SitePresentation CreateRegionalSitePresentation(
            YellowstoneRegionalSiteDefinition definition)
        {
            GameObject root = new GameObject(
                $"{definition.DisplayName} Canyon Country Site");
            root.transform.SetParent(transform, false);
            root.transform.localPosition =
                WorldPosition(definition.Coordinate);
            LivingYellowstoneTileView view =
                root.AddComponent<LivingYellowstoneTileView>();
            view.Initialize(
                definition.Approach,
                definition.Coordinate,
                definition.PathIndex);

            GameObject marker = GameObject.CreatePrimitive(
                PrimitiveType.Cylinder);
            marker.name = "Canyon Passage Marker";
            marker.transform.SetParent(root.transform, false);
            marker.transform.localPosition =
                new Vector3(0f, 0.09f, 0f);
            marker.transform.localScale =
                new Vector3(5.2f, 0.075f, 5.2f);
            Renderer renderer = marker.GetComponent<Renderer>();
            renderer.sharedMaterial =
                definition.Approach ==
                YellowstoneRegionalApproach.ScenicRim
                    ? _palette.SteamWarm
                    : _palette.RegionalWater;

            GameObject labelObject =
                new GameObject("Canyon Site Name");
            labelObject.transform.SetParent(root.transform, false);
            labelObject.transform.localPosition =
                new Vector3(0f, 0.24f, -4.9f);
            labelObject.transform.localRotation =
                Quaternion.Euler(90f, 0f, 0f);
            TextMesh label = labelObject.AddComponent<TextMesh>();
            label.text = definition.DisplayName.ToUpperInvariant();
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.fontSize = 34;
            label.characterSize = 0.13f;
            label.color =
                new Color(0.96f, 0.91f, 0.76f, 0.96f);

            return new SitePresentation
            {
                Direction = YellowstoneExpansionDirection.None,
                RegionalApproach = definition.Approach,
                Coordinate = definition.Coordinate,
                PathIndex = definition.PathIndex,
                Root = root,
                Marker = renderer,
                Label = label
            };
        }

        private Renderer CreateSegment(
            string name,
            Vector3 from,
            Vector3 to,
            Material material)
        {
            Vector3 delta = to - from;
            GameObject segment = GameObject.CreatePrimitive(
                PrimitiveType.Cube);
            segment.name = name;
            segment.transform.SetParent(transform, false);
            segment.transform.localPosition =
                (from + to) * 0.5f + Vector3.up * 0.075f;
            segment.transform.localRotation =
                Quaternion.Euler(
                    0f,
                    Mathf.Atan2(delta.x, delta.z) * Mathf.Rad2Deg,
                    0f);
            segment.transform.localScale =
                new Vector3(0.75f, 0.06f, delta.magnitude);
            Renderer renderer = segment.GetComponent<Renderer>();
            renderer.sharedMaterial = material;
            Collider collider = segment.GetComponent<Collider>();
            if (collider != null)
            {
                Destroy(collider);
            }

            return renderer;
        }

        private void BuildVisitorGroups()
        {
            for (int i = 0; i < 8; i++)
            {
                GameObject visitor = GameObject.CreatePrimitive(
                    PrimitiveType.Capsule);
                visitor.name = $"Open Range Visitor Group {i + 1}";
                visitor.transform.SetParent(transform, false);
                visitor.transform.localScale =
                    new Vector3(0.9f, 1.35f, 0.9f);
                visitor.GetComponent<Renderer>().sharedMaterial =
                    i % 3 == 0
                        ? _palette.VisitorA
                        : i % 3 == 1
                            ? _palette.VisitorB
                            : _palette.VisitorC;
                Collider collider = visitor.GetComponent<Collider>();
                if (collider != null)
                {
                    Destroy(collider);
                }

                visitor.SetActive(false);
                _visitorGroups.Add(visitor);
            }
        }

        private void RefreshRoute(
            RoutePresentation route,
            LivingYellowstoneSnapshot snapshot)
        {
            bool chosen =
                snapshot.HasCommitted &&
                snapshot.Direction == route.Direction;
            bool visible = !snapshot.HasCommitted || chosen;
            for (int i = 0; i < route.Sites.Count; i++)
            {
                SitePresentation site = route.Sites[i];
                site.Root.SetActive(visible);
                route.Segments[i].gameObject.SetActive(visible);
                if (!visible)
                {
                    continue;
                }

                if (!chosen)
                {
                    site.Marker.sharedMaterial =
                        route.Direction ==
                        YellowstoneExpansionDirection.NorthWildlifeCorridor
                            ? _palette.GhostValid
                            : _palette.RegionalWater;
                    route.Segments[i].sharedMaterial =
                        _palette.RegionalBorder;
                    continue;
                }

                LivingYellowstoneTileSnapshot tile =
                    snapshot.Tile(site.Coordinate);
                site.Marker.sharedMaterial = tile.WorkActive
                    ? _palette.SteamWarm
                    : tile.State == YellowstoneSiteState.Damaged
                        ? _palette.SteamWarm
                        : tile.RouteConnected
                            ? _palette.Bloom
                            : tile.Project != YellowstoneSiteProject.None
                                ? _palette.RegionalMeadow
                                : _palette.Basalt;
                float pulse = tile.WorkActive
                    ? 1f + Mathf.Sin(Time.unscaledTime * 4f) * 0.12f
                    : 1f;
                site.Marker.transform.localScale =
                    new Vector3(5.4f, 0.08f, 5.4f) * pulse;
                route.Segments[i].sharedMaterial =
                    tile.RouteConnected && tile.TrailBuilt
                        ? _palette.Bloom
                        : _palette.Wood;
                site.Label.color =
                    tile.State == YellowstoneSiteState.Damaged
                        ? new Color(1f, 0.55f, 0.38f)
                        : tile.RouteConnected
                            ? new Color(0.75f, 1f, 0.68f)
                            : new Color(0.82f, 0.84f, 0.72f);
            }
        }

        private void RefreshRegionalRoute(
            RegionalRoutePresentation route,
            LivingYellowstoneSnapshot snapshot)
        {
            bool chosen =
                snapshot.HasRegionalApproach &&
                snapshot.RegionalApproach == route.Approach;
            bool visible =
                snapshot.CanyonCountrySurveyed &&
                (!snapshot.HasRegionalApproach || chosen);
            for (int i = 0; i < route.Sites.Count; i++)
            {
                SitePresentation site = route.Sites[i];
                site.Root.SetActive(visible);
                route.Segments[i].gameObject.SetActive(visible);
                if (!visible)
                {
                    continue;
                }

                if (!chosen)
                {
                    site.Marker.sharedMaterial =
                        route.Approach ==
                        YellowstoneRegionalApproach.ScenicRim
                            ? _palette.SteamWarm
                            : _palette.RegionalWater;
                    route.Segments[i].sharedMaterial =
                        _palette.RegionalBorder;
                    site.Label.color =
                        new Color(0.84f, 0.82f, 0.68f, 0.82f);
                    continue;
                }

                LivingYellowstoneTileSnapshot tile =
                    snapshot.Tile(site.Coordinate);
                site.Marker.sharedMaterial = tile.WorkActive
                    ? _palette.SteamWarm
                    : tile.State == YellowstoneSiteState.Damaged
                        ? _palette.Basalt
                        : tile.RouteConnected
                            ? _palette.Bloom
                            : tile.Project !=
                              YellowstoneSiteProject.None
                                ? _palette.RegionalMeadow
                                : _palette.Basalt;
                float pulse = tile.WorkActive
                    ? 1f + Mathf.Sin(
                        Time.unscaledTime * 4f) * 0.12f
                    : 1f;
                site.Marker.transform.localScale =
                    new Vector3(5.2f, 0.075f, 5.2f) * pulse;
                route.Segments[i].sharedMaterial =
                    tile.RouteConnected && tile.TrailBuilt
                        ? _palette.Bloom
                        : _palette.Wood;
                site.Label.color =
                    tile.State == YellowstoneSiteState.Damaged
                        ? new Color(1f, 0.55f, 0.38f)
                        : tile.RouteConnected
                            ? new Color(0.75f, 1f, 0.68f)
                            : new Color(0.88f, 0.86f, 0.70f);
            }
        }

        private void RefreshDressing(LivingYellowstoneSnapshot snapshot)
        {
            if (_dressing == null || !snapshot.HasCommitted)
            {
                return;
            }

            for (int i = 1; i < snapshot.Tiles.Count; i++)
            {
                LivingYellowstoneTileSnapshot tile = snapshot.Tiles[i];
                YellowstoneTilePresentationState state;
                switch (tile.State)
                {
                    case YellowstoneSiteState.Restoring:
                        state = YellowstoneTilePresentationState.Restoring;
                        break;
                    case YellowstoneSiteState.Damaged:
                        state = YellowstoneTilePresentationState.Damaged;
                        break;
                    case YellowstoneSiteState.Built:
                        state = YellowstoneTilePresentationState.Built;
                        break;
                    default:
                        state = YellowstoneTilePresentationState.Natural;
                        break;
                }

                YellowstoneBuiltTileKind kind =
                    YellowstoneBuiltTileKind.None;
                switch (tile.Project)
                {
                    case YellowstoneSiteProject.RangerFieldStation:
                        kind = YellowstoneBuiltTileKind.RangerFieldStation;
                        break;
                    case YellowstoneSiteProject.QuietViewingShelter:
                        kind = YellowstoneBuiltTileKind.QuietViewingShelter;
                        break;
                    case YellowstoneSiteProject.ScreenedTrailhead:
                        kind = YellowstoneBuiltTileKind.ScreenedTrailhead;
                        break;
                }

                _dressing.SetTileState(tile.Coordinate, state, kind);
            }
        }

        private void RefreshVisitorGroups(
            LivingYellowstoneSnapshot snapshot,
            float deltaTime)
        {
            int visible = Mathf.Clamp(
                snapshot.AdditionalVisitors,
                0,
                _visitorGroups.Count);
            List<Vector3> route = new List<Vector3>();
            if (snapshot.OpenPlanningEnabled)
            {
                for (int i = 0;
                     i < snapshot.VisitorRoute.Count;
                     i++)
                {
                    route.Add(
                        WorldPosition(snapshot.VisitorRoute[i]));
                }
            }
            else if (snapshot.HasCommitted)
            {
                bool useRegionalRoute =
                    snapshot.HasRegionalApproach &&
                    snapshot.RegionalConnectedSites > 0;
                List<LivingYellowstoneTileSnapshot> connectedTiles =
                    new List<LivingYellowstoneTileSnapshot>();
                for (int i = 0; i < snapshot.Tiles.Count; i++)
                {
                    LivingYellowstoneTileSnapshot tile = snapshot.Tiles[i];
                    bool regionalRoute =
                        tile.PathIndex >=
                        ConnectedRegionCatalog.RegionalPathStartIndex;
                    bool include =
                        tile.RouteConnected &&
                        (useRegionalRoute
                            ? regionalRoute
                            : tile.PathIndex >= 0 &&
                              tile.PathIndex <= 6);
                    if (include)
                    {
                        connectedTiles.Add(tile);
                    }
                }

                connectedTiles.Sort(
                    (left, right) =>
                        left.PathIndex.CompareTo(right.PathIndex));
                if (useRegionalRoute)
                {
                    route.Add(
                        WorldPosition(
                            new YellowstoneHexCoordinate(0, 0)));
                }

                for (int i = 0; i < connectedTiles.Count; i++)
                {
                    route.Add(
                        WorldPosition(
                            connectedTiles[i].Coordinate));
                }
            }

            if (route.Count > 1 && deltaTime > 0f)
            {
                _visitorProgress += deltaTime * 0.09f;
            }

            for (int i = 0; i < _visitorGroups.Count; i++)
            {
                GameObject visitor = _visitorGroups[i];
                bool show = i < visible && route.Count > 1;
                visitor.SetActive(show);
                if (!show)
                {
                    continue;
                }

                float progress = Mathf.Repeat(
                    _visitorProgress + i * 0.19f,
                    route.Count - 1);
                int segment = Mathf.Clamp(
                    Mathf.FloorToInt(progress),
                    0,
                    route.Count - 2);
                float local = progress - segment;
                Vector3 position = Vector3.Lerp(
                    route[segment],
                    route[segment + 1],
                    local);
                position.y =
                    YellowstoneContinuousMap.SurfaceHeight(
                        new Vector2(position.x, position.z)) +
                    0.8f;
                visitor.transform.localPosition =
                    position + new Vector3(
                        ((i % 3) - 1) * 0.65f,
                        0f,
                        ((i / 3) % 2) * 0.45f);
            }
        }

        private static Vector3 WorldPosition(
            YellowstoneHexCoordinate coordinate)
        {
            Vector2 point = YellowstoneContinuousMap.HexToWorld(coordinate);
            return new Vector3(
                point.x,
                YellowstoneContinuousMap.SurfaceHeight(point) + 0.08f,
                point.y);
        }
    }
}

using System.Collections.Generic;
using GeyserGardens.Core;
using GeyserGardens.Runtime;
using UnityEngine;

namespace GeyserGardens.Presentation
{
    public sealed class YellowstoneOverworldView : MonoBehaviour
    {
        public YellowstoneTileDressingLayer TileDressing { get; private set; }
        public YellowstoneMapHerdLayer MovingHerds { get; private set; }
        public LivingYellowstoneWorldLayer LivingYellowstone { get; private set; }
        public YellowstonePollutionOverlay PollutionOverlay { get; private set; }

        public static YellowstoneOverworldView Create(
            Transform parent,
            ArtPalette palette)
        {
            GameObject root = new GameObject("Yellowstone Regional Overworld");
            root.transform.SetParent(parent, false);
            YellowstoneOverworldView view =
                root.AddComponent<YellowstoneOverworldView>();
            view.Build(palette);
            return view;
        }

        private void Build(ArtPalette palette)
        {
            YellowstoneContinuousWorldRenderer.Build(transform, palette);
            TileDressing =
                YellowstoneTileDressingLayer.Create(transform, palette);
            MovingHerds =
                YellowstoneMapHerdLayer.Create(transform, palette);
            LivingYellowstone =
                LivingYellowstoneWorldLayer.Create(
                    transform,
                    palette,
                    TileDressing);
            PollutionOverlay =
                YellowstonePollutionOverlay.Create(transform, palette);
        }

        public void SetMapMode(
            ParkMapMode mode,
            LivingYellowstoneSnapshot livingYellowstone)
        {
            if (PollutionOverlay == null)
            {
                return;
            }

            bool showPollution = mode == ParkMapMode.Pollution;
            PollutionOverlay.SetVisible(showPollution);
            if (showPollution)
            {
                PollutionOverlay.Refresh(livingYellowstone);
            }
        }

        public void RefreshWildlife(
            RewildingSnapshot rewilding,
            FirstMeadowSnapshot firstMeadow,
            LivingYellowstoneSnapshot livingYellowstone,
            AnimalLivesSnapshot animalLives,
            bool foxAvailable,
            bool elkAvailable,
            float deltaTime)
        {
            LivingYellowstone?.Refresh(livingYellowstone, deltaTime);
            MovingHerds?.Refresh(
                rewilding,
                firstMeadow,
                livingYellowstone,
                animalLives,
                foxAvailable,
                elkAvailable,
                deltaTime);
        }

        private void BuildParkSilhouette(ArtPalette palette)
        {
            Vector3[] outline =
            {
                new Vector3(-206f, -0.72f, 105f),
                new Vector3(-200f, -0.72f, 142f),
                new Vector3(-174f, -0.72f, 154f),
                new Vector3(-145f, -0.72f, 143f),
                new Vector3(-118f, -0.72f, 158f),
                new Vector3(-84f, -0.72f, 145f),
                new Vector3(-42f, -0.72f, 151f),
                new Vector3(4f, -0.72f, 157f),
                new Vector3(43f, -0.72f, 149f),
                new Vector3(78f, -0.72f, 137f),
                new Vector3(110f, -0.72f, 132f),
                new Vector3(121f, -0.72f, 110f),
                new Vector3(151f, -0.72f, 103f),
                new Vector3(164f, -0.72f, 76f),
                new Vector3(174f, -0.72f, 35f),
                new Vector3(190f, -0.72f, -4f),
                new Vector3(178f, -0.72f, -47f),
                new Vector3(151f, -0.72f, -73f),
                new Vector3(128f, -0.72f, -112f),
                new Vector3(82f, -0.72f, -144f),
                new Vector3(35f, -0.72f, -160f),
                new Vector3(-9f, -0.72f, -153f),
                new Vector3(-53f, -0.72f, -159f),
                new Vector3(-96f, -0.72f, -147f),
                new Vector3(-139f, -0.72f, -130f),
                new Vector3(-175f, -0.72f, -102f),
                new Vector3(-205f, -0.72f, -61f),
                new Vector3(-213f, -0.72f, -14f),
                new Vector3(-205f, -0.72f, 45f)
            };

            GameObject silhouette = new GameObject("Yellowstone Park boundary");
            silhouette.transform.SetParent(transform, false);
            MeshFilter filter = silhouette.AddComponent<MeshFilter>();
            MeshRenderer renderer = silhouette.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = palette.RegionalGround;
            Vector3[] vertices = new Vector3[outline.Length + 1];
            vertices[0] = new Vector3(-8f, -0.72f, 0f);
            for (int i = 0; i < outline.Length; i++)
            {
                vertices[i + 1] = outline[i];
            }

            int[] triangles = new int[outline.Length * 3];
            for (int i = 0; i < outline.Length; i++)
            {
                triangles[i * 3] = 0;
                triangles[i * 3 + 1] = i + 1;
                triangles[i * 3 + 2] = (i + 1) % outline.Length + 1;
            }

            Mesh mesh = new Mesh { name = "Yellowstone Regional Silhouette" };
            mesh.vertices = vertices;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            filter.sharedMesh = mesh;

            for (int i = 0; i < outline.Length; i++)
            {
                CreateLine(
                    $"Park Boundary {i + 1}",
                    outline[i],
                    outline[(i + 1) % outline.Length],
                    2.25f,
                    -0.54f,
                    palette.Basalt);
            }
        }

        private void CreateRegionLandform(
            YellowstoneRegionDefinition region,
            ArtPalette palette,
            int index)
        {
            Vector3 position = region.WorldPosition;
            Vector3 scale;
            Material material;
            switch (region.Kind)
            {
                case YellowstoneRegionKind.Highlands:
                    scale = new Vector3(52f, 1.1f, 42f);
                    material = palette.RegionalForest;
                    break;
                case YellowstoneRegionKind.Valley:
                    scale = new Vector3(64f, 0.8f, 48f);
                    material = palette.RegionalMeadow;
                    break;
                case YellowstoneRegionKind.GeyserBasin:
                    scale = new Vector3(48f, 0.75f, 40f);
                    material = palette.Wood;
                    break;
                case YellowstoneRegionKind.Canyon:
                    scale = new Vector3(46f, 0.9f, 44f);
                    material = palette.Path;
                    break;
                case YellowstoneRegionKind.Lake:
                    scale = new Vector3(62f, 0.55f, 54f);
                    material = palette.RegionalGround;
                    break;
                default:
                    scale = new Vector3(42f, 0.7f, 34f);
                    material = palette.RegionalMeadow;
                    break;
            }

            GameObject landform = CreatePrimitive(
                $"Region - {region.DisplayName}",
                PrimitiveType.Cylinder,
                transform,
                position + Vector3.down * 0.72f,
                scale,
                material,
                new Vector3(0f, (index * 37f) % 90f, 0f));
            landform.isStatic = true;

            if (region.Kind == YellowstoneRegionKind.Highlands)
            {
                CreateMountainCluster(
                    position,
                    palette,
                    index);
            }
            else if (region.Kind == YellowstoneRegionKind.GeyserBasin)
            {
                CreatePrimitive(
                    $"{region.DisplayName} Thermal Marker",
                    PrimitiveType.Cylinder,
                    transform,
                    position + new Vector3(0f, 0.2f, 0f),
                    new Vector3(5.5f, 0.18f, 5.5f),
                    palette.SteamWarm);
            }

            CreateRegionLabel(region, palette);
        }

        private void CreateMountainCluster(
            Vector3 center,
            ArtPalette palette,
            int seed)
        {
            for (int i = 0; i < 4; i++)
            {
                float angle = (seed * 43f + i * 88f) * Mathf.Deg2Rad;
                float radius = 8f + i * 3f;
                Vector3 position = center +
                                   new Vector3(
                                       Mathf.Cos(angle) * radius,
                                       1.5f + i * 0.4f,
                                       Mathf.Sin(angle) * radius);
                CreatePrimitive(
                    $"Mountain {seed + 1}-{i + 1}",
                    PrimitiveType.Cylinder,
                    transform,
                    position,
                    new Vector3(
                        7f + (i % 2) * 3f,
                        3f + i * 1.2f,
                        7f + ((i + 1) % 2) * 3f),
                    i % 2 == 0 ? palette.Basalt : palette.Pine);
            }
        }

        private void CreateRegionLabel(
            YellowstoneRegionDefinition region,
            ArtPalette palette)
        {
            GameObject labelObject =
                new GameObject($"Map Label - {region.DisplayName}");
            labelObject.transform.SetParent(transform, false);
            labelObject.transform.localPosition =
                region.WorldPosition + new Vector3(0f, 0.15f, -13f);
            labelObject.transform.localRotation =
                Quaternion.Euler(90f, 0f, 0f);
            TextMesh label = labelObject.AddComponent<TextMesh>();
            label.text = region.DisplayName.ToUpperInvariant();
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.fontSize = 42;
            label.characterSize = region.Id == "hayden-valley" ? 0.22f : 0.17f;
            label.color = region.Id == "hayden-valley"
                ? new Color(0.85f, 1f, 0.72f)
                : new Color(0.72f, 0.76f, 0.64f);
            Renderer renderer = labelObject.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sortingOrder = 2;
            }

            if (region.Id == "hayden-valley")
            {
                CreatePrimitive(
                    "First Meadow District Ring",
                    PrimitiveType.Cylinder,
                    transform,
                    region.WorldPosition + new Vector3(0f, -0.38f, 0f),
                    new Vector3(31f, 0.12f, 27f),
                    palette.Bloom);
            }
        }

        private void BuildYellowstoneLake(ArtPalette palette)
        {
            Vector3 center = YellowstoneWorldLayout.MapToWorld(
                new Vector2(23f, -70f));
            CreatePrimitive(
                "Yellowstone Lake Main Body",
                PrimitiveType.Cylinder,
                transform,
                center + new Vector3(0f, -0.28f, 0f),
                new Vector3(48f, 0.18f, 40f),
                palette.Water,
                new Vector3(0f, 18f, 0f));
            CreatePrimitive(
                "Yellowstone Lake South Arm",
                PrimitiveType.Cylinder,
                transform,
                center + new Vector3(-13f, -0.27f, -29f),
                new Vector3(22f, 0.18f, 35f),
                palette.Water,
                new Vector3(0f, -24f, 0f));
            CreatePrimitive(
                "Yellowstone Lake East Arm",
                PrimitiveType.Cylinder,
                transform,
                center + new Vector3(29f, -0.27f, -7f),
                new Vector3(32f, 0.18f, 18f),
                palette.Water,
                new Vector3(0f, 68f, 0f));
        }

        private void BuildRiver(
            ArtPalette palette,
            IReadOnlyList<Vector3> points)
        {
            for (int i = 0; i < points.Count - 1; i++)
            {
                CreateLine(
                    $"Yellowstone River {i + 1}",
                    points[i],
                    points[i + 1],
                    2.2f,
                    -0.36f,
                    palette.Water);
            }
        }

        private void CreateLine(
            string name,
            Vector3 from,
            Vector3 to,
            float width,
            float y,
            Material material)
        {
            Vector3 delta = to - from;
            Vector3 midpoint = (from + to) * 0.5f;
            CreatePrimitive(
                name,
                PrimitiveType.Cube,
                transform,
                new Vector3(midpoint.x, y, midpoint.z),
                new Vector3(width, 0.12f, delta.magnitude),
                material,
                new Vector3(
                    0f,
                    Mathf.Atan2(delta.x, delta.z) * Mathf.Rad2Deg,
                    0f));
        }

        private static GameObject CreatePrimitive(
            string name,
            PrimitiveType primitive,
            Transform parent,
            Vector3 position,
            Vector3 scale,
            Material material,
            Vector3? euler = null)
        {
            GameObject gameObject = GameObject.CreatePrimitive(primitive);
            gameObject.name = name;
            gameObject.transform.SetParent(parent, false);
            gameObject.transform.localPosition = position;
            gameObject.transform.localScale = scale;
            gameObject.transform.localRotation =
                Quaternion.Euler(euler ?? Vector3.zero);
            gameObject.GetComponent<Renderer>().sharedMaterial = material;
            Collider collider = gameObject.GetComponent<Collider>();
            if (collider != null)
            {
                Destroy(collider);
            }

            return gameObject;
        }
    }

    public sealed class FirstMeadowSiteView : MonoBehaviour
    {
        private Renderer _marker;
        private Transform _progressBar;
        private Vector3 _baseMarkerScale;

        public FirstMeadowProjectKind Project { get; private set; }

        public void Initialize(
            FirstMeadowProjectKind project,
            Renderer marker,
            Transform progressBar)
        {
            Project = project;
            _marker = marker;
            _progressBar = progressBar;
            _baseMarkerScale = marker.transform.localScale;
        }

        public void Refresh(
            FirstMeadowSnapshot snapshot,
            ArtPalette palette,
            float time)
        {
            float progress = snapshot.ProgressFor(Project);
            bool active = snapshot.ActiveProject == Project;
            bool available =
                progress < 1f &&
                (Project != FirstMeadowProjectKind.OpenScreenedTrail ||
                 snapshot.CanOpenTrail);
            _marker.enabled = available || active;
            _marker.sharedMaterial = active
                ? palette.SteamWarm
                : available
                    ? palette.Bloom
                    : palette.Basalt;
            float pulse = active || available
                ? 1f + Mathf.Sin(time * 3.5f + (int)Project) * 0.1f
                : 1f;
            _marker.transform.localScale = _baseMarkerScale * pulse;
            _progressBar.localScale =
                new Vector3(
                    Mathf.Max(0.02f, progress),
                    _progressBar.localScale.y,
                    _progressBar.localScale.z);
        }
    }

    public sealed class FirstMeadowView : MonoBehaviour
    {
        private readonly List<FirstMeadowSiteView> _sites =
            new List<FirstMeadowSiteView>();
        private readonly List<Renderer> _springSegments =
            new List<Renderer>();
        private readonly List<Renderer> _forageClusters =
            new List<Renderer>();
        private readonly List<Transform> _windbreakTrees =
            new List<Transform>();
        private readonly List<GameObject> _trailSegments =
            new List<GameObject>();
        private readonly List<GameObject> _companionBison =
            new List<GameObject>();
        private readonly List<GameObject> _neglectObjects =
            new List<GameObject>();
        private readonly string[] _herdNames =
            { "Sage", "Willow", "Flint", "Pebble" };

        private ArtPalette _palette;
        private GameObject _crew;
        private FirstMeadowAuthoredArt _authoredArt;

        public static FirstMeadowView Create(
            Transform parent,
            ArtPalette palette)
        {
            GameObject root = new GameObject("Buffalo Plains");
            root.transform.SetParent(parent, false);
            FirstMeadowView view = root.AddComponent<FirstMeadowView>();
            view.Build(palette);
            return view;
        }

        public void Refresh(
            FirstMeadowSnapshot snapshot,
            float unscaledTime)
        {
            for (int i = 0; i < _sites.Count; i++)
            {
                _sites[i].Refresh(snapshot, _palette, unscaledTime);
            }

            if (_authoredArt != null)
            {
                _authoredArt.Refresh(snapshot);
            }
            else
            {
                SetVisibleCount(
                    _springSegments,
                    snapshot.SpringProgress);
                SetVisibleCount(
                    _forageClusters,
                    snapshot.ForageProgress);
                for (int i = 0; i < _windbreakTrees.Count; i++)
                {
                    float threshold = (i + 1f) / _windbreakTrees.Count;
                    float growth = Mathf.Clamp01(
                        (snapshot.WindbreakProgress - threshold + 0.35f) /
                        0.35f);
                    _windbreakTrees[i].localScale =
                        new Vector3(1f, Mathf.Max(0.08f, growth), 1f);
                }
            }

            for (int i = 0; i < _trailSegments.Count; i++)
            {
                float threshold = (i + 1f) / _trailSegments.Count;
                _trailSegments[i].SetActive(
                    snapshot.TrailProgress >= threshold);
            }

            float landRecovery =
                (snapshot.SpringProgress +
                 snapshot.ForageProgress +
                 snapshot.WindbreakProgress) / 3f;
            int clearedNeglect = Mathf.FloorToInt(
                landRecovery * _neglectObjects.Count);
            for (int i = 0; i < _neglectObjects.Count; i++)
            {
                _neglectObjects[i].SetActive(i >= clearedNeglect);
            }

            int companionCount = Mathf.Max(
                0,
                snapshot.HerdMemberCount - 1);
            for (int i = 0; i < _companionBison.Count; i++)
            {
                GameObject bison = _companionBison[i];
                bison.SetActive(i < companionCount);
                if (bison.activeSelf)
                {
                    Vector3 local = bison.transform.localPosition;
                    local.y =
                        Mathf.Sin(unscaledTime * 1.4f + i * 1.7f) * 0.035f;
                    bison.transform.localPosition = local;
                    bison.transform.localRotation =
                        Quaternion.Euler(
                            0f,
                            Mathf.Sin(unscaledTime * 0.22f + i) * 18f +
                            i * 72f,
                            0f);
                }
            }

            if (snapshot.ActiveProject == FirstMeadowProjectKind.None)
            {
                _crew.SetActive(true);
                _crew.transform.localPosition =
                    new Vector3(-15f, 0f, -15f);
                _crew.transform.localRotation =
                    Quaternion.Euler(0f, 28f, 0f);
            }
            else
            {
                _crew.SetActive(true);
                for (int i = 0; i < _sites.Count; i++)
                {
                    if (_sites[i].Project != snapshot.ActiveProject)
                    {
                        continue;
                    }

                    Vector3 target = _sites[i].transform.localPosition;
                    _crew.transform.localPosition =
                        target + new Vector3(
                            Mathf.Sin(unscaledTime * 2f) * 0.55f,
                            0f,
                            Mathf.Cos(unscaledTime * 2f) * 0.55f);
                    break;
                }
            }
        }

        private void Build(ArtPalette palette)
        {
            _palette = palette;
            BuildDamagedMeadow();
            BuildSpring();
            BuildForage();
            BuildWindbreak();
            if (FirstMeadowAuthoredArt.TryCreate(
                    transform,
                    out _authoredArt))
            {
                for (int i = 0; i < _windbreakTrees.Count; i++)
                {
                    _windbreakTrees[i].gameObject.SetActive(false);
                }
            }
            BuildTrail();
            BuildCrew();
            BuildCompanionHerd();
            CreateSite(
                FirstMeadowProjectKind.WakeTheSpring,
                new Vector3(-10f, 0f, 7f),
                "SPRING");
            CreateSite(
                FirstMeadowProjectKind.BringBackTheForage,
                new Vector3(7f, 0f, 9f),
                "FORAGE");
            CreateSite(
                FirstMeadowProjectKind.RaiseAWindbreak,
                new Vector3(11f, 0f, -6f),
                "SHELTER");
            CreateSite(
                FirstMeadowProjectKind.OpenScreenedTrail,
                new Vector3(-8f, 0f, -12f),
                "TRAIL");
        }

        private void BuildDamagedMeadow()
        {
            for (int i = 0; i < 11; i++)
            {
                float angle = i * 2.39996f;
                float radius = 4.5f + (i % 4) * 3.2f;
                GameObject bare = CreatePrimitive(
                    $"Bare Ground {i + 1}",
                    PrimitiveType.Cylinder,
                    transform,
                    new Vector3(
                        Mathf.Cos(angle) * radius,
                        0.03f,
                        Mathf.Sin(angle) * radius),
                    new Vector3(
                        1.6f + (i % 3) * 0.45f,
                        0.035f,
                        1.2f + ((i + 1) % 3) * 0.4f),
                    _palette.Damaged,
                    new Vector3(0f, i * 31f, 0f));
                _neglectObjects.Add(bare);
            }

            for (int i = 0; i < 18; i++)
            {
                float angle = i * 2.39996f + 0.35f;
                float radius = 5f + (i % 6) * 2.45f;
                GameObject neglect = new GameObject(
                    i % 3 == 0
                        ? $"Abandoned Litter {i + 1}"
                        : $"Dead Overgrowth {i + 1}");
                neglect.transform.SetParent(transform, false);
                neglect.transform.localPosition = new Vector3(
                    Mathf.Cos(angle) * radius,
                    0.16f,
                    Mathf.Sin(angle) * radius);
                if (i % 3 == 0)
                {
                    CreatePrimitive(
                        "Weathered Debris",
                        PrimitiveType.Cube,
                        neglect.transform,
                        Vector3.zero,
                        new Vector3(
                            0.55f + i % 2 * 0.25f,
                            0.18f,
                            0.38f),
                        i % 2 == 0
                            ? _palette.Basalt
                            : _palette.Damaged,
                        new Vector3(0f, i * 29f, i % 2 * 12f));
                }
                else
                {
                    for (int stalk = 0; stalk < 4; stalk++)
                    {
                        CreatePrimitive(
                            $"Brittle Stalk {stalk + 1}",
                            PrimitiveType.Cube,
                            neglect.transform,
                            new Vector3(
                                (stalk - 1.5f) * 0.28f,
                                0.45f + stalk % 2 * 0.12f,
                                (stalk % 2 - 0.5f) * 0.34f),
                            new Vector3(
                                0.12f,
                                0.85f + stalk % 2 * 0.25f,
                                0.12f),
                            _palette.Wood,
                            new Vector3(
                                stalk * 9f,
                                i * 23f + stalk * 31f,
                                stalk % 2 == 0 ? -14f : 14f));
                    }
                }

                _neglectObjects.Add(neglect);
            }
        }

        private void BuildSpring()
        {
            for (int i = 0; i < 8; i++)
            {
                GameObject segment = CreatePrimitive(
                    $"Returning Spring {i + 1}",
                    PrimitiveType.Cube,
                    transform,
                    new Vector3(-15f + i * 2.1f, 0.16f, 5f - i * 0.7f),
                    new Vector3(2.4f, 0.08f, 1.1f),
                    _palette.Water,
                    new Vector3(0f, -18f, 0f));
                Renderer renderer = segment.GetComponent<Renderer>();
                renderer.enabled = false;
                _springSegments.Add(renderer);
            }
        }

        private void BuildForage()
        {
            for (int i = 0; i < 24; i++)
            {
                float angle = i * 2.39996f;
                float radius = 2f + (i % 6) * 1.25f;
                GameObject grass = CreatePrimitive(
                    $"Native Forage {i + 1}",
                    PrimitiveType.Cube,
                    transform,
                    new Vector3(
                        7f + Mathf.Cos(angle) * radius,
                        0.38f,
                        8f + Mathf.Sin(angle) * radius),
                    new Vector3(0.16f, 0.7f + (i % 3) * 0.22f, 0.16f),
                    i % 4 == 0 ? _palette.Bloom : _palette.Pine,
                    new Vector3(0f, i * 47f, (i % 3 - 1) * 12f));
                Renderer renderer = grass.GetComponent<Renderer>();
                renderer.enabled = false;
                _forageClusters.Add(renderer);
            }
        }

        private void BuildWindbreak()
        {
            for (int i = 0; i < 7; i++)
            {
                GameObject tree = new GameObject($"Young Windbreak Pine {i + 1}");
                tree.transform.SetParent(transform, false);
                tree.transform.localPosition =
                    new Vector3(13f + (i % 2) * 1.4f, 0f, -12f + i * 2.4f);
                tree.transform.localScale = new Vector3(1f, 0.08f, 1f);
                CreatePrimitive(
                    "Trunk",
                    PrimitiveType.Cylinder,
                    tree.transform,
                    new Vector3(0f, 1.1f, 0f),
                    new Vector3(0.28f, 1.1f, 0.28f),
                    _palette.Wood);
                CreatePrimitive(
                    "Crown",
                    PrimitiveType.Cylinder,
                    tree.transform,
                    new Vector3(0f, 2.6f, 0f),
                    new Vector3(1.8f, 2f, 1.8f),
                    _palette.Pine);
                _windbreakTrees.Add(tree.transform);
            }
        }

        private void BuildTrail()
        {
            for (int i = 0; i < 6; i++)
            {
                GameObject segment = CreatePrimitive(
                    $"Screened Trail {i + 1}",
                    PrimitiveType.Cube,
                    transform,
                    new Vector3(-17f + i * 3.2f, 0.14f, -12f),
                    new Vector3(3.1f, 0.12f, 1.45f),
                    _palette.Path);
                segment.SetActive(false);
                CreatePrimitive(
                    "Wildlife Screen",
                    PrimitiveType.Cube,
                    segment.transform,
                    new Vector3(0f, 0.75f, 0.74f),
                    new Vector3(3.05f, 1.5f, 0.12f),
                    _palette.Wood);
                _trailSegments.Add(segment);
            }
        }

        private void BuildCrew()
        {
            _crew = CreatePrimitive(
                "LEAD Ranger Randy",
                PrimitiveType.Capsule,
                transform,
                Vector3.zero,
                new Vector3(0.65f, 0.9f, 0.65f),
                _palette.VisitorA);
            CreatePrimitive(
                "Field Pack",
                PrimitiveType.Cube,
                _crew.transform,
                new Vector3(0f, 0.15f, -0.65f),
                new Vector3(0.65f, 0.8f, 0.28f),
                _palette.Basalt);
            GameObject labelObject = new GameObject("Randy Nameplate");
            labelObject.transform.SetParent(_crew.transform, false);
            labelObject.transform.localPosition =
                new Vector3(0f, 1.85f, 0f);
            labelObject.transform.localRotation =
                Quaternion.Euler(45f, 0f, 0f);
            TextMesh label = labelObject.AddComponent<TextMesh>();
            label.text = "LEAD RANGER RANDY";
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.fontSize = 28;
            label.characterSize = 0.085f;
            label.color = new Color(1f, 0.88f, 0.5f);
            _crew.SetActive(true);
        }

        private void BuildCompanionHerd()
        {
            Vector3[] positions =
            {
                new Vector3(6f, 0f, 4f),
                new Vector3(9f, 0f, 1f),
                new Vector3(4f, 0f, -2f),
                new Vector3(12f, 0f, 5f)
            };
            for (int i = 0; i < positions.Length; i++)
            {
                GameObject bison =
                    new GameObject($"Cottonwood Herd - {_herdNames[i]}");
                bison.transform.SetParent(transform, false);
                bison.transform.localPosition = positions[i];
                bison.transform.localScale =
                    Vector3.one * (i == 3 ? 0.72f : 0.82f);
                LowPolyAnimalFactory.BuildBison(
                    bison.transform,
                    _palette,
                    calf: i == 3,
                    variation: i + 1);
                bison.SetActive(false);
                _companionBison.Add(bison);
            }
        }

        private void CreateSite(
            FirstMeadowProjectKind project,
            Vector3 position,
            string shortLabel)
        {
            GameObject root =
                new GameObject($"Field Sign - {FirstMeadowSystem.ProjectName(project)}");
            root.transform.SetParent(transform, false);
            root.transform.localPosition = position;
            BoxCollider collider = root.AddComponent<BoxCollider>();
            collider.center = new Vector3(0f, 1.2f, 0f);
            collider.size = new Vector3(3.4f, 2.8f, 3.4f);
            CreatePrimitive(
                "Sign Post",
                PrimitiveType.Cube,
                root.transform,
                new Vector3(0f, 0.8f, 0f),
                new Vector3(0.18f, 1.6f, 0.18f),
                _palette.Wood);
            Renderer marker = CreatePrimitive(
                    "Restoration Marker",
                    PrimitiveType.Cylinder,
                    root.transform,
                    new Vector3(0f, 0.16f, 0f),
                    new Vector3(2.1f, 0.08f, 2.1f),
                    _palette.Bloom)
                .GetComponent<Renderer>();
            Transform progressBar = CreatePrimitive(
                    "Work Progress",
                    PrimitiveType.Cube,
                    root.transform,
                    new Vector3(0f, 2.05f, 0f),
                    new Vector3(0.02f, 0.16f, 0.16f),
                    _palette.SteamStable)
                .transform;
            GameObject labelObject = new GameObject("Sign Label");
            labelObject.transform.SetParent(root.transform, false);
            labelObject.transform.localPosition = new Vector3(0f, 2.4f, 0f);
            labelObject.transform.localRotation = Quaternion.Euler(45f, 0f, 0f);
            TextMesh label = labelObject.AddComponent<TextMesh>();
            label.text = shortLabel;
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.fontSize = 32;
            label.characterSize = 0.11f;
            label.color = new Color(0.88f, 0.95f, 0.76f);

            FirstMeadowSiteView view = root.AddComponent<FirstMeadowSiteView>();
            view.Initialize(project, marker, progressBar);
            _sites.Add(view);
        }

        private static void SetVisibleCount(
            IReadOnlyList<Renderer> renderers,
            float progress)
        {
            int visible = Mathf.CeilToInt(progress * renderers.Count);
            for (int i = 0; i < renderers.Count; i++)
            {
                renderers[i].enabled = i < visible;
            }
        }

        private static GameObject CreatePrimitive(
            string name,
            PrimitiveType primitive,
            Transform parent,
            Vector3 position,
            Vector3 scale,
            Material material,
            Vector3? euler = null)
        {
            GameObject gameObject = GameObject.CreatePrimitive(primitive);
            gameObject.name = name;
            gameObject.transform.SetParent(parent, false);
            gameObject.transform.localPosition = position;
            gameObject.transform.localScale = scale;
            gameObject.transform.localRotation =
                Quaternion.Euler(euler ?? Vector3.zero);
            gameObject.GetComponent<Renderer>().sharedMaterial = material;
            Collider collider = gameObject.GetComponent<Collider>();
            if (collider != null)
            {
                Destroy(collider);
            }

            return gameObject;
        }
    }
}

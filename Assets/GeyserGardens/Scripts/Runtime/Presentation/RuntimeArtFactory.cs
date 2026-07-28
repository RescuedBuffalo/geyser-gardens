using System;
using System.Collections.Generic;
using GeyserGardens.Core;
using GeyserGardens.Runtime;
using UnityEngine;

namespace GeyserGardens.Presentation
{
    public sealed class ArtPalette
    {
        public Material Ground;
        public Material Path;
        public Material Basalt;
        public Material Pine;
        public Material Wood;
        public Material Metal;
        public Material SteamStable;
        public Material SteamWarm;
        public Material SteamCritical;
        public Material Damaged;
        public Material Bison;
        public Material Fox;
        public Material Elk;
        public Material Bloom;
        public Material Prismatic;
        public Material Water;
        public Material VisitorA;
        public Material VisitorB;
        public Material VisitorC;
        public Material GhostValid;
        public Material GhostInvalid;
        public Material Particle;
        public Material RegionalGround;
        public Material RegionalMeadow;
        public Material RegionalForest;
        public Material RegionalHighlands;
        public Material RegionalThermal;
        public Material RegionalCanyon;
        public Material RegionalWater;
        public Material RegionalGrid;
        public Material RegionalBorder;
        public Material VisitorRoad;
        public Material VisitorRoadEdge;
        public Material VisitorTrail;
        public Material VisitorTrailEdge;
    }

    public sealed class RuntimeArtFactory
    {
        private readonly Transform _owner;
        private Mesh _coneMesh;
        private GameObject _gridOverlay;
        private GameObject _blastOverlay;
        private GameObject _legacyVisitorPathRoot;

        public RuntimeArtFactory(Transform owner)
        {
            _owner = owner;
            Palette = CreatePalette();
        }

        public ArtPalette Palette { get; }

        public void BuildEnvironment(
            Transform parent,
            out GeyserView geyser,
            out KioskView kiosk,
            out Vector3[] visitorRoute)
        {
            GameObject ground = CreatePart(
                "Pine Basin Placement Surface",
                PrimitiveType.Cube,
                parent,
                new Vector3(0f, -0.55f, 0f),
                new Vector3(52f, 1f, 44f),
                Palette.Ground,
                keepCollider: true);
            ground.GetComponent<Renderer>().enabled = false;
            ground.isStatic = true;

            visitorRoute = new[]
            {
                new Vector3(-21f, 0f, -13f),
                new Vector3(-12f, 0f, -12f),
                new Vector3(-4f, 0f, -15f),
                new Vector3(7f, 0f, -12f),
                new Vector3(15f, 0f, -7f),
                new Vector3(19f, 0f, 2f),
                new Vector3(15f, 0f, 10f),
                new Vector3(7f, 0f, 15f),
                new Vector3(-4f, 0f, 16f),
                new Vector3(-14f, 0f, 11f),
                new Vector3(-20f, 0f, 3f)
            };

            _legacyVisitorPathRoot =
                new GameObject("Legacy First Meadow Visitor Loop");
            _legacyVisitorPathRoot.transform.SetParent(parent, false);
            for (int i = 0; i < visitorRoute.Length; i++)
            {
                Vector3 from = visitorRoute[i];
                Vector3 to = visitorRoute[(i + 1) % visitorRoute.Length];
                CreatePathSegment(
                    _legacyVisitorPathRoot.transform,
                    from,
                    to,
                    0.55f);
            }

            _gridOverlay = new GameObject("Planning Grid");
            _gridOverlay.transform.SetParent(parent, false);
            BuildGrid(_gridOverlay.transform);
            _gridOverlay.SetActive(false);

            _blastOverlay = new GameObject("Geyser Safety Ring");
            _blastOverlay.transform.SetParent(parent, false);
            BuildBlastRing(_blastOverlay.transform, 7.5f);
            _blastOverlay.SetActive(false);

            Vector3[] treePositions =
            {
                new Vector3(-22f, 0f, -7f), new Vector3(-18f, 0f, 4f),
                new Vector3(-22f, 0f, 11f), new Vector3(-12f, 0f, 17f),
                new Vector3(-6f, 0f, 17f), new Vector3(6f, 0f, 18f),
                new Vector3(15f, 0f, 18f), new Vector3(23f, 0f, 8f),
                new Vector3(23f, 0f, -5f), new Vector3(13f, 0f, -18f),
                new Vector3(5f, 0f, -18f), new Vector3(-7f, 0f, -18f),
                new Vector3(-15f, 0f, -18f), new Vector3(-16f, 0f, 9f),
                new Vector3(16f, 0f, 8f), new Vector3(11f, 0f, 11f)
            };

            for (int i = 0; i < treePositions.Length; i++)
            {
                float scale = 0.8f + (i % 4) * 0.12f;
                CreateTree(parent, treePositions[i], scale);
            }

            GameObject geyserObject = new GameObject("Old Faithful Source");
            geyserObject.transform.SetParent(parent, false);
            geyserObject.transform.localPosition = Vector3.zero;
            geyser = geyserObject.AddComponent<GeyserView>();
            BuildGeyser(geyserObject.transform, geyser);

            GameObject kioskObject = new GameObject("Steamlight Kiosk");
            kioskObject.transform.SetParent(parent, false);
            kioskObject.transform.localPosition = new Vector3(-14f, 0f, -11.5f);
            kiosk = kioskObject.AddComponent<KioskView>();
            BuildKiosk(kioskObject.transform, kiosk);

            BuildEntrance(parent, visitorRoute[0]);
            BuildBisonMeadow(parent);
            BuildHabitatDecor(parent);
        }

        public void SetPlanningOverlay(bool showGrid, bool showBlastRing)
        {
            if (_gridOverlay != null)
            {
                _gridOverlay.SetActive(showGrid);
            }

            if (_blastOverlay != null)
            {
                _blastOverlay.SetActive(showBlastRing);
            }
        }

        public void SetLegacyVisitorPathVisible(bool visible)
        {
            if (_legacyVisitorPathRoot != null &&
                _legacyVisitorPathRoot.activeSelf != visible)
            {
                _legacyVisitorPathRoot.SetActive(visible);
            }
        }

        public StructureView CreateStructure(
            Transform parent,
            StructureState state,
            Vector3 worldPosition)
        {
            GameObject root = new GameObject(
                $"{ParkTuning.DisplayName(state.Kind)} #{state.Id}");
            root.transform.SetParent(parent, false);
            root.transform.position = worldPosition;
            root.transform.rotation = Quaternion.Euler(
                0f,
                state.IsVisitorWay
                    ? 0f
                    : state.RotationQuarterTurns * 90f,
                0f);

            StructureView view = root.AddComponent<StructureView>();
            view.Initialize(state.Id, state.Kind, Palette);

            switch (state.Kind)
            {
                case BuildKind.Pipe:
                    BuildPipe(root.transform, view);
                    view.ConfigureCollider(new Vector3(2f, 0.7f, 2f), new Vector3(0f, 0.35f, 0f));
                    break;
                case BuildKind.ManualVent:
                    BuildVent(root.transform, view);
                    view.ConfigureCollider(new Vector3(1.6f, 3f, 1.6f), new Vector3(0f, 1.5f, 0f));
                    break;
                case BuildKind.PowerHub:
                    BuildHub(root.transform, view);
                    view.ConfigureCollider(new Vector3(2.4f, 2.6f, 2.4f), new Vector3(0f, 1.3f, 0f));
                    break;
                case BuildKind.ViewingPlatform:
                    BuildPlatform(root.transform, view);
                    view.ConfigureCollider(new Vector3(3.8f, 1.2f, 3.8f), new Vector3(0f, 0.6f, 0f));
                    break;
                case BuildKind.Beacon:
                    BuildBeacon(root.transform, view);
                    view.ConfigureCollider(new Vector3(1.2f, 3.2f, 1.2f), new Vector3(0f, 1.6f, 0f));
                    break;
                case BuildKind.BisonWhistle:
                    BuildWhistle(root.transform, view);
                    view.ConfigureCollider(new Vector3(2f, 2.8f, 2f), new Vector3(0f, 1.4f, 0f));
                    break;
                case BuildKind.RangerStation:
                    BuildRangerStation(root.transform, view);
                    view.ConfigureCollider(new Vector3(3f, 3.6f, 3f), new Vector3(0f, 1.8f, 0f));
                    break;
                case BuildKind.FoxFlute:
                    BuildFoxFlute(root.transform, view);
                    view.ConfigureCollider(new Vector3(2f, 3f, 2f), new Vector3(0f, 1.5f, 0f));
                    break;
                case BuildKind.BloomVent:
                    BuildBloomVent(root.transform, view);
                    view.ConfigureCollider(new Vector3(2.4f, 2.4f, 2.4f), new Vector3(0f, 1.2f, 0f));
                    break;
                case BuildKind.VisitorCenter:
                    BuildVisitorCenter(root.transform, view);
                    view.ConfigureCollider(new Vector3(4f, 3.6f, 3.4f), new Vector3(0f, 1.8f, 0f));
                    break;
                case BuildKind.RestShelter:
                    BuildRestShelter(root.transform, view);
                    view.ConfigureCollider(new Vector3(3.6f, 2.8f, 3.2f), new Vector3(0f, 1.4f, 0f));
                    break;
                case BuildKind.SiphonTank:
                    BuildSiphonTank(root.transform, view);
                    view.ConfigureCollider(new Vector3(2.5f, 3.5f, 2.5f), new Vector3(0f, 1.75f, 0f));
                    break;
                case BuildKind.ApexReservoir:
                    BuildApex(root.transform, view);
                    view.ConfigureCollider(new Vector3(4f, 5f, 4f), new Vector3(0f, 2.5f, 0f));
                    break;
                case BuildKind.ParkRoad:
                    BuildVisitorWay(root.transform, view, road: true);
                    view.ConfigureCollider(
                        new Vector3(4f, 0.8f, 4f),
                        new Vector3(0f, 0.35f, 0f));
                    break;
                case BuildKind.RangerTrail:
                    BuildVisitorWay(root.transform, view, road: false);
                    view.ConfigureCollider(
                        new Vector3(2.8f, 0.8f, 2.8f),
                        new Vector3(0f, 0.35f, 0f));
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            return view;
        }

        public TouristAgent CreateTourist(
            Transform parent,
            ParkWorld world,
            int index,
            Vector3 start,
            Vector3[] route)
        {
            GameObject root = new GameObject($"Visitor {index + 1:00}");
            root.transform.SetParent(parent, false);
            root.transform.position = start + new Vector3(index * 0.15f, 0f, 0f);

            Material shirt = index % 3 == 0
                ? Palette.VisitorA
                : index % 3 == 1
                    ? Palette.VisitorB
                    : Palette.VisitorC;

            Transform body = CreatePart(
                "Body",
                PrimitiveType.Capsule,
                root.transform,
                new Vector3(0f, 0.72f, 0f),
                new Vector3(0.45f, 0.72f, 0.45f),
                shirt).transform;
            CreatePart(
                "Head",
                PrimitiveType.Sphere,
                root.transform,
                new Vector3(0f, 1.55f, 0f),
                Vector3.one * 0.42f,
                Palette.Wood);
            CreatePart(
                "Backpack",
                PrimitiveType.Cube,
                body,
                new Vector3(0f, 0.1f, -0.52f),
                new Vector3(0.55f, 0.7f, 0.25f),
                Palette.Basalt);

            TouristAgent agent = root.AddComponent<TouristAgent>();
            agent.Initialize(world, index, route);
            return agent;
        }

        public RestorationParcelView CreateRestorationParcelView(
            Transform parent,
            ParcelDefinition parcel)
        {
            GameObject root = new GameObject($"Restoration Parcel - {parcel.DisplayName}");
            root.transform.SetParent(parent, false);
            float width =
                (parcel.MaxX - parcel.MinX + 1) * ParkTuning.GridSize;
            float depth =
                (parcel.MaxZ - parcel.MinZ + 1) * ParkTuning.GridSize;
            root.transform.position = new Vector3(
                (parcel.MinX + parcel.MaxX) * ParkTuning.GridSize * 0.5f,
                0.08f,
                (parcel.MinZ + parcel.MaxZ) * ParkTuning.GridSize * 0.5f);

            List<Renderer> borders = new List<Renderer>
            {
                CreatePart(
                    "North Recovery Boundary",
                    PrimitiveType.Cube,
                    root.transform,
                    new Vector3(0f, 0f, depth * 0.5f),
                    new Vector3(width, 0.025f, 0.075f),
                    Palette.RegionalGrid).GetComponent<Renderer>(),
                CreatePart(
                    "South Recovery Boundary",
                    PrimitiveType.Cube,
                    root.transform,
                    new Vector3(0f, 0f, -depth * 0.5f),
                    new Vector3(width, 0.025f, 0.075f),
                    Palette.RegionalGrid).GetComponent<Renderer>(),
                CreatePart(
                    "West Recovery Boundary",
                    PrimitiveType.Cube,
                    root.transform,
                    new Vector3(-width * 0.5f, 0f, 0f),
                    new Vector3(0.075f, 0.025f, depth),
                    Palette.RegionalGrid).GetComponent<Renderer>(),
                CreatePart(
                    "East Recovery Boundary",
                    PrimitiveType.Cube,
                    root.transform,
                    new Vector3(width * 0.5f, 0f, 0f),
                    new Vector3(0.075f, 0.025f, depth),
                    Palette.RegionalGrid).GetComponent<Renderer>()
            };

            GameObject gatePost = CreatePart(
                "Access Gate Post",
                PrimitiveType.Cube,
                root.transform,
                new Vector3(0f, 0.75f, -depth * 0.5f),
                new Vector3(0.18f, 1.5f, 0.18f),
                Palette.Metal);
            GameObject gate = CreatePart(
                "Access Gate",
                PrimitiveType.Cube,
                gatePost.transform,
                new Vector3(1.1f, 0.45f, 0f),
                new Vector3(2.2f, 0.16f, 0.16f),
                Palette.Damaged);

            Transform stability = CreatePart(
                "Stability Bar",
                PrimitiveType.Cube,
                root.transform,
                new Vector3(-1.1f, 0.7f, depth * 0.5f - 0.45f),
                new Vector3(0.25f, 1f, 0.25f),
                Palette.SteamStable).transform;
            Transform habitat = CreatePart(
                "Habitat Bar",
                PrimitiveType.Cube,
                root.transform,
                new Vector3(0f, 0.7f, depth * 0.5f - 0.45f),
                new Vector3(0.25f, 1f, 0.25f),
                Palette.Bloom).transform;
            Transform disturbance = CreatePart(
                "Quiet Ground Bar",
                PrimitiveType.Cube,
                root.transform,
                new Vector3(1.1f, 0.7f, depth * 0.5f - 0.45f),
                new Vector3(0.25f, 1f, 0.25f),
                Palette.Water).transform;
            Renderer beacon = CreatePart(
                "Parcel Health Beacon",
                PrimitiveType.Sphere,
                root.transform,
                new Vector3(0f, 2.25f, depth * 0.5f - 0.45f),
                Vector3.one * 0.42f,
                Palette.SteamWarm).GetComponent<Renderer>();
            GameObject scar = CreatePart(
                "Persistent Steam Scar",
                PrimitiveType.Cylinder,
                root.transform,
                new Vector3(width * 0.22f, 0.06f, 0f),
                new Vector3(1.6f, 0.06f, 1.1f),
                Palette.Damaged);
            GameObject crew = CreatePart(
                "Field Crew Marker",
                PrimitiveType.Capsule,
                root.transform,
                new Vector3(-width * 0.22f, 0.8f, 0f),
                new Vector3(0.48f, 0.8f, 0.48f),
                Palette.VisitorA);
            CreatePart(
                "Crew Pack",
                PrimitiveType.Cube,
                crew.transform,
                new Vector3(0f, 0f, -0.55f),
                new Vector3(0.55f, 0.65f, 0.25f),
                Palette.Basalt);
            GameObject committed = CreatePart(
                "Committed Parcel Marker",
                PrimitiveType.Cylinder,
                root.transform,
                new Vector3(0f, 0.4f, 0f),
                new Vector3(0.65f, 0.08f, 0.65f),
                Palette.Prismatic);
            GameObject ecologyStatus = CreatePart(
                "Ecology Status Ring",
                PrimitiveType.Cylinder,
                root.transform,
                new Vector3(0f, 0.12f, depth * 0.5f - 1.55f),
                new Vector3(0.9f, 0.05f, 0.9f),
                Palette.Bloom);
            GameObject habitatProject = CreatePart(
                "Habitat Project Marker",
                PrimitiveType.Cylinder,
                root.transform,
                new Vector3(-width * 0.22f, 0.12f, 0f),
                new Vector3(1.15f, 0.05f, 1.15f),
                Palette.Water);
            GameObject bisonPresence = CreatePart(
                "Bison Territory Presence",
                PrimitiveType.Cube,
                root.transform,
                new Vector3(-1.25f, 0.55f, depth * 0.5f - 1.55f),
                new Vector3(0.42f, 0.75f, 0.42f),
                Palette.Bison);
            GameObject foxPresence = CreatePart(
                "Red Fox Territory Presence",
                PrimitiveType.Cube,
                root.transform,
                new Vector3(0f, 0.55f, depth * 0.5f - 1.55f),
                new Vector3(0.42f, 0.75f, 0.42f),
                Palette.Fox);
            GameObject elkPresence = CreatePart(
                "Elk Territory Presence",
                PrimitiveType.Cube,
                root.transform,
                new Vector3(1.25f, 0.55f, depth * 0.5f - 1.55f),
                new Vector3(0.42f, 0.75f, 0.42f),
                Palette.Elk);

            RestorationParcelView view =
                root.AddComponent<RestorationParcelView>();
            view.Initialize(
                parcel.Id,
                Palette,
                borders,
                gate.transform,
                gate.GetComponent<Renderer>(),
                stability,
                habitat,
                disturbance,
                beacon,
                scar,
                crew,
                committed,
                ecologyStatus,
                habitatProject,
                bisonPresence,
                foxPresence,
                elkPresence);
            root.SetActive(false);
            return view;
        }

        public BisonAgent CreateBison(Transform parent, ParkWorld world)
        {
            GameObject root =
                new GameObject("Juniper - First Reintroduced Bison");
            root.transform.SetParent(parent, false);
            root.transform.position = new Vector3(11f, 0f, 7f);
            GameObject leadVisual = new GameObject("Juniper");
            leadVisual.transform.SetParent(root.transform, false);

            LowPolyAnimalRig rig =
                LowPolyAnimalFactory.BuildBison(
                    leadVisual.transform,
                    Palette);
            Transform body = rig.Body;
            Transform shoulder = rig.Shoulder;
            Transform head = rig.Head;

            GameObject labelObject = new GameObject("Juniper Nameplate");
            labelObject.transform.SetParent(leadVisual.transform, false);
            labelObject.transform.localPosition =
                new Vector3(0f, 3.15f, 0f);
            labelObject.transform.localRotation =
                Quaternion.Euler(45f, 0f, 0f);
            TextMesh label = labelObject.AddComponent<TextMesh>();
            label.text = "JUNIPER";
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.fontSize = 28;
            label.characterSize = 0.09f;
            label.color = new Color(1f, 0.9f, 0.66f);

            List<Transform> followers = CreateHerdFollowers(
                leadVisual.transform,
                root.transform,
                new[]
                {
                    new Vector3(-3.1f, 0f, -2.1f),
                    new Vector3(-4.4f, 0f, 1.4f),
                    new Vector3(-1.7f, 0f, 3.5f),
                    new Vector3(2.5f, 0f, 3f),
                    new Vector3(4.4f, 0f, 0.7f),
                    new Vector3(3.2f, 0f, -2.7f),
                    new Vector3(-5f, 0f, -3.7f),
                    new Vector3(0.3f, 0f, 5.1f),
                    new Vector3(5.1f, 0f, 4f)
                },
                new[]
                {
                    0.88f,
                    0.82f,
                    0.62f,
                    0.92f,
                    0.78f,
                    0.66f,
                    0.86f,
                    0.72f,
                    0.9f
                },
                "Bison");
            RepresentativeWildlifeHerd herd =
                root.AddComponent<RepresentativeWildlifeHerd>();
            herd.Initialize(WildlifeSpecies.Bison, followers);
            BisonAgent agent = root.AddComponent<BisonAgent>();
            agent.Initialize(world, body, shoulder, head);
            return agent;
        }

        public WildlifeAgent CreateFox(Transform parent, ParkWorld world)
        {
            GameObject root = new GameObject("Red Fox");
            root.transform.SetParent(parent, false);
            root.transform.position = new Vector3(-15f, 0f, 8f);
            GameObject leadVisual = new GameObject("Lead Red Fox");
            leadVisual.transform.SetParent(root.transform, false);

            LowPolyAnimalFactory.BuildFox(
                leadVisual.transform,
                Palette);

            List<Transform> followers = CreateHerdFollowers(
                leadVisual.transform,
                root.transform,
                new[]
                {
                    new Vector3(-2f, 0f, 1.4f),
                    new Vector3(1.8f, 0f, 1.8f),
                    new Vector3(-0.8f, 0f, -2.1f)
                },
                new[] { 0.82f, 0.68f, 0.74f },
                "Fox");
            RepresentativeWildlifeHerd herd =
                root.AddComponent<RepresentativeWildlifeHerd>();
            herd.Initialize(WildlifeSpecies.RedFox, followers);
            WildlifeAgent agent = root.AddComponent<WildlifeAgent>();
            agent.Initialize(
                world,
                WildlifeSpecies.RedFox,
                new[]
                {
                    new Vector3(-15f, 0f, 8f),
                    new Vector3(-10f, 0f, 13f),
                    new Vector3(-6f, 0f, 9f),
                    new Vector3(-14f, 0f, 3f),
                    new Vector3(-23f, 0f, 17f)
                });
            return agent;
        }

        public WildlifeAgent CreateElk(Transform parent, ParkWorld world)
        {
            GameObject root = new GameObject("Elk");
            root.transform.SetParent(parent, false);
            root.transform.position = new Vector3(16f, 0f, -8f);
            GameObject leadVisual = new GameObject("Lead Elk");
            leadVisual.transform.SetParent(root.transform, false);

            LowPolyAnimalFactory.BuildElk(
                leadVisual.transform,
                Palette,
                antlered: true);

            List<Transform> followers = CreateHerdFollowers(
                leadVisual.transform,
                root.transform,
                new[]
                {
                    new Vector3(-2.4f, 0f, -1.4f),
                    new Vector3(-3.7f, 0f, 1f),
                    new Vector3(-1.5f, 0f, 2.5f),
                    new Vector3(1.1f, 0f, 2.9f),
                    new Vector3(3.2f, 0f, 1.7f),
                    new Vector3(3.8f, 0f, -1f),
                    new Vector3(1.8f, 0f, -2.8f),
                    new Vector3(-1f, 0f, -3.4f),
                    new Vector3(-4.9f, 0f, -1.9f),
                    new Vector3(-4.6f, 0f, 3.2f),
                    new Vector3(0.1f, 0f, 4.7f),
                    new Vector3(4.8f, 0f, 3.5f),
                    new Vector3(4.9f, 0f, -3.3f)
                },
                new[]
                {
                    0.9f,
                    0.78f,
                    0.62f,
                    0.84f,
                    0.72f,
                    0.92f,
                    0.66f,
                    0.8f,
                    0.58f,
                    0.86f,
                    0.7f,
                    0.88f,
                    0.64f
                },
                "Elk");
            RepresentativeWildlifeHerd herd =
                root.AddComponent<RepresentativeWildlifeHerd>();
            herd.Initialize(WildlifeSpecies.Elk, followers);
            WildlifeAgent agent = root.AddComponent<WildlifeAgent>();
            agent.Initialize(
                world,
                WildlifeSpecies.Elk,
                new[]
                {
                    new Vector3(16f, 0f, -8f),
                    new Vector3(11f, 0f, -12f),
                    new Vector3(7f, 0f, -9f),
                    new Vector3(14f, 0f, -4f),
                    new Vector3(23f, 0f, -18f)
                });
            return agent;
        }

        private static List<Transform> CreateHerdFollowers(
            Transform leadVisual,
            Transform parent,
            Vector3[] positions,
            float[] scales,
            string memberName)
        {
            List<Transform> followers =
                new List<Transform>(positions.Length);
            for (int i = 0; i < positions.Length; i++)
            {
                GameObject follower =
                    UnityEngine.Object.Instantiate(
                        leadVisual.gameObject,
                        parent,
                        false);
                follower.name = $"{memberName} Herd Member {i + 2}";
                follower.transform.localPosition = positions[i];
                follower.transform.localRotation =
                    Quaternion.Euler(
                        0f,
                        (i * 137f + positions[i].x * 11f) % 360f,
                        0f);
                follower.transform.localScale =
                    Vector3.one * scales[Mathf.Min(i, scales.Length - 1)];
                Transform nameplate =
                    follower.transform.Find("Juniper Nameplate");
                if (nameplate != null)
                {
                    nameplate.gameObject.SetActive(false);
                }
                followers.Add(follower.transform);
            }

            return followers;
        }

        public GameObject CreatePlacementGhost(Transform parent)
        {
            GameObject ghost = new GameObject("Placement Ghost");
            ghost.transform.SetParent(parent, false);
            float radius = YellowstoneContinuousMap.TileRadius * 0.86f;
            for (int side = 0; side < 6; side++)
            {
                float startAngle = (30f + side * 60f) * Mathf.Deg2Rad;
                float endAngle = (30f + (side + 1) * 60f) * Mathf.Deg2Rad;
                Vector3 start = new Vector3(
                    Mathf.Cos(startAngle) * radius,
                    0.28f,
                    Mathf.Sin(startAngle) * radius);
                Vector3 end = new Vector3(
                    Mathf.Cos(endAngle) * radius,
                    0.28f,
                    Mathf.Sin(endAngle) * radius);
                Vector3 delta = end - start;
                GameObject edge = CreatePart(
                    $"Land edge {side + 1}",
                    PrimitiveType.Cube,
                    ghost.transform,
                    (start + end) * 0.5f,
                    new Vector3(0.18f, 0.12f, delta.magnitude),
                    Palette.GhostValid);
                edge.transform.localRotation = Quaternion.Euler(
                    0f,
                    Mathf.Atan2(delta.x, delta.z) * Mathf.Rad2Deg,
                    0f);
                Collider collider = edge.GetComponent<Collider>();
                if (collider != null)
                {
                    UnityEngine.Object.Destroy(collider);
                }
            }

            ghost.SetActive(false);
            return ghost;
        }

        public void SetGhostValidity(GameObject ghost, bool valid)
        {
            Renderer[] renderers =
                ghost.GetComponentsInChildren<Renderer>(includeInactive: true);
            for (int i = 0; i < renderers.Length; i++)
            {
                renderers[i].sharedMaterial =
                    valid ? Palette.GhostValid : Palette.GhostInvalid;
            }
        }

        private ArtPalette CreatePalette()
        {
            return new ArtPalette
            {
                Ground = LoadOrCreate("Materials/GG_Ground", new Color(0.12f, 0.25f, 0.18f), 0f, 0.05f),
                Path = LoadOrCreate("Materials/GG_Path", new Color(0.48f, 0.36f, 0.23f), 0f, 0.08f),
                Basalt = LoadOrCreate("Materials/GG_Basalt", new Color(0.075f, 0.09f, 0.11f), 0.1f, 0.25f),
                Pine = LoadOrCreate("Materials/GG_Pine", new Color(0.055f, 0.33f, 0.19f), 0f, 0.05f),
                Wood = LoadOrCreate("Materials/GG_Wood", new Color(0.38f, 0.22f, 0.12f), 0f, 0.1f),
                Metal = LoadOrCreate("Materials/GG_Metal", new Color(0.16f, 0.2f, 0.24f), 0.75f, 0.5f),
                SteamStable = LoadOrCreate(
                    "Materials/GG_SteamStable",
                    new Color(0.05f, 0.75f, 0.72f),
                    0.2f,
                    0.65f,
                    new Color(0.05f, 0.8f, 0.78f) * 2.2f),
                SteamWarm = LoadOrCreate(
                    "Materials/GG_SteamWarm",
                    new Color(1f, 0.48f, 0.08f),
                    0.15f,
                    0.6f,
                    new Color(1f, 0.32f, 0.03f) * 2f),
                SteamCritical = LoadOrCreate(
                    "Materials/GG_SteamCritical",
                    new Color(0.72f, 0.12f, 0.95f),
                    0.2f,
                    0.7f,
                    new Color(0.9f, 0.08f, 1f) * 2.8f),
                Damaged = LoadOrCreate("Materials/GG_Damaged", new Color(0.3f, 0.08f, 0.05f), 0.25f, 0.2f),
                Bison = LoadOrCreate("Materials/GG_Bison", new Color(0.2f, 0.105f, 0.055f), 0f, 0.18f),
                Fox = LoadOrCreate(
                    "Materials/GG_Fox",
                    new Color(0.83f, 0.24f, 0.055f),
                    0f,
                    0.16f),
                Elk = LoadOrCreate(
                    "Materials/GG_Elk",
                    new Color(0.34f, 0.2f, 0.095f),
                    0f,
                    0.14f),
                Bloom = LoadOrCreate(
                    "Materials/GG_Bloom",
                    new Color(0.3f, 0.95f, 0.46f),
                    0f,
                    0.35f,
                    new Color(0.1f, 0.8f, 0.28f) * 1.5f),
                Prismatic = LoadOrCreate(
                    "Materials/GG_Prismatic",
                    new Color(0.75f, 0.22f, 1f),
                    0.35f,
                    0.8f,
                    new Color(0.65f, 0.12f, 1f) * 2.4f),
                Water = LoadOrCreate(
                    "Materials/GG_Water",
                    new Color(0.03f, 0.42f, 0.52f),
                    0.1f,
                    0.85f,
                    new Color(0.02f, 0.3f, 0.4f)),
                VisitorA = LoadOrCreate("Materials/GG_VisitorA", new Color(0.95f, 0.25f, 0.3f), 0f, 0.2f),
                VisitorB = LoadOrCreate("Materials/GG_VisitorB", new Color(0.22f, 0.55f, 0.95f), 0f, 0.2f),
                VisitorC = LoadOrCreate("Materials/GG_VisitorC", new Color(0.95f, 0.75f, 0.15f), 0f, 0.2f),
                GhostValid = LoadOrCreate(
                    "Materials/GG_GhostValid",
                    new Color(0.1f, 1f, 0.55f),
                    0f,
                    0.3f,
                    new Color(0.1f, 1f, 0.55f) * 1.5f),
                GhostInvalid = LoadOrCreate(
                    "Materials/GG_GhostInvalid",
                    new Color(1f, 0.12f, 0.1f),
                    0f,
                    0.3f,
                    new Color(1f, 0.08f, 0.05f) * 1.5f),
                Particle = LoadOrCreate(
                    "Materials/GG_Particle",
                    new Color(0.75f, 1f, 1f),
                    0f,
                    0f,
                    new Color(0.5f, 1f, 1f)),
                RegionalGround = LoadOrCreate(
                    "Materials/GG_RegionalGround",
                    new Color(0.4f, 0.45f, 0.27f),
                    0f,
                    0.04f,
                    new Color(0.34f, 0.39f, 0.2f)),
                RegionalMeadow = LoadOrCreate(
                    "Materials/GG_RegionalMeadow",
                    new Color(0.48f, 0.59f, 0.3f),
                    0f,
                    0.04f,
                    new Color(0.4f, 0.52f, 0.22f)),
                RegionalForest = LoadOrCreate(
                    "Materials/GG_RegionalForest",
                    new Color(0.22f, 0.45f, 0.25f),
                    0f,
                    0.03f,
                    new Color(0.15f, 0.34f, 0.18f)),
                RegionalHighlands = LoadOrCreate(
                    "Materials/GG_RegionalHighlands",
                    new Color(0.42f, 0.45f, 0.34f),
                    0f,
                    0.03f,
                    new Color(0.34f, 0.36f, 0.28f)),
                RegionalThermal = LoadOrCreate(
                    "Materials/GG_RegionalThermal",
                    new Color(0.67f, 0.58f, 0.4f),
                    0f,
                    0.04f,
                    new Color(0.55f, 0.43f, 0.25f)),
                RegionalCanyon = LoadOrCreate(
                    "Materials/GG_RegionalCanyon",
                    new Color(0.58f, 0.31f, 0.18f),
                    0f,
                    0.04f,
                    new Color(0.5f, 0.22f, 0.1f)),
                RegionalWater = LoadOrCreate(
                    "Materials/GG_RegionalWater",
                    new Color(0.06f, 0.5f, 0.62f),
                    0f,
                    0.18f,
                    new Color(0.03f, 0.4f, 0.54f)),
                RegionalGrid = LoadOrCreate(
                    "Materials/GG_RegionalGrid",
                    new Color(0.42f, 0.43f, 0.29f),
                    0f,
                    0.02f,
                    new Color(0.24f, 0.24f, 0.14f)),
                RegionalBorder = LoadOrCreate(
                    "Materials/GG_RegionalBorder",
                    new Color(0.88f, 0.79f, 0.5f),
                    0f,
                    0.02f,
                    new Color(0.68f, 0.56f, 0.25f)),
                VisitorRoad = LoadOrCreate(
                    "Materials/GG_VisitorRoad",
                    new Color(0.69f, 0.57f, 0.39f),
                    0f,
                    0.08f,
                    new Color(0.58f, 0.45f, 0.29f)),
                VisitorRoadEdge = LoadOrCreate(
                    "Materials/GG_VisitorRoadEdge",
                    new Color(0.88f, 0.79f, 0.6f),
                    0f,
                    0.04f,
                    new Color(0.76f, 0.65f, 0.45f)),
                VisitorTrail = LoadOrCreate(
                    "Materials/GG_VisitorTrail",
                    new Color(0.62f, 0.38f, 0.2f),
                    0f,
                    0.05f,
                    new Color(0.5f, 0.28f, 0.13f)),
                VisitorTrailEdge = LoadOrCreate(
                    "Materials/GG_VisitorTrailEdge",
                    new Color(0.25f, 0.43f, 0.24f),
                    0f,
                    0.03f,
                    new Color(0.17f, 0.34f, 0.18f))
            };
        }

        private static Material LoadOrCreate(
            string resourcesPath,
            Color color,
            float metallic,
            float smoothness,
            Color? emission = null)
        {
            Material material = Resources.Load<Material>(resourcesPath);
            if (material != null)
            {
                return material;
            }

            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
            {
                shader = Shader.Find("Universal Render Pipeline/Unlit");
            }

            material = new Material(shader)
            {
                name = $"Runtime {resourcesPath.Substring(resourcesPath.LastIndexOf('/') + 1)}",
                enableInstancing = true
            };

            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor("_BaseColor", color);
            }
            else
            {
                material.color = color;
            }

            if (material.HasProperty("_Metallic"))
            {
                material.SetFloat("_Metallic", metallic);
            }

            if (material.HasProperty("_Smoothness"))
            {
                material.SetFloat("_Smoothness", smoothness);
            }

            if (emission.HasValue && material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", emission.Value);
            }

            return material;
        }

        private void BuildGrid(Transform parent)
        {
            for (int x = -ParkTuning.GridHalfWidth; x <= ParkTuning.GridHalfWidth; x++)
            {
                CreatePart(
                    $"Grid X {x}",
                    PrimitiveType.Cube,
                    parent,
                    new Vector3(x * ParkTuning.GridSize, 0.015f, 0f),
                    new Vector3(0.025f, 0.02f, ParkTuning.GridHalfHeight * ParkTuning.GridSize * 2f),
                    Palette.Basalt);
            }

            for (int z = -ParkTuning.GridHalfHeight; z <= ParkTuning.GridHalfHeight; z++)
            {
                CreatePart(
                    $"Grid Z {z}",
                    PrimitiveType.Cube,
                    parent,
                    new Vector3(0f, 0.016f, z * ParkTuning.GridSize),
                    new Vector3(ParkTuning.GridHalfWidth * ParkTuning.GridSize * 2f, 0.02f, 0.025f),
                    Palette.Basalt);
            }
        }

        private void BuildBlastRing(Transform parent, float radius)
        {
            const int segmentCount = 24;
            for (int i = 0; i < segmentCount; i++)
            {
                float angle = i * Mathf.PI * 2f / segmentCount;
                float nextAngle = (i + 1) * Mathf.PI * 2f / segmentCount;
                Vector3 a = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius;
                Vector3 b = new Vector3(Mathf.Cos(nextAngle), 0f, Mathf.Sin(nextAngle)) * radius;
                Vector3 center = (a + b) * 0.5f;
                float length = Vector3.Distance(a, b);
                float yaw = Mathf.Atan2(b.x - a.x, b.z - a.z) * Mathf.Rad2Deg;
                CreatePart(
                    $"Blast Ring {i + 1}",
                    PrimitiveType.Cube,
                    parent,
                    center + Vector3.up * 0.035f,
                    new Vector3(0.08f, 0.035f, length),
                    Palette.SteamWarm,
                    new Vector3(0f, yaw, 0f));
            }
        }

        private void BuildBorderCliffs(Transform parent)
        {
            for (int i = 0; i < 26; i++)
            {
                float x = -25f + i * 2f;
                CreateRock(parent, new Vector3(x, 0.2f + i % 3 * 0.12f, 21f), 1.2f + i % 4 * 0.15f);
                CreateRock(parent, new Vector3(x, 0.2f + (i + 1) % 3 * 0.12f, -21f), 1.1f + (i + 2) % 4 * 0.15f);
            }
        }

        private void BuildGeyser(Transform parent, GeyserView view)
        {
            Transform basin = CreatePart(
                "Hot Spring",
                PrimitiveType.Cylinder,
                parent,
                new Vector3(0f, 0.06f, 0f),
                new Vector3(3f, 0.12f, 3f),
                Palette.Water).transform;
            basin.localRotation = Quaternion.identity;
            view.SetPoolRenderer(basin.GetComponent<Renderer>());

            for (int i = 0; i < 14; i++)
            {
                float angle = i * Mathf.PI * 2f / 14f;
                float radius = 2.9f + (i % 2) * 0.22f;
                Vector3 position = new Vector3(
                    Mathf.Cos(angle) * radius,
                    0.28f,
                    Mathf.Sin(angle) * radius);
                CreatePart(
                    $"Basin Rock {i + 1}",
                    PrimitiveType.Cube,
                    parent,
                    position,
                    new Vector3(1.2f, 0.55f + (i % 3) * 0.12f, 0.75f),
                    Palette.Basalt,
                    new Vector3(0f, -angle * Mathf.Rad2Deg, (i % 2) * 6f));
            }

            GameObject steamObject = new GameObject("Geyser Steam");
            steamObject.transform.SetParent(parent, false);
            steamObject.transform.localPosition = new Vector3(0f, 0.25f, 0f);
            ParticleSystem particles = steamObject.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = particles.main;
            main.loop = true;
            main.playOnAwake = true;
            main.startLifetime = 1.8f;
            main.startSpeed = 2.2f;
            main.startSize = 0.45f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            ParticleSystem.EmissionModule emission = particles.emission;
            emission.rateOverTime = 4f;
            ParticleSystem.ShapeModule shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 11f;
            shape.radius = 0.32f;
            ParticleSystemRenderer particleRenderer = steamObject.GetComponent<ParticleSystemRenderer>();
            particleRenderer.sharedMaterial = Palette.Particle;
            view.SetParticles(particles);
        }

        private void BuildKiosk(Transform parent, KioskView view)
        {
            CreatePart(
                "Kiosk Body",
                PrimitiveType.Cube,
                parent,
                new Vector3(0f, 1.2f, 0f),
                new Vector3(3f, 2.4f, 2.2f),
                Palette.Wood);
            CreatePart(
                "Roof",
                PrimitiveType.Cube,
                parent,
                new Vector3(0f, 2.55f, 0f),
                new Vector3(3.45f, 0.35f, 2.65f),
                Palette.Basalt,
                new Vector3(0f, 0f, -5f));
            Renderer sign = CreatePart(
                "Powered Sign",
                PrimitiveType.Cube,
                parent,
                new Vector3(0f, 1.65f, -1.14f),
                new Vector3(2.15f, 0.55f, 0.12f),
                Palette.Metal).GetComponent<Renderer>();
            view.Initialize(sign, Palette);
        }

        private void BuildEntrance(Transform parent, Vector3 position)
        {
            GameObject entrance = new GameObject("Visitor Entrance");
            entrance.transform.SetParent(parent, false);
            entrance.transform.localPosition = position;
            for (int side = -1; side <= 1; side += 2)
            {
                CreatePart(
                    $"Entrance Post {side}",
                    PrimitiveType.Cube,
                    entrance.transform,
                    new Vector3(side * 1.3f, 1.4f, 0f),
                    new Vector3(0.35f, 2.8f, 0.35f),
                    Palette.Wood);
            }

            CreatePart(
                "Entrance Sign",
                PrimitiveType.Cube,
                entrance.transform,
                new Vector3(0f, 2.65f, 0f),
                new Vector3(3f, 0.65f, 0.3f),
                Palette.SteamStable);
        }

        private void BuildBisonMeadow(Transform parent)
        {
            for (int i = 0; i < 18; i++)
            {
                float angle = i * 2.39996f;
                float radius = 3f + (i % 5) * 0.8f;
                Vector3 position = new Vector3(
                    11f + Mathf.Cos(angle) * radius,
                    0.15f,
                    7f + Mathf.Sin(angle) * radius);
                CreatePart(
                    $"Grass Tuft {i + 1}",
                    PrimitiveType.Cube,
                    parent,
                    position,
                    new Vector3(0.12f, 0.3f + (i % 3) * 0.12f, 0.12f),
                    Palette.Pine,
                    new Vector3(i % 2 * 8f, angle * Mathf.Rad2Deg, i % 3 * 5f));
            }
        }

        private void BuildPipe(Transform parent, StructureView view)
        {
            Renderer foot = CreatePart(
                "Buried Steamline Foot",
                PrimitiveType.Cylinder,
                parent,
                new Vector3(0f, 0.035f, 0f),
                new Vector3(0.66f, 0.035f, 0.66f),
                Palette.SteamStable).GetComponent<Renderer>();
            Renderer junction = CreatePart(
                "Buried Steamline Junction",
                PrimitiveType.Sphere,
                parent,
                new Vector3(0f, 0.075f, 0f),
                Vector3.one * 0.26f,
                Palette.SteamStable).GetComponent<Renderer>();
            view.AddAccentRenderer(foot);
            view.AddAccentRenderer(junction);
            Vector3[] positions =
            {
                new Vector3(0.55f, 0.075f, 0f),
                new Vector3(-0.55f, 0.075f, 0f),
                new Vector3(0f, 0.075f, 0.55f),
                new Vector3(0f, 0.075f, -0.55f)
            };
            Vector3[] rotations =
            {
                new Vector3(0f, 0f, 90f),
                new Vector3(0f, 0f, 90f),
                new Vector3(90f, 0f, 0f),
                new Vector3(90f, 0f, 0f)
            };
            for (int i = 0; i < positions.Length; i++)
            {
                GameObject arm = CreatePart(
                    $"Pipe Arm {i + 1}",
                    PrimitiveType.Cylinder,
                    parent,
                    positions[i],
                    new Vector3(0.11f, 0.56f, 0.11f),
                    Palette.SteamStable,
                    rotations[i]);
                view.AddAccentRenderer(arm.GetComponent<Renderer>());
                view.AddPipeArm(arm);
            }
        }

        private void BuildVisitorWay(
            Transform parent,
            StructureView view,
            bool road)
        {
            Material surface = road
                ? Palette.VisitorRoad
                : Palette.VisitorTrail;
            Material edge = road
                ? Palette.VisitorRoadEdge
                : Palette.VisitorTrailEdge;
            float width = road ? 2.15f : 0.78f;
            float height = road ? 0.12f : 0.075f;
            CreatePart(
                road ? "Road Junction" : "Trail Junction",
                PrimitiveType.Cylinder,
                parent,
                new Vector3(0f, height * 0.5f, 0f),
                new Vector3(
                    road ? 2.5f : 1.05f,
                    height * 0.5f,
                    road ? 2.5f : 1.05f),
                surface);

            for (int direction = 0;
                 direction < YellowstoneContinuousMap.NeighborCount;
                 direction++)
            {
                YellowstoneHexCoordinate neighbor =
                    YellowstoneContinuousMap.Neighbor(
                        new YellowstoneHexCoordinate(0, 0),
                        direction);
                Vector2 offset =
                    YellowstoneContinuousMap.HexToWorld(neighbor);
                Vector2 normal = offset.normalized;
                float halfDistance = offset.magnitude * 0.5f;
                GameObject branch = CreatePart(
                    $"{(road ? "Road" : "Trail")} Branch {direction + 1}",
                    PrimitiveType.Cube,
                    parent,
                    new Vector3(
                        normal.x * halfDistance * 0.5f,
                        height * 0.5f,
                        normal.y * halfDistance * 0.5f),
                    new Vector3(
                        width,
                        height,
                        halfDistance + 0.35f),
                    surface,
                    new Vector3(
                        0f,
                        Mathf.Atan2(normal.x, normal.y) *
                        Mathf.Rad2Deg,
                        0f));
                view.AddVisitorWayBranch(branch);

                if (road)
                {
                    for (int shoulder = -1;
                         shoulder <= 1;
                         shoulder += 2)
                    {
                        CreatePart(
                            $"Road Shoulder {direction + 1} {shoulder}",
                            PrimitiveType.Cube,
                            branch.transform,
                            new Vector3(
                                shoulder * 0.46f,
                                0.3f,
                                0f),
                            new Vector3(0.055f, 0.35f, 0.96f),
                            edge);
                    }
                }
                else
                {
                    for (int stone = 0; stone < 3; stone++)
                    {
                        CreatePart(
                            $"Trail Edge Stone {direction + 1}-{stone + 1}",
                            PrimitiveType.Cube,
                            branch.transform,
                            new Vector3(
                                (stone + direction) % 2 == 0
                                    ? 0.54f
                                    : -0.54f,
                                0.2f,
                                -0.27f + stone * 0.27f),
                            new Vector3(0.13f, 0.35f, 0.065f),
                            edge,
                            new Vector3(
                                0f,
                                (stone - 1) * 8f,
                                4f));
                    }
                }

                branch.SetActive(false);
            }
        }

        private void BuildVent(Transform parent, StructureView view)
        {
            CreatePart(
                "Vent Base",
                PrimitiveType.Cylinder,
                parent,
                new Vector3(0f, 0.2f, 0f),
                new Vector3(0.85f, 0.2f, 0.85f),
                Palette.Basalt);
            Renderer stack = CreatePart(
                "Vent Stack",
                PrimitiveType.Cylinder,
                parent,
                new Vector3(0f, 1.35f, 0f),
                new Vector3(0.38f, 1.2f, 0.38f),
                Palette.Metal).GetComponent<Renderer>();
            Renderer cap = CreatePart(
                "Vent Cap",
                PrimitiveType.Cylinder,
                parent,
                new Vector3(0f, 2.55f, 0f),
                new Vector3(0.65f, 0.14f, 0.65f),
                Palette.Metal).GetComponent<Renderer>();
            view.AddAccentRenderer(stack);
            view.AddAccentRenderer(cap);
        }

        private void BuildHub(Transform parent, StructureView view)
        {
            CreatePart(
                "Hub Base",
                PrimitiveType.Cube,
                parent,
                new Vector3(0f, 0.28f, 0f),
                new Vector3(2.3f, 0.55f, 2.3f),
                Palette.Basalt);
            Renderer core = CreatePart(
                "Pressure Core",
                PrimitiveType.Cylinder,
                parent,
                new Vector3(0f, 1.15f, 0f),
                new Vector3(0.75f, 0.8f, 0.75f),
                Palette.Metal).GetComponent<Renderer>();
            Transform rotor = CreatePart(
                "Hub Rotor",
                PrimitiveType.Cube,
                parent,
                new Vector3(0f, 2.05f, 0f),
                new Vector3(2.2f, 0.16f, 0.32f),
                Palette.Metal).transform;
            view.AddAccentRenderer(core);
            view.AddAccentRenderer(rotor.GetComponent<Renderer>());
            view.SetAnimatedPart(rotor);
            view.CreateIndicator(new Vector3(0f, 2.45f, 0f));
        }

        private void BuildPlatform(Transform parent, StructureView view)
        {
            CreatePart(
                "Deck",
                PrimitiveType.Cube,
                parent,
                new Vector3(0f, 0.35f, 0f),
                new Vector3(3.8f, 0.45f, 3.8f),
                Palette.Wood);

            Vector3[] posts =
            {
                new Vector3(-1.65f, 1.05f, -1.65f),
                new Vector3(-1.65f, 1.05f, 1.65f),
                new Vector3(1.65f, 1.05f, -1.65f),
                new Vector3(1.65f, 1.05f, 1.65f)
            };
            for (int i = 0; i < posts.Length; i++)
            {
                CreatePart(
                    $"Rail Post {i + 1}",
                    PrimitiveType.Cube,
                    parent,
                    posts[i],
                    new Vector3(0.18f, 1.4f, 0.18f),
                    Palette.Metal);
            }

            Renderer marker = CreatePart(
                "Vista Marker",
                PrimitiveType.Cylinder,
                parent,
                new Vector3(0f, 0.62f, 0f),
                new Vector3(1.15f, 0.05f, 1.15f),
                Palette.SteamStable).GetComponent<Renderer>();
            view.AddAccentRenderer(marker);
            view.CreateIndicator(new Vector3(0f, 2.2f, 0f), connectionBound: false);
        }

        private void BuildBeacon(Transform parent, StructureView view)
        {
            CreatePart(
                "Beacon Base",
                PrimitiveType.Cylinder,
                parent,
                new Vector3(0f, 0.15f, 0f),
                new Vector3(0.55f, 0.15f, 0.55f),
                Palette.Basalt);
            CreatePart(
                "Beacon Post",
                PrimitiveType.Cylinder,
                parent,
                new Vector3(0f, 1.25f, 0f),
                new Vector3(0.15f, 1.2f, 0.15f),
                Palette.Metal);
            Renderer orb = CreatePart(
                "Beacon Orb",
                PrimitiveType.Sphere,
                parent,
                new Vector3(0f, 2.45f, 0f),
                Vector3.one * 0.55f,
                Palette.SteamStable).GetComponent<Renderer>();
            view.AddAccentRenderer(orb);
            view.CreateIndicator(new Vector3(0f, 2.45f, 0f), connectionBound: false);
        }

        private void BuildWhistle(Transform parent, StructureView view)
        {
            CreatePart(
                "Whistle Base",
                PrimitiveType.Cylinder,
                parent,
                new Vector3(0f, 0.18f, 0f),
                new Vector3(0.78f, 0.18f, 0.78f),
                Palette.Basalt);
            Renderer riser = CreatePart(
                "Whistle Riser",
                PrimitiveType.Cylinder,
                parent,
                new Vector3(0f, 1.1f, 0f),
                new Vector3(0.24f, 0.95f, 0.24f),
                Palette.Metal).GetComponent<Renderer>();
            Transform horn = CreatePart(
                "Bass Horn",
                PrimitiveType.Cylinder,
                parent,
                new Vector3(0.7f, 1.95f, 0f),
                new Vector3(0.42f, 0.85f, 0.42f),
                Palette.Metal,
                new Vector3(0f, 0f, 90f)).transform;
            view.AddAccentRenderer(riser);
            view.AddAccentRenderer(horn.GetComponent<Renderer>());
            view.SetAnimatedPart(horn);
            view.CreateIndicator(new Vector3(0f, 2.55f, 0f));
        }

        private void BuildRangerStation(Transform parent, StructureView view)
        {
            CreatePart(
                "Station Foundation",
                PrimitiveType.Cube,
                parent,
                new Vector3(0f, 0.2f, 0f),
                new Vector3(3f, 0.4f, 3f),
                Palette.Basalt);
            CreatePart(
                "Ranger Cabin",
                PrimitiveType.Cube,
                parent,
                new Vector3(0f, 1.3f, 0f),
                new Vector3(2.55f, 1.85f, 2.35f),
                Palette.Wood);
            CreatePart(
                "Station Roof",
                PrimitiveType.Cube,
                parent,
                new Vector3(0f, 2.38f, 0f),
                new Vector3(3f, 0.28f, 2.8f),
                Palette.Basalt,
                new Vector3(0f, 0f, -5f));
            Renderer sign = CreatePart(
                "Ranger Shield",
                PrimitiveType.Cube,
                parent,
                new Vector3(0f, 1.55f, -1.22f),
                new Vector3(0.9f, 0.85f, 0.12f),
                Palette.Metal).GetComponent<Renderer>();
            CreatePart(
                "Radio Mast",
                PrimitiveType.Cylinder,
                parent,
                new Vector3(0.72f, 3.1f, 0f),
                new Vector3(0.1f, 0.85f, 0.1f),
                Palette.Metal);
            Transform radar = CreatePart(
                "Emergency Radar",
                PrimitiveType.Cube,
                parent,
                new Vector3(0.72f, 3.82f, 0f),
                new Vector3(1.15f, 0.12f, 0.28f),
                Palette.Metal).transform;
            view.AddAccentRenderer(sign);
            view.AddAccentRenderer(radar.GetComponent<Renderer>());
            view.SetAnimatedPart(radar);
            view.CreateIndicator(
                new Vector3(-0.72f, 3.25f, 0f),
                connectionBound: false);
        }

        private void BuildFoxFlute(Transform parent, StructureView view)
        {
            CreatePart(
                "Flute Foundation",
                PrimitiveType.Cylinder,
                parent,
                new Vector3(0f, 0.2f, 0f),
                new Vector3(0.82f, 0.2f, 0.82f),
                Palette.Basalt);
            Renderer riser = CreatePart(
                "Copper Riser",
                PrimitiveType.Cylinder,
                parent,
                new Vector3(0f, 1.15f, 0f),
                new Vector3(0.22f, 1f, 0.22f),
                Palette.Fox).GetComponent<Renderer>();
            Transform horn = CreateConePart(
                "Fox Flute Horn",
                parent,
                new Vector3(0.65f, 2f, 0f),
                new Vector3(0.9f, 1.25f, 0.9f),
                Palette.Fox).transform;
            horn.localRotation = Quaternion.Euler(0f, 0f, -90f);
            Renderer tuner = CreatePart(
                "Frequency Tuner",
                PrimitiveType.Sphere,
                parent,
                new Vector3(-0.45f, 1.5f, 0f),
                Vector3.one * 0.48f,
                Palette.Prismatic).GetComponent<Renderer>();
            view.AddAccentRenderer(riser);
            view.AddAccentRenderer(horn.GetComponent<Renderer>());
            view.AddAccentRenderer(tuner);
            view.SetAnimatedPart(tuner.transform);
            view.CreateIndicator(new Vector3(0f, 2.75f, 0f));
        }

        private void BuildBloomVent(Transform parent, StructureView view)
        {
            CreatePart(
                "Bloom Manifold",
                PrimitiveType.Cylinder,
                parent,
                new Vector3(0f, 0.22f, 0f),
                new Vector3(0.95f, 0.22f, 0.95f),
                Palette.Basalt);
            Renderer stem = CreatePart(
                "Steam Stem",
                PrimitiveType.Cylinder,
                parent,
                new Vector3(0f, 1.1f, 0f),
                new Vector3(0.25f, 0.95f, 0.25f),
                Palette.Metal).GetComponent<Renderer>();
            Transform crown = CreatePart(
                "Bloom Crown",
                PrimitiveType.Sphere,
                parent,
                new Vector3(0f, 2.15f, 0f),
                Vector3.one * 0.72f,
                Palette.Bloom).transform;
            for (int petal = 0; petal < 8; petal++)
            {
                float angle = petal * Mathf.PI * 0.25f;
                CreatePart(
                    $"Habitat Petal {petal + 1}",
                    PrimitiveType.Sphere,
                    parent,
                    new Vector3(Mathf.Cos(angle) * 1.1f, 0.25f, Mathf.Sin(angle) * 1.1f),
                    new Vector3(0.55f, 0.16f, 0.3f),
                    petal % 2 == 0 ? Palette.Bloom : Palette.Prismatic,
                    new Vector3(0f, -angle * Mathf.Rad2Deg, 0f));
            }

            view.AddAccentRenderer(stem);
            view.AddAccentRenderer(crown.GetComponent<Renderer>());
            view.SetAnimatedPart(crown);
            view.CreateIndicator(new Vector3(0f, 2.75f, 0f));
        }

        private void BuildVisitorCenter(Transform parent, StructureView view)
        {
            CreatePart(
                "Center Foundation",
                PrimitiveType.Cube,
                parent,
                new Vector3(0f, 0.22f, 0f),
                new Vector3(4f, 0.44f, 3.4f),
                Palette.Basalt);
            CreatePart(
                "Visitor Hall",
                PrimitiveType.Cube,
                parent,
                new Vector3(0f, 1.35f, 0f),
                new Vector3(3.65f, 2.15f, 3f),
                Palette.Wood);
            CreatePart(
                "Green Roof",
                PrimitiveType.Cube,
                parent,
                new Vector3(0f, 2.65f, 0f),
                new Vector3(4.25f, 0.32f, 3.55f),
                Palette.Pine,
                new Vector3(0f, 0f, -4f));
            Renderer sign = CreatePart(
                "Welcome Display",
                PrimitiveType.Cube,
                parent,
                new Vector3(0f, 1.55f, -1.58f),
                new Vector3(2.6f, 0.72f, 0.12f),
                Palette.Metal).GetComponent<Renderer>();
            for (int side = -1; side <= 1; side += 2)
            {
                CreatePart(
                    $"Solar Awning {side}",
                    PrimitiveType.Cube,
                    parent,
                    new Vector3(side * 1.35f, 2.92f, 0f),
                    new Vector3(1.2f, 0.08f, 2.2f),
                    Palette.SteamStable,
                    new Vector3(0f, 0f, side * 10f));
            }

            view.AddAccentRenderer(sign);
            view.CreateIndicator(new Vector3(0f, 3.2f, 0f), connectionBound: false);
        }

        private void BuildRestShelter(Transform parent, StructureView view)
        {
            CreatePart(
                "Shelter Deck",
                PrimitiveType.Cube,
                parent,
                new Vector3(0f, 0.22f, 0f),
                new Vector3(3.6f, 0.35f, 3.2f),
                Palette.Wood);
            for (int side = -1; side <= 1; side += 2)
            {
                CreatePart(
                    $"Shelter Post {side}",
                    PrimitiveType.Cube,
                    parent,
                    new Vector3(side * 1.35f, 1.35f, 0.95f),
                    new Vector3(0.2f, 2.5f, 0.2f),
                    Palette.Metal);
                CreatePart(
                    $"Bench {side}",
                    PrimitiveType.Cube,
                    parent,
                    new Vector3(side * 0.85f, 0.65f, 0f),
                    new Vector3(1.15f, 0.18f, 0.55f),
                    Palette.Wood);
            }

            Renderer roof = CreatePart(
                "Shelter Canopy",
                PrimitiveType.Cube,
                parent,
                new Vector3(0f, 2.65f, 0f),
                new Vector3(3.8f, 0.28f, 3.5f),
                Palette.Metal,
                new Vector3(0f, 0f, -7f)).GetComponent<Renderer>();
            Transform lantern = CreatePart(
                "Steamlight Lantern",
                PrimitiveType.Sphere,
                parent,
                new Vector3(0f, 2.35f, 0f),
                Vector3.one * 0.48f,
                Palette.SteamStable).transform;
            view.AddAccentRenderer(roof);
            view.AddAccentRenderer(lantern.GetComponent<Renderer>());
            view.SetAnimatedPart(lantern);
            view.CreateIndicator(new Vector3(0f, 2.35f, 0f), connectionBound: false);
        }

        private void BuildSiphonTank(Transform parent, StructureView view)
        {
            CreatePart(
                "Tank Foot",
                PrimitiveType.Cylinder,
                parent,
                new Vector3(0f, 0.18f, 0f),
                new Vector3(1.05f, 0.18f, 1.05f),
                Palette.Basalt);
            Renderer tank = CreatePart(
                "Pressure Tank",
                PrimitiveType.Cylinder,
                parent,
                new Vector3(0f, 1.75f, 0f),
                new Vector3(0.9f, 1.55f, 0.9f),
                Palette.Metal).GetComponent<Renderer>();
            for (int ring = 0; ring < 3; ring++)
            {
                Renderer band = CreatePart(
                    $"Tank Band {ring + 1}",
                    PrimitiveType.Cylinder,
                    parent,
                    new Vector3(0f, 0.65f + ring * 1.05f, 0f),
                    new Vector3(0.98f, 0.08f, 0.98f),
                    Palette.SteamStable).GetComponent<Renderer>();
                view.AddAccentRenderer(band);
            }

            Transform gauge = CreatePart(
                "Tank Gauge",
                PrimitiveType.Cube,
                parent,
                new Vector3(0f, 2f, -0.98f),
                new Vector3(0.72f, 0.72f, 0.14f),
                Palette.Prismatic).transform;
            view.AddAccentRenderer(tank);
            view.AddAccentRenderer(gauge.GetComponent<Renderer>());
            view.SetAnimatedPart(gauge);
            view.CreateIndicator(new Vector3(0f, 3.55f, 0f));
        }

        private void BuildApex(Transform parent, StructureView view)
        {
            CreatePart(
                "Apex Basin",
                PrimitiveType.Cylinder,
                parent,
                new Vector3(0f, 0.25f, 0f),
                new Vector3(1.9f, 0.25f, 1.9f),
                Palette.Basalt);
            for (int pylon = 0; pylon < 4; pylon++)
            {
                float angle = pylon * Mathf.PI * 0.5f;
                Renderer renderer = CreatePart(
                    $"Apex Pylon {pylon + 1}",
                    PrimitiveType.Cylinder,
                    parent,
                    new Vector3(Mathf.Cos(angle) * 1.5f, 1.65f, Mathf.Sin(angle) * 1.5f),
                    new Vector3(0.22f, 1.45f, 0.22f),
                    Palette.Metal).GetComponent<Renderer>();
                view.AddAccentRenderer(renderer);
            }

            Transform crystal = CreateConePart(
                "Prismatic Core",
                parent,
                new Vector3(0f, 2.55f, 0f),
                new Vector3(1.55f, 3.8f, 1.55f),
                Palette.Prismatic).transform;
            crystal.localRotation = Quaternion.Euler(180f, 0f, 0f);
            Renderer halo = CreatePart(
                "Apex Halo",
                PrimitiveType.Cylinder,
                parent,
                new Vector3(0f, 4.15f, 0f),
                new Vector3(1.45f, 0.08f, 1.45f),
                Palette.SteamStable).GetComponent<Renderer>();
            view.AddAccentRenderer(crystal.GetComponent<Renderer>());
            view.AddAccentRenderer(halo);
            view.SetAnimatedPart(halo.transform);
            view.CreateIndicator(new Vector3(0f, 4.8f, 0f));
        }

        private void BuildHabitatDecor(Transform parent)
        {
            Vector3[] patchCenters =
            {
                new Vector3(-11f, 0f, 8f),
                new Vector3(14f, 0f, -8f),
                new Vector3(-8f, 0f, -10f)
            };
            for (int patch = 0; patch < patchCenters.Length; patch++)
            {
                for (int flower = 0; flower < 12; flower++)
                {
                    float angle = flower * 2.39996f;
                    float radius = 0.8f + flower % 4 * 0.55f;
                    Vector3 position =
                        patchCenters[patch] +
                        new Vector3(
                            Mathf.Cos(angle) * radius,
                            0.16f,
                            Mathf.Sin(angle) * radius);
                    CreatePart(
                        $"Wildflower {patch + 1}-{flower + 1}",
                        PrimitiveType.Sphere,
                        parent,
                        position,
                        Vector3.one * (0.12f + flower % 3 * 0.035f),
                        flower % 3 == 0
                            ? Palette.Prismatic
                            : flower % 3 == 1
                                ? Palette.Bloom
                                : Palette.SteamWarm);
                }
            }

            CreatePart(
                "Fallen Lodgepole",
                PrimitiveType.Cylinder,
                parent,
                new Vector3(-18f, 0.38f, -4f),
                new Vector3(0.38f, 3.8f, 0.38f),
                Palette.Wood,
                new Vector3(0f, 0f, 88f));
            for (int stone = 0; stone < 9; stone++)
            {
                CreateRock(
                    parent,
                    new Vector3(-24f + stone * 1.2f, 0.05f, 3f + Mathf.Sin(stone) * 0.7f),
                    0.45f + stone % 3 * 0.1f);
            }
        }

        private void CreatePathSegment(Transform parent, Vector3 from, Vector3 to, float width)
        {
            Vector3 center = (from + to) * 0.5f;
            float length = Vector3.Distance(from, to);
            float yaw = Mathf.Atan2(to.x - from.x, to.z - from.z) * Mathf.Rad2Deg;
            CreatePart(
                "Visitor Path",
                PrimitiveType.Cube,
                parent,
                center + Vector3.up * 0.04f,
                new Vector3(width, 0.08f, length),
                Palette.RegionalCanyon,
                new Vector3(0f, yaw, 0f));
        }

        private void CreateTree(Transform parent, Vector3 position, float scale)
        {
            GameObject root = new GameObject("Low-Poly Pine");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = position;
            root.transform.localScale = Vector3.one * scale;
            CreatePart(
                "Trunk",
                PrimitiveType.Cylinder,
                root.transform,
                new Vector3(0f, 1.2f, 0f),
                new Vector3(0.28f, 1.2f, 0.28f),
                Palette.Wood);
            CreateConePart(
                "Lower Needles",
                root.transform,
                new Vector3(0f, 2.7f, 0f),
                new Vector3(2.2f, 2.8f, 2.2f),
                Palette.Pine);
            CreateConePart(
                "Upper Needles",
                root.transform,
                new Vector3(0f, 4.1f, 0f),
                new Vector3(1.45f, 2.3f, 1.45f),
                Palette.Pine);
        }

        private void CreateRock(Transform parent, Vector3 position, float scale)
        {
            CreatePart(
                "Basalt Outcrop",
                PrimitiveType.Cube,
                parent,
                position,
                new Vector3(scale, scale * 0.75f, scale * 0.9f),
                Palette.Basalt,
                new Vector3((scale * 17f) % 14f, (position.x * 11f) % 90f, (scale * 23f) % 11f));
        }

        private GameObject CreateConePart(
            string name,
            Transform parent,
            Vector3 localPosition,
            Vector3 localScale,
            Material material)
        {
            GameObject gameObject = new GameObject(name);
            gameObject.transform.SetParent(parent, false);
            gameObject.transform.localPosition = localPosition;
            gameObject.transform.localScale = localScale;
            MeshFilter filter = gameObject.AddComponent<MeshFilter>();
            filter.sharedMesh = GetConeMesh();
            MeshRenderer renderer = gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            return gameObject;
        }

        private Mesh GetConeMesh()
        {
            if (_coneMesh != null)
            {
                return _coneMesh;
            }

            const int sides = 8;
            List<Vector3> vertices = new List<Vector3>();
            List<int> triangles = new List<int>();
            vertices.Add(new Vector3(0f, 0.5f, 0f));
            vertices.Add(new Vector3(0f, -0.5f, 0f));

            for (int i = 0; i < sides; i++)
            {
                float angle = i * Mathf.PI * 2f / sides;
                vertices.Add(new Vector3(Mathf.Cos(angle) * 0.5f, -0.5f, Mathf.Sin(angle) * 0.5f));
            }

            for (int i = 0; i < sides; i++)
            {
                int current = 2 + i;
                int next = 2 + (i + 1) % sides;
                triangles.Add(0);
                triangles.Add(next);
                triangles.Add(current);
                triangles.Add(1);
                triangles.Add(current);
                triangles.Add(next);
            }

            _coneMesh = new Mesh { name = "GG Low-Poly Cone" };
            _coneMesh.SetVertices(vertices);
            _coneMesh.SetTriangles(triangles, 0);
            _coneMesh.RecalculateNormals();
            _coneMesh.RecalculateBounds();
            return _coneMesh;
        }

        private static GameObject CreatePart(
            string name,
            PrimitiveType primitiveType,
            Transform parent,
            Vector3 localPosition,
            Vector3 localScale,
            Material material,
            Vector3? localEulerAngles = null,
            bool keepCollider = false)
        {
            GameObject gameObject = GameObject.CreatePrimitive(primitiveType);
            gameObject.name = name;
            gameObject.transform.SetParent(parent, false);
            gameObject.transform.localPosition = localPosition;
            gameObject.transform.localScale = localScale;
            gameObject.transform.localRotation = Quaternion.Euler(localEulerAngles ?? Vector3.zero);
            gameObject.GetComponent<Renderer>().sharedMaterial = material;

            if (!keepCollider)
            {
                Collider collider = gameObject.GetComponent<Collider>();
                if (collider != null)
                {
                    UnityEngine.Object.Destroy(collider);
                }
            }

            return gameObject;
        }
    }
}

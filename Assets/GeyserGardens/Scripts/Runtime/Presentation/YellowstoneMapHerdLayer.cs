using System;
using System.Collections.Generic;
using GeyserGardens.Core;
using UnityEngine;

namespace GeyserGardens.Presentation
{
    public enum YellowstoneMapHerdKind
    {
        Bison,
        Elk,
        FoxFamily,
        CanadaGeese
    }

    [DisallowMultipleComponent]
    public sealed class YellowstoneMapHerdLayer : MonoBehaviour
    {
        private readonly Dictionary<YellowstoneMapHerdKind, YellowstoneMapHerdActor>
            _actors =
                new Dictionary<YellowstoneMapHerdKind, YellowstoneMapHerdActor>();

        public int ActorCount => _actors.Count;

        public static YellowstoneMapHerdLayer Create(
            Transform parent,
            ArtPalette palette)
        {
            GameObject root = new GameObject("Moving Yellowstone Wildlife");
            root.transform.SetParent(parent, false);
            YellowstoneMapHerdLayer layer =
                root.AddComponent<YellowstoneMapHerdLayer>();
            layer.Build(palette);
            return layer;
        }

        public YellowstoneMapHerdActor Actor(YellowstoneMapHerdKind kind)
        {
            return _actors.TryGetValue(
                kind,
                out YellowstoneMapHerdActor actor)
                ? actor
                : null;
        }

        public void Refresh(
            RewildingSnapshot rewilding,
            FirstMeadowSnapshot firstMeadow,
            LivingYellowstoneSnapshot livingYellowstone,
            AnimalLivesSnapshot animalLives,
            bool foxAvailable,
            bool elkAvailable,
            float deltaTime)
        {
            WildlifeSpeciesSnapshot bison =
                rewilding.Wildlife(WildlifeSpecies.Bison);
            WildlifeSpeciesSnapshot fox =
                rewilding.Wildlife(WildlifeSpecies.RedFox);
            WildlifeSpeciesSnapshot elk =
                rewilding.Wildlife(WildlifeSpecies.Elk);

            int bisonCount = rewilding.IsAvailable
                ? RepresentativeWildlifeHerd.CountForPopulation(
                    WildlifeSpecies.Bison,
                    bison.TotalPopulation,
                    bison.TotalPopulation >= 0.15f)
                : Mathf.Clamp(firstMeadow.HerdMemberCount, 0, 5);
            int foxCount = rewilding.IsAvailable
                ? RepresentativeWildlifeHerd.CountForPopulation(
                    WildlifeSpecies.RedFox,
                    fox.TotalPopulation,
                    foxAvailable && fox.TotalPopulation >= 0.15f)
                : foxAvailable
                    ? 3
                    : 0;
            int elkCount = rewilding.IsAvailable
                ? RepresentativeWildlifeHerd.CountForPopulation(
                    WildlifeSpecies.Elk,
                    elk.TotalPopulation,
                    elkAvailable && elk.TotalPopulation >= 0.15f)
                : elkAvailable
                    ? 8
                    : 0;
            int gooseCount = GooseCount(rewilding.Season);
            if (animalLives.IsAvailable)
            {
                bisonCount = Mathf.Max(
                    bisonCount,
                    Mathf.Min(20, animalLives.LivingCount));
            }

            ApplyLivingDestination(
                YellowstoneMapHerdKind.Bison,
                livingYellowstone.Wildlife(
                    YellowstoneWildlifeGroup.Bison));
            ApplyLivingDestination(
                YellowstoneMapHerdKind.Elk,
                livingYellowstone.Wildlife(
                    YellowstoneWildlifeGroup.Elk));
            ApplyLivingDestination(
                YellowstoneMapHerdKind.FoxFamily,
                livingYellowstone.Wildlife(
                    YellowstoneWildlifeGroup.RedFoxFamily));
            ApplyLivingDestination(
                YellowstoneMapHerdKind.CanadaGeese,
                livingYellowstone.Wildlife(
                    YellowstoneWildlifeGroup.CanadaGeese));

            _actors[YellowstoneMapHerdKind.Bison]
                .BindNamedHerd(animalLives);
            _actors[YellowstoneMapHerdKind.Bison].Tick(
                deltaTime,
                bisonCount,
                rewilding.IsAvailable && bison.IsMigrating);
            _actors[YellowstoneMapHerdKind.FoxFamily].Tick(
                deltaTime,
                foxCount,
                rewilding.IsAvailable && fox.IsMigrating);
            _actors[YellowstoneMapHerdKind.Elk].Tick(
                deltaTime,
                elkCount,
                rewilding.IsAvailable && elk.IsMigrating);
            _actors[YellowstoneMapHerdKind.CanadaGeese].Tick(
                deltaTime,
                gooseCount,
                rewilding.Season == EcologySeason.Spring ||
                rewilding.Season == EcologySeason.Autumn);
        }

        private void ApplyLivingDestination(
            YellowstoneMapHerdKind kind,
            YellowstoneWildlifeDestinationSnapshot destination)
        {
            bool hasDestination = destination.HasDestination;
            Vector3 position = Vector3.zero;
            if (hasDestination)
            {
                Vector2 point = YellowstoneContinuousMap.HexToWorld(
                    destination.Coordinate);
                position = new Vector3(point.x, 0f, point.y);
            }

            _actors[kind].SetPriorityDestination(
                hasDestination,
                position);
        }

        private void Build(ArtPalette palette)
        {
            AddActor(
                YellowstoneMapHerdKind.Bison,
                palette,
                20,
                4.4f,
                Route(
                    "hayden-valley",
                    "grand-canyon",
                    "lamar-valley",
                    "tower",
                    "washburn"),
                startIndex: 2);
            AddActor(
                YellowstoneMapHerdKind.Elk,
                palette,
                14,
                5.4f,
                Route(
                    "hayden-valley",
                    "washburn",
                    "gallatin",
                    "mammoth",
                    "madison"),
                startIndex: 1);
            AddActor(
                YellowstoneMapHerdKind.FoxFamily,
                palette,
                4,
                3.8f,
                Route(
                    "lamar-valley",
                    "tower",
                    "grand-canyon",
                    "hayden-valley",
                    "norris",
                    "madison"),
                startIndex: 0);
            AddActor(
                YellowstoneMapHerdKind.CanadaGeese,
                palette,
                14,
                10.5f,
                Route(
                    "yellowstone-lake",
                    "west-thumb"),
                startIndex: 0);
        }

        private void AddActor(
            YellowstoneMapHerdKind kind,
            ArtPalette palette,
            int maximumMembers,
            float speed,
            Vector3[] route,
            int startIndex)
        {
            YellowstoneMapHerdActor actor =
                YellowstoneMapHerdActor.Create(
                    transform,
                    kind,
                    palette,
                    maximumMembers,
                    speed,
                    route,
                    startIndex);
            _actors.Add(kind, actor);
        }

        private static Vector3[] Route(params string[] regionIds)
        {
            Vector3[] route = new Vector3[regionIds.Length];
            IReadOnlyList<YellowstoneRegionDefinition> regions =
                YellowstoneWorldLayout.Regions;
            for (int routeIndex = 0;
                 routeIndex < regionIds.Length;
                 routeIndex++)
            {
                bool found = false;
                for (int regionIndex = 0;
                     regionIndex < regions.Count;
                     regionIndex++)
                {
                    if (!string.Equals(
                            regions[regionIndex].Id,
                            regionIds[routeIndex],
                            StringComparison.Ordinal))
                    {
                        continue;
                    }

                    route[routeIndex] = regions[regionIndex].WorldPosition;
                    found = true;
                    break;
                }

                if (!found)
                {
                    throw new InvalidOperationException(
                        $"Unknown Yellowstone herd-route region " +
                        $"{regionIds[routeIndex]}.");
                }
            }

            return route;
        }

        private static int GooseCount(EcologySeason season)
        {
            switch (season)
            {
                case EcologySeason.Spring:
                    return 14;
                case EcologySeason.Summer:
                    return 10;
                case EcologySeason.Autumn:
                    return 12;
                default:
                    return 7;
            }
        }
    }

    [DisallowMultipleComponent]
    public sealed class YellowstoneMapHerdActor : MonoBehaviour
    {
        private sealed class MemberVisual
        {
            public GameObject Root;
            public Vector3 FormationOffset;
            public Vector3 BaseScale;
            public Transform LeftWing;
            public Transform RightWing;
            public Transform Body;
            public Transform Shoulder;
            public Transform Head;
            public Quaternion HeadBaseRotation;
            public Vector3 BodyBaseScale;
            public Vector3 ShoulderBaseScale;
            public TextMesh Nameplate;
            public GameObject ConditionMarker;
            public string AnimalId;
            public string GivenName;
            public string MotherId;
            public AnimalActivity Activity;
            public AnimalLifeStage Stage;
            public float Health;
            public float Phase;

            public bool IsNamed =>
                !string.IsNullOrEmpty(AnimalId);
        }

        private readonly List<MemberVisual> _members =
            new List<MemberVisual>();
        private YellowstoneMapHerdKind _kind;
        private Vector3[] _route;
        private float _speed;
        private int _targetIndex;
        private int _visibleMemberCount;
        private Camera _camera;
        private GameObject _mapMarker;
        private bool _hasPriorityDestination;
        private Vector3 _priorityDestination;
        private bool _isSettled;

        public YellowstoneMapHerdKind Kind => _kind;
        public int VisibleMemberCount => _visibleMemberCount;
        public int NamedMemberCount { get; private set; }
        public bool IsTravelling { get; private set; }
        public bool HasPriorityDestination => _hasPriorityDestination;
        public Vector3 PriorityDestination => _priorityDestination;

        public Transform NamedMember(string animalId)
        {
            MemberVisual member = FindNamedMember(animalId);
            return member == null ? null : member.Root.transform;
        }

        public AnimalActivity NamedMemberActivity(string animalId)
        {
            MemberVisual member = FindNamedMember(animalId);
            return member == null
                ? AnimalActivity.Grazing
                : member.Activity;
        }

        public void BindNamedHerd(AnimalLivesSnapshot snapshot)
        {
            if (_kind != YellowstoneMapHerdKind.Bison)
            {
                return;
            }

            int slot = 0;
            if (snapshot.IsAvailable)
            {
                for (int i = 0;
                     i < snapshot.Animals.Count &&
                     slot < _members.Count;
                     i++)
                {
                    AnimalLifeSnapshot animal = snapshot.Animals[i];
                    if (!animal.Alive ||
                        animal.Species != WildlifeSpecies.Bison)
                    {
                        continue;
                    }

                    MemberVisual member = _members[slot++];
                    member.AnimalId = animal.AnimalId;
                    member.GivenName = animal.GivenName;
                    member.MotherId = animal.MotherId;
                    member.Activity = animal.Activity;
                    member.Stage = animal.Stage;
                    member.Health = animal.Health;
                    member.BaseScale =
                        Vector3.one * NamedScale(animal);
                    member.Root.name =
                        $"Cottonwood Herd - {animal.GivenName}";
                    if (member.Nameplate != null)
                    {
                        member.Nameplate.text =
                            $"{animal.GivenName.ToUpperInvariant()}\n" +
                            AnimalLivesSystem.ActivityName(
                                    animal.Activity)
                                .ToUpperInvariant();
                        member.Nameplate.color = animal.Health < 55f
                            ? new Color(1f, 0.63f, 0.28f)
                            : animal.IsYoung
                                ? new Color(0.75f, 1f, 0.72f)
                                : new Color(1f, 0.91f, 0.62f);
                    }
                }
            }

            NamedMemberCount = slot;
            for (int i = slot; i < _members.Count; i++)
            {
                ClearNamedBinding(_members[i], i);
            }

            for (int i = 0; i < NamedMemberCount; i++)
            {
                MemberVisual member = _members[i];
                MemberVisual mother =
                    FindNamedMember(member.MotherId);
                if (mother != null && member.Stage != AnimalLifeStage.Adult)
                {
                    float side =
                        StableSide(member.AnimalId) < 0 ? -1f : 1f;
                    float distance =
                        member.Stage == AnimalLifeStage.Calf
                            ? 1.05f
                            : 1.5f;
                    member.FormationOffset =
                        mother.FormationOffset +
                        new Vector3(
                            side * distance,
                            0f,
                            -distance * 0.82f);
                }
                else
                {
                    member.FormationOffset =
                        FormationOffset(_kind, i);
                }
            }
        }

        public static YellowstoneMapHerdActor Create(
            Transform parent,
            YellowstoneMapHerdKind kind,
            ArtPalette palette,
            int maximumMembers,
            float speed,
            Vector3[] route,
            int startIndex)
        {
            GameObject root = new GameObject($"{DisplayName(kind)} Group");
            root.transform.SetParent(parent, false);
            YellowstoneMapHerdActor actor =
                root.AddComponent<YellowstoneMapHerdActor>();
            actor.Initialize(
                kind,
                palette,
                maximumMembers,
                speed,
                route,
                startIndex);
            return actor;
        }

        public void Tick(
            float deltaTime,
            int visibleMembers,
            bool migrating)
        {
            _visibleMemberCount = Mathf.Clamp(
                visibleMembers,
                0,
                _members.Count);
            IsTravelling = false;
            if (_visibleMemberCount > 0 && deltaTime > 0f)
            {
                IsTravelling = MoveAlongRoute(deltaTime, migrating);
            }

            RefreshMemberPresentation();
        }

        public void SetPriorityDestination(
            bool hasDestination,
            Vector3 destination)
        {
            if (_hasPriorityDestination != hasDestination ||
                (hasDestination &&
                 (_priorityDestination - destination).sqrMagnitude > 0.01f))
            {
                _isSettled = false;
            }

            _hasPriorityDestination = hasDestination;
            _priorityDestination = destination;
        }

        private void Initialize(
            YellowstoneMapHerdKind kind,
            ArtPalette palette,
            int maximumMembers,
            float speed,
            Vector3[] route,
            int startIndex)
        {
            _kind = kind;
            _speed = speed;
            _route = route;
            _mapMarker = Part(
                "Moving Herd Map Marker",
                PrimitiveType.Cylinder,
                transform,
                new Vector3(
                    0f,
                    kind == YellowstoneMapHerdKind.CanadaGeese
                        ? -4.84f
                        : 0.03f,
                    0f),
                new Vector3(3.2f, 0.035f, 3.2f),
                MarkerMaterial(kind, palette));
            int safeStart = Mathf.Clamp(startIndex, 0, route.Length - 1);
            transform.position = GroundedPosition(route[safeStart]);
            _targetIndex = (safeStart + 1) % route.Length;
            for (int i = 0; i < maximumMembers; i++)
            {
                _members.Add(
                    CreateMember(
                        palette,
                        i,
                        FormationOffset(kind, i),
                        MemberScale(kind, i)));
            }

            _visibleMemberCount = 0;
            RefreshMemberPresentation();
        }

        private bool MoveAlongRoute(float deltaTime, bool migrating)
        {
            if (_hasPriorityDestination && _isSettled)
            {
                transform.position = GroundedPosition(
                    _priorityDestination,
                    landed: true);
                return false;
            }

            Vector3 target = _hasPriorityDestination
                ? GroundedPosition(_priorityDestination, landed: false)
                : GroundedPosition(_route[_targetIndex], landed: false);
            Vector3 delta = target - transform.position;
            float distance = delta.magnitude;
            if (_hasPriorityDestination && distance <= 1.25f)
            {
                _isSettled = true;
                transform.position = GroundedPosition(
                    _priorityDestination,
                    landed: true);
                return false;
            }

            if (!_hasPriorityDestination && distance <= 1.25f)
            {
                _targetIndex = (_targetIndex + 1) % _route.Length;
                target = GroundedPosition(
                    _route[_targetIndex],
                    landed: false);
                delta = target - transform.position;
                distance = delta.magnitude;
            }

            if (distance <= 0.001f)
            {
                return false;
            }

            float movementSpeed = _speed * (migrating ? 1.65f : 1f);
            Vector3 direction = delta / distance;
            transform.position +=
                direction *
                Mathf.Min(distance, movementSpeed * deltaTime);
            Vector3 flatDirection =
                new Vector3(direction.x, 0f, direction.z);
            if (flatDirection.sqrMagnitude > 0.001f)
            {
                transform.rotation =
                    Quaternion.Slerp(
                        transform.rotation,
                        Quaternion.LookRotation(
                            flatDirection.normalized,
                            Vector3.up),
                        deltaTime * 2.8f);
            }

            Vector3 grounded = GroundedPosition(
                transform.position,
                landed: false);
            transform.position =
                new Vector3(
                    transform.position.x,
                    grounded.y,
                    transform.position.z);
            return distance > 1.25f;
        }

        private void RefreshMemberPresentation()
        {
            if (_camera == null)
            {
                _camera = Camera.main;
            }

            bool localCamera =
                _camera != null &&
                _camera.orthographic &&
                _camera.orthographicSize < 32f;
            bool useLocalProxy =
                _kind != YellowstoneMapHerdKind.CanadaGeese &&
                localCamera &&
                new Vector2(
                    transform.position.x,
                    transform.position.z).magnitude < 32f;
            bool mapScale =
                _camera != null &&
                _camera.orthographic &&
                _camera.orthographicSize >= 32f;
            bool atlas =
                _camera != null &&
                _camera.orthographic &&
                _camera.orthographicSize >= 75f;
            float atlasScale = atlas ? 2.15f : mapScale ? 1.25f : 1f;
            bool markerVisible = _visibleMemberCount > 0 && mapScale;
            if (_mapMarker.activeSelf != markerVisible)
            {
                _mapMarker.SetActive(markerVisible);
            }

            if (markerVisible)
            {
                Vector3 markerPosition = _mapMarker.transform.localPosition;
                markerPosition.y =
                    _kind == YellowstoneMapHerdKind.CanadaGeese
                        ? _isSettled
                            ? -0.34f
                            : -4.84f
                        : 0.03f;
                _mapMarker.transform.localPosition = markerPosition;
                float markerScale = atlas ? 1.35f : 1f;
                _mapMarker.transform.localScale =
                    new Vector3(
                        3.2f * markerScale,
                        0.035f,
                        3.2f * markerScale);
            }

            float time = Time.unscaledTime;
            for (int i = 0; i < _members.Count; i++)
            {
                MemberVisual member = _members[i];
                bool visible = i < _visibleMemberCount && !useLocalProxy;
                if (member.Root.activeSelf != visible)
                {
                    member.Root.SetActive(visible);
                }

                if (!visible)
                {
                    SetNamedDetailsVisible(member, false, false);
                    continue;
                }

                bool showName =
                    member.IsNamed &&
                    _camera != null &&
                    _camera.orthographic &&
                    _camera.orthographicSize <= 46f;
                bool showCondition =
                    member.IsNamed &&
                    member.Health < 55f &&
                    !atlas;
                SetNamedDetailsVisible(
                    member,
                    showName,
                    showCondition);

                AnimalActivity activity = member.IsNamed
                    ? member.Activity
                    : IsTravelling
                        ? AnimalActivity.Traveling
                        : AnimalActivity.Grazing;
                float stride =
                    Mathf.Sin(time * (2.1f + i % 4 * 0.14f) + member.Phase);
                Vector3 offset = member.FormationOffset;
                float gaitAmount =
                    activity == AnimalActivity.Traveling ? 1f :
                    activity == AnimalActivity.Grazing ? 0.18f :
                    activity == AnimalActivity.Drinking ? 0.08f :
                    activity == AnimalActivity.KeepingWatch ? 0.12f :
                    0.03f;
                float groundedOffset =
                    activity == AnimalActivity.Resting ||
                    activity == AnimalActivity.SeekingCare
                        ? -0.22f
                        : 0f;
                member.Root.transform.localPosition =
                    offset +
                    new Vector3(
                        Mathf.Sin(time * 0.29f + member.Phase) *
                        0.10f *
                        gaitAmount,
                        _kind == YellowstoneMapHerdKind.CanadaGeese
                            ? Mathf.Sin(time * 1.3f + member.Phase) * 0.25f
                            : groundedOffset +
                              stride * 0.045f * gaitAmount,
                        Mathf.Cos(time * 0.24f + member.Phase) *
                        0.08f *
                        gaitAmount);
                member.Root.transform.localRotation =
                    Quaternion.Euler(
                        0f,
                        activity == AnimalActivity.KeepingWatch
                            ? Mathf.Sin(
                                  time * 0.48f + member.Phase) * 13f
                            : stride * 3.5f * gaitAmount,
                        0f);
                float breathe =
                    1f + Mathf.Sin(time * 1.8f + member.Phase) * 0.018f;
                float restingHeight =
                    activity == AnimalActivity.Resting ||
                    activity == AnimalActivity.SeekingCare
                        ? 0.78f
                        : 1f;
                member.Root.transform.localScale =
                    new Vector3(
                        member.BaseScale.x * atlasScale,
                        member.BaseScale.y *
                        atlasScale *
                        breathe *
                        restingHeight,
                        member.BaseScale.z * atlasScale);
                RefreshBisonPose(member, activity, time);
                if (member.LeftWing != null && member.RightWing != null)
                {
                    float flap = _isSettled
                        ? 0f
                        : Mathf.Sin(time * 7.5f + member.Phase) * 28f;
                    member.LeftWing.localRotation =
                        Quaternion.Euler(0f, 0f, flap);
                    member.RightWing.localRotation =
                        Quaternion.Euler(0f, 0f, -flap);
                }
            }
        }

        private static void SetNamedDetailsVisible(
            MemberVisual member,
            bool showName,
            bool showCondition)
        {
            if (member.Nameplate != null &&
                member.Nameplate.gameObject.activeSelf != showName)
            {
                member.Nameplate.gameObject.SetActive(showName);
            }

            if (member.ConditionMarker != null &&
                member.ConditionMarker.activeSelf != showCondition)
            {
                member.ConditionMarker.SetActive(showCondition);
            }
        }

        private static void RefreshBisonPose(
            MemberVisual member,
            AnimalActivity activity,
            float time)
        {
            if (member.Head == null)
            {
                return;
            }

            float nod = Mathf.Sin(time * 1.15f + member.Phase);
            float headDrop;
            float look;
            switch (activity)
            {
                case AnimalActivity.Grazing:
                    headDrop = 34f + nod * 5f;
                    look = nod * 2f;
                    break;
                case AnimalActivity.Drinking:
                    headDrop = 48f + nod * 2f;
                    look = 0f;
                    break;
                case AnimalActivity.Nursing:
                    headDrop = 22f;
                    look = -16f + nod * 3f;
                    break;
                case AnimalActivity.Resting:
                    headDrop = 15f + nod * 2f;
                    look = nod * 4f;
                    break;
                case AnimalActivity.SeekingCare:
                    headDrop = 24f + nod;
                    look = nod * 2f;
                    break;
                case AnimalActivity.KeepingWatch:
                    headDrop = -6f;
                    look = Mathf.Sin(time * 0.52f + member.Phase) * 18f;
                    break;
                default:
                    headDrop = nod * 4f;
                    look = nod * 3f;
                    break;
            }

            member.Head.localRotation =
                member.HeadBaseRotation *
                Quaternion.Euler(0f, look, headDrop);
            if (member.Body != null)
            {
                float breath =
                    1f + Mathf.Sin(time * 1.7f + member.Phase) * 0.022f;
                member.Body.localScale = new Vector3(
                    member.BodyBaseScale.x,
                    member.BodyBaseScale.y * breath,
                    member.BodyBaseScale.z);
            }

            if (member.Shoulder != null)
            {
                float breath =
                    1f + Mathf.Sin(time * 1.7f + member.Phase) * 0.018f;
                member.Shoulder.localScale = new Vector3(
                    member.ShoulderBaseScale.x,
                    member.ShoulderBaseScale.y * breath,
                    member.ShoulderBaseScale.z);
            }
        }

        private MemberVisual CreateMember(
            ArtPalette palette,
            int index,
            Vector3 offset,
            float scale)
        {
            GameObject root =
                new GameObject($"{DisplayName(_kind)} {index + 1}");
            root.transform.SetParent(transform, false);
            root.transform.localPosition = offset;
            root.transform.localScale = Vector3.one * scale;
            MemberVisual visual = new MemberVisual
            {
                Root = root,
                FormationOffset = offset,
                BaseScale = Vector3.one * scale,
                Phase = index * 1.61f + (int)_kind * 0.83f
            };
            switch (_kind)
            {
                case YellowstoneMapHerdKind.Bison:
                    LowPolyAnimalRig bisonRig =
                        BuildBison(root.transform, palette, index);
                    BindRig(visual, bisonRig);
                    visual.Nameplate =
                        BuildNameplate(root.transform);
                    visual.ConditionMarker = Part(
                        "Animal Needs Care",
                        PrimitiveType.Cylinder,
                        root.transform,
                        new Vector3(0f, 0.045f, 0f),
                        new Vector3(2.5f, 0.035f, 2.5f),
                        palette.Fox);
                    visual.ConditionMarker.SetActive(false);
                    break;
                case YellowstoneMapHerdKind.Elk:
                    BuildElk(root.transform, palette, index);
                    break;
                case YellowstoneMapHerdKind.FoxFamily:
                    BuildFox(root.transform, palette);
                    break;
                default:
                    BuildGoose(root.transform, palette, visual);
                    break;
            }

            return visual;
        }

        private static void BindRig(
            MemberVisual visual,
            LowPolyAnimalRig rig)
        {
            visual.Body = rig.Body;
            visual.Shoulder = rig.Shoulder;
            visual.Head = rig.Head;
            visual.HeadBaseRotation =
                rig.Head == null
                    ? Quaternion.identity
                    : rig.Head.localRotation;
            visual.BodyBaseScale =
                rig.Body == null
                    ? Vector3.one
                    : rig.Body.localScale;
            visual.ShoulderBaseScale =
                rig.Shoulder == null
                    ? Vector3.one
                    : rig.Shoulder.localScale;
        }

        private static TextMesh BuildNameplate(Transform parent)
        {
            GameObject root = new GameObject("Named Animal Field Note");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(0f, 3.2f, 0f);
            root.transform.localRotation = Quaternion.Euler(45f, 0f, 0f);
            TextMesh label = root.AddComponent<TextMesh>();
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.fontSize = 30;
            label.characterSize = 0.085f;
            label.fontStyle = FontStyle.Bold;
            label.text = string.Empty;
            root.SetActive(false);
            return label;
        }

        private Vector3 GroundedPosition(
            Vector3 position,
            bool landed = false)
        {
            Vector2 point = new Vector2(position.x, position.z);
            float height = YellowstoneContinuousMap.SurfaceHeight(point);
            if (_kind == YellowstoneMapHerdKind.CanadaGeese)
            {
                height += landed ? 0.36f : 5f;
            }
            else
            {
                height += 0.08f;
            }

            return new Vector3(position.x, height, position.z);
        }

        private static Vector3 FormationOffset(
            YellowstoneMapHerdKind kind,
            int index)
        {
            if (kind == YellowstoneMapHerdKind.CanadaGeese)
            {
                if (index == 0)
                {
                    return Vector3.zero;
                }

                int rank = (index + 1) / 2;
                float side = index % 2 == 0 ? 1f : -1f;
                return new Vector3(side * rank * 1.45f, 0f, -rank * 1.35f);
            }

            if (kind == YellowstoneMapHerdKind.FoxFamily)
            {
                Vector3[] foxOffsets =
                {
                    Vector3.zero,
                    new Vector3(-1.8f, 0f, 1.3f),
                    new Vector3(1.7f, 0f, 1.6f),
                    new Vector3(-0.5f, 0f, -1.9f)
                };
                return foxOffsets[index % foxOffsets.Length];
            }

            float spacing =
                kind == YellowstoneMapHerdKind.Bison ? 2.15f : 1.62f;
            if (index == 0)
            {
                return Vector3.zero;
            }

            float radius = spacing * Mathf.Sqrt(index);
            float angle =
                index * 2.399963f +
                (kind == YellowstoneMapHerdKind.Bison ? 0.2f : 0.8f);
            return new Vector3(
                Mathf.Cos(angle) * radius,
                0f,
                Mathf.Sin(angle) * radius * 0.88f);
        }

        private static float MemberScale(
            YellowstoneMapHerdKind kind,
            int index)
        {
            switch (kind)
            {
                case YellowstoneMapHerdKind.Bison:
                    return index % 5 == 3 ? 0.62f : 0.82f + index % 3 * 0.07f;
                case YellowstoneMapHerdKind.Elk:
                    return index % 4 == 2 ? 0.62f : 0.78f + index % 3 * 0.06f;
                case YellowstoneMapHerdKind.FoxFamily:
                    return index >= 2 ? 0.74f : 0.9f;
                default:
                    return 0.78f + index % 3 * 0.08f;
            }
        }

        private MemberVisual FindNamedMember(string animalId)
        {
            if (string.IsNullOrEmpty(animalId))
            {
                return null;
            }

            for (int i = 0; i < _members.Count; i++)
            {
                if (string.Equals(
                        _members[i].AnimalId,
                        animalId,
                        StringComparison.Ordinal))
                {
                    return _members[i];
                }
            }

            return null;
        }

        private static float NamedScale(AnimalLifeSnapshot animal)
        {
            float scale;
            switch (animal.Stage)
            {
                case AnimalLifeStage.Calf:
                    scale = 0.50f;
                    break;
                case AnimalLifeStage.Yearling:
                    scale = 0.66f;
                    break;
                case AnimalLifeStage.Elder:
                    scale = 0.77f;
                    break;
                default:
                    scale = 0.84f;
                    break;
            }

            if (animal.Sex == AnimalSex.Male &&
                animal.Stage != AnimalLifeStage.Calf)
            {
                scale += 0.05f;
            }

            return scale;
        }

        private static int StableSide(string value)
        {
            unchecked
            {
                uint hash = 2166136261u;
                string safe = value ?? string.Empty;
                for (int i = 0; i < safe.Length; i++)
                {
                    hash ^= safe[i];
                    hash *= 16777619u;
                }

                return (hash & 1u) == 0u ? -1 : 1;
            }
        }

        private void ClearNamedBinding(
            MemberVisual member,
            int index)
        {
            member.AnimalId = string.Empty;
            member.GivenName = string.Empty;
            member.MotherId = string.Empty;
            member.Activity = AnimalActivity.Grazing;
            member.Stage = AnimalLifeStage.Adult;
            member.Health = 100f;
            member.FormationOffset =
                FormationOffset(_kind, index);
            member.BaseScale =
                Vector3.one * MemberScale(_kind, index);
            member.Root.name =
                $"{DisplayName(_kind)} {index + 1}";
            if (member.Nameplate != null)
            {
                member.Nameplate.text = string.Empty;
                member.Nameplate.gameObject.SetActive(false);
            }

            if (member.ConditionMarker != null)
            {
                member.ConditionMarker.SetActive(false);
            }
        }

        private static LowPolyAnimalRig BuildBison(
            Transform parent,
            ArtPalette palette,
            int index)
        {
            return LowPolyAnimalFactory.BuildBison(
                parent,
                palette,
                calf: false,
                variation: index);
        }

        private static void BuildElk(
            Transform parent,
            ArtPalette palette,
            int index)
        {
            LowPolyAnimalFactory.BuildElk(
                parent,
                palette,
                antlered: index % 4 == 0,
                calf: index % 4 == 2);
        }

        private static void BuildFox(
            Transform parent,
            ArtPalette palette)
        {
            LowPolyAnimalFactory.BuildFox(parent, palette);
        }

        private static void BuildGoose(
            Transform parent,
            ArtPalette palette,
            MemberVisual visual)
        {
            LowPolyAnimalRig rig =
                LowPolyAnimalFactory.BuildGoose(parent, palette);
            visual.LeftWing = rig.LeftWing;
            visual.RightWing = rig.RightWing;
        }

        private static GameObject Part(
            string name,
            PrimitiveType primitive,
            Transform parent,
            Vector3 position,
            Vector3 scale,
            Material material,
            Vector3? euler = null)
        {
            GameObject part = GameObject.CreatePrimitive(primitive);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            part.transform.localRotation =
                Quaternion.Euler(euler ?? Vector3.zero);
            part.GetComponent<Renderer>().sharedMaterial = material;
            Collider collider = part.GetComponent<Collider>();
            if (collider != null)
            {
                Destroy(collider);
            }

            return part;
        }

        private static string DisplayName(YellowstoneMapHerdKind kind)
        {
            switch (kind)
            {
                case YellowstoneMapHerdKind.Bison:
                    return "Bison Herd";
                case YellowstoneMapHerdKind.Elk:
                    return "Elk Herd";
                case YellowstoneMapHerdKind.FoxFamily:
                    return "Red Fox Family";
                default:
                    return "Canada Geese Flock";
            }
        }

        private static Material MarkerMaterial(
            YellowstoneMapHerdKind kind,
            ArtPalette palette)
        {
            switch (kind)
            {
                case YellowstoneMapHerdKind.Bison:
                    return palette.SteamWarm;
                case YellowstoneMapHerdKind.Elk:
                    return palette.Bloom;
                case YellowstoneMapHerdKind.FoxFamily:
                    return palette.Fox;
                default:
                    return palette.Water;
            }
        }
    }
}

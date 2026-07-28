using System;
using System.Collections.Generic;
using UnityEngine;

namespace GeyserGardens.Core
{
    public enum YellowstoneExpansionDirection
    {
        None = 0,
        NorthWildlifeCorridor = 1,
        SouthWetlandRoute = 2
    }

    public enum YellowstoneCorridorAccess
    {
        Protected = 0,
        RangerGuided = 1,
        OpenTrail = 2
    }

    public enum YellowstoneSiteState
    {
        Natural = 0,
        Restoring = 1,
        Built = 2,
        Damaged = 3
    }

    public enum YellowstoneSiteProject
    {
        None = 0,
        HabitatRecovery = 1,
        ScreenedTrailhead = 2,
        RangerFieldStation = 3,
        QuietViewingShelter = 4
    }

    public enum YellowstoneSiteWorkKind
    {
        None = 0,
        RestoreLand = 1,
        LayRangerTrail = 2,
        BuildFieldStation = 3,
        BuildQuietShelter = 4,
        RepairSite = 5
    }

    public enum YellowstoneWildlifeGroup
    {
        Bison = 0,
        Elk = 1,
        RedFoxFamily = 2,
        CanadaGeese = 3
    }

    public enum YellowstoneVisitorWay
    {
        None = 0,
        ParkRoad = 1,
        RangerTrail = 2
    }

    [Serializable]
    public sealed class LivingYellowstoneTileSaveState
    {
        public int Q;
        public int R;
        public int PathIndex;
        public string SiteName;
        public int State;
        public int Project;
        public int Access;
        public int RouteMask;
        public bool TrailBuilt;
        public float Water;
        public float Forage;
        public float Shelter;
        public float Quiet;
        public float Condition = 100f;
        public float Disturbance;
        public float TourismValue;
        public float Pollution;
        public bool IsManaged;
        public string RegionId;
        public int RegionSiteIndex = -1;
    }

    [Serializable]
    public sealed class LivingYellowstoneSaveState
    {
        public bool Initialized;
        public bool OpenPlanningEnabled;
        public int ExpansionDirection;
        public int ActiveWork;
        public int ActiveQ;
        public int ActiveR;
        public long WorkStartedAtTick;
        public long WorkCompletesAtTick;
        public float IncomeTimer;
        public float EcologyTimer;
        public int ProjectsCompleted;
        public int WildlifeMoves;
        public bool CanyonCountrySurveyed;
        public int RegionalApproach;
        public int RegionalProjectsCompleted;
        public int RegionalWildlifeCrossings;
        public bool HasBisonDestination;
        public int BisonQ;
        public int BisonR;
        public bool HasElkDestination;
        public int ElkQ;
        public int ElkR;
        public bool HasFoxDestination;
        public int FoxQ;
        public int FoxR;
        public bool HasGeeseDestination;
        public int GeeseQ;
        public int GeeseR;
        public List<LivingYellowstoneTileSaveState> Tiles =
            new List<LivingYellowstoneTileSaveState>();
    }

    public readonly struct YellowstoneCorridorSiteDefinition
    {
        public YellowstoneCorridorSiteDefinition(
            YellowstoneExpansionDirection direction,
            YellowstoneHexCoordinate coordinate,
            int pathIndex,
            string displayName)
        {
            Direction = direction;
            Coordinate = coordinate;
            PathIndex = pathIndex;
            DisplayName = displayName;
        }

        public YellowstoneExpansionDirection Direction { get; }
        public YellowstoneHexCoordinate Coordinate { get; }
        public int PathIndex { get; }
        public string DisplayName { get; }
    }

    public readonly struct LivingYellowstoneTileSnapshot
    {
        public LivingYellowstoneTileSnapshot(
            LivingYellowstoneTileSaveState state,
            YellowstoneTileBiome biome,
            bool routeConnected,
            bool workActive)
            : this(
                state,
                biome,
                routeConnected,
                workActive,
                YellowstoneVisitorWay.None,
                visitorConnected: false,
                visitorTraffic: 0f)
        {
        }

        public LivingYellowstoneTileSnapshot(
            LivingYellowstoneTileSaveState state,
            YellowstoneTileBiome biome,
            bool routeConnected,
            bool workActive,
            YellowstoneVisitorWay visitorWay,
            bool visitorConnected,
            float visitorTraffic)
        {
            Coordinate = new YellowstoneHexCoordinate(state.Q, state.R);
            PathIndex = state.PathIndex;
            DisplayName = PlanningDisplayName(state, biome);
            Biome = biome;
            State = (YellowstoneSiteState)state.State;
            Project = (YellowstoneSiteProject)state.Project;
            Access = (YellowstoneCorridorAccess)state.Access;
            RouteMask = state.RouteMask;
            TrailBuilt = state.TrailBuilt;
            RouteConnected = routeConnected;
            WorkActive = workActive;
            Water = Mathf.Clamp(state.Water, 0f, 100f);
            Forage = Mathf.Clamp(state.Forage, 0f, 100f);
            Shelter = Mathf.Clamp(state.Shelter, 0f, 100f);
            Quiet = Mathf.Clamp(state.Quiet, 0f, 100f);
            Condition = Mathf.Clamp(state.Condition, 0f, 100f);
            Disturbance = Mathf.Clamp(state.Disturbance, 0f, 100f);
            TourismValue = Mathf.Clamp(state.TourismValue, 0f, 100f);
            Pollution = Mathf.Clamp(state.Pollution, 0f, 100f);
            IsManaged = state.IsManaged;
            VisitorWay = visitorWay;
            VisitorConnected = visitorConnected;
            VisitorTraffic = Mathf.Max(0f, visitorTraffic);
            float habitatHealth =
                (Water + Forage + Shelter + Quiet) * 0.25f -
                Disturbance * 0.22f -
                Pollution * 0.45f;
            BestHabitat = BestHabitatFor(biome);
            HabitatPotential = Mathf.Clamp(
                habitatHealth + HabitatBiomeBonus(biome),
                0f,
                100f);
            GeothermalPotential =
                YellowstoneContinuousMap.TryGetTile(
                    Coordinate,
                    out YellowstoneWorldTile worldTile)
                    ? YellowstoneContinuousMap.GeothermalPotential(worldTile)
                    : 0f;
        }

        public YellowstoneHexCoordinate Coordinate { get; }
        public int PathIndex { get; }
        public string DisplayName { get; }
        public YellowstoneTileBiome Biome { get; }
        public YellowstoneSiteState State { get; }
        public YellowstoneSiteProject Project { get; }
        public YellowstoneCorridorAccess Access { get; }
        public int RouteMask { get; }
        public bool TrailBuilt { get; }
        public bool RouteConnected { get; }
        public bool WorkActive { get; }
        public float Water { get; }
        public float Forage { get; }
        public float Shelter { get; }
        public float Quiet { get; }
        public float Condition { get; }
        public float Disturbance { get; }
        public float TourismValue { get; }
        public float Pollution { get; }
        public bool IsManaged { get; }
        public YellowstoneVisitorWay VisitorWay { get; }
        public bool HasVisitorWay =>
            VisitorWay != YellowstoneVisitorWay.None;
        public bool VisitorConnected { get; }
        public float VisitorTraffic { get; }
        public string BestHabitat { get; }
        public float HabitatPotential { get; }
        public float GeothermalPotential { get; }
        public bool CanSourceGeothermalPower =>
            GeothermalPotential >= 82f;
        public float HabitatHealth =>
            (Water + Forage + Shelter + Quiet) * 0.25f -
            Disturbance * 0.22f -
            Pollution * 0.45f;

        private static string PlanningDisplayName(
            LivingYellowstoneTileSaveState state,
            YellowstoneTileBiome biome)
        {
            if (!string.IsNullOrWhiteSpace(state.SiteName))
            {
                return state.SiteName;
            }

            string region = RegionDisplayName(state.RegionId);
            string ground = biome == YellowstoneTileBiome.Forest
                ? "Woodland"
                : biome == YellowstoneTileBiome.Highlands
                    ? "High Country"
                    : biome == YellowstoneTileBiome.Thermal
                        ? "Thermal Ground"
                        : biome == YellowstoneTileBiome.Canyon
                            ? "Canyon Ground"
                            : "Open Ground";
            return string.IsNullOrWhiteSpace(region)
                ? ground
                : $"{region} {ground}";
        }

        private static string RegionDisplayName(string regionId)
        {
            IReadOnlyList<YellowstoneRegionDefinition> regions =
                YellowstoneWorldLayout.Regions;
            for (int i = 0; i < regions.Count; i++)
            {
                if (string.Equals(
                        regions[i].Id,
                        regionId,
                        StringComparison.Ordinal))
                {
                    return regions[i].DisplayName;
                }
            }

            return string.Empty;
        }

        private static string BestHabitatFor(YellowstoneTileBiome biome)
        {
            switch (biome)
            {
                case YellowstoneTileBiome.Forest:
                case YellowstoneTileBiome.Canyon:
                    return "RED FOX & ELK";
                case YellowstoneTileBiome.Highlands:
                    return "ELK";
                case YellowstoneTileBiome.Thermal:
                    return "THERMAL SPECIALISTS";
                default:
                    return "BISON & ELK";
            }
        }

        private static float HabitatBiomeBonus(
            YellowstoneTileBiome biome)
        {
            switch (biome)
            {
                case YellowstoneTileBiome.Meadow:
                    return 18f;
                case YellowstoneTileBiome.Forest:
                    return 14f;
                case YellowstoneTileBiome.Highlands:
                    return 10f;
                case YellowstoneTileBiome.Canyon:
                    return 8f;
                case YellowstoneTileBiome.Thermal:
                    return -14f;
                default:
                    return 0f;
            }
        }
    }

    public readonly struct YellowstoneWildlifeDestinationSnapshot
    {
        public YellowstoneWildlifeDestinationSnapshot(
            YellowstoneWildlifeGroup group,
            bool hasDestination,
            YellowstoneHexCoordinate coordinate,
            float suitability,
            string reason)
        {
            Group = group;
            HasDestination = hasDestination;
            Coordinate = coordinate;
            Suitability = Mathf.Clamp(suitability, 0f, 100f);
            Reason = reason ?? string.Empty;
        }

        public YellowstoneWildlifeGroup Group { get; }
        public bool HasDestination { get; }
        public YellowstoneHexCoordinate Coordinate { get; }
        public float Suitability { get; }
        public string Reason { get; }
    }

    public readonly struct LivingYellowstoneSnapshot
    {
        public LivingYellowstoneSnapshot(
            bool isAvailable,
            YellowstoneExpansionDirection direction,
            YellowstoneCorridorAccess access,
            YellowstoneSiteWorkKind activeWork,
            YellowstoneHexCoordinate activeCoordinate,
            float workSecondsRemaining,
            IReadOnlyList<LivingYellowstoneTileSnapshot> tiles,
            IReadOnlyList<LivingYellowstoneTileSnapshot> parkTiles,
            IReadOnlyList<YellowstoneWildlifeDestinationSnapshot>
                wildlifeDestinations,
            int routeConnectedSites,
            int restoredSites,
            int facilities,
            int projectsCompleted,
            int wildlifeMoves,
            int incomePerCycle,
            int additionalVisitors,
            bool routeReachesEnd,
            int parkLandTiles,
            int reachedRegions,
            int parkRegions,
            bool canyonCountrySurveyed,
            YellowstoneRegionalApproach regionalApproach,
            int canyonCountryLand,
            int canyonCountryRecovering,
            int regionalRouteSites,
            int regionalConnectedSites,
            bool bisonReachedCanyonCountry,
            int regionalWildlifeCrossings,
            bool openPlanningEnabled,
            IReadOnlyList<YellowstoneHexCoordinate> visitorRoute,
            int parkRoadTiles,
            int rangerTrailTiles,
            int visitorThroughput,
            float roadPollutionPerSecond)
        {
            IsAvailable = isAvailable;
            Direction = direction;
            Access = access;
            ActiveWork = activeWork;
            ActiveCoordinate = activeCoordinate;
            WorkSecondsRemaining = Mathf.Max(0f, workSecondsRemaining);
            Tiles = tiles;
            ParkTiles = parkTiles;
            WildlifeDestinations = wildlifeDestinations;
            RouteConnectedSites = routeConnectedSites;
            RestoredSites = restoredSites;
            Facilities = facilities;
            ProjectsCompleted = projectsCompleted;
            WildlifeMoves = wildlifeMoves;
            IncomePerCycle = incomePerCycle;
            AdditionalVisitors = additionalVisitors;
            RouteReachesEnd = routeReachesEnd;
            ParkLandTiles = parkLandTiles;
            ReachedRegions = reachedRegions;
            ParkRegions = parkRegions;
            CanyonCountrySurveyed = canyonCountrySurveyed;
            RegionalApproach = regionalApproach;
            CanyonCountryLand = canyonCountryLand;
            CanyonCountryRecovering = canyonCountryRecovering;
            RegionalRouteSites = regionalRouteSites;
            RegionalConnectedSites = regionalConnectedSites;
            BisonReachedCanyonCountry = bisonReachedCanyonCountry;
            RegionalWildlifeCrossings =
                Mathf.Max(0, regionalWildlifeCrossings);
            OpenPlanningEnabled = openPlanningEnabled;
            VisitorRoute = visitorRoute ??
                Array.Empty<YellowstoneHexCoordinate>();
            ParkRoadTiles = Mathf.Max(0, parkRoadTiles);
            RangerTrailTiles = Mathf.Max(0, rangerTrailTiles);
            VisitorThroughput = Mathf.Max(0, visitorThroughput);
            RoadPollutionPerSecond =
                Mathf.Max(0f, roadPollutionPerSecond);
        }

        public bool IsAvailable { get; }
        public YellowstoneExpansionDirection Direction { get; }
        public bool HasCommitted =>
            Direction != YellowstoneExpansionDirection.None;
        public YellowstoneCorridorAccess Access { get; }
        public YellowstoneSiteWorkKind ActiveWork { get; }
        public YellowstoneHexCoordinate ActiveCoordinate { get; }
        public float WorkSecondsRemaining { get; }
        public IReadOnlyList<LivingYellowstoneTileSnapshot> Tiles { get; }
        public IReadOnlyList<LivingYellowstoneTileSnapshot> ParkTiles { get; }
        public IReadOnlyList<YellowstoneWildlifeDestinationSnapshot>
            WildlifeDestinations { get; }
        public int RouteConnectedSites { get; }
        public int RestoredSites { get; }
        public int Facilities { get; }
        public int ProjectsCompleted { get; }
        public int WildlifeMoves { get; }
        public int IncomePerCycle { get; }
        public int AdditionalVisitors { get; }
        public bool RouteReachesEnd { get; }
        public int ParkLandTiles { get; }
        public int ReachedRegions { get; }
        public int ParkRegions { get; }
        public bool CanyonCountrySurveyed { get; }
        public YellowstoneRegionalApproach RegionalApproach { get; }
        public bool HasRegionalApproach =>
            RegionalApproach != YellowstoneRegionalApproach.None;
        public int CanyonCountryLand { get; }
        public int CanyonCountryRecovering { get; }
        public int RegionalRouteSites { get; }
        public int RegionalConnectedSites { get; }
        public bool BisonReachedCanyonCountry { get; }
        public int RegionalWildlifeCrossings { get; }
        public bool OpenPlanningEnabled { get; }
        public IReadOnlyList<YellowstoneHexCoordinate> VisitorRoute { get; }
        public int ParkRoadTiles { get; }
        public int RangerTrailTiles { get; }
        public int VisitorThroughput { get; }
        public float RoadPollutionPerSecond { get; }
        public bool HasVisitorNetwork =>
            VisitorRoute.Count > 1 &&
            ParkRoadTiles > 0;
        public YellowstoneHexCoordinate VisitorDestination =>
            VisitorRoute.Count > 0
                ? VisitorRoute[VisitorRoute.Count - 1]
                : default;
        public int ManagedSites => Tiles.Count;
        public int PollutedTiles
        {
            get
            {
                int count = 0;
                for (int i = 0; i < ParkTiles.Count; i++)
                {
                    if (ParkTiles[i].Pollution >= 10f)
                    {
                        count++;
                    }
                }

                return count;
            }
        }
        public float PeakPollution
        {
            get
            {
                float peak = 0f;
                for (int i = 0; i < ParkTiles.Count; i++)
                {
                    peak = Mathf.Max(peak, ParkTiles[i].Pollution);
                }

                return peak;
            }
        }
        public bool IsCrewBusy =>
            ActiveWork != YellowstoneSiteWorkKind.None;
        public bool IsEstablished => OpenPlanningEnabled
            ? ParkRoadTiles >= 2 &&
              RangerTrailTiles >= 2 &&
              HasVisitorNetwork
            : HasCommitted &&
              RestoredSites >= 2 &&
              RouteConnectedSites >= 3 &&
              Facilities >= 1;
        public bool IsTutorialComplete => OpenPlanningEnabled
            ? IsEstablished &&
              VisitorThroughput >= 3
            : IsEstablished &&
              Access != YellowstoneCorridorAccess.Protected &&
              WildlifeMoves >= 1;
        public bool IsOpeningRangeReady =>
            IsTutorialComplete && RouteReachesEnd;
        public bool IsRegionalRouteComplete =>
            HasRegionalApproach &&
            RegionalRouteSites > 0 &&
            RegionalConnectedSites >= RegionalRouteSites;
        public bool IsRegionalTutorialComplete => OpenPlanningEnabled
            ? IsTutorialComplete
            : IsRegionalRouteComplete &&
              BisonReachedCanyonCountry;

        public LivingYellowstoneTileSnapshot Tile(
            YellowstoneHexCoordinate coordinate)
        {
            for (int i = 0; i < Tiles.Count; i++)
            {
                if (Tiles[i].Coordinate.Equals(coordinate))
                {
                    return Tiles[i];
                }
            }

            for (int i = 0; i < ParkTiles.Count; i++)
            {
                if (ParkTiles[i].Coordinate.Equals(coordinate))
                {
                    return ParkTiles[i];
                }
            }

            return default;
        }

        public YellowstoneWildlifeDestinationSnapshot Wildlife(
            YellowstoneWildlifeGroup group)
        {
            for (int i = 0; i < WildlifeDestinations.Count; i++)
            {
                if (WildlifeDestinations[i].Group == group)
                {
                    return WildlifeDestinations[i];
                }
            }

            return new YellowstoneWildlifeDestinationSnapshot(
                group,
                false,
                default,
                0f,
                string.Empty);
        }
    }

    public readonly struct LivingYellowstoneTickResult
    {
        public LivingYellowstoneTickResult(
            bool workCompleted,
            YellowstoneSiteWorkKind completedWork,
            YellowstoneHexCoordinate completedCoordinate,
            int income,
            bool wildlifeMoved,
            string wildlifeMessage,
            bool siteDamaged,
            string damageMessage)
        {
            WorkCompleted = workCompleted;
            CompletedWork = completedWork;
            CompletedCoordinate = completedCoordinate;
            Income = income;
            WildlifeMoved = wildlifeMoved;
            WildlifeMessage = wildlifeMessage ?? string.Empty;
            SiteDamaged = siteDamaged;
            DamageMessage = damageMessage ?? string.Empty;
        }

        public bool WorkCompleted { get; }
        public YellowstoneSiteWorkKind CompletedWork { get; }
        public YellowstoneHexCoordinate CompletedCoordinate { get; }
        public int Income { get; }
        public bool WildlifeMoved { get; }
        public string WildlifeMessage { get; }
        public bool SiteDamaged { get; }
        public string DamageMessage { get; }
    }

    public sealed class LivingYellowstoneSystem
    {
        private sealed class VisitorNetworkAnalysis
        {
            public readonly Dictionary<
                YellowstoneHexCoordinate,
                YellowstoneVisitorWay> Ways =
                    new Dictionary<
                        YellowstoneHexCoordinate,
                        YellowstoneVisitorWay>();
            public readonly HashSet<YellowstoneHexCoordinate> Connected =
                new HashSet<YellowstoneHexCoordinate>();
            public readonly List<YellowstoneHexCoordinate> Route =
                new List<YellowstoneHexCoordinate>();
            public int RoadTiles;
            public int TrailTiles;
            public int Throughput;
            public int Visitors;
            public int Income;
            public float RoadPollutionPerSecond;
        }

        private const int CorridorSiteCount = 6;
        private const float IncomeCycleSeconds = 20f;
        private const float EcologyCycleSeconds = 1f;
        private const int ExpectedParkRegionCount = 14;

        private static readonly YellowstoneHexCoordinate[] NeighborDirections =
        {
            new YellowstoneHexCoordinate(1, 0),
            new YellowstoneHexCoordinate(0, 1),
            new YellowstoneHexCoordinate(-1, 1),
            new YellowstoneHexCoordinate(-1, 0),
            new YellowstoneHexCoordinate(0, -1),
            new YellowstoneHexCoordinate(1, -1)
        };

        private static readonly string[] NorthNames =
        {
            "Buffalo Plains",
            "Aspen Step",
            "Juniper Pass",
            "Windbreak Reach",
            "Elk Crossing",
            "Canyon Approach",
            "Lookout Shelf"
        };

        private static readonly string[] SouthNames =
        {
            "Buffalo Plains",
            "Willow Bend",
            "Springline",
            "Goose Flats",
            "Cottonwood Reach",
            "Lake Road",
            "Wetland Overlook"
        };

        private static readonly YellowstoneHexCoordinate[] NorthCoordinates =
        {
            new YellowstoneHexCoordinate(0, 0),
            new YellowstoneHexCoordinate(0, 1),
            new YellowstoneHexCoordinate(0, 2),
            new YellowstoneHexCoordinate(0, 3),
            new YellowstoneHexCoordinate(0, 4),
            new YellowstoneHexCoordinate(0, 5),
            new YellowstoneHexCoordinate(0, 6)
        };

        // The wetland route bends around Yellowstone Lake's western shore.
        // It deliberately never treats a water hex as buildable land.
        private static readonly YellowstoneHexCoordinate[] SouthCoordinates =
        {
            new YellowstoneHexCoordinate(0, 0),
            new YellowstoneHexCoordinate(0, -1),
            new YellowstoneHexCoordinate(0, -2),
            new YellowstoneHexCoordinate(-1, -2),
            new YellowstoneHexCoordinate(-1, -3),
            new YellowstoneHexCoordinate(-2, -3),
            new YellowstoneHexCoordinate(-2, -4)
        };

        private readonly ParkEconomy _economy;
        private LivingYellowstoneSaveState _state =
            new LivingYellowstoneSaveState();
        private VisitorNetworkAnalysis _cachedVisitorNetwork =
            new VisitorNetworkAnalysis();
        private int _cachedVisitorNetworkSignature = int.MinValue;

        public LivingYellowstoneSystem(ParkEconomy economy)
        {
            _economy = economy ??
                throw new ArgumentNullException(nameof(economy));
        }

        public bool IsCrewBusy =>
            WorkKind(_state.ActiveWork) != YellowstoneSiteWorkKind.None;
        public bool OpenPlanningEnabled => _state.OpenPlanningEnabled;
        public static YellowstoneHexCoordinate VisitorEntrance =>
            new YellowstoneHexCoordinate(5, -12);

        public void EnableOpenPlanning()
        {
            _state.OpenPlanningEnabled = true;
            _cachedVisitorNetworkSignature = int.MinValue;
        }

        public bool CanExtendVisitorWay(
            BuildKind kind,
            YellowstoneHexCoordinate coordinate,
            IReadOnlyList<StructureState> structures,
            out string reason)
        {
            if (!_state.OpenPlanningEnabled)
            {
                reason =
                    "Finish Randy's Buffalo Plains opening before laying public access.";
                return false;
            }

            VisitorNetworkAnalysis network =
                AnalyzeVisitorNetwork(structures);
            bool besideEntrance =
                YellowstoneContinuousMap.AreNeighbors(
                    coordinate,
                    VisitorEntrance);
            if (kind == BuildKind.ParkRoad)
            {
                if (!besideEntrance &&
                    !HasAdjacentConnectedWay(
                        coordinate,
                        network,
                        YellowstoneVisitorWay.ParkRoad))
                {
                    reason =
                        "Extend this road from South Gate or another connected park road.";
                    return false;
                }
            }
            else if (kind == BuildKind.RangerTrail)
            {
                if (!besideEntrance &&
                    !HasAdjacentConnectedWay(
                        coordinate,
                        network,
                        YellowstoneVisitorWay.None))
                {
                    reason =
                        "Begin this trail beside South Gate, a connected road, or another ranger trail.";
                    return false;
                }
            }
            else
            {
                reason = "Choose a park road or ranger trail.";
                return false;
            }

            reason = string.Empty;
            return true;
        }

        public bool HasVisitorAccessAtOrBeside(
            YellowstoneHexCoordinate coordinate,
            IReadOnlyList<StructureState> structures)
        {
            VisitorNetworkAnalysis network =
                AnalyzeVisitorNetwork(structures);
            if (network.Connected.Contains(coordinate))
            {
                return true;
            }

            return HasAdjacentConnectedWay(
                coordinate,
                network,
                YellowstoneVisitorWay.None);
        }

        public bool TryGetParkTile(
            YellowstoneHexCoordinate coordinate,
            out LivingYellowstoneTileSnapshot snapshot)
        {
            for (int i = 0; i < _state.Tiles.Count; i++)
            {
                LivingYellowstoneTileSaveState state = _state.Tiles[i];
                if (state.Q != coordinate.Q || state.R != coordinate.R)
                {
                    continue;
                }

                YellowstoneTileBiome biome =
                    YellowstoneContinuousMap.TryGetTile(
                        coordinate,
                        out YellowstoneWorldTile worldTile)
                        ? worldTile.Biome
                        : YellowstoneTileBiome.Meadow;
                bool workActive =
                    WorkKind(_state.ActiveWork) !=
                        YellowstoneSiteWorkKind.None &&
                    _state.ActiveQ == coordinate.Q &&
                    _state.ActiveR == coordinate.R;
                snapshot = new LivingYellowstoneTileSnapshot(
                    state,
                    biome,
                    routeConnected: false,
                    workActive: workActive);
                return true;
            }

            snapshot = default;
            return false;
        }
        public static int AuthoritativeLandTileCount
        {
            get
            {
                int count = 0;
                IReadOnlyList<YellowstoneWorldTile> worldTiles =
                    YellowstoneContinuousMap.Tiles;
                for (int i = 0; i < worldTiles.Count; i++)
                {
                    if (worldTiles[i].Biome != YellowstoneTileBiome.Lake)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        public static IReadOnlyList<YellowstoneCorridorSiteDefinition>
            CandidateSites(YellowstoneExpansionDirection direction)
        {
            if (direction == YellowstoneExpansionDirection.None)
            {
                return Array.Empty<YellowstoneCorridorSiteDefinition>();
            }

            string[] names = direction ==
                YellowstoneExpansionDirection.NorthWildlifeCorridor
                ? NorthNames
                : SouthNames;
            YellowstoneCorridorSiteDefinition[] sites =
                new YellowstoneCorridorSiteDefinition[CorridorSiteCount + 1];
            YellowstoneHexCoordinate[] coordinates = direction ==
                YellowstoneExpansionDirection.NorthWildlifeCorridor
                    ? NorthCoordinates
                    : SouthCoordinates;
            for (int i = 0; i <= CorridorSiteCount; i++)
            {
                sites[i] = new YellowstoneCorridorSiteDefinition(
                    direction,
                    coordinates[i],
                    i,
                    names[i]);
            }

            return sites;
        }

        public static void MigrateToParkAuthority(
            LivingYellowstoneSaveState state)
        {
            if (state == null || state.Tiles == null ||
                state.Tiles.Count == 0)
            {
                return;
            }

            YellowstoneExpansionDirection direction =
                Enum.IsDefined(
                    typeof(YellowstoneExpansionDirection),
                    state.ExpansionDirection)
                    ? (YellowstoneExpansionDirection)state.ExpansionDirection
                    : YellowstoneExpansionDirection.None;
            if (direction == YellowstoneExpansionDirection.None)
            {
                return;
            }

            if (state.Tiles.Count == AuthoritativeLandTileCount)
            {
                for (int i = 0; i < state.Tiles.Count; i++)
                {
                    LivingYellowstoneTileSaveState tile = state.Tiles[i];
                    if (tile == null)
                    {
                        continue;
                    }

                    YellowstoneHexCoordinate coordinate =
                        new YellowstoneHexCoordinate(tile.Q, tile.R);
                    if (YellowstoneContinuousMap.TryGetTile(
                            coordinate,
                            out YellowstoneWorldTile worldTile))
                    {
                        tile.RegionId = worldTile.RegionId;
                    }

                    if (tile.PathIndex >= 0)
                    {
                        tile.IsManaged = true;
                        if (tile.RegionSiteIndex < 0)
                        {
                            tile.RegionSiteIndex = tile.PathIndex;
                        }
                    }
                }

                return;
            }

            List<LivingYellowstoneTileSaveState> expanded =
                CreateCommittedTiles(direction);
            Dictionary<YellowstoneHexCoordinate,
                LivingYellowstoneTileSaveState> expandedByCoordinate =
                    new Dictionary<YellowstoneHexCoordinate,
                        LivingYellowstoneTileSaveState>(expanded.Count);
            for (int i = 0; i < expanded.Count; i++)
            {
                LivingYellowstoneTileSaveState tile = expanded[i];
                expandedByCoordinate.Add(
                    new YellowstoneHexCoordinate(tile.Q, tile.R),
                    tile);
            }

            for (int i = 0; i < state.Tiles.Count; i++)
            {
                LivingYellowstoneTileSaveState legacy = state.Tiles[i];
                if (legacy == null)
                {
                    continue;
                }

                YellowstoneHexCoordinate coordinate =
                    new YellowstoneHexCoordinate(legacy.Q, legacy.R);
                if (!expandedByCoordinate.TryGetValue(
                        coordinate,
                        out LivingYellowstoneTileSaveState destination))
                {
                    continue;
                }

                CopyTileState(legacy, destination);
                destination.IsManaged = legacy.PathIndex >= 0;
                destination.RegionSiteIndex = legacy.PathIndex;
                if (YellowstoneContinuousMap.TryGetTile(
                        coordinate,
                        out YellowstoneWorldTile worldTile))
                {
                    destination.RegionId = worldTile.RegionId;
                }
            }

            state.Tiles = expanded;
        }

        public LivingYellowstoneSnapshot CreateSnapshot(
            bool isAvailable,
            long currentTick,
            IReadOnlyList<StructureState> structures = null)
        {
            EnsureInitialized(isAvailable);
            VisitorNetworkAnalysis visitorNetwork =
                AnalyzeVisitorNetwork(structures);
            HashSet<YellowstoneHexCoordinate> connected =
                ConnectedRouteCoordinates();
            List<LivingYellowstoneTileSnapshot> tiles =
                new List<LivingYellowstoneTileSnapshot>(
                    Mathf.Min(_state.Tiles.Count, CorridorSiteCount + 1));
            List<LivingYellowstoneTileSnapshot> parkTiles =
                new List<LivingYellowstoneTileSnapshot>(_state.Tiles.Count);
            HashSet<string> reachedRegions =
                new HashSet<string>(StringComparer.Ordinal);
            int restored = 0;
            int facilities = 0;
            int routeConnected = 0;
            int regionalConnected = 0;
            int canyonCountryLand = 0;
            int canyonCountryRecovering = 0;
            bool reachesEnd = false;
            YellowstoneHexCoordinate active =
                new YellowstoneHexCoordinate(_state.ActiveQ, _state.ActiveR);
            for (int i = 0; i < _state.Tiles.Count; i++)
            {
                LivingYellowstoneTileSaveState tile = _state.Tiles[i];
                YellowstoneHexCoordinate coordinate =
                    new YellowstoneHexCoordinate(tile.Q, tile.R);
                bool isConnected = connected.Contains(coordinate);
                YellowstoneTileBiome biome =
                    YellowstoneContinuousMap.TryGetTile(
                        coordinate,
                        out YellowstoneWorldTile worldTile)
                        ? worldTile.Biome
                        : YellowstoneTileBiome.Meadow;
                YellowstoneVisitorWay visitorWay =
                    visitorNetwork.Ways.TryGetValue(
                        coordinate,
                        out YellowstoneVisitorWay builtWay)
                        ? builtWay
                        : YellowstoneVisitorWay.None;
                bool visitorConnected =
                    visitorNetwork.Connected.Contains(coordinate);
                LivingYellowstoneTileSnapshot tileSnapshot =
                    new LivingYellowstoneTileSnapshot(
                        tile,
                        biome,
                        isConnected,
                        WorkKind(_state.ActiveWork) !=
                            YellowstoneSiteWorkKind.None &&
                        coordinate.Equals(active),
                        visitorWay,
                        visitorConnected,
                        visitorConnected
                            ? visitorNetwork.Throughput
                            : 0f);
                parkTiles.Add(tileSnapshot);
                if (visitorConnected &&
                    !string.IsNullOrWhiteSpace(tile.RegionId))
                {
                    reachedRegions.Add(tile.RegionId);
                }

                if (!tile.IsManaged)
                {
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(tile.RegionId))
                {
                    reachedRegions.Add(tile.RegionId);
                }

                if (isConnected)
                {
                    routeConnected++;
                    reachesEnd |= tile.PathIndex == CorridorSiteCount;
                    if (tile.PathIndex >=
                        ConnectedRegionCatalog.RegionalPathStartIndex)
                    {
                        regionalConnected++;
                    }
                }

                if (tile.PathIndex > 0 &&
                    tile.PathIndex <= CorridorSiteCount &&
                    tile.Project != (int)YellowstoneSiteProject.None)
                {
                    restored++;
                }

                if (string.Equals(
                        tile.RegionId,
                        ConnectedRegionCatalog.CanyonCountryRegionId,
                        StringComparison.Ordinal))
                {
                    canyonCountryLand++;
                    if (tile.Project !=
                            (int)YellowstoneSiteProject.None &&
                        tile.State !=
                            (int)YellowstoneSiteState.Damaged)
                    {
                        canyonCountryRecovering++;
                    }
                }

                if (tile.Project ==
                        (int)YellowstoneSiteProject.RangerFieldStation ||
                    tile.Project ==
                        (int)YellowstoneSiteProject.QuietViewingShelter)
                {
                    facilities++;
                }

                tiles.Add(tileSnapshot);
            }

            List<YellowstoneWildlifeDestinationSnapshot> wildlife =
                BuildWildlifeDestinationSnapshots();
            bool bisonReachedCanyonCountry =
                WildlifeDestinationIsInRegion(
                    YellowstoneWildlifeGroup.Bison,
                    ConnectedRegionCatalog.CanyonCountryRegionId);
            YellowstoneCorridorAccess access = CurrentAccess();
            YellowstoneRegionalApproach regionalApproach =
                CurrentRegionalApproach();
            int regionalRouteSites =
                ConnectedRegionCatalog.CandidateSites(
                    regionalApproach).Count;
            return new LivingYellowstoneSnapshot(
                isAvailable,
                CurrentDirection(),
                access,
                WorkKind(_state.ActiveWork),
                active,
                WorkKind(_state.ActiveWork) == YellowstoneSiteWorkKind.None
                    ? 0f
                    : Mathf.Max(
                        0f,
                        (_state.WorkCompletesAtTick - currentTick) *
                        ParkTuning.SimulationStep),
                tiles,
                parkTiles,
                wildlife,
                routeConnected,
                restored,
                facilities,
                Mathf.Max(0, _state.ProjectsCompleted),
                Mathf.Max(0, _state.WildlifeMoves),
                _state.OpenPlanningEnabled
                    ? visitorNetwork.Income
                    : IncomePerCycle(access, connected),
                _state.OpenPlanningEnabled
                    ? visitorNetwork.Visitors
                    : AdditionalVisitors(access, connected),
                reachesEnd,
                _state.Tiles.Count,
                reachedRegions.Count,
                ExpectedParkRegionCount,
                _state.CanyonCountrySurveyed,
                regionalApproach,
                canyonCountryLand,
                canyonCountryRecovering,
                regionalRouteSites,
                regionalConnected,
                bisonReachedCanyonCountry,
                _state.RegionalWildlifeCrossings,
                _state.OpenPlanningEnabled,
                visitorNetwork.Route,
                visitorNetwork.RoadTiles,
                visitorNetwork.TrailTiles,
                visitorNetwork.Throughput,
                visitorNetwork.RoadPollutionPerSecond);
        }

        public bool TryCommit(
            YellowstoneExpansionDirection direction,
            bool isAvailable,
            out string reason)
        {
            EnsureInitialized(isAvailable);
            if (!isAvailable)
            {
                reason =
                    "Restore Buffalo Plains before choosing where the living park grows.";
                return false;
            }

            if (!Enum.IsDefined(
                    typeof(YellowstoneExpansionDirection),
                    direction) ||
                direction == YellowstoneExpansionDirection.None)
            {
                reason = "Choose the north wildlife corridor or south wetland route.";
                return false;
            }

            if (CurrentDirection() != YellowstoneExpansionDirection.None)
            {
                reason =
                    "The first range is already committed. Care for that land before opening another.";
                return false;
            }

            ParkResourceCost cost = CommitmentCost(direction);
            if (!_economy.TrySpend(
                    cost,
                    EconomyReason.LivingYellowstoneWork,
                    ParkContentIds.LivingYellowstoneProgram,
                    out reason))
            {
                return false;
            }

            _state.ExpansionDirection = (int)direction;
            _state.Tiles = CreateCommittedTiles(direction);
            UpdateWildlifeDestinations(countMovement: false, out _);
            reason = string.Empty;
            return true;
        }

        public bool TrySurveyCanyonCountry(
            bool isAvailable,
            out string reason)
        {
            EnsureInitialized(isAvailable);
            if (!isAvailable ||
                CurrentDirection() == YellowstoneExpansionDirection.None)
            {
                reason =
                    "Restore Buffalo Plains and choose the first open range before looking beyond it.";
                return false;
            }

            if (_state.CanyonCountrySurveyed)
            {
                reason =
                    "Canyon Country is already marked in the field journal.";
                return false;
            }

            LivingYellowstoneTileSaveState openingEnd =
                FindTileByPathIndex(CorridorSiteCount);
            if (openingEnd == null ||
                !ConnectedRouteCoordinates().Contains(
                    new YellowstoneHexCoordinate(
                        openingEnd.Q,
                        openingEnd.R)))
            {
                reason =
                    "Finish the ranger trail through the opening range before sending a survey team beyond Hayden.";
                return false;
            }

            ParkResourceCost cost = ConnectedRegionCatalog.SurveyCost;
            if (!_economy.TrySpend(
                    cost,
                    EconomyReason.LivingYellowstoneWork,
                    ParkContentIds.ConnectedRegionProgram + ".survey",
                    out reason))
            {
                return false;
            }

            ActivateCanyonCountry();
            _state.CanyonCountrySurveyed = true;
            reason = string.Empty;
            return true;
        }

        public bool TryCommitRegionalApproach(
            YellowstoneRegionalApproach approach,
            bool isAvailable,
            out string reason)
        {
            EnsureInitialized(isAvailable);
            if (!_state.CanyonCountrySurveyed)
            {
                reason =
                    "Survey Canyon Country before choosing how the park enters it.";
                return false;
            }

            if (!Enum.IsDefined(
                    typeof(YellowstoneRegionalApproach),
                    approach) ||
                approach == YellowstoneRegionalApproach.None)
            {
                reason = "Choose the Scenic Rim or the Quiet Passage.";
                return false;
            }

            if (CurrentRegionalApproach() !=
                YellowstoneRegionalApproach.None)
            {
                reason =
                    "The Canyon Country passage is already chosen. The ranger crew must care for the ground now.";
                return false;
            }

            ParkResourceCost cost =
                ConnectedRegionCatalog.ApproachCost(approach);
            if (!_economy.TrySpend(
                    cost,
                    EconomyReason.LivingYellowstoneWork,
                    ParkContentIds.ConnectedRegionProgram + ".approach",
                    out reason))
            {
                return false;
            }

            _state.RegionalApproach = (int)approach;
            IReadOnlyList<YellowstoneRegionalSiteDefinition> definitions =
                ConnectedRegionCatalog.CandidateSites(approach);
            YellowstoneCorridorAccess access = CurrentAccess();
            for (int i = 0; i < definitions.Count; i++)
            {
                YellowstoneRegionalSiteDefinition definition =
                    definitions[i];
                LivingYellowstoneTileSaveState tile =
                    FindTile(definition.Coordinate);
                if (tile == null)
                {
                    continue;
                }

                tile.IsManaged = true;
                tile.PathIndex = definition.PathIndex;
                if (tile.RegionSiteIndex < 0)
                {
                    tile.RegionSiteIndex =
                        definition.PathIndex;
                }
                tile.SiteName = definition.DisplayName;
                tile.State = (int)YellowstoneSiteState.Damaged;
                tile.Project = (int)YellowstoneSiteProject.None;
                tile.Access = (int)access;
                tile.RouteMask = 0;
                tile.TrailBuilt = false;
                tile.Condition = Mathf.Min(tile.Condition, 48f);
                tile.Disturbance = approach ==
                    YellowstoneRegionalApproach.ScenicRim
                        ? Mathf.Max(tile.Disturbance, 42f)
                        : Mathf.Max(tile.Disturbance, 27f);
                tile.TourismValue = approach ==
                    YellowstoneRegionalApproach.ScenicRim
                        ? Mathf.Max(tile.TourismValue, 74f + i * 2f)
                        : Mathf.Max(tile.TourismValue, 42f + i);
                if (approach ==
                    YellowstoneRegionalApproach.QuietPassage)
                {
                    tile.Shelter = Mathf.Min(
                        100f,
                        tile.Shelter + 12f);
                    tile.Quiet = Mathf.Min(100f, tile.Quiet + 14f);
                }
            }

            UpdateWildlifeDestinations(countMovement: false, out _);
            reason = string.Empty;
            return true;
        }

        public bool TryStartWork(
            YellowstoneHexCoordinate coordinate,
            YellowstoneSiteWorkKind work,
            bool isAvailable,
            bool sharedCrewAvailable,
            long currentTick,
            out string reason)
        {
            EnsureInitialized(isAvailable);
            if (!isAvailable || CurrentDirection() ==
                YellowstoneExpansionDirection.None)
            {
                reason = "Choose a direction for the first open range.";
                return false;
            }

            if (!sharedCrewAvailable || IsCrewBusy)
            {
                reason =
                    "The ranger crew is already tending another part of the park.";
                return false;
            }

            if (!Enum.IsDefined(typeof(YellowstoneSiteWorkKind), work) ||
                work == YellowstoneSiteWorkKind.None)
            {
                reason = "Choose a field project.";
                return false;
            }

            LivingYellowstoneTileSaveState tile = FindTile(coordinate);
            if (tile == null ||
                !tile.IsManaged ||
                tile.PathIndex <= 0)
            {
                reason = "Choose a site beyond Buffalo Plains.";
                return false;
            }

            HashSet<YellowstoneHexCoordinate> connected =
                ConnectedRouteCoordinates();
            switch (work)
            {
                case YellowstoneSiteWorkKind.RestoreLand:
                    if (tile.Project != (int)YellowstoneSiteProject.None ||
                        HabitatHealth(tile) >= 72f)
                    {
                        reason = "This site is already recovering well.";
                        return false;
                    }

                    break;
                case YellowstoneSiteWorkKind.LayRangerTrail:
                    if (tile.TrailBuilt)
                    {
                        reason = "A ranger trail already reaches this site.";
                        return false;
                    }

                    if (tile.Project ==
                            (int)YellowstoneSiteProject.None ||
                        HabitatHealth(tile) < 50f)
                    {
                        reason =
                            "Heal the land before bringing a trail through it.";
                        return false;
                    }

                    if (!HasConnectedTrailPredecessor(
                            tile,
                            connected))
                    {
                        reason =
                            "Extend the ranger trail from the last connected site.";
                        return false;
                    }

                    break;
                case YellowstoneSiteWorkKind.BuildFieldStation:
                case YellowstoneSiteWorkKind.BuildQuietShelter:
                    if (!connected.Contains(coordinate))
                    {
                        reason =
                            "Connect this site to the ranger trail before building here.";
                        return false;
                    }

                    if (tile.Project ==
                            (int)YellowstoneSiteProject.RangerFieldStation ||
                        tile.Project ==
                            (int)YellowstoneSiteProject.QuietViewingShelter)
                    {
                        reason = "This site already holds a field facility.";
                        return false;
                    }

                    break;
                case YellowstoneSiteWorkKind.RepairSite:
                    if (tile.Condition >= 88f &&
                        tile.State != (int)YellowstoneSiteState.Damaged)
                    {
                        reason = "This site does not need ranger repair.";
                        return false;
                    }

                    break;
            }

            ParkResourceCost cost = WorkCost(work);
            if (!_economy.TrySpend(
                    cost,
                    EconomyReason.LivingYellowstoneWork,
                    SiteSourceId(coordinate, work),
                    out reason))
            {
                return false;
            }

            _state.ActiveWork = (int)work;
            _state.ActiveQ = coordinate.Q;
            _state.ActiveR = coordinate.R;
            _state.WorkStartedAtTick = currentTick;
            _state.WorkCompletesAtTick =
                currentTick + WorkDurationTicks(work, tile.PathIndex);
            tile.State = (int)YellowstoneSiteState.Restoring;
            reason = string.Empty;
            return true;
        }

        public bool TrySetAccess(
            YellowstoneCorridorAccess access,
            bool isAvailable,
            out string reason)
        {
            EnsureInitialized(isAvailable);
            if (!isAvailable ||
                CurrentDirection() == YellowstoneExpansionDirection.None)
            {
                reason = "Choose and begin restoring an open range first.";
                return false;
            }

            if (!Enum.IsDefined(typeof(YellowstoneCorridorAccess), access))
            {
                reason = "Choose a valid visitor plan.";
                return false;
            }

            if (access != YellowstoneCorridorAccess.Protected &&
                ConnectedRouteCoordinates().Count < 2)
            {
                reason =
                    "Lay the first ranger trail before welcoming visitors.";
                return false;
            }

            for (int i = 0; i < _state.Tiles.Count; i++)
            {
                if (_state.Tiles[i].PathIndex > 0)
                {
                    _state.Tiles[i].Access = (int)access;
                }
            }

            reason = string.Empty;
            return true;
        }

        public LivingYellowstoneTickResult Tick(
            float deltaTime,
            long currentTick,
            bool isAvailable,
            IReadOnlyList<StructureState> structures = null)
        {
            EnsureInitialized(isAvailable);
            if (!isAvailable ||
                CurrentDirection() == YellowstoneExpansionDirection.None)
            {
                return default;
            }

            bool workCompleted = false;
            YellowstoneSiteWorkKind completedWork =
                YellowstoneSiteWorkKind.None;
            YellowstoneHexCoordinate completedCoordinate = default;
            if (IsCrewBusy &&
                currentTick >= _state.WorkCompletesAtTick)
            {
                workCompleted = true;
                completedWork = WorkKind(_state.ActiveWork);
                completedCoordinate = new YellowstoneHexCoordinate(
                    _state.ActiveQ,
                    _state.ActiveR);
                CompleteWork(completedWork, completedCoordinate);
            }

            YellowstoneCorridorAccess access = CurrentAccess();
            HashSet<YellowstoneHexCoordinate> connected =
                ConnectedRouteCoordinates();
            VisitorNetworkAnalysis visitorNetwork =
                AnalyzeVisitorNetwork(structures);
            int income = 0;
            bool welcomesVisitors = _state.OpenPlanningEnabled
                ? visitorNetwork.Visitors > 0
                : access != YellowstoneCorridorAccess.Protected &&
                  connected.Count > 1;
            if (welcomesVisitors)
            {
                _state.IncomeTimer += deltaTime;
                while (_state.IncomeTimer >= IncomeCycleSeconds)
                {
                    _state.IncomeTimer -= IncomeCycleSeconds;
                    int cycleIncome = _state.OpenPlanningEnabled
                        ? visitorNetwork.Income
                        : IncomePerCycle(access, connected);
                    if (cycleIncome > 0)
                    {
                        income += cycleIncome;
                        _economy.Credit(
                            ParkResourceKind.Cash,
                            cycleIncome,
                            EconomyReason.LivingYellowstoneIncome,
                            ParkContentIds.LivingYellowstoneProgram);
                    }
                }
            }
            else
            {
                _state.IncomeTimer = 0f;
            }

            bool damaged = false;
            string damageMessage = string.Empty;
            _state.EcologyTimer += deltaTime;
            while (_state.EcologyTimer >= EcologyCycleSeconds)
            {
                _state.EcologyTimer -= EcologyCycleSeconds;
                bool cycleDamaged = false;
                string cycleDamageMessage = string.Empty;
                if (_state.OpenPlanningEnabled)
                {
                    ApplyVisitorNetworkPressure(visitorNetwork);
                }
                else
                {
                    ApplyAccessPressure(
                        access,
                        connected,
                        out cycleDamaged,
                        out cycleDamageMessage);
                }

                ApplyPollution(structures, visitorNetwork);
                if (cycleDamaged)
                {
                    damaged = true;
                    damageMessage = cycleDamageMessage;
                }
            }

            bool wildlifeMoved = UpdateWildlifeDestinations(
                countMovement: true,
                out string wildlifeMessage);
            return new LivingYellowstoneTickResult(
                workCompleted,
                completedWork,
                completedCoordinate,
                income,
                wildlifeMoved,
                wildlifeMessage,
                damaged,
                damageMessage);
        }

        public LivingYellowstoneSaveState Capture()
        {
            LivingYellowstoneSaveState copy =
                new LivingYellowstoneSaveState
                {
                    Initialized = _state.Initialized,
                    OpenPlanningEnabled =
                        _state.OpenPlanningEnabled,
                    ExpansionDirection = _state.ExpansionDirection,
                    ActiveWork = _state.ActiveWork,
                    ActiveQ = _state.ActiveQ,
                    ActiveR = _state.ActiveR,
                    WorkStartedAtTick = _state.WorkStartedAtTick,
                    WorkCompletesAtTick = _state.WorkCompletesAtTick,
                    IncomeTimer = _state.IncomeTimer,
                    EcologyTimer = _state.EcologyTimer,
                    ProjectsCompleted = _state.ProjectsCompleted,
                    WildlifeMoves = _state.WildlifeMoves,
                    CanyonCountrySurveyed =
                        _state.CanyonCountrySurveyed,
                    RegionalApproach = _state.RegionalApproach,
                    RegionalProjectsCompleted =
                        _state.RegionalProjectsCompleted,
                    RegionalWildlifeCrossings =
                        _state.RegionalWildlifeCrossings,
                    HasBisonDestination = _state.HasBisonDestination,
                    BisonQ = _state.BisonQ,
                    BisonR = _state.BisonR,
                    HasElkDestination = _state.HasElkDestination,
                    ElkQ = _state.ElkQ,
                    ElkR = _state.ElkR,
                    HasFoxDestination = _state.HasFoxDestination,
                    FoxQ = _state.FoxQ,
                    FoxR = _state.FoxR,
                    HasGeeseDestination = _state.HasGeeseDestination,
                    GeeseQ = _state.GeeseQ,
                    GeeseR = _state.GeeseR
                };
            for (int i = 0; i < _state.Tiles.Count; i++)
            {
                copy.Tiles.Add(CloneTile(_state.Tiles[i]));
            }

            return copy;
        }

        public void Restore(
            LivingYellowstoneSaveState state,
            bool isAvailable,
            long currentTick)
        {
            _state = state == null
                ? new LivingYellowstoneSaveState()
                : CloneState(state);
            _cachedVisitorNetworkSignature = int.MinValue;
            MigrateToParkAuthority(_state);
            EnsureInitialized(isAvailable);
            if (!IsCrewBusy)
            {
                _state.WorkStartedAtTick = 0;
                _state.WorkCompletesAtTick = 0;
            }
            else if (_state.WorkCompletesAtTick < currentTick)
            {
                _state.WorkCompletesAtTick = currentTick;
            }

            if (CurrentDirection() != YellowstoneExpansionDirection.None)
            {
                UpdateWildlifeDestinations(countMovement: false, out _);
            }
        }

        public static bool TryValidate(
            LivingYellowstoneSaveState state,
            out string error)
        {
            if (state == null)
            {
                error = "Living Yellowstone state is missing.";
                return false;
            }

            if (state.Tiles == null)
            {
                error = "Living Yellowstone sites are missing.";
                return false;
            }

            if (!Enum.IsDefined(
                    typeof(YellowstoneExpansionDirection),
                    state.ExpansionDirection) ||
                !Enum.IsDefined(
                    typeof(YellowstoneSiteWorkKind),
                    state.ActiveWork) ||
                !Enum.IsDefined(
                    typeof(YellowstoneRegionalApproach),
                    state.RegionalApproach))
            {
                error = "Living Yellowstone contains an unknown direction or field project.";
                return false;
            }

            YellowstoneExpansionDirection direction =
                (YellowstoneExpansionDirection)state.ExpansionDirection;
            if (direction == YellowstoneExpansionDirection.None)
            {
                if (state.Tiles.Count > 0 ||
                    state.CanyonCountrySurveyed ||
                    state.RegionalApproach !=
                        (int)YellowstoneRegionalApproach.None)
                {
                    error =
                        "Uncommitted Living Yellowstone state contains corridor sites.";
                    return false;
                }

                error = string.Empty;
                return true;
            }

            if (state.Tiles.Count != AuthoritativeLandTileCount)
            {
                error =
                    "Living Yellowstone must carry every eligible Yellowstone land tile.";
                return false;
            }

            HashSet<YellowstoneHexCoordinate> coordinates =
                new HashSet<YellowstoneHexCoordinate>();
            HashSet<int> pathIndices = new HashSet<int>();
            HashSet<int> canyonSiteIndices = new HashSet<int>();
            int openingManagedSites = 0;
            int canyonManagedSites = 0;
            for (int i = 0; i < state.Tiles.Count; i++)
            {
                LivingYellowstoneTileSaveState tile = state.Tiles[i];
                if (tile == null)
                {
                    error = $"Living Yellowstone site {i} is missing.";
                    return false;
                }

                YellowstoneHexCoordinate coordinate =
                    new YellowstoneHexCoordinate(tile.Q, tile.R);
                if (!coordinates.Add(coordinate) ||
                    !YellowstoneContinuousMap.TryGetTile(
                        coordinate,
                        out YellowstoneWorldTile worldTile) ||
                    worldTile.Biome == YellowstoneTileBiome.Lake)
                {
                    error =
                        $"Living Yellowstone site {i} has an invalid identity.";
                    return false;
                }

                if (tile.IsManaged)
                {
                    if (tile.PathIndex >= 0 &&
                        !pathIndices.Add(tile.PathIndex))
                    {
                        error =
                            $"Living Yellowstone site {i} has an invalid managed path.";
                        return false;
                    }

                    if (tile.PathIndex >= 0 &&
                        tile.PathIndex <= CorridorSiteCount)
                    {
                        openingManagedSites++;
                    }

                    if (string.Equals(
                            tile.RegionId,
                            ConnectedRegionCatalog
                                .CanyonCountryRegionId,
                            StringComparison.Ordinal))
                    {
                        canyonManagedSites++;
                        if (state.CanyonCountrySurveyed &&
                            (tile.RegionSiteIndex < 0 ||
                             !canyonSiteIndices.Add(
                                 tile.RegionSiteIndex)))
                        {
                            error =
                                $"Living Yellowstone site {i} has an invalid Canyon Country identity.";
                            return false;
                        }
                    }

                    if (tile.PathIndex < 0 &&
                        (!state.CanyonCountrySurveyed ||
                         !string.Equals(
                             tile.RegionId,
                             ConnectedRegionCatalog
                                 .CanyonCountryRegionId,
                             StringComparison.Ordinal) ||
                         tile.RegionSiteIndex < 0))
                    {
                        error =
                            $"Living Yellowstone site {i} has an invalid managed path.";
                        return false;
                    }
                }
                else if (tile.PathIndex != -1 ||
                         tile.RegionSiteIndex != -1 ||
                         tile.TrailBuilt ||
                         tile.RouteMask != 0)
                {
                    error =
                        $"Living Yellowstone site {i} has inactive route state.";
                    return false;
                }

                if (!Enum.IsDefined(
                        typeof(YellowstoneSiteState),
                        tile.State) ||
                    !Enum.IsDefined(
                        typeof(YellowstoneSiteProject),
                        tile.Project) ||
                    !Enum.IsDefined(
                        typeof(YellowstoneCorridorAccess),
                        tile.Access) ||
                    tile.RouteMask < 0 ||
                    tile.RouteMask > 63 ||
                    !InRange(tile.Water) ||
                    !InRange(tile.Forage) ||
                    !InRange(tile.Shelter) ||
                    !InRange(tile.Quiet) ||
                    !InRange(tile.Condition) ||
                    !InRange(tile.Disturbance) ||
                    !InRange(tile.TourismValue) ||
                    !InRange(tile.Pollution) ||
                    !string.Equals(
                        tile.RegionId,
                        worldTile.RegionId,
                        StringComparison.Ordinal))
                {
                    error =
                        $"Living Yellowstone site {i} contains invalid state.";
                    return false;
                }
            }

            IReadOnlyList<YellowstoneCorridorSiteDefinition> definitions =
                CandidateSites(direction);
            if (openingManagedSites != definitions.Count)
            {
                error =
                    "Living Yellowstone opening range must contain seven managed sites.";
                return false;
            }

            for (int i = 0; i < definitions.Count; i++)
            {
                LivingYellowstoneTileSaveState tile = null;
                for (int tileIndex = 0;
                     tileIndex < state.Tiles.Count;
                     tileIndex++)
                {
                    if (state.Tiles[tileIndex].IsManaged &&
                        state.Tiles[tileIndex].PathIndex == i)
                    {
                        tile = state.Tiles[tileIndex];
                        break;
                    }
                }

                if (tile == null ||
                    tile.Q != definitions[i].Coordinate.Q ||
                    tile.R != definitions[i].Coordinate.R)
                {
                    error =
                        "Living Yellowstone corridor no longer matches its stable world sites.";
                    return false;
                }
            }

            YellowstoneRegionalApproach regionalApproach =
                (YellowstoneRegionalApproach)state.RegionalApproach;
            if (!state.CanyonCountrySurveyed)
            {
                if (regionalApproach !=
                        YellowstoneRegionalApproach.None ||
                    state.Tiles.Exists(
                        tile =>
                            tile != null &&
                            tile.PathIndex >=
                            ConnectedRegionCatalog
                                .RegionalPathStartIndex))
                {
                    error =
                        "An unsurveyed Living Yellowstone save contains a Canyon Country passage.";
                    return false;
                }
            }
            else
            {
                int expectedCanyonLand = 0;
                IReadOnlyList<YellowstoneWorldTile> worldTiles =
                    YellowstoneContinuousMap.Tiles;
                for (int i = 0; i < worldTiles.Count; i++)
                {
                    if (worldTiles[i].Biome !=
                            YellowstoneTileBiome.Lake &&
                        string.Equals(
                            worldTiles[i].RegionId,
                            ConnectedRegionCatalog
                                .CanyonCountryRegionId,
                            StringComparison.Ordinal))
                    {
                        expectedCanyonLand++;
                    }
                }

                if (canyonManagedSites != expectedCanyonLand)
                {
                    error =
                        "Canyon Country survey must activate every land in the connected range.";
                    return false;
                }

                IReadOnlyList<YellowstoneRegionalSiteDefinition>
                    regionalDefinitions =
                        ConnectedRegionCatalog.CandidateSites(
                            regionalApproach);
                for (int i = 0;
                     i < regionalDefinitions.Count;
                     i++)
                {
                    YellowstoneRegionalSiteDefinition definition =
                        regionalDefinitions[i];
                    LivingYellowstoneTileSaveState tile = null;
                    for (int tileIndex = 0;
                         tileIndex < state.Tiles.Count;
                         tileIndex++)
                    {
                        if (state.Tiles[tileIndex].PathIndex ==
                            definition.PathIndex)
                        {
                            tile = state.Tiles[tileIndex];
                            break;
                        }
                    }

                    if (tile == null ||
                        tile.Q != definition.Coordinate.Q ||
                        tile.R != definition.Coordinate.R)
                    {
                        error =
                            "Canyon Country passage no longer matches its stable world lands.";
                        return false;
                    }
                }
            }

            for (int i = 0; i < state.Tiles.Count; i++)
            {
                LivingYellowstoneTileSaveState tile = state.Tiles[i];
                YellowstoneHexCoordinate coordinate =
                    new YellowstoneHexCoordinate(tile.Q, tile.R);
                for (int directionIndex = 0;
                     directionIndex < NeighborDirections.Length;
                     directionIndex++)
                {
                    bool hasEdge =
                        (tile.RouteMask & (1 << directionIndex)) != 0;
                    if (!hasEdge)
                    {
                        continue;
                    }

                    YellowstoneHexCoordinate delta =
                        NeighborDirections[directionIndex];
                    YellowstoneHexCoordinate target =
                        new YellowstoneHexCoordinate(
                            coordinate.Q + delta.Q,
                            coordinate.R + delta.R);
                    LivingYellowstoneTileSaveState neighbor = null;
                    for (int neighborIndex = 0;
                         neighborIndex < state.Tiles.Count;
                         neighborIndex++)
                    {
                        LivingYellowstoneTileSaveState candidate =
                            state.Tiles[neighborIndex];
                        if (candidate.Q == target.Q &&
                            candidate.R == target.R)
                        {
                            neighbor = candidate;
                            break;
                        }
                    }

                    int reverseDirection = (directionIndex + 3) % 6;
                    if (!tile.TrailBuilt ||
                        neighbor == null ||
                        !neighbor.TrailBuilt ||
                        (neighbor.RouteMask &
                         (1 << reverseDirection)) == 0)
                    {
                        error =
                            $"Living Yellowstone site {i} contains an invalid route.";
                        return false;
                    }
                }
            }

            if (state.ActiveWork != (int)YellowstoneSiteWorkKind.None &&
                !coordinates.Contains(
                    new YellowstoneHexCoordinate(
                        state.ActiveQ,
                        state.ActiveR)))
            {
                error =
                    "Living Yellowstone field work targets an unknown site.";
                return false;
            }

            error = string.Empty;
            return true;
        }

        public static ParkResourceCost CommitmentCost(
            YellowstoneExpansionDirection direction)
        {
            return direction ==
                YellowstoneExpansionDirection.NorthWildlifeCorridor
                ? new ParkResourceCost(55)
                : new ParkResourceCost(70);
        }

        public static ParkResourceCost WorkCost(
            YellowstoneSiteWorkKind work)
        {
            switch (work)
            {
                case YellowstoneSiteWorkKind.RestoreLand:
                    return new ParkResourceCost(35);
                case YellowstoneSiteWorkKind.LayRangerTrail:
                    return new ParkResourceCost(25);
                case YellowstoneSiteWorkKind.BuildFieldStation:
                    return new ParkResourceCost(85);
                case YellowstoneSiteWorkKind.BuildQuietShelter:
                    return new ParkResourceCost(70);
                case YellowstoneSiteWorkKind.RepairSite:
                    return new ParkResourceCost(30);
                default:
                    return new ParkResourceCost(0);
            }
        }

        public static string DirectionDisplayName(
            YellowstoneExpansionDirection direction)
        {
            switch (direction)
            {
                case YellowstoneExpansionDirection.NorthWildlifeCorridor:
                    return "North Wildlife Corridor";
                case YellowstoneExpansionDirection.SouthWetlandRoute:
                    return "South Wetland Route";
                default:
                    return "No Open Range Chosen";
            }
        }

        public static string AccessDisplayName(
            YellowstoneCorridorAccess access)
        {
            switch (access)
            {
                case YellowstoneCorridorAccess.Protected:
                    return "Keep It Quiet";
                case YellowstoneCorridorAccess.RangerGuided:
                    return "Ranger-Guided";
                case YellowstoneCorridorAccess.OpenTrail:
                    return "Open Trail";
                default:
                    return access.ToString();
            }
        }

        public static string WorkDisplayName(
            YellowstoneSiteWorkKind work)
        {
            switch (work)
            {
                case YellowstoneSiteWorkKind.RestoreLand:
                    return "Heal the Land";
                case YellowstoneSiteWorkKind.LayRangerTrail:
                    return "Lay a Ranger Trail";
                case YellowstoneSiteWorkKind.BuildFieldStation:
                    return "Raise a Field Station";
                case YellowstoneSiteWorkKind.BuildQuietShelter:
                    return "Build a Quiet Shelter";
                case YellowstoneSiteWorkKind.RepairSite:
                    return "Mend the Site";
                default:
                    return "No Field Work";
            }
        }

        private void EnsureInitialized(bool isAvailable)
        {
            if (!isAvailable)
            {
                return;
            }

            if (_state.OpenPlanningEnabled &&
                (_state.Tiles == null || _state.Tiles.Count == 0))
            {
                // The old north/south value remains only as a compatibility
                // seed for established ecology and saves. Current gameplay
                // never presents it as a commitment or constrains construction
                // to its authored sites.
                _state.ExpansionDirection =
                    (int)YellowstoneExpansionDirection
                        .NorthWildlifeCorridor;
                _state.Tiles = CreateCommittedTiles(
                    YellowstoneExpansionDirection
                        .NorthWildlifeCorridor);
                _cachedVisitorNetworkSignature = int.MinValue;
            }

            if (_state.Initialized)
            {
                return;
            }

            _state.Initialized = true;
        }

        private static List<LivingYellowstoneTileSaveState> CreateCommittedTiles(
            YellowstoneExpansionDirection direction)
        {
            IReadOnlyList<YellowstoneWorldTile> worldTiles =
                YellowstoneContinuousMap.Tiles;
            List<LivingYellowstoneTileSaveState> tiles =
                new List<LivingYellowstoneTileSaveState>(
                    AuthoritativeLandTileCount);
            Dictionary<YellowstoneHexCoordinate,
                LivingYellowstoneTileSaveState> byCoordinate =
                    new Dictionary<YellowstoneHexCoordinate,
                        LivingYellowstoneTileSaveState>(
                        AuthoritativeLandTileCount);
            for (int i = 0; i < worldTiles.Count; i++)
            {
                YellowstoneWorldTile worldTile = worldTiles[i];
                if (worldTile.Biome == YellowstoneTileBiome.Lake)
                {
                    continue;
                }

                LivingYellowstoneTileSaveState dormant =
                    CreateDormantParkTile(worldTile);
                tiles.Add(dormant);
                byCoordinate.Add(worldTile.Coordinate, dormant);
            }

            IReadOnlyList<YellowstoneCorridorSiteDefinition> definitions =
                CandidateSites(direction);
            for (int i = 0; i < definitions.Count; i++)
            {
                YellowstoneCorridorSiteDefinition definition = definitions[i];
                if (!byCoordinate.TryGetValue(
                        definition.Coordinate,
                        out LivingYellowstoneTileSaveState tile))
                {
                    continue;
                }

                bool origin = definition.PathIndex == 0;
                bool north = direction ==
                    YellowstoneExpansionDirection.NorthWildlifeCorridor;
                tile.PathIndex = definition.PathIndex;
                tile.RegionSiteIndex = definition.PathIndex;
                tile.SiteName = definition.DisplayName;
                tile.IsManaged = true;
                tile.State = (int)(origin
                    ? YellowstoneSiteState.Natural
                    : YellowstoneSiteState.Damaged);
                tile.Project = (int)(origin
                    ? YellowstoneSiteProject.HabitatRecovery
                    : YellowstoneSiteProject.None);
                tile.Access = (int)YellowstoneCorridorAccess.Protected;
                tile.RouteMask = 0;
                tile.TrailBuilt = origin;
                tile.Water = origin
                    ? 86f
                    : north
                        ? 34f + definition.PathIndex * 2f
                        : 66f + definition.PathIndex * 4f;
                tile.Forage = origin
                    ? 88f
                    : north
                        ? 48f + definition.PathIndex * 3f
                        : 54f + definition.PathIndex * 2f;
                tile.Shelter = origin
                    ? 82f
                    : north
                        ? 60f + definition.PathIndex * 4f
                        : 34f + definition.PathIndex * 2f;
                tile.Quiet = origin ? 84f : north ? 78f : 54f;
                tile.Condition = origin ? 100f : 54f;
                tile.Disturbance = origin ? 8f : north ? 10f : 17f;
                tile.TourismValue = origin
                    ? 38f
                    : north
                        ? 38f + definition.PathIndex * 3f
                        : 58f + definition.PathIndex * 4f;
            }

            return tiles;
        }

        private static LivingYellowstoneTileSaveState CreateDormantParkTile(
            YellowstoneWorldTile worldTile)
        {
            int variation = Mathf.Abs(
                StableTileHash(worldTile.Coordinate) % 9);
            float water;
            float forage;
            float shelter;
            float quiet;
            switch (worldTile.Biome)
            {
                case YellowstoneTileBiome.Forest:
                    water = 34f;
                    forage = 32f;
                    shelter = 52f;
                    quiet = 46f;
                    break;
                case YellowstoneTileBiome.Highlands:
                    water = 22f;
                    forage = 26f;
                    shelter = 42f;
                    quiet = 58f;
                    break;
                case YellowstoneTileBiome.Thermal:
                    water = 38f;
                    forage = 18f;
                    shelter = 20f;
                    quiet = 30f;
                    break;
                case YellowstoneTileBiome.Canyon:
                    water = 28f;
                    forage = 24f;
                    shelter = 48f;
                    quiet = 52f;
                    break;
                default:
                    water = 42f;
                    forage = 46f;
                    shelter = 28f;
                    quiet = 38f;
                    break;
            }

            return new LivingYellowstoneTileSaveState
            {
                Q = worldTile.Coordinate.Q,
                R = worldTile.Coordinate.R,
                PathIndex = -1,
                SiteName = string.Empty,
                State = (int)YellowstoneSiteState.Damaged,
                Project = (int)YellowstoneSiteProject.None,
                Access = (int)YellowstoneCorridorAccess.Protected,
                RouteMask = 0,
                TrailBuilt = false,
                Water = Mathf.Clamp(water + variation, 0f, 100f),
                Forage = Mathf.Clamp(forage + variation, 0f, 100f),
                Shelter = Mathf.Clamp(shelter + variation, 0f, 100f),
                Quiet = Mathf.Clamp(quiet + variation, 0f, 100f),
                Condition = 42f + variation,
                Disturbance = 34f + variation,
                TourismValue = 24f + variation,
                IsManaged = false,
                RegionId = worldTile.RegionId,
                RegionSiteIndex = -1
            };
        }

        private void ActivateCanyonCountry()
        {
            int regionSiteIndex = 0;
            for (int i = 0; i < _state.Tiles.Count; i++)
            {
                LivingYellowstoneTileSaveState tile = _state.Tiles[i];
                if (!string.Equals(
                        tile.RegionId,
                        ConnectedRegionCatalog.CanyonCountryRegionId,
                        StringComparison.Ordinal))
                {
                    continue;
                }

                tile.IsManaged = true;
                tile.RegionSiteIndex = regionSiteIndex++;
                if (string.IsNullOrWhiteSpace(tile.SiteName))
                {
                    tile.SiteName = "Canyon Country";
                }
            }
        }

        private void ApplyCanyonRecoveryWave(
            LivingYellowstoneTileSaveState source)
        {
            YellowstoneHexCoordinate sourceCoordinate =
                new YellowstoneHexCoordinate(source.Q, source.R);
            YellowstoneRegionalApproach approach =
                CurrentRegionalApproach();
            int radius = approach ==
                YellowstoneRegionalApproach.QuietPassage
                    ? 2
                    : 1;
            for (int i = 0; i < _state.Tiles.Count; i++)
            {
                LivingYellowstoneTileSaveState tile = _state.Tiles[i];
                if (!tile.IsManaged ||
                    !string.Equals(
                        tile.RegionId,
                        ConnectedRegionCatalog.CanyonCountryRegionId,
                        StringComparison.Ordinal))
                {
                    continue;
                }

                YellowstoneHexCoordinate coordinate =
                    new YellowstoneHexCoordinate(tile.Q, tile.R);
                int distance = YellowstoneContinuousMap.HexDistance(
                    sourceCoordinate,
                    coordinate);
                if (distance > radius)
                {
                    continue;
                }

                float strength = distance == 0 ? 1f : 0.58f;
                tile.Water = Mathf.Min(
                    100f,
                    tile.Water + 11f * strength);
                tile.Forage = Mathf.Min(
                    100f,
                    tile.Forage + 18f * strength);
                tile.Shelter = Mathf.Min(
                    100f,
                    tile.Shelter + 13f * strength);
                tile.Quiet = Mathf.Min(
                    100f,
                    tile.Quiet + 10f * strength);
                tile.Condition = Mathf.Min(
                    100f,
                    tile.Condition + 26f * strength);
                tile.Disturbance = Mathf.Max(
                    0f,
                    tile.Disturbance - 12f * strength);
                tile.Pollution = Mathf.Max(
                    0f,
                    tile.Pollution - 14f * strength);
                if (tile.Condition >= 63f &&
                    tile.Project ==
                        (int)YellowstoneSiteProject.None)
                {
                    tile.Project =
                        (int)YellowstoneSiteProject.HabitatRecovery;
                    tile.State =
                        (int)YellowstoneSiteState.Natural;
                }
            }
        }

        private void CompleteWork(
            YellowstoneSiteWorkKind work,
            YellowstoneHexCoordinate coordinate)
        {
            LivingYellowstoneTileSaveState tile = FindTile(coordinate);
            if (tile == null)
            {
                ClearWork();
                return;
            }

            switch (work)
            {
                case YellowstoneSiteWorkKind.RestoreLand:
                    tile.Project =
                        (int)YellowstoneSiteProject.HabitatRecovery;
                    tile.State = (int)YellowstoneSiteState.Natural;
                    tile.Water = Mathf.Min(100f, tile.Water + 16f);
                    tile.Forage = Mathf.Min(100f, tile.Forage + 22f);
                    tile.Shelter = Mathf.Min(100f, tile.Shelter + 18f);
                    tile.Quiet = Mathf.Min(100f, tile.Quiet + 8f);
                    tile.Condition = Mathf.Max(tile.Condition, 88f);
                    tile.Disturbance = Mathf.Max(
                        0f,
                        tile.Disturbance - 12f);
                    tile.Pollution = Mathf.Max(0f, tile.Pollution - 24f);
                    if (tile.PathIndex >=
                        ConnectedRegionCatalog.RegionalPathStartIndex)
                    {
                        ApplyCanyonRecoveryWave(tile);
                        _state.RegionalProjectsCompleted++;
                    }
                    break;
                case YellowstoneSiteWorkKind.LayRangerTrail:
                    tile.Project =
                        (int)YellowstoneSiteProject.ScreenedTrailhead;
                    tile.State = (int)YellowstoneSiteState.Built;
                    tile.TrailBuilt = true;
                    ConnectToTrailPredecessor(tile);
                    tile.Condition = 100f;
                    tile.Disturbance = Mathf.Min(
                        100f,
                        tile.Disturbance + 4f);
                    break;
                case YellowstoneSiteWorkKind.BuildFieldStation:
                    tile.Project =
                        (int)YellowstoneSiteProject.RangerFieldStation;
                    tile.State = (int)YellowstoneSiteState.Built;
                    tile.Condition = 100f;
                    tile.Quiet = Mathf.Min(100f, tile.Quiet + 8f);
                    break;
                case YellowstoneSiteWorkKind.BuildQuietShelter:
                    tile.Project =
                        (int)YellowstoneSiteProject.QuietViewingShelter;
                    tile.State = (int)YellowstoneSiteState.Built;
                    tile.Condition = 100f;
                    tile.Quiet = Mathf.Min(100f, tile.Quiet + 14f);
                    tile.Disturbance = Mathf.Max(
                        0f,
                        tile.Disturbance - 8f);
                    tile.Pollution = Mathf.Max(0f, tile.Pollution - 8f);
                    break;
                case YellowstoneSiteWorkKind.RepairSite:
                    tile.State = tile.Project ==
                        (int)YellowstoneSiteProject.HabitatRecovery
                        ? (int)YellowstoneSiteState.Natural
                        : (int)YellowstoneSiteState.Built;
                    tile.Condition = Mathf.Min(
                        100f,
                        tile.Condition + 48f);
                    tile.Quiet = Mathf.Min(100f, tile.Quiet + 8f);
                    tile.Disturbance = Mathf.Max(
                        0f,
                        tile.Disturbance - 16f);
                    tile.Pollution = Mathf.Max(0f, tile.Pollution - 12f);
                    if (tile.PathIndex >=
                        ConnectedRegionCatalog.RegionalPathStartIndex)
                    {
                        _state.RegionalProjectsCompleted++;
                    }
                    break;
            }

            _state.ProjectsCompleted++;
            ClearWork();
        }

        private void ClearWork()
        {
            _state.ActiveWork = (int)YellowstoneSiteWorkKind.None;
            _state.ActiveQ = 0;
            _state.ActiveR = 0;
            _state.WorkStartedAtTick = 0;
            _state.WorkCompletesAtTick = 0;
        }

        private bool HasConnectedTrailPredecessor(
            LivingYellowstoneTileSaveState tile)
        {
            HashSet<YellowstoneHexCoordinate> connected =
                ConnectedRouteCoordinates();
            return HasConnectedTrailPredecessor(tile, connected);
        }

        private bool HasConnectedTrailPredecessor(
            LivingYellowstoneTileSaveState tile,
            HashSet<YellowstoneHexCoordinate> connected)
        {
            if (tile.PathIndex ==
                ConnectedRegionCatalog.RegionalPathStartIndex)
            {
                return TryFindConnectedNeighbor(
                    tile,
                    connected,
                    out _);
            }

            LivingYellowstoneTileSaveState previous =
                FindTileByPathIndex(tile.PathIndex - 1);
            return previous != null &&
                   connected.Contains(
                       new YellowstoneHexCoordinate(
                           previous.Q,
                           previous.R)) &&
                   YellowstoneContinuousMap.AreNeighbors(
                       new YellowstoneHexCoordinate(
                           previous.Q,
                           previous.R),
                       new YellowstoneHexCoordinate(
                           tile.Q,
                           tile.R));
        }

        private void ConnectToTrailPredecessor(
            LivingYellowstoneTileSaveState tile)
        {
            LivingYellowstoneTileSaveState previous;
            if (tile.PathIndex ==
                ConnectedRegionCatalog.RegionalPathStartIndex)
            {
                if (!TryFindConnectedNeighbor(
                        tile,
                        ConnectedRouteCoordinates(),
                        out previous))
                {
                    return;
                }
            }
            else
            {
                previous = FindTileByPathIndex(tile.PathIndex - 1);
            }

            ConnectTiles(previous, tile);
        }

        private bool TryFindConnectedNeighbor(
            LivingYellowstoneTileSaveState tile,
            HashSet<YellowstoneHexCoordinate> connected,
            out LivingYellowstoneTileSaveState neighbor)
        {
            YellowstoneHexCoordinate coordinate =
                new YellowstoneHexCoordinate(tile.Q, tile.R);
            LivingYellowstoneTileSaveState best = null;
            int bestPathIndex = int.MaxValue;
            for (int direction = 0;
                 direction < NeighborDirections.Length;
                 direction++)
            {
                YellowstoneHexCoordinate delta =
                    NeighborDirections[direction];
                YellowstoneHexCoordinate candidateCoordinate =
                    new YellowstoneHexCoordinate(
                        coordinate.Q + delta.Q,
                        coordinate.R + delta.R);
                if (!connected.Contains(candidateCoordinate))
                {
                    continue;
                }

                LivingYellowstoneTileSaveState candidate =
                    FindTile(candidateCoordinate);
                if (candidate == null ||
                    !candidate.TrailBuilt ||
                    candidate.PathIndex < 0 ||
                    candidate.PathIndex >= bestPathIndex)
                {
                    continue;
                }

                best = candidate;
                bestPathIndex = candidate.PathIndex;
            }

            neighbor = best;
            return neighbor != null;
        }

        private static void ConnectTiles(
            LivingYellowstoneTileSaveState left,
            LivingYellowstoneTileSaveState right)
        {
            if (left == null || right == null)
            {
                return;
            }

            YellowstoneHexCoordinate leftCoordinate =
                new YellowstoneHexCoordinate(left.Q, left.R);
            YellowstoneHexCoordinate rightCoordinate =
                new YellowstoneHexCoordinate(right.Q, right.R);
            int fromLeft = DirectionIndex(
                leftCoordinate,
                rightCoordinate);
            int fromRight = DirectionIndex(
                rightCoordinate,
                leftCoordinate);
            if (fromLeft >= 0)
            {
                left.RouteMask |= 1 << fromLeft;
            }

            if (fromRight >= 0)
            {
                right.RouteMask |= 1 << fromRight;
            }
        }

        private HashSet<YellowstoneHexCoordinate>
            ConnectedRouteCoordinates()
        {
            HashSet<YellowstoneHexCoordinate> visited =
                new HashSet<YellowstoneHexCoordinate>();
            LivingYellowstoneTileSaveState origin =
                FindTileByPathIndex(0);
            if (origin == null || !origin.TrailBuilt)
            {
                return visited;
            }

            Queue<LivingYellowstoneTileSaveState> pending =
                new Queue<LivingYellowstoneTileSaveState>();
            pending.Enqueue(origin);
            visited.Add(
                new YellowstoneHexCoordinate(origin.Q, origin.R));
            while (pending.Count > 0)
            {
                LivingYellowstoneTileSaveState current = pending.Dequeue();
                YellowstoneHexCoordinate coordinate =
                    new YellowstoneHexCoordinate(current.Q, current.R);
                for (int direction = 0;
                     direction < NeighborDirections.Length;
                     direction++)
                {
                    if ((current.RouteMask & (1 << direction)) == 0)
                    {
                        continue;
                    }

                    YellowstoneHexCoordinate delta =
                        NeighborDirections[direction];
                    YellowstoneHexCoordinate next =
                        new YellowstoneHexCoordinate(
                            coordinate.Q + delta.Q,
                            coordinate.R + delta.R);
                    LivingYellowstoneTileSaveState nextTile =
                        FindTile(next);
                    if (nextTile == null ||
                        !nextTile.TrailBuilt ||
                        !visited.Add(next))
                    {
                        continue;
                    }

                    pending.Enqueue(nextTile);
                }
            }

            return visited;
        }

        private void ApplyAccessPressure(
            YellowstoneCorridorAccess access,
            HashSet<YellowstoneHexCoordinate> connected,
            out bool siteDamaged,
            out string damageMessage)
        {
            siteDamaged = false;
            damageMessage = string.Empty;
            for (int i = 0; i < _state.Tiles.Count; i++)
            {
                LivingYellowstoneTileSaveState tile = _state.Tiles[i];
                YellowstoneHexCoordinate coordinate =
                    new YellowstoneHexCoordinate(tile.Q, tile.R);
                if (tile.PathIndex == 0 || !connected.Contains(coordinate))
                {
                    continue;
                }

                bool wasDamaged =
                    tile.State == (int)YellowstoneSiteState.Damaged;
                switch (access)
                {
                    case YellowstoneCorridorAccess.Protected:
                        tile.Quiet = Mathf.Min(100f, tile.Quiet + 0.16f);
                        tile.Forage = Mathf.Min(100f, tile.Forage + 0.08f);
                        tile.Disturbance = Mathf.Max(
                            0f,
                            tile.Disturbance - 0.28f);
                        tile.Condition = Mathf.Min(
                            100f,
                            tile.Condition + 0.03f);
                        break;
                    case YellowstoneCorridorAccess.RangerGuided:
                        tile.Disturbance = Mathf.Min(
                            100f,
                            tile.Disturbance + 0.06f);
                        tile.Condition = Mathf.Max(
                            0f,
                            tile.Condition - 0.018f);
                        break;
                    case YellowstoneCorridorAccess.OpenTrail:
                        float sensitivity;
                        if (tile.PathIndex >=
                            ConnectedRegionCatalog.RegionalPathStartIndex)
                        {
                            sensitivity = CurrentRegionalApproach() ==
                                YellowstoneRegionalApproach.ScenicRim
                                    ? 1.35f
                                    : 0.82f;
                        }
                        else
                        {
                            sensitivity =
                                CurrentDirection() ==
                                YellowstoneExpansionDirection
                                    .SouthWetlandRoute
                                    ? 1.28f
                                    : 1f;
                        }
                        tile.Disturbance = Mathf.Min(
                            100f,
                            tile.Disturbance + 0.24f * sensitivity);
                        tile.Quiet = Mathf.Max(
                            0f,
                            tile.Quiet - 0.10f * sensitivity);
                        tile.Forage = Mathf.Max(
                            0f,
                            tile.Forage - 0.025f * sensitivity);
                        tile.Condition = Mathf.Max(
                            0f,
                            tile.Condition - 0.075f * sensitivity);
                        break;
                }

                if (tile.Condition <= 35f &&
                    tile.PathIndex > 0)
                {
                    tile.State = (int)YellowstoneSiteState.Damaged;
                    if (!wasDamaged)
                    {
                        siteDamaged = true;
                        damageMessage =
                            $"{tile.SiteName} is worn and needs ranger care.";
                    }
                }
            }
        }

        private bool UpdateWildlifeDestinations(
            bool countMovement,
            out string message)
        {
            bool moved = false;
            message = string.Empty;
            for (int groupIndex = 0; groupIndex < 4; groupIndex++)
            {
                YellowstoneWildlifeGroup group =
                    (YellowstoneWildlifeGroup)groupIndex;
                if (!TryBestWildlifeSite(
                        group,
                        out YellowstoneHexCoordinate coordinate,
                        out _,
                        out _))
                {
                    continue;
                }

                bool hadDestination = TryGetSavedDestination(
                    group,
                    out YellowstoneHexCoordinate previous);
                if (hadDestination && previous.Equals(coordinate))
                {
                    continue;
                }

                SetSavedDestination(group, coordinate);
                if (countMovement && hadDestination)
                {
                    moved = true;
                    _state.WildlifeMoves++;
                    LivingYellowstoneTileSaveState tile =
                        FindTile(coordinate);
                    LivingYellowstoneTileSaveState previousTile =
                        FindTile(previous);
                    bool enteredRegionalGround =
                        tile != null &&
                        (tile.PathIndex < 0 ||
                         tile.PathIndex >=
                            ConnectedRegionCatalog
                                .RegionalPathStartIndex) &&
                        string.Equals(
                            tile.RegionId,
                            ConnectedRegionCatalog
                                .CanyonCountryRegionId,
                            StringComparison.Ordinal);
                    bool previousWasRegionalGround =
                        previousTile != null &&
                        (previousTile.PathIndex < 0 ||
                         previousTile.PathIndex >=
                            ConnectedRegionCatalog
                                .RegionalPathStartIndex) &&
                        string.Equals(
                            previousTile.RegionId,
                            ConnectedRegionCatalog
                                .CanyonCountryRegionId,
                            StringComparison.Ordinal);
                    if (enteredRegionalGround &&
                        !previousWasRegionalGround)
                    {
                        _state.RegionalWildlifeCrossings++;
                    }

                    message =
                        $"{WildlifeDisplayName(group)} are moving toward " +
                        $"{tile?.SiteName ?? "healthier ground"}.";
                }
            }

            return moved;
        }

        private List<YellowstoneWildlifeDestinationSnapshot>
            BuildWildlifeDestinationSnapshots()
        {
            List<YellowstoneWildlifeDestinationSnapshot> result =
                new List<YellowstoneWildlifeDestinationSnapshot>(4);
            for (int groupIndex = 0; groupIndex < 4; groupIndex++)
            {
                YellowstoneWildlifeGroup group =
                    (YellowstoneWildlifeGroup)groupIndex;
                bool found = TryBestWildlifeSite(
                    group,
                    out YellowstoneHexCoordinate coordinate,
                    out float score,
                    out string reason);
                result.Add(
                    new YellowstoneWildlifeDestinationSnapshot(
                        group,
                        found,
                        coordinate,
                        score,
                        reason));
            }

            return result;
        }

        private bool TryBestWildlifeSite(
            YellowstoneWildlifeGroup group,
            out YellowstoneHexCoordinate coordinate,
            out float score,
            out string reason)
        {
            coordinate = default;
            score = 0f;
            reason = string.Empty;
            bool found = false;
            LivingYellowstoneTileSaveState best = null;
            HashSet<YellowstoneHexCoordinate> reachable =
                ReachableHabitatCoordinates(group);
            for (int i = 0; i < _state.Tiles.Count; i++)
            {
                LivingYellowstoneTileSaveState tile = _state.Tiles[i];
                if (!tile.IsManaged)
                {
                    continue;
                }

                YellowstoneHexCoordinate tileCoordinate =
                    new YellowstoneHexCoordinate(tile.Q, tile.R);
                if (!reachable.Contains(tileCoordinate))
                {
                    continue;
                }

                if (tile.PathIndex > 0 &&
                    tile.Project == (int)YellowstoneSiteProject.None)
                {
                    continue;
                }

                float candidate = WildlifeSuitability(group, tile);
                if (found && candidate <= score)
                {
                    continue;
                }

                found = true;
                best = tile;
                score = candidate;
                coordinate = tileCoordinate;
            }

            if (best != null)
            {
                reason = WildlifeReason(group, best);
            }

            return found;
        }

        private HashSet<YellowstoneHexCoordinate>
            ReachableHabitatCoordinates(
                YellowstoneWildlifeGroup group)
        {
            HashSet<YellowstoneHexCoordinate> reachable =
                new HashSet<YellowstoneHexCoordinate>();
            LivingYellowstoneTileSaveState origin =
                FindTileByPathIndex(0);
            if (origin == null)
            {
                return reachable;
            }

            YellowstoneHexCoordinate originCoordinate =
                new YellowstoneHexCoordinate(origin.Q, origin.R);
            reachable.Add(originCoordinate);
            Queue<YellowstoneHexCoordinate> pending =
                new Queue<YellowstoneHexCoordinate>();
            pending.Enqueue(originCoordinate);
            while (pending.Count > 0)
            {
                YellowstoneHexCoordinate coordinate = pending.Dequeue();
                for (int direction = 0;
                     direction < NeighborDirections.Length;
                     direction++)
                {
                    YellowstoneHexCoordinate delta =
                        NeighborDirections[direction];
                    YellowstoneHexCoordinate next =
                        new YellowstoneHexCoordinate(
                            coordinate.Q + delta.Q,
                            coordinate.R + delta.R);
                    if (reachable.Contains(next))
                    {
                        continue;
                    }

                    LivingYellowstoneTileSaveState tile = FindTile(next);
                    if (!CanWildlifeCross(group, tile))
                    {
                        continue;
                    }

                    reachable.Add(next);
                    pending.Enqueue(next);
                }
            }

            return reachable;
        }

        private static bool CanWildlifeCross(
            YellowstoneWildlifeGroup group,
            LivingYellowstoneTileSaveState tile)
        {
            if (tile == null ||
                !tile.IsManaged ||
                tile.Project == (int)YellowstoneSiteProject.None ||
                tile.State == (int)YellowstoneSiteState.Damaged ||
                tile.Condition < 42f ||
                tile.Pollution >= 68f)
            {
                return false;
            }

            float habitat = HabitatHealth(tile);
            switch (group)
            {
                case YellowstoneWildlifeGroup.Bison:
                    return habitat >= 48f && tile.Forage >= 48f;
                case YellowstoneWildlifeGroup.Elk:
                    return habitat >= 44f && tile.Shelter >= 38f;
                case YellowstoneWildlifeGroup.RedFoxFamily:
                    return habitat >= 46f && tile.Shelter >= 48f;
                default:
                    return habitat >= 42f && tile.Water >= 48f;
            }
        }

        private float WildlifeSuitability(
            YellowstoneWildlifeGroup group,
            LivingYellowstoneTileSaveState tile)
        {
            float score;
            switch (group)
            {
                case YellowstoneWildlifeGroup.Bison:
                    score =
                        tile.Forage * 0.45f +
                        tile.Water * 0.25f +
                        tile.Quiet * 0.20f +
                        tile.Shelter * 0.10f;
                    break;
                case YellowstoneWildlifeGroup.Elk:
                    score =
                        tile.Water * 0.35f +
                        tile.Shelter * 0.28f +
                        tile.Quiet * 0.25f +
                        tile.Forage * 0.12f;
                    break;
                case YellowstoneWildlifeGroup.RedFoxFamily:
                    score =
                        tile.Shelter * 0.46f +
                        tile.Quiet * 0.34f +
                        tile.Forage * 0.12f +
                        tile.Water * 0.08f;
                    break;
                default:
                    score =
                        tile.Water * 0.62f +
                        tile.Quiet * 0.22f +
                        tile.Forage * 0.16f;
                    break;
            }

            score -= tile.Disturbance * 0.42f;
            score -= tile.Pollution * 0.55f;
            if (tile.Project ==
                (int)YellowstoneSiteProject.QuietViewingShelter)
            {
                score += group == YellowstoneWildlifeGroup.RedFoxFamily
                    ? 5f
                    : group == YellowstoneWildlifeGroup.CanadaGeese
                        ? 3f
                        : 1.5f;
            }
            else if (tile.Project ==
                     (int)YellowstoneSiteProject.RangerFieldStation)
            {
                score += group == YellowstoneWildlifeGroup.Elk
                    ? 4f
                    : 1f;
            }

            if (tile.State == (int)YellowstoneSiteState.Damaged)
            {
                score -= 14f;
            }

            YellowstoneRegionalApproach regionalApproach =
                CurrentRegionalApproach();
            if (_state.CanyonCountrySurveyed &&
                regionalApproach !=
                    YellowstoneRegionalApproach.None &&
                (tile.PathIndex < 0 ||
                 tile.PathIndex >=
                    ConnectedRegionCatalog.RegionalPathStartIndex) &&
                string.Equals(
                    tile.RegionId,
                    ConnectedRegionCatalog.CanyonCountryRegionId,
                    StringComparison.Ordinal))
            {
                switch (group)
                {
                    case YellowstoneWildlifeGroup.Bison:
                        score += regionalApproach ==
                            YellowstoneRegionalApproach.QuietPassage
                                ? 30f
                                : 24f;
                        break;
                    case YellowstoneWildlifeGroup.Elk:
                        score += 20f;
                        break;
                    case YellowstoneWildlifeGroup.RedFoxFamily:
                        score += regionalApproach ==
                            YellowstoneRegionalApproach.QuietPassage
                                ? 18f
                                : 10f;
                        break;
                    default:
                        score += 8f;
                        break;
                }
            }

            return Mathf.Clamp(score, 0f, 100f);
        }

        private VisitorNetworkAnalysis AnalyzeVisitorNetwork(
            IReadOnlyList<StructureState> structures)
        {
            int signature = 17;
            if (structures != null)
            {
                unchecked
                {
                    for (int i = 0; i < structures.Count; i++)
                    {
                        StructureState structure = structures[i];
                        if (structure == null ||
                            !structure.IsVisitorWay)
                        {
                            continue;
                        }

                        signature = signature * 31 + structure.Id;
                        signature = signature * 31 +
                            (int)structure.Kind;
                        signature = signature * 31 + structure.WorldQ;
                        signature = signature * 31 + structure.WorldR;
                        signature = signature * 31 +
                            (structure.IsFunctional ? 1 : 0);
                    }
                }
            }

            if (signature == _cachedVisitorNetworkSignature)
            {
                return _cachedVisitorNetwork;
            }

            VisitorNetworkAnalysis analysis =
                new VisitorNetworkAnalysis();
            if (structures != null)
            {
                for (int i = 0; i < structures.Count; i++)
                {
                    StructureState structure = structures[i];
                    if (structure == null ||
                        !structure.HasWorldTile ||
                        !structure.IsVisitorWay ||
                        !structure.IsFunctional)
                    {
                        continue;
                    }

                    analysis.Ways[structure.WorldTile] =
                        structure.Kind == BuildKind.ParkRoad
                            ? YellowstoneVisitorWay.ParkRoad
                            : YellowstoneVisitorWay.RangerTrail;
                }
            }

            Dictionary<YellowstoneHexCoordinate,
                YellowstoneHexCoordinate> parent =
                    new Dictionary<YellowstoneHexCoordinate,
                        YellowstoneHexCoordinate>();
            Dictionary<YellowstoneHexCoordinate, int> distance =
                new Dictionary<YellowstoneHexCoordinate, int>();
            Queue<YellowstoneHexCoordinate> frontier =
                new Queue<YellowstoneHexCoordinate>();
            distance[VisitorEntrance] = 0;
            frontier.Enqueue(VisitorEntrance);
            YellowstoneHexCoordinate destination = default;
            float destinationScore = float.MinValue;
            bool hasTrailDestination = false;
            while (frontier.Count > 0)
            {
                YellowstoneHexCoordinate current = frontier.Dequeue();
                int currentDistance = distance[current];
                for (int direction = 0;
                     direction < NeighborDirections.Length;
                     direction++)
                {
                    YellowstoneHexCoordinate offset =
                        NeighborDirections[direction];
                    YellowstoneHexCoordinate neighbor =
                        new YellowstoneHexCoordinate(
                            current.Q + offset.Q,
                            current.R + offset.R);
                    if (!analysis.Ways.TryGetValue(
                            neighbor,
                            out YellowstoneVisitorWay way) ||
                        analysis.Connected.Contains(neighbor))
                    {
                        continue;
                    }

                    analysis.Connected.Add(neighbor);
                    parent[neighbor] = current;
                    distance[neighbor] = currentDistance + 1;
                    frontier.Enqueue(neighbor);
                    if (way == YellowstoneVisitorWay.ParkRoad)
                    {
                        analysis.RoadTiles++;
                    }
                    else
                    {
                        analysis.TrailTiles++;
                    }

                    float score =
                        VisitorDestinationScore(
                            neighbor,
                            way,
                            currentDistance + 1);
                    bool isTrail =
                        way == YellowstoneVisitorWay.RangerTrail;
                    if ((isTrail && !hasTrailDestination) ||
                        (isTrail == hasTrailDestination &&
                         score > destinationScore))
                    {
                        destinationScore = score;
                        destination = neighbor;
                        hasTrailDestination = isTrail ||
                            hasTrailDestination;
                    }
                }
            }

            analysis.Route.Add(VisitorEntrance);
            if (analysis.Connected.Count > 0 &&
                analysis.TrailTiles > 0)
            {
                List<YellowstoneHexCoordinate> reverse =
                    new List<YellowstoneHexCoordinate>();
                YellowstoneHexCoordinate cursor = destination;
                while (!cursor.Equals(VisitorEntrance))
                {
                    reverse.Add(cursor);
                    if (!parent.TryGetValue(
                            cursor,
                            out YellowstoneHexCoordinate previous))
                    {
                        reverse.Clear();
                        break;
                    }

                    cursor = previous;
                }

                reverse.Reverse();
                analysis.Route.AddRange(reverse);
            }

            if (analysis.RoadTiles > 0 &&
                analysis.TrailTiles > 0 &&
                analysis.Route.Count > 1)
            {
                int roadCapacity = 2 + analysis.RoadTiles * 3;
                int trailCapacity = 1 + analysis.TrailTiles * 2;
                analysis.Throughput = Mathf.Clamp(
                    Mathf.Min(roadCapacity, trailCapacity),
                    0,
                    16);
                analysis.Visitors = Mathf.Clamp(
                    analysis.Throughput,
                    0,
                    8);
                analysis.Income = Mathf.Max(
                    0,
                    Mathf.RoundToInt(
                        analysis.Visitors * 1.8f +
                        analysis.Route.Count * 0.65f));
                analysis.RoadPollutionPerSecond =
                    analysis.RoadTiles *
                    (0.06f + analysis.Visitors * 0.018f);
            }

            _cachedVisitorNetwork = analysis;
            _cachedVisitorNetworkSignature = signature;
            return analysis;
        }

        private float VisitorDestinationScore(
            YellowstoneHexCoordinate coordinate,
            YellowstoneVisitorWay way,
            int distance)
        {
            LivingYellowstoneTileSaveState tile =
                FindTileState(coordinate);
            if (tile == null)
            {
                return distance;
            }

            float habitat =
                (tile.Water + tile.Forage + tile.Shelter + tile.Quiet) *
                0.25f -
                tile.Disturbance * 0.22f -
                tile.Pollution * 0.45f;
            return tile.TourismValue * 0.8f +
                   habitat * 0.35f +
                   distance * 2.5f +
                   (way == YellowstoneVisitorWay.RangerTrail ? 12f : 0f);
        }

        private static bool HasAdjacentConnectedWay(
            YellowstoneHexCoordinate coordinate,
            VisitorNetworkAnalysis network,
            YellowstoneVisitorWay requiredWay)
        {
            for (int direction = 0;
                 direction < NeighborDirections.Length;
                 direction++)
            {
                YellowstoneHexCoordinate offset =
                    NeighborDirections[direction];
                YellowstoneHexCoordinate neighbor =
                    new YellowstoneHexCoordinate(
                        coordinate.Q + offset.Q,
                        coordinate.R + offset.R);
                if (!network.Connected.Contains(neighbor) ||
                    !network.Ways.TryGetValue(
                        neighbor,
                        out YellowstoneVisitorWay neighborWay) ||
                    (requiredWay != YellowstoneVisitorWay.None &&
                     neighborWay != requiredWay))
                {
                    continue;
                }

                return true;
            }

            return false;
        }

        private void ApplyVisitorNetworkPressure(
            VisitorNetworkAnalysis network)
        {
            if (network == null || network.Visitors <= 0)
            {
                return;
            }

            foreach (YellowstoneHexCoordinate coordinate in
                     network.Connected)
            {
                if (!network.Ways.TryGetValue(
                        coordinate,
                        out YellowstoneVisitorWay way) ||
                    way != YellowstoneVisitorWay.RangerTrail)
                {
                    continue;
                }

                LivingYellowstoneTileSaveState tile =
                    FindTileState(coordinate);
                if (tile == null)
                {
                    continue;
                }

                tile.Disturbance = Mathf.Clamp(
                    tile.Disturbance +
                    network.Visitors * 0.018f,
                    0f,
                    100f);
                tile.Quiet = Mathf.Clamp(
                    tile.Quiet -
                    network.Visitors * 0.004f,
                    0f,
                    100f);
            }
        }

        private LivingYellowstoneTileSaveState FindTileState(
            YellowstoneHexCoordinate coordinate)
        {
            for (int i = 0; i < _state.Tiles.Count; i++)
            {
                LivingYellowstoneTileSaveState tile = _state.Tiles[i];
                if (tile.Q == coordinate.Q &&
                    tile.R == coordinate.R)
                {
                    return tile;
                }
            }

            return null;
        }

        private void ApplyPollution(
            IReadOnlyList<StructureState> structures,
            VisitorNetworkAnalysis visitorNetwork = null)
        {
            if (_state.Tiles.Count == 0)
            {
                return;
            }

            Dictionary<YellowstoneHexCoordinate,
                LivingYellowstoneTileSaveState> byCoordinate =
                    new Dictionary<YellowstoneHexCoordinate,
                        LivingYellowstoneTileSaveState>(_state.Tiles.Count);
            for (int i = 0; i < _state.Tiles.Count; i++)
            {
                LivingYellowstoneTileSaveState tile = _state.Tiles[i];
                byCoordinate[new YellowstoneHexCoordinate(tile.Q, tile.R)] =
                    tile;
                float recovery =
                    tile.Project ==
                    (int)YellowstoneSiteProject.HabitatRecovery
                        ? 0.10f
                        : tile.Project ==
                          (int)YellowstoneSiteProject.QuietViewingShelter
                            ? 0.16f
                            : 0.025f;
                tile.Pollution = Mathf.Max(0f, tile.Pollution - recovery);
            }

            if (structures == null)
            {
                return;
            }

            for (int i = 0; i < structures.Count; i++)
            {
                StructureState structure = structures[i];
                if (structure == null ||
                    !structure.IsFunctional ||
                    (structure.IsConduit && !structure.Connected))
                {
                    continue;
                }

                float source = structure.Kind == BuildKind.ParkRoad &&
                               visitorNetwork != null
                    ? 0.06f +
                      visitorNetwork.Visitors * 0.018f
                    : PollutionPerCycle(structure.Kind);
                if (Mathf.Abs(source) < 0.001f)
                {
                    continue;
                }

                YellowstoneHexCoordinate coordinate =
                    structure.HasWorldTile
                        ? structure.WorldTile
                        : YellowstoneContinuousMap.NearestTile(
                            new Vector2(
                                structure.Cell.X * ParkTuning.GridSize,
                                structure.Cell.Z * ParkTuning.GridSize))
                            .Coordinate;
                ApplyPollutionAt(byCoordinate, coordinate, source);
                for (int direction = 0;
                     direction < NeighborDirections.Length;
                     direction++)
                {
                    YellowstoneHexCoordinate offset =
                        NeighborDirections[direction];
                    ApplyPollutionAt(
                        byCoordinate,
                        new YellowstoneHexCoordinate(
                            coordinate.Q + offset.Q,
                            coordinate.R + offset.R),
                        source * 0.42f);
                }
            }
        }

        private static void ApplyPollutionAt(
            IReadOnlyDictionary<YellowstoneHexCoordinate,
                LivingYellowstoneTileSaveState> byCoordinate,
            YellowstoneHexCoordinate coordinate,
            float amount)
        {
            if (byCoordinate.TryGetValue(
                    coordinate,
                    out LivingYellowstoneTileSaveState tile))
            {
                tile.Pollution = Mathf.Clamp(
                    tile.Pollution + amount,
                    0f,
                    100f);
            }
        }

        private static float PollutionPerCycle(BuildKind kind)
        {
            switch (kind)
            {
                case BuildKind.Pipe:
                    return 0.22f;
                case BuildKind.ManualVent:
                    return 0.55f;
                case BuildKind.PowerHub:
                    return 0.28f;
                case BuildKind.SiphonTank:
                    return 0.08f;
                case BuildKind.ApexReservoir:
                    return 0.16f;
                case BuildKind.BloomVent:
                    return -0.65f;
                default:
                    return 0f;
            }
        }

        private static string WildlifeReason(
            YellowstoneWildlifeGroup group,
            LivingYellowstoneTileSaveState tile)
        {
            switch (group)
            {
                case YellowstoneWildlifeGroup.Bison:
                    return tile.Forage >= tile.Water
                        ? "deep forage and room away from crowds"
                        : "reliable water beside open grazing";
                case YellowstoneWildlifeGroup.Elk:
                    return tile.Water >= tile.Shelter
                        ? "water and a connected crossing"
                        : "shelter along a quiet crossing";
                case YellowstoneWildlifeGroup.RedFoxFamily:
                    return "cover and quiet ground for a den";
                default:
                    return "open water with a calm shoreline";
            }
        }

        private int IncomePerCycle(
            YellowstoneCorridorAccess access,
            HashSet<YellowstoneHexCoordinate> connected)
        {
            if (access == YellowstoneCorridorAccess.Protected)
            {
                return 0;
            }

            float tourism = 0f;
            int facilities = 0;
            for (int i = 0; i < _state.Tiles.Count; i++)
            {
                LivingYellowstoneTileSaveState tile = _state.Tiles[i];
                YellowstoneHexCoordinate coordinate =
                    new YellowstoneHexCoordinate(tile.Q, tile.R);
                if (tile.PathIndex == 0 || !connected.Contains(coordinate))
                {
                    continue;
                }

                tourism += tile.TourismValue *
                    Mathf.Clamp01(tile.Condition / 100f);
                if (tile.Project ==
                        (int)YellowstoneSiteProject.RangerFieldStation ||
                    tile.Project ==
                        (int)YellowstoneSiteProject.QuietViewingShelter)
                {
                    facilities++;
                }
            }

            float accessMultiplier = access ==
                YellowstoneCorridorAccess.OpenTrail
                ? 0.105f
                : 0.065f;
            return Mathf.Max(
                0,
                Mathf.RoundToInt(tourism * accessMultiplier) +
                facilities * 3);
        }

        private static int AdditionalVisitors(
            YellowstoneCorridorAccess access,
            HashSet<YellowstoneHexCoordinate> connected)
        {
            int openSites = Mathf.Max(0, connected.Count - 1);
            switch (access)
            {
                case YellowstoneCorridorAccess.RangerGuided:
                    return Mathf.Min(4, openSites);
                case YellowstoneCorridorAccess.OpenTrail:
                    return Mathf.Min(8, openSites * 2);
                default:
                    return 0;
            }
        }

        private YellowstoneCorridorAccess CurrentAccess()
        {
            for (int i = 0; i < _state.Tiles.Count; i++)
            {
                if (_state.Tiles[i].PathIndex > 0)
                {
                    return (YellowstoneCorridorAccess)
                        _state.Tiles[i].Access;
                }
            }

            return YellowstoneCorridorAccess.Protected;
        }

        private YellowstoneExpansionDirection CurrentDirection()
        {
            return Enum.IsDefined(
                typeof(YellowstoneExpansionDirection),
                _state.ExpansionDirection)
                ? (YellowstoneExpansionDirection)_state.ExpansionDirection
                : YellowstoneExpansionDirection.None;
        }

        private YellowstoneRegionalApproach CurrentRegionalApproach()
        {
            return Enum.IsDefined(
                typeof(YellowstoneRegionalApproach),
                _state.RegionalApproach)
                ? (YellowstoneRegionalApproach)_state.RegionalApproach
                : YellowstoneRegionalApproach.None;
        }

        private bool WildlifeDestinationIsInRegion(
            YellowstoneWildlifeGroup group,
            string regionId)
        {
            if (!TryGetSavedDestination(
                    group,
                    out YellowstoneHexCoordinate coordinate))
            {
                return false;
            }

            LivingYellowstoneTileSaveState tile = FindTile(coordinate);
            if (tile == null)
            {
                return false;
            }

            if (string.Equals(
                    regionId,
                    ConnectedRegionCatalog.CanyonCountryRegionId,
                    StringComparison.Ordinal) &&
                (!_state.CanyonCountrySurveyed ||
                 CurrentRegionalApproach() ==
                    YellowstoneRegionalApproach.None ||
                 (tile.PathIndex >= 0 &&
                  tile.PathIndex <
                    ConnectedRegionCatalog.RegionalPathStartIndex)))
            {
                return false;
            }

            return
                   string.Equals(
                       tile.RegionId,
                       regionId,
                       StringComparison.Ordinal);
        }

        private LivingYellowstoneTileSaveState FindTile(
            YellowstoneHexCoordinate coordinate)
        {
            for (int i = 0; i < _state.Tiles.Count; i++)
            {
                LivingYellowstoneTileSaveState tile = _state.Tiles[i];
                if (tile.Q == coordinate.Q && tile.R == coordinate.R)
                {
                    return tile;
                }
            }

            return null;
        }

        private LivingYellowstoneTileSaveState FindTileByPathIndex(
            int pathIndex)
        {
            for (int i = 0; i < _state.Tiles.Count; i++)
            {
                if (_state.Tiles[i].PathIndex == pathIndex)
                {
                    return _state.Tiles[i];
                }
            }

            return null;
        }

        private static int DirectionIndex(
            YellowstoneHexCoordinate from,
            YellowstoneHexCoordinate to)
        {
            int deltaQ = to.Q - from.Q;
            int deltaR = to.R - from.R;
            for (int i = 0; i < NeighborDirections.Length; i++)
            {
                if (NeighborDirections[i].Q == deltaQ &&
                    NeighborDirections[i].R == deltaR)
                {
                    return i;
                }
            }

            return -1;
        }

        private static int WorkDurationTicks(
            YellowstoneSiteWorkKind work,
            int pathIndex)
        {
            float seconds;
            switch (work)
            {
                case YellowstoneSiteWorkKind.RestoreLand:
                    seconds = 10f;
                    break;
                case YellowstoneSiteWorkKind.LayRangerTrail:
                    seconds = 8f;
                    break;
                case YellowstoneSiteWorkKind.BuildFieldStation:
                    seconds = 14f;
                    break;
                case YellowstoneSiteWorkKind.BuildQuietShelter:
                    seconds = 12f;
                    break;
                case YellowstoneSiteWorkKind.RepairSite:
                    seconds = 9f;
                    break;
                default:
                    seconds = 1f;
                    break;
            }

            seconds += Mathf.Max(0, pathIndex - 1) * 0.75f;
            return Mathf.Max(
                1,
                Mathf.RoundToInt(seconds / ParkTuning.SimulationStep));
        }

        private static float HabitatHealth(
            LivingYellowstoneTileSaveState tile)
        {
            return
                (tile.Water + tile.Forage + tile.Shelter + tile.Quiet) *
                0.25f -
                tile.Disturbance * 0.22f -
                tile.Pollution * 0.45f;
        }

        private static bool InRange(float value)
        {
            return !float.IsNaN(value) &&
                   !float.IsInfinity(value) &&
                   value >= 0f &&
                   value <= 100f;
        }

        private static YellowstoneSiteWorkKind WorkKind(int serialized)
        {
            return Enum.IsDefined(
                typeof(YellowstoneSiteWorkKind),
                serialized)
                ? (YellowstoneSiteWorkKind)serialized
                : YellowstoneSiteWorkKind.None;
        }

        private bool TryGetSavedDestination(
            YellowstoneWildlifeGroup group,
            out YellowstoneHexCoordinate coordinate)
        {
            bool has;
            int q;
            int r;
            switch (group)
            {
                case YellowstoneWildlifeGroup.Bison:
                    has = _state.HasBisonDestination;
                    q = _state.BisonQ;
                    r = _state.BisonR;
                    break;
                case YellowstoneWildlifeGroup.Elk:
                    has = _state.HasElkDestination;
                    q = _state.ElkQ;
                    r = _state.ElkR;
                    break;
                case YellowstoneWildlifeGroup.RedFoxFamily:
                    has = _state.HasFoxDestination;
                    q = _state.FoxQ;
                    r = _state.FoxR;
                    break;
                default:
                    has = _state.HasGeeseDestination;
                    q = _state.GeeseQ;
                    r = _state.GeeseR;
                    break;
            }

            coordinate = new YellowstoneHexCoordinate(q, r);
            return has;
        }

        private void SetSavedDestination(
            YellowstoneWildlifeGroup group,
            YellowstoneHexCoordinate coordinate)
        {
            switch (group)
            {
                case YellowstoneWildlifeGroup.Bison:
                    _state.HasBisonDestination = true;
                    _state.BisonQ = coordinate.Q;
                    _state.BisonR = coordinate.R;
                    break;
                case YellowstoneWildlifeGroup.Elk:
                    _state.HasElkDestination = true;
                    _state.ElkQ = coordinate.Q;
                    _state.ElkR = coordinate.R;
                    break;
                case YellowstoneWildlifeGroup.RedFoxFamily:
                    _state.HasFoxDestination = true;
                    _state.FoxQ = coordinate.Q;
                    _state.FoxR = coordinate.R;
                    break;
                default:
                    _state.HasGeeseDestination = true;
                    _state.GeeseQ = coordinate.Q;
                    _state.GeeseR = coordinate.R;
                    break;
            }
        }

        private static string WildlifeDisplayName(
            YellowstoneWildlifeGroup group)
        {
            switch (group)
            {
                case YellowstoneWildlifeGroup.Bison:
                    return "The Cottonwood bison";
                case YellowstoneWildlifeGroup.Elk:
                    return "The elk";
                case YellowstoneWildlifeGroup.RedFoxFamily:
                    return "A red fox family";
                default:
                    return "Canada geese";
            }
        }

        private static string SiteSourceId(
            YellowstoneHexCoordinate coordinate,
            YellowstoneSiteWorkKind work)
        {
            return
                $"{ParkContentIds.LivingYellowstoneProgram}." +
                $"{coordinate.Q}.{coordinate.R}." +
                $"{work.ToString().ToLowerInvariant()}";
        }

        private static LivingYellowstoneTileSaveState CloneTile(
            LivingYellowstoneTileSaveState tile)
        {
            return new LivingYellowstoneTileSaveState
            {
                Q = tile.Q,
                R = tile.R,
                PathIndex = tile.PathIndex,
                SiteName = tile.SiteName,
                State = tile.State,
                Project = tile.Project,
                Access = tile.Access,
                RouteMask = tile.RouteMask,
                TrailBuilt = tile.TrailBuilt,
                Water = tile.Water,
                Forage = tile.Forage,
                Shelter = tile.Shelter,
                Quiet = tile.Quiet,
                Condition = tile.Condition,
                Disturbance = tile.Disturbance,
                TourismValue = tile.TourismValue,
                Pollution = tile.Pollution,
                IsManaged = tile.IsManaged,
                RegionId = tile.RegionId,
                RegionSiteIndex = tile.RegionSiteIndex
            };
        }

        private static void CopyTileState(
            LivingYellowstoneTileSaveState source,
            LivingYellowstoneTileSaveState destination)
        {
            destination.PathIndex = source.PathIndex;
            destination.SiteName = source.SiteName;
            destination.State = source.State;
            destination.Project = source.Project;
            destination.Access = source.Access;
            destination.RouteMask = source.RouteMask;
            destination.TrailBuilt = source.TrailBuilt;
            destination.Water = source.Water;
            destination.Forage = source.Forage;
            destination.Shelter = source.Shelter;
            destination.Quiet = source.Quiet;
            destination.Condition = source.Condition;
            destination.Disturbance = source.Disturbance;
            destination.TourismValue = source.TourismValue;
            destination.Pollution = source.Pollution;
        }

        private static int StableTileHash(
            YellowstoneHexCoordinate coordinate)
        {
            unchecked
            {
                return coordinate.Q * 73856093 ^
                       coordinate.R * 19349663;
            }
        }

        private static LivingYellowstoneSaveState CloneState(
            LivingYellowstoneSaveState state)
        {
            LivingYellowstoneSaveState copy =
                new LivingYellowstoneSaveState
                {
                    Initialized = state.Initialized,
                    OpenPlanningEnabled =
                        state.OpenPlanningEnabled,
                    ExpansionDirection = state.ExpansionDirection,
                    ActiveWork = state.ActiveWork,
                    ActiveQ = state.ActiveQ,
                    ActiveR = state.ActiveR,
                    WorkStartedAtTick = state.WorkStartedAtTick,
                    WorkCompletesAtTick = state.WorkCompletesAtTick,
                    IncomeTimer = state.IncomeTimer,
                    EcologyTimer = state.EcologyTimer,
                    ProjectsCompleted = state.ProjectsCompleted,
                    WildlifeMoves = state.WildlifeMoves,
                    CanyonCountrySurveyed =
                        state.CanyonCountrySurveyed,
                    RegionalApproach = state.RegionalApproach,
                    RegionalProjectsCompleted =
                        state.RegionalProjectsCompleted,
                    RegionalWildlifeCrossings =
                        state.RegionalWildlifeCrossings,
                    HasBisonDestination = state.HasBisonDestination,
                    BisonQ = state.BisonQ,
                    BisonR = state.BisonR,
                    HasElkDestination = state.HasElkDestination,
                    ElkQ = state.ElkQ,
                    ElkR = state.ElkR,
                    HasFoxDestination = state.HasFoxDestination,
                    FoxQ = state.FoxQ,
                    FoxR = state.FoxR,
                    HasGeeseDestination = state.HasGeeseDestination,
                    GeeseQ = state.GeeseQ,
                    GeeseR = state.GeeseR
                };
            if (state.Tiles != null)
            {
                for (int i = 0; i < state.Tiles.Count; i++)
                {
                    copy.Tiles.Add(CloneTile(state.Tiles[i]));
                }
            }

            return copy;
        }
    }
}

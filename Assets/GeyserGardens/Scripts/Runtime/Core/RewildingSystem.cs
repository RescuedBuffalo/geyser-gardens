using System;
using System.Collections.Generic;
using UnityEngine;

namespace GeyserGardens.Core
{
    public enum HabitatStewardshipGoal
    {
        SharedLandscape = 0,
        WildlifeViewing = 1,
        BreedingGround = 2,
        ProtectedRefuge = 3
    }

    public enum RestorationProjectKind
    {
        None = 0,
        NativeReseeding = 1,
        WetlandRepair = 2,
        QuietCorridor = 3,
        InvasiveControl = 4,
        HabitatSurvey = 5
    }

    public enum EcologySeason
    {
        Spring = 0,
        Summer = 1,
        Autumn = 2,
        Winter = 3
    }

    public enum HabitatLimitKind
    {
        None = 0,
        GeothermalStress = 1,
        HumanDisturbance = 2,
        Vegetation = 3,
        Water = 4,
        Shelter = 5,
        Connectivity = 6,
        SeasonalExposure = 7,
        InvasiveGrowth = 8,
        Overcrowding = 9
    }

    public enum WildlifeTrendBand
    {
        Declining = 0,
        Stable = 1,
        Growing = 2
    }

    [Serializable]
    public sealed class RewildingParcelSaveState
    {
        public string ParcelId;
        public int StewardshipGoal;
        public float Vegetation;
        public float Water;
        public float Shelter;
        public float Connectivity;
        public float InvasivePressure;
        public long SurveyValidUntilTick;
    }

    [Serializable]
    public sealed class WildlifeTerritorySaveState
    {
        public string ParcelId;
        public float Population;
        public float Welfare = 50f;
        public float TrendPerMinute;
    }

    [Serializable]
    public sealed class WildlifeSpeciesSaveState
    {
        public int Species;
        public long MigrationReadyAtTick;
        public string MigrationFromParcelId;
        public string MigrationToParcelId;
        public long MigrationEndsAtTick;
        public List<WildlifeTerritorySaveState> Territories =
            new List<WildlifeTerritorySaveState>();
    }

    [Serializable]
    public sealed class RewildingSaveState
    {
        public int StateVersion = 1;
        public bool Initialized;
        public int TutorialFlags;
        public long NextEcologyPulseTick;
        public int ActiveProjectKind;
        public string ProjectParcelId;
        public long ProjectStartedAtTick;
        public long ProjectCompletesAtTick;
        public int ProjectsCompleted;
        public int WildlifeChecksCompleted;
        public int StableWildlifeChecks;
        public int MigrationsCompleted;
        public List<RewildingParcelSaveState> Parcels =
            new List<RewildingParcelSaveState>();
        public List<WildlifeSpeciesSaveState> Species =
            new List<WildlifeSpeciesSaveState>();
    }

    public readonly struct RewildingParcelSnapshot
    {
        public RewildingParcelSnapshot(
            string parcelId,
            string displayName,
            HabitatStewardshipGoal stewardshipGoal,
            float vegetation,
            float water,
            float shelter,
            float connectivity,
            float invasivePressure,
            float quiet,
            float thermalSafety,
            float habitatHealth,
            float habitatTrendPerMinute,
            float forecastHabitatHealth,
            HabitatLimitKind limitingFactor,
            bool diagnosisVisible,
            bool forecastVisible,
            float surveySecondsRemaining,
            bool isProjectTarget,
            float projectProgress)
        {
            ParcelId = parcelId ?? string.Empty;
            DisplayName = displayName ?? string.Empty;
            StewardshipGoal = stewardshipGoal;
            Vegetation = Mathf.Clamp(vegetation, 0f, 100f);
            Water = Mathf.Clamp(water, 0f, 100f);
            Shelter = Mathf.Clamp(shelter, 0f, 100f);
            Connectivity = Mathf.Clamp(connectivity, 0f, 100f);
            InvasivePressure = Mathf.Clamp(invasivePressure, 0f, 100f);
            Quiet = Mathf.Clamp(quiet, 0f, 100f);
            ThermalSafety = Mathf.Clamp(thermalSafety, 0f, 100f);
            HabitatHealth = Mathf.Clamp(habitatHealth, 0f, 100f);
            HabitatTrendPerMinute = habitatTrendPerMinute;
            ForecastHabitatHealth =
                Mathf.Clamp(forecastHabitatHealth, 0f, 100f);
            LimitingFactor = limitingFactor;
            DiagnosisVisible = diagnosisVisible;
            ForecastVisible = forecastVisible;
            SurveySecondsRemaining = Mathf.Max(0f, surveySecondsRemaining);
            IsProjectTarget = isProjectTarget;
            ProjectProgress = Mathf.Clamp01(projectProgress);
        }

        public string ParcelId { get; }
        public string DisplayName { get; }
        public HabitatStewardshipGoal StewardshipGoal { get; }
        public float Vegetation { get; }
        public float Water { get; }
        public float Shelter { get; }
        public float Connectivity { get; }
        public float InvasivePressure { get; }
        public float Quiet { get; }
        public float ThermalSafety { get; }
        public float HabitatHealth { get; }
        public float HabitatTrendPerMinute { get; }
        public float ForecastHabitatHealth { get; }
        public HabitatLimitKind LimitingFactor { get; }
        public bool DiagnosisVisible { get; }
        public bool ForecastVisible { get; }
        public float SurveySecondsRemaining { get; }
        public bool IsProjectTarget { get; }
        public float ProjectProgress { get; }
    }

    public readonly struct WildlifeTerritorySnapshot
    {
        public WildlifeTerritorySnapshot(
            string parcelId,
            float population,
            float welfare,
            float trendPerMinute,
            float suitability,
            int carryingCapacity)
        {
            ParcelId = parcelId ?? string.Empty;
            Population = Mathf.Max(0f, population);
            Welfare = Mathf.Clamp(welfare, 0f, 100f);
            TrendPerMinute = trendPerMinute;
            Suitability = Mathf.Clamp(suitability, 0f, 100f);
            CarryingCapacity = Mathf.Max(1, carryingCapacity);
        }

        public string ParcelId { get; }
        public float Population { get; }
        public float Welfare { get; }
        public float TrendPerMinute { get; }
        public float Suitability { get; }
        public int CarryingCapacity { get; }
    }

    public readonly struct WildlifeSpeciesSnapshot
    {
        public WildlifeSpeciesSnapshot(
            WildlifeSpecies species,
            string displayName,
            IReadOnlyList<WildlifeTerritorySnapshot> territories,
            float totalPopulation,
            float welfare,
            float trendPerMinute,
            WildlifeTrendBand trendBand,
            string primaryTerritoryId,
            HabitatLimitKind limitingFactor,
            float forecastPopulation,
            bool diagnosisVisible,
            bool forecastVisible,
            bool isMigrating,
            string migrationFromParcelId,
            string migrationToParcelId,
            float migrationSecondsRemaining)
        {
            Species = species;
            DisplayName = displayName ?? string.Empty;
            Territories =
                territories ?? Array.Empty<WildlifeTerritorySnapshot>();
            TotalPopulation = Mathf.Max(0f, totalPopulation);
            Welfare = Mathf.Clamp(welfare, 0f, 100f);
            TrendPerMinute = trendPerMinute;
            TrendBand = trendBand;
            PrimaryTerritoryId = primaryTerritoryId ?? string.Empty;
            LimitingFactor = limitingFactor;
            ForecastPopulation = Mathf.Max(0f, forecastPopulation);
            DiagnosisVisible = diagnosisVisible;
            ForecastVisible = forecastVisible;
            IsMigrating = isMigrating;
            MigrationFromParcelId = migrationFromParcelId ?? string.Empty;
            MigrationToParcelId = migrationToParcelId ?? string.Empty;
            MigrationSecondsRemaining =
                Mathf.Max(0f, migrationSecondsRemaining);
        }

        public WildlifeSpecies Species { get; }
        public string DisplayName { get; }
        public IReadOnlyList<WildlifeTerritorySnapshot> Territories { get; }
        public float TotalPopulation { get; }
        public float Welfare { get; }
        public float TrendPerMinute { get; }
        public WildlifeTrendBand TrendBand { get; }
        public string PrimaryTerritoryId { get; }
        public HabitatLimitKind LimitingFactor { get; }
        public float ForecastPopulation { get; }
        public bool DiagnosisVisible { get; }
        public bool ForecastVisible { get; }
        public bool IsMigrating { get; }
        public string MigrationFromParcelId { get; }
        public string MigrationToParcelId { get; }
        public float MigrationSecondsRemaining { get; }

        public WildlifeTerritorySnapshot Territory(string parcelId)
        {
            for (int i = 0; i < Territories.Count; i++)
            {
                if (string.Equals(
                        Territories[i].ParcelId,
                        parcelId,
                        StringComparison.Ordinal))
                {
                    return Territories[i];
                }
            }

            return default;
        }
    }

    public readonly struct RewildingSnapshot
    {
        public RewildingSnapshot(
            bool isAvailable,
            IReadOnlyList<RewildingParcelSnapshot> parcels,
            IReadOnlyList<WildlifeSpeciesSnapshot> species,
            EcologySeason season,
            float seasonSecondsRemaining,
            float nextWildlifeCheckSeconds,
            RestorationProjectKind activeProject,
            string projectParcelId,
            float projectProgress,
            float projectSecondsRemaining,
            int projectsCompleted,
            int wildlifeChecksCompleted,
            int migrationsCompleted,
            float tourismMultiplier,
            int visitorCapacityAdjustment,
            int tutorialFlags)
        {
            IsAvailable = isAvailable;
            Parcels = parcels ?? Array.Empty<RewildingParcelSnapshot>();
            Species = species ?? Array.Empty<WildlifeSpeciesSnapshot>();
            Season = season;
            SeasonSecondsRemaining = Mathf.Max(0f, seasonSecondsRemaining);
            NextWildlifeCheckSeconds =
                Mathf.Max(0f, nextWildlifeCheckSeconds);
            ActiveProject = activeProject;
            ProjectParcelId = projectParcelId ?? string.Empty;
            ProjectProgress = Mathf.Clamp01(projectProgress);
            ProjectSecondsRemaining = Mathf.Max(0f, projectSecondsRemaining);
            ProjectsCompleted = Mathf.Max(0, projectsCompleted);
            WildlifeChecksCompleted = Mathf.Max(0, wildlifeChecksCompleted);
            MigrationsCompleted = Mathf.Max(0, migrationsCompleted);
            TourismMultiplier = Mathf.Max(0f, tourismMultiplier);
            VisitorCapacityAdjustment = visitorCapacityAdjustment;
            TutorialFlags = tutorialFlags;
        }

        public bool IsAvailable { get; }
        public IReadOnlyList<RewildingParcelSnapshot> Parcels { get; }
        public IReadOnlyList<WildlifeSpeciesSnapshot> Species { get; }
        public EcologySeason Season { get; }
        public float SeasonSecondsRemaining { get; }
        public float NextWildlifeCheckSeconds { get; }
        public RestorationProjectKind ActiveProject { get; }
        public string ProjectParcelId { get; }
        public float ProjectProgress { get; }
        public float ProjectSecondsRemaining { get; }
        public int ProjectsCompleted { get; }
        public int WildlifeChecksCompleted { get; }
        public int MigrationsCompleted { get; }
        public float TourismMultiplier { get; }
        public int VisitorCapacityAdjustment { get; }
        public int TutorialFlags { get; }
        public bool IsCrewBusy => ActiveProject != RestorationProjectKind.None;
        public bool HasChosenGoal =>
            (TutorialFlags & RewildingSystem.ChoseGoalFlag) != 0;
        public bool HasSurveyedHabitat =>
            (TutorialFlags & RewildingSystem.SurveyedHabitatFlag) != 0;
        public bool HasCompletedProject =>
            (TutorialFlags & RewildingSystem.CompletedProjectFlag) != 0;
        public bool HasObservedMigration =>
            (TutorialFlags & RewildingSystem.ObservedMigrationFlag) != 0;
        public bool HasSustainedWildlife =>
            (TutorialFlags & RewildingSystem.SustainedWildlifeFlag) != 0;
        public bool IsTutorialComplete =>
            HasChosenGoal &&
            HasSurveyedHabitat &&
            HasCompletedProject &&
            HasObservedMigration &&
            HasSustainedWildlife;

        public RewildingParcelSnapshot Parcel(string parcelId)
        {
            for (int i = 0; i < Parcels.Count; i++)
            {
                if (string.Equals(
                        Parcels[i].ParcelId,
                        parcelId,
                        StringComparison.Ordinal))
                {
                    return Parcels[i];
                }
            }

            return default;
        }

        public WildlifeSpeciesSnapshot Wildlife(WildlifeSpecies species)
        {
            for (int i = 0; i < Species.Count; i++)
            {
                if (Species[i].Species == species)
                {
                    return Species[i];
                }
            }

            return default;
        }
    }

    public readonly struct RewildingTickResult
    {
        public RewildingTickResult(
            bool began,
            bool projectCompleted,
            string projectMessage,
            bool migrationOccurred,
            string migrationMessage,
            bool trendChanged,
            string trendMessage)
        {
            Began = began;
            ProjectCompleted = projectCompleted;
            ProjectMessage = projectMessage ?? string.Empty;
            MigrationOccurred = migrationOccurred;
            MigrationMessage = migrationMessage ?? string.Empty;
            TrendChanged = trendChanged;
            TrendMessage = trendMessage ?? string.Empty;
        }

        public bool Began { get; }
        public bool ProjectCompleted { get; }
        public string ProjectMessage { get; }
        public bool MigrationOccurred { get; }
        public string MigrationMessage { get; }
        public bool TrendChanged { get; }
        public string TrendMessage { get; }
    }

    public sealed class RewildingSystem
    {
        public const int ChoseGoalFlag = 1 << 0;
        public const int SurveyedHabitatFlag = 1 << 1;
        public const int CompletedProjectFlag = 1 << 2;
        public const int ObservedMigrationFlag = 1 << 3;
        public const int SustainedWildlifeFlag = 1 << 4;

        private const int EcologyPulseTicks = 75;
        private const int SeasonTicks = 600;
        private const int MigrationCooldownTicks = 150;
        private const int MigrationDisplayTicks = 40;
        private const int SurveyDurationTicks = 300;
        private const int OpticsSurveyDurationTicks = 600;

        private static readonly string[] ParcelIds =
        {
            ParkContentIds.VisitorRidgeParcel,
            ParkContentIds.QuietMeadowParcel
        };

        private static readonly WildlifeSpecies[] SpeciesIds =
        {
            WildlifeSpecies.Bison,
            WildlifeSpecies.RedFox,
            WildlifeSpecies.Elk
        };

        private readonly ParkMapState _map;
        private readonly ParkEconomy _economy;
        private readonly SteamNetworkModel _network;
        private readonly List<RewildingParcelSaveState> _parcels =
            new List<RewildingParcelSaveState>();
        private readonly List<WildlifeSpeciesSaveState> _species =
            new List<WildlifeSpeciesSaveState>();

        private bool _initialized;
        private int _tutorialFlags;
        private long _nextEcologyPulseTick;
        private RestorationProjectKind _activeProject;
        private string _projectParcelId = string.Empty;
        private long _projectStartedAtTick;
        private long _projectCompletesAtTick;
        private int _projectsCompleted;
        private int _wildlifeChecksCompleted;
        private int _stableWildlifeChecks;
        private int _migrationsCompleted;

        public RewildingSystem(
            ParkMapState map,
            ParkEconomy economy,
            SteamNetworkModel network)
        {
            _map = map ?? throw new ArgumentNullException(nameof(map));
            _economy = economy ?? throw new ArgumentNullException(nameof(economy));
            _network = network ?? throw new ArgumentNullException(nameof(network));
        }

        public bool IsAvailable => _initialized;
        public bool IsCrewBusy =>
            _initialized && _activeProject != RestorationProjectKind.None;

        public void Begin(long currentTick)
        {
            if (_initialized)
            {
                return;
            }

            _initialized = true;
            _tutorialFlags = 0;
            _nextEcologyPulseTick = currentTick + EcologyPulseTicks;
            _activeProject = RestorationProjectKind.None;
            _projectParcelId = string.Empty;
            _projectStartedAtTick = 0;
            _projectCompletesAtTick = 0;
            _projectsCompleted = 0;
            _wildlifeChecksCompleted = 0;
            _stableWildlifeChecks = 0;
            _migrationsCompleted = 0;
            _parcels.Clear();
            for (int i = 0; i < ParcelIds.Length; i++)
            {
                string parcelId = ParcelIds[i];
                ParcelSnapshot parcel = _map.GetSnapshot(parcelId);
                bool meadow = string.Equals(
                    parcelId,
                    ParkContentIds.QuietMeadowParcel,
                    StringComparison.Ordinal);
                _parcels.Add(new RewildingParcelSaveState
                {
                    ParcelId = parcelId,
                    StewardshipGoal =
                        (int)HabitatStewardshipGoal.SharedLandscape,
                    Vegetation = Mathf.Clamp(
                        parcel.Habitat + (meadow ? 8f : -4f),
                        0f,
                        100f),
                    Water = meadow ? 66f : 42f,
                    Shelter = meadow ? 55f : 38f,
                    Connectivity = meadow ? 44f : 38f,
                    InvasivePressure = meadow ? 14f : 24f
                });
            }

            _species.Clear();
            AddSpecies(WildlifeSpecies.Bison, 4f, 2f);
            AddSpecies(WildlifeSpecies.RedFox, 1f, 2f);
            AddSpecies(WildlifeSpecies.Elk, 1f, 3f);
        }

        public RewildingTickResult Tick(
            float deltaTime,
            long currentTick,
            bool controlledAccessComplete,
            float pressure,
            bool erupted,
            LivingGeothermalSnapshot geothermal,
            ControlledPublicAccessSnapshot access,
            ResearchUpgrade research,
            int bisonViews,
            int foxViews,
            int elkViews)
        {
            bool began = false;
            bool canBegin =
                controlledAccessComplete &&
                (research & ResearchUpgrade.HabitatScience) != 0 &&
                bisonViews > 0 &&
                foxViews > 0 &&
                elkViews > 0;
            if (!_initialized && canBegin)
            {
                Begin(currentTick);
                began = true;
            }

            if (!_initialized || deltaTime <= 0f)
            {
                return new RewildingTickResult(
                    began,
                    false,
                    string.Empty,
                    false,
                    string.Empty,
                    false,
                    string.Empty);
            }

            TickLand(
                deltaTime,
                currentTick,
                pressure,
                geothermal,
                access);
            ApplyProjectProgress(deltaTime);
            if (erupted)
            {
                ApplyEruptionShock();
            }

            bool projectCompleted = false;
            string projectMessage = string.Empty;
            if (_activeProject != RestorationProjectKind.None &&
                currentTick >= _projectCompletesAtTick)
            {
                projectCompleted = true;
                projectMessage = CompleteProject(currentTick, research);
            }

            bool migrationOccurred = false;
            string migrationMessage = string.Empty;
            bool trendChanged = false;
            string trendMessage = string.Empty;
            if (currentTick >= _nextEcologyPulseTick)
            {
                _nextEcologyPulseTick = currentTick + EcologyPulseTicks;
                WildlifeTrendBand[] before = AggregateTrendBands();
                migrationOccurred = RunWildlifeCheck(
                    currentTick,
                    pressure,
                    geothermal,
                    access,
                    research,
                    out migrationMessage);
                WildlifeTrendBand[] after = AggregateTrendBands();
                trendChanged = AnyTrendChanged(before, after);
                if (trendChanged)
                {
                    trendMessage = BuildTrendMessage(after);
                }
            }

            return new RewildingTickResult(
                began,
                projectCompleted,
                projectMessage,
                migrationOccurred,
                migrationMessage,
                trendChanged,
                trendMessage);
        }

        public bool TrySetGoal(
            string parcelId,
            HabitatStewardshipGoal goal,
            long currentTick,
            out string reason)
        {
            if (!_initialized ||
                !TryGetParcel(parcelId, out RewildingParcelSaveState parcel) ||
                !Enum.IsDefined(typeof(HabitatStewardshipGoal), goal))
            {
                reason = "Choose Visitor Ridge or Quiet Meadow, then choose how the land should be cared for.";
                return false;
            }

            if ((HabitatStewardshipGoal)parcel.StewardshipGoal == goal)
            {
                reason =
                    $"{DisplayName(parcelId)} already follows {GoalDisplayName(goal)}.";
                return false;
            }

            if (goal == HabitatStewardshipGoal.WildlifeViewing)
            {
                RewildingParcelSaveState other = OtherParcel(parcelId);
                if (other != null &&
                    (HabitatStewardshipGoal)other.StewardshipGoal ==
                    HabitatStewardshipGoal.WildlifeViewing)
                {
                    reason =
                        "Keep at least one area out of Scenic Welcome so wildlife always has somewhere quieter to go.";
                    return false;
                }
            }

            parcel.StewardshipGoal = (int)goal;
            _tutorialFlags |= ChoseGoalFlag;
            reason = string.Empty;
            return true;
        }

        public bool TryStartProject(
            RestorationProjectKind project,
            string parcelId,
            long currentTick,
            ControlledPublicAccessSnapshot access,
            bool sharedCrewAvailable,
            ResearchUpgrade research,
            out string reason)
        {
            if (!_initialized ||
                !TryGetParcel(parcelId, out _) ||
                !Enum.IsDefined(typeof(RestorationProjectKind), project) ||
                project == RestorationProjectKind.None)
            {
                reason = "Choose a habitat project and an area where the ranger crew can work.";
                return false;
            }

            if (!sharedCrewAvailable || IsCrewBusy)
            {
                reason =
                    "The ranger crew is already in the field. Finish its current work before beginning another project.";
                return false;
            }

            PublicAccessDistrictSnapshot route = access.District(parcelId);
            if (project != RestorationProjectKind.HabitatSurvey &&
                access.IsAvailable &&
                route.PermitPlan == AccessPermitPlan.OpenAdmission)
            {
                reason =
                    $"Switch {DisplayName(parcelId)} away from Open Entry before sending a restoration crew into the trail.";
                return false;
            }

            if (project == RestorationProjectKind.QuietCorridor &&
                access.IsAvailable)
            {
                PublicAccessDistrictSnapshot ridge =
                    access.District(ParkContentIds.VisitorRidgeParcel);
                PublicAccessDistrictSnapshot meadow =
                    access.District(ParkContentIds.QuietMeadowParcel);
                if (access.IsShuttleWaveActive ||
                    ridge.PermitPlan == AccessPermitPlan.OpenAdmission ||
                    meadow.PermitPlan == AccessPermitPlan.OpenAdmission)
                {
                    reason =
                        "Quiet both trails and let the shuttle clear before opening a wildlife corridor.";
                    return false;
                }
            }

            ParkResourceCost cost = ProjectCost(project);
            if (!_economy.TrySpend(
                    cost,
                    EconomyReason.EcologyRestoration,
                    ParkContentIds.RewildingProgram,
                    out _))
            {
                reason =
                    $"Need {FormatCost(cost)} for {ProjectDisplayName(project)}. " +
                    $"Available: ${_economy.Cash}, {_economy.Sparks} Conservation Credits, " +
                    $"{_economy.Scrap} Salvage.";
                return false;
            }

            _activeProject = project;
            _projectParcelId = parcelId;
            _projectStartedAtTick = currentTick;
            _projectCompletesAtTick =
                currentTick + ProjectDurationTicks(project);
            reason = string.Empty;
            return true;
        }

        public RewildingSnapshot CreateSnapshot(
            long currentTick,
            float pressure,
            LivingGeothermalSnapshot geothermal,
            ControlledPublicAccessSnapshot access,
            ResearchUpgrade research,
            int bisonViews,
            int foxViews,
            int elkViews)
        {
            if (!_initialized)
            {
                return new RewildingSnapshot(
                    false,
                    Array.Empty<RewildingParcelSnapshot>(),
                    Array.Empty<WildlifeSpeciesSnapshot>(),
                    SeasonFor(currentTick),
                    SeasonSecondsRemaining(currentTick),
                    0f,
                    RestorationProjectKind.None,
                    string.Empty,
                    0f,
                    0f,
                    0,
                    0,
                    0,
                    1f,
                    0,
                    0);
            }

            List<RewildingParcelSnapshot> parcels =
                new List<RewildingParcelSnapshot>(_parcels.Count);
            for (int i = 0; i < _parcels.Count; i++)
            {
                RewildingParcelSaveState parcel = _parcels[i];
                ParcelSnapshot mapParcel = _map.GetSnapshot(parcel.ParcelId);
                float quiet = QuietFor(parcel.ParcelId, access);
                float thermal = ThermalSafety(
                    parcel.ParcelId,
                    pressure,
                    geothermal);
                float health = HabitatHealth(
                    parcel,
                    mapParcel,
                    quiet,
                    thermal,
                    currentTick);
                float trend = HabitatTrendPerMinute(
                    parcel,
                    mapParcel,
                    access,
                    currentTick);
                bool surveyed = parcel.SurveyValidUntilTick > currentTick;
                bool optics =
                    (research & ResearchUpgrade.FieldOptics) != 0;
                parcels.Add(new RewildingParcelSnapshot(
                    parcel.ParcelId,
                    DisplayName(parcel.ParcelId),
                    (HabitatStewardshipGoal)parcel.StewardshipGoal,
                    parcel.Vegetation,
                    parcel.Water,
                    parcel.Shelter,
                    parcel.Connectivity,
                    parcel.InvasivePressure,
                    quiet,
                    thermal,
                    health,
                    trend,
                    health + trend * 0.5f,
                    surveyed
                        ? ParcelLimit(parcel, quiet, thermal, currentTick)
                        : HabitatLimitKind.None,
                    surveyed,
                    surveyed && optics,
                    SecondsRemaining(
                        parcel.SurveyValidUntilTick,
                        currentTick),
                    string.Equals(
                        _projectParcelId,
                        parcel.ParcelId,
                        StringComparison.Ordinal) &&
                    _activeProject != RestorationProjectKind.None,
                    ProjectProgress(currentTick)));
            }

            List<WildlifeSpeciesSnapshot> species =
                new List<WildlifeSpeciesSnapshot>(_species.Count);
            for (int i = 0; i < _species.Count; i++)
            {
                WildlifeSpeciesSaveState state = _species[i];
                WildlifeSpecies speciesId = (WildlifeSpecies)state.Species;
                List<WildlifeTerritorySnapshot> territories =
                    new List<WildlifeTerritorySnapshot>(state.Territories.Count);
                float total = 0f;
                float weightedWelfare = 0f;
                float totalTrend = 0f;
                string primary = string.Empty;
                float primaryPopulation = -1f;
                HabitatLimitKind limit = HabitatLimitKind.None;
                for (int territoryIndex = 0;
                     territoryIndex < state.Territories.Count;
                     territoryIndex++)
                {
                    WildlifeTerritorySaveState territory =
                        state.Territories[territoryIndex];
                    float suitability = Suitability(
                        speciesId,
                        territory.ParcelId,
                        currentTick,
                        pressure,
                        geothermal,
                        access);
                    int capacity = CarryingCapacity(
                        territory.ParcelId,
                        suitability);
                    territories.Add(new WildlifeTerritorySnapshot(
                        territory.ParcelId,
                        territory.Population,
                        territory.Welfare,
                        territory.TrendPerMinute,
                        suitability,
                        capacity));
                    total += territory.Population;
                    weightedWelfare +=
                        territory.Welfare * Mathf.Max(0.1f, territory.Population);
                    totalTrend += territory.TrendPerMinute;
                    if (territory.Population > primaryPopulation)
                    {
                        primaryPopulation = territory.Population;
                        primary = territory.ParcelId;
                        limit = SpeciesLimit(
                            speciesId,
                            territory.ParcelId,
                            currentTick,
                            pressure,
                            geothermal,
                            access);
                    }
                }

                float divisor = Mathf.Max(0.1f, total);
                float welfare = weightedWelfare / divisor;
                bool documented = ViewsFor(
                    speciesId,
                    bisonViews,
                    foxViews,
                    elkViews) > 0;
                bool diagnosed =
                    documented &&
                    AnySurveyCurrent(state, currentTick);
                bool forecast =
                    diagnosed &&
                    (research & ResearchUpgrade.FieldOptics) != 0;
                species.Add(new WildlifeSpeciesSnapshot(
                    speciesId,
                    SpeciesDisplayName(speciesId),
                    territories,
                    total,
                    welfare,
                    totalTrend,
                    TrendBand(totalTrend),
                    primary,
                    diagnosed ? limit : HabitatLimitKind.None,
                    total + totalTrend * 0.5f,
                    diagnosed,
                    forecast,
                    state.MigrationEndsAtTick > currentTick,
                    state.MigrationFromParcelId,
                    state.MigrationToParcelId,
                    SecondsRemaining(
                        state.MigrationEndsAtTick,
                        currentTick)));
            }

            return new RewildingSnapshot(
                true,
                parcels,
                species,
                SeasonFor(currentTick),
                SeasonSecondsRemaining(currentTick),
                SecondsRemaining(_nextEcologyPulseTick, currentTick),
                _activeProject,
                _projectParcelId,
                ProjectProgress(currentTick),
                SecondsRemaining(_projectCompletesAtTick, currentTick),
                _projectsCompleted,
                _wildlifeChecksCompleted,
                _migrationsCompleted,
                TourismMultiplier(),
                VisitorCapacityAdjustment(),
                _tutorialFlags);
        }

        public RewildingSaveState Capture()
        {
            RewildingSaveState state = new RewildingSaveState
            {
                Initialized = _initialized,
                TutorialFlags = _tutorialFlags,
                NextEcologyPulseTick = _nextEcologyPulseTick,
                ActiveProjectKind = (int)_activeProject,
                ProjectParcelId = _projectParcelId,
                ProjectStartedAtTick = _projectStartedAtTick,
                ProjectCompletesAtTick = _projectCompletesAtTick,
                ProjectsCompleted = _projectsCompleted,
                WildlifeChecksCompleted = _wildlifeChecksCompleted,
                StableWildlifeChecks = _stableWildlifeChecks,
                MigrationsCompleted = _migrationsCompleted
            };
            for (int i = 0; i < _parcels.Count; i++)
            {
                RewildingParcelSaveState parcel = _parcels[i];
                state.Parcels.Add(new RewildingParcelSaveState
                {
                    ParcelId = parcel.ParcelId,
                    StewardshipGoal = parcel.StewardshipGoal,
                    Vegetation = parcel.Vegetation,
                    Water = parcel.Water,
                    Shelter = parcel.Shelter,
                    Connectivity = parcel.Connectivity,
                    InvasivePressure = parcel.InvasivePressure,
                    SurveyValidUntilTick = parcel.SurveyValidUntilTick
                });
            }

            for (int i = 0; i < _species.Count; i++)
            {
                WildlifeSpeciesSaveState source = _species[i];
                WildlifeSpeciesSaveState copy = new WildlifeSpeciesSaveState
                {
                    Species = source.Species,
                    MigrationReadyAtTick = source.MigrationReadyAtTick,
                    MigrationFromParcelId = source.MigrationFromParcelId,
                    MigrationToParcelId = source.MigrationToParcelId,
                    MigrationEndsAtTick = source.MigrationEndsAtTick
                };
                for (int territoryIndex = 0;
                     territoryIndex < source.Territories.Count;
                     territoryIndex++)
                {
                    WildlifeTerritorySaveState territory =
                        source.Territories[territoryIndex];
                    copy.Territories.Add(new WildlifeTerritorySaveState
                    {
                        ParcelId = territory.ParcelId,
                        Population = territory.Population,
                        Welfare = territory.Welfare,
                        TrendPerMinute = territory.TrendPerMinute
                    });
                }

                state.Species.Add(copy);
            }

            return state;
        }

        public void Restore(
            RewildingSaveState state,
            bool controlledAccessComplete,
            long currentTick)
        {
            if (state == null || !state.Initialized)
            {
                Reset();
                if (controlledAccessComplete)
                {
                    // Activation still waits for the documented-species and
                    // Living Soil gates in Tick.
                    _nextEcologyPulseTick = currentTick + EcologyPulseTicks;
                }

                return;
            }

            _initialized = true;
            _tutorialFlags = state.TutorialFlags;
            _nextEcologyPulseTick = state.NextEcologyPulseTick > currentTick
                ? state.NextEcologyPulseTick
                : currentTick + EcologyPulseTicks;
            _activeProject = Enum.IsDefined(
                typeof(RestorationProjectKind),
                state.ActiveProjectKind)
                ? (RestorationProjectKind)state.ActiveProjectKind
                : RestorationProjectKind.None;
            _projectParcelId = state.ProjectParcelId ?? string.Empty;
            _projectStartedAtTick = Math.Max(
                0L,
                state.ProjectStartedAtTick);
            _projectCompletesAtTick = state.ProjectCompletesAtTick;
            _projectsCompleted = Mathf.Max(0, state.ProjectsCompleted);
            _wildlifeChecksCompleted =
                Mathf.Max(0, state.WildlifeChecksCompleted);
            _stableWildlifeChecks = Mathf.Max(0, state.StableWildlifeChecks);
            _migrationsCompleted = Mathf.Max(0, state.MigrationsCompleted);
            _parcels.Clear();
            for (int i = 0; i < ParcelIds.Length; i++)
            {
                RewildingParcelSaveState source =
                    FindSavedParcel(state.Parcels, ParcelIds[i]);
                if (source == null)
                {
                    continue;
                }

                _parcels.Add(new RewildingParcelSaveState
                {
                    ParcelId = source.ParcelId,
                    StewardshipGoal = source.StewardshipGoal,
                    Vegetation = Mathf.Clamp(source.Vegetation, 0f, 100f),
                    Water = Mathf.Clamp(source.Water, 0f, 100f),
                    Shelter = Mathf.Clamp(source.Shelter, 0f, 100f),
                    Connectivity = Mathf.Clamp(
                        source.Connectivity,
                        0f,
                        100f),
                    InvasivePressure = Mathf.Clamp(
                        source.InvasivePressure,
                        0f,
                        100f),
                    SurveyValidUntilTick =
                        Math.Max(0L, source.SurveyValidUntilTick)
                });
            }

            _species.Clear();
            for (int i = 0; i < SpeciesIds.Length; i++)
            {
                WildlifeSpeciesSaveState source =
                    FindSavedSpecies(state.Species, SpeciesIds[i]);
                if (source == null)
                {
                    continue;
                }

                WildlifeSpeciesSaveState copy = new WildlifeSpeciesSaveState
                {
                    Species = source.Species,
                    MigrationReadyAtTick =
                        Math.Max(0L, source.MigrationReadyAtTick),
                    MigrationFromParcelId =
                        source.MigrationFromParcelId ?? string.Empty,
                    MigrationToParcelId =
                        source.MigrationToParcelId ?? string.Empty,
                    MigrationEndsAtTick =
                        Math.Max(0L, source.MigrationEndsAtTick)
                };
                for (int parcelIndex = 0;
                     parcelIndex < ParcelIds.Length;
                     parcelIndex++)
                {
                    WildlifeTerritorySaveState territory =
                        FindSavedTerritory(
                            source.Territories,
                            ParcelIds[parcelIndex]);
                    if (territory == null)
                    {
                        continue;
                    }

                    copy.Territories.Add(new WildlifeTerritorySaveState
                    {
                        ParcelId = territory.ParcelId,
                        Population = Mathf.Clamp(
                            territory.Population,
                            0f,
                            50f),
                        Welfare = Mathf.Clamp(territory.Welfare, 0f, 100f),
                        TrendPerMinute = Mathf.Clamp(
                            territory.TrendPerMinute,
                            -5f,
                            5f)
                    });
                }

                _species.Add(copy);
            }
        }

        public static bool TryValidate(
            RewildingSaveState state,
            ParkMapDefinition map,
            out string error)
        {
            if (state == null || !state.Initialized)
            {
                error = string.Empty;
                return true;
            }

            if (state.StateVersion != 1 ||
                state.ProjectsCompleted < 0 ||
                state.WildlifeChecksCompleted < 0 ||
                state.StableWildlifeChecks < 0 ||
                state.MigrationsCompleted < 0 ||
                !Enum.IsDefined(
                    typeof(RestorationProjectKind),
                    state.ActiveProjectKind))
            {
                error = "Rewilding state contains invalid program data.";
                return false;
            }

            RestorationProjectKind project =
                (RestorationProjectKind)state.ActiveProjectKind;
            if (project != RestorationProjectKind.None &&
                (!IsParcelId(state.ProjectParcelId) ||
                 state.ProjectCompletesAtTick <= state.ProjectStartedAtTick))
            {
                error = "Rewilding state contains an invalid active project.";
                return false;
            }

            HashSet<string> parcelIds =
                new HashSet<string>(StringComparer.Ordinal);
            if (state.Parcels == null ||
                state.Parcels.Count != ParcelIds.Length)
            {
                error = "Rewilding state must contain both restored areas.";
                return false;
            }

            for (int i = 0; i < state.Parcels.Count; i++)
            {
                RewildingParcelSaveState parcel = state.Parcels[i];
                if (parcel == null ||
                    !map.TryGetParcel(parcel.ParcelId, out _) ||
                    !IsParcelId(parcel.ParcelId) ||
                    !parcelIds.Add(parcel.ParcelId) ||
                    !Enum.IsDefined(
                        typeof(HabitatStewardshipGoal),
                        parcel.StewardshipGoal) ||
                    !ValidPercent(parcel.Vegetation) ||
                    !ValidPercent(parcel.Water) ||
                    !ValidPercent(parcel.Shelter) ||
                    !ValidPercent(parcel.Connectivity) ||
                    !ValidPercent(parcel.InvasivePressure) ||
                    parcel.SurveyValidUntilTick < 0)
                {
                    error = $"Rewilding area entry {i} is invalid.";
                    return false;
                }
            }

            HashSet<int> speciesIds = new HashSet<int>();
            if (state.Species == null ||
                state.Species.Count != SpeciesIds.Length)
            {
                error = "Rewilding state must contain all three species.";
                return false;
            }

            for (int i = 0; i < state.Species.Count; i++)
            {
                WildlifeSpeciesSaveState species = state.Species[i];
                if (species == null ||
                    !Enum.IsDefined(typeof(WildlifeSpecies), species.Species) ||
                    !speciesIds.Add(species.Species) ||
                    species.MigrationReadyAtTick < 0 ||
                    species.MigrationEndsAtTick < 0 ||
                    species.Territories == null ||
                    species.Territories.Count != ParcelIds.Length)
                {
                    error = $"Rewilding species entry {i} is invalid.";
                    return false;
                }

                HashSet<string> territoryIds =
                    new HashSet<string>(StringComparer.Ordinal);
                for (int territoryIndex = 0;
                     territoryIndex < species.Territories.Count;
                     territoryIndex++)
                {
                    WildlifeTerritorySaveState territory =
                        species.Territories[territoryIndex];
                    if (territory == null ||
                        !IsParcelId(territory.ParcelId) ||
                        !territoryIds.Add(territory.ParcelId) ||
                        !IsFinite(territory.Population) ||
                        territory.Population < 0f ||
                        territory.Population > 50f ||
                        !ValidPercent(territory.Welfare) ||
                        !IsFinite(territory.TrendPerMinute) ||
                        Mathf.Abs(territory.TrendPerMinute) > 5f)
                    {
                        error =
                            $"Rewilding territory entry {i}:{territoryIndex} is invalid.";
                        return false;
                    }
                }
            }

            error = string.Empty;
            return true;
        }

        public static ParkResourceCost ProjectCost(
            RestorationProjectKind project)
        {
            switch (project)
            {
                case RestorationProjectKind.NativeReseeding:
                    return new ParkResourceCost(55, sparks: 1);
                case RestorationProjectKind.WetlandRepair:
                    return new ParkResourceCost(70, scrap: 1);
                case RestorationProjectKind.QuietCorridor:
                    return new ParkResourceCost(90, sparks: 2, scrap: 1);
                case RestorationProjectKind.InvasiveControl:
                    return new ParkResourceCost(45, sparks: 1);
                case RestorationProjectKind.HabitatSurvey:
                    return new ParkResourceCost(20, sparks: 1);
                default:
                    return new ParkResourceCost(0);
            }
        }

        public static int ProjectDurationTicks(
            RestorationProjectKind project)
        {
            switch (project)
            {
                case RestorationProjectKind.NativeReseeding:
                    return 125;
                case RestorationProjectKind.WetlandRepair:
                    return 150;
                case RestorationProjectKind.QuietCorridor:
                    return 175;
                case RestorationProjectKind.InvasiveControl:
                    return 100;
                case RestorationProjectKind.HabitatSurvey:
                    return 50;
                default:
                    return 0;
            }
        }

        public static string ProjectDisplayName(
            RestorationProjectKind project)
        {
            switch (project)
            {
                case RestorationProjectKind.NativeReseeding:
                    return "Reseed Native Meadow";
                case RestorationProjectKind.WetlandRepair:
                    return "Mend the Springline";
                case RestorationProjectKind.QuietCorridor:
                    return "Open a Quiet Corridor";
                case RestorationProjectKind.InvasiveControl:
                    return "Restore the Underbrush";
                case RestorationProjectKind.HabitatSurvey:
                    return "Read the Signs";
                default:
                    return "No Field Work";
            }
        }

        public static string ProjectEffect(
            RestorationProjectKind project)
        {
            switch (project)
            {
                case RestorationProjectKind.NativeReseeding:
                    return "+18 food plants and +6 Habitat Health over 25 seconds.";
                case RestorationProjectKind.WetlandRepair:
                    return "+20 water, +4 shelter, and +5 Habitat Health over 30 seconds.";
                case RestorationProjectKind.QuietCorridor:
                    return "+35 connection here and +25 in the neighboring area over 35 seconds.";
                case RestorationProjectKind.InvasiveControl:
                    return "-35 invasive growth, +10 food plants, and +8 shelter over 20 seconds.";
                case RestorationProjectKind.HabitatSurvey:
                    return "Reveals exact pressures and outlooks for 60 seconds.";
                default:
                    return string.Empty;
            }
        }

        public static string GoalDisplayName(HabitatStewardshipGoal goal)
        {
            switch (goal)
            {
                case HabitatStewardshipGoal.WildlifeViewing:
                    return "Scenic Welcome";
                case HabitatStewardshipGoal.BreedingGround:
                    return "Guard New Young";
                case HabitatStewardshipGoal.ProtectedRefuge:
                    return "Wildlife Refuge";
                default:
                    return "Shared Landscape";
            }
        }

        public static string GoalTradeoff(HabitatStewardshipGoal goal)
        {
            switch (goal)
            {
                case HabitatStewardshipGoal.WildlifeViewing:
                    return "+10% visitor income and +2 spaces; wildlife feels crowding more sharply.";
                case HabitatStewardshipGoal.BreedingGround:
                    return "Higher carrying capacity and wellbeing; the overlook loses one space.";
                case HabitatStewardshipGoal.ProtectedRefuge:
                    return "Faster habitat recovery and quieter ranges; visitor income and capacity fall.";
                default:
                    return "Keeps public access and wildlife recovery in balance.";
            }
        }

        public static string SeasonDisplayName(EcologySeason season)
        {
            switch (season)
            {
                case EcologySeason.Summer:
                    return "High Summer";
                case EcologySeason.Autumn:
                    return "Dry Autumn";
                case EcologySeason.Winter:
                    return "First Frost";
                default:
                    return "Spring Growth";
            }
        }

        public static string LimitDisplayName(HabitatLimitKind limit)
        {
            switch (limit)
            {
                case HabitatLimitKind.GeothermalStress:
                    return "unsafe geothermal heat";
                case HabitatLimitKind.HumanDisturbance:
                    return "too many footsteps";
                case HabitatLimitKind.Vegetation:
                    return "thin native forage";
                case HabitatLimitKind.Water:
                    return "a fading springline";
                case HabitatLimitKind.Shelter:
                    return "too little cover";
                case HabitatLimitKind.Connectivity:
                    return "a broken wildlife crossing";
                case HabitatLimitKind.SeasonalExposure:
                    return "hard seasonal weather";
                case HabitatLimitKind.InvasiveGrowth:
                    return "invasive growth";
                case HabitatLimitKind.Overcrowding:
                    return "too many animals for the range";
                default:
                    return "no single limiting pressure";
            }
        }

        private void AddSpecies(
            WildlifeSpecies species,
            float ridgePopulation,
            float meadowPopulation)
        {
            WildlifeSpeciesSaveState state = new WildlifeSpeciesSaveState
            {
                Species = (int)species
            };
            state.Territories.Add(new WildlifeTerritorySaveState
            {
                ParcelId = ParkContentIds.VisitorRidgeParcel,
                Population = ridgePopulation,
                Welfare = 54f
            });
            state.Territories.Add(new WildlifeTerritorySaveState
            {
                ParcelId = ParkContentIds.QuietMeadowParcel,
                Population = meadowPopulation,
                Welfare = 62f
            });
            _species.Add(state);
        }

        private void TickLand(
            float deltaTime,
            long currentTick,
            float pressure,
            LivingGeothermalSnapshot geothermal,
            ControlledPublicAccessSnapshot access)
        {
            EcologySeason season = SeasonFor(currentTick);
            for (int i = 0; i < _parcels.Count; i++)
            {
                RewildingParcelSaveState parcel = _parcels[i];
                PublicAccessDistrictSnapshot route =
                    access.District(parcel.ParcelId);
                GeothermalDistrictSnapshot district =
                    geothermal.District(parcel.ParcelId);
                float load = access.IsAvailable
                    ? route.RouteLoad / 100f
                    : _map.GetSnapshot(parcel.ParcelId).Disturbance / 100f;
                HabitatStewardshipGoal goal =
                    (HabitatStewardshipGoal)parcel.StewardshipGoal;

                float vegetationDelta = SeasonVegetationPerSecond(season);
                float waterDelta = SeasonWaterPerSecond(season);
                float shelterDelta = 0f;
                float connectivityDelta = -0.002f;
                float invasiveDelta = 0.008f + load * 0.02f;
                if (access.IsAvailable &&
                    route.PermitPlan == AccessPermitPlan.OpenAdmission)
                {
                    vegetationDelta -= load * 0.025f;
                    shelterDelta -= load * 0.018f;
                    invasiveDelta += load * 0.02f;
                }
                else if (access.IsAvailable &&
                         route.PermitPlan ==
                         AccessPermitPlan.ConservationPass)
                {
                    vegetationDelta += 0.018f;
                    shelterDelta += 0.012f;
                    invasiveDelta -= 0.018f;
                }

                switch (goal)
                {
                    case HabitatStewardshipGoal.WildlifeViewing:
                        vegetationDelta -= load * 0.018f;
                        shelterDelta -= load * 0.01f;
                        break;
                    case HabitatStewardshipGoal.BreedingGround:
                        vegetationDelta += 0.014f;
                        shelterDelta += 0.018f;
                        break;
                    case HabitatStewardshipGoal.ProtectedRefuge:
                        vegetationDelta += 0.02f;
                        shelterDelta += 0.02f;
                        invasiveDelta -= 0.012f;
                        connectivityDelta += 0.012f;
                        break;
                    default:
                        vegetationDelta += 0.004f;
                        shelterDelta += 0.004f;
                        break;
                }

                if (district.RiskBand >= GeothermalRiskBand.High ||
                    pressure >= 85f)
                {
                    waterDelta -= 0.025f;
                    vegetationDelta -= 0.02f;
                }

                parcel.Vegetation = Mathf.Clamp(
                    parcel.Vegetation + vegetationDelta * deltaTime,
                    0f,
                    100f);
                parcel.Water = Mathf.Clamp(
                    parcel.Water + waterDelta * deltaTime,
                    0f,
                    100f);
                parcel.Shelter = Mathf.Clamp(
                    parcel.Shelter + shelterDelta * deltaTime,
                    0f,
                    100f);
                parcel.Connectivity = Mathf.Clamp(
                    parcel.Connectivity + connectivityDelta * deltaTime,
                    0f,
                    100f);
                parcel.InvasivePressure = Mathf.Clamp(
                    parcel.InvasivePressure + invasiveDelta * deltaTime,
                    0f,
                    100f);
            }
        }

        private void ApplyProjectProgress(float deltaTime)
        {
            if (_activeProject == RestorationProjectKind.None ||
                !TryGetParcel(
                    _projectParcelId,
                    out RewildingParcelSaveState parcel))
            {
                return;
            }

            float durationSeconds =
                ProjectDurationTicks(_activeProject) *
                ParkTuning.SimulationStep;
            if (durationSeconds <= 0f)
            {
                return;
            }

            float fraction = deltaTime / durationSeconds;
            switch (_activeProject)
            {
                case RestorationProjectKind.NativeReseeding:
                    parcel.Vegetation = Mathf.Min(
                        100f,
                        parcel.Vegetation + 18f * fraction);
                    _map.ApplyMetricDelta(
                        parcel.ParcelId,
                        0f,
                        6f * fraction,
                        -2f * fraction);
                    break;
                case RestorationProjectKind.WetlandRepair:
                    parcel.Water = Mathf.Min(
                        100f,
                        parcel.Water + 20f * fraction);
                    parcel.Shelter = Mathf.Min(
                        100f,
                        parcel.Shelter + 4f * fraction);
                    _map.ApplyMetricDelta(
                        parcel.ParcelId,
                        3f * fraction,
                        5f * fraction,
                        0f);
                    break;
                case RestorationProjectKind.QuietCorridor:
                    parcel.Connectivity = Mathf.Min(
                        100f,
                        parcel.Connectivity + 35f * fraction);
                    RewildingParcelSaveState other =
                        OtherParcel(parcel.ParcelId);
                    if (other != null)
                    {
                        other.Connectivity = Mathf.Min(
                            100f,
                            other.Connectivity + 25f * fraction);
                        _map.ApplyMetricDelta(
                            other.ParcelId,
                            0f,
                            0f,
                            -3f * fraction);
                    }

                    _map.ApplyMetricDelta(
                        parcel.ParcelId,
                        0f,
                        0f,
                        -5f * fraction);
                    break;
                case RestorationProjectKind.InvasiveControl:
                    parcel.InvasivePressure = Mathf.Max(
                        0f,
                        parcel.InvasivePressure - 35f * fraction);
                    parcel.Vegetation = Mathf.Min(
                        100f,
                        parcel.Vegetation + 10f * fraction);
                    parcel.Shelter = Mathf.Min(
                        100f,
                        parcel.Shelter + 8f * fraction);
                    _map.ApplyMetricDelta(
                        parcel.ParcelId,
                        0f,
                        4f * fraction,
                        0f);
                    break;
            }
        }

        private void ApplyEruptionShock()
        {
            for (int i = 0; i < _parcels.Count; i++)
            {
                _parcels[i].Vegetation =
                    Mathf.Max(0f, _parcels[i].Vegetation - 4f);
                _parcels[i].Water =
                    Mathf.Max(0f, _parcels[i].Water - 3f);
                _parcels[i].InvasivePressure =
                    Mathf.Min(100f, _parcels[i].InvasivePressure + 3f);
            }

            for (int i = 0; i < _species.Count; i++)
            {
                for (int j = 0; j < _species[i].Territories.Count; j++)
                {
                    WildlifeTerritorySaveState territory =
                        _species[i].Territories[j];
                    territory.Welfare = Mathf.Max(0f, territory.Welfare - 12f);
                    territory.Population = Mathf.Max(
                        0f,
                        territory.Population - 0.15f);
                }
            }
        }

        private string CompleteProject(
            long currentTick,
            ResearchUpgrade research)
        {
            RestorationProjectKind completed = _activeProject;
            string parcelId = _projectParcelId;
            if (completed == RestorationProjectKind.HabitatSurvey &&
                TryGetParcel(parcelId, out RewildingParcelSaveState parcel))
            {
                parcel.SurveyValidUntilTick =
                    currentTick +
                    ((research & ResearchUpgrade.FieldOptics) != 0
                        ? OpticsSurveyDurationTicks
                        : SurveyDurationTicks);
                _tutorialFlags |= SurveyedHabitatFlag;
            }
            else
            {
                _projectsCompleted++;
                _tutorialFlags |= CompletedProjectFlag;
            }

            _activeProject = RestorationProjectKind.None;
            _projectParcelId = string.Empty;
            _projectStartedAtTick = 0;
            _projectCompletesAtTick = 0;
            return
                $"{ProjectDisplayName(completed)} complete in {DisplayName(parcelId)}. " +
                (completed == RestorationProjectKind.HabitatSurvey
                    ? "The ranger notes now reveal exact pressures and the next outlook."
                    : "The land will keep changing; watch the next wildlife check.");
        }

        private bool RunWildlifeCheck(
            long currentTick,
            float pressure,
            LivingGeothermalSnapshot geothermal,
            ControlledPublicAccessSnapshot access,
            ResearchUpgrade research,
            out string migrationMessage)
        {
            migrationMessage = string.Empty;
            bool migrated = false;
            bool allSteady = true;
            for (int i = 0; i < _species.Count; i++)
            {
                WildlifeSpeciesSaveState species = _species[i];
                WildlifeSpecies speciesId = (WildlifeSpecies)species.Species;
                for (int territoryIndex = 0;
                     territoryIndex < species.Territories.Count;
                     territoryIndex++)
                {
                    WildlifeTerritorySaveState territory =
                        species.Territories[territoryIndex];
                    float suitability = Suitability(
                        speciesId,
                        territory.ParcelId,
                        currentTick,
                        pressure,
                        geothermal,
                        access);
                    int capacity = CarryingCapacity(
                        territory.ParcelId,
                        suitability);
                    territory.Welfare = Mathf.MoveTowards(
                        territory.Welfare,
                        suitability,
                        12f);
                    float growth = GrowthPerMinute(
                        territory.Population,
                        capacity,
                        territory.Welfare);
                    territory.TrendPerMinute = growth;
                    territory.Population = Mathf.Clamp(
                        territory.Population + growth * 0.25f,
                        0f,
                        capacity + 2f);
                    if (growth < -0.05f)
                    {
                        allSteady = false;
                    }
                }

                if (!migrated &&
                    TryMigrate(
                        species,
                        currentTick,
                        pressure,
                        geothermal,
                        access,
                        out string message))
                {
                    migrated = true;
                    migrationMessage = message;
                }
            }

            _wildlifeChecksCompleted++;
            if (allSteady)
            {
                _stableWildlifeChecks++;
                if (_stableWildlifeChecks >= 2)
                {
                    _tutorialFlags |= SustainedWildlifeFlag;
                }
            }
            else
            {
                _stableWildlifeChecks = 0;
            }

            return migrated;
        }

        private bool TryMigrate(
            WildlifeSpeciesSaveState species,
            long currentTick,
            float pressure,
            LivingGeothermalSnapshot geothermal,
            ControlledPublicAccessSnapshot access,
            out string message)
        {
            message = string.Empty;
            if (currentTick < species.MigrationReadyAtTick ||
                species.Territories.Count < 2)
            {
                return false;
            }

            WildlifeSpecies speciesId = (WildlifeSpecies)species.Species;
            WildlifeTerritorySaveState first = species.Territories[0];
            WildlifeTerritorySaveState second = species.Territories[1];
            float firstSuitability = Suitability(
                speciesId,
                first.ParcelId,
                currentTick,
                pressure,
                geothermal,
                access);
            float secondSuitability = Suitability(
                speciesId,
                second.ParcelId,
                currentTick,
                pressure,
                geothermal,
                access);
            WildlifeTerritorySaveState from;
            WildlifeTerritorySaveState to;
            float improvement;
            if (secondSuitability > firstSuitability)
            {
                from = first;
                to = second;
                improvement = secondSuitability - firstSuitability;
            }
            else
            {
                from = second;
                to = first;
                improvement = firstSuitability - secondSuitability;
            }

            RewildingParcelSaveState fromParcel =
                FindSavedParcel(_parcels, from.ParcelId);
            RewildingParcelSaveState toParcel =
                FindSavedParcel(_parcels, to.ParcelId);
            float corridor = fromParcel == null || toParcel == null
                ? 0f
                : (fromParcel.Connectivity + toParcel.Connectivity) * 0.5f;
            if (from.Population < 0.75f ||
                improvement < 8f ||
                corridor < 50f)
            {
                return false;
            }

            float transfer = Mathf.Min(1f, from.Population * 0.25f);
            from.Population -= transfer;
            to.Population += transfer;
            species.MigrationReadyAtTick =
                currentTick + MigrationCooldownTicks;
            species.MigrationFromParcelId = from.ParcelId;
            species.MigrationToParcelId = to.ParcelId;
            species.MigrationEndsAtTick =
                currentTick + MigrationDisplayTicks;
            _migrationsCompleted++;
            _tutorialFlags |= ObservedMigrationFlag;
            message =
                $"{SpeciesDisplayName(speciesId)} followed the restored crossing from " +
                $"{DisplayName(from.ParcelId)} to {DisplayName(to.ParcelId)}.";
            return true;
        }

        private float Suitability(
            WildlifeSpecies species,
            string parcelId,
            long currentTick,
            float pressure,
            LivingGeothermalSnapshot geothermal,
            ControlledPublicAccessSnapshot access)
        {
            if (!TryGetParcel(parcelId, out RewildingParcelSaveState parcel))
            {
                return 0f;
            }

            ParcelSnapshot mapParcel = _map.GetSnapshot(parcelId);
            float quiet = QuietFor(parcelId, access);
            float thermal = ThermalSafety(parcelId, pressure, geothermal);
            float health = HabitatHealth(
                parcel,
                mapParcel,
                quiet,
                thermal,
                currentTick);
            float result;
            switch (species)
            {
                case WildlifeSpecies.RedFox:
                    result =
                        health * 0.18f +
                        parcel.Shelter * 0.34f +
                        quiet * 0.28f +
                        parcel.Vegetation * 0.08f +
                        parcel.Connectivity * 0.08f +
                        thermal * 0.04f;
                    break;
                case WildlifeSpecies.Elk:
                    result =
                        health * 0.18f +
                        parcel.Water * 0.30f +
                        parcel.Vegetation * 0.18f +
                        parcel.Connectivity * 0.20f +
                        quiet * 0.10f +
                        thermal * 0.04f;
                    break;
                default:
                    result =
                        health * 0.22f +
                        parcel.Vegetation * 0.32f +
                        parcel.Connectivity * 0.18f +
                        thermal * 0.15f +
                        quiet * 0.08f +
                        parcel.Water * 0.05f;
                    break;
            }

            result -= parcel.InvasivePressure * 0.08f;
            HabitatStewardshipGoal goal =
                (HabitatStewardshipGoal)parcel.StewardshipGoal;
            if (goal == HabitatStewardshipGoal.BreedingGround)
            {
                result += 8f;
            }
            else if (goal == HabitatStewardshipGoal.ProtectedRefuge)
            {
                result += species == WildlifeSpecies.RedFox ? 10f : 6f;
            }
            else if (goal == HabitatStewardshipGoal.WildlifeViewing)
            {
                result += species == WildlifeSpecies.Bison ? 4f : -4f;
            }

            return Mathf.Clamp(result, 0f, 100f);
        }

        private float HabitatHealth(
            RewildingParcelSaveState parcel,
            ParcelSnapshot mapParcel,
            float quiet,
            float thermal,
            long currentTick)
        {
            float result =
                mapParcel.Habitat * 0.22f +
                mapParcel.Stability * 0.10f +
                parcel.Vegetation * 0.18f +
                parcel.Water * 0.13f +
                parcel.Shelter * 0.13f +
                parcel.Connectivity * 0.12f +
                quiet * 0.12f +
                thermal * 0.10f -
                parcel.InvasivePressure * 0.10f +
                SeasonHabitatBonus(SeasonFor(currentTick));
            return Mathf.Clamp(result, 0f, 100f);
        }

        private float HabitatTrendPerMinute(
            RewildingParcelSaveState parcel,
            ParcelSnapshot mapParcel,
            ControlledPublicAccessSnapshot access,
            long currentTick)
        {
            PublicAccessDistrictSnapshot route =
                access.District(parcel.ParcelId);
            float trend = SeasonHabitatTrend(SeasonFor(currentTick));
            if (access.IsAvailable)
            {
                if (route.PermitPlan == AccessPermitPlan.OpenAdmission)
                {
                    trend -= route.RouteLoad * 0.018f;
                }
                else if (route.PermitPlan ==
                         AccessPermitPlan.ConservationPass)
                {
                    trend += 0.8f;
                }
            }

            HabitatStewardshipGoal goal =
                (HabitatStewardshipGoal)parcel.StewardshipGoal;
            if (goal == HabitatStewardshipGoal.ProtectedRefuge)
            {
                trend += 0.9f;
            }
            else if (goal == HabitatStewardshipGoal.WildlifeViewing)
            {
                trend -= 0.45f;
            }

            trend -= parcel.InvasivePressure * 0.012f;
            return Mathf.Clamp(trend, -5f, 5f);
        }

        private HabitatLimitKind SpeciesLimit(
            WildlifeSpecies species,
            string parcelId,
            long currentTick,
            float pressure,
            LivingGeothermalSnapshot geothermal,
            ControlledPublicAccessSnapshot access)
        {
            if (!TryGetParcel(parcelId, out RewildingParcelSaveState parcel))
            {
                return HabitatLimitKind.None;
            }

            float quiet = QuietFor(parcelId, access);
            float thermal = ThermalSafety(parcelId, pressure, geothermal);
            if (parcel.InvasivePressure >= 60f)
            {
                return HabitatLimitKind.InvasiveGrowth;
            }

            switch (species)
            {
                case WildlifeSpecies.RedFox:
                    if (parcel.Shelter < 48f)
                    {
                        return HabitatLimitKind.Shelter;
                    }

                    if (quiet < 52f)
                    {
                        return HabitatLimitKind.HumanDisturbance;
                    }

                    break;
                case WildlifeSpecies.Elk:
                    if (parcel.Water < 52f)
                    {
                        return HabitatLimitKind.Water;
                    }

                    if (parcel.Connectivity < 50f)
                    {
                        return HabitatLimitKind.Connectivity;
                    }

                    break;
                default:
                    if (parcel.Vegetation < 52f)
                    {
                        return HabitatLimitKind.Vegetation;
                    }

                    if (parcel.Connectivity < 45f)
                    {
                        return HabitatLimitKind.Connectivity;
                    }

                    break;
            }

            if (thermal < 50f)
            {
                return HabitatLimitKind.GeothermalStress;
            }

            return ParcelLimit(parcel, quiet, thermal, currentTick);
        }

        private static HabitatLimitKind ParcelLimit(
            RewildingParcelSaveState parcel,
            float quiet,
            float thermal,
            long currentTick)
        {
            if (parcel.InvasivePressure >= 55f)
            {
                return HabitatLimitKind.InvasiveGrowth;
            }

            float lowest = thermal;
            HabitatLimitKind result = HabitatLimitKind.GeothermalStress;
            if (quiet < lowest)
            {
                lowest = quiet;
                result = HabitatLimitKind.HumanDisturbance;
            }

            if (parcel.Vegetation < lowest)
            {
                lowest = parcel.Vegetation;
                result = HabitatLimitKind.Vegetation;
            }

            if (parcel.Water < lowest)
            {
                lowest = parcel.Water;
                result = HabitatLimitKind.Water;
            }

            if (parcel.Shelter < lowest)
            {
                lowest = parcel.Shelter;
                result = HabitatLimitKind.Shelter;
            }

            if (parcel.Connectivity < lowest)
            {
                result = HabitatLimitKind.Connectivity;
            }

            if (SeasonFor(currentTick) == EcologySeason.Winter &&
                parcel.Shelter < 60f)
            {
                result = HabitatLimitKind.SeasonalExposure;
            }

            return result;
        }

        private float QuietFor(
            string parcelId,
            ControlledPublicAccessSnapshot access)
        {
            ParcelSnapshot mapParcel = _map.GetSnapshot(parcelId);
            float quiet = 100f - mapParcel.Disturbance;
            if (access.IsAvailable)
            {
                PublicAccessDistrictSnapshot route =
                    access.District(parcelId);
                quiet -= route.RouteLoad * 0.28f;
                if (route.PermitPlan == AccessPermitPlan.ConservationPass)
                {
                    quiet += 14f;
                }
                else if (route.PermitPlan == AccessPermitPlan.OpenAdmission)
                {
                    quiet -= 8f;
                }
            }

            return Mathf.Clamp(quiet, 0f, 100f);
        }

        private static float ThermalSafety(
            string parcelId,
            float pressure,
            LivingGeothermalSnapshot geothermal)
        {
            GeothermalDistrictSnapshot district =
                geothermal.District(parcelId);
            float pressureSafety =
                100f - Mathf.Max(0f, Mathf.Abs(60f - pressure) - 10f) * 1.5f;
            if (geothermal.IsAvailable)
            {
                pressureSafety -= district.Instability * 0.20f;
                if (district.RiskBand == GeothermalRiskBand.Critical)
                {
                    pressureSafety -= 18f;
                }
                else if (district.RiskBand == GeothermalRiskBand.High)
                {
                    pressureSafety -= 10f;
                }
            }

            return Mathf.Clamp(pressureSafety, 0f, 100f);
        }

        private int CarryingCapacity(string parcelId, float suitability)
        {
            int capacity = 1 + Mathf.FloorToInt(suitability / 15f);
            if (TryGetParcel(parcelId, out RewildingParcelSaveState parcel))
            {
                HabitatStewardshipGoal goal =
                    (HabitatStewardshipGoal)parcel.StewardshipGoal;
                if (goal == HabitatStewardshipGoal.BreedingGround)
                {
                    capacity += 2;
                }
                else if (goal == HabitatStewardshipGoal.ProtectedRefuge)
                {
                    capacity += 1;
                }
            }

            return Mathf.Clamp(capacity, 1, 10);
        }

        private static float GrowthPerMinute(
            float population,
            int carryingCapacity,
            float welfare)
        {
            if (population <= 0.01f)
            {
                return welfare >= 75f ? 0.35f : 0f;
            }

            float growth = (welfare - 55f) * 0.035f;
            if (population > carryingCapacity)
            {
                growth -= (population - carryingCapacity) * 0.45f;
            }
            else
            {
                growth *=
                    Mathf.Clamp01(
                        (carryingCapacity - population + 1f) /
                        carryingCapacity);
            }

            return Mathf.Clamp(growth, -1.2f, 1.2f);
        }

        private float TourismMultiplier()
        {
            float multiplier = 1f;
            for (int i = 0; i < _parcels.Count; i++)
            {
                switch ((HabitatStewardshipGoal)
                        _parcels[i].StewardshipGoal)
                {
                    case HabitatStewardshipGoal.WildlifeViewing:
                        multiplier += 0.10f;
                        break;
                    case HabitatStewardshipGoal.BreedingGround:
                        multiplier -= 0.04f;
                        break;
                    case HabitatStewardshipGoal.ProtectedRefuge:
                        multiplier -= 0.08f;
                        break;
                }
            }

            return Mathf.Clamp(multiplier, 0.78f, 1.18f);
        }

        private int VisitorCapacityAdjustment()
        {
            int adjustment = 0;
            for (int i = 0; i < _parcels.Count; i++)
            {
                switch ((HabitatStewardshipGoal)
                        _parcels[i].StewardshipGoal)
                {
                    case HabitatStewardshipGoal.WildlifeViewing:
                        adjustment += 2;
                        break;
                    case HabitatStewardshipGoal.BreedingGround:
                        adjustment -= 1;
                        break;
                    case HabitatStewardshipGoal.ProtectedRefuge:
                        adjustment -= 2;
                        break;
                }
            }

            if (_activeProject != RestorationProjectKind.None)
            {
                adjustment -= 1;
            }

            return adjustment;
        }

        private float ProjectProgress(long currentTick)
        {
            if (_activeProject == RestorationProjectKind.None ||
                _projectCompletesAtTick <= _projectStartedAtTick)
            {
                return 0f;
            }

            return Mathf.InverseLerp(
                _projectStartedAtTick,
                _projectCompletesAtTick,
                currentTick);
        }

        private bool AnySurveyCurrent(
            WildlifeSpeciesSaveState species,
            long currentTick)
        {
            for (int i = 0; i < species.Territories.Count; i++)
            {
                RewildingParcelSaveState parcel =
                    FindSavedParcel(
                        _parcels,
                        species.Territories[i].ParcelId);
                if (parcel != null &&
                    parcel.SurveyValidUntilTick > currentTick)
                {
                    return true;
                }
            }

            return false;
        }

        private WildlifeTrendBand[] AggregateTrendBands()
        {
            WildlifeTrendBand[] bands =
                new WildlifeTrendBand[_species.Count];
            for (int i = 0; i < _species.Count; i++)
            {
                float trend = 0f;
                for (int j = 0; j < _species[i].Territories.Count; j++)
                {
                    trend += _species[i].Territories[j].TrendPerMinute;
                }

                bands[i] = TrendBand(trend);
            }

            return bands;
        }

        private static bool AnyTrendChanged(
            WildlifeTrendBand[] before,
            WildlifeTrendBand[] after)
        {
            int count = Mathf.Min(before.Length, after.Length);
            for (int i = 0; i < count; i++)
            {
                if (before[i] != after[i])
                {
                    return true;
                }
            }

            return false;
        }

        private static string BuildTrendMessage(WildlifeTrendBand[] trends)
        {
            for (int i = 0; i < trends.Length && i < SpeciesIds.Length; i++)
            {
                if (trends[i] == WildlifeTrendBand.Declining)
                {
                    return
                        $"{SpeciesDisplayName(SpeciesIds[i])} are declining. Read the signs, quiet their range, or restore the missing habitat before the next check.";
                }
            }

            return
                "Wildlife check complete: all three species are steady or growing.";
        }

        private static WildlifeTrendBand TrendBand(float trend)
        {
            if (trend > 0.08f)
            {
                return WildlifeTrendBand.Growing;
            }

            return trend < -0.08f
                ? WildlifeTrendBand.Declining
                : WildlifeTrendBand.Stable;
        }

        private static EcologySeason SeasonFor(long currentTick)
        {
            return (EcologySeason)((currentTick / SeasonTicks) % 4);
        }

        private static float SeasonSecondsRemaining(long currentTick)
        {
            long position = currentTick % SeasonTicks;
            return (SeasonTicks - position) * ParkTuning.SimulationStep;
        }

        private static float SeasonVegetationPerSecond(EcologySeason season)
        {
            switch (season)
            {
                case EcologySeason.Spring:
                    return 0.035f;
                case EcologySeason.Summer:
                    return 0.008f;
                case EcologySeason.Autumn:
                    return -0.012f;
                default:
                    return -0.018f;
            }
        }

        private static float SeasonWaterPerSecond(EcologySeason season)
        {
            switch (season)
            {
                case EcologySeason.Spring:
                    return 0.022f;
                case EcologySeason.Summer:
                    return -0.012f;
                case EcologySeason.Autumn:
                    return -0.025f;
                default:
                    return 0.004f;
            }
        }

        private static float SeasonHabitatBonus(EcologySeason season)
        {
            switch (season)
            {
                case EcologySeason.Spring:
                    return 5f;
                case EcologySeason.Summer:
                    return 1f;
                case EcologySeason.Autumn:
                    return -4f;
                default:
                    return -3f;
            }
        }

        private static float SeasonHabitatTrend(EcologySeason season)
        {
            switch (season)
            {
                case EcologySeason.Spring:
                    return 1.2f;
                case EcologySeason.Summer:
                    return 0.1f;
                case EcologySeason.Autumn:
                    return -1f;
                default:
                    return -0.55f;
            }
        }

        private bool TryGetParcel(
            string parcelId,
            out RewildingParcelSaveState parcel)
        {
            parcel = FindSavedParcel(_parcels, parcelId);
            return parcel != null;
        }

        private RewildingParcelSaveState OtherParcel(string parcelId)
        {
            for (int i = 0; i < _parcels.Count; i++)
            {
                if (!string.Equals(
                        _parcels[i].ParcelId,
                        parcelId,
                        StringComparison.Ordinal))
                {
                    return _parcels[i];
                }
            }

            return null;
        }

        private string DisplayName(string parcelId)
        {
            return _map.Definition.TryGetParcel(
                parcelId,
                out ParcelDefinition definition)
                ? definition.DisplayName
                : parcelId ?? string.Empty;
        }

        private void Reset()
        {
            _initialized = false;
            _tutorialFlags = 0;
            _nextEcologyPulseTick = 0;
            _activeProject = RestorationProjectKind.None;
            _projectParcelId = string.Empty;
            _projectStartedAtTick = 0;
            _projectCompletesAtTick = 0;
            _projectsCompleted = 0;
            _wildlifeChecksCompleted = 0;
            _stableWildlifeChecks = 0;
            _migrationsCompleted = 0;
            _parcels.Clear();
            _species.Clear();
        }

        private static RewildingParcelSaveState FindSavedParcel(
            IReadOnlyList<RewildingParcelSaveState> parcels,
            string parcelId)
        {
            if (parcels != null)
            {
                for (int i = 0; i < parcels.Count; i++)
                {
                    if (parcels[i] != null &&
                        string.Equals(
                            parcels[i].ParcelId,
                            parcelId,
                            StringComparison.Ordinal))
                    {
                        return parcels[i];
                    }
                }
            }

            return null;
        }

        private static WildlifeSpeciesSaveState FindSavedSpecies(
            IReadOnlyList<WildlifeSpeciesSaveState> species,
            WildlifeSpecies speciesId)
        {
            if (species != null)
            {
                for (int i = 0; i < species.Count; i++)
                {
                    if (species[i] != null &&
                        species[i].Species == (int)speciesId)
                    {
                        return species[i];
                    }
                }
            }

            return null;
        }

        private static WildlifeTerritorySaveState FindSavedTerritory(
            IReadOnlyList<WildlifeTerritorySaveState> territories,
            string parcelId)
        {
            if (territories != null)
            {
                for (int i = 0; i < territories.Count; i++)
                {
                    if (territories[i] != null &&
                        string.Equals(
                            territories[i].ParcelId,
                            parcelId,
                            StringComparison.Ordinal))
                    {
                        return territories[i];
                    }
                }
            }

            return null;
        }

        private static bool IsParcelId(string parcelId)
        {
            for (int i = 0; i < ParcelIds.Length; i++)
            {
                if (string.Equals(
                        ParcelIds[i],
                        parcelId,
                        StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool ValidPercent(float value)
        {
            return IsFinite(value) && value >= 0f && value <= 100f;
        }

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }

        private static float SecondsRemaining(
            long targetTick,
            long currentTick)
        {
            return targetTick <= currentTick
                ? 0f
                : (targetTick - currentTick) * ParkTuning.SimulationStep;
        }

        private static string FormatCost(ParkResourceCost cost)
        {
            List<string> parts = new List<string>();
            if (cost.Cash > 0)
            {
                parts.Add($"${cost.Cash}");
            }

            if (cost.Sparks > 0)
            {
                parts.Add(
                    $"{cost.Sparks} Conservation Credit{(cost.Sparks == 1 ? string.Empty : "s")}");
            }

            if (cost.Scrap > 0)
            {
                parts.Add($"{cost.Scrap} Salvage");
            }

            return parts.Count == 0 ? "no resources" : string.Join(" + ", parts);
        }

        private static int ViewsFor(
            WildlifeSpecies species,
            int bisonViews,
            int foxViews,
            int elkViews)
        {
            switch (species)
            {
                case WildlifeSpecies.RedFox:
                    return foxViews;
                case WildlifeSpecies.Elk:
                    return elkViews;
                default:
                    return bisonViews;
            }
        }

        private static string SpeciesDisplayName(WildlifeSpecies species)
        {
            switch (species)
            {
                case WildlifeSpecies.RedFox:
                    return "Red Fox";
                case WildlifeSpecies.Elk:
                    return "Elk";
                default:
                    return "Bison";
            }
        }
    }
}

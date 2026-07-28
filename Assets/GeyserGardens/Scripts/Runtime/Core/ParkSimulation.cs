using System;
using System.Collections.Generic;
using UnityEngine;

namespace GeyserGardens.Core
{
    public sealed class ParkSimulation : IParkCommands
    {
        public const int ObjectiveCount = 19;
        private const int BasinCertificationObjective = 10;

        private float _kioskIncomeTimer;
        private float _perfectViewCooldown;
        private float _perfectViewDwell;
        private float _nextIncidentIn = ParkTuning.FirstIncidentDelay;
        private float _incidentRemaining;
        private float _blackoutRecovery;
        private IncidentKind _activeIncident;
        private int _incidentSequence;
        private int _incidentBaselineEruptions;
        private int _incidentBaselineViews;
        private int _lastRating = 1;
        private readonly ParkEconomy _economy;
        private readonly MissionProgress _missions;
        private readonly DeterministicSimulationState _deterministicState;
        private readonly FirstMeadowSystem _firstMeadow;
        private readonly LivingYellowstoneSystem _livingYellowstone;
        private readonly FirstReopeningSystem _firstReopening;
        private readonly LivingGeothermalSystem _livingGeothermal;
        private readonly ControlledPublicAccessSystem _controlledPublicAccess;
        private readonly RewildingSystem _rewilding;
        private readonly AnimalLivesSystem _animalLives;
        private ParkWorldSnapshot _lastSnapshot =
            new ParkWorldSnapshot(0, 60f, 20f, 0, false, false, false);

        public ParkSimulation() : this(
            ParkContentIds.BisonBasinScenario,
            startWithFirstMeadow: false)
        {
        }

        public ParkSimulation(bool startWithFirstMeadow) : this(
            ParkContentIds.BisonBasinScenario,
            startWithFirstMeadow)
        {
        }

        public ParkSimulation(string scenarioId) : this(
            scenarioId,
            startWithFirstMeadow: false)
        {
        }

        public ParkSimulation(
            string scenarioId,
            bool startWithFirstMeadow)
        {
            if (!ParkScenarioCatalog.TryGet(scenarioId, out ParkScenarioDefinition scenario))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(scenarioId),
                    scenarioId,
                    "The scenario is not registered.");
            }

            Scenario = scenario;
            Map = new ParkMapState(Scenario.Map);
            Network = new SteamNetworkModel(Scenario.Map);
            _economy = new ParkEconomy(ParkTuning.StartingCash);
            _firstMeadow = new FirstMeadowSystem();
            if (startWithFirstMeadow)
            {
                _firstMeadow.BeginNewGame();
            }
            else
            {
                // The default constructor remains a legacy simulation harness
                // for focused system tests. The playable ParkWorld opts into
                // the new opening explicitly.
                _firstMeadow.CompleteForExistingCampaign();
            }

            _livingYellowstone = new LivingYellowstoneSystem(_economy);
            if (startWithFirstMeadow)
            {
                _livingYellowstone.EnableOpenPlanning();
            }

            _firstReopening = new FirstReopeningSystem(Map, _economy);
            _livingGeothermal =
                new LivingGeothermalSystem(Map, _economy, Network);
            _controlledPublicAccess =
                new ControlledPublicAccessSystem(Map, _economy, Network);
            _rewilding =
                new RewildingSystem(Map, _economy, Network);
            _animalLives = new AnimalLivesSystem(_economy);
            _missions = new MissionProgress();
            _deterministicState =
                new DeterministicSimulationState(Scenario.RandomSeed);
            VisitorSatisfaction = 60f;
        }

        public event Action<ParkEvent> EventRaised;

        public ParkScenarioDefinition Scenario { get; }
        public ParkMapState Map { get; }
        public SteamNetworkModel Network { get; }
        public ParkEconomy Economy => _economy;
        public int Cash => _economy.Cash;
        public int Prestige { get; private set; }
        public int Conservation => _economy.Sparks;
        public int Scrap => _economy.Scrap;
        public int PerfectViews { get; private set; }
        public int FoxViews { get; private set; }
        public int ElkViews { get; private set; }
        public int BisonConservation { get; private set; }
        public int FoxConservation { get; private set; }
        public int ElkConservation { get; private set; }
        public int ManualVents { get; private set; }
        public int AutomatedVents { get; private set; }
        public int Eruptions { get; private set; }
        public int ObjectiveIndex => _missions.CurrentIndex;
        public string CurrentObjectiveId => _missions.CurrentObjectiveId;
        public IReadOnlyList<string> CompletedObjectiveIds =>
            _missions.CompletedObjectiveIds;
        public long SimulationTick => _deterministicState.Tick;
        public FirstMeadowSnapshot FirstMeadow =>
            _firstMeadow.CreateSnapshot(SimulationTick);
        public LivingYellowstoneSnapshot LivingYellowstone =>
            _livingYellowstone.CreateSnapshot(
                FirstMeadow.Complete,
                SimulationTick,
                Network.Structures);
        public FirstReopeningSnapshot FirstReopening =>
            _firstReopening.CreateSnapshot(SimulationTick);
        public LivingGeothermalSnapshot LivingGeothermal =>
            _livingGeothermal.CreateSnapshot(SimulationTick);
        public ControlledPublicAccessSnapshot ControlledPublicAccess =>
            _controlledPublicAccess.CreateSnapshot(SimulationTick);
        public RewildingSnapshot Rewilding =>
            _rewilding.CreateSnapshot(
                SimulationTick,
                Network.Pressure,
                LivingGeothermal,
                ControlledPublicAccess,
                Research,
                PerfectViews,
                FoxViews,
                ElkViews);
        public AnimalLivesSnapshot AnimalLives =>
            _animalLives.CreateSnapshot(SimulationTick);
        public int IncidentsCompleted { get; private set; }
        public float ElapsedSeconds { get; private set; }
        public float VisitorSatisfaction { get; private set; }
        public float AverageVisitorBoredom { get; private set; }
        public float StableOperationSeconds { get; private set; }
        public bool BasinCertified { get; private set; }
        public bool IsBlackout { get; private set; }
        public ResearchUpgrade Research { get; private set; }
        public bool IsVictory => ObjectiveIndex >= ObjectiveCount;
        public float PerfectViewCooldownRemaining => _perfectViewCooldown;
        public int TotalWildlifeViews => PerfectViews + FoxViews + ElkViews;
        public int PowerCapacity => CalculatePowerCapacity();
        public int PowerDemand => CalculatePowerDemand();
        public int VisitorCapacity =>
            FirstMeadow.IsActive
                ? 0
                : Mathf.Max(
                1,
                10 +
                Network.Count(BuildKind.VisitorCenter, functionalOnly: true) * 6 +
                (_activeIncident == IncidentKind.TourBus ? 6 : 0) +
                LivingYellowstone.AdditionalVisitors +
                ControlledPublicAccess.AdditionalVisitors +
                (Rewilding.IsAvailable
                    ? Rewilding.VisitorCapacityAdjustment
                    : 0));
        public float VisitorIncomeMultiplier =>
            (HasActiveStructure(BuildKind.VisitorCenter) ? 1.25f : 1f) *
            (_activeIncident == IncidentKind.TourBus ? 1.5f : 1f) *
            _livingGeothermal.TourismMultiplier *
            (ControlledPublicAccess.IsAvailable
                ? ControlledPublicAccess.IncomeMultiplier
                : 1f) *
            (Rewilding.IsAvailable
                ? Rewilding.TourismMultiplier
                : 1f) *
            _animalLives.TourismMultiplier;
        public int MatureHabitats => CountMatureStructures(BuildKind.BloomVent);
        public float ApexCharge => MaximumProgress(BuildKind.ApexReservoir);
        public bool MigrationActive => _activeIncident == IncidentKind.MigrationWindow;
        public int ParkRating => CalculateParkRating();
        public bool IsQuietViewing
        {
            get
            {
                StructureState platform = PrimaryViewingPlatform();
                return platform != null && platform.QuietViewing;
            }
        }
        public int PlatformVisitorLimit
        {
            get
            {
                int limit = IsQuietViewing
                    ? ParkTuning.QuietPlatformVisitorLimit
                    : ParkTuning.OpenPlatformVisitorLimit;
                ControlledPublicAccessSnapshot access =
                    ControlledPublicAccess;
                if (!access.IsAvailable)
                {
                    return limit;
                }

                PublicAccessDistrictSnapshot ridge =
                    access.District(ParkContentIds.VisitorRidgeParcel);
                PublicAccessDistrictSnapshot meadow =
                    access.District(ParkContentIds.QuietMeadowParcel);
                int accessLimit = Mathf.Max(
                    ridge.AdmissionCap,
                    meadow.AdmissionCap);
                return Mathf.Min(limit, accessLimit);
            }
        }
        public float VisitorAdmissionInterval =>
            ControlledPublicAccess.IsAvailable
                ? Mathf.Min(
                    ControlledPublicAccess
                        .District(ParkContentIds.VisitorRidgeParcel)
                        .AdmissionInterval,
                    ControlledPublicAccess
                        .District(ParkContentIds.QuietMeadowParcel)
                        .AdmissionInterval)
                : ParkTuning.VisitorAdmissionInterval;
        public float NextIncidentIn => _activeIncident == IncidentKind.None
            ? _nextIncidentIn
            : 0f;

        public IncidentInfo ActiveIncident
        {
            get
            {
                switch (_activeIncident)
                {
                    case IncidentKind.ThermalSurge:
                        return new IncidentInfo(
                            _activeIncident,
                            "THERMAL SURGE",
                            "Pressure generation is spiking. Avoid an eruption for 20 seconds.",
                            _incidentRemaining);
                    case IncidentKind.TourBus:
                        return new IncidentInfo(
                            _activeIncident,
                            "TOUR BUS",
                            "Six extra guests arrived. Keep satisfaction above 60.",
                            _incidentRemaining);
                    case IncidentKind.MigrationWindow:
                        return new IncidentInfo(
                            _activeIncident,
                            "MIGRATION WINDOW",
                            "Wildlife is moving quickly. Capture any valid view.",
                            _incidentRemaining);
                    case IncidentKind.RangerInspection:
                        return new IncidentInfo(
                            _activeIncident,
                            "RANGER INSPECTION",
                            "Finish with average structure condition at 80% or better.",
                            _incidentRemaining);
                    default:
                        return new IncidentInfo(
                            IncidentKind.None,
                            _firstReopening.IsActive
                                ? "FIRST REOPENING"
                                : "PARK OPERATIONS",
                            _firstReopening.IsActive
                                ? "Ordinary field operations are paused while the two forecast surges are resolved."
                                : BasinCertified
                                    ? $"Next field operation in {_nextIncidentIn:0}s."
                                    : "Complete Basin Certification to unlock live operations.",
                            _nextIncidentIn);
                }
            }
        }

        public ObjectiveInfo CurrentObjective
        {
            get
            {
                if (IsVictory)
                {
                    return new ObjectiveInfo(
                        "Prismatic Apex achieved!",
                        "Bison Basin is a five-star conservation park. Free-build is unlocked.");
                }

                return ObjectiveAt(ObjectiveIndex);
            }
        }

        public TutorialStepInfo CurrentTutorial => GetTutorialStep(ObjectiveIndex);
        public TutorialStepInfo CurrentCoachTutorial =>
            FirstMeadow.IsActive
                ? GetFirstMeadowTutorial()
                : LivingYellowstone.IsAvailable &&
                  !LivingYellowstone.IsRegionalTutorialComplete
                    ? GetLivingYellowstoneTutorial()
                : _firstReopening.IsActive
                ? GetFirstReopeningTutorial()
                : _livingGeothermal.IsAvailable &&
                  !LivingGeothermal.IsTutorialComplete
                    ? GetLivingGeothermalTutorial()
                    : _controlledPublicAccess.IsAvailable &&
                      !ControlledPublicAccess.IsTutorialComplete
                        ? GetControlledPublicAccessTutorial()
                        : _rewilding.IsAvailable &&
                          !Rewilding.IsTutorialComplete
                            ? GetRewildingTutorial()
                        : CurrentTutorial;

        private TutorialStepInfo GetFirstMeadowTutorial()
        {
            FirstMeadowSnapshot meadow = FirstMeadow;
            if (meadow.ActiveProject != FirstMeadowProjectKind.None)
            {
                return new TutorialStepInfo(
                    meadow.ProjectsCompleted,
                    4,
                    FirstMeadowSystem.ProjectName(meadow.ActiveProject),
                    "Randy says the land should answer every decision you make. Watch the dead ground give way as the crew works.",
                    "Let the crew finish this one job. The ground in Buffalo Plains will change in front of you.",
                    $"{meadow.ActiveSecondsRemaining:0}s REMAINING   " +
                    $"{meadow.HerdMemberCount}/5 COTTONWOOD BISON PRESENT",
                    "FIND RANDY'S CREW",
                    TutorialActionKind.FocusFirstMeadow);
            }

            if (meadow.LandProjectsCompleted < 3)
            {
                string sign = meadow.LandProjectsCompleted == 0
                    ? "Randy has marked three damaged sites. Click any glowing field sign to begin."
                    : meadow.LandProjectsCompleted == 1
                        ? "Fresh tracks cross the mud. Restore one more need and Juniper will risk the journey home."
                        : "Juniper and Sage are here. Restore the last missing need so their herd can follow.";
                return new TutorialStepInfo(
                    meadow.LandProjectsCompleted,
                    4,
                    "Bring Bison Back to Buffalo Plains",
                    "This park was closed after heat, crowds, and neglect hollowed it out. Your first promise is a safe home for one bison: Juniper.",
                    sign + " Water, forage, and shelter may be restored in any order.",
                    $"SPRING {meadow.SpringProgress * 100f:0}%   " +
                    $"FORAGE {meadow.ForageProgress * 100f:0}%   " +
                    $"SHELTER {meadow.WindbreakProgress * 100f:0}%",
                    "GO TO BUFFALO PLAINS",
                    TutorialActionKind.FocusFirstMeadow);
            }

            return new TutorialStepInfo(
                3,
                4,
                "Open One Respectful Path",
                "Tourism will fund the recovery, but it can also undo it. Buffalo Plains opens with one screened path and strict distance from the herd.",
                "Click Randy's trailhead sign. Completing it earns your first Conservation Credits and restoration grant.",
                $"COTTONWOOD HERD {meadow.HerdMemberCount}/5   " +
                $"SCREENED TRAIL {meadow.TrailProgress * 100f:0}%",
                "MEET RANDY AT THE TRAIL",
                    TutorialActionKind.FocusFirstMeadow);
        }

        private TutorialStepInfo GetLivingYellowstoneTutorial()
        {
            LivingYellowstoneSnapshot living = LivingYellowstone;
            if (living.OpenPlanningEnabled)
            {
                return GetOpenParkPlanningTutorial(living);
            }

            const int total = 8;
            if (!living.HasCommitted)
            {
                return new TutorialStepInfo(
                    0,
                    total,
                    "Choose Where the Park Grows",
                    "The First Meadow is only an island of recovery. Wildlife needs connected ground, and every route asks something different of the land.",
                    "Open Living Yellowstone. Compare the quieter northern crossing with the wetter southern route, then commit the first open range.",
                    "NORTH: LOWER COST, QUIETER GROUND   SOUTH: MORE WATER, MORE WEAR",
                    "OPEN LIVING YELLOWSTONE",
                    TutorialActionKind.OpenLivingYellowstone);
            }

            if (living.RestoredSites < 2)
            {
                return new TutorialStepInfo(
                    1,
                    total,
                    "Heal the Ground Ahead",
                    "A line on the map is not yet a habitat. Water, forage, shelter, and quiet must return before a trail can pass through safely.",
                    "Heal the first two sites beyond the meadow. Each one changes what water, forage, shelter, and quiet are available to wildlife.",
                    $"RANGE {LivingYellowstoneSystem.DirectionDisplayName(living.Direction).ToUpperInvariant()}   " +
                    $"SITES HEALED {living.RestoredSites}/2",
                    "OPEN LIVING YELLOWSTONE",
                    TutorialActionKind.OpenLivingYellowstone);
            }

            if (living.RouteConnectedSites < 3 || living.Facilities < 1)
            {
                return new TutorialStepInfo(
                    2,
                    total,
                    "Leave a Light Footprint",
                    "Rangers need a way through the recovered land, and visitors need one carefully placed place to pause.",
                    "Extend the ranger trail through both healed sites, then build a field station or quiet shelter along the connected path.",
                    $"CONNECTED SITES {living.RouteConnectedSites}/3   " +
                    $"FIELD PLACES {living.Facilities}/1",
                    "OPEN LIVING YELLOWSTONE",
                    TutorialActionKind.OpenLivingYellowstone);
            }

            if (!living.IsTutorialComplete)
            {
                return new TutorialStepInfo(
                    3,
                    total,
                    "Let the Living Park Answer",
                    "Opening a path changes more than revenue. Guests add pressure, protected time restores quiet, and herds choose the ground that serves them best.",
                    "Choose Ranger-Guided or Open Trail access. Watch the map for a herd or flock to choose new ground.",
                    $"ACCESS {LivingYellowstoneSystem.AccessDisplayName(living.Access).ToUpperInvariant()}   " +
                    $"WILDLIFE MOVES {living.WildlifeMoves}/1",
                    "OPEN THE RESTORATION MAP",
                    TutorialActionKind.OpenLivingYellowstone);
            }

            if (!living.RouteReachesEnd)
            {
                return new TutorialStepInfo(
                    4,
                    total,
                    "Finish the Passage",
                    "The restored meadow is healthy, but the ranger trail still stops inside Hayden. The survey team needs a continuous way home.",
                    "Heal and connect the remaining named lands until the trail reaches the far end of the opening range.",
                    $"CONNECTED GROUND {living.RouteConnectedSites}/7",
                    "OPEN THE RESTORATION MAP",
                    TutorialActionKind.OpenLivingYellowstone);
            }

            if (!living.CanyonCountrySurveyed)
            {
                ParkResourceCost survey =
                    ConnectedRegionCatalog.SurveyCost;
                return new TutorialStepInfo(
                    5,
                    total,
                    "Read Canyon Country",
                    "Beyond Hayden, old erosion, litter, and abandoned paths still divide otherwise promising habitat.",
                    $"Send the survey team from the Restoration Map. The field reading costs ${survey.Cash} and {survey.Sparks} Conservation Credit.",
                    $"CASH ${Cash}/${survey.Cash}   CONSERVATION CREDITS {Conservation}/{survey.Sparks}",
                    "SURVEY CANYON COUNTRY",
                    TutorialActionKind.OpenLivingYellowstone);
            }

            if (!living.HasRegionalApproach)
            {
                return new TutorialStepInfo(
                    6,
                    total,
                    "Choose How the Park Enters",
                    "The Scenic Rim can fund recovery sooner, while the Quiet Passage gives Juniper's herd more room and asks for slower visits.",
                    "Compare both passages in the Restoration Map, then choose the burden you are prepared to care for.",
                    "SCENIC RIM: RETURN & WEAR   QUIET PASSAGE: HABITAT & PATIENCE",
                    "CHOOSE A CANYON PASSAGE",
                    TutorialActionKind.OpenLivingYellowstone);
            }

            return new TutorialStepInfo(
                7,
                total,
                "Bring the Herd Beyond Hayden",
                "A passage is alive only when healthy ground touches healthy ground. A bright destination beyond damaged land will not fool a bison.",
                "Heal each named site, extend the ranger trail in order, and keep disturbance and pollution low enough for Juniper to cross.",
                $"PASSAGE {ConnectedRegionCatalog.DisplayName(living.RegionalApproach).ToUpperInvariant()}   " +
                $"CONNECTED {living.RegionalConnectedSites}/{living.RegionalRouteSites}   " +
                $"CANYON RECOVERING {living.CanyonCountryRecovering}/{living.CanyonCountryLand}   " +
                $"JUNIPER {(living.BisonReachedCanyonCountry ? "ARRIVED" : "WAITING")}",
                "OPEN THE RESTORATION MAP",
                TutorialActionKind.OpenLivingYellowstone);
        }

        private static TutorialStepInfo GetOpenParkPlanningTutorial(
            LivingYellowstoneSnapshot living)
        {
            const int total = 2;
            if (living.ParkRoadTiles < 2)
            {
                return new TutorialStepInfo(
                    0,
                    total,
                    "Open South Gate",
                    "Roads bring the people and money restoration needs, but every car leaves a mark on the land.",
                    "Choose Park Road, then place two connected stretches inward from South Gate. Each new stretch must touch the gate or the road already built.",
                    $"CONNECTED ROAD {living.ParkRoadTiles}/2   " +
                    $"TRAFFIC POLLUTION {living.RoadPollutionPerSecond:0.00}/s",
                    "BUILD PARK ROAD",
                    TutorialActionKind.SelectBuild,
                    BuildKind.ParkRoad);
            }

            return new TutorialStepInfo(
                1,
                total,
                "Lead Visitors Off the Asphalt",
                "Ranger trails guide people toward beautiful ground without turning the whole park into a road network.",
                "Choose Ranger Trail and branch two connected stretches from South Gate or your road. Visitors will walk the complete route you make.",
                $"CONNECTED TRAIL {living.RangerTrailTiles}/2   " +
                $"VISITOR FLOW {living.VisitorThroughput}/16",
                "BUILD RANGER TRAIL",
                TutorialActionKind.SelectBuild,
                BuildKind.RangerTrail);
        }

        public TutorialStepInfo GetTutorialStep(int index)
        {
            if (index >= ObjectiveCount)
            {
                return new TutorialStepInfo(
                    ObjectiveCount,
                    ObjectiveCount,
                    "Prismatic Apex achieved!",
                    "You restored a balanced geothermal ecosystem and earned five stars.",
                    "Free-build is unlocked. Keep improving the park or begin a new restoration.",
                    "CAMPAIGN COMPLETE",
                    "OPEN FIELD GUIDE",
                    TutorialActionKind.None);
            }

            int safeIndex = Mathf.Clamp(index, 0, ObjectiveCount - 1);
            ObjectiveInfo objective = ObjectiveAt(safeIndex);
            bool quietFoxStep = safeIndex == 13 && IsQuietViewing;
            TutorialActionKind action = quietFoxStep
                ? TutorialActionKind.None
                : TutorialActionFor(safeIndex);
            BuildKind build = TutorialBuildFor(safeIndex);
            ResearchUpgrade research = TutorialResearchFor(safeIndex);
            return new TutorialStepInfo(
                safeIndex,
                ObjectiveCount,
                objective.Title,
                TutorialWhyFor(safeIndex),
                quietFoxStep
                    ? "Quiet Viewing is active. Sound the Foxcall Whistle, keep pressure below 75%, " +
                      "and wait for 1-4 guests plus the fox to reach the deck."
                    : TutorialInstructionFor(safeIndex),
                TutorialProgressFor(safeIndex),
                quietFoxStep
                    ? "QUIET VIEWING ACTIVE"
                    : TutorialActionLabelFor(safeIndex, build),
                action,
                build,
                research);
        }

        private TutorialStepInfo GetFirstReopeningTutorial()
        {
            FirstReopeningSnapshot reopening = FirstReopening;
            const int total = 4;
            if (string.IsNullOrEmpty(reopening.CommittedParcelId))
            {
                return new TutorialStepInfo(
                    0,
                    total,
                    "Choose Where the Park Returns First",
                    "Two damaged areas are almost ready for visitors, but the ranger crew can restore only one before the first steam surge.",
                    "Open the Restoration Map. Visitor Ridge can fund the work sooner; Quiet Meadow gives wildlife more room to recover.",
                    "NO AREA CHOSEN",
                    "OPEN RESTORATION MAP",
                    TutorialActionKind.OpenStewardshipBoard);
            }

            ParcelSnapshot parcel = Map.GetSnapshot(reopening.CommittedParcelId);
            if (!reopening.IsSurgeActive &&
                reopening.SurgesResolved == 0 &&
                parcel.AccessPolicy != ParcelAccessPolicy.Open)
            {
                return new TutorialStepInfo(
                    1,
                    total,
                    $"Prepare {parcel.DisplayName}",
                    "The park has one ranger crew. Shoring up the ground makes a trail safer; replanting gives wildlife breathing room.",
                    "Use the Restoration Map to send the crew, choose a visitor plan, and decide where the next steam surge should flow.",
                    $"GROUND SAFETY {parcel.Stability:0} / 55   HABITAT HEALTH {parcel.Habitat:0} / 30   " +
                    $"VISITORS {FirstReopeningSystem.PolicyName(parcel.AccessPolicy).ToUpperInvariant()}",
                    "OPEN RESTORATION MAP",
                    TutorialActionKind.OpenStewardshipBoard);
            }

            if (reopening.SurgesResolved < ParkTuning.FirstReopeningSurgeCount)
            {
                string phase = reopening.IsSurgeActive
                    ? "ACTIVE"
                    : $"IN {reopening.PhaseSecondsRemaining:0}s";
                string crew = reopening.CrewTask == FieldCrewTaskKind.None
                    ? "CREW IDLE"
                    : $"{FirstReopeningSystem.CrewTaskName(reopening.CrewTask).ToUpperInvariant()} " +
                      $"{reopening.CrewSecondsRemaining:0}s";
                return new TutorialStepInfo(
                    2,
                    total,
                    $"Steam Surge {reopening.CurrentSurgeNumber}: Choose What to Protect",
                    "The diversion can spare one area, but doing so uses park power and sends more heat and strain toward the other.",
                    "Feed the Grid for full power, or protect one area. Finish crew work before the forecast reaches zero; the valve locks when the surge arrives.",
                    $"{phase}   {FirstReopeningSystem.RouteName(reopening.Route).ToUpperInvariant()}   {crew}",
                    "OPEN RESTORATION MAP",
                    TutorialActionKind.OpenStewardshipBoard);
            }

            float openSeconds =
                reopening.OpenOperationTicks * ParkTuning.SimulationStep;
            return new TutorialStepInfo(
                3,
                total,
                $"Prove {parcel.DisplayName} Is Ready",
                "A trail is truly restored only when people can return without undoing the land's recovery.",
                "Clear all waiting repairs, choose Open Trail, and keep the area healthy for 20 seconds.",
                $"GROUND SAFETY {parcel.Stability:0}/55   HABITAT HEALTH {parcel.Habitat:0}/32   " +
                $"WILDLIFE STRESS {parcel.Disturbance:0}/85   OPEN {openSeconds:0}/20s",
                "OPEN RESTORATION MAP",
                TutorialActionKind.OpenStewardshipBoard);
        }

        private TutorialStepInfo GetLivingGeothermalTutorial()
        {
            LivingGeothermalSnapshot operations = LivingGeothermal;
            const int total = 5;
            if (!operations.HasChosenMode)
            {
                return new TutorialStepInfo(
                    0,
                    total,
                    "Choose How Each Geyser Should Breathe",
                    "A brighter flow powers more of the park and welcomes more visitors, but the ground and machinery tire sooner.",
                    "Open Geyser Care. Set one geyser to Run Bright and the other to Gentle Flow or Steady Flow, then compare their 30-second outlooks.",
                    $"BASIN PRESSURE {operations.SourcePressureAdjustmentPerSecond:+0.0;-0.0;0.0}%/s   " +
                    $"PARK INCOME x{operations.TourismMultiplier:0.00}",
                    "OPEN GEYSER CARE",
                    TutorialActionKind.OpenStewardshipBoard);
            }

            if (!operations.HasCompletedInspection)
            {
                return new TutorialStepInfo(
                    1,
                    total,
                    "Read the Geyser Before It Breaks",
                    "Steam heat is easy to see. A field inspection reveals the equipment health and thermal strain hiding beneath it.",
                    "Send the ranger crew to Visitor Ridge or Quiet Meadow. The same crew cannot tend another part of the park until it returns.",
                    operations.CrewTask == DistrictCrewTaskKind.None
                        ? "CREW READY   NO FIELD READING"
                        : $"{LivingGeothermalSystem.CrewTaskDisplayName(operations.CrewTask).ToUpperInvariant()} " +
                          $"{operations.CrewSecondsRemaining:0}s",
                    "OPEN GEYSER CARE",
                    TutorialActionKind.OpenStewardshipBoard);
            }

            if (!operations.HasRespondedToRisk)
            {
                return new TutorialStepInfo(
                    2,
                    total,
                    "Choose Relief or Lasting Care",
                    "Emergency relief drops pressure at once but scars the nearby habitat. Preventive care costs more time and salvage, yet leaves the geyser healthier.",
                    "Use Emergency Relief when danger is immediate, or send the crew for Preventive Care before equipment health falls too far.",
                    $"PRESSURE {Network.Pressure:0}%   UNPAID UPKEEP ${operations.OperatingDebt}",
                    "OPEN GEYSER CARE",
                    TutorialActionKind.OpenStewardshipBoard);
            }

            if (!operations.HasChosenAutomation)
            {
                return new TutorialStepInfo(
                    3,
                    total,
                    "Leave the Rangers a Care Plan",
                    "A care plan lets the ranger team protect safety, visitors, or habitat while you work elsewhere. It reserves one power and follows the priority you choose.",
                    "Choose Safety Watch, Visitor Welcome, or Habitat First. Watch the power reserve and the flows the team selects.",
                    $"CARE PLAN {LivingGeothermalSystem.AutomationDisplayName(operations.AutomationPriority).ToUpperInvariant()}   " +
                    $"POWER COST {operations.AdditionalPowerDemand}",
                    "OPEN GEYSER CARE",
                    TutorialActionKind.OpenStewardshipBoard);
            }

            return new TutorialStepInfo(
                4,
                total,
                "Keep the Basin in Balance",
                "Weather, steam, equipment, wildlife, visitors, crew time, and the park budget now move together.",
                "Find the geyser under the most strain, read its 30-second outlook, and act before damage or unpaid upkeep forces both sources into Gentle Flow.",
                $"NEXT UPKEEP ${operations.NextOperatingCost} IN " +
                $"{operations.NextOperatingCostSeconds:0}s   UNPAID ${operations.OperatingDebt}",
                "OPEN GEYSER CARE",
                TutorialActionKind.OpenStewardshipBoard);
        }

        private TutorialStepInfo GetControlledPublicAccessTutorial()
        {
            ControlledPublicAccessSnapshot access = ControlledPublicAccess;
            const int total = 5;
            if (!access.HasConfiguredPermits)
            {
                return new TutorialStepInfo(
                    0,
                    total,
                    "Give Each Trail Its Own Rhythm",
                    "Open Entry brings funds quickly, Timed Tickets soften crowds, and Quiet Passes leave more room for wildlife. No one plan serves every trail.",
                    "Open Trails & Visitors. Give Visitor Ridge and Quiet Meadow different entry plans, then compare crowding, waiting, scenic appeal, and wildlife stress.",
                    $"RIDGE {ControlledPublicAccessSystem.PermitDisplayName(access.District(ParkContentIds.VisitorRidgeParcel).PermitPlan).ToUpperInvariant()}   " +
                    $"MEADOW {ControlledPublicAccessSystem.PermitDisplayName(access.District(ParkContentIds.QuietMeadowParcel).PermitPlan).ToUpperInvariant()}",
                    "OPEN TRAILS & VISITORS",
                    TutorialActionKind.OpenStewardshipBoard);
            }

            if (!access.HasStaffedAccess)
            {
                return new TutorialStepInfo(
                    1,
                    total,
                    "Send Rangers Where Guests Need Them",
                    "Welcome Lodges and Trail Shelters work best when rangers can guide arrivals, check tickets, and calm a crowded trail.",
                    "Share the team or place one trail first. Ranger care shortens waits and protects guest mood, but reserves one power and adds upkeep.",
                    $"GUEST CARE {ControlledPublicAccessSystem.StaffingDisplayName(access.StaffingPriority).ToUpperInvariant()}   " +
                    $"POWER COST {access.AdditionalPowerDemand}",
                    "OPEN TRAILS & VISITORS",
                    TutorialActionKind.OpenStewardshipBoard);
            }

            if (!access.HasDispatchedShuttle)
            {
                return new TutorialStepInfo(
                    2,
                    total,
                    "Welcome a Shuttle Arrival",
                    "A shuttle can bring a welcome burst of funding, but thin guest care or Open Entry may turn the arrival into a long wait and trampled habitat.",
                    $"Dispatch a ${ParkTuning.PublicAccessShuttleCashCost} shuttle. Watch where the guests gather and whether their spending is worth the crowding.",
                    $"RIDGE CROWDING {access.District(ParkContentIds.VisitorRidgeParcel).RouteLoad:0}%   " +
                    $"MEADOW CROWDING {access.District(ParkContentIds.QuietMeadowParcel).RouteLoad:0}%",
                    "OPEN TRAILS & VISITORS",
                    TutorialActionKind.OpenStewardshipBoard);
            }

            if (!access.HasRecoveredClosure)
            {
                string phase = access.IsEmergencyClosure
                    ? $"EVACUATING {access.ClosureSecondsRemaining:0}s"
                    : access.IsRecovery
                        ? $"REOPENING {access.RecoverySecondsRemaining:0}s"
                        : "READY";
                return new TutorialStepInfo(
                    3,
                    total,
                    "Close the Trails Before Danger Spreads",
                    "An emergency closure clears the overlooks and trails, protecting guests and habitat. The park gives up income and must reopen gently afterward.",
                    "During the shuttle arrival—or when pressure, panic, or trail crowding rises—start an Emergency Closure and let the recovery finish.",
                    $"{phase}   PRESSURE {Network.Pressure:0}%   " +
                    $"PANICKING {_lastSnapshot.PanickingVisitors}",
                    "OPEN TRAILS & VISITORS",
                    TutorialActionKind.OpenStewardshipBoard);
            }

            return new TutorialStepInfo(
                4,
                total,
                "Welcome People Without Losing the Wild",
                "Tourism now funds the restoration every day, but a profitable trail can still exhaust the land if waits, guest care, and wildlife stress are ignored.",
                "Keep unpaid upkeep at zero through the next cycle. Change entry plans or ranger care when a trail crowds, and use Quiet Viewing when wildlife needs space.",
                $"NEXT UPKEEP ${access.NextOperatingCost} IN " +
                $"{access.NextOperatingCostSeconds:0}s   UNPAID ${access.OperatingDebt}",
                "OPEN TRAILS & VISITORS",
                TutorialActionKind.OpenStewardshipBoard);
        }

        private TutorialStepInfo GetRewildingTutorial()
        {
            RewildingSnapshot ecology = Rewilding;
            const int total = 5;
            if (!ecology.HasChosenGoal)
            {
                return new TutorialStepInfo(
                    0,
                    total,
                    "Give Each Species Room to Choose",
                    "Bison need forage, foxes need cover, and elk follow water and open crossings. One kind of healthy land cannot serve every animal equally.",
                    "Open Wildlife & Habitat. Give Visitor Ridge and Quiet Meadow different care goals, then compare what each choice offers wildlife and visitors.",
                    $"SEASON {RewildingSystem.SeasonDisplayName(ecology.Season).ToUpperInvariant()}   " +
                    $"NEXT WILDLIFE CHECK {ecology.NextWildlifeCheckSeconds:0}s",
                    "OPEN WILDLIFE & HABITAT",
                    TutorialActionKind.OpenEcologyManagement);
            }

            if (!ecology.HasSurveyedHabitat)
            {
                return new TutorialStepInfo(
                    1,
                    total,
                    "Read the Signs Before You Intervene",
                    "Tracks, forage, water, shelter, and quiet all tell a different part of the story. A field reading turns those signs into an exact diagnosis.",
                    "Choose an area and send the ranger crew to Read the Signs. The crew is shared with geyser inspections, and the reading costs $20 plus 1 Field Note.",
                    ecology.ActiveProject == RestorationProjectKind.HabitatSurvey
                        ? $"FIELD READING {ecology.ProjectProgress * 100f:0}%   " +
                          $"{ecology.ProjectSecondsRemaining:0}s"
                        : "NO CURRENT FIELD READING",
                    "OPEN WILDLIFE & HABITAT",
                    TutorialActionKind.OpenEcologyManagement);
            }

            if (!ecology.HasCompletedProject)
            {
                return new TutorialStepInfo(
                    2,
                    total,
                    "Begin the Slow Repair",
                    "Damaged habitat does not return with one click. Rangers must work while the trail stays quiet enough for the land to recover.",
                    "Use the field reading to choose native reseeding, springline repair, underbrush recovery, or a quiet corridor. Benefits arrive throughout the crew timer.",
                    ecology.ActiveProject != RestorationProjectKind.None
                        ? $"{RewildingSystem.ProjectDisplayName(ecology.ActiveProject).ToUpperInvariant()} " +
                          $"{ecology.ProjectProgress * 100f:0}%"
                        : $"PROJECTS COMPLETE {ecology.ProjectsCompleted}",
                    "OPEN WILDLIFE & HABITAT",
                    TutorialActionKind.OpenEcologyManagement);
            }

            if (!ecology.HasObservedMigration)
            {
                return new TutorialStepInfo(
                    3,
                    total,
                    "Open a Wild Path",
                    "When one range no longer meets an animal's needs, a connected landscape lets it move instead of simply disappearing.",
                    "Quiet both trails, open a Quiet Corridor, and keep the neighboring area healthier. Watch the next wildlife check for tracks crossing between them.",
                    $"MIGRATIONS {ecology.MigrationsCompleted}   " +
                    $"NEXT CHECK {ecology.NextWildlifeCheckSeconds:0}s",
                    "OPEN WILDLIFE & HABITAT",
                    TutorialActionKind.OpenEcologyManagement);
            }

            return new TutorialStepInfo(
                4,
                total,
                "Keep the Living Park Alive",
                "A successful view can still crowd a range, and a healthy spring can fade with the season. Conservation is now an ongoing promise.",
                "Hold Bison, Red Fox, and Elk at Steady or Growing through two wildlife checks. Change care goals, quiet a trail, or restore the limiting habitat when one begins to decline.",
                BuildRewildingTrendProgress(ecology),
                "OPEN WILDLIFE & HABITAT",
                TutorialActionKind.OpenEcologyManagement);
        }

        private static string BuildRewildingTrendProgress(
            RewildingSnapshot ecology)
        {
            List<string> states = new List<string>();
            for (int i = 0; i < ecology.Species.Count; i++)
            {
                WildlifeSpeciesSnapshot species = ecology.Species[i];
                string arrow = species.TrendBand == WildlifeTrendBand.Growing
                    ? "UP"
                    : species.TrendBand == WildlifeTrendBand.Declining
                        ? "DOWN"
                        : "STEADY";
                states.Add(
                    $"{species.DisplayName.ToUpperInvariant()} {arrow}");
            }

            return states.Count == 0
                ? "WAITING FOR THE FIRST WILDLIFE CHECK"
                : string.Join("   ", states);
        }

        public bool HasResearch(ResearchUpgrade upgrade)
        {
            return (Research & upgrade) == upgrade;
        }

        public bool CanBuild(BuildKind kind, GridCoord cell, out string reason)
        {
            if (FirstMeadow.IsActive)
            {
                reason =
                    "Restore the First Meadow before opening the construction yard.";
                return false;
            }

            if (!IsBuildUnlocked(kind, out reason))
            {
                return false;
            }

            if (kind == BuildKind.ParkRoad ||
                kind == BuildKind.RangerTrail)
            {
                reason =
                    "Lay roads and ranger trails directly across Yellowstone land.";
                return false;
            }

            int availableCash = HasStarterOverlookGrant(kind)
                ? Mathf.Max(Cash, ParkTuning.Cost(kind))
                : Cash;
            return ParkPlacementValidator.CanPlace(
                Scenario,
                Network,
                kind,
                cell,
                availableCash,
                Scrap,
                out reason);
        }

        public bool CanBuildOnWorldTile(
            BuildKind kind,
            YellowstoneHexCoordinate coordinate,
            out string reason)
        {
            if (FirstMeadow.IsActive)
            {
                reason =
                    "Restore Buffalo Plains before opening the construction yard.";
                return false;
            }

            if (!IsBuildUnlocked(kind, out reason))
            {
                return false;
            }

            if (!YellowstoneContinuousMap.TryGetTile(
                    coordinate,
                    out YellowstoneWorldTile worldTile) ||
                worldTile.Biome == YellowstoneTileBiome.Lake)
            {
                reason = "Choose solid land inside Yellowstone.";
                return false;
            }

            YellowstoneHexCoordinate sourceCoordinate =
                YellowstoneContinuousMap.NearestTile(
                    new Vector2(
                        Network.SourceCell.X * ParkTuning.GridSize,
                        Network.SourceCell.Z * ParkTuning.GridSize)).Coordinate;
            if (coordinate.Equals(sourceCoordinate))
            {
                reason = "The geyser itself already defines this land.";
                return false;
            }

            if (_livingYellowstone.OpenPlanningEnabled &&
                coordinate.Equals(
                    LivingYellowstoneSystem.VisitorEntrance))
            {
                reason =
                    "South Gate already welcomes every road and trail into the park.";
                return false;
            }

            bool hasParkState = _livingYellowstone.TryGetParkTile(
                coordinate,
                out LivingYellowstoneTileSnapshot parkTile);
            bool isVisitorWay =
                kind == BuildKind.ParkRoad ||
                kind == BuildKind.RangerTrail;
            if (isVisitorWay &&
                !_livingYellowstone.CanExtendVisitorWay(
                    kind,
                    coordinate,
                    Network.Structures,
                    out reason))
            {
                return false;
            }

            bool openingRange =
                YellowstoneContinuousMap.HexDistance(
                    coordinate,
                    sourceCoordinate) <= 2;
            bool hasBuiltAccess =
                _livingYellowstone.HasVisitorAccessAtOrBeside(
                    coordinate,
                    Network.Structures);
            if (!isVisitorWay &&
                _livingYellowstone.OpenPlanningEnabled &&
                !openingRange &&
                !hasBuiltAccess)
            {
                reason =
                    "Extend a connected park road or ranger trail to reach this ground.";
                return false;
            }

            if (!isVisitorWay &&
                !_livingYellowstone.OpenPlanningEnabled &&
                !openingRange &&
                (!hasParkState || !parkTile.IsManaged))
            {
                reason =
                    "Rangers have not reopened this ground for field work yet.";
                return false;
            }

            if (kind == BuildKind.Pipe)
            {
                if (Network.FindBuriedAtWorldTile(coordinate) != null)
                {
                    reason = "A buried Steamline already crosses this land.";
                    return false;
                }
            }
            else
            {
                if (Network.FindSurfaceAtWorldTile(coordinate) != null)
                {
                    reason = "This land already has a primary use.";
                    return false;
                }

                if (hasParkState &&
                    (parkTile.WorkActive ||
                     parkTile.Project != YellowstoneSiteProject.None))
                {
                    reason = parkTile.WorkActive
                        ? "The ranger crew is already changing this ground."
                        : "This ground is already dedicated to habitat or a field site.";
                    return false;
                }
            }

            if (kind == BuildKind.ViewingPlatform)
            {
                Vector2 sourceWorld = new Vector2(
                    Network.SourceCell.X * ParkTuning.GridSize,
                    Network.SourceCell.Z * ParkTuning.GridSize);
                if ((worldTile.WorldCenter - sourceWorld).sqrMagnitude <
                    ParkTuning.BlastRadiusWorld *
                    ParkTuning.BlastRadiusWorld)
                {
                    reason =
                        "Scenic Overlooks must stay outside the geyser safety ring.";
                    return false;
                }
            }

            int availableCash = HasStarterOverlookGrant(kind)
                ? Mathf.Max(Cash, ParkTuning.Cost(kind))
                : Cash;
            int cashCost = ParkTuning.Cost(kind);
            if (availableCash < cashCost)
            {
                reason = $"Need ${cashCost}; only ${availableCash} remains.";
                return false;
            }

            int scrapCost = ParkTuning.ScrapCost(kind);
            if (Scrap < scrapCost)
            {
                reason = $"Need {scrapCost} Salvage; only {Scrap} remains.";
                return false;
            }

            reason = string.Empty;
            return true;
        }

        public string WorldPlacementForecast(
            BuildKind kind,
            YellowstoneHexCoordinate coordinate)
        {
            if (!YellowstoneContinuousMap.TryGetTile(
                    coordinate,
                    out YellowstoneWorldTile worldTile))
            {
                return string.Empty;
            }

            bool hasParkReading =
                _livingYellowstone.TryGetParkTile(
                    coordinate,
                    out LivingYellowstoneTileSnapshot parkTile);
            float pollution = hasParkReading
                ? parkTile.Pollution
                : 0f;
            string siteName = hasParkReading
                ? parkTile.DisplayName
                : string.Empty;

            string landName = string.IsNullOrWhiteSpace(siteName)
                ? $"{worldTile.Biome} ground"
                : siteName;
            string habitat = hasParkReading
                ? $"  •  {parkTile.BestHabitat} habitat " +
                  $"{parkTile.HabitatPotential:0}%"
                : string.Empty;
            string geothermal =
                $"  •  geothermal " +
                YellowstoneContinuousMap.GeothermalReading(
                    YellowstoneContinuousMap.GeothermalPotential(
                        worldTile));
            if (kind == BuildKind.Pipe)
            {
                return
                    $"{landName}  •  buried route; surface remains free" +
                    $"{habitat}{geothermal}  •  pollution {pollution:0}";
            }

            if (kind == BuildKind.ParkRoad)
            {
                return
                    $"{landName}  •  3 traffic capacity  •  " +
                    $"high visitor volume, rising roadside pollution" +
                    habitat;
            }

            if (kind == BuildKind.RangerTrail)
            {
                return
                    $"{landName}  •  2 walking capacity  •  " +
                    $"guided access with a lighter footprint" +
                    habitat;
            }

            if (kind == BuildKind.PowerHub &&
                hasParkReading &&
                parkTile.CanSourceGeothermalPower)
            {
                return
                    $"{landName}  •  viable geyser field: this hub can " +
                    $"start a local underground Steamline network" +
                    $"{habitat}{geothermal}";
            }

            return
                $"{landName}  •  claims this land's surface use" +
                $"{habitat}{geothermal}  •  pollution {pollution:0}";
        }

        public bool IsBuildUnlocked(BuildKind kind, out string reason)
        {
            switch (kind)
            {
                case BuildKind.RangerStation:
                    if (PerfectViews < ParkTuning.RangerStationUnlockViews)
                    {
                        reason =
                            $"Ranger Outpost unlocks after " +
                            $"{ParkTuning.RangerStationUnlockViews} Perfect Views (Bison).";
                        return false;
                    }

                    break;
                case BuildKind.FoxFlute:
                    if (!HasResearch(ResearchUpgrade.FoxCalibration))
                    {
                        reason = "Complete the Foxcall Study in the Field Journal.";
                        return false;
                    }

                    break;
                case BuildKind.BloomVent:
                    if (!HasResearch(ResearchUpgrade.HabitatScience))
                    {
                        reason = "Complete the Living Soil Study in the Field Journal.";
                        return false;
                    }

                    break;
                case BuildKind.VisitorCenter:
                case BuildKind.RestShelter:
                case BuildKind.SiphonTank:
                    if (!BasinCertified)
                    {
                        reason = "Complete Basin Certification first.";
                        return false;
                    }

                    break;
                case BuildKind.ApexReservoir:
                    if (ElkViews <= 0 || Prestige < 100)
                    {
                        reason = "Document elk and reach 100 Park Renown to unlock the Apex.";
                        return false;
                    }

                    break;
            }

            reason = string.Empty;
            return true;
        }

        public bool TryStartFirstMeadowProject(
            FirstMeadowProjectKind project,
            out string reason)
        {
            if (!_firstMeadow.TryStartProject(
                    project,
                    SimulationTick,
                    out reason))
            {
                return false;
            }

            Raise(
                ParkEventKind.FirstMeadowProjectStarted,
                $"{FirstMeadowSystem.ProjectName(project)}: the field crew is on its way.");
            return true;
        }

        public bool TryCommitLivingYellowstone(
            YellowstoneExpansionDirection direction,
            out string reason)
        {
            if (!_livingYellowstone.TryCommit(
                    direction,
                    FirstMeadow.Complete,
                    out reason))
            {
                return false;
            }

            Raise(
                ParkEventKind.LivingYellowstoneOpened,
                $"{LivingYellowstoneSystem.DirectionDisplayName(direction)} chosen. The ranger crew can now heal and connect this range.");
            return true;
        }

        public bool TryStartLivingYellowstoneWork(
            YellowstoneHexCoordinate coordinate,
            YellowstoneSiteWorkKind work,
            out string reason)
        {
            StructureState surface =
                Network.FindSurfaceAtWorldTile(coordinate);
            if (surface != null)
            {
                reason =
                    $"Remove {ParkTuning.DisplayName(surface.Kind)} before " +
                    "dedicating this ground to ranger field work.";
                return false;
            }

            bool sharedCrewAvailable =
                FirstReopening.CrewTask == FieldCrewTaskKind.None &&
                !_livingGeothermal.IsCrewBusy &&
                !_rewilding.IsCrewBusy;
            if (!_livingYellowstone.TryStartWork(
                    coordinate,
                    work,
                    FirstMeadow.Complete,
                    sharedCrewAvailable,
                    SimulationTick,
                    out reason))
            {
                return false;
            }

            LivingYellowstoneTileSnapshot tile =
                LivingYellowstone.Tile(coordinate);
            Raise(
                ParkEventKind.LivingYellowstoneWorkStarted,
                $"{LivingYellowstoneSystem.WorkDisplayName(work)} begun at {tile.DisplayName}. The land will change as the crew works.");
            return true;
        }

        public bool TrySurveyCanyonCountry(out string reason)
        {
            if (!_livingYellowstone.TrySurveyCanyonCountry(
                    FirstMeadow.Complete,
                    out reason))
            {
                return false;
            }

            Raise(
                ParkEventKind.LivingYellowstoneRegionSurveyed,
                "Canyon Country is on the Restoration Map. The old damage is visible now; choose how the park should enter it.");
            return true;
        }

        public bool TryCommitRegionalApproach(
            YellowstoneRegionalApproach approach,
            out string reason)
        {
            if (!_livingYellowstone.TryCommitRegionalApproach(
                    approach,
                    FirstMeadow.Complete,
                    out reason))
            {
                return false;
            }

            Raise(
                ParkEventKind.LivingYellowstoneRegionalApproachChosen,
                $"{ConnectedRegionCatalog.DisplayName(approach)} chosen. Heal each named land, then carry the ranger trail into Canyon Country.");
            return true;
        }

        public bool TrySetLivingYellowstoneAccess(
            YellowstoneCorridorAccess access,
            out string reason)
        {
            if (!_livingYellowstone.TrySetAccess(
                    access,
                    FirstMeadow.Complete,
                    out reason))
            {
                return false;
            }

            Raise(
                ParkEventKind.LivingYellowstoneAccessChanged,
                $"The open range is now {LivingYellowstoneSystem.AccessDisplayName(access).ToLowerInvariant()}.");
            return true;
        }

        public bool TryBuild(
            BuildKind kind,
            GridCoord cell,
            int rotationQuarterTurns,
            out StructureState structure,
            out string reason)
        {
            structure = null;
            if (!CanBuild(kind, cell, out reason))
            {
                return false;
            }

            bool starterGrant = HasStarterOverlookGrant(kind);
            int cost = starterGrant ? 0 : ParkTuning.Cost(kind);
            int scrapCost = ParkTuning.ScrapCost(kind);
            if (!Network.TryPlace(kind, cell, rotationQuarterTurns, out structure, out reason))
            {
                return false;
            }

            if (!_economy.TrySpend(
                    new ParkResourceCost(cost, scrap: scrapCost),
                    EconomyReason.Construction,
                    ParkContentIds.BuildId(kind),
                    out reason))
            {
                Network.TryRemove(structure.Id, out _);
                structure = null;
                return false;
            }

            Raise(
                ParkEventKind.StructurePlaced,
                starterGrant
                    ? "Randy used the reopening grant for your first Scenic Overlook. No cash spent."
                    : scrapCost > 0
                    ? $"Built {ParkTuning.DisplayName(kind)} for ${cost} and {scrapCost} Salvage."
                    : $"Built {ParkTuning.DisplayName(kind)} for ${cost}.",
                structure.Id,
                -cost);
            RefreshResearchConfiguration();
            UpdatePowerState(0f);
            AdvanceObjectives();
            CheckRatingChange();
            return true;
        }

        public bool TryBuildOnWorldTile(
            BuildKind kind,
            YellowstoneHexCoordinate coordinate,
            int rotationQuarterTurns,
            out StructureState structure,
            out string reason)
        {
            structure = null;
            if (!CanBuildOnWorldTile(kind, coordinate, out reason))
            {
                return false;
            }

            bool starterGrant = HasStarterOverlookGrant(kind);
            int cost = starterGrant ? 0 : ParkTuning.Cost(kind);
            int scrapCost = ParkTuning.ScrapCost(kind);
            if (!Network.TryPlaceOnWorldTile(
                    kind,
                    coordinate,
                    rotationQuarterTurns,
                    out structure,
                    out reason))
            {
                return false;
            }

            if (!_economy.TrySpend(
                    new ParkResourceCost(cost, scrap: scrapCost),
                    EconomyReason.Construction,
                    ParkContentIds.BuildId(kind),
                    out reason))
            {
                Network.TryRemove(structure.Id, out _);
                structure = null;
                return false;
            }

            Raise(
                ParkEventKind.StructurePlaced,
                starterGrant
                    ? "Randy used the reopening grant for your first Scenic Overlook. No cash spent."
                    : scrapCost > 0
                        ? $"Built {ParkTuning.DisplayName(kind)} for ${cost} and {scrapCost} Salvage."
                        : $"Built {ParkTuning.DisplayName(kind)} for ${cost}.",
                structure.Id,
                -cost);
            RefreshResearchConfiguration();
            UpdatePowerState(0f);
            AdvanceObjectives();
            CheckRatingChange();
            return true;
        }

        public bool TryInteract(int structureId, out string reason)
        {
            StructureState structure = Network.Find(structureId);
            if (structure == null)
            {
                reason = "That structure no longer exists.";
                return false;
            }

            switch (structure.Kind)
            {
                case BuildKind.ManualVent:
                    if (!Network.TryManualVent(structureId, out reason))
                    {
                        return false;
                    }

                    ManualVents++;
                    Raise(
                        ParkEventKind.ManualVent,
                        $"Pressure vented to {Network.Pressure:0}%.",
                        structureId);
                    AdvanceObjectives();
                    return true;

                case BuildKind.BisonWhistle:
                case BuildKind.FoxFlute:
                    if (!Network.TryToggleLure(
                            structureId,
                            structure.Kind,
                            out bool active,
                            out reason))
                    {
                        return false;
                    }

                    Raise(
                        ParkEventKind.WhistleChanged,
                        active
                            ? $"{ParkTuning.DisplayName(structure.Kind)} is resonating."
                            : $"{ParkTuning.DisplayName(structure.Kind)} switched off.",
                        structureId);
                    AdvanceObjectives();
                    return true;

                case BuildKind.SiphonTank:
                    return TryTransferSiphon(structure, out reason);

                case BuildKind.ViewingPlatform:
                    if (!structure.IsFunctional)
                    {
                        reason = "Repair the Scenic Overlook before changing viewing limits.";
                        return false;
                    }

                    structure.QuietViewing = !structure.QuietViewing;
                    reason = string.Empty;
                    Raise(
                        ParkEventKind.PlatformModeChanged,
                        structure.QuietViewing
                            ? "QUIET VIEWING: deck admission capped at four for Red Fox photography."
                            : $"OPEN VIEWING: deck admission raised to {ParkTuning.OpenPlatformVisitorLimit}.",
                        structure.Id);
                    return true;

                default:
                    reason = "This structure has no direct action.";
                    return false;
            }
        }

        public bool TryPurchaseResearch(ResearchUpgrade upgrade, out string reason)
        {
            if (!BasinCertified)
            {
                reason = "Complete Basin Certification to open the Field Journal.";
                return false;
            }

            if (upgrade == ResearchUpgrade.None ||
                !Enum.IsDefined(typeof(ResearchUpgrade), upgrade) ||
                HasResearch(upgrade))
            {
                reason = HasResearch(upgrade)
                    ? "That research is already complete."
                    : "Select a valid research project.";
                return false;
            }

            if (upgrade == ResearchUpgrade.HabitatScience &&
                !HasResearch(ResearchUpgrade.FoxCalibration))
            {
                reason = "Complete the Foxcall Study first.";
                return false;
            }

            if (upgrade == ResearchUpgrade.FieldOptics && FoxViews <= 0)
            {
                reason = "Document a Red Fox before developing Field Optics.";
                return false;
            }

            int sparkCost = ParkTuning.SparkCost(upgrade);
            int scrapCost = ParkTuning.ResearchScrapCost(upgrade);
            if (Conservation < sparkCost || Scrap < scrapCost)
            {
                reason =
                    $"Need {sparkCost} Conservation Credits and {scrapCost} Salvage; " +
                    $"you have {Conservation} Conservation Credits and {Scrap} Salvage.";
                return false;
            }

            if (!_economy.TrySpend(
                    new ParkResourceCost(0, sparkCost, scrapCost),
                    EconomyReason.Research,
                    upgrade.ToString(),
                    out reason))
            {
                return false;
            }

            Research |= upgrade;
            RefreshResearchConfiguration();
            reason = string.Empty;
            Raise(
                ParkEventKind.ResearchPurchased,
                $"Research complete: {ParkTuning.ResearchName(upgrade)}.");
            AdvanceObjectives();
            CheckRatingChange();
            return true;
        }

        public bool TryRepair(int structureId, out string reason)
        {
            StructureState structure = Network.Find(structureId);
            if (structure == null)
            {
                reason = "That structure no longer exists.";
                return false;
            }

            if (structure.Condition >= 99.99f)
            {
                reason = "That structure is already at full condition.";
                return false;
            }

            int cost = Mathf.Max(
                1,
                Mathf.CeilToInt(ParkTuning.Cost(structure.Kind) * 0.25f));
            if (Cash < cost)
            {
                reason = $"Repairs cost ${cost}; only ${Cash} is available.";
                return false;
            }

            if (!Network.TryRepair(structureId, out _))
            {
                reason = "Repair failed.";
                return false;
            }

            if (!_economy.TrySpend(
                    new ParkResourceCost(cost),
                    EconomyReason.Repair,
                    $"structure:{structureId}",
                    out reason))
            {
                return false;
            }

            UpdatePowerState(0f);
            reason = string.Empty;
            Raise(
                ParkEventKind.StructureRepaired,
                $"Repaired {ParkTuning.DisplayName(structure.Kind)} for ${cost}.",
                structureId,
                -cost);
            AdvanceObjectives();
            return true;
        }

        public bool TryDemolish(int structureId, out string reason)
        {
            StructureState existing = Network.Find(structureId);
            float missingCondition = existing == null ? 0f : 100f - existing.Condition;
            if (!Network.TryRemove(structureId, out StructureState removed))
            {
                reason = "That structure no longer exists.";
                return false;
            }

            int refund = Mathf.FloorToInt(ParkTuning.Cost(removed.Kind) * 0.5f);
            int recoveredScrap = missingCondition >= 30f
                ? Mathf.Clamp(Mathf.FloorToInt(missingCondition / 25f), 1, 3)
                : 0;
            _economy.Credit(
                ParkResourceKind.Cash,
                refund,
                EconomyReason.DemolitionRefund,
                ParkContentIds.BuildId(removed.Kind));
            _economy.Credit(
                ParkResourceKind.VoxelScrap,
                recoveredScrap,
                EconomyReason.Salvage,
                ParkContentIds.BuildId(removed.Kind));
            UpdatePowerState(0f);
            reason = string.Empty;
            Raise(
                ParkEventKind.StructureRemoved,
                recoveredScrap > 0
                    ? $"Removed {ParkTuning.DisplayName(removed.Kind)}. " +
                      $"Recovered ${refund} and {recoveredScrap} Salvage."
                    : $"Removed {ParkTuning.DisplayName(removed.Kind)}. Recovered ${refund}.",
                structureId,
                refund);
            return true;
        }

        public bool TryCommitReopening(string parcelId, out string reason)
        {
            if (!_firstReopening.TryCommitParcel(
                    parcelId,
                    SimulationTick,
                    out reason))
            {
                return false;
            }

            ParcelSnapshot parcel = Map.GetSnapshot(parcelId);
            Raise(
                ParkEventKind.ReopeningStarted,
                $"FIRST RESTORATION: {parcel.DisplayName} will be brought back first.");
            return true;
        }

        public bool TrySetParcelPolicy(
            string parcelId,
            ParcelAccessPolicy policy,
            out string reason)
        {
            if (!_firstReopening.TrySetAccessPolicy(
                    parcelId,
                    policy,
                    SimulationTick,
                    out reason))
            {
                return false;
            }

            ParcelSnapshot parcel = Map.GetSnapshot(parcelId);
            Raise(
                ParkEventKind.ParcelPolicyChanged,
                $"{parcel.DisplayName}: {FirstReopeningSystem.PolicyName(policy).ToUpperInvariant()}.");
            return true;
        }

        public bool TryAssignFieldCrew(
            FieldCrewTaskKind task,
            string parcelId,
            out string reason)
        {
            if (_livingYellowstone.IsCrewBusy)
            {
                reason =
                    "The ranger crew is already working in the open range.";
                return false;
            }

            if (_rewilding.IsCrewBusy)
            {
                reason =
                    "The ranger crew is already restoring wildlife habitat.";
                return false;
            }

            if (_livingGeothermal.IsCrewBusy)
            {
                reason =
                    "The ranger crew is already caring for a geyser.";
                return false;
            }

            if (!_firstReopening.TryAssignCrew(
                    task,
                    parcelId,
                    SimulationTick,
                    out reason))
            {
                return false;
            }

            ParcelSnapshot parcel = Map.GetSnapshot(parcelId);
            Raise(
                ParkEventKind.FieldCrewAssigned,
                $"Ranger crew sent to {parcel.DisplayName}: {FirstReopeningSystem.CrewTaskName(task)}.");
            return true;
        }

        public bool TrySetDistrictMode(
            string parcelId,
            DistrictOperatingMode mode,
            out string reason)
        {
            if (!_livingGeothermal.TrySetMode(
                    parcelId,
                    mode,
                    SimulationTick,
                    out reason))
            {
                return false;
            }

            UpdatePowerState(0f);
            Raise(
                ParkEventKind.DistrictModeChanged,
                $"{Map.GetSnapshot(parcelId).DisplayName}: " +
                $"{LivingGeothermalSystem.ModeDisplayName(mode).ToUpperInvariant()}.");
            return true;
        }

        public bool TrySetGeothermalAutomation(
            GeothermalAutomationPriority priority,
            out string reason)
        {
            if (!_livingGeothermal.TrySetAutomationPriority(
                    priority,
                    SimulationTick,
                    out reason))
            {
                return false;
            }

            UpdatePowerState(0f);
            Raise(
                ParkEventKind.GeothermalAutomationChanged,
                $"RANGER CARE PLAN: " +
                $"{LivingGeothermalSystem.AutomationDisplayName(priority).ToUpperInvariant()}.");
            return true;
        }

        public bool TryAssignGeothermalCrew(
            DistrictCrewTaskKind task,
            string parcelId,
            out string reason)
        {
            if (_livingYellowstone.IsCrewBusy)
            {
                reason =
                    "The ranger crew is already working in the open range.";
                return false;
            }

            if (_rewilding.IsCrewBusy)
            {
                reason =
                    "The ranger crew is already restoring wildlife habitat.";
                return false;
            }

            if (FirstReopening.CrewTask != FieldCrewTaskKind.None)
            {
                reason =
                    "The ranger crew is still restoring the first trail.";
                return false;
            }

            if (!_livingGeothermal.TryAssignCrew(
                    task,
                    parcelId,
                    SimulationTick,
                    out reason))
            {
                return false;
            }

            Raise(
                ParkEventKind.GeothermalCrewAssigned,
                $"Ranger crew sent to {Map.GetSnapshot(parcelId).DisplayName}: " +
                $"{LivingGeothermalSystem.CrewTaskDisplayName(task)}.");
            return true;
        }

        public bool TryEmergencyRelief(string parcelId, out string reason)
        {
            if (!_livingGeothermal.TryEmergencyRelief(
                    parcelId,
                    SimulationTick,
                    out reason))
            {
                return false;
            }

            UpdatePowerState(0f);
            Raise(
                ParkEventKind.EmergencyReliefUsed,
                $"{Map.GetSnapshot(parcelId).DisplayName} emergency relief opened: " +
                $"-{ParkTuning.GeothermalReliefPressure:0}% global pressure, local ecological damage.");
            return true;
        }

        public bool TryPayGeothermalDebt(out string reason)
        {
            int debt = LivingGeothermal.OperatingDebt;
            if (!_livingGeothermal.TryPayOperatingDebt(out reason))
            {
                return false;
            }

            Raise(
                ParkEventKind.GeothermalDebtPaid,
                $"Geyser upkeep paid: ${debt}. You can shape each source's flow again.");
            return true;
        }

        public bool TrySetAccessPermitPlan(
            string parcelId,
            AccessPermitPlan plan,
            out string reason)
        {
            if (!_controlledPublicAccess.TrySetPermitPlan(
                    parcelId,
                    plan,
                    SimulationTick,
                    out reason))
            {
                return false;
            }

            Raise(
                ParkEventKind.AccessPermitPlanChanged,
                $"{Map.GetSnapshot(parcelId).DisplayName}: " +
                $"{ControlledPublicAccessSystem.PermitDisplayName(plan).ToUpperInvariant()}.");
            return true;
        }

        public bool TrySetAccessStaffing(
            AccessStaffingPriority priority,
            out string reason)
        {
            if (!_controlledPublicAccess.TrySetStaffingPriority(
                    priority,
                    SimulationTick,
                    out reason))
            {
                return false;
            }

            UpdatePowerState(0f);
            Raise(
                ParkEventKind.AccessStaffingChanged,
                $"RANGER GUEST CARE: " +
                $"{ControlledPublicAccessSystem.StaffingDisplayName(priority).ToUpperInvariant()}.");
            return true;
        }

        public bool TryDispatchAccessShuttle(out string reason)
        {
            if (!_controlledPublicAccess.TryDispatchShuttle(
                    SimulationTick,
                    out reason))
            {
                return false;
            }

            Raise(
                ParkEventKind.ShuttleWaveDispatched,
                $"SHUTTLE ARRIVAL: {ParkTuning.PublicAccessShuttleVisitors} guests are on the way. " +
                "Watch trail crowding, waiting, guest care, and wildlife stress.");
            return true;
        }

        public bool TryStartEmergencyClosure(out string reason)
        {
            if (!_controlledPublicAccess.TryEmergencyClosure(
                    SimulationTick,
                    Network.Pressure,
                    _lastSnapshot.PanickingVisitors,
                    out reason))
            {
                return false;
            }

            Raise(
                ParkEventKind.EmergencyClosureStarted,
                "EMERGENCY CLOSURE: admissions stopped and active routes are evacuating. Revenue pauses until staged reopening completes.");
            return true;
        }

        public bool TryPayPublicAccessDebt(out string reason)
        {
            int debt = ControlledPublicAccess.OperatingDebt;
            if (!_controlledPublicAccess.TryPayOperatingDebt(out reason))
            {
                return false;
            }

            Raise(
                ParkEventKind.PublicAccessDebtPaid,
                $"Trail upkeep paid: ${debt}. Entry plans and ranger guest care are available again.");
            return true;
        }

        public bool TrySetHabitatStewardshipGoal(
            string parcelId,
            HabitatStewardshipGoal goal,
            out string reason)
        {
            if (!_rewilding.TrySetGoal(
                    parcelId,
                    goal,
                    SimulationTick,
                    out reason))
            {
                return false;
            }

            Raise(
                ParkEventKind.HabitatGoalChanged,
                $"{Map.GetSnapshot(parcelId).DisplayName}: " +
                $"{RewildingSystem.GoalDisplayName(goal).ToUpperInvariant()}.");
            return true;
        }

        public bool TryStartRestorationProject(
            RestorationProjectKind project,
            string parcelId,
            out string reason)
        {
            bool sharedCrewAvailable =
                FirstReopening.CrewTask == FieldCrewTaskKind.None &&
                !_livingGeothermal.IsCrewBusy &&
                !_livingYellowstone.IsCrewBusy;
            if (!_rewilding.TryStartProject(
                    project,
                    parcelId,
                    SimulationTick,
                    ControlledPublicAccess,
                    sharedCrewAvailable,
                    Research,
                    out reason))
            {
                return false;
            }

            Raise(
                ParkEventKind.RestorationProjectStarted,
                $"{RewildingSystem.ProjectDisplayName(project)} begun in " +
                $"{Map.GetSnapshot(parcelId).DisplayName}. The ranger crew is now in the field.");
            return true;
        }

        public bool TrySetHerdCarePlan(
            HerdCarePlan plan,
            out string reason)
        {
            if (!_animalLives.TrySetCarePlan(
                    plan,
                    SimulationTick,
                    out reason))
            {
                return false;
            }

            Raise(
                ParkEventKind.HerdCarePlanChanged,
                $"{AnimalLivesSystem.CarePlanName(plan)} now guides the Cottonwood Herd. {AnimalLivesSystem.CarePlanTradeoff(plan)}");
            return true;
        }

        public bool TryTreatAnimal(
            string animalId,
            out string reason)
        {
            if (!_animalLives.TryTreatAnimal(
                    animalId,
                    SimulationTick,
                    out reason))
            {
                return false;
            }

            AnimalLifeSnapshot animal = AnimalLives.Animal(animalId);
            Raise(
                ParkEventKind.AnimalTreated,
                $"Rangers checked {animal.GivenName}. Condition: {AnimalLivesSystem.HealthName(animal.Health)} ({animal.Health:0}/100).");
            return true;
        }

        public bool TryBeginFamilyWatch(out string reason)
        {
            if (!_animalLives.TryBeginFamilyWatch(
                    SimulationTick,
                    out string motherId,
                    out string fatherId,
                    out reason))
            {
                return false;
            }

            AnimalLivesSnapshot lives = AnimalLives;
            Raise(
                ParkEventKind.BreedingWatchStarted,
                $"A quiet family watch has begun for {lives.NameFor(motherId)} and {lives.NameFor(fatherId)}. Rangers will protect the ground without crowding it.");
            return true;
        }

        public bool TrySetSurgeRoute(SurgeRoute route, out string reason)
        {
            if (!_firstReopening.TrySetSurgeRoute(
                    route,
                    SimulationTick,
                    out reason))
            {
                return false;
            }

            UpdatePowerState(0f);
            Raise(
                ParkEventKind.SurgeResponseChanged,
                $"Steam diversion: {FirstReopeningSystem.RouteName(route)}.");
            return true;
        }

        public void Tick(
            float deltaTime,
            int calmVisitorsAtPlatform,
            bool bisonInScenicZone)
        {
            Tick(
                deltaTime,
                new ParkWorldSnapshot(
                    calmVisitorsAtPlatform,
                    60f,
                    20f,
                    0,
                    bisonInScenicZone,
                    false,
                    false));
        }

        public void Tick(float deltaTime, ParkWorldSnapshot snapshot)
        {
            if (deltaTime <= 0f)
            {
                return;
            }

            _lastSnapshot = snapshot;
            _deterministicState.Advance(deltaTime);
            ElapsedSeconds += deltaTime;
            VisitorSatisfaction = Mathf.Clamp(snapshot.VisitorSatisfaction, 0f, 100f);
            AverageVisitorBoredom = Mathf.Clamp(snapshot.AverageBoredom, 0f, 100f);
            _perfectViewCooldown = Mathf.Max(0f, _perfectViewCooldown - deltaTime);

            if (FirstMeadow.IsActive)
            {
                FirstMeadowTickResult meadowResult =
                    _firstMeadow.Tick(SimulationTick);
                if (meadowResult.ProjectCompleted)
                {
                    Raise(
                        ParkEventKind.FirstMeadowProjectCompleted,
                        $"{FirstMeadowSystem.ProjectName(meadowResult.CompletedProject)} is complete. The land answers immediately.");
                }

                if (meadowResult.HerdChanged)
                {
                    if (meadowResult.HerdSize >= 5)
                    {
                        _economy.Credit(
                            ParkResourceKind.ConservationSparks,
                            2,
                            EconomyReason.EcologyRestoration,
                            ParkContentIds.FirstMeadowProgram);
                    }

                    Raise(
                        ParkEventKind.FirstMeadowHerdReturned,
                        meadowResult.HerdSize >= 5
                            ? "Juniper leads the Cottonwood Herd into Buffalo Plains: Sage, Willow, Flint, and Pebble follow. +2 Conservation Credits."
                            : "Juniper and Sage step into Buffalo Plains to test the recovering ground.");
                }

                if (meadowResult.MeadowComplete)
                {
                    _economy.Credit(
                        ParkResourceKind.Cash,
                        125,
                        EconomyReason.EcologyRestoration,
                        ParkContentIds.FirstMeadowProgram);
                    _economy.Credit(
                        ParkResourceKind.ConservationSparks,
                        1,
                        EconomyReason.EcologyRestoration,
                        ParkContentIds.FirstMeadowProgram);
                    Raise(
                        ParkEventKind.FirstMeadowRestored,
                        "Buffalo Plains breathes again. The screened path opens carefully. +$125 restoration grant, +1 Conservation Credit.");
                }

                FirstMeadowSnapshot meadow = FirstMeadow;
                HandleAnimalLivesTick(
                    _animalLives.Tick(
                        SimulationTick,
                        meadow,
                        48f + meadow.LandProjectsCompleted * 11f,
                        0f,
                        meadow.TrailProgress >= 1f ? 24f : 10f,
                        eruption: false));

                return;
            }

            bool bisonWasInCanyon =
                LivingYellowstone.BisonReachedCanyonCountry;
            LivingYellowstoneTickResult livingResult =
                _livingYellowstone.Tick(
                    deltaTime,
                    SimulationTick,
                    FirstMeadow.Complete,
                    Network.Structures);
            if (livingResult.WorkCompleted)
            {
                LivingYellowstoneTileSnapshot tile =
                    LivingYellowstone.Tile(
                        livingResult.CompletedCoordinate);
                Raise(
                    ParkEventKind.LivingYellowstoneWorkCompleted,
                    $"{LivingYellowstoneSystem.WorkDisplayName(livingResult.CompletedWork)} complete at {tile.DisplayName}. The map and wildlife now read this ground differently.");
            }

            if (livingResult.Income > 0)
            {
                Raise(
                    ParkEventKind.LivingYellowstoneIncome,
                    $"The open range welcomed a careful wave of guests: +${livingResult.Income}.",
                    amount: livingResult.Income);
            }

            if (livingResult.WildlifeMoved)
            {
                Raise(
                    ParkEventKind.LivingYellowstoneWildlifeMoved,
                    livingResult.WildlifeMessage);
            }

            if (livingResult.SiteDamaged)
            {
                Raise(
                    ParkEventKind.LivingYellowstoneSiteDamaged,
                    livingResult.DamageMessage);
            }

            if (!bisonWasInCanyon &&
                LivingYellowstone.BisonReachedCanyonCountry)
            {
                Raise(
                    ParkEventKind.LivingYellowstoneHerdCrossedRegion,
                    "Juniper has led the Cottonwood Herd into Canyon Country. The passage is living ground now.");
            }

            RefreshResearchConfiguration();
            UpdatePowerState(deltaTime);
            UpdateOperationalStructures(deltaTime, snapshot);
            TryRangerAutoVent();

            FirstReopeningTickResult reopeningResult =
                _firstReopening.Tick(deltaTime, SimulationTick, Eruptions);
            if (reopeningResult.PressurePerSecond > 0f)
            {
                Network.AdjustPressure(
                    reopeningResult.PressurePerSecond * deltaTime);
            }

            if (reopeningResult.CrewCompleted)
            {
                Raise(
                    ParkEventKind.FieldCrewCompleted,
                    reopeningResult.CrewMessage);
            }

            if (reopeningResult.SurgeStarted)
            {
                Raise(
                    ParkEventKind.RestorationSurgeStarted,
                    reopeningResult.SurgeStartMessage);
            }

            if (reopeningResult.SurgeResolved)
            {
                Raise(
                    ParkEventKind.RestorationSurgeResolved,
                    reopeningResult.SurgeMessage);
            }

            if (reopeningResult.ConsequenceCreated)
            {
                Raise(
                    ParkEventKind.RestorationConsequence,
                    reopeningResult.ConsequenceMessage);
            }

            if (reopeningResult.Certified)
            {
                Prestige += string.Equals(
                    _firstReopening.CommittedParcelId,
                    ParkContentIds.QuietMeadowParcel,
                    StringComparison.Ordinal)
                    ? 12
                    : 8;
                _nextIncidentIn = ParkTuning.FirstIncidentDelay;
                Raise(
                    ParkEventKind.ReopeningCertified,
                    reopeningResult.CertificationMessage);
            }

            LivingGeothermalTickResult geothermalResult =
                _livingGeothermal.Tick(
                    deltaTime,
                    SimulationTick,
                    _firstReopening.IsComplete);
            if (geothermalResult.Began)
            {
                Raise(
                    ParkEventKind.GeothermalOperationsStarted,
                    "GEYSER CARE: Visitor Ridge and Quiet Meadow now need regular attention.");
            }

            if (geothermalResult.CrewCompleted)
            {
                Raise(
                    ParkEventKind.GeothermalCrewCompleted,
                    geothermalResult.CrewMessage);
            }

            if (geothermalResult.OperatingCostFailed)
            {
                Raise(
                    ParkEventKind.GeothermalBudgetShortfall,
                    geothermalResult.OperatingCostMessage);
            }

            if (geothermalResult.AutomationChanged)
            {
                Raise(
                    ParkEventKind.GeothermalAutomationChanged,
                    geothermalResult.AutomationMessage);
            }

            ControlledPublicAccessTickResult accessResult =
                _controlledPublicAccess.Tick(
                    deltaTime,
                    SimulationTick,
                    LivingGeothermal.IsTutorialComplete,
                    snapshot,
                    IsQuietViewing);
            if (accessResult.Began)
            {
                Raise(
                    ParkEventKind.ControlledPublicAccessStarted,
                    "TRAILS & VISITORS: entry plans, ranger care, crowding, waits, and emergency closure are now active.");
            }

            if (accessResult.OperatingCostFailed)
            {
                Raise(
                    ParkEventKind.PublicAccessBudgetShortfall,
                    accessResult.OperatingCostMessage);
            }

            if (accessResult.ClosureEnded)
            {
                Raise(
                    ParkEventKind.EmergencyClosureEnded,
                    "EVACUATION COMPLETE: trails are reopening with small groups.");
            }

            if (accessResult.RecoveryCompleted)
            {
                Raise(
                    ParkEventKind.EmergencyClosureEnded,
                    "TRAILS RESTORED: normal entry plans are available again.");
            }

            ControlledPublicAccessSnapshot access =
                ControlledPublicAccess;
            if (access.IsAvailable)
            {
                VisitorSatisfaction = Mathf.Clamp(
                    snapshot.VisitorSatisfaction +
                    access.SatisfactionAdjustment,
                    0f,
                    100f);
            }

            if (_activeIncident == IncidentKind.ThermalSurge)
            {
                Network.AdjustPressure(3f * deltaTime);
            }

            bool safetyVentConnected = Network.Count(
                BuildKind.ManualVent,
                connectedOnly: true,
                functionalOnly: true) > 0;
            float networkDelta = safetyVentConnected
                ? deltaTime
                : deltaTime * ParkTuning.UncommissionedPressureMultiplier;
            float sourcePressurePerSecond =
                ParkTuning.SourcePressurePerSecond +
                _livingGeothermal.SourcePressureAdjustmentPerSecond;
            NetworkTickResult networkResult =
                Network.Tick(networkDelta, sourcePressurePerSecond);

            if (networkResult.Erupted)
            {
                Eruptions++;
                Prestige = Mathf.Max(0, Prestige - 8);
                BisonConservation = Mathf.Max(0, BisonConservation - 10);
                FoxConservation = Mathf.Max(0, FoxConservation - 10);
                ElkConservation = Mathf.Max(0, ElkConservation - 10);
                StableOperationSeconds = 0f;
                _perfectViewDwell = 0f;
                Raise(
                    ParkEventKind.Eruption,
                    "ERUPTION! Structures are damaged, guests panic, and wildlife flees.",
                    amount: -8);
            }
            else
            {
                StableOperationSeconds += deltaTime;
                if (networkResult.PreviousBand != networkResult.CurrentBand)
                {
                    Raise(
                        ParkEventKind.PressureBandChanged,
                        PressureMessage(networkResult.CurrentBand));
                }
            }

            UpdatePowerState(deltaTime);
            TickKiosk(deltaTime, snapshot.CalmVisitorsAtPlatform);
            TickWildlifeView(deltaTime, snapshot);
            RewildingTickResult rewildingResult =
                _rewilding.Tick(
                    deltaTime,
                    SimulationTick,
                    ControlledPublicAccess.IsTutorialComplete,
                    Network.Pressure,
                    networkResult.Erupted,
                    LivingGeothermal,
                    ControlledPublicAccess,
                    Research,
                    PerfectViews,
                    FoxViews,
                    ElkViews);
            if (rewildingResult.Began)
            {
                Raise(
                    ParkEventKind.RewildingStarted,
                    "WILDLIFE & HABITAT: the two restored trails are now one living range. Seasonal needs, habitat repair, and animal movement are active.");
            }

            if (rewildingResult.ProjectCompleted)
            {
                Raise(
                    ParkEventKind.RestorationProjectCompleted,
                    rewildingResult.ProjectMessage);
            }

            if (rewildingResult.MigrationOccurred)
            {
                Raise(
                    ParkEventKind.WildlifeMigrated,
                    rewildingResult.MigrationMessage);
            }

            if (rewildingResult.TrendChanged)
            {
                Raise(
                    ParkEventKind.WildlifeTrendChanged,
                    rewildingResult.TrendMessage);
            }

            LivingYellowstoneSnapshot livingRange = LivingYellowstone;
            YellowstoneWildlifeDestinationSnapshot bisonRange =
                livingRange.Wildlife(YellowstoneWildlifeGroup.Bison);
            LivingYellowstoneTileSnapshot bisonRangeTile =
                bisonRange.HasDestination
                    ? livingRange.Tile(bisonRange.Coordinate)
                    : default;
            HandleAnimalLivesTick(
                _animalLives.Tick(
                    SimulationTick,
                    FirstMeadow,
                    AnimalRangeHabitatHealth(),
                    livingRange.PeakPollution,
                    AnimalRangeDisturbance(),
                    networkResult.Erupted,
                    bisonRange,
                    string.IsNullOrWhiteSpace(
                        bisonRangeTile.DisplayName)
                        ? "Buffalo Plains"
                        : bisonRangeTile.DisplayName));

            if (!_firstReopening.SuspendsLiveOperations &&
                !ControlledPublicAccess.IsEmergencyClosure)
            {
                TickIncidents(deltaTime);
            }
            AdvanceObjectives();
            CheckRatingChange();
        }

        public ParkSaveData CaptureSave()
        {
            ParkSaveData data = new ParkSaveData
            {
                ScenarioId = Scenario.Id,
                ContentVersion = Scenario.ContentVersion,
                SimulationTick = SimulationTick,
                RandomState = _deterministicState.SerializedRandomState,
                Cash = Cash,
                Prestige = Prestige,
                Conservation = Conservation,
                Scrap = Scrap,
                PerfectViews = PerfectViews,
                FoxViews = FoxViews,
                ElkViews = ElkViews,
                BisonConservation = BisonConservation,
                FoxConservation = FoxConservation,
                ElkConservation = ElkConservation,
                ManualVents = ManualVents,
                AutomatedVents = AutomatedVents,
                Eruptions = Eruptions,
                ObjectiveIndex = ObjectiveIndex,
                CompletedObjectiveIds =
                    new List<string>(CompletedObjectiveIds),
                ResearchFlags = (int)Research,
                BasinCertified = BasinCertified,
                PowerBlackout = IsBlackout,
                BlackoutRecovery = _blackoutRecovery,
                ActiveIncidentKind = (int)_activeIncident,
                IncidentRemaining = _incidentRemaining,
                NextIncidentIn = _nextIncidentIn,
                IncidentSequence = _incidentSequence,
                IncidentBaselineEruptions = _incidentBaselineEruptions,
                IncidentBaselineViews = _incidentBaselineViews,
                IncidentsCompleted = IncidentsCompleted,
                VisitorSatisfaction = VisitorSatisfaction,
                StableOperationSeconds = StableOperationSeconds,
                Pressure = Network.Pressure,
                ElapsedSeconds = ElapsedSeconds,
                KioskIncomeTimer = _kioskIncomeTimer,
                PerfectViewCooldown = _perfectViewCooldown,
                PerfectViewDwell = _perfectViewDwell,
                FirstMeadow = _firstMeadow.Capture(),
                LivingYellowstone = _livingYellowstone.Capture(),
                LivingGeothermal = _livingGeothermal.Capture(),
                ControlledPublicAccess = _controlledPublicAccess.Capture(),
                Rewilding = _rewilding.Capture(),
                AnimalLives = _animalLives.Capture()
            };

            data.Parcels = Map.Capture();
            data.FirstReopening = _firstReopening.Capture();
            for (int i = 0; i < Network.Structures.Count; i++)
            {
                data.Structures.Add(Network.Structures[i].Clone());
            }

            return data;
        }

        public void Restore(ParkSaveData data)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            string scenarioId = string.IsNullOrWhiteSpace(data.ScenarioId)
                ? ParkContentIds.BisonBasinScenario
                : data.ScenarioId;
            if (!string.Equals(
                    scenarioId,
                    Scenario.Id,
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    $"Cannot restore scenario '{scenarioId}' into '{Scenario.Id}'.");
            }

            _economy.Restore(data.Cash, data.Conservation, data.Scrap);
            Prestige = Mathf.Max(0, data.Prestige);
            PerfectViews = Mathf.Max(0, data.PerfectViews);
            FoxViews = Mathf.Max(0, data.FoxViews);
            ElkViews = Mathf.Max(0, data.ElkViews);
            BisonConservation = Mathf.Clamp(data.BisonConservation, 0, 100);
            FoxConservation = Mathf.Clamp(data.FoxConservation, 0, 100);
            ElkConservation = Mathf.Clamp(data.ElkConservation, 0, 100);
            ManualVents = Mathf.Max(0, data.ManualVents);
            AutomatedVents = Mathf.Max(0, data.AutomatedVents);
            Eruptions = Mathf.Max(0, data.Eruptions);
            _missions.Restore(data.ObjectiveIndex, data.CompletedObjectiveIds);
            _deterministicState.Restore(
                data.SimulationTick,
                data.RandomState == 0 ? Scenario.RandomSeed : data.RandomState);
            _firstMeadow.Restore(data.FirstMeadow, SimulationTick);
            _livingYellowstone.Restore(
                data.LivingYellowstone,
                FirstMeadow.Complete,
                SimulationTick);
            Map.Restore(data.Parcels);
            Research = (ResearchUpgrade)data.ResearchFlags;
            BasinCertified = data.BasinCertified || ObjectiveIndex >= BasinCertificationObjective;
            _firstReopening.Restore(
                data.FirstReopening,
                BasinCertified,
                ObjectiveIndex,
                SimulationTick);
            IsBlackout = data.PowerBlackout;
            _blackoutRecovery = Mathf.Max(0f, data.BlackoutRecovery);
            _activeIncident = Enum.IsDefined(
                typeof(IncidentKind),
                data.ActiveIncidentKind)
                ? (IncidentKind)data.ActiveIncidentKind
                : IncidentKind.None;
            _incidentRemaining = Mathf.Max(0f, data.IncidentRemaining);
            _nextIncidentIn = data.NextIncidentIn > 0f
                ? data.NextIncidentIn
                : ParkTuning.FirstIncidentDelay;
            _incidentSequence = Mathf.Max(0, data.IncidentSequence);
            _incidentBaselineEruptions = Mathf.Max(
                0,
                data.IncidentBaselineEruptions);
            _incidentBaselineViews = Mathf.Max(0, data.IncidentBaselineViews);
            IncidentsCompleted = Mathf.Max(0, data.IncidentsCompleted);
            if (_firstReopening.SuspendsLiveOperations)
            {
                _activeIncident = IncidentKind.None;
                _incidentRemaining = 0f;
                _nextIncidentIn = ParkTuning.FirstIncidentDelay;
            }
            VisitorSatisfaction = data.VisitorSatisfaction > 0f
                ? Mathf.Clamp(data.VisitorSatisfaction, 0f, 100f)
                : 60f;
            StableOperationSeconds = Mathf.Max(0f, data.StableOperationSeconds);
            ElapsedSeconds = Mathf.Max(0f, data.ElapsedSeconds);
            _kioskIncomeTimer = Mathf.Clamp(data.KioskIncomeTimer, 0f, 5f);
            _perfectViewCooldown = Mathf.Clamp(
                data.PerfectViewCooldown,
                0f,
                ParkTuning.PerfectViewCooldown);
            _perfectViewDwell = Mathf.Clamp(
                data.PerfectViewDwell,
                0f,
                ParkTuning.PerfectViewDwell);
            Network.Restore(data.Structures, data.Pressure);
            _livingGeothermal.Restore(
                data.LivingGeothermal,
                _firstReopening.IsComplete,
                SimulationTick);
            _controlledPublicAccess.Restore(
                data.ControlledPublicAccess,
                LivingGeothermal.IsTutorialComplete,
                SimulationTick);
            _rewilding.Restore(
                data.Rewilding,
                ControlledPublicAccess.IsTutorialComplete,
                SimulationTick);
            _animalLives.Restore(
                data.AnimalLives,
                FirstMeadow,
                SimulationTick);
            RefreshResearchConfiguration();
            UpdatePowerState(0f);
            _lastRating = CalculateParkRating();
            Raise(ParkEventKind.GameLoaded, "Bison Basin campaign restored.");
            AdvanceObjectives();
        }

        public ParkSnapshot CreateSnapshot()
        {
            return new ParkSnapshot(
                Scenario.Id,
                Scenario.ContentVersion,
                SimulationTick,
                CurrentObjectiveId,
                Cash,
                Conservation,
                Scrap,
                Prestige,
                Network.Pressure,
                Map.CreateSnapshot(),
                FirstMeadow,
                FirstReopening,
                LivingGeothermal,
                ControlledPublicAccess,
                Rewilding,
                LivingYellowstone,
                AnimalLives);
        }

        public void TriggerNextIncidentForTests()
        {
            if (_activeIncident == IncidentKind.None)
            {
                StartIncident();
            }
        }

        public void CompleteFirstMeadowForTests()
        {
            _firstMeadow.CompleteForExistingCampaign();
        }

        private bool TryTransferSiphon(StructureState tank, out string reason)
        {
            if (!tank.IsFunctional || !tank.Connected)
            {
                reason = "Connect and repair the Steam Reservoir first.";
                return false;
            }

            if (tank.CooldownRemaining > 0f)
            {
                reason = $"Siphon cooling down: {tank.CooldownRemaining:0.0}s.";
                return false;
            }

            float transferred;
            bool storing = Network.Pressure >= 60f &&
                           tank.StoredPressure < ParkTuning.SiphonCapacity;
            if (storing)
            {
                transferred = Mathf.Min(
                    ParkTuning.SiphonTransfer,
                    ParkTuning.SiphonCapacity - tank.StoredPressure);
                Network.AdjustPressure(-transferred);
                tank.StoredPressure += transferred;
            }
            else if (Network.Pressure <= 35f && tank.StoredPressure > 0f)
            {
                transferred = Mathf.Min(15f, tank.StoredPressure);
                Network.AdjustPressure(transferred);
                tank.StoredPressure -= transferred;
            }
            else
            {
                reason =
                    "Store steam above 60% pressure, or release it below 35% pressure.";
                return false;
            }

            tank.CooldownRemaining = ParkTuning.SiphonCooldown;
            reason = string.Empty;
            Raise(
                ParkEventKind.PressureTransferred,
                storing
                    ? $"Stored {transferred:0} pressure ({tank.StoredPressure:0}/60)."
                    : $"Released {transferred:0} stored pressure.",
                tank.Id);
            return true;
        }

        private void RefreshResearchConfiguration()
        {
            Network.ConfigureResearch(
                HasResearch(ResearchUpgrade.ReinforcedHubs),
                HasResearch(ResearchUpgrade.RangerDispatch));
        }

        private void UpdatePowerState(float deltaTime)
        {
            int demand = CalculatePowerDemand();
            int capacity = CalculatePowerCapacity();
            bool gridAvailable = Network.HasWorkingHub();
            bool shouldBlackout = demand > 0 && (!gridAvailable || demand > capacity);
            if (shouldBlackout)
            {
                _blackoutRecovery = 0f;
            }
            else
            {
                _blackoutRecovery += deltaTime;
            }

            bool previous = IsBlackout;
            IsBlackout = shouldBlackout;
            if (previous != IsBlackout)
            {
                Raise(
                    ParkEventKind.BlackoutChanged,
                    IsBlackout
                        ? $"BLACKOUT: power demand {demand} exceeds available {capacity}. " +
                          "Add a connected Geothermal Hub, lower demand, and keep pressure at 20-85%."
                        : $"Power restored: {demand}/{capacity} capacity.");
            }

            bool powered = gridAvailable && !IsBlackout;
            for (int i = 0; i < Network.Structures.Count; i++)
            {
                StructureState structure = Network.Structures[i];
                switch (structure.Kind)
                {
                    case BuildKind.RangerStation:
                    case BuildKind.VisitorCenter:
                    case BuildKind.RestShelter:
                        structure.Active = powered && structure.IsFunctional;
                        break;
                    case BuildKind.BloomVent:
                    case BuildKind.ApexReservoir:
                        structure.Active =
                            powered &&
                            structure.Connected &&
                            structure.IsFunctional;
                        break;
                    case BuildKind.SiphonTank:
                        structure.Active = structure.Connected && structure.IsFunctional;
                        break;
                }
            }
        }

        private void UpdateOperationalStructures(
            float deltaTime,
            ParkWorldSnapshot snapshot)
        {
            for (int i = 0; i < Network.Structures.Count; i++)
            {
                StructureState structure = Network.Structures[i];
                if (structure.Kind == BuildKind.BloomVent)
                {
                    TickBloomVent(structure, deltaTime);
                }
                else if (structure.Kind == BuildKind.ApexReservoir)
                {
                    TickApex(structure, deltaTime, snapshot);
                }
            }
        }

        private void TickBloomVent(StructureState bloom, float deltaTime)
        {
            if (!bloom.Active || !bloom.IsFunctional)
            {
                return;
            }

            if (Network.Pressure >= 45f && Network.Pressure <= 75f)
            {
                float previous = bloom.GrowthProgress;
                bloom.GrowthProgress = Mathf.Min(
                    100f,
                    bloom.GrowthProgress + ParkTuning.BloomGrowthPerSecond * deltaTime);
                if (previous < 100f && bloom.GrowthProgress >= 100f)
                {
                    bloom.ProductionCount++;
                    _economy.Credit(
                        ParkResourceKind.ConservationSparks,
                        1,
                        EconomyReason.WildlifeDocumentation,
                        ParkContentIds.BuildId(BuildKind.BloomVent));
                    Prestige += 10;
                    Raise(
                        ParkEventKind.BloomMatured,
                        "PRISMATIC BLOOM! Habitat restored: +10 Park Renown, +1 Field Note.",
                        bloom.Id);
                }
            }
            else if (Network.Pressure < 35f || Network.Pressure > 85f)
            {
                bloom.GrowthProgress = Mathf.Max(
                    0f,
                    bloom.GrowthProgress - ParkTuning.BloomWitherPerSecond * deltaTime);
            }
        }

        private void TickApex(
            StructureState apex,
            float deltaTime,
            ParkWorldSnapshot snapshot)
        {
            if (!apex.IsFunctional)
            {
                return;
            }

            bool canCharge =
                apex.Active &&
                Network.Pressure >= 55f &&
                Network.Pressure <= 80f &&
                snapshot.PanickingVisitors == 0 &&
                snapshot.VisitorSatisfaction >= 65f &&
                MatureHabitats > 0 &&
                PerfectViews > 0 &&
                FoxViews > 0 &&
                ElkViews > 0;
            float previous = apex.GrowthProgress;
            if (canCharge)
            {
                apex.GrowthProgress = Mathf.Min(
                    100f,
                    apex.GrowthProgress + 2.5f * deltaTime);
            }
            else if (Network.Pressure < 45f || Network.Pressure > 90f)
            {
                apex.GrowthProgress = Mathf.Max(
                    0f,
                    apex.GrowthProgress - deltaTime);
            }

            if (previous < 100f && apex.GrowthProgress >= 100f)
            {
                Raise(
                    ParkEventKind.ParkRatingChanged,
                    "PRISMATIC APEX fully charged. Five-star review underway!",
                    apex.Id);
            }
        }

        private void TryRangerAutoVent()
        {
            float threshold = HasResearch(ResearchUpgrade.RangerDispatch)
                ? ParkTuning.RangerDispatchThreshold
                : ParkTuning.RangerAutoVentThreshold;
            if (Network.Pressure < threshold ||
                !HasActiveStructure(BuildKind.RangerStation))
            {
                return;
            }

            for (int i = 0; i < Network.Structures.Count; i++)
            {
                StructureState structure = Network.Structures[i];
                if (structure.Kind != BuildKind.ManualVent ||
                    structure.CooldownRemaining > 0f)
                {
                    continue;
                }

                if (!Network.TryManualVent(structure.Id, out _))
                {
                    continue;
                }

                AutomatedVents++;
                if (HasResearch(ResearchUpgrade.RangerDispatch))
                {
                    structure.CooldownRemaining = 3f;
                }

                Raise(
                    ParkEventKind.RangerAutoVent,
                    $"Rangers auto-vented the network to {Network.Pressure:0}%.",
                    structure.Id);
                return;
            }
        }

        private void TickKiosk(float deltaTime, int calmVisitorsAtPlatform)
        {
            if (!Network.HasWorkingHub() ||
                IsBlackout ||
                calmVisitorsAtPlatform <= 0)
            {
                _kioskIncomeTimer = 0f;
                return;
            }

            _kioskIncomeTimer += deltaTime;
            if (_kioskIncomeTimer < 5f)
            {
                return;
            }

            _kioskIncomeTimer -= 5f;
            int income = Mathf.RoundToInt(
                Mathf.Min(6, calmVisitorsAtPlatform) *
                2f *
                VisitorIncomeMultiplier);
            _economy.Credit(
                ParkResourceKind.Cash,
                income,
                EconomyReason.VisitorIncome,
                "park-services");
            Raise(
                ParkEventKind.KioskIncome,
                $"Park services earned +${income}.",
                amount: income);
        }

        private void TickWildlifeView(
            float deltaTime,
            ParkWorldSnapshot snapshot)
        {
            WildlifeSpecies? species = null;
            if (snapshot.ElkInScenicZone &&
                MatureHabitats > 0 &&
                Network.Pressure >= 35f &&
                Network.Pressure <= 75f)
            {
                species = WildlifeSpecies.Elk;
            }
            else if (snapshot.FoxInScenicZone &&
                     HasResearch(ResearchUpgrade.FoxCalibration) &&
                     Network.Pressure <= ParkTuning.FoxViewMaximumPressure &&
                     snapshot.CalmVisitorsAtPlatform <= 4)
            {
                species = WildlifeSpecies.RedFox;
            }
            else if (snapshot.BisonInScenicZone && Network.Pressure < 95f)
            {
                species = WildlifeSpecies.Bison;
            }

            bool valid = species.HasValue &&
                         snapshot.CalmVisitorsAtPlatform > 0 &&
                         HasSafeFunctionalViewingPlatform();
            if (!valid)
            {
                _perfectViewDwell = 0f;
                return;
            }

            _perfectViewDwell += deltaTime;
            float dwell = HasResearch(ResearchUpgrade.FieldOptics)
                ? 1.25f
                : ParkTuning.PerfectViewDwell;
            if (_perfectViewDwell < dwell || _perfectViewCooldown > 0f)
            {
                return;
            }

            _perfectViewDwell = 0f;
            _perfectViewCooldown = HasResearch(ResearchUpgrade.FieldOptics)
                ? 5f
                : ParkTuning.PerfectViewCooldown;
            AwardWildlifeView(species.Value);
        }

        private void AwardWildlifeView(WildlifeSpecies species)
        {
            int cash;
            int prestige;
            int sparks;
            string speciesName;
            ParkEventKind eventKind;
            switch (species)
            {
                case WildlifeSpecies.RedFox:
                    FoxViews++;
                    FoxConservation = Mathf.Min(100, FoxConservation + 20);
                    cash = ParkTuning.FoxViewCash;
                    prestige = ParkTuning.FoxViewPrestige;
                    sparks = ParkTuning.FoxViewConservation;
                    speciesName = "RED FOX";
                    eventKind = ParkEventKind.WildlifeView;
                    break;
                case WildlifeSpecies.Elk:
                    ElkViews++;
                    ElkConservation = Mathf.Min(100, ElkConservation + 20);
                    cash = ParkTuning.ElkViewCash;
                    prestige = ParkTuning.ElkViewPrestige;
                    sparks = ParkTuning.ElkViewConservation;
                    speciesName = "ELK";
                    eventKind = ParkEventKind.WildlifeView;
                    break;
                default:
                    PerfectViews++;
                    BisonConservation = Mathf.Min(100, BisonConservation + 20);
                    cash = ParkTuning.PerfectViewCash;
                    prestige = ParkTuning.PerfectViewPrestige;
                    sparks = ParkTuning.PerfectViewConservation;
                    speciesName = "BISON";
                    eventKind = ParkEventKind.PerfectView;
                    break;
            }

            _economy.Credit(
                ParkResourceKind.Cash,
                cash,
                EconomyReason.WildlifeDocumentation,
                species.ToString());
            Prestige += prestige;
            _economy.Credit(
                ParkResourceKind.ConservationSparks,
                sparks,
                EconomyReason.WildlifeDocumentation,
                species.ToString());
            Raise(
                eventKind,
                $"{speciesName} PERFECT VIEW! +${cash}, +{prestige} Park Renown, +{sparks} Conservation Credits.",
                amount: cash);
        }

        private void TickIncidents(float deltaTime)
        {
            if (!BasinCertified)
            {
                return;
            }

            if (_activeIncident == IncidentKind.None)
            {
                _nextIncidentIn -= deltaTime;
                if (_nextIncidentIn <= 0f)
                {
                    StartIncident();
                }

                return;
            }

            _incidentRemaining -= deltaTime;
            if (_incidentRemaining <= 0f)
            {
                ResolveIncident();
            }
        }

        private void StartIncident()
        {
            _activeIncident = (IncidentKind)(_incidentSequence % 4 + 1);
            _incidentSequence++;
            _incidentBaselineEruptions = Eruptions;
            _incidentBaselineViews = TotalWildlifeViews;
            switch (_activeIncident)
            {
                case IncidentKind.ThermalSurge:
                    _incidentRemaining = 20f;
                    break;
                case IncidentKind.TourBus:
                    _incidentRemaining = 30f;
                    break;
                case IncidentKind.MigrationWindow:
                    _incidentRemaining = 25f;
                    break;
                default:
                    _incidentRemaining = 30f;
                    break;
            }

            Raise(
                ParkEventKind.IncidentStarted,
                ActiveIncident.Title + ": " + ActiveIncident.Description);
        }

        private void ResolveIncident()
        {
            bool success;
            string reward;
            switch (_activeIncident)
            {
                case IncidentKind.ThermalSurge:
                    success = Eruptions == _incidentBaselineEruptions;
                    if (success)
                    {
                        _economy.Credit(
                            ParkResourceKind.VoxelScrap,
                            4,
                            EconomyReason.FieldOperation,
                            IncidentKind.ThermalSurge.ToString());
                    }

                    reward = "4 Salvage";
                    break;
                case IncidentKind.TourBus:
                    success = VisitorSatisfaction >= 60f;
                    if (success)
                    {
                        _economy.Credit(
                            ParkResourceKind.Cash,
                            120,
                            EconomyReason.FieldOperation,
                            IncidentKind.TourBus.ToString());
                    }

                    reward = "$120";
                    break;
                case IncidentKind.MigrationWindow:
                    success = TotalWildlifeViews > _incidentBaselineViews;
                    if (success)
                    {
                        _economy.Credit(
                            ParkResourceKind.ConservationSparks,
                            2,
                            EconomyReason.FieldOperation,
                            IncidentKind.MigrationWindow.ToString());
                    }

                    reward = "2 Conservation Credits";
                    break;
                default:
                    success =
                        Eruptions == _incidentBaselineEruptions &&
                        AverageStructureCondition() >= 80f;
                    if (success)
                    {
                        _economy.Credit(
                            ParkResourceKind.Cash,
                            100,
                            EconomyReason.FieldOperation,
                            IncidentKind.RangerInspection.ToString());
                        _economy.Credit(
                            ParkResourceKind.VoxelScrap,
                            3,
                            EconomyReason.FieldOperation,
                            IncidentKind.RangerInspection.ToString());
                    }

                    reward = "$100 and 3 Salvage";
                    break;
            }

            IncidentsCompleted++;
            Raise(
                ParkEventKind.IncidentResolved,
                success
                    ? $"Operation complete! Rangers awarded {reward}."
                    : "Operation missed. The park remains open, but no bonus was earned.");
            _activeIncident = IncidentKind.None;
            _incidentRemaining = 0f;
            _nextIncidentIn = ParkTuning.IncidentInterval;
        }

        private void AdvanceObjectives()
        {
            while (!IsVictory && ObjectiveComplete(ObjectiveIndex))
            {
                _missions.CompleteCurrent();
                if (ObjectiveIndex == BasinCertificationObjective && !BasinCertified)
                {
                    CompleteBasinCertification();
                }

                if (IsVictory)
                {
                    Raise(
                        ParkEventKind.Victory,
                        "FIVE-STAR PRISMATIC APEX! Wildlife, guests, habitat, and geothermal power thrive together.");
                    return;
                }

                ObjectiveInfo objective = CurrentObjective;
                Raise(
                    ParkEventKind.ObjectiveAdvanced,
                    $"New objective: {objective.Title}");
            }
        }

        private void CompleteBasinCertification()
        {
            BasinCertified = true;
            _firstReopening.Begin(SimulationTick);
            _economy.Credit(
                ParkResourceKind.Cash,
                250,
                EconomyReason.BasinCertification,
                ParkContentIds.BisonBasinScenario);
            _economy.Credit(
                ParkResourceKind.ConservationSparks,
                3,
                EconomyReason.BasinCertification,
                ParkContentIds.BisonBasinScenario);
            _economy.Credit(
                ParkResourceKind.VoxelScrap,
                6,
                EconomyReason.BasinCertification,
                ParkContentIds.BisonBasinScenario);
            _nextIncidentIn = ParkTuning.FirstIncidentDelay;
            Raise(
                ParkEventKind.BasinCertified,
                "BASIN CERTIFIED! +$250, +3 Conservation Credits, +6 Salvage. The wider restoration begins.",
                amount: 250);
            Raise(
                ParkEventKind.ReopeningStarted,
                "FIRST RESTORATION: compare Visitor Ridge and Quiet Meadow, then choose where the park returns first.");
        }

        private bool ObjectiveComplete(int index)
        {
            switch (index)
            {
                case 0:
                    return HasSafeFunctionalViewingPlatform();
                case 1:
                    return Network.Count(BuildKind.Pipe, functionalOnly: true) >= 4;
                case 2:
                    return Network.Count(
                        BuildKind.ManualVent,
                        connectedOnly: true,
                        functionalOnly: true) > 0;
                case 3:
                    return ManualVents > 0;
                case 4:
                    return Network.Count(
                        BuildKind.PowerHub,
                        connectedOnly: true,
                        functionalOnly: true) > 0;
                case 5:
                    return Network.Count(BuildKind.Beacon, functionalOnly: true) >= 2;
                case 6:
                    return Network.HasActiveConnectedWhistle();
                case 7:
                    return PerfectViews > 0;
                case 8:
                    return PerfectViews >= 3;
                case 9:
                    return Prestige >= 36;
                case 10:
                    return _firstReopening.IsComplete &&
                           HasActiveStructure(BuildKind.RangerStation);
                case 11:
                    return HasResearch(ResearchUpgrade.FoxCalibration);
                case 12:
                    return Network.HasActiveConnectedLure(BuildKind.FoxFlute);
                case 13:
                    return FoxViews > 0;
                case 14:
                    return HasResearch(ResearchUpgrade.HabitatScience);
                case 15:
                    return MatureHabitats > 0;
                case 16:
                    return ElkViews > 0;
                case 17:
                    return HasActiveStructure(BuildKind.VisitorCenter) &&
                           HasActiveStructure(BuildKind.RestShelter) &&
                           !IsBlackout;
                case 18:
                    return ApexCharge >= 100f &&
                           Prestige >= 140 &&
                           VisitorSatisfaction >= 65f;
                default:
                    return false;
            }
        }

        private static ObjectiveInfo ObjectiveAt(int index)
        {
            switch (index)
            {
                case 0:
                    return new ObjectiveInfo(
                        "Build a Scenic Overlook",
                        "Place it outside the marked geyser blast radius.");
                case 1:
                    return new ObjectiveInfo(
                        "Lay 4 Steamlines",
                        "Start beside the geyser and build a short branch.");
                case 2:
                    return new ObjectiveInfo(
                        "Connect a Relief Valve",
                        "Every steamline joins north, south, east, or west.");
                case 3:
                    return new ObjectiveInfo(
                        "Let the Geyser Breathe",
                        "Cancel build mode, then click the connected Relief Valve.");
                case 4:
                    return new ObjectiveInfo(
                        "Connect a Geothermal Hub",
                        "A basic Hub supplies 4 power from 20% to 85% pressure.");
                case 5:
                    return new ObjectiveInfo(
                        "Place 2 Trail Markers",
                        "Guide guests from the main trail to your overlook.");
                case 6:
                    return new ObjectiveInfo(
                        "Sound the Bison Call",
                        "Connect the call, cancel build mode, then click it.");
                case 7:
                    return new ObjectiveInfo(
                        "Create a Bison View",
                        "Bring calm guests and the bison to a safe overlook.");
                case 8:
                    return new ObjectiveInfo(
                        "Capture 3 Bison Views",
                        "Keep pressure controlled while the camera resets.");
                case 9:
                    return new ObjectiveInfo(
                        "Reach 36 Park Renown",
                        "Complete your initial Bison Basin certification.");
                case 10:
                    return new ObjectiveInfo(
                        "Power a Ranger Outpost",
                        "Rangers consume 2 power and automate emergency vents.");
                case 11:
                    return new ObjectiveInfo(
                        "Complete the Foxcall Study",
                        "Open the Field Journal and spend Conservation Credits.");
                case 12:
                    return new ObjectiveInfo(
                        "Sound a Foxcall Whistle",
                        "Only one wildlife frequency can resonate at a time.");
                case 13:
                    return new ObjectiveInfo(
                        "Document a Red Fox",
                        "Set the overlook to Quiet Viewing, then hold pressure below 75%.");
                case 14:
                    return new ObjectiveInfo(
                        "Complete the Living Soil Study",
                        "Spend Conservation Credits and Salvage earned through restoration.");
                case 15:
                    return new ObjectiveInfo(
                        "Mature a Bloom Vent",
                        "Hold pressure between 45% and 75% to grow habitat.");
                case 16:
                    return new ObjectiveInfo(
                        "Document the Returning Elk",
                        "Mature habitat attracts elk to an active viewing platform.");
                case 17:
                    return new ObjectiveInfo(
                        "Build a Complete Guest Zone",
                        "Power a Welcome Lodge and Trail Shelter without a blackout.");
                case 18:
                    return new ObjectiveInfo(
                        "Charge the Prismatic Apex",
                        "Hold 55-80% pressure, 65 satisfaction, calm guests, and reach 140 Park Renown.");
                default:
                    return new ObjectiveInfo("Prismatic Apex achieved!", string.Empty);
            }
        }

        private static string TutorialWhyFor(int index)
        {
            switch (index)
            {
                case 0:
                    return "Every wildlife photo needs one safe place where guests and animals can meet.";
                case 1:
                    return "Steamlines carry geothermal energy from the geyser to every connected structure.";
                case 2:
                    return "Pressure rises continuously. A vent gives you direct control before eruptions begin.";
                case 3:
                    return "Venting is your basic safety action: it protects structures, guests, and wildlife.";
                case 4:
                    return "Facilities need electricity. Hubs convert safe steam pressure into a power budget.";
                case 5:
                    return "Guests must reach the platform calmly before a wildlife photo can complete.";
                case 6:
                    return "Wildlife lures bring an animal into the same scenic zone as your waiting guests.";
                case 7:
                    return "Patient wildlife views earn the cash, Park Renown, and Conservation Credits that keep restoration moving.";
                case 8:
                    return "Repeated safe views fund expansion and prove the basin can operate reliably.";
                case 9:
                    return "Park Renown measures public confidence and opens the larger restoration campaign.";
                case 10:
                    return "Rangers automate emergency pressure control while you manage the rest of the park.";
                case 11:
                    return "Conservation Credits turn proven recovery into permission for more ambitious work.";
                case 12:
                    return "Each species responds to a different frequency; only one lure can resonate at once.";
                case 13:
                    return "Foxes reward quieter, lower-pressure viewing conditions than bison.";
                case 14:
                    return "The Living Soil Study turns geothermal warmth from a hazard into an ally for habitat.";
                case 15:
                    return "A mature bloom restores habitat and brings elk back to Bison Basin.";
                case 16:
                    return "Documenting all three species is required before the final monument can charge.";
                case 17:
                    return "A complete guest zone raises capacity and comfort, but only if power stays online.";
                case 18:
                    return "The Apex proves every system can thrive together: steam, guests, wildlife, and Park Renown.";
                default:
                    return string.Empty;
            }
        }

        private static string TutorialInstructionFor(int index)
        {
            switch (index)
            {
                case 0:
                    return "Click FOCUS BUILD, move the green ghost outside the striped ring, then left-click.";
                case 1:
                    return "Select Steamline and lay four connected sections starting beside the geyser.";
                case 2:
                    return "Select Relief Valve and place it beside the end of your connected steamline.";
                case 3:
                    return "Right-click to cancel building, then left-click the connected Relief Valve.";
                case 4:
                    return "Place a Geothermal Hub beside any connected steamline. Keep pressure between 20% and 85%.";
                case 5:
                    return "Place two Trail Markers on or beside the brown visitor trail toward the Scenic Overlook.";
                case 6:
                    return "Connect a Bison Call, cancel build mode, then left-click it to sound the note.";
                case 7:
                    return "Wait for two calm guests and the bison to enter the platform zone; hold safe pressure.";
                case 8:
                    return "Maintain the viewing setup through the camera cooldown until three Bison Views complete.";
                case 9:
                    return "Keep producing safe Bison Views until Park Renown reaches 36.";
                case 10:
                    return "Place a Ranger Outpost on open ground and make sure power demand does not exceed capacity.";
                case 11:
                    return "Open the Field Journal, then complete the Foxcall Study with 2 Conservation Credits.";
                case 12:
                    return "Connect a Foxcall Whistle, cancel building, and click it. This quiets the Bison Call.";
                case 13:
                    return "Cancel building and click the platform to enable QUIET VIEWING (4). " +
                           "Then sound the Foxcall Whistle and keep pressure below 75%.";
                case 14:
                    return "Open the Field Journal and complete the Living Soil Study with 3 Conservation Credits and 2 Salvage.";
                case 15:
                    return "Connect a Bloom Vent and hold pressure in its 45-75% growth band until it matures.";
                case 16:
                    return "Keep a platform active and wait for the returning elk to enter its scenic zone.";
                case 17:
                    return "Build both facilities. Add another Geothermal Hub if total demand exceeds capacity.";
                case 18:
                    return "Build the Apex, keep pressure at 55-80%, satisfaction at 65+, and reach 140 Park Renown.";
                default:
                    return string.Empty;
            }
        }

        private string TutorialProgressFor(int index)
        {
            switch (index)
            {
                case 0:
                    return $"SAFE OVERLOOKS  {CountSafeViewingPlatforms()}/1";
                case 1:
                    return $"STEAMLINES  {Network.Count(BuildKind.Pipe, functionalOnly: true)}/4";
                case 2:
                    return
                        $"RELIEF VALVES  {Network.Count(BuildKind.ManualVent, connectedOnly: true, functionalOnly: true)}/1";
                case 3:
                    return $"VENTS USED  {Mathf.Min(ManualVents, 1)}/1   PRESSURE {Network.Pressure:0}%";
                case 4:
                    return
                        $"CONNECTED HUBS  {Network.Count(BuildKind.PowerHub, connectedOnly: true, functionalOnly: true)}/1   " +
                        $"POWER {PowerDemand}/{PowerCapacity}";
                case 5:
                    return $"TRAIL MARKERS  {Mathf.Min(Network.Count(BuildKind.Beacon, functionalOnly: true), 2)}/2";
                case 6:
                    return
                        $"BISON CALL  {(Network.HasActiveConnectedWhistle() ? "SOUNDING" : "QUIET / DISCONNECTED")}";
                case 7:
                    return
                        $"BISON {YesNo(_lastSnapshot.BisonInScenicZone)}   " +
                        $"CALM GUESTS {_lastSnapshot.CalmVisitorsAtPlatform}/2   " +
                        $"PRESSURE {Network.Pressure:0}%   " +
                        (PerfectViewCooldownRemaining > 0f
                            ? $"CAMERA {PerfectViewCooldownRemaining:0}s"
                            : "CAMERA READY");
                case 8:
                    return
                        $"BISON VIEWS  {Mathf.Min(PerfectViews, 3)}/3   " +
                        (PerfectViewCooldownRemaining > 0f
                            ? $"CAMERA {PerfectViewCooldownRemaining:0}s"
                            : "CAMERA READY");
                case 9:
                    return $"PARK RENOWN  {Mathf.Min(Prestige, 36)}/36";
                case 10:
                    return
                        $"RANGER  {(HasActiveStructure(BuildKind.RangerStation) ? "POWERED" : "NEEDS POWER")}   " +
                        $"POWER {PowerDemand}/{PowerCapacity}";
                case 11:
                    return
                        $"FOXCALL STUDY  {(HasResearch(ResearchUpgrade.FoxCalibration) ? "COMPLETE" : "NOT RESEARCHED")}   " +
                        $"FIELD NOTES {Conservation}/2";
                case 12:
                    return
                        $"FOXCALL WHISTLE  {(Network.HasActiveConnectedLure(BuildKind.FoxFlute) ? "SOUNDING" : "QUIET / DISCONNECTED")}";
                case 13:
                    return
                        $"DECK {(IsQuietViewing ? "QUIET 4" : $"OPEN {ParkTuning.OpenPlatformVisitorLimit}")}   " +
                        $"FOX {YesNo(_lastSnapshot.FoxInScenicZone)}   " +
                        $"GUESTS {_lastSnapshot.CalmVisitorsAtPlatform}/4 MAX   " +
                        $"PRESSURE {Network.Pressure:0}%/75 MAX";
                case 14:
                    return
                        $"LIVING SOIL STUDY  {(HasResearch(ResearchUpgrade.HabitatScience) ? "COMPLETE" : "NOT RESEARCHED")}   " +
                        $"FIELD NOTES {Conservation}/3   SALVAGE {Scrap}/2";
                case 15:
                    return
                        $"MATURE BLOOMS  {MatureHabitats}/1   " +
                        $"BEST GROWTH {MaximumProgress(BuildKind.BloomVent):0}%   " +
                        $"PRESSURE {Network.Pressure:0}%";
                case 16:
                    return
                        $"ELK {YesNo(_lastSnapshot.ElkInScenicZone)}   " +
                        $"ELK VIEWS {ElkViews}/1   MATURE BLOOMS {MatureHabitats}";
                case 17:
                    return
                        $"WELCOME LODGE {ActiveLabel(BuildKind.VisitorCenter)}   " +
                        $"SHELTER {ActiveLabel(BuildKind.RestShelter)}   " +
                        $"POWER {PowerDemand}/{PowerCapacity} " +
                        (IsBlackout ? "BLACKOUT" : "ONLINE");
                case 18:
                    return
                        $"APEX {ApexCharge:0}/100%   PARK RENOWN {Prestige}/140   " +
                        $"GUESTS {VisitorSatisfaction:0}/65%   PRESSURE {Network.Pressure:0}%";
                default:
                    return string.Empty;
            }
        }

        private static TutorialActionKind TutorialActionFor(int index)
        {
            switch (index)
            {
                case 0:
                case 1:
                case 2:
                case 4:
                case 5:
                case 6:
                case 10:
                case 12:
                case 15:
                case 17:
                case 18:
                    return TutorialActionKind.SelectBuild;
                case 3:
                case 13:
                    return TutorialActionKind.ClearTool;
                case 11:
                case 14:
                    return TutorialActionKind.OpenJournal;
                default:
                    return TutorialActionKind.None;
            }
        }

        private BuildKind TutorialBuildFor(int index)
        {
            switch (index)
            {
                case 0:
                    return BuildKind.ViewingPlatform;
                case 1:
                    return BuildKind.Pipe;
                case 2:
                    return BuildKind.ManualVent;
                case 4:
                    return BuildKind.PowerHub;
                case 5:
                    return BuildKind.Beacon;
                case 6:
                    return BuildKind.BisonWhistle;
                case 10:
                    return BuildKind.RangerStation;
                case 12:
                    return BuildKind.FoxFlute;
                case 15:
                    return BuildKind.BloomVent;
                case 17:
                    if (Network.Count(
                            BuildKind.VisitorCenter,
                            functionalOnly: true) == 0)
                    {
                        return BuildKind.VisitorCenter;
                    }

                    if (Network.Count(
                            BuildKind.RestShelter,
                            functionalOnly: true) == 0)
                    {
                        return BuildKind.RestShelter;
                    }

                    return BuildKind.PowerHub;
                case 18:
                    return BuildKind.ApexReservoir;
                default:
                    return BuildKind.Pipe;
            }
        }

        private static ResearchUpgrade TutorialResearchFor(int index)
        {
            switch (index)
            {
                case 11:
                    return ResearchUpgrade.FoxCalibration;
                case 14:
                    return ResearchUpgrade.HabitatScience;
                default:
                    return ResearchUpgrade.None;
            }
        }

        private static string TutorialActionLabelFor(int index, BuildKind build)
        {
            switch (TutorialActionFor(index))
            {
                case TutorialActionKind.SelectBuild:
                    return $"FOCUS: {ParkTuning.DisplayName(build).ToUpperInvariant()}";
                case TutorialActionKind.OpenJournal:
                    return "OPEN FIELD JOURNAL";
                case TutorialActionKind.ClearTool:
                    return index == 13
                        ? "CLEAR TOOL: CLICK OVERLOOK"
                        : "CLEAR TOOL & INTERACT";
                default:
                    return "OPEN FIELD GUIDE";
            }
        }

        private int CountSafeViewingPlatforms()
        {
            int count = 0;
            for (int i = 0; i < Network.Structures.Count; i++)
            {
                StructureState structure = Network.Structures[i];
                if (structure.Kind != BuildKind.ViewingPlatform ||
                    !structure.IsFunctional)
                {
                    continue;
                }

                Vector3 position = new Vector3(
                    structure.Cell.X * ParkTuning.GridSize,
                    0f,
                    structure.Cell.Z * ParkTuning.GridSize);
                if (position.magnitude > ParkTuning.BlastRadiusWorld)
                {
                    count++;
                }
            }

            return count;
        }

        private bool HasStarterOverlookGrant(BuildKind kind)
        {
            return kind == BuildKind.ViewingPlatform &&
                   ObjectiveIndex == 0 &&
                   Network.Count(
                       BuildKind.ViewingPlatform,
                       connectedOnly: false,
                       functionalOnly: false) == 0;
        }

        private string ActiveLabel(BuildKind kind)
        {
            return HasActiveStructure(kind) ? "ONLINE" : "MISSING / OFFLINE";
        }

        private StructureState PrimaryViewingPlatform()
        {
            for (int i = 0; i < Network.Structures.Count; i++)
            {
                StructureState structure = Network.Structures[i];
                if (structure.Kind == BuildKind.ViewingPlatform &&
                    structure.IsFunctional)
                {
                    return structure;
                }
            }

            return null;
        }

        private static string YesNo(bool value)
        {
            return value ? "IN ZONE" : "NOT IN ZONE";
        }

        private int CalculatePowerCapacity()
        {
            int perHub = HasResearch(ResearchUpgrade.ReinforcedHubs)
                ? ParkTuning.ReinforcedHubPowerCapacity
                : ParkTuning.HubPowerCapacity;
            int baseCapacity = Network.Count(
                       BuildKind.PowerHub,
                       connectedOnly: true,
                       functionalOnly: true) *
                   perHub;
            return Mathf.Max(
                0,
                baseCapacity + _livingGeothermal.PowerCapacityAdjustment);
        }

        private int CalculatePowerDemand()
        {
            int demand = Network.Count(
                             BuildKind.PowerHub,
                             connectedOnly: true,
                             functionalOnly: true) >
                         0
                ? 1
                : 0;
            for (int i = 0; i < Network.Structures.Count; i++)
            {
                StructureState structure = Network.Structures[i];
                if (!structure.IsFunctional)
                {
                    continue;
                }

                if (structure.IsConduit &&
                    ParkTuning.PowerDemand(structure.Kind) > 0 &&
                    !structure.Connected)
                {
                    continue;
                }

                demand += ParkTuning.PowerDemand(structure.Kind);
            }

            return demand +
                   _firstReopening.AdditionalPowerDemand +
                   _livingGeothermal.AdditionalPowerDemand +
                   _controlledPublicAccess.AdditionalPowerDemand;
        }

        private int CalculateParkRating()
        {
            if (IsVictory)
            {
                return 5;
            }

            if (ElkViews > 0 &&
                MatureHabitats > 0 &&
                Prestige >= 100)
            {
                return 4;
            }

            if (FoxViews > 0 && MatureHabitats > 0)
            {
                return 3;
            }

            return BasinCertified ? 2 : 1;
        }

        private void CheckRatingChange()
        {
            int rating = CalculateParkRating();
            if (rating == _lastRating)
            {
                return;
            }

            _lastRating = rating;
            Raise(
                ParkEventKind.ParkRatingChanged,
                $"PARK RATING: {new string('★', rating)}{new string('☆', 5 - rating)}");
        }

        private bool HasActiveStructure(BuildKind kind)
        {
            for (int i = 0; i < Network.Structures.Count; i++)
            {
                StructureState structure = Network.Structures[i];
                if (structure.Kind == kind &&
                    structure.Active &&
                    structure.IsFunctional)
                {
                    return true;
                }
            }

            return false;
        }

        private int CountMatureStructures(BuildKind kind)
        {
            int count = 0;
            for (int i = 0; i < Network.Structures.Count; i++)
            {
                StructureState structure = Network.Structures[i];
                if (structure.Kind == kind &&
                    structure.IsFunctional &&
                    structure.GrowthProgress >= 100f)
                {
                    count++;
                }
            }

            return count;
        }

        private float MaximumProgress(BuildKind kind)
        {
            float maximum = 0f;
            for (int i = 0; i < Network.Structures.Count; i++)
            {
                StructureState structure = Network.Structures[i];
                if (structure.Kind == kind)
                {
                    maximum = Mathf.Max(maximum, structure.GrowthProgress);
                }
            }

            return maximum;
        }

        private float AverageStructureCondition()
        {
            if (Network.Structures.Count == 0)
            {
                return 100f;
            }

            float total = 0f;
            for (int i = 0; i < Network.Structures.Count; i++)
            {
                total += Network.Structures[i].Condition;
            }

            return total / Network.Structures.Count;
        }

        private bool HasSafeFunctionalViewingPlatform()
        {
            for (int i = 0; i < Network.Structures.Count; i++)
            {
                StructureState structure = Network.Structures[i];
                if (structure.Kind == BuildKind.ViewingPlatform &&
                    structure.IsFunctional &&
                    !ParkTuning.IsInsideBlastRadius(
                        structure.Cell,
                        Network.SourceCell))
                {
                    return true;
                }
            }

            return false;
        }

        private float AnimalRangeHabitatHealth()
        {
            RewildingSnapshot rewilding = Rewilding;
            if (rewilding.IsAvailable && rewilding.Parcels.Count > 0)
            {
                float total = 0f;
                for (int i = 0; i < rewilding.Parcels.Count; i++)
                {
                    total += rewilding.Parcels[i].HabitatHealth;
                }

                float landscape = total / rewilding.Parcels.Count;
                WildlifeSpeciesSnapshot bison =
                    rewilding.Wildlife(WildlifeSpecies.Bison);
                return Mathf.Clamp(
                    landscape * 0.65f + bison.Welfare * 0.35f,
                    0f,
                    100f);
            }

            LivingYellowstoneSnapshot range = LivingYellowstone;
            YellowstoneWildlifeDestinationSnapshot destination =
                range.Wildlife(YellowstoneWildlifeGroup.Bison);
            if (destination.HasDestination)
            {
                return destination.Suitability;
            }

            return FirstMeadow.Complete ? 76f : 48f;
        }

        private float AnimalRangeDisturbance()
        {
            LivingYellowstoneSnapshot range = LivingYellowstone;
            if (!range.IsAvailable || range.ParkTiles.Count == 0)
            {
                return FirstMeadow.TrailProgress >= 1f ? 24f : 10f;
            }

            float total = 0f;
            int count = 0;
            for (int i = 0; i < range.ParkTiles.Count; i++)
            {
                LivingYellowstoneTileSnapshot tile = range.ParkTiles[i];
                if (!tile.IsManaged)
                {
                    continue;
                }

                total += tile.Disturbance;
                count++;
            }

            return count == 0 ? 24f : total / count;
        }

        private void HandleAnimalLivesTick(AnimalLivesTickResult result)
        {
            if (result.Began)
            {
                Raise(
                    ParkEventKind.AnimalLivesOpened,
                    "JUNIPER'S LIVING RECORD: the Cottonwood bison are now known by name, family, health, and history.");
            }

            if (result.Birth)
            {
                Raise(ParkEventKind.AnimalBorn, result.Message);
            }
            else if (result.Death)
            {
                Raise(ParkEventKind.AnimalDied, result.Message);
            }
            else if (result.LifeEvent)
            {
                Raise(ParkEventKind.AnimalLifeEvent, result.Message);
            }
        }

        private static string PressureMessage(PressureBand band)
        {
            switch (band)
            {
                case PressureBand.Stable:
                    return "Steam network stable.";
                case PressureBand.Warm:
                    return "Pressure is warming—clear your tool, then click a connected Relief Valve.";
                case PressureBand.Critical:
                    return "CRITICAL PRESSURE—cancel building and open a connected Relief Valve now.";
                case PressureBand.Imminent:
                    return "ERUPTION IMMINENT! Click a connected Vent or let a powered Ranger respond.";
                default:
                    return string.Empty;
            }
        }

        private void Raise(
            ParkEventKind kind,
            string message,
            int structureId = -1,
            int amount = 0)
        {
            EventRaised?.Invoke(new ParkEvent(kind, message, structureId, amount));
        }
    }
}

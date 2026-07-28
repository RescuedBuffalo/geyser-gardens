using System;
using System.Collections.Generic;
using UnityEngine;

namespace GeyserGardens.Core
{
    [Serializable]
    public struct GridCoord : IEquatable<GridCoord>
    {
        public int X;
        public int Z;

        public GridCoord(int x, int z)
        {
            X = x;
            Z = z;
        }

        public static readonly GridCoord[] CardinalDirections =
        {
            new GridCoord(1, 0),
            new GridCoord(-1, 0),
            new GridCoord(0, 1),
            new GridCoord(0, -1)
        };

        public int ManhattanDistance(GridCoord other)
        {
            return Mathf.Abs(X - other.X) + Mathf.Abs(Z - other.Z);
        }

        public bool Equals(GridCoord other)
        {
            return X == other.X && Z == other.Z;
        }

        public override bool Equals(object obj)
        {
            return obj is GridCoord other && Equals(other);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                return (X * 397) ^ Z;
            }
        }

        public override string ToString()
        {
            return $"({X}, {Z})";
        }

        public static GridCoord operator +(GridCoord left, GridCoord right)
        {
            return new GridCoord(left.X + right.X, left.Z + right.Z);
        }

        public static bool operator ==(GridCoord left, GridCoord right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(GridCoord left, GridCoord right)
        {
            return !left.Equals(right);
        }
    }

    public enum BuildKind
    {
        Pipe = 0,
        ManualVent = 1,
        PowerHub = 2,
        ViewingPlatform = 3,
        Beacon = 4,
        BisonWhistle = 5,
        RangerStation = 6,
        FoxFlute = 7,
        BloomVent = 8,
        VisitorCenter = 9,
        RestShelter = 10,
        SiphonTank = 11,
        ApexReservoir = 12,
        ParkRoad = 13,
        RangerTrail = 14
    }

    public enum PressureBand
    {
        Stable,
        Warm,
        Critical,
        Imminent
    }

    public enum ParkEventKind
    {
        StructurePlaced,
        StructureRemoved,
        StructureRepaired,
        ManualVent,
        WhistleChanged,
        PressureBandChanged,
        Eruption,
        KioskIncome,
        PerfectView,
        ObjectiveAdvanced,
        GameSaved,
        GameLoaded,
        Victory,
        RangerAutoVent,
        WildlifeView,
        BloomMatured,
        ResearchPurchased,
        IncidentStarted,
        IncidentResolved,
        BasinCertified,
        BlackoutChanged,
        PressureTransferred,
        ParkRatingChanged,
        PlatformModeChanged,
        ReopeningStarted,
        ParcelPolicyChanged,
        FieldCrewAssigned,
        FieldCrewCompleted,
        SurgeResponseChanged,
        RestorationSurgeStarted,
        RestorationSurgeResolved,
        RestorationConsequence,
        ReopeningCertified,
        GeothermalOperationsStarted,
        DistrictModeChanged,
        GeothermalCrewAssigned,
        GeothermalCrewCompleted,
        EmergencyReliefUsed,
        GeothermalAutomationChanged,
        GeothermalBudgetShortfall,
        GeothermalDebtPaid,
        ControlledPublicAccessStarted,
        AccessPermitPlanChanged,
        AccessStaffingChanged,
        ShuttleWaveDispatched,
        EmergencyClosureStarted,
        EmergencyClosureEnded,
        PublicAccessBudgetShortfall,
        PublicAccessDebtPaid,
        RewildingStarted,
        HabitatGoalChanged,
        RestorationProjectStarted,
        RestorationProjectCompleted,
        WildlifeMigrated,
        WildlifeTrendChanged,
        FirstMeadowProjectStarted,
        FirstMeadowProjectCompleted,
        FirstMeadowHerdReturned,
        FirstMeadowRestored,
        LivingYellowstoneOpened,
        LivingYellowstoneWorkStarted,
        LivingYellowstoneWorkCompleted,
        LivingYellowstoneAccessChanged,
        LivingYellowstoneIncome,
        LivingYellowstoneWildlifeMoved,
        LivingYellowstoneSiteDamaged,
        LivingYellowstoneRegionSurveyed,
        LivingYellowstoneRegionalApproachChosen,
        LivingYellowstoneHerdCrossedRegion,
        AnimalLivesOpened,
        HerdCarePlanChanged,
        AnimalTreated,
        BreedingWatchStarted,
        AnimalBorn,
        AnimalLifeEvent,
        AnimalDied
    }

    public enum WildlifeSpecies
    {
        Bison = 0,
        RedFox = 1,
        Elk = 2
    }

    [Flags]
    public enum ResearchUpgrade
    {
        None = 0,
        FoxCalibration = 1 << 0,
        HabitatScience = 1 << 1,
        ReinforcedHubs = 1 << 2,
        RangerDispatch = 1 << 3,
        FieldOptics = 1 << 4
    }

    public enum IncidentKind
    {
        None = 0,
        ThermalSurge = 1,
        TourBus = 2,
        MigrationWindow = 3,
        RangerInspection = 4
    }

    public enum PlacementMode
    {
        None,
        Build,
        Demolish,
        Repair
    }

    public enum TutorialActionKind
    {
        None,
        SelectBuild,
        OpenJournal,
        ClearTool,
        OpenStewardshipBoard,
        OpenEcologyManagement,
        FocusFirstMeadow,
        OpenLivingYellowstone
    }

    [Serializable]
    public sealed class StructureState
    {
        public int Id;
        public string DefinitionId;
        public BuildKind Kind;
        public GridCoord Cell;
        // Additive save fields. New construction is authored on the continuous
        // Yellowstone hex field; Cell remains the compatibility projection used
        // by campaigns saved before authoritative land occupancy existed.
        public bool HasWorldTile;
        public int WorldQ;
        public int WorldR;
        public int RotationQuarterTurns;
        public float Condition = 100f;
        public bool Connected;
        public bool Active;
        public float CooldownRemaining;
        public float GrowthProgress;
        public float StoredPressure;
        public int ProductionCount;
        public bool QuietViewing;

        public bool IsConduit
        {
            get
            {
                return Kind == BuildKind.Pipe ||
                       Kind == BuildKind.ManualVent ||
                       Kind == BuildKind.PowerHub ||
                       Kind == BuildKind.BisonWhistle ||
                       Kind == BuildKind.FoxFlute ||
                       Kind == BuildKind.BloomVent ||
                       Kind == BuildKind.SiphonTank ||
                       Kind == BuildKind.ApexReservoir;
            }
        }

        public bool IsVisitorWay =>
            Kind == BuildKind.ParkRoad ||
            Kind == BuildKind.RangerTrail;

        public bool IsFunctional => Condition >= ParkTuning.MinimumFunctionalCondition;

        public YellowstoneHexCoordinate WorldTile =>
            new YellowstoneHexCoordinate(WorldQ, WorldR);

        public StructureState Clone()
        {
            return new StructureState
            {
                Id = Id,
                DefinitionId = string.IsNullOrWhiteSpace(DefinitionId)
                    ? ParkContentIds.BuildId(Kind)
                    : DefinitionId,
                Kind = Kind,
                Cell = Cell,
                HasWorldTile = HasWorldTile,
                WorldQ = WorldQ,
                WorldR = WorldR,
                RotationQuarterTurns = RotationQuarterTurns,
                Condition = Condition,
                Connected = Connected,
                Active = Active,
                CooldownRemaining = CooldownRemaining,
                GrowthProgress = GrowthProgress,
                StoredPressure = StoredPressure,
                ProductionCount = ProductionCount,
                QuietViewing = QuietViewing
            };
        }
    }

    public readonly struct ParkEvent
    {
        public ParkEvent(ParkEventKind kind, string message, int structureId = -1, int amount = 0)
        {
            Kind = kind;
            Message = message;
            StructureId = structureId;
            Amount = amount;
        }

        public ParkEventKind Kind { get; }
        public string Message { get; }
        public int StructureId { get; }
        public int Amount { get; }
    }

    public readonly struct ObjectiveInfo
    {
        public ObjectiveInfo(string title, string hint)
        {
            Title = title;
            Hint = hint;
        }

        public string Title { get; }
        public string Hint { get; }
    }

    public readonly struct TutorialStepInfo
    {
        public TutorialStepInfo(
            int index,
            int total,
            string title,
            string why,
            string instruction,
            string progress,
            string actionLabel,
            TutorialActionKind actionKind,
            BuildKind focusBuild = BuildKind.Pipe,
            ResearchUpgrade focusResearch = ResearchUpgrade.None)
        {
            Index = index;
            Total = total;
            Title = title;
            Why = why;
            Instruction = instruction;
            Progress = progress;
            ActionLabel = actionLabel;
            ActionKind = actionKind;
            FocusBuild = focusBuild;
            FocusResearch = focusResearch;
        }

        public int Index { get; }
        public int Total { get; }
        public int DisplayNumber => Mathf.Min(Index + 1, Total);
        public string Title { get; }
        public string Why { get; }
        public string Instruction { get; }
        public string Progress { get; }
        public string ActionLabel { get; }
        public TutorialActionKind ActionKind { get; }
        public BuildKind FocusBuild { get; }
        public ResearchUpgrade FocusResearch { get; }
    }

    public readonly struct ParkWorldSnapshot
    {
        public ParkWorldSnapshot(
            int calmVisitorsAtPlatform,
            float visitorSatisfaction,
            float averageBoredom,
            int panickingVisitors,
            bool bisonInScenicZone,
            bool foxInScenicZone,
            bool elkInScenicZone,
            int visitorsCommittedToPlatform = 0,
            int totalVisitors = 0)
        {
            CalmVisitorsAtPlatform = calmVisitorsAtPlatform;
            VisitorSatisfaction = visitorSatisfaction;
            AverageBoredom = averageBoredom;
            PanickingVisitors = panickingVisitors;
            BisonInScenicZone = bisonInScenicZone;
            FoxInScenicZone = foxInScenicZone;
            ElkInScenicZone = elkInScenicZone;
            VisitorsCommittedToPlatform = Mathf.Max(
                0,
                visitorsCommittedToPlatform);
            TotalVisitors = Mathf.Max(0, totalVisitors);
        }

        public int CalmVisitorsAtPlatform { get; }
        public float VisitorSatisfaction { get; }
        public float AverageBoredom { get; }
        public int PanickingVisitors { get; }
        public bool BisonInScenicZone { get; }
        public bool FoxInScenicZone { get; }
        public bool ElkInScenicZone { get; }
        public int VisitorsCommittedToPlatform { get; }
        public int TotalVisitors { get; }
    }

    public readonly struct IncidentInfo
    {
        public IncidentInfo(
            IncidentKind kind,
            string title,
            string description,
            float remainingSeconds)
        {
            Kind = kind;
            Title = title;
            Description = description;
            RemainingSeconds = remainingSeconds;
        }

        public IncidentKind Kind { get; }
        public string Title { get; }
        public string Description { get; }
        public float RemainingSeconds { get; }
    }

    public readonly struct NetworkTickResult
    {
        public NetworkTickResult(bool erupted, PressureBand previousBand, PressureBand currentBand)
        {
            Erupted = erupted;
            PreviousBand = previousBand;
            CurrentBand = currentBand;
        }

        public bool Erupted { get; }
        public PressureBand PreviousBand { get; }
        public PressureBand CurrentBand { get; }
    }

    public static class ParkTuning
    {
        public const float GridSize = 2f;
        public const int GridHalfWidth = 12;
        public const int GridHalfHeight = 10;

        public const int StartingCash = 700;
        public const float StartingPressure = 28f;
        public const float SourcePressurePerSecond = 1.25f;
        public const float UncommissionedPressureMultiplier = 0.01f;
        public const float HubDrawPerSecond = 0.75f;
        public const float WhistleDrawPerSecond = 0.25f;
        public const float FoxFluteDrawPerSecond = 0.22f;
        public const float BloomDrawPerSecond = 0.20f;
        public const float ApexDrawPerSecond = 0.50f;
        public const float VentPassiveDrawPerSecond = 0.15f;
        public const float ManualVentAmount = 35f;
        public const float ManualVentCooldown = 8f;
        public const float EruptionResetPressure = 35f;
        public const float EruptionDamage = 35f;
        public const float MinimumFunctionalCondition = 50f;
        public const float BlastRadiusWorld = 7.5f;
        public const int RangerStationUnlockViews = 2;
        public const float RangerAutoVentThreshold = 82f;
        public const float RangerDispatchThreshold = 78f;
        public const float SimulationStep = 0.2f;

        public const float HubWorkingMinimum = 20f;
        public const float HubWorkingMaximum = 85f;
        public const float PerfectViewDwell = 2f;
        public const float PerfectViewCooldown = 8f;
        public const int PerfectViewCash = 45;
        public const int PerfectViewPrestige = 12;
        public const int PerfectViewConservation = 1;
        public const float FoxViewMaximumPressure = 75f;
        public const int FoxViewCash = 60;
        public const int FoxViewPrestige = 16;
        public const int FoxViewConservation = 2;
        public const int ElkViewCash = 70;
        public const int ElkViewPrestige = 18;
        public const int ElkViewConservation = 2;
        public const float BloomGrowthPerSecond = 4f;
        public const float BloomWitherPerSecond = 1.5f;
        public const float IncidentInterval = 55f;
        public const float FirstIncidentDelay = 12f;
        public const int HubPowerCapacity = 4;
        public const int ReinforcedHubPowerCapacity = 6;
        public const int OpenPlatformVisitorLimit = 6;
        public const int QuietPlatformVisitorLimit = 4;
        public const float VisitorAdmissionInterval = 0.9f;
        public const float SiphonCapacity = 60f;
        public const float SiphonTransfer = 20f;
        public const float SiphonCooldown = 8f;

        public const int FirstReopeningSurgeCount = 2;
        public const int FirstReopeningFirstSurgeLeadTicks = 750;
        public const int FirstReopeningFirstSurgeDurationTicks = 100;
        public const int FirstReopeningLaterSurgeLeadTicks = 600;
        public const int FirstReopeningSecondSurgeDurationTicks = 125;
        public const int FirstReopeningIncomeIntervalTicks = 40;
        public const int FirstReopeningRequiredOpenTicks = 100;
        public const float FirstReopeningOpeningStability = 55f;
        public const float FirstReopeningCertificationHabitat = 32f;
        public const float FirstReopeningCertificationDisturbance = 85f;

        public const int GeothermalOperatingCostIntervalTicks = 100;
        public const int GeothermalAutomationIntervalTicks = 50;
        public const int GeothermalInspectionDurationTicks = 75;
        public const int GeothermalMaintenanceDurationTicks = 125;
        public const int GeothermalInspectionValidityTicks = 300;
        public const int GeothermalReliefCooldownTicks = 150;
        public const int GeothermalInspectionCashCost = 25;
        public const int GeothermalMaintenanceCashCost = 70;
        public const int GeothermalMaintenanceScrapCost = 1;
        public const int GeothermalRunHotCashCost = 12;
        public const int GeothermalBalancedCashCost = 8;
        public const int GeothermalConservationCashCost = 5;
        public const int GeothermalAutomationCashCost = 4;
        public const int GeothermalAutomationPowerDemand = 1;
        public const float GeothermalReliefPressure = 20f;
        public const float GeothermalForecastSeconds = 30f;

        public const int PublicAccessOperatingCostIntervalTicks = 100;
        public const int PublicAccessShuttleDurationTicks = 100;
        public const int PublicAccessShuttleCooldownTicks = 150;
        public const int PublicAccessClosureDurationTicks = 60;
        public const int PublicAccessRecoveryDurationTicks = 50;
        public const int PublicAccessOpenAdmissionCashCost = 4;
        public const int PublicAccessTimedEntryCashCost = 7;
        public const int PublicAccessConservationPassCashCost = 5;
        public const int PublicAccessStaffCashCost = 6;
        public const int PublicAccessStaffPowerDemand = 1;
        public const int PublicAccessShuttleCashCost = 30;
        public const int PublicAccessShuttleVisitors = 6;
        public const float PublicAccessClosurePressure = 70f;
        public const float PublicAccessClosureRouteLoad = 70f;

        public static int Cost(BuildKind kind)
        {
            switch (kind)
            {
                case BuildKind.Pipe:
                    return 20;
                case BuildKind.ManualVent:
                    return 80;
                case BuildKind.PowerHub:
                    return 120;
                case BuildKind.ViewingPlatform:
                    return 150;
                case BuildKind.Beacon:
                    return 40;
                case BuildKind.BisonWhistle:
                    return 100;
                case BuildKind.RangerStation:
                    return 180;
                case BuildKind.FoxFlute:
                    return 130;
                case BuildKind.BloomVent:
                    return 160;
                case BuildKind.VisitorCenter:
                    return 240;
                case BuildKind.RestShelter:
                    return 120;
                case BuildKind.SiphonTank:
                    return 220;
                case BuildKind.ApexReservoir:
                    return 420;
                case BuildKind.ParkRoad:
                    return 18;
                case BuildKind.RangerTrail:
                    return 8;
                default:
                    throw new ArgumentOutOfRangeException(nameof(kind), kind, null);
            }
        }

        public static string DisplayName(BuildKind kind)
        {
            switch (kind)
            {
                case BuildKind.Pipe:
                    return "Steamline";
                case BuildKind.ManualVent:
                    return "Relief Valve";
                case BuildKind.PowerHub:
                    return "Geothermal Hub";
                case BuildKind.ViewingPlatform:
                    return "Scenic Overlook";
                case BuildKind.Beacon:
                    return "Trail Marker";
                case BuildKind.BisonWhistle:
                    return "Bison Call";
                case BuildKind.RangerStation:
                    return "Ranger Outpost";
                case BuildKind.FoxFlute:
                    return "Foxcall Whistle";
                case BuildKind.BloomVent:
                    return "Bloom Vent";
                case BuildKind.VisitorCenter:
                    return "Welcome Lodge";
                case BuildKind.RestShelter:
                    return "Trail Shelter";
                case BuildKind.SiphonTank:
                    return "Steam Reservoir";
                case BuildKind.ApexReservoir:
                    return "Prismatic Apex";
                case BuildKind.ParkRoad:
                    return "Park Road";
                case BuildKind.RangerTrail:
                    return "Ranger Trail";
                default:
                    return kind.ToString();
            }
        }

        public static string BuildDescription(BuildKind kind)
        {
            switch (kind)
            {
                case BuildKind.Pipe:
                    return "Carries living steam from the geyser to every connected structure.";
                case BuildKind.ManualVent:
                    return "Lets the basin breathe, releasing 35% pressure before resting for 4 seconds.";
                case BuildKind.PowerHub:
                    return "Turns steady steam into 4 clean power for nearby park services.";
                case BuildKind.ViewingPlatform:
                    return "Welcomes small viewing groups; switch to Quiet Viewing when the meadow needs fewer footsteps.";
                case BuildKind.Beacon:
                    return "Coaxes guests along a calmer path toward a scenic overlook.";
                case BuildKind.BisonWhistle:
                    return "Sends a low note through the steamline, drawing bison toward a safe view.";
                case BuildKind.RangerStation:
                    return "Keeps watch over the network and opens relief valves before pressure becomes an eruption.";
                case BuildKind.FoxFlute:
                    return "Carries a high, careful note that invites a Red Fox closer without chasing it.";
                case BuildKind.BloomVent:
                    return "Bathes the ground in warm mineral mist; steady pressure slowly brings habitat back.";
                case BuildKind.VisitorCenter:
                    return "Gives new arrivals a place to orient themselves and helps the park welcome more guests.";
                case BuildKind.RestShelter:
                    return "Offers a sheltered pause that eases tired guests and steadies their visit.";
                case BuildKind.SiphonTank:
                    return "Banks excess steam above 60% pressure and returns it when the network falls below 35%.";
                case BuildKind.ApexReservoir:
                    return "The basin's restored heart, awakened only when steam, wildlife, guests, and habitat thrive together.";
                case BuildKind.ParkRoad:
                    return "Carries the most visitors into the park, but traffic leaves pollution on the land beside it.";
                case BuildKind.RangerTrail:
                    return "Guides small walking groups through the landscape with little pollution and a lighter visitor footprint.";
                default:
                    return string.Empty;
            }
        }

        public static string PlacementTip(BuildKind kind)
        {
            switch (kind)
            {
                case BuildKind.ViewingPlatform:
                    return "Choose quiet ground beyond the striped geyser danger ring and near a visitor trail.";
                case BuildKind.Beacon:
                    return "Place on or beside a visitor trail. A pair of markers can lead guests away from the herd.";
                case BuildKind.RangerStation:
                case BuildKind.VisitorCenter:
                case BuildKind.RestShelter:
                    return "Choose open ground. Park services work only while enough power remains.";
                case BuildKind.Pipe:
                    return "Lay beside the geyser or another steamline; diagonal tiles do not join.";
                case BuildKind.ParkRoad:
                    return "Begin beside South Gate, then extend from another connected road. More road means more traffic and more pollution.";
                case BuildKind.RangerTrail:
                    return "Branch from South Gate, a connected road, or another trail. Trails carry fewer people but reach sensitive country gently.";
                default:
                    return "Place beside a connected steamline; only north, south, east, and west tiles join.";
            }
        }

        public static int ScrapCost(BuildKind kind)
        {
            switch (kind)
            {
                case BuildKind.SiphonTank:
                    return 4;
                case BuildKind.ApexReservoir:
                    return 8;
                default:
                    return 0;
            }
        }

        public static int SparkCost(ResearchUpgrade upgrade)
        {
            switch (upgrade)
            {
                case ResearchUpgrade.FoxCalibration:
                    return 2;
                case ResearchUpgrade.HabitatScience:
                    return 3;
                case ResearchUpgrade.RangerDispatch:
                    return 3;
                case ResearchUpgrade.FieldOptics:
                    return 4;
                default:
                    return 0;
            }
        }

        public static int ResearchScrapCost(ResearchUpgrade upgrade)
        {
            switch (upgrade)
            {
                case ResearchUpgrade.HabitatScience:
                    return 2;
                case ResearchUpgrade.ReinforcedHubs:
                    return 4;
                case ResearchUpgrade.RangerDispatch:
                    return 3;
                default:
                    return 0;
            }
        }

        public static string ResearchName(ResearchUpgrade upgrade)
        {
            switch (upgrade)
            {
                case ResearchUpgrade.FoxCalibration:
                    return "Foxcall Study";
                case ResearchUpgrade.HabitatScience:
                    return "Living Soil Study";
                case ResearchUpgrade.ReinforcedHubs:
                    return "Resilient Hubs";
                case ResearchUpgrade.RangerDispatch:
                    return "Early Warning Drills";
                case ResearchUpgrade.FieldOptics:
                    return "Patient Observation";
                default:
                    return upgrade.ToString();
            }
        }

        public static string ResearchDescription(ResearchUpgrade upgrade)
        {
            switch (upgrade)
            {
                case ResearchUpgrade.FoxCalibration:
                    return "Learn the Red Fox's answering call and unlock the Foxcall Whistle.";
                case ResearchUpgrade.HabitatScience:
                    return "Unlock Bloom Vents and restore the mineral-rich ground that draws elk home.";
                case ResearchUpgrade.ReinforcedHubs:
                    return "Strengthen every Geothermal Hub, raising its output from 4 to 6 power.";
                case ResearchUpgrade.RangerDispatch:
                    return "Train ranger teams to react sooner and reinforce the park before an eruption.";
                case ResearchUpgrade.FieldOptics:
                    return "Learn to frame wildlife without rushing it; views settle faster and recover sooner.";
                default:
                    return string.Empty;
            }
        }

        public static int PowerDemand(BuildKind kind)
        {
            switch (kind)
            {
                case BuildKind.RangerStation:
                    return 2;
                case BuildKind.VisitorCenter:
                    return 2;
                case BuildKind.RestShelter:
                    return 1;
                case BuildKind.BloomVent:
                    return 1;
                case BuildKind.ApexReservoir:
                    return 3;
                default:
                    return 0;
            }
        }

        public static PressureBand BandFor(float pressure)
        {
            if (pressure >= 95f)
            {
                return PressureBand.Imminent;
            }

            if (pressure >= 75f)
            {
                return PressureBand.Critical;
            }

            if (pressure >= 55f)
            {
                return PressureBand.Warm;
            }

            return PressureBand.Stable;
        }

        public static bool IsInsideBlastRadius(GridCoord cell, GridCoord sourceCell)
        {
            float deltaX = (cell.X - sourceCell.X) * GridSize;
            float deltaZ = (cell.Z - sourceCell.Z) * GridSize;
            return deltaX * deltaX + deltaZ * deltaZ <
                   BlastRadiusWorld * BlastRadiusWorld;
        }
    }
}

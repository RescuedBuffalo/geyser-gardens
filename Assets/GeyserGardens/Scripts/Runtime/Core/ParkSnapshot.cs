using System.Collections.Generic;

namespace GeyserGardens.Core
{
    public readonly struct ParkSnapshot
    {
        public ParkSnapshot(
            string scenarioId,
            string contentVersion,
            long simulationTick,
            string currentObjectiveId,
            int cash,
            int sparks,
            int scrap,
            int prestige,
            float pressure,
            IReadOnlyList<ParcelSnapshot> parcels,
            FirstMeadowSnapshot firstMeadow,
            FirstReopeningSnapshot firstReopening,
            LivingGeothermalSnapshot livingGeothermal,
            ControlledPublicAccessSnapshot controlledPublicAccess,
            RewildingSnapshot rewilding,
            LivingYellowstoneSnapshot livingYellowstone,
            AnimalLivesSnapshot animalLives)
        {
            ScenarioId = scenarioId;
            ContentVersion = contentVersion;
            SimulationTick = simulationTick;
            CurrentObjectiveId = currentObjectiveId;
            Cash = cash;
            Sparks = sparks;
            Scrap = scrap;
            Prestige = prestige;
            Pressure = pressure;
            Parcels = parcels;
            FirstMeadow = firstMeadow;
            FirstReopening = firstReopening;
            LivingGeothermal = livingGeothermal;
            ControlledPublicAccess = controlledPublicAccess;
            Rewilding = rewilding;
            LivingYellowstone = livingYellowstone;
            AnimalLives = animalLives;
        }

        public string ScenarioId { get; }
        public string ContentVersion { get; }
        public long SimulationTick { get; }
        public string CurrentObjectiveId { get; }
        public int Cash { get; }
        public int Sparks { get; }
        public int Scrap { get; }
        public int Prestige { get; }
        public float Pressure { get; }
        public IReadOnlyList<ParcelSnapshot> Parcels { get; }
        public FirstMeadowSnapshot FirstMeadow { get; }
        public FirstReopeningSnapshot FirstReopening { get; }
        public LivingGeothermalSnapshot LivingGeothermal { get; }
        public ControlledPublicAccessSnapshot ControlledPublicAccess { get; }
        public RewildingSnapshot Rewilding { get; }
        public LivingYellowstoneSnapshot LivingYellowstone { get; }
        public AnimalLivesSnapshot AnimalLives { get; }
    }

    public interface IParkCommands
    {
        bool TryStartFirstMeadowProject(
            FirstMeadowProjectKind project,
            out string reason);

        bool TryCommitLivingYellowstone(
            YellowstoneExpansionDirection direction,
            out string reason);

        bool TryStartLivingYellowstoneWork(
            YellowstoneHexCoordinate coordinate,
            YellowstoneSiteWorkKind work,
            out string reason);

        bool TrySetLivingYellowstoneAccess(
            YellowstoneCorridorAccess access,
            out string reason);

        bool CanBuild(BuildKind kind, GridCoord cell, out string reason);

        bool CanBuildOnWorldTile(
            BuildKind kind,
            YellowstoneHexCoordinate coordinate,
            out string reason);

        bool TryBuild(
            BuildKind kind,
            GridCoord cell,
            int rotationQuarterTurns,
            out StructureState structure,
            out string reason);

        bool TryBuildOnWorldTile(
            BuildKind kind,
            YellowstoneHexCoordinate coordinate,
            int rotationQuarterTurns,
            out StructureState structure,
            out string reason);

        bool TryInteract(int structureId, out string reason);
        bool TryPurchaseResearch(ResearchUpgrade upgrade, out string reason);
        bool TryRepair(int structureId, out string reason);
        bool TryDemolish(int structureId, out string reason);
        bool TryCommitReopening(string parcelId, out string reason);
        bool TrySetParcelPolicy(
            string parcelId,
            ParcelAccessPolicy policy,
            out string reason);
        bool TryAssignFieldCrew(
            FieldCrewTaskKind task,
            string parcelId,
            out string reason);
        bool TrySetSurgeRoute(SurgeRoute route, out string reason);
        bool TrySetDistrictMode(
            string parcelId,
            DistrictOperatingMode mode,
            out string reason);
        bool TrySetGeothermalAutomation(
            GeothermalAutomationPriority priority,
            out string reason);
        bool TryAssignGeothermalCrew(
            DistrictCrewTaskKind task,
            string parcelId,
            out string reason);
        bool TryEmergencyRelief(string parcelId, out string reason);
        bool TryPayGeothermalDebt(out string reason);
        bool TrySetAccessPermitPlan(
            string parcelId,
            AccessPermitPlan plan,
            out string reason);
        bool TrySetAccessStaffing(
            AccessStaffingPriority priority,
            out string reason);
        bool TryDispatchAccessShuttle(out string reason);
        bool TryStartEmergencyClosure(out string reason);
        bool TryPayPublicAccessDebt(out string reason);
        bool TrySetHabitatStewardshipGoal(
            string parcelId,
            HabitatStewardshipGoal goal,
            out string reason);
        bool TryStartRestorationProject(
            RestorationProjectKind project,
            string parcelId,
            out string reason);
        bool TrySetHerdCarePlan(
            HerdCarePlan plan,
            out string reason);
        bool TryTreatAnimal(
            string animalId,
            out string reason);
        bool TryBeginFamilyWatch(out string reason);
    }
}

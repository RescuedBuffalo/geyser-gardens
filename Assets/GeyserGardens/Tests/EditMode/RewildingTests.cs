using GeyserGardens.Core;
using NUnit.Framework;
using UnityEngine;

namespace GeyserGardens.Tests
{
    public sealed class RewildingTests
    {
        [Test]
        public void Activation_WaitsForAccessResearchAndAllThreeSpecies()
        {
            Harness harness = new Harness();

            RewildingTickResult noAccess = harness.Tick(
                1,
                controlledAccessComplete: false,
                research: ResearchUpgrade.HabitatScience,
                bisonViews: 1,
                foxViews: 1,
                elkViews: 1);
            Assert.That(noAccess.Began, Is.False);
            Assert.That(harness.Rewilding.IsAvailable, Is.False);

            RewildingTickResult noResearch = harness.Tick(
                2,
                controlledAccessComplete: true,
                research: ResearchUpgrade.None,
                bisonViews: 1,
                foxViews: 1,
                elkViews: 1);
            Assert.That(noResearch.Began, Is.False);
            Assert.That(harness.Rewilding.IsAvailable, Is.False);

            RewildingTickResult missingSpecies = harness.Tick(
                3,
                controlledAccessComplete: true,
                research: ResearchUpgrade.HabitatScience,
                bisonViews: 1,
                foxViews: 1,
                elkViews: 0);
            Assert.That(missingSpecies.Began, Is.False);
            Assert.That(harness.Rewilding.IsAvailable, Is.False);

            RewildingTickResult ready = harness.Tick(
                4,
                controlledAccessComplete: true,
                research: ResearchUpgrade.HabitatScience,
                bisonViews: 1,
                foxViews: 1,
                elkViews: 1);
            RewildingSnapshot snapshot = harness.Snapshot(4);

            Assert.That(ready.Began, Is.True);
            Assert.That(snapshot.IsAvailable, Is.True);
            Assert.That(snapshot.Parcels.Count, Is.EqualTo(2));
            Assert.That(snapshot.Species.Count, Is.EqualTo(3));
            Assert.That(
                snapshot.Parcel(ParkContentIds.VisitorRidgeParcel)
                    .StewardshipGoal,
                Is.EqualTo(HabitatStewardshipGoal.SharedLandscape));
        }

        [Test]
        public void StewardshipGoals_CreateVisibleTourismCapacityAndBreedingTradeoffs()
        {
            Harness harness = new Harness();
            harness.Rewilding.Begin(0);
            RewildingSnapshot baseline = harness.Snapshot(0);
            int baselineElkCapacity = baseline
                .Wildlife(WildlifeSpecies.Elk)
                .Territory(ParkContentIds.QuietMeadowParcel)
                .CarryingCapacity;

            Assert.That(
                harness.Rewilding.TrySetGoal(
                    ParkContentIds.VisitorRidgeParcel,
                    HabitatStewardshipGoal.WildlifeViewing,
                    0,
                    out string viewingReason),
                Is.True,
                viewingReason);
            RewildingSnapshot viewing = harness.Snapshot(0);
            Assert.That(viewing.TourismMultiplier, Is.EqualTo(1.10f).Within(0.001f));
            Assert.That(viewing.VisitorCapacityAdjustment, Is.EqualTo(2));
            Assert.That(viewing.HasChosenGoal, Is.True);

            Assert.That(
                harness.Rewilding.TrySetGoal(
                    ParkContentIds.QuietMeadowParcel,
                    HabitatStewardshipGoal.WildlifeViewing,
                    0,
                    out string secondViewingReason),
                Is.False);
            Assert.That(secondViewingReason, Does.Contain("quieter"));

            Assert.That(
                harness.Rewilding.TrySetGoal(
                    ParkContentIds.VisitorRidgeParcel,
                    HabitatStewardshipGoal.ProtectedRefuge,
                    0,
                    out string refugeReason),
                Is.True,
                refugeReason);
            Assert.That(
                harness.Rewilding.TrySetGoal(
                    ParkContentIds.QuietMeadowParcel,
                    HabitatStewardshipGoal.BreedingGround,
                    0,
                    out string breedingReason),
                Is.True,
                breedingReason);
            RewildingSnapshot protective = harness.Snapshot(0);

            Assert.That(protective.TourismMultiplier, Is.EqualTo(0.88f).Within(0.001f));
            Assert.That(protective.VisitorCapacityAdjustment, Is.EqualTo(-3));
            Assert.That(
                protective
                    .Wildlife(WildlifeSpecies.Elk)
                    .Territory(ParkContentIds.QuietMeadowParcel)
                    .CarryingCapacity,
                Is.GreaterThan(baselineElkCapacity));
        }

        [Test]
        public void ProjectStart_IsAtomicAndRejectsAnUnavailableSharedCrew()
        {
            Harness harness = new Harness(cash: 500, sparks: 5, scrap: 3);
            harness.Rewilding.Begin(0);
            harness.SetPermit(
                ParkContentIds.VisitorRidgeParcel,
                AccessPermitPlan.ConservationPass);
            ParkResourceCost cost = RewildingSystem.ProjectCost(
                RestorationProjectKind.NativeReseeding);
            int cashBefore = harness.Economy.Cash;
            int sparksBefore = harness.Economy.Sparks;
            int scrapBefore = harness.Economy.Scrap;

            Assert.That(
                harness.Rewilding.TryStartProject(
                    RestorationProjectKind.NativeReseeding,
                    ParkContentIds.VisitorRidgeParcel,
                    0,
                    harness.Access.CreateSnapshot(0),
                    sharedCrewAvailable: false,
                    ResearchUpgrade.HabitatScience,
                    out string crewReason),
                Is.False);
            Assert.That(crewReason, Does.Contain("ranger crew"));
            AssertBalances(
                harness.Economy,
                cashBefore,
                sparksBefore,
                scrapBefore);

            Assert.That(
                harness.Rewilding.TryStartProject(
                    RestorationProjectKind.NativeReseeding,
                    ParkContentIds.VisitorRidgeParcel,
                    0,
                    harness.Access.CreateSnapshot(0),
                    sharedCrewAvailable: true,
                    ResearchUpgrade.HabitatScience,
                    out string startReason),
                Is.True,
                startReason);
            AssertBalances(
                harness.Economy,
                cashBefore - cost.Cash,
                sparksBefore - cost.Sparks,
                scrapBefore - cost.Scrap);
            Assert.That(harness.Rewilding.IsCrewBusy, Is.True);

            Assert.That(
                harness.Rewilding.TryStartProject(
                    RestorationProjectKind.WetlandRepair,
                    ParkContentIds.VisitorRidgeParcel,
                    1,
                    harness.Access.CreateSnapshot(1),
                    sharedCrewAvailable: true,
                    ResearchUpgrade.HabitatScience,
                    out string busyReason),
                Is.False);
            Assert.That(busyReason, Does.Contain("ranger crew"));
            AssertBalances(
                harness.Economy,
                cashBefore - cost.Cash,
                sparksBefore - cost.Sparks,
                scrapBefore - cost.Scrap);
        }

        [Test]
        public void RestorationProject_ImprovesLandGraduallyAndCompletesAtExactTick()
        {
            Harness harness = new Harness();
            harness.Rewilding.Begin(0);
            harness.SetPermit(
                ParkContentIds.VisitorRidgeParcel,
                AccessPermitPlan.ConservationPass);
            RewildingParcelSaveState before = ParcelState(
                harness.Rewilding.Capture(),
                ParkContentIds.VisitorRidgeParcel);
            float mapHabitatBefore = harness.Map
                .GetSnapshot(ParkContentIds.VisitorRidgeParcel)
                .Habitat;

            Assert.That(
                harness.Rewilding.TryStartProject(
                    RestorationProjectKind.NativeReseeding,
                    ParkContentIds.VisitorRidgeParcel,
                    0,
                    harness.Access.CreateSnapshot(0),
                    sharedCrewAvailable: true,
                    ResearchUpgrade.HabitatScience,
                    out string reason),
                Is.True,
                reason);

            int duration = RewildingSystem.ProjectDurationTicks(
                RestorationProjectKind.NativeReseeding);
            RewildingTickResult result = default;
            for (long tick = 1; tick <= duration / 2; tick++)
            {
                result = harness.Tick(tick);
            }

            RewildingParcelSaveState halfway = ParcelState(
                harness.Rewilding.Capture(),
                ParkContentIds.VisitorRidgeParcel);
            RewildingSnapshot halfwaySnapshot =
                harness.Snapshot(duration / 2);
            Assert.That(halfway.Vegetation, Is.GreaterThan(before.Vegetation));
            Assert.That(
                halfway.Vegetation,
                Is.LessThan(before.Vegetation + 18f));
            Assert.That(
                halfwaySnapshot.ProjectProgress,
                Is.EqualTo(0.5f).Within(0.02f));
            Assert.That(result.ProjectCompleted, Is.False);

            for (long tick = duration / 2 + 1; tick <= duration; tick++)
            {
                result = harness.Tick(tick);
            }

            RewildingSaveState completed = harness.Rewilding.Capture();
            RewildingParcelSaveState after = ParcelState(
                completed,
                ParkContentIds.VisitorRidgeParcel);
            Assert.That(result.ProjectCompleted, Is.True);
            Assert.That(harness.Rewilding.IsCrewBusy, Is.False);
            Assert.That(completed.ProjectsCompleted, Is.EqualTo(1));
            Assert.That(after.Vegetation, Is.GreaterThan(halfway.Vegetation));
            Assert.That(
                harness.Map
                    .GetSnapshot(ParkContentIds.VisitorRidgeParcel)
                    .Habitat,
                Is.GreaterThan(mapHabitatBefore));
            Assert.That(harness.Snapshot(duration).HasCompletedProject, Is.True);
        }

        [Test]
        public void FixedTicks_ProduceIdenticalSeasonAndWildlifeProgression()
        {
            Harness first = new Harness();
            Harness second = new Harness();
            first.Rewilding.Begin(0);
            second.Rewilding.Begin(0);
            float initialBison = first.Snapshot(0)
                .Wildlife(WildlifeSpecies.Bison)
                .TotalPopulation;

            for (long tick = 1; tick <= 600; tick++)
            {
                first.Tick(tick);
                second.Tick(tick);
            }

            string firstJson = JsonUtility.ToJson(first.Rewilding.Capture());
            string secondJson = JsonUtility.ToJson(second.Rewilding.Capture());
            RewildingSnapshot snapshot = first.Snapshot(600);

            Assert.That(firstJson, Is.EqualTo(secondJson));
            Assert.That(snapshot.Season, Is.EqualTo(EcologySeason.Summer));
            Assert.That(snapshot.WildlifeChecksCompleted, Is.EqualTo(8));
            Assert.That(
                snapshot.Wildlife(WildlifeSpecies.Bison).TotalPopulation,
                Is.Not.EqualTo(initialBison).Within(0.001f));
        }

        [Test]
        public void ConnectedHealthyRange_CreatesDeterministicMigrationAndRecovery()
        {
            Harness harness = new Harness();
            harness.Rewilding.Begin(0);
            harness.SetPermit(
                ParkContentIds.VisitorRidgeParcel,
                AccessPermitPlan.ConservationPass);
            harness.SetPermit(
                ParkContentIds.QuietMeadowParcel,
                AccessPermitPlan.ConservationPass);
            RewildingSaveState state = harness.Rewilding.Capture();
            state.NextEcologyPulseTick = 1;

            RewildingParcelSaveState ridge = ParcelState(
                state,
                ParkContentIds.VisitorRidgeParcel);
            ridge.Vegetation = 10f;
            ridge.Water = 10f;
            ridge.Shelter = 10f;
            ridge.Connectivity = 90f;
            ridge.InvasivePressure = 90f;
            RewildingParcelSaveState meadow = ParcelState(
                state,
                ParkContentIds.QuietMeadowParcel);
            meadow.Vegetation = 95f;
            meadow.Water = 95f;
            meadow.Shelter = 95f;
            meadow.Connectivity = 90f;
            meadow.InvasivePressure = 0f;

            WildlifeSpeciesSaveState bison = SpeciesState(
                state,
                WildlifeSpecies.Bison);
            bison.MigrationReadyAtTick = 0;
            WildlifeTerritorySaveState ridgeBison = TerritoryState(
                bison,
                ParkContentIds.VisitorRidgeParcel);
            WildlifeTerritorySaveState meadowBison = TerritoryState(
                bison,
                ParkContentIds.QuietMeadowParcel);
            float ridgeBefore = ridgeBison.Population;
            float meadowBefore = meadowBison.Population;
            harness.Rewilding.Restore(
                state,
                controlledAccessComplete: true,
                currentTick: 0);

            RewildingTickResult result = harness.Tick(1);
            RewildingSaveState migrated = harness.Rewilding.Capture();
            WildlifeSpeciesSaveState migratedBison = SpeciesState(
                migrated,
                WildlifeSpecies.Bison);

            Assert.That(result.MigrationOccurred, Is.True);
            Assert.That(result.MigrationMessage, Does.Contain("Bison"));
            Assert.That(
                TerritoryState(
                    migratedBison,
                    ParkContentIds.VisitorRidgeParcel).Population,
                Is.LessThan(ridgeBefore));
            Assert.That(
                TerritoryState(
                    migratedBison,
                    ParkContentIds.QuietMeadowParcel).Population,
                Is.GreaterThan(meadowBefore));
            Assert.That(migrated.MigrationsCompleted, Is.EqualTo(1));
            Assert.That(harness.Snapshot(1).HasObservedMigration, Is.True);
        }

        [Test]
        public void HabitatSurvey_RevealsDiagnosisAndOpticsForecast()
        {
            Harness harness = new Harness();
            harness.Rewilding.Begin(0);

            Assert.That(
                harness.Rewilding.TryStartProject(
                    RestorationProjectKind.HabitatSurvey,
                    ParkContentIds.QuietMeadowParcel,
                    0,
                    harness.Access.CreateSnapshot(0),
                    sharedCrewAvailable: true,
                    ResearchUpgrade.HabitatScience,
                    out string reason),
                Is.True,
                reason);
            int duration = RewildingSystem.ProjectDurationTicks(
                RestorationProjectKind.HabitatSurvey);
            RewildingTickResult result = default;
            for (long tick = 1; tick <= duration; tick++)
            {
                result = harness.Tick(tick);
            }

            RewildingSnapshot diagnosed = harness.Snapshot(
                duration,
                ResearchUpgrade.HabitatScience);
            RewildingSnapshot forecast = harness.Snapshot(
                duration,
                ResearchUpgrade.HabitatScience |
                ResearchUpgrade.FieldOptics);

            Assert.That(result.ProjectCompleted, Is.True);
            Assert.That(diagnosed.HasSurveyedHabitat, Is.True);
            Assert.That(
                diagnosed.Parcel(ParkContentIds.QuietMeadowParcel)
                    .DiagnosisVisible,
                Is.True);
            Assert.That(
                diagnosed.Wildlife(WildlifeSpecies.Elk).DiagnosisVisible,
                Is.True);
            Assert.That(
                diagnosed.Wildlife(WildlifeSpecies.Elk).ForecastVisible,
                Is.False);
            Assert.That(
                forecast.Wildlife(WildlifeSpecies.Elk).ForecastVisible,
                Is.True);
        }

        [Test]
        public void SaveJsonRoundTrip_PreservesActiveProjectGoalsAndWildlife()
        {
            Harness original = new Harness();
            original.Rewilding.Begin(0);
            original.SetPermit(
                ParkContentIds.QuietMeadowParcel,
                AccessPermitPlan.ConservationPass);
            Assert.That(
                original.Rewilding.TrySetGoal(
                    ParkContentIds.QuietMeadowParcel,
                    HabitatStewardshipGoal.BreedingGround,
                    0,
                    out _),
                Is.True);
            Assert.That(
                original.Rewilding.TryStartProject(
                    RestorationProjectKind.WetlandRepair,
                    ParkContentIds.QuietMeadowParcel,
                    0,
                    original.Access.CreateSnapshot(0),
                    sharedCrewAvailable: true,
                    ResearchUpgrade.HabitatScience,
                    out string reason),
                Is.True,
                reason);
            for (long tick = 1; tick <= 20; tick++)
            {
                original.Tick(tick);
            }

            string json = JsonUtility.ToJson(original.Rewilding.Capture());
            RewildingSaveState roundTrip =
                JsonUtility.FromJson<RewildingSaveState>(json);
            Assert.That(
                RewildingSystem.TryValidate(
                    roundTrip,
                    ParkScenarioCatalog.BisonBasin.Map,
                    out string validationError),
                Is.True,
                validationError);

            Harness restored = new Harness();
            restored.Rewilding.Restore(
                roundTrip,
                controlledAccessComplete: true,
                currentTick: 20);
            string restoredJson =
                JsonUtility.ToJson(restored.Rewilding.Capture());
            RewildingSnapshot snapshot = restored.Snapshot(20);

            Assert.That(restoredJson, Is.EqualTo(json));
            Assert.That(
                snapshot.ActiveProject,
                Is.EqualTo(RestorationProjectKind.WetlandRepair));
            Assert.That(
                snapshot.Parcel(ParkContentIds.QuietMeadowParcel)
                    .StewardshipGoal,
                Is.EqualTo(HabitatStewardshipGoal.BreedingGround));
            Assert.That(snapshot.ProjectProgress, Is.GreaterThan(0f));
            Assert.That(snapshot.Species.Count, Is.EqualTo(3));
        }

        [Test]
        public void SaveValidation_RejectsDuplicateNonFiniteAndBrokenProjectState()
        {
            Harness harness = new Harness();
            harness.Rewilding.Begin(0);

            RewildingSaveState duplicate = harness.Rewilding.Capture();
            duplicate.Parcels[1].ParcelId = duplicate.Parcels[0].ParcelId;
            Assert.That(
                RewildingSystem.TryValidate(
                    duplicate,
                    ParkScenarioCatalog.BisonBasin.Map,
                    out string duplicateError),
                Is.False);
            Assert.That(duplicateError, Does.Contain("area entry"));

            RewildingSaveState nonFinite = harness.Rewilding.Capture();
            nonFinite.Species[0].Territories[0].Population = float.NaN;
            Assert.That(
                RewildingSystem.TryValidate(
                    nonFinite,
                    ParkScenarioCatalog.BisonBasin.Map,
                    out string finiteError),
                Is.False);
            Assert.That(finiteError, Does.Contain("territory entry"));

            RewildingSaveState brokenProject = harness.Rewilding.Capture();
            brokenProject.ActiveProjectKind =
                (int)RestorationProjectKind.NativeReseeding;
            brokenProject.ProjectParcelId = string.Empty;
            brokenProject.ProjectStartedAtTick = 10;
            brokenProject.ProjectCompletesAtTick = 5;
            Assert.That(
                RewildingSystem.TryValidate(
                    brokenProject,
                    ParkScenarioCatalog.BisonBasin.Map,
                    out string projectError),
                Is.False);
            Assert.That(projectError, Does.Contain("active project"));
        }

        private static void AssertBalances(
            ParkEconomy economy,
            int cash,
            int sparks,
            int scrap)
        {
            Assert.That(economy.Cash, Is.EqualTo(cash));
            Assert.That(economy.Sparks, Is.EqualTo(sparks));
            Assert.That(economy.Scrap, Is.EqualTo(scrap));
        }

        private static RewildingParcelSaveState ParcelState(
            RewildingSaveState state,
            string parcelId)
        {
            for (int i = 0; i < state.Parcels.Count; i++)
            {
                if (state.Parcels[i].ParcelId == parcelId)
                {
                    return state.Parcels[i];
                }
            }

            Assert.Fail($"Missing Rewilding parcel '{parcelId}'.");
            return null;
        }

        private static WildlifeSpeciesSaveState SpeciesState(
            RewildingSaveState state,
            WildlifeSpecies species)
        {
            for (int i = 0; i < state.Species.Count; i++)
            {
                if (state.Species[i].Species == (int)species)
                {
                    return state.Species[i];
                }
            }

            Assert.Fail($"Missing Rewilding species '{species}'.");
            return null;
        }

        private static WildlifeTerritorySaveState TerritoryState(
            WildlifeSpeciesSaveState species,
            string parcelId)
        {
            for (int i = 0; i < species.Territories.Count; i++)
            {
                if (species.Territories[i].ParcelId == parcelId)
                {
                    return species.Territories[i];
                }
            }

            Assert.Fail($"Missing wildlife territory '{parcelId}'.");
            return null;
        }

        private sealed class Harness
        {
            public Harness(
                int cash = 2000,
                int sparks = 20,
                int scrap = 20)
            {
                Map = new ParkMapState(ParkScenarioCatalog.BisonBasin.Map);
                Network =
                    new SteamNetworkModel(ParkScenarioCatalog.BisonBasin.Map);
                Economy = new ParkEconomy(0);
                Economy.Restore(cash, sparks, scrap);
                Geothermal =
                    new LivingGeothermalSystem(Map, Economy, Network);
                Access =
                    new ControlledPublicAccessSystem(Map, Economy, Network);
                Rewilding =
                    new RewildingSystem(Map, Economy, Network);
                Geothermal.Begin(0);
                Access.Begin(0);
            }

            public ParkMapState Map { get; }
            public SteamNetworkModel Network { get; }
            public ParkEconomy Economy { get; }
            public LivingGeothermalSystem Geothermal { get; }
            public ControlledPublicAccessSystem Access { get; }
            public RewildingSystem Rewilding { get; }

            public RewildingTickResult Tick(
                long tick,
                bool controlledAccessComplete = true,
                ResearchUpgrade research = ResearchUpgrade.HabitatScience,
                int bisonViews = 1,
                int foxViews = 1,
                int elkViews = 1)
            {
                return Rewilding.Tick(
                    ParkTuning.SimulationStep,
                    tick,
                    controlledAccessComplete,
                    60f,
                    erupted: false,
                    Geothermal.CreateSnapshot(tick),
                    Access.CreateSnapshot(tick),
                    research,
                    bisonViews,
                    foxViews,
                    elkViews);
            }

            public RewildingSnapshot Snapshot(
                long tick,
                ResearchUpgrade research =
                    ResearchUpgrade.HabitatScience)
            {
                return Rewilding.CreateSnapshot(
                    tick,
                    60f,
                    Geothermal.CreateSnapshot(tick),
                    Access.CreateSnapshot(tick),
                    research,
                    bisonViews: 1,
                    foxViews: 1,
                    elkViews: 1);
            }

            public void SetPermit(
                string parcelId,
                AccessPermitPlan plan)
            {
                Assert.That(
                    Access.TrySetPermitPlan(
                        parcelId,
                        plan,
                        0,
                        out string reason),
                    Is.True,
                    reason);
            }
        }
    }
}

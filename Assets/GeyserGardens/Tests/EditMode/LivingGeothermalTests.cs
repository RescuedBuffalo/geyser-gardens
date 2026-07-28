using GeyserGardens.Core;
using NUnit.Framework;

namespace GeyserGardens.Tests
{
    public sealed class LivingGeothermalTests
    {
        [Test]
        public void Begin_CreatesTwoReadableDistrictsAndForecasts()
        {
            CreateSystem(
                1000,
                10,
                out _,
                out _,
                out LivingGeothermalSystem system);

            system.Begin(40);
            LivingGeothermalSnapshot snapshot = system.CreateSnapshot(40);

            Assert.That(snapshot.IsAvailable, Is.True);
            Assert.That(snapshot.Districts.Count, Is.EqualTo(2));
            Assert.That(
                snapshot.District(ParkContentIds.VisitorRidgeParcel).OperatingMode,
                Is.EqualTo(DistrictOperatingMode.Balanced));
            Assert.That(
                snapshot.District(ParkContentIds.QuietMeadowParcel).Temperature,
                Is.GreaterThan(60f));
            Assert.That(snapshot.NextOperatingCost, Is.EqualTo(16));
            Assert.That(snapshot.NextOperatingCostSeconds, Is.EqualTo(20f));
        }

        [Test]
        public void HotAndConservation_CreateDifferentNetworkTourismAndHabitatTradeoffs()
        {
            CreateSystem(
                1000,
                10,
                out ParkMapState map,
                out SteamNetworkModel network,
                out LivingGeothermalSystem system);
            map.SetAccessPolicy(
                ParkContentIds.VisitorRidgeParcel,
                ParcelAccessPolicy.Open);
            map.SetAccessPolicy(
                ParkContentIds.QuietMeadowParcel,
                ParcelAccessPolicy.Open);
            PlaceConnectedHub(network, new GridCoord(-1, 0), new GridCoord(-2, 0));
            PlaceConnectedHub(network, new GridCoord(1, 0), new GridCoord(2, 0));
            system.Begin(0);

            Assert.That(
                system.TrySetMode(
                    ParkContentIds.VisitorRidgeParcel,
                    DistrictOperatingMode.RunHot,
                    0,
                    out string hotReason),
                Is.True,
                hotReason);
            Assert.That(
                system.TrySetMode(
                    ParkContentIds.QuietMeadowParcel,
                    DistrictOperatingMode.Conservation,
                    0,
                    out string coolReason),
                Is.True,
                coolReason);

            ParcelSnapshot ridgeBefore =
                map.GetSnapshot(ParkContentIds.VisitorRidgeParcel);
            ParcelSnapshot meadowBefore =
                map.GetSnapshot(ParkContentIds.QuietMeadowParcel);
            for (long tick = 1; tick <= 50; tick++)
            {
                system.Tick(ParkTuning.SimulationStep, tick, true);
            }

            LivingGeothermalSnapshot snapshot = system.CreateSnapshot(50);
            GeothermalDistrictSnapshot ridge =
                snapshot.District(ParkContentIds.VisitorRidgeParcel);
            GeothermalDistrictSnapshot meadow =
                snapshot.District(ParkContentIds.QuietMeadowParcel);
            Assert.That(ridge.PressurePerSecond, Is.Positive);
            Assert.That(meadow.PressurePerSecond, Is.Negative);
            Assert.That(ridge.PowerCapacityAdjustment, Is.EqualTo(1));
            Assert.That(meadow.PowerCapacityAdjustment, Is.EqualTo(-1));
            Assert.That(ridge.Output, Is.GreaterThan(meadow.Output));
            Assert.That(
                map.GetSnapshot(ParkContentIds.VisitorRidgeParcel).Habitat,
                Is.LessThan(ridgeBefore.Habitat));
            Assert.That(
                map.GetSnapshot(ParkContentIds.QuietMeadowParcel).Habitat,
                Is.GreaterThan(meadowBefore.Habitat));
            Assert.That(snapshot.TourismMultiplier, Is.EqualTo(1.04f).Within(0.001f));
        }

        [Test]
        public void Inspection_UsesOneCrewAndPersistsExactForecastWindow()
        {
            CreateSystem(
                1000,
                10,
                out ParkMapState map,
                out SteamNetworkModel network,
                out LivingGeothermalSystem system);
            system.Begin(0);

            Assert.That(
                system.TryAssignCrew(
                    DistrictCrewTaskKind.Inspection,
                    ParkContentIds.VisitorRidgeParcel,
                    0,
                    out string reason),
                Is.True,
                reason);
            Assert.That(
                system.TryAssignCrew(
                    DistrictCrewTaskKind.Inspection,
                    ParkContentIds.QuietMeadowParcel,
                    1,
                    out string busyReason),
                Is.False);
            Assert.That(busyReason, Does.Contain("ranger crew"));

            LivingGeothermalSaveState saved = system.Capture();
            ParkEconomy restoredEconomy = new ParkEconomy(975);
            LivingGeothermalSystem restored =
                new LivingGeothermalSystem(map, restoredEconomy, network);
            restored.Restore(saved, true, 50);
            Assert.That(
                restored.CreateSnapshot(50).CrewSecondsRemaining,
                Is.EqualTo(5f).Within(0.01f));

            LivingGeothermalTickResult result =
                restored.Tick(ParkTuning.SimulationStep, 75, true);
            GeothermalDistrictSnapshot ridge =
                restored.CreateSnapshot(75).District(
                    ParkContentIds.VisitorRidgeParcel);
            Assert.That(result.CrewCompleted, Is.True);
            Assert.That(ridge.IsInspectionCurrent, Is.True);
            Assert.That(ridge.InspectionSecondsRemaining, Is.EqualTo(60f));
            Assert.That(restored.CreateSnapshot(75).HasCompletedInspection, Is.True);
        }

        [Test]
        public void EmergencyRelief_CutsPressureWithLocalEcologicalCostAndCooldown()
        {
            CreateSystem(
                1000,
                10,
                out ParkMapState map,
                out SteamNetworkModel network,
                out LivingGeothermalSystem system);
            system.Begin(0);
            network.SetPressureForTests(72f);
            ParcelSnapshot before =
                map.GetSnapshot(ParkContentIds.QuietMeadowParcel);

            Assert.That(
                system.TryEmergencyRelief(
                    ParkContentIds.QuietMeadowParcel,
                    10,
                    out string reason),
                Is.True,
                reason);
            ParcelSnapshot after =
                map.GetSnapshot(ParkContentIds.QuietMeadowParcel);

            Assert.That(network.Pressure, Is.EqualTo(52f).Within(0.01f));
            Assert.That(after.Stability, Is.LessThan(before.Stability));
            Assert.That(after.Habitat, Is.LessThan(before.Habitat));
            Assert.That(after.Disturbance, Is.GreaterThan(before.Disturbance));
            Assert.That(
                system.TryEmergencyRelief(
                    ParkContentIds.QuietMeadowParcel,
                    11,
                    out string cooldown),
                Is.False);
            Assert.That(cooldown, Does.Contain("cooling down"));
            Assert.That(system.CreateSnapshot(11).HasRespondedToRisk, Is.True);
        }

        [Test]
        public void Automation_ReservesPowerAndChoosesModesByExplicitPriority()
        {
            CreateSystem(
                1000,
                10,
                out ParkMapState map,
                out _,
                out LivingGeothermalSystem system);
            map.SetAccessPolicy(
                ParkContentIds.VisitorRidgeParcel,
                ParcelAccessPolicy.Open);
            map.SetAccessPolicy(
                ParkContentIds.QuietMeadowParcel,
                ParcelAccessPolicy.Closed);
            system.Begin(0);

            Assert.That(
                system.TrySetAutomationPriority(
                    GeothermalAutomationPriority.Tourism,
                    0,
                    out string reason),
                Is.True,
                reason);
            LivingGeothermalTickResult tick =
                system.Tick(ParkTuning.SimulationStep, 1, true);
            LivingGeothermalSnapshot snapshot = system.CreateSnapshot(1);

            Assert.That(tick.AutomationChanged, Is.True);
            Assert.That(snapshot.AdditionalPowerDemand, Is.EqualTo(1));
            Assert.That(
                snapshot.District(
                    ParkContentIds.VisitorRidgeParcel).OperatingMode,
                Is.EqualTo(DistrictOperatingMode.RunHot));
            Assert.That(
                snapshot.District(
                    ParkContentIds.QuietMeadowParcel).OperatingMode,
                Is.EqualTo(DistrictOperatingMode.Balanced));
            Assert.That(snapshot.HasChosenAutomation, Is.True);
        }

        [Test]
        public void OperatingShortfall_ForcesSafeModeAndDebtCanBeRecovered()
        {
            CreateSystem(
                0,
                0,
                out ParkMapState map,
                out SteamNetworkModel network,
                out LivingGeothermalSystem system,
                out ParkEconomy economy);
            system.Begin(0);

            LivingGeothermalTickResult result =
                system.Tick(ParkTuning.SimulationStep, 100, true);
            LivingGeothermalSnapshot snapshot = system.CreateSnapshot(100);
            Assert.That(result.OperatingCostFailed, Is.True);
            Assert.That(snapshot.OperatingDebt, Is.EqualTo(16));
            Assert.That(
                snapshot.District(
                    ParkContentIds.VisitorRidgeParcel).OperatingMode,
                Is.EqualTo(DistrictOperatingMode.Conservation));
            Assert.That(
                system.TrySetMode(
                    ParkContentIds.VisitorRidgeParcel,
                    DistrictOperatingMode.RunHot,
                    101,
                    out string debtReason),
                Is.False);
            Assert.That(debtReason, Does.Contain("geyser upkeep"));

            LivingGeothermalSaveState saved = system.Capture();
            saved.NextOperatingCostTick = 102;
            saved.TutorialFlags =
                LivingGeothermalSystem.ChoseModeFlag |
                LivingGeothermalSystem.CompletedInspectionFlag |
                LivingGeothermalSystem.RespondedToRiskFlag |
                LivingGeothermalSystem.ChoseAutomationFlag;
            economy.Restore(100, 0, 0);
            LivingGeothermalSystem restored =
                new LivingGeothermalSystem(map, economy, network);
            restored.Restore(saved, true, 101);
            Assert.That(
                restored.TryPayOperatingDebt(out string payReason),
                Is.True,
                payReason);
            Assert.That(restored.CreateSnapshot(101).OperatingDebt, Is.Zero);
            Assert.That(economy.Cash, Is.EqualTo(84));

            restored.Tick(ParkTuning.SimulationStep, 102, true);
            Assert.That(
                restored.CreateSnapshot(102).IsTutorialComplete,
                Is.True);

            ParkSimulation facade = new ParkSimulation();
            ParkSaveData campaign = facade.CaptureSave();
            campaign.BasinCertified = true;
            campaign.FirstReopening = new FirstReopeningSaveState
            {
                Initialized = true,
                Complete = true,
                Phase = (int)FirstReopeningPhase.Complete,
                CommittedParcelId = ParkContentIds.VisitorRidgeParcel,
                SurgesResolved = ParkTuning.FirstReopeningSurgeCount
            };
            campaign.LivingGeothermal = restored.Capture();
            facade.Restore(campaign);
            Assert.That(
                facade.CurrentCoachTutorial.Title,
                Is.EqualTo("Choose Where the Park Grows"),
                "The living range milestone must follow the restored meadow.");
            Assert.That(
                facade.ControlledPublicAccess.IsAvailable,
                Is.True);
        }

        private static void CreateSystem(
            int cash,
            int scrap,
            out ParkMapState map,
            out SteamNetworkModel network,
            out LivingGeothermalSystem system)
        {
            CreateSystem(
                cash,
                scrap,
                out map,
                out network,
                out system,
                out _);
        }

        private static void CreateSystem(
            int cash,
            int scrap,
            out ParkMapState map,
            out SteamNetworkModel network,
            out LivingGeothermalSystem system,
            out ParkEconomy economy)
        {
            map = new ParkMapState(ParkScenarioCatalog.BisonBasin.Map);
            network = new SteamNetworkModel(ParkScenarioCatalog.BisonBasin.Map);
            economy = new ParkEconomy(0);
            economy.Restore(cash, 0, scrap);
            system = new LivingGeothermalSystem(map, economy, network);
        }

        private static void PlaceConnectedHub(
            SteamNetworkModel network,
            GridCoord pipeCell,
            GridCoord hubCell)
        {
            Assert.That(
                network.TryPlace(
                    BuildKind.Pipe,
                    pipeCell,
                    0,
                    out _,
                    out string pipeReason),
                Is.True,
                pipeReason);
            Assert.That(
                network.TryPlace(
                    BuildKind.PowerHub,
                    hubCell,
                    0,
                    out _,
                    out string hubReason),
                Is.True,
                hubReason);
        }
    }
}

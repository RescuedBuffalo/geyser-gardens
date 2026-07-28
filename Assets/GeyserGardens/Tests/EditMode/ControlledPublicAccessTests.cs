using System.IO;
using GeyserGardens.Core;
using NUnit.Framework;

namespace GeyserGardens.Tests
{
    public sealed class ControlledPublicAccessTests
    {
        [Test]
        public void Begin_CreatesTwoReadableRoutesAndRecurringCost()
        {
            CreateSystem(
                1000,
                out _,
                out _,
                out ControlledPublicAccessSystem system,
                out _);

            system.Begin(20);
            ControlledPublicAccessSnapshot snapshot =
                system.CreateSnapshot(20);

            Assert.That(snapshot.IsAvailable, Is.True);
            Assert.That(snapshot.Districts.Count, Is.EqualTo(2));
            Assert.That(
                snapshot.District(ParkContentIds.VisitorRidgeParcel).PermitPlan,
                Is.EqualTo(AccessPermitPlan.OpenAdmission));
            Assert.That(
                snapshot.District(ParkContentIds.QuietMeadowParcel).ScenicValue,
                Is.GreaterThan(
                    snapshot.District(
                        ParkContentIds.VisitorRidgeParcel).ScenicValue));
            Assert.That(snapshot.NextOperatingCost, Is.EqualTo(8));
            Assert.That(snapshot.NextOperatingCostSeconds, Is.EqualTo(20f));
        }

        [Test]
        public void OpenAdmissionAndConservationPass_CreateOpposingTradeoffs()
        {
            CreateSystem(
                1000,
                out ParkMapState map,
                out _,
                out ControlledPublicAccessSystem system,
                out _);
            system.Begin(0);
            Assert.That(
                system.TrySetPermitPlan(
                    ParkContentIds.QuietMeadowParcel,
                    AccessPermitPlan.ConservationPass,
                    0,
                    out string reason),
                Is.True,
                reason);
            ParcelSnapshot ridgeBefore =
                map.GetSnapshot(ParkContentIds.VisitorRidgeParcel);
            ParcelSnapshot meadowBefore =
                map.GetSnapshot(ParkContentIds.QuietMeadowParcel);

            for (long tick = 1; tick <= 75; tick++)
            {
                system.Tick(
                    ParkTuning.SimulationStep,
                    tick,
                    true,
                    Visitors(3, 12),
                    false);
            }

            ControlledPublicAccessSnapshot snapshot =
                system.CreateSnapshot(75);
            PublicAccessDistrictSnapshot ridge =
                snapshot.District(ParkContentIds.VisitorRidgeParcel);
            PublicAccessDistrictSnapshot meadow =
                snapshot.District(ParkContentIds.QuietMeadowParcel);
            Assert.That(ridge.Queue, Is.GreaterThan(meadow.Queue));
            Assert.That(ridge.RouteLoad, Is.GreaterThan(meadow.RouteLoad));
            Assert.That(ridge.SpendingMultiplier, Is.GreaterThan(meadow.SpendingMultiplier));
            Assert.That(
                map.GetSnapshot(ParkContentIds.VisitorRidgeParcel).Disturbance,
                Is.GreaterThan(ridgeBefore.Disturbance));
            Assert.That(
                map.GetSnapshot(ParkContentIds.QuietMeadowParcel).Habitat,
                Is.GreaterThan(meadowBefore.Habitat));
            Assert.That(snapshot.HasConfiguredPermits, Is.True);
        }

        [Test]
        public void StaffingAndShuttle_ReservePowerSpendCashAndCreateDemand()
        {
            CreateSystem(
                200,
                out _,
                out _,
                out ControlledPublicAccessSystem system,
                out ParkEconomy economy);
            system.Begin(0);

            Assert.That(
                system.TrySetStaffingPriority(
                    AccessStaffingPriority.Balanced,
                    0,
                    out string staffingReason),
                Is.True,
                staffingReason);
            Assert.That(
                system.TryDispatchShuttle(0, out string shuttleReason),
                Is.True,
                shuttleReason);
            ControlledPublicAccessSnapshot snapshot =
                system.CreateSnapshot(0);

            Assert.That(snapshot.AdditionalPowerDemand, Is.EqualTo(1));
            Assert.That(snapshot.AdditionalVisitors, Is.EqualTo(6));
            Assert.That(snapshot.IsShuttleWaveActive, Is.True);
            Assert.That(snapshot.HasStaffedAccess, Is.True);
            Assert.That(snapshot.HasDispatchedShuttle, Is.True);
            Assert.That(economy.Cash, Is.EqualTo(170));
            Assert.That(
                system.TryDispatchShuttle(1, out string cooldownReason),
                Is.False);
            Assert.That(cooldownReason, Does.Contain("opens in"));
        }

        [Test]
        public void EmergencyClosure_EvacuatesThenRecoversWithoutTrappingAccess()
        {
            CreateSystem(
                500,
                out _,
                out _,
                out ControlledPublicAccessSystem system,
                out _);
            system.Begin(0);
            Assert.That(
                system.TrySetStaffingPriority(
                    AccessStaffingPriority.Balanced,
                    0,
                    out _),
                Is.True);
            Assert.That(system.TryDispatchShuttle(0, out _), Is.True);
            Assert.That(
                system.TryEmergencyClosure(
                    5,
                    35f,
                    0,
                    out string reason),
                Is.True,
                reason);

            ControlledPublicAccessSnapshot closed =
                system.CreateSnapshot(5);
            Assert.That(closed.IsEmergencyClosure, Is.True);
            Assert.That(
                closed.District(ParkContentIds.VisitorRidgeParcel).AdmissionCap,
                Is.Zero);

            ControlledPublicAccessTickResult closureEnd =
                system.Tick(
                    ParkTuning.SimulationStep,
                    65,
                    true,
                    Visitors(0, 10),
                    false);
            Assert.That(closureEnd.ClosureEnded, Is.True);
            Assert.That(system.CreateSnapshot(65).IsRecovery, Is.True);

            ControlledPublicAccessTickResult recovered =
                system.Tick(
                    ParkTuning.SimulationStep,
                    115,
                    true,
                    Visitors(0, 10),
                    false);
            Assert.That(recovered.RecoveryCompleted, Is.True);
            Assert.That(system.CreateSnapshot(115).IsRecovery, Is.False);
            Assert.That(system.CreateSnapshot(115).HasRecoveredClosure, Is.True);
        }

        [Test]
        public void OperatingShortfall_ForcesConservationAndDebtCanBeRecovered()
        {
            CreateSystem(
                0,
                out _,
                out _,
                out ControlledPublicAccessSystem system,
                out ParkEconomy economy);
            system.Begin(0);
            Assert.That(
                system.TrySetStaffingPriority(
                    AccessStaffingPriority.Balanced,
                    0,
                    out _),
                Is.True);

            ControlledPublicAccessTickResult result =
                system.Tick(
                    ParkTuning.SimulationStep,
                    100,
                    true,
                    Visitors(2, 10),
                    false);
            ControlledPublicAccessSnapshot snapshot =
                system.CreateSnapshot(100);

            Assert.That(result.OperatingCostFailed, Is.True);
            Assert.That(snapshot.OperatingDebt, Is.EqualTo(14));
            Assert.That(
                snapshot.District(ParkContentIds.VisitorRidgeParcel).PermitPlan,
                Is.EqualTo(AccessPermitPlan.ConservationPass));
            Assert.That(snapshot.StaffingPriority, Is.EqualTo(AccessStaffingPriority.Unstaffed));
            Assert.That(
                system.TrySetPermitPlan(
                    ParkContentIds.VisitorRidgeParcel,
                    AccessPermitPlan.OpenAdmission,
                    101,
                    out string debtReason),
                Is.False);
            Assert.That(debtReason, Does.Contain("trail upkeep"));

            economy.Restore(100, 0, 0);
            Assert.That(system.TryPayOperatingDebt(out string payReason), Is.True, payReason);
            Assert.That(system.CreateSnapshot(101).OperatingDebt, Is.Zero);
            Assert.That(economy.Cash, Is.EqualTo(86));
        }

        [Test]
        public void SaveMigrationAndCompletedTutorial_ReturnCoachToCampaign()
        {
            ParkSimulation simulation = new ParkSimulation();
            ParkSaveData save = simulation.CaptureSave();
            save.BasinCertified = true;
            save.FirstReopening = CompletedReopening();
            save.LivingGeothermal = CompletedGeothermal();
            save.ControlledPublicAccess = CompletedAccess();
            simulation.Restore(save);

            Assert.That(simulation.ControlledPublicAccess.IsAvailable, Is.True);
            Assert.That(simulation.ControlledPublicAccess.IsTutorialComplete, Is.True);
            Assert.That(
                simulation.CurrentCoachTutorial.Title,
                Is.EqualTo("Choose Where the Park Grows"));
            Assert.That(
                simulation.CaptureSave().ControlledPublicAccess.Districts.Count,
                Is.EqualTo(2));

            string path = Path.Combine(
                Path.GetTempPath(),
                $"geyser-gardens-access-{System.Guid.NewGuid():N}.json");
            try
            {
                ParkSaveData legacy = simulation.CaptureSave();
                legacy.ContentVersion =
                    ParkContentIds.LivingGeothermalContentVersion;
                legacy.ControlledPublicAccess = null;
                ParkSaveService service = new ParkSaveService(path);
                Assert.That(service.TrySave(legacy, out string saveReason), Is.True, saveReason);
                Assert.That(
                    legacy.ContentVersion,
                    Is.EqualTo(ParkContentIds.CurrentBisonBasinContentVersion));
                Assert.That(legacy.ControlledPublicAccess, Is.Not.Null);
                Assert.That(legacy.Rewilding, Is.Not.Null);
            }
            finally
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        }

        private static void CreateSystem(
            int cash,
            out ParkMapState map,
            out SteamNetworkModel network,
            out ControlledPublicAccessSystem system,
            out ParkEconomy economy)
        {
            map = new ParkMapState(ParkScenarioCatalog.BisonBasin.Map);
            network = new SteamNetworkModel(ParkScenarioCatalog.BisonBasin.Map);
            economy = new ParkEconomy(0);
            economy.Restore(cash, 0, 0);
            system = new ControlledPublicAccessSystem(map, economy, network);
        }

        private static ParkWorldSnapshot Visitors(int committed, int total)
        {
            return new ParkWorldSnapshot(
                committed,
                70f,
                20f,
                0,
                false,
                false,
                false,
                committed,
                total);
        }

        private static FirstReopeningSaveState CompletedReopening()
        {
            return new FirstReopeningSaveState
            {
                Initialized = true,
                Complete = true,
                Phase = (int)FirstReopeningPhase.Complete,
                CommittedParcelId = ParkContentIds.VisitorRidgeParcel,
                SurgesResolved = ParkTuning.FirstReopeningSurgeCount
            };
        }

        private static LivingGeothermalSaveState CompletedGeothermal()
        {
            return new LivingGeothermalSaveState
            {
                Initialized = true,
                TutorialFlags =
                    LivingGeothermalSystem.ChoseModeFlag |
                    LivingGeothermalSystem.CompletedInspectionFlag |
                    LivingGeothermalSystem.RespondedToRiskFlag |
                    LivingGeothermalSystem.ChoseAutomationFlag |
                    LivingGeothermalSystem.SustainedOperationsFlag,
                Districts =
                {
                    new GeothermalDistrictSaveState
                    {
                        ParcelId = ParkContentIds.VisitorRidgeParcel,
                        OperatingMode = (int)DistrictOperatingMode.Balanced
                    },
                    new GeothermalDistrictSaveState
                    {
                        ParcelId = ParkContentIds.QuietMeadowParcel,
                        OperatingMode = (int)DistrictOperatingMode.Conservation
                    }
                }
            };
        }

        private static ControlledPublicAccessSaveState CompletedAccess()
        {
            return new ControlledPublicAccessSaveState
            {
                Initialized = true,
                StaffingPriority = (int)AccessStaffingPriority.Balanced,
                TutorialFlags =
                    ControlledPublicAccessSystem.ConfiguredPermitsFlag |
                    ControlledPublicAccessSystem.StaffedAccessFlag |
                    ControlledPublicAccessSystem.DispatchedShuttleFlag |
                    ControlledPublicAccessSystem.RecoveredClosureFlag |
                    ControlledPublicAccessSystem.SustainedAccessFlag,
                OperatingCyclesPaid = 1,
                ShuttleWavesDispatched = 1,
                EmergencyClosures = 1,
                Districts =
                {
                    new PublicAccessDistrictSaveState
                    {
                        ParcelId = ParkContentIds.VisitorRidgeParcel,
                        PermitPlan = (int)AccessPermitPlan.OpenAdmission,
                        RouteLoad = 45f
                    },
                    new PublicAccessDistrictSaveState
                    {
                        ParcelId = ParkContentIds.QuietMeadowParcel,
                        PermitPlan = (int)AccessPermitPlan.ConservationPass,
                        RouteLoad = 20f
                    }
                }
            };
        }
    }
}

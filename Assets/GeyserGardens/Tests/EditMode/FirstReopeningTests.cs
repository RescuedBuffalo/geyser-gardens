using System;
using System.IO;
using GeyserGardens.Core;
using NUnit.Framework;

namespace GeyserGardens.Tests
{
    public sealed class FirstReopeningTests
    {
        [Test]
        public void BeginAndCommit_CreateOneWayParcelChoiceAndForecast()
        {
            ParkMapState map =
                new ParkMapState(ParkScenarioCatalog.BisonBasin.Map);
            FirstReopeningSystem reopening =
                new FirstReopeningSystem(map, new ParkEconomy(700));

            reopening.Begin(25);

            Assert.That(reopening.IsActive, Is.True);
            Assert.That(
                map.GetSnapshot(ParkContentIds.VisitorRidgeParcel).AccessPolicy,
                Is.EqualTo(ParcelAccessPolicy.Closed));
            Assert.That(
                map.GetSnapshot(ParkContentIds.QuietMeadowParcel).AccessPolicy,
                Is.EqualTo(ParcelAccessPolicy.Closed));
            Assert.That(
                reopening.TryCommitParcel(
                    ParkContentIds.VisitorRidgeParcel,
                    25,
                    out string reason),
                Is.True,
                reason);
            Assert.That(
                reopening.TryCommitParcel(
                    ParkContentIds.QuietMeadowParcel,
                    25,
                    out _),
                Is.False);

            FirstReopeningSnapshot snapshot = reopening.CreateSnapshot(25);
            Assert.That(snapshot.Phase, Is.EqualTo(FirstReopeningPhase.ForecastOne));
            Assert.That(
                snapshot.PhaseSecondsRemaining,
                Is.EqualTo(150f).Within(0.01f));
            Assert.That(
                map.GetSnapshot(ParkContentIds.VisitorRidgeParcel).AccessPolicy,
                Is.EqualTo(ParcelAccessPolicy.Restricted));
            Assert.That(
                map.GetSnapshot(ParkContentIds.QuietMeadowParcel).AccessPolicy,
                Is.EqualTo(ParcelAccessPolicy.Closed));
        }

        [Test]
        public void OneFieldCrew_RejectsConcurrencyAndPersistsRemainingWork()
        {
            ParkMapState map =
                new ParkMapState(ParkScenarioCatalog.BisonBasin.Map);
            ParkEconomy economy = new ParkEconomy(700);
            FirstReopeningSystem reopening =
                new FirstReopeningSystem(map, economy);
            reopening.Begin(0);
            Assert.That(
                reopening.TryCommitParcel(
                    ParkContentIds.VisitorRidgeParcel,
                    0,
                    out _),
                Is.True);
            Assert.That(
                reopening.TryAssignCrew(
                    FieldCrewTaskKind.StabilizeGround,
                    ParkContentIds.VisitorRidgeParcel,
                    0,
                    out string reason),
                Is.True,
                reason);
            Assert.That(economy.Cash, Is.EqualTo(640));
            Assert.That(
                reopening.TryAssignCrew(
                    FieldCrewTaskKind.RestoreHabitat,
                    ParkContentIds.QuietMeadowParcel,
                    1,
                    out string busyReason),
                Is.False);
            Assert.That(busyReason, Does.Contain("ranger crew"));

            FirstReopeningSaveState saved = reopening.Capture();
            ParkMapState restoredMap =
                new ParkMapState(ParkScenarioCatalog.BisonBasin.Map);
            restoredMap.Restore(map.Capture());
            FirstReopeningSystem restored =
                new FirstReopeningSystem(restoredMap, new ParkEconomy(640));
            restored.Restore(saved, true, 10, 75);

            Assert.That(
                restored.CreateSnapshot(75).CrewSecondsRemaining,
                Is.EqualTo(15f).Within(0.01f));
            FirstReopeningTickResult result =
                restored.Tick(ParkTuning.SimulationStep, 150, 0);
            Assert.That(result.CrewCompleted, Is.True);
            Assert.That(
                restored.CreateSnapshot(150).CrewTask,
                Is.EqualTo(FieldCrewTaskKind.None));
            Assert.That(
                restoredMap.GetSnapshot(ParkContentIds.VisitorRidgeParcel).Stability,
                Is.GreaterThan(65f));
        }

        [Test]
        public void ReliefRoute_UsesPowerAndSecondForecastDoesNotDoubleDelay()
        {
            ParkMapState map =
                new ParkMapState(ParkScenarioCatalog.BisonBasin.Map);
            FirstReopeningSystem reopening =
                new FirstReopeningSystem(map, new ParkEconomy(700));
            reopening.Begin(0);
            Assert.That(
                reopening.TryCommitParcel(
                    ParkContentIds.QuietMeadowParcel,
                    0,
                    out _),
                Is.True);
            Assert.That(
                reopening.TrySetSurgeRoute(
                    SurgeRoute.ShieldQuietMeadow,
                    20,
                    out string routeReason),
                Is.True,
                routeReason);

            FirstReopeningTickResult start =
                reopening.Tick(ParkTuning.SimulationStep, 750, 0);
            Assert.That(start.SurgeStarted, Is.True);
            Assert.That(start.PressurePerSecond, Is.EqualTo(0.75f).Within(0.001f));
            Assert.That(reopening.AdditionalPowerDemand, Is.EqualTo(2));
            Assert.That(
                reopening.TrySetSurgeRoute(SurgeRoute.Grid, 751, out _),
                Is.False);

            FirstReopeningTickResult resolved = default;
            for (long tick = 751; tick <= 850; tick++)
            {
                resolved = reopening.Tick(ParkTuning.SimulationStep, tick, 0);
            }

            Assert.That(resolved.SurgeResolved, Is.True);
            FirstReopeningSnapshot snapshot = reopening.CreateSnapshot(850);
            Assert.That(snapshot.Phase, Is.EqualTo(FirstReopeningPhase.ForecastTwo));
            Assert.That(
                snapshot.PhaseSecondsRemaining,
                Is.EqualTo(120f).Within(0.01f));
            Assert.That(reopening.AdditionalPowerDemand, Is.Zero);
        }

        [Test]
        public void Certification_RequiresRecoveredOpenParcelAndPaysOnce()
        {
            ParkMapState map =
                new ParkMapState(ParkScenarioCatalog.BisonBasin.Map);
            map.ApplyMetricDelta(
                ParkContentIds.VisitorRidgeParcel,
                15f,
                10f,
                -10f);
            map.SetAccessPolicy(
                ParkContentIds.VisitorRidgeParcel,
                ParcelAccessPolicy.Open);
            ParkEconomy economy = new ParkEconomy(700);
            FirstReopeningSystem reopening =
                new FirstReopeningSystem(map, economy);
            reopening.Restore(
                new FirstReopeningSaveState
                {
                    Initialized = true,
                    Active = true,
                    Phase = (int)FirstReopeningPhase.Certification,
                    CommittedParcelId = ParkContentIds.VisitorRidgeParcel,
                    SurgesResolved = ParkTuning.FirstReopeningSurgeCount,
                    OpenOperationTicks =
                        ParkTuning.FirstReopeningRequiredOpenTicks
                },
                true,
                10,
                1000);

            FirstReopeningTickResult result =
                reopening.Tick(ParkTuning.SimulationStep, 1001, 0);

            Assert.That(result.Certified, Is.True);
            Assert.That(reopening.IsComplete, Is.True);
            Assert.That(economy.Cash, Is.EqualTo(880));
            Assert.That(economy.Sparks, Is.EqualTo(2));
            Assert.That(economy.Scrap, Is.EqualTo(3));
            FirstReopeningTickResult repeated =
                reopening.Tick(ParkTuning.SimulationStep, 1002, 0);
            Assert.That(repeated.Certified, Is.False);
            Assert.That(economy.Cash, Is.EqualTo(880));
        }

        [Test]
        public void FoundationCertifiedSavePastGate_IsGrandfatheredExactlyOnce()
        {
            string path = Path.Combine(
                Path.GetTempPath(),
                $"geyser-gardens-reopening-{Guid.NewGuid():N}.json");
            try
            {
                ParkSaveData legacy = new ParkSimulation().CaptureSave();
                legacy.ContentVersion = ParkContentIds.FoundationContentVersion;
                legacy.BasinCertified = true;
                legacy.ObjectiveIndex = 11;
                legacy.FirstReopening = new FirstReopeningSaveState();
                ParkSaveService service = new ParkSaveService(path);

                Assert.That(
                    service.TrySave(legacy, out string saveError),
                    Is.True,
                    saveError);
                Assert.That(
                    service.TryLoad(out ParkSaveData loaded, out string loadError),
                    Is.True,
                    loadError);
                Assert.That(
                    loaded.ContentVersion,
                    Is.EqualTo(ParkContentIds.CurrentBisonBasinContentVersion));

                ParkSimulation simulation = new ParkSimulation();
                simulation.Restore(loaded);
                Assert.That(simulation.FirstReopening.IsComplete, Is.True);
                Assert.That(
                    simulation.FirstReopening.CommittedParcelId,
                    Is.EqualTo(ParkContentIds.VisitorRidgeParcel));

                int cash = simulation.Cash;
                simulation.Restore(simulation.CaptureSave());
                Assert.That(simulation.Cash, Is.EqualTo(cash));
                Assert.That(simulation.FirstReopening.IsComplete, Is.True);
            }
            finally
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        }
    }
}

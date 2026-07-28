using System;
using System.Collections.Generic;
using System.IO;
using GeyserGardens.Core;
using NUnit.Framework;

namespace GeyserGardens.Tests
{
    public sealed class FoundationTests
    {
        [Test]
        public void BuildContentIds_AreUniqueAndRoundTripEverySerializedKind()
        {
            HashSet<string> ids = new HashSet<string>(StringComparer.Ordinal);

            foreach (BuildKind kind in Enum.GetValues(typeof(BuildKind)))
            {
                string id = ParkContentIds.BuildId(kind);
                Assert.That(ids.Add(id), Is.True, $"Duplicate id {id}.");
                Assert.That(ParkContentIds.TryParseBuildId(id, out BuildKind parsed), Is.True);
                Assert.That(parsed, Is.EqualTo(kind));
            }

            Assert.That(ids.Count, Is.EqualTo(Enum.GetValues(typeof(BuildKind)).Length));
        }

        [Test]
        public void BisonBasinMap_ProvidesStableParcelsAndSharedSpatialQueries()
        {
            ParkMapDefinition map = ParkScenarioCatalog.BisonBasin.Map;

            Assert.That(map.Parcels.Count, Is.EqualTo(3));
            Assert.That(map.ParcelAt(new GridCoord(0, -7)).Id, Is.EqualTo("trailhead"));
            Assert.That(map.ParcelAt(new GridCoord(-5, 0)).Id, Is.EqualTo("visitor-ridge"));
            Assert.That(map.ParcelAt(new GridCoord(5, 0)).Id, Is.EqualTo("quiet-meadow"));
            Assert.That(map.IsVisitorPathCell(new GridCoord(5, 7)), Is.True);
            Assert.That(map.IsVisitorPathCell(new GridCoord(5, 5)), Is.False);
            Assert.That(
                map.ParcelAt(new GridCoord(-5, 0)).AdjacentParcelIds,
                Does.Contain("quiet-meadow"));
        }

        [Test]
        public void PlacementValidation_IsTheAuthoritativeCommandGate()
        {
            ParkSimulation simulation = new ParkSimulation();
            GridCoord visitorPathCell = new GridCoord(5, 7);

            Assert.That(
                simulation.CanBuild(BuildKind.Pipe, visitorPathCell, out string previewReason),
                Is.False);
            Assert.That(previewReason, Does.Contain("visitor path"));
            Assert.That(
                simulation.TryBuild(
                    BuildKind.Pipe,
                    visitorPathCell,
                    0,
                    out _,
                    out string commandReason),
                Is.False);
            Assert.That(commandReason, Is.EqualTo(previewReason));
            Assert.That(
                simulation.CanBuild(BuildKind.Beacon, visitorPathCell, out _),
                Is.True);
        }

        [Test]
        public void EconomyTransactions_AreAtomicAndAuditable()
        {
            ParkEconomy economy = new ParkEconomy(100);
            ParkResourceCost cost = new ParkResourceCost(50, 2, 1);

            Assert.That(
                economy.TrySpend(
                    cost,
                    EconomyReason.Research,
                    "test-project",
                    out _),
                Is.False);
            Assert.That(economy.Cash, Is.EqualTo(100));
            Assert.That(economy.Sparks, Is.Zero);
            Assert.That(economy.Scrap, Is.Zero);

            economy.Credit(
                ParkResourceKind.ConservationSparks,
                2,
                EconomyReason.FieldOperation,
                "test-operation");
            economy.Credit(
                ParkResourceKind.VoxelScrap,
                1,
                EconomyReason.Salvage,
                "test-salvage");

            Assert.That(
                economy.TrySpend(
                    cost,
                    EconomyReason.Research,
                    "test-project",
                    out _),
                Is.True);
            Assert.That(economy.Cash, Is.EqualTo(50));
            Assert.That(economy.Sparks, Is.Zero);
            Assert.That(economy.Scrap, Is.Zero);
            Assert.That(economy.Transactions.Count, Is.GreaterThanOrEqualTo(6));
            Assert.That(
                economy.Transactions[economy.Transactions.Count - 1].Reason,
                Is.EqualTo(EconomyReason.Research));
        }

        [Test]
        public void MissionProgress_ConvertsLegacyIndexToStableObjectiveIds()
        {
            MissionProgress progress = new MissionProgress();

            progress.Restore(10, null);

            Assert.That(progress.CurrentIndex, Is.EqualTo(10));
            Assert.That(progress.CompletedObjectiveIds.Count, Is.EqualTo(10));
            Assert.That(
                progress.CurrentObjectiveId,
                Is.EqualTo("bison-basin.power-rangers"));

            progress.CompleteCurrent();
            Assert.That(progress.CurrentIndex, Is.EqualTo(11));
            Assert.That(progress.CompletedObjectiveIds.Count, Is.EqualTo(11));
        }

        [Test]
        public void DeterministicState_RestoresTickAndRandomSequence()
        {
            DeterministicSimulationState original =
                new DeterministicSimulationState(12345);
            original.Advance(ParkTuning.SimulationStep * 3f);
            uint first = original.NextUInt();
            long storedRandom = original.SerializedRandomState;

            DeterministicSimulationState restored =
                new DeterministicSimulationState(1);
            restored.Restore(original.Tick, storedRandom);

            Assert.That(original.Tick, Is.EqualTo(3));
            Assert.That(restored.Tick, Is.EqualTo(original.Tick));
            Assert.That(restored.NextUInt(), Is.EqualTo(original.NextUInt()));
            Assert.That(first, Is.Not.Zero);
        }

        [Test]
        public void ParkSnapshot_ExposesStableScenarioMissionAndParcelState()
        {
            ParkSimulation simulation = new ParkSimulation();
            simulation.Tick(
                ParkTuning.SimulationStep,
                new ParkWorldSnapshot(0, 60f, 20f, 0, false, false, false));

            ParkSnapshot snapshot = simulation.CreateSnapshot();

            Assert.That(snapshot.ScenarioId, Is.EqualTo("bison-basin"));
            Assert.That(
                snapshot.ContentVersion,
                Is.EqualTo(ParkContentIds.CurrentBisonBasinContentVersion));
            Assert.That(snapshot.SimulationTick, Is.EqualTo(1));
            Assert.That(
                snapshot.CurrentObjectiveId,
                Is.EqualTo("bison-basin.place-safe-platform"));
            Assert.That(snapshot.Parcels.Count, Is.EqualTo(3));
            Assert.That(snapshot.Cash, Is.EqualTo(ParkTuning.StartingCash));
        }

        [Test]
        public void VersionTwoRoundTrip_PreservesFoundationIdentityAndState()
        {
            string path = Path.Combine(
                Path.GetTempPath(),
                $"geyser-gardens-foundation-{Guid.NewGuid():N}.json");
            try
            {
                ParkSimulation original = new ParkSimulation();
                original.Tick(
                    ParkTuning.SimulationStep * 2f,
                    new ParkWorldSnapshot(0, 60f, 20f, 0, false, false, false));
                ParkSaveData captured = original.CaptureSave();
                captured.Parcels[0].Stability = 11f;

                ParkSaveService service = new ParkSaveService(path);
                Assert.That(service.TrySave(captured, out string saveError), Is.True, saveError);
                Assert.That(service.TryLoad(out ParkSaveData loaded, out string loadError), Is.True, loadError);

                Assert.That(loaded.Version, Is.EqualTo(2));
                Assert.That(loaded.ScenarioId, Is.EqualTo("bison-basin"));
                Assert.That(
                    loaded.ContentVersion,
                    Is.EqualTo(ParkContentIds.CurrentBisonBasinContentVersion));
                Assert.That(loaded.SimulationTick, Is.EqualTo(2));
                Assert.That(loaded.RandomState, Is.Not.Zero);
                Assert.That(loaded.Parcels[0].Stability, Is.EqualTo(11f));

                ParkSimulation restored = new ParkSimulation();
                restored.Restore(loaded);
                Assert.That(restored.SimulationTick, Is.EqualTo(2));
                Assert.That(
                    restored.Map.GetSnapshot("trailhead").Stability,
                    Is.EqualTo(11f));
            }
            finally
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        }

        [Test]
        public void OldVersionTwoSave_DefaultsFoundationFieldsSafely()
        {
            string path = Path.Combine(
                Path.GetTempPath(),
                $"geyser-gardens-old-v2-{Guid.NewGuid():N}.json");
            try
            {
                File.WriteAllText(path, "{\"Version\":2,\"Cash\":700,\"Pressure\":28}");
                ParkSaveService service = new ParkSaveService(path);

                Assert.That(service.TryLoad(out ParkSaveData loaded, out string error), Is.True, error);
                Assert.That(loaded.ScenarioId, Is.EqualTo("bison-basin"));
                Assert.That(
                    loaded.ContentVersion,
                    Is.EqualTo(ParkContentIds.CurrentBisonBasinContentVersion));
                Assert.That(loaded.RandomState, Is.Not.Zero);
                Assert.That(loaded.CompletedObjectiveIds, Is.Empty);
                Assert.That(loaded.Parcels.Count, Is.EqualTo(3));
            }
            finally
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        }

        [Test]
        public void SaveValidation_RejectsUnknownScenarioAndMismatchedBuildId()
        {
            string path = Path.Combine(
                Path.GetTempPath(),
                $"geyser-gardens-invalid-foundation-{Guid.NewGuid():N}.json");
            try
            {
                ParkSaveService service = new ParkSaveService(path);
                ParkSaveData unknownScenario = new ParkSaveData
                {
                    ScenarioId = "unknown-park"
                };
                Assert.That(
                    service.TrySave(unknownScenario, out string scenarioError),
                    Is.False);
                Assert.That(scenarioError, Does.Contain("Unknown scenario"));

                ParkSaveData mismatchedBuild = new ParkSaveData();
                mismatchedBuild.Structures.Add(new StructureState
                {
                    Id = 1,
                    DefinitionId = ParkContentIds.BuildId(BuildKind.PowerHub),
                    Kind = BuildKind.Pipe,
                    Cell = new GridCoord(1, 0)
                });
                Assert.That(
                    service.TrySave(mismatchedBuild, out string buildError),
                    Is.False);
                Assert.That(buildError, Does.Contain("mismatched definition"));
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

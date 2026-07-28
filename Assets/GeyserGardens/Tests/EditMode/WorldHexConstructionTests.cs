using System;
using System.IO;
using GeyserGardens.Core;
using NUnit.Framework;

namespace GeyserGardens.Tests
{
    public sealed class WorldHexConstructionTests
    {
        private static readonly YellowstoneHexCoordinate EastOfSource =
            new YellowstoneHexCoordinate(1, 0);

        [Test]
        public void WorldLand_AllowsBuriedRouteAndOneSurfaceUse()
        {
            ParkSimulation simulation = new ParkSimulation();

            Assert.That(
                simulation.TryBuildOnWorldTile(
                    BuildKind.Pipe,
                    EastOfSource,
                    0,
                    out StructureState pipe,
                    out string pipeReason),
                Is.True,
                pipeReason);
            Assert.That(
                simulation.TryBuildOnWorldTile(
                    BuildKind.PowerHub,
                    EastOfSource,
                    0,
                    out StructureState hub,
                    out string hubReason),
                Is.True,
                hubReason);

            Assert.That(pipe.HasWorldTile, Is.True);
            Assert.That(hub.HasWorldTile, Is.True);
            Assert.That(pipe.WorldTile, Is.EqualTo(EastOfSource));
            Assert.That(hub.WorldTile, Is.EqualTo(EastOfSource));
            Assert.That(pipe.Connected, Is.True);
            Assert.That(hub.Connected, Is.True);

            Assert.That(
                simulation.CanBuildOnWorldTile(
                    BuildKind.ManualVent,
                    EastOfSource,
                    out string occupiedReason),
                Is.False);
            Assert.That(occupiedReason, Does.Contain("primary use"));
            Assert.That(
                simulation.CanBuildOnWorldTile(
                    BuildKind.Pipe,
                    EastOfSource,
                    out string buriedReason),
                Is.False);
            Assert.That(buriedReason, Does.Contain("Steamline"));
        }

        [Test]
        public void LivingParkProject_ClaimsSurfaceButNotBuriedRoute()
        {
            ParkSimulation simulation = new ParkSimulation();
            Assert.That(
                simulation.TryCommitLivingYellowstone(
                    YellowstoneExpansionDirection.NorthWildlifeCorridor,
                    out string commitReason),
                Is.True,
                commitReason);
            ParkSaveData state = simulation.CaptureSave();
            LivingYellowstoneTileSaveState site =
                state.LivingYellowstone.Tiles.Find(
                    tile => tile.Q == 0 && tile.R == 1);
            Assert.That(site, Is.Not.Null);
            site.State = (int)YellowstoneSiteState.Built;
            site.Project =
                (int)YellowstoneSiteProject.QuietViewingShelter;
            simulation.Restore(state);
            YellowstoneHexCoordinate coordinate =
                new YellowstoneHexCoordinate(0, 1);

            Assert.That(
                simulation.CanBuildOnWorldTile(
                    BuildKind.ManualVent,
                    coordinate,
                    out string surfaceReason),
                Is.False);
            Assert.That(surfaceReason, Does.Contain("dedicated"));
            Assert.That(
                simulation.CanBuildOnWorldTile(
                    BuildKind.Pipe,
                    coordinate,
                    out string pipeReason),
                Is.True,
                pipeReason);
        }

        [Test]
        public void SurfaceBuild_ReservesGroundFromLaterRangerWork()
        {
            ParkSimulation simulation = new ParkSimulation();
            Assert.That(
                simulation.TryCommitLivingYellowstone(
                    YellowstoneExpansionDirection.NorthWildlifeCorridor,
                    out string commitReason),
                Is.True,
                commitReason);
            YellowstoneHexCoordinate coordinate =
                new YellowstoneHexCoordinate(0, 1);
            Assert.That(
                simulation.TryBuildOnWorldTile(
                    BuildKind.PowerHub,
                    coordinate,
                    0,
                    out _,
                    out string buildReason),
                Is.True,
                buildReason);

            Assert.That(
                simulation.TryStartLivingYellowstoneWork(
                    coordinate,
                    YellowstoneSiteWorkKind.RestoreLand,
                    out string workReason),
                Is.False);
            Assert.That(workReason, Does.Contain("Remove"));
        }

        [Test]
        public void WorldLand_RoundTripsThroughValidatedSave()
        {
            string path = Path.Combine(
                Path.GetTempPath(),
                $"geyser-gardens-world-hex-{Guid.NewGuid():N}.json");
            try
            {
                ParkSimulation simulation = new ParkSimulation();
                Assert.That(
                    simulation.TryBuildOnWorldTile(
                        BuildKind.Pipe,
                        EastOfSource,
                        2,
                        out StructureState placed,
                        out string reason),
                    Is.True,
                    reason);
                ParkSaveService service = new ParkSaveService(path);
                Assert.That(
                    service.TrySave(
                        simulation.CaptureSave(),
                        out string saveError),
                    Is.True,
                    saveError);
                Assert.That(
                    service.TryLoad(
                        out ParkSaveData loaded,
                        out string loadError),
                    Is.True,
                    loadError);

                ParkSimulation restored = new ParkSimulation();
                restored.Restore(loaded);
                StructureState roundTripped =
                    restored.Network.Find(placed.Id);
                Assert.That(roundTripped, Is.Not.Null);
                Assert.That(roundTripped.HasWorldTile, Is.True);
                Assert.That(roundTripped.WorldTile, Is.EqualTo(EastOfSource));
                Assert.That(roundTripped.RotationQuarterTurns, Is.EqualTo(2));
                Assert.That(
                    loaded.ContentVersion,
                    Is.EqualTo(
                        ParkContentIds.CurrentBisonBasinContentVersion));
            }
            finally
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }

                if (File.Exists(path + ".tmp"))
                {
                    File.Delete(path + ".tmp");
                }
            }
        }

        [Test]
        public void ScaleEraSave_MigratesAsLegacyGridCompatibilityData()
        {
            string path = Path.Combine(
                Path.GetTempPath(),
                $"geyser-gardens-world-hex-migration-{Guid.NewGuid():N}.json");
            try
            {
                ParkSaveData legacy = new ParkSimulation().CaptureSave();
                legacy.ContentVersion =
                    ParkContentIds.LivingYellowstoneScaleContentVersion;
                legacy.Structures.Add(new StructureState
                {
                    Id = 1,
                    DefinitionId = ParkContentIds.BuildId(BuildKind.Pipe),
                    Kind = BuildKind.Pipe,
                    Cell = new GridCoord(1, 0),
                    HasWorldTile = true,
                    WorldQ = 99,
                    WorldR = 99
                });
                File.WriteAllText(path, UnityEngine.JsonUtility.ToJson(legacy));

                ParkSaveService service = new ParkSaveService(path);
                Assert.That(
                    service.TryLoad(
                        out ParkSaveData migrated,
                        out string error),
                    Is.True,
                    error);
                Assert.That(
                    migrated.ContentVersion,
                    Is.EqualTo(
                        ParkContentIds.CurrentBisonBasinContentVersion));
                Assert.That(migrated.Structures[0].HasWorldTile, Is.False);
                Assert.That(
                    migrated.Structures[0].Cell,
                    Is.EqualTo(new GridCoord(1, 0)));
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

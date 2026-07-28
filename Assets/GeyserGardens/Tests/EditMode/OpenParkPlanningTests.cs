using System;
using System.IO;
using System.Linq;
using GeyserGardens.Core;
using NUnit.Framework;

namespace GeyserGardens.Tests
{
    public sealed class OpenParkPlanningTests
    {
        private static readonly YellowstoneHexCoordinate FirstRoad =
            new YellowstoneHexCoordinate(5, -11);
        private static readonly YellowstoneHexCoordinate SecondRoad =
            new YellowstoneHexCoordinate(6, -11);
        private static readonly YellowstoneHexCoordinate FirstTrail =
            new YellowstoneHexCoordinate(6, -10);
        private static readonly YellowstoneHexCoordinate SecondTrail =
            new YellowstoneHexCoordinate(7, -10);

        [Test]
        public void VisitorWays_GrowFromSouthGateAndOpenTheLand()
        {
            ParkSimulation simulation = CreateOpenSimulation();
            YellowstoneHexCoordinate remote =
                YellowstoneContinuousMap.Tiles
                    .First(
                        tile =>
                            tile.Biome != YellowstoneTileBiome.Lake &&
                            YellowstoneContinuousMap.HexDistance(
                                tile.Coordinate,
                                LivingYellowstoneSystem.VisitorEntrance) >
                            10)
                    .Coordinate;

            Assert.That(
                simulation.CanBuildOnWorldTile(
                    BuildKind.ParkRoad,
                    remote,
                    out string remoteReason),
                Is.False);
            Assert.That(
                remoteReason,
                Does.Contain("Extend this road"));
            Assert.That(
                simulation.CanBuildOnWorldTile(
                    BuildKind.ParkRoad,
                    LivingYellowstoneSystem.VisitorEntrance,
                    out string gateReason),
                Is.False);
            Assert.That(gateReason, Does.Contain("South Gate"));

            BuildVisitorNetwork(simulation);
            LivingYellowstoneSnapshot living =
                simulation.LivingYellowstone;
            Assert.That(living.OpenPlanningEnabled, Is.True);
            Assert.That(living.ParkRoadTiles, Is.EqualTo(2));
            Assert.That(living.RangerTrailTiles, Is.EqualTo(2));
            Assert.That(living.VisitorThroughput, Is.EqualTo(5));
            Assert.That(living.AdditionalVisitors, Is.EqualTo(5));
            Assert.That(living.VisitorRoute.Count, Is.GreaterThanOrEqualTo(4));
            Assert.That(
                living.VisitorRoute.Last(),
                Is.EqualTo(FirstTrail).Or.EqualTo(SecondTrail));
            Assert.That(living.IsTutorialComplete, Is.True);

            YellowstoneHexCoordinate reachedLand =
                new YellowstoneHexCoordinate(8, -10);
            Assert.That(
                simulation.TryBuildOnWorldTile(
                    BuildKind.ViewingPlatform,
                    reachedLand,
                    0,
                    out StructureState platform,
                    out string platformReason),
                Is.True,
                platformReason);
            Assert.That(platform.WorldTile, Is.EqualTo(reachedLand));
        }

        [Test]
        public void RoadTraffic_PollutesTheRoadsideWhileTrailsStayLighter()
        {
            ParkSimulation simulation = CreateOpenSimulation();
            BuildVisitorNetwork(simulation);
            float roadBefore =
                simulation.LivingYellowstone.Tile(FirstRoad).Pollution;
            float trailBefore =
                simulation.LivingYellowstone.Tile(SecondTrail).Pollution;

            for (int second = 0; second < 8; second++)
            {
                simulation.Tick(
                    1f,
                    calmVisitorsAtPlatform: 0,
                    bisonInScenicZone: false);
            }

            LivingYellowstoneSnapshot after =
                simulation.LivingYellowstone;
            Assert.That(
                after.Tile(FirstRoad).Pollution,
                Is.GreaterThan(roadBefore));
            Assert.That(
                after.Tile(FirstRoad).Pollution - roadBefore,
                Is.GreaterThan(
                    after.Tile(SecondTrail).Pollution - trailBefore));
            Assert.That(
                after.RoadPollutionPerSecond,
                Is.GreaterThan(0f));
        }

        [Test]
        public void StrongThermalLand_CanBeginALocalSteamNetwork()
        {
            SteamNetworkModel network =
                new SteamNetworkModel(ParkScenarioCatalog.BisonBasin.Map);
            YellowstoneWorldTile source =
                YellowstoneContinuousMap.Tiles.First(
                    tile =>
                        YellowstoneContinuousMap
                            .IsGeothermalSource(tile) &&
                        !tile.Coordinate.Equals(
                            LivingYellowstoneSystem.VisitorEntrance));

            Assert.That(
                network.TryPlaceOnWorldTile(
                    BuildKind.PowerHub,
                    source.Coordinate,
                    0,
                    out StructureState hub,
                    out string hubReason),
                Is.True,
                hubReason);
            Assert.That(hub.Connected, Is.True);

            YellowstoneHexCoordinate neighbor =
                Enumerable.Range(
                        0,
                        YellowstoneContinuousMap.NeighborCount)
                    .Select(
                        direction =>
                            YellowstoneContinuousMap.Neighbor(
                                source.Coordinate,
                                direction))
                    .First(
                        coordinate =>
                            YellowstoneContinuousMap.TryGetTile(
                                coordinate,
                                out YellowstoneWorldTile tile) &&
                            tile.Biome != YellowstoneTileBiome.Lake);
            Assert.That(
                network.TryPlaceOnWorldTile(
                    BuildKind.Pipe,
                    neighbor,
                    0,
                    out StructureState steamline,
                    out string pipeReason),
                Is.True,
                pipeReason);
            Assert.That(steamline.Connected, Is.True);
        }

        [Test]
        public void LivingHerdSave_MigratesIntoOpenParkPlanning()
        {
            string path = Path.Combine(
                Path.GetTempPath(),
                $"geyser-gardens-open-planning-{Guid.NewGuid():N}.json");
            try
            {
                ParkSaveData legacy =
                    new ParkSimulation().CaptureSave();
                legacy.ContentVersion =
                    ParkContentIds.LivingHerdContentVersion;
                legacy.LivingYellowstone.OpenPlanningEnabled = false;
                File.WriteAllText(
                    path,
                    UnityEngine.JsonUtility.ToJson(legacy));

                ParkSaveService service = new ParkSaveService(path);
                Assert.That(
                    service.TryLoad(
                        out ParkSaveData migrated,
                        out string reason),
                    Is.True,
                    reason);
                Assert.That(
                    migrated.ContentVersion,
                    Is.EqualTo(
                        ParkContentIds
                            .OpenParkPlanningContentVersion));
                Assert.That(
                    migrated.LivingYellowstone.OpenPlanningEnabled,
                    Is.True);
            }
            finally
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        }

        private static ParkSimulation CreateOpenSimulation()
        {
            ParkSimulation simulation = new ParkSimulation();
            ParkSaveData state = simulation.CaptureSave();
            state.LivingYellowstone.OpenPlanningEnabled = true;
            simulation.Restore(state);
            Assert.That(
                simulation.LivingYellowstone.ParkTiles.Count,
                Is.EqualTo(
                    LivingYellowstoneSystem
                        .AuthoritativeLandTileCount));
            return simulation;
        }

        private static void BuildVisitorNetwork(
            ParkSimulation simulation)
        {
            Build(
                simulation,
                BuildKind.ParkRoad,
                FirstRoad);
            Build(
                simulation,
                BuildKind.ParkRoad,
                SecondRoad);
            Build(
                simulation,
                BuildKind.RangerTrail,
                FirstTrail);
            Build(
                simulation,
                BuildKind.RangerTrail,
                SecondTrail);
        }

        private static void Build(
            ParkSimulation simulation,
            BuildKind kind,
            YellowstoneHexCoordinate coordinate)
        {
            Assert.That(
                simulation.TryBuildOnWorldTile(
                    kind,
                    coordinate,
                    0,
                    out _,
                    out string reason),
                Is.True,
                reason);
        }
    }
}

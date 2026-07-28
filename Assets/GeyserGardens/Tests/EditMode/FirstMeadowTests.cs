using System;
using System.Collections.Generic;
using System.IO;
using GeyserGardens.Core;
using GeyserGardens.Presentation;
using NUnit.Framework;

namespace GeyserGardens.Tests
{
    public sealed class FirstMeadowTests
    {
        [Test]
        public void LandProjects_WorkInAnyOrderAndReturnTheNamedHerd()
        {
            FirstMeadowSystem meadow = new FirstMeadowSystem();
            meadow.BeginNewGame();
            long tick = 0;

            Complete(
                meadow,
                FirstMeadowProjectKind.RaiseAWindbreak,
                ref tick);
            Assert.That(
                meadow.CreateSnapshot(tick).HerdState,
                Is.EqualTo(FirstMeadowHerdState.SignsNearby));

            FirstMeadowTickResult scouts = Complete(
                meadow,
                FirstMeadowProjectKind.WakeTheSpring,
                ref tick);
            Assert.That(scouts.HerdChanged, Is.True);
            Assert.That(scouts.HerdSize, Is.EqualTo(2));

            FirstMeadowTickResult herd = Complete(
                meadow,
                FirstMeadowProjectKind.BringBackTheForage,
                ref tick);
            FirstMeadowSnapshot snapshot = meadow.CreateSnapshot(tick);
            Assert.That(herd.HerdChanged, Is.True);
            Assert.That(snapshot.HerdMemberCount, Is.EqualTo(5));
            Assert.That(snapshot.CanOpenTrail, Is.True);
            Assert.That(snapshot.Complete, Is.False);
        }

        [Test]
        public void TrailWaitsForHabitatThenCompletesTheOpening()
        {
            FirstMeadowSystem meadow = new FirstMeadowSystem();
            meadow.BeginNewGame();
            long tick = 0;

            Assert.That(
                meadow.TryStartProject(
                    FirstMeadowProjectKind.OpenScreenedTrail,
                    tick,
                    out string earlyReason),
                Is.False);
            Assert.That(earlyReason, Does.Contain("spring"));

            Complete(meadow, FirstMeadowProjectKind.WakeTheSpring, ref tick);
            Complete(meadow, FirstMeadowProjectKind.BringBackTheForage, ref tick);
            Complete(meadow, FirstMeadowProjectKind.RaiseAWindbreak, ref tick);
            FirstMeadowTickResult final = Complete(
                meadow,
                FirstMeadowProjectKind.OpenScreenedTrail,
                ref tick);

            Assert.That(final.MeadowComplete, Is.True);
            Assert.That(meadow.IsComplete, Is.True);
            Assert.That(
                meadow.CreateSnapshot(tick).HerdState,
                Is.EqualTo(FirstMeadowHerdState.AtHome));
        }

        [Test]
        public void ActiveProject_PersistsExactProgressAndTimeline()
        {
            FirstMeadowSystem meadow = new FirstMeadowSystem();
            meadow.BeginNewGame();
            Assert.That(
                meadow.TryStartProject(
                    FirstMeadowProjectKind.WakeTheSpring,
                    10,
                    out string reason),
                Is.True,
                reason);
            meadow.Tick(25);
            FirstMeadowSnapshot before = meadow.CreateSnapshot(25);

            FirstMeadowSystem restored = new FirstMeadowSystem();
            restored.Restore(meadow.Capture(), 25);
            FirstMeadowSnapshot after = restored.CreateSnapshot(25);

            Assert.That(
                after.ActiveProject,
                Is.EqualTo(FirstMeadowProjectKind.WakeTheSpring));
            Assert.That(
                after.SpringProgress,
                Is.EqualTo(before.SpringProgress).Within(0.0001f));
            Assert.That(
                after.ActiveSecondsRemaining,
                Is.EqualTo(before.ActiveSecondsRemaining).Within(0.001f));
        }

        [Test]
        public void PlayableSimulation_BeginsWithLandNotConstruction()
        {
            ParkSimulation simulation =
                new ParkSimulation(startWithFirstMeadow: true);

            Assert.That(simulation.FirstMeadow.IsActive, Is.True);
            Assert.That(simulation.VisitorCapacity, Is.Zero);
            Assert.That(
                simulation.CanBuild(
                    BuildKind.ViewingPlatform,
                    new GridCoord(5, 3),
                    out string reason),
                Is.False);
            Assert.That(reason, Does.Contain("First Meadow"));
            Assert.That(
                simulation.CurrentCoachTutorial.ActionKind,
                Is.EqualTo(TutorialActionKind.FocusFirstMeadow));
        }

        [Test]
        public void RewildingSave_MigratesWithFirstMeadowAlreadyRestored()
        {
            string path = Path.Combine(
                Path.GetTempPath(),
                $"geyser-gardens-yellowstone-{Guid.NewGuid():N}.json");
            try
            {
                ParkSaveData data = new ParkSimulation().CaptureSave();
                data.ContentVersion = ParkContentIds.RewildingContentVersion;
                data.FirstMeadow = null;
                ParkSaveService service = new ParkSaveService(path);

                Assert.That(
                    service.TrySave(data, out string saveError),
                    Is.True,
                    saveError);
                Assert.That(
                    service.TryLoad(
                        out ParkSaveData loaded,
                        out string loadError),
                    Is.True,
                    loadError);
                Assert.That(
                    loaded.ContentVersion,
                    Is.EqualTo(
                        ParkContentIds.CurrentBisonBasinContentVersion));
                Assert.That(loaded.FirstMeadow.Complete, Is.True);
                Assert.That(loaded.FirstMeadow.TrailProgress, Is.EqualTo(1f));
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
        public void WorldLayout_MakesHaydenLocalInsideAParkScaleMap()
        {
            Assert.That(
                YellowstoneWorldLayout.MapToWorld(
                    YellowstoneWorldLayout.HaydenMapAnchor),
                Is.EqualTo(UnityEngine.Vector3.zero));
            Assert.That(YellowstoneWorldLayout.WorldWidth, Is.GreaterThan(400f));
            Assert.That(
                YellowstoneWorldLayout.Regions.Count,
                Is.GreaterThanOrEqualTo(12));
        }

        [Test]
        public void ContinuousMap_CoversOneConnectedMultiBiomeTileField()
        {
            IReadOnlyList<YellowstoneWorldTile> tiles =
                YellowstoneContinuousMap.Tiles;
            Assert.That(tiles.Count, Is.GreaterThan(450));

            HashSet<YellowstoneHexCoordinate> coordinates =
                new HashSet<YellowstoneHexCoordinate>();
            HashSet<string> regions = new HashSet<string>();
            HashSet<YellowstoneTileBiome> biomes =
                new HashSet<YellowstoneTileBiome>();
            bool containsHayden = false;
            for (int i = 0; i < tiles.Count; i++)
            {
                YellowstoneWorldTile tile = tiles[i];
                Assert.That(
                    YellowstoneContinuousMap.ContainsWorldPoint(
                        tile.WorldCenter),
                    Is.True);
                coordinates.Add(tile.Coordinate);
                regions.Add(tile.RegionId);
                biomes.Add(tile.Biome);
                containsHayden |= tile.WorldCenter.sqrMagnitude < 1f;
            }

            Assert.That(containsHayden, Is.True);
            Assert.That(regions.Count, Is.GreaterThanOrEqualTo(12));
            Assert.That(biomes.Count, Is.EqualTo(6));

            YellowstoneHexCoordinate[] directions =
            {
                new YellowstoneHexCoordinate(1, 0),
                new YellowstoneHexCoordinate(0, 1),
                new YellowstoneHexCoordinate(-1, 1),
                new YellowstoneHexCoordinate(-1, 0),
                new YellowstoneHexCoordinate(0, -1),
                new YellowstoneHexCoordinate(1, -1)
            };
            HashSet<YellowstoneHexCoordinate> visited =
                new HashSet<YellowstoneHexCoordinate>();
            Queue<YellowstoneHexCoordinate> frontier =
                new Queue<YellowstoneHexCoordinate>();
            frontier.Enqueue(tiles[0].Coordinate);
            visited.Add(tiles[0].Coordinate);
            while (frontier.Count > 0)
            {
                YellowstoneHexCoordinate current = frontier.Dequeue();
                for (int i = 0; i < directions.Length; i++)
                {
                    YellowstoneHexCoordinate next =
                        new YellowstoneHexCoordinate(
                            current.Q + directions[i].Q,
                            current.R + directions[i].R);
                    if (!coordinates.Contains(next) || !visited.Add(next))
                    {
                        continue;
                    }

                    frontier.Enqueue(next);
                }
            }

            Assert.That(visited.Count, Is.EqualTo(coordinates.Count));
        }

        [Test]
        public void RepresentativeWildlife_UsesSpeciesScaleInsteadOfOneActorPerAnimal()
        {
            Assert.That(
                RepresentativeWildlifeHerd.CountForPopulation(
                    WildlifeSpecies.Bison,
                    42f,
                    available: true),
                Is.EqualTo(10));
            Assert.That(
                RepresentativeWildlifeHerd.CountForPopulation(
                    WildlifeSpecies.Elk,
                    18f,
                    available: true),
                Is.InRange(7, 14));
            Assert.That(
                RepresentativeWildlifeHerd.CountForPopulation(
                    WildlifeSpecies.RedFox,
                    30f,
                    available: true),
                Is.EqualTo(4));
            Assert.That(
                RepresentativeWildlifeHerd.CountForPopulation(
                    WildlifeSpecies.Bison,
                    42f,
                    available: false),
                Is.Zero);
        }

        private static FirstMeadowTickResult Complete(
            FirstMeadowSystem meadow,
            FirstMeadowProjectKind project,
            ref long tick)
        {
            Assert.That(
                meadow.TryStartProject(project, tick, out string reason),
                Is.True,
                reason);
            FirstMeadowTickResult result = default;
            for (int i = 0; i < 100 && !result.ProjectCompleted; i++)
            {
                tick++;
                result = meadow.Tick(tick);
            }

            Assert.That(result.ProjectCompleted, Is.True);
            return result;
        }
    }
}

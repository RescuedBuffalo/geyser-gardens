using System.Collections.Generic;
using GeyserGardens.Core;
using NUnit.Framework;

namespace GeyserGardens.Tests.EditMode
{
    public sealed class LandscapeCohesionTests
    {
        [Test]
        public void ConnectedFeatures_FormLargeLakeAndWoodlandClusters()
        {
            YellowstoneLandscapeCluster largestWater = null;
            YellowstoneLandscapeCluster largestWoodland = null;
            IReadOnlyList<YellowstoneLandscapeCluster> clusters =
                YellowstoneContinuousMap.LandscapeClusters;
            for (int i = 0; i < clusters.Count; i++)
            {
                YellowstoneLandscapeCluster cluster = clusters[i];
                if (cluster.Feature == YellowstoneLandscapeFeature.Water &&
                    (largestWater == null ||
                     cluster.TileCount > largestWater.TileCount))
                {
                    largestWater = cluster;
                }

                if (cluster.Feature ==
                    YellowstoneLandscapeFeature.Woodland &&
                    (largestWoodland == null ||
                     cluster.TileCount > largestWoodland.TileCount))
                {
                    largestWoodland = cluster;
                }
            }

            Assert.That(largestWater, Is.Not.Null);
            Assert.That(largestWater.TileCount, Is.GreaterThanOrEqualTo(3));
            Assert.That(largestWoodland, Is.Not.Null);
            Assert.That(
                largestWoodland.TileCount,
                Is.GreaterThanOrEqualTo(6));
            AssertClusterMembership(largestWater);
            AssertClusterMembership(largestWoodland);
        }

        [Test]
        public void WorldHexLookup_ReturnsEveryLandCentreExactly()
        {
            IReadOnlyList<YellowstoneWorldTile> tiles =
                YellowstoneContinuousMap.Tiles;
            for (int i = 0; i < tiles.Count; i++)
            {
                YellowstoneWorldTile tile = tiles[i];
                Assert.That(
                    YellowstoneContinuousMap.WorldToHex(tile.WorldCenter),
                    Is.EqualTo(tile.Coordinate));
            }
        }

        private static void AssertClusterMembership(
            YellowstoneLandscapeCluster expected)
        {
            for (int i = 0; i < expected.Coordinates.Count; i++)
            {
                YellowstoneHexCoordinate coordinate =
                    expected.Coordinates[i];
                Assert.That(
                    YellowstoneContinuousMap.TryGetTile(
                        coordinate,
                        out YellowstoneWorldTile tile),
                    Is.True);
                Assert.That(
                    YellowstoneContinuousMap.LandscapeFeatureFor(tile.Biome),
                    Is.EqualTo(expected.Feature));
                Assert.That(
                    YellowstoneContinuousMap.TryGetLandscapeCluster(
                        coordinate,
                        out YellowstoneLandscapeCluster actual),
                    Is.True);
                Assert.That(actual, Is.SameAs(expected));
            }
        }
    }
}

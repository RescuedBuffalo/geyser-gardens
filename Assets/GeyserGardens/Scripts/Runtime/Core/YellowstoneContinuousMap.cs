using System;
using System.Collections.Generic;
using UnityEngine;

namespace GeyserGardens.Core
{
    public enum YellowstoneTileBiome
    {
        Meadow,
        Forest,
        Highlands,
        Thermal,
        Canyon,
        Lake
    }

    public enum YellowstoneLandscapeFeature
    {
        Meadow,
        Woodland,
        Thermal,
        Canyon,
        Water
    }

    public readonly struct YellowstoneHexCoordinate :
        IEquatable<YellowstoneHexCoordinate>
    {
        public YellowstoneHexCoordinate(int q, int r)
        {
            Q = q;
            R = r;
        }

        public int Q { get; }
        public int R { get; }

        public bool Equals(YellowstoneHexCoordinate other)
        {
            return Q == other.Q && R == other.R;
        }

        public override bool Equals(object obj)
        {
            return obj is YellowstoneHexCoordinate other && Equals(other);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                return (Q * 397) ^ R;
            }
        }
    }

    public readonly struct YellowstoneWorldTile
    {
        public YellowstoneWorldTile(
            YellowstoneHexCoordinate coordinate,
            Vector2 worldCenter,
            string regionId,
            YellowstoneTileBiome biome)
        {
            Coordinate = coordinate;
            WorldCenter = worldCenter;
            RegionId = regionId;
            Biome = biome;
        }

        public YellowstoneHexCoordinate Coordinate { get; }
        public Vector2 WorldCenter { get; }
        public string RegionId { get; }
        public YellowstoneTileBiome Biome { get; }
    }

    public sealed class YellowstoneLandscapeCluster
    {
        private readonly YellowstoneHexCoordinate[] _coordinates;

        internal YellowstoneLandscapeCluster(
            YellowstoneLandscapeFeature feature,
            YellowstoneHexCoordinate[] coordinates)
        {
            Feature = feature;
            _coordinates = coordinates;
        }

        public YellowstoneLandscapeFeature Feature { get; }
        public IReadOnlyList<YellowstoneHexCoordinate> Coordinates =>
            _coordinates;
        public int TileCount => _coordinates.Length;
    }

    public static class YellowstoneContinuousMap
    {
        public const float TileRadius = 8.5f;

        private static readonly YellowstoneHexCoordinate[] NeighborDirections =
        {
            new YellowstoneHexCoordinate(1, 0),
            new YellowstoneHexCoordinate(0, 1),
            new YellowstoneHexCoordinate(-1, 1),
            new YellowstoneHexCoordinate(-1, 0),
            new YellowstoneHexCoordinate(0, -1),
            new YellowstoneHexCoordinate(1, -1)
        };

        private static readonly Vector2[] Outline =
        {
            new Vector2(-206f, 105f),
            new Vector2(-200f, 142f),
            new Vector2(-174f, 154f),
            new Vector2(-145f, 143f),
            new Vector2(-118f, 158f),
            new Vector2(-84f, 145f),
            new Vector2(-42f, 151f),
            new Vector2(4f, 157f),
            new Vector2(43f, 149f),
            new Vector2(78f, 137f),
            new Vector2(110f, 132f),
            new Vector2(121f, 110f),
            new Vector2(151f, 103f),
            new Vector2(164f, 76f),
            new Vector2(174f, 35f),
            new Vector2(190f, -4f),
            new Vector2(178f, -47f),
            new Vector2(151f, -73f),
            new Vector2(128f, -112f),
            new Vector2(82f, -144f),
            new Vector2(35f, -160f),
            new Vector2(-9f, -153f),
            new Vector2(-53f, -159f),
            new Vector2(-96f, -147f),
            new Vector2(-139f, -130f),
            new Vector2(-175f, -102f),
            new Vector2(-205f, -61f),
            new Vector2(-213f, -14f),
            new Vector2(-205f, 45f)
        };

        private static readonly YellowstoneWorldTile[] GeneratedTiles;
        private static readonly Dictionary<
            YellowstoneHexCoordinate,
            YellowstoneWorldTile> GeneratedTilesByCoordinate;
        private static readonly YellowstoneLandscapeCluster[]
            GeneratedLandscapeClusters;
        private static readonly Dictionary<
            YellowstoneHexCoordinate,
            YellowstoneLandscapeCluster> GeneratedClusterByCoordinate;

        static YellowstoneContinuousMap()
        {
            GeneratedTiles = GenerateTiles();
            GeneratedTilesByCoordinate =
                new Dictionary<YellowstoneHexCoordinate, YellowstoneWorldTile>(
                    GeneratedTiles.Length);
            for (int i = 0; i < GeneratedTiles.Length; i++)
            {
                YellowstoneWorldTile tile = GeneratedTiles[i];
                GeneratedTilesByCoordinate.Add(tile.Coordinate, tile);
            }

            GeneratedClusterByCoordinate =
                new Dictionary<
                    YellowstoneHexCoordinate,
                    YellowstoneLandscapeCluster>(GeneratedTiles.Length);
            GeneratedLandscapeClusters = BuildLandscapeClusters();
        }

        public static IReadOnlyList<Vector2> ParkOutline => Outline;
        public static IReadOnlyList<YellowstoneWorldTile> Tiles =>
            GeneratedTiles;
        public static IReadOnlyList<YellowstoneLandscapeCluster>
            LandscapeClusters => GeneratedLandscapeClusters;

        public static bool TryGetTile(
            YellowstoneHexCoordinate coordinate,
            out YellowstoneWorldTile tile)
        {
            return GeneratedTilesByCoordinate.TryGetValue(
                coordinate,
                out tile);
        }

        public static YellowstoneWorldTile NearestTile(Vector2 point)
        {
            YellowstoneHexCoordinate coordinate = WorldToHex(point);
            if (GeneratedTilesByCoordinate.TryGetValue(
                    coordinate,
                    out YellowstoneWorldTile direct))
            {
                return direct;
            }

            YellowstoneWorldTile nearest = GeneratedTiles[0];
            float nearestDistance =
                (nearest.WorldCenter - point).sqrMagnitude;
            for (int i = 1; i < GeneratedTiles.Length; i++)
            {
                YellowstoneWorldTile candidate = GeneratedTiles[i];
                float distance =
                    (candidate.WorldCenter - point).sqrMagnitude;
                if (distance >= nearestDistance)
                {
                    continue;
                }

                nearest = candidate;
                nearestDistance = distance;
            }

            return nearest;
        }

        public static YellowstoneHexCoordinate WorldToHex(Vector2 point)
        {
            float q =
                (Mathf.Sqrt(3f) / 3f * point.x -
                 point.y / 3f) / TileRadius;
            float r = (2f / 3f * point.y) / TileRadius;
            float x = q;
            float z = r;
            float y = -x - z;
            int roundedX = Mathf.RoundToInt(x);
            int roundedY = Mathf.RoundToInt(y);
            int roundedZ = Mathf.RoundToInt(z);
            float xDifference = Mathf.Abs(roundedX - x);
            float yDifference = Mathf.Abs(roundedY - y);
            float zDifference = Mathf.Abs(roundedZ - z);
            if (xDifference > yDifference && xDifference > zDifference)
            {
                roundedX = -roundedY - roundedZ;
            }
            else if (yDifference > zDifference)
            {
                roundedY = -roundedX - roundedZ;
            }
            else
            {
                roundedZ = -roundedX - roundedY;
            }

            return new YellowstoneHexCoordinate(roundedX, roundedZ);
        }

        public static YellowstoneLandscapeFeature LandscapeFeatureFor(
            YellowstoneTileBiome biome)
        {
            switch (biome)
            {
                case YellowstoneTileBiome.Forest:
                case YellowstoneTileBiome.Highlands:
                    return YellowstoneLandscapeFeature.Woodland;
                case YellowstoneTileBiome.Thermal:
                    return YellowstoneLandscapeFeature.Thermal;
                case YellowstoneTileBiome.Canyon:
                    return YellowstoneLandscapeFeature.Canyon;
                case YellowstoneTileBiome.Lake:
                    return YellowstoneLandscapeFeature.Water;
                default:
                    return YellowstoneLandscapeFeature.Meadow;
            }
        }

        public static bool ShareLandscapeFeature(
            YellowstoneWorldTile left,
            YellowstoneWorldTile right)
        {
            return LandscapeFeatureFor(left.Biome) ==
                   LandscapeFeatureFor(right.Biome);
        }

        public static bool TryGetLandscapeCluster(
            YellowstoneHexCoordinate coordinate,
            out YellowstoneLandscapeCluster cluster)
        {
            return GeneratedClusterByCoordinate.TryGetValue(
                coordinate,
                out cluster);
        }

        public static bool AreNeighbors(
            YellowstoneHexCoordinate a,
            YellowstoneHexCoordinate b)
        {
            int deltaQ = b.Q - a.Q;
            int deltaR = b.R - a.R;
            return
                (deltaQ == 1 && deltaR == 0) ||
                (deltaQ == 0 && deltaR == 1) ||
                (deltaQ == -1 && deltaR == 1) ||
                (deltaQ == -1 && deltaR == 0) ||
                (deltaQ == 0 && deltaR == -1) ||
                (deltaQ == 1 && deltaR == -1);
        }

        public static YellowstoneHexCoordinate Neighbor(
            YellowstoneHexCoordinate coordinate,
            int directionIndex)
        {
            YellowstoneHexCoordinate direction =
                NeighborDirections[
                    Mathf.Abs(directionIndex) % NeighborDirections.Length];
            return new YellowstoneHexCoordinate(
                coordinate.Q + direction.Q,
                coordinate.R + direction.R);
        }

        public static int NeighborCount => NeighborDirections.Length;

        public static float GeothermalPotential(
            YellowstoneWorldTile tile)
        {
            int variation = Mathf.Abs(
                StablePlanningHash(tile.Coordinate) % 17);
            if (tile.Biome == YellowstoneTileBiome.Thermal)
            {
                return Mathf.Clamp(78f + variation, 0f, 100f);
            }

            int thermalNeighbors = 0;
            for (int direction = 0;
                 direction < NeighborDirections.Length;
                 direction++)
            {
                if (TryGetTile(
                        Neighbor(tile.Coordinate, direction),
                        out YellowstoneWorldTile neighbor) &&
                    neighbor.Biome == YellowstoneTileBiome.Thermal)
                {
                    thermalNeighbors++;
                }
            }

            if (thermalNeighbors > 0)
            {
                return Mathf.Clamp(
                    34f + thermalNeighbors * 12f + variation * 0.5f,
                    0f,
                    76f);
            }

            return Mathf.Clamp(4f + variation * 0.55f, 0f, 18f);
        }

        public static bool IsGeothermalSource(
            YellowstoneWorldTile tile)
        {
            return tile.Biome == YellowstoneTileBiome.Thermal &&
                   GeothermalPotential(tile) >= 82f;
        }

        public static string GeothermalReading(float potential)
        {
            if (potential >= 82f)
            {
                return "POWER-WORTHY GEYSER";
            }

            if (potential >= 55f)
            {
                return "WARM BASIN EDGE";
            }

            if (potential >= 20f)
            {
                return "FAINT THERMAL SIGN";
            }

            return "COOL GROUND";
        }

        public static int HexDistance(
            YellowstoneHexCoordinate a,
            YellowstoneHexCoordinate b)
        {
            int deltaQ = a.Q - b.Q;
            int deltaR = a.R - b.R;
            int deltaS = (-a.Q - a.R) - (-b.Q - b.R);
            return (Mathf.Abs(deltaQ) + Mathf.Abs(deltaR) +
                    Mathf.Abs(deltaS)) / 2;
        }

        public static GridCoord LegacyGridCell(
            YellowstoneHexCoordinate coordinate)
        {
            Vector2 world = HexToWorld(coordinate);
            return new GridCoord(
                Mathf.RoundToInt(world.x / ParkTuning.GridSize),
                Mathf.RoundToInt(world.y / ParkTuning.GridSize));
        }

        public static Vector2 HexToWorld(YellowstoneHexCoordinate coordinate)
        {
            float horizontal = Mathf.Sqrt(3f) * TileRadius;
            return new Vector2(
                horizontal * (coordinate.Q + coordinate.R * 0.5f),
                TileRadius * 1.5f * coordinate.R);
        }

        public static bool ContainsWorldPoint(Vector2 point)
        {
            bool inside = false;
            int previous = Outline.Length - 1;
            for (int current = 0; current < Outline.Length; current++)
            {
                Vector2 a = Outline[current];
                Vector2 b = Outline[previous];
                float verticalDelta = b.y - a.y;
                if (Mathf.Abs(verticalDelta) < 0.0001f)
                {
                    verticalDelta = verticalDelta < 0f ? -0.0001f : 0.0001f;
                }

                bool crosses =
                    (a.y > point.y) != (b.y > point.y) &&
                    point.x <
                    (b.x - a.x) * (point.y - a.y) /
                    verticalDelta +
                    a.x;
                if (crosses)
                {
                    inside = !inside;
                }

                previous = current;
            }

            return inside;
        }

        public static float SurfaceHeight(Vector2 point)
        {
            YellowstoneRegionDefinition region = RegionAt(point);
            YellowstoneTileBiome biome = BiomeAt(point, region);
            float broad = Mathf.PerlinNoise(
                (point.x + 510f) * 0.006f,
                (point.y + 630f) * 0.006f);
            float detail = Mathf.PerlinNoise(
                (point.x + 170f) * 0.018f,
                (point.y + 290f) * 0.018f);
            float height = -0.55f + broad * 0.28f + detail * 0.09f;
            switch (biome)
            {
                case YellowstoneTileBiome.Highlands:
                    height += 0.52f;
                    break;
                case YellowstoneTileBiome.Canyon:
                    height += 0.12f;
                    break;
                case YellowstoneTileBiome.Lake:
                    height = -0.48f;
                    break;
                case YellowstoneTileBiome.Thermal:
                    height -= 0.04f;
                    break;
            }

            float meadowDistance = point.magnitude;
            float localBlend = 1f - Mathf.SmoothStep(
                15f,
                34f,
                meadowDistance);
            return Mathf.Lerp(height, -0.055f, localBlend);
        }

        public static YellowstoneRegionDefinition RegionAt(Vector2 point)
        {
            IReadOnlyList<YellowstoneRegionDefinition> regions =
                YellowstoneWorldLayout.Regions;
            YellowstoneRegionDefinition closest = regions[0];
            float closestScore = float.MaxValue;
            for (int i = 0; i < regions.Count; i++)
            {
                YellowstoneRegionDefinition region = regions[i];
                Vector3 world = region.WorldPosition;
                Vector2 radii = InfluenceRadii(region.Kind);
                float x = (point.x - world.x) / radii.x;
                float y = (point.y - world.z) / radii.y;
                float score = x * x + y * y;
                if (score >= closestScore)
                {
                    continue;
                }

                closestScore = score;
                closest = region;
            }

            return closest;
        }

        public static YellowstoneTileBiome BiomeAt(Vector2 point)
        {
            return BiomeAt(point, RegionAt(point));
        }

        private static YellowstoneWorldTile[] GenerateTiles()
        {
            List<YellowstoneWorldTile> tiles =
                new List<YellowstoneWorldTile>();
            int rowExtent = Mathf.CeilToInt(
                YellowstoneWorldLayout.WorldHalfHeight /
                (TileRadius * 1.5f)) + 2;
            int columnExtent = Mathf.CeilToInt(
                YellowstoneWorldLayout.WorldHalfWidth /
                (Mathf.Sqrt(3f) * TileRadius)) + rowExtent / 2 + 2;
            for (int r = -rowExtent; r <= rowExtent; r++)
            {
                for (int q = -columnExtent; q <= columnExtent; q++)
                {
                    YellowstoneHexCoordinate coordinate =
                        new YellowstoneHexCoordinate(q, r);
                    Vector2 center = HexToWorld(coordinate);
                    if (!ContainsWorldPoint(center))
                    {
                        continue;
                    }

                    YellowstoneRegionDefinition region = RegionAt(center);
                    tiles.Add(
                        new YellowstoneWorldTile(
                            coordinate,
                            center,
                            region.Id,
                            BiomeAt(center, region)));
                }
            }

            return tiles.ToArray();
        }

        private static YellowstoneLandscapeCluster[]
            BuildLandscapeClusters()
        {
            HashSet<YellowstoneHexCoordinate> remaining =
                new HashSet<YellowstoneHexCoordinate>(
                    GeneratedTilesByCoordinate.Keys);
            List<YellowstoneLandscapeCluster> clusters =
                new List<YellowstoneLandscapeCluster>();
            Queue<YellowstoneHexCoordinate> frontier =
                new Queue<YellowstoneHexCoordinate>();
            for (int i = 0; i < GeneratedTiles.Length; i++)
            {
                YellowstoneWorldTile seed = GeneratedTiles[i];
                if (!remaining.Remove(seed.Coordinate))
                {
                    continue;
                }

                YellowstoneLandscapeFeature feature =
                    LandscapeFeatureFor(seed.Biome);
                List<YellowstoneHexCoordinate> coordinates =
                    new List<YellowstoneHexCoordinate>();
                frontier.Enqueue(seed.Coordinate);
                while (frontier.Count > 0)
                {
                    YellowstoneHexCoordinate current = frontier.Dequeue();
                    coordinates.Add(current);
                    for (int directionIndex = 0;
                         directionIndex < NeighborDirections.Length;
                         directionIndex++)
                    {
                        YellowstoneHexCoordinate direction =
                            NeighborDirections[directionIndex];
                        YellowstoneHexCoordinate neighborCoordinate =
                            new YellowstoneHexCoordinate(
                                current.Q + direction.Q,
                                current.R + direction.R);
                        if (!remaining.Contains(neighborCoordinate) ||
                            !GeneratedTilesByCoordinate.TryGetValue(
                                neighborCoordinate,
                                out YellowstoneWorldTile neighbor) ||
                            LandscapeFeatureFor(neighbor.Biome) != feature)
                        {
                            continue;
                        }

                        remaining.Remove(neighborCoordinate);
                        frontier.Enqueue(neighborCoordinate);
                    }
                }

                YellowstoneLandscapeCluster cluster =
                    new YellowstoneLandscapeCluster(
                        feature,
                        coordinates.ToArray());
                clusters.Add(cluster);
                for (int coordinateIndex = 0;
                     coordinateIndex < coordinates.Count;
                     coordinateIndex++)
                {
                    GeneratedClusterByCoordinate.Add(
                        coordinates[coordinateIndex],
                        cluster);
                }
            }

            return clusters.ToArray();
        }

        private static YellowstoneTileBiome BiomeAt(
            Vector2 point,
            YellowstoneRegionDefinition region)
        {
            if (IsYellowstoneLake(point))
            {
                return YellowstoneTileBiome.Lake;
            }

            Vector3 regionWorld = region.WorldPosition;
            Vector2 radii = InfluenceRadii(region.Kind);
            float x = (point.x - regionWorld.x) / radii.x;
            float y = (point.y - regionWorld.z) / radii.y;
            float influence = x * x + y * y;
            switch (region.Kind)
            {
                case YellowstoneRegionKind.Highlands:
                    return influence < 0.48f
                        ? YellowstoneTileBiome.Highlands
                        : YellowstoneTileBiome.Forest;
                case YellowstoneRegionKind.GeyserBasin:
                    return influence < 0.62f
                        ? YellowstoneTileBiome.Thermal
                        : YellowstoneTileBiome.Forest;
                case YellowstoneRegionKind.Canyon:
                    return influence < 0.74f
                        ? YellowstoneTileBiome.Canyon
                        : YellowstoneTileBiome.Forest;
                case YellowstoneRegionKind.Valley:
                    return influence < 0.72f
                        ? YellowstoneTileBiome.Meadow
                        : YellowstoneTileBiome.Forest;
                case YellowstoneRegionKind.Lake:
                    return YellowstoneTileBiome.Meadow;
                default:
                    float forestNoise = Mathf.PerlinNoise(
                        (point.x + 810f) * 0.014f,
                        (point.y + 930f) * 0.014f);
                    return forestNoise > 0.48f
                        ? YellowstoneTileBiome.Forest
                        : YellowstoneTileBiome.Meadow;
            }
        }

        private static bool IsYellowstoneLake(Vector2 point)
        {
            Vector3 lake = YellowstoneWorldLayout.MapToWorld(
                new Vector2(23f, -70f));
            return InsideEllipse(
                       point,
                       new Vector2(lake.x, lake.z),
                       new Vector2(49f, 38f),
                       18f) ||
                   InsideEllipse(
                       point,
                       new Vector2(lake.x - 13f, lake.z - 29f),
                       new Vector2(21f, 34f),
                       -24f) ||
                   InsideEllipse(
                       point,
                       new Vector2(lake.x + 29f, lake.z - 7f),
                       new Vector2(31f, 17f),
                       68f);
        }

        private static bool InsideEllipse(
            Vector2 point,
            Vector2 center,
            Vector2 radii,
            float rotationDegrees)
        {
            Vector2 delta = point - center;
            float angle = -rotationDegrees * Mathf.Deg2Rad;
            float cosine = Mathf.Cos(angle);
            float sine = Mathf.Sin(angle);
            float x = delta.x * cosine - delta.y * sine;
            float y = delta.x * sine + delta.y * cosine;
            return x * x / (radii.x * radii.x) +
                   y * y / (radii.y * radii.y) <= 1f;
        }

        private static Vector2 InfluenceRadii(YellowstoneRegionKind kind)
        {
            switch (kind)
            {
                case YellowstoneRegionKind.Highlands:
                    return new Vector2(58f, 48f);
                case YellowstoneRegionKind.Valley:
                    return new Vector2(70f, 54f);
                case YellowstoneRegionKind.GeyserBasin:
                    return new Vector2(54f, 46f);
                case YellowstoneRegionKind.Canyon:
                    return new Vector2(52f, 48f);
                case YellowstoneRegionKind.Lake:
                    return new Vector2(76f, 64f);
                default:
                    return new Vector2(50f, 42f);
            }
        }

        private static int StablePlanningHash(
            YellowstoneHexCoordinate coordinate)
        {
            unchecked
            {
                int hash = coordinate.Q * 73856093;
                hash ^= coordinate.R * 19349663;
                hash ^= (coordinate.Q + coordinate.R) * 83492791;
                return hash;
            }
        }
    }
}

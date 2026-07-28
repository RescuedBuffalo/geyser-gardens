using System;
using System.Collections.Generic;

namespace GeyserGardens.Core
{
    public enum YellowstoneRegionalApproach
    {
        None = 0,
        ScenicRim = 1,
        QuietPassage = 2
    }

    public readonly struct YellowstoneRegionalSiteDefinition
    {
        public YellowstoneRegionalSiteDefinition(
            YellowstoneRegionalApproach approach,
            YellowstoneHexCoordinate coordinate,
            int pathIndex,
            string displayName)
        {
            Approach = approach;
            Coordinate = coordinate;
            PathIndex = pathIndex;
            DisplayName = displayName;
        }

        public YellowstoneRegionalApproach Approach { get; }
        public YellowstoneHexCoordinate Coordinate { get; }
        public int PathIndex { get; }
        public string DisplayName { get; }
    }

    public static class ConnectedRegionCatalog
    {
        public const string CanyonCountryRegionId = "grand-canyon";
        public const int RegionalPathStartIndex = 7;

        private static readonly YellowstoneHexCoordinate[]
            ScenicRimCoordinates =
            {
                new YellowstoneHexCoordinate(1, 0),
                new YellowstoneHexCoordinate(1, 1),
                new YellowstoneHexCoordinate(1, 2),
                new YellowstoneHexCoordinate(2, 2),
                new YellowstoneHexCoordinate(2, 3),
                new YellowstoneHexCoordinate(3, 3)
            };

        private static readonly string[] ScenicRimNames =
        {
            "Canyon Gate",
            "Painted Turn",
            "Lower Rim",
            "Sunstone Shelf",
            "East Rim Meadow",
            "Antelope Watch"
        };

        private static readonly YellowstoneHexCoordinate[]
            QuietPassageCoordinates =
            {
                new YellowstoneHexCoordinate(-1, 1),
                new YellowstoneHexCoordinate(-1, 2),
                new YellowstoneHexCoordinate(-1, 3),
                new YellowstoneHexCoordinate(-2, 4),
                new YellowstoneHexCoordinate(-2, 5),
                new YellowstoneHexCoordinate(-1, 5),
                new YellowstoneHexCoordinate(-1, 6)
            };

        private static readonly string[] QuietPassageNames =
        {
            "Willow Gate",
            "Raven Creek",
            "Pine Shadow",
            "Hidden Spring",
            "Canyon Refuge",
            "Juniper Crossing",
            "North Refuge"
        };

        public static ParkResourceCost SurveyCost =>
            new ParkResourceCost(35, 1);

        public static IReadOnlyList<YellowstoneRegionalSiteDefinition>
            CandidateSites(YellowstoneRegionalApproach approach)
        {
            if (approach == YellowstoneRegionalApproach.None)
            {
                return Array.Empty<YellowstoneRegionalSiteDefinition>();
            }

            YellowstoneHexCoordinate[] coordinates =
                approach == YellowstoneRegionalApproach.ScenicRim
                    ? ScenicRimCoordinates
                    : QuietPassageCoordinates;
            string[] names =
                approach == YellowstoneRegionalApproach.ScenicRim
                    ? ScenicRimNames
                    : QuietPassageNames;
            YellowstoneRegionalSiteDefinition[] sites =
                new YellowstoneRegionalSiteDefinition[coordinates.Length];
            for (int i = 0; i < coordinates.Length; i++)
            {
                sites[i] = new YellowstoneRegionalSiteDefinition(
                    approach,
                    coordinates[i],
                    RegionalPathStartIndex + i,
                    names[i]);
            }

            return sites;
        }

        public static ParkResourceCost ApproachCost(
            YellowstoneRegionalApproach approach)
        {
            switch (approach)
            {
                case YellowstoneRegionalApproach.ScenicRim:
                    return new ParkResourceCost(70, 1);
                case YellowstoneRegionalApproach.QuietPassage:
                    return new ParkResourceCost(50, 2);
                default:
                    return new ParkResourceCost(0);
            }
        }

        public static string DisplayName(
            YellowstoneRegionalApproach approach)
        {
            switch (approach)
            {
                case YellowstoneRegionalApproach.ScenicRim:
                    return "Scenic Rim";
                case YellowstoneRegionalApproach.QuietPassage:
                    return "Quiet Passage";
                default:
                    return "No Canyon Passage Chosen";
            }
        }

        public static string Opportunity(
            YellowstoneRegionalApproach approach)
        {
            switch (approach)
            {
                case YellowstoneRegionalApproach.ScenicRim:
                    return "Stronger views and visitor return; exposed ground wears faster.";
                case YellowstoneRegionalApproach.QuietPassage:
                    return "Broader quiet habitat; a longer route returns cash more slowly.";
                default:
                    return "Survey Canyon Country before choosing a passage.";
            }
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace GeyserGardens.Core
{
    public enum YellowstoneRegionKind
    {
        Gateway,
        Valley,
        GeyserBasin,
        Lake,
        Canyon,
        Highlands
    }

    public readonly struct YellowstoneRegionDefinition
    {
        public YellowstoneRegionDefinition(
            string id,
            string displayName,
            Vector2 mapPosition,
            YellowstoneRegionKind kind,
            bool futureDistrict = true)
        {
            Id = id;
            DisplayName = displayName;
            MapPosition = mapPosition;
            Kind = kind;
            FutureDistrict = futureDistrict;
        }

        public string Id { get; }
        public string DisplayName { get; }
        public Vector2 MapPosition { get; }
        public YellowstoneRegionKind Kind { get; }
        public bool FutureDistrict { get; }
        public Vector3 WorldPosition => YellowstoneWorldLayout.MapToWorld(MapPosition);
    }

    public static class YellowstoneWorldLayout
    {
        public const float WorldWidth = 440f;
        public const float WorldHeight = 330f;
        public const float WorldHalfWidth = WorldWidth * 0.5f;
        public const float WorldHalfHeight = WorldHeight * 0.5f;
        public const float FirstMeadowWidth = 56f;
        public const float FirstMeadowHeight = 48f;

        // The illustrated reference places Hayden slightly east of center. The
        // existing playable basin remains at Unity's origin, so all park-scale
        // positions are translated by this anchor.
        public static readonly Vector2 HaydenMapAnchor = new Vector2(24f, 12f);

        private static readonly YellowstoneRegionDefinition[] Definitions =
        {
            new YellowstoneRegionDefinition(
                "mammoth",
                "Mammoth Hot Springs",
                new Vector2(-150f, 120f),
                YellowstoneRegionKind.Gateway),
            new YellowstoneRegionDefinition(
                "gallatin",
                "Gallatin Range",
                new Vector2(-92f, 126f),
                YellowstoneRegionKind.Highlands),
            new YellowstoneRegionDefinition(
                "norris",
                "Norris Geyser Basin",
                new Vector2(-72f, 62f),
                YellowstoneRegionKind.GeyserBasin),
            new YellowstoneRegionDefinition(
                "madison",
                "Madison",
                new Vector2(-126f, 15f),
                YellowstoneRegionKind.Valley),
            new YellowstoneRegionDefinition(
                "old-faithful",
                "Old Faithful",
                new Vector2(-112f, -64f),
                YellowstoneRegionKind.GeyserBasin),
            new YellowstoneRegionDefinition(
                "west-thumb",
                "West Thumb",
                new Vector2(-38f, -102f),
                YellowstoneRegionKind.GeyserBasin),
            new YellowstoneRegionDefinition(
                "yellowstone-lake",
                "Yellowstone Lake",
                new Vector2(30f, -66f),
                YellowstoneRegionKind.Lake,
                futureDistrict: false),
            new YellowstoneRegionDefinition(
                "hayden-valley",
                "Hayden Valley",
                HaydenMapAnchor,
                YellowstoneRegionKind.Valley),
            new YellowstoneRegionDefinition(
                "grand-canyon",
                "Grand Canyon",
                new Vector2(55f, 68f),
                YellowstoneRegionKind.Canyon),
            new YellowstoneRegionDefinition(
                "washburn",
                "Mount Washburn",
                new Vector2(78f, 108f),
                YellowstoneRegionKind.Highlands),
            new YellowstoneRegionDefinition(
                "tower",
                "Tower-Roosevelt",
                new Vector2(116f, 90f),
                YellowstoneRegionKind.Gateway),
            new YellowstoneRegionDefinition(
                "lamar-valley",
                "Lamar Valley",
                new Vector2(154f, 72f),
                YellowstoneRegionKind.Valley),
            new YellowstoneRegionDefinition(
                "east-entrance",
                "East Entrance",
                new Vector2(185f, -10f),
                YellowstoneRegionKind.Gateway),
            new YellowstoneRegionDefinition(
                "south-entrance",
                "South Entrance",
                new Vector2(-2f, -150f),
                YellowstoneRegionKind.Gateway)
        };

        public static IReadOnlyList<YellowstoneRegionDefinition> Regions =>
            Definitions;

        public static Vector3 MapToWorld(Vector2 mapPosition)
        {
            Vector2 translated = mapPosition - HaydenMapAnchor;
            return new Vector3(translated.x, 0f, translated.y);
        }
    }
}

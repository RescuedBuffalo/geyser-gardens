namespace GeyserGardens.Core
{
    public static class ParkPlacementValidator
    {
        public static bool CanPlace(
            ParkScenarioDefinition scenario,
            SteamNetworkModel network,
            BuildKind kind,
            GridCoord cell,
            int cash,
            int scrap,
            out string reason)
        {
            if (!scenario.Map.IsInsideBoundary(cell))
            {
                reason = "That cell is outside the buildable park boundary.";
                return false;
            }

            if (cell == network.SourceCell)
            {
                reason = "The geyser source occupies that cell.";
                return false;
            }

            if (network.FindAt(cell) != null)
            {
                reason = "That grid cell is already occupied.";
                return false;
            }

            if (kind != BuildKind.Beacon && scenario.Map.IsVisitorPathCell(cell))
            {
                reason = "Keep the visitor path clear. Beacons may sit beside or on it.";
                return false;
            }

            if (kind == BuildKind.ViewingPlatform &&
                ParkTuning.IsInsideBlastRadius(cell, network.SourceCell))
            {
                reason = "Viewing platforms must stay outside the geyser blast radius.";
                return false;
            }

            int cashCost = ParkTuning.Cost(kind);
            if (cash < cashCost)
            {
                reason = $"Need ${cashCost}; only ${cash} remains.";
                return false;
            }

            int scrapCost = ParkTuning.ScrapCost(kind);
            if (scrap < scrapCost)
            {
                reason = $"Need {scrapCost} scrap; only {scrap} remains.";
                return false;
            }

            reason = string.Empty;
            return true;
        }
    }
}

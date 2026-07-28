using System;
using System.Collections.Generic;

namespace GeyserGardens.Core
{
    public static class ParkContentIds
    {
        public const string BisonBasinScenario = "bison-basin";
        public const string FoundationContentVersion = "foundation-1";
        public const string FirstReopeningContentVersion = "first-reopening-1";
        public const string LivingGeothermalContentVersion = "living-geothermal-1";
        public const string ControlledAccessContentVersion = "controlled-access-1";
        public const string RewildingContentVersion = "rewilding-1";
        public const string YellowstoneFoundationContentVersion =
            "yellowstone-foundation-1";
        public const string LivingYellowstoneContentVersion =
            "living-yellowstone-1";
        public const string LivingYellowstoneScaleContentVersion =
            "living-yellowstone-2";
        public const string WorldHexConstructionContentVersion =
            "world-hex-construction-1";
        public const string RegionalActivationContentVersion =
            "regional-activation-1";
        public const string AnimalLivesContentVersion =
            "animal-lives-1";
        public const string LivingHerdContentVersion =
            "living-herd-1";
        public const string OpenParkPlanningContentVersion =
            "open-park-planning-1";
        public const string CurrentBisonBasinContentVersion =
            OpenParkPlanningContentVersion;
        public const string FirstMeadowProgram =
            "yellowstone.hayden-valley.first-meadow";
        public const string FirstReopeningProgram = "bison-basin.first-reopening";
        public const string LivingGeothermalProgram =
            "bison-basin.living-geothermal";
        public const string ControlledPublicAccessProgram =
            "bison-basin.controlled-public-access";
        public const string RewildingProgram = "bison-basin.rewilding";
        public const string LivingYellowstoneProgram =
            "yellowstone.hayden-valley.living-corridor";
        public const string ConnectedRegionProgram =
            "yellowstone.grand-canyon.connected-region";
        public const string AnimalLivesProgram =
            "yellowstone.cottonwood-herd.living-record";
        public const string TrailheadParcel = "trailhead";
        public const string VisitorRidgeParcel = "visitor-ridge";
        public const string QuietMeadowParcel = "quiet-meadow";
        public const string ReopeningAssessParcels =
            "bison-basin.reopening.assess-parcels";
        public const string ReopeningCommitParcel =
            "bison-basin.reopening.commit-parcel";
        public const string ReopeningSetAccess =
            "bison-basin.reopening.set-access";
        public const string ReopeningAssignCrew =
            "bison-basin.reopening.assign-crew";
        public const string ReopeningSetRelief =
            "bison-basin.reopening.set-relief";
        public const string ReopeningFirstSurge =
            "bison-basin.reopening.first-surge";
        public const string ReopeningRecover =
            "bison-basin.reopening.recover";
        public const string ReopeningSecondSurge =
            "bison-basin.reopening.second-surge";
        public const string CampaignCompleteObjective = "bison-basin.campaign-complete";

        private static readonly string[] BuildIds =
        {
            "steam-pipe",
            "manual-vent",
            "power-hub",
            "viewing-platform",
            "voxel-beacon",
            "bison-bass-whistle",
            "ranger-station",
            "fox-flute",
            "bloom-vent",
            "visitor-center",
            "rest-shelter",
            "siphon-tank",
            "prismatic-apex",
            "park-road",
            "ranger-trail"
        };

        public static string BuildId(BuildKind kind)
        {
            int index = (int)kind;
            if (index < 0 || index >= BuildIds.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(kind), kind, null);
            }

            return BuildIds[index];
        }

        public static bool TryParseBuildId(string id, out BuildKind kind)
        {
            if (!string.IsNullOrWhiteSpace(id))
            {
                for (int i = 0; i < BuildIds.Length; i++)
                {
                    if (string.Equals(BuildIds[i], id, StringComparison.Ordinal))
                    {
                        kind = (BuildKind)i;
                        return true;
                    }
                }
            }

            kind = default;
            return false;
        }

        public static IReadOnlyList<string> AllBuildIds => BuildIds;
    }
}

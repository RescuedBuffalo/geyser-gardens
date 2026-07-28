using System;
using System.Collections.Generic;

namespace GeyserGardens.Core
{
    public static class MissionCatalog
    {
        private static readonly string[] BisonBasinObjectives =
        {
            "bison-basin.place-safe-platform",
            "bison-basin.route-steam",
            "bison-basin.commission-vent",
            "bison-basin.vent-pressure",
            "bison-basin.power-hub",
            "bison-basin.guide-guests",
            "bison-basin.activate-bison-bass",
            "bison-basin.capture-first-view",
            "bison-basin.document-bison",
            "bison-basin.reach-certification-prestige",
            "bison-basin.power-rangers",
            "bison-basin.research-fox",
            "bison-basin.activate-fox-flute",
            "bison-basin.document-fox",
            "bison-basin.research-habitat",
            "bison-basin.restore-bloom",
            "bison-basin.document-elk",
            "bison-basin.build-guest-zone",
            "bison-basin.charge-apex"
        };

        private static readonly HashSet<string> KnownObjectiveIds =
            new HashSet<string>(BisonBasinObjectives, StringComparer.Ordinal);

        public static IReadOnlyList<string> Objectives => BisonBasinObjectives;

        public static string ObjectiveIdAt(int index)
        {
            if (index < 0 || index >= BisonBasinObjectives.Length)
            {
                return ParkContentIds.CampaignCompleteObjective;
            }

            return BisonBasinObjectives[index];
        }

        public static bool IsKnownObjective(string id)
        {
            return !string.IsNullOrWhiteSpace(id) && KnownObjectiveIds.Contains(id);
        }

        public static List<string> CompletedThrough(int objectiveIndex)
        {
            int count = Math.Max(0, Math.Min(objectiveIndex, BisonBasinObjectives.Length));
            List<string> result = new List<string>(count);
            for (int i = 0; i < count; i++)
            {
                result.Add(BisonBasinObjectives[i]);
            }

            return result;
        }

        public static bool TryValidate(
            IReadOnlyList<string> completedObjectiveIds,
            out string error)
        {
            HashSet<string> seen = new HashSet<string>(StringComparer.Ordinal);
            if (completedObjectiveIds != null)
            {
                for (int i = 0; i < completedObjectiveIds.Count; i++)
                {
                    string id = completedObjectiveIds[i];
                    if (!IsKnownObjective(id) || !seen.Add(id))
                    {
                        error = $"Completed objective entry {i} has an unknown or duplicate id.";
                        return false;
                    }
                }
            }

            error = string.Empty;
            return true;
        }
    }

    public sealed class MissionProgress
    {
        private readonly HashSet<string> _completed =
            new HashSet<string>(StringComparer.Ordinal);
        private readonly List<string> _orderedCompleted = new List<string>();

        public int CurrentIndex { get; private set; }
        public string CurrentObjectiveId => MissionCatalog.ObjectiveIdAt(CurrentIndex);
        public IReadOnlyList<string> CompletedObjectiveIds => _orderedCompleted;

        public void CompleteCurrent()
        {
            string id = MissionCatalog.ObjectiveIdAt(CurrentIndex);
            if (id == ParkContentIds.CampaignCompleteObjective)
            {
                return;
            }

            if (_completed.Add(id))
            {
                _orderedCompleted.Add(id);
            }

            CurrentIndex++;
        }

        public void Restore(
            int legacyObjectiveIndex,
            IReadOnlyList<string> completedObjectiveIds)
        {
            _completed.Clear();
            _orderedCompleted.Clear();

            IReadOnlyList<string> source =
                completedObjectiveIds != null && completedObjectiveIds.Count > 0
                    ? completedObjectiveIds
                    : MissionCatalog.CompletedThrough(legacyObjectiveIndex);
            for (int i = 0; i < source.Count; i++)
            {
                string id = source[i];
                if (MissionCatalog.IsKnownObjective(id) && _completed.Add(id))
                {
                    _orderedCompleted.Add(id);
                }
            }

            CurrentIndex = 0;
            while (CurrentIndex < MissionCatalog.Objectives.Count &&
                   _completed.Contains(MissionCatalog.ObjectiveIdAt(CurrentIndex)))
            {
                CurrentIndex++;
            }
        }
    }
}

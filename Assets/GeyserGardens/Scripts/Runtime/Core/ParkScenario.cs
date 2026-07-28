using System;
using System.Collections.Generic;
using UnityEngine;

namespace GeyserGardens.Core
{
    [Flags]
    public enum ParcelTags
    {
        None = 0,
        Entrance = 1 << 0,
        VisitorPriority = 1 << 1,
        HabitatPriority = 1 << 2,
        GeothermalSource = 1 << 3
    }

    public sealed class ParcelDefinition
    {
        public ParcelDefinition(
            string id,
            string displayName,
            int minX,
            int maxX,
            int minZ,
            int maxZ,
            ParcelTags tags,
            float startingStability,
            float startingHabitat,
            float startingDisturbance,
            params string[] adjacentParcelIds)
        {
            Id = id;
            DisplayName = displayName;
            MinX = minX;
            MaxX = maxX;
            MinZ = minZ;
            MaxZ = maxZ;
            Tags = tags;
            StartingStability = Mathf.Clamp(startingStability, 0f, 100f);
            StartingHabitat = Mathf.Clamp(startingHabitat, 0f, 100f);
            StartingDisturbance = Mathf.Clamp(startingDisturbance, 0f, 100f);
            AdjacentParcelIds = adjacentParcelIds ?? Array.Empty<string>();
        }

        public string Id { get; }
        public string DisplayName { get; }
        public int MinX { get; }
        public int MaxX { get; }
        public int MinZ { get; }
        public int MaxZ { get; }
        public ParcelTags Tags { get; }
        public float StartingStability { get; }
        public float StartingHabitat { get; }
        public float StartingDisturbance { get; }
        public IReadOnlyList<string> AdjacentParcelIds { get; }

        public bool Contains(GridCoord cell)
        {
            return cell.X >= MinX &&
                   cell.X <= MaxX &&
                   cell.Z >= MinZ &&
                   cell.Z <= MaxZ;
        }
    }

    public sealed class ParkMapDefinition
    {
        private readonly Dictionary<string, ParcelDefinition> _parcelsById;

        public ParkMapDefinition(
            int halfWidth,
            int halfHeight,
            GridCoord sourceCell,
            IReadOnlyList<ParcelDefinition> parcels)
        {
            HalfWidth = halfWidth;
            HalfHeight = halfHeight;
            SourceCell = sourceCell;
            Parcels = parcels ?? throw new ArgumentNullException(nameof(parcels));
            _parcelsById = new Dictionary<string, ParcelDefinition>(StringComparer.Ordinal);
            for (int i = 0; i < Parcels.Count; i++)
            {
                ParcelDefinition parcel = Parcels[i];
                if (parcel == null ||
                    string.IsNullOrWhiteSpace(parcel.Id) ||
                    _parcelsById.ContainsKey(parcel.Id))
                {
                    throw new ArgumentException("Parcel ids must be present and unique.", nameof(parcels));
                }

                _parcelsById.Add(parcel.Id, parcel);
            }
        }

        public int HalfWidth { get; }
        public int HalfHeight { get; }
        public GridCoord SourceCell { get; }
        public IReadOnlyList<ParcelDefinition> Parcels { get; }

        public bool IsInsideBoundary(GridCoord cell)
        {
            return Mathf.Abs(cell.X) <= HalfWidth &&
                   Mathf.Abs(cell.Z) <= HalfHeight;
        }

        public bool IsVisitorPathCell(GridCoord cell)
        {
            float x = cell.X * ParkTuning.GridSize;
            float z = cell.Z * ParkTuning.GridSize;
            bool horizontal =
                Mathf.Abs(Mathf.Abs(z) - 15f) < 1.45f &&
                Mathf.Abs(x) <= 20.8f;
            bool vertical =
                Mathf.Abs(Mathf.Abs(x) - 20f) < 1.45f &&
                Mathf.Abs(z) <= 15.8f;
            return horizontal || vertical;
        }

        public bool TryGetParcel(string parcelId, out ParcelDefinition parcel)
        {
            return _parcelsById.TryGetValue(parcelId, out parcel);
        }

        public ParcelDefinition ParcelAt(GridCoord cell)
        {
            for (int i = 0; i < Parcels.Count; i++)
            {
                if (Parcels[i].Contains(cell))
                {
                    return Parcels[i];
                }
            }

            return null;
        }
    }

    public sealed class ParkScenarioDefinition
    {
        public ParkScenarioDefinition(
            string id,
            string contentVersion,
            int randomSeed,
            ParkMapDefinition map)
        {
            Id = id;
            ContentVersion = contentVersion;
            RandomSeed = randomSeed == 0 ? 1 : randomSeed;
            Map = map ?? throw new ArgumentNullException(nameof(map));
        }

        public string Id { get; }
        public string ContentVersion { get; }
        public int RandomSeed { get; }
        public ParkMapDefinition Map { get; }
    }

    public static class ParkScenarioCatalog
    {
        private static readonly ParkScenarioDefinition BisonBasinDefinition =
            new ParkScenarioDefinition(
                ParkContentIds.BisonBasinScenario,
                ParkContentIds.CurrentBisonBasinContentVersion,
                0x19F26,
                new ParkMapDefinition(
                    ParkTuning.GridHalfWidth,
                    ParkTuning.GridHalfHeight,
                    new GridCoord(0, 0),
                    new[]
                    {
                        new ParcelDefinition(
                            "trailhead",
                            "Trailhead",
                            -12,
                            12,
                            -10,
                            -5,
                            ParcelTags.Entrance,
                            72f,
                            38f,
                            55f,
                            "visitor-ridge",
                            "quiet-meadow"),
                        new ParcelDefinition(
                            "visitor-ridge",
                            "Visitor Ridge",
                            -12,
                            0,
                            -4,
                            10,
                            ParcelTags.VisitorPriority | ParcelTags.GeothermalSource,
                            48f,
                            34f,
                            70f,
                            "trailhead",
                            "quiet-meadow"),
                        new ParcelDefinition(
                            "quiet-meadow",
                            "Quiet Meadow",
                            1,
                            12,
                            -4,
                            10,
                            ParcelTags.HabitatPriority,
                            62f,
                            68f,
                            22f,
                            "trailhead",
                            "visitor-ridge")
                    }));

        public static ParkScenarioDefinition BisonBasin => BisonBasinDefinition;

        public static bool TryGet(string scenarioId, out ParkScenarioDefinition definition)
        {
            if (string.IsNullOrWhiteSpace(scenarioId) ||
                string.Equals(
                    scenarioId,
                    ParkContentIds.BisonBasinScenario,
                    StringComparison.Ordinal))
            {
                definition = BisonBasinDefinition;
                return true;
            }

            definition = null;
            return false;
        }
    }

    [Serializable]
    public sealed class ParcelSaveState
    {
        public string ParcelId;
        public float Stability;
        public float Habitat;
        public float Disturbance;
        public int AccessPolicy;
        public int ScarSeverity;
        public int HistoricalScars;
    }

    public readonly struct ParcelSnapshot
    {
        public ParcelSnapshot(
            string parcelId,
            string displayName,
            float stability,
            float habitat,
            float disturbance,
            ParcelAccessPolicy accessPolicy,
            int scarSeverity,
            int historicalScars,
            ParcelHealthBand healthBand)
        {
            ParcelId = parcelId;
            DisplayName = displayName;
            Stability = stability;
            Habitat = habitat;
            Disturbance = disturbance;
            AccessPolicy = accessPolicy;
            ScarSeverity = scarSeverity;
            HistoricalScars = historicalScars;
            HealthBand = healthBand;
        }

        public string ParcelId { get; }
        public string DisplayName { get; }
        public float Stability { get; }
        public float Habitat { get; }
        public float Disturbance { get; }
        public ParcelAccessPolicy AccessPolicy { get; }
        public int ScarSeverity { get; }
        public int HistoricalScars { get; }
        public ParcelHealthBand HealthBand { get; }
    }

    public sealed class ParkMapState
    {
        private readonly Dictionary<string, ParcelSaveState> _states =
            new Dictionary<string, ParcelSaveState>(StringComparer.Ordinal);

        public ParkMapState(ParkMapDefinition definition)
        {
            Definition = definition ?? throw new ArgumentNullException(nameof(definition));
            Restore(null);
        }

        public ParkMapDefinition Definition { get; }

        public ParcelSnapshot GetSnapshot(string parcelId)
        {
            if (!Definition.TryGetParcel(parcelId, out ParcelDefinition definition) ||
                !_states.TryGetValue(parcelId, out ParcelSaveState state))
            {
                throw new ArgumentOutOfRangeException(nameof(parcelId), parcelId, null);
            }

            return new ParcelSnapshot(
                parcelId,
                definition.DisplayName,
                state.Stability,
                state.Habitat,
                state.Disturbance,
                NormalizeAccessPolicy(definition, state.AccessPolicy),
                Mathf.Max(0, state.ScarSeverity),
                Mathf.Max(0, state.HistoricalScars),
                EvaluateHealth(state));
        }

        public IReadOnlyList<ParcelSnapshot> CreateSnapshot()
        {
            List<ParcelSnapshot> result =
                new List<ParcelSnapshot>(Definition.Parcels.Count);
            for (int i = 0; i < Definition.Parcels.Count; i++)
            {
                result.Add(GetSnapshot(Definition.Parcels[i].Id));
            }

            return result;
        }

        public List<ParcelSaveState> Capture()
        {
            List<ParcelSaveState> result =
                new List<ParcelSaveState>(Definition.Parcels.Count);
            for (int i = 0; i < Definition.Parcels.Count; i++)
            {
                ParcelSaveState state = _states[Definition.Parcels[i].Id];
                result.Add(new ParcelSaveState
                {
                    ParcelId = state.ParcelId,
                    Stability = state.Stability,
                    Habitat = state.Habitat,
                    Disturbance = state.Disturbance,
                    AccessPolicy = state.AccessPolicy,
                    ScarSeverity = state.ScarSeverity,
                    HistoricalScars = state.HistoricalScars
                });
            }

            return result;
        }

        public void Restore(IReadOnlyList<ParcelSaveState> savedStates)
        {
            _states.Clear();
            for (int i = 0; i < Definition.Parcels.Count; i++)
            {
                ParcelDefinition parcel = Definition.Parcels[i];
                _states.Add(parcel.Id, new ParcelSaveState
                {
                    ParcelId = parcel.Id,
                    Stability = parcel.StartingStability,
                    Habitat = parcel.StartingHabitat,
                    Disturbance = parcel.StartingDisturbance,
                    AccessPolicy = (int)DefaultAccessPolicy(parcel),
                    ScarSeverity = 0,
                    HistoricalScars = 0
                });
            }

            if (savedStates == null)
            {
                return;
            }

            for (int i = 0; i < savedStates.Count; i++)
            {
                ParcelSaveState source = savedStates[i];
                if (source == null ||
                    !_states.TryGetValue(source.ParcelId, out ParcelSaveState target))
                {
                    continue;
                }

                target.Stability = Mathf.Clamp(source.Stability, 0f, 100f);
                target.Habitat = Mathf.Clamp(source.Habitat, 0f, 100f);
                target.Disturbance = Mathf.Clamp(source.Disturbance, 0f, 100f);
                target.AccessPolicy = (int)NormalizeAccessPolicy(
                    Definition.Parcels.FindById(source.ParcelId),
                    source.AccessPolicy);
                target.ScarSeverity = Mathf.Clamp(source.ScarSeverity, 0, 3);
                target.HistoricalScars = Mathf.Max(
                    target.ScarSeverity,
                    source.HistoricalScars);
            }
        }

        public void SetAccessPolicy(
            string parcelId,
            ParcelAccessPolicy policy)
        {
            if (!_states.TryGetValue(parcelId, out ParcelSaveState state))
            {
                throw new ArgumentOutOfRangeException(nameof(parcelId), parcelId, null);
            }

            if (!Enum.IsDefined(typeof(ParcelAccessPolicy), policy))
            {
                throw new ArgumentOutOfRangeException(nameof(policy), policy, null);
            }

            state.AccessPolicy = (int)policy;
        }

        public void ApplyMetricDelta(
            string parcelId,
            float stabilityDelta,
            float habitatDelta,
            float disturbanceDelta)
        {
            if (!_states.TryGetValue(parcelId, out ParcelSaveState state))
            {
                throw new ArgumentOutOfRangeException(nameof(parcelId), parcelId, null);
            }

            state.Stability = Mathf.Clamp(state.Stability + stabilityDelta, 0f, 100f);
            state.Habitat = Mathf.Clamp(state.Habitat + habitatDelta, 0f, 100f);
            state.Disturbance = Mathf.Clamp(
                state.Disturbance + disturbanceDelta,
                0f,
                100f);
        }

        public bool AddRepairBacklog(string parcelId)
        {
            if (!_states.TryGetValue(parcelId, out ParcelSaveState state))
            {
                throw new ArgumentOutOfRangeException(nameof(parcelId), parcelId, null);
            }

            bool created = state.ScarSeverity <= 0;
            state.ScarSeverity = Mathf.Clamp(state.ScarSeverity + 1, 1, 3);
            if (created)
            {
                state.HistoricalScars++;
            }

            return created;
        }

        public void ClearRepairBacklog(string parcelId)
        {
            if (!_states.TryGetValue(parcelId, out ParcelSaveState state))
            {
                throw new ArgumentOutOfRangeException(nameof(parcelId), parcelId, null);
            }

            state.ScarSeverity = 0;
        }

        public static bool TryValidate(
            ParkMapDefinition definition,
            IReadOnlyList<ParcelSaveState> savedStates,
            out string error)
        {
            HashSet<string> ids = new HashSet<string>(StringComparer.Ordinal);
            if (savedStates != null)
            {
                for (int i = 0; i < savedStates.Count; i++)
                {
                    ParcelSaveState state = savedStates[i];
                    if (state == null ||
                        string.IsNullOrWhiteSpace(state.ParcelId) ||
                        !definition.TryGetParcel(state.ParcelId, out _) ||
                        !ids.Add(state.ParcelId))
                    {
                        error = $"Parcel entry {i} has an unknown or duplicate id.";
                        return false;
                    }

                    if (!IsFinite(state.Stability) ||
                        !IsFinite(state.Habitat) ||
                        !IsFinite(state.Disturbance))
                    {
                        error = $"Parcel {state.ParcelId} contains a non-finite metric.";
                        return false;
                    }

                    if (!Enum.IsDefined(
                            typeof(ParcelAccessPolicy),
                            state.AccessPolicy) ||
                        state.ScarSeverity < 0 ||
                        state.ScarSeverity > 3 ||
                        state.HistoricalScars < state.ScarSeverity)
                    {
                        error = $"Parcel {state.ParcelId} contains invalid restoration state.";
                        return false;
                    }
                }
            }

            error = string.Empty;
            return true;
        }

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }

        private static ParcelAccessPolicy DefaultAccessPolicy(
            ParcelDefinition definition)
        {
            return (definition.Tags & ParcelTags.Entrance) != 0
                ? ParcelAccessPolicy.Open
                : ParcelAccessPolicy.Unset;
        }

        private static ParcelAccessPolicy NormalizeAccessPolicy(
            ParcelDefinition definition,
            int serializedPolicy)
        {
            if (Enum.IsDefined(
                    typeof(ParcelAccessPolicy),
                    serializedPolicy))
            {
                ParcelAccessPolicy policy =
                    (ParcelAccessPolicy)serializedPolicy;
                if (policy != ParcelAccessPolicy.Unset)
                {
                    return policy;
                }
            }

            return DefaultAccessPolicy(definition);
        }

        private static ParcelHealthBand EvaluateHealth(ParcelSaveState state)
        {
            if (state.Stability < 35f ||
                state.Habitat < 25f ||
                state.Disturbance > 90f ||
                state.ScarSeverity > 0)
            {
                return ParcelHealthBand.Critical;
            }

            if (state.Stability < 55f ||
                state.Habitat < 45f ||
                state.Disturbance > 70f)
            {
                return ParcelHealthBand.AtRisk;
            }

            if ((ParcelAccessPolicy)state.AccessPolicy ==
                ParcelAccessPolicy.Closed)
            {
                return ParcelHealthBand.Recovering;
            }

            return ParcelHealthBand.Ready;
        }
    }

    internal static class ParcelDefinitionListExtensions
    {
        public static ParcelDefinition FindById(
            this IReadOnlyList<ParcelDefinition> parcels,
            string parcelId)
        {
            for (int i = 0; i < parcels.Count; i++)
            {
                if (string.Equals(
                        parcels[i].Id,
                        parcelId,
                        StringComparison.Ordinal))
                {
                    return parcels[i];
                }
            }

            throw new ArgumentOutOfRangeException(nameof(parcelId), parcelId, null);
        }
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;

namespace GeyserGardens.Core
{
    public sealed class SteamNetworkModel
    {
        private readonly List<StructureState> _structures = new List<StructureState>();
        private readonly Dictionary<GridCoord, StructureState> _occupancy =
            new Dictionary<GridCoord, StructureState>();
        private readonly Dictionary<YellowstoneHexCoordinate, StructureState>
            _surfaceWorldOccupancy =
                new Dictionary<YellowstoneHexCoordinate, StructureState>();
        private readonly Dictionary<YellowstoneHexCoordinate, StructureState>
            _buriedWorldOccupancy =
                new Dictionary<YellowstoneHexCoordinate, StructureState>();
        private static readonly YellowstoneHexCoordinate[] WorldDirections =
        {
            new YellowstoneHexCoordinate(1, 0),
            new YellowstoneHexCoordinate(0, 1),
            new YellowstoneHexCoordinate(-1, 1),
            new YellowstoneHexCoordinate(-1, 0),
            new YellowstoneHexCoordinate(0, -1),
            new YellowstoneHexCoordinate(1, -1)
        };
        private int _nextStructureId = 1;
        private float _operatingDrawMultiplier = 1f;
        private float _eruptionDamageMultiplier = 1f;
        private float _hubWorkingMinimum = ParkTuning.HubWorkingMinimum;
        private float _hubWorkingMaximum = ParkTuning.HubWorkingMaximum;
        private readonly int _halfWidth;
        private readonly int _halfHeight;

        public SteamNetworkModel(GridCoord sourceCell) : this(
            sourceCell,
            ParkTuning.GridHalfWidth,
            ParkTuning.GridHalfHeight)
        {
        }

        public SteamNetworkModel(ParkMapDefinition map) : this(
            map.SourceCell,
            map.HalfWidth,
            map.HalfHeight)
        {
        }

        private SteamNetworkModel(
            GridCoord sourceCell,
            int halfWidth,
            int halfHeight)
        {
            SourceCell = sourceCell;
            _halfWidth = halfWidth;
            _halfHeight = halfHeight;
            Pressure = ParkTuning.StartingPressure;
        }

        public GridCoord SourceCell { get; }
        public float Pressure { get; private set; }
        public PressureBand Band => ParkTuning.BandFor(Pressure);
        public IReadOnlyList<StructureState> Structures => _structures;

        public void ConfigureResearch(
            bool reinforcedHubs,
            bool rangerDispatch)
        {
            _operatingDrawMultiplier = reinforcedHubs ? 0.82f : 1f;
            _eruptionDamageMultiplier = rangerDispatch ? 0.65f : 1f;
            _hubWorkingMinimum = reinforcedHubs ? 15f : ParkTuning.HubWorkingMinimum;
            _hubWorkingMaximum = reinforcedHubs ? 90f : ParkTuning.HubWorkingMaximum;
        }

        public bool TryPlace(
            BuildKind kind,
            GridCoord cell,
            int rotationQuarterTurns,
            out StructureState structure,
            out string reason)
        {
            structure = null;

            if (!IsInsideBounds(cell))
            {
                reason = "That cell is outside the park boundary.";
                return false;
            }

            if (cell == SourceCell)
            {
                reason = "The geyser source occupies that cell.";
                return false;
            }

            if (_occupancy.ContainsKey(cell))
            {
                reason = "That grid cell is already occupied.";
                return false;
            }

            structure = new StructureState
            {
                Id = _nextStructureId++,
                DefinitionId = ParkContentIds.BuildId(kind),
                Kind = kind,
                Cell = cell,
                RotationQuarterTurns = Mod(rotationQuarterTurns, 4),
                Condition = 100f
            };

            _structures.Add(structure);
            _occupancy.Add(cell, structure);
            RecalculateConnectivity();
            reason = string.Empty;
            return true;
        }

        public bool TryPlaceOnWorldTile(
            BuildKind kind,
            YellowstoneHexCoordinate coordinate,
            int rotationQuarterTurns,
            out StructureState structure,
            out string reason)
        {
            structure = null;
            if (!YellowstoneContinuousMap.TryGetTile(
                    coordinate,
                    out YellowstoneWorldTile tile) ||
                tile.Biome == YellowstoneTileBiome.Lake)
            {
                reason = "Choose solid land inside Yellowstone.";
                return false;
            }

            YellowstoneHexCoordinate sourceCoordinate =
                YellowstoneContinuousMap.NearestTile(
                    new Vector2(
                        SourceCell.X * ParkTuning.GridSize,
                        SourceCell.Z * ParkTuning.GridSize)).Coordinate;
            if (coordinate.Equals(sourceCoordinate))
            {
                reason = "The geyser itself already defines this land.";
                return false;
            }

            Dictionary<YellowstoneHexCoordinate, StructureState> occupancy =
                kind == BuildKind.Pipe
                    ? _buriedWorldOccupancy
                    : _surfaceWorldOccupancy;
            if (occupancy.ContainsKey(coordinate))
            {
                reason = kind == BuildKind.Pipe
                    ? "A buried Steamline already crosses this land."
                    : "This land already has a primary use.";
                return false;
            }

            structure = new StructureState
            {
                Id = _nextStructureId++,
                DefinitionId = ParkContentIds.BuildId(kind),
                Kind = kind,
                Cell = YellowstoneContinuousMap.LegacyGridCell(coordinate),
                HasWorldTile = true,
                WorldQ = coordinate.Q,
                WorldR = coordinate.R,
                RotationQuarterTurns = Mod(rotationQuarterTurns, 4),
                Condition = 100f
            };

            _structures.Add(structure);
            occupancy.Add(coordinate, structure);
            RecalculateConnectivity();
            reason = string.Empty;
            return true;
        }

        public bool TryRemove(int structureId, out StructureState removed)
        {
            removed = Find(structureId);
            if (removed == null)
            {
                return false;
            }

            _structures.Remove(removed);
            if (removed.HasWorldTile)
            {
                Dictionary<YellowstoneHexCoordinate, StructureState> occupancy =
                    removed.Kind == BuildKind.Pipe
                        ? _buriedWorldOccupancy
                        : _surfaceWorldOccupancy;
                occupancy.Remove(removed.WorldTile);
            }
            else
            {
                _occupancy.Remove(removed.Cell);
            }

            RecalculateConnectivity();
            return true;
        }

        public bool TryRepair(int structureId, out StructureState repaired)
        {
            repaired = Find(structureId);
            if (repaired == null || repaired.Condition >= 99.99f)
            {
                return false;
            }

            repaired.Condition = 100f;
            RecalculateConnectivity();
            return true;
        }

        public bool TryManualVent(int structureId, out string reason)
        {
            StructureState vent = Find(structureId);
            if (vent == null || vent.Kind != BuildKind.ManualVent)
            {
                reason = "Select a manual vent.";
                return false;
            }

            if (!vent.IsFunctional)
            {
                reason = "This vent is broken and must be repaired.";
                return false;
            }

            if (!vent.Connected)
            {
                reason = "This vent is not connected to the geyser.";
                return false;
            }

            if (vent.CooldownRemaining > 0f)
            {
                reason = $"Vent cooling down: {vent.CooldownRemaining:0.0}s.";
                return false;
            }

            Pressure = Mathf.Max(0f, Pressure - ParkTuning.ManualVentAmount);
            vent.CooldownRemaining = ParkTuning.ManualVentCooldown;
            reason = string.Empty;
            return true;
        }

        public bool TryToggleWhistle(int structureId, out bool active, out string reason)
        {
            return TryToggleLure(structureId, BuildKind.BisonWhistle, out active, out reason);
        }

        public bool TryToggleLure(
            int structureId,
            BuildKind expectedKind,
            out bool active,
            out string reason)
        {
            active = false;
            StructureState whistle = Find(structureId);
            if (whistle == null || whistle.Kind != expectedKind ||
                (expectedKind != BuildKind.BisonWhistle &&
                 expectedKind != BuildKind.FoxFlute))
            {
                reason = "Select a connected wildlife lure.";
                return false;
            }

            if (!whistle.IsFunctional)
            {
                reason = "This whistle is broken and must be repaired.";
                return false;
            }

            if (!whistle.Connected)
            {
                reason = "Connect the whistle to the steam network first.";
                return false;
            }

            bool shouldActivate = !whistle.Active;
            if (shouldActivate)
            {
                for (int i = 0; i < _structures.Count; i++)
                {
                    StructureState other = _structures[i];
                    if (other.Kind == BuildKind.BisonWhistle ||
                        other.Kind == BuildKind.FoxFlute)
                    {
                        other.Active = false;
                    }
                }
            }

            whistle.Active = shouldActivate;
            active = whistle.Active;
            reason = string.Empty;
            return true;
        }

        public NetworkTickResult Tick(float deltaTime)
        {
            return Tick(deltaTime, ParkTuning.SourcePressurePerSecond);
        }

        public NetworkTickResult Tick(
            float deltaTime,
            float sourcePressurePerSecond)
        {
            PressureBand previousBand = Band;
            float drain = 0f;

            for (int i = 0; i < _structures.Count; i++)
            {
                StructureState structure = _structures[i];
                structure.CooldownRemaining = Mathf.Max(0f, structure.CooldownRemaining - deltaTime);

                if (!structure.Connected || !structure.IsFunctional)
                {
                    if (structure.Kind == BuildKind.BisonWhistle ||
                        structure.Kind == BuildKind.FoxFlute ||
                        structure.Kind == BuildKind.BloomVent ||
                        structure.Kind == BuildKind.ApexReservoir)
                    {
                        structure.Active = false;
                    }

                    continue;
                }

                switch (structure.Kind)
                {
                    case BuildKind.ManualVent:
                        drain += ParkTuning.VentPassiveDrawPerSecond;
                        break;
                    case BuildKind.PowerHub:
                        drain += ParkTuning.HubDrawPerSecond;
                        break;
                    case BuildKind.BisonWhistle:
                        if (structure.Active)
                        {
                            drain += ParkTuning.WhistleDrawPerSecond;
                        }

                        break;
                    case BuildKind.FoxFlute:
                        if (structure.Active)
                        {
                            drain += ParkTuning.FoxFluteDrawPerSecond;
                        }

                        break;
                    case BuildKind.BloomVent:
                        if (structure.Active)
                        {
                            drain += ParkTuning.BloomDrawPerSecond;
                        }

                        break;
                    case BuildKind.ApexReservoir:
                        if (structure.Active)
                        {
                            drain += ParkTuning.ApexDrawPerSecond;
                        }

                        break;
                }
            }

            Pressure +=
                (sourcePressurePerSecond -
                 drain * _operatingDrawMultiplier) *
                deltaTime;
            Pressure = Mathf.Max(0f, Pressure);

            bool erupted = Pressure >= 100f;
            if (erupted)
            {
                DamageForEruption();
                Pressure = ParkTuning.EruptionResetPressure;
            }

            return new NetworkTickResult(erupted, previousBand, Band);
        }

        public bool HasWorkingHub()
        {
            if (Pressure < _hubWorkingMinimum || Pressure > _hubWorkingMaximum)
            {
                return false;
            }

            return Count(BuildKind.PowerHub, connectedOnly: true, functionalOnly: true) > 0;
        }

        public bool HasActiveConnectedWhistle()
        {
            return HasActiveConnectedLure(BuildKind.BisonWhistle);
        }

        public bool HasActiveConnectedLure(BuildKind kind)
        {
            for (int i = 0; i < _structures.Count; i++)
            {
                StructureState structure = _structures[i];
                if (structure.Kind == kind &&
                    structure.Active &&
                    structure.Connected &&
                    structure.IsFunctional)
                {
                    return true;
                }
            }

            return false;
        }

        public void AdjustPressure(float amount)
        {
            Pressure = Mathf.Clamp(Pressure + amount, 0f, 99.9f);
        }

        public int Count(BuildKind kind, bool connectedOnly = false, bool functionalOnly = false)
        {
            int count = 0;
            for (int i = 0; i < _structures.Count; i++)
            {
                StructureState structure = _structures[i];
                if (structure.Kind != kind ||
                    (connectedOnly && !structure.Connected) ||
                    (functionalOnly && !structure.IsFunctional))
                {
                    continue;
                }

                count++;
            }

            return count;
        }

        public int CountInParcel(
            BuildKind kind,
            ParkMapDefinition map,
            string parcelId,
            bool connectedOnly = false,
            bool functionalOnly = false)
        {
            int count = 0;
            for (int i = 0; i < _structures.Count; i++)
            {
                StructureState structure = _structures[i];
                ParcelDefinition parcel = map.ParcelAt(structure.Cell);
                if (structure.Kind != kind ||
                    parcel == null ||
                    !string.Equals(parcel.Id, parcelId, StringComparison.Ordinal) ||
                    (connectedOnly && !structure.Connected) ||
                    (functionalOnly && !structure.IsFunctional))
                {
                    continue;
                }

                count++;
            }

            return count;
        }

        public int CountStructuresInParcel(
            ParkMapDefinition map,
            string parcelId)
        {
            int count = 0;
            for (int i = 0; i < _structures.Count; i++)
            {
                ParcelDefinition parcel = map.ParcelAt(_structures[i].Cell);
                if (parcel != null &&
                    string.Equals(parcel.Id, parcelId, StringComparison.Ordinal))
                {
                    count++;
                }
            }

            return count;
        }

        public int ApplyConditionDelta(
            ParkMapDefinition map,
            string parcelId,
            float delta)
        {
            int affected = 0;
            bool functionalBoundaryChanged = false;
            for (int i = 0; i < _structures.Count; i++)
            {
                StructureState structure = _structures[i];
                ParcelDefinition parcel = map.ParcelAt(structure.Cell);
                if (parcel == null ||
                    !string.Equals(parcel.Id, parcelId, StringComparison.Ordinal))
                {
                    continue;
                }

                bool wasFunctional = structure.IsFunctional;
                structure.Condition = Mathf.Clamp(
                    structure.Condition + delta,
                    0f,
                    100f);
                if (!structure.IsFunctional)
                {
                    structure.Active = false;
                }

                functionalBoundaryChanged |= wasFunctional != structure.IsFunctional;
                affected++;
            }

            if (functionalBoundaryChanged)
            {
                RecalculateConnectivity();
            }

            return affected;
        }

        public StructureState Find(int structureId)
        {
            for (int i = 0; i < _structures.Count; i++)
            {
                if (_structures[i].Id == structureId)
                {
                    return _structures[i];
                }
            }

            return null;
        }

        public StructureState FindAt(GridCoord cell)
        {
            _occupancy.TryGetValue(cell, out StructureState result);
            return result;
        }

        public StructureState FindSurfaceAtWorldTile(
            YellowstoneHexCoordinate coordinate)
        {
            _surfaceWorldOccupancy.TryGetValue(
                coordinate,
                out StructureState result);
            return result;
        }

        public StructureState FindBuriedAtWorldTile(
            YellowstoneHexCoordinate coordinate)
        {
            _buriedWorldOccupancy.TryGetValue(
                coordinate,
                out StructureState result);
            return result;
        }

        public bool HasFunctionalConduitAtWorldTile(
            YellowstoneHexCoordinate coordinate)
        {
            return IsFunctionalConduit(
                       FindSurfaceAtWorldTile(coordinate)) ||
                   IsFunctionalConduit(
                       FindBuriedAtWorldTile(coordinate));
        }

        public void Restore(IReadOnlyList<StructureState> structures, float pressure)
        {
            _structures.Clear();
            _occupancy.Clear();
            _surfaceWorldOccupancy.Clear();
            _buriedWorldOccupancy.Clear();
            _nextStructureId = 1;

            if (structures != null)
            {
                for (int i = 0; i < structures.Count; i++)
                {
                    StructureState clone = structures[i].Clone();
                    if (string.IsNullOrWhiteSpace(clone.DefinitionId))
                    {
                        clone.DefinitionId = ParkContentIds.BuildId(clone.Kind);
                    }

                    _structures.Add(clone);
                    if (clone.HasWorldTile)
                    {
                        Dictionary<YellowstoneHexCoordinate, StructureState>
                            occupancy =
                                clone.Kind == BuildKind.Pipe
                                    ? _buriedWorldOccupancy
                                    : _surfaceWorldOccupancy;
                        occupancy[clone.WorldTile] = clone;
                    }
                    else
                    {
                        _occupancy[clone.Cell] = clone;
                    }

                    _nextStructureId = Mathf.Max(_nextStructureId, clone.Id + 1);
                }
            }

            Pressure = Mathf.Clamp(pressure, 0f, 99.9f);
            RecalculateConnectivity();
        }

        public void SetPressureForTests(float pressure)
        {
            Pressure = Mathf.Clamp(pressure, 0f, 100f);
        }

        private void DamageForEruption()
        {
            for (int i = 0; i < _structures.Count; i++)
            {
                StructureState structure = _structures[i];
                bool inBlastArea = ParkTuning.IsInsideBlastRadius(
                    structure.Cell,
                    SourceCell);
                if (!structure.Connected && !inBlastArea)
                {
                    continue;
                }

                structure.Condition = Mathf.Max(
                    0f,
                    structure.Condition -
                    ParkTuning.EruptionDamage * _eruptionDamageMultiplier);
                if (!structure.IsFunctional)
                {
                    structure.Active = false;
                }
            }

            RecalculateConnectivity();
        }

        private void RecalculateConnectivity()
        {
            for (int i = 0; i < _structures.Count; i++)
            {
                _structures[i].Connected = false;
                if (!_structures[i].IsFunctional &&
                    (_structures[i].Kind == BuildKind.BisonWhistle ||
                     _structures[i].Kind == BuildKind.FoxFlute))
                {
                    _structures[i].Active = false;
                }
            }

            Queue<GridCoord> frontier = new Queue<GridCoord>();
            HashSet<GridCoord> visited = new HashSet<GridCoord> { SourceCell };
            frontier.Enqueue(SourceCell);

            while (frontier.Count > 0)
            {
                GridCoord current = frontier.Dequeue();
                for (int directionIndex = 0;
                     directionIndex < GridCoord.CardinalDirections.Length;
                     directionIndex++)
                {
                    GridCoord neighbor = current + GridCoord.CardinalDirections[directionIndex];
                    if (visited.Contains(neighbor) ||
                        !_occupancy.TryGetValue(neighbor, out StructureState structure) ||
                        !structure.IsConduit ||
                        !structure.IsFunctional)
                    {
                        continue;
                    }

                    visited.Add(neighbor);
                    structure.Connected = true;
                    frontier.Enqueue(neighbor);
                }
            }

            YellowstoneHexCoordinate sourceCoordinate =
                YellowstoneContinuousMap.NearestTile(
                    new Vector2(
                        SourceCell.X * ParkTuning.GridSize,
                        SourceCell.Z * ParkTuning.GridSize)).Coordinate;
            Queue<YellowstoneHexCoordinate> worldFrontier =
                new Queue<YellowstoneHexCoordinate>();
            HashSet<YellowstoneHexCoordinate> worldVisited =
                new HashSet<YellowstoneHexCoordinate> { sourceCoordinate };
            worldFrontier.Enqueue(sourceCoordinate);
            for (int i = 0; i < _structures.Count; i++)
            {
                StructureState candidate = _structures[i];
                if (candidate == null ||
                    !candidate.HasWorldTile ||
                    candidate.Kind != BuildKind.PowerHub ||
                    !candidate.IsFunctional ||
                    !YellowstoneContinuousMap.TryGetTile(
                        candidate.WorldTile,
                        out YellowstoneWorldTile sourceTile) ||
                    !YellowstoneContinuousMap.IsGeothermalSource(sourceTile) ||
                    !worldVisited.Add(candidate.WorldTile))
                {
                    continue;
                }

                // A hub placed directly on a strong geyser is a local source.
                // This lets the player choose where to draw power instead of
                // extending every steamline from the opening basin.
                worldFrontier.Enqueue(candidate.WorldTile);
            }

            while (worldFrontier.Count > 0)
            {
                YellowstoneHexCoordinate current = worldFrontier.Dequeue();
                MarkWorldConduitsConnected(current);
                for (int directionIndex = 0;
                     directionIndex < WorldDirections.Length;
                     directionIndex++)
                {
                    YellowstoneHexCoordinate direction =
                        WorldDirections[directionIndex];
                    YellowstoneHexCoordinate neighbor =
                        new YellowstoneHexCoordinate(
                            current.Q + direction.Q,
                            current.R + direction.R);
                    if (worldVisited.Contains(neighbor) ||
                        !HasFunctionalConduitAtWorldTile(neighbor))
                    {
                        continue;
                    }

                    worldVisited.Add(neighbor);
                    MarkWorldConduitsConnected(neighbor);
                    worldFrontier.Enqueue(neighbor);
                }
            }
        }

        private void MarkWorldConduitsConnected(
            YellowstoneHexCoordinate coordinate)
        {
            StructureState surface = FindSurfaceAtWorldTile(coordinate);
            if (IsFunctionalConduit(surface))
            {
                surface.Connected = true;
            }

            StructureState buried = FindBuriedAtWorldTile(coordinate);
            if (IsFunctionalConduit(buried))
            {
                buried.Connected = true;
            }
        }

        private static bool IsFunctionalConduit(StructureState structure)
        {
            return structure != null &&
                   structure.IsConduit &&
                   structure.IsFunctional;
        }

        private bool IsInsideBounds(GridCoord cell)
        {
            return Mathf.Abs(cell.X) <= _halfWidth &&
                   Mathf.Abs(cell.Z) <= _halfHeight;
        }

        private static int Mod(int value, int modulus)
        {
            int result = value % modulus;
            return result < 0 ? result + modulus : result;
        }
    }
}

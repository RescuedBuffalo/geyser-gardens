using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace GeyserGardens.Core
{
    [Serializable]
    public sealed class TouristSaveState
    {
        public float X;
        public float Z;
        public float Satisfaction;
        public float Boredom;
        public int RouteIndex;
        public float SpawnDelay;
        public float PlatformVisitTimer;
        public float PlatformCooldown;
        public float PanicTimer;
        public bool GoingToPlatform;
        public float PlatformTargetX;
        public float PlatformTargetZ;
        public int PlatformWaypointIndex;
    }

    [Serializable]
    public sealed class ParkSaveData
    {
        public int Version = 2;
        public string ScenarioId = ParkContentIds.BisonBasinScenario;
        public string ContentVersion =
            ParkContentIds.CurrentBisonBasinContentVersion;
        public long SimulationTick;
        public long RandomState = ParkScenarioCatalog.BisonBasin.RandomSeed;
        public int Cash;
        public int Prestige;
        public int Conservation;
        public int Scrap;
        public int PerfectViews;
        public int FoxViews;
        public int ElkViews;
        public int BisonConservation;
        public int FoxConservation;
        public int ElkConservation;
        public int ManualVents;
        public int AutomatedVents;
        public int Eruptions;
        public int ObjectiveIndex;
        public List<string> CompletedObjectiveIds = new List<string>();
        public int ResearchFlags;
        public bool BasinCertified;
        public bool PowerBlackout;
        public float BlackoutRecovery;
        public int ActiveIncidentKind;
        public float IncidentRemaining;
        public float NextIncidentIn;
        public int IncidentSequence;
        public int IncidentBaselineEruptions;
        public int IncidentBaselineViews;
        public int IncidentsCompleted;
        public float VisitorSatisfaction = 60f;
        public float StableOperationSeconds;
        public float Pressure;
        public float ElapsedSeconds;
        public float KioskIncomeTimer;
        public float PerfectViewCooldown;
        public float PerfectViewDwell;
        public float BisonX;
        public float BisonZ;
        public float FoxX;
        public float FoxZ;
        public float ElkX;
        public float ElkZ;
        public FirstReopeningSaveState FirstReopening =
            new FirstReopeningSaveState();
        public LivingGeothermalSaveState LivingGeothermal =
            new LivingGeothermalSaveState();
        public ControlledPublicAccessSaveState ControlledPublicAccess =
            new ControlledPublicAccessSaveState();
        public RewildingSaveState Rewilding = new RewildingSaveState();
        public FirstMeadowSaveState FirstMeadow =
            new FirstMeadowSaveState();
        public LivingYellowstoneSaveState LivingYellowstone =
            new LivingYellowstoneSaveState();
        public AnimalLivesSaveState AnimalLives =
            new AnimalLivesSaveState();
        public List<ParcelSaveState> Parcels = new List<ParcelSaveState>();
        public List<StructureState> Structures = new List<StructureState>();
        public List<TouristSaveState> Tourists = new List<TouristSaveState>();
    }

    public sealed class ParkSaveService
    {
        private const int CurrentVersion = 2;
        private readonly string _savePath;

        public ParkSaveService(string savePath = null)
        {
            _savePath = string.IsNullOrWhiteSpace(savePath)
                ? Path.Combine(Application.persistentDataPath, "GeyserGardens", "bison-basin.json")
                : savePath;
        }

        public string SavePath => _savePath;

        public bool TrySave(ParkSaveData data, out string error)
        {
            try
            {
                if (data == null)
                {
                    error = "No park state was provided.";
                    return false;
                }

                if (!PrepareFoundationState(data, out error))
                {
                    return false;
                }

                string directory = Path.GetDirectoryName(_savePath);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                data.Version = CurrentVersion;
                string json = JsonUtility.ToJson(data, prettyPrint: true);
                string temporaryPath = _savePath + ".tmp";
                File.WriteAllText(temporaryPath, json);
                if (File.Exists(_savePath))
                {
                    File.Replace(temporaryPath, _savePath, null);
                }
                else
                {
                    File.Move(temporaryPath, _savePath);
                }

                error = string.Empty;
                return true;
            }
            catch (Exception exception)
            {
                error = exception.Message;
                return false;
            }
        }

        public bool TryLoad(out ParkSaveData data, out string error)
        {
            data = null;

            try
            {
                if (!File.Exists(_savePath))
                {
                    error = "No Bison Basin save exists yet.";
                    return false;
                }

                string json = File.ReadAllText(_savePath);
                data = JsonUtility.FromJson<ParkSaveData>(json);
                if (data == null)
                {
                    error = "The save file could not be parsed.";
                    return false;
                }

                if (data.Version < 1 || data.Version > CurrentVersion)
                {
                    error = $"Unsupported save version {data.Version}.";
                    data = null;
                    return false;
                }

                if (data.Version == 1)
                {
                    MigrateFromVersionOne(data);
                }

                if (!PrepareFoundationState(data, out error))
                {
                    data = null;
                    return false;
                }

                error = string.Empty;
                return true;
            }
            catch (Exception exception)
            {
                data = null;
                error = exception.Message;
                return false;
            }
        }

        private static void MigrateFromVersionOne(ParkSaveData data)
        {
            bool completedOriginalCampaign = data.ObjectiveIndex >= 10;
            data.Version = CurrentVersion;
            data.VisitorSatisfaction = 60f;
            data.NextIncidentIn = ParkTuning.FirstIncidentDelay;
            data.BisonConservation = Mathf.Clamp(data.PerfectViews * 20, 0, 100);
            data.ScenarioId = ParkContentIds.BisonBasinScenario;
            data.ContentVersion = ParkContentIds.FoundationContentVersion;
            data.RandomState = ParkScenarioCatalog.BisonBasin.RandomSeed;
            data.CompletedObjectiveIds = MissionCatalog.CompletedThrough(data.ObjectiveIndex);
            if (!completedOriginalCampaign)
            {
                return;
            }

            data.BasinCertified = true;
            data.Cash += 250;
            data.Conservation += 3;
            data.Scrap = 6;
        }

        private static bool PrepareFoundationState(ParkSaveData data, out string error)
        {
            data.Structures ??= new List<StructureState>();
            data.Tourists ??= new List<TouristSaveState>();
            data.CompletedObjectiveIds ??= new List<string>();
            data.Parcels ??= new List<ParcelSaveState>();
            data.FirstReopening ??= new FirstReopeningSaveState();
            data.LivingGeothermal ??= new LivingGeothermalSaveState();
            data.ControlledPublicAccess ??=
                new ControlledPublicAccessSaveState();
            data.Rewilding ??= new RewildingSaveState();
            data.FirstMeadow ??= new FirstMeadowSaveState();
            data.LivingYellowstone ??=
                new LivingYellowstoneSaveState();
            data.AnimalLives ??= new AnimalLivesSaveState();

            if (string.IsNullOrWhiteSpace(data.ScenarioId))
            {
                data.ScenarioId = ParkContentIds.BisonBasinScenario;
            }

            if (!ParkScenarioCatalog.TryGet(
                    data.ScenarioId,
                    out ParkScenarioDefinition scenario))
            {
                error = $"Unknown scenario id '{data.ScenarioId}'.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(data.ContentVersion))
            {
                data.ContentVersion = ParkContentIds.FoundationContentVersion;
            }

            if (string.Equals(
                    data.ContentVersion,
                    ParkContentIds.FoundationContentVersion,
                    StringComparison.Ordinal))
            {
                MigrateFoundationContent(data);
            }

            if (string.Equals(
                    data.ContentVersion,
                    ParkContentIds.FirstReopeningContentVersion,
                    StringComparison.Ordinal))
            {
                MigrateFirstReopeningContent(data);
            }

            if (string.Equals(
                    data.ContentVersion,
                    ParkContentIds.LivingGeothermalContentVersion,
                    StringComparison.Ordinal))
            {
                MigrateLivingGeothermalContent(data);
            }

            if (string.Equals(
                    data.ContentVersion,
                    ParkContentIds.ControlledAccessContentVersion,
                    StringComparison.Ordinal))
            {
                MigrateControlledAccessContent(data);
            }

            if (string.Equals(
                    data.ContentVersion,
                    ParkContentIds.RewildingContentVersion,
                    StringComparison.Ordinal))
            {
                MigrateRewildingContent(data);
            }

            if (string.Equals(
                    data.ContentVersion,
                    ParkContentIds.YellowstoneFoundationContentVersion,
                    StringComparison.Ordinal))
            {
                MigrateYellowstoneFoundationContent(data);
            }

            if (string.Equals(
                    data.ContentVersion,
                    ParkContentIds.LivingYellowstoneContentVersion,
                    StringComparison.Ordinal))
            {
                MigrateLivingYellowstoneContent(data);
            }

            if (string.Equals(
                    data.ContentVersion,
                    ParkContentIds.LivingYellowstoneScaleContentVersion,
                    StringComparison.Ordinal))
            {
                MigrateLivingYellowstoneScaleContent(data);
            }

            if (string.Equals(
                    data.ContentVersion,
                    ParkContentIds.WorldHexConstructionContentVersion,
                    StringComparison.Ordinal))
            {
                MigrateWorldHexConstructionContent(data);
            }

            if (string.Equals(
                    data.ContentVersion,
                    ParkContentIds.RegionalActivationContentVersion,
                    StringComparison.Ordinal))
            {
                MigrateRegionalActivationContent(data);
            }

            if (string.Equals(
                    data.ContentVersion,
                    ParkContentIds.AnimalLivesContentVersion,
                    StringComparison.Ordinal))
            {
                MigrateAnimalLivesContent(data);
            }

            if (string.Equals(
                    data.ContentVersion,
                    ParkContentIds.LivingHerdContentVersion,
                    StringComparison.Ordinal))
            {
                MigrateLivingHerdContent(data);
            }

            if (!string.Equals(
                    data.ContentVersion,
                    ParkContentIds.CurrentBisonBasinContentVersion,
                    StringComparison.Ordinal))
            {
                error = $"Unknown content version '{data.ContentVersion}'.";
                return false;
            }

            if (data.RandomState == 0)
            {
                data.RandomState = scenario.RandomSeed;
            }

            if (data.CompletedObjectiveIds.Count == 0 && data.ObjectiveIndex > 0)
            {
                data.CompletedObjectiveIds =
                    MissionCatalog.CompletedThrough(data.ObjectiveIndex);
            }

            if (!MissionCatalog.TryValidate(data.CompletedObjectiveIds, out error))
            {
                return false;
            }

            if (data.Parcels.Count == 0)
            {
                data.Parcels = new ParkMapState(scenario.Map).Capture();
            }

            if (!ParkMapState.TryValidate(scenario.Map, data.Parcels, out error))
            {
                return false;
            }

            if (!FirstReopeningSystem.TryValidate(
                    data.FirstReopening,
                    scenario.Map,
                    out error))
            {
                return false;
            }

            if (!LivingGeothermalSystem.TryValidate(
                    data.LivingGeothermal,
                    scenario.Map,
                    out error))
            {
                return false;
            }

            if (!ControlledPublicAccessSystem.TryValidate(
                    data.ControlledPublicAccess,
                    scenario.Map,
                    out error))
            {
                return false;
            }

            if (!RewildingSystem.TryValidate(
                    data.Rewilding,
                    scenario.Map,
                    out error))
            {
                return false;
            }

            if (!FirstMeadowSystem.TryValidate(
                    data.FirstMeadow,
                    out error))
            {
                return false;
            }

            if (!LivingYellowstoneSystem.TryValidate(
                    data.LivingYellowstone,
                    out error))
            {
                return false;
            }

            if (!AnimalLivesSystem.TryValidate(
                    data.AnimalLives,
                    out error))
            {
                return false;
            }

            for (int i = 0; i < data.Structures.Count; i++)
            {
                StructureState structure = data.Structures[i];
                if (structure != null && string.IsNullOrWhiteSpace(structure.DefinitionId))
                {
                    structure.DefinitionId = ParkContentIds.BuildId(structure.Kind);
                }
            }

            return ValidateStructures(scenario.Map, data.Structures, out error);
        }

        private static void MigrateFoundationContent(ParkSaveData data)
        {
            data.FirstReopening ??= new FirstReopeningSaveState();
            data.ContentVersion = ParkContentIds.FirstReopeningContentVersion;
        }

        private static void MigrateFirstReopeningContent(ParkSaveData data)
        {
            data.LivingGeothermal ??= new LivingGeothermalSaveState();
            data.ContentVersion = ParkContentIds.LivingGeothermalContentVersion;
        }

        private static void MigrateLivingGeothermalContent(ParkSaveData data)
        {
            data.ControlledPublicAccess ??=
                new ControlledPublicAccessSaveState();
            data.ContentVersion = ParkContentIds.ControlledAccessContentVersion;
        }

        private static void MigrateControlledAccessContent(ParkSaveData data)
        {
            data.Rewilding ??= new RewildingSaveState();
            data.ContentVersion = ParkContentIds.RewildingContentVersion;
        }

        private static void MigrateRewildingContent(ParkSaveData data)
        {
            FirstMeadowSystem firstMeadow = new FirstMeadowSystem();
            firstMeadow.CompleteForExistingCampaign();
            data.FirstMeadow = firstMeadow.Capture();
            data.ContentVersion =
                ParkContentIds.YellowstoneFoundationContentVersion;
        }

        private static void MigrateYellowstoneFoundationContent(
            ParkSaveData data)
        {
            data.LivingYellowstone ??=
                new LivingYellowstoneSaveState();
            data.ContentVersion =
                ParkContentIds.LivingYellowstoneContentVersion;
        }

        private static void MigrateLivingYellowstoneContent(
            ParkSaveData data)
        {
            data.LivingYellowstone ??=
                new LivingYellowstoneSaveState();
            LivingYellowstoneSystem.MigrateToParkAuthority(
                data.LivingYellowstone);
            data.ContentVersion =
                ParkContentIds.LivingYellowstoneScaleContentVersion;
        }

        private static void MigrateLivingYellowstoneScaleContent(
            ParkSaveData data)
        {
            // Old structures keep their exact fine-grid positions and network
            // behavior. New construction opts into authoritative Yellowstone
            // land coordinates through HasWorldTile.
            for (int i = 0; i < data.Structures.Count; i++)
            {
                StructureState structure = data.Structures[i];
                if (structure == null)
                {
                    continue;
                }

                structure.HasWorldTile = false;
                structure.WorldQ = 0;
                structure.WorldR = 0;
            }

            data.ContentVersion =
                ParkContentIds.WorldHexConstructionContentVersion;
        }

        private static void MigrateWorldHexConstructionContent(
            ParkSaveData data)
        {
            // Regional activation is additive. Existing managed lands, dormant
            // park authority, routes, pollution, work, and wildlife
            // destinations remain exact. Missing fields default to an
            // unsurveyed Canyon Country and no committed passage.
            data.ContentVersion =
                ParkContentIds.RegionalActivationContentVersion;
        }

        private static void MigrateRegionalActivationContent(
            ParkSaveData data)
        {
            // The first living record is additive. Founders are restored by
            // the simulation from First Meadow progress when this empty state
            // is loaded, so older campaigns keep every existing system exact.
            data.AnimalLives ??= new AnimalLivesSaveState();
            data.ContentVersion =
                ParkContentIds.AnimalLivesContentVersion;
        }

        private static void MigrateAnimalLivesContent(
            ParkSaveData data)
        {
            // Herd behavior is additive to the living record. Legacy animals
            // keep identity, lineage, health, treatments, and history. Their
            // first restored simulation tick establishes a gentle daily
            // rhythm and attaches them to the current bison range.
            data.AnimalLives ??= new AnimalLivesSaveState();
            data.ContentVersion =
                ParkContentIds.LivingHerdContentVersion;
        }

        private static void MigrateLivingHerdContent(
            ParkSaveData data)
        {
            data.LivingYellowstone ??=
                new LivingYellowstoneSaveState();
            data.LivingYellowstone.OpenPlanningEnabled = true;
            data.ContentVersion =
                ParkContentIds.OpenParkPlanningContentVersion;
        }

        private static bool ValidateStructures(
            ParkMapDefinition map,
            IReadOnlyList<StructureState> structures,
            out string error)
        {
            HashSet<int> ids = new HashSet<int>();
            HashSet<GridCoord> cells = new HashSet<GridCoord>();
            HashSet<YellowstoneHexCoordinate> surfaceWorldTiles =
                new HashSet<YellowstoneHexCoordinate>();
            HashSet<YellowstoneHexCoordinate> buriedWorldTiles =
                new HashSet<YellowstoneHexCoordinate>();
            for (int i = 0; i < structures.Count; i++)
            {
                StructureState structure = structures[i];
                if (structure == null)
                {
                    error = $"Structure entry {i} is missing.";
                    return false;
                }

                if (structure.Id <= 0 || !ids.Add(structure.Id))
                {
                    error = $"Structure entry {i} has an invalid or duplicate id.";
                    return false;
                }

                if (!Enum.IsDefined(typeof(BuildKind), structure.Kind))
                {
                    error = $"Structure {structure.Id} has an unknown build type.";
                    return false;
                }

                if (!ParkContentIds.TryParseBuildId(
                        structure.DefinitionId,
                        out BuildKind definitionKind) ||
                    definitionKind != structure.Kind)
                {
                    error =
                        $"Structure {structure.Id} has an unknown or mismatched definition id.";
                    return false;
                }

                if (structure.HasWorldTile)
                {
                    YellowstoneHexCoordinate coordinate =
                        structure.WorldTile;
                    if (!YellowstoneContinuousMap.TryGetTile(
                            coordinate,
                            out YellowstoneWorldTile tile) ||
                        tile.Biome == YellowstoneTileBiome.Lake)
                    {
                        error =
                            $"Structure {structure.Id} has an invalid Yellowstone land coordinate.";
                        return false;
                    }

                    HashSet<YellowstoneHexCoordinate> occupancy =
                        structure.Kind == BuildKind.Pipe
                            ? buriedWorldTiles
                            : surfaceWorldTiles;
                    if (!occupancy.Add(coordinate))
                    {
                        error =
                            structure.Kind == BuildKind.Pipe
                                ? $"Structure {structure.Id} duplicates a buried Steamline route."
                                : $"Structure {structure.Id} duplicates a primary land use.";
                        return false;
                    }
                }
                else if (!map.IsInsideBoundary(structure.Cell) ||
                         structure.Cell == map.SourceCell ||
                         !cells.Add(structure.Cell))
                {
                    error = $"Structure {structure.Id} has an invalid or duplicate grid cell.";
                    return false;
                }
            }

            error = string.Empty;
            return true;
        }
    }
}

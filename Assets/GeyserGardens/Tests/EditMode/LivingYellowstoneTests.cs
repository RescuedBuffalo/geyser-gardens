using System;
using System.Collections.Generic;
using System.IO;
using GeyserGardens.Core;
using NUnit.Framework;
using UnityEngine;

namespace GeyserGardens.Tests
{
    public sealed class LivingYellowstoneTests
    {
        [TestCase(YellowstoneExpansionDirection.NorthWildlifeCorridor)]
        [TestCase(YellowstoneExpansionDirection.SouthWetlandRoute)]
        public void CandidateRange_IsAConnectedChainOfLandSites(
            YellowstoneExpansionDirection direction)
        {
            IReadOnlyList<YellowstoneCorridorSiteDefinition> sites =
                LivingYellowstoneSystem.CandidateSites(direction);

            Assert.That(sites.Count, Is.EqualTo(7));
            for (int i = 0; i < sites.Count; i++)
            {
                Assert.That(sites[i].PathIndex, Is.EqualTo(i));
                Assert.That(
                    YellowstoneContinuousMap.TryGetTile(
                        sites[i].Coordinate,
                        out YellowstoneWorldTile tile),
                    Is.True,
                    $"Missing world tile for {sites[i].DisplayName}.");
                Assert.That(
                    tile.Biome,
                    Is.Not.EqualTo(YellowstoneTileBiome.Lake),
                    $"{sites[i].DisplayName} cannot be restored on open water.");
                if (i > 0)
                {
                    Assert.That(
                        YellowstoneContinuousMap.AreNeighbors(
                            sites[i - 1].Coordinate,
                            sites[i].Coordinate),
                        Is.True);
                }
            }
        }

        [Test]
        public void Commitment_CreatesSavedSitesAndDistinctTradeoffs()
        {
            Harness north = new Harness();
            Harness south = new Harness();

            Assert.That(
                north.System.TryCommit(
                    YellowstoneExpansionDirection.NorthWildlifeCorridor,
                    isAvailable: true,
                    out string northReason),
                Is.True,
                northReason);
            Assert.That(
                south.System.TryCommit(
                    YellowstoneExpansionDirection.SouthWetlandRoute,
                    isAvailable: true,
                    out string southReason),
                Is.True,
                southReason);

            LivingYellowstoneSnapshot northRange = north.Snapshot();
            LivingYellowstoneSnapshot southRange = south.Snapshot();
            Assert.That(northRange.Tiles.Count, Is.EqualTo(7));
            Assert.That(southRange.Tiles.Count, Is.EqualTo(7));
            Assert.That(
                north.System.Capture().Tiles.Count,
                Is.EqualTo(
                    LivingYellowstoneSystem.AuthoritativeLandTileCount));
            Assert.That(northRange.ParkLandTiles, Is.EqualTo(516));
            Assert.That(northRange.ParkRegions, Is.EqualTo(14));
            Assert.That(northRange.ReachedRegions, Is.InRange(1, 14));
            Assert.That(
                northRange.Tiles[1].Quiet,
                Is.GreaterThan(southRange.Tiles[1].Quiet));
            Assert.That(
                southRange.Tiles[1].Water,
                Is.GreaterThan(northRange.Tiles[1].Water));
            Assert.That(north.Economy.Cash, Is.EqualTo(645));
            Assert.That(south.Economy.Cash, Is.EqualTo(630));
        }

        [Test]
        public void RangerWork_HealsConnectsAndBuildsOneSiteInSequence()
        {
            Harness harness = new Harness();
            harness.CommitNorth();
            YellowstoneHexCoordinate first =
                LivingYellowstoneSystem
                    .CandidateSites(
                        YellowstoneExpansionDirection.NorthWildlifeCorridor)[1]
                    .Coordinate;

            Assert.That(
                harness.System.TryStartWork(
                    first,
                    YellowstoneSiteWorkKind.LayRangerTrail,
                    isAvailable: true,
                    sharedCrewAvailable: true,
                    harness.Tick,
                    out string tooEarly),
                Is.False);
            Assert.That(tooEarly, Does.Contain("Heal"));

            harness.CompleteWork(
                first,
                YellowstoneSiteWorkKind.RestoreLand);
            LivingYellowstoneTileSnapshot healed =
                harness.Snapshot().Tile(first);
            Assert.That(
                healed.Project,
                Is.EqualTo(YellowstoneSiteProject.HabitatRecovery));
            Assert.That(healed.HabitatHealth, Is.GreaterThan(70f));

            harness.CompleteWork(
                first,
                YellowstoneSiteWorkKind.LayRangerTrail);
            Assert.That(harness.Snapshot().RouteConnectedSites, Is.EqualTo(2));

            harness.CompleteWork(
                first,
                YellowstoneSiteWorkKind.BuildQuietShelter);
            LivingYellowstoneSnapshot finished = harness.Snapshot();
            Assert.That(finished.Facilities, Is.EqualTo(1));
            Assert.That(
                finished.Tile(first).Project,
                Is.EqualTo(YellowstoneSiteProject.QuietViewingShelter));
        }

        [Test]
        public void AccessPlan_ProducesIncomeWearAndProtectedRecovery()
        {
            Harness harness = PreparedNorthRange();
            YellowstoneHexCoordinate first =
                harness.Snapshot().Tiles[1].Coordinate;

            Assert.That(
                harness.System.TrySetAccess(
                    YellowstoneCorridorAccess.OpenTrail,
                    isAvailable: true,
                    out string openReason),
                Is.True,
                openReason);
            LivingYellowstoneTileSnapshot before =
                harness.Snapshot().Tile(first);
            int cashBefore = harness.Economy.Cash;
            harness.AdvanceSeconds(40f);
            LivingYellowstoneTileSnapshot worn =
                harness.Snapshot().Tile(first);

            Assert.That(harness.Economy.Cash, Is.GreaterThan(cashBefore));
            Assert.That(worn.Condition, Is.LessThan(before.Condition));
            Assert.That(worn.Disturbance, Is.GreaterThan(before.Disturbance));
            Assert.That(harness.Snapshot().AdditionalVisitors, Is.GreaterThan(0));

            Assert.That(
                harness.System.TrySetAccess(
                    YellowstoneCorridorAccess.Protected,
                    isAvailable: true,
                    out string protectReason),
                Is.True,
                protectReason);
            harness.AdvanceSeconds(40f);
            LivingYellowstoneTileSnapshot recovered =
                harness.Snapshot().Tile(first);
            Assert.That(recovered.Condition, Is.GreaterThan(worn.Condition));
            Assert.That(recovered.Disturbance, Is.LessThan(worn.Disturbance));
            Assert.That(harness.Snapshot().IncomePerCycle, Is.Zero);
        }

        [Test]
        public void BuriedSteamlines_PolluteNearbyHabitatAndBloomVentsCleanIt()
        {
            Harness harness = new Harness();
            harness.CommitNorth();
            StructureState pipe = new StructureState
            {
                Id = 1,
                DefinitionId = ParkContentIds.BuildId(BuildKind.Pipe),
                Kind = BuildKind.Pipe,
                Cell = new GridCoord(1, 0),
                Condition = 100f,
                Connected = true
            };
            YellowstoneHexCoordinate affected =
                YellowstoneContinuousMap.NearestTile(
                    new Vector2(
                        pipe.Cell.X * ParkTuning.GridSize,
                        pipe.Cell.Z * ParkTuning.GridSize)).Coordinate;
            LivingYellowstoneTileSnapshot before =
                FindParkTile(harness.Snapshot(), affected);

            harness.AdvanceSeconds(
                120f,
                new List<StructureState> { pipe });
            LivingYellowstoneSnapshot pollutedSnapshot =
                harness.Snapshot();
            LivingYellowstoneTileSnapshot polluted =
                FindParkTile(pollutedSnapshot, affected);

            Assert.That(polluted.Pollution, Is.GreaterThan(8f));
            Assert.That(
                polluted.HabitatHealth,
                Is.LessThan(before.HabitatHealth));
            Assert.That(pollutedSnapshot.PollutedTiles, Is.GreaterThan(0));
            Assert.That(
                pollutedSnapshot.PeakPollution,
                Is.GreaterThanOrEqualTo(polluted.Pollution));
            LivingYellowstoneSaveState pollutedSave =
                harness.System.Capture();
            Assert.That(
                pollutedSave.Tiles.Exists(
                    tile =>
                        tile.Q == affected.Q &&
                        tile.R == affected.R &&
                        tile.Pollution > 0f),
                Is.True);

            StructureState bloom = new StructureState
            {
                Id = 2,
                DefinitionId =
                    ParkContentIds.BuildId(BuildKind.BloomVent),
                Kind = BuildKind.BloomVent,
                Cell = pipe.Cell,
                Condition = 100f,
                Connected = true,
                Active = true
            };
            harness.AdvanceSeconds(
                30f,
                new List<StructureState> { bloom });
            LivingYellowstoneTileSnapshot cleaned =
                FindParkTile(harness.Snapshot(), affected);
            Assert.That(
                cleaned.Pollution,
                Is.LessThan(polluted.Pollution));
        }

        [Test]
        public void HabitatAndFacility_CauseWildlifeToChooseNewGround()
        {
            Harness harness = new Harness();
            harness.CommitNorth();
            YellowstoneHexCoordinate first =
                harness.Snapshot().Tiles[1].Coordinate;
            YellowstoneHexCoordinate originalFox =
                harness.Snapshot()
                    .Wildlife(YellowstoneWildlifeGroup.RedFoxFamily)
                    .Coordinate;

            harness.CompleteWork(
                first,
                YellowstoneSiteWorkKind.RestoreLand);
            harness.CompleteWork(
                first,
                YellowstoneSiteWorkKind.LayRangerTrail);
            harness.CompleteWork(
                first,
                YellowstoneSiteWorkKind.BuildQuietShelter);

            YellowstoneWildlifeDestinationSnapshot fox =
                harness.Snapshot()
                    .Wildlife(YellowstoneWildlifeGroup.RedFoxFamily);
            Assert.That(fox.Coordinate, Is.Not.EqualTo(originalFox));
            Assert.That(fox.Coordinate, Is.EqualTo(first));
            Assert.That(harness.Snapshot().WildlifeMoves, Is.GreaterThan(0));
        }

        [Test]
        public void SaveRoundTrip_PreservesRangeRouteAndWildlifeAuthority()
        {
            Harness harness = PreparedNorthRange();
            Assert.That(
                harness.System.TrySetAccess(
                    YellowstoneCorridorAccess.RangerGuided,
                    isAvailable: true,
                    out string reason),
                Is.True,
                reason);
            harness.AdvanceSeconds(23f);
            LivingYellowstoneSaveState saved = harness.System.Capture();
            LivingYellowstoneSnapshot before = harness.Snapshot();

            Harness restored = new Harness();
            restored.SetTick(harness.Tick);
            restored.Economy.Restore(
                harness.Economy.Cash,
                harness.Economy.Sparks,
                harness.Economy.Scrap);
            restored.System.Restore(saved, isAvailable: true, restored.Tick);
            LivingYellowstoneSnapshot after = restored.Snapshot();

            Assert.That(after.Direction, Is.EqualTo(before.Direction));
            Assert.That(after.Access, Is.EqualTo(before.Access));
            Assert.That(
                after.RouteConnectedSites,
                Is.EqualTo(before.RouteConnectedSites));
            Assert.That(after.Facilities, Is.EqualTo(before.Facilities));
            Assert.That(after.WildlifeMoves, Is.EqualTo(before.WildlifeMoves));
            Assert.That(
                JsonUtility.ToJson(restored.System.Capture()),
                Is.EqualTo(JsonUtility.ToJson(saved)));
        }

        [Test]
        public void YellowstoneFoundationSave_MigratesToLivingRangeContent()
        {
            string path = Path.Combine(
                Path.GetTempPath(),
                $"geyser-gardens-living-{Guid.NewGuid():N}.json");
            try
            {
                ParkSaveData legacy = new ParkSimulation().CaptureSave();
                legacy.ContentVersion =
                    ParkContentIds.YellowstoneFoundationContentVersion;
                legacy.LivingYellowstone = null;
                ParkSaveService service = new ParkSaveService(path);

                Assert.That(
                    service.TrySave(legacy, out string saveError),
                    Is.True,
                    saveError);
                Assert.That(
                    service.TryLoad(
                        out ParkSaveData loaded,
                        out string loadError),
                    Is.True,
                    loadError);
                Assert.That(
                    loaded.ContentVersion,
                    Is.EqualTo(
                        ParkContentIds.CurrentBisonBasinContentVersion));
                Assert.That(loaded.LivingYellowstone, Is.Not.Null);
                Assert.That(loaded.LivingYellowstone.Tiles, Is.Empty);
            }
            finally
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        }

        [Test]
        public void LivingYellowstoneOneSave_MigratesSevenSitesIntoFullParkAuthority()
        {
            string path = Path.Combine(
                Path.GetTempPath(),
                $"geyser-gardens-park-authority-{Guid.NewGuid():N}.json");
            try
            {
                Harness harness = PreparedNorthRange();
                ParkSaveData legacy = new ParkSimulation().CaptureSave();
                legacy.ContentVersion =
                    ParkContentIds.LivingYellowstoneContentVersion;
                legacy.LivingYellowstone = harness.System.Capture();
                legacy.LivingYellowstone.Tiles.RemoveAll(
                    tile => !tile.IsManaged);
                for (int i = 0;
                     i < legacy.LivingYellowstone.Tiles.Count;
                     i++)
                {
                    legacy.LivingYellowstone.Tiles[i].IsManaged = false;
                    legacy.LivingYellowstone.Tiles[i].RegionId = null;
                    legacy.LivingYellowstone.Tiles[i].RegionSiteIndex = -1;
                }

                ParkSaveService service = new ParkSaveService(path);
                Assert.That(
                    service.TrySave(legacy, out string saveError),
                    Is.True,
                    saveError);
                Assert.That(
                    service.TryLoad(
                        out ParkSaveData loaded,
                        out string loadError),
                    Is.True,
                    loadError);

                Assert.That(
                    loaded.ContentVersion,
                    Is.EqualTo(
                        ParkContentIds.CurrentBisonBasinContentVersion));
                Assert.That(
                    loaded.LivingYellowstone.Tiles.Count,
                    Is.EqualTo(
                        LivingYellowstoneSystem.AuthoritativeLandTileCount));
                Assert.That(
                    loaded.LivingYellowstone.Tiles.FindAll(
                        tile => tile.IsManaged).Count,
                    Is.EqualTo(7));
                Assert.That(
                    loaded.LivingYellowstone.Tiles.FindAll(
                        tile => !string.IsNullOrWhiteSpace(tile.RegionId))
                        .Count,
                    Is.EqualTo(
                        LivingYellowstoneSystem.AuthoritativeLandTileCount));
            }
            finally
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        }

        [TestCase(YellowstoneExpansionDirection.NorthWildlifeCorridor)]
        [TestCase(YellowstoneExpansionDirection.SouthWetlandRoute)]
        public void OneXOpeningPlan_EstablishesEitherRangeInsideOneMinute(
            YellowstoneExpansionDirection direction)
        {
            Harness harness = new Harness();
            harness.Commit(direction);
            IReadOnlyList<YellowstoneCorridorSiteDefinition> sites =
                LivingYellowstoneSystem.CandidateSites(direction);

            harness.CompleteWork(
                sites[1].Coordinate,
                YellowstoneSiteWorkKind.RestoreLand);
            harness.CompleteWork(
                sites[1].Coordinate,
                YellowstoneSiteWorkKind.LayRangerTrail);
            Assert.That(
                harness.System.TrySetAccess(
                    YellowstoneCorridorAccess.RangerGuided,
                    isAvailable: true,
                    out string accessReason),
                Is.True,
                accessReason);
            harness.CompleteWork(
                sites[1].Coordinate,
                YellowstoneSiteWorkKind.BuildQuietShelter);
            harness.CompleteWork(
                sites[2].Coordinate,
                YellowstoneSiteWorkKind.RestoreLand);
            harness.CompleteWork(
                sites[2].Coordinate,
                YellowstoneSiteWorkKind.LayRangerTrail);

            LivingYellowstoneSnapshot opened = harness.Snapshot();
            float elapsed = harness.Tick * ParkTuning.SimulationStep;
            TestContext.WriteLine(
                $"{direction}: {elapsed:0.0}s, ${harness.Economy.Cash}, " +
                $"{opened.WildlifeMoves} wildlife moves, " +
                $"${opened.IncomePerCycle}/20s.");
            Assert.That(elapsed, Is.InRange(45f, 60f));
            Assert.That(opened.IsEstablished, Is.True);
            Assert.That(opened.IsTutorialComplete, Is.True);
            Assert.That(opened.RouteConnectedSites, Is.EqualTo(3));
            Assert.That(opened.RestoredSites, Is.EqualTo(2));
            Assert.That(opened.Facilities, Is.EqualTo(1));
            Assert.That(harness.Economy.Cash, Is.GreaterThanOrEqualTo(400));
        }

        [TestCase(YellowstoneRegionalApproach.ScenicRim, 6)]
        [TestCase(YellowstoneRegionalApproach.QuietPassage, 7)]
        public void RegionalPassageCatalog_IsAConnectedAuthoredRoute(
            YellowstoneRegionalApproach approach,
            int expectedSites)
        {
            IReadOnlyList<YellowstoneRegionalSiteDefinition> sites =
                ConnectedRegionCatalog.CandidateSites(approach);

            Assert.That(sites.Count, Is.EqualTo(expectedSites));
            YellowstoneHexCoordinate origin =
                new YellowstoneHexCoordinate(0, 0);
            Assert.That(
                YellowstoneContinuousMap.AreNeighbors(
                    origin,
                    sites[0].Coordinate),
                Is.True);
            for (int i = 0; i < sites.Count; i++)
            {
                Assert.That(
                    sites[i].PathIndex,
                    Is.EqualTo(
                        ConnectedRegionCatalog.RegionalPathStartIndex +
                        i));
                Assert.That(
                    YellowstoneContinuousMap.TryGetTile(
                        sites[i].Coordinate,
                        out YellowstoneWorldTile tile),
                    Is.True);
                Assert.That(
                    tile.Biome,
                    Is.Not.EqualTo(YellowstoneTileBiome.Lake));
                if (i > 0)
                {
                    Assert.That(
                        YellowstoneContinuousMap.AreNeighbors(
                            sites[i - 1].Coordinate,
                            sites[i].Coordinate),
                        Is.True);
                }
            }
        }

        [Test]
        public void CanyonSurvey_RequiresTheOpeningTrailAndActivatesOneRange()
        {
            Harness harness = new Harness();
            harness.Economy.Restore(1600, 10, 0);
            harness.CommitNorth();

            Assert.That(
                harness.System.TrySurveyCanyonCountry(
                    isAvailable: true,
                    out string blocked),
                Is.False);
            Assert.That(blocked, Does.Contain("Finish"));

            CompleteOpeningRoute(harness);
            int cashBefore = harness.Economy.Cash;
            int creditsBefore = harness.Economy.Sparks;
            Assert.That(
                harness.System.TrySurveyCanyonCountry(
                    isAvailable: true,
                    out string reason),
                Is.True,
                reason);

            LivingYellowstoneSnapshot surveyed = harness.Snapshot();
            Assert.That(surveyed.CanyonCountrySurveyed, Is.True);
            Assert.That(surveyed.CanyonCountryLand, Is.EqualTo(26));
            Assert.That(
                surveyed.ManagedSites,
                Is.GreaterThan(7),
                "The survey must activate existing park land rather than another board.");
            Assert.That(
                harness.Economy.Cash,
                Is.EqualTo(
                    cashBefore -
                    ConnectedRegionCatalog.SurveyCost.Cash));
            Assert.That(
                harness.Economy.Sparks,
                Is.EqualTo(
                    creditsBefore -
                    ConnectedRegionCatalog.SurveyCost.Sparks));
        }

        [TestCase(YellowstoneRegionalApproach.ScenicRim)]
        [TestCase(YellowstoneRegionalApproach.QuietPassage)]
        public void RegionalRestoration_ConnectsRecoveryAndMovesBison(
            YellowstoneRegionalApproach approach)
        {
            Harness harness = new Harness();
            harness.Economy.Restore(2400, 20, 0);
            harness.CommitNorth();
            CompleteOpeningRoute(harness);
            Assert.That(
                harness.System.TrySurveyCanyonCountry(
                    isAvailable: true,
                    out string surveyReason),
                Is.True,
                surveyReason);
            Assert.That(
                harness.System.TryCommitRegionalApproach(
                    approach,
                    isAvailable: true,
                    out string approachReason),
                Is.True,
                approachReason);

            IReadOnlyList<YellowstoneRegionalSiteDefinition> sites =
                ConnectedRegionCatalog.CandidateSites(approach);
            for (int i = 0; i < sites.Count; i++)
            {
                if (harness.Snapshot()
                    .Tile(sites[i].Coordinate)
                    .Project == YellowstoneSiteProject.None)
                {
                    harness.CompleteWork(
                        sites[i].Coordinate,
                        YellowstoneSiteWorkKind.RestoreLand);
                }

                harness.CompleteWork(
                    sites[i].Coordinate,
                    YellowstoneSiteWorkKind.LayRangerTrail);
            }

            LivingYellowstoneSnapshot complete = harness.Snapshot();
            Assert.That(
                complete.RegionalConnectedSites,
                Is.EqualTo(sites.Count));
            Assert.That(complete.IsRegionalRouteComplete, Is.True);
            Assert.That(
                complete.CanyonCountryRecovering,
                Is.GreaterThan(sites.Count));
            Assert.That(complete.BisonReachedCanyonCountry, Is.True);
            Assert.That(
                complete.RegionalWildlifeCrossings,
                Is.GreaterThan(0));

            LivingYellowstoneSaveState saved = harness.System.Capture();
            Assert.That(
                LivingYellowstoneSystem.TryValidate(
                    saved,
                    out string validationError),
                Is.True,
                validationError);
            Harness restored = new Harness();
            restored.SetTick(harness.Tick);
            restored.Economy.Restore(
                harness.Economy.Cash,
                harness.Economy.Sparks,
                harness.Economy.Scrap);
            restored.System.Restore(
                saved,
                isAvailable: true,
                restored.Tick);
            Assert.That(
                JsonUtility.ToJson(restored.System.Capture()),
                Is.EqualTo(JsonUtility.ToJson(saved)));
            Assert.That(
                restored.Snapshot().BisonReachedCanyonCountry,
                Is.True);
        }

        [Test]
        public void WorldHexSave_MigratesToAnUnsurveyedConnectedRegion()
        {
            string path = Path.Combine(
                Path.GetTempPath(),
                $"geyser-gardens-region-{Guid.NewGuid():N}.json");
            try
            {
                ParkSaveData legacy = new ParkSimulation().CaptureSave();
                legacy.ContentVersion =
                    ParkContentIds.WorldHexConstructionContentVersion;
                legacy.LivingYellowstone.CanyonCountrySurveyed = false;
                legacy.LivingYellowstone.RegionalApproach =
                    (int)YellowstoneRegionalApproach.None;
                ParkSaveService service = new ParkSaveService(path);

                Assert.That(
                    service.TrySave(legacy, out string saveError),
                    Is.True,
                    saveError);
                Assert.That(
                    service.TryLoad(
                        out ParkSaveData loaded,
                        out string loadError),
                    Is.True,
                    loadError);
                Assert.That(
                    loaded.ContentVersion,
                    Is.EqualTo(
                        ParkContentIds.CurrentBisonBasinContentVersion));
                Assert.That(
                    loaded.LivingYellowstone.CanyonCountrySurveyed,
                    Is.False);
                Assert.That(
                    loaded.LivingYellowstone.RegionalApproach,
                    Is.EqualTo(
                        (int)YellowstoneRegionalApproach.None));
            }
            finally
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        }

        [Test]
        public void InvalidRouteMask_IsRejectedBeforeRestore()
        {
            Harness harness = PreparedNorthRange();
            LivingYellowstoneSaveState invalid = harness.System.Capture();
            invalid.Tiles[0].RouteMask |= 1 << 5;

            Assert.That(
                LivingYellowstoneSystem.TryValidate(
                    invalid,
                    out string error),
                Is.False);
            Assert.That(error, Does.Contain("route"));
        }

        private static Harness PreparedNorthRange()
        {
            Harness harness = new Harness();
            harness.CommitNorth();
            YellowstoneHexCoordinate first =
                harness.Snapshot().Tiles[1].Coordinate;
            harness.CompleteWork(
                first,
                YellowstoneSiteWorkKind.RestoreLand);
            harness.CompleteWork(
                first,
                YellowstoneSiteWorkKind.LayRangerTrail);
            harness.CompleteWork(
                first,
                YellowstoneSiteWorkKind.BuildQuietShelter);
            return harness;
        }

        private static void CompleteOpeningRoute(Harness harness)
        {
            IReadOnlyList<YellowstoneCorridorSiteDefinition> sites =
                LivingYellowstoneSystem.CandidateSites(
                    YellowstoneExpansionDirection
                        .NorthWildlifeCorridor);
            for (int i = 1; i < sites.Count; i++)
            {
                harness.CompleteWork(
                    sites[i].Coordinate,
                    YellowstoneSiteWorkKind.RestoreLand);
                harness.CompleteWork(
                    sites[i].Coordinate,
                    YellowstoneSiteWorkKind.LayRangerTrail);
            }

            harness.CompleteWork(
                sites[1].Coordinate,
                YellowstoneSiteWorkKind.BuildQuietShelter);
            Assert.That(
                harness.System.TrySetAccess(
                    YellowstoneCorridorAccess.RangerGuided,
                    isAvailable: true,
                    out string accessReason),
                Is.True,
                accessReason);
            harness.AdvanceSeconds(2f);
            Assert.That(harness.Snapshot().RouteReachesEnd, Is.True);
        }

        private static LivingYellowstoneTileSnapshot FindParkTile(
            LivingYellowstoneSnapshot snapshot,
            YellowstoneHexCoordinate coordinate)
        {
            for (int i = 0; i < snapshot.ParkTiles.Count; i++)
            {
                if (snapshot.ParkTiles[i].Coordinate.Equals(coordinate))
                {
                    return snapshot.ParkTiles[i];
                }
            }

            Assert.Fail(
                $"Missing Yellowstone park tile {coordinate.Q},{coordinate.R}.");
            return default;
        }

        private sealed class Harness
        {
            public Harness()
            {
                Economy = new ParkEconomy(700);
                System = new LivingYellowstoneSystem(Economy);
            }

            public ParkEconomy Economy { get; }
            public LivingYellowstoneSystem System { get; }
            public long Tick { get; private set; }

            public void SetTick(long tick)
            {
                Tick = tick;
            }

            public void CommitNorth()
            {
                Commit(YellowstoneExpansionDirection.NorthWildlifeCorridor);
            }

            public void Commit(YellowstoneExpansionDirection direction)
            {
                Assert.That(
                    System.TryCommit(
                        direction,
                        isAvailable: true,
                        out string reason),
                    Is.True,
                    reason);
            }

            public LivingYellowstoneSnapshot Snapshot()
            {
                return System.CreateSnapshot(isAvailable: true, Tick);
            }

            public LivingYellowstoneTickResult CompleteWork(
                YellowstoneHexCoordinate coordinate,
                YellowstoneSiteWorkKind work)
            {
                Assert.That(
                    System.TryStartWork(
                        coordinate,
                        work,
                        isAvailable: true,
                        sharedCrewAvailable: true,
                        Tick,
                        out string reason),
                    Is.True,
                    reason);
                LivingYellowstoneTickResult result = default;
                for (int i = 0; i < 200 && !result.WorkCompleted; i++)
                {
                    Tick++;
                    result = System.Tick(
                        ParkTuning.SimulationStep,
                        Tick,
                        isAvailable: true);
                }

                Assert.That(result.WorkCompleted, Is.True);
                return result;
            }

            public void AdvanceSeconds(
                float seconds,
                IReadOnlyList<StructureState> structures = null)
            {
                int steps = Mathf.CeilToInt(
                    seconds / ParkTuning.SimulationStep);
                for (int i = 0; i < steps; i++)
                {
                    Tick++;
                    System.Tick(
                        ParkTuning.SimulationStep,
                        Tick,
                        isAvailable: true,
                        structures);
                }
            }
        }
    }
}

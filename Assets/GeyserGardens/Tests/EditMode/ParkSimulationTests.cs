using System;
using System.IO;
using GeyserGardens.Core;
using NUnit.Framework;
using UnityEngine;

namespace GeyserGardens.Tests
{
    public sealed class ParkSimulationTests
    {
        [Test]
        public void ConduitChain_ConnectsFromGeyserSource()
        {
            SteamNetworkModel network = new SteamNetworkModel(new GridCoord(0, 0));

            Assert.That(
                network.TryPlace(
                    BuildKind.Pipe,
                    new GridCoord(1, 0),
                    0,
                    out StructureState firstPipe,
                    out string firstReason),
                Is.True,
                firstReason);
            Assert.That(
                network.TryPlace(
                    BuildKind.Pipe,
                    new GridCoord(2, 0),
                    0,
                    out StructureState secondPipe,
                    out string secondReason),
                Is.True,
                secondReason);
            Assert.That(
                network.TryPlace(
                    BuildKind.ManualVent,
                    new GridCoord(3, 0),
                    0,
                    out StructureState vent,
                    out string ventReason),
                Is.True,
                ventReason);

            Assert.That(firstPipe.Connected, Is.True);
            Assert.That(secondPipe.Connected, Is.True);
            Assert.That(vent.Connected, Is.True);
        }

        [Test]
        public void ManualVent_DrainsPressureAndHonorsCooldown()
        {
            SteamNetworkModel network = new SteamNetworkModel(new GridCoord(0, 0));
            network.TryPlace(
                BuildKind.Pipe,
                new GridCoord(1, 0),
                0,
                out _,
                out _);
            network.TryPlace(
                BuildKind.ManualVent,
                new GridCoord(2, 0),
                0,
                out StructureState vent,
                out _);
            network.SetPressureForTests(80f);

            Assert.That(network.TryManualVent(vent.Id, out string reason), Is.True, reason);
            Assert.That(network.Pressure, Is.EqualTo(45f).Within(0.001f));
            Assert.That(network.TryManualVent(vent.Id, out reason), Is.False);
            Assert.That(reason, Does.Contain("cooling down"));

            network.Tick(ParkTuning.ManualVentCooldown);

            Assert.That(network.TryManualVent(vent.Id, out reason), Is.True, reason);
        }

        [Test]
        public void PoweredRangerStation_AutoVentsBeforeCriticalFailure()
        {
            ParkSimulation simulation = new ParkSimulation();
            bool rangerEventRaised = false;
            simulation.EventRaised += parkEvent =>
            {
                if (parkEvent.Kind == ParkEventKind.RangerAutoVent)
                {
                    rangerEventRaised = true;
                }
            };

            Assert.That(
                simulation.TryBuild(
                    BuildKind.RangerStation,
                    new GridCoord(5, 5),
                    0,
                    out _,
                    out string lockedReason),
                Is.False);
            Assert.That(lockedReason, Does.Contain("2 Perfect Views"));

            AssertBuild(
                simulation,
                BuildKind.ViewingPlatform,
                new GridCoord(5, 3));
            AssertBuild(simulation, BuildKind.Pipe, new GridCoord(1, 0));
            AssertBuild(simulation, BuildKind.Pipe, new GridCoord(2, 0));
            AssertBuild(simulation, BuildKind.ManualVent, new GridCoord(3, 0));

            simulation.Network.SetPressureForTests(20f);
            simulation.Tick(ParkTuning.PerfectViewDwell + 0.1f, 2, true);
            simulation.Tick(ParkTuning.PerfectViewCooldown + 0.1f, 0, false);
            simulation.Network.SetPressureForTests(20f);
            simulation.Tick(ParkTuning.PerfectViewDwell + 0.1f, 2, true);
            Assert.That(simulation.PerfectViews, Is.EqualTo(2));

            AssertBuild(simulation, BuildKind.RangerStation, new GridCoord(5, 5));
            simulation.Network.SetPressureForTests(
                ParkTuning.RangerAutoVentThreshold);
            simulation.Tick(ParkTuning.SimulationStep, 0, false);
            StructureState ranger =
                simulation.Network.FindAt(new GridCoord(5, 5));
            Assert.That(ranger.Active, Is.False);
            Assert.That(simulation.AutomatedVents, Is.EqualTo(0));

            AssertBuild(simulation, BuildKind.Pipe, new GridCoord(2, 1));
            AssertBuild(simulation, BuildKind.PowerHub, new GridCoord(2, 2));
            simulation.Network.SetPressureForTests(
                ParkTuning.RangerAutoVentThreshold);

            simulation.Tick(ParkTuning.SimulationStep, 0, false);

            StructureState vent =
                simulation.Network.FindAt(new GridCoord(3, 0));
            Assert.That(ranger.Active, Is.True);
            Assert.That(simulation.AutomatedVents, Is.EqualTo(1));
            Assert.That(simulation.Network.Pressure, Is.LessThan(50f));
            Assert.That(vent.CooldownRemaining, Is.GreaterThan(0f));
            Assert.That(rangerEventRaised, Is.True);
            Assert.That(simulation.CaptureSave().AutomatedVents, Is.EqualTo(1));

            ParkSimulation restored = new ParkSimulation();
            restored.Restore(simulation.CaptureSave());
            Assert.That(restored.AutomatedVents, Is.EqualTo(1));
            Assert.That(
                restored.Network.FindAt(new GridCoord(5, 5)).Active,
                Is.True);
        }

        [Test]
        public void Eruption_ResetsPressureAndDamagesConnectedStructures()
        {
            SteamNetworkModel network = new SteamNetworkModel(new GridCoord(0, 0));
            network.TryPlace(
                BuildKind.Pipe,
                new GridCoord(1, 0),
                0,
                out StructureState pipe,
                out _);
            network.SetPressureForTests(99.9f);

            NetworkTickResult result = network.Tick(0.1f);

            Assert.That(result.Erupted, Is.True);
            Assert.That(network.Pressure, Is.EqualTo(ParkTuning.EruptionResetPressure));
            Assert.That(
                pipe.Condition,
                Is.EqualTo(100f - ParkTuning.EruptionDamage).Within(0.001f));
        }

        [Test]
        public void TwoEruptions_DisableAndVisiblyRepairableConduits()
        {
            SteamNetworkModel network = new SteamNetworkModel(new GridCoord(0, 0));
            network.TryPlace(
                BuildKind.Pipe,
                new GridCoord(1, 0),
                0,
                out StructureState pipe,
                out _);

            network.SetPressureForTests(99.9f);
            network.Tick(0.1f);
            Assert.That(pipe.IsFunctional, Is.True);

            network.SetPressureForTests(99.9f);
            network.Tick(0.1f);

            Assert.That(pipe.Condition, Is.EqualTo(30f).Within(0.001f));
            Assert.That(pipe.IsFunctional, Is.False);
            Assert.That(pipe.Connected, Is.False);
        }

        [Test]
        public void PlatformSafetyRule_MatchesCircularWorldBlastRing()
        {
            ParkSimulation simulation = new ParkSimulation();

            Assert.That(
                simulation.TryBuild(
                    BuildKind.ViewingPlatform,
                    new GridCoord(3, 1),
                    0,
                    out _,
                    out string insideReason),
                Is.False);
            Assert.That(insideReason, Does.Contain("blast radius"));

            Assert.That(
                simulation.TryBuild(
                    BuildKind.ViewingPlatform,
                    new GridCoord(4, 0),
                    0,
                    out _,
                    out string outsideReason),
                Is.True,
                outsideReason);
        }

        [Test]
        public void PressureRisesSlowlyUntilSafetyVentIsCommissioned()
        {
            ParkSimulation simulation = new ParkSimulation();
            float startingPressure = simulation.Network.Pressure;

            simulation.Tick(10f, 0, bisonInScenicZone: false);

            float expectedRise =
                ParkTuning.SourcePressurePerSecond *
                ParkTuning.UncommissionedPressureMultiplier *
                10f;
            Assert.That(
                simulation.Network.Pressure,
                Is.EqualTo(startingPressure + expectedRise).Within(0.001f));
            Assert.That(simulation.Eruptions, Is.EqualTo(0));
        }

        [Test]
        public void FirstScenicOverlook_IsProtectedFromTutorialSoftlock()
        {
            ParkSimulation simulation = new ParkSimulation();
            ParkSaveData emptyWallet = simulation.CaptureSave();
            emptyWallet.Cash = 0;
            simulation.Restore(emptyWallet);

            Assert.That(simulation.ObjectiveIndex, Is.Zero);
            Assert.That(
                simulation.TryBuild(
                    BuildKind.ViewingPlatform,
                    new GridCoord(5, 3),
                    0,
                    out StructureState overlook,
                    out string reason),
                Is.True,
                reason);
            Assert.That(overlook, Is.Not.Null);
            Assert.That(simulation.Cash, Is.Zero);
            Assert.That(
                simulation.Network.Count(
                    BuildKind.ViewingPlatform,
                    connectedOnly: false,
                    functionalOnly: false),
                Is.EqualTo(1));
        }

        [Test]
        public void PerfectView_AwardsAllThreeProgressionResources()
        {
            ParkSimulation simulation = new ParkSimulation();
            Assert.That(
                simulation.TryBuild(
                    BuildKind.ViewingPlatform,
                    new GridCoord(5, 3),
                    0,
                    out _,
                    out string reason),
                Is.True,
                reason);

            int cashBeforeView = simulation.Cash;
            for (int i = 0; i < 11; i++)
            {
                simulation.Tick(ParkTuning.SimulationStep, 2, bisonInScenicZone: true);
            }

            Assert.That(simulation.PerfectViews, Is.EqualTo(1));
            Assert.That(
                simulation.Cash,
                Is.EqualTo(cashBeforeView + ParkTuning.PerfectViewCash));
            Assert.That(simulation.Prestige, Is.EqualTo(ParkTuning.PerfectViewPrestige));
            Assert.That(
                simulation.Conservation,
                Is.EqualTo(ParkTuning.PerfectViewConservation));
        }

        [Test]
        public void CompleteBisonBasinOnboarding_ReachesCertificationAndStartsMidgame()
        {
            ParkSimulation simulation = new ParkSimulation();
            AssertBuild(simulation, BuildKind.ViewingPlatform, new GridCoord(5, 3));
            AssertBuild(simulation, BuildKind.Pipe, new GridCoord(1, 0));
            AssertBuild(simulation, BuildKind.Pipe, new GridCoord(2, 0));
            AssertBuild(simulation, BuildKind.Pipe, new GridCoord(2, 1));
            AssertBuild(simulation, BuildKind.Pipe, new GridCoord(2, -1));
            AssertBuild(simulation, BuildKind.ManualVent, new GridCoord(3, 0));

            StructureState vent =
                simulation.Network.FindAt(new GridCoord(3, 0));
            Assert.That(
                simulation.TryInteract(vent.Id, out string ventReason),
                Is.True,
                ventReason);

            AssertBuild(simulation, BuildKind.PowerHub, new GridCoord(2, 2));
            AssertBuild(simulation, BuildKind.Beacon, new GridCoord(5, -7));
            AssertBuild(simulation, BuildKind.Beacon, new GridCoord(0, -7));
            AssertBuild(simulation, BuildKind.BisonWhistle, new GridCoord(2, -2));

            StructureState whistle =
                simulation.Network.FindAt(new GridCoord(2, -2));
            Assert.That(
                simulation.TryInteract(whistle.Id, out string whistleReason),
                Is.True,
                whistleReason);
            Assert.That(simulation.ObjectiveIndex, Is.EqualTo(7));

            for (int view = 0; view < 3; view++)
            {
                simulation.Network.SetPressureForTests(20f);
                simulation.Tick(ParkTuning.PerfectViewDwell + 0.1f, 2, true);
                if (view < 2)
                {
                    simulation.Tick(
                        ParkTuning.PerfectViewCooldown + 0.1f,
                        0,
                        false);
                }
            }

            Assert.That(simulation.PerfectViews, Is.EqualTo(3));
            Assert.That(simulation.Prestige, Is.EqualTo(36));
            Assert.That(simulation.IsVictory, Is.False);
            Assert.That(simulation.BasinCertified, Is.True);
            Assert.That(simulation.ObjectiveIndex, Is.EqualTo(10));
            Assert.That(simulation.Scrap, Is.EqualTo(6));
            Assert.That(simulation.Conservation, Is.EqualTo(6));
            Assert.That(simulation.Cash, Is.GreaterThanOrEqualTo(475));
            Assert.That(simulation.ParkRating, Is.EqualTo(2));
        }

        [Test]
        public void CertificationResearch_UnlocksFoxFrequencyAndSpendsSparks()
        {
            ParkSimulation simulation = CreateCertifiedPark();

            Assert.That(
                simulation.TryBuild(
                    BuildKind.FoxFlute,
                    new GridCoord(3, -1),
                    0,
                    out _,
                    out string lockedReason),
                Is.False);
            Assert.That(lockedReason, Does.Contain("Foxcall Study"));

            int sparksBefore = simulation.Conservation;
            Assert.That(
                simulation.TryPurchaseResearch(
                    ResearchUpgrade.FoxCalibration,
                    out string researchReason),
                Is.True,
                researchReason);
            Assert.That(
                simulation.Conservation,
                Is.EqualTo(sparksBefore - ParkTuning.SparkCost(
                    ResearchUpgrade.FoxCalibration)));
            AssertBuild(simulation, BuildKind.FoxFlute, new GridCoord(3, -1));

            StructureState flute =
                simulation.Network.FindAt(new GridCoord(3, -1));
            Assert.That(
                simulation.TryInteract(flute.Id, out string fluteReason),
                Is.True,
                fluteReason);
            Assert.That(
                simulation.Network.HasActiveConnectedLure(BuildKind.FoxFlute),
                Is.True);
            Assert.That(simulation.Network.HasActiveConnectedWhistle(), Is.False);
        }

        [Test]
        public void PowerCapacity_BlackoutAndSecondHubRecovery_AreDeterministic()
        {
            ParkSimulation simulation = CreateCertifiedPark();
            ParkSaveData funded = simulation.CaptureSave();
            funded.Cash = 3000;
            simulation.Restore(funded);

            AssertBuild(simulation, BuildKind.RangerStation, new GridCoord(5, 5));
            Assert.That(simulation.PowerDemand, Is.EqualTo(3));
            Assert.That(simulation.PowerCapacity, Is.EqualTo(4));
            Assert.That(simulation.IsBlackout, Is.False);

            AssertBuild(simulation, BuildKind.VisitorCenter, new GridCoord(8, 5));
            Assert.That(simulation.PowerDemand, Is.EqualTo(5));
            Assert.That(simulation.IsBlackout, Is.True);

            AssertBuild(simulation, BuildKind.PowerHub, new GridCoord(1, 1));
            Assert.That(simulation.PowerCapacity, Is.EqualTo(8));
            Assert.That(simulation.IsBlackout, Is.False);
            Assert.That(simulation.VisitorCapacity, Is.EqualTo(16));
        }

        [Test]
        public void FoxHabitatAndElk_FormAThreeSpeciesConservationChain()
        {
            ParkSimulation simulation = CreateCertifiedPark();
            Assert.That(
                simulation.TryPurchaseResearch(
                    ResearchUpgrade.FoxCalibration,
                    out string foxResearchReason),
                Is.True,
                foxResearchReason);
            AssertBuild(simulation, BuildKind.FoxFlute, new GridCoord(3, -1));
            StructureState flute =
                simulation.Network.FindAt(new GridCoord(3, -1));
            Assert.That(simulation.TryInteract(flute.Id, out _), Is.True);

            simulation.Tick(
                ParkTuning.PerfectViewCooldown + 0.1f,
                0,
                false);
            simulation.Network.SetPressureForTests(60f);
            simulation.Tick(
                ParkTuning.PerfectViewDwell + 0.1f,
                new ParkWorldSnapshot(2, 70f, 20f, 0, false, true, false));

            Assert.That(simulation.FoxViews, Is.EqualTo(1));
            Assert.That(simulation.FoxConservation, Is.EqualTo(20));
            Assert.That(
                simulation.TryPurchaseResearch(
                    ResearchUpgrade.HabitatScience,
                    out string habitatReason),
                Is.True,
                habitatReason);

            AssertBuild(simulation, BuildKind.BloomVent, new GridCoord(3, 1));
            for (int i = 0; i < 130; i++)
            {
                simulation.Network.SetPressureForTests(60f);
                simulation.Tick(
                    ParkTuning.SimulationStep,
                    new ParkWorldSnapshot(0, 70f, 20f, 0, false, false, false));
            }

            Assert.That(simulation.MatureHabitats, Is.EqualTo(1));
            Assert.That(simulation.Conservation, Is.GreaterThanOrEqualTo(1));

            simulation.Tick(
                ParkTuning.PerfectViewCooldown + 0.1f,
                0,
                false);
            simulation.Network.SetPressureForTests(60f);
            simulation.Tick(
                ParkTuning.PerfectViewDwell + 0.1f,
                new ParkWorldSnapshot(2, 72f, 15f, 0, false, false, true));

            Assert.That(simulation.ElkViews, Is.EqualTo(1));
            Assert.That(simulation.ElkConservation, Is.EqualTo(20));
            Assert.That(simulation.ParkRating, Is.GreaterThanOrEqualTo(3));
        }

        [Test]
        public void SiphonTank_StoresHighPressureAndReleasesAtLowPressure()
        {
            ParkSimulation simulation = CreateCertifiedPark();
            AssertBuild(simulation, BuildKind.SiphonTank, new GridCoord(3, 1));
            StructureState siphon =
                simulation.Network.FindAt(new GridCoord(3, 1));

            simulation.Network.SetPressureForTests(70f);
            Assert.That(
                simulation.TryInteract(siphon.Id, out string storeReason),
                Is.True,
                storeReason);
            Assert.That(simulation.Network.Pressure, Is.EqualTo(50f).Within(0.01f));
            Assert.That(siphon.StoredPressure, Is.EqualTo(20f).Within(0.01f));

            simulation.Network.Tick(ParkTuning.SiphonCooldown);
            simulation.Network.SetPressureForTests(20f);
            Assert.That(
                simulation.TryInteract(siphon.Id, out string releaseReason),
                Is.True,
                releaseReason);
            Assert.That(simulation.Network.Pressure, Is.EqualTo(35f).Within(0.01f));
            Assert.That(siphon.StoredPressure, Is.EqualTo(5f).Within(0.01f));
        }

        [Test]
        public void DeterministicOperations_StartWithThermalSurgeAndRewardSafeControl()
        {
            ParkSimulation simulation = CreateCertifiedPark();
            ParkSaveData operationsReady = simulation.CaptureSave();
            operationsReady.FirstReopening = new FirstReopeningSaveState
            {
                Initialized = true,
                Complete = true,
                Phase = (int)FirstReopeningPhase.Complete,
                CommittedParcelId = ParkContentIds.VisitorRidgeParcel,
                SurgesResolved = ParkTuning.FirstReopeningSurgeCount,
                OpenOperationTicks =
                    ParkTuning.FirstReopeningRequiredOpenTicks
            };
            simulation.Restore(operationsReady);
            int scrapBefore = simulation.Scrap;

            simulation.TriggerNextIncidentForTests();
            Assert.That(
                simulation.ActiveIncident.Kind,
                Is.EqualTo(IncidentKind.ThermalSurge));

            for (int i = 0; i < 105; i++)
            {
                simulation.Network.SetPressureForTests(30f);
                simulation.Tick(
                    ParkTuning.SimulationStep,
                    new ParkWorldSnapshot(0, 70f, 15f, 0, false, false, false));
            }

            Assert.That(simulation.ActiveIncident.Kind, Is.EqualTo(IncidentKind.None));
            Assert.That(simulation.IncidentsCompleted, Is.EqualTo(1));
            Assert.That(simulation.Scrap, Is.EqualTo(scrapBefore + 4));
        }

        [Test]
        public void PrismaticApex_ChargesOnlyDuringWholeParkMasteryAndWinsCampaign()
        {
            ParkSaveData campaign = new ParkSaveData
            {
                Cash = 5000,
                Prestige = 150,
                Conservation = 20,
                Scrap = 50,
                PerfectViews = 3,
                FoxViews = 1,
                ElkViews = 1,
                BisonConservation = 60,
                FoxConservation = 20,
                ElkConservation = 20,
                BasinCertified = true,
                ObjectiveIndex = 17,
                ResearchFlags = (int)(
                    ResearchUpgrade.FoxCalibration |
                    ResearchUpgrade.HabitatScience |
                    ResearchUpgrade.ReinforcedHubs),
                Pressure = 60f,
                VisitorSatisfaction = 70f,
                NextIncidentIn = 999f
            };
            campaign.Structures.Add(new StructureState
            {
                Id = 1,
                Kind = BuildKind.PowerHub,
                Cell = new GridCoord(1, 0)
            });
            campaign.Structures.Add(new StructureState
            {
                Id = 2,
                Kind = BuildKind.PowerHub,
                Cell = new GridCoord(1, 1)
            });
            campaign.Structures.Add(new StructureState
            {
                Id = 3,
                Kind = BuildKind.BloomVent,
                Cell = new GridCoord(2, 0),
                GrowthProgress = 100f
            });
            campaign.Structures.Add(new StructureState
            {
                Id = 4,
                Kind = BuildKind.VisitorCenter,
                Cell = new GridCoord(6, 5)
            });
            campaign.Structures.Add(new StructureState
            {
                Id = 5,
                Kind = BuildKind.RestShelter,
                Cell = new GridCoord(7, 5)
            });
            campaign.Structures.Add(new StructureState
            {
                Id = 6,
                Kind = BuildKind.ViewingPlatform,
                Cell = new GridCoord(5, 3)
            });

            ParkSimulation simulation = new ParkSimulation();
            simulation.Restore(campaign);
            Assert.That(simulation.ObjectiveIndex, Is.EqualTo(18));
            AssertBuild(simulation, BuildKind.ApexReservoir, new GridCoord(3, 0));

            for (int i = 0; i < 205; i++)
            {
                simulation.Network.SetPressureForTests(60f);
                simulation.Tick(
                    ParkTuning.SimulationStep,
                    new ParkWorldSnapshot(3, 70f, 15f, 0, false, false, false));
            }

            Assert.That(simulation.ApexCharge, Is.EqualTo(100f).Within(0.01f));
            Assert.That(simulation.IsVictory, Is.True);
            Assert.That(simulation.ParkRating, Is.EqualTo(5));
        }

        [Test]
        public void SaveDto_JsonRoundTripRestoresNetworkAndEconomy()
        {
            ParkSimulation original = new ParkSimulation();
            Assert.That(
                original.TryBuild(
                    BuildKind.Pipe,
                    new GridCoord(1, 0),
                    3,
                    out StructureState pipe,
                    out string reason),
                Is.True,
                reason);
            Assert.That(
                original.TryBuild(
                    BuildKind.ViewingPlatform,
                    new GridCoord(5, 3),
                    0,
                    out _,
                    out reason),
                Is.True,
                reason);
            original.Network.SetPressureForTests(63.5f);
            original.Tick(
                ParkTuning.PerfectViewDwell + 0.1f,
                1,
                bisonInScenicZone: true);

            string json = JsonUtility.ToJson(original.CaptureSave());
            ParkSaveData deserialized = JsonUtility.FromJson<ParkSaveData>(json);
            ParkSimulation restored = new ParkSimulation();
            restored.Restore(deserialized);

            Assert.That(restored.Cash, Is.EqualTo(original.Cash));
            Assert.That(
                restored.Network.Pressure,
                Is.EqualTo(original.Network.Pressure).Within(0.001f));
            Assert.That(restored.Network.Structures.Count, Is.EqualTo(2));
            Assert.That(restored.PerfectViews, Is.EqualTo(1));
            Assert.That(restored.Network.Find(pipe.Id).Cell, Is.EqualTo(new GridCoord(1, 0)));
            Assert.That(restored.Network.Find(pipe.Id).RotationQuarterTurns, Is.EqualTo(3));
            Assert.That(
                restored.PerfectViewCooldownRemaining,
                Is.EqualTo(original.PerfectViewCooldownRemaining).Within(0.001f));
        }

        [Test]
        public void SaveService_WritesAndLoadsVersionedData()
        {
            string path = Path.Combine(
                Path.GetTempPath(),
                $"geyser-gardens-{Guid.NewGuid():N}.json");
            ParkSaveService service = new ParkSaveService(path);
            ParkSaveData source = new ParkSimulation().CaptureSave();

            try
            {
                Assert.That(service.TrySave(source, out string saveError), Is.True, saveError);
                Assert.That(File.Exists(path), Is.True);
                Assert.That(service.TryLoad(out ParkSaveData loaded, out string loadError), Is.True, loadError);
                Assert.That(loaded.Version, Is.EqualTo(2));
                Assert.That(loaded.Cash, Is.EqualTo(ParkTuning.StartingCash));
            }
            finally
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }

                if (File.Exists(path + ".tmp"))
                {
                    File.Delete(path + ".tmp");
                }
            }
        }

        [Test]
        public void SaveService_RejectsDuplicateStructureIdsAndCells()
        {
            string path = Path.Combine(
                Path.GetTempPath(),
                $"geyser-gardens-invalid-{Guid.NewGuid():N}.json");
            ParkSaveService service = new ParkSaveService(path);
            ParkSaveData invalid = new ParkSaveData();
            invalid.Structures.Add(new StructureState
            {
                Id = 1,
                Kind = BuildKind.Pipe,
                Cell = new GridCoord(1, 0)
            });
            invalid.Structures.Add(new StructureState
            {
                Id = 1,
                Kind = BuildKind.PowerHub,
                Cell = new GridCoord(1, 0)
            });

            try
            {
                File.WriteAllText(path, JsonUtility.ToJson(invalid));

                Assert.That(
                    service.TryLoad(out ParkSaveData loaded, out string error),
                    Is.False);
                Assert.That(loaded, Is.Null);
                Assert.That(error, Does.Contain("duplicate"));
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
        public void LegacySaveWithoutAutomatedVentField_DefaultsToZero()
        {
            ParkSaveData legacy = JsonUtility.FromJson<ParkSaveData>(
                "{\"Version\":1,\"Cash\":700,\"Pressure\":28}");
            ParkSimulation restored = new ParkSimulation();

            restored.Restore(legacy);

            Assert.That(restored.AutomatedVents, Is.EqualTo(0));
            Assert.That(restored.Cash, Is.EqualTo(ParkTuning.StartingCash));
        }

        [Test]
        public void VersionOneCompletedSave_MigratesIntoCertifiedVersionTwoCampaign()
        {
            string path = Path.Combine(
                Path.GetTempPath(),
                $"geyser-gardens-v1-{Guid.NewGuid():N}.json");
            ParkSaveService service = new ParkSaveService(path);
            try
            {
                File.WriteAllText(
                    path,
                    "{\"Version\":1,\"Cash\":100,\"Prestige\":36," +
                    "\"Conservation\":3,\"PerfectViews\":3," +
                    "\"ObjectiveIndex\":10,\"Pressure\":45}");

                Assert.That(
                    service.TryLoad(out ParkSaveData migrated, out string error),
                    Is.True,
                    error);
                Assert.That(migrated.Version, Is.EqualTo(2));
                Assert.That(migrated.BasinCertified, Is.True);
                Assert.That(migrated.Cash, Is.EqualTo(350));
                Assert.That(migrated.Conservation, Is.EqualTo(6));
                Assert.That(migrated.Scrap, Is.EqualTo(6));
                Assert.That(migrated.BisonConservation, Is.EqualTo(60));

                ParkSimulation restored = new ParkSimulation();
                restored.Restore(migrated);
                Assert.That(restored.BasinCertified, Is.True);
                Assert.That(restored.IsVictory, Is.False);
                Assert.That(restored.ObjectiveIndex, Is.EqualTo(10));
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
        public void TutorialCatalog_CoversEveryCampaignStepWithActionableGuidance()
        {
            ParkSimulation simulation = new ParkSimulation();

            for (int index = 0; index < ParkSimulation.ObjectiveCount; index++)
            {
                TutorialStepInfo step = simulation.GetTutorialStep(index);

                Assert.That(step.Index, Is.EqualTo(index));
                Assert.That(step.Total, Is.EqualTo(ParkSimulation.ObjectiveCount));
                Assert.That(step.Title, Is.Not.Empty, $"Step {index + 1} title");
                Assert.That(step.Why, Is.Not.Empty, $"Step {index + 1} why");
                Assert.That(
                    step.Instruction,
                    Is.Not.Empty,
                    $"Step {index + 1} instruction");
                Assert.That(
                    step.Progress,
                    Is.Not.Empty,
                    $"Step {index + 1} progress");
                Assert.That(
                    step.ActionLabel,
                    Is.Not.Empty,
                    $"Step {index + 1} action");

                if (step.ActionKind == TutorialActionKind.SelectBuild)
                {
                    Assert.That(
                        Enum.IsDefined(typeof(BuildKind), step.FocusBuild),
                        Is.True,
                        $"Step {index + 1} focus build");
                }

                if (step.ActionKind == TutorialActionKind.OpenJournal)
                {
                    Assert.That(
                        step.FocusResearch,
                        Is.Not.EqualTo(ResearchUpgrade.None),
                        $"Step {index + 1} focus research");
                }
            }
        }

        [Test]
        public void BuildCatalog_ExplainsPurposeAndPlacementForEveryStructure()
        {
            foreach (BuildKind kind in Enum.GetValues(typeof(BuildKind)))
            {
                Assert.That(
                    ParkTuning.BuildDescription(kind),
                    Is.Not.Empty,
                    $"{kind} description");
                Assert.That(
                    ParkTuning.PlacementTip(kind),
                    Is.Not.Empty,
                    $"{kind} placement");
            }
        }

        [Test]
        public void PlayerFacingCatalog_UsesTheParkVoiceVocabulary()
        {
            Assert.That(ParkTuning.DisplayName(BuildKind.Pipe), Is.EqualTo("Steamline"));
            Assert.That(
                ParkTuning.DisplayName(BuildKind.ViewingPlatform),
                Is.EqualTo("Scenic Overlook"));
            Assert.That(
                ParkTuning.DisplayName(BuildKind.Beacon),
                Is.EqualTo("Trail Marker"));
            Assert.That(
                ParkTuning.ResearchName(ResearchUpgrade.FoxCalibration),
                Is.EqualTo("Foxcall Study"));
            Assert.That(
                FirstReopeningSystem.PolicyName(ParcelAccessPolicy.Restricted),
                Is.EqualTo("Guided Visits"));
            Assert.That(
                FirstReopeningSystem.RouteName(SurgeRoute.Grid),
                Is.EqualTo("Feed the Grid"));
            Assert.That(
                LivingGeothermalSystem.ModeDisplayName(
                    DistrictOperatingMode.Conservation),
                Is.EqualTo("Gentle Flow"));
            Assert.That(
                ControlledPublicAccessSystem.PermitDisplayName(
                    AccessPermitPlan.ConservationPass),
                Is.EqualTo("Quiet Passes"));

            ParkSimulation simulation = new ParkSimulation();
            for (int index = 0; index < ParkSimulation.ObjectiveCount; index++)
            {
                TutorialStepInfo step = simulation.GetTutorialStep(index);
                string copy =
                    $"{step.Title} {step.Why} {step.Instruction} " +
                    $"{step.Progress} {step.ActionLabel}";
                Assert.That(copy, Does.Not.Contain("Voxel"));
                Assert.That(copy, Does.Not.Contain("Conservation Sparks"));
                Assert.That(copy, Does.Not.Contain("Voxel Scrap"));
                Assert.That(copy, Does.Not.Contain("Manual Vent"));
                Assert.That(copy, Does.Not.Contain("Fox Flute"));
            }
        }

        [Test]
        public void ViewingPlatform_TogglesAndPersistsQuietAdmission()
        {
            ParkSimulation simulation = new ParkSimulation();
            Assert.That(
                simulation.TryBuild(
                    BuildKind.ViewingPlatform,
                    new GridCoord(5, 3),
                    0,
                    out StructureState platform,
                    out string buildReason),
                Is.True,
                buildReason);
            Assert.That(simulation.IsQuietViewing, Is.False);
            Assert.That(
                simulation.PlatformVisitorLimit,
                Is.EqualTo(ParkTuning.OpenPlatformVisitorLimit));

            ParkEvent modeEvent = default;
            simulation.EventRaised += parkEvent =>
            {
                if (parkEvent.Kind == ParkEventKind.PlatformModeChanged)
                {
                    modeEvent = parkEvent;
                }
            };

            Assert.That(
                simulation.TryInteract(platform.Id, out string quietReason),
                Is.True,
                quietReason);
            Assert.That(simulation.IsQuietViewing, Is.True);
            Assert.That(
                simulation.PlatformVisitorLimit,
                Is.EqualTo(ParkTuning.QuietPlatformVisitorLimit));
            Assert.That(modeEvent.Message, Does.Contain("QUIET VIEWING"));

            string json = JsonUtility.ToJson(simulation.CaptureSave());
            ParkSimulation restored = new ParkSimulation();
            restored.Restore(JsonUtility.FromJson<ParkSaveData>(json));

            Assert.That(restored.IsQuietViewing, Is.True);
            Assert.That(
                restored.PlatformVisitorLimit,
                Is.EqualTo(ParkTuning.QuietPlatformVisitorLimit));
            StructureState restoredPlatform =
                restored.Network.FindAt(new GridCoord(5, 3));
            Assert.That(restoredPlatform.QuietViewing, Is.True);
            Assert.That(
                restored.TryInteract(restoredPlatform.Id, out string openReason),
                Is.True,
                openReason);
            Assert.That(restored.IsQuietViewing, Is.False);
        }

        private static ParkSimulation CreateCertifiedPark()
        {
            ParkSimulation simulation = new ParkSimulation();
            AssertBuild(simulation, BuildKind.ViewingPlatform, new GridCoord(5, 3));
            AssertBuild(simulation, BuildKind.Pipe, new GridCoord(1, 0));
            AssertBuild(simulation, BuildKind.Pipe, new GridCoord(2, 0));
            AssertBuild(simulation, BuildKind.Pipe, new GridCoord(2, 1));
            AssertBuild(simulation, BuildKind.Pipe, new GridCoord(2, -1));
            AssertBuild(simulation, BuildKind.ManualVent, new GridCoord(3, 0));
            StructureState vent =
                simulation.Network.FindAt(new GridCoord(3, 0));
            Assert.That(simulation.TryInteract(vent.Id, out _), Is.True);
            AssertBuild(simulation, BuildKind.PowerHub, new GridCoord(2, 2));
            AssertBuild(simulation, BuildKind.Beacon, new GridCoord(5, -7));
            AssertBuild(simulation, BuildKind.Beacon, new GridCoord(0, -7));
            AssertBuild(simulation, BuildKind.BisonWhistle, new GridCoord(2, -2));
            StructureState whistle =
                simulation.Network.FindAt(new GridCoord(2, -2));
            Assert.That(simulation.TryInteract(whistle.Id, out _), Is.True);

            for (int view = 0; view < 3; view++)
            {
                simulation.Network.SetPressureForTests(20f);
                simulation.Tick(ParkTuning.PerfectViewDwell + 0.1f, 2, true);
                if (view < 2)
                {
                    simulation.Tick(
                        ParkTuning.PerfectViewCooldown + 0.1f,
                        0,
                        false);
                }
            }

            Assert.That(simulation.BasinCertified, Is.True);
            return simulation;
        }

        private static void AssertBuild(
            ParkSimulation simulation,
            BuildKind kind,
            GridCoord cell)
        {
            Assert.That(
                simulation.TryBuild(
                    kind,
                    cell,
                    0,
                    out _,
                    out string reason),
                Is.True,
                $"{kind} at {cell}: {reason}");
        }
    }
}

using System.IO;
using GeyserGardens.Core;
using NUnit.Framework;
using UnityEngine;

namespace GeyserGardens.Tests
{
    public sealed class AnimalLivesTests
    {
        [Test]
        public void CottonwoodFounders_AreNamedPersistentAndRelated()
        {
            ParkEconomy economy = new ParkEconomy(250);
            AnimalLivesSystem system = new AnimalLivesSystem(economy);
            FirstMeadowSnapshot meadow = CompleteMeadow();

            AnimalLivesTickResult result =
                system.Tick(10, meadow, 78f, 0f, 18f, eruption: false);
            AnimalLivesSnapshot snapshot = system.CreateSnapshot(10);

            Assert.That(result.Began, Is.True);
            Assert.That(snapshot.IsAvailable, Is.True);
            Assert.That(snapshot.LivingCount, Is.EqualTo(5));
            Assert.That(
                snapshot.Animal("cottonwood-juniper").GivenName,
                Is.EqualTo("Juniper"));
            AnimalLifeSnapshot pebble =
                snapshot.Animal("cottonwood-pebble");
            Assert.That(
                snapshot.NameFor(pebble.MotherId),
                Is.EqualTo("Juniper"));
            Assert.That(
                snapshot.NameFor(pebble.FatherId),
                Is.EqualTo("Sage"));
            Assert.That(pebble.Stage, Is.EqualTo(AnimalLifeStage.Calf));
        }

        [Test]
        public void FamilyWatch_NeedsQuietGroundThenCreatesSavedCalf()
        {
            ParkEconomy economy = new ParkEconomy(250);
            economy.Credit(
                ParkResourceKind.ConservationSparks,
                3,
                EconomyReason.EcologyRestoration,
                ParkContentIds.AnimalLivesProgram);
            AnimalLivesSystem system = new AnimalLivesSystem(economy);
            FirstMeadowSnapshot meadow = CompleteMeadow();
            system.Tick(0, meadow, 82f, 3f, 20f, eruption: false);

            Assert.That(
                system.TryBeginFamilyWatch(
                    10,
                    out _,
                    out _,
                    out string earlyReason),
                Is.False);
            Assert.That(earlyReason, Does.Contain("Quiet Family Ground"));
            Assert.That(
                system.TrySetCarePlan(
                    HerdCarePlan.QuietFamilyGround,
                    10,
                    out string planReason),
                Is.True,
                planReason);
            Assert.That(
                system.TryBeginFamilyWatch(
                    11,
                    out string motherId,
                    out string fatherId,
                    out string familyReason),
                Is.True,
                familyReason);
            Assert.That(motherId, Is.EqualTo("cottonwood-willow"));
            Assert.That(fatherId, Is.EqualTo("cottonwood-sage"));
            Assert.That(economy.Cash, Is.EqualTo(180));
            Assert.That(economy.Sparks, Is.EqualTo(2));

            AnimalLivesTickResult birth = system.Tick(
                11 + AnimalLivesSystem.GestationTicks,
                meadow,
                82f,
                3f,
                20f,
                eruption: false);
            AnimalLivesSnapshot snapshot =
                system.CreateSnapshot(11 + AnimalLivesSystem.GestationTicks);
            AnimalLifeSnapshot calf =
                snapshot.Animal("cottonwood-born-001");

            Assert.That(birth.Birth, Is.True);
            Assert.That(snapshot.LivingCount, Is.EqualTo(6));
            Assert.That(calf.GivenName, Is.EqualTo("Clover"));
            Assert.That(calf.MotherId, Is.EqualTo("cottonwood-willow"));
            Assert.That(calf.FatherId, Is.EqualTo("cottonwood-sage"));
            Assert.That(calf.Generation, Is.EqualTo(1));
        }

        [Test]
        public void AnimalLives_RoundTripPreservesPregnancyAndHistory()
        {
            ParkEconomy economy = new ParkEconomy(250);
            economy.Credit(
                ParkResourceKind.ConservationSparks,
                2,
                EconomyReason.EcologyRestoration,
                ParkContentIds.AnimalLivesProgram);
            AnimalLivesSystem original = new AnimalLivesSystem(economy);
            FirstMeadowSnapshot meadow = CompleteMeadow();
            original.Tick(0, meadow, 80f, 2f, 16f, eruption: false);
            original.TrySetCarePlan(
                HerdCarePlan.QuietFamilyGround,
                2,
                out _);
            original.TryBeginFamilyWatch(
                3,
                out _,
                out _,
                out _);

            string json = JsonUtility.ToJson(original.Capture());
            AnimalLivesSaveState saved =
                JsonUtility.FromJson<AnimalLivesSaveState>(json);
            Assert.That(
                AnimalLivesSystem.TryValidate(saved, out string error),
                Is.True,
                error);

            ParkEconomy restoredEconomy = new ParkEconomy(100);
            AnimalLivesSystem restored =
                new AnimalLivesSystem(restoredEconomy);
            restored.Restore(saved, meadow, 100);
            AnimalLivesSnapshot snapshot = restored.CreateSnapshot(100);

            Assert.That(
                snapshot.CarePlan,
                Is.EqualTo(HerdCarePlan.QuietFamilyGround));
            Assert.That(snapshot.HasPregnancy, Is.True);
            Assert.That(snapshot.History.Count, Is.GreaterThanOrEqualTo(3));
            Assert.That(snapshot.LivingCount, Is.EqualTo(5));
        }

        [Test]
        public void CottonwoodHerd_MigratesAsNamedAnimalsAndKeepsIdentity()
        {
            ParkEconomy economy = new ParkEconomy(250);
            AnimalLivesSystem system = new AnimalLivesSystem(economy);
            FirstMeadowSnapshot meadow = CompleteMeadow();
            YellowstoneWildlifeDestinationSnapshot buffaloPlains =
                new YellowstoneWildlifeDestinationSnapshot(
                    YellowstoneWildlifeGroup.Bison,
                    true,
                    new YellowstoneHexCoordinate(2, -1),
                    82f,
                    "good forage");
            YellowstoneWildlifeDestinationSnapshot quietBend =
                new YellowstoneWildlifeDestinationSnapshot(
                    YellowstoneWildlifeGroup.Bison,
                    true,
                    new YellowstoneHexCoordinate(5, -2),
                    88f,
                    "quiet water");

            system.Tick(
                0,
                meadow,
                82f,
                2f,
                18f,
                eruption: false,
                rangeDestination: buffaloPlains,
                rangeName: "Buffalo Plains");
            system.Tick(
                1,
                meadow,
                82f,
                2f,
                18f,
                eruption: false,
                rangeDestination: quietBend,
                rangeName: "Quiet River Bend");
            AnimalLivesSnapshot moving = system.CreateSnapshot(1);

            Assert.That(moving.LivingCount, Is.EqualTo(5));
            for (int i = 0; i < moving.Animals.Count; i++)
            {
                AnimalLifeSnapshot animal = moving.Animals[i];
                Assert.That(animal.Activity, Is.EqualTo(AnimalActivity.Traveling));
                Assert.That(animal.IsMigrating, Is.True);
                Assert.That(
                    animal.DestinationCoordinate,
                    Is.EqualTo(new YellowstoneHexCoordinate(5, -2)));
            }

            system.Tick(
                200,
                meadow,
                82f,
                2f,
                18f,
                eruption: false,
                rangeDestination: quietBend,
                rangeName: "Quiet River Bend");
            AnimalLivesSnapshot arrived = system.CreateSnapshot(200);
            Assert.That(
                arrived.Animal("cottonwood-juniper").GivenName,
                Is.EqualTo("Juniper"));
            Assert.That(
                arrived.Animal("cottonwood-pebble").MotherId,
                Is.EqualTo("cottonwood-juniper"));
            for (int i = 0; i < arrived.Animals.Count; i++)
            {
                Assert.That(arrived.Animals[i].IsMigrating, Is.False);
                Assert.That(
                    arrived.Animals[i].RangeCoordinate,
                    Is.EqualTo(new YellowstoneHexCoordinate(5, -2)));
                Assert.That(
                    arrived.Animals[i].RangeName,
                    Is.EqualTo("Quiet River Bend"));
            }

            string json = JsonUtility.ToJson(system.Capture());
            AnimalLivesSaveState saved =
                JsonUtility.FromJson<AnimalLivesSaveState>(json);
            AnimalLivesSystem restored =
                new AnimalLivesSystem(new ParkEconomy(100));
            restored.Restore(saved, meadow, 200);
            AnimalLifeSnapshot restoredJuniper =
                restored.CreateSnapshot(200)
                    .Animal("cottonwood-juniper");
            Assert.That(restoredJuniper.GivenName, Is.EqualTo("Juniper"));
            Assert.That(
                restoredJuniper.RangeCoordinate,
                Is.EqualTo(new YellowstoneHexCoordinate(5, -2)));
            Assert.That(
                restoredJuniper.ForageNeed,
                Is.EqualTo(
                    arrived.Animal("cottonwood-juniper").ForageNeed)
                    .Within(0.001f));
        }

        [Test]
        public void LowCondition_IsVisibleAsSeekingCareThenRestAfterCheckup()
        {
            ParkEconomy economy = new ParkEconomy(250);
            AnimalLivesSystem original = new AnimalLivesSystem(economy);
            FirstMeadowSnapshot meadow = CompleteMeadow();
            original.Tick(0, meadow, 78f, 0f, 18f, eruption: false);
            AnimalLivesSaveState state = original.Capture();
            AnimalLifeSaveState juniper = state.Animals.Find(
                animal => animal.AnimalId == "cottonwood-juniper");
            Assert.That(juniper, Is.Not.Null);
            juniper.Health = 40f;
            juniper.ActivityUntilTick = 0;

            AnimalLivesSystem system = new AnimalLivesSystem(economy);
            system.Restore(state, meadow, 0);
            system.Tick(1, meadow, 78f, 0f, 18f, eruption: false);
            Assert.That(
                system.CreateSnapshot(1)
                    .Animal("cottonwood-juniper").Activity,
                Is.EqualTo(AnimalActivity.SeekingCare));

            Assert.That(
                system.TryTreatAnimal(
                    "cottonwood-juniper",
                    2,
                    out string reason),
                Is.True,
                reason);
            AnimalLifeSnapshot treated =
                system.CreateSnapshot(2)
                    .Animal("cottonwood-juniper");
            Assert.That(treated.Activity, Is.EqualTo(AnimalActivity.Resting));
            Assert.That(treated.Health, Is.EqualTo(64f));
            Assert.That(economy.Cash, Is.EqualTo(215));
        }

        [Test]
        public void RegionalActivationSave_MigratesToLivingRecordContent()
        {
            string path = Path.Combine(
                Path.GetTempPath(),
                $"geyser-gardens-animal-lives-{System.Guid.NewGuid():N}.json");
            try
            {
                ParkSimulation simulation = new ParkSimulation();
                ParkSaveData legacy = simulation.CaptureSave();
                legacy.ContentVersion =
                    ParkContentIds.RegionalActivationContentVersion;
                legacy.AnimalLives = null;
                ParkSaveService service = new ParkSaveService(path);

                Assert.That(
                    service.TrySave(legacy, out string saveError),
                    Is.True,
                    saveError);
                Assert.That(
                    service.TryLoad(
                        out ParkSaveData migrated,
                        out string loadError),
                    Is.True,
                    loadError);
                Assert.That(
                    migrated.ContentVersion,
                    Is.EqualTo(
                        ParkContentIds.OpenParkPlanningContentVersion));
                Assert.That(migrated.AnimalLives, Is.Not.Null);
                Assert.That(
                    migrated.LivingYellowstone.OpenPlanningEnabled,
                    Is.True);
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
        public void AnimalLivesSave_MigratesWithoutReplacingNamedRecords()
        {
            string path = Path.Combine(
                Path.GetTempPath(),
                $"geyser-gardens-living-herd-{System.Guid.NewGuid():N}.json");
            try
            {
                ParkSimulation simulation = new ParkSimulation();
                ParkSaveData legacy = simulation.CaptureSave();
                legacy.ContentVersion =
                    ParkContentIds.AnimalLivesContentVersion;
                legacy.AnimalLives = new AnimalLivesSaveState
                {
                    Initialized = true
                };
                legacy.AnimalLives.Animals.Add(
                    new AnimalLifeSaveState
                    {
                        AnimalId = "legacy-juniper",
                        GivenName = "Juniper",
                        Species = (int)WildlifeSpecies.Bison,
                        Sex = (int)AnimalSex.Female,
                        AgeYears = 8.5f,
                        Health = 88f,
                        Familiarity = 94f,
                        Alive = true
                    });
                ParkSaveService service = new ParkSaveService(path);

                Assert.That(
                    service.TrySave(legacy, out string saveError),
                    Is.True,
                    saveError);
                Assert.That(
                    service.TryLoad(
                        out ParkSaveData migrated,
                        out string loadError),
                    Is.True,
                    loadError);
                Assert.That(
                    migrated.ContentVersion,
                    Is.EqualTo(
                        ParkContentIds.OpenParkPlanningContentVersion));
                Assert.That(
                    migrated.AnimalLives.Animals[0].AnimalId,
                    Is.EqualTo("legacy-juniper"));
            }
            finally
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        }

        private static FirstMeadowSnapshot CompleteMeadow()
        {
            FirstMeadowSystem meadow = new FirstMeadowSystem();
            meadow.CompleteForExistingCampaign();
            return meadow.CreateSnapshot(0);
        }
    }
}

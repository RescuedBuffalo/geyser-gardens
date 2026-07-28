using System;
using System.Collections.Generic;
using UnityEngine;

namespace GeyserGardens.Core
{
    public enum AnimalSex
    {
        Female = 0,
        Male = 1
    }

    public enum AnimalLifeStage
    {
        Calf = 0,
        Yearling = 1,
        Adult = 2,
        Elder = 3
    }

    public enum AnimalActivity
    {
        Traveling = 0,
        Grazing = 1,
        Resting = 2,
        Drinking = 3,
        Nursing = 4,
        KeepingWatch = 5,
        SeekingCare = 6
    }

    public enum HerdCarePlan
    {
        SharedRange = 0,
        TrailsideViewing = 1,
        QuietFamilyGround = 2
    }

    public enum AnimalLifeEventKind
    {
        HerdReturned = 0,
        CarePlanChanged = 1,
        RangerCheckup = 2,
        FamilyWatchStarted = 3,
        Birth = 4,
        Recovered = 5,
        HealthConcern = 6,
        Death = 7
    }

    [Serializable]
    public sealed class AnimalLifeSaveState
    {
        public string AnimalId;
        public string GivenName;
        public int Species;
        public int Sex;
        public string MotherId;
        public string FatherId;
        public int Generation;
        public float AgeYears;
        public float Health;
        public float Familiarity;
        public bool Alive = true;
        public bool Pregnant;
        public string MateId;
        public long DueTick;
        public int Treatments;
        public string LastLifeEvent;
        public long LastLifeEventTick;
        public int Activity;
        public long ActivityUntilTick;
        public long LastBehaviorTick;
        public float ForageNeed;
        public float RestNeed;
        public bool HasRange;
        public int RangeQ;
        public int RangeR;
        public string RangeName;
        public bool HasRangeDestination;
        public int DestinationQ;
        public int DestinationR;
        public string DestinationName;

        public AnimalLifeSaveState Clone()
        {
            return new AnimalLifeSaveState
            {
                AnimalId = AnimalId,
                GivenName = GivenName,
                Species = Species,
                Sex = Sex,
                MotherId = MotherId,
                FatherId = FatherId,
                Generation = Generation,
                AgeYears = AgeYears,
                Health = Health,
                Familiarity = Familiarity,
                Alive = Alive,
                Pregnant = Pregnant,
                MateId = MateId,
                DueTick = DueTick,
                Treatments = Treatments,
                LastLifeEvent = LastLifeEvent,
                LastLifeEventTick = LastLifeEventTick,
                Activity = Activity,
                ActivityUntilTick = ActivityUntilTick,
                LastBehaviorTick = LastBehaviorTick,
                ForageNeed = ForageNeed,
                RestNeed = RestNeed,
                HasRange = HasRange,
                RangeQ = RangeQ,
                RangeR = RangeR,
                RangeName = RangeName,
                HasRangeDestination = HasRangeDestination,
                DestinationQ = DestinationQ,
                DestinationR = DestinationR,
                DestinationName = DestinationName
            };
        }
    }

    [Serializable]
    public sealed class AnimalLifeEventSaveState
    {
        public int Kind;
        public long Tick;
        public string AnimalId;
        public string Message;

        public AnimalLifeEventSaveState Clone()
        {
            return new AnimalLifeEventSaveState
            {
                Kind = Kind,
                Tick = Tick,
                AnimalId = AnimalId,
                Message = Message
            };
        }
    }

    [Serializable]
    public sealed class AnimalLivesSaveState
    {
        public bool Initialized;
        public int CarePlan;
        public int NextAnimalSequence = 1;
        public int Births;
        public int Deaths;
        public long LastPulseTick;
        public List<AnimalLifeSaveState> Animals =
            new List<AnimalLifeSaveState>();
        public List<AnimalLifeEventSaveState> History =
            new List<AnimalLifeEventSaveState>();
    }

    public readonly struct AnimalLifeSnapshot
    {
        public AnimalLifeSnapshot(AnimalLifeSaveState state)
        {
            AnimalId = state.AnimalId ?? string.Empty;
            GivenName = state.GivenName ?? string.Empty;
            Species = Enum.IsDefined(typeof(WildlifeSpecies), state.Species)
                ? (WildlifeSpecies)state.Species
                : WildlifeSpecies.Bison;
            Sex = Enum.IsDefined(typeof(AnimalSex), state.Sex)
                ? (AnimalSex)state.Sex
                : AnimalSex.Female;
            MotherId = state.MotherId ?? string.Empty;
            FatherId = state.FatherId ?? string.Empty;
            Generation = Mathf.Max(0, state.Generation);
            AgeYears = Mathf.Max(0f, state.AgeYears);
            Health = Mathf.Clamp(state.Health, 0f, 100f);
            Familiarity = Mathf.Clamp(state.Familiarity, 0f, 100f);
            Alive = state.Alive;
            Pregnant = state.Pregnant;
            MateId = state.MateId ?? string.Empty;
            DueTick = Math.Max(0, state.DueTick);
            Treatments = Mathf.Max(0, state.Treatments);
            LastLifeEvent = state.LastLifeEvent ?? string.Empty;
            LastLifeEventTick = Math.Max(0, state.LastLifeEventTick);
            Activity = Enum.IsDefined(
                typeof(AnimalActivity),
                state.Activity)
                ? (AnimalActivity)state.Activity
                : AnimalActivity.Grazing;
            ActivityUntilTick = Math.Max(0, state.ActivityUntilTick);
            ForageNeed = Mathf.Clamp(state.ForageNeed, 0f, 100f);
            RestNeed = Mathf.Clamp(state.RestNeed, 0f, 100f);
            HasRange = state.HasRange;
            RangeCoordinate = new YellowstoneHexCoordinate(
                state.RangeQ,
                state.RangeR);
            RangeName = state.RangeName ?? string.Empty;
            HasRangeDestination = state.HasRangeDestination;
            DestinationCoordinate = new YellowstoneHexCoordinate(
                state.DestinationQ,
                state.DestinationR);
            DestinationName = state.DestinationName ?? string.Empty;
        }

        public string AnimalId { get; }
        public string GivenName { get; }
        public WildlifeSpecies Species { get; }
        public AnimalSex Sex { get; }
        public string MotherId { get; }
        public string FatherId { get; }
        public int Generation { get; }
        public float AgeYears { get; }
        public float Health { get; }
        public float Familiarity { get; }
        public bool Alive { get; }
        public bool Pregnant { get; }
        public string MateId { get; }
        public long DueTick { get; }
        public int Treatments { get; }
        public string LastLifeEvent { get; }
        public long LastLifeEventTick { get; }
        public AnimalActivity Activity { get; }
        public long ActivityUntilTick { get; }
        public float ForageNeed { get; }
        public float RestNeed { get; }
        public bool HasRange { get; }
        public YellowstoneHexCoordinate RangeCoordinate { get; }
        public string RangeName { get; }
        public bool HasRangeDestination { get; }
        public YellowstoneHexCoordinate DestinationCoordinate { get; }
        public string DestinationName { get; }
        public AnimalLifeStage Stage =>
            AgeYears < 1f
                ? AnimalLifeStage.Calf
                : AgeYears < 2.5f
                    ? AnimalLifeStage.Yearling
                    : AgeYears < 18f
                        ? AnimalLifeStage.Adult
                        : AnimalLifeStage.Elder;
        public bool IsYoung =>
            Stage == AnimalLifeStage.Calf ||
            Stage == AnimalLifeStage.Yearling;
        public bool NeedsCare => Alive && Health < 55f;
        public bool IsMigrating =>
            Alive &&
            Activity == AnimalActivity.Traveling &&
            HasRangeDestination;
        public string CurrentPlace =>
            IsMigrating && !string.IsNullOrWhiteSpace(DestinationName)
                ? $"On the way to {DestinationName}"
                : !string.IsNullOrWhiteSpace(RangeName)
                    ? RangeName
                    : "Buffalo Plains";
    }

    public readonly struct AnimalLifeHistorySnapshot
    {
        public AnimalLifeHistorySnapshot(AnimalLifeEventSaveState state)
        {
            Kind = Enum.IsDefined(typeof(AnimalLifeEventKind), state.Kind)
                ? (AnimalLifeEventKind)state.Kind
                : AnimalLifeEventKind.HerdReturned;
            Tick = Math.Max(0, state.Tick);
            AnimalId = state.AnimalId ?? string.Empty;
            Message = state.Message ?? string.Empty;
        }

        public AnimalLifeEventKind Kind { get; }
        public long Tick { get; }
        public string AnimalId { get; }
        public string Message { get; }
    }

    public readonly struct AnimalLivesSnapshot
    {
        public AnimalLivesSnapshot(
            bool isAvailable,
            HerdCarePlan carePlan,
            IReadOnlyList<AnimalLifeSnapshot> animals,
            IReadOnlyList<AnimalLifeHistorySnapshot> history,
            int births,
            int deaths,
            float habitatHealth,
            float pollution,
            float disturbance,
            long currentTick)
        {
            IsAvailable = isAvailable;
            CarePlan = carePlan;
            Animals = animals ?? Array.Empty<AnimalLifeSnapshot>();
            History = history ?? Array.Empty<AnimalLifeHistorySnapshot>();
            Births = Mathf.Max(0, births);
            Deaths = Mathf.Max(0, deaths);
            HabitatHealth = Mathf.Clamp(habitatHealth, 0f, 100f);
            Pollution = Mathf.Clamp(pollution, 0f, 100f);
            Disturbance = Mathf.Clamp(disturbance, 0f, 100f);
            CurrentTick = Math.Max(0, currentTick);
        }

        public bool IsAvailable { get; }
        public HerdCarePlan CarePlan { get; }
        public IReadOnlyList<AnimalLifeSnapshot> Animals { get; }
        public IReadOnlyList<AnimalLifeHistorySnapshot> History { get; }
        public int Births { get; }
        public int Deaths { get; }
        public float HabitatHealth { get; }
        public float Pollution { get; }
        public float Disturbance { get; }
        public long CurrentTick { get; }
        public int LivingCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < Animals.Count; i++)
                {
                    if (Animals[i].Alive)
                    {
                        count++;
                    }
                }

                return count;
            }
        }
        public int YoungCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < Animals.Count; i++)
                {
                    if (Animals[i].Alive && Animals[i].IsYoung)
                    {
                        count++;
                    }
                }

                return count;
            }
        }
        public bool HasPregnancy
        {
            get
            {
                for (int i = 0; i < Animals.Count; i++)
                {
                    if (Animals[i].Alive && Animals[i].Pregnant)
                    {
                        return true;
                    }
                }

                return false;
            }
        }
        public float AverageHealth
        {
            get
            {
                float total = 0f;
                int count = 0;
                for (int i = 0; i < Animals.Count; i++)
                {
                    if (!Animals[i].Alive)
                    {
                        continue;
                    }

                    total += Animals[i].Health;
                    count++;
                }

                return count == 0 ? 0f : total / count;
            }
        }

        public AnimalLifeSnapshot Animal(string animalId)
        {
            for (int i = 0; i < Animals.Count; i++)
            {
                if (string.Equals(
                        Animals[i].AnimalId,
                        animalId,
                        StringComparison.Ordinal))
                {
                    return Animals[i];
                }
            }

            return default;
        }

        public string NameFor(string animalId)
        {
            if (string.IsNullOrEmpty(animalId))
            {
                return "Unknown";
            }

            AnimalLifeSnapshot animal = Animal(animalId);
            return string.IsNullOrEmpty(animal.GivenName)
                ? "Unknown"
                : animal.GivenName;
        }
    }

    public readonly struct AnimalLivesTickResult
    {
        public AnimalLivesTickResult(
            bool began,
            bool birth,
            bool lifeEvent,
            bool death,
            string message)
        {
            Began = began;
            Birth = birth;
            LifeEvent = lifeEvent;
            Death = death;
            Message = message ?? string.Empty;
        }

        public bool Began { get; }
        public bool Birth { get; }
        public bool LifeEvent { get; }
        public bool Death { get; }
        public string Message { get; }
    }

    public sealed class AnimalLivesSystem
    {
        public const int HealthPulseTicks = 150;
        public const int BehaviorPulseTicks = 25;
        public const int MigrationTravelTicks = 120;
        public const int GestationTicks = 900;
        public const int TicksPerYear = 4800;
        public const int CheckupCashCost = 35;
        public const int FamilyWatchCashCost = 70;
        public const int FamilyWatchCreditCost = 1;

        private const int HistoryLimit = 48;
        private static readonly string[] CalfNames =
        {
            "Clover",
            "Mica",
            "Aspen",
            "Marigold",
            "Tumble",
            "Thistle",
            "Copper",
            "Yarrow",
            "Bramble",
            "Dawn"
        };

        private readonly ParkEconomy _economy;
        private readonly List<AnimalLifeSaveState> _animals =
            new List<AnimalLifeSaveState>();
        private readonly List<AnimalLifeEventSaveState> _history =
            new List<AnimalLifeEventSaveState>();
        private bool _initialized;
        private HerdCarePlan _carePlan = HerdCarePlan.SharedRange;
        private int _nextAnimalSequence = 1;
        private int _births;
        private int _deaths;
        private long _lastPulseTick;
        private float _lastHabitatHealth = 72f;
        private float _lastPollution;
        private float _lastDisturbance = 18f;

        public AnimalLivesSystem(ParkEconomy economy)
        {
            _economy = economy ?? throw new ArgumentNullException(nameof(economy));
        }

        public float TourismMultiplier =>
            !_initialized
                ? 1f
                : _carePlan == HerdCarePlan.TrailsideViewing
                    ? 1.12f
                    : _carePlan == HerdCarePlan.QuietFamilyGround
                        ? 0.88f
                        : 1f;

        public bool TrySetCarePlan(
            HerdCarePlan plan,
            long currentTick,
            out string reason)
        {
            if (!_initialized)
            {
                reason =
                    "The Cottonwood Herd must return before the range can be tended around their lives.";
                return false;
            }

            if (!Enum.IsDefined(typeof(HerdCarePlan), plan))
            {
                reason = "Choose a known way to care for the Cottonwood range.";
                return false;
            }

            if (_carePlan == plan)
            {
                reason = $"{CarePlanName(plan)} is already the ranger plan.";
                return false;
            }

            _carePlan = plan;
            Record(
                AnimalLifeEventKind.CarePlanChanged,
                currentTick,
                string.Empty,
                $"{CarePlanName(plan)} now guides the Cottonwood range. {CarePlanTradeoff(plan)}");
            reason = string.Empty;
            return true;
        }

        public bool TryTreatAnimal(
            string animalId,
            long currentTick,
            out string reason)
        {
            AnimalLifeSaveState animal = Find(animalId);
            if (animal == null || !animal.Alive)
            {
                reason = "Choose a living animal from the herd record.";
                return false;
            }

            if (animal.Health >= 96f)
            {
                reason =
                    $"{animal.GivenName} is already in excellent condition. Keep the ranger team with animals who need them.";
                return false;
            }

            ParkResourceCost cost = new ParkResourceCost(CheckupCashCost);
            if (!_economy.TrySpend(
                    cost,
                    EconomyReason.EcologyRestoration,
                    ParkContentIds.AnimalLivesProgram,
                    out _))
            {
                reason =
                    $"A field checkup needs ${CheckupCashCost}. Available: ${_economy.Cash}.";
                return false;
            }

            animal.Health = Mathf.Min(100f, animal.Health + 24f);
            animal.Familiarity = Mathf.Min(100f, animal.Familiarity + 8f);
            animal.Treatments++;
            animal.Activity = (int)AnimalActivity.Resting;
            animal.ActivityUntilTick = currentTick + 110;
            animal.RestNeed = Mathf.Max(0f, animal.RestNeed - 28f);
            string message =
                $"Rangers checked {animal.GivenName}, treated the small things early, and left the herd quietly. Health is now {animal.Health:0}.";
            SetLastEvent(animal, message, currentTick);
            Record(
                AnimalLifeEventKind.RangerCheckup,
                currentTick,
                animal.AnimalId,
                message);
            reason = string.Empty;
            return true;
        }

        public bool TryBeginFamilyWatch(
            long currentTick,
            out string motherId,
            out string fatherId,
            out string reason)
        {
            motherId = string.Empty;
            fatherId = string.Empty;
            if (!_initialized)
            {
                reason = "The Cottonwood Herd has not returned yet.";
                return false;
            }

            if (_carePlan != HerdCarePlan.QuietFamilyGround)
            {
                reason =
                    "Set aside Quiet Family Ground before asking the herd to raise another calf.";
                return false;
            }

            if (_lastHabitatHealth < 55f ||
                _lastPollution > 28f ||
                _lastDisturbance > 62f)
            {
                reason =
                    "The herd needs at least 55 habitat health, pollution below 28, and disturbance below 62 before a family watch can begin.";
                return false;
            }

            AnimalLifeSaveState mother = null;
            AnimalLifeSaveState father = null;
            for (int i = 0; i < _animals.Count; i++)
            {
                AnimalLifeSaveState candidate = _animals[i];
                if (!candidate.Alive ||
                    candidate.AgeYears < 3f ||
                    candidate.Health < 70f ||
                    candidate.Pregnant)
                {
                    continue;
                }

                if ((AnimalSex)candidate.Sex == AnimalSex.Female)
                {
                    if (mother == null ||
                        string.Equals(
                            candidate.GivenName,
                            "Willow",
                            StringComparison.Ordinal))
                    {
                        mother = candidate;
                    }
                }
                else if (father == null ||
                         string.Equals(
                             candidate.GivenName,
                             "Sage",
                             StringComparison.Ordinal))
                {
                    father = candidate;
                }
            }

            if (mother == null || father == null)
            {
                reason =
                    "No healthy adult cow and bull are both ready for a family watch.";
                return false;
            }

            if (AreCloseKin(mother, father))
            {
                reason =
                    $"{mother.GivenName} and {father.GivenName} are too closely related. The field team will not risk the herd's future.";
                return false;
            }

            ParkResourceCost cost = new ParkResourceCost(
                FamilyWatchCashCost,
                FamilyWatchCreditCost);
            if (!_economy.TrySpend(
                    cost,
                    EconomyReason.EcologyRestoration,
                    ParkContentIds.AnimalLivesProgram,
                    out _))
            {
                reason =
                    $"A family watch needs ${FamilyWatchCashCost} and {FamilyWatchCreditCost} Conservation Credit. Available: ${_economy.Cash} and {_economy.Sparks}.";
                return false;
            }

            mother.Pregnant = true;
            mother.MateId = father.AnimalId;
            mother.DueTick = currentTick + GestationTicks;
            mother.Familiarity = Mathf.Min(100f, mother.Familiarity + 5f);
            father.Familiarity = Mathf.Min(100f, father.Familiarity + 3f);
            motherId = mother.AnimalId;
            fatherId = father.AnimalId;
            string message =
                $"Rangers will keep a quiet watch over {mother.GivenName} and {father.GivenName}. If the ground holds, a new Cottonwood calf is expected next season.";
            SetLastEvent(mother, message, currentTick);
            Record(
                AnimalLifeEventKind.FamilyWatchStarted,
                currentTick,
                mother.AnimalId,
                message);
            reason = string.Empty;
            return true;
        }

        public AnimalLivesTickResult Tick(
            long currentTick,
            FirstMeadowSnapshot firstMeadow,
            float habitatHealth,
            float pollution,
            float disturbance,
            bool eruption,
            YellowstoneWildlifeDestinationSnapshot rangeDestination = default,
            string rangeName = "")
        {
            _lastHabitatHealth = Mathf.Clamp(habitatHealth, 0f, 100f);
            _lastPollution = Mathf.Clamp(pollution, 0f, 100f);
            _lastDisturbance = Mathf.Clamp(disturbance, 0f, 100f);
            bool began = EnsureFounders(
                firstMeadow.HerdMemberCount,
                currentTick);
            if (!_initialized)
            {
                return default;
            }

            UpdateHerdBehavior(
                currentTick,
                rangeDestination,
                rangeName);

            for (int i = 0; i < _animals.Count; i++)
            {
                AnimalLifeSaveState mother = _animals[i];
                if (!mother.Alive ||
                    !mother.Pregnant ||
                    currentTick < mother.DueTick)
                {
                    continue;
                }

                AnimalLifeSaveState calf = CreateCalf(mother, currentTick);
                mother.Pregnant = false;
                mother.MateId = string.Empty;
                mother.DueTick = 0;
                _animals.Add(calf);
                _births++;
                string message =
                    $"{calf.GivenName} was born to {mother.GivenName} and {NameFor(calf.FatherId)}. The Cottonwood family is now {_animals.FindAll(animal => animal.Alive).Count} strong.";
                SetLastEvent(mother, message, currentTick);
                SetLastEvent(calf, message, currentTick);
                Record(
                    AnimalLifeEventKind.Birth,
                    currentTick,
                    calf.AnimalId,
                    message);
                return new AnimalLivesTickResult(
                    began,
                    true,
                    false,
                    false,
                    message);
            }

            if (currentTick - _lastPulseTick < HealthPulseTicks)
            {
                return began
                    ? new AnimalLivesTickResult(
                        true,
                        false,
                        false,
                        false,
                        "The Cottonwood Herd now has a living record. Juniper is no longer just a population count.")
                    : default;
            }

            long elapsedTicks = _lastPulseTick <= 0
                ? HealthPulseTicks
                : currentTick - _lastPulseTick;
            _lastPulseTick = currentTick;
            float ageDelta = elapsedTicks / (float)TicksPerYear;
            float environment =
                (_lastHabitatHealth - 60f) * 0.035f -
                _lastPollution * 0.018f -
                Mathf.Max(0f, _lastDisturbance - 35f) * 0.012f;
            float care = _carePlan == HerdCarePlan.QuietFamilyGround
                ? 0.65f
                : _carePlan == HerdCarePlan.TrailsideViewing
                    ? -0.55f
                    : 0.1f;
            string lifeMessage = string.Empty;
            bool death = false;
            bool concern = false;
            for (int i = 0; i < _animals.Count; i++)
            {
                AnimalLifeSaveState animal = _animals[i];
                if (!animal.Alive)
                {
                    continue;
                }

                float before = animal.Health;
                animal.AgeYears += ageDelta;
                float youngCare =
                    animal.AgeYears < 2.5f &&
                    _carePlan == HerdCarePlan.QuietFamilyGround
                        ? 0.45f
                        : 0f;
                float elderCost = animal.AgeYears > 18f
                    ? (animal.AgeYears - 18f) * 0.08f
                    : 0f;
                float eruptionCost = eruption ? 7f : 0f;
                animal.Health = Mathf.Clamp(
                    animal.Health +
                    environment +
                    care +
                    youngCare -
                    elderCost -
                    eruptionCost,
                    0f,
                    100f);
                animal.Familiarity = Mathf.Min(
                    100f,
                    animal.Familiarity + 0.08f);

                if (animal.Health <= 0f ||
                    (animal.AgeYears >= 26f && animal.Health < 28f))
                {
                    animal.Alive = false;
                    animal.Pregnant = false;
                    animal.MateId = string.Empty;
                    animal.DueTick = 0;
                    _deaths++;
                    lifeMessage =
                        $"{animal.GivenName} has died after {animal.AgeYears:0.0} years in the Cottonwood Herd. Their place remains in the family record.";
                    SetLastEvent(animal, lifeMessage, currentTick);
                    Record(
                        AnimalLifeEventKind.Death,
                        currentTick,
                        animal.AnimalId,
                        lifeMessage);
                    death = true;
                    break;
                }

                if (before >= 55f && animal.Health < 55f)
                {
                    animal.Activity = (int)AnimalActivity.SeekingCare;
                    animal.ActivityUntilTick = currentTick + 110;
                    lifeMessage =
                        $"{animal.GivenName} is losing condition. Read the range, reduce disturbance, or send a ranger checkup before this becomes a crisis.";
                    SetLastEvent(animal, lifeMessage, currentTick);
                    Record(
                        AnimalLifeEventKind.HealthConcern,
                        currentTick,
                        animal.AnimalId,
                        lifeMessage);
                    concern = true;
                    break;
                }

                if (before < 70f && animal.Health >= 70f)
                {
                    animal.Activity = (int)AnimalActivity.Grazing;
                    animal.ActivityUntilTick = currentTick + 120;
                    lifeMessage =
                        $"{animal.GivenName} is moving easily with the herd again. The land and patient care are showing in their condition.";
                    SetLastEvent(animal, lifeMessage, currentTick);
                    Record(
                        AnimalLifeEventKind.Recovered,
                        currentTick,
                        animal.AnimalId,
                        lifeMessage);
                    concern = true;
                    break;
                }
            }

            return new AnimalLivesTickResult(
                began,
                false,
                concern,
                death,
                lifeMessage);
        }

        private void UpdateHerdBehavior(
            long currentTick,
            YellowstoneWildlifeDestinationSnapshot rangeDestination,
            string rangeName)
        {
            for (int i = 0; i < _animals.Count; i++)
            {
                AnimalLifeSaveState animal = _animals[i];
                if (!animal.Alive)
                {
                    continue;
                }

                SyncRangeDestination(
                    animal,
                    currentTick,
                    rangeDestination,
                    rangeName);
                long elapsedTicks = animal.LastBehaviorTick <= 0
                    ? BehaviorPulseTicks
                    : Math.Min(
                        HealthPulseTicks,
                        Math.Max(0, currentTick - animal.LastBehaviorTick));
                if (elapsedTicks > 0)
                {
                    AdvanceNeeds(animal, elapsedTicks);
                    animal.LastBehaviorTick = currentTick;
                }

                if (animal.ActivityUntilTick > currentTick)
                {
                    continue;
                }

                if ((AnimalActivity)animal.Activity ==
                    AnimalActivity.Traveling &&
                    animal.HasRangeDestination)
                {
                    ArriveAtDestination(animal);
                }

                ChooseNextActivity(animal, currentTick);
            }
        }

        private void SyncRangeDestination(
            AnimalLifeSaveState animal,
            long currentTick,
            YellowstoneWildlifeDestinationSnapshot destination,
            string destinationName)
        {
            if (!destination.HasDestination)
            {
                if (!animal.HasRange)
                {
                    animal.RangeName = "Buffalo Plains";
                }

                return;
            }

            string safeName = string.IsNullOrWhiteSpace(destinationName)
                ? "the open range"
                : destinationName;
            if (!animal.HasRange)
            {
                animal.HasRange = true;
                animal.RangeQ = destination.Coordinate.Q;
                animal.RangeR = destination.Coordinate.R;
                animal.RangeName = safeName;
                animal.HasRangeDestination = false;
                return;
            }

            bool alreadyThere =
                animal.RangeQ == destination.Coordinate.Q &&
                animal.RangeR == destination.Coordinate.R;
            if (alreadyThere)
            {
                animal.RangeName = safeName;
                animal.HasRangeDestination = false;
                return;
            }

            bool alreadyGoing =
                animal.HasRangeDestination &&
                animal.DestinationQ == destination.Coordinate.Q &&
                animal.DestinationR == destination.Coordinate.R;
            if (alreadyGoing)
            {
                animal.DestinationName = safeName;
                return;
            }

            animal.HasRangeDestination = true;
            animal.DestinationQ = destination.Coordinate.Q;
            animal.DestinationR = destination.Coordinate.R;
            animal.DestinationName = safeName;
            animal.Activity = (int)AnimalActivity.Traveling;
            animal.ActivityUntilTick =
                currentTick +
                MigrationTravelTicks +
                StableOffset(animal.AnimalId, 31);
        }

        private static void ArriveAtDestination(AnimalLifeSaveState animal)
        {
            animal.HasRange = true;
            animal.RangeQ = animal.DestinationQ;
            animal.RangeR = animal.DestinationR;
            animal.RangeName = string.IsNullOrWhiteSpace(
                    animal.DestinationName)
                ? "the open range"
                : animal.DestinationName;
            animal.HasRangeDestination = false;
            animal.DestinationName = string.Empty;
        }

        private static void AdvanceNeeds(
            AnimalLifeSaveState animal,
            long elapsedTicks)
        {
            AnimalActivity activity = Enum.IsDefined(
                    typeof(AnimalActivity),
                    animal.Activity)
                ? (AnimalActivity)animal.Activity
                : AnimalActivity.Grazing;
            float elapsed = elapsedTicks;
            animal.ForageNeed = Mathf.Clamp(
                animal.ForageNeed +
                elapsed * 0.065f -
                (activity == AnimalActivity.Grazing
                    ? elapsed * 0.33f
                    : activity == AnimalActivity.Nursing
                        ? elapsed * 0.24f
                        : 0f),
                0f,
                100f);
            animal.RestNeed = Mathf.Clamp(
                animal.RestNeed +
                elapsed *
                (activity == AnimalActivity.Traveling ? 0.10f : 0.035f) -
                (activity == AnimalActivity.Resting ||
                 activity == AnimalActivity.SeekingCare
                    ? elapsed * 0.38f
                    : 0f),
                0f,
                100f);
        }

        private void ChooseNextActivity(
            AnimalLifeSaveState animal,
            long currentTick)
        {
            AnimalActivity activity;
            int duration;
            if (animal.HasRangeDestination)
            {
                activity = AnimalActivity.Traveling;
                duration = MigrationTravelTicks;
            }
            else if (animal.Health < 45f)
            {
                activity = AnimalActivity.SeekingCare;
                duration = 110;
            }
            else if (animal.RestNeed >= 58f ||
                     (animal.Health < 65f &&
                      StableOffset(animal.AnimalId, 3) == 0))
            {
                activity = AnimalActivity.Resting;
                duration = 100;
            }
            else if (animal.ForageNeed >= 46f)
            {
                activity = AnimalActivity.Grazing;
                duration = 135;
            }
            else if (animal.AgeYears < 1f &&
                     FindLiving(animal.MotherId) != null &&
                     StableOffset(
                         animal.AnimalId,
                         4,
                         currentTick / BehaviorPulseTicks) == 0)
            {
                activity = AnimalActivity.Nursing;
                duration = 70;
            }
            else
            {
                int rhythm = StableOffset(
                    animal.AnimalId,
                    5,
                    currentTick / BehaviorPulseTicks);
                activity = rhythm <= 1
                    ? AnimalActivity.Grazing
                    : rhythm == 2
                        ? AnimalActivity.Drinking
                        : animal.AgeYears >= 2.5f
                            ? AnimalActivity.KeepingWatch
                            : FollowMotherActivity(animal);
                duration = activity == AnimalActivity.Drinking
                    ? 65
                    : activity == AnimalActivity.KeepingWatch
                        ? 85
                        : 110;
            }

            animal.Activity = (int)activity;
            animal.ActivityUntilTick =
                currentTick +
                duration +
                StableOffset(animal.AnimalId, 29);
        }

        private AnimalActivity FollowMotherActivity(
            AnimalLifeSaveState animal)
        {
            AnimalLifeSaveState mother = FindLiving(animal.MotherId);
            if (mother == null)
            {
                return AnimalActivity.Grazing;
            }

            AnimalActivity motherActivity = Enum.IsDefined(
                    typeof(AnimalActivity),
                    mother.Activity)
                ? (AnimalActivity)mother.Activity
                : AnimalActivity.Grazing;
            if (motherActivity == AnimalActivity.SeekingCare ||
                motherActivity == AnimalActivity.KeepingWatch)
            {
                return AnimalActivity.Resting;
            }

            return motherActivity;
        }

        private AnimalLifeSaveState FindLiving(string animalId)
        {
            AnimalLifeSaveState animal = Find(animalId);
            return animal != null && animal.Alive ? animal : null;
        }

        private static int StableOffset(
            string value,
            int modulus,
            long salt = 0)
        {
            unchecked
            {
                uint hash = 2166136261u;
                string safe = value ?? string.Empty;
                for (int i = 0; i < safe.Length; i++)
                {
                    hash ^= safe[i];
                    hash *= 16777619u;
                }

                hash ^= (uint)salt;
                hash *= 16777619u;
                return (int)(hash % (uint)Mathf.Max(1, modulus));
            }
        }

        public AnimalLivesSnapshot CreateSnapshot(long currentTick)
        {
            List<AnimalLifeSnapshot> animals =
                new List<AnimalLifeSnapshot>(_animals.Count);
            for (int i = 0; i < _animals.Count; i++)
            {
                animals.Add(new AnimalLifeSnapshot(_animals[i]));
            }

            List<AnimalLifeHistorySnapshot> history =
                new List<AnimalLifeHistorySnapshot>(_history.Count);
            for (int i = 0; i < _history.Count; i++)
            {
                history.Add(new AnimalLifeHistorySnapshot(_history[i]));
            }

            return new AnimalLivesSnapshot(
                _initialized,
                _carePlan,
                animals,
                history,
                _births,
                _deaths,
                _lastHabitatHealth,
                _lastPollution,
                _lastDisturbance,
                currentTick);
        }

        public AnimalLivesSaveState Capture()
        {
            AnimalLivesSaveState state = new AnimalLivesSaveState
            {
                Initialized = _initialized,
                CarePlan = (int)_carePlan,
                NextAnimalSequence = _nextAnimalSequence,
                Births = _births,
                Deaths = _deaths,
                LastPulseTick = _lastPulseTick
            };
            for (int i = 0; i < _animals.Count; i++)
            {
                state.Animals.Add(_animals[i].Clone());
            }

            for (int i = 0; i < _history.Count; i++)
            {
                state.History.Add(_history[i].Clone());
            }

            return state;
        }

        public void Restore(
            AnimalLivesSaveState state,
            FirstMeadowSnapshot firstMeadow,
            long currentTick)
        {
            _animals.Clear();
            _history.Clear();
            if (state == null || !state.Initialized)
            {
                _initialized = false;
                _carePlan = HerdCarePlan.SharedRange;
                _nextAnimalSequence = 1;
                _births = 0;
                _deaths = 0;
                _lastPulseTick = currentTick;
                EnsureFounders(firstMeadow.HerdMemberCount, currentTick);
                return;
            }

            _initialized = true;
            _carePlan = Enum.IsDefined(typeof(HerdCarePlan), state.CarePlan)
                ? (HerdCarePlan)state.CarePlan
                : HerdCarePlan.SharedRange;
            _nextAnimalSequence = Mathf.Max(1, state.NextAnimalSequence);
            _births = Mathf.Max(0, state.Births);
            _deaths = Mathf.Max(0, state.Deaths);
            _lastPulseTick = Math.Max(0, state.LastPulseTick);
            state.Animals ??= new List<AnimalLifeSaveState>();
            state.History ??= new List<AnimalLifeEventSaveState>();
            for (int i = 0; i < state.Animals.Count; i++)
            {
                AnimalLifeSaveState animal = state.Animals[i].Clone();
                NormalizeBehaviorState(animal, currentTick);
                _animals.Add(animal);
            }

            int historyStart = Mathf.Max(0, state.History.Count - HistoryLimit);
            for (int i = historyStart; i < state.History.Count; i++)
            {
                _history.Add(state.History[i].Clone());
            }

            EnsureFounders(firstMeadow.HerdMemberCount, currentTick);
        }

        public static bool TryValidate(
            AnimalLivesSaveState state,
            out string error)
        {
            if (state == null)
            {
                error = "Animal lives state is missing.";
                return false;
            }

            if (!Enum.IsDefined(typeof(HerdCarePlan), state.CarePlan))
            {
                error = "Animal lives has an unknown herd care plan.";
                return false;
            }

            state.Animals ??= new List<AnimalLifeSaveState>();
            state.History ??= new List<AnimalLifeEventSaveState>();
            HashSet<string> ids =
                new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < state.Animals.Count; i++)
            {
                AnimalLifeSaveState animal = state.Animals[i];
                if (animal == null ||
                    string.IsNullOrWhiteSpace(animal.AnimalId) ||
                    !ids.Add(animal.AnimalId))
                {
                    error = $"Animal record {i} is missing or has a duplicate id.";
                    return false;
                }

                if (string.IsNullOrWhiteSpace(animal.GivenName) ||
                    !Enum.IsDefined(typeof(WildlifeSpecies), animal.Species) ||
                    !Enum.IsDefined(typeof(AnimalSex), animal.Sex) ||
                    !IsFinite(animal.AgeYears) ||
                    !IsFinite(animal.Health) ||
                    !IsFinite(animal.Familiarity) ||
                    !IsFinite(animal.ForageNeed) ||
                    !IsFinite(animal.RestNeed) ||
                    animal.AgeYears < 0f ||
                    animal.Health < 0f ||
                    animal.Health > 100f ||
                    animal.Familiarity < 0f ||
                    animal.Familiarity > 100f ||
                    animal.ForageNeed < 0f ||
                    animal.ForageNeed > 100f ||
                    animal.RestNeed < 0f ||
                    animal.RestNeed > 100f ||
                    !Enum.IsDefined(
                        typeof(AnimalActivity),
                        animal.Activity) ||
                    animal.ActivityUntilTick < 0 ||
                    animal.LastBehaviorTick < 0)
                {
                    error = $"Animal record '{animal.AnimalId}' is invalid.";
                    return false;
                }

                if (string.Equals(
                        animal.AnimalId,
                        animal.MotherId,
                        StringComparison.Ordinal) ||
                    string.Equals(
                        animal.AnimalId,
                        animal.FatherId,
                        StringComparison.Ordinal))
                {
                    error = $"Animal record '{animal.AnimalId}' names itself as a parent.";
                    return false;
                }

                if (animal.Pregnant &&
                    ((AnimalSex)animal.Sex != AnimalSex.Female ||
                     string.IsNullOrWhiteSpace(animal.MateId) ||
                     animal.DueTick <= 0))
                {
                    error = $"Animal record '{animal.AnimalId}' has an invalid family watch.";
                    return false;
                }
            }

            for (int i = 0; i < state.Animals.Count; i++)
            {
                AnimalLifeSaveState animal = state.Animals[i];
                if ((!string.IsNullOrEmpty(animal.MotherId) &&
                     !ids.Contains(animal.MotherId)) ||
                    (!string.IsNullOrEmpty(animal.FatherId) &&
                     !ids.Contains(animal.FatherId)) ||
                    (!string.IsNullOrEmpty(animal.MateId) &&
                     !ids.Contains(animal.MateId)))
                {
                    error =
                        $"Animal record '{animal.AnimalId}' points outside the saved herd.";
                    return false;
                }
            }

            error = string.Empty;
            return true;
        }

        public static string CarePlanName(HerdCarePlan plan)
        {
            switch (plan)
            {
                case HerdCarePlan.TrailsideViewing:
                    return "Trailside Viewing";
                case HerdCarePlan.QuietFamilyGround:
                    return "Quiet Family Ground";
                default:
                    return "Shared Range";
            }
        }

        public static string CarePlanTradeoff(HerdCarePlan plan)
        {
            switch (plan)
            {
                case HerdCarePlan.TrailsideViewing:
                    return "+12% visitor income, but close company slowly wears on the herd.";
                case HerdCarePlan.QuietFamilyGround:
                    return "Young animals recover faster and family watches can begin, while visitor income falls 12%.";
                default:
                    return "Balanced access and condition, with no special advantage.";
            }
        }

        public static string StageName(AnimalLifeStage stage)
        {
            switch (stage)
            {
                case AnimalLifeStage.Calf:
                    return "Calf";
                case AnimalLifeStage.Yearling:
                    return "Yearling";
                case AnimalLifeStage.Elder:
                    return "Elder";
                default:
                    return "Adult";
            }
        }

        public static string HealthName(float health)
        {
            if (health >= 85f)
            {
                return "Thriving";
            }

            if (health >= 70f)
            {
                return "Strong";
            }

            if (health >= 55f)
            {
                return "Watch";
            }

            if (health >= 30f)
            {
                return "Ailing";
            }

            return "Critical";
        }

        public static string ActivityName(AnimalActivity activity)
        {
            switch (activity)
            {
                case AnimalActivity.Traveling:
                    return "Crossing the range";
                case AnimalActivity.Resting:
                    return "Resting";
                case AnimalActivity.Drinking:
                    return "At water";
                case AnimalActivity.Nursing:
                    return "Nursing";
                case AnimalActivity.KeepingWatch:
                    return "Keeping watch";
                case AnimalActivity.SeekingCare:
                    return "Conserving strength";
                default:
                    return "Grazing";
            }
        }

        public static string ActivityDescription(
            AnimalLifeSnapshot animal,
            AnimalLivesSnapshot herd)
        {
            switch (animal.Activity)
            {
                case AnimalActivity.Traveling:
                    return string.IsNullOrWhiteSpace(
                            animal.DestinationName)
                        ? "Moving with the Cottonwood Herd toward quieter ground."
                        : $"Moving with the Cottonwood Herd toward {animal.DestinationName}.";
                case AnimalActivity.Resting:
                    return animal.IsYoung
                        ? $"Resting close to {herd.NameFor(animal.MotherId)}."
                        : "Resting while the herd gathers nearby.";
                case AnimalActivity.Drinking:
                    return $"Taking water on {animal.CurrentPlace}.";
                case AnimalActivity.Nursing:
                    return $"Staying close beneath {herd.NameFor(animal.MotherId)}.";
                case AnimalActivity.KeepingWatch:
                    return "Holding the windward edge while the family feeds.";
                case AnimalActivity.SeekingCare:
                    return "Moving slowly and saving strength. A ranger checkup may help.";
                default:
                    return animal.IsYoung
                        ? $"Grazing beside {herd.NameFor(animal.MotherId)}."
                        : $"Grazing on {animal.CurrentPlace}.";
            }
        }

        private static void NormalizeBehaviorState(
            AnimalLifeSaveState animal,
            long currentTick)
        {
            if (!Enum.IsDefined(typeof(AnimalActivity), animal.Activity))
            {
                animal.Activity = (int)AnimalActivity.Grazing;
            }

            animal.ActivityUntilTick = Math.Max(
                currentTick,
                animal.ActivityUntilTick);
            animal.LastBehaviorTick = Math.Max(
                0,
                animal.LastBehaviorTick);
            animal.ForageNeed = Mathf.Clamp(
                animal.ForageNeed,
                0f,
                100f);
            animal.RestNeed = Mathf.Clamp(
                animal.RestNeed,
                0f,
                100f);
            if (!animal.HasRange &&
                string.IsNullOrWhiteSpace(animal.RangeName))
            {
                animal.RangeName = "Buffalo Plains";
            }

            animal.RangeName ??= string.Empty;
            animal.DestinationName ??= string.Empty;
        }

        private bool EnsureFounders(int herdMemberCount, long currentTick)
        {
            if (herdMemberCount < 2)
            {
                return false;
            }

            bool began = false;
            if (!_initialized)
            {
                _initialized = true;
                _lastPulseTick = currentTick;
                began = true;
            }

            AddFounder(
                "cottonwood-juniper",
                "Juniper",
                AnimalSex.Female,
                8.5f,
                88f,
                94f,
                string.Empty,
                string.Empty,
                "First reintroduced bison. Juniper tested Buffalo Plains before any other animal trusted the recovering ground.",
                currentTick);
            AddFounder(
                "cottonwood-sage",
                "Sage",
                AnimalSex.Male,
                7f,
                84f,
                62f,
                string.Empty,
                string.Empty,
                "Sage followed Juniper onto the meadow and keeps to the windward edge of the herd.",
                currentTick);
            if (herdMemberCount >= 5)
            {
                AddFounder(
                    "cottonwood-willow",
                    "Willow",
                    AnimalSex.Female,
                    5.5f,
                    82f,
                    58f,
                    string.Empty,
                    string.Empty,
                    "Willow came from a separate recovery herd and is the calmest cow near ranger crews.",
                    currentTick);
                AddFounder(
                    "cottonwood-flint",
                    "Flint",
                    AnimalSex.Male,
                    1.4f,
                    91f,
                    47f,
                    "cottonwood-juniper",
                    "cottonwood-sage",
                    "Flint learned the spring path at Juniper's shoulder.",
                    currentTick);
                AddFounder(
                    "cottonwood-pebble",
                    "Pebble",
                    AnimalSex.Female,
                    0.55f,
                    93f,
                    54f,
                    "cottonwood-juniper",
                    "cottonwood-sage",
                    "Pebble was the youngest bison to cross onto restored Buffalo Plains.",
                    currentTick);
            }

            if (began)
            {
                Record(
                    AnimalLifeEventKind.HerdReturned,
                    currentTick,
                    "cottonwood-juniper",
                    "Juniper and the Cottonwood Herd now have a living record. Every recovery, calf, and loss will remain part of the park's history.");
            }

            return began;
        }

        private void AddFounder(
            string id,
            string name,
            AnimalSex sex,
            float age,
            float health,
            float familiarity,
            string motherId,
            string fatherId,
            string story,
            long currentTick)
        {
            if (Find(id) != null)
            {
                return;
            }

            _animals.Add(new AnimalLifeSaveState
            {
                AnimalId = id,
                GivenName = name,
                Species = (int)WildlifeSpecies.Bison,
                Sex = (int)sex,
                MotherId = motherId,
                FatherId = fatherId,
                Generation = string.IsNullOrEmpty(motherId) ? 0 : 1,
                AgeYears = age,
                Health = health,
                Familiarity = familiarity,
                Alive = true,
                LastLifeEvent = story,
                LastLifeEventTick = currentTick,
                Activity = (int)AnimalActivity.Grazing,
                ActivityUntilTick =
                    currentTick + 90 + StableOffset(id, 41),
                LastBehaviorTick = currentTick,
                ForageNeed = 28f + StableOffset(id, 18),
                RestNeed = 12f + StableOffset(id, 16),
                RangeName = "Buffalo Plains"
            });
        }

        private AnimalLifeSaveState CreateCalf(
            AnimalLifeSaveState mother,
            long currentTick)
        {
            AnimalLifeSaveState father = Find(mother.MateId);
            int sequence = _nextAnimalSequence++;
            string name = CalfNames[(sequence - 1) % CalfNames.Length];
            if (sequence > CalfNames.Length)
            {
                name += $" {1 + (sequence - 1) / CalfNames.Length}";
            }

            return new AnimalLifeSaveState
            {
                AnimalId = $"cottonwood-born-{sequence:000}",
                GivenName = name,
                Species = (int)WildlifeSpecies.Bison,
                Sex = sequence % 2 == 0
                    ? (int)AnimalSex.Male
                    : (int)AnimalSex.Female,
                MotherId = mother.AnimalId,
                FatherId = father == null ? string.Empty : father.AnimalId,
                Generation = Mathf.Max(
                    mother.Generation,
                    father == null ? 0 : father.Generation) + 1,
                AgeYears = 0f,
                Health = Mathf.Clamp(
                    78f +
                    (_lastHabitatHealth - 55f) * 0.22f -
                    _lastPollution * 0.15f,
                    58f,
                    96f),
                Familiarity = 20f,
                Alive = true,
                LastLifeEventTick = currentTick,
                Activity = (int)AnimalActivity.Nursing,
                ActivityUntilTick = currentTick + 90,
                LastBehaviorTick = currentTick,
                ForageNeed = 18f,
                RestNeed = 24f,
                HasRange = mother.HasRange,
                RangeQ = mother.RangeQ,
                RangeR = mother.RangeR,
                RangeName = mother.RangeName,
                HasRangeDestination = mother.HasRangeDestination,
                DestinationQ = mother.DestinationQ,
                DestinationR = mother.DestinationR,
                DestinationName = mother.DestinationName
            };
        }

        private bool AreCloseKin(
            AnimalLifeSaveState first,
            AnimalLifeSaveState second)
        {
            if (first == null || second == null)
            {
                return false;
            }

            if (string.Equals(
                    first.AnimalId,
                    second.AnimalId,
                    StringComparison.Ordinal))
            {
                return true;
            }

            if (IsParentOf(first, second) || IsParentOf(second, first))
            {
                return true;
            }

            return SharesKnownParent(first, second);
        }

        private static bool IsParentOf(
            AnimalLifeSaveState possibleParent,
            AnimalLifeSaveState animal)
        {
            return string.Equals(
                       possibleParent.AnimalId,
                       animal.MotherId,
                       StringComparison.Ordinal) ||
                   string.Equals(
                       possibleParent.AnimalId,
                       animal.FatherId,
                       StringComparison.Ordinal);
        }

        private static bool SharesKnownParent(
            AnimalLifeSaveState first,
            AnimalLifeSaveState second)
        {
            return
                (!string.IsNullOrEmpty(first.MotherId) &&
                 (string.Equals(
                      first.MotherId,
                      second.MotherId,
                      StringComparison.Ordinal) ||
                  string.Equals(
                      first.MotherId,
                      second.FatherId,
                      StringComparison.Ordinal))) ||
                (!string.IsNullOrEmpty(first.FatherId) &&
                 (string.Equals(
                      first.FatherId,
                      second.MotherId,
                      StringComparison.Ordinal) ||
                  string.Equals(
                      first.FatherId,
                      second.FatherId,
                      StringComparison.Ordinal)));
        }

        private AnimalLifeSaveState Find(string animalId)
        {
            for (int i = 0; i < _animals.Count; i++)
            {
                if (string.Equals(
                        _animals[i].AnimalId,
                        animalId,
                        StringComparison.Ordinal))
                {
                    return _animals[i];
                }
            }

            return null;
        }

        private string NameFor(string animalId)
        {
            AnimalLifeSaveState animal = Find(animalId);
            return animal == null ? "an unknown bull" : animal.GivenName;
        }

        private void SetLastEvent(
            AnimalLifeSaveState animal,
            string message,
            long tick)
        {
            animal.LastLifeEvent = message;
            animal.LastLifeEventTick = tick;
        }

        private void Record(
            AnimalLifeEventKind kind,
            long tick,
            string animalId,
            string message)
        {
            _history.Add(new AnimalLifeEventSaveState
            {
                Kind = (int)kind,
                Tick = tick,
                AnimalId = animalId ?? string.Empty,
                Message = message ?? string.Empty
            });
            while (_history.Count > HistoryLimit)
            {
                _history.RemoveAt(0);
            }
        }

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }
    }
}

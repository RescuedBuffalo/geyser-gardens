using System;
using System.Collections.Generic;
using UnityEngine;

namespace GeyserGardens.Core
{
    public enum DistrictOperatingMode
    {
        Balanced = 0,
        RunHot = 1,
        Conservation = 2
    }

    public enum GeothermalAutomationPriority
    {
        Manual = 0,
        Safety = 1,
        Tourism = 2,
        Conservation = 3
    }

    public enum DistrictCrewTaskKind
    {
        None = 0,
        Inspection = 1,
        PreventiveMaintenance = 2
    }

    public enum GeothermalRiskBand
    {
        Stable = 0,
        Watch = 1,
        High = 2,
        Critical = 3
    }

    [Serializable]
    public sealed class GeothermalDistrictSaveState
    {
        public string ParcelId;
        public int OperatingMode;
        public float Condition = 100f;
        public float Instability = 12f;
        public long InspectionValidUntilTick;
        public long ReliefReadyAtTick;
    }

    [Serializable]
    public sealed class LivingGeothermalSaveState
    {
        public int StateVersion = 1;
        public bool Initialized;
        public int OperatingDebt;
        public int AutomationPriority;
        public int CrewTask;
        public string CrewParcelId;
        public long CrewCompletesAtTick;
        public long NextOperatingCostTick;
        public long NextAutomationTick;
        public int TutorialFlags;
        public List<GeothermalDistrictSaveState> Districts =
            new List<GeothermalDistrictSaveState>();
    }

    public readonly struct GeothermalDistrictSnapshot
    {
        public GeothermalDistrictSnapshot(
            string parcelId,
            string displayName,
            DistrictOperatingMode operatingMode,
            float temperature,
            float output,
            float condition,
            float instability,
            GeothermalRiskBand riskBand,
            float pressurePerSecond,
            int powerCapacityAdjustment,
            float tourismMultiplier,
            float conditionTrendPerSecond,
            float instabilityTrendPerSecond,
            float forecastCondition,
            float forecastInstability,
            float forecastPressureDelta,
            bool isInspectionCurrent,
            float inspectionSecondsRemaining,
            float reliefCooldownSeconds,
            int structureCount)
        {
            ParcelId = parcelId ?? string.Empty;
            DisplayName = displayName ?? string.Empty;
            OperatingMode = operatingMode;
            Temperature = temperature;
            Output = output;
            Condition = condition;
            Instability = instability;
            RiskBand = riskBand;
            PressurePerSecond = pressurePerSecond;
            PowerCapacityAdjustment = powerCapacityAdjustment;
            TourismMultiplier = tourismMultiplier;
            ConditionTrendPerSecond = conditionTrendPerSecond;
            InstabilityTrendPerSecond = instabilityTrendPerSecond;
            ForecastCondition = forecastCondition;
            ForecastInstability = forecastInstability;
            ForecastPressureDelta = forecastPressureDelta;
            IsInspectionCurrent = isInspectionCurrent;
            InspectionSecondsRemaining = inspectionSecondsRemaining;
            ReliefCooldownSeconds = reliefCooldownSeconds;
            StructureCount = structureCount;
        }

        public string ParcelId { get; }
        public string DisplayName { get; }
        public DistrictOperatingMode OperatingMode { get; }
        public float Temperature { get; }
        public float Output { get; }
        public float Condition { get; }
        public float Instability { get; }
        public GeothermalRiskBand RiskBand { get; }
        public float PressurePerSecond { get; }
        public int PowerCapacityAdjustment { get; }
        public float TourismMultiplier { get; }
        public float ConditionTrendPerSecond { get; }
        public float InstabilityTrendPerSecond { get; }
        public float ForecastCondition { get; }
        public float ForecastInstability { get; }
        public float ForecastPressureDelta { get; }
        public bool IsInspectionCurrent { get; }
        public float InspectionSecondsRemaining { get; }
        public float ReliefCooldownSeconds { get; }
        public int StructureCount { get; }
    }

    public readonly struct LivingGeothermalSnapshot
    {
        public LivingGeothermalSnapshot(
            bool isAvailable,
            IReadOnlyList<GeothermalDistrictSnapshot> districts,
            GeothermalAutomationPriority automationPriority,
            int operatingDebt,
            float nextOperatingCostSeconds,
            int nextOperatingCost,
            DistrictCrewTaskKind crewTask,
            string crewParcelId,
            float crewSecondsRemaining,
            int additionalPowerDemand,
            int powerCapacityAdjustment,
            float sourcePressureAdjustmentPerSecond,
            float tourismMultiplier,
            int tutorialFlags)
        {
            IsAvailable = isAvailable;
            Districts = districts ?? Array.Empty<GeothermalDistrictSnapshot>();
            AutomationPriority = automationPriority;
            OperatingDebt = operatingDebt;
            NextOperatingCostSeconds = Mathf.Max(0f, nextOperatingCostSeconds);
            NextOperatingCost = Mathf.Max(0, nextOperatingCost);
            CrewTask = crewTask;
            CrewParcelId = crewParcelId ?? string.Empty;
            CrewSecondsRemaining = Mathf.Max(0f, crewSecondsRemaining);
            AdditionalPowerDemand = Mathf.Max(0, additionalPowerDemand);
            PowerCapacityAdjustment = powerCapacityAdjustment;
            SourcePressureAdjustmentPerSecond =
                sourcePressureAdjustmentPerSecond;
            TourismMultiplier = Mathf.Max(0f, tourismMultiplier);
            TutorialFlags = tutorialFlags;
        }

        public bool IsAvailable { get; }
        public IReadOnlyList<GeothermalDistrictSnapshot> Districts { get; }
        public GeothermalAutomationPriority AutomationPriority { get; }
        public int OperatingDebt { get; }
        public float NextOperatingCostSeconds { get; }
        public int NextOperatingCost { get; }
        public DistrictCrewTaskKind CrewTask { get; }
        public string CrewParcelId { get; }
        public float CrewSecondsRemaining { get; }
        public int AdditionalPowerDemand { get; }
        public int PowerCapacityAdjustment { get; }
        public float SourcePressureAdjustmentPerSecond { get; }
        public float TourismMultiplier { get; }
        public int TutorialFlags { get; }
        public bool HasChosenMode =>
            (TutorialFlags & LivingGeothermalSystem.ChoseModeFlag) != 0;
        public bool HasCompletedInspection =>
            (TutorialFlags & LivingGeothermalSystem.CompletedInspectionFlag) != 0;
        public bool HasRespondedToRisk =>
            (TutorialFlags & LivingGeothermalSystem.RespondedToRiskFlag) != 0;
        public bool HasChosenAutomation =>
            (TutorialFlags & LivingGeothermalSystem.ChoseAutomationFlag) != 0;
        public bool HasSustainedOperations =>
            (TutorialFlags & LivingGeothermalSystem.SustainedOperationsFlag) != 0;
        public bool IsTutorialComplete =>
            HasChosenMode &&
            HasCompletedInspection &&
            HasRespondedToRisk &&
            HasChosenAutomation &&
            HasSustainedOperations;

        public GeothermalDistrictSnapshot District(string parcelId)
        {
            for (int i = 0; i < Districts.Count; i++)
            {
                if (string.Equals(
                        Districts[i].ParcelId,
                        parcelId,
                        StringComparison.Ordinal))
                {
                    return Districts[i];
                }
            }

            return default;
        }
    }

    public readonly struct LivingGeothermalTickResult
    {
        public LivingGeothermalTickResult(
            bool began,
            bool crewCompleted,
            string crewMessage,
            bool operatingCostFailed,
            string operatingCostMessage,
            bool automationChanged,
            string automationMessage)
        {
            Began = began;
            CrewCompleted = crewCompleted;
            CrewMessage = crewMessage ?? string.Empty;
            OperatingCostFailed = operatingCostFailed;
            OperatingCostMessage = operatingCostMessage ?? string.Empty;
            AutomationChanged = automationChanged;
            AutomationMessage = automationMessage ?? string.Empty;
        }

        public bool Began { get; }
        public bool CrewCompleted { get; }
        public string CrewMessage { get; }
        public bool OperatingCostFailed { get; }
        public string OperatingCostMessage { get; }
        public bool AutomationChanged { get; }
        public string AutomationMessage { get; }
    }

    public sealed class LivingGeothermalSystem
    {
        public const int ChoseModeFlag = 1 << 0;
        public const int CompletedInspectionFlag = 1 << 1;
        public const int RespondedToRiskFlag = 1 << 2;
        public const int ChoseAutomationFlag = 1 << 3;
        public const int SustainedOperationsFlag = 1 << 4;

        private static readonly string[] DistrictIds =
        {
            ParkContentIds.VisitorRidgeParcel,
            ParkContentIds.QuietMeadowParcel
        };

        private readonly ParkMapState _map;
        private readonly ParkEconomy _economy;
        private readonly SteamNetworkModel _network;
        private readonly List<GeothermalDistrictSaveState> _districts =
            new List<GeothermalDistrictSaveState>();

        private bool _initialized;
        private int _operatingDebt;
        private GeothermalAutomationPriority _automationPriority;
        private DistrictCrewTaskKind _crewTask;
        private string _crewParcelId = string.Empty;
        private long _crewCompletesAtTick;
        private long _nextOperatingCostTick;
        private long _nextAutomationTick;
        private int _tutorialFlags;

        public LivingGeothermalSystem(
            ParkMapState map,
            ParkEconomy economy,
            SteamNetworkModel network)
        {
            _map = map ?? throw new ArgumentNullException(nameof(map));
            _economy = economy ?? throw new ArgumentNullException(nameof(economy));
            _network = network ?? throw new ArgumentNullException(nameof(network));
        }

        public bool IsAvailable => _initialized;
        public bool IsCrewBusy => _crewTask != DistrictCrewTaskKind.None;
        public int AdditionalPowerDemand =>
            _initialized &&
            _automationPriority != GeothermalAutomationPriority.Manual
                ? ParkTuning.GeothermalAutomationPowerDemand
                : 0;
        public float SourcePressureAdjustmentPerSecond
        {
            get
            {
                if (!_initialized)
                {
                    return 0f;
                }

                float total = 0f;
                for (int i = 0; i < _districts.Count; i++)
                {
                    total += PressureAdjustment(ModeOf(_districts[i]));
                }

                return total;
            }
        }
        public int PowerCapacityAdjustment
        {
            get
            {
                if (!_initialized)
                {
                    return 0;
                }

                int total = 0;
                for (int i = 0; i < _districts.Count; i++)
                {
                    GeothermalDistrictSaveState district = _districts[i];
                    int hubs = _network.CountInParcel(
                        BuildKind.PowerHub,
                        _map.Definition,
                        district.ParcelId,
                        connectedOnly: true,
                        functionalOnly: true);
                    if (hubs == 0)
                    {
                        continue;
                    }

                    switch (ModeOf(district))
                    {
                        case DistrictOperatingMode.RunHot:
                            total += 1;
                            break;
                        case DistrictOperatingMode.Conservation:
                            total -= 1;
                            break;
                    }
                }

                return total;
            }
        }
        public float TourismMultiplier
        {
            get
            {
                if (!_initialized)
                {
                    return 1f;
                }

                float result = 1f;
                for (int i = 0; i < _districts.Count; i++)
                {
                    GeothermalDistrictSaveState district = _districts[i];
                    if (_map.GetSnapshot(district.ParcelId).AccessPolicy !=
                        ParcelAccessPolicy.Open)
                    {
                        continue;
                    }

                    result += TourismAdjustment(ModeOf(district));
                }

                return Mathf.Clamp(result, 0.65f, 1.35f);
            }
        }

        public void Begin(long currentTick)
        {
            if (_initialized)
            {
                return;
            }

            _initialized = true;
            _districts.Clear();
            for (int i = 0; i < DistrictIds.Length; i++)
            {
                _districts.Add(new GeothermalDistrictSaveState
                {
                    ParcelId = DistrictIds[i],
                    OperatingMode = (int)DistrictOperatingMode.Balanced,
                    Condition = 100f,
                    Instability = 12f
                });
            }

            _nextOperatingCostTick =
                currentTick + ParkTuning.GeothermalOperatingCostIntervalTicks;
            _nextAutomationTick =
                currentTick + ParkTuning.GeothermalAutomationIntervalTicks;
        }

        public LivingGeothermalTickResult Tick(
            float deltaTime,
            long currentTick,
            bool firstReopeningComplete)
        {
            bool began = false;
            if (!_initialized && firstReopeningComplete)
            {
                Begin(currentTick);
                began = true;
            }

            if (!_initialized || deltaTime <= 0f)
            {
                return new LivingGeothermalTickResult(
                    began,
                    false,
                    string.Empty,
                    false,
                    string.Empty,
                    false,
                    string.Empty);
            }

            bool crewCompleted = CompleteCrewIfReady(
                currentTick,
                out string crewMessage);
            bool automationChanged = false;
            string automationMessage = string.Empty;
            if (_automationPriority != GeothermalAutomationPriority.Manual &&
                currentTick >= _nextAutomationTick)
            {
                automationChanged = ApplyAutomation(out automationMessage);
                _nextAutomationTick =
                    currentTick + ParkTuning.GeothermalAutomationIntervalTicks;
            }

            TickDistricts(deltaTime, currentTick);

            bool costFailed = false;
            string costMessage = string.Empty;
            if (currentTick >= _nextOperatingCostTick)
            {
                int cost = CurrentOperatingCost();
                if (!_economy.TrySpend(
                        new ParkResourceCost(cost),
                        EconomyReason.GeothermalOperations,
                        ParkContentIds.LivingGeothermalProgram,
                        out _))
                {
                    _operatingDebt += cost;
                    ForceConservation();
                    costFailed = true;
                    costMessage =
                        $"GEYSER UPKEEP MISSED: ${cost} is unpaid. " +
                        "Both sources have settled into Gentle Flow.";
                }
                else if (HasCompletedTeachingActions())
                {
                    _tutorialFlags |= SustainedOperationsFlag;
                }

                _nextOperatingCostTick =
                    currentTick + ParkTuning.GeothermalOperatingCostIntervalTicks;
            }

            return new LivingGeothermalTickResult(
                began,
                crewCompleted,
                crewMessage,
                costFailed,
                costMessage,
                automationChanged,
                automationMessage);
        }

        public bool TrySetMode(
            string parcelId,
            DistrictOperatingMode mode,
            long currentTick,
            out string reason)
        {
            if (!TryGetDistrict(parcelId, out GeothermalDistrictSaveState district))
            {
                reason = "Geyser Care is not available for that area.";
                return false;
            }

            if (!Enum.IsDefined(typeof(DistrictOperatingMode), mode))
            {
                reason = "Choose Run Bright, Steady Flow, or Gentle Flow.";
                return false;
            }

            if (_operatingDebt > 0 && mode != DistrictOperatingMode.Conservation)
            {
                reason = $"Pay the ${_operatingDebt} geyser upkeep before increasing the flow.";
                return false;
            }

            if (_automationPriority != GeothermalAutomationPriority.Manual)
            {
                reason = "Set the ranger care plan to Hands-On before changing a geyser yourself.";
                return false;
            }

            if (ModeOf(district) == mode)
            {
                reason = $"{DisplayName(parcelId)} is already set to {ModeDisplayName(mode)}.";
                return false;
            }

            district.OperatingMode = (int)mode;
            district.Instability = Mathf.Clamp(
                district.Instability +
                (mode == DistrictOperatingMode.RunHot ? 3f : 0f),
                0f,
                100f);
            _tutorialFlags |= ChoseModeFlag;
            reason = string.Empty;
            return true;
        }

        public bool TrySetAutomationPriority(
            GeothermalAutomationPriority priority,
            long currentTick,
            out string reason)
        {
            if (!_initialized)
            {
                reason = "Restore the first trail before leaving the rangers a care plan.";
                return false;
            }

            if (!Enum.IsDefined(typeof(GeothermalAutomationPriority), priority))
            {
                reason = "Choose Hands-On, Safety Watch, Visitor Welcome, or Habitat First.";
                return false;
            }

            if (_automationPriority == priority)
            {
                reason = $"The ranger care plan is already {AutomationDisplayName(priority)}.";
                return false;
            }

            _automationPriority = priority;
            _nextAutomationTick = currentTick;
            if (priority != GeothermalAutomationPriority.Manual)
            {
                _tutorialFlags |= ChoseAutomationFlag;
            }

            reason = string.Empty;
            return true;
        }

        public bool TryAssignCrew(
            DistrictCrewTaskKind task,
            string parcelId,
            long currentTick,
            out string reason)
        {
            if (!TryGetDistrict(parcelId, out GeothermalDistrictSaveState district) ||
                task == DistrictCrewTaskKind.None ||
                !Enum.IsDefined(typeof(DistrictCrewTaskKind), task))
            {
                reason = "Choose Field Inspection or Preventive Care at Visitor Ridge or Quiet Meadow.";
                return false;
            }

            if (IsCrewBusy)
            {
                reason =
                    $"The ranger crew is already working in {DisplayName(_crewParcelId)} " +
                    $"for {SecondsRemaining(_crewCompletesAtTick, currentTick):0}s.";
                return false;
            }

            if (task == DistrictCrewTaskKind.PreventiveMaintenance &&
                district.Condition >= 95f &&
                district.Instability <= 15f &&
                _map.GetSnapshot(parcelId).ScarSeverity == 0)
            {
                reason = $"{DisplayName(parcelId)} does not need preventive care yet.";
                return false;
            }

            ParkResourceCost cost = task == DistrictCrewTaskKind.Inspection
                ? new ParkResourceCost(ParkTuning.GeothermalInspectionCashCost)
                : new ParkResourceCost(
                    ParkTuning.GeothermalMaintenanceCashCost,
                    scrap: ParkTuning.GeothermalMaintenanceScrapCost);
            if (!_economy.TrySpend(
                    cost,
                    EconomyReason.GeothermalMaintenance,
                    $"{ParkContentIds.LivingGeothermalProgram}.crew.{task}",
                    out reason))
            {
                return false;
            }

            _crewTask = task;
            _crewParcelId = parcelId;
            _crewCompletesAtTick = currentTick +
                (task == DistrictCrewTaskKind.Inspection
                    ? ParkTuning.GeothermalInspectionDurationTicks
                    : ParkTuning.GeothermalMaintenanceDurationTicks);
            reason = string.Empty;
            return true;
        }

        public bool TryEmergencyRelief(
            string parcelId,
            long currentTick,
            out string reason)
        {
            if (!TryGetDistrict(parcelId, out GeothermalDistrictSaveState district))
            {
                reason = "Choose the Visitor Ridge or Quiet Meadow geyser.";
                return false;
            }

            if (currentTick < district.ReliefReadyAtTick)
            {
                reason =
                    $"Relief valve cooling down: " +
                    $"{SecondsRemaining(district.ReliefReadyAtTick, currentTick):0}s.";
                return false;
            }

            if (_network.Pressure < 15f)
            {
                reason = "Global pressure is already too low for emergency relief.";
                return false;
            }

            _network.AdjustPressure(-ParkTuning.GeothermalReliefPressure);
            _map.ApplyMetricDelta(parcelId, -6f, -5f, 10f);
            district.Condition = Mathf.Max(0f, district.Condition - 5f);
            district.Instability = Mathf.Max(0f, district.Instability - 14f);
            district.ReliefReadyAtTick =
                currentTick + ParkTuning.GeothermalReliefCooldownTicks;
            _network.ApplyConditionDelta(
                _map.Definition,
                parcelId,
                -5f);
            _tutorialFlags |= RespondedToRiskFlag;
            reason = string.Empty;
            return true;
        }

        public bool TryPayOperatingDebt(out string reason)
        {
            if (!_initialized || _operatingDebt <= 0)
            {
                reason = "All geyser upkeep is already paid.";
                return false;
            }

            int debt = _operatingDebt;
            if (!_economy.TrySpend(
                    new ParkResourceCost(debt),
                    EconomyReason.GeothermalDebtRecovery,
                    $"{ParkContentIds.LivingGeothermalProgram}.debt",
                    out reason))
            {
                return false;
            }

            _operatingDebt = 0;
            reason = string.Empty;
            return true;
        }

        public LivingGeothermalSnapshot CreateSnapshot(long currentTick)
        {
            List<GeothermalDistrictSnapshot> districts =
                new List<GeothermalDistrictSnapshot>(_districts.Count);
            for (int i = 0; i < _districts.Count; i++)
            {
                GeothermalDistrictSaveState state = _districts[i];
                DistrictOperatingMode mode = ModeOf(state);
                float conditionTrend = -ConditionWearPerSecond(mode) *
                    WeatherWearMultiplier(currentTick);
                float instabilityTrend =
                    InstabilityTrendPerSecond(mode, currentTick);
                int structureCount = _network.CountStructuresInParcel(
                    _map.Definition,
                    state.ParcelId);
                int powerAdjustment = 0;
                if (_network.CountInParcel(
                        BuildKind.PowerHub,
                        _map.Definition,
                        state.ParcelId,
                        connectedOnly: true,
                        functionalOnly: true) > 0)
                {
                    powerAdjustment = mode == DistrictOperatingMode.RunHot
                        ? 1
                        : mode == DistrictOperatingMode.Conservation
                            ? -1
                            : 0;
                }

                float forecastSeconds = ParkTuning.GeothermalForecastSeconds;
                float forecastCondition = Mathf.Clamp(
                    state.Condition + conditionTrend * forecastSeconds,
                    0f,
                    100f);
                float forecastInstability = Mathf.Clamp(
                    state.Instability + instabilityTrend * forecastSeconds,
                    0f,
                    100f);
                districts.Add(new GeothermalDistrictSnapshot(
                    state.ParcelId,
                    DisplayName(state.ParcelId),
                    mode,
                    BaseTemperature(mode) + state.Instability * 0.08f,
                    BaseOutput(mode) * state.Condition / 100f,
                    state.Condition,
                    state.Instability,
                    RiskFor(state.Condition, state.Instability),
                    PressureAdjustment(mode),
                    powerAdjustment,
                    1f + TourismAdjustment(mode),
                    conditionTrend,
                    instabilityTrend,
                    forecastCondition,
                    forecastInstability,
                    PressureAdjustment(mode) * forecastSeconds,
                    currentTick < state.InspectionValidUntilTick,
                    SecondsRemaining(state.InspectionValidUntilTick, currentTick),
                    SecondsRemaining(state.ReliefReadyAtTick, currentTick),
                    structureCount));
            }

            return new LivingGeothermalSnapshot(
                _initialized,
                districts,
                _automationPriority,
                _operatingDebt,
                SecondsRemaining(_nextOperatingCostTick, currentTick),
                CurrentOperatingCost(),
                _crewTask,
                _crewParcelId,
                SecondsRemaining(_crewCompletesAtTick, currentTick),
                AdditionalPowerDemand,
                PowerCapacityAdjustment,
                SourcePressureAdjustmentPerSecond,
                TourismMultiplier,
                _tutorialFlags);
        }

        public LivingGeothermalSaveState Capture()
        {
            LivingGeothermalSaveState state = new LivingGeothermalSaveState
            {
                Initialized = _initialized,
                OperatingDebt = _operatingDebt,
                AutomationPriority = (int)_automationPriority,
                CrewTask = (int)_crewTask,
                CrewParcelId = _crewParcelId,
                CrewCompletesAtTick = _crewCompletesAtTick,
                NextOperatingCostTick = _nextOperatingCostTick,
                NextAutomationTick = _nextAutomationTick,
                TutorialFlags = _tutorialFlags
            };
            for (int i = 0; i < _districts.Count; i++)
            {
                GeothermalDistrictSaveState source = _districts[i];
                state.Districts.Add(new GeothermalDistrictSaveState
                {
                    ParcelId = source.ParcelId,
                    OperatingMode = source.OperatingMode,
                    Condition = source.Condition,
                    Instability = source.Instability,
                    InspectionValidUntilTick = source.InspectionValidUntilTick,
                    ReliefReadyAtTick = source.ReliefReadyAtTick
                });
            }

            return state;
        }

        public void Restore(
            LivingGeothermalSaveState state,
            bool firstReopeningComplete,
            long currentTick)
        {
            Reset();
            if (state == null || !state.Initialized)
            {
                if (firstReopeningComplete)
                {
                    Begin(currentTick);
                }

                return;
            }

            _initialized = true;
            _operatingDebt = Mathf.Max(0, state.OperatingDebt);
            _automationPriority = Enum.IsDefined(
                typeof(GeothermalAutomationPriority),
                state.AutomationPriority)
                ? (GeothermalAutomationPriority)state.AutomationPriority
                : GeothermalAutomationPriority.Manual;
            _crewTask = Enum.IsDefined(typeof(DistrictCrewTaskKind), state.CrewTask)
                ? (DistrictCrewTaskKind)state.CrewTask
                : DistrictCrewTaskKind.None;
            _crewParcelId = state.CrewParcelId ?? string.Empty;
            _crewCompletesAtTick = Math.Max(0, state.CrewCompletesAtTick);
            _nextOperatingCostTick = state.NextOperatingCostTick > currentTick
                ? state.NextOperatingCostTick
                : currentTick + ParkTuning.GeothermalOperatingCostIntervalTicks;
            _nextAutomationTick = state.NextAutomationTick > currentTick
                ? state.NextAutomationTick
                : currentTick + ParkTuning.GeothermalAutomationIntervalTicks;
            _tutorialFlags = Mathf.Max(0, state.TutorialFlags);

            for (int i = 0; i < DistrictIds.Length; i++)
            {
                GeothermalDistrictSaveState source =
                    FindSavedDistrict(state.Districts, DistrictIds[i]);
                _districts.Add(new GeothermalDistrictSaveState
                {
                    ParcelId = DistrictIds[i],
                    OperatingMode = source == null ||
                                    !Enum.IsDefined(
                                        typeof(DistrictOperatingMode),
                                        source.OperatingMode)
                        ? (int)DistrictOperatingMode.Balanced
                        : source.OperatingMode,
                    Condition = source == null
                        ? 100f
                        : Mathf.Clamp(source.Condition, 0f, 100f),
                    Instability = source == null
                        ? 12f
                        : Mathf.Clamp(source.Instability, 0f, 100f),
                    InspectionValidUntilTick = source == null
                        ? 0
                        : Math.Max(0, source.InspectionValidUntilTick),
                    ReliefReadyAtTick = source == null
                        ? 0
                        : Math.Max(0, source.ReliefReadyAtTick)
                });
            }

            if (_operatingDebt > 0)
            {
                ForceConservation();
            }
        }

        public static bool TryValidate(
            LivingGeothermalSaveState state,
            ParkMapDefinition map,
            out string error)
        {
            if (state == null || !state.Initialized)
            {
                error = string.Empty;
                return true;
            }

            if (state.OperatingDebt < 0 ||
                !Enum.IsDefined(
                    typeof(GeothermalAutomationPriority),
                    state.AutomationPriority) ||
                !Enum.IsDefined(typeof(DistrictCrewTaskKind), state.CrewTask))
            {
                error = "Living Geothermal state contains invalid operations data.";
                return false;
            }

            HashSet<string> ids = new HashSet<string>(StringComparer.Ordinal);
            if (state.Districts != null)
            {
                for (int i = 0; i < state.Districts.Count; i++)
                {
                    GeothermalDistrictSaveState district = state.Districts[i];
                    if (district == null ||
                        !map.TryGetParcel(district.ParcelId, out _) ||
                        !IsDistrictId(district.ParcelId) ||
                        !ids.Add(district.ParcelId) ||
                        !Enum.IsDefined(
                            typeof(DistrictOperatingMode),
                            district.OperatingMode) ||
                        !IsFinite(district.Condition) ||
                        !IsFinite(district.Instability))
                    {
                        error = $"Living Geothermal district entry {i} is invalid.";
                        return false;
                    }
                }
            }

            error = string.Empty;
            return true;
        }

        public static string ModeName(DistrictOperatingMode mode)
        {
            switch (mode)
            {
                case DistrictOperatingMode.RunHot:
                    return "Run Hot";
                case DistrictOperatingMode.Conservation:
                    return "Conservation";
                default:
                    return "Balanced";
            }
        }

        public static string AutomationName(GeothermalAutomationPriority priority)
        {
            switch (priority)
            {
                case GeothermalAutomationPriority.Safety:
                    return "Safety First";
                case GeothermalAutomationPriority.Tourism:
                    return "Tourism Yield";
                case GeothermalAutomationPriority.Conservation:
                    return "Conservation";
                default:
                    return "Manual";
            }
        }

        public static string ModeDisplayName(DistrictOperatingMode mode)
        {
            switch (mode)
            {
                case DistrictOperatingMode.RunHot:
                    return "Run Bright";
                case DistrictOperatingMode.Conservation:
                    return "Gentle Flow";
                default:
                    return "Steady Flow";
            }
        }

        public static string AutomationDisplayName(
            GeothermalAutomationPriority priority)
        {
            switch (priority)
            {
                case GeothermalAutomationPriority.Safety:
                    return "Safety Watch";
                case GeothermalAutomationPriority.Tourism:
                    return "Visitor Welcome";
                case GeothermalAutomationPriority.Conservation:
                    return "Habitat First";
                default:
                    return "Hands-On";
            }
        }

        public static string CrewTaskDisplayName(DistrictCrewTaskKind task)
        {
            return task == DistrictCrewTaskKind.PreventiveMaintenance
                ? "Preventive Care"
                : task == DistrictCrewTaskKind.Inspection
                    ? "Field Inspection"
                    : "Crew Ready";
        }

        public static string CrewTaskName(DistrictCrewTaskKind task)
        {
            return task == DistrictCrewTaskKind.PreventiveMaintenance
                ? "Preventive Maintenance"
                : task == DistrictCrewTaskKind.Inspection
                    ? "Inspection"
                    : "Idle";
        }

        private void TickDistricts(float deltaTime, long currentTick)
        {
            float weatherWear = WeatherWearMultiplier(currentTick);
            for (int i = 0; i < _districts.Count; i++)
            {
                GeothermalDistrictSaveState district = _districts[i];
                DistrictOperatingMode mode = ModeOf(district);
                float wear = ConditionWearPerSecond(mode) *
                    weatherWear *
                    deltaTime;
                district.Condition = Mathf.Max(0f, district.Condition - wear);
                district.Instability = Mathf.Clamp(
                    district.Instability +
                    InstabilityTrendPerSecond(mode, currentTick) * deltaTime,
                    0f,
                    100f);
                ApplyParcelOperatingDelta(district.ParcelId, mode, deltaTime);
                _network.ApplyConditionDelta(
                    _map.Definition,
                    district.ParcelId,
                    -wear);

                if (district.Condition < 50f || district.Instability >= 80f)
                {
                    _map.AddRepairBacklog(district.ParcelId);
                }
            }
        }

        private bool CompleteCrewIfReady(long currentTick, out string message)
        {
            message = string.Empty;
            if (_crewTask == DistrictCrewTaskKind.None ||
                currentTick < _crewCompletesAtTick ||
                !TryGetDistrict(
                    _crewParcelId,
                    out GeothermalDistrictSaveState district))
            {
                return false;
            }

            string districtName = DisplayName(_crewParcelId);
            if (_crewTask == DistrictCrewTaskKind.Inspection)
            {
                district.Instability = Mathf.Max(0f, district.Instability - 3f);
                district.InspectionValidUntilTick =
                    currentTick + ParkTuning.GeothermalInspectionValidityTicks;
                _tutorialFlags |= CompletedInspectionFlag;
                message =
                    $"{districtName} field inspection complete. The next 30 seconds can now be read clearly.";
            }
            else
            {
                district.Condition = Mathf.Min(100f, district.Condition + 35f);
                district.Instability = Mathf.Max(0f, district.Instability - 25f);
                _map.ApplyMetricDelta(_crewParcelId, 6f, 4f, -4f);
                _map.ClearRepairBacklog(_crewParcelId);
                _network.ApplyConditionDelta(
                    _map.Definition,
                    _crewParcelId,
                    35f);
                _tutorialFlags |= RespondedToRiskFlag;
                message =
                    $"{districtName} preventive care complete: equipment strengthened and waiting repairs cleared.";
            }

            _crewTask = DistrictCrewTaskKind.None;
            _crewParcelId = string.Empty;
            _crewCompletesAtTick = 0;
            return true;
        }

        private bool ApplyAutomation(out string message)
        {
            message = string.Empty;
            bool changed = false;
            for (int i = 0; i < _districts.Count; i++)
            {
                GeothermalDistrictSaveState district = _districts[i];
                DistrictOperatingMode desired = DesiredAutomatedMode(district);
                if (ModeOf(district) == desired)
                {
                    continue;
                }

                district.OperatingMode = (int)desired;
                changed = true;
            }

            if (changed)
            {
                message =
                    $"{AutomationDisplayName(_automationPriority)} care plan adjusted the geyser flows. " +
                    $"Reserved power: {ParkTuning.GeothermalAutomationPowerDemand}.";
            }

            return changed;
        }

        private DistrictOperatingMode DesiredAutomatedMode(
            GeothermalDistrictSaveState district)
        {
            if (_operatingDebt > 0)
            {
                return DistrictOperatingMode.Conservation;
            }

            switch (_automationPriority)
            {
                case GeothermalAutomationPriority.Safety:
                    return district.Condition <= 60f ||
                           district.Instability >= 60f
                        ? DistrictOperatingMode.Conservation
                        : DistrictOperatingMode.Balanced;
                case GeothermalAutomationPriority.Tourism:
                    if (district.Condition < 65f ||
                        district.Instability > 55f)
                    {
                        return DistrictOperatingMode.Conservation;
                    }

                    return _map.GetSnapshot(district.ParcelId).AccessPolicy ==
                           ParcelAccessPolicy.Open
                        ? DistrictOperatingMode.RunHot
                        : DistrictOperatingMode.Balanced;
                case GeothermalAutomationPriority.Conservation:
                    return string.Equals(
                        district.ParcelId,
                        ParkContentIds.QuietMeadowParcel,
                        StringComparison.Ordinal)
                        ? DistrictOperatingMode.Conservation
                        : DistrictOperatingMode.Balanced;
                default:
                    return ModeOf(district);
            }
        }

        private void ForceConservation()
        {
            for (int i = 0; i < _districts.Count; i++)
            {
                _districts[i].OperatingMode =
                    (int)DistrictOperatingMode.Conservation;
                _districts[i].Condition =
                    Mathf.Max(0f, _districts[i].Condition - 5f);
                _districts[i].Instability =
                    Mathf.Min(100f, _districts[i].Instability + 8f);
            }
        }

        private bool HasCompletedTeachingActions()
        {
            const int required =
                ChoseModeFlag |
                CompletedInspectionFlag |
                RespondedToRiskFlag |
                ChoseAutomationFlag;
            return (_tutorialFlags & required) == required;
        }

        private int CurrentOperatingCost()
        {
            if (!_initialized)
            {
                return 0;
            }

            int cost = AdditionalPowerDemand > 0
                ? ParkTuning.GeothermalAutomationCashCost
                : 0;
            for (int i = 0; i < _districts.Count; i++)
            {
                switch (ModeOf(_districts[i]))
                {
                    case DistrictOperatingMode.RunHot:
                        cost += ParkTuning.GeothermalRunHotCashCost;
                        break;
                    case DistrictOperatingMode.Conservation:
                        cost += ParkTuning.GeothermalConservationCashCost;
                        break;
                    default:
                        cost += ParkTuning.GeothermalBalancedCashCost;
                        break;
                }
            }

            return cost;
        }

        private static void ApplyParcelOperatingDelta(
            string parcelId,
            DistrictOperatingMode mode,
            float deltaTime,
            ParkMapState map = null)
        {
            if (map == null)
            {
                return;
            }

            switch (mode)
            {
                case DistrictOperatingMode.RunHot:
                    map.ApplyMetricDelta(
                        parcelId,
                        -0.008f * deltaTime,
                        -0.012f * deltaTime,
                        0.025f * deltaTime);
                    break;
                case DistrictOperatingMode.Conservation:
                    map.ApplyMetricDelta(
                        parcelId,
                        0.008f * deltaTime,
                        0.016f * deltaTime,
                        -0.020f * deltaTime);
                    break;
                default:
                    map.ApplyMetricDelta(
                        parcelId,
                        -0.002f * deltaTime,
                        -0.002f * deltaTime,
                        0.004f * deltaTime);
                    break;
            }
        }

        private void ApplyParcelOperatingDelta(
            string parcelId,
            DistrictOperatingMode mode,
            float deltaTime)
        {
            ApplyParcelOperatingDelta(parcelId, mode, deltaTime, _map);
        }

        private bool TryGetDistrict(
            string parcelId,
            out GeothermalDistrictSaveState district)
        {
            if (_initialized)
            {
                for (int i = 0; i < _districts.Count; i++)
                {
                    if (string.Equals(
                            _districts[i].ParcelId,
                            parcelId,
                            StringComparison.Ordinal))
                    {
                        district = _districts[i];
                        return true;
                    }
                }
            }

            district = null;
            return false;
        }

        private void Reset()
        {
            _initialized = false;
            _operatingDebt = 0;
            _automationPriority = GeothermalAutomationPriority.Manual;
            _crewTask = DistrictCrewTaskKind.None;
            _crewParcelId = string.Empty;
            _crewCompletesAtTick = 0;
            _nextOperatingCostTick = 0;
            _nextAutomationTick = 0;
            _tutorialFlags = 0;
            _districts.Clear();
        }

        private string DisplayName(string parcelId)
        {
            return _map.Definition.TryGetParcel(
                parcelId,
                out ParcelDefinition definition)
                ? definition.DisplayName
                : parcelId ?? string.Empty;
        }

        private static GeothermalDistrictSaveState FindSavedDistrict(
            IReadOnlyList<GeothermalDistrictSaveState> districts,
            string parcelId)
        {
            if (districts != null)
            {
                for (int i = 0; i < districts.Count; i++)
                {
                    if (districts[i] != null &&
                        string.Equals(
                            districts[i].ParcelId,
                            parcelId,
                            StringComparison.Ordinal))
                    {
                        return districts[i];
                    }
                }
            }

            return null;
        }

        private static bool IsDistrictId(string parcelId)
        {
            for (int i = 0; i < DistrictIds.Length; i++)
            {
                if (string.Equals(
                        DistrictIds[i],
                        parcelId,
                        StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        private static DistrictOperatingMode ModeOf(
            GeothermalDistrictSaveState district)
        {
            return Enum.IsDefined(
                typeof(DistrictOperatingMode),
                district.OperatingMode)
                ? (DistrictOperatingMode)district.OperatingMode
                : DistrictOperatingMode.Balanced;
        }

        private static float ConditionWearPerSecond(DistrictOperatingMode mode)
        {
            switch (mode)
            {
                case DistrictOperatingMode.RunHot:
                    return 0.12f;
                case DistrictOperatingMode.Conservation:
                    return 0.015f;
                default:
                    return 0.045f;
            }
        }

        private static float InstabilityTrendPerSecond(
            DistrictOperatingMode mode,
            long currentTick)
        {
            float weather = WeatherIndex(currentTick) == 1 ? 0.04f :
                WeatherIndex(currentTick) == 2 ? -0.025f : 0f;
            switch (mode)
            {
                case DistrictOperatingMode.RunHot:
                    return 0.10f + weather;
                case DistrictOperatingMode.Conservation:
                    return -0.08f + weather;
                default:
                    return 0.015f + weather;
            }
        }

        private static float WeatherWearMultiplier(long currentTick)
        {
            switch (WeatherIndex(currentTick))
            {
                case 1:
                    return 1.1f;
                case 2:
                    return 1.25f;
                case 3:
                    return 0.9f;
                default:
                    return 1f;
            }
        }

        private static int WeatherIndex(long currentTick)
        {
            long weatherTicks = Mathf.RoundToInt(80f / ParkTuning.SimulationStep);
            return (int)((currentTick / weatherTicks) % 4);
        }

        private static float PressureAdjustment(DistrictOperatingMode mode)
        {
            switch (mode)
            {
                case DistrictOperatingMode.RunHot:
                    return 0.9f;
                case DistrictOperatingMode.Conservation:
                    return -0.75f;
                default:
                    return 0f;
            }
        }

        private static float TourismAdjustment(DistrictOperatingMode mode)
        {
            switch (mode)
            {
                case DistrictOperatingMode.RunHot:
                    return 0.12f;
                case DistrictOperatingMode.Conservation:
                    return -0.08f;
                default:
                    return 0f;
            }
        }

        private static float BaseTemperature(DistrictOperatingMode mode)
        {
            switch (mode)
            {
                case DistrictOperatingMode.RunHot:
                    return 86f;
                case DistrictOperatingMode.Conservation:
                    return 44f;
                default:
                    return 65f;
            }
        }

        private static float BaseOutput(DistrictOperatingMode mode)
        {
            switch (mode)
            {
                case DistrictOperatingMode.RunHot:
                    return 120f;
                case DistrictOperatingMode.Conservation:
                    return 60f;
                default:
                    return 90f;
            }
        }

        private static GeothermalRiskBand RiskFor(
            float condition,
            float instability)
        {
            if (condition < 50f || instability >= 80f)
            {
                return GeothermalRiskBand.Critical;
            }

            if (condition < 65f || instability >= 60f)
            {
                return GeothermalRiskBand.High;
            }

            if (condition < 80f || instability >= 40f)
            {
                return GeothermalRiskBand.Watch;
            }

            return GeothermalRiskBand.Stable;
        }

        private static float SecondsRemaining(long targetTick, long currentTick)
        {
            return Mathf.Max(
                0f,
                (targetTick - currentTick) * ParkTuning.SimulationStep);
        }

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }
    }
}

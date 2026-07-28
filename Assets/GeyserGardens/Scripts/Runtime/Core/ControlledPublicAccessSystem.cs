using System;
using System.Collections.Generic;
using UnityEngine;

namespace GeyserGardens.Core
{
    public enum AccessPermitPlan
    {
        OpenAdmission = 0,
        TimedEntry = 1,
        ConservationPass = 2
    }

    public enum AccessStaffingPriority
    {
        Unstaffed = 0,
        Balanced = 1,
        VisitorRidge = 2,
        QuietMeadow = 3
    }

    public enum RouteLoadBand
    {
        Clear = 0,
        Busy = 1,
        Crowded = 2,
        Gridlocked = 3
    }

    [Serializable]
    public sealed class PublicAccessDistrictSaveState
    {
        public string ParcelId;
        public int PermitPlan;
        public float Queue;
        public float RouteLoad;
        public int TotalAdmissions;
        public float DisturbanceCreated;
    }

    [Serializable]
    public sealed class ControlledPublicAccessSaveState
    {
        public int StateVersion = 1;
        public bool Initialized;
        public int StaffingPriority;
        public int OperatingDebt;
        public long NextOperatingCostTick;
        public long ShuttleEndsAtTick;
        public long ShuttleReadyAtTick;
        public long ClosureEndsAtTick;
        public long RecoveryEndsAtTick;
        public int TutorialFlags;
        public int OperatingCyclesPaid;
        public int ShuttleWavesDispatched;
        public int EmergencyClosures;
        public List<PublicAccessDistrictSaveState> Districts =
            new List<PublicAccessDistrictSaveState>();
    }

    public readonly struct PublicAccessDistrictSnapshot
    {
        public PublicAccessDistrictSnapshot(
            string parcelId,
            string displayName,
            AccessPermitPlan permitPlan,
            float queue,
            float routeLoad,
            RouteLoadBand loadBand,
            float scenicValue,
            float serviceCoverage,
            int admissionCap,
            float admissionInterval,
            float spendingMultiplier,
            float disturbancePerSecond,
            int totalAdmissions,
            float disturbanceCreated)
        {
            ParcelId = parcelId ?? string.Empty;
            DisplayName = displayName ?? string.Empty;
            PermitPlan = permitPlan;
            Queue = Mathf.Max(0f, queue);
            RouteLoad = Mathf.Clamp(routeLoad, 0f, 100f);
            LoadBand = loadBand;
            ScenicValue = Mathf.Clamp(scenicValue, 0f, 100f);
            ServiceCoverage = Mathf.Clamp(serviceCoverage, 0f, 100f);
            AdmissionCap = Mathf.Max(0, admissionCap);
            AdmissionInterval = Mathf.Max(0.1f, admissionInterval);
            SpendingMultiplier = Mathf.Max(0f, spendingMultiplier);
            DisturbancePerSecond = disturbancePerSecond;
            TotalAdmissions = Mathf.Max(0, totalAdmissions);
            DisturbanceCreated = Mathf.Max(0f, disturbanceCreated);
        }

        public string ParcelId { get; }
        public string DisplayName { get; }
        public AccessPermitPlan PermitPlan { get; }
        public float Queue { get; }
        public float RouteLoad { get; }
        public RouteLoadBand LoadBand { get; }
        public float ScenicValue { get; }
        public float ServiceCoverage { get; }
        public int AdmissionCap { get; }
        public float AdmissionInterval { get; }
        public float SpendingMultiplier { get; }
        public float DisturbancePerSecond { get; }
        public int TotalAdmissions { get; }
        public float DisturbanceCreated { get; }
    }

    public readonly struct ControlledPublicAccessSnapshot
    {
        public ControlledPublicAccessSnapshot(
            bool isAvailable,
            IReadOnlyList<PublicAccessDistrictSnapshot> districts,
            AccessStaffingPriority staffingPriority,
            bool isEmergencyClosure,
            bool isRecovery,
            float closureSecondsRemaining,
            float recoverySecondsRemaining,
            bool isShuttleWaveActive,
            float shuttleSecondsRemaining,
            float shuttleCooldownSeconds,
            int additionalVisitors,
            int additionalPowerDemand,
            float incomeMultiplier,
            float satisfactionAdjustment,
            int operatingDebt,
            int nextOperatingCost,
            float nextOperatingCostSeconds,
            int tutorialFlags,
            int operatingCyclesPaid,
            int shuttleWavesDispatched,
            int emergencyClosures)
        {
            IsAvailable = isAvailable;
            Districts = districts ?? Array.Empty<PublicAccessDistrictSnapshot>();
            StaffingPriority = staffingPriority;
            IsEmergencyClosure = isEmergencyClosure;
            IsRecovery = isRecovery;
            ClosureSecondsRemaining = Mathf.Max(0f, closureSecondsRemaining);
            RecoverySecondsRemaining = Mathf.Max(0f, recoverySecondsRemaining);
            IsShuttleWaveActive = isShuttleWaveActive;
            ShuttleSecondsRemaining = Mathf.Max(0f, shuttleSecondsRemaining);
            ShuttleCooldownSeconds = Mathf.Max(0f, shuttleCooldownSeconds);
            AdditionalVisitors = Mathf.Max(0, additionalVisitors);
            AdditionalPowerDemand = Mathf.Max(0, additionalPowerDemand);
            IncomeMultiplier = Mathf.Max(0f, incomeMultiplier);
            SatisfactionAdjustment = satisfactionAdjustment;
            OperatingDebt = Mathf.Max(0, operatingDebt);
            NextOperatingCost = Mathf.Max(0, nextOperatingCost);
            NextOperatingCostSeconds = Mathf.Max(0f, nextOperatingCostSeconds);
            TutorialFlags = tutorialFlags;
            OperatingCyclesPaid = Mathf.Max(0, operatingCyclesPaid);
            ShuttleWavesDispatched = Mathf.Max(0, shuttleWavesDispatched);
            EmergencyClosures = Mathf.Max(0, emergencyClosures);
        }

        public bool IsAvailable { get; }
        public IReadOnlyList<PublicAccessDistrictSnapshot> Districts { get; }
        public AccessStaffingPriority StaffingPriority { get; }
        public bool IsEmergencyClosure { get; }
        public bool IsRecovery { get; }
        public float ClosureSecondsRemaining { get; }
        public float RecoverySecondsRemaining { get; }
        public bool IsShuttleWaveActive { get; }
        public float ShuttleSecondsRemaining { get; }
        public float ShuttleCooldownSeconds { get; }
        public int AdditionalVisitors { get; }
        public int AdditionalPowerDemand { get; }
        public float IncomeMultiplier { get; }
        public float SatisfactionAdjustment { get; }
        public int OperatingDebt { get; }
        public int NextOperatingCost { get; }
        public float NextOperatingCostSeconds { get; }
        public int TutorialFlags { get; }
        public int OperatingCyclesPaid { get; }
        public int ShuttleWavesDispatched { get; }
        public int EmergencyClosures { get; }
        public bool HasConfiguredPermits =>
            (TutorialFlags & ControlledPublicAccessSystem.ConfiguredPermitsFlag) != 0;
        public bool HasStaffedAccess =>
            (TutorialFlags & ControlledPublicAccessSystem.StaffedAccessFlag) != 0;
        public bool HasDispatchedShuttle =>
            (TutorialFlags & ControlledPublicAccessSystem.DispatchedShuttleFlag) != 0;
        public bool HasRecoveredClosure =>
            (TutorialFlags & ControlledPublicAccessSystem.RecoveredClosureFlag) != 0;
        public bool HasSustainedAccess =>
            (TutorialFlags & ControlledPublicAccessSystem.SustainedAccessFlag) != 0;
        public bool IsTutorialComplete =>
            HasConfiguredPermits &&
            HasStaffedAccess &&
            HasDispatchedShuttle &&
            HasRecoveredClosure &&
            HasSustainedAccess;

        public PublicAccessDistrictSnapshot District(string parcelId)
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

    public readonly struct ControlledPublicAccessTickResult
    {
        public ControlledPublicAccessTickResult(
            bool began,
            bool operatingCostFailed,
            string operatingCostMessage,
            bool closureEnded,
            bool recoveryCompleted)
        {
            Began = began;
            OperatingCostFailed = operatingCostFailed;
            OperatingCostMessage = operatingCostMessage ?? string.Empty;
            ClosureEnded = closureEnded;
            RecoveryCompleted = recoveryCompleted;
        }

        public bool Began { get; }
        public bool OperatingCostFailed { get; }
        public string OperatingCostMessage { get; }
        public bool ClosureEnded { get; }
        public bool RecoveryCompleted { get; }
    }

    public sealed class ControlledPublicAccessSystem
    {
        public const int ConfiguredPermitsFlag = 1 << 0;
        public const int StaffedAccessFlag = 1 << 1;
        public const int DispatchedShuttleFlag = 1 << 2;
        public const int RecoveredClosureFlag = 1 << 3;
        public const int SustainedAccessFlag = 1 << 4;

        private static readonly string[] DistrictIds =
        {
            ParkContentIds.VisitorRidgeParcel,
            ParkContentIds.QuietMeadowParcel
        };

        private readonly ParkMapState _map;
        private readonly ParkEconomy _economy;
        private readonly SteamNetworkModel _network;
        private readonly List<PublicAccessDistrictSaveState> _districts =
            new List<PublicAccessDistrictSaveState>();

        private bool _initialized;
        private AccessStaffingPriority _staffingPriority;
        private int _operatingDebt;
        private long _nextOperatingCostTick;
        private long _shuttleEndsAtTick;
        private long _shuttleReadyAtTick;
        private long _closureEndsAtTick;
        private long _recoveryEndsAtTick;
        private int _tutorialFlags;
        private int _operatingCyclesPaid;
        private int _shuttleWavesDispatched;
        private int _emergencyClosures;

        public ControlledPublicAccessSystem(
            ParkMapState map,
            ParkEconomy economy,
            SteamNetworkModel network)
        {
            _map = map ?? throw new ArgumentNullException(nameof(map));
            _economy = economy ?? throw new ArgumentNullException(nameof(economy));
            _network = network ?? throw new ArgumentNullException(nameof(network));
        }

        public bool IsAvailable => _initialized;
        public int AdditionalPowerDemand =>
            _initialized &&
            _staffingPriority != AccessStaffingPriority.Unstaffed
                ? ParkTuning.PublicAccessStaffPowerDemand
                : 0;

        public void Begin(long currentTick)
        {
            if (_initialized)
            {
                return;
            }

            _initialized = true;
            _staffingPriority = AccessStaffingPriority.Unstaffed;
            _operatingDebt = 0;
            _nextOperatingCostTick =
                currentTick + ParkTuning.PublicAccessOperatingCostIntervalTicks;
            _shuttleEndsAtTick = 0;
            _shuttleReadyAtTick = 0;
            _closureEndsAtTick = 0;
            _recoveryEndsAtTick = 0;
            _tutorialFlags = 0;
            _operatingCyclesPaid = 0;
            _shuttleWavesDispatched = 0;
            _emergencyClosures = 0;
            _districts.Clear();
            for (int i = 0; i < DistrictIds.Length; i++)
            {
                _districts.Add(new PublicAccessDistrictSaveState
                {
                    ParcelId = DistrictIds[i],
                    PermitPlan = (int)AccessPermitPlan.OpenAdmission,
                    Queue = 0f,
                    RouteLoad = 18f
                });
            }
        }

        public ControlledPublicAccessTickResult Tick(
            float deltaTime,
            long currentTick,
            bool livingGeothermalComplete,
            ParkWorldSnapshot visitors,
            bool quietViewing)
        {
            bool began = false;
            if (!_initialized && livingGeothermalComplete)
            {
                Begin(currentTick);
                began = true;
            }

            if (!_initialized)
            {
                return new ControlledPublicAccessTickResult(
                    false,
                    false,
                    string.Empty,
                    false,
                    false);
            }

            bool closureEnded =
                _closureEndsAtTick > 0 && currentTick >= _closureEndsAtTick;
            if (closureEnded)
            {
                _closureEndsAtTick = 0;
                _recoveryEndsAtTick =
                    currentTick + ParkTuning.PublicAccessRecoveryDurationTicks;
            }

            bool recoveryCompleted =
                _recoveryEndsAtTick > 0 && currentTick >= _recoveryEndsAtTick;
            if (recoveryCompleted)
            {
                _recoveryEndsAtTick = 0;
                _tutorialFlags |= RecoveredClosureFlag;
            }

            UpdateDistricts(
                deltaTime,
                currentTick,
                visitors,
                quietViewing);

            bool operatingCostFailed = false;
            string operatingMessage = string.Empty;
            if (currentTick >= _nextOperatingCostTick)
            {
                int cost = CurrentOperatingCost();
                _nextOperatingCostTick =
                    currentTick + ParkTuning.PublicAccessOperatingCostIntervalTicks;
                if (_economy.TrySpend(
                        new ParkResourceCost(cost),
                        EconomyReason.PublicAccessOperations,
                        ParkContentIds.ControlledPublicAccessProgram,
                        out _))
                {
                    _operatingCyclesPaid++;
                    operatingMessage =
                        $"Trail entry and ranger guest care cost ${cost}.";
                }
                else
                {
                    _operatingDebt += cost;
                    _staffingPriority = AccessStaffingPriority.Unstaffed;
                    ForceConservationPasses();
                    operatingCostFailed = true;
                    operatingMessage =
                        $"TRAIL UPKEEP MISSED: ${cost} is unpaid. " +
                        "The guest team has stood down and Quiet Passes are protecting both trails.";
                }
            }

            if ((_tutorialFlags &
                 (ConfiguredPermitsFlag |
                  StaffedAccessFlag |
                  DispatchedShuttleFlag |
                  RecoveredClosureFlag)) ==
                (ConfiguredPermitsFlag |
                 StaffedAccessFlag |
                 DispatchedShuttleFlag |
                 RecoveredClosureFlag) &&
                _operatingCyclesPaid > 0 &&
                _operatingDebt == 0 &&
                !IsEmergencyClosure(currentTick) &&
                !IsRecovery(currentTick))
            {
                _tutorialFlags |= SustainedAccessFlag;
            }

            return new ControlledPublicAccessTickResult(
                began,
                operatingCostFailed,
                operatingMessage,
                closureEnded,
                recoveryCompleted);
        }

        public bool TrySetPermitPlan(
            string parcelId,
            AccessPermitPlan plan,
            long currentTick,
            out string reason)
        {
            if (!_initialized)
            {
                reason = "Complete the Geyser Care guide before changing trail entry.";
                return false;
            }

            if (!Enum.IsDefined(typeof(AccessPermitPlan), plan) ||
                !TryGetDistrict(parcelId, out PublicAccessDistrictSaveState district))
            {
                reason = "Choose Visitor Ridge or Quiet Meadow, then choose an entry plan.";
                return false;
            }

            if (_operatingDebt > 0 && plan != AccessPermitPlan.ConservationPass)
            {
                reason = "Pay the trail upkeep before welcoming larger groups.";
                return false;
            }

            if (IsEmergencyClosure(currentTick))
            {
                reason = "Entry plans are locked during an emergency closure.";
                return false;
            }

            district.PermitPlan = (int)plan;
            PublicAccessDistrictSaveState other = OtherDistrict(parcelId);
            if (other != null &&
                (AccessPermitPlan)other.PermitPlan != plan &&
                (plan != AccessPermitPlan.OpenAdmission ||
                 (AccessPermitPlan)other.PermitPlan !=
                 AccessPermitPlan.OpenAdmission))
            {
                _tutorialFlags |= ConfiguredPermitsFlag;
            }

            reason = string.Empty;
            return true;
        }

        public bool TrySetStaffingPriority(
            AccessStaffingPriority priority,
            long currentTick,
            out string reason)
        {
            if (!_initialized ||
                !Enum.IsDefined(typeof(AccessStaffingPriority), priority))
            {
                reason = "Choose how the ranger guest team should divide its attention.";
                return false;
            }

            if (_operatingDebt > 0 &&
                priority != AccessStaffingPriority.Unstaffed)
            {
                reason = "Pay the trail upkeep before assigning the ranger guest team.";
                return false;
            }

            if (IsEmergencyClosure(currentTick) &&
                priority != AccessStaffingPriority.Unstaffed)
            {
                reason = "The ranger guest team is supporting the evacuation.";
                return false;
            }

            _staffingPriority = priority;
            if (priority != AccessStaffingPriority.Unstaffed)
            {
                _tutorialFlags |= StaffedAccessFlag;
            }

            reason = string.Empty;
            return true;
        }

        public bool TryDispatchShuttle(long currentTick, out string reason)
        {
            if (!_initialized)
            {
                reason = "Trails & Visitors is not available yet.";
                return false;
            }

            if (_operatingDebt > 0)
            {
                reason = "Pay the trail upkeep before scheduling another shuttle.";
                return false;
            }

            if (_staffingPriority == AccessStaffingPriority.Unstaffed)
            {
                reason = "Assign the ranger guest team before dispatching a shuttle.";
                return false;
            }

            if (IsEmergencyClosure(currentTick) || IsRecovery(currentTick))
            {
                reason = "The park is closed or recovering; no shuttle can enter.";
                return false;
            }

            if (currentTick < _shuttleReadyAtTick)
            {
                reason =
                    $"The next shuttle slot opens in " +
                    $"{SecondsRemaining(_shuttleReadyAtTick, currentTick):0}s.";
                return false;
            }

            if (!_economy.TrySpend(
                    new ParkResourceCost(ParkTuning.PublicAccessShuttleCashCost),
                    EconomyReason.PublicAccessShuttle,
                    ParkContentIds.ControlledPublicAccessProgram,
                    out reason))
            {
                return false;
            }

            _shuttleEndsAtTick =
                currentTick + ParkTuning.PublicAccessShuttleDurationTicks;
            _shuttleReadyAtTick =
                currentTick + ParkTuning.PublicAccessShuttleCooldownTicks;
            _shuttleWavesDispatched++;
            _tutorialFlags |= DispatchedShuttleFlag;
            reason = string.Empty;
            return true;
        }

        public bool TryEmergencyClosure(
            long currentTick,
            float pressure,
            int panickingVisitors,
            out string reason)
        {
            if (!_initialized)
            {
                reason = "Trails & Visitors is not available yet.";
                return false;
            }

            if (IsEmergencyClosure(currentTick))
            {
                reason = "The emergency closure is already active.";
                return false;
            }

            if (IsRecovery(currentTick))
            {
                reason =
                    $"Trails are reopening in " +
                    $"{SecondsRemaining(_recoveryEndsAtTick, currentTick):0}s.";
                return false;
            }

            if (pressure < ParkTuning.PublicAccessClosurePressure &&
                panickingVisitors < 2 &&
                HighestRouteLoad() < ParkTuning.PublicAccessClosureRouteLoad &&
                !IsShuttleActive(currentTick))
            {
                reason =
                    "Emergency closure requires high pressure, two panicking visitors, " +
                    "a crowded trail, or an arriving shuttle.";
                return false;
            }

            _closureEndsAtTick =
                currentTick + ParkTuning.PublicAccessClosureDurationTicks;
            _recoveryEndsAtTick = 0;
            _shuttleEndsAtTick = 0;
            _emergencyClosures++;
            for (int i = 0; i < _districts.Count; i++)
            {
                _districts[i].Queue *= 0.35f;
                _districts[i].RouteLoad =
                    Mathf.Min(_districts[i].RouteLoad, 35f);
            }

            reason = string.Empty;
            return true;
        }

        public bool TryPayOperatingDebt(out string reason)
        {
            if (!_initialized || _operatingDebt <= 0)
            {
                reason = "All trail upkeep is already paid.";
                return false;
            }

            int debt = _operatingDebt;
            if (!_economy.TrySpend(
                    new ParkResourceCost(debt),
                    EconomyReason.PublicAccessDebtRecovery,
                    ParkContentIds.ControlledPublicAccessProgram,
                    out reason))
            {
                return false;
            }

            _operatingDebt = 0;
            reason = string.Empty;
            return true;
        }

        public ControlledPublicAccessSnapshot CreateSnapshot(long currentTick)
        {
            if (!_initialized)
            {
                return new ControlledPublicAccessSnapshot(
                    false,
                    Array.Empty<PublicAccessDistrictSnapshot>(),
                    AccessStaffingPriority.Unstaffed,
                    false,
                    false,
                    0f,
                    0f,
                    false,
                    0f,
                    0f,
                    0,
                    0,
                    1f,
                    0f,
                    0,
                    0,
                    0f,
                    0,
                    0,
                    0,
                    0);
            }

            List<PublicAccessDistrictSnapshot> districts =
                new List<PublicAccessDistrictSnapshot>(_districts.Count);
            float incomeMultiplier = 0f;
            float satisfactionAdjustment = 0f;
            bool closure = IsEmergencyClosure(currentTick);
            bool recovery = IsRecovery(currentTick);
            for (int i = 0; i < _districts.Count; i++)
            {
                PublicAccessDistrictSaveState state = _districts[i];
                AccessPermitPlan plan = (AccessPermitPlan)state.PermitPlan;
                ParcelSnapshot parcel = _map.GetSnapshot(state.ParcelId);
                float service = ServiceCoverage(state.ParcelId);
                float scenic = ScenicValue(
                    state.ParcelId,
                    parcel,
                    state.RouteLoad);
                float spending = SpendingMultiplier(
                    plan,
                    service,
                    state.RouteLoad);
                float disturbance = DisturbancePerSecond(
                    plan,
                    state.RouteLoad);
                int cap = closure
                    ? 0
                    : recovery
                        ? Mathf.Min(2, AdmissionCap(plan))
                        : AdmissionCap(plan);
                float interval = recovery
                    ? AdmissionInterval(plan) * 1.5f
                    : AdmissionInterval(plan);
                districts.Add(new PublicAccessDistrictSnapshot(
                    state.ParcelId,
                    parcel.DisplayName,
                    plan,
                    state.Queue,
                    state.RouteLoad,
                    EvaluateLoad(state.RouteLoad),
                    scenic,
                    service,
                    cap,
                    interval,
                    spending,
                    disturbance,
                    state.TotalAdmissions,
                    state.DisturbanceCreated));
                incomeMultiplier += spending;
                satisfactionAdjustment +=
                    SatisfactionAdjustment(
                        state.Queue,
                        service,
                        scenic,
                        closure,
                        recovery);
            }

            incomeMultiplier /= Mathf.Max(1, _districts.Count);
            satisfactionAdjustment /= Mathf.Max(1, _districts.Count);
            if (IsShuttleActive(currentTick))
            {
                incomeMultiplier *= 1.18f;
            }

            return new ControlledPublicAccessSnapshot(
                true,
                districts,
                _staffingPriority,
                closure,
                recovery,
                SecondsRemaining(_closureEndsAtTick, currentTick),
                SecondsRemaining(_recoveryEndsAtTick, currentTick),
                IsShuttleActive(currentTick),
                SecondsRemaining(_shuttleEndsAtTick, currentTick),
                SecondsRemaining(_shuttleReadyAtTick, currentTick),
                IsShuttleActive(currentTick)
                    ? ParkTuning.PublicAccessShuttleVisitors
                    : 0,
                AdditionalPowerDemand,
                incomeMultiplier,
                satisfactionAdjustment,
                _operatingDebt,
                CurrentOperatingCost(),
                SecondsRemaining(_nextOperatingCostTick, currentTick),
                _tutorialFlags,
                _operatingCyclesPaid,
                _shuttleWavesDispatched,
                _emergencyClosures);
        }

        public ControlledPublicAccessSaveState Capture()
        {
            ControlledPublicAccessSaveState state =
                new ControlledPublicAccessSaveState
                {
                    Initialized = _initialized,
                    StaffingPriority = (int)_staffingPriority,
                    OperatingDebt = _operatingDebt,
                    NextOperatingCostTick = _nextOperatingCostTick,
                    ShuttleEndsAtTick = _shuttleEndsAtTick,
                    ShuttleReadyAtTick = _shuttleReadyAtTick,
                    ClosureEndsAtTick = _closureEndsAtTick,
                    RecoveryEndsAtTick = _recoveryEndsAtTick,
                    TutorialFlags = _tutorialFlags,
                    OperatingCyclesPaid = _operatingCyclesPaid,
                    ShuttleWavesDispatched = _shuttleWavesDispatched,
                    EmergencyClosures = _emergencyClosures
                };
            for (int i = 0; i < _districts.Count; i++)
            {
                PublicAccessDistrictSaveState source = _districts[i];
                state.Districts.Add(new PublicAccessDistrictSaveState
                {
                    ParcelId = source.ParcelId,
                    PermitPlan = source.PermitPlan,
                    Queue = source.Queue,
                    RouteLoad = source.RouteLoad,
                    TotalAdmissions = source.TotalAdmissions,
                    DisturbanceCreated = source.DisturbanceCreated
                });
            }

            return state;
        }

        public void Restore(
            ControlledPublicAccessSaveState state,
            bool livingGeothermalComplete,
            long currentTick)
        {
            Reset();
            if (state == null || !state.Initialized)
            {
                if (livingGeothermalComplete)
                {
                    Begin(currentTick);
                }

                return;
            }

            _initialized = true;
            _staffingPriority = Enum.IsDefined(
                typeof(AccessStaffingPriority),
                state.StaffingPriority)
                ? (AccessStaffingPriority)state.StaffingPriority
                : AccessStaffingPriority.Unstaffed;
            _operatingDebt = Mathf.Max(0, state.OperatingDebt);
            _nextOperatingCostTick = state.NextOperatingCostTick > currentTick
                ? state.NextOperatingCostTick
                : currentTick + ParkTuning.PublicAccessOperatingCostIntervalTicks;
            _shuttleEndsAtTick = Math.Max(0, state.ShuttleEndsAtTick);
            _shuttleReadyAtTick = Math.Max(0, state.ShuttleReadyAtTick);
            _closureEndsAtTick = Math.Max(0, state.ClosureEndsAtTick);
            _recoveryEndsAtTick = Math.Max(0, state.RecoveryEndsAtTick);
            _tutorialFlags = Mathf.Max(0, state.TutorialFlags);
            _operatingCyclesPaid = Mathf.Max(0, state.OperatingCyclesPaid);
            _shuttleWavesDispatched = Mathf.Max(0, state.ShuttleWavesDispatched);
            _emergencyClosures = Mathf.Max(0, state.EmergencyClosures);

            for (int i = 0; i < DistrictIds.Length; i++)
            {
                PublicAccessDistrictSaveState source =
                    FindSavedDistrict(state.Districts, DistrictIds[i]);
                _districts.Add(new PublicAccessDistrictSaveState
                {
                    ParcelId = DistrictIds[i],
                    PermitPlan = source == null ||
                                 !Enum.IsDefined(
                                     typeof(AccessPermitPlan),
                                     source.PermitPlan)
                        ? (int)AccessPermitPlan.OpenAdmission
                        : source.PermitPlan,
                    Queue = source == null
                        ? 0f
                        : Mathf.Clamp(source.Queue, 0f, 30f),
                    RouteLoad = source == null
                        ? 18f
                        : Mathf.Clamp(source.RouteLoad, 0f, 100f),
                    TotalAdmissions = source == null
                        ? 0
                        : Mathf.Max(0, source.TotalAdmissions),
                    DisturbanceCreated = source == null
                        ? 0f
                        : Mathf.Max(0f, source.DisturbanceCreated)
                });
            }

            if (_operatingDebt > 0)
            {
                _staffingPriority = AccessStaffingPriority.Unstaffed;
                ForceConservationPasses();
            }
        }

        public static bool TryValidate(
            ControlledPublicAccessSaveState state,
            ParkMapDefinition map,
            out string error)
        {
            if (state == null || !state.Initialized)
            {
                error = string.Empty;
                return true;
            }

            if (state.OperatingDebt < 0 ||
                state.OperatingCyclesPaid < 0 ||
                state.ShuttleWavesDispatched < 0 ||
                state.EmergencyClosures < 0 ||
                !Enum.IsDefined(
                    typeof(AccessStaffingPriority),
                    state.StaffingPriority))
            {
                error = "Controlled Public Access state contains invalid operations data.";
                return false;
            }

            HashSet<string> ids = new HashSet<string>(StringComparer.Ordinal);
            if (state.Districts != null)
            {
                for (int i = 0; i < state.Districts.Count; i++)
                {
                    PublicAccessDistrictSaveState district = state.Districts[i];
                    if (district == null ||
                        !map.TryGetParcel(district.ParcelId, out _) ||
                        !IsDistrictId(district.ParcelId) ||
                        !ids.Add(district.ParcelId) ||
                        !Enum.IsDefined(
                            typeof(AccessPermitPlan),
                            district.PermitPlan) ||
                        !IsFinite(district.Queue) ||
                        !IsFinite(district.RouteLoad) ||
                        district.TotalAdmissions < 0 ||
                        !IsFinite(district.DisturbanceCreated))
                    {
                        error = $"Controlled Public Access district entry {i} is invalid.";
                        return false;
                    }
                }
            }

            error = string.Empty;
            return true;
        }

        public static string PermitName(AccessPermitPlan plan)
        {
            switch (plan)
            {
                case AccessPermitPlan.TimedEntry:
                    return "Timed Entry";
                case AccessPermitPlan.ConservationPass:
                    return "Conservation Pass";
                default:
                    return "Open Admission";
            }
        }

        public static string StaffingName(AccessStaffingPriority priority)
        {
            switch (priority)
            {
                case AccessStaffingPriority.Balanced:
                    return "Balanced";
                case AccessStaffingPriority.VisitorRidge:
                    return "Ridge Priority";
                case AccessStaffingPriority.QuietMeadow:
                    return "Meadow Priority";
                default:
                    return "Unstaffed";
            }
        }

        public static string PermitDisplayName(AccessPermitPlan plan)
        {
            switch (plan)
            {
                case AccessPermitPlan.TimedEntry:
                    return "Timed Tickets";
                case AccessPermitPlan.ConservationPass:
                    return "Quiet Passes";
                default:
                    return "Open Entry";
            }
        }

        public static string StaffingDisplayName(
            AccessStaffingPriority priority)
        {
            switch (priority)
            {
                case AccessStaffingPriority.Balanced:
                    return "Share the Team";
                case AccessStaffingPriority.VisitorRidge:
                    return "Ridge First";
                case AccessStaffingPriority.QuietMeadow:
                    return "Meadow First";
                default:
                    return "No Guest Team";
            }
        }

        private void UpdateDistricts(
            float deltaTime,
            long currentTick,
            ParkWorldSnapshot visitors,
            bool quietViewing)
        {
            bool closure = IsEmergencyClosure(currentTick);
            bool recovery = IsRecovery(currentTick);
            bool shuttle = IsShuttleActive(currentTick);
            int admittedPool = Mathf.Max(
                visitors.CalmVisitorsAtPlatform,
                visitors.VisitorsCommittedToPlatform);
            for (int i = 0; i < _districts.Count; i++)
            {
                PublicAccessDistrictSaveState district = _districts[i];
                AccessPermitPlan plan =
                    (AccessPermitPlan)district.PermitPlan;
                float service = ServiceCoverage(district.ParcelId);
                float arrivalRate = ArrivalRate(plan);
                if (shuttle)
                {
                    arrivalRate +=
                        district.ParcelId == ParkContentIds.VisitorRidgeParcel
                            ? 0.38f
                            : 0.22f;
                }

                if (closure)
                {
                    district.Queue = Mathf.Max(
                        0f,
                        district.Queue - deltaTime * 2.5f);
                }
                else
                {
                    float serviceRate =
                        ServiceRate(plan) * Mathf.Lerp(0.45f, 1.15f, service / 100f);
                    if (recovery)
                    {
                        serviceRate *= 0.55f;
                    }

                    float previous = district.Queue;
                    district.Queue = Mathf.Clamp(
                        district.Queue +
                        (arrivalRate - serviceRate) * deltaTime,
                        0f,
                        30f);
                    int admissions = Mathf.FloorToInt(
                        Mathf.Max(0f, previous - district.Queue) +
                        serviceRate * deltaTime * 0.35f);
                    district.TotalAdmissions += admissions;
                    int admissionTicks = Mathf.Max(
                        1,
                        Mathf.RoundToInt(
                            AdmissionInterval(plan) /
                            ParkTuning.SimulationStep));
                    if (district.Queue >= 0.5f &&
                        service >= 45f &&
                        currentTick % admissionTicks == i % admissionTicks)
                    {
                        district.Queue = Mathf.Max(
                            0f,
                            district.Queue - 0.75f);
                        district.TotalAdmissions++;
                    }
                }

                float targetLoad = closure
                    ? 8f
                    : Mathf.Clamp(
                        12f +
                        district.Queue * 3.2f +
                        admittedPool * 4f +
                        (shuttle ? 18f : 0f) +
                        (quietViewing ? -8f : 0f),
                        0f,
                        100f);
                district.RouteLoad = Mathf.MoveTowards(
                    district.RouteLoad,
                    targetLoad,
                    deltaTime * (closure ? 35f : 12f));

                if (!closure)
                {
                    float disturbance =
                        DisturbancePerSecond(plan, district.RouteLoad) *
                        deltaTime;
                    float habitat = HabitatPerSecond(
                        plan,
                        district.RouteLoad,
                        quietViewing) * deltaTime;
                    _map.ApplyMetricDelta(
                        district.ParcelId,
                        0f,
                        habitat,
                        disturbance);
                    district.DisturbanceCreated += Mathf.Max(0f, disturbance);
                }
            }
        }

        private float ServiceCoverage(string parcelId)
        {
            float coverage = 25f;
            if (_network.Count(BuildKind.VisitorCenter, functionalOnly: true) > 0)
            {
                coverage += 22f;
            }

            if (_network.Count(BuildKind.RestShelter, functionalOnly: true) > 0)
            {
                coverage += 18f;
            }

            switch (_staffingPriority)
            {
                case AccessStaffingPriority.Balanced:
                    coverage += 25f;
                    break;
                case AccessStaffingPriority.VisitorRidge:
                    coverage +=
                        parcelId == ParkContentIds.VisitorRidgeParcel ? 38f : 6f;
                    break;
                case AccessStaffingPriority.QuietMeadow:
                    coverage +=
                        parcelId == ParkContentIds.QuietMeadowParcel ? 38f : 6f;
                    break;
            }

            return Mathf.Clamp(coverage, 0f, 100f);
        }

        private float ScenicValue(
            string parcelId,
            ParcelSnapshot parcel,
            float routeLoad)
        {
            float baseline =
                parcelId == ParkContentIds.QuietMeadowParcel ? 66f : 56f;
            return Mathf.Clamp(
                baseline +
                parcel.Habitat * 0.28f -
                parcel.Disturbance * 0.20f -
                routeLoad * 0.16f,
                0f,
                100f);
        }

        private int CurrentOperatingCost()
        {
            int cost = _staffingPriority == AccessStaffingPriority.Unstaffed
                ? 0
                : ParkTuning.PublicAccessStaffCashCost;
            for (int i = 0; i < _districts.Count; i++)
            {
                switch ((AccessPermitPlan)_districts[i].PermitPlan)
                {
                    case AccessPermitPlan.TimedEntry:
                        cost += ParkTuning.PublicAccessTimedEntryCashCost;
                        break;
                    case AccessPermitPlan.ConservationPass:
                        cost += ParkTuning.PublicAccessConservationPassCashCost;
                        break;
                    default:
                        cost += ParkTuning.PublicAccessOpenAdmissionCashCost;
                        break;
                }
            }

            return cost;
        }

        private void ForceConservationPasses()
        {
            for (int i = 0; i < _districts.Count; i++)
            {
                _districts[i].PermitPlan =
                    (int)AccessPermitPlan.ConservationPass;
            }
        }

        private bool IsEmergencyClosure(long currentTick)
        {
            return _closureEndsAtTick > currentTick;
        }

        private bool IsRecovery(long currentTick)
        {
            return _recoveryEndsAtTick > currentTick;
        }

        private bool IsShuttleActive(long currentTick)
        {
            return _shuttleEndsAtTick > currentTick;
        }

        private float HighestRouteLoad()
        {
            float highest = 0f;
            for (int i = 0; i < _districts.Count; i++)
            {
                highest = Mathf.Max(highest, _districts[i].RouteLoad);
            }

            return highest;
        }

        private bool TryGetDistrict(
            string parcelId,
            out PublicAccessDistrictSaveState district)
        {
            district = FindSavedDistrict(_districts, parcelId);
            return district != null;
        }

        private PublicAccessDistrictSaveState OtherDistrict(string parcelId)
        {
            for (int i = 0; i < _districts.Count; i++)
            {
                if (!string.Equals(
                        _districts[i].ParcelId,
                        parcelId,
                        StringComparison.Ordinal))
                {
                    return _districts[i];
                }
            }

            return null;
        }

        private void Reset()
        {
            _initialized = false;
            _staffingPriority = AccessStaffingPriority.Unstaffed;
            _operatingDebt = 0;
            _nextOperatingCostTick = 0;
            _shuttleEndsAtTick = 0;
            _shuttleReadyAtTick = 0;
            _closureEndsAtTick = 0;
            _recoveryEndsAtTick = 0;
            _tutorialFlags = 0;
            _operatingCyclesPaid = 0;
            _shuttleWavesDispatched = 0;
            _emergencyClosures = 0;
            _districts.Clear();
        }

        private static PublicAccessDistrictSaveState FindSavedDistrict(
            IReadOnlyList<PublicAccessDistrictSaveState> districts,
            string parcelId)
        {
            if (districts != null)
            {
                for (int i = 0; i < districts.Count; i++)
                {
                    PublicAccessDistrictSaveState district = districts[i];
                    if (district != null &&
                        string.Equals(
                            district.ParcelId,
                            parcelId,
                            StringComparison.Ordinal))
                    {
                        return district;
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

        private static float ArrivalRate(AccessPermitPlan plan)
        {
            switch (plan)
            {
                case AccessPermitPlan.TimedEntry:
                    return 0.34f;
                case AccessPermitPlan.ConservationPass:
                    return 0.18f;
                default:
                    return 0.56f;
            }
        }

        private static float ServiceRate(AccessPermitPlan plan)
        {
            switch (plan)
            {
                case AccessPermitPlan.TimedEntry:
                    return 0.38f;
                case AccessPermitPlan.ConservationPass:
                    return 0.24f;
                default:
                    return 0.46f;
            }
        }

        private static int AdmissionCap(AccessPermitPlan plan)
        {
            switch (plan)
            {
                case AccessPermitPlan.TimedEntry:
                    return 4;
                case AccessPermitPlan.ConservationPass:
                    return 3;
                default:
                    return 6;
            }
        }

        private static float AdmissionInterval(AccessPermitPlan plan)
        {
            switch (plan)
            {
                case AccessPermitPlan.TimedEntry:
                    return 1.15f;
                case AccessPermitPlan.ConservationPass:
                    return 1.55f;
                default:
                    return 0.65f;
            }
        }

        private static float SpendingMultiplier(
            AccessPermitPlan plan,
            float service,
            float routeLoad)
        {
            float planMultiplier;
            switch (plan)
            {
                case AccessPermitPlan.TimedEntry:
                    planMultiplier = 1.08f;
                    break;
                case AccessPermitPlan.ConservationPass:
                    planMultiplier = 0.94f;
                    break;
                default:
                    planMultiplier = 1.18f;
                    break;
            }

            float serviceFactor = Mathf.Lerp(0.72f, 1.08f, service / 100f);
            float crowdFactor = Mathf.Lerp(1f, 0.72f, routeLoad / 100f);
            return planMultiplier * serviceFactor * crowdFactor;
        }

        private static float DisturbancePerSecond(
            AccessPermitPlan plan,
            float routeLoad)
        {
            float load = routeLoad / 100f;
            switch (plan)
            {
                case AccessPermitPlan.TimedEntry:
                    return 0.055f * load;
                case AccessPermitPlan.ConservationPass:
                    return -0.025f * (1f - load * 0.5f);
                default:
                    return 0.12f * load;
            }
        }

        private static float HabitatPerSecond(
            AccessPermitPlan plan,
            float routeLoad,
            bool quietViewing)
        {
            float load = routeLoad / 100f;
            float quietBonus = quietViewing ? 0.012f : 0f;
            switch (plan)
            {
                case AccessPermitPlan.TimedEntry:
                    return -0.018f * load + quietBonus;
                case AccessPermitPlan.ConservationPass:
                    return 0.018f * (1f - load) + quietBonus;
                default:
                    return -0.045f * load + quietBonus;
            }
        }

        private static float SatisfactionAdjustment(
            float queue,
            float service,
            float scenic,
            bool closure,
            bool recovery)
        {
            if (closure)
            {
                return -8f;
            }

            float result =
                (service - 65f) * 0.09f +
                (scenic - 60f) * 0.045f -
                queue * 0.42f;
            if (recovery)
            {
                result -= 3f;
            }

            return Mathf.Clamp(result, -15f, 8f);
        }

        private static RouteLoadBand EvaluateLoad(float routeLoad)
        {
            if (routeLoad >= 85f)
            {
                return RouteLoadBand.Gridlocked;
            }

            if (routeLoad >= 65f)
            {
                return RouteLoadBand.Crowded;
            }

            return routeLoad >= 40f
                ? RouteLoadBand.Busy
                : RouteLoadBand.Clear;
        }

        private static float SecondsRemaining(long targetTick, long currentTick)
        {
            if (targetTick <= currentTick)
            {
                return 0f;
            }

            return (targetTick - currentTick) * ParkTuning.SimulationStep;
        }

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;

namespace GeyserGardens.Core
{
    public enum ParcelAccessPolicy
    {
        Unset = 0,
        Closed = 1,
        Restricted = 2,
        Open = 3
    }

    public enum ParcelHealthBand
    {
        Critical = 0,
        AtRisk = 1,
        Recovering = 2,
        Ready = 3
    }

    public enum FirstReopeningPhase
    {
        Locked = 0,
        Commitment = 1,
        ForecastOne = 2,
        SurgeOne = 3,
        Recovery = 4,
        ForecastTwo = 5,
        SurgeTwo = 6,
        Certification = 7,
        Complete = 8
    }

    public enum SurgeRoute
    {
        Grid = 0,
        ShieldVisitorRidge = 1,
        ShieldQuietMeadow = 2
    }

    public enum FieldCrewTaskKind
    {
        None = 0,
        StabilizeGround = 1,
        RestoreHabitat = 2,
        EmergencyRecovery = 3
    }

    [Serializable]
    public sealed class RestorationDecisionSaveState
    {
        public long Tick;
        public string KindId;
        public string ParcelId;
        public string Summary;
    }

    public readonly struct RestorationDecisionSnapshot
    {
        public RestorationDecisionSnapshot(
            long tick,
            string kindId,
            string parcelId,
            string summary)
        {
            Tick = tick;
            KindId = kindId ?? string.Empty;
            ParcelId = parcelId ?? string.Empty;
            Summary = summary ?? string.Empty;
        }

        public long Tick { get; }
        public string KindId { get; }
        public string ParcelId { get; }
        public string Summary { get; }
    }

    [Serializable]
    public sealed class FirstReopeningSaveState
    {
        public int StateVersion = 1;
        public bool Initialized;
        public bool Active;
        public bool Complete;
        public bool LegacyCompleted;
        public int Phase;
        public string CommittedParcelId;
        public int SurgesResolved;
        public long PhaseEndsAtTick;
        public int SurgeRoute;
        public string LastDischargeParcelId;
        public int RepeatedDischargeCount;
        public int SurgeBaselineEruptions;
        public int CrewTask;
        public string CrewParcelId;
        public long CrewCompletesAtTick;
        public long NextIncomeTick;
        public long OpenOperationTicks;
        public string ConsequenceParcelId;
        public List<RestorationDecisionSaveState> Decisions =
            new List<RestorationDecisionSaveState>();
    }

    public readonly struct FirstReopeningSnapshot
    {
        public FirstReopeningSnapshot(
            bool isAvailable,
            bool isActive,
            bool isComplete,
            FirstReopeningPhase phase,
            string committedParcelId,
            int surgesResolved,
            float phaseSecondsRemaining,
            SurgeRoute route,
            FieldCrewTaskKind crewTask,
            string crewParcelId,
            float crewSecondsRemaining,
            long openOperationTicks,
            string consequenceParcelId,
            IReadOnlyList<RestorationDecisionSnapshot> decisions)
        {
            IsAvailable = isAvailable;
            IsActive = isActive;
            IsComplete = isComplete;
            Phase = phase;
            CommittedParcelId = committedParcelId ?? string.Empty;
            SurgesResolved = surgesResolved;
            PhaseSecondsRemaining = Mathf.Max(0f, phaseSecondsRemaining);
            Route = route;
            CrewTask = crewTask;
            CrewParcelId = crewParcelId ?? string.Empty;
            CrewSecondsRemaining = Mathf.Max(0f, crewSecondsRemaining);
            OpenOperationTicks = Math.Max(0, openOperationTicks);
            ConsequenceParcelId = consequenceParcelId ?? string.Empty;
            Decisions = decisions;
        }

        public bool IsAvailable { get; }
        public bool IsActive { get; }
        public bool IsComplete { get; }
        public FirstReopeningPhase Phase { get; }
        public string CommittedParcelId { get; }
        public int SurgesResolved { get; }
        public int CurrentSurgeNumber =>
            Mathf.Clamp(SurgesResolved + 1, 1, ParkTuning.FirstReopeningSurgeCount);
        public float PhaseSecondsRemaining { get; }
        public SurgeRoute Route { get; }
        public FieldCrewTaskKind CrewTask { get; }
        public string CrewParcelId { get; }
        public float CrewSecondsRemaining { get; }
        public long OpenOperationTicks { get; }
        public string ConsequenceParcelId { get; }
        public IReadOnlyList<RestorationDecisionSnapshot> Decisions { get; }
        public bool IsForecast =>
            Phase == FirstReopeningPhase.ForecastOne ||
            Phase == FirstReopeningPhase.ForecastTwo ||
            Phase == FirstReopeningPhase.Recovery;
        public bool IsSurgeActive =>
            Phase == FirstReopeningPhase.SurgeOne ||
            Phase == FirstReopeningPhase.SurgeTwo;
    }

    public readonly struct FirstReopeningTickResult
    {
        public FirstReopeningTickResult(
            bool crewCompleted,
            string crewMessage,
            bool surgeStarted,
            string surgeStartMessage,
            bool surgeResolved,
            string surgeMessage,
            bool consequenceCreated,
            string consequenceMessage,
            bool certified,
            string certificationMessage,
            float pressurePerSecond)
        {
            CrewCompleted = crewCompleted;
            CrewMessage = crewMessage ?? string.Empty;
            SurgeStarted = surgeStarted;
            SurgeStartMessage = surgeStartMessage ?? string.Empty;
            SurgeResolved = surgeResolved;
            SurgeMessage = surgeMessage ?? string.Empty;
            ConsequenceCreated = consequenceCreated;
            ConsequenceMessage = consequenceMessage ?? string.Empty;
            Certified = certified;
            CertificationMessage = certificationMessage ?? string.Empty;
            PressurePerSecond = pressurePerSecond;
        }

        public bool CrewCompleted { get; }
        public string CrewMessage { get; }
        public bool SurgeStarted { get; }
        public string SurgeStartMessage { get; }
        public bool SurgeResolved { get; }
        public string SurgeMessage { get; }
        public bool ConsequenceCreated { get; }
        public string ConsequenceMessage { get; }
        public bool Certified { get; }
        public string CertificationMessage { get; }
        public float PressurePerSecond { get; }
    }

    public sealed class FirstReopeningSystem
    {
        private const int DecisionHistoryLimit = 24;

        private readonly ParkMapState _map;
        private readonly ParkEconomy _economy;
        private readonly List<RestorationDecisionSnapshot> _decisionSnapshots =
            new List<RestorationDecisionSnapshot>();

        private bool _initialized;
        private bool _active;
        private bool _complete;
        private bool _legacyCompleted;
        private FirstReopeningPhase _phase;
        private string _committedParcelId = string.Empty;
        private int _surgesResolved;
        private long _phaseEndsAtTick;
        private SurgeRoute _route;
        private string _lastDischargeParcelId = string.Empty;
        private int _repeatedDischargeCount;
        private int _surgeBaselineEruptions;
        private FieldCrewTaskKind _crewTask;
        private string _crewParcelId = string.Empty;
        private long _crewCompletesAtTick;
        private long _nextIncomeTick;
        private long _openOperationTicks;
        private string _consequenceParcelId = string.Empty;

        public FirstReopeningSystem(ParkMapState map, ParkEconomy economy)
        {
            _map = map ?? throw new ArgumentNullException(nameof(map));
            _economy = economy ?? throw new ArgumentNullException(nameof(economy));
        }

        public bool IsAvailable => _initialized;
        public bool IsActive => _active;
        public bool IsComplete => _complete;
        public bool SuspendsLiveOperations => _active;
        public int AdditionalPowerDemand =>
            IsSurgeActive && _route != SurgeRoute.Grid ? 2 : 0;
        public string CommittedParcelId => _committedParcelId;

        public void Begin(long currentTick)
        {
            if (_initialized)
            {
                return;
            }

            _initialized = true;
            _active = true;
            _phase = FirstReopeningPhase.Commitment;
            _route = SurgeRoute.Grid;
            _map.SetAccessPolicy(ParkContentIds.TrailheadParcel, ParcelAccessPolicy.Open);
            _map.SetAccessPolicy(ParkContentIds.VisitorRidgeParcel, ParcelAccessPolicy.Closed);
            _map.SetAccessPolicy(ParkContentIds.QuietMeadowParcel, ParcelAccessPolicy.Closed);
            _nextIncomeTick =
                currentTick + ParkTuning.FirstReopeningIncomeIntervalTicks;
            Record(
                currentTick,
                "reopening-started",
                string.Empty,
                "Basin Certification opened the outer trails for restoration.");
        }

        public bool TryCommitParcel(
            string parcelId,
            long currentTick,
            out string reason)
        {
            if (!_active || _phase != FirstReopeningPhase.Commitment)
            {
                reason = _complete
                    ? "The first restored trail has already been chosen."
                    : "You cannot choose the first restoration area yet.";
                return false;
            }

            if (!IsCandidateParcel(parcelId))
            {
                reason = "Choose Visitor Ridge or Quiet Meadow.";
                return false;
            }

            _committedParcelId = parcelId;
            _phase = FirstReopeningPhase.ForecastOne;
            _phaseEndsAtTick =
                currentTick + ParkTuning.FirstReopeningFirstSurgeLeadTicks;
            _map.SetAccessPolicy(parcelId, ParcelAccessPolicy.Restricted);
            _map.SetAccessPolicy(OtherCandidate(parcelId), ParcelAccessPolicy.Closed);
            Record(
                currentTick,
                "parcel-committed",
                parcelId,
                $"{DisplayName(parcelId)} was chosen for first restoration.");
            reason = string.Empty;
            return true;
        }

        public bool TrySetAccessPolicy(
            string parcelId,
            ParcelAccessPolicy policy,
            long currentTick,
            out string reason)
        {
            if (!_initialized)
            {
                reason = "Complete Basin Certification before changing a visitor plan.";
                return false;
            }

            if (!IsCandidateParcel(parcelId) ||
                policy == ParcelAccessPolicy.Unset ||
                !Enum.IsDefined(typeof(ParcelAccessPolicy), policy))
            {
                reason = "Choose Visitor Ridge or Quiet Meadow, then choose how guests may enter.";
                return false;
            }

            ParcelSnapshot parcel = _map.GetSnapshot(parcelId);
            if (policy == ParcelAccessPolicy.Open)
            {
                if (!string.Equals(
                        parcelId,
                        _committedParcelId,
                        StringComparison.Ordinal))
                {
                    reason = "Only the area chosen for first restoration can use an Open Trail.";
                    return false;
                }

                if (parcel.Stability < ParkTuning.FirstReopeningOpeningStability ||
                    parcel.Habitat < 30f ||
                    parcel.Disturbance > 80f ||
                    parcel.ScarSeverity > 0)
                {
                    reason =
                        "Open Trail needs 55 Ground Safety, 30 Habitat Health, Wildlife Stress at 80 or less, " +
                        "and no repairs waiting.";
                    return false;
                }
            }
            else if (policy == ParcelAccessPolicy.Restricted &&
                     (parcel.Stability < 35f ||
                      parcel.Habitat < 20f ||
                      parcel.Disturbance > 90f ||
                      parcel.ScarSeverity > 0))
            {
                reason =
                    "Guided Visits need 35 Ground Safety, 20 Habitat Health, Wildlife Stress at 90 or less, " +
                    "and no repairs waiting.";
                return false;
            }

            if (parcel.AccessPolicy == policy)
            {
                reason = $"{parcel.DisplayName} is already {PolicyName(policy)}.";
                return false;
            }

            _map.SetAccessPolicy(parcelId, policy);
            Record(
                currentTick,
                "access-changed",
                parcelId,
                $"{parcel.DisplayName} visitor plan changed to {PolicyName(policy)}.");
            reason = string.Empty;
            return true;
        }

        public bool TryAssignCrew(
            FieldCrewTaskKind task,
            string parcelId,
            long currentTick,
            out string reason)
        {
            if (!_initialized)
            {
                reason = "Complete Basin Certification before sending the ranger crew.";
                return false;
            }

            if (_crewTask != FieldCrewTaskKind.None)
            {
                reason =
                    $"The ranger crew is already working in {DisplayName(_crewParcelId)} " +
                    $"for {SecondsRemaining(_crewCompletesAtTick, currentTick):0}s.";
                return false;
            }

            if (!IsCandidateParcel(parcelId) ||
                task == FieldCrewTaskKind.None ||
                !Enum.IsDefined(typeof(FieldCrewTaskKind), task))
            {
                reason = "Choose field work and the area where the crew should go.";
                return false;
            }

            ParcelSnapshot parcel = _map.GetSnapshot(parcelId);
            if (task == FieldCrewTaskKind.StabilizeGround &&
                parcel.Stability >= 95f)
            {
                reason = $"{parcel.DisplayName} already has fully secure ground.";
                return false;
            }

            if (task == FieldCrewTaskKind.RestoreHabitat &&
                parcel.AccessPolicy == ParcelAccessPolicy.Open)
            {
                reason = "Habitat work requires Guided Visits or Closed for Recovery.";
                return false;
            }

            if (task == FieldCrewTaskKind.EmergencyRecovery &&
                parcel.ScarSeverity <= 0)
            {
                reason = $"{parcel.DisplayName} has no damage waiting for repairs.";
                return false;
            }

            ParkResourceCost cost = CrewCost(task);
            if (!_economy.TrySpend(
                    cost,
                    EconomyReason.RestorationWork,
                    $"{ParkContentIds.FirstReopeningProgram}.crew.{task}",
                    out reason))
            {
                return false;
            }

            _crewTask = task;
            _crewParcelId = parcelId;
            _crewCompletesAtTick = currentTick + CrewDurationTicks(task);
            Record(
                currentTick,
                "crew-assigned",
                parcelId,
                $"Ranger crew assigned {CrewTaskName(task)} in {parcel.DisplayName}.");
            reason = string.Empty;
            return true;
        }

        public bool TrySetSurgeRoute(
            SurgeRoute route,
            long currentTick,
            out string reason)
        {
            if (!_active ||
                (_phase != FirstReopeningPhase.ForecastOne &&
                 _phase != FirstReopeningPhase.Recovery &&
                 _phase != FirstReopeningPhase.ForecastTwo))
            {
                reason = IsSurgeActive
                    ? "The diversion valve is locked while the surge is active."
                    : "No forecast steam surge can be diverted right now.";
                return false;
            }

            if (!Enum.IsDefined(typeof(SurgeRoute), route))
            {
                reason = "Choose Feed the Grid, Protect Visitor Ridge, or Protect Quiet Meadow.";
                return false;
            }

            if (_route == route)
            {
                reason = $"The steam diversion is already set to {RouteName(route)}.";
                return false;
            }

            _route = route;
            string parcelId = ShieldedParcel(route);
            Record(
                currentTick,
                "surge-route-changed",
                parcelId,
                route == SurgeRoute.Grid
                    ? "Steam diversion returned to Feed the Grid: full power, full surge pressure."
                    : $"{RouteName(route)} selected: gentler surge pressure, 2 power reserved, strain sent elsewhere.");
            reason = string.Empty;
            return true;
        }

        public FirstReopeningTickResult Tick(
            float deltaTime,
            long currentTick,
            int currentEruptions)
        {
            if (!_initialized || deltaTime <= 0f)
            {
                return default;
            }

            ApplyPassiveParcelChange(deltaTime);
            TickReopeningIncome(currentTick);

            bool crewCompleted = false;
            string crewMessage = string.Empty;
            if (_crewTask != FieldCrewTaskKind.None &&
                currentTick >= _crewCompletesAtTick)
            {
                FieldCrewTaskKind completedTask = _crewTask;
                string parcelId = _crewParcelId;
                CompleteCrewTask(completedTask, parcelId);
                crewCompleted = true;
                crewMessage =
                    $"{CrewTaskName(completedTask)} complete in {DisplayName(parcelId)}.";
                Record(
                    currentTick,
                    completedTask == FieldCrewTaskKind.EmergencyRecovery
                        ? "scar-repaired"
                        : "crew-completed",
                    parcelId,
                    crewMessage);
                _crewTask = FieldCrewTaskKind.None;
                _crewParcelId = string.Empty;
                _crewCompletesAtTick = 0;
            }

            if (!string.IsNullOrEmpty(_committedParcelId) &&
                _map.GetSnapshot(_committedParcelId).AccessPolicy ==
                ParcelAccessPolicy.Open)
            {
                _openOperationTicks++;
            }

            if (IsSurgeActive)
            {
                ApplyActiveSurgeDamage(deltaTime);
            }

            bool surgeStarted = false;
            string surgeStartMessage = string.Empty;
            bool surgeResolved = false;
            string surgeMessage = string.Empty;
            bool consequenceCreated = false;
            string consequenceMessage = string.Empty;

            if (_active && currentTick >= _phaseEndsAtTick)
            {
                if (_phase == FirstReopeningPhase.ForecastOne ||
                    _phase == FirstReopeningPhase.ForecastTwo)
                {
                    int surgeNumber =
                        _phase == FirstReopeningPhase.ForecastOne ? 1 : 2;
                    _phase = surgeNumber == 1
                        ? FirstReopeningPhase.SurgeOne
                        : FirstReopeningPhase.SurgeTwo;
                    _phaseEndsAtTick =
                        currentTick +
                        (surgeNumber == 1
                            ? ParkTuning.FirstReopeningFirstSurgeDurationTicks
                            : ParkTuning.FirstReopeningSecondSurgeDurationTicks);
                    _surgeBaselineEruptions = currentEruptions;
                    surgeStarted = true;
                    surgeStartMessage =
                        $"{SurgeName(surgeNumber)} is active. " +
                        $"{RouteName(_route)} is locked until the front passes.";
                    Record(
                        currentTick,
                        "surge-started",
                        ShieldedParcel(_route),
                        surgeStartMessage);
                }
                else if (_phase == FirstReopeningPhase.Recovery)
                {
                    _phase = FirstReopeningPhase.ForecastTwo;
                    _phaseEndsAtTick =
                        currentTick + ParkTuning.FirstReopeningLaterSurgeLeadTicks;
                    _route = SurgeRoute.Grid;
                }
                else if (IsSurgeActive)
                {
                    int surgeNumber =
                        _phase == FirstReopeningPhase.SurgeOne ? 1 : 2;
                    bool erupted = currentEruptions > _surgeBaselineEruptions;
                    ResolveSurge(
                        surgeNumber,
                        erupted,
                        currentTick,
                        out consequenceCreated,
                        out consequenceMessage);
                    surgeResolved = true;
                    surgeMessage =
                        $"{SurgeName(surgeNumber)} passed. " +
                        $"{_surgesResolved}/{ParkTuning.FirstReopeningSurgeCount} surges resolved.";
                    Record(
                        currentTick,
                        "surge-resolved",
                        _committedParcelId,
                        surgeMessage);
                }
            }

            bool certified = false;
            string certificationMessage = string.Empty;
            if (_active && CanCertify())
            {
                _active = false;
                _complete = true;
                _phase = FirstReopeningPhase.Complete;
                _phaseEndsAtTick = 0;
                _route = SurgeRoute.Grid;
                _economy.Credit(
                    ParkResourceKind.Cash,
                    180,
                    EconomyReason.ReopeningCertification,
                    ParkContentIds.FirstReopeningProgram);
                _economy.Credit(
                    ParkResourceKind.ConservationSparks,
                    2,
                    EconomyReason.ReopeningCertification,
                    ParkContentIds.FirstReopeningProgram);
                _economy.Credit(
                    ParkResourceKind.VoxelScrap,
                    3,
                    EconomyReason.ReopeningCertification,
                    ParkContentIds.FirstReopeningProgram);
                certified = true;
                certificationMessage =
                    $"FIRST TRAIL RESTORED: {DisplayName(_committedParcelId)} " +
                    "survived two surges and sustained a healthy Open Trail. +$180, +2 Conservation Credits, +3 Salvage.";
                Record(
                    currentTick,
                    "reopening-certified",
                    _committedParcelId,
                    certificationMessage);
            }

            return new FirstReopeningTickResult(
                crewCompleted,
                crewMessage,
                surgeStarted,
                surgeStartMessage,
                surgeResolved,
                surgeMessage,
                consequenceCreated,
                consequenceMessage,
                certified,
                certificationMessage,
                ActivePressurePerSecond());
        }

        public FirstReopeningSnapshot CreateSnapshot(long currentTick)
        {
            return new FirstReopeningSnapshot(
                _initialized,
                _active,
                _complete,
                _phase,
                _committedParcelId,
                _surgesResolved,
                SecondsRemaining(_phaseEndsAtTick, currentTick),
                _route,
                _crewTask,
                _crewParcelId,
                SecondsRemaining(_crewCompletesAtTick, currentTick),
                _openOperationTicks,
                _consequenceParcelId,
                _decisionSnapshots);
        }

        public FirstReopeningSaveState Capture()
        {
            FirstReopeningSaveState state = new FirstReopeningSaveState
            {
                Initialized = _initialized,
                Active = _active,
                Complete = _complete,
                LegacyCompleted = _legacyCompleted,
                Phase = (int)_phase,
                CommittedParcelId = _committedParcelId,
                SurgesResolved = _surgesResolved,
                PhaseEndsAtTick = _phaseEndsAtTick,
                SurgeRoute = (int)_route,
                LastDischargeParcelId = _lastDischargeParcelId,
                RepeatedDischargeCount = _repeatedDischargeCount,
                SurgeBaselineEruptions = _surgeBaselineEruptions,
                CrewTask = (int)_crewTask,
                CrewParcelId = _crewParcelId,
                CrewCompletesAtTick = _crewCompletesAtTick,
                NextIncomeTick = _nextIncomeTick,
                OpenOperationTicks = _openOperationTicks,
                ConsequenceParcelId = _consequenceParcelId
            };
            for (int i = 0; i < _decisionSnapshots.Count; i++)
            {
                RestorationDecisionSnapshot decision = _decisionSnapshots[i];
                state.Decisions.Add(new RestorationDecisionSaveState
                {
                    Tick = decision.Tick,
                    KindId = decision.KindId,
                    ParcelId = decision.ParcelId,
                    Summary = decision.Summary
                });
            }

            return state;
        }

        public void Restore(
            FirstReopeningSaveState state,
            bool basinCertified,
            int objectiveIndex,
            long currentTick)
        {
            _decisionSnapshots.Clear();
            if (state == null || !state.Initialized)
            {
                if (objectiveIndex > 10)
                {
                    CompleteLegacy(currentTick);
                }
                else if (basinCertified)
                {
                    Reset();
                    Begin(currentTick);
                }
                else
                {
                    Reset();
                }

                return;
            }

            _initialized = true;
            _active = state.Active && !state.Complete;
            _complete = state.Complete;
            _legacyCompleted = state.LegacyCompleted;
            _phase = Enum.IsDefined(typeof(FirstReopeningPhase), state.Phase)
                ? (FirstReopeningPhase)state.Phase
                : FirstReopeningPhase.Locked;
            _committedParcelId = state.CommittedParcelId ?? string.Empty;
            _surgesResolved = Mathf.Clamp(
                state.SurgesResolved,
                0,
                ParkTuning.FirstReopeningSurgeCount);
            _phaseEndsAtTick = Math.Max(0, state.PhaseEndsAtTick);
            _route = Enum.IsDefined(typeof(SurgeRoute), state.SurgeRoute)
                ? (SurgeRoute)state.SurgeRoute
                : SurgeRoute.Grid;
            _lastDischargeParcelId = state.LastDischargeParcelId ?? string.Empty;
            _repeatedDischargeCount = Mathf.Max(0, state.RepeatedDischargeCount);
            _surgeBaselineEruptions = Mathf.Max(0, state.SurgeBaselineEruptions);
            _crewTask = Enum.IsDefined(typeof(FieldCrewTaskKind), state.CrewTask)
                ? (FieldCrewTaskKind)state.CrewTask
                : FieldCrewTaskKind.None;
            _crewParcelId = state.CrewParcelId ?? string.Empty;
            _crewCompletesAtTick = Math.Max(0, state.CrewCompletesAtTick);
            _nextIncomeTick = state.NextIncomeTick > 0
                ? state.NextIncomeTick
                : currentTick + ParkTuning.FirstReopeningIncomeIntervalTicks;
            _openOperationTicks = Math.Max(0, state.OpenOperationTicks);
            _consequenceParcelId = state.ConsequenceParcelId ?? string.Empty;

            if (state.Decisions != null)
            {
                for (int i = 0; i < state.Decisions.Count; i++)
                {
                    RestorationDecisionSaveState decision = state.Decisions[i];
                    if (decision == null)
                    {
                        continue;
                    }

                    _decisionSnapshots.Add(new RestorationDecisionSnapshot(
                        decision.Tick,
                        decision.KindId,
                        decision.ParcelId,
                        decision.Summary));
                }
            }

            if (_complete && string.IsNullOrEmpty(_committedParcelId))
            {
                _committedParcelId = ParkContentIds.VisitorRidgeParcel;
            }

            if (_active &&
                _phaseEndsAtTick <= 0 &&
                _phase != FirstReopeningPhase.Commitment &&
                _phase != FirstReopeningPhase.Certification)
            {
                _phase = string.IsNullOrEmpty(_committedParcelId)
                    ? FirstReopeningPhase.Commitment
                    : FirstReopeningPhase.ForecastOne;
                _phaseEndsAtTick =
                    _phase == FirstReopeningPhase.Commitment
                        ? 0
                        : currentTick + ParkTuning.FirstReopeningFirstSurgeLeadTicks;
            }
        }

        public static bool TryValidate(
            FirstReopeningSaveState state,
            ParkMapDefinition map,
            out string error)
        {
            if (state == null || !state.Initialized)
            {
                error = string.Empty;
                return true;
            }

            if (state.StateVersion != 1 ||
                !Enum.IsDefined(typeof(FirstReopeningPhase), state.Phase) ||
                !Enum.IsDefined(typeof(SurgeRoute), state.SurgeRoute) ||
                !Enum.IsDefined(typeof(FieldCrewTaskKind), state.CrewTask))
            {
                error = "First Reopening contains an unknown state or action value.";
                return false;
            }

            if (!IsKnownOptionalParcel(state.CommittedParcelId, map) ||
                !IsKnownOptionalParcel(state.LastDischargeParcelId, map) ||
                !IsKnownOptionalParcel(state.CrewParcelId, map) ||
                !IsKnownOptionalParcel(state.ConsequenceParcelId, map))
            {
                error = "First Reopening references an unknown parcel.";
                return false;
            }

            if (state.SurgesResolved < 0 ||
                state.SurgesResolved > ParkTuning.FirstReopeningSurgeCount ||
                state.PhaseEndsAtTick < 0 ||
                state.CrewCompletesAtTick < 0 ||
                state.NextIncomeTick < 0 ||
                state.OpenOperationTicks < 0 ||
                state.RepeatedDischargeCount < 0)
            {
                error = "First Reopening contains an invalid timer or counter.";
                return false;
            }

            if ((FieldCrewTaskKind)state.CrewTask != FieldCrewTaskKind.None &&
                string.IsNullOrWhiteSpace(state.CrewParcelId))
            {
                error = "An active field-crew task must name its parcel.";
                return false;
            }

            if (state.Complete &&
                state.SurgesResolved < ParkTuning.FirstReopeningSurgeCount &&
                !state.LegacyCompleted)
            {
                error = "A completed First Reopening must resolve both surges.";
                return false;
            }

            if (state.Decisions != null)
            {
                if (state.Decisions.Count > DecisionHistoryLimit)
                {
                    error = "First Reopening decision history exceeds its limit.";
                    return false;
                }

                for (int i = 0; i < state.Decisions.Count; i++)
                {
                    RestorationDecisionSaveState decision = state.Decisions[i];
                    if (decision == null ||
                        decision.Tick < 0 ||
                        string.IsNullOrWhiteSpace(decision.KindId) ||
                        !IsKnownOptionalParcel(decision.ParcelId, map))
                    {
                        error = $"First Reopening decision {i} is invalid.";
                        return false;
                    }
                }
            }

            error = string.Empty;
            return true;
        }

        public static ParkResourceCost CrewCost(FieldCrewTaskKind task)
        {
            switch (task)
            {
                case FieldCrewTaskKind.StabilizeGround:
                    return new ParkResourceCost(60);
                case FieldCrewTaskKind.RestoreHabitat:
                    return new ParkResourceCost(50);
                case FieldCrewTaskKind.EmergencyRecovery:
                    return new ParkResourceCost(80, scrap: 2);
                default:
                    return new ParkResourceCost(0);
            }
        }

        public static int CrewDurationTicks(FieldCrewTaskKind task)
        {
            switch (task)
            {
                case FieldCrewTaskKind.StabilizeGround:
                    return 150;
                case FieldCrewTaskKind.RestoreHabitat:
                    return 180;
                case FieldCrewTaskKind.EmergencyRecovery:
                    return 200;
                default:
                    return 0;
            }
        }

        public static string CrewTaskName(FieldCrewTaskKind task)
        {
            switch (task)
            {
                case FieldCrewTaskKind.StabilizeGround:
                    return "Shore Up Ground";
                case FieldCrewTaskKind.RestoreHabitat:
                    return "Replant Habitat";
                case FieldCrewTaskKind.EmergencyRecovery:
                    return "Clear Steam Damage";
                default:
                    return "Idle";
            }
        }

        public static string PolicyName(ParcelAccessPolicy policy)
        {
            switch (policy)
            {
                case ParcelAccessPolicy.Open:
                    return "Open Trail";
                case ParcelAccessPolicy.Restricted:
                    return "Guided Visits";
                case ParcelAccessPolicy.Closed:
                    return "Closed for Recovery";
                default:
                    return "Unset";
            }
        }

        public static string RouteName(SurgeRoute route)
        {
            switch (route)
            {
                case SurgeRoute.ShieldVisitorRidge:
                    return "Protect Visitor Ridge";
                case SurgeRoute.ShieldQuietMeadow:
                    return "Protect Quiet Meadow";
                default:
                    return "Feed the Grid";
            }
        }

        private bool IsSurgeActive =>
            _phase == FirstReopeningPhase.SurgeOne ||
            _phase == FirstReopeningPhase.SurgeTwo;

        private void ApplyPassiveParcelChange(float deltaTime)
        {
            ApplyPassiveParcelChange(ParkContentIds.VisitorRidgeParcel, deltaTime);
            ApplyPassiveParcelChange(ParkContentIds.QuietMeadowParcel, deltaTime);
        }

        private void ApplyPassiveParcelChange(string parcelId, float deltaTime)
        {
            ParcelAccessPolicy policy = _map.GetSnapshot(parcelId).AccessPolicy;
            switch (policy)
            {
                case ParcelAccessPolicy.Closed:
                    _map.ApplyMetricDelta(
                        parcelId,
                        0.015f * deltaTime,
                        0.025f * deltaTime,
                        -0.05f * deltaTime);
                    break;
                case ParcelAccessPolicy.Restricted:
                    _map.ApplyMetricDelta(
                        parcelId,
                        0f,
                        0.006f * deltaTime,
                        0.018f * deltaTime);
                    break;
                case ParcelAccessPolicy.Open:
                    _map.ApplyMetricDelta(
                        parcelId,
                        -0.012f * deltaTime,
                        -0.024f * deltaTime,
                        0.06f * deltaTime);
                    break;
            }
        }

        private void TickReopeningIncome(long currentTick)
        {
            if (currentTick < _nextIncomeTick)
            {
                return;
            }

            _nextIncomeTick =
                currentTick + ParkTuning.FirstReopeningIncomeIntervalTicks;
            if (string.IsNullOrEmpty(_committedParcelId) ||
                _map.GetSnapshot(_committedParcelId).AccessPolicy !=
                ParcelAccessPolicy.Open)
            {
                return;
            }

            int income = string.Equals(
                _committedParcelId,
                ParkContentIds.VisitorRidgeParcel,
                StringComparison.Ordinal)
                ? 22
                : 14;
            _economy.Credit(
                ParkResourceKind.Cash,
                income,
                EconomyReason.ReopeningIncome,
                _committedParcelId);
        }

        private void CompleteCrewTask(
            FieldCrewTaskKind task,
            string parcelId)
        {
            switch (task)
            {
                case FieldCrewTaskKind.StabilizeGround:
                    _map.ApplyMetricDelta(parcelId, 18f, -4f, 6f);
                    break;
                case FieldCrewTaskKind.RestoreHabitat:
                    _map.ApplyMetricDelta(parcelId, 0f, 16f, -12f);
                    break;
                case FieldCrewTaskKind.EmergencyRecovery:
                    _map.ApplyMetricDelta(parcelId, 20f, 8f, -12f);
                    _map.ClearRepairBacklog(parcelId);
                    break;
            }
        }

        private void ApplyActiveSurgeDamage(float deltaTime)
        {
            int surgeNumber =
                _phase == FirstReopeningPhase.SurgeOne ? 1 : 2;
            ApplyActiveSurgeDamage(
                ParkContentIds.VisitorRidgeParcel,
                surgeNumber == 1 ? 0.50f : 0.75f,
                deltaTime);
            ApplyActiveSurgeDamage(
                ParkContentIds.QuietMeadowParcel,
                surgeNumber == 1 ? 0.30f : 0.45f,
                deltaTime);
        }

        private void ApplyActiveSurgeDamage(
            string parcelId,
            float baseLossPerSecond,
            float deltaTime)
        {
            ParcelSnapshot parcel = _map.GetSnapshot(parcelId);
            float accessMultiplier;
            switch (parcel.AccessPolicy)
            {
                case ParcelAccessPolicy.Open:
                    accessMultiplier = 1.25f;
                    break;
                case ParcelAccessPolicy.Closed:
                    accessMultiplier = 0.75f;
                    break;
                default:
                    accessMultiplier = 1f;
                    break;
            }

            string shielded = ShieldedParcel(_route);
            string discharge = string.IsNullOrEmpty(shielded)
                ? string.Empty
                : OtherCandidate(shielded);
            float routeMultiplier = string.Equals(
                    parcelId,
                    shielded,
                    StringComparison.Ordinal)
                ? 0.25f
                : string.Equals(parcelId, discharge, StringComparison.Ordinal)
                    ? 1.25f
                    : 1f;
            _map.ApplyMetricDelta(
                parcelId,
                -baseLossPerSecond * accessMultiplier * routeMultiplier * deltaTime,
                0f,
                0f);
        }

        private float ActivePressurePerSecond()
        {
            if (!IsSurgeActive)
            {
                return 0f;
            }

            if (_route != SurgeRoute.Grid)
            {
                return 0.75f;
            }

            return _phase == FirstReopeningPhase.SurgeOne ? 2.5f : 3.5f;
        }

        private void ResolveSurge(
            int surgeNumber,
            bool erupted,
            long currentTick,
            out bool consequenceCreated,
            out string consequenceMessage)
        {
            consequenceCreated = false;
            consequenceMessage = string.Empty;
            string shielded = ShieldedParcel(_route);
            string discharge = string.IsNullOrEmpty(shielded)
                ? string.Empty
                : OtherCandidate(shielded);
            if (!string.IsNullOrEmpty(discharge))
            {
                _map.ApplyMetricDelta(
                    discharge,
                    0f,
                    surgeNumber == 1 ? -6f : -10f,
                    surgeNumber == 1 ? 8f : 12f);
                if (string.Equals(
                        discharge,
                        _lastDischargeParcelId,
                        StringComparison.Ordinal))
                {
                    _repeatedDischargeCount++;
                }
                else
                {
                    _lastDischargeParcelId = discharge;
                    _repeatedDischargeCount = 1;
                }
            }

            if (erupted && !string.IsNullOrEmpty(_committedParcelId))
            {
                _map.ApplyMetricDelta(
                    _committedParcelId,
                    surgeNumber == 1 ? -12f : -15f,
                    surgeNumber == 1 ? -4f : -8f,
                    10f);
            }

            ParcelSnapshot committed = string.IsNullOrEmpty(_committedParcelId)
                ? default
                : _map.GetSnapshot(_committedParcelId);
            string scarParcel = string.Empty;
            if (!string.IsNullOrEmpty(_committedParcelId) &&
                committed.Stability < 35f)
            {
                scarParcel = _committedParcelId;
            }
            else if (_repeatedDischargeCount >= 2)
            {
                scarParcel = _lastDischargeParcelId;
            }
            else if (erupted &&
                     !string.IsNullOrEmpty(_committedParcelId) &&
                     committed.AccessPolicy != ParcelAccessPolicy.Closed)
            {
                scarParcel = _committedParcelId;
            }

            if (!string.IsNullOrEmpty(scarParcel))
            {
                bool newScar = _map.AddRepairBacklog(scarParcel);
                _map.SetAccessPolicy(scarParcel, ParcelAccessPolicy.Closed);
                if (string.IsNullOrEmpty(_consequenceParcelId))
                {
                    _consequenceParcelId = scarParcel;
                }

                consequenceCreated = newScar;
                consequenceMessage =
                    $"Steam scars in {DisplayName(scarParcel)} now need repairs. " +
                    "Choose Closed for Recovery and send the crew to Clear Steam Damage.";
                Record(
                    currentTick,
                    "restoration-consequence",
                    scarParcel,
                    consequenceMessage);
            }

            _surgesResolved++;
            _route = SurgeRoute.Grid;
            if (_surgesResolved < ParkTuning.FirstReopeningSurgeCount)
            {
                _phase = FirstReopeningPhase.ForecastTwo;
                _phaseEndsAtTick =
                    currentTick + ParkTuning.FirstReopeningLaterSurgeLeadTicks;
            }
            else
            {
                _phase = FirstReopeningPhase.Certification;
                _phaseEndsAtTick = 0;
            }
        }

        private bool CanCertify()
        {
            if (_phase != FirstReopeningPhase.Certification ||
                _surgesResolved < ParkTuning.FirstReopeningSurgeCount ||
                string.IsNullOrEmpty(_committedParcelId) ||
                _crewTask != FieldCrewTaskKind.None ||
                _openOperationTicks < ParkTuning.FirstReopeningRequiredOpenTicks)
            {
                return false;
            }

            ParcelSnapshot parcel = _map.GetSnapshot(_committedParcelId);
            return parcel.AccessPolicy == ParcelAccessPolicy.Open &&
                   parcel.Stability >= ParkTuning.FirstReopeningOpeningStability &&
                   parcel.Habitat >= ParkTuning.FirstReopeningCertificationHabitat &&
                   parcel.Disturbance <=
                   ParkTuning.FirstReopeningCertificationDisturbance &&
                   parcel.ScarSeverity <= 0;
        }

        private void CompleteLegacy(long currentTick)
        {
            Reset();
            _initialized = true;
            _complete = true;
            _legacyCompleted = true;
            _phase = FirstReopeningPhase.Complete;
            _committedParcelId = ParkContentIds.VisitorRidgeParcel;
            _surgesResolved = ParkTuning.FirstReopeningSurgeCount;
            _openOperationTicks = ParkTuning.FirstReopeningRequiredOpenTicks;
            _map.SetAccessPolicy(ParkContentIds.TrailheadParcel, ParcelAccessPolicy.Open);
            _map.SetAccessPolicy(ParkContentIds.VisitorRidgeParcel, ParcelAccessPolicy.Open);
            _map.SetAccessPolicy(ParkContentIds.QuietMeadowParcel, ParcelAccessPolicy.Restricted);
            Record(
                currentTick,
                "legacy-reopening-complete",
                _committedParcelId,
                "Existing post-certification progress was grandfathered into First Reopening.");
        }

        private void Reset()
        {
            _initialized = false;
            _active = false;
            _complete = false;
            _legacyCompleted = false;
            _phase = FirstReopeningPhase.Locked;
            _committedParcelId = string.Empty;
            _surgesResolved = 0;
            _phaseEndsAtTick = 0;
            _route = SurgeRoute.Grid;
            _lastDischargeParcelId = string.Empty;
            _repeatedDischargeCount = 0;
            _surgeBaselineEruptions = 0;
            _crewTask = FieldCrewTaskKind.None;
            _crewParcelId = string.Empty;
            _crewCompletesAtTick = 0;
            _nextIncomeTick = 0;
            _openOperationTicks = 0;
            _consequenceParcelId = string.Empty;
            _decisionSnapshots.Clear();
        }

        private void Record(
            long tick,
            string kindId,
            string parcelId,
            string summary)
        {
            _decisionSnapshots.Insert(
                0,
                new RestorationDecisionSnapshot(tick, kindId, parcelId, summary));
            while (_decisionSnapshots.Count > DecisionHistoryLimit)
            {
                _decisionSnapshots.RemoveAt(_decisionSnapshots.Count - 1);
            }
        }

        private static bool IsCandidateParcel(string parcelId)
        {
            return string.Equals(
                       parcelId,
                       ParkContentIds.VisitorRidgeParcel,
                       StringComparison.Ordinal) ||
                   string.Equals(
                       parcelId,
                       ParkContentIds.QuietMeadowParcel,
                       StringComparison.Ordinal);
        }

        private static bool IsKnownOptionalParcel(
            string parcelId,
            ParkMapDefinition map)
        {
            return string.IsNullOrWhiteSpace(parcelId) ||
                   map.TryGetParcel(parcelId, out _);
        }

        private static string OtherCandidate(string parcelId)
        {
            return string.Equals(
                parcelId,
                ParkContentIds.VisitorRidgeParcel,
                StringComparison.Ordinal)
                ? ParkContentIds.QuietMeadowParcel
                : ParkContentIds.VisitorRidgeParcel;
        }

        private static string ShieldedParcel(SurgeRoute route)
        {
            switch (route)
            {
                case SurgeRoute.ShieldVisitorRidge:
                    return ParkContentIds.VisitorRidgeParcel;
                case SurgeRoute.ShieldQuietMeadow:
                    return ParkContentIds.QuietMeadowParcel;
                default:
                    return string.Empty;
            }
        }

        private static string DisplayName(string parcelId)
        {
            if (string.Equals(
                    parcelId,
                    ParkContentIds.VisitorRidgeParcel,
                    StringComparison.Ordinal))
            {
                return "Visitor Ridge";
            }

            if (string.Equals(
                    parcelId,
                    ParkContentIds.QuietMeadowParcel,
                    StringComparison.Ordinal))
            {
                return "Quiet Meadow";
            }

            return "the park";
        }

        private static string SurgeName(int surgeNumber)
        {
            return surgeNumber == 1 ? "STEAM PULSE" : "FAULT REBOUND";
        }

        private static float SecondsRemaining(long endTick, long currentTick)
        {
            if (endTick <= 0 || currentTick >= endTick)
            {
                return 0f;
            }

            return (endTick - currentTick) * ParkTuning.SimulationStep;
        }
    }
}

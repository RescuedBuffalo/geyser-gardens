using System;
using UnityEngine;

namespace GeyserGardens.Core
{
    public enum FirstMeadowProjectKind
    {
        None = 0,
        WakeTheSpring = 1,
        BringBackTheForage = 2,
        RaiseAWindbreak = 3,
        OpenScreenedTrail = 4
    }

    public enum FirstMeadowHerdState
    {
        Absent = 0,
        SignsNearby = 1,
        ScoutsReturning = 2,
        CottonwoodHerdSettling = 3,
        AtHome = 4
    }

    [Serializable]
    public sealed class FirstMeadowSaveState
    {
        public bool Initialized;
        public bool Complete;
        public int ActiveProject;
        public long ProjectStartTick;
        public long ProjectEndTick;
        public float SpringProgress;
        public float ForageProgress;
        public float WindbreakProgress;
        public float TrailProgress;
    }

    public readonly struct FirstMeadowSnapshot
    {
        public FirstMeadowSnapshot(
            bool initialized,
            bool complete,
            FirstMeadowProjectKind activeProject,
            float springProgress,
            float forageProgress,
            float windbreakProgress,
            float trailProgress,
            float activeSecondsRemaining)
        {
            Initialized = initialized;
            Complete = complete;
            ActiveProject = activeProject;
            SpringProgress = Mathf.Clamp01(springProgress);
            ForageProgress = Mathf.Clamp01(forageProgress);
            WindbreakProgress = Mathf.Clamp01(windbreakProgress);
            TrailProgress = Mathf.Clamp01(trailProgress);
            ActiveSecondsRemaining = Mathf.Max(0f, activeSecondsRemaining);
        }

        public bool Initialized { get; }
        public bool Complete { get; }
        public bool IsActive => Initialized && !Complete;
        public FirstMeadowProjectKind ActiveProject { get; }
        public float SpringProgress { get; }
        public float ForageProgress { get; }
        public float WindbreakProgress { get; }
        public float TrailProgress { get; }
        public float ActiveSecondsRemaining { get; }
        public int LandProjectsCompleted =>
            (SpringProgress >= 1f ? 1 : 0) +
            (ForageProgress >= 1f ? 1 : 0) +
            (WindbreakProgress >= 1f ? 1 : 0);
        public int ProjectsCompleted =>
            LandProjectsCompleted + (TrailProgress >= 1f ? 1 : 0);
        public bool CanOpenTrail => LandProjectsCompleted >= 3;
        public int HerdMemberCount =>
            LandProjectsCompleted < 2
                ? 0
                : LandProjectsCompleted == 2
                    ? 2
                    : 5;
        public FirstMeadowHerdState HerdState =>
            Complete
                ? FirstMeadowHerdState.AtHome
                : LandProjectsCompleted == 0
                    ? FirstMeadowHerdState.Absent
                    : LandProjectsCompleted == 1
                        ? FirstMeadowHerdState.SignsNearby
                        : LandProjectsCompleted == 2
                            ? FirstMeadowHerdState.ScoutsReturning
                            : FirstMeadowHerdState.CottonwoodHerdSettling;

        public float ProgressFor(FirstMeadowProjectKind project)
        {
            switch (project)
            {
                case FirstMeadowProjectKind.WakeTheSpring:
                    return SpringProgress;
                case FirstMeadowProjectKind.BringBackTheForage:
                    return ForageProgress;
                case FirstMeadowProjectKind.RaiseAWindbreak:
                    return WindbreakProgress;
                case FirstMeadowProjectKind.OpenScreenedTrail:
                    return TrailProgress;
                default:
                    return 0f;
            }
        }
    }

    public readonly struct FirstMeadowTickResult
    {
        public FirstMeadowTickResult(
            FirstMeadowProjectKind completedProject,
            int previousHerdSize,
            int herdSize,
            bool meadowComplete)
        {
            CompletedProject = completedProject;
            PreviousHerdSize = previousHerdSize;
            HerdSize = herdSize;
            MeadowComplete = meadowComplete;
        }

        public FirstMeadowProjectKind CompletedProject { get; }
        public int PreviousHerdSize { get; }
        public int HerdSize { get; }
        public bool ProjectCompleted =>
            CompletedProject != FirstMeadowProjectKind.None;
        public bool HerdChanged => PreviousHerdSize != HerdSize;
        public bool MeadowComplete { get; }
    }

    public sealed class FirstMeadowSystem
    {
        private bool _initialized;
        private bool _complete;
        private FirstMeadowProjectKind _activeProject;
        private long _projectStartTick;
        private long _projectEndTick;
        private float _springProgress;
        private float _forageProgress;
        private float _windbreakProgress;
        private float _trailProgress;

        public bool IsComplete => _complete;

        public void BeginNewGame()
        {
            _initialized = true;
            _complete = false;
            _activeProject = FirstMeadowProjectKind.None;
            _projectStartTick = 0;
            _projectEndTick = 0;
            _springProgress = 0f;
            _forageProgress = 0f;
            _windbreakProgress = 0f;
            _trailProgress = 0f;
        }

        public void CompleteForExistingCampaign()
        {
            _initialized = true;
            _complete = true;
            _activeProject = FirstMeadowProjectKind.None;
            _projectStartTick = 0;
            _projectEndTick = 0;
            _springProgress = 1f;
            _forageProgress = 1f;
            _windbreakProgress = 1f;
            _trailProgress = 1f;
        }

        public bool TryStartProject(
            FirstMeadowProjectKind project,
            long currentTick,
            out string reason)
        {
            if (!_initialized || _complete)
            {
                reason = "The Cottonwood Herd has already reclaimed this meadow.";
                return false;
            }

            if (!Enum.IsDefined(typeof(FirstMeadowProjectKind), project) ||
                project == FirstMeadowProjectKind.None)
            {
                reason = "Choose a place in the meadow that still needs care.";
                return false;
            }

            if (_activeProject != FirstMeadowProjectKind.None)
            {
                reason =
                    $"{ProjectName(_activeProject)} is already underway. Stay with the crew until the work is done.";
                return false;
            }

            FirstMeadowSnapshot snapshot = CreateSnapshot(currentTick);
            if (snapshot.ProgressFor(project) >= 1f)
            {
                reason = $"{ProjectName(project)} is already complete.";
                return false;
            }

            if (project == FirstMeadowProjectKind.OpenScreenedTrail &&
                !snapshot.CanOpenTrail)
            {
                reason =
                    "Let the spring, forage, and shelter recover before people return.";
                return false;
            }

            _activeProject = project;
            _projectStartTick = Math.Max(0, currentTick);
            _projectEndTick = _projectStartTick + DurationTicks(project);
            reason = string.Empty;
            return true;
        }

        public FirstMeadowTickResult Tick(long currentTick)
        {
            if (_activeProject == FirstMeadowProjectKind.None ||
                _complete)
            {
                return default;
            }

            int previousHerdSize = HerdSizeForLandProjects(
                StoredLandProjectsCompleted());
            float progress = _projectEndTick <= _projectStartTick
                ? 1f
                : Mathf.InverseLerp(
                    _projectStartTick,
                    _projectEndTick,
                    currentTick);
            SetProgress(
                _activeProject,
                Mathf.Max(ProgressFor(_activeProject), progress));
            if (currentTick < _projectEndTick)
            {
                return default;
            }

            FirstMeadowProjectKind completedProject = _activeProject;
            SetProgress(completedProject, 1f);
            _activeProject = FirstMeadowProjectKind.None;
            _projectStartTick = 0;
            _projectEndTick = 0;
            FirstMeadowSnapshot after = CreateSnapshot(currentTick);
            _complete = after.ProjectsCompleted >= 4;
            after = CreateSnapshot(currentTick);
            return new FirstMeadowTickResult(
                completedProject,
                previousHerdSize,
                after.HerdMemberCount,
                _complete);
        }

        public FirstMeadowSnapshot CreateSnapshot(long currentTick)
        {
            float activeProgress = _activeProject == FirstMeadowProjectKind.None
                ? 0f
                : _projectEndTick <= _projectStartTick
                    ? 1f
                    : Mathf.InverseLerp(
                        _projectStartTick,
                        _projectEndTick,
                        currentTick);
            float spring = _activeProject == FirstMeadowProjectKind.WakeTheSpring
                ? Mathf.Max(_springProgress, activeProgress)
                : _springProgress;
            float forage =
                _activeProject == FirstMeadowProjectKind.BringBackTheForage
                    ? Mathf.Max(_forageProgress, activeProgress)
                    : _forageProgress;
            float windbreak =
                _activeProject == FirstMeadowProjectKind.RaiseAWindbreak
                    ? Mathf.Max(_windbreakProgress, activeProgress)
                    : _windbreakProgress;
            float trail =
                _activeProject == FirstMeadowProjectKind.OpenScreenedTrail
                    ? Mathf.Max(_trailProgress, activeProgress)
                    : _trailProgress;
            return new FirstMeadowSnapshot(
                _initialized,
                _complete,
                _activeProject,
                spring,
                forage,
                windbreak,
                trail,
                (_projectEndTick - currentTick) * ParkTuning.SimulationStep);
        }

        public FirstMeadowSaveState Capture()
        {
            return new FirstMeadowSaveState
            {
                Initialized = _initialized,
                Complete = _complete,
                ActiveProject = (int)_activeProject,
                ProjectStartTick = _projectStartTick,
                ProjectEndTick = _projectEndTick,
                SpringProgress = _springProgress,
                ForageProgress = _forageProgress,
                WindbreakProgress = _windbreakProgress,
                TrailProgress = _trailProgress
            };
        }

        public void Restore(FirstMeadowSaveState state, long currentTick)
        {
            if (state == null || !state.Initialized)
            {
                CompleteForExistingCampaign();
                return;
            }

            _initialized = true;
            _complete = state.Complete;
            _activeProject = Enum.IsDefined(
                typeof(FirstMeadowProjectKind),
                state.ActiveProject)
                ? (FirstMeadowProjectKind)state.ActiveProject
                : FirstMeadowProjectKind.None;
            _projectStartTick = Math.Max(0, state.ProjectStartTick);
            _projectEndTick = Math.Max(_projectStartTick, state.ProjectEndTick);
            _springProgress = Mathf.Clamp01(state.SpringProgress);
            _forageProgress = Mathf.Clamp01(state.ForageProgress);
            _windbreakProgress = Mathf.Clamp01(state.WindbreakProgress);
            _trailProgress = Mathf.Clamp01(state.TrailProgress);
            if (_complete)
            {
                CompleteForExistingCampaign();
            }
            else if (_activeProject != FirstMeadowProjectKind.None &&
                     currentTick >= _projectEndTick)
            {
                Tick(currentTick);
            }
        }

        public static bool TryValidate(
            FirstMeadowSaveState state,
            out string error)
        {
            if (state == null)
            {
                error = "First Meadow state is missing.";
                return false;
            }

            if (!Enum.IsDefined(
                    typeof(FirstMeadowProjectKind),
                    state.ActiveProject))
            {
                error = "First Meadow has an unknown active project.";
                return false;
            }

            if (state.ProjectStartTick < 0 ||
                state.ProjectEndTick < state.ProjectStartTick)
            {
                error = "First Meadow has an invalid project timeline.";
                return false;
            }

            if (!InUnitRange(state.SpringProgress) ||
                !InUnitRange(state.ForageProgress) ||
                !InUnitRange(state.WindbreakProgress) ||
                !InUnitRange(state.TrailProgress))
            {
                error = "First Meadow progress must stay between zero and one.";
                return false;
            }

            error = string.Empty;
            return true;
        }

        public static string ProjectName(FirstMeadowProjectKind project)
        {
            switch (project)
            {
                case FirstMeadowProjectKind.WakeTheSpring:
                    return "Free Buffalo Creek";
                case FirstMeadowProjectKind.BringBackTheForage:
                    return "Seed the Grazing Ground";
                case FirstMeadowProjectKind.RaiseAWindbreak:
                    return "Shelter the Winter Range";
                case FirstMeadowProjectKind.OpenScreenedTrail:
                    return "Open Randy's Screened Path";
                default:
                    return "Buffalo Plains Work";
            }
        }

        private static long DurationTicks(FirstMeadowProjectKind project)
        {
            float seconds;
            switch (project)
            {
                case FirstMeadowProjectKind.WakeTheSpring:
                    seconds = 11f;
                    break;
                case FirstMeadowProjectKind.BringBackTheForage:
                    seconds = 9f;
                    break;
                case FirstMeadowProjectKind.RaiseAWindbreak:
                    seconds = 10f;
                    break;
                case FirstMeadowProjectKind.OpenScreenedTrail:
                    seconds = 9f;
                    break;
                default:
                    seconds = ParkTuning.SimulationStep;
                    break;
            }

            return Math.Max(
                1,
                Mathf.RoundToInt(seconds / ParkTuning.SimulationStep));
        }

        private float ProgressFor(FirstMeadowProjectKind project)
        {
            switch (project)
            {
                case FirstMeadowProjectKind.WakeTheSpring:
                    return _springProgress;
                case FirstMeadowProjectKind.BringBackTheForage:
                    return _forageProgress;
                case FirstMeadowProjectKind.RaiseAWindbreak:
                    return _windbreakProgress;
                case FirstMeadowProjectKind.OpenScreenedTrail:
                    return _trailProgress;
                default:
                    return 0f;
            }
        }

        private void SetProgress(
            FirstMeadowProjectKind project,
            float progress)
        {
            progress = Mathf.Clamp01(progress);
            switch (project)
            {
                case FirstMeadowProjectKind.WakeTheSpring:
                    _springProgress = progress;
                    break;
                case FirstMeadowProjectKind.BringBackTheForage:
                    _forageProgress = progress;
                    break;
                case FirstMeadowProjectKind.RaiseAWindbreak:
                    _windbreakProgress = progress;
                    break;
                case FirstMeadowProjectKind.OpenScreenedTrail:
                    _trailProgress = progress;
                    break;
            }
        }

        private static bool InUnitRange(float value)
        {
            return !float.IsNaN(value) && value >= 0f && value <= 1f;
        }

        private int StoredLandProjectsCompleted()
        {
            return (_springProgress >= 1f ? 1 : 0) +
                   (_forageProgress >= 1f ? 1 : 0) +
                   (_windbreakProgress >= 1f ? 1 : 0);
        }

        private static int HerdSizeForLandProjects(int projects)
        {
            return projects < 2 ? 0 : projects == 2 ? 2 : 5;
        }
    }
}

using System.Collections.Generic;
using GeyserGardens.Core;
using GeyserGardens.Presentation.UI;
using GeyserGardens.Runtime;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace GeyserGardens.Presentation
{
    public sealed class ParkHud : MonoBehaviour
    {
        private readonly Dictionary<BuildKind, Button> _buildButtons =
            new Dictionary<BuildKind, Button>();
        private readonly Dictionary<ResearchUpgrade, Button> _researchButtons =
            new Dictionary<ResearchUpgrade, Button>();
        private readonly Dictionary<string, Text> _parcelStatusTexts =
            new Dictionary<string, Text>();
        private readonly Dictionary<string, Button> _commitButtons =
            new Dictionary<string, Button>();
        private readonly Dictionary<
            string,
            Dictionary<ParcelAccessPolicy, Button>> _policyButtons =
            new Dictionary<string, Dictionary<ParcelAccessPolicy, Button>>();
        private readonly Dictionary<FieldCrewTaskKind, Button> _crewTaskButtons =
            new Dictionary<FieldCrewTaskKind, Button>();
        private readonly Dictionary<SurgeRoute, Button> _surgeRouteButtons =
            new Dictionary<SurgeRoute, Button>();
        private readonly List<string> _eventLines = new List<string>();

        private ParkWorld _world;
        private Font _font;
        private ParkUiFactory _ui;
        private ParkHudShellView _shellView;
        private TopStatusBarView _topStatusBar;
        private LeftNavigationView _leftNavigation;
        private BuildDrawerView _buildDrawer;
        private PriorityRailView _priorityRail;
        private ContextStripView _contextStrip;
        private SystemMenuView _systemMenu;
        private LivingYellowstoneManagementView _livingYellowstoneView;
        private GeothermalManagementView _geothermalView;
        private ControlledAccessManagementView _controlledAccessView;
        private RewildingManagementView _rewildingView;
        private AnimalLivesView _animalLivesView;
        private FieldGuideView _fieldGuide;
        private CompactTooltipView _tooltipView;
        private RectTransform _canvasRect;
        private Text _pressureText;
        private Image _pressureFill;
        private Text _powerText;
        private Text _resourcesText;
        private Text _timeText;
        private Text _objectiveText;
        private Text _hintText;
        private Text _tutorialHeaderText;
        private Text _tutorialProgressText;
        private Text _operationsText;
        private Text _eventText;
        private Text _stewardshipSubtitleText;
        private Text _stewardshipStateText;
        private Text _crewTargetText;
        private Text _decisionLedgerText;
        private Text _journalSpeciesText;
        private Text _journalResourcesText;
        private Text _toolModeText;
        private Text _toolText;
        private Text _noticeText;
        private Text _tooltipText;
        private Image _photoFlash;
        private GameObject _victoryPanel;
        private GameObject _journalPanel;
        private GameObject _stewardshipPanel;
        private GameObject _helpPanel;
        private GameObject _tooltipPanel;
        private Button _demolishButton;
        private Button _repairButton;
        private Button _pauseButton;
        private Button _tutorialActionButton;
        private Button _stewardshipButton;
        private Button _crewTargetRidgeButton;
        private Button _crewTargetMeadowButton;
        private UiTooltipTrigger _activeTooltip;
        private string _crewTargetParcelId = ParkContentIds.VisitorRidgeParcel;
        private bool _wasPausedBeforeSystemMenu;
        private bool _wasPausedBeforeHelp;
        private bool _wasPausedBeforeGeothermal;
        private bool _wasPausedBeforeControlledAccess;
        private bool _wasPausedBeforeRewilding;
        private bool _wasPausedBeforeAnimalLives;
        private bool _hasPlacementPreview;
        private GridCoord _placementPreviewCell;
        private int _placementPreviewRotation;
        private bool _placementPreviewValid;
        private string _placementPreviewReason = string.Empty;
        private float _refreshTimer;
        private float _noticeTimer;
        private float _flashTimer;

        public bool IsHelpVisible => _helpPanel != null && _helpPanel.activeSelf;
        public bool IsJournalVisible => _journalPanel != null && _journalPanel.activeSelf;
        public bool IsStewardshipVisible =>
            _stewardshipPanel != null && _stewardshipPanel.activeSelf;
        public bool IsBuildDrawerVisible =>
            _buildDrawer != null && _buildDrawer.IsVisible;
        public bool IsSystemMenuVisible =>
            _systemMenu != null && _systemMenu.IsVisible;
        public bool IsLivingYellowstoneVisible =>
            _livingYellowstoneView != null &&
            _livingYellowstoneView.IsVisible;
        public bool IsGeothermalManagementVisible =>
            _geothermalView != null && _geothermalView.IsVisible;
        public bool IsControlledAccessVisible =>
            _controlledAccessView != null && _controlledAccessView.IsVisible;
        public bool IsRewildingManagementVisible =>
            _rewildingView != null && _rewildingView.IsVisible;
        public bool IsAnimalLivesVisible =>
            _animalLivesView != null && _animalLivesView.IsVisible;
        public bool IsRestartConfirmationVisible =>
            _systemMenu != null && _systemMenu.IsRestartConfirmationVisible;
        public bool IsModalOpen =>
            IsHelpVisible ||
            IsJournalVisible ||
            IsStewardshipVisible ||
            IsLivingYellowstoneVisible ||
            IsGeothermalManagementVisible ||
            IsControlledAccessVisible ||
            IsRewildingManagementVisible ||
            IsAnimalLivesVisible ||
            IsSystemMenuVisible;
        public bool IsWorldInputBlocked => IsModalOpen;
        public bool IsTooltipVisible => _tooltipPanel != null && _tooltipPanel.activeSelf;
        public string TooltipContent => _tooltipText == null ? string.Empty : _tooltipText.text;
        public Vector2 CanvasReferenceResolution =>
            ParkHudShellView.ReferenceResolution;

        public void Initialize(ParkWorld world)
        {
            _world = world;
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            EnsureEventSystem();
            BuildCanvas();
            Refresh();
        }

        public void ShowNotice(string message, Color color, float duration = 2.8f)
        {
            if (_noticeText == null)
            {
                return;
            }

            _noticeText.text = message;
            _noticeText.color = color;
            _noticeTimer = duration;
            _noticeText.gameObject.SetActive(true);
            _noticeText.transform.SetAsLastSibling();
        }

        public void FlashPhoto()
        {
            _flashTimer = 0.28f;
            _photoFlash.gameObject.SetActive(true);
        }

        public void ShowVictory()
        {
            _victoryPanel.SetActive(true);
        }

        public void RecordEvent(ParkEvent parkEvent)
        {
            if (parkEvent.Kind == ParkEventKind.KioskIncome ||
                parkEvent.Kind == ParkEventKind.PressureBandChanged)
            {
                return;
            }

            string time = _world == null || _world.Simulation == null
                ? "00:00"
                : FormatTime(_world.Simulation.ElapsedSeconds);
            _eventLines.Insert(0, $"{time}  {parkEvent.Message}");
            while (_eventLines.Count > 4)
            {
                _eventLines.RemoveAt(_eventLines.Count - 1);
            }
        }

        public void ToggleJournal()
        {
            if (_journalPanel == null)
            {
                return;
            }

            if (!IsJournalVisible)
            {
                SetLivingYellowstoneVisible(false);
                SetRewildingVisible(false);
                SetAnimalLivesVisible(false);
                SetControlledAccessVisible(false);
                SetGeothermalVisible(false);
                CloseSystemMenu();
                SetBuildDrawerVisible(false);
                SetHelpVisible(false);
                if (_stewardshipPanel != null)
                {
                    _stewardshipPanel.SetActive(false);
                }
            }

            _journalPanel.SetActive(!_journalPanel.activeSelf);
            HideTooltip();
            Refresh();
        }

        public void ToggleStewardshipBoard()
        {
            if (_stewardshipPanel == null)
            {
                return;
            }

            bool show = !IsStewardshipVisible;
            if (show)
            {
                SetLivingYellowstoneVisible(false);
                SetRewildingVisible(false);
                SetAnimalLivesVisible(false);
                SetControlledAccessVisible(false);
                SetGeothermalVisible(false);
                CloseSystemMenu();
                SetBuildDrawerVisible(false);
                SetHelpVisible(false);
                if (_journalPanel != null)
                {
                    _journalPanel.SetActive(false);
                }

                FirstReopeningSnapshot reopening =
                    _world.Snapshot.FirstReopening;
                if (!string.IsNullOrEmpty(reopening.CommittedParcelId))
                {
                    _crewTargetParcelId = reopening.CommittedParcelId;
                }
            }

            _stewardshipPanel.SetActive(show);
            HideTooltip();
            Refresh();
        }

        public void ToggleHelp()
        {
            if (!IsHelpVisible)
            {
                CloseSystemMenu();
                SetBuildDrawerVisible(false);
            }

            SetHelpVisible(!IsHelpVisible);
        }

        public void CloseModals()
        {
            CloseSystemMenu();
            SetHelpVisible(false);
            SetLivingYellowstoneVisible(false);
            SetRewildingVisible(false);
            SetAnimalLivesVisible(false);
            SetControlledAccessVisible(false);
            SetGeothermalVisible(false);
            if (_journalPanel != null)
            {
                _journalPanel.SetActive(false);
            }

            if (_stewardshipPanel != null)
            {
                _stewardshipPanel.SetActive(false);
            }

            HideTooltip();
            Refresh();
        }

        public void ToggleBuildDrawer()
        {
            if (_buildDrawer == null || IsSystemMenuVisible)
            {
                return;
            }

            if (!IsBuildDrawerVisible)
            {
                SetLivingYellowstoneVisible(false);
                SetRewildingVisible(false);
                SetAnimalLivesVisible(false);
                SetControlledAccessVisible(false);
                SetGeothermalVisible(false);
                SetHelpVisible(false);
                if (_journalPanel != null)
                {
                    _journalPanel.SetActive(false);
                }

                if (_stewardshipPanel != null)
                {
                    _stewardshipPanel.SetActive(false);
                }
            }

            SetBuildDrawerVisible(!IsBuildDrawerVisible);
            HideTooltip();
            Refresh();
        }

        public void ToggleManagement()
        {
            if (_world != null &&
                _world.Simulation != null &&
                _world.Simulation.LivingYellowstone.IsAvailable &&
                !_world.Simulation.LivingYellowstone.IsTutorialComplete &&
                !_world.Simulation.Rewilding.IsAvailable &&
                !_world.Simulation.ControlledPublicAccess.IsAvailable &&
                !_world.Simulation.LivingGeothermal.IsAvailable)
            {
                SetLivingYellowstoneVisible(
                    !IsLivingYellowstoneVisible);
            }
            else if (_world != null &&
                _world.Simulation != null &&
                _world.Simulation.Rewilding.IsAvailable)
            {
                SetRewildingVisible(!IsRewildingManagementVisible);
            }
            else if (_world != null &&
                     _world.Simulation != null &&
                     _world.Simulation.ControlledPublicAccess.IsAvailable)
            {
                SetControlledAccessVisible(!IsControlledAccessVisible);
            }
            else if (_world != null &&
                     _world.Simulation != null &&
                     _world.Simulation.LivingGeothermal.IsAvailable)
            {
                SetGeothermalVisible(!IsGeothermalManagementVisible);
            }
            else
            {
                ToggleStewardshipBoard();
            }
        }

        public void OpenLivingYellowstone(
            YellowstoneExpansionDirection direction,
            YellowstoneHexCoordinate coordinate)
        {
            if (_livingYellowstoneView == null ||
                _world == null ||
                !_world.Simulation.LivingYellowstone.IsAvailable)
            {
                return;
            }

            _livingYellowstoneView.Select(direction, coordinate);
            SetLivingYellowstoneVisible(true);
        }

        public void ToggleSystemMenu()
        {
            if (IsSystemMenuVisible)
            {
                CloseSystemMenu();
            }
            else
            {
                OpenSystemMenu();
            }
        }

        public void HandleEscape()
        {
            if (IsRestartConfirmationVisible)
            {
                _systemMenu.HideRestartConfirmation();
                return;
            }

            if (IsSystemMenuVisible)
            {
                CloseSystemMenu();
                return;
            }

            if (IsHelpVisible ||
                IsJournalVisible ||
                IsStewardshipVisible ||
                IsLivingYellowstoneVisible ||
                IsGeothermalManagementVisible ||
                IsControlledAccessVisible ||
                IsRewildingManagementVisible ||
                IsAnimalLivesVisible)
            {
                CloseModals();
                return;
            }

            if (_world != null && _world.ActiveMode != PlacementMode.None)
            {
                _world.CancelTool();
                HideTooltip();
                Refresh();
                return;
            }

            if (IsBuildDrawerVisible)
            {
                SetBuildDrawerVisible(false);
                HideTooltip();
                Refresh();
                return;
            }

            OpenSystemMenu();
        }

        public void ShowTooltip(
            UiTooltipTrigger source,
            string content,
            Vector2 screenPosition)
        {
            if (_tooltipPanel == null || string.IsNullOrEmpty(content))
            {
                return;
            }

            _activeTooltip = source;
            _tooltipView.Show(content, _canvasRect, screenPosition);
        }

        public void HideTooltip(UiTooltipTrigger source = null)
        {
            if (source != null && _activeTooltip != source)
            {
                return;
            }

            _activeTooltip = null;
            if (_tooltipView != null)
            {
                _tooltipView.Hide();
            }
        }

        internal void SetPlacementPreview(
            GridCoord cell,
            int rotationQuarterTurns,
            bool valid,
            string reason)
        {
            _hasPlacementPreview = true;
            _placementPreviewCell = cell;
            _placementPreviewRotation = rotationQuarterTurns;
            _placementPreviewValid = valid;
            _placementPreviewReason = reason ?? string.Empty;
        }

        internal void SetPlacementPreview(
            YellowstoneHexCoordinate coordinate,
            int rotationQuarterTurns,
            bool valid,
            string detail)
        {
            _hasPlacementPreview = true;
            _placementPreviewRotation = rotationQuarterTurns;
            _placementPreviewValid = valid;
            _placementPreviewReason = detail ?? string.Empty;
        }

        internal void ClearPlacementPreview()
        {
            _hasPlacementPreview = false;
            _placementPreviewReason = string.Empty;
        }

        private void Update()
        {
            float delta = Time.unscaledDeltaTime;
            _refreshTimer -= delta;
            if (_refreshTimer <= 0f)
            {
                _refreshTimer = 0.1f;
                Refresh();
            }

            if (_noticeTimer > 0f)
            {
                _noticeTimer -= delta;
                if (_noticeTimer <= 0f)
                {
                    _noticeText.gameObject.SetActive(false);
                }
            }

            if (_flashTimer > 0f)
            {
                _flashTimer -= delta;
                Color color = _photoFlash.color;
                color.a = Mathf.Clamp01(_flashTimer / 0.28f) * 0.62f;
                _photoFlash.color = color;
                if (_flashTimer <= 0f)
                {
                    _photoFlash.gameObject.SetActive(false);
                }
            }
        }

        private void BuildFirstSlice(GameObject canvasObject)
        {
            _shellView = new ParkHudShellView(canvasObject);
            _canvasRect = _shellView.CanvasRect;

            _topStatusBar = new TopStatusBarView(
                _ui,
                canvasObject.transform,
                () => _world.TogglePause());
            _pressureText = _topStatusBar.PressureText;
            _pressureFill = _topStatusBar.PressureFill;
            _powerText = _topStatusBar.PowerText;
            _resourcesText = _topStatusBar.ResourcesText;
            _timeText = _topStatusBar.TimeText;
            _pauseButton = _topStatusBar.PauseButton;

            _leftNavigation = new LeftNavigationView(
                _ui,
                canvasObject.transform,
                ToggleBuildDrawer,
                ToggleManagement,
                _world.CycleMapMode,
                ToggleHelp);

            _buildDrawer = new BuildDrawerView(
                _ui,
                canvasObject.transform,
                _buildButtons,
                kind =>
                {
                    _buildDrawer?.Reveal(kind);
                    _world.SelectBuildTool(kind);
                },
                () => _world.SetInteractionMode(PlacementMode.Demolish),
                () => _world.SetInteractionMode(PlacementMode.Repair),
                () => SetBuildDrawerVisible(false));
            _demolishButton = _buildDrawer.DemolishButton;
            _repairButton = _buildDrawer.RepairButton;

            foreach (KeyValuePair<BuildKind, Button> pair in _buildButtons)
            {
                BuildKind kind = pair.Key;
                AddTooltip(pair.Value.gameObject, () => BuildTooltip(kind));
            }

            AddTooltip(
                _demolishButton.gameObject,
                () =>
                    "<b>DEMOLISH</b>\n" +
                    "Remove a structure and recover 50% of its cash cost.\n\n" +
                    "Select this tool, then left-click a structure. Right-click cancels.");
            AddTooltip(
                _repairButton.gameObject,
                () =>
                    "<b>REPAIR</b>\n" +
                    "Restore a damaged structure for 25% of its original cash cost.\n\n" +
                    "Select this tool, then left-click a damaged structure.");
            AddTooltip(
                _leftNavigation.BuildButton.gameObject,
                () =>
                    "<b>BUILD</b>\nOpen the categorized restoration catalog.\n\n" +
                    "<color=#3E9B4F><b>SHORTCUT</b>  B</color>");
            AddTooltip(
                _leftNavigation.ManageButton.gameObject,
                () =>
                    "<b>MANAGE</b>\nOpen the park map for restoration, geyser care, and visitor plans.\n\n" +
                    "<color=#3E9B4F><b>SHORTCUT</b>  M</color>");
            AddTooltip(
                _leftNavigation.GuideButton.gameObject,
                () =>
                    "<b>GUIDE</b>\nOpen controls and restoration rules.\n\n" +
                    "<color=#3E9B4F><b>SHORTCUT</b>  H</color>");
            AddTooltip(
                _leftNavigation.MapModeButton.gameObject,
                () =>
                    "<b>MAP LAYERS</b>\n" +
                    "Cycle the living landscape, buried steamlines, and pollution.\n\n" +
                    "<color=#3E9B4F><b>SHORTCUT</b>  V</color>");

            _priorityRail = new PriorityRailView(
                _ui,
                canvasObject.transform,
                FocusCurrentTutorial,
                ToggleManagement);
            _tutorialHeaderText = _priorityRail.TutorialHeaderText;
            _objectiveText = _priorityRail.ObjectiveText;
            _hintText = _priorityRail.HintText;
            _tutorialProgressText = _priorityRail.TutorialProgressText;
            _tutorialActionButton = _priorityRail.TutorialActionButton;
            _operationsText = _priorityRail.OperationsText;
            _eventText = _priorityRail.EventText;
            _stewardshipButton = _priorityRail.StewardshipButton;
            AddTooltip(
                _tutorialActionButton.gameObject,
                () =>
                    "<b>FOCUS NEXT ACTION</b>\n" +
                    _world.Simulation.CurrentCoachTutorial.Instruction);
            AddTooltip(_stewardshipButton.gameObject, StewardshipBoardTooltip);

            _contextStrip = new ContextStripView(_ui, canvasObject.transform);
            _toolModeText = _contextStrip.ModeText;
            _toolText = _contextStrip.ToolText;

            _systemMenu = new SystemMenuView(
                _ui,
                canvasObject.transform,
                CloseSystemMenu,
                _world.SaveGame,
                LoadFromSystemMenu,
                OpenGuideFromSystemMenu,
                _world.RestartScenario,
                _world.QuitGame);
            _livingYellowstoneView =
                new LivingYellowstoneManagementView(
                    _ui,
                    canvasObject.transform,
                    () => SetLivingYellowstoneVisible(false),
                    CommitLivingYellowstone,
                    StartLivingYellowstoneWork,
                    SetLivingYellowstoneAccess,
                    SurveyCanyonCountry,
                    CommitRegionalApproach,
                    SelectOpenParkBuild);
            _geothermalView = new GeothermalManagementView(
                _ui,
                canvasObject.transform,
                () => SetGeothermalVisible(false),
                OpenControlledAccessFromGeothermal,
                SetDistrictMode,
                AssignGeothermalCrew,
                UseEmergencyRelief,
                SetGeothermalAutomation,
                PayGeothermalDebt);
            _controlledAccessView = new ControlledAccessManagementView(
                _ui,
                canvasObject.transform,
                () => SetControlledAccessVisible(false),
                OpenGeothermalFromControlledAccess,
                SetAccessPermitPlan,
                SetAccessStaffing,
                DispatchAccessShuttle,
                StartEmergencyClosure,
                PayPublicAccessDebt);
            _rewildingView = new RewildingManagementView(
                _ui,
                canvasObject.transform,
                () => SetRewildingVisible(false),
                OpenAnimalLivesFromRewilding,
                OpenGeothermalFromRewilding,
                OpenControlledAccessFromRewilding,
                SetHabitatStewardshipGoal,
                StartRestorationProject);
            _animalLivesView = new AnimalLivesView(
                _ui,
                canvasObject.transform,
                CloseAnimalLivesToRewilding,
                SetHerdCarePlan,
                TreatAnimal,
                BeginFamilyWatch);
            AddTooltip(
                _systemMenu.SettingsButton.gameObject,
                () =>
                    "<b>SETTINGS</b>\n" +
                    "Audio, accessibility, and graphics controls arrive in the settings pass.");
        }

        private void SetBuildDrawerVisible(bool visible)
        {
            if (_buildDrawer == null)
            {
                return;
            }

            _buildDrawer.SetVisible(visible);
            if (_leftNavigation != null)
            {
                _leftNavigation.Root.gameObject.SetActive(!visible);
            }

            if (_priorityRail != null)
            {
                _priorityRail.SetCompact(visible);
            }

            ParkUiFactory.SetButtonSelected(
                _leftNavigation == null ? null : _leftNavigation.BuildButton,
                visible);
        }

        private void SelectOpenParkBuild(BuildKind kind)
        {
            SetLivingYellowstoneVisible(false);
            SetBuildDrawerVisible(true);
            _buildDrawer?.Reveal(kind);
            _world?.SelectBuildTool(kind);
            Refresh();
        }

        private void OpenSystemMenu()
        {
            if (_systemMenu == null || _world == null || IsSystemMenuVisible)
            {
                return;
            }

            SetLivingYellowstoneVisible(false);
            SetRewildingVisible(false);
            SetAnimalLivesVisible(false);
            SetControlledAccessVisible(false);
            SetGeothermalVisible(false);
            SetHelpVisible(false);
            if (_journalPanel != null)
            {
                _journalPanel.SetActive(false);
            }

            if (_stewardshipPanel != null)
            {
                _stewardshipPanel.SetActive(false);
            }

            SetBuildDrawerVisible(false);
            HideTooltip();
            _wasPausedBeforeSystemMenu = _world.IsPaused;
            _systemMenu.SetVisible(true);
            _world.SetPaused(true, announce: false);
        }

        private void CloseSystemMenu()
        {
            if (_systemMenu == null || !IsSystemMenuVisible)
            {
                return;
            }

            _systemMenu.SetVisible(false);
            if (_world != null)
            {
                _world.SetPaused(_wasPausedBeforeSystemMenu, announce: false);
            }
        }

        private void SetLivingYellowstoneVisible(bool visible)
        {
            if (_livingYellowstoneView == null ||
                _world == null ||
                visible == IsLivingYellowstoneVisible)
            {
                return;
            }

            if (visible)
            {
                if (!_world.Simulation.LivingYellowstone.IsAvailable)
                {
                    ShowNotice(
                        "Restore the First Meadow before opening the wider range.",
                        ParkUiTheme.Watch,
                        4f);
                    return;
                }

                SetRewildingVisible(false);
                SetAnimalLivesVisible(false);
                SetControlledAccessVisible(false);
                SetGeothermalVisible(false);
                CloseSystemMenu();
                SetBuildDrawerVisible(false);
                SetHelpVisible(false);
                if (_journalPanel != null)
                {
                    _journalPanel.SetActive(false);
                }

                if (_stewardshipPanel != null)
                {
                    _stewardshipPanel.SetActive(false);
                }

                _livingYellowstoneView.SetVisible(true);
            }
            else
            {
                _livingYellowstoneView.SetVisible(false);
            }

            HideTooltip();
            Refresh();
        }

        private void SetGeothermalVisible(bool visible)
        {
            if (_geothermalView == null ||
                _world == null ||
                visible == IsGeothermalManagementVisible)
            {
                return;
            }

            if (visible)
            {
                SetLivingYellowstoneVisible(false);
                SetRewildingVisible(false);
                SetAnimalLivesVisible(false);
                SetControlledAccessVisible(false);
                CloseSystemMenu();
                SetBuildDrawerVisible(false);
                SetHelpVisible(false);
                if (_journalPanel != null)
                {
                    _journalPanel.SetActive(false);
                }

                if (_stewardshipPanel != null)
                {
                    _stewardshipPanel.SetActive(false);
                }

                _wasPausedBeforeGeothermal = _world.IsPaused;
                _geothermalView.SetVisible(true);
                _world.SetPaused(true, announce: false);
            }
            else
            {
                _geothermalView.SetVisible(false);
                _world.SetPaused(
                    _wasPausedBeforeGeothermal,
                    announce: false);
            }

            HideTooltip();
            Refresh();
        }

        private void SetControlledAccessVisible(bool visible)
        {
            if (_controlledAccessView == null ||
                _world == null ||
                visible == IsControlledAccessVisible)
            {
                return;
            }

            if (visible)
            {
                if (!_world.Simulation.ControlledPublicAccess.IsAvailable)
                {
                    ShowNotice(
                        "Finish the Geyser Care guide before opening Trails & Visitors.",
                        ParkUiTheme.Watch,
                        4f);
                    return;
                }

                SetLivingYellowstoneVisible(false);
                SetRewildingVisible(false);
                SetAnimalLivesVisible(false);
                SetGeothermalVisible(false);
                CloseSystemMenu();
                SetBuildDrawerVisible(false);
                SetHelpVisible(false);
                if (_journalPanel != null)
                {
                    _journalPanel.SetActive(false);
                }

                if (_stewardshipPanel != null)
                {
                    _stewardshipPanel.SetActive(false);
                }

                _wasPausedBeforeControlledAccess = _world.IsPaused;
                _controlledAccessView.SetVisible(true);
                _world.SetPaused(true, announce: false);
            }
            else
            {
                _controlledAccessView.SetVisible(false);
                _world.SetPaused(
                    _wasPausedBeforeControlledAccess,
                    announce: false);
            }

            HideTooltip();
            Refresh();
        }

        private void SetRewildingVisible(bool visible)
        {
            if (_rewildingView == null ||
                _world == null ||
                visible == IsRewildingManagementVisible)
            {
                return;
            }

            if (visible)
            {
                if (!_world.Simulation.Rewilding.IsAvailable)
                {
                    ShowNotice(
                        "Document Bison, Red Fox, and Elk, complete the Trails & Visitors guide, and finish the Living Soil Study first.",
                        ParkUiTheme.Watch,
                        5f);
                    return;
                }

                SetLivingYellowstoneVisible(false);
                SetAnimalLivesVisible(false);
                SetControlledAccessVisible(false);
                SetGeothermalVisible(false);
                CloseSystemMenu();
                SetBuildDrawerVisible(false);
                SetHelpVisible(false);
                if (_journalPanel != null)
                {
                    _journalPanel.SetActive(false);
                }

                if (_stewardshipPanel != null)
                {
                    _stewardshipPanel.SetActive(false);
                }

                _wasPausedBeforeRewilding = _world.IsPaused;
                _rewildingView.SetVisible(true);
                _world.SetPaused(true, announce: false);
            }
            else
            {
                _rewildingView.SetVisible(false);
                _world.SetPaused(
                    _wasPausedBeforeRewilding,
                    announce: false);
            }

            HideTooltip();
            Refresh();
        }

        private void SetAnimalLivesVisible(bool visible)
        {
            if (_animalLivesView == null ||
                _world == null ||
                visible == IsAnimalLivesVisible)
            {
                return;
            }

            if (visible)
            {
                if (!_world.Simulation.AnimalLives.IsAvailable)
                {
                    ShowNotice(
                        "Juniper's living record opens when the Cottonwood Herd returns to Buffalo Plains.",
                        ParkUiTheme.Watch,
                        5f);
                    return;
                }

                SetLivingYellowstoneVisible(false);
                SetRewildingVisible(false);
                SetControlledAccessVisible(false);
                SetGeothermalVisible(false);
                CloseSystemMenu();
                SetBuildDrawerVisible(false);
                SetHelpVisible(false);
                if (_journalPanel != null)
                {
                    _journalPanel.SetActive(false);
                }

                if (_stewardshipPanel != null)
                {
                    _stewardshipPanel.SetActive(false);
                }

                _wasPausedBeforeAnimalLives = _world.IsPaused;
                _animalLivesView.SetVisible(true);
                _world.SetPaused(true, announce: false);
            }
            else
            {
                _animalLivesView.SetVisible(false);
                _world.SetPaused(
                    _wasPausedBeforeAnimalLives,
                    announce: false);
            }

            HideTooltip();
            Refresh();
        }

        private void OpenAnimalLivesFromRewilding()
        {
            SetRewildingVisible(false);
            SetAnimalLivesVisible(true);
        }

        private void CloseAnimalLivesToRewilding()
        {
            SetAnimalLivesVisible(false);
            if (_world != null && _world.Simulation.Rewilding.IsAvailable)
            {
                SetRewildingVisible(true);
            }
        }

        private void CommitLivingYellowstone(
            YellowstoneExpansionDirection direction)
        {
            if (_world.Simulation.TryCommitLivingYellowstone(
                    direction,
                    out string reason))
            {
                IReadOnlyList<YellowstoneCorridorSiteDefinition> sites =
                    LivingYellowstoneSystem.CandidateSites(direction);
                if (sites.Count > 1)
                {
                    _livingYellowstoneView.Select(
                        direction,
                        sites[1].Coordinate);
                }

                ShowNotice(
                    $"{LivingYellowstoneSystem.DirectionDisplayName(direction)} chosen. Heal the first ground beyond the meadow.",
                    ParkUiTheme.Leaf,
                    5f);
            }
            else
            {
                ShowNotice(reason, ParkUiTheme.Critical, 5f);
            }

            Refresh();
        }

        private void StartLivingYellowstoneWork(
            YellowstoneHexCoordinate coordinate,
            YellowstoneSiteWorkKind work)
        {
            if (_world.Simulation.TryStartLivingYellowstoneWork(
                    coordinate,
                    work,
                    out string reason))
            {
                ShowNotice(
                    $"{LivingYellowstoneSystem.WorkDisplayName(work)} begun. Keep the range open on the map to watch the ground answer.",
                    ParkUiTheme.Leaf,
                    4.5f);
            }
            else
            {
                ShowNotice(reason, ParkUiTheme.Critical, 5f);
            }

            Refresh();
        }

        private void SurveyCanyonCountry()
        {
            if (_world.Simulation.TrySurveyCanyonCountry(
                    out string reason))
            {
                ShowNotice(
                    "Canyon Country is on the map. The ochre ground is old damage, not empty scenery.",
                    ParkUiTheme.Leaf,
                    5f);
            }
            else
            {
                ShowNotice(reason, ParkUiTheme.Critical, 4.5f);
            }

            Refresh();
        }

        private void CommitRegionalApproach(
            YellowstoneRegionalApproach approach)
        {
            if (_world.Simulation.TryCommitRegionalApproach(
                    approach,
                    out string reason))
            {
                IReadOnlyList<YellowstoneRegionalSiteDefinition> sites =
                    ConnectedRegionCatalog.CandidateSites(approach);
                if (sites.Count > 0)
                {
                    _livingYellowstoneView.Select(
                        YellowstoneExpansionDirection.None,
                        sites[0].Coordinate);
                }

                ShowNotice(
                    $"{ConnectedRegionCatalog.DisplayName(approach)} chosen. Heal the first named land before extending the ranger trail.",
                    ParkUiTheme.Leaf,
                    5f);
            }
            else
            {
                ShowNotice(reason, ParkUiTheme.Critical, 4.5f);
            }

            Refresh();
        }

        private void SetLivingYellowstoneAccess(
            YellowstoneCorridorAccess access)
        {
            if (_world.Simulation.TrySetLivingYellowstoneAccess(
                    access,
                    out string reason))
            {
                ShowNotice(
                    $"{LivingYellowstoneSystem.AccessDisplayName(access)} will shape both guest flow and wildlife quiet.",
                    access == YellowstoneCorridorAccess.OpenTrail
                        ? ParkUiTheme.Watch
                        : ParkUiTheme.Leaf,
                    4.5f);
            }
            else
            {
                ShowNotice(reason, ParkUiTheme.Critical, 5f);
            }

            Refresh();
        }

        private void OpenControlledAccessFromGeothermal()
        {
            if (!_world.Simulation.ControlledPublicAccess.IsAvailable)
            {
                ShowNotice(
                    "Trails & Visitors opens after the Geyser Care guide.",
                    ParkUiTheme.Watch,
                    4f);
                return;
            }

            SetGeothermalVisible(false);
            SetControlledAccessVisible(true);
        }

        private void OpenGeothermalFromControlledAccess()
        {
            SetControlledAccessVisible(false);
            SetGeothermalVisible(true);
        }

        private void OpenGeothermalFromRewilding()
        {
            SetRewildingVisible(false);
            SetGeothermalVisible(true);
        }

        private void OpenControlledAccessFromRewilding()
        {
            SetRewildingVisible(false);
            SetControlledAccessVisible(true);
        }

        private void SetDistrictMode(
            string parcelId,
            DistrictOperatingMode mode)
        {
            if (_world.Simulation.TrySetDistrictMode(
                    parcelId,
                    mode,
                    out string reason))
            {
                ShowNotice(
                    $"{ParcelDisplayName(parcelId)} set to " +
                    $"{LivingGeothermalSystem.ModeDisplayName(mode)}.",
                    ParkUiTheme.Leaf,
                    3f);
            }
            else
            {
                ShowNotice(reason, ParkUiTheme.Critical, 4f);
            }

            Refresh();
        }

        private void AssignGeothermalCrew(
            string parcelId,
            DistrictCrewTaskKind task)
        {
            if (_world.Simulation.TryAssignGeothermalCrew(
                    task,
                    parcelId,
                    out string reason))
            {
                ShowNotice(
                    $"{LivingGeothermalSystem.CrewTaskDisplayName(task)} started in " +
                    $"{ParcelDisplayName(parcelId)}.",
                    ParkUiTheme.Leaf,
                    3.5f);
            }
            else
            {
                ShowNotice(reason, ParkUiTheme.Critical, 4f);
            }

            Refresh();
        }

        private void UseEmergencyRelief(string parcelId)
        {
            if (_world.Simulation.TryEmergencyRelief(
                    parcelId,
                    out string reason))
            {
                ShowNotice(
                    $"Emergency relief opened in {ParcelDisplayName(parcelId)}. " +
                    "Pressure fell, but local ecology and equipment took damage.",
                    ParkUiTheme.Geyser,
                    5f);
            }
            else
            {
                ShowNotice(reason, ParkUiTheme.Critical, 4f);
            }

            Refresh();
        }

        private void SetGeothermalAutomation(
            GeothermalAutomationPriority priority)
        {
            if (_world.Simulation.TrySetGeothermalAutomation(
                    priority,
                    out string reason))
            {
                ShowNotice(
                    $"Ranger care plan set to " +
                    $"{LivingGeothermalSystem.AutomationDisplayName(priority)}.",
                    ParkUiTheme.Leaf,
                    3f);
            }
            else
            {
                ShowNotice(reason, ParkUiTheme.Critical, 4f);
            }

            Refresh();
        }

        private void PayGeothermalDebt()
        {
            if (_world.Simulation.TryPayGeothermalDebt(out string reason))
            {
                ShowNotice(
                    "Geyser upkeep paid. You can shape each source's flow again.",
                    ParkUiTheme.Leaf,
                    4f);
            }
            else
            {
                ShowNotice(reason, ParkUiTheme.Critical, 4f);
            }

            Refresh();
        }

        private void SetAccessPermitPlan(
            string parcelId,
            AccessPermitPlan plan)
        {
            if (_world.Simulation.TrySetAccessPermitPlan(
                    parcelId,
                    plan,
                    out string reason))
            {
                ShowNotice(
                    $"{ParcelDisplayName(parcelId)} now uses " +
                    $"{ControlledPublicAccessSystem.PermitDisplayName(plan)}.",
                    ParkUiTheme.Leaf,
                    3.5f);
            }
            else
            {
                ShowNotice(reason, ParkUiTheme.Critical, 4f);
            }

            Refresh();
        }

        private void SetAccessStaffing(AccessStaffingPriority priority)
        {
            if (_world.Simulation.TrySetAccessStaffing(
                    priority,
                    out string reason))
            {
                ShowNotice(
                    $"Ranger guest care set to " +
                    $"{ControlledPublicAccessSystem.StaffingDisplayName(priority)}.",
                    ParkUiTheme.Leaf,
                    3.5f);
            }
            else
            {
                ShowNotice(reason, ParkUiTheme.Critical, 4f);
            }

            Refresh();
        }

        private void DispatchAccessShuttle()
        {
            if (_world.Simulation.TryDispatchAccessShuttle(out string reason))
            {
                ShowNotice(
                    "Shuttle dispatched. Watch both trails before the welcome becomes a crowd.",
                    ParkUiTheme.Geyser,
                    4.5f);
            }
            else
            {
                ShowNotice(reason, ParkUiTheme.Critical, 4f);
            }

            Refresh();
        }

        private void StartEmergencyClosure()
        {
            if (_world.Simulation.TryStartEmergencyClosure(out string reason))
            {
                ShowNotice(
                    "Emergency closure started. Admissions stopped; allow evacuation and staged reopening to finish.",
                    ParkUiTheme.Critical,
                    5f);
            }
            else
            {
                ShowNotice(reason, ParkUiTheme.Critical, 4f);
            }

            Refresh();
        }

        private void PayPublicAccessDebt()
        {
            if (_world.Simulation.TryPayPublicAccessDebt(out string reason))
            {
                ShowNotice(
                    "Trail upkeep paid. Entry plans and ranger guest care are available again.",
                    ParkUiTheme.Leaf,
                    4f);
            }
            else
            {
                ShowNotice(reason, ParkUiTheme.Critical, 4f);
            }

            Refresh();
        }

        private void SetHabitatStewardshipGoal(
            string parcelId,
            HabitatStewardshipGoal goal)
        {
            if (_world.Simulation.TrySetHabitatStewardshipGoal(
                    parcelId,
                    goal,
                    out string reason))
            {
                ShowNotice(
                    $"{ParcelDisplayName(parcelId)} will be cared for as " +
                    $"{RewildingSystem.GoalDisplayName(goal)}.",
                    ParkUiTheme.Leaf,
                    4f);
            }
            else
            {
                ShowNotice(reason, ParkUiTheme.Critical, 5f);
            }

            Refresh();
        }

        private void StartRestorationProject(
            string parcelId,
            RestorationProjectKind project)
        {
            if (_world.Simulation.TryStartRestorationProject(
                    project,
                    parcelId,
                    out string reason))
            {
                ShowNotice(
                    $"{RewildingSystem.ProjectDisplayName(project)} begun in " +
                    $"{ParcelDisplayName(parcelId)}. The shared ranger crew is in the field.",
                    ParkUiTheme.Leaf,
                    4.5f);
            }
            else
            {
                ShowNotice(reason, ParkUiTheme.Critical, 5f);
            }

            Refresh();
        }

        private void SetHerdCarePlan(HerdCarePlan plan)
        {
            if (_world.Simulation.TrySetHerdCarePlan(
                    plan,
                    out string reason))
            {
                ShowNotice(
                    $"{AnimalLivesSystem.CarePlanName(plan)} now guides the Cottonwood Herd.",
                    ParkUiTheme.Leaf,
                    4f);
            }
            else
            {
                ShowNotice(reason, ParkUiTheme.Critical, 5f);
            }

            Refresh();
        }

        private void TreatAnimal(string animalId)
        {
            if (_world.Simulation.TryTreatAnimal(
                    animalId,
                    out string reason))
            {
                AnimalLifeSnapshot animal =
                    _world.Simulation.AnimalLives.Animal(animalId);
                ShowNotice(
                    $"{animal.GivenName} has been checked in the field. Condition {animal.Health:0}/100.",
                    ParkUiTheme.Leaf,
                    4.5f);
            }
            else
            {
                ShowNotice(reason, ParkUiTheme.Critical, 5f);
            }

            Refresh();
        }

        private void BeginFamilyWatch()
        {
            if (_world.Simulation.TryBeginFamilyWatch(out string reason))
            {
                ShowNotice(
                    "The Cottonwood family watch has begun. Keep their ground quiet and healthy.",
                    ParkUiTheme.Leaf,
                    5f);
            }
            else
            {
                ShowNotice(reason, ParkUiTheme.Critical, 6f);
            }

            Refresh();
        }

        private void LoadFromSystemMenu()
        {
            _world.LoadGame();
            CloseSystemMenu();
        }

        private void OpenGuideFromSystemMenu()
        {
            CloseSystemMenu();
            SetHelpVisible(true);
        }

        private void BuildCanvas()
        {
            _ui = new ParkUiFactory(_font);
            GameObject canvasObject = new GameObject(
                "Bison Basin HUD",
                typeof(RectTransform),
                typeof(Canvas),
                typeof(CanvasScaler),
                typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);
            _canvasRect = canvasObject.GetComponent<RectTransform>();
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = ParkHudShellView.ReferenceResolution;
            scaler.matchWidthOrHeight = 0.5f;

            RectTransform top = CreatePanel(
                canvasObject.transform,
                "Top Status Bar",
                new Vector2(0f, 1f),
                new Vector2(1f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, 72f),
                Vector2.zero,
                new Color(0.035f, 0.05f, 0.07f, 0.93f));

            _pressureText = CreateText(
                top,
                "Pressure Label",
                "PRESSURE 28% - STABLE",
                24,
                TextAnchor.MiddleLeft,
                new Vector2(20f, -8f),
                new Vector2(420f, 34f),
                new Color(0.75f, 1f, 1f));

            RectTransform pressureBack = CreatePanel(
                top,
                "Pressure Back",
                new Vector2(0f, 0f),
                new Vector2(0f, 0f),
                new Vector2(0f, 0f),
                new Vector2(390f, 12f),
                new Vector2(20f, 12f),
                new Color(0.12f, 0.16f, 0.18f, 1f));
            RectTransform pressureFillRect = CreatePanel(
                pressureBack,
                "Pressure Fill",
                new Vector2(0f, 0f),
                new Vector2(1f, 1f),
                new Vector2(0f, 0.5f),
                Vector2.zero,
                Vector2.zero,
                new Color(0.1f, 0.9f, 0.82f, 1f));
            _pressureFill = pressureFillRect.GetComponent<Image>();
            _pressureFill.type = Image.Type.Filled;
            _pressureFill.fillMethod = Image.FillMethod.Horizontal;
            _pressureFill.fillOrigin = 0;

            _resourcesText = CreateText(
                top,
                "Resources",
                "$700    Park Renown 0    Conservation Credits 0",
                21,
                TextAnchor.MiddleCenter,
                Vector2.zero,
                new Vector2(920f, 58f),
                Color.white);
            RectTransform resourcesRect = _resourcesText.rectTransform;
            resourcesRect.anchorMin = new Vector2(0.5f, 0.5f);
            resourcesRect.anchorMax = new Vector2(0.5f, 0.5f);
            resourcesRect.pivot = new Vector2(0.5f, 0.5f);

            _timeText = CreateText(
                top,
                "Day Weather",
                "DAY 1 - DAWN - CLEAR",
                17,
                TextAnchor.MiddleRight,
                new Vector2(-415f, -8f),
                new Vector2(300f, 52f),
                new Color(0.72f, 0.86f, 1f));
            RectTransform timeRect = _timeText.rectTransform;
            timeRect.anchorMin = new Vector2(1f, 1f);
            timeRect.anchorMax = new Vector2(1f, 1f);
            timeRect.pivot = new Vector2(1f, 1f);

            _pauseButton = CreateButton(
                top,
                "Pause Button",
                "Pause [Space]",
                new Vector2(160f, 44f),
                new Vector2(-100f, -14f),
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                () => _world.TogglePause());
            Button helpButton = CreateButton(
                top,
                "How To Play Button",
                "How to Play [H]",
                new Vector2(128f, 44f),
                new Vector2(-275f, -14f),
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                ToggleHelp);
            AddTooltip(
                helpButton.gameObject,
                () =>
                    "<b>HOW TO PLAY</b>\n" +
                    "Open the field guide at any time.\n\n" +
                    "<color=#79FFD0>SHORTCUT</color>  H");

            RectTransform palette = CreatePanel(
                canvasObject.transform,
                "Build Palette",
                new Vector2(0f, 0.5f),
                new Vector2(0f, 0.5f),
                new Vector2(0f, 0.5f),
                new Vector2(282f, 742f),
                new Vector2(20f, 0f),
                new Color(0.035f, 0.055f, 0.065f, 0.94f));

            CreateText(
                palette,
                "Build Title",
                "BUILD & GUIDE",
                25,
                TextAnchor.MiddleCenter,
                new Vector2(10f, -12f),
                new Vector2(250f, 48f),
                new Color(0.35f, 1f, 0.82f));

            BuildKind[] buildKinds =
            {
                BuildKind.Pipe,
                BuildKind.ManualVent,
                BuildKind.PowerHub,
                BuildKind.ParkRoad,
                BuildKind.RangerTrail,
                BuildKind.ViewingPlatform,
                BuildKind.Beacon,
                BuildKind.BisonWhistle,
                BuildKind.RangerStation,
                BuildKind.FoxFlute,
                BuildKind.BloomVent,
                BuildKind.VisitorCenter,
                BuildKind.RestShelter,
                BuildKind.SiphonTank,
                BuildKind.ApexReservoir
            };

            for (int i = 0; i < buildKinds.Length; i++)
            {
                BuildKind kind = buildKinds[i];
                Button button = CreateButton(
                    palette,
                    $"{kind} Button",
                    $"{ParkTuning.DisplayName(kind)}    ${ParkTuning.Cost(kind)}",
                    new Vector2(250f, 36f),
                    new Vector2(16f, -64f - i * 39f),
                    new Vector2(0f, 1f),
                    new Vector2(0f, 1f),
                    () => _world.SelectBuildTool(kind));
                _buildButtons.Add(kind, button);
                AddTooltip(button.gameObject, () => BuildTooltip(kind));
            }

            _demolishButton = CreateButton(
                palette,
                "Demolish Button",
                "Demolish (50% refund)",
                new Vector2(250f, 36f),
                new Vector2(16f, -580f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                () => _world.SetInteractionMode(PlacementMode.Demolish));
            AddTooltip(
                _demolishButton.gameObject,
                () =>
                    "<b>DEMOLISH</b>\n" +
                    "Remove a structure and recover 50% of its cash cost.\n\n" +
                    "Select this tool, then left-click a structure. Right-click cancels.");
            _repairButton = CreateButton(
                palette,
                "Repair Button",
                "Repair (25% cost)",
                new Vector2(250f, 36f),
                new Vector2(16f, -621f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                () => _world.SetInteractionMode(PlacementMode.Repair));
            AddTooltip(
                _repairButton.gameObject,
                () =>
                    "<b>REPAIR</b>\n" +
                    "Restore a damaged structure for 25% of its original cash cost.\n\n" +
                    "Select this tool, then left-click a damaged structure.");
            Button journalButton = CreateButton(
                palette,
                "Field Journal Button",
                "Field Journal / Research",
                new Vector2(250f, 44f),
                new Vector2(16f, -671f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                ToggleJournal);
            AddTooltip(
                journalButton.gameObject,
                () =>
                    "<b>FIELD JOURNAL</b>\n" +
                    "Record wildlife, then turn Conservation Credits and Salvage into better ways to care for the park.\n\n" +
                    "<color=#79FFD0>SHORTCUT</color>  C");

            RectTransform objectivePanel = CreatePanel(
                canvasObject.transform,
                "Objective Panel",
                new Vector2(1f, 0.5f),
                new Vector2(1f, 0.5f),
                new Vector2(1f, 0.5f),
                new Vector2(390f, 430f),
                new Vector2(-20f, 150f),
                new Color(0.035f, 0.055f, 0.065f, 0.94f));
            _tutorialHeaderText = CreateText(
                objectivePanel,
                "Objective Header",
                "RESTORATION COACH",
                20,
                TextAnchor.MiddleCenter,
                new Vector2(12f, -12f),
                new Vector2(366f, 38f),
                new Color(1f, 0.72f, 0.22f));
            _objectiveText = CreateText(
                objectivePanel,
                "Objective",
                string.Empty,
                24,
                TextAnchor.UpperLeft,
                new Vector2(20f, -70f),
                new Vector2(350f, 58f),
                Color.white);
            _hintText = CreateText(
                objectivePanel,
                "Objective Hint",
                string.Empty,
                16,
                TextAnchor.UpperLeft,
                new Vector2(20f, -132f),
                new Vector2(350f, 176f),
                new Color(0.72f, 0.82f, 0.84f));
            _tutorialProgressText = CreateText(
                objectivePanel,
                "Objective Progress",
                string.Empty,
                16,
                TextAnchor.UpperLeft,
                new Vector2(20f, -308f),
                new Vector2(350f, 48f),
                new Color(0.35f, 1f, 0.72f));
            _tutorialActionButton = CreateButton(
                objectivePanel,
                "Tutorial Focus Button",
                "FOCUS NEXT ACTION",
                new Vector2(350f, 46f),
                new Vector2(20f, 18f),
                new Vector2(0f, 0f),
                new Vector2(0f, 0f),
                FocusCurrentTutorial);
            AddTooltip(
                _tutorialActionButton.gameObject,
                () =>
                    "<b>FOCUS NEXT ACTION</b>\n" +
                    _world.Simulation.CurrentCoachTutorial.Instruction);

            RectTransform operationsPanel = CreatePanel(
                canvasObject.transform,
                "Operations Panel",
                new Vector2(1f, 0.5f),
                new Vector2(1f, 0.5f),
                new Vector2(1f, 0.5f),
                new Vector2(390f, 230f),
                new Vector2(-20f, -200f),
                new Color(0.035f, 0.055f, 0.065f, 0.94f));
            CreateText(
                operationsPanel,
                "Operations Header",
                "LIVE PARK OPERATIONS",
                21,
                TextAnchor.MiddleCenter,
                new Vector2(12f, -10f),
                new Vector2(366f, 38f),
                new Color(1f, 0.58f, 0.18f));
            _operationsText = CreateText(
                operationsPanel,
                "Operation Status",
                string.Empty,
                18,
                TextAnchor.UpperLeft,
                new Vector2(18f, -50f),
                new Vector2(354f, 72f),
                Color.white);
            _eventText = CreateText(
                operationsPanel,
                "Event Rail",
                string.Empty,
                13,
                TextAnchor.UpperLeft,
                new Vector2(18f, -123f),
                new Vector2(354f, 48f),
                new Color(0.68f, 0.8f, 0.82f));
            _stewardshipButton = CreateButton(
                operationsPanel,
                "Stewardship Board Button",
                "RESTORATION MAP [M]",
                new Vector2(354f, 38f),
                new Vector2(18f, 12f),
                new Vector2(0f, 0f),
                new Vector2(0f, 0f),
                ToggleStewardshipBoard);
            AddTooltip(
                _stewardshipButton.gameObject,
                StewardshipBoardTooltip);

            RectTransform savePanel = CreatePanel(
                canvasObject.transform,
                "Save Panel",
                new Vector2(1f, 0f),
                new Vector2(1f, 0f),
                new Vector2(1f, 0f),
                new Vector2(390f, 126f),
                new Vector2(-20f, 20f),
                new Color(0.035f, 0.055f, 0.065f, 0.9f));
            CreateButton(
                savePanel,
                "Save",
                "Save",
                new Vector2(110f, 42f),
                new Vector2(12f, 66f),
                new Vector2(0f, 0f),
                new Vector2(0f, 0f),
                _world.SaveGame);
            CreateButton(
                savePanel,
                "Load",
                "Load",
                new Vector2(110f, 42f),
                new Vector2(140f, 66f),
                new Vector2(0f, 0f),
                new Vector2(0f, 0f),
                _world.LoadGame);
            CreateButton(
                savePanel,
                "Restart",
                "Restart",
                new Vector2(110f, 42f),
                new Vector2(268f, 66f),
                new Vector2(0f, 0f),
                new Vector2(0f, 0f),
                _world.RestartScenario);
            CreateText(
                savePanel,
                "Speed Hint",
                "1 / 2 / 3 speed   B build   M manage   H help",
                16,
                TextAnchor.MiddleCenter,
                new Vector2(12f, 12f),
                new Vector2(366f, 38f),
                new Color(0.68f, 0.78f, 0.8f));

            RectTransform bottom = CreatePanel(
                canvasObject.transform,
                "Tool Help",
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(950f, 76f),
                new Vector2(0f, 18f),
                new Color(0.035f, 0.055f, 0.065f, 0.93f));
            _toolText = CreateText(
                bottom,
                "Tool Text",
                string.Empty,
                20,
                TextAnchor.MiddleCenter,
                new Vector2(15f, 8f),
                new Vector2(920f, 60f),
                new Color(0.82f, 0.92f, 0.92f));

            _buildButtons.Clear();
            Destroy(top.gameObject);
            Destroy(palette.gameObject);
            Destroy(objectivePanel.gameObject);
            Destroy(operationsPanel.gameObject);
            Destroy(savePanel.gameObject);
            Destroy(bottom.gameObject);
            BuildFirstSlice(canvasObject);

            _noticeText = CreateText(
                canvasObject.transform as RectTransform,
                "Notice",
                string.Empty,
                28,
                TextAnchor.MiddleCenter,
                new Vector2(0f, -92f),
                new Vector2(900f, 62f),
                Color.white);
            RectTransform noticeRect = _noticeText.rectTransform;
            noticeRect.anchorMin = new Vector2(0.5f, 1f);
            noticeRect.anchorMax = new Vector2(0.5f, 1f);
            noticeRect.pivot = new Vector2(0.5f, 1f);
            _noticeText.gameObject.SetActive(false);

            RectTransform flash = CreatePanel(
                canvasObject.transform,
                "Photo Flash",
                Vector2.zero,
                Vector2.one,
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero,
                new Color(1f, 1f, 0.85f, 0f));
            _photoFlash = flash.GetComponent<Image>();
            _photoFlash.raycastTarget = false;
            _photoFlash.gameObject.SetActive(false);

            RectTransform victory = CreatePanel(
                canvasObject.transform,
                "Victory Panel",
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(720f, 340f),
                Vector2.zero,
                new Color(0.025f, 0.08f, 0.08f, 0.97f));
            _victoryPanel = victory.gameObject;
            CreateText(
                victory,
                "Victory Title",
                "PRISMATIC APEX ACHIEVED",
                42,
                TextAnchor.MiddleCenter,
                new Vector2(25f, -38f),
                new Vector2(670f, 80f),
                new Color(0.3f, 1f, 0.75f));
            CreateText(
                victory,
                "Victory Copy",
                "Five-star certification complete.\n" +
                "Bison, foxes, elk, habitat, guests, rangers, and geothermal power thrive together.",
                24,
                TextAnchor.MiddleCenter,
                new Vector2(55f, -130f),
                new Vector2(610f, 105f),
                Color.white);
            CreateButton(
                victory,
                "Victory Restart",
                "New Restoration",
                new Vector2(250f, 54f),
                new Vector2(235f, 40f),
                new Vector2(0f, 0f),
                new Vector2(0f, 0f),
                _world.RestartScenario);
            _victoryPanel.SetActive(false);

            RectTransform journal = CreatePanel(
                canvasObject.transform,
                "Field Journal",
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(980f, 670f),
                Vector2.zero,
                new Color(0.025f, 0.055f, 0.06f, 0.985f));
            _journalPanel = journal.gameObject;
            CreateText(
                journal,
                "Journal Title",
                "FIELD JOURNAL & BLUEPRINT LAB",
                34,
                TextAnchor.MiddleCenter,
                new Vector2(30f, -22f),
                new Vector2(920f, 62f),
                new Color(0.35f, 1f, 0.72f));
            _journalResourcesText = CreateText(
                journal,
                "Journal Resources",
                string.Empty,
                20,
                TextAnchor.MiddleCenter,
                new Vector2(30f, -86f),
                new Vector2(920f, 42f),
                Color.white);
            _journalSpeciesText = CreateText(
                journal,
                "Conservation Codex",
                string.Empty,
                21,
                TextAnchor.UpperLeft,
                new Vector2(45f, -145f),
                new Vector2(360f, 440f),
                new Color(0.82f, 0.93f, 0.88f));

            ResearchUpgrade[] research =
            {
                ResearchUpgrade.FoxCalibration,
                ResearchUpgrade.HabitatScience,
                ResearchUpgrade.ReinforcedHubs,
                ResearchUpgrade.RangerDispatch,
                ResearchUpgrade.FieldOptics
            };
            for (int i = 0; i < research.Length; i++)
            {
                ResearchUpgrade upgrade = research[i];
                Button button = CreateButton(
                    journal,
                    $"{upgrade} Research Button",
                    ParkTuning.ResearchName(upgrade),
                    new Vector2(500f, 78f),
                    new Vector2(430f, -145f - i * 88f),
                    new Vector2(0f, 1f),
                    new Vector2(0f, 1f),
                    () => PurchaseResearch(upgrade));
                _researchButtons.Add(upgrade, button);
                AddTooltip(button.gameObject, () => ResearchTooltip(upgrade));
            }

            CreateButton(
                journal,
                "Close Journal",
                "Close Journal",
                new Vector2(220f, 48f),
                new Vector2(380f, 25f),
                new Vector2(0f, 0f),
                new Vector2(0f, 0f),
                ToggleJournal);
            _journalPanel.SetActive(false);

            BuildStewardshipBoard(canvasObject.transform);

            _fieldGuide = new FieldGuideView(
                _ui,
                canvasObject.transform,
                () => SetHelpVisible(false),
                () =>
                {
                    SetHelpVisible(false);
                    FocusCurrentTutorial();
                });
            _helpPanel = _fieldGuide.Root.gameObject;
            foreach (KeyValuePair<Button, string> concept in
                     _fieldGuide.ConceptTooltips)
            {
                string tooltipCopy = concept.Value;
                AddTooltip(
                    concept.Key.gameObject,
                    () => tooltipCopy);
            }

            _tooltipView = new CompactTooltipView(
                _ui,
                canvasObject.transform);
            _tooltipPanel = _tooltipView.Root.gameObject;
            _tooltipText = _tooltipView.ContentText;
        }

        private void BuildStewardshipBoard(Transform canvas)
        {
            RectTransform backdrop = CreatePanel(
                canvas,
                "Stewardship Board",
                Vector2.zero,
                Vector2.one,
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero,
                new Color(0.01f, 0.02f, 0.025f, 0.86f));
            _stewardshipPanel = backdrop.gameObject;

            RectTransform board = CreatePanel(
                backdrop,
                "Stewardship Board Card",
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(1380f, 820f),
                Vector2.zero,
                new Color(0.025f, 0.065f, 0.07f, 0.995f));
            CreateText(
                board,
                "Stewardship Title",
                "CHOOSE THE FIRST TRAIL TO RESTORE",
                32,
                TextAnchor.MiddleLeft,
                new Vector2(34f, -18f),
                new Vector2(1120f, 52f),
                new Color(0.35f, 1f, 0.72f));
            _stewardshipSubtitleText = CreateText(
                board,
                "Stewardship Subtitle",
                string.Empty,
                17,
                TextAnchor.MiddleLeft,
                new Vector2(36f, -72f),
                new Vector2(1230f, 42f),
                new Color(0.78f, 0.9f, 0.9f));
            Button close = CreateButton(
                board,
                "Close Stewardship Board",
                "CLOSE [M]",
                new Vector2(128f, 44f),
                new Vector2(-24f, -22f),
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                ToggleStewardshipBoard);
            AddTooltip(
                close.gameObject,
                () => "<b>CLOSE RESTORATION MAP</b>\nReturn to the living park.");

            BuildParcelCard(
                board,
                ParkContentIds.VisitorRidgeParcel,
                new Vector2(24f, -124f));
            BuildParcelCard(
                board,
                ParkContentIds.QuietMeadowParcel,
                new Vector2(24f, -450f));

            RectTransform decisions = CreatePanel(
                board,
                "Field Decisions",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(415f, 650f),
                new Vector2(435f, -124f),
                new Color(0.045f, 0.09f, 0.095f, 0.98f));
            CreateText(
                decisions,
                "Field Decisions Header",
                "CARE FOR THE LAND",
                22,
                TextAnchor.MiddleCenter,
                new Vector2(18f, -12f),
                new Vector2(379f, 38f),
                new Color(1f, 0.72f, 0.22f));
            _stewardshipStateText = CreateText(
                decisions,
                "Reopening State",
                string.Empty,
                17,
                TextAnchor.UpperLeft,
                new Vector2(20f, -56f),
                new Vector2(375f, 128f),
                Color.white);

            CreateText(
                decisions,
                "Crew Target Header",
                "ONE RANGER CREW — CHOOSE WHERE THEY GO",
                16,
                TextAnchor.MiddleLeft,
                new Vector2(20f, -188f),
                new Vector2(375f, 28f),
                new Color(0.35f, 1f, 0.72f));
            _crewTargetText = CreateText(
                decisions,
                "Crew Target",
                string.Empty,
                15,
                TextAnchor.MiddleLeft,
                new Vector2(20f, -218f),
                new Vector2(375f, 28f),
                new Color(0.78f, 0.9f, 0.9f));
            _crewTargetRidgeButton = CreateButton(
                decisions,
                "Crew Target Visitor Ridge",
                "VISITOR RIDGE",
                new Vector2(180f, 36f),
                new Vector2(20f, -250f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                () => SelectCrewTarget(ParkContentIds.VisitorRidgeParcel));
            _crewTargetMeadowButton = CreateButton(
                decisions,
                "Crew Target Quiet Meadow",
                "QUIET MEADOW",
                new Vector2(180f, 36f),
                new Vector2(215f, -250f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                () => SelectCrewTarget(ParkContentIds.QuietMeadowParcel));
            AddTooltip(
                _crewTargetRidgeButton.gameObject,
                () => CrewTargetTooltip(ParkContentIds.VisitorRidgeParcel));
            AddTooltip(
                _crewTargetMeadowButton.gameObject,
                () => CrewTargetTooltip(ParkContentIds.QuietMeadowParcel));

            CreateText(
                decisions,
                "Crew Task Header",
                "RESTORATION WORK",
                16,
                TextAnchor.MiddleLeft,
                new Vector2(20f, -298f),
                new Vector2(375f, 26f),
                new Color(0.35f, 1f, 0.72f));
            FieldCrewTaskKind[] crewTasks =
            {
                FieldCrewTaskKind.StabilizeGround,
                FieldCrewTaskKind.RestoreHabitat,
                FieldCrewTaskKind.EmergencyRecovery
            };
            for (int i = 0; i < crewTasks.Length; i++)
            {
                FieldCrewTaskKind task = crewTasks[i];
                ParkResourceCost cost = FirstReopeningSystem.CrewCost(task);
                float duration =
                    FirstReopeningSystem.CrewDurationTicks(task) *
                    ParkTuning.SimulationStep;
                Button button = CreateButton(
                    decisions,
                    $"{task} Crew Task",
                    $"{FirstReopeningSystem.CrewTaskName(task).ToUpperInvariant()}  " +
                    $"{FormatCost(cost)}  {duration:0}s",
                    new Vector2(375f, 39f),
                    new Vector2(20f, -330f - i * 45f),
                    new Vector2(0f, 1f),
                    new Vector2(0f, 1f),
                    () => AssignFieldCrew(task));
                button.GetComponentInChildren<Text>().fontSize = 15;
                _crewTaskButtons.Add(task, button);
                AddTooltip(button.gameObject, () => CrewTaskTooltip(task));
            }

            CreateText(
                decisions,
                "Surge Route Header",
                "STEAM DIVERSION",
                16,
                TextAnchor.MiddleLeft,
                new Vector2(20f, -478f),
                new Vector2(375f, 26f),
                new Color(0.35f, 1f, 0.72f));
            SurgeRoute[] routes =
            {
                SurgeRoute.Grid,
                SurgeRoute.ShieldVisitorRidge,
                SurgeRoute.ShieldQuietMeadow
            };
            for (int i = 0; i < routes.Length; i++)
            {
                SurgeRoute route = routes[i];
                string label = route == SurgeRoute.Grid
                    ? "FEED GRID\nFULL POWER"
                    : route == SurgeRoute.ShieldVisitorRidge
                        ? "PROTECT\nRIDGE"
                        : "PROTECT\nMEADOW";
                Button button = CreateButton(
                    decisions,
                    $"{route} Surge Route",
                    label,
                    new Vector2(115f, 54f),
                    new Vector2(20f + i * 130f, -510f),
                    new Vector2(0f, 1f),
                    new Vector2(0f, 1f),
                    () => SetSurgeRoute(route));
                button.GetComponentInChildren<Text>().fontSize = 14;
                _surgeRouteButtons.Add(route, button);
                AddTooltip(button.gameObject, () => SurgeRouteTooltip(route));
            }
            CreateText(
                decisions,
                "Surge Route Note",
                "The diversion locks once a surge begins. Protecting one area reserves 2 power.",
                14,
                TextAnchor.UpperLeft,
                new Vector2(20f, -574f),
                new Vector2(375f, 54f),
                new Color(0.68f, 0.8f, 0.82f));

            RectTransform ledger = CreatePanel(
                board,
                "Decision Ledger",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(490f, 650f),
                new Vector2(866f, -124f),
                new Color(0.045f, 0.09f, 0.095f, 0.98f));
            CreateText(
                ledger,
                "Decision Ledger Header",
                "STORY OF THE RESTORATION",
                22,
                TextAnchor.MiddleCenter,
                new Vector2(18f, -12f),
                new Vector2(454f, 38f),
                new Color(1f, 0.72f, 0.22f));
            CreateText(
                ledger,
                "Decision Ledger Intro",
                "The choices that shaped the park: where restoration began, how " +
                "visitors returned, and where each steam surge was sent.",
                15,
                TextAnchor.UpperLeft,
                new Vector2(22f, -58f),
                new Vector2(446f, 54f),
                new Color(0.68f, 0.8f, 0.82f));
            _decisionLedgerText = CreateText(
                ledger,
                "Decision Ledger Entries",
                string.Empty,
                16,
                TextAnchor.UpperLeft,
                new Vector2(22f, -120f),
                new Vector2(446f, 430f),
                Color.white);
            CreateText(
                ledger,
                "Decision Ledger Legend",
                "<color=#79FFD0><b>HOW THE LAND HEALS</b></color>\n" +
                "Open trails fund the work; closed trails recover faster. Diverting " +
                "a surge away from one area sends more strain toward the other.",
                15,
                TextAnchor.UpperLeft,
                new Vector2(22f, -554f),
                new Vector2(446f, 78f),
                new Color(0.78f, 0.9f, 0.9f));

            _stewardshipPanel.SetActive(false);
        }

        private void BuildParcelCard(
            RectTransform board,
            string parcelId,
            Vector2 anchoredPosition)
        {
            string displayName = ParcelDisplayName(parcelId);
            RectTransform card = CreatePanel(
                board,
                $"{displayName} Parcel Card",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(395f, 306f),
                anchoredPosition,
                new Color(0.045f, 0.09f, 0.095f, 0.98f));
            CreateText(
                card,
                $"{displayName} Header",
                displayName.ToUpperInvariant(),
                22,
                TextAnchor.MiddleLeft,
                new Vector2(18f, -12f),
                new Vector2(359f, 34f),
                new Color(1f, 0.72f, 0.22f));
            Text status = CreateText(
                card,
                $"{displayName} Status",
                string.Empty,
                16,
                TextAnchor.UpperLeft,
                new Vector2(18f, -50f),
                new Vector2(359f, 102f),
                Color.white);
            _parcelStatusTexts.Add(parcelId, status);

            Button commit = CreateButton(
                card,
                $"{displayName} Commitment",
                "RESTORE THIS AREA FIRST",
                new Vector2(359f, 40f),
                new Vector2(18f, -156f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                () => CommitReopening(parcelId));
            commit.GetComponentInChildren<Text>().fontSize = 16;
            _commitButtons.Add(parcelId, commit);
            AddTooltip(commit.gameObject, () => CommitmentTooltip(parcelId));

            CreateText(
                card,
                $"{displayName} Policy Header",
                "VISITOR PLAN",
                15,
                TextAnchor.MiddleLeft,
                new Vector2(18f, -204f),
                new Vector2(359f, 26f),
                new Color(0.35f, 1f, 0.72f));
            ParcelAccessPolicy[] policies =
            {
                ParcelAccessPolicy.Closed,
                ParcelAccessPolicy.Restricted,
                ParcelAccessPolicy.Open
            };
            Dictionary<ParcelAccessPolicy, Button> parcelPolicyButtons =
                new Dictionary<ParcelAccessPolicy, Button>();
            for (int i = 0; i < policies.Length; i++)
            {
                ParcelAccessPolicy policy = policies[i];
                Button button = CreateButton(
                    card,
                    $"{displayName} {policy} Policy",
                    FirstReopeningSystem.PolicyName(policy).ToUpperInvariant(),
                    new Vector2(113f, 46f),
                    new Vector2(18f + i * 123f, -238f),
                    new Vector2(0f, 1f),
                    new Vector2(0f, 1f),
                    () => SetParcelPolicy(parcelId, policy));
                button.GetComponentInChildren<Text>().fontSize = 14;
                parcelPolicyButtons.Add(policy, button);
                AddTooltip(
                    button.gameObject,
                    () => ParcelPolicyTooltip(parcelId, policy));
            }

            _policyButtons.Add(parcelId, parcelPolicyButtons);
        }

        private void CommitReopening(string parcelId)
        {
            if (_world.Commands.TryCommitReopening(parcelId, out string reason))
            {
                _crewTargetParcelId = parcelId;
                ShowNotice(
                    $"{ParcelDisplayName(parcelId)} will be restored first. The first steam surge is now forecast.",
                    new Color(0.35f, 1f, 0.72f),
                    3.5f);
            }
            else
            {
                ShowNotice(reason, new Color(1f, 0.38f, 0.22f), 4f);
            }

            Refresh();
        }

        private void SetParcelPolicy(
            string parcelId,
            ParcelAccessPolicy policy)
        {
            if (_world.Commands.TrySetParcelPolicy(
                    parcelId,
                    policy,
                    out string reason))
            {
                ShowNotice(
                    $"{ParcelDisplayName(parcelId)} is now " +
                    $"{FirstReopeningSystem.PolicyName(policy)}.",
                    new Color(0.35f, 1f, 0.72f),
                    3f);
            }
            else
            {
                ShowNotice(reason, new Color(1f, 0.38f, 0.22f), 4f);
            }

            Refresh();
        }

        private void SelectCrewTarget(string parcelId)
        {
            _crewTargetParcelId = parcelId;
            ShowNotice(
                $"Ranger crew destination: {ParcelDisplayName(parcelId)}.",
                new Color(0.35f, 1f, 0.72f),
                2.4f);
            Refresh();
        }

        private void AssignFieldCrew(FieldCrewTaskKind task)
        {
            if (_world.Commands.TryAssignFieldCrew(
                    task,
                    _crewTargetParcelId,
                    out string reason))
            {
                ShowNotice(
                    $"{FirstReopeningSystem.CrewTaskName(task)} assigned in " +
                    $"{ParcelDisplayName(_crewTargetParcelId)}.",
                    new Color(0.35f, 1f, 0.72f),
                    3.5f);
            }
            else
            {
                ShowNotice(reason, new Color(1f, 0.38f, 0.22f), 4f);
            }

            Refresh();
        }

        private void SetSurgeRoute(SurgeRoute route)
        {
            if (_world.Commands.TrySetSurgeRoute(route, out string reason))
            {
                ShowNotice(
                    $"Diversion valve: {FirstReopeningSystem.RouteName(route)}.",
                    new Color(0.35f, 1f, 0.72f),
                    3.5f);
            }
            else
            {
                ShowNotice(reason, new Color(1f, 0.38f, 0.22f), 4f);
            }

            Refresh();
        }

        private void PurchaseResearch(ResearchUpgrade upgrade)
        {
            if (_world.Simulation.TryPurchaseResearch(upgrade, out string reason))
            {
                ShowNotice(
                    $"{ParkTuning.ResearchName(upgrade)} complete.",
                    new Color(0.35f, 1f, 0.72f),
                    3f);
            }
            else
            {
                ShowNotice(reason, new Color(1f, 0.38f, 0.22f), 3.5f);
            }

            Refresh();
        }

        private void Refresh()
        {
            if (_world == null || _world.Simulation == null)
            {
                return;
            }

            ParkSimulation simulation = _world.Simulation;
            ParkHudPresentationSnapshot uiSnapshot =
                new ParkHudPresentationSnapshot(_world);
            PressureBand band = uiSnapshot.PressureBand;
            _pressureText.text =
                $"{uiSnapshot.Pressure:0}%  {band.ToString().ToUpperInvariant()}";
            _pressureFill.fillAmount = uiSnapshot.Pressure / 100f;
            _pressureFill.color = BandColor(band);
            string reserve = uiSnapshot.PowerReserve >= 0
                ? $"+{uiSnapshot.PowerReserve} RESERVE"
                : $"{uiSnapshot.PowerReserve} DEFICIT";
            _powerText.text =
                uiSnapshot.IsBlackout
                    ? $"{uiSnapshot.PowerDemand}/{uiSnapshot.PowerCapacity}\n" +
                      "<color=#C44639>BLACKOUT</color>"
                    : $"{uiSnapshot.PowerDemand}/{uiSnapshot.PowerCapacity}\n" +
                      $"<size=10>{reserve}</size>";
            _resourcesText.text =
                $"<b>${uiSnapshot.Cash}</b>    " +
                $"<color=#3E9B4F>◆</color> <size=10>CONSERVATION CREDITS</size> " +
                $"<b>{uiSnapshot.Sparks}</b>    " +
                $"<color=#C98A1B>■</color> <size=10>SALVAGE</size> " +
                $"<b>{uiSnapshot.Scrap}</b>    " +
                $"<color=#E86F2D>◆</color> <size=10>RENOWN</size> " +
                $"<b>{uiSnapshot.Prestige}</b>    " +
                $"<color=#C98A1B>★</color> <b>{uiSnapshot.ParkRating}/5</b>";
            string speed = uiSnapshot.IsPaused
                ? "PAUSED"
                : $"{uiSnapshot.SimulationSpeed:0}X";
            _timeText.text =
                $"DAY {uiSnapshot.DayNumber}  {uiSnapshot.DayPhase.ToUpperInvariant()}\n" +
                $"{uiSnapshot.Weather.ToUpperInvariant()}  -  {speed}";
            _leftNavigation?.SetMapMode(_world.MapMode);

            FirstReopeningSnapshot reopening = uiSnapshot.FirstReopening;
            LivingYellowstoneSnapshot openRange =
                uiSnapshot.LivingYellowstone;
            LivingGeothermalSnapshot living = uiSnapshot.LivingGeothermal;
            ControlledPublicAccessSnapshot access =
                uiSnapshot.ControlledPublicAccess;
            RewildingSnapshot rewilding = uiSnapshot.Rewilding;
            TutorialStepInfo tutorial = uiSnapshot.Tutorial;
            _fieldGuide?.BindCoach(
                tutorial.Title,
                tutorial.Instruction);
            _tutorialHeaderText.text =
                uiSnapshot.FirstMeadow.IsActive
                ? $"LEAD RANGER RANDY  -  STEP " +
                  $"{tutorial.DisplayNumber}/{tutorial.Total}"
                : openRange.IsAvailable &&
                !openRange.IsTutorialComplete
                ? $"LIVING YELLOWSTONE GUIDE  -  STEP " +
                  $"{tutorial.DisplayNumber}/{tutorial.Total}"
                : rewilding.IsAvailable && !rewilding.IsTutorialComplete
                ? $"WILDLIFE & HABITAT GUIDE  -  STEP " +
                  $"{tutorial.DisplayNumber}/{tutorial.Total}"
                : access.IsAvailable && !access.IsTutorialComplete
                ? $"TRAILS & VISITORS GUIDE  —  STEP " +
                  $"{tutorial.DisplayNumber}/{tutorial.Total}"
                : living.IsAvailable && !living.IsTutorialComplete
                    ? $"GEYSER CARE GUIDE  —  STEP " +
                      $"{tutorial.DisplayNumber}/{tutorial.Total}"
                : uiSnapshot.IsVictory
                    ? "RESTORATION COMPLETE"
                    : reopening.IsActive
                    ? $"RESTORATION MAP GUIDE  —  STEP " +
                      $"{tutorial.DisplayNumber}/{tutorial.Total}"
                    : $"RESTORATION COACH  -  STEP " +
                      $"{tutorial.DisplayNumber}/{tutorial.Total}";
            _objectiveText.text = tutorial.Title;
            _hintText.text =
                $"<color=#E86F2D><b>WHY</b></color>  {tutorial.Why}\n\n" +
                $"<color=#3E9B4F><b>DO THIS</b></color>  {tutorial.Instruction}";
            _tutorialProgressText.text =
                $"<b>LIVE CHECKLIST</b>  {tutorial.Progress}";
            _tutorialActionButton.GetComponentInChildren<Text>().text =
                tutorial.ActionLabel;
            _tutorialActionButton.interactable =
                !simulation.IsVictory &&
                !(!reopening.IsActive &&
                  tutorial.Index == 13 &&
                  simulation.IsQuietViewing);

            IncidentInfo incident = simulation.ActiveIncident;
            if (openRange.IsAvailable &&
                !openRange.IsTutorialComplete)
            {
                _operationsText.text =
                    BuildLivingYellowstoneOperations(openRange);
                _stewardshipButton.GetComponentInChildren<Text>().text =
                    "LIVING YELLOWSTONE [M]";
            }
            else if (rewilding.IsAvailable)
            {
                _operationsText.text =
                    BuildRewildingOperations(rewilding);
                _stewardshipButton.GetComponentInChildren<Text>().text =
                    "WILDLIFE & HABITAT [M]";
            }
            else if (access.IsAvailable)
            {
                _operationsText.text =
                    BuildControlledPublicAccessOperations(access);
                _stewardshipButton.GetComponentInChildren<Text>().text =
                    "TRAILS & VISITORS [M]";
            }
            else if (living.IsAvailable)
            {
                _operationsText.text =
                    BuildLivingGeothermalOperations(living);
                _stewardshipButton.GetComponentInChildren<Text>().text =
                    "GEYSER CARE [M]";
            }
            else if (reopening.IsAvailable)
            {
                _operationsText.text =
                    BuildFirstReopeningOperations(reopening);
                _stewardshipButton.GetComponentInChildren<Text>().text =
                    reopening.IsComplete
                        ? "VIEW RESTORATION STORY [M]"
                        : "OPEN RESTORATION MAP [M]";
            }
            else
            {
                _operationsText.text =
                    incident.Kind == IncidentKind.None
                        ? $"{incident.Title}\n" +
                          $"Stable {simulation.StableOperationSeconds:0}s  |  " +
                          $"Satisfaction {_world.VisitorSatisfaction:0}%"
                        : $"{incident.Title}   {incident.RemainingSeconds:0}s\n" +
                          $"Panicking {_world.PanickingVisitors}  |  " +
                          $"Satisfaction {_world.VisitorSatisfaction:0}%";
                _stewardshipButton.GetComponentInChildren<Text>().text =
                    "OPEN PARK MAP [M]";
            }

            bool critical =
                uiSnapshot.IsBlackout ||
                band == PressureBand.Critical ||
                band == PressureBand.Imminent ||
                reopening.IsSurgeActive ||
                living.OperatingDebt > 0 ||
                access.OperatingDebt > 0 ||
                access.IsEmergencyClosure ||
                HighestRouteLoad(access) >= RouteLoadBand.Gridlocked ||
                LowestLivingRangeCondition(openRange) < 35f ||
                (rewilding.IsAvailable &&
                 LowestHabitatHealth(rewilding) < 30f);
            bool watch =
                !critical &&
                (band == PressureBand.Warm ||
                 uiSnapshot.ActiveIncident.Kind != IncidentKind.None ||
                 reopening.IsForecast ||
                 !string.IsNullOrEmpty(reopening.ConsequenceParcelId) ||
                 HighestGeothermalRisk(living) >= GeothermalRiskBand.Watch ||
                 access.IsRecovery ||
                 access.IsShuttleWaveActive ||
                 HighestRouteLoad(access) >= RouteLoadBand.Busy ||
                 HighestLivingRangeDisturbance(openRange) >= 65f ||
                 (rewilding.IsAvailable &&
                  (LowestHabitatHealth(rewilding) < 55f ||
                   HasDecliningWildlife(rewilding))));
            _priorityRail.SeverityText.text = critical
                ? "CRITICAL - ACT NOW"
                : watch
                    ? "WATCH - PLAN A RESPONSE"
                    : "STABLE - MONITOR";
            _priorityRail.SeverityText.color = critical
                ? ParkUiTheme.Critical
                : watch
                    ? ParkUiTheme.Watch
                    : ParkUiTheme.Leaf;
            _priorityRail.SeverityChip.color = critical
                ? ParkUiTheme.CriticalSoft
                : watch
                    ? ParkUiTheme.GeyserSoft
                    : ParkUiTheme.LeafSoft;
            _eventText.text = BuildEventRail(2);

            string modeLabel;
            string modeText;
            switch (_world.ActiveMode)
            {
                case PlacementMode.Build:
                    modeLabel = "BUILD";
                    int scrapCost =
                        ParkTuning.ScrapCost(_world.ActiveBuildKind);
                    string buildCost =
                        scrapCost > 0
                            ? $"${ParkTuning.Cost(_world.ActiveBuildKind)} + " +
                              $"{scrapCost} Salvage"
                            : $"${ParkTuning.Cost(_world.ActiveBuildKind)}";
                    string placementState = _hasPlacementPreview
                        ? _placementPreviewValid
                            ? $"  |  <color=#3E9B4F><b>LAND READY</b></color>  " +
                              $"ROT {_placementPreviewRotation * 90}\u00B0  " +
                              _placementPreviewReason
                            : $"  |  <color=#C44639><b>BLOCKED</b></color>  " +
                              _placementPreviewReason
                        : string.Empty;
                    modeText =
                        $"<b>{ParkTuning.DisplayName(_world.ActiveBuildKind)}</b>  " +
                        $"{buildCost}  -  " +
                        "Choose one piece of land  |  R rotate  |  Right-click cancel" +
                        placementState;
                    break;
                case PlacementMode.Demolish:
                    modeLabel = "REMOVE";
                    modeText =
                        "Choose a structure to reclaim half its building cost. " +
                        "Right-click cancels.";
                    break;
                case PlacementMode.Repair:
                    modeLabel = "REPAIR";
                    modeText =
                        "Choose a damaged structure to return it to service. " +
                        "Right-click cancels.";
                    break;
                default:
                    modeLabel = "OBSERVE";
                    modeText =
                        "Select a valve, wildlife call, overlook, or park area.";
                    break;
            }

            _toolModeText.text = modeLabel;
            _toolText.text = modeText;
            _pauseButton.GetComponentInChildren<Text>().text =
                _world.IsPaused ? "Resume [Space]" : "Pause [Space]";
            ParkUiFactory.SetButtonSelected(
                _leftNavigation.BuildButton,
                IsBuildDrawerVisible);

            foreach (KeyValuePair<BuildKind, Button> pair in _buildButtons)
            {
                bool unlocked = simulation.IsBuildUnlocked(pair.Key, out _);
                _buildDrawer.SetBuildState(
                    pair.Key,
                    unlocked,
                    simulation.Cash >= ParkTuning.Cost(pair.Key),
                    simulation.Scrap >= ParkTuning.ScrapCost(pair.Key),
                    _world.ActiveMode == PlacementMode.Build &&
                    _world.ActiveBuildKind == pair.Key);
            }

            if (_journalPanel != null)
            {
                _journalResourcesText.text =
                    $"Available: {simulation.Conservation} Conservation Credits  |  " +
                    $"{simulation.Scrap} Salvage";
                _journalSpeciesText.text =
                    "<b>CONSERVATION CODEX</b>\n\n" +
                    $"BISON\nViews {simulation.PerfectViews}   " +
                    $"Status {simulation.BisonConservation}/100\n" +
                    "Responds to the Bison Call. Tolerates pressure below 95%.\n\n" +
                    $"RED FOX\nViews {simulation.FoxViews}   " +
                    $"Status {simulation.FoxConservation}/100\n" +
                    "Set the Scenic Overlook to Quiet Viewing (4), use the Foxcall Whistle, " +
                    "and hold pressure below 75%.\n\n" +
                    $"ELK\nViews {simulation.ElkViews}   " +
                    $"Status {simulation.ElkConservation}/100\n" +
                    "Returns after a Prismatic Bloom matures.\n\n" +
                    $"PARK RATING {simulation.ParkRating}/5\n" +
                    $"Incidents completed {simulation.IncidentsCompleted}";
                foreach (KeyValuePair<ResearchUpgrade, Button> pair in _researchButtons)
                {
                    int sparks = ParkTuning.SparkCost(pair.Key);
                    int scrap = ParkTuning.ResearchScrapCost(pair.Key);
                    bool complete = simulation.HasResearch(pair.Key);
                    bool prerequisiteMet =
                        pair.Key != ResearchUpgrade.HabitatScience ||
                        simulation.HasResearch(ResearchUpgrade.FoxCalibration);
                    if (pair.Key == ResearchUpgrade.FieldOptics)
                    {
                        prerequisiteMet = simulation.FoxViews > 0;
                    }

                    pair.Value.interactable =
                        simulation.BasinCertified &&
                        !complete &&
                        prerequisiteMet &&
                        simulation.Conservation >= sparks &&
                        simulation.Scrap >= scrap;
                    Text researchLabel = pair.Value.GetComponentInChildren<Text>();
                    researchLabel.text =
                        $"<b>{ParkTuning.ResearchName(pair.Key)}</b>  " +
                        (complete
                            ? "[COMPLETE]"
                            : $"{sparks} Conservation Credits + {scrap} Salvage") +
                        $"\n<size=15>{ParkTuning.ResearchDescription(pair.Key)}</size>";
                }
            }

            SetButtonSelected(_demolishButton, _world.ActiveMode == PlacementMode.Demolish);
            SetButtonSelected(_repairButton, _world.ActiveMode == PlacementMode.Repair);

            if (IsStewardshipVisible)
            {
                RefreshStewardshipBoard(_world.Snapshot);
            }

            if (IsGeothermalManagementVisible)
            {
                _geothermalView.Bind(uiSnapshot);
            }

            if (IsLivingYellowstoneVisible)
            {
                _livingYellowstoneView.Bind(uiSnapshot);
            }

            if (IsControlledAccessVisible)
            {
                _controlledAccessView.Bind(uiSnapshot);
            }

            if (IsRewildingManagementVisible)
            {
                _rewildingView.Bind(rewilding);
            }

            if (IsAnimalLivesVisible)
            {
                _animalLivesView.Bind(uiSnapshot.AnimalLives);
            }

            if (simulation.IsVictory && !_victoryPanel.activeSelf)
            {
                ShowVictory();
            }
            else if (!simulation.IsVictory && _victoryPanel.activeSelf)
            {
                _victoryPanel.SetActive(false);
            }
        }

        private string BuildFirstReopeningOperations(
            FirstReopeningSnapshot reopening)
        {
            if (reopening.IsComplete)
            {
                return
                    "<b>FIRST TRAIL RESTORED</b>\n" +
                    $"{ParcelDisplayName(reopening.CommittedParcelId)} reopened  |  " +
                    $"Surges {reopening.SurgesResolved}/" +
                    $"{ParkTuning.FirstReopeningSurgeCount}";
            }

            if (string.IsNullOrEmpty(reopening.CommittedParcelId))
            {
                return
                    "<b>CHOOSE WHERE THE PARK RETURNS FIRST</b>\n" +
                    "Compare both damaged areas, then begin restoring one.";
            }

            string phase = FormatReopeningPhase(reopening.Phase).ToUpperInvariant();
            string timer = reopening.PhaseSecondsRemaining > 0f
                ? $"  {reopening.PhaseSecondsRemaining:0}s"
                : string.Empty;
            string crew = reopening.CrewTask == FieldCrewTaskKind.None
                ? "Crew ready"
                : $"Crew {reopening.CrewSecondsRemaining:0}s";
            return
                $"<b>{phase}</b>{timer}  |  SURGE " +
                $"{reopening.CurrentSurgeNumber}/{ParkTuning.FirstReopeningSurgeCount}\n" +
                $"{ParcelDisplayName(reopening.CommittedParcelId)}  |  {crew}  |  " +
                $"{FirstReopeningSystem.RouteName(reopening.Route)}";
        }

        private static string BuildLivingYellowstoneOperations(
            LivingYellowstoneSnapshot openRange)
        {
            if (openRange.OpenPlanningEnabled)
            {
                return
                    "<b>OPEN PARK PLAN  -  SOUTH GATE</b>\n" +
                    $"ROAD {openRange.ParkRoadTiles}   |   " +
                    $"TRAIL {openRange.RangerTrailTiles}   |   " +
                    $"VISITORS {openRange.AdditionalVisitors}   |   " +
                    $"TRAFFIC POLLUTION " +
                    $"{openRange.RoadPollutionPerSecond:0.00}/s";
            }

            if (!openRange.HasCommitted)
            {
                return
                    "<b>THE FIRST MEADOW NEEDS A WIDER WORLD</b>\n" +
                    "Compare the northern crossing with the southern wetlands.";
            }

            string crew = openRange.IsCrewBusy
                ? $"{LivingYellowstoneSystem.WorkDisplayName(openRange.ActiveWork).ToUpperInvariant()} " +
                  $"{openRange.WorkSecondsRemaining:0}s"
                : "CREW READY";
            return
                $"<b>{LivingYellowstoneSystem.DirectionDisplayName(openRange.Direction).ToUpperInvariant()}  -  {crew}</b>\n" +
                $"HEALED {openRange.RestoredSites}/6   |   " +
                $"CONNECTED {openRange.RouteConnectedSites}/7   |   " +
                $"{LivingYellowstoneSystem.AccessDisplayName(openRange.Access).ToUpperInvariant()}   |   " +
                $"WILDLIFE MOVES {openRange.WildlifeMoves}";
        }

        private static string BuildLivingGeothermalOperations(
            LivingGeothermalSnapshot living)
        {
            GeothermalDistrictSnapshot ridge =
                living.District(ParkContentIds.VisitorRidgeParcel);
            GeothermalDistrictSnapshot meadow =
                living.District(ParkContentIds.QuietMeadowParcel);
            string crew = living.CrewTask == DistrictCrewTaskKind.None
                ? "CREW READY"
                : $"{LivingGeothermalSystem.CrewTaskDisplayName(living.CrewTask).ToUpperInvariant()} " +
                  $"{living.CrewSecondsRemaining:0}s";
            return
                $"<b>GEYSER CARE  —  " +
                $"{LivingGeothermalSystem.AutomationDisplayName(living.AutomationPriority).ToUpperInvariant()}</b>\n" +
                $"RIDGE {ridge.RiskBand.ToString().ToUpperInvariant()}  " +
                $"{ridge.Condition:0}%   |   MEADOW " +
                $"{meadow.RiskBand.ToString().ToUpperInvariant()}  " +
                $"{meadow.Condition:0}%   |   {crew}";
        }

        private static string BuildControlledPublicAccessOperations(
            ControlledPublicAccessSnapshot access)
        {
            PublicAccessDistrictSnapshot ridge =
                access.District(ParkContentIds.VisitorRidgeParcel);
            PublicAccessDistrictSnapshot meadow =
                access.District(ParkContentIds.QuietMeadowParcel);
            string phase = access.IsEmergencyClosure
                ? $"CLOSED {access.ClosureSecondsRemaining:0}s"
                : access.IsRecovery
                    ? $"REOPENING {access.RecoverySecondsRemaining:0}s"
                    : access.IsShuttleWaveActive
                        ? $"SHUTTLE {access.ShuttleSecondsRemaining:0}s"
                        : "ROUTES OPEN";
            return
                $"<b>TRAILS & VISITORS  —  {phase}</b>\n" +
                $"RIDGE {ridge.LoadBand.ToString().ToUpperInvariant()} " +
                $"Q {ridge.Queue:0.0}   |   MEADOW " +
                $"{meadow.LoadBand.ToString().ToUpperInvariant()} " +
                $"Q {meadow.Queue:0.0}   |   " +
                $"{ControlledPublicAccessSystem.StaffingDisplayName(access.StaffingPriority).ToUpperInvariant()}";
        }

        private static string BuildRewildingOperations(
            RewildingSnapshot rewilding)
        {
            string crew = rewilding.ActiveProject ==
                          RestorationProjectKind.None
                ? "CREW READY"
                : $"{RewildingSystem.ProjectDisplayName(rewilding.ActiveProject).ToUpperInvariant()} " +
                  $"{rewilding.ProjectProgress * 100f:0}%";
            List<string> wildlife = new List<string>();
            for (int i = 0; i < rewilding.Species.Count; i++)
            {
                WildlifeSpeciesSnapshot species = rewilding.Species[i];
                wildlife.Add(
                    $"{species.DisplayName.ToUpperInvariant()} " +
                    $"{species.TotalPopulation:0.0} " +
                    SpeciesTrendWord(species.TrendBand));
            }

            return
                $"<b>{RewildingSystem.SeasonDisplayName(rewilding.Season).ToUpperInvariant()} RANGE  -  {crew}</b>\n" +
                $"{string.Join("   |   ", wildlife)}   |   " +
                $"NEXT CHECK {rewilding.NextWildlifeCheckSeconds:0}s";
        }

        private static string SpeciesTrendWord(WildlifeTrendBand band)
        {
            switch (band)
            {
                case WildlifeTrendBand.Growing:
                    return "UP";
                case WildlifeTrendBand.Declining:
                    return "DOWN";
                default:
                    return "STEADY";
            }
        }

        private static float LowestHabitatHealth(
            RewildingSnapshot rewilding)
        {
            float lowest = 100f;
            for (int i = 0; i < rewilding.Parcels.Count; i++)
            {
                lowest = Mathf.Min(
                    lowest,
                    rewilding.Parcels[i].HabitatHealth);
            }

            return lowest;
        }

        private static float LowestLivingRangeCondition(
            LivingYellowstoneSnapshot openRange)
        {
            if (!openRange.HasCommitted || openRange.Tiles.Count <= 1)
            {
                return 100f;
            }

            float lowest = 100f;
            for (int i = 1; i < openRange.Tiles.Count; i++)
            {
                LivingYellowstoneTileSnapshot tile =
                    openRange.Tiles[i];
                if (tile.Project != YellowstoneSiteProject.None)
                {
                    lowest = Mathf.Min(lowest, tile.Condition);
                }
            }

            return lowest;
        }

        private static float HighestLivingRangeDisturbance(
            LivingYellowstoneSnapshot openRange)
        {
            float highest = 0f;
            for (int i = 1; i < openRange.Tiles.Count; i++)
            {
                if (openRange.Tiles[i].RouteConnected)
                {
                    highest = Mathf.Max(
                        highest,
                        openRange.Tiles[i].Disturbance);
                }
            }

            return highest;
        }

        private static bool HasDecliningWildlife(
            RewildingSnapshot rewilding)
        {
            for (int i = 0; i < rewilding.Species.Count; i++)
            {
                if (rewilding.Species[i].TrendBand ==
                    WildlifeTrendBand.Declining)
                {
                    return true;
                }
            }

            return false;
        }

        private static GeothermalRiskBand HighestGeothermalRisk(
            LivingGeothermalSnapshot living)
        {
            GeothermalRiskBand highest = GeothermalRiskBand.Stable;
            for (int i = 0; i < living.Districts.Count; i++)
            {
                if (living.Districts[i].RiskBand > highest)
                {
                    highest = living.Districts[i].RiskBand;
                }
            }

            return highest;
        }

        private static RouteLoadBand HighestRouteLoad(
            ControlledPublicAccessSnapshot access)
        {
            RouteLoadBand highest = RouteLoadBand.Clear;
            for (int i = 0; i < access.Districts.Count; i++)
            {
                if (access.Districts[i].LoadBand > highest)
                {
                    highest = access.Districts[i].LoadBand;
                }
            }

            return highest;
        }

        private string BuildEventRail(int maxLines)
        {
            if (_eventLines.Count == 0)
            {
                return "Field log is ready.";
            }

            int count = Mathf.Min(maxLines, _eventLines.Count);
            string result = _eventLines[0];
            for (int i = 1; i < count; i++)
            {
                result += "\n" + _eventLines[i];
            }

            return result;
        }

        private void RefreshStewardshipBoard(ParkSnapshot snapshot)
        {
            FirstReopeningSnapshot reopening = snapshot.FirstReopening;
            if (!reopening.IsAvailable)
            {
                _stewardshipSubtitleText.text =
                    "<color=#FFBE4D><b>LOCKED</b></color>  Complete Basin " +
                    "Certification to begin restoring the outer trails.";
            }
            else if (reopening.IsComplete)
            {
                _stewardshipSubtitleText.text =
                    "<color=#79FFD0><b>TRAIL RESTORED</b></color>  The first public " +
                    "trail survived two surges. Ranger work remains available.";
            }
            else
            {
                _stewardshipSubtitleText.text =
                    "Choose who returns, how much access the land can bear, and " +
                    "where surge pressure is allowed to fall.";
            }

            RefreshParcelCard(
                snapshot,
                reopening,
                ParkContentIds.VisitorRidgeParcel);
            RefreshParcelCard(
                snapshot,
                reopening,
                ParkContentIds.QuietMeadowParcel);

            string commitment = string.IsNullOrEmpty(reopening.CommittedParcelId)
                ? "Not chosen"
                : ParcelDisplayName(reopening.CommittedParcelId);
            string crew = reopening.CrewTask == FieldCrewTaskKind.None
                ? "Ready for work"
                : $"{FirstReopeningSystem.CrewTaskName(reopening.CrewTask)} - " +
                  $"{ParcelDisplayName(reopening.CrewParcelId)} " +
                  $"{reopening.CrewSecondsRemaining:0}s";
            string phaseTimer = reopening.PhaseSecondsRemaining > 0f
                ? $" ({reopening.PhaseSecondsRemaining:0}s)"
                : string.Empty;
            string consequence = string.IsNullOrEmpty(reopening.ConsequenceParcelId)
                ? "No repairs waiting"
                : $"Repairs waiting in " +
                  $"{ParcelDisplayName(reopening.ConsequenceParcelId)}";
            _stewardshipStateText.text =
                $"<b>STAGE</b>  {FormatReopeningPhase(reopening.Phase)}{phaseTimer}\n" +
                $"<b>RESTORING FIRST</b>  {commitment}\n" +
                $"<b>RANGER CREW</b>  {crew}\n" +
                $"<b>STEAM DIVERSION</b>  {FirstReopeningSystem.RouteName(reopening.Route)}\n" +
                $"<b>REPAIRS</b>  {consequence}";

            _crewTargetText.text =
                $"Selected: <b>{ParcelDisplayName(_crewTargetParcelId)}</b>";
            bool canUseStewardship = reopening.IsAvailable;
            _crewTargetRidgeButton.interactable = canUseStewardship;
            _crewTargetMeadowButton.interactable = canUseStewardship;
            SetButtonSelected(
                _crewTargetRidgeButton,
                _crewTargetParcelId == ParkContentIds.VisitorRidgeParcel);
            SetButtonSelected(
                _crewTargetMeadowButton,
                _crewTargetParcelId == ParkContentIds.QuietMeadowParcel);

            if (TryGetParcel(
                    snapshot,
                    _crewTargetParcelId,
                    out ParcelSnapshot crewParcel))
            {
                foreach (KeyValuePair<FieldCrewTaskKind, Button> pair in
                         _crewTaskButtons)
                {
                    bool selected = reopening.CrewTask == pair.Key &&
                                    reopening.CrewParcelId == _crewTargetParcelId;
                    SetButtonSelected(pair.Value, selected);
                    pair.Value.interactable =
                        CanAssignCrew(snapshot, reopening, crewParcel, pair.Key);
                }
            }

            foreach (KeyValuePair<SurgeRoute, Button> pair in
                     _surgeRouteButtons)
            {
                SetButtonSelected(pair.Value, reopening.Route == pair.Key);
                pair.Value.interactable =
                    reopening.IsActive &&
                    reopening.IsForecast &&
                    reopening.Route != pair.Key;
            }

            RefreshDecisionLedger(reopening);
        }

        private void RefreshParcelCard(
            ParkSnapshot snapshot,
            FirstReopeningSnapshot reopening,
            string parcelId)
        {
            if (!TryGetParcel(snapshot, parcelId, out ParcelSnapshot parcel))
            {
                return;
            }

            bool committed = reopening.CommittedParcelId == parcelId;
            string committedLabel = committed
                ? "  <color=#79FFD0><b>CHOSEN FIRST</b></color>"
                : string.Empty;
            string scar = parcel.ScarSeverity > 0
                ? $"Repairs needed {parcel.ScarSeverity}"
                : "No repairs waiting";
            _parcelStatusTexts[parcelId].text =
                $"<color={HealthColorHex(parcel.HealthBand)}><b>" +
                $"{FormatHealthBand(parcel.HealthBand).ToUpperInvariant()}</b></color>" +
                committedLabel + "\n" +
                $"Ground Safety    {parcel.Stability:0}/100\n" +
                $"Habitat Health   {parcel.Habitat:0}/100\n" +
                $"Wildlife Stress  {parcel.Disturbance:0}/100\n" +
                $"Visitors: {FirstReopeningSystem.PolicyName(parcel.AccessPolicy)}  |  " +
                $"{scar}  |  Past setbacks {parcel.HistoricalScars}";

            Button commit = _commitButtons[parcelId];
            bool commitmentOpen =
                reopening.IsActive &&
                reopening.Phase == FirstReopeningPhase.Commitment &&
                string.IsNullOrEmpty(reopening.CommittedParcelId);
            commit.interactable = commitmentOpen;
            SetButtonSelected(commit, committed);
            commit.GetComponentInChildren<Text>().text = committed
                ? "RESTORING THIS AREA FIRST"
                : !reopening.IsAvailable
                    ? "LOCKED — EARN BASIN CERTIFICATION"
                    : string.IsNullOrEmpty(reopening.CommittedParcelId)
                        ? "RESTORE THIS AREA FIRST"
                        : "ANOTHER AREA WAS CHOSEN";

            Dictionary<ParcelAccessPolicy, Button> buttons =
                _policyButtons[parcelId];
            foreach (KeyValuePair<ParcelAccessPolicy, Button> pair in buttons)
            {
                bool selected = parcel.AccessPolicy == pair.Key;
                SetButtonSelected(pair.Value, selected);
                pair.Value.interactable =
                    reopening.IsAvailable &&
                    !selected &&
                    CanSetPolicy(reopening, parcel, pair.Key);
                pair.Value.GetComponentInChildren<Text>().text =
                    FirstReopeningSystem.PolicyName(pair.Key).ToUpperInvariant() +
                    (selected ? "\nCURRENT" : string.Empty);
            }
        }

        private void RefreshDecisionLedger(FirstReopeningSnapshot reopening)
        {
            if (reopening.Decisions == null || reopening.Decisions.Count == 0)
            {
                _decisionLedgerText.text =
                    "<color=#FFBE4D><b>THE STORY BEGINS WITH YOUR FIRST CHOICE</b></color>\n\n" +
                    "Choose where restoration begins. Every difficult tradeoff " +
                    "will remain here as part of the park's history.";
                return;
            }

            int count = Mathf.Min(7, reopening.Decisions.Count);
            string ledger = string.Empty;
            for (int i = 0; i < count; i++)
            {
                RestorationDecisionSnapshot decision = reopening.Decisions[i];
                if (i > 0)
                {
                    ledger += "\n\n";
                }

                ledger +=
                    $"<color=#79FFD0><b>{FormatTime(decision.Tick * ParkTuning.SimulationStep)}  " +
                    $"{DecisionDisplayName(decision.KindId)}</b></color>\n" +
                    decision.Summary;
            }

            _decisionLedgerText.text = ledger;
        }

        private static bool CanSetPolicy(
            FirstReopeningSnapshot reopening,
            ParcelSnapshot parcel,
            ParcelAccessPolicy policy)
        {
            if (policy == ParcelAccessPolicy.Closed)
            {
                return true;
            }

            bool noBacklog = parcel.ScarSeverity <= 0;
            if (policy == ParcelAccessPolicy.Restricted)
            {
                return
                    parcel.Stability >= 35f &&
                    parcel.Habitat >= 20f &&
                    parcel.Disturbance <= 90f &&
                    noBacklog;
            }

            return
                policy == ParcelAccessPolicy.Open &&
                reopening.CommittedParcelId == parcel.ParcelId &&
                parcel.Stability >= ParkTuning.FirstReopeningOpeningStability &&
                parcel.Habitat >= 30f &&
                parcel.Disturbance <= 80f &&
                noBacklog;
        }

        private static bool CanAssignCrew(
            ParkSnapshot snapshot,
            FirstReopeningSnapshot reopening,
            ParcelSnapshot parcel,
            FieldCrewTaskKind task)
        {
            if (!reopening.IsAvailable ||
                reopening.CrewTask != FieldCrewTaskKind.None)
            {
                return false;
            }

            ParkResourceCost cost = FirstReopeningSystem.CrewCost(task);
            if (snapshot.Cash < cost.Cash ||
                snapshot.Sparks < cost.Sparks ||
                snapshot.Scrap < cost.Scrap)
            {
                return false;
            }

            switch (task)
            {
                case FieldCrewTaskKind.StabilizeGround:
                    return parcel.Stability < 95f;
                case FieldCrewTaskKind.RestoreHabitat:
                    return parcel.AccessPolicy != ParcelAccessPolicy.Open;
                case FieldCrewTaskKind.EmergencyRecovery:
                    return parcel.ScarSeverity > 0;
                default:
                    return false;
            }
        }

        private static bool TryGetParcel(
            ParkSnapshot snapshot,
            string parcelId,
            out ParcelSnapshot parcel)
        {
            if (snapshot.Parcels != null)
            {
                for (int i = 0; i < snapshot.Parcels.Count; i++)
                {
                    if (snapshot.Parcels[i].ParcelId == parcelId)
                    {
                        parcel = snapshot.Parcels[i];
                        return true;
                    }
                }
            }

            parcel = default;
            return false;
        }

        private void FocusCurrentTutorial()
        {
            TutorialStepInfo tutorial = _world.Simulation.CurrentCoachTutorial;
            switch (tutorial.ActionKind)
            {
                case TutorialActionKind.SelectBuild:
                    if (!_world.Simulation.IsBuildUnlocked(
                            tutorial.FocusBuild,
                            out string unlockReason))
                    {
                        ShowNotice(
                            unlockReason,
                            new Color(1f, 0.4f, 0.2f),
                            4f);
                        return;
                    }

                    int cashCost = ParkTuning.Cost(tutorial.FocusBuild);
                    int scrapCost = ParkTuning.ScrapCost(tutorial.FocusBuild);
                    if (_world.Simulation.Cash < cashCost ||
                        _world.Simulation.Scrap < scrapCost)
                    {
                        ShowNotice(
                            $"Need ${cashCost} and {scrapCost} Salvage for " +
                            $"{ParkTuning.DisplayName(tutorial.FocusBuild)}. " +
                            $"Available: ${_world.Simulation.Cash}, " +
                            $"{_world.Simulation.Scrap} Salvage.",
                            new Color(1f, 0.4f, 0.2f),
                            4f);
                        return;
                    }

                    CloseModals();
                    SetBuildDrawerVisible(true);
                    _world.SelectBuildTool(tutorial.FocusBuild);
                    if (tutorial.FocusBuild == BuildKind.ParkRoad ||
                        tutorial.FocusBuild == BuildKind.RangerTrail)
                    {
                        _world.FocusWorldTile(
                            LivingYellowstoneSystem.VisitorEntrance);
                    }
                    ShowNotice(
                        $"{ParkTuning.DisplayName(tutorial.FocusBuild)} selected. " +
                        ParkTuning.PlacementTip(tutorial.FocusBuild),
                        new Color(0.35f, 1f, 0.72f),
                        4.5f);
                    break;
                case TutorialActionKind.OpenJournal:
                    SetHelpVisible(false);
                    if (_stewardshipPanel != null)
                    {
                        _stewardshipPanel.SetActive(false);
                    }

                    if (!IsJournalVisible)
                    {
                        _journalPanel.SetActive(true);
                    }

                    ShowNotice(
                        $"Research {ParkTuning.ResearchName(tutorial.FocusResearch)}.",
                        new Color(0.35f, 1f, 0.72f),
                        3f);
                    break;
                case TutorialActionKind.ClearTool:
                    CloseModals();
                    _world.CancelTool();
                    ShowNotice(
                        tutorial.Index == 13
                            ? "Build tool cleared. Left-click the Scenic Overlook to enable Quiet Viewing."
                            : "Build tool cleared. Left-click the connected Relief Valve.",
                        new Color(0.35f, 1f, 0.72f),
                        4f);
                    break;
                case TutorialActionKind.OpenStewardshipBoard:
                    bool ecology =
                        _world.Simulation.Rewilding.IsAvailable;
                    bool publicAccess =
                        _world.Simulation.ControlledPublicAccess.IsAvailable;
                    bool livingOperations =
                        _world.Simulation.LivingGeothermal.IsAvailable;
                    if (ecology)
                    {
                        if (!IsRewildingManagementVisible)
                        {
                            ToggleManagement();
                        }
                    }
                    else if (publicAccess)
                    {
                        if (!IsControlledAccessVisible)
                        {
                            ToggleManagement();
                        }
                    }
                    else if (livingOperations)
                    {
                        if (!IsGeothermalManagementVisible)
                        {
                            ToggleManagement();
                        }
                    }
                    else if (!IsStewardshipVisible)
                    {
                        ToggleManagement();
                    }

                    ShowNotice(
                        ecology
                            ? "Wildlife & Habitat opened. Read the living range before choosing a response."
                        : publicAccess
                            ? "Trails & Visitors opened. Compare crowding, waits, guest care, scenic appeal, and wildlife stress before acting."
                            : livingOperations
                                ? "Geyser Care opened. Compare both 30-second outlooks before acting."
                            : "Restoration Map opened. Read both areas before choosing where to begin.",
                        new Color(0.35f, 1f, 0.72f),
                        3.5f);
                    break;
                case TutorialActionKind.OpenEcologyManagement:
                    SetRewildingVisible(true);
                    ShowNotice(
                        "Wildlife & Habitat opened. Compare both ranges, read the signs, and choose one careful response before the next wildlife check.",
                        ParkUiTheme.Leaf,
                        4.5f);
                    break;
                case TutorialActionKind.FocusFirstMeadow:
                    CloseModals();
                    _world.CancelTool();
                    _world.FocusFirstMeadow();
                    ShowNotice(
                        "Click a glowing field sign. Press TAB whenever you want to see how this meadow fits into Yellowstone.",
                        ParkUiTheme.Leaf,
                        4.5f);
                    break;
                case TutorialActionKind.OpenLivingYellowstone:
                    IReadOnlyList<YellowstoneCorridorSiteDefinition> sites =
                        LivingYellowstoneSystem.CandidateSites(
                            YellowstoneExpansionDirection
                                .NorthWildlifeCorridor);
                    OpenLivingYellowstone(
                        _world.Simulation.LivingYellowstone.HasCommitted
                            ? _world.Simulation.LivingYellowstone.Direction
                            : YellowstoneExpansionDirection
                                .NorthWildlifeCorridor,
                        sites.Count > 1
                            ? sites[1].Coordinate
                            : default);
                    ShowNotice(
                        "The map, ranger work, visitor plan, and moving wildlife all read from this one living range.",
                        ParkUiTheme.Leaf,
                        5f);
                    break;
                default:
                    SetHelpVisible(true);
                    break;
            }

            Refresh();
        }

        private void SetHelpVisible(bool visible)
        {
            if (_helpPanel == null)
            {
                return;
            }

            if (visible && IsControlledAccessVisible)
            {
                SetControlledAccessVisible(false);
            }

            if (visible && IsLivingYellowstoneVisible)
            {
                SetLivingYellowstoneVisible(false);
            }

            if (visible && IsRewildingManagementVisible)
            {
                SetRewildingVisible(false);
            }

            if (visible && IsGeothermalManagementVisible)
            {
                SetGeothermalVisible(false);
            }

            bool wasVisible = IsHelpVisible;
            if (visible && !wasVisible && _world != null)
            {
                _wasPausedBeforeHelp = _world.IsPaused;
                _world.SetPaused(true, announce: false);
            }

            if (visible && _journalPanel != null)
            {
                _journalPanel.SetActive(false);
            }

            if (visible && _stewardshipPanel != null)
            {
                _stewardshipPanel.SetActive(false);
            }

            _helpPanel.SetActive(visible);
            if (!visible && wasVisible && _world != null)
            {
                _world.SetPaused(_wasPausedBeforeHelp, announce: false);
            }

            HideTooltip();
        }

        private void AddTooltip(GameObject target, System.Func<string> content)
        {
            UiTooltipTrigger trigger = target.AddComponent<UiTooltipTrigger>();
            trigger.Initialize(this, content);
        }

        private string StewardshipBoardTooltip()
        {
            LivingYellowstoneSnapshot openRange =
                _world.Simulation.LivingYellowstone;
            if (openRange.IsAvailable &&
                !openRange.IsTutorialComplete)
            {
                if (openRange.OpenPlanningEnabled)
                {
                    return
                        "<size=21><b>OPEN PARK PLAN</b></size>\n" +
                        "Begin at South Gate. Roads bring traffic and pollution; ranger trails guide people into wild ground more gently.\n\n" +
                        $"ROAD {openRange.ParkRoadTiles}/2   " +
                        $"TRAIL {openRange.RangerTrailTiles}/2   " +
                        $"VISITOR FLOW {openRange.VisitorThroughput}/16" +
                        "\n<color=#3E9B4F><b>SHORTCUT</b>  M</color>";
                }

                return
                    "<size=21><b>LIVING YELLOWSTONE</b></size>\n" +
                    "Heal connected ground, leave a light ranger trail, and decide how many people the range can carry.\n\n" +
                    $"HEALED {openRange.RestoredSites}/2   " +
                    $"CONNECTED {openRange.RouteConnectedSites}/3   " +
                    $"WILDLIFE MOVES {openRange.WildlifeMoves}" +
                    "\n<color=#3E9B4F><b>SHORTCUT</b>  M</color>";
            }

            RewildingSnapshot rewilding =
                _world.Simulation.Rewilding;
            if (rewilding.IsAvailable)
            {
                return
                    "<size=21><b>WILDLIFE & HABITAT</b></size>\n" +
                    "Compare the two living ranges, choose how each is cared for, " +
                    "and send the shared ranger crew where the land is weakest.\n\n" +
                    $"NEXT WILDLIFE CHECK {rewilding.NextWildlifeCheckSeconds:0}s   " +
                    $"SEASON {RewildingSystem.SeasonDisplayName(rewilding.Season).ToUpperInvariant()}" +
                    "\n<color=#3E9B4F><b>SHORTCUT</b>  M</color>";
            }

            ControlledPublicAccessSnapshot access =
                _world.Simulation.ControlledPublicAccess;
            if (access.IsAvailable)
            {
                return
                    "<size=21><b>TRAILS & VISITORS</b></size>\n" +
                    "Compare trail crowding, waits, scenic appeal, guest care, " +
                    "spending, and wildlife stress in both areas.\n\n" +
                    "Set entry plans and ranger care, schedule a shuttle, or close " +
                    "the park before crowding becomes a crisis.\n\n" +
                    $"NEXT UPKEEP ${access.NextOperatingCost} IN " +
                    $"{access.NextOperatingCostSeconds:0}s   UNPAID ${access.OperatingDebt}" +
                    "\n<color=#3E9B4F><b>SHORTCUT</b>  M</color>";
            }

            LivingGeothermalSnapshot living =
                _world.Simulation.LivingGeothermal;
            if (living.IsAvailable)
            {
                return
                    "<size=21><b>GEYSER CARE</b></size>\n" +
                    "Compare steam heat, power flow, equipment health, thermal strain, " +
                    "and inspected 30-second outlooks.\n\n" +
                    "Choose each geyser's flow, send the ranger crew, use emergency " +
                    "relief, or leave a care plan.\n\n" +
                    $"NEXT UPKEEP ${living.NextOperatingCost} IN " +
                    $"{living.NextOperatingCostSeconds:0}s   UNPAID ${living.OperatingDebt}" +
                    "\n<color=#3E9B4F><b>SHORTCUT</b>  M</color>";
            }

            FirstReopeningSnapshot reopening = _world.Simulation.FirstReopening;
            string status = !reopening.IsAvailable
                ? "<color=#FFBE4D><b>LOCKED</b>  Complete Basin Certification.</color>"
                : reopening.IsComplete
                    ? "<color=#79FFD0><b>CERTIFIED</b>  Review the decision record or keep restoring land.</color>"
                    : "<color=#79FFD0><b>ACTIVE</b>  A live stewardship decision is waiting.</color>";
            return
                "<size=21><b>RESTORATION MAP</b></size>\n" +
                "Compare the health of Visitor Ridge and Quiet Meadow, choose how " +
                "guests may enter, send the ranger crew, and divert each steam surge.\n\n" +
                "Every choice becomes part of the Story of the Restoration.\n\n" +
                status +
                "\n<color=#3E9B4F><b>SHORTCUT</b>  M</color>";
        }

        private string CommitmentTooltip(string parcelId)
        {
            FirstReopeningSnapshot reopening = _world.Simulation.FirstReopening;
            string tradeoff = parcelId == ParkContentIds.VisitorRidgeParcel
                ? "An Open Trail brings $22 each income interval, but Visitor Ridge is more exposed to ground damage during a steam surge."
                : "An Open Trail brings $14 each income interval. Quiet Meadow earns less, but its habitat is richer and its ground is less exposed.";
            string status;
            if (!reopening.IsAvailable)
            {
                status =
                    "<color=#FFBE4D><b>LOCKED</b>  Complete Basin Certification.</color>";
            }
            else if (reopening.CommittedParcelId == parcelId)
            {
                status = "<color=#79FFD0><b>CHOSEN FIRST</b></color>";
            }
            else if (!string.IsNullOrEmpty(reopening.CommittedParcelId))
            {
                status =
                    $"<color=#FF6B55><b>UNAVAILABLE</b>  " +
                    $"{ParcelDisplayName(reopening.CommittedParcelId)} was chosen.</color>";
            }
            else
            {
                status = "<color=#79FFD0><b>READY TO CHOOSE</b></color>";
            }

            return
                $"<size=21><b>RESTORE {ParcelDisplayName(parcelId).ToUpperInvariant()} FIRST</b></size>\n" +
                tradeoff + "\n\n" +
                "This begins the steam-surge forecast and cannot be changed until " +
                "the first trail has proved it can remain open.\n\n" +
                status;
        }

        private string ParcelPolicyTooltip(
            string parcelId,
            ParcelAccessPolicy policy)
        {
            ParkSnapshot snapshot = _world.Snapshot;
            TryGetParcel(snapshot, parcelId, out ParcelSnapshot parcel);
            FirstReopeningSnapshot reopening = snapshot.FirstReopening;
            string effect;
            string requirement;
            switch (policy)
            {
                case ParcelAccessPolicy.Closed:
                    effect =
                        "No visitor income. Ground Safety and Habitat Health recover while " +
                        "Wildlife Stress falls. Steam-surge damage is reduced.";
                    requirement = "No health threshold.";
                    break;
                case ParcelAccessPolicy.Restricted:
                    effect =
                        "Small guided groups. Habitat recovers slowly, but Wildlife Stress " +
                        "rises and steam-surge damage returns to normal.";
                    requirement =
                        "Needs 35 Ground Safety, 20 Habitat Health, Wildlife Stress 90 or less, " +
                        "and no repairs waiting.";
                    break;
                default:
                    effect =
                        "An open trail earns restoration income, but Ground Safety " +
                        "and Habitat Health decline while Wildlife Stress rises. Surge damage is 25% higher.";
                    requirement =
                        "The area chosen first only. Needs 55 Ground Safety, 30 Habitat Health, " +
                        "Wildlife Stress 80 or less, and no repairs waiting.";
                    break;
            }

            string status;
            if (!reopening.IsAvailable)
            {
                status =
                    "<color=#FFBE4D><b>LOCKED</b>  Complete Basin Certification.</color>";
            }
            else if (parcel.AccessPolicy == policy)
            {
                status = "<color=#79FFD0><b>CURRENT VISITOR PLAN</b></color>";
            }
            else if (CanSetPolicy(reopening, parcel, policy))
            {
                status = "<color=#79FFD0><b>READY TO SET</b></color>";
            }
            else
            {
                status =
                    "<color=#FF6B55><b>THRESHOLD NOT MET</b>  " +
                    $"Current: {parcel.Stability:0} Ground Safety, {parcel.Habitat:0} Habitat Health, " +
                    $"{parcel.Disturbance:0} Wildlife Stress, repairs {parcel.ScarSeverity}.</color>";
            }

            return
                $"<size=21><b>{ParcelDisplayName(parcelId)} - " +
                $"{FirstReopeningSystem.PolicyName(policy)}</b></size>\n" +
                effect + "\n\n" +
                $"<b>REQUIREMENT</b>  {requirement}\n\n" +
                status;
        }

        private string CrewTargetTooltip(string parcelId)
        {
            return
                $"<size=21><b>SEND THE CREW TO " +
                $"{ParcelDisplayName(parcelId).ToUpperInvariant()}</b></size>\n" +
                "Choose this area for the ranger crew's next job. Selecting the " +
                "area does not spend resources.\n\n" +
                "The park has one crew, so a second job cannot begin until the " +
                "current assignment finishes.";
        }

        private string CrewTaskTooltip(FieldCrewTaskKind task)
        {
            ParkSnapshot snapshot = _world.Snapshot;
            TryGetParcel(
                snapshot,
                _crewTargetParcelId,
                out ParcelSnapshot parcel);
            FirstReopeningSnapshot reopening = snapshot.FirstReopening;
            ParkResourceCost cost = FirstReopeningSystem.CrewCost(task);
            float duration =
                FirstReopeningSystem.CrewDurationTicks(task) *
                ParkTuning.SimulationStep;
            string effect;
            switch (task)
            {
                case FieldCrewTaskKind.StabilizeGround:
                    effect =
                        "+18 Ground Safety, -4 Habitat Health, +6 Wildlife Stress. Cannot be " +
                        "assigned above 95 Ground Safety.";
                    break;
                case FieldCrewTaskKind.RestoreHabitat:
                    effect =
                        "+16 Habitat Health and -12 Wildlife Stress. Requires Guided Visits or " +
                        "Closed for Recovery.";
                    break;
                default:
                    effect =
                        "+20 Ground Safety, +8 Habitat Health, -12 Wildlife Stress, and clears " +
                        "one waiting repair.";
                    break;
            }

            string status = CrewTaskStatus(
                snapshot,
                reopening,
                parcel,
                task,
                cost);
            return
                $"<size=21><b>{FirstReopeningSystem.CrewTaskName(task)}</b></size>\n" +
                $"Target: <b>{ParcelDisplayName(_crewTargetParcelId)}</b>\n" +
                effect + "\n\n" +
                $"<b>COST</b>  {FormatCost(cost)}  |  <b>DURATION</b>  {duration:0}s\n\n" +
                status;
        }

        private static string CrewTaskStatus(
            ParkSnapshot snapshot,
            FirstReopeningSnapshot reopening,
            ParcelSnapshot parcel,
            FieldCrewTaskKind task,
            ParkResourceCost cost)
        {
            if (!reopening.IsAvailable)
            {
                return
                    "<color=#FFBE4D><b>LOCKED</b>  Complete Basin Certification.</color>";
            }

            if (reopening.CrewTask != FieldCrewTaskKind.None)
            {
                return
                    $"<color=#FFBE4D><b>CREW BUSY</b>  " +
                    $"{FirstReopeningSystem.CrewTaskName(reopening.CrewTask)} has " +
                    $"{reopening.CrewSecondsRemaining:0}s remaining.</color>";
            }

            if (snapshot.Cash < cost.Cash ||
                snapshot.Sparks < cost.Sparks ||
                snapshot.Scrap < cost.Scrap)
            {
                return
                    $"<color=#FFBE4D><b>NEED RESOURCES</b>  You have " +
                    $"${snapshot.Cash}, {snapshot.Sparks} Conservation Credits, and " +
                    $"{snapshot.Scrap} Salvage.</color>";
            }

            if (task == FieldCrewTaskKind.StabilizeGround &&
                parcel.Stability >= 95f)
            {
                return
                    "<color=#FFBE4D><b>NOT NEEDED</b>  The ground here is fully secure.</color>";
            }

            if (task == FieldCrewTaskKind.RestoreHabitat &&
                parcel.AccessPolicy == ParcelAccessPolicy.Open)
            {
                return
                    "<color=#FF6B55><b>QUIET THE TRAIL FIRST</b>  Habitat crews cannot work around an Open Trail.</color>";
            }

            if (task == FieldCrewTaskKind.EmergencyRecovery &&
                parcel.ScarSeverity <= 0)
            {
                return
                    "<color=#FFBE4D><b>NO REPAIRS WAITING</b>  This crew is reserved for steam-scar damage.</color>";
            }

            return "<color=#79FFD0><b>READY TO ASSIGN</b></color>";
        }

        private string SurgeRouteTooltip(SurgeRoute route)
        {
            FirstReopeningSnapshot reopening = _world.Simulation.FirstReopening;
            string effect;
            if (route == SurgeRoute.Grid)
            {
                effect =
                    "Keep full grid power. The park absorbs the full pressure rise " +
                    "(2.5 per second in Surge 1, 3.5 in Surge 2) and both areas " +
                    "take their normal Ground Safety loss.";
            }
            else
            {
                string shielded = route == SurgeRoute.ShieldVisitorRidge
                    ? "Visitor Ridge"
                    : "Quiet Meadow";
                string discharge = route == SurgeRoute.ShieldVisitorRidge
                    ? "Quiet Meadow"
                    : "Visitor Ridge";
                effect =
                    $"Protect {shielded}: its surge damage falls to 25%. " +
                    $"{discharge} takes 125% surge damage plus Habitat Health loss and " +
                    "Wildlife Stress when the steam settles. The diversion reserves 2 power.";
            }

            string status = !reopening.IsActive
                ? "<color=#FFBE4D><b>NO ACTIVE FORECAST</b></color>"
                : reopening.IsSurgeActive
                    ? "<color=#FF6B55><b>VALVE LOCKED</b>  Wait for the surge to resolve.</color>"
                    : reopening.Route == route
                        ? "<color=#79FFD0><b>CURRENT ROUTE</b></color>"
                        : reopening.IsForecast
                            ? "<color=#79FFD0><b>READY TO SET</b></color>"
                            : "<color=#FFBE4D><b>NO ACTIVE FORECAST</b></color>";
            return
                $"<size=21><b>{FirstReopeningSystem.RouteName(route)}</b></size>\n" +
                effect + "\n\n" +
                "Repeatedly sending steam into the same area can leave scars " +
                "that the ranger crew must repair.\n\n" +
                status;
        }

        private static string FormatCost(ParkResourceCost cost)
        {
            string result = $"${cost.Cash}";
            if (cost.Sparks > 0)
            {
                result += $" + {cost.Sparks} Conservation Credits";
            }

            if (cost.Scrap > 0)
            {
                result += $" + {cost.Scrap} Salvage";
            }

            return result;
        }

        private static string ParcelDisplayName(string parcelId)
        {
            if (parcelId == ParkContentIds.VisitorRidgeParcel)
            {
                return "Visitor Ridge";
            }

            if (parcelId == ParkContentIds.QuietMeadowParcel)
            {
                return "Quiet Meadow";
            }

            return string.IsNullOrEmpty(parcelId) ? "No area chosen" : parcelId;
        }

        private static string FormatReopeningPhase(FirstReopeningPhase phase)
        {
            switch (phase)
            {
                case FirstReopeningPhase.Commitment:
                    return "Choose the First Trail";
                case FirstReopeningPhase.ForecastOne:
                    return "Surge 1 Forecast";
                case FirstReopeningPhase.SurgeOne:
                    return "Surge 1 Active";
                case FirstReopeningPhase.Recovery:
                    return "Recovery Window";
                case FirstReopeningPhase.ForecastTwo:
                    return "Surge 2 Forecast";
                case FirstReopeningPhase.SurgeTwo:
                    return "Surge 2 Active";
                case FirstReopeningPhase.Certification:
                    return "Certification Review";
                case FirstReopeningPhase.Complete:
                    return "Certified";
                default:
                    return "Locked";
            }
        }

        private static string DecisionDisplayName(string kindId)
        {
            switch (kindId)
            {
                case "reopening-started":
                    return "FIRST RESTORATION BEGINS";
                case "parcel-committed":
                    return "RESTORATION AREA CHOSEN";
                case "access-changed":
                    return "VISITOR PLAN CHANGED";
                case "crew-assigned":
                    return "RANGER CREW SENT";
                case "crew-completed":
                    return "RANGER WORK COMPLETE";
                case "scar-repaired":
                    return "STEAM DAMAGE CLEARED";
                case "surge-route-changed":
                    return "STEAM DIVERSION CHANGED";
                case "surge-resolved":
                    return "STEAM SURGE PASSED";
                case "reopening-certified":
                    return "FIRST TRAIL RESTORED";
                default:
                    return string.IsNullOrEmpty(kindId)
                        ? "RESTORATION NOTE"
                        : kindId.Replace("-", " ").ToUpperInvariant();
            }
        }

        private static string FormatHealthBand(ParcelHealthBand band)
        {
            switch (band)
            {
                case ParcelHealthBand.Ready:
                    return "Ready";
                case ParcelHealthBand.Recovering:
                    return "Recovering";
                case ParcelHealthBand.AtRisk:
                    return "At Risk";
                default:
                    return "Critical";
            }
        }

        private static string HealthColorHex(ParcelHealthBand band)
        {
            switch (band)
            {
                case ParcelHealthBand.Ready:
                    return "#79FFD0";
                case ParcelHealthBand.Recovering:
                    return "#B8E986";
                case ParcelHealthBand.AtRisk:
                    return "#FFBE4D";
                default:
                    return "#FF6B55";
            }
        }

        private string BuildTooltip(BuildKind kind)
        {
            ParkSimulation simulation = _world.Simulation;
            int cash = ParkTuning.Cost(kind);
            int scrap = ParkTuning.ScrapCost(kind);
            int power = ParkTuning.PowerDemand(kind);
            string cost =
                $"${cash}" + (scrap > 0 ? $" + {scrap} Salvage" : string.Empty);
            string powerLine = power > 0
                ? $"  •  Uses {power} power"
                : kind == BuildKind.PowerHub
                    ? $"  •  Supplies {ParkTuning.HubPowerCapacity} power"
                    : string.Empty;
            string status;
            if (!simulation.IsBuildUnlocked(kind, out string unlockReason))
            {
                status = $"<color=#C44639><b>LOCKED</b>  {unlockReason}</color>";
            }
            else if (simulation.Cash < cash || simulation.Scrap < scrap)
            {
                status =
                    $"<color=#A66F0F><b>NEED RESOURCES</b>  " +
                    $"You have ${simulation.Cash} and {simulation.Scrap} Salvage.</color>";
            }
            else
            {
                status = "<color=#3E9B4F><b>READY TO BUILD</b></color>";
            }

            string interaction = BuildInteractionTip(kind);
            return
                $"<size=16><b>{ParkTuning.DisplayName(kind)}</b></size>\n" +
                $"{ParkTuning.BuildDescription(kind)}\n\n" +
                $"<color=#147E9D><b>COST</b>  {cost}{powerLine}</color>\n" +
                $"<color=#5A6A52><b>PLACE</b></color>  {ParkTuning.PlacementTip(kind)}" +
                (string.IsNullOrEmpty(interaction)
                    ? string.Empty
                    : $"\n<color=#5A6A52><b>USE</b></color>  {interaction}") +
                $"\n\n{status}";
        }

        private string ResearchTooltip(ResearchUpgrade upgrade)
        {
            ParkSimulation simulation = _world.Simulation;
            int sparks = ParkTuning.SparkCost(upgrade);
            int scrap = ParkTuning.ResearchScrapCost(upgrade);
            string status;
            if (simulation.HasResearch(upgrade))
            {
                status = "<color=#3E9B4F><b>COMPLETE</b></color>";
            }
            else if (!simulation.BasinCertified)
            {
                status =
                    "<color=#C44639><b>LOCKED</b> Complete the first 10 coach steps.</color>";
            }
            else if (upgrade == ResearchUpgrade.HabitatScience &&
                     !simulation.HasResearch(ResearchUpgrade.FoxCalibration))
            {
                status =
                    "<color=#C44639><b>LOCKED</b> Complete the Foxcall Study first.</color>";
            }
            else if (upgrade == ResearchUpgrade.FieldOptics &&
                     simulation.FoxViews <= 0)
            {
                status =
                    "<color=#C44639><b>LOCKED</b> Document a Red Fox first.</color>";
            }
            else if (simulation.Conservation < sparks || simulation.Scrap < scrap)
            {
                status =
                    $"<color=#A66F0F><b>NEED RESOURCES</b>  " +
                    $"You have {simulation.Conservation} Conservation Credits and {simulation.Scrap} Salvage.</color>";
            }
            else
            {
                status = "<color=#3E9B4F><b>READY TO RESEARCH</b></color>";
            }

            return
                $"<size=16><b>{ParkTuning.ResearchName(upgrade)}</b></size>\n" +
                $"{ParkTuning.ResearchDescription(upgrade)}\n\n" +
                $"<b>COST</b>  {sparks} Conservation Credits + {scrap} Salvage\n\n" +
                status;
        }

        private static string BuildInteractionTip(BuildKind kind)
        {
            switch (kind)
            {
                case BuildKind.ManualVent:
                    return "Cancel the build tool, then left-click the valve to release pressure.";
                case BuildKind.ViewingPlatform:
                    return "Left-click the overlook to switch between Open Viewing (6) and Quiet Viewing (4).";
                case BuildKind.BisonWhistle:
                case BuildKind.FoxFlute:
                    return "Cancel the build tool, then left-click the call to sound or quiet it.";
                case BuildKind.SiphonTank:
                    return "Click above 60% pressure to store steam; below 35% to release it.";
                default:
                    return string.Empty;
            }
        }

        private void PositionTooltip(Vector2 screenPosition)
        {
            if (_canvasRect == null || _tooltipView == null)
            {
                return;
            }

            _tooltipView.Position(_canvasRect, screenPosition);
        }

        private void EnsureEventSystem()
        {
            EventSystem eventSystem = Object.FindAnyObjectByType<EventSystem>();
            if (eventSystem != null)
            {
                InputSystemUIInputModule existingModule =
                    eventSystem.GetComponent<InputSystemUIInputModule>();
                if (existingModule == null)
                {
                    existingModule =
                        eventSystem.gameObject.AddComponent<InputSystemUIInputModule>();
                }

                existingModule.AssignDefaultActions();
                return;
            }

            GameObject eventSystemObject = new GameObject(
                "EventSystem",
                typeof(EventSystem),
                typeof(InputSystemUIInputModule));
            InputSystemUIInputModule module =
                eventSystemObject.GetComponent<InputSystemUIInputModule>();
            module.AssignDefaultActions();
        }

        private RectTransform CreatePanel(
            Transform parent,
            string name,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 pivot,
            Vector2 size,
            Vector2 anchoredPosition,
            Color color)
        {
            return _ui.Panel(
                parent,
                name,
                anchorMin,
                anchorMax,
                pivot,
                size,
                anchoredPosition,
                MapLegacyPanelColor(name, color));
        }

        private Text CreateText(
            RectTransform parent,
            string name,
            string value,
            int fontSize,
            TextAnchor alignment,
            Vector2 anchoredPosition,
            Vector2 size,
            Color color)
        {
            return _ui.Text(
                parent,
                name,
                value,
                fontSize,
                alignment,
                anchoredPosition,
                size,
                MapLegacyTextColor(color));
        }

        private Button CreateButton(
            Transform parent,
            string name,
            string label,
            Vector2 size,
            Vector2 anchoredPosition,
            Vector2 anchor,
            Vector2 pivot,
            UnityEngine.Events.UnityAction onClick)
        {
            return _ui.Button(
                parent,
                name,
                label,
                size,
                anchoredPosition,
                anchor,
                pivot,
                onClick,
                ParkUiButtonTone.Neutral,
                18);
        }

        private static Color MapLegacyPanelColor(string name, Color color)
        {
            if (name == "Photo Flash")
            {
                return color;
            }

            if (name == "How To Play" ||
                name == "Stewardship Board")
            {
                return ParkUiTheme.ModalScrim;
            }

            bool legacyDark =
                color.a >= 0.8f &&
                color.r < 0.2f &&
                color.g < 0.22f &&
                color.b < 0.25f;
            if (!legacyDark)
            {
                return color;
            }

            return name.Contains("Card") ||
                   name == "Field Journal" ||
                   name == "Victory Panel" ||
                   name == "UI Tooltip"
                ? ParkUiTheme.Panel
                : ParkUiTheme.PanelRaised;
        }

        private static Color MapLegacyTextColor(Color color)
        {
            if (color.g > 0.72f && color.r < 0.62f)
            {
                return ParkUiTheme.Leaf;
            }

            if (color.r > 0.78f &&
                color.g > 0.42f &&
                color.b < 0.55f)
            {
                return ParkUiTheme.Geyser;
            }

            if (color.r > 0.72f &&
                color.g < 0.52f)
            {
                return ParkUiTheme.Critical;
            }

            if (color.r > 0.62f &&
                color.g > 0.62f &&
                color.b > 0.62f)
            {
                return color.r > 0.94f &&
                       color.g > 0.94f &&
                       color.b > 0.94f
                    ? ParkUiTheme.Ink
                    : ParkUiTheme.MutedInk;
            }

            return color;
        }

        private static void SetButtonSelected(Button button, bool selected)
        {
            ParkUiFactory.SetButtonSelected(button, selected);
        }

        private static Color BandColor(PressureBand band)
        {
            switch (band)
            {
                case PressureBand.Stable:
                    return ParkUiTheme.Pool;
                case PressureBand.Warm:
                    return ParkUiTheme.Geyser;
                default:
                    return ParkUiTheme.Critical;
            }
        }

        private static string FormatTime(float elapsedSeconds)
        {
            int totalSeconds = Mathf.FloorToInt(elapsedSeconds);
            return $"{totalSeconds / 60:00}:{totalSeconds % 60:00}";
        }
    }
}

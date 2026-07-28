using System;
using System.Collections.Generic;
using GeyserGardens.Core;
using UnityEngine;
using UnityEngine.UI;

namespace GeyserGardens.Presentation.UI
{
    internal sealed class RewildingManagementView
    {
        private const float DriverFillWidth = 138f;

        private sealed class HabitatCard
        {
            public Button Button;
            public Text Summary;
        }

        private sealed class DriverBar
        {
            public RectTransform Fill;
            public Text Value;
        }

        private readonly Dictionary<string, HabitatCard> _habitatCards =
            new Dictionary<string, HabitatCard>(StringComparer.Ordinal);
        private readonly Dictionary<WildlifeSpecies, Text> _speciesSummaries =
            new Dictionary<WildlifeSpecies, Text>();
        private readonly Dictionary<HabitatStewardshipGoal, Button> _goalButtons =
            new Dictionary<HabitatStewardshipGoal, Button>();
        private readonly Dictionary<RestorationProjectKind, Button> _projectButtons =
            new Dictionary<RestorationProjectKind, Button>();
        private readonly Dictionary<string, DriverBar> _driverBars =
            new Dictionary<string, DriverBar>(StringComparer.Ordinal);
        private readonly Text _landscapeSummary;
        private readonly Text _selectedHabitatTitle;
        private readonly Text _selectedHabitatHealth;
        private readonly Text _habitatDiagnosis;
        private readonly Text _habitatOutlook;
        private readonly Text _selectedGoalTradeoff;
        private readonly Text _activeProjectText;
        private readonly Text _projectGuidance;
        private readonly Button _surveyButton;
        private RewildingSnapshot _snapshot;
        private string _selectedParcelId = ParkContentIds.VisitorRidgeParcel;

        public RewildingManagementView(
            ParkUiFactory ui,
            Transform parent,
            Action close,
            Action openHerdRecord,
            Action openGeothermal,
            Action openVisitors,
            Action<string, HabitatStewardshipGoal> setGoal,
            Action<string, RestorationProjectKind> startProject)
        {
            Root = ui.Panel(
                parent,
                "Rewilding Management",
                Vector2.zero,
                Vector2.one,
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero,
                ParkUiTheme.ModalScrim);

            RectTransform card = ui.Panel(
                Root,
                "Rewilding Management Card",
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(1180f, 690f),
                Vector2.zero,
                ParkUiTheme.Panel,
                addShadow: true);

            ui.Text(
                card,
                "Rewilding Title",
                "WILDLIFE & HABITAT",
                ParkUiTheme.DisplaySize,
                TextAnchor.MiddleLeft,
                new Vector2(26f, -18f),
                new Vector2(500f, 40f),
                ParkUiTheme.Ink,
                FontStyle.Bold);
            ui.Text(
                card,
                "Rewilding Subtitle",
                "Read the living landscape, make room for wildlife, and repair what busy trails cannot heal alone.",
                ParkUiTheme.BodySize,
                TextAnchor.MiddleLeft,
                new Vector2(28f, -57f),
                new Vector2(720f, 30f),
                ParkUiTheme.MutedInk);

            ui.Button(
                card,
                "Open Herd Record From Rewilding",
                "COTTONWOOD HERD",
                new Vector2(144f, 38f),
                new Vector2(-458f, -22f),
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                () => openHerdRecord?.Invoke(),
                ParkUiButtonTone.Primary,
                10);
            ui.Button(
                card,
                "Open Geothermal Operations From Rewilding",
                "GEYSER CARE",
                new Vector2(128f, 38f),
                new Vector2(-306f, -22f),
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                () => openGeothermal?.Invoke(),
                ParkUiButtonTone.Neutral,
                11);
            ui.Button(
                card,
                "Open Public Access From Rewilding",
                "TRAILS & VISITORS",
                new Vector2(154f, 38f),
                new Vector2(-144f, -22f),
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                () => openVisitors?.Invoke(),
                ParkUiButtonTone.Neutral,
                11);
            ui.Button(
                card,
                "Close Rewilding Management",
                "CLOSE [M]",
                new Vector2(110f, 38f),
                new Vector2(-24f, -22f),
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                () => close?.Invoke(),
                ParkUiButtonTone.Neutral,
                12);

            RectTransform statusStrip = ui.Panel(
                card,
                "Ecology Status Strip",
                new Vector2(0f, 1f),
                new Vector2(1f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(-56f, 38f),
                new Vector2(0f, -90f),
                ParkUiTheme.PoolSoft,
                addShadow: false);
            _landscapeSummary = ui.Text(
                statusStrip,
                "Ecology Landscape Summary",
                string.Empty,
                13,
                TextAnchor.MiddleLeft,
                new Vector2(14f, -4f),
                new Vector2(1090f, 30f),
                ParkUiTheme.Ink,
                FontStyle.Bold);

            CreateHabitatCard(
                ui,
                card,
                ParkContentIds.VisitorRidgeParcel,
                "VISITOR RIDGE",
                new Vector2(28f, -138f));
            CreateHabitatCard(
                ui,
                card,
                ParkContentIds.QuietMeadowParcel,
                "QUIET MEADOW",
                new Vector2(28f, -270f));

            ui.Text(
                card,
                "Wildlife Population Header",
                "WILDLIFE SIGNS",
                ParkUiTheme.CaptionSize,
                TextAnchor.MiddleLeft,
                new Vector2(30f, -405f),
                new Vector2(320f, 22f),
                ParkUiTheme.SecondaryInk,
                FontStyle.Bold);
            CreateSpeciesCard(
                ui,
                card,
                WildlifeSpecies.Bison,
                "Bison Ecology Card",
                "Bison Ecology Summary",
                new Vector2(28f, -432f),
                ParkUiTheme.LeafSoft);
            CreateSpeciesCard(
                ui,
                card,
                WildlifeSpecies.RedFox,
                "Red Fox Ecology Card",
                "Red Fox Ecology Summary",
                new Vector2(28f, -493f),
                ParkUiTheme.GeyserSoft);
            CreateSpeciesCard(
                ui,
                card,
                WildlifeSpecies.Elk,
                "Elk Ecology Card",
                "Elk Ecology Summary",
                new Vector2(28f, -554f),
                ParkUiTheme.PoolSoft);

            RectTransform detail = ui.Panel(
                card,
                "Selected Habitat Detail",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(350f, 476f),
                new Vector2(374f, -138f),
                ParkUiTheme.PanelRaised,
                addShadow: true);
            _selectedHabitatTitle = ui.Text(
                detail,
                "Selected Habitat Title",
                string.Empty,
                ParkUiTheme.TitleSize,
                TextAnchor.MiddleLeft,
                new Vector2(16f, -12f),
                new Vector2(318f, 30f),
                ParkUiTheme.Ink,
                FontStyle.Bold);
            _selectedHabitatHealth = ui.Text(
                detail,
                "Selected Habitat Health",
                string.Empty,
                ParkUiTheme.DataSize,
                TextAnchor.UpperLeft,
                new Vector2(16f, -46f),
                new Vector2(318f, 48f),
                ParkUiTheme.Ink,
                FontStyle.Bold);
            _habitatDiagnosis = ui.Text(
                detail,
                "Habitat Causes",
                string.Empty,
                13,
                TextAnchor.UpperLeft,
                new Vector2(16f, -96f),
                new Vector2(318f, 62f),
                ParkUiTheme.MutedInk);

            CreateDriverBar(
                ui,
                detail,
                "Food Plants",
                "Vegetation Driver",
                -170f,
                ParkUiTheme.Leaf);
            CreateDriverBar(
                ui,
                detail,
                "Water",
                "Water Driver",
                -201f,
                ParkUiTheme.Pool);
            CreateDriverBar(
                ui,
                detail,
                "Shelter",
                "Shelter Driver",
                -232f,
                ParkUiTheme.Geyser);
            CreateDriverBar(
                ui,
                detail,
                "Connection",
                "Connectivity Driver",
                -263f,
                ParkUiTheme.Watch);
            CreateDriverBar(
                ui,
                detail,
                "Quiet",
                "Quiet Driver",
                -294f,
                ParkUiTheme.PoolText);
            CreateDriverBar(
                ui,
                detail,
                "Safe Ground",
                "Thermal Safety Driver",
                -325f,
                ParkUiTheme.Leaf);

            _habitatOutlook = ui.Text(
                detail,
                "Habitat Outlook",
                string.Empty,
                13,
                TextAnchor.UpperLeft,
                new Vector2(16f, -362f),
                new Vector2(318f, 54f),
                ParkUiTheme.Ink,
                FontStyle.Bold);
            _selectedGoalTradeoff = ui.Text(
                detail,
                "Selected Stewardship Goal Tradeoff",
                string.Empty,
                12,
                TextAnchor.UpperLeft,
                new Vector2(16f, -421f),
                new Vector2(318f, 42f),
                ParkUiTheme.MutedInk);

            RectTransform goals = ui.Panel(
                card,
                "Stewardship Goal Buttons",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(416f, 176f),
                new Vector2(736f, -138f),
                ParkUiTheme.PanelRaised,
                addShadow: true);
            ui.Text(
                goals,
                "Stewardship Goal Header",
                "HOW SHOULD THIS AREA BE CARED FOR?",
                ParkUiTheme.CaptionSize,
                TextAnchor.MiddleLeft,
                new Vector2(16f, -10f),
                new Vector2(384f, 22f),
                ParkUiTheme.SecondaryInk,
                FontStyle.Bold);

            HabitatStewardshipGoal[] stewardshipGoals =
            {
                HabitatStewardshipGoal.SharedLandscape,
                HabitatStewardshipGoal.WildlifeViewing,
                HabitatStewardshipGoal.BreedingGround,
                HabitatStewardshipGoal.ProtectedRefuge
            };
            for (int i = 0; i < stewardshipGoals.Length; i++)
            {
                HabitatStewardshipGoal goal = stewardshipGoals[i];
                int column = i % 2;
                int row = i / 2;
                Button button = ui.Button(
                    goals,
                    $"{RewildingSystem.GoalDisplayName(goal)} Stewardship Goal",
                    GoalButtonLabel(goal),
                    new Vector2(184f, 48f),
                    new Vector2(16f + column * 200f, -38f - row * 58f),
                    new Vector2(0f, 1f),
                    new Vector2(0f, 1f),
                    () => setGoal?.Invoke(_selectedParcelId, goal),
                    ParkUiButtonTone.Neutral,
                    11);
                _goalButtons.Add(goal, button);
            }

            RectTransform projects = ui.Panel(
                card,
                "Restoration Project Actions",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(416f, 290f),
                new Vector2(736f, -324f),
                ParkUiTheme.PanelMuted,
                addShadow: true);
            ui.Text(
                projects,
                "Restoration Project Header",
                "RANGER FIELD WORK",
                ParkUiTheme.CaptionSize,
                TextAnchor.MiddleLeft,
                new Vector2(16f, -10f),
                new Vector2(384f, 22f),
                ParkUiTheme.SecondaryInk,
                FontStyle.Bold);
            _activeProjectText = ui.Text(
                projects,
                "Active Restoration Project",
                string.Empty,
                13,
                TextAnchor.UpperLeft,
                new Vector2(16f, -36f),
                new Vector2(384f, 48f),
                ParkUiTheme.Ink,
                FontStyle.Bold);
            _surveyButton = ui.Button(
                projects,
                "Survey Selected Habitat",
                ProjectButtonLabel(RestorationProjectKind.HabitatSurvey),
                new Vector2(384f, 40f),
                new Vector2(16f, -88f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                () => startProject?.Invoke(
                    _selectedParcelId,
                    RestorationProjectKind.HabitatSurvey),
                ParkUiButtonTone.Primary,
                11);

            CreateProjectButton(
                ui,
                projects,
                RestorationProjectKind.NativeReseeding,
                "Start Native Reseeding",
                new Vector2(16f, -138f),
                startProject);
            CreateProjectButton(
                ui,
                projects,
                RestorationProjectKind.WetlandRepair,
                "Start Wetland Repair",
                new Vector2(216f, -138f),
                startProject);
            CreateProjectButton(
                ui,
                projects,
                RestorationProjectKind.QuietCorridor,
                "Start Quiet Corridor",
                new Vector2(16f, -190f),
                startProject);
            CreateProjectButton(
                ui,
                projects,
                RestorationProjectKind.InvasiveControl,
                "Start Invasive Control",
                new Vector2(216f, -190f),
                startProject);
            _projectGuidance = ui.Text(
                projects,
                "Restoration Project Guidance",
                "Choose work that answers the weakest sign. Restoration needs the shared ranger crew and a trail quieter than Open Entry.",
                12,
                TextAnchor.UpperLeft,
                new Vector2(16f, -241f),
                new Vector2(384f, 40f),
                ParkUiTheme.MutedInk);

            Root.gameObject.SetActive(false);
        }

        public RectTransform Root { get; }
        public bool IsVisible => Root.gameObject.activeSelf;

        public void SetVisible(bool visible)
        {
            Root.gameObject.SetActive(visible);
            if (visible)
            {
                Root.SetAsLastSibling();
            }
        }

        public void Bind(RewildingSnapshot snapshot)
        {
            _snapshot = snapshot;
            if (!snapshot.IsAvailable || snapshot.Parcels.Count == 0)
            {
                BindUnavailable();
                return;
            }

            if (!TryFindParcel(
                    snapshot,
                    _selectedParcelId,
                    out RewildingParcelSnapshot selected))
            {
                selected = snapshot.Parcels[0];
                _selectedParcelId = selected.ParcelId;
            }

            string activeWork = snapshot.ActiveProject ==
                                RestorationProjectKind.None
                ? "RANGER CREW READY"
                : $"{RewildingSystem.ProjectDisplayName(snapshot.ActiveProject).ToUpperInvariant()}  " +
                  $"{DisplayParcel(snapshot, snapshot.ProjectParcelId).ToUpperInvariant()}  " +
                  $"{snapshot.ProjectProgress * 100f:0}%  " +
                  $"{snapshot.ProjectSecondsRemaining:0}s";
            _landscapeSummary.text =
                $"{RewildingSystem.SeasonDisplayName(snapshot.Season).ToUpperInvariant()}  " +
                $"{snapshot.SeasonSecondsRemaining:0}s   |   " +
                $"NEXT WILDLIFE CHECK  {snapshot.NextWildlifeCheckSeconds:0}s   |   " +
                $"{activeWork}   |   VISITOR SPACE {snapshot.VisitorCapacityAdjustment:+0;-0;0}";

            BindHabitatCards(snapshot);
            BindSpeciesCards(snapshot);
            BindSelectedHabitat(selected);
            BindActions(snapshot, selected);
        }

        private void BindUnavailable()
        {
            _landscapeSummary.text =
                "WILDLIFE & HABITAT OPENS AFTER THE TRAILS & VISITORS GUIDE";
            _selectedHabitatTitle.text = "THE LIVING LANDSCAPE";
            _selectedHabitatHealth.text =
                "Complete the current ranger guide to begin.";
            _habitatDiagnosis.text = string.Empty;
            _habitatOutlook.text = string.Empty;
            _selectedGoalTradeoff.text = string.Empty;
            _activeProjectText.text = "RANGER FIELD WORK NOT YET AVAILABLE";
            _projectGuidance.text =
                "Keep welcoming visitors carefully. The next chapter begins when both trails can run safely.";
            foreach (KeyValuePair<string, HabitatCard> pair in _habitatCards)
            {
                pair.Value.Button.interactable = false;
                pair.Value.Summary.text = "NOT YET AVAILABLE";
            }

            foreach (KeyValuePair<WildlifeSpecies, Text> pair in _speciesSummaries)
            {
                pair.Value.text = "WAITING FOR FIELD SIGNS";
            }

            SetDrivers(default, reveal: false);
            SetActionInteractable(false);
        }

        private void BindHabitatCards(RewildingSnapshot snapshot)
        {
            foreach (KeyValuePair<string, HabitatCard> pair in _habitatCards)
            {
                bool found = TryFindParcel(
                    snapshot,
                    pair.Key,
                    out RewildingParcelSnapshot parcel);
                pair.Value.Button.interactable = found;
                ParkUiFactory.SetButtonSelected(
                    pair.Value.Button,
                    found &&
                    string.Equals(
                        pair.Key,
                        _selectedParcelId,
                        StringComparison.Ordinal));
                if (!found)
                {
                    pair.Value.Summary.text = "NO CURRENT FIELD READING";
                    continue;
                }

                string survey = parcel.DiagnosisVisible
                    ? $"SIGNS READ  {parcel.SurveySecondsRemaining:0}s"
                    : "FIELD READING NEEDED";
                string project = parcel.IsProjectTarget
                    ? $"  |  WORK {parcel.ProjectProgress * 100f:0}%"
                    : string.Empty;
                pair.Value.Summary.text =
                    $"<b>HABITAT HEALTH {parcel.HabitatHealth:0}</b>  " +
                    $"{HabitatStatus(parcel.HabitatHealth)}  " +
                    $"{TrendTag(parcel.HabitatTrendPerMinute)}\n" +
                    $"QUIET {parcel.Quiet:0}   CONNECTION {parcel.Connectivity:0}\n" +
                    $"{RewildingSystem.GoalDisplayName(parcel.StewardshipGoal).ToUpperInvariant()}   " +
                    $"{survey}{project}";
            }
        }

        private void BindSpeciesCards(RewildingSnapshot snapshot)
        {
            WildlifeSpecies[] order =
            {
                WildlifeSpecies.Bison,
                WildlifeSpecies.RedFox,
                WildlifeSpecies.Elk
            };
            for (int i = 0; i < order.Length; i++)
            {
                WildlifeSpecies speciesId = order[i];
                WildlifeSpeciesSnapshot species = snapshot.Wildlife(speciesId);
                if (!_speciesSummaries.TryGetValue(
                        speciesId,
                        out Text summary))
                {
                    continue;
                }

                string displayName = string.IsNullOrEmpty(species.DisplayName)
                    ? SpeciesDisplayName(speciesId)
                    : species.DisplayName;
                string movement = species.IsMigrating
                    ? $"MOVING TO {DisplayParcel(snapshot, species.MigrationToParcelId).ToUpperInvariant()}  " +
                      $"{species.MigrationSecondsRemaining:0}s"
                    : $"MAIN RANGE  {DisplayParcel(snapshot, species.PrimaryTerritoryId).ToUpperInvariant()}";
                string outlook = species.ForecastVisible
                    ? $"  |  NEXT {species.ForecastPopulation:0.0}"
                    : string.Empty;
                summary.text =
                    $"<b>{displayName.ToUpperInvariant()}  {species.TotalPopulation:0.0}</b>   " +
                    $"{TrendTag(species.TrendBand, species.TrendPerMinute)}{outlook}\n" +
                    $"WELLBEING {species.Welfare:0}   {movement}";
            }
        }

        private void BindSelectedHabitat(RewildingParcelSnapshot parcel)
        {
            _selectedHabitatTitle.text = parcel.DisplayName.ToUpperInvariant();
            _selectedHabitatHealth.text =
                $"HABITAT HEALTH {parcel.HabitatHealth:0}  " +
                $"{HabitatStatus(parcel.HabitatHealth)}\n" +
                $"{TrendTag(parcel.HabitatTrendPerMinute)}";

            if (parcel.DiagnosisVisible)
            {
                _habitatDiagnosis.text =
                    $"<color=#E86F2D><b>LIMITING SIGN</b></color>  " +
                    $"{RewildingSystem.LimitDisplayName(parcel.LimitingFactor)}\n" +
                    $"INVASIVE GROWTH {parcel.InvasivePressure:0}   " +
                    $"READING HOLDS {parcel.SurveySecondsRemaining:0}s";
            }
            else
            {
                _habitatDiagnosis.text =
                    "<color=#E0992D><b>READ THE SIGNS</b></color>\n" +
                    "Send the ranger crew to reveal the strongest pressure and exact drivers.";
            }

            SetDrivers(parcel, parcel.DiagnosisVisible);
            if (parcel.ForecastVisible)
            {
                float delta =
                    parcel.ForecastHabitatHealth - parcel.HabitatHealth;
                _habitatOutlook.text =
                    $"<color=#21A8CF><b>NEXT 30s OUTLOOK</b></color>  " +
                    $"{parcel.HabitatHealth:0} → {parcel.ForecastHabitatHealth:0}  " +
                    $"{delta:+0.0;-0.0;0.0}\n" +
                    $"Current pace {parcel.HabitatTrendPerMinute:+0.0;-0.0;0.0} per minute";
            }
            else if (parcel.DiagnosisVisible)
            {
                _habitatOutlook.text =
                    "<color=#21A8CF><b>OUTLOOK HIDDEN</b></color>\n" +
                    "Field Optics turns a current survey into a 30-second outlook.";
            }
            else
            {
                _habitatOutlook.text =
                    "<color=#21A8CF><b>NO CURRENT OUTLOOK</b></color>\n" +
                    "Read the Signs before choosing long restoration work.";
            }

            _selectedGoalTradeoff.text =
                $"<b>{RewildingSystem.GoalDisplayName(parcel.StewardshipGoal).ToUpperInvariant()}</b>  " +
                RewildingSystem.GoalTradeoff(parcel.StewardshipGoal);
        }

        private void BindActions(
            RewildingSnapshot snapshot,
            RewildingParcelSnapshot selected)
        {
            foreach (KeyValuePair<HabitatStewardshipGoal, Button> pair in
                     _goalButtons)
            {
                pair.Value.interactable = snapshot.IsAvailable;
                ParkUiFactory.SetButtonSelected(
                    pair.Value,
                    pair.Key == selected.StewardshipGoal);
            }

            bool crewReady =
                snapshot.ActiveProject == RestorationProjectKind.None;
            _surveyButton.interactable = snapshot.IsAvailable && crewReady;
            foreach (KeyValuePair<RestorationProjectKind, Button> pair in
                     _projectButtons)
            {
                pair.Value.interactable = snapshot.IsAvailable && crewReady;
            }

            if (crewReady)
            {
                _activeProjectText.text =
                    $"<color=#3E9B4F><b>RANGER CREW READY</b></color>  " +
                    $"{selected.DisplayName}\n" +
                    "Survey first, or answer a sign you already understand.";
            }
            else
            {
                _activeProjectText.text =
                    $"<color=#E86F2D><b>{RewildingSystem.ProjectDisplayName(snapshot.ActiveProject).ToUpperInvariant()}</b></color>  " +
                    $"{DisplayParcel(snapshot, snapshot.ProjectParcelId).ToUpperInvariant()}\n" +
                    $"{snapshot.ProjectProgress * 100f:0}% complete   " +
                    $"{snapshot.ProjectSecondsRemaining:0}s remaining";
            }

            if (selected.DiagnosisVisible)
            {
                _projectGuidance.text =
                    $"The clearest pressure is {RewildingSystem.LimitDisplayName(selected.LimitingFactor)}. " +
                    "Choose work that answers it, or protect another area before the next wildlife check.";
            }
            else
            {
                _projectGuidance.text =
                    "Read the Signs for an exact diagnosis. Longer restoration needs the shared ranger crew and a trail quieter than Open Entry.";
            }
        }

        private void SetActionInteractable(bool interactable)
        {
            _surveyButton.interactable = interactable;
            foreach (KeyValuePair<HabitatStewardshipGoal, Button> pair in
                     _goalButtons)
            {
                pair.Value.interactable = interactable;
            }

            foreach (KeyValuePair<RestorationProjectKind, Button> pair in
                     _projectButtons)
            {
                pair.Value.interactable = interactable;
            }
        }

        private void SetDrivers(
            RewildingParcelSnapshot parcel,
            bool reveal)
        {
            SetDriver("Vegetation Driver", parcel.Vegetation, reveal);
            SetDriver("Water Driver", parcel.Water, reveal);
            SetDriver("Shelter Driver", parcel.Shelter, reveal);
            SetDriver("Connectivity Driver", parcel.Connectivity, reveal);
            SetDriver("Quiet Driver", parcel.Quiet, reveal);
            SetDriver("Thermal Safety Driver", parcel.ThermalSafety, reveal);
        }

        private void SetDriver(string key, float value, bool reveal)
        {
            if (!_driverBars.TryGetValue(key, out DriverBar driver))
            {
                return;
            }

            driver.Fill.sizeDelta = new Vector2(
                reveal
                    ? DriverFillWidth * Mathf.Clamp01(value / 100f)
                    : 0f,
                0f);
            driver.Value.text = reveal ? $"{value:0}" : "—";
            driver.Value.color = reveal
                ? ParkUiTheme.Ink
                : ParkUiTheme.HintInk;
        }

        private void CreateHabitatCard(
            ParkUiFactory ui,
            RectTransform parent,
            string parcelId,
            string title,
            Vector2 position)
        {
            Button button = ui.Button(
                parent,
                $"{TitleCase(title)} Habitat Card",
                title,
                new Vector2(334f, 124f),
                position,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                () => SelectParcel(parcelId),
                ParkUiButtonTone.Neutral,
                ParkUiTheme.BodySize);
            Text label = button.transform.Find("Label").GetComponent<Text>();
            label.alignment = TextAnchor.MiddleLeft;
            label.rectTransform.anchorMin = new Vector2(0f, 1f);
            label.rectTransform.anchorMax = new Vector2(1f, 1f);
            label.rectTransform.pivot = new Vector2(0.5f, 1f);
            label.rectTransform.anchoredPosition = new Vector2(0f, -8f);
            label.rectTransform.sizeDelta = new Vector2(-24f, 24f);

            Text summary = ui.Text(
                button.GetComponent<RectTransform>(),
                $"{TitleCase(title)} Habitat Summary",
                string.Empty,
                12,
                TextAnchor.UpperLeft,
                new Vector2(14f, -38f),
                new Vector2(306f, 76f),
                ParkUiTheme.Ink);
            _habitatCards.Add(
                parcelId,
                new HabitatCard
                {
                    Button = button,
                    Summary = summary
                });
        }

        private void CreateSpeciesCard(
            ParkUiFactory ui,
            RectTransform parent,
            WildlifeSpecies species,
            string cardName,
            string summaryName,
            Vector2 position,
            Color color)
        {
            RectTransform card = ui.Panel(
                parent,
                cardName,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(334f, 56f),
                position,
                color,
                addShadow: false);
            Text summary = ui.Text(
                card,
                summaryName,
                string.Empty,
                12,
                TextAnchor.MiddleLeft,
                new Vector2(12f, -5f),
                new Vector2(310f, 46f),
                ParkUiTheme.Ink);
            _speciesSummaries.Add(species, summary);
        }

        private void CreateDriverBar(
            ParkUiFactory ui,
            RectTransform parent,
            string label,
            string key,
            float top,
            Color color)
        {
            ui.Text(
                parent,
                $"{key} Label",
                label.ToUpperInvariant(),
                11,
                TextAnchor.MiddleLeft,
                new Vector2(16f, top),
                new Vector2(114f, 22f),
                ParkUiTheme.SecondaryInk,
                FontStyle.Bold);
            RectTransform track = ui.Panel(
                parent,
                $"{key} Bar",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(DriverFillWidth, 10f),
                new Vector2(136f, top - 6f),
                ParkUiTheme.Control,
                addShadow: false,
                rounded: true,
                addBorder: false);
            RectTransform fill = ui.Panel(
                track,
                $"{key} Fill",
                new Vector2(0f, 0f),
                new Vector2(0f, 1f),
                new Vector2(0f, 0.5f),
                Vector2.zero,
                Vector2.zero,
                color,
                addShadow: false,
                rounded: true,
                addBorder: false);
            Text value = ui.Text(
                parent,
                $"{key} Value",
                "—",
                12,
                TextAnchor.MiddleRight,
                new Vector2(282f, top),
                new Vector2(48f, 22f),
                ParkUiTheme.HintInk,
                FontStyle.Bold);
            _driverBars.Add(
                key,
                new DriverBar
                {
                    Fill = fill,
                    Value = value
                });
        }

        private void CreateProjectButton(
            ParkUiFactory ui,
            RectTransform parent,
            RestorationProjectKind project,
            string name,
            Vector2 position,
            Action<string, RestorationProjectKind> startProject)
        {
            Button button = ui.Button(
                parent,
                name,
                ProjectButtonLabel(project),
                new Vector2(184f, 44f),
                position,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                () => startProject?.Invoke(_selectedParcelId, project),
                ParkUiButtonTone.Neutral,
                10);
            _projectButtons.Add(project, button);
        }

        private void SelectParcel(string parcelId)
        {
            if (string.IsNullOrEmpty(parcelId))
            {
                return;
            }

            _selectedParcelId = parcelId;
            Bind(_snapshot);
        }

        private static bool TryFindParcel(
            RewildingSnapshot snapshot,
            string parcelId,
            out RewildingParcelSnapshot parcel)
        {
            for (int i = 0; i < snapshot.Parcels.Count; i++)
            {
                if (string.Equals(
                        snapshot.Parcels[i].ParcelId,
                        parcelId,
                        StringComparison.Ordinal))
                {
                    parcel = snapshot.Parcels[i];
                    return true;
                }
            }

            parcel = default;
            return false;
        }

        private static string DisplayParcel(
            RewildingSnapshot snapshot,
            string parcelId)
        {
            if (TryFindParcel(
                    snapshot,
                    parcelId,
                    out RewildingParcelSnapshot parcel))
            {
                return parcel.DisplayName;
            }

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

        private static string HabitatStatus(float health)
        {
            if (health >= 75f)
            {
                return "<color=#3E9B4F><b>STABLE</b></color>";
            }

            if (health >= 55f)
            {
                return "<color=#E0992D><b>WATCH</b></color>";
            }

            return health >= 35f
                ? "<color=#E86F2D><b>AT RISK</b></color>"
                : "<color=#C44639><b>CRITICAL</b></color>";
        }

        private static string TrendTag(float trendPerMinute)
        {
            if (trendPerMinute > 0.08f)
            {
                return
                    $"<color=#3E9B4F><b>▲ {trendPerMinute:+0.0;-0.0;0.0}/min</b></color>";
            }

            if (trendPerMinute < -0.08f)
            {
                return
                    $"<color=#C44639><b>▼ {trendPerMinute:+0.0;-0.0;0.0}/min</b></color>";
            }

            return "<color=#21A8CF><b>→ STEADY</b></color>";
        }

        private static string TrendTag(
            WildlifeTrendBand band,
            float trendPerMinute)
        {
            switch (band)
            {
                case WildlifeTrendBand.Growing:
                    return
                        $"<color=#3E9B4F><b>▲ GROWING {trendPerMinute:+0.0;-0.0;0.0}/min</b></color>";
                case WildlifeTrendBand.Declining:
                    return
                        $"<color=#C44639><b>▼ DECLINING {trendPerMinute:+0.0;-0.0;0.0}/min</b></color>";
                default:
                    return "<color=#21A8CF><b>→ STEADY</b></color>";
            }
        }

        private static string GoalButtonLabel(HabitatStewardshipGoal goal)
        {
            switch (goal)
            {
                case HabitatStewardshipGoal.WildlifeViewing:
                    return "SCENIC WELCOME\nincome +  stress +";
                case HabitatStewardshipGoal.BreedingGround:
                    return "GUARD NEW YOUNG\nwildlife +  visitors −";
                case HabitatStewardshipGoal.ProtectedRefuge:
                    return "WILDLIFE REFUGE\nrecovery +  income −";
                default:
                    return "SHARED LANDSCAPE\nbalanced care";
            }
        }

        private static string ProjectButtonLabel(
            RestorationProjectKind project)
        {
            ParkResourceCost cost = RewildingSystem.ProjectCost(project);
            float seconds =
                RewildingSystem.ProjectDurationTicks(project) *
                ParkTuning.SimulationStep;
            return
                $"{RewildingSystem.ProjectDisplayName(project).ToUpperInvariant()}\n" +
                $"{FormatCost(cost)}  •  {seconds:0}s";
        }

        private static string FormatCost(ParkResourceCost cost)
        {
            List<string> parts = new List<string>();
            if (cost.Cash > 0)
            {
                parts.Add($"${cost.Cash}");
            }

            if (cost.Sparks > 0)
            {
                parts.Add(
                    $"{cost.Sparks} Conservation Credit{(cost.Sparks == 1 ? string.Empty : "s")}");
            }

            if (cost.Scrap > 0)
            {
                parts.Add($"{cost.Scrap} Salvage");
            }

            return parts.Count == 0
                ? "NO COST"
                : string.Join(" + ", parts);
        }

        private static string SpeciesDisplayName(WildlifeSpecies species)
        {
            switch (species)
            {
                case WildlifeSpecies.RedFox:
                    return "Red Fox";
                case WildlifeSpecies.Elk:
                    return "Elk";
                default:
                    return "Bison";
            }
        }

        private static string TitleCase(string value)
        {
            if (string.Equals(
                    value,
                    "VISITOR RIDGE",
                    StringComparison.Ordinal))
            {
                return "Visitor Ridge";
            }

            if (string.Equals(
                    value,
                    "QUIET MEADOW",
                    StringComparison.Ordinal))
            {
                return "Quiet Meadow";
            }

            return value ?? string.Empty;
        }
    }
}

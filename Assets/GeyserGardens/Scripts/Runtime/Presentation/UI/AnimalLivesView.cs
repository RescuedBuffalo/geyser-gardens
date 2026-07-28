using System;
using System.Collections.Generic;
using GeyserGardens.Core;
using UnityEngine;
using UnityEngine.UI;

namespace GeyserGardens.Presentation.UI
{
    internal sealed class AnimalLivesView
    {
        private const int AnimalsPerPage = 7;
        private const float HealthBarWidth = 278f;

        private readonly List<Button> _animalButtons = new List<Button>();
        private readonly Dictionary<HerdCarePlan, Button> _careButtons =
            new Dictionary<HerdCarePlan, Button>();
        private readonly Text _rangeSummary;
        private readonly Text _pageText;
        private readonly Text _portraitText;
        private readonly Text _nameText;
        private readonly Text _identityText;
        private readonly Text _lineageText;
        private readonly Text _storyText;
        private readonly Text _activityText;
        private readonly Text _healthText;
        private readonly RectTransform _healthFill;
        private readonly Text _pregnancyText;
        private readonly Text _historyText;
        private readonly Text _careTradeoffText;
        private readonly Text _familyGuidanceText;
        private readonly Button _previousPageButton;
        private readonly Button _nextPageButton;
        private readonly Button _checkupButton;
        private readonly Button _familyWatchButton;
        private readonly Action<string> _treat;
        private AnimalLivesSnapshot _snapshot;
        private string _selectedAnimalId = string.Empty;
        private int _page;

        public AnimalLivesView(
            ParkUiFactory ui,
            Transform parent,
            Action close,
            Action<HerdCarePlan> setCarePlan,
            Action<string> treat,
            Action beginFamilyWatch)
        {
            _treat = treat;
            Root = ui.Panel(
                parent,
                "Animal Lives",
                Vector2.zero,
                Vector2.one,
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero,
                ParkUiTheme.ModalScrim);

            RectTransform card = ui.Panel(
                Root,
                "Animal Lives Card",
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(1140f, 684f),
                Vector2.zero,
                ParkUiTheme.Panel,
                addShadow: true);

            ui.Text(
                card,
                "Animal Lives Title",
                "THE COTTONWOOD HERD",
                ParkUiTheme.DisplaySize,
                TextAnchor.MiddleLeft,
                new Vector2(28f, -18f),
                new Vector2(530f, 40f),
                ParkUiTheme.Ink,
                FontStyle.Bold);
            ui.Text(
                card,
                "Animal Lives Subtitle",
                "Not a population count. A family returning to a park that remembers them.",
                ParkUiTheme.BodySize,
                TextAnchor.MiddleLeft,
                new Vector2(30f, -56f),
                new Vector2(720f, 28f),
                ParkUiTheme.MutedInk);
            ui.Button(
                card,
                "Close Animal Lives",
                "BACK TO HABITAT",
                new Vector2(156f, 38f),
                new Vector2(-26f, -22f),
                Vector2.one,
                Vector2.one,
                () => close?.Invoke(),
                ParkUiButtonTone.Neutral,
                11);

            RectTransform rangeStrip = ui.Panel(
                card,
                "Animal Lives Range Strip",
                new Vector2(0f, 1f),
                new Vector2(1f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(-56f, 40f),
                new Vector2(0f, -92f),
                ParkUiTheme.LeafSoft,
                addShadow: false);
            _rangeSummary = ui.Text(
                rangeStrip,
                "Animal Lives Range Summary",
                string.Empty,
                13,
                TextAnchor.MiddleLeft,
                new Vector2(14f, -5f),
                new Vector2(1050f, 30f),
                ParkUiTheme.Ink,
                FontStyle.Bold);

            RectTransform roster = ui.Panel(
                card,
                "Herd Roster",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(286f, 514f),
                new Vector2(28f, -146f),
                ParkUiTheme.PanelMuted,
                addShadow: true);
            ui.Text(
                roster,
                "Herd Roster Header",
                "LIVING RECORD",
                ParkUiTheme.CaptionSize,
                TextAnchor.MiddleLeft,
                new Vector2(16f, -12f),
                new Vector2(180f, 22f),
                ParkUiTheme.SecondaryInk,
                FontStyle.Bold);
            _pageText = ui.Text(
                roster,
                "Herd Roster Page",
                string.Empty,
                11,
                TextAnchor.MiddleRight,
                new Vector2(184f, -12f),
                new Vector2(84f, 22f),
                ParkUiTheme.MutedInk,
                FontStyle.Bold);

            for (int i = 0; i < AnimalsPerPage; i++)
            {
                int slot = i;
                Button button = ui.Button(
                    roster,
                    $"Animal Record Slot {i + 1}",
                    string.Empty,
                    new Vector2(254f, 54f),
                    new Vector2(16f, -44f - i * 59f),
                    new Vector2(0f, 1f),
                    new Vector2(0f, 1f),
                    () => SelectSlot(slot),
                    ParkUiButtonTone.Neutral,
                    12);
                _animalButtons.Add(button);
            }

            _previousPageButton = ui.Button(
                roster,
                "Previous Animal Page",
                "<",
                new Vector2(42f, 34f),
                new Vector2(16f, -466f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                PreviousPage,
                ParkUiButtonTone.Neutral,
                15);
            _nextPageButton = ui.Button(
                roster,
                "Next Animal Page",
                ">",
                new Vector2(42f, 34f),
                new Vector2(228f, -466f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                NextPage,
                ParkUiButtonTone.Neutral,
                15);

            RectTransform biography = ui.Panel(
                card,
                "Selected Animal Biography",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(426f, 514f),
                new Vector2(326f, -146f),
                ParkUiTheme.PanelRaised,
                addShadow: true);
            RectTransform portrait = ui.Panel(
                biography,
                "Animal Portrait Medallion",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(92f, 92f),
                new Vector2(18f, -18f),
                ParkUiTheme.GeyserSoft,
                addShadow: false);
            _portraitText = ui.Text(
                portrait,
                "Animal Portrait Mark",
                "B",
                42,
                TextAnchor.MiddleCenter,
                Vector2.zero,
                new Vector2(92f, 92f),
                ParkUiTheme.Ink,
                FontStyle.Bold);
            _nameText = ui.Text(
                biography,
                "Selected Animal Name",
                string.Empty,
                27,
                TextAnchor.MiddleLeft,
                new Vector2(128f, -20f),
                new Vector2(278f, 35f),
                ParkUiTheme.Ink,
                FontStyle.Bold);
            _identityText = ui.Text(
                biography,
                "Selected Animal Identity",
                string.Empty,
                13,
                TextAnchor.UpperLeft,
                new Vector2(130f, -58f),
                new Vector2(270f, 48f),
                ParkUiTheme.SecondaryInk,
                FontStyle.Bold);
            _lineageText = ui.Text(
                biography,
                "Selected Animal Lineage",
                string.Empty,
                13,
                TextAnchor.UpperLeft,
                new Vector2(18f, -126f),
                new Vector2(390f, 54f),
                ParkUiTheme.Ink,
                FontStyle.Bold);
            _storyText = ui.Text(
                biography,
                "Selected Animal Story",
                string.Empty,
                13,
                TextAnchor.UpperLeft,
                new Vector2(18f, -184f),
                new Vector2(390f, 58f),
                ParkUiTheme.MutedInk);
            _activityText = ui.Text(
                biography,
                "Selected Animal Activity",
                string.Empty,
                12,
                TextAnchor.UpperLeft,
                new Vector2(18f, -246f),
                new Vector2(390f, 42f),
                ParkUiTheme.PoolText,
                FontStyle.Bold);

            ui.Text(
                biography,
                "Animal Health Header",
                "CONDITION",
                ParkUiTheme.CaptionSize,
                TextAnchor.MiddleLeft,
                new Vector2(18f, -292f),
                new Vector2(110f, 20f),
                ParkUiTheme.SecondaryInk,
                FontStyle.Bold);
            RectTransform healthBack = ui.Panel(
                biography,
                "Animal Health Back",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(HealthBarWidth, 18f),
                new Vector2(18f, -320f),
                ParkUiTheme.Control,
                addShadow: false,
                rounded: true,
                addBorder: false);
            _healthFill = ui.Panel(
                healthBack,
                "Animal Health Fill",
                new Vector2(0f, 0.5f),
                new Vector2(0f, 0.5f),
                new Vector2(0f, 0.5f),
                new Vector2(HealthBarWidth, 12f),
                new Vector2(3f, 0f),
                ParkUiTheme.Leaf,
                addShadow: false,
                rounded: true,
                addBorder: false);
            _healthText = ui.Text(
                biography,
                "Animal Health Value",
                string.Empty,
                13,
                TextAnchor.MiddleRight,
                new Vector2(306f, -312f),
                new Vector2(102f, 28f),
                ParkUiTheme.Ink,
                FontStyle.Bold);
            _pregnancyText = ui.Text(
                biography,
                "Animal Family Watch",
                string.Empty,
                12,
                TextAnchor.UpperLeft,
                new Vector2(18f, -352f),
                new Vector2(390f, 44f),
                ParkUiTheme.PoolText,
                FontStyle.Bold);
            _checkupButton = ui.Button(
                biography,
                "Send Ranger Checkup",
                $"RANGER CHECKUP  ${AnimalLivesSystem.CheckupCashCost}",
                new Vector2(390f, 42f),
                new Vector2(18f, -400f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                TreatSelected,
                ParkUiButtonTone.Primary,
                11);
            _historyText = ui.Text(
                biography,
                "Selected Animal History",
                string.Empty,
                11,
                TextAnchor.UpperLeft,
                new Vector2(18f, -452f),
                new Vector2(390f, 52f),
                ParkUiTheme.MutedInk);

            RectTransform stewardship = ui.Panel(
                card,
                "Herd Stewardship",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(348f, 514f),
                new Vector2(764f, -146f),
                ParkUiTheme.PanelMuted,
                addShadow: true);
            ui.Text(
                stewardship,
                "Herd Stewardship Header",
                "CARE FOR THE HERD",
                ParkUiTheme.CaptionSize,
                TextAnchor.MiddleLeft,
                new Vector2(16f, -12f),
                new Vector2(300f, 22f),
                ParkUiTheme.SecondaryInk,
                FontStyle.Bold);
            HerdCarePlan[] plans =
            {
                HerdCarePlan.SharedRange,
                HerdCarePlan.TrailsideViewing,
                HerdCarePlan.QuietFamilyGround
            };
            for (int i = 0; i < plans.Length; i++)
            {
                HerdCarePlan plan = plans[i];
                Button button = ui.Button(
                    stewardship,
                    $"{AnimalLivesSystem.CarePlanName(plan)} Care Plan",
                    AnimalLivesSystem.CarePlanName(plan).ToUpperInvariant(),
                    new Vector2(316f, 44f),
                    new Vector2(16f, -46f - i * 52f),
                    new Vector2(0f, 1f),
                    new Vector2(0f, 1f),
                    () => setCarePlan?.Invoke(plan),
                    ParkUiButtonTone.Neutral,
                    11);
                _careButtons.Add(plan, button);
            }

            _careTradeoffText = ui.Text(
                stewardship,
                "Care Plan Tradeoff",
                string.Empty,
                12,
                TextAnchor.UpperLeft,
                new Vector2(16f, -210f),
                new Vector2(316f, 68f),
                ParkUiTheme.Ink,
                FontStyle.Bold);
            ui.Text(
                stewardship,
                "Family Watch Header",
                "THE NEXT GENERATION",
                ParkUiTheme.CaptionSize,
                TextAnchor.MiddleLeft,
                new Vector2(16f, -288f),
                new Vector2(300f, 22f),
                ParkUiTheme.SecondaryInk,
                FontStyle.Bold);
            _familyWatchButton = ui.Button(
                stewardship,
                "Begin Family Watch",
                $"BEGIN FAMILY WATCH  ${AnimalLivesSystem.FamilyWatchCashCost} + {AnimalLivesSystem.FamilyWatchCreditCost} CREDIT",
                new Vector2(316f, 48f),
                new Vector2(16f, -320f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                () => beginFamilyWatch?.Invoke(),
                ParkUiButtonTone.Primary,
                10);
            _familyGuidanceText = ui.Text(
                stewardship,
                "Family Watch Guidance",
                string.Empty,
                12,
                TextAnchor.UpperLeft,
                new Vector2(16f, -380f),
                new Vector2(316f, 104f),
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

        public void Bind(AnimalLivesSnapshot snapshot)
        {
            _snapshot = snapshot;
            if (!snapshot.IsAvailable || snapshot.Animals.Count == 0)
            {
                BindUnavailable();
                return;
            }

            int maxPage = Mathf.Max(
                0,
                (snapshot.Animals.Count - 1) / AnimalsPerPage);
            _page = Mathf.Clamp(_page, 0, maxPage);
            if (string.IsNullOrEmpty(_selectedAnimalId) ||
                string.IsNullOrEmpty(
                    snapshot.Animal(_selectedAnimalId).AnimalId))
            {
                _selectedAnimalId = snapshot.Animals[0].AnimalId;
            }

            _rangeSummary.text =
                $"LIVING  {snapshot.LivingCount}   |   YOUNG  {snapshot.YoungCount}   |   " +
                $"AVERAGE CONDITION  {snapshot.AverageHealth:0}   |   " +
                $"HABITAT  {snapshot.HabitatHealth:0}   POLLUTION  {snapshot.Pollution:0}   DISTURBANCE  {snapshot.Disturbance:0}";
            _pageText.text = $"{_page + 1}/{maxPage + 1}";
            _previousPageButton.interactable = _page > 0;
            _nextPageButton.interactable = _page < maxPage;
            BindRoster();
            BindSelected();
            BindStewardship();
        }

        private void BindUnavailable()
        {
            _rangeSummary.text =
                "THE LIVING RECORD BEGINS WHEN JUNIPER RETURNS TO BUFFALO PLAINS";
            _pageText.text = "0/0";
            for (int i = 0; i < _animalButtons.Count; i++)
            {
                _animalButtons[i].gameObject.SetActive(false);
            }

            _previousPageButton.interactable = false;
            _nextPageButton.interactable = false;
            _portraitText.text = "B";
            _nameText.text = "WAITING FOR THE HERD";
            _identityText.text = string.Empty;
            _lineageText.text =
                "Restore water, forage, and shelter. Juniper will decide when the land is ready.";
            _storyText.text = string.Empty;
            _activityText.text = string.Empty;
            _healthText.text = string.Empty;
            _healthFill.sizeDelta = new Vector2(0f, 12f);
            _pregnancyText.text = string.Empty;
            _historyText.text = string.Empty;
            _checkupButton.interactable = false;
            _familyWatchButton.interactable = false;
            _careTradeoffText.text = string.Empty;
            _familyGuidanceText.text =
                "This is a record of lives, not stock. It will open with the Cottonwood Herd.";
            foreach (KeyValuePair<HerdCarePlan, Button> pair in _careButtons)
            {
                pair.Value.interactable = false;
            }
        }

        private void BindRoster()
        {
            int start = _page * AnimalsPerPage;
            for (int slot = 0; slot < _animalButtons.Count; slot++)
            {
                int index = start + slot;
                Button button = _animalButtons[slot];
                bool visible = index < _snapshot.Animals.Count;
                button.gameObject.SetActive(visible);
                if (!visible)
                {
                    continue;
                }

                AnimalLifeSnapshot animal = _snapshot.Animals[index];
                string life = animal.Alive
                    ? $"{AnimalLivesSystem.StageName(animal.Stage).ToUpperInvariant()}  " +
                      $"{AnimalLivesSystem.HealthName(animal.Health).ToUpperInvariant()} {animal.Health:0}"
                    : $"REMEMBERED  {animal.AgeYears:0.0} YEARS";
                button.GetComponentInChildren<Text>().text =
                    $"<b>{animal.GivenName.ToUpperInvariant()}</b>\n<size=10>{life}</size>";
                button.interactable = true;
                ParkUiFactory.SetButtonSelected(
                    button,
                    string.Equals(
                        animal.AnimalId,
                        _selectedAnimalId,
                        StringComparison.Ordinal));
            }
        }

        private void BindSelected()
        {
            AnimalLifeSnapshot animal =
                _snapshot.Animal(_selectedAnimalId);
            if (string.IsNullOrEmpty(animal.AnimalId))
            {
                return;
            }

            _portraitText.text = animal.Stage == AnimalLifeStage.Calf
                ? "b"
                : "B";
            _nameText.text = animal.GivenName.ToUpperInvariant();
            _identityText.text =
                $"{AnimalLivesSystem.StageName(animal.Stage).ToUpperInvariant()}  |  " +
                $"{(animal.Sex == AnimalSex.Female ? "COW" : "BULL")}  |  " +
                $"{animal.AgeYears:0.0} YEARS  |  GENERATION {animal.Generation}";
            string mother = string.IsNullOrEmpty(animal.MotherId)
                ? "Recovery herd"
                : _snapshot.NameFor(animal.MotherId);
            string father = string.IsNullOrEmpty(animal.FatherId)
                ? "Recovery herd"
                : _snapshot.NameFor(animal.FatherId);
            _lineageText.text =
                $"<color=#3E9B4F>MOTHER</color>  {mother}     " +
                $"<color=#C98A1B>FATHER</color>  {father}";
            _storyText.text = string.IsNullOrEmpty(animal.LastLifeEvent)
                ? "The field team is still learning this animal's story."
                : animal.LastLifeEvent;
            _activityText.text =
                $"<color=#3E9B4F>NOW</color>  " +
                $"{AnimalLivesSystem.ActivityName(animal.Activity).ToUpperInvariant()}  " +
                $"|  {animal.CurrentPlace.ToUpperInvariant()}\n" +
                AnimalLivesSystem.ActivityDescription(animal, _snapshot);
            _healthText.text =
                animal.Alive
                    ? $"{AnimalLivesSystem.HealthName(animal.Health).ToUpperInvariant()}  {animal.Health:0}/100"
                    : "REMEMBERED";
            _healthFill.sizeDelta = new Vector2(
                HealthBarWidth * (animal.Alive ? animal.Health / 100f : 0f),
                12f);
            Image healthImage = _healthFill.GetComponent<Image>();
            healthImage.color = animal.Health >= 70f
                ? ParkUiTheme.Leaf
                : animal.Health >= 45f
                    ? ParkUiTheme.Watch
                    : ParkUiTheme.Critical;
            if (animal.Pregnant)
            {
                float seconds = Mathf.Max(
                    0f,
                    (animal.DueTick - _snapshot.CurrentTick) *
                    ParkTuning.SimulationStep);
                _pregnancyText.text =
                    $"FAMILY WATCH  {seconds:0}s  |  WITH {_snapshot.NameFor(animal.MateId).ToUpperInvariant()}";
            }
            else
            {
                _pregnancyText.text = animal.Alive
                    ? $"KNOWN BY RANGERS  {animal.Familiarity:0}/100"
                    : "Their descendants and story remain in this record.";
            }

            _checkupButton.interactable =
                animal.Alive && animal.Health < 96f;
            _historyText.text =
                animal.Treatments > 0
                    ? $"Ranger checkups {animal.Treatments}  |  Last field note above"
                    : "No ranger treatment has been needed.";
        }

        private void BindStewardship()
        {
            foreach (KeyValuePair<HerdCarePlan, Button> pair in _careButtons)
            {
                pair.Value.interactable = true;
                ParkUiFactory.SetButtonSelected(
                    pair.Value,
                    pair.Key == _snapshot.CarePlan);
            }

            _careTradeoffText.text =
                $"<b>{AnimalLivesSystem.CarePlanName(_snapshot.CarePlan).ToUpperInvariant()}</b>\n" +
                AnimalLivesSystem.CarePlanTradeoff(_snapshot.CarePlan);
            _familyWatchButton.interactable =
                !_snapshot.HasPregnancy &&
                _snapshot.CarePlan == HerdCarePlan.QuietFamilyGround &&
                _snapshot.HabitatHealth >= 55f &&
                _snapshot.Pollution <= 28f &&
                _snapshot.Disturbance <= 62f;
            if (_snapshot.HasPregnancy)
            {
                _familyGuidanceText.text =
                    "A calf is expected. Keep the family ground quiet and the habitat healthy; the newborn's condition will reflect this land.";
            }
            else if (_snapshot.CarePlan != HerdCarePlan.QuietFamilyGround)
            {
                _familyGuidanceText.text =
                    "Choose Quiet Family Ground first. A new calf should be the result of healthy land, not another button pressed on demand.";
            }
            else
            {
                _familyGuidanceText.text =
                    "Needs habitat 55+, pollution below 28, disturbance below 62, a healthy unrelated adult pair, $70, and 1 Conservation Credit.";
            }
        }

        private void SelectSlot(int slot)
        {
            int index = _page * AnimalsPerPage + slot;
            if (index < 0 || index >= _snapshot.Animals.Count)
            {
                return;
            }

            _selectedAnimalId = _snapshot.Animals[index].AnimalId;
            Bind(_snapshot);
        }

        private void PreviousPage()
        {
            _page = Mathf.Max(0, _page - 1);
            Bind(_snapshot);
        }

        private void NextPage()
        {
            _page++;
            Bind(_snapshot);
        }

        private void TreatSelected()
        {
            if (!string.IsNullOrEmpty(_selectedAnimalId))
            {
                _treat?.Invoke(_selectedAnimalId);
            }
        }
    }
}

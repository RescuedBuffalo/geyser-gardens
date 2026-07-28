using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GeyserGardens.Presentation.UI
{
    internal sealed class FieldGuideView
    {
        private static readonly string[] TermNames =
        {
            "PRESSURE",
            "POWER",
            "HABITAT HEALTH",
            "PARK RENOWN"
        };

        private static readonly string[] TermGlyphs =
        {
            "~",
            "+",
            "◇",
            "★"
        };

        private static readonly string[] TermDefinitions =
        {
            "Steam gathers constantly. At 95%, an eruption is imminent. " +
            "A connected Relief Valve lets the basin breathe.",
            "A connected Geothermal Hub supplies 4 power while pressure stays " +
            "between 20% and 85%. Outside that band, powered facilities rest.",
            "How well an area can support wildlife. Restoration raises it; " +
            "crises and crowded trails hold it back.",
            "Public trust earned through safe views and responsible stewardship. " +
            "More Renown opens later restoration work."
        };

        private static readonly Color[] TermColors =
        {
            ParkUiTheme.PoolText,
            ParkUiTheme.Geyser,
            ParkUiTheme.Leaf,
            ParkUiTheme.WatchInk
        };

        private static readonly Color[] TermSoftColors =
        {
            ParkUiTheme.PoolSoft,
            ParkUiTheme.GeyserSoft,
            ParkUiTheme.LeafSoft,
            ParkUiTheme.WatchSoft
        };

        private readonly Dictionary<Button, string> _conceptTooltips =
            new Dictionary<Button, string>();
        private readonly Button[] _tabButtons = new Button[3];
        private readonly RectTransform[] _pages = new RectTransform[3];
        private readonly Button[] _termButtons = new Button[TermNames.Length];
        private Text _coachTitle;
        private Text _coachInstruction;
        private Text _termTitle;
        private Text _termDefinition;
        private Image _termAccent;

        public FieldGuideView(
            ParkUiFactory ui,
            Transform parent,
            Action close,
            Action focusTutorial)
        {
            Root = ui.Panel(
                parent,
                "How To Play",
                Vector2.zero,
                Vector2.one,
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero,
                ParkUiTheme.ModalScrim,
                rounded: false,
                addBorder: false);

            Card = ui.Panel(
                Root,
                "Field Guide Card",
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(720f, 500f),
                Vector2.zero,
                ParkUiTheme.Panel,
                addShadow: true);

            ui.Panel(
                Card,
                "Guide Top Accent",
                new Vector2(0f, 1f),
                new Vector2(1f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(-24f, 6f),
                new Vector2(0f, -8f),
                ParkUiTheme.Leaf,
                rounded: true,
                addBorder: false);
            ui.Text(
                Card,
                "Guide Kicker",
                "YELLOWSTONE  /  FIELD GUIDE",
                9,
                TextAnchor.MiddleLeft,
                new Vector2(24f, -18f),
                new Vector2(380f, 16f),
                ParkUiTheme.Leaf,
                FontStyle.Bold);
            ui.Text(
                Card,
                "Guide Title",
                "THE PARK BEGINS WITH ONE MEADOW",
                28,
                TextAnchor.MiddleLeft,
                new Vector2(24f, -37f),
                new Vector2(560f, 38f),
                ParkUiTheme.Ink,
                FontStyle.Bold);
            ui.Text(
                Card,
                "Guide Subtitle",
                "The geysers changed the land. Bring water, forage, and shelter back before asking wildlife—or visitors—to return.",
                12,
                TextAnchor.MiddleLeft,
                new Vector2(24f, -73f),
                new Vector2(620f, 30f),
                ParkUiTheme.SecondaryInk);
            ui.Button(
                Card,
                "Close Guide",
                "×",
                new Vector2(32f, 30f),
                new Vector2(-18f, -18f),
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                () => close(),
                ParkUiButtonTone.Neutral,
                16);

            string[] tabNames = { "START HERE", "CONTROLS", "TERMS" };
            for (int i = 0; i < tabNames.Length; i++)
            {
                int tabIndex = i;
                _tabButtons[i] = ui.Button(
                    Card,
                    $"{TitleCase(tabNames[i])} Tab",
                    tabNames[i],
                    new Vector2(132f, 30f),
                    new Vector2(24f + i * 140f, -112f),
                    new Vector2(0f, 1f),
                    new Vector2(0f, 1f),
                    () => ShowTab(tabIndex),
                    ParkUiButtonTone.Neutral,
                    9);
            }

            _pages[0] = CreatePage(ui, "Start Here Page");
            _pages[1] = CreatePage(ui, "Controls Page");
            _pages[2] = CreatePage(ui, "Terms Page");

            BuildStartPage(ui, focusTutorial);
            BuildControlsPage(ui);
            BuildTermsPage(ui);

            StartRestorationButton = ui.Button(
                Card,
                "Start Restoration",
                "BEGIN RESTORATION",
                new Vector2(190f, 38f),
                new Vector2(-24f, 18f),
                new Vector2(1f, 0f),
                new Vector2(1f, 0f),
                () => close(),
                ParkUiButtonTone.Primary,
                11);

            ShowTab(0);
            Root.gameObject.SetActive(false);
        }

        public RectTransform Root { get; }
        public RectTransform Card { get; }
        public Button StartRestorationButton { get; }
        public IReadOnlyDictionary<Button, string> ConceptTooltips =>
            _conceptTooltips;

        public void BindCoach(string title, string instruction)
        {
            _coachTitle.text = title;
            _coachInstruction.text = instruction;
        }

        private RectTransform CreatePage(ParkUiFactory ui, string name)
        {
            RectTransform page = ui.Panel(
                Card,
                name,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(672f, 282f),
                new Vector2(24f, -152f),
                Color.clear,
                rounded: false,
                addBorder: false);
            page.GetComponent<Image>().raycastTarget = false;
            return page;
        }

        private void BuildStartPage(
            ParkUiFactory ui,
            Action focusTutorial)
        {
            RectTransform page = _pages[0];
            ui.Text(
                page,
                "First Shift Header",
                "YOUR FIRST SHIFT",
                9,
                TextAnchor.MiddleLeft,
                Vector2.zero,
                new Vector2(352f, 18f),
                ParkUiTheme.HintInk,
                FontStyle.Bold);

            CreateStep(
                ui,
                page,
                1,
                "READ THE LAND",
                "Click any glowing field sign: spring, forage, or shelter.",
                24f,
                ParkUiTheme.Leaf);
            CreateStep(
                ui,
                page,
                2,
                "WATCH IT ANSWER",
                "Stay with the crew. Each project visibly changes the meadow.",
                102f,
                ParkUiTheme.Pool);
            CreateStep(
                ui,
                page,
                3,
                "WELCOME THE HERD",
                "Restore all three needs, then open a screened trail.",
                180f,
                ParkUiTheme.Geyser);

            RectTransform coach = ui.Panel(
                page,
                "Guide Coach Card",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(296f, 164f),
                new Vector2(376f, 0f),
                ParkUiTheme.PanelRaised);
            ui.AccentStripe(
                coach,
                "Guide Coach Accent",
                ParkUiTheme.Geyser);
            ui.Text(
                coach,
                "Guide Coach Kicker",
                "YOUR NEXT STEP",
                9,
                TextAnchor.MiddleLeft,
                new Vector2(16f, -12f),
                new Vector2(258f, 18f),
                ParkUiTheme.Geyser,
                FontStyle.Bold);
            _coachTitle = ui.Text(
                coach,
                "Guide Coach Title",
                "Build a Scenic Overlook",
                15,
                TextAnchor.UpperLeft,
                new Vector2(16f, -35f),
                new Vector2(258f, 38f),
                ParkUiTheme.Ink,
                FontStyle.Bold);
            _coachInstruction = ui.Text(
                coach,
                "Guide Coach Instruction",
                "Choose the overlook, then place it beyond the striped ring.",
                10,
                TextAnchor.UpperLeft,
                new Vector2(16f, -76f),
                new Vector2(258f, 42f),
                ParkUiTheme.SecondaryInk);
            ui.Button(
                coach,
                "Guide Focus Button",
                "FOCUS NEXT STEP",
                new Vector2(258f, 30f),
                new Vector2(16f, 12f),
                Vector2.zero,
                Vector2.zero,
                () => focusTutorial(),
                ParkUiButtonTone.Primary,
                9);

            ui.Text(
                page,
                "Guide Concepts Header",
                "KEY IDEAS  /  HOVER OR OPEN",
                9,
                TextAnchor.MiddleLeft,
                new Vector2(376f, -176f),
                new Vector2(296f, 18f),
                ParkUiTheme.HintInk,
                FontStyle.Bold);
            for (int i = 0; i < TermNames.Length; i++)
            {
                int termIndex = i;
                Button button = CreateConceptButton(
                    ui,
                    page,
                    $"Start {TitleCase(TermNames[i])} Concept",
                    TermNames[i],
                    TermGlyphs[i],
                    new Vector2(
                        376f + (i % 2) * 150f,
                        -199f - (i / 2) * 38f),
                    TermColors[i],
                    TermSoftColors[i],
                    () => ShowTerm(termIndex));
                _conceptTooltips.Add(
                    button,
                    ConceptTooltip(i));
            }
        }

        private void BuildControlsPage(ParkUiFactory ui)
        {
            RectTransform page = _pages[1];
            CreateControlsCard(
                ui,
                page,
                "Move And Look Controls",
                "MOVE & LOOK",
                "WASD / ARROWS     Pan the park\n" +
                "MOUSE WHEEL       Zoom\n" +
                "Q / E             Turn the view\n" +
                "F                 Return to the meadow\n" +
                "TAB               Open the Park Atlas",
                Vector2.zero,
                ParkUiTheme.Pool);
            CreateControlsCard(
                ui,
                page,
                "Act And Manage Controls",
                "ACT & MANAGE",
                "LEFT CLICK        Place or interact\n" +
                "RIGHT CLICK       Cancel\n" +
                "B                 Build\n" +
                "M                 Park map\n" +
                "SPACE             Pause\n" +
                "1 / 2 / 3         Set speed",
                new Vector2(340f, 0f),
                ParkUiTheme.Leaf);
            ui.Text(
                page,
                "Controls Footer",
                "H opens this guide. C opens the Field Journal.",
                10,
                TextAnchor.MiddleCenter,
                new Vector2(60f, -246f),
                new Vector2(552f, 24f),
                ParkUiTheme.HintInk);
        }

        private void BuildTermsPage(ParkUiFactory ui)
        {
            RectTransform page = _pages[2];
            ui.Text(
                page,
                "Terms Header",
                "CHOOSE A PARK TERM",
                9,
                TextAnchor.MiddleLeft,
                Vector2.zero,
                new Vector2(218f, 18f),
                ParkUiTheme.HintInk,
                FontStyle.Bold);
            for (int i = 0; i < TermNames.Length; i++)
            {
                int termIndex = i;
                Button button = CreateConceptButton(
                    ui,
                    page,
                    $"{TitleCase(TermNames[i])} Concept",
                    TermNames[i],
                    TermGlyphs[i],
                    new Vector2(0f, -28f - i * 48f),
                    TermColors[i],
                    TermSoftColors[i],
                    () => ShowTerm(termIndex),
                    new Vector2(218f, 40f));
                _termButtons[i] = button;
                _conceptTooltips.Add(
                    button,
                    ConceptTooltip(i));
            }

            RectTransform detail = ui.Panel(
                page,
                "Concept Detail",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(426f, 230f),
                new Vector2(246f, 0f),
                ParkUiTheme.PanelRaised);
            RectTransform accent = ui.AccentStripe(
                detail,
                "Concept Detail Accent",
                TermColors[0]);
            _termAccent = accent.GetComponent<Image>();
            ui.Text(
                detail,
                "Concept Detail Kicker",
                "FIELD NOTE",
                9,
                TextAnchor.MiddleLeft,
                new Vector2(20f, -18f),
                new Vector2(370f, 18f),
                ParkUiTheme.HintInk,
                FontStyle.Bold);
            _termTitle = ui.Text(
                detail,
                "Concept Detail Title",
                TermNames[0],
                23,
                TextAnchor.MiddleLeft,
                new Vector2(20f, -43f),
                new Vector2(370f, 36f),
                TermColors[0],
                FontStyle.Bold);
            _termDefinition = ui.Text(
                detail,
                "Concept Detail Copy",
                TermDefinitions[0],
                13,
                TextAnchor.UpperLeft,
                new Vector2(20f, -90f),
                new Vector2(370f, 104f),
                ParkUiTheme.SecondaryInk);
        }

        private void ShowTab(int tabIndex)
        {
            for (int i = 0; i < _pages.Length; i++)
            {
                _pages[i].gameObject.SetActive(i == tabIndex);
                ParkUiFactory.SetButtonSelected(
                    _tabButtons[i],
                    i == tabIndex);
            }
        }

        private void ShowTerm(int termIndex)
        {
            ShowTab(2);
            _termTitle.text = TermNames[termIndex];
            _termTitle.color = TermColors[termIndex];
            _termDefinition.text = TermDefinitions[termIndex];
            _termAccent.color = TermColors[termIndex];
            for (int i = 0; i < _termButtons.Length; i++)
            {
                if (_termButtons[i] == null)
                {
                    continue;
                }

                Image image = _termButtons[i].GetComponent<Image>();
                image.color = i == termIndex
                    ? TermSoftColors[i]
                    : ParkUiTheme.PanelRaised;
            }
        }

        private static void CreateStep(
            ParkUiFactory ui,
            RectTransform parent,
            int number,
            string title,
            string copy,
            float y,
            Color accent)
        {
            RectTransform row = ui.Panel(
                parent,
                $"Guide Step {number}",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(352f, 66f),
                new Vector2(0f, -y),
                ParkUiTheme.PanelRaised);
            RectTransform numberTile = ui.Panel(
                row,
                $"Guide Step {number} Number",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(30f, 30f),
                new Vector2(12f, -18f),
                ParkUiTheme.WithAlpha(accent, 0.15f),
                rounded: true,
                addBorder: false);
            Text numberText = ui.Text(
                numberTile,
                "Label",
                number.ToString(),
                12,
                TextAnchor.MiddleCenter,
                Vector2.zero,
                new Vector2(30f, 30f),
                accent,
                FontStyle.Bold);
            Stretch(numberText.rectTransform);
            ui.Text(
                row,
                $"Guide Step {number} Title",
                title,
                12,
                TextAnchor.MiddleLeft,
                new Vector2(54f, -9f),
                new Vector2(282f, 20f),
                ParkUiTheme.Ink,
                FontStyle.Bold);
            ui.Text(
                row,
                $"Guide Step {number} Copy",
                copy,
                10,
                TextAnchor.UpperLeft,
                new Vector2(54f, -29f),
                new Vector2(282f, 28f),
                ParkUiTheme.SecondaryInk);
        }

        private static Button CreateConceptButton(
            ParkUiFactory ui,
            RectTransform parent,
            string name,
            string term,
            string glyph,
            Vector2 position,
            Color color,
            Color softColor,
            Action onClick,
            Vector2? size = null)
        {
            Button button = ui.Button(
                parent,
                name,
                $"{glyph}  {term}",
                size ?? new Vector2(142f, 30f),
                position,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                () => onClick(),
                ParkUiButtonTone.Neutral,
                9);
            button.GetComponent<Image>().color = softColor;
            Text label = button.transform.Find("Label").GetComponent<Text>();
            label.color = color;
            return button;
        }

        private static void CreateControlsCard(
            ParkUiFactory ui,
            RectTransform parent,
            string name,
            string title,
            string copy,
            Vector2 position,
            Color accent)
        {
            RectTransform card = ui.Panel(
                parent,
                name,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(324f, 226f),
                position,
                ParkUiTheme.PanelRaised);
            ui.AccentStripe(card, $"{name} Accent", accent);
            ui.Text(
                card,
                $"{name} Title",
                title,
                11,
                TextAnchor.MiddleLeft,
                new Vector2(18f, -16f),
                new Vector2(280f, 22f),
                accent,
                FontStyle.Bold);
            ui.Text(
                card,
                $"{name} Copy",
                copy,
                12,
                TextAnchor.UpperLeft,
                new Vector2(18f, -52f),
                new Vector2(280f, 150f),
                ParkUiTheme.Ink);
        }

        private static string ConceptTooltip(int index)
        {
            return
                $"<size=16><b>{TermNames[index]}</b></size>\n" +
                TermDefinitions[index] +
                "\n<color=#5A6A52><size=11>Click to keep this field note open.</size></color>";
        }

        private static string TitleCase(string value)
        {
            string lower = value.ToLowerInvariant();
            return char.ToUpperInvariant(lower[0]) + lower.Substring(1);
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            rect.anchoredPosition = Vector2.zero;
        }
    }
}

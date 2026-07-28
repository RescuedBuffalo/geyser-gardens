using System;
using System.Collections.Generic;
using GeyserGardens.Core;
using GeyserGardens.Runtime;
using UnityEngine;
using UnityEngine.UI;

namespace GeyserGardens.Presentation.UI
{
    internal sealed class ParkHudShellView
    {
        public static readonly Vector2 ReferenceResolution =
            new Vector2(1440f, 810f);

        public ParkHudShellView(Transform parent)
            : this(CreateCanvas(parent))
        {
        }

        public ParkHudShellView(GameObject canvasObject)
        {
            CanvasRect = canvasObject.GetComponent<RectTransform>();

            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = ReferenceResolution;
            scaler.screenMatchMode =
                CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 1f;
        }

        public RectTransform CanvasRect { get; }

        private static GameObject CreateCanvas(Transform parent)
        {
            GameObject canvasObject = new GameObject(
                "Bison Basin HUD",
                typeof(RectTransform),
                typeof(Canvas),
                typeof(CanvasScaler),
                typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(parent, false);
            return canvasObject;
        }
    }

    internal sealed class TopStatusBarView
    {
        public TopStatusBarView(
            ParkUiFactory ui,
            Transform parent,
            Action togglePause)
        {
            Root = ui.Panel(
                parent,
                "Top Status Bar",
                new Vector2(0f, 1f),
                new Vector2(1f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, 56f),
                Vector2.zero,
                ParkUiTheme.Panel,
                addShadow: true,
                rounded: false,
                addBorder: false);

            CreateIconTile(
                ui,
                Root,
                "Pressure Icon",
                "~",
                new Vector2(14f, -11f),
                ParkUiTheme.PoolSoft,
                ParkUiTheme.PoolText);
            Text pressureCaption = ui.Text(
                Root,
                "Pressure Caption",
                "GEOTHERMAL PRESSURE",
                9,
                TextAnchor.MiddleLeft,
                new Vector2(60f, -5f),
                new Vector2(150f, 14f),
                ParkUiTheme.MutedInk,
                FontStyle.Bold);
            pressureCaption.resizeTextForBestFit = false;

            PressureText = ui.Text(
                Root,
                "Pressure Label",
                "28%  STABLE",
                15,
                TextAnchor.MiddleLeft,
                new Vector2(60f, -20f),
                new Vector2(94f, 24f),
                ParkUiTheme.Ink,
                FontStyle.Bold);

            RectTransform pressureBack = ui.Panel(
                Root,
                "Pressure Back",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(170f, 10f),
                new Vector2(164f, -27f),
                new Color32(237, 230, 210, 255),
                rounded: true,
                addBorder: false);
            RectTransform pressureFill = ui.Panel(
                pressureBack,
                "Pressure Fill",
                Vector2.zero,
                Vector2.one,
                new Vector2(0f, 0.5f),
                Vector2.zero,
                Vector2.zero,
                ParkUiTheme.Pool,
                rounded: true,
                addBorder: false);
            PressureFill = pressureFill.GetComponent<Image>();
            PressureFill.type = Image.Type.Filled;
            PressureFill.fillMethod = Image.FillMethod.Horizontal;
            PressureFill.fillOrigin = 0;

            float[] thresholds = { 0.35f, 0.55f, 0.8f, 0.95f };
            for (int i = 0; i < thresholds.Length; i++)
            {
                ui.Panel(
                    pressureBack,
                    $"Pressure Threshold {i}",
                    new Vector2(thresholds[i], 0.5f),
                    new Vector2(thresholds[i], 0.5f),
                    new Vector2(0.5f, 0.5f),
                    new Vector2(1f, 10f),
                    Vector2.zero,
                    ParkUiTheme.WithAlpha(ParkUiTheme.Ink, 0.28f),
                    rounded: false,
                    addBorder: false);
            }

            ui.Panel(
                pressureBack,
                "Pressure Target Band",
                new Vector2(0.55f, 0f),
                new Vector2(0.8f, 0f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, 2f),
                new Vector2(0f, -4f),
                ParkUiTheme.Leaf,
                rounded: true,
                addBorder: false);

            ui.Panel(
                Root,
                "Safety Divider",
                new Vector2(0f, 0.5f),
                new Vector2(0f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(1f, 34f),
                new Vector2(354f, 0f),
                ParkUiTheme.Divider,
                rounded: false,
                addBorder: false);

            CreateIconTile(
                ui,
                Root,
                "Power Icon",
                "+",
                new Vector2(372f, -11f),
                ParkUiTheme.GeyserSoft,
                ParkUiTheme.Geyser);
            ui.Text(
                Root,
                "Power Caption",
                "PARK POWER",
                9,
                TextAnchor.MiddleLeft,
                new Vector2(416f, -5f),
                new Vector2(112f, 14f),
                ParkUiTheme.MutedInk,
                FontStyle.Bold);

            PowerText = ui.Text(
                Root,
                "Power Status",
                "POWER 0/0",
                14,
                TextAnchor.MiddleLeft,
                new Vector2(416f, -18f),
                new Vector2(112f, 34f),
                ParkUiTheme.Ink,
                FontStyle.Bold);

            ResourcesText = ui.Text(
                Root,
                "Resources",
                "$700   Conservation Credits 0   Salvage 0",
                13,
                TextAnchor.MiddleCenter,
                new Vector2(528f, -7f),
                new Vector2(438f, 42f),
                ParkUiTheme.Ink,
                FontStyle.Bold);

            TimeText = ui.Text(
                Root,
                "Day Weather",
                "DAY 1  DAWN  CLEAR",
                12,
                TextAnchor.MiddleRight,
                new Vector2(-154f, -8f),
                new Vector2(248f, 40f),
                ParkUiTheme.MutedInk,
                FontStyle.Bold);
            RectTransform timeRect = TimeText.rectTransform;
            timeRect.anchorMin = new Vector2(1f, 1f);
            timeRect.anchorMax = new Vector2(1f, 1f);
            timeRect.pivot = new Vector2(1f, 1f);

            PauseButton = ui.Button(
                Root,
                "Pause Button",
                "Pause [Space]",
                new Vector2(126f, 34f),
                new Vector2(-14f, -11f),
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                () => togglePause(),
                ParkUiButtonTone.Primary,
                12);

            ui.Panel(
                Root,
                "Top Bar Divider",
                new Vector2(0f, 0f),
                new Vector2(1f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0f, 1f),
                Vector2.zero,
                ParkUiTheme.Border,
                rounded: false,
                addBorder: false);
        }

        public RectTransform Root { get; }
        public Text PressureText { get; }
        public Image PressureFill { get; }
        public Text PowerText { get; }
        public Text ResourcesText { get; }
        public Text TimeText { get; }
        public Button PauseButton { get; }

        private static void CreateIconTile(
            ParkUiFactory ui,
            RectTransform parent,
            string name,
            string glyph,
            Vector2 position,
            Color fill,
            Color ink)
        {
            RectTransform tile = ui.Panel(
                parent,
                name,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(34f, 34f),
                position,
                fill,
                rounded: true,
                addBorder: false);
            Text glyphText = ui.Text(
                tile,
                $"{name} Glyph",
                glyph,
                17,
                TextAnchor.MiddleCenter,
                Vector2.zero,
                new Vector2(34f, 34f),
                ink,
                FontStyle.Bold);
            RectTransform rect = glyphText.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            rect.anchoredPosition = Vector2.zero;
        }
    }

    internal sealed class LeftNavigationView
    {
        public LeftNavigationView(
            ParkUiFactory ui,
            Transform parent,
            Action toggleBuild,
            Action toggleManagement,
            Action cycleMapMode,
            Action toggleGuide)
        {
            Root = ui.Panel(
                parent,
                "Left Navigation",
                new Vector2(0f, 0.5f),
                new Vector2(0f, 0.5f),
                new Vector2(0f, 0.5f),
                new Vector2(62f, 246f),
                new Vector2(18f, 10f),
                Color.clear,
                addShadow: false,
                rounded: false,
                addBorder: false);
            Root.GetComponent<Image>().raycastTarget = false;

            BuildButton = CreateNavButton(
                ui,
                "Build Navigation Button",
                "<color=#3E9B4F><size=18>+</size></color>\n<size=9>BUILD</size>",
                96f,
                toggleBuild,
                ParkUiButtonTone.Neutral);
            ManageButton = CreateNavButton(
                ui,
                "Manage Navigation Button",
                "<color=#147E9D><size=17>≡</size></color>\n<size=9>MANAGE</size>",
                32f,
                toggleManagement,
                ParkUiButtonTone.Neutral);
            MapModeButton = CreateNavButton(
                ui,
                "Map Mode Navigation Button",
                "<color=#C98A1B><size=15>V</size></color>\n<size=8>LAND</size>",
                -32f,
                cycleMapMode,
                ParkUiButtonTone.Neutral);
            GuideButton = CreateNavButton(
                ui,
                "Guide Navigation Button",
                "<color=#A66F0F><size=17>?</size></color>\n<size=9>GUIDE</size>",
                -96f,
                toggleGuide,
                ParkUiButtonTone.Neutral);
        }

        public RectTransform Root { get; }
        public Button BuildButton { get; }
        public Button ManageButton { get; }
        public Button MapModeButton { get; }
        public Button GuideButton { get; }

        public void SetMapMode(ParkMapMode mode)
        {
            Text label = MapModeButton.GetComponentInChildren<Text>();
            if (label == null)
            {
                return;
            }

            string modeName = mode == ParkMapMode.Steamlines
                ? "STEAM"
                : mode == ParkMapMode.Pollution
                    ? "POLLUTE"
                    : "LAND";
            label.text =
                $"<color=#C98A1B><size=15>V</size></color>\n" +
                $"<size=8>{modeName}</size>";
            ParkUiFactory.SetButtonSelected(
                MapModeButton,
                mode != ParkMapMode.Normal);
        }

        private Button CreateNavButton(
            ParkUiFactory ui,
            string name,
            string label,
            float y,
            Action onClick,
            ParkUiButtonTone tone)
        {
            return ui.Button(
                Root,
                name,
                label,
                new Vector2(62f, 54f),
                new Vector2(0f, y),
                new Vector2(0f, 0.5f),
                new Vector2(0f, 0.5f),
                () => onClick(),
                tone,
                10);
        }
    }

    internal sealed class BuildDrawerView
    {
        private static readonly BuildKind[][] Categories =
        {
            new[]
            {
                BuildKind.Pipe,
                BuildKind.ManualVent,
                BuildKind.PowerHub,
                BuildKind.SiphonTank
            },
            new[]
            {
                BuildKind.ParkRoad,
                BuildKind.RangerTrail,
                BuildKind.ViewingPlatform,
                BuildKind.Beacon
            },
            new[]
            {
                BuildKind.VisitorCenter,
                BuildKind.RestShelter
            },
            new[]
            {
                BuildKind.BisonWhistle,
                BuildKind.FoxFlute,
                BuildKind.BloomVent
            },
            new[]
            {
                BuildKind.RangerStation,
                BuildKind.ApexReservoir
            }
        };

        private static readonly string[] CategoryNames =
        {
            "GEYSER",
            "ACCESS",
            "GUESTS",
            "HABITAT",
            "RANGERS"
        };

        private static readonly Color[] CategoryColors =
        {
            ParkUiTheme.Pool,
            ParkUiTheme.Leaf,
            ParkUiTheme.PoolText,
            ParkUiTheme.Geyser,
            ParkUiTheme.Watch
        };

        private readonly Dictionary<BuildKind, BuildCard> _cards =
            new Dictionary<BuildKind, BuildCard>();
        private readonly RectTransform[] _categoryPages =
            new RectTransform[Categories.Length];
        private readonly Button[] _categoryButtons =
            new Button[Categories.Length];
        private int _activeCategory;

        public BuildDrawerView(
            ParkUiFactory ui,
            Transform parent,
            IDictionary<BuildKind, Button> buttons,
            Action<BuildKind> selectBuild,
            Action selectDemolish,
            Action selectRepair,
            Action close)
        {
            Root = ui.Panel(
                parent,
                "Build Palette",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(320f, 600f),
                new Vector2(28f, -72f),
                ParkUiTheme.Panel,
                addShadow: true);

            ui.Text(
                Root,
                "Build Title",
                "BUILD",
                23,
                TextAnchor.MiddleLeft,
                new Vector2(16f, -10f),
                new Vector2(210f, 30f),
                ParkUiTheme.Ink,
                FontStyle.Bold);
            ui.Text(
                Root,
                "Build Subtitle",
                "Choose how the basin begins to heal.",
                11,
                TextAnchor.MiddleLeft,
                new Vector2(16f, -39f),
                new Vector2(258f, 18f),
                ParkUiTheme.MutedInk);
            ui.Button(
                Root,
                "Close Build Drawer",
                "×",
                new Vector2(32f, 30f),
                new Vector2(-14f, -13f),
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                () => close(),
                ParkUiButtonTone.Neutral,
                16);

            for (int categoryIndex = 0;
                 categoryIndex < Categories.Length;
                 categoryIndex++)
            {
                int selectedCategory = categoryIndex;
                _categoryButtons[categoryIndex] = ui.Button(
                    Root,
                    $"Build Category Tab {categoryIndex}",
                    CategoryNames[categoryIndex],
                    new Vector2(52f, 30f),
                    new Vector2(16f + categoryIndex * 57f, -65f),
                    new Vector2(0f, 1f),
                    new Vector2(0f, 1f),
                    () => ShowCategory(selectedCategory),
                    ParkUiButtonTone.Neutral,
                    8);

                RectTransform page = ui.Panel(
                    Root,
                    $"Build Category {categoryIndex}",
                    new Vector2(0f, 1f),
                    new Vector2(0f, 1f),
                    new Vector2(0f, 1f),
                    new Vector2(288f, 326f),
                    new Vector2(16f, -108f),
                    Color.clear,
                    rounded: false,
                    addBorder: false);
                page.GetComponent<Image>().raycastTarget = false;
                _categoryPages[categoryIndex] = page;

                BuildKind[] kinds = Categories[categoryIndex];
                for (int kindIndex = 0; kindIndex < kinds.Length; kindIndex++)
                {
                    BuildKind kind = kinds[kindIndex];
                    Button button = ui.Button(
                        page,
                        $"{kind} Button",
                        string.Empty,
                        new Vector2(288f, 75f),
                        new Vector2(0f, -kindIndex * 82f),
                        new Vector2(0f, 1f),
                        new Vector2(0f, 1f),
                        () => selectBuild(kind),
                        ParkUiButtonTone.Neutral,
                        10);
                    Transform defaultLabel = button.transform.Find("Label");
                    if (defaultLabel != null)
                    {
                        defaultLabel.gameObject.SetActive(false);
                    }

                    RectTransform icon = ui.Panel(
                        button.transform,
                        $"{kind} Icon",
                        new Vector2(0f, 1f),
                        new Vector2(0f, 1f),
                        new Vector2(0f, 1f),
                        new Vector2(44f, 44f),
                        new Vector2(12f, -14f),
                        ParkUiTheme.WithAlpha(
                            CategoryColors[categoryIndex],
                            0.2f),
                        rounded: true,
                        addBorder: false);
                    Text iconText = ui.Text(
                        icon,
                        $"{kind} Icon Label",
                        BuildMonogram(kind),
                        13,
                        TextAnchor.MiddleCenter,
                        Vector2.zero,
                        new Vector2(44f, 44f),
                        CategoryColors[categoryIndex],
                        FontStyle.Bold);
                    Stretch(iconText.rectTransform, 0f);

                    Text nameText = ui.Text(
                        button.transform as RectTransform,
                        $"{kind} Name",
                        ParkTuning.DisplayName(kind),
                        14,
                        TextAnchor.MiddleLeft,
                        new Vector2(66f, -7f),
                        new Vector2(208f, 20f),
                        ParkUiTheme.Ink,
                        FontStyle.Bold);
                    Text purposeText = ui.Text(
                        button.transform as RectTransform,
                        $"{kind} Purpose",
                        BuildPurpose(kind),
                        9,
                        TextAnchor.UpperLeft,
                        new Vector2(66f, -27f),
                        new Vector2(208f, 27f),
                        ParkUiTheme.MutedInk);
                    Text costText = ui.Text(
                        button.transform as RectTransform,
                        $"{kind} Cost",
                        BuildCost(kind),
                        9,
                        TextAnchor.MiddleLeft,
                        new Vector2(66f, -53f),
                        new Vector2(126f, 16f),
                        ParkUiTheme.Ink,
                        FontStyle.Bold);
                    Text statusText = ui.Text(
                        button.transform as RectTransform,
                        $"{kind} Status",
                        BuildTag(kind),
                        8,
                        TextAnchor.MiddleRight,
                        new Vector2(190f, -53f),
                        new Vector2(84f, 16f),
                        CategoryColors[categoryIndex],
                        FontStyle.Bold);

                    buttons.Add(kind, button);
                    _cards.Add(
                        kind,
                        new BuildCard(
                            button,
                            nameText,
                            purposeText,
                            costText,
                            statusText,
                            BuildTag(kind)));
                }
            }

            ui.Text(
                Root,
                "Build Tools Header",
                "SITE TOOLS",
                10,
                TextAnchor.MiddleLeft,
                new Vector2(16f, -449f),
                new Vector2(280f, 18f),
                ParkUiTheme.MutedInk,
                FontStyle.Bold);
            DemolishButton = ui.Button(
                Root,
                "Demolish Button",
                "REMOVE",
                new Vector2(137f, 34f),
                new Vector2(16f, -471f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                () => selectDemolish(),
                ParkUiButtonTone.Neutral,
                10);
            RepairButton = ui.Button(
                Root,
                "Repair Button",
                "REPAIR",
                new Vector2(137f, 34f),
                new Vector2(167f, -471f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                () => selectRepair(),
                ParkUiButtonTone.Neutral,
                10);
            ui.Text(
                Root,
                "Build Guidance",
                "Pick a card, then choose a clear patch of ground. " +
                "Right-click returns you here.",
                10,
                TextAnchor.UpperLeft,
                new Vector2(16f, -520f),
                new Vector2(288f, 44f),
                ParkUiTheme.MutedInk);

            ShowCategory(0);
            Root.gameObject.SetActive(false);
        }

        public RectTransform Root { get; }
        public Button DemolishButton { get; }
        public Button RepairButton { get; }
        public bool IsVisible => Root.gameObject.activeSelf;

        public void SetVisible(bool visible)
        {
            Root.gameObject.SetActive(visible);
            if (visible)
            {
                Root.SetAsLastSibling();
            }
        }

        public void SetBuildState(
            BuildKind kind,
            bool unlocked,
            bool hasCash,
            bool hasScrap,
            bool selected)
        {
            if (_cards.TryGetValue(kind, out BuildCard card))
            {
                card.Bind(unlocked, hasCash, hasScrap, selected);
            }
        }

        public void Reveal(BuildKind kind)
        {
            for (int categoryIndex = 0;
                 categoryIndex < Categories.Length;
                 categoryIndex++)
            {
                if (Array.IndexOf(Categories[categoryIndex], kind) >= 0)
                {
                    ShowCategory(categoryIndex);
                    return;
                }
            }
        }

        private void ShowCategory(int categoryIndex)
        {
            _activeCategory = Mathf.Clamp(
                categoryIndex,
                0,
                _categoryPages.Length - 1);
            for (int i = 0; i < _categoryPages.Length; i++)
            {
                _categoryPages[i].gameObject.SetActive(i == _activeCategory);
                ParkUiFactory.SetButtonSelected(
                    _categoryButtons[i],
                    i == _activeCategory);
            }
        }

        private static void Stretch(RectTransform rect, float inset)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = new Vector2(inset, inset);
            rect.offsetMax = new Vector2(-inset, -inset);
            rect.anchoredPosition = Vector2.zero;
        }

        private static string BuildCost(BuildKind kind)
        {
            int salvage = ParkTuning.ScrapCost(kind);
            return salvage > 0
                ? $"${ParkTuning.Cost(kind)}  |  {salvage} SALVAGE"
                : $"${ParkTuning.Cost(kind)}";
        }

        private static string BuildTag(BuildKind kind)
        {
            switch (kind)
            {
                case BuildKind.Pipe:
                    return "STEAM LINE";
                case BuildKind.ManualVent:
                    return "SAFETY";
                case BuildKind.PowerHub:
                    return "+4 POWER";
                case BuildKind.SiphonTank:
                    return "PRESSURE";
                case BuildKind.ParkRoad:
                    return "TRAFFIC";
                case BuildKind.RangerTrail:
                    return "ON FOOT";
                case BuildKind.ViewingPlatform:
                    return "WILDLIFE";
                case BuildKind.Beacon:
                    return "TRAILS";
                case BuildKind.VisitorCenter:
                    return "WELCOME";
                case BuildKind.RestShelter:
                    return "GUEST CARE";
                case BuildKind.BisonWhistle:
                    return "BISON";
                case BuildKind.FoxFlute:
                    return "RED FOX";
                case BuildKind.BloomVent:
                    return "HABITAT";
                case BuildKind.RangerStation:
                    return "AUTOMATION";
                default:
                    return "LANDMARK";
            }
        }

        private static string BuildMonogram(BuildKind kind)
        {
            switch (kind)
            {
                case BuildKind.Pipe:
                    return "ST";
                case BuildKind.ManualVent:
                    return "RV";
                case BuildKind.PowerHub:
                    return "GH";
                case BuildKind.SiphonTank:
                    return "SR";
                case BuildKind.ParkRoad:
                    return "RD";
                case BuildKind.RangerTrail:
                    return "TR";
                case BuildKind.ViewingPlatform:
                    return "SO";
                case BuildKind.Beacon:
                    return "TM";
                case BuildKind.VisitorCenter:
                    return "WL";
                case BuildKind.RestShelter:
                    return "TS";
                case BuildKind.BisonWhistle:
                    return "BC";
                case BuildKind.FoxFlute:
                    return "FW";
                case BuildKind.BloomVent:
                    return "BV";
                case BuildKind.RangerStation:
                    return "RO";
                default:
                    return "PA";
            }
        }

        private static string BuildPurpose(BuildKind kind)
        {
            switch (kind)
            {
                case BuildKind.Pipe:
                    return "Carries living steam between geysers and park works.";
                case BuildKind.ManualVent:
                    return "Lets a hot line breathe before the ground turns dangerous.";
                case BuildKind.PowerHub:
                    return "Turns connected steam into dependable park power.";
                case BuildKind.SiphonTank:
                    return "Holds excess pressure as the basin cools.";
                case BuildKind.ParkRoad:
                    return "Carries more visitors into the park at the cost of roadside pollution.";
                case BuildKind.RangerTrail:
                    return "Guides walkers into wild ground with a lighter, slower footprint.";
                case BuildKind.ViewingPlatform:
                    return "Gives guests a respectful window onto wildlife.";
                case BuildKind.Beacon:
                    return "Coaxes visitors along a calmer, safer trail.";
                case BuildKind.VisitorCenter:
                    return "Welcomes new arrivals and widens the park's reach.";
                case BuildKind.RestShelter:
                    return "Offers tired visitors a quiet place to recover.";
                case BuildKind.BisonWhistle:
                    return "Carries a low call across open bison country.";
                case BuildKind.FoxFlute:
                    return "Sends a softer note into restored fox habitat.";
                case BuildKind.BloomVent:
                    return "Warms the soil until native habitat takes hold.";
                case BuildKind.RangerStation:
                    return "Keeps powered safety work moving without a ranger nearby.";
                default:
                    return "Crowns a fully restored geothermal landscape.";
            }
        }

        private sealed class BuildCard
        {
            private readonly Text _name;
            private readonly Text _purpose;
            private readonly Text _cost;
            private readonly Text _status;
            private readonly string _tag;

            public BuildCard(
                Button button,
                Text name,
                Text purpose,
                Text cost,
                Text status,
                string tag)
            {
                Button = button;
                _name = name;
                _purpose = purpose;
                _cost = cost;
                _status = status;
                _tag = tag;
            }

            public Button Button { get; }

            public void Bind(
                bool unlocked,
                bool hasCash,
                bool hasScrap,
                bool selected)
            {
                Button.interactable = unlocked && hasCash && hasScrap;
                Image surface = Button.GetComponent<Image>();
                surface.color = selected
                    ? ParkUiTheme.LeafSoft
                    : ParkUiTheme.PanelRaised;

                _name.color = unlocked
                    ? ParkUiTheme.Ink
                    : ParkUiTheme.MutedInk;
                _purpose.color = unlocked
                    ? ParkUiTheme.MutedInk
                    : ParkUiTheme.WithAlpha(ParkUiTheme.MutedInk, 0.7f);
                _cost.color = unlocked
                    ? ParkUiTheme.Ink
                    : ParkUiTheme.MutedInk;

                if (selected)
                {
                    _status.text = "PLACING";
                    _status.color = ParkUiTheme.Leaf;
                }
                else if (!unlocked)
                {
                    _status.text = "LOCKED";
                    _status.color = ParkUiTheme.MutedInk;
                }
                else if (!hasCash || !hasScrap)
                {
                    _status.text = !hasCash && !hasScrap
                        ? "NEEDS MORE"
                        : !hasCash
                            ? "NEEDS FUNDS"
                            : "NEEDS SALVAGE";
                    _status.color = ParkUiTheme.Critical;
                }
                else
                {
                    _status.text = _tag;
                    _status.color = ParkUiTheme.Leaf;
                }
            }
        }
    }

    internal sealed class PriorityRailView
    {
        public PriorityRailView(
            ParkUiFactory ui,
            Transform parent,
            Action focusTutorial,
            Action openDistricts)
        {
            Root = ui.Panel(
                parent,
                "Priority Rail",
                new Vector2(1f, 0.5f),
                new Vector2(1f, 0.5f),
                new Vector2(1f, 0.5f),
                new Vector2(316f, 648f),
                new Vector2(-20f, 8f),
                Color.clear,
                addShadow: false,
                rounded: false,
                addBorder: false);
            Root.GetComponent<Image>().raycastTarget = false;

            RectTransform operations = ui.Panel(
                Root,
                "Operations Panel",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(284f, 116f),
                new Vector2(16f, 0f),
                ParkUiTheme.Panel,
                addShadow: true);
            ui.AccentStripe(
                operations,
                "Operations Accent",
                ParkUiTheme.Pool);
            RectTransform severityChip = ui.Panel(
                operations,
                "Priority Severity Chip",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(154f, 22f),
                new Vector2(14f, -12f),
                ParkUiTheme.LeafSoft,
                rounded: true,
                addBorder: false);
            SeverityChip = severityChip.GetComponent<Image>();
            SeverityText = ui.Text(
                severityChip,
                "Priority Severity",
                "STABLE",
                9,
                TextAnchor.MiddleCenter,
                Vector2.zero,
                new Vector2(154f, 22f),
                ParkUiTheme.Leaf,
                FontStyle.Bold);
            Stretch(SeverityText.rectTransform, 6f);
            OperationsText = ui.Text(
                operations,
                "Operation Status",
                string.Empty,
                12,
                TextAnchor.UpperLeft,
                new Vector2(14f, -42f),
                new Vector2(256f, 40f),
                ParkUiTheme.Ink,
                FontStyle.Normal);
            StewardshipButton = ui.Button(
                operations,
                "Stewardship Board Button",
                "OPEN PARK MAP [M]",
                new Vector2(256f, 28f),
                new Vector2(14f, 8f),
                Vector2.zero,
                Vector2.zero,
                () => openDistricts(),
                ParkUiButtonTone.Neutral,
                10);

            ObjectivePanel = ui.Panel(
                Root,
                "Objective Panel",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(284f, 326f),
                new Vector2(16f, -128f),
                ParkUiTheme.Panel,
                addShadow: true);
            ui.AccentStripe(
                ObjectivePanel,
                "Objective Accent",
                ParkUiTheme.Geyser);
            TutorialHeaderText = ui.Text(
                ObjectivePanel,
                "Objective Header",
                "RESTORATION COACH",
                10,
                TextAnchor.MiddleLeft,
                new Vector2(16f, -12f),
                new Vector2(252f, 20f),
                ParkUiTheme.Geyser,
                FontStyle.Bold);
            ObjectiveText = ui.Text(
                ObjectivePanel,
                "Objective",
                string.Empty,
                19,
                TextAnchor.UpperLeft,
                new Vector2(16f, -40f),
                new Vector2(252f, 54f),
                ParkUiTheme.Ink,
                FontStyle.Bold);
            HintText = ui.Text(
                ObjectivePanel,
                "Objective Hint",
                string.Empty,
                12,
                TextAnchor.UpperLeft,
                new Vector2(16f, -98f),
                new Vector2(252f, 132f),
                ParkUiTheme.MutedInk);
            TutorialProgressText = ui.Text(
                ObjectivePanel,
                "Objective Progress",
                string.Empty,
                11,
                TextAnchor.UpperLeft,
                new Vector2(16f, -235f),
                new Vector2(252f, 40f),
                ParkUiTheme.Leaf,
                FontStyle.Bold);
            TutorialActionButton = ui.Button(
                ObjectivePanel,
                "Tutorial Focus Button",
                "FOCUS NEXT ACTION",
                new Vector2(252f, 36f),
                new Vector2(16f, 12f),
                Vector2.zero,
                Vector2.zero,
                () => focusTutorial(),
                ParkUiButtonTone.Primary,
                11);

            EventPanel = ui.Panel(
                Root,
                "Event Summary",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(284f, 82f),
                new Vector2(16f, -466f),
                ParkUiTheme.Panel,
                addShadow: true);
            ui.AccentStripe(
                EventPanel,
                "Field Log Accent",
                ParkUiTheme.Leaf);
            ui.Text(
                EventPanel,
                "Event Header",
                "FIELD LOG",
                9,
                TextAnchor.MiddleLeft,
                new Vector2(14f, -8f),
                new Vector2(256f, 18f),
                ParkUiTheme.MutedInk,
                FontStyle.Bold);
            EventText = ui.Text(
                EventPanel,
                "Event Rail",
                string.Empty,
                10,
                TextAnchor.UpperLeft,
                new Vector2(14f, -28f),
                new Vector2(256f, 44f),
                ParkUiTheme.Ink);
        }

        public RectTransform Root { get; }
        public RectTransform ObjectivePanel { get; }
        public RectTransform EventPanel { get; }
        public Image SeverityChip { get; }
        public Text SeverityText { get; }
        public Text OperationsText { get; }
        public Button StewardshipButton { get; }
        public Text TutorialHeaderText { get; }
        public Text ObjectiveText { get; }
        public Text HintText { get; }
        public Text TutorialProgressText { get; }
        public Button TutorialActionButton { get; }
        public Text EventText { get; }

        public void SetCompact(bool compact)
        {
            Root.sizeDelta = compact
                ? new Vector2(316f, 116f)
                : new Vector2(316f, 648f);
            Root.anchoredPosition = compact
                ? new Vector2(-20f, 280f)
                : new Vector2(-20f, 8f);
            ObjectivePanel.gameObject.SetActive(!compact);
            EventPanel.gameObject.SetActive(!compact);
        }

        private static void Stretch(RectTransform rect, float horizontalInset)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = new Vector2(horizontalInset, 0f);
            rect.offsetMax = new Vector2(-horizontalInset, 0f);
            rect.anchoredPosition = Vector2.zero;
        }
    }

    internal sealed class ContextStripView
    {
        public ContextStripView(ParkUiFactory ui, Transform parent)
        {
            Root = ui.Panel(
                parent,
                "Tool Help",
                new Vector2(0f, 0f),
                new Vector2(1f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0f, 48f),
                Vector2.zero,
                ParkUiTheme.Panel,
                addShadow: true,
                rounded: false,
                addBorder: false);
            ui.Panel(
                Root,
                "Context Divider",
                new Vector2(0f, 1f),
                new Vector2(1f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, 1f),
                Vector2.zero,
                ParkUiTheme.Border,
                rounded: false,
                addBorder: false);
            RectTransform modeChip = ui.Panel(
                Root,
                "Context Mode Chip",
                new Vector2(0f, 0.5f),
                new Vector2(0f, 0.5f),
                new Vector2(0f, 0.5f),
                new Vector2(96f, 24f),
                new Vector2(18f, 0f),
                ParkUiTheme.LeafSoft,
                rounded: true,
                addBorder: false);
            ModeText = ui.Text(
                modeChip,
                "Context Label",
                "OBSERVE",
                9,
                TextAnchor.MiddleCenter,
                Vector2.zero,
                new Vector2(96f, 24f),
                ParkUiTheme.Leaf,
                FontStyle.Bold);
            Stretch(ModeText.rectTransform);
            ToolText = ui.Text(
                Root,
                "Tool Text",
                string.Empty,
                12,
                TextAnchor.MiddleLeft,
                new Vector2(128f, -8f),
                new Vector2(850f, 32f),
                ParkUiTheme.Ink);
            Text controls = ui.Text(
                Root,
                "Context Controls",
                "B  BUILD     M  MANAGE     H  GUIDE",
                10,
                TextAnchor.MiddleRight,
                new Vector2(-18f, -8f),
                new Vector2(360f, 32f),
                ParkUiTheme.MutedInk,
                FontStyle.Bold);
            RectTransform controlsRect = controls.rectTransform;
            controlsRect.anchorMin = new Vector2(1f, 1f);
            controlsRect.anchorMax = new Vector2(1f, 1f);
            controlsRect.pivot = new Vector2(1f, 1f);
        }

        public RectTransform Root { get; }
        public Text ModeText { get; }
        public Text ToolText { get; }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = new Vector2(6f, 0f);
            rect.offsetMax = new Vector2(-6f, 0f);
            rect.anchoredPosition = Vector2.zero;
        }
    }

    internal sealed class SystemMenuView
    {
        public SystemMenuView(
            ParkUiFactory ui,
            Transform parent,
            Action resume,
            Action save,
            Action load,
            Action controls,
            Action restart,
            Action quit)
        {
            Root = ui.Panel(
                parent,
                "System Menu",
                Vector2.zero,
                Vector2.one,
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero,
                ParkUiTheme.ModalScrim);

            RectTransform card = ui.Panel(
                Root,
                "System Menu Card",
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(440f, 590f),
                Vector2.zero,
                ParkUiTheme.Panel,
                addShadow: true);
            ui.Text(
                card,
                "System Menu Eyebrow",
                "GEYSER GARDENS",
                12,
                TextAnchor.MiddleCenter,
                new Vector2(30f, -24f),
                new Vector2(380f, 22f),
                ParkUiTheme.Geyser,
                FontStyle.Bold);
            ui.Text(
                card,
                "System Menu Title",
                "Park Paused",
                ParkUiTheme.DisplaySize,
                TextAnchor.MiddleCenter,
                new Vector2(30f, -50f),
                new Vector2(380f, 48f),
                ParkUiTheme.Ink,
                FontStyle.Bold);
            ui.Text(
                card,
                "System Menu Subtitle",
                "The restoration is waiting for you.",
                ParkUiTheme.BodySize,
                TextAnchor.MiddleCenter,
                new Vector2(30f, -100f),
                new Vector2(380f, 34f),
                ParkUiTheme.MutedInk);

            float y = -155f;
            ResumeButton = AddMenuButton(
                ui,
                card,
                "Resume",
                "RESUME PARK",
                y,
                resume,
                ParkUiButtonTone.Primary);
            y -= 58f;
            Button saveButton =
                AddMenuButton(ui, card, "Save", "SAVE PARK", y, save);
            y -= 58f;
            Button loadButton =
                AddMenuButton(ui, card, "Load", "LOAD PARK", y, load);
            y -= 58f;
            SettingsButton = AddMenuButton(
                ui,
                card,
                "Settings",
                "SETTINGS  -  COMING SOON",
                y,
                () => { });
            SettingsButton.interactable = false;
            y -= 58f;
            Button controlsButton = AddMenuButton(
                ui,
                card,
                "Controls",
                "CONTROLS & GUIDE",
                y,
                controls);
            y -= 58f;
            RestartButton = AddMenuButton(
                ui,
                card,
                "Restart",
                "BEGIN AGAIN",
                y,
                ShowRestartConfirmation,
                ParkUiButtonTone.Attention);
            y -= 58f;
            Button quitButton = AddMenuButton(
                ui,
                card,
                "Quit",
                "QUIT TO DESKTOP",
                y,
                quit,
                ParkUiButtonTone.Danger);
            ConfigureMenuNavigation(
                new[]
                {
                    ResumeButton,
                    saveButton,
                    loadButton,
                    controlsButton,
                    RestartButton,
                    quitButton
                });

            RestartConfirmation = ui.Panel(
                Root,
                "Restart Confirmation",
                Vector2.zero,
                Vector2.one,
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero,
                ParkUiTheme.ModalScrim);
            RectTransform confirmationCard = ui.Panel(
                RestartConfirmation,
                "Restart Confirmation Card",
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(440f, 260f),
                Vector2.zero,
                ParkUiTheme.Panel,
                addShadow: true);
            ui.Text(
                confirmationCard,
                "Restart Confirmation Title",
                "Restart Bison Basin?",
                ParkUiTheme.TitleSize,
                TextAnchor.MiddleCenter,
                new Vector2(30f, -28f),
                new Vector2(380f, 40f),
                ParkUiTheme.Ink,
                FontStyle.Bold);
            ui.Text(
                confirmationCard,
                "Restart Confirmation Message",
                "This returns Bison Basin to the moment you first arrived. " +
                "Save first if you want to keep this restoration.",
                ParkUiTheme.BodySize,
                TextAnchor.MiddleCenter,
                new Vector2(40f, -78f),
                new Vector2(360f, 82f),
                ParkUiTheme.MutedInk);
            CancelRestartButton = ui.Button(
                confirmationCard,
                "Cancel Restart",
                "CANCEL",
                new Vector2(180f, 44f),
                new Vector2(30f, 28f),
                Vector2.zero,
                Vector2.zero,
                HideRestartConfirmation,
                ParkUiButtonTone.Neutral,
                14);
            ConfirmRestartButton = ui.Button(
                confirmationCard,
                "Confirm Restart",
                "RESTART",
                new Vector2(180f, 44f),
                new Vector2(230f, 28f),
                Vector2.zero,
                Vector2.zero,
                () => restart(),
                ParkUiButtonTone.Danger,
                14);
            ConfigureConfirmationNavigation(
                CancelRestartButton,
                ConfirmRestartButton);
            RestartConfirmation.gameObject.SetActive(false);
            Root.gameObject.SetActive(false);
        }

        public RectTransform Root { get; }
        public RectTransform RestartConfirmation { get; }
        public Button ResumeButton { get; }
        public Button RestartButton { get; }
        public Button CancelRestartButton { get; }
        public Button ConfirmRestartButton { get; }
        public Button SettingsButton { get; }
        public bool IsVisible => Root.gameObject.activeSelf;
        public bool IsRestartConfirmationVisible =>
            RestartConfirmation.gameObject.activeSelf;

        public void SetVisible(bool visible)
        {
            RestartConfirmation.gameObject.SetActive(false);
            Root.gameObject.SetActive(visible);
            if (visible)
            {
                Root.SetAsLastSibling();
                ResumeButton.Select();
            }
        }

        public void HideRestartConfirmation()
        {
            RestartConfirmation.gameObject.SetActive(false);
            if (Root.gameObject.activeSelf)
            {
                RestartButton.Select();
            }
        }

        private void ShowRestartConfirmation()
        {
            RestartConfirmation.gameObject.SetActive(true);
            RestartConfirmation.SetAsLastSibling();
            CancelRestartButton.Select();
        }

        private static void ConfigureMenuNavigation(Button[] buttons)
        {
            for (int i = 0; i < buttons.Length; i++)
            {
                Button button = buttons[i];
                Navigation navigation = new Navigation
                {
                    mode = Navigation.Mode.Explicit,
                    selectOnUp = buttons[(i - 1 + buttons.Length) % buttons.Length],
                    selectOnDown = buttons[(i + 1) % buttons.Length],
                    selectOnLeft = button,
                    selectOnRight = button
                };
                button.navigation = navigation;
            }
        }

        private static void ConfigureConfirmationNavigation(
            Button cancel,
            Button confirm)
        {
            Navigation cancelNavigation = new Navigation
            {
                mode = Navigation.Mode.Explicit,
                selectOnUp = cancel,
                selectOnDown = cancel,
                selectOnLeft = confirm,
                selectOnRight = confirm
            };
            cancel.navigation = cancelNavigation;

            Navigation confirmNavigation = new Navigation
            {
                mode = Navigation.Mode.Explicit,
                selectOnUp = confirm,
                selectOnDown = confirm,
                selectOnLeft = cancel,
                selectOnRight = cancel
            };
            confirm.navigation = confirmNavigation;
        }

        private static Button AddMenuButton(
            ParkUiFactory ui,
            RectTransform card,
            string name,
            string label,
            float y,
            Action onClick,
            ParkUiButtonTone tone = ParkUiButtonTone.Neutral)
        {
            return ui.Button(
                card,
                name,
                label,
                new Vector2(340f, 44f),
                new Vector2(50f, y),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                () => onClick(),
                tone,
                14);
        }
    }
}

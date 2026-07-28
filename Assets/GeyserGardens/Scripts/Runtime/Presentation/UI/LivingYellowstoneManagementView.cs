using System;
using System.Collections.Generic;
using GeyserGardens.Core;
using UnityEngine;
using UnityEngine.UI;

namespace GeyserGardens.Presentation.UI
{
    internal sealed class LivingYellowstoneManagementView
    {
        private sealed class SiteButton
        {
            public YellowstoneExpansionDirection Direction;
            public YellowstoneRegionalApproach RegionalApproach;
            public YellowstoneHexCoordinate Coordinate;
            public int PathIndex;
            public Button Button;
        }

        private readonly List<SiteButton> _siteButtons =
            new List<SiteButton>();
        private readonly Dictionary<YellowstoneSiteWorkKind, Button>
            _workButtons =
                new Dictionary<YellowstoneSiteWorkKind, Button>();
        private readonly Dictionary<YellowstoneCorridorAccess, Button>
            _accessButtons =
                new Dictionary<YellowstoneCorridorAccess, Button>();
        private readonly RectTransform _choicePanel;
        private readonly RectTransform _rangePanel;
        private readonly Button _northButton;
        private readonly Button _southButton;
        private readonly Text _rangeSummary;
        private readonly Text _siteDetail;
        private readonly Text _crewSummary;
        private readonly Text _wildlifeSummary;
        private readonly RectTransform _regionalPanel;
        private readonly Text _regionalSummary;
        private readonly Button _openingSitesTab;
        private readonly Button _regionalSitesTab;
        private readonly Button _surveyButton;
        private readonly Button _scenicRimButton;
        private readonly Button _quietPassageButton;
        private readonly RectTransform _openPlanningPanel;
        private readonly Text _openLandReading;
        private readonly Text _openNetworkReading;
        private readonly Button _roadButton;
        private readonly Button _trailButton;
        private YellowstoneExpansionDirection _selectedDirection =
            YellowstoneExpansionDirection.NorthWildlifeCorridor;
        private YellowstoneHexCoordinate _selectedCoordinate =
            new YellowstoneHexCoordinate(0, 1);
        private LivingYellowstoneSnapshot _snapshot;
        private bool _showRegionalSites;

        public LivingYellowstoneManagementView(
            ParkUiFactory ui,
            Transform parent,
            Action close,
            Action<YellowstoneExpansionDirection> commit,
            Action<YellowstoneHexCoordinate, YellowstoneSiteWorkKind>
                startWork,
            Action<YellowstoneCorridorAccess> setAccess,
            Action surveyCanyonCountry,
            Action<YellowstoneRegionalApproach> commitRegionalApproach,
            Action<BuildKind> selectBuild)
        {
            Root = ui.Panel(
                parent,
                "Living Yellowstone",
                Vector2.zero,
                Vector2.one,
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero,
                ParkUiTheme.ModalScrim);

            RectTransform card = ui.Panel(
                Root,
                "Living Yellowstone Card",
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(1180f, 700f),
                Vector2.zero,
                ParkUiTheme.Panel,
                addShadow: true);
            ui.AccentStripe(
                card,
                "Living Yellowstone Leaf Stripe",
                ParkUiTheme.Leaf,
                7f);
            ui.Text(
                card,
                "Living Yellowstone Title",
                "LIVING YELLOWSTONE",
                ParkUiTheme.DisplaySize,
                TextAnchor.MiddleLeft,
                new Vector2(28f, -18f),
                new Vector2(600f, 42f),
                ParkUiTheme.Ink,
                FontStyle.Bold);
            ui.Text(
                card,
                "Living Yellowstone Subtitle",
                "Read the land, choose which geysers to wake, and decide where people may enter without loving the park to death.",
                ParkUiTheme.BodySize,
                TextAnchor.MiddleLeft,
                new Vector2(30f, -60f),
                new Vector2(930f, 42f),
                ParkUiTheme.MutedInk);
            ui.Button(
                card,
                "Close Living Yellowstone",
                "CLOSE [M]",
                new Vector2(138f, 38f),
                new Vector2(-24f, -24f),
                Vector2.one,
                Vector2.one,
                () => close(),
                ParkUiButtonTone.Neutral,
                13);

            _choicePanel = ui.Panel(
                card,
                "Choose the First Open Range",
                new Vector2(0f, 0f),
                new Vector2(1f, 1f),
                new Vector2(0.5f, 0.5f),
                new Vector2(-56f, -126f),
                new Vector2(0f, -42f),
                ParkUiTheme.Panel,
                addBorder: false);
            ui.Text(
                _choicePanel,
                "Range Choice Heading",
                "WHERE SHOULD THE LIVING PARK GROW FIRST?",
                ParkUiTheme.TitleSize,
                TextAnchor.MiddleCenter,
                new Vector2(190f, -18f),
                new Vector2(740f, 34f),
                ParkUiTheme.Ink,
                FontStyle.Bold);
            BuildDirectionCard(
                ui,
                _choicePanel,
                YellowstoneExpansionDirection.NorthWildlifeCorridor,
                "NORTH WILDLIFE CORRIDOR",
                "Aspen, cover, and quiet crossings",
                "A gentler $55 beginning. Shelter and low disturbance favor elk and foxes, but water is harder won.",
                "OPPORTUNITY  Quiet habitat\nBURDEN  Drier ground\nPACE  Lower opening cost",
                new Vector2(18f, -70f),
                commit,
                out _northButton);
            BuildDirectionCard(
                ui,
                _choicePanel,
                YellowstoneExpansionDirection.SouthWetlandRoute,
                "SOUTH WETLAND ROUTE",
                "Willow flats and lake-edge water",
                "A richer $70 visitor route. Water draws birds and grazing herds, while soft ground wears quickly under crowds.",
                "OPPORTUNITY  Water & views\nBURDEN  Fragile wetlands\nPACE  Higher returns, more care",
                new Vector2(574f, -70f),
                commit,
                out _southButton);

            _rangePanel = ui.Panel(
                card,
                "Open Range Stewardship",
                new Vector2(0f, 0f),
                new Vector2(1f, 1f),
                new Vector2(0.5f, 0.5f),
                new Vector2(-56f, -126f),
                new Vector2(0f, -42f),
                ParkUiTheme.Panel,
                addBorder: false);
            _rangeSummary = ui.Text(
                _rangePanel,
                "Open Range Summary",
                string.Empty,
                14,
                TextAnchor.MiddleLeft,
                new Vector2(16f, -8f),
                new Vector2(1088f, 48f),
                ParkUiTheme.Ink,
                FontStyle.Bold);

            RectTransform sites = ui.Panel(
                _rangePanel,
                "Range Sites",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(290f, 510f),
                new Vector2(16f, -66f),
                ParkUiTheme.PanelMuted);
            ui.Text(
                sites,
                "Range Sites Heading",
                "RESTORATION GROUND",
                13,
                TextAnchor.MiddleLeft,
                new Vector2(14f, -10f),
                new Vector2(250f, 22f),
                ParkUiTheme.MutedInk,
                FontStyle.Bold);
            _openingSitesTab = ui.Button(
                sites,
                "Opening Range Sites Tab",
                "BUFFALO PLAINS",
                new Vector2(124f, 32f),
                new Vector2(14f, -38f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                () =>
                {
                    _showRegionalSites = false;
                    SelectFirstVisibleSite();
                },
                ParkUiButtonTone.Neutral,
                10);
            _regionalSitesTab = ui.Button(
                sites,
                "Canyon Country Sites Tab",
                "CANYON",
                new Vector2(124f, 32f),
                new Vector2(152f, -38f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                () =>
                {
                    _showRegionalSites = true;
                    SelectFirstVisibleSite();
                },
                ParkUiButtonTone.Neutral,
                10);
            BuildSiteButtons(
                ui,
                sites,
                YellowstoneExpansionDirection.NorthWildlifeCorridor);
            BuildSiteButtons(
                ui,
                sites,
                YellowstoneExpansionDirection.SouthWetlandRoute);
            BuildRegionalSiteButtons(
                ui,
                sites,
                YellowstoneRegionalApproach.ScenicRim);
            BuildRegionalSiteButtons(
                ui,
                sites,
                YellowstoneRegionalApproach.QuietPassage);

            RectTransform detail = ui.Panel(
                _rangePanel,
                "Selected Range Site",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(500f, 510f),
                new Vector2(320f, -66f),
                ParkUiTheme.PanelRaised);
            _siteDetail = ui.Text(
                detail,
                "Selected Site Reading",
                string.Empty,
                14,
                TextAnchor.UpperLeft,
                new Vector2(18f, -14f),
                new Vector2(462f, 205f),
                ParkUiTheme.Ink);
            ui.Text(
                detail,
                "Field Work Heading",
                "RANGER FIELD WORK",
                13,
                TextAnchor.MiddleLeft,
                new Vector2(18f, -225f),
                new Vector2(300f, 22f),
                ParkUiTheme.MutedInk,
                FontStyle.Bold);

            YellowstoneSiteWorkKind[] workKinds =
            {
                YellowstoneSiteWorkKind.RestoreLand,
                YellowstoneSiteWorkKind.LayRangerTrail,
                YellowstoneSiteWorkKind.BuildFieldStation,
                YellowstoneSiteWorkKind.BuildQuietShelter,
                YellowstoneSiteWorkKind.RepairSite
            };
            for (int i = 0; i < workKinds.Length; i++)
            {
                YellowstoneSiteWorkKind work = workKinds[i];
                ParkResourceCost cost =
                    LivingYellowstoneSystem.WorkCost(work);
                Button button = ui.Button(
                    detail,
                    $"{work} Living Yellowstone Work",
                    $"{LivingYellowstoneSystem.WorkDisplayName(work).ToUpperInvariant()}\n${cost.Cash}",
                    new Vector2(i == 4 ? 224f : 224f, 56f),
                    new Vector2(
                        18f + (i % 2) * 238f,
                        -258f - (i / 2) * 66f),
                    new Vector2(0f, 1f),
                    new Vector2(0f, 1f),
                    () => startWork(_selectedCoordinate, work),
                    i == 0
                        ? ParkUiButtonTone.Primary
                        : ParkUiButtonTone.Neutral,
                    11);
                _workButtons.Add(work, button);
            }

            _crewSummary = ui.Text(
                detail,
                "Open Range Crew Summary",
                string.Empty,
                12,
                TextAnchor.MiddleLeft,
                new Vector2(18f, -462f),
                new Vector2(462f, 32f),
                ParkUiTheme.MutedInk,
                FontStyle.Bold);

            RectTransform living = ui.Panel(
                _rangePanel,
                "Wildlife and Access",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(286f, 510f),
                new Vector2(834f, -66f),
                ParkUiTheme.PoolSoft);
            ui.Text(
                living,
                "Visitor Plan Heading",
                "HOW PEOPLE ENTER",
                13,
                TextAnchor.MiddleLeft,
                new Vector2(14f, -12f),
                new Vector2(250f, 22f),
                ParkUiTheme.PoolText,
                FontStyle.Bold);
            YellowstoneCorridorAccess[] accessPlans =
            {
                YellowstoneCorridorAccess.Protected,
                YellowstoneCorridorAccess.RangerGuided,
                YellowstoneCorridorAccess.OpenTrail
            };
            for (int i = 0; i < accessPlans.Length; i++)
            {
                YellowstoneCorridorAccess access = accessPlans[i];
                Button button = ui.Button(
                    living,
                    $"{access} Open Range Access",
                    LivingYellowstoneSystem
                        .AccessDisplayName(access)
                        .ToUpperInvariant(),
                    new Vector2(258f, 38f),
                    new Vector2(14f, -44f - i * 46f),
                    new Vector2(0f, 1f),
                    new Vector2(0f, 1f),
                    () => setAccess(access),
                    ParkUiButtonTone.Neutral,
                    12);
                _accessButtons.Add(access, button);
            }

            _regionalPanel = ui.Panel(
                living,
                "Beyond Hayden Actions",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(258f, 168f),
                new Vector2(14f, -184f),
                ParkUiTheme.LeafSoft,
                addBorder: true);
            ui.Text(
                _regionalPanel,
                "Beyond Hayden Heading",
                "BEYOND HAYDEN",
                12,
                TextAnchor.MiddleLeft,
                new Vector2(12f, -8f),
                new Vector2(232f, 20f),
                ParkUiTheme.Leaf,
                FontStyle.Bold);
            _regionalSummary = ui.Text(
                _regionalPanel,
                "Beyond Hayden Summary",
                string.Empty,
                11,
                TextAnchor.UpperLeft,
                new Vector2(12f, -30f),
                new Vector2(232f, 48f),
                ParkUiTheme.Ink);
            ParkResourceCost surveyCost =
                ConnectedRegionCatalog.SurveyCost;
            _surveyButton = ui.Button(
                _regionalPanel,
                "Survey Canyon Country",
                $"SURVEY CANYON COUNTRY   ${surveyCost.Cash} + {surveyCost.Sparks} CREDIT",
                new Vector2(232f, 42f),
                new Vector2(12f, -108f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                () => surveyCanyonCountry(),
                ParkUiButtonTone.Primary,
                10);
            ParkResourceCost scenicCost =
                ConnectedRegionCatalog.ApproachCost(
                    YellowstoneRegionalApproach.ScenicRim);
            _scenicRimButton = ui.Button(
                _regionalPanel,
                "Choose Scenic Rim",
                $"SCENIC RIM   ${scenicCost.Cash} + {scenicCost.Sparks} CREDIT",
                new Vector2(232f, 36f),
                new Vector2(12f, -84f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                () => commitRegionalApproach(
                    YellowstoneRegionalApproach.ScenicRim),
                ParkUiButtonTone.Primary,
                10);
            ParkResourceCost quietCost =
                ConnectedRegionCatalog.ApproachCost(
                    YellowstoneRegionalApproach.QuietPassage);
            _quietPassageButton = ui.Button(
                _regionalPanel,
                "Choose Quiet Passage",
                $"QUIET PASSAGE   ${quietCost.Cash} + {quietCost.Sparks} CREDITS",
                new Vector2(232f, 36f),
                new Vector2(12f, -126f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                () => commitRegionalApproach(
                    YellowstoneRegionalApproach.QuietPassage),
                ParkUiButtonTone.Neutral,
                10);

            _wildlifeSummary = ui.Text(
                living,
                "Living Yellowstone Wildlife",
                string.Empty,
                11,
                TextAnchor.UpperLeft,
                new Vector2(14f, -366f),
                new Vector2(258f, 128f),
                ParkUiTheme.Ink);

            _openPlanningPanel = ui.Panel(
                card,
                "Open Park Planning",
                new Vector2(0f, 0f),
                new Vector2(1f, 1f),
                new Vector2(0.5f, 0.5f),
                new Vector2(-56f, -126f),
                new Vector2(0f, -42f),
                ParkUiTheme.Panel,
                addBorder: false);
            ui.Text(
                _openPlanningPanel,
                "Open Park Planning Heading",
                "READ THE LAND. CHOOSE THE WAY IN.",
                ParkUiTheme.TitleSize,
                TextAnchor.MiddleLeft,
                new Vector2(18f, -8f),
                new Vector2(700f, 32f),
                ParkUiTheme.Ink,
                FontStyle.Bold);
            ui.Text(
                _openPlanningPanel,
                "Open Park Planning Instruction",
                "Click any solid land to read its habitat and geothermal promise. Roads and trails grow only from South Gate or the access you have already laid.",
                13,
                TextAnchor.MiddleLeft,
                new Vector2(18f, -42f),
                new Vector2(1080f, 42f),
                ParkUiTheme.MutedInk);

            RectTransform landCard = ui.Panel(
                _openPlanningPanel,
                "Selected Open Land",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(548f, 450f),
                new Vector2(18f, -100f),
                ParkUiTheme.PanelRaised,
                addShadow: true);
            ui.Text(
                landCard,
                "Selected Open Land Heading",
                "FIELD READING",
                12,
                TextAnchor.MiddleLeft,
                new Vector2(18f, -14f),
                new Vector2(300f, 22f),
                ParkUiTheme.Leaf,
                FontStyle.Bold);
            _openLandReading = ui.Text(
                landCard,
                "Selected Open Land Reading",
                string.Empty,
                15,
                TextAnchor.UpperLeft,
                new Vector2(18f, -48f),
                new Vector2(512f, 368f),
                ParkUiTheme.Ink);

            RectTransform accessCard = ui.Panel(
                _openPlanningPanel,
                "Visitor Ways",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(530f, 450f),
                new Vector2(584f, -100f),
                ParkUiTheme.LeafSoft,
                addShadow: true);
            ui.Text(
                accessCard,
                "Visitor Ways Heading",
                "WAYS INTO YELLOWSTONE",
                12,
                TextAnchor.MiddleLeft,
                new Vector2(18f, -14f),
                new Vector2(330f, 22f),
                ParkUiTheme.Leaf,
                FontStyle.Bold);
            _openNetworkReading = ui.Text(
                accessCard,
                "Visitor Ways Reading",
                string.Empty,
                14,
                TextAnchor.UpperLeft,
                new Vector2(18f, -46f),
                new Vector2(494f, 154f),
                ParkUiTheme.Ink);
            _roadButton = ui.Button(
                accessCard,
                "Build Park Road From Planning",
                $"PARK ROAD   ${ParkTuning.Cost(BuildKind.ParkRoad)}\n" +
                "MORE TRAFFIC  •  MORE POLLUTION",
                new Vector2(494f, 76f),
                new Vector2(18f, -222f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                () => selectBuild(BuildKind.ParkRoad),
                ParkUiButtonTone.Primary,
                12);
            _trailButton = ui.Button(
                accessCard,
                "Build Ranger Trail From Planning",
                $"RANGER TRAIL   ${ParkTuning.Cost(BuildKind.RangerTrail)}\n" +
                "GUIDED WALKING  •  LIGHTER FOOTPRINT",
                new Vector2(494f, 76f),
                new Vector2(18f, -312f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                () => selectBuild(BuildKind.RangerTrail),
                ParkUiButtonTone.Neutral,
                12);

            _choicePanel.gameObject.SetActive(true);
            _rangePanel.gameObject.SetActive(false);
            _openPlanningPanel.gameObject.SetActive(false);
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

        public void Select(
            YellowstoneExpansionDirection direction,
            YellowstoneHexCoordinate coordinate)
        {
            if (direction != YellowstoneExpansionDirection.None)
            {
                _selectedDirection = direction;
                _showRegionalSites = false;
            }
            else
            {
                for (int i = 0; i < _siteButtons.Count; i++)
                {
                    if (_siteButtons[i].RegionalApproach !=
                            YellowstoneRegionalApproach.None &&
                        _siteButtons[i].Coordinate.Equals(coordinate))
                    {
                        _showRegionalSites = true;
                        break;
                    }
                }
            }

            _selectedCoordinate = coordinate;
        }

        public void Bind(ParkHudPresentationSnapshot snapshot)
        {
            _snapshot = snapshot.LivingYellowstone;
            bool openPlanning = _snapshot.OpenPlanningEnabled;
            _openPlanningPanel.gameObject.SetActive(openPlanning);
            if (openPlanning)
            {
                _choicePanel.gameObject.SetActive(false);
                _rangePanel.gameObject.SetActive(false);
                BindOpenPlanning(snapshot);
                return;
            }

            bool committed = _snapshot.HasCommitted;
            _choicePanel.gameObject.SetActive(!committed);
            _rangePanel.gameObject.SetActive(committed);
            _northButton.interactable =
                !committed &&
                snapshot.Cash >= LivingYellowstoneSystem
                    .CommitmentCost(
                        YellowstoneExpansionDirection
                            .NorthWildlifeCorridor)
                    .Cash;
            _southButton.interactable =
                !committed &&
                snapshot.Cash >= LivingYellowstoneSystem
                    .CommitmentCost(
                        YellowstoneExpansionDirection.SouthWetlandRoute)
                    .Cash;
            if (!committed)
            {
                ParkUiFactory.SetButtonSelected(
                    _northButton,
                    _selectedDirection ==
                    YellowstoneExpansionDirection.NorthWildlifeCorridor);
                ParkUiFactory.SetButtonSelected(
                    _southButton,
                    _selectedDirection ==
                    YellowstoneExpansionDirection.SouthWetlandRoute);
                return;
            }

            _regionalSitesTab.gameObject.SetActive(
                _snapshot.HasRegionalApproach);
            if (!_snapshot.HasRegionalApproach)
            {
                _showRegionalSites = false;
            }

            _openingSitesTab.interactable = _showRegionalSites;
            _regionalSitesTab.interactable = !_showRegionalSites;
            ParkUiFactory.SetButtonSelected(
                _openingSitesTab,
                !_showRegionalSites);
            ParkUiFactory.SetButtonSelected(
                _regionalSitesTab,
                _showRegionalSites);

            if (!HasVisibleTile(_snapshot, _selectedCoordinate))
            {
                SelectFirstVisibleSite();
            }

            _rangeSummary.text =
                $"{LivingYellowstoneSystem.DirectionDisplayName(_snapshot.Direction).ToUpperInvariant()}   " +
                $"HEALED {_snapshot.RestoredSites}/6   " +
                $"TRAIL {_snapshot.RouteConnectedSites} LANDS   " +
                $"FIELD PLACES {_snapshot.Facilities}   " +
                $"ACTIVE LAND {_snapshot.ManagedSites} / " +
                $"PARK {_snapshot.ParkRegions} REGIONS   " +
                $"POLLUTED LAND {_snapshot.PollutedTiles}   " +
                $"VISITORS +{_snapshot.AdditionalVisitors}   " +
                $"RETURN ${_snapshot.IncomePerCycle}/20s";
            for (int i = 0; i < _siteButtons.Count; i++)
            {
                SiteButton site = _siteButtons[i];
                bool regional =
                    site.RegionalApproach !=
                    YellowstoneRegionalApproach.None;
                bool belongs = regional
                    ? _showRegionalSites &&
                      _snapshot.HasRegionalApproach &&
                      site.RegionalApproach ==
                      _snapshot.RegionalApproach
                    : !_showRegionalSites &&
                      site.Direction == _snapshot.Direction;
                site.Button.gameObject.SetActive(belongs);
                if (!belongs)
                {
                    continue;
                }

                LivingYellowstoneTileSnapshot tile =
                    _snapshot.Tile(site.Coordinate);
                Text label = site.Button.GetComponentInChildren<Text>();
                label.text =
                    $"{(regional ? site.PathIndex - 6 : site.PathIndex)}. " +
                    $"{tile.DisplayName.ToUpperInvariant()}\n" +
                    $"{SiteStateLabel(tile)}   LAND {tile.HabitatHealth:0}%";
                ParkUiFactory.SetButtonSelected(
                    site.Button,
                    site.Coordinate.Equals(_selectedCoordinate));
            }

            LivingYellowstoneTileSnapshot selected =
                _snapshot.Tile(_selectedCoordinate);
            _siteDetail.text =
                $"<size=21><b>{selected.DisplayName.ToUpperInvariant()}</b></size>   " +
                $"<color={StateColor(selected)}><b>{SiteStateLabel(selected)}</b></color>\n" +
                $"{ProjectLabel(selected.Project)}\n\n" +
                $"<color=#21A8CF><b>WATER</b></color> {selected.Water:0}%     " +
                $"<color=#3E9B4F><b>FORAGE</b></color> {selected.Forage:0}%\n" +
                $"<b>SHELTER</b> {selected.Shelter:0}%     " +
                $"<b>QUIET</b> {selected.Quiet:0}%\n\n" +
                $"SITE HEALTH {selected.Condition:0}%     " +
                $"DISTURBANCE {selected.Disturbance:0}%\n" +
                $"<color=#C98A1B><b>POLLUTION</b></color> " +
                $"{selected.Pollution:0}%   " +
                "(press V for the pollution map)\n" +
                (selected.RouteConnected
                    ? "<color=#3E9B4F><b>RANGER TRAIL CONNECTED</b></color>"
                    : "BEYOND THE CONNECTED TRAIL");

            foreach (KeyValuePair<YellowstoneSiteWorkKind, Button> pair in
                     _workButtons)
            {
                pair.Value.interactable =
                    CanOfferWork(
                        pair.Key,
                        selected,
                        snapshot.Cash,
                        _snapshot.IsCrewBusy);
            }

            _crewSummary.text = _snapshot.IsCrewBusy
                ? $"RANGER CREW  " +
                  $"{LivingYellowstoneSystem.WorkDisplayName(_snapshot.ActiveWork).ToUpperInvariant()}   " +
                  $"{_snapshot.WorkSecondsRemaining:0}s REMAINING"
                : "RANGER CREW READY  -  one team serves the whole park";
            foreach (KeyValuePair<YellowstoneCorridorAccess, Button> pair in
                     _accessButtons)
            {
                pair.Value.interactable =
                    pair.Key == YellowstoneCorridorAccess.Protected ||
                    _snapshot.RouteConnectedSites >= 2;
                ParkUiFactory.SetButtonSelected(
                    pair.Value,
                    pair.Key == _snapshot.Access);
            }

            bool showRegionalActions =
                _snapshot.RouteReachesEnd ||
                _snapshot.CanyonCountrySurveyed;
            _regionalPanel.gameObject.SetActive(showRegionalActions);
            RectTransform wildlifeRect =
                (RectTransform)_wildlifeSummary.transform;
            wildlifeRect.anchoredPosition = showRegionalActions
                ? new Vector2(14f, -366f)
                : new Vector2(14f, -196f);
            wildlifeRect.sizeDelta = showRegionalActions
                ? new Vector2(258f, 128f)
                : new Vector2(258f, 294f);
            _surveyButton.gameObject.SetActive(
                showRegionalActions &&
                !_snapshot.CanyonCountrySurveyed);
            _scenicRimButton.gameObject.SetActive(
                _snapshot.CanyonCountrySurveyed &&
                !_snapshot.HasRegionalApproach);
            _quietPassageButton.gameObject.SetActive(
                _snapshot.CanyonCountrySurveyed &&
                !_snapshot.HasRegionalApproach);
            ParkResourceCost surveyCost =
                ConnectedRegionCatalog.SurveyCost;
            _surveyButton.interactable =
                snapshot.Cash >= surveyCost.Cash &&
                snapshot.Sparks >= surveyCost.Sparks;
            ParkResourceCost scenicCost =
                ConnectedRegionCatalog.ApproachCost(
                    YellowstoneRegionalApproach.ScenicRim);
            _scenicRimButton.interactable =
                snapshot.Cash >= scenicCost.Cash &&
                snapshot.Sparks >= scenicCost.Sparks;
            ParkResourceCost quietCost =
                ConnectedRegionCatalog.ApproachCost(
                    YellowstoneRegionalApproach.QuietPassage);
            _quietPassageButton.interactable =
                snapshot.Cash >= quietCost.Cash &&
                snapshot.Sparks >= quietCost.Sparks;
            if (!_snapshot.CanyonCountrySurveyed)
            {
                _regionalSummary.text =
                    "The trail reaches the edge. Spend one Credit to read the damaged country ahead.";
            }
            else if (!_snapshot.HasRegionalApproach)
            {
                _regionalSummary.text =
                    "Choose return and wear on the Scenic Rim, or habitat and patience on the Quiet Passage.";
            }
            else
            {
                _regionalSummary.text =
                    $"<b>{ConnectedRegionCatalog.DisplayName(_snapshot.RegionalApproach).ToUpperInvariant()}</b>   " +
                    $"TRAIL {_snapshot.RegionalConnectedSites}/{_snapshot.RegionalRouteSites}\n" +
                    $"RECOVERING {_snapshot.CanyonCountryRecovering}/{_snapshot.CanyonCountryLand}   " +
                    $"JUNIPER {(_snapshot.BisonReachedCanyonCountry ? "ARRIVED" : "WAITING")}";
            }

            _wildlifeSummary.text =
                "<b>WILDLIFE MOVEMENT</b>\n" +
                WildlifeLineCompact(YellowstoneWildlifeGroup.Bison) + "\n" +
                WildlifeLineCompact(YellowstoneWildlifeGroup.Elk) + "\n" +
                WildlifeLineCompact(
                    YellowstoneWildlifeGroup.RedFoxFamily) + "\n" +
                WildlifeLineCompact(
                    YellowstoneWildlifeGroup.CanadaGeese) +
                $"\n<color=#3E9B4F><b>MOVES {_snapshot.WildlifeMoves}   CROSSINGS {_snapshot.RegionalWildlifeCrossings}</b></color>";
        }

        private void BindOpenPlanning(
            ParkHudPresentationSnapshot snapshot)
        {
            LivingYellowstoneTileSnapshot selected =
                _snapshot.Tile(_selectedCoordinate);
            if (string.IsNullOrWhiteSpace(selected.DisplayName) &&
                _snapshot.ParkTiles.Count > 0)
            {
                selected = _snapshot.ParkTiles[0];
                _selectedCoordinate = selected.Coordinate;
            }

            string access = selected.VisitorConnected
                ? selected.HasVisitorWay
                    ? $"{VisitorWayName(selected.VisitorWay)}  •  connected"
                    : "beside connected visitor access"
                : "no visitor access yet";
            string geothermal =
                YellowstoneContinuousMap.GeothermalReading(
                    selected.GeothermalPotential);
            _openLandReading.text =
                $"<size=22><b>{selected.DisplayName.ToUpperInvariant()}</b></size>\n" +
                $"{selected.Biome.ToString().ToUpperInvariant()} GROUND   " +
                $"Q{selected.Coordinate.Q:+0;-0;0} " +
                $"R{selected.Coordinate.R:+0;-0;0}\n\n" +
                $"<color=#3E9B4F><b>BEST HABITAT</b></color>  " +
                $"{selected.BestHabitat}  " +
                $"{selected.HabitatPotential:0}%\n" +
                $"WATER {selected.Water:0}   FORAGE {selected.Forage:0}   " +
                $"SHELTER {selected.Shelter:0}   QUIET {selected.Quiet:0}\n\n" +
                $"<color=#21A8CF><b>GEOTHERMAL</b></color>  " +
                $"{geothermal.ToUpperInvariant()}  " +
                $"{selected.GeothermalPotential:0}%\n" +
                (selected.CanSourceGeothermalPower
                    ? "A Geothermal Hub here can begin its own buried Steamline network.\n\n"
                    : "Power here must arrive through a buried Steamline.\n\n") +
                $"<b>ACCESS</b>  {access.ToUpperInvariant()}\n" +
                $"POLLUTION {selected.Pollution:0}%   " +
                $"DISTURBANCE {selected.Disturbance:0}%";

            _openNetworkReading.text =
                $"<b>SOUTH GATE NETWORK</b>\n" +
                $"ROAD {_snapshot.ParkRoadTiles}   " +
                $"TRAIL {_snapshot.RangerTrailTiles}   " +
                $"REACHED REGIONS {_snapshot.ParkRegions}\n" +
                $"VISITORS {_snapshot.AdditionalVisitors}   " +
                $"FLOW {_snapshot.VisitorThroughput}/16   " +
                $"RETURN ${_snapshot.IncomePerCycle}/20s\n" +
                $"<color=#C98A1B><b>TRAFFIC POLLUTION</b></color>  " +
                $"{_snapshot.RoadPollutionPerSecond:0.00}/s\n\n" +
                "Roads carry volume. Trails decide where people leave their cars and how they move through wild ground.";
            _roadButton.interactable =
                snapshot.Cash >= ParkTuning.Cost(BuildKind.ParkRoad);
            _trailButton.interactable =
                snapshot.Cash >= ParkTuning.Cost(
                    BuildKind.RangerTrail);
        }

        private static string VisitorWayName(
            YellowstoneVisitorWay way)
        {
            switch (way)
            {
                case YellowstoneVisitorWay.ParkRoad:
                    return "Park road";
                case YellowstoneVisitorWay.RangerTrail:
                    return "Ranger trail";
                default:
                    return "Open ground";
            }
        }

        private void BuildDirectionCard(
            ParkUiFactory ui,
            RectTransform parent,
            YellowstoneExpansionDirection direction,
            string title,
            string subtitle,
            string description,
            string tradeoff,
            Vector2 position,
            Action<YellowstoneExpansionDirection> commit,
            out Button commitButton)
        {
            RectTransform card = ui.Panel(
                parent,
                title,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(536f, 430f),
                position,
                direction ==
                YellowstoneExpansionDirection.NorthWildlifeCorridor
                    ? ParkUiTheme.LeafSoft
                    : ParkUiTheme.PoolSoft,
                addShadow: true);
            ui.Text(
                card,
                title + " Title",
                title,
                22,
                TextAnchor.MiddleLeft,
                new Vector2(22f, -22f),
                new Vector2(490f, 32f),
                ParkUiTheme.Ink,
                FontStyle.Bold);
            ui.Text(
                card,
                title + " Subtitle",
                subtitle,
                15,
                TextAnchor.MiddleLeft,
                new Vector2(22f, -60f),
                new Vector2(490f, 28f),
                direction ==
                YellowstoneExpansionDirection.NorthWildlifeCorridor
                    ? ParkUiTheme.Leaf
                    : ParkUiTheme.PoolText,
                FontStyle.Bold);
            ui.Text(
                card,
                title + " Description",
                description,
                15,
                TextAnchor.UpperLeft,
                new Vector2(22f, -106f),
                new Vector2(490f, 92f),
                ParkUiTheme.Ink);
            ui.Text(
                card,
                title + " Tradeoff",
                tradeoff,
                14,
                TextAnchor.UpperLeft,
                new Vector2(22f, -220f),
                new Vector2(490f, 100f),
                ParkUiTheme.MutedInk,
                FontStyle.Bold);
            ParkResourceCost cost =
                LivingYellowstoneSystem.CommitmentCost(direction);
            commitButton = ui.Button(
                card,
                title + " Commit",
                $"OPEN THIS RANGE   ${cost.Cash}",
                new Vector2(490f, 52f),
                new Vector2(22f, -354f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                () =>
                {
                    _selectedDirection = direction;
                    commit(direction);
                },
                ParkUiButtonTone.Primary,
                14);
        }

        private void BuildSiteButtons(
            ParkUiFactory ui,
            RectTransform parent,
            YellowstoneExpansionDirection direction)
        {
            IReadOnlyList<YellowstoneCorridorSiteDefinition> definitions =
                LivingYellowstoneSystem.CandidateSites(direction);
            for (int i = 1; i < definitions.Count; i++)
            {
                YellowstoneCorridorSiteDefinition definition =
                    definitions[i];
                Button button = ui.Button(
                    parent,
                    $"{direction} {definition.DisplayName}",
                    definition.DisplayName.ToUpperInvariant(),
                    new Vector2(262f, 52f),
                    new Vector2(14f, -80f - (i - 1) * 58f),
                    new Vector2(0f, 1f),
                    new Vector2(0f, 1f),
                    () => _selectedCoordinate = definition.Coordinate,
                    ParkUiButtonTone.Neutral,
                    11);
                _siteButtons.Add(
                    new SiteButton
                    {
                        Direction = direction,
                        RegionalApproach =
                            YellowstoneRegionalApproach.None,
                        Coordinate = definition.Coordinate,
                        PathIndex = definition.PathIndex,
                        Button = button
                    });
            }
        }

        private void BuildRegionalSiteButtons(
            ParkUiFactory ui,
            RectTransform parent,
            YellowstoneRegionalApproach approach)
        {
            IReadOnlyList<YellowstoneRegionalSiteDefinition> definitions =
                ConnectedRegionCatalog.CandidateSites(approach);
            for (int i = 0; i < definitions.Count; i++)
            {
                YellowstoneRegionalSiteDefinition definition =
                    definitions[i];
                Button button = ui.Button(
                    parent,
                    $"{approach} {definition.DisplayName}",
                    definition.DisplayName.ToUpperInvariant(),
                    new Vector2(262f, 52f),
                    new Vector2(14f, -80f - i * 58f),
                    new Vector2(0f, 1f),
                    new Vector2(0f, 1f),
                    () => _selectedCoordinate =
                        definition.Coordinate,
                    ParkUiButtonTone.Neutral,
                    10);
                button.gameObject.SetActive(false);
                _siteButtons.Add(
                    new SiteButton
                    {
                        Direction =
                            YellowstoneExpansionDirection.None,
                        RegionalApproach = approach,
                        Coordinate = definition.Coordinate,
                        PathIndex = definition.PathIndex,
                        Button = button
                    });
            }
        }

        private string WildlifeLine(YellowstoneWildlifeGroup group)
        {
            YellowstoneWildlifeDestinationSnapshot wildlife =
                _snapshot.Wildlife(group);
            if (!wildlife.HasDestination)
            {
                return $"{WildlifeName(group).ToUpperInvariant()}  WAITING FOR HEALTHY GROUND";
            }

            LivingYellowstoneTileSnapshot tile =
                _snapshot.Tile(wildlife.Coordinate);
            string site = string.IsNullOrEmpty(tile.DisplayName)
                ? "the First Meadow"
                : tile.DisplayName;
            return
                $"<b>{WildlifeName(group).ToUpperInvariant()}</b>  {site}\n" +
                $"{wildlife.Reason}  -  fit {wildlife.Suitability:0}%";
        }

        private string WildlifeLineCompact(
            YellowstoneWildlifeGroup group)
        {
            YellowstoneWildlifeDestinationSnapshot wildlife =
                _snapshot.Wildlife(group);
            if (!wildlife.HasDestination)
            {
                return
                    $"{WildlifeName(group).ToUpperInvariant()}  WAITING";
            }

            LivingYellowstoneTileSnapshot tile =
                _snapshot.Tile(wildlife.Coordinate);
            string site = string.IsNullOrEmpty(tile.DisplayName)
                ? "Buffalo Plains"
                : tile.DisplayName;
            return
                $"{WildlifeName(group).ToUpperInvariant()}  {site}  " +
                $"{wildlife.Suitability:0}%";
        }

        private static bool CanOfferWork(
            YellowstoneSiteWorkKind work,
            LivingYellowstoneTileSnapshot tile,
            int cash,
            bool crewBusy)
        {
            if (crewBusy ||
                cash < LivingYellowstoneSystem.WorkCost(work).Cash ||
                tile.PathIndex == 0)
            {
                return false;
            }

            switch (work)
            {
                case YellowstoneSiteWorkKind.RestoreLand:
                    return tile.Project == YellowstoneSiteProject.None;
                case YellowstoneSiteWorkKind.LayRangerTrail:
                    return tile.Project != YellowstoneSiteProject.None &&
                           tile.HabitatHealth >= 50f &&
                           !tile.TrailBuilt;
                case YellowstoneSiteWorkKind.BuildFieldStation:
                case YellowstoneSiteWorkKind.BuildQuietShelter:
                    return tile.RouteConnected &&
                           tile.Project !=
                           YellowstoneSiteProject.RangerFieldStation &&
                           tile.Project !=
                           YellowstoneSiteProject.QuietViewingShelter;
                case YellowstoneSiteWorkKind.RepairSite:
                    return tile.State == YellowstoneSiteState.Damaged ||
                           tile.Condition < 88f;
                default:
                    return false;
            }
        }

        private bool HasVisibleTile(
            LivingYellowstoneSnapshot snapshot,
            YellowstoneHexCoordinate coordinate)
        {
            for (int i = 0; i < _siteButtons.Count; i++)
            {
                SiteButton site = _siteButtons[i];
                bool regional =
                    site.RegionalApproach !=
                    YellowstoneRegionalApproach.None;
                bool visible = regional
                    ? _showRegionalSites &&
                      snapshot.HasRegionalApproach &&
                      site.RegionalApproach ==
                      snapshot.RegionalApproach
                    : !_showRegionalSites &&
                      site.Direction == snapshot.Direction;
                if (visible &&
                    site.Coordinate.Equals(coordinate))
                {
                    return true;
                }
            }

            return false;
        }

        private void SelectFirstVisibleSite()
        {
            for (int i = 0; i < _siteButtons.Count; i++)
            {
                SiteButton site = _siteButtons[i];
                bool regional =
                    site.RegionalApproach !=
                    YellowstoneRegionalApproach.None;
                bool visible = regional
                    ? _showRegionalSites &&
                      _snapshot.HasRegionalApproach &&
                      site.RegionalApproach ==
                      _snapshot.RegionalApproach
                    : !_showRegionalSites &&
                      site.Direction == _snapshot.Direction;
                if (!visible)
                {
                    continue;
                }

                _selectedCoordinate = site.Coordinate;
                return;
            }
        }

        private static string SiteStateLabel(
            LivingYellowstoneTileSnapshot tile)
        {
            if (tile.WorkActive)
            {
                return "RANGERS AT WORK";
            }

            switch (tile.State)
            {
                case YellowstoneSiteState.Damaged:
                    return "WORN";
                case YellowstoneSiteState.Built:
                    return "CARED FOR";
                case YellowstoneSiteState.Natural:
                    return tile.Project == YellowstoneSiteProject.None
                        ? "UNTENDED"
                        : "RECOVERING";
                default:
                    return "HEALING";
            }
        }

        private static string ProjectLabel(YellowstoneSiteProject project)
        {
            switch (project)
            {
                case YellowstoneSiteProject.HabitatRecovery:
                    return "Native habitat is returning here.";
                case YellowstoneSiteProject.ScreenedTrailhead:
                    return "A screened ranger trail passes lightly through this site.";
                case YellowstoneSiteProject.RangerFieldStation:
                    return "A field station gives rangers a foothold deeper in the range.";
                case YellowstoneSiteProject.QuietViewingShelter:
                    return "A quiet shelter lets small groups watch without filling the land with noise.";
                default:
                    return "The land still bears the old damage. Begin with habitat recovery.";
            }
        }

        private static string StateColor(
            LivingYellowstoneTileSnapshot tile)
        {
            return tile.State == YellowstoneSiteState.Damaged
                ? "#C44639"
                : tile.WorkActive
                    ? "#E86F2D"
                    : "#3E9B4F";
        }

        private static string WildlifeName(YellowstoneWildlifeGroup group)
        {
            switch (group)
            {
                case YellowstoneWildlifeGroup.Bison:
                    return "Cottonwood Bison";
                case YellowstoneWildlifeGroup.Elk:
                    return "Elk Herd";
                case YellowstoneWildlifeGroup.RedFoxFamily:
                    return "Red Fox Family";
                default:
                    return "Canada Geese";
            }
        }
    }
}

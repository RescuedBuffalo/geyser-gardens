using System;
using System.Collections.Generic;
using GeyserGardens.Core;
using UnityEngine;
using UnityEngine.UI;

namespace GeyserGardens.Presentation.UI
{
    internal sealed class GeothermalManagementView
    {
        private sealed class DistrictCard
        {
            public Text Status;
            public Text Forecast;
            public readonly Dictionary<DistrictOperatingMode, Button> ModeButtons =
                new Dictionary<DistrictOperatingMode, Button>();
            public Button InspectButton;
            public Button MaintenanceButton;
            public Button ReliefButton;
        }

        private readonly Dictionary<string, DistrictCard> _districtCards =
            new Dictionary<string, DistrictCard>(StringComparer.Ordinal);
        private readonly Dictionary<GeothermalAutomationPriority, Button>
            _automationButtons =
                new Dictionary<GeothermalAutomationPriority, Button>();
        private readonly Text _networkSummary;
        private readonly Text _crewSummary;
        private readonly Text _budgetSummary;
        private readonly Button _payDebtButton;

        public GeothermalManagementView(
            ParkUiFactory ui,
            Transform parent,
            Action close,
            Action openPublicAccess,
            Action<string, DistrictOperatingMode> setMode,
            Action<string, DistrictCrewTaskKind> assignCrew,
            Action<string> useRelief,
            Action<GeothermalAutomationPriority> setAutomation,
            Action payDebt)
        {
            Root = ui.Panel(
                parent,
                "Living Geothermal Operations",
                Vector2.zero,
                Vector2.one,
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero,
                ParkUiTheme.ModalScrim);

            RectTransform card = ui.Panel(
                Root,
                "Living Geothermal Operations Card",
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(1180f, 690f),
                Vector2.zero,
                ParkUiTheme.Panel,
                addShadow: true);

            ui.Text(
                card,
                "Living Geothermal Title",
                "GEYSER CARE",
                ParkUiTheme.DisplaySize,
                TextAnchor.MiddleLeft,
                new Vector2(26f, -18f),
                new Vector2(650f, 40f),
                ParkUiTheme.Ink,
                FontStyle.Bold);
            ui.Text(
                card,
                "Living Geothermal Subtitle",
                "Draw power and restoration funds from the geysers without exhausting the living basin around them.",
                ParkUiTheme.BodySize,
                TextAnchor.MiddleLeft,
                new Vector2(28f, -57f),
                new Vector2(930f, 30f),
                ParkUiTheme.MutedInk);
            ui.Button(
                card,
                "Open Public Access From Geothermal",
                "TRAILS & VISITORS",
                new Vector2(132f, 38f),
                new Vector2(-166f, -22f),
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                () => openPublicAccess(),
                ParkUiButtonTone.Neutral,
                12);
            ui.Button(
                card,
                "Close Living Geothermal Operations",
                "CLOSE [M]",
                new Vector2(132f, 38f),
                new Vector2(-24f, -22f),
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                () => close(),
                ParkUiButtonTone.Neutral,
                13);

            _networkSummary = ui.Text(
                card,
                "Living Geothermal Network Summary",
                string.Empty,
                14,
                TextAnchor.MiddleLeft,
                new Vector2(28f, -88f),
                new Vector2(1124f, 34f),
                ParkUiTheme.Ink,
                FontStyle.Bold);

            CreateDistrictCard(
                ui,
                card,
                ParkContentIds.VisitorRidgeParcel,
                "VISITOR RIDGE GEYSER",
                new Vector2(28f, -132f),
                setMode,
                assignCrew,
                useRelief);
            CreateDistrictCard(
                ui,
                card,
                ParkContentIds.QuietMeadowParcel,
                "QUIET MEADOW GEYSER",
                new Vector2(598f, -132f),
                setMode,
                assignCrew,
                useRelief);

            RectTransform footer = ui.Panel(
                card,
                "Living Geothermal Control Footer",
                new Vector2(0f, 0f),
                new Vector2(1f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(-56f, 116f),
                new Vector2(0f, 20f),
                ParkUiTheme.PanelMuted);
            ui.Text(
                footer,
                "Automation Label",
                "RANGER CARE PLAN  —  reserves 1 power and adds $4 to each upkeep",
                12,
                TextAnchor.MiddleLeft,
                new Vector2(16f, -10f),
                new Vector2(590f, 20f),
                ParkUiTheme.MutedInk,
                FontStyle.Bold);

            GeothermalAutomationPriority[] priorities =
            {
                GeothermalAutomationPriority.Manual,
                GeothermalAutomationPriority.Safety,
                GeothermalAutomationPriority.Tourism,
                GeothermalAutomationPriority.Conservation
            };
            for (int i = 0; i < priorities.Length; i++)
            {
                GeothermalAutomationPriority priority = priorities[i];
                Button button = ui.Button(
                    footer,
                    $"{priority} Geothermal Automation",
                    LivingGeothermalSystem.AutomationDisplayName(priority),
                    new Vector2(138f, 34f),
                    new Vector2(16f + i * 146f, -38f),
                    new Vector2(0f, 1f),
                    new Vector2(0f, 1f),
                    () => setAutomation(priority),
                    ParkUiButtonTone.Neutral,
                    12);
                _automationButtons.Add(priority, button);
            }

            _crewSummary = ui.Text(
                footer,
                "Geothermal Crew Summary",
                "RANGER CREW READY",
                12,
                TextAnchor.MiddleLeft,
                new Vector2(16f, -78f),
                new Vector2(570f, 22f),
                ParkUiTheme.Ink,
                FontStyle.Bold);
            _budgetSummary = ui.Text(
                footer,
                "Geothermal Budget Summary",
                string.Empty,
                12,
                TextAnchor.MiddleRight,
                new Vector2(605f, -12f),
                new Vector2(490f, 52f),
                ParkUiTheme.Ink,
                FontStyle.Bold);
            _payDebtButton = ui.Button(
                footer,
                "Pay Geothermal Operating Debt",
                "PAY GEYSER UPKEEP",
                new Vector2(176f, 34f),
                new Vector2(-16f, -66f),
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                () => payDebt(),
                ParkUiButtonTone.Attention,
                12);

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

        public void Bind(ParkHudPresentationSnapshot snapshot)
        {
            LivingGeothermalSnapshot operations = snapshot.LivingGeothermal;
            _networkSummary.text =
                $"BASIN PRESSURE  {operations.SourcePressureAdjustmentPerSecond:+0.0;-0.0;0.0}%/s   " +
                $"|  AVAILABLE POWER {operations.PowerCapacityAdjustment:+#;-#;0}   " +
                $"|  PARK INCOME x{operations.TourismMultiplier:0.00}   " +
                $"|  WEATHER {snapshot.Weather.ToUpperInvariant()}";

            for (int i = 0; i < operations.Districts.Count; i++)
            {
                GeothermalDistrictSnapshot district = operations.Districts[i];
                if (!_districtCards.TryGetValue(
                        district.ParcelId,
                        out DistrictCard card))
                {
                    continue;
                }

                string riskColor = RiskColor(district.RiskBand);
                card.Status.text =
                    $"<b>{LivingGeothermalSystem.ModeDisplayName(district.OperatingMode).ToUpperInvariant()}</b>   " +
                    $"<color={riskColor}><b>{district.RiskBand.ToString().ToUpperInvariant()}</b></color>\n" +
                    $"STEAM HEAT {district.Temperature:0} C   POWER FLOW {district.Output:0}%   " +
                    $"CONNECTED {district.StructureCount}\n" +
                    $"EQUIPMENT HEALTH {district.Condition:0}%   THERMAL STRAIN {district.Instability:0}%\n" +
                    $"PRESSURE CHANGE {district.PressurePerSecond:+0.0;-0.0;0.0}%/s   " +
                    $"POWER {district.PowerCapacityAdjustment:+#;-#;0}   " +
                    $"INCOME x{district.TourismMultiplier:0.00}";
                card.Forecast.text = district.IsInspectionCurrent
                    ? $"<b>INSPECTED FORECAST  +30s</b>   " +
                      $"Equipment Health {district.ForecastCondition:0}% " +
                      $"({district.ConditionTrendPerSecond:+0.00;-0.00;0.00}/s)   " +
                      $"Thermal Strain {district.ForecastInstability:0}% " +
                      $"({district.InstabilityTrendPerSecond:+0.00;-0.00;0.00}/s)   " +
                      $"Pressure Change {district.ForecastPressureDelta:+0;-0;0}%"
                    : "<b>NO FIELD READING</b>  Send the ranger crew to reveal the next 30 seconds.";

                foreach (KeyValuePair<DistrictOperatingMode, Button> pair in
                         card.ModeButtons)
                {
                    ParkUiFactory.SetButtonSelected(
                        pair.Value,
                        pair.Key == district.OperatingMode);
                    pair.Value.interactable =
                        operations.AutomationPriority ==
                        GeothermalAutomationPriority.Manual &&
                        (operations.OperatingDebt == 0 ||
                         pair.Key == DistrictOperatingMode.Conservation);
                }

                bool crewIdle =
                    operations.CrewTask == DistrictCrewTaskKind.None;
                card.InspectButton.interactable =
                    crewIdle && snapshot.Cash >=
                    ParkTuning.GeothermalInspectionCashCost;
                card.MaintenanceButton.interactable =
                    crewIdle &&
                    snapshot.Cash >= ParkTuning.GeothermalMaintenanceCashCost &&
                    snapshot.Scrap >= ParkTuning.GeothermalMaintenanceScrapCost &&
                    (district.Condition < 95f ||
                     district.Instability > 15f);
                card.ReliefButton.interactable =
                    district.ReliefCooldownSeconds <= 0f &&
                    snapshot.Pressure >= 15f;
                card.ReliefButton.GetComponentInChildren<Text>().text =
                    district.ReliefCooldownSeconds > 0f
                        ? $"RELIEF COOLDOWN {district.ReliefCooldownSeconds:0}s"
                        : "EMERGENCY RELIEF  -20%";
            }

            foreach (KeyValuePair<GeothermalAutomationPriority, Button> pair in
                     _automationButtons)
            {
                ParkUiFactory.SetButtonSelected(
                    pair.Value,
                    pair.Key == operations.AutomationPriority);
            }

            _crewSummary.text =
                operations.CrewTask == DistrictCrewTaskKind.None
                    ? "RANGER CREW READY  —  one team cares for the whole park"
                    : $"RANGER CREW  {LivingGeothermalSystem.CrewTaskDisplayName(operations.CrewTask).ToUpperInvariant()}  " +
                      $"{DisplayName(operations.CrewParcelId).ToUpperInvariant()}  " +
                      $"{operations.CrewSecondsRemaining:0}s";
            _budgetSummary.text =
                $"NEXT GEYSER UPKEEP  ${operations.NextOperatingCost} IN " +
                $"{operations.NextOperatingCostSeconds:0}s\n" +
                (operations.OperatingDebt > 0
                    ? $"<color=#C44639><b>UNPAID ${operations.OperatingDebt}  —  GEYSERS SET TO GENTLE FLOW</b></color>"
                    : "UPKEEP PAID  —  geysers operating normally");
            _payDebtButton.gameObject.SetActive(operations.OperatingDebt > 0);
            _payDebtButton.interactable =
                operations.OperatingDebt > 0 &&
                snapshot.Cash >= operations.OperatingDebt;
            _payDebtButton.GetComponentInChildren<Text>().text =
                $"PAY GEYSER UPKEEP  ${operations.OperatingDebt}";
        }

        private void CreateDistrictCard(
            ParkUiFactory ui,
            RectTransform parent,
            string parcelId,
            string title,
            Vector2 position,
            Action<string, DistrictOperatingMode> setMode,
            Action<string, DistrictCrewTaskKind> assignCrew,
            Action<string> useRelief)
        {
            RectTransform card = ui.Panel(
                parent,
                $"{DisplayName(parcelId)} District",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(554f, 420f),
                position,
                ParkUiTheme.PanelRaised,
                addShadow: true);
            ui.Text(
                card,
                $"{DisplayName(parcelId)} Title",
                title,
                ParkUiTheme.TitleSize,
                TextAnchor.MiddleLeft,
                new Vector2(18f, -14f),
                new Vector2(510f, 30f),
                ParkUiTheme.Ink,
                FontStyle.Bold);
            ui.Text(
                card,
                $"{DisplayName(parcelId)} Tradeoff",
                parcelId == ParkContentIds.VisitorRidgeParcel
                    ? "More visitors gather here, so a brighter flow earns well but wears equipment and nearby habitat faster."
                    : "Gentle Flow protects the quiet habitat; brighter steam can undo its recovery.",
                12,
                TextAnchor.UpperLeft,
                new Vector2(18f, -46f),
                new Vector2(516f, 42f),
                ParkUiTheme.MutedInk);

            DistrictCard district = new DistrictCard();
            district.Status = ui.Text(
                card,
                $"{DisplayName(parcelId)} Geothermal Status",
                string.Empty,
                14,
                TextAnchor.UpperLeft,
                new Vector2(18f, -92f),
                new Vector2(516f, 104f),
                ParkUiTheme.Ink);
            district.Forecast = ui.Text(
                card,
                $"{DisplayName(parcelId)} Forecast",
                string.Empty,
                12,
                TextAnchor.UpperLeft,
                new Vector2(18f, -198f),
                new Vector2(516f, 52f),
                ParkUiTheme.MutedInk);

            DistrictOperatingMode[] modes =
            {
                DistrictOperatingMode.RunHot,
                DistrictOperatingMode.Balanced,
                DistrictOperatingMode.Conservation
            };
            for (int i = 0; i < modes.Length; i++)
            {
                DistrictOperatingMode mode = modes[i];
                Button button = ui.Button(
                    card,
                    $"{DisplayName(parcelId)} {LivingGeothermalSystem.ModeName(mode)}",
                    LivingGeothermalSystem.ModeDisplayName(mode).ToUpperInvariant(),
                    new Vector2(166f, 34f),
                    new Vector2(18f + i * 174f, -258f),
                    new Vector2(0f, 1f),
                    new Vector2(0f, 1f),
                    () => setMode(parcelId, mode),
                    mode == DistrictOperatingMode.RunHot
                        ? ParkUiButtonTone.Attention
                        : ParkUiButtonTone.Neutral,
                    11);
                district.ModeButtons.Add(mode, button);
            }

            district.InspectButton = ui.Button(
                card,
                $"{DisplayName(parcelId)} Inspect",
                $"FIELD INSPECTION  ${ParkTuning.GeothermalInspectionCashCost}",
                new Vector2(166f, 42f),
                new Vector2(18f, -306f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                () => assignCrew(parcelId, DistrictCrewTaskKind.Inspection),
                ParkUiButtonTone.Primary,
                12);
            district.MaintenanceButton = ui.Button(
                card,
                $"{DisplayName(parcelId)} Preventive Maintenance",
                $"PREVENTIVE CARE  ${ParkTuning.GeothermalMaintenanceCashCost} + " +
                $"{ParkTuning.GeothermalMaintenanceScrapCost} SALVAGE",
                new Vector2(252f, 42f),
                new Vector2(192f, -306f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                () => assignCrew(
                    parcelId,
                    DistrictCrewTaskKind.PreventiveMaintenance),
                ParkUiButtonTone.Primary,
                11);
            district.ReliefButton = ui.Button(
                card,
                $"{DisplayName(parcelId)} Emergency Relief",
                "EMERGENCY RELIEF  -20%",
                new Vector2(516f, 42f),
                new Vector2(18f, -356f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                () => useRelief(parcelId),
                ParkUiButtonTone.Danger,
                12);

            _districtCards.Add(parcelId, district);
        }

        private static string DisplayName(string parcelId)
        {
            if (parcelId == ParkContentIds.VisitorRidgeParcel)
            {
                return "Visitor Ridge";
            }

            if (parcelId == ParkContentIds.QuietMeadowParcel)
            {
                return "Quiet Meadow";
            }

            return parcelId ?? string.Empty;
        }

        private static string RiskColor(GeothermalRiskBand risk)
        {
            switch (risk)
            {
                case GeothermalRiskBand.Critical:
                    return "#C44639";
                case GeothermalRiskBand.High:
                    return "#E86F2D";
                case GeothermalRiskBand.Watch:
                    return "#E0992D";
                default:
                    return "#3E9B4F";
            }
        }
    }
}

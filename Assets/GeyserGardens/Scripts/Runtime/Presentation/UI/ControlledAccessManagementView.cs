using System;
using System.Collections.Generic;
using GeyserGardens.Core;
using UnityEngine;
using UnityEngine.UI;

namespace GeyserGardens.Presentation.UI
{
    internal sealed class ControlledAccessManagementView
    {
        private sealed class DistrictCard
        {
            public Text Status;
            public Text Explanation;
            public readonly Dictionary<AccessPermitPlan, Button> PlanButtons =
                new Dictionary<AccessPermitPlan, Button>();
        }

        private readonly Dictionary<string, DistrictCard> _districtCards =
            new Dictionary<string, DistrictCard>(StringComparer.Ordinal);
        private readonly Dictionary<AccessStaffingPriority, Button>
            _staffingButtons =
                new Dictionary<AccessStaffingPriority, Button>();
        private readonly Text _networkSummary;
        private readonly Text _budgetSummary;
        private readonly Text _responseSummary;
        private readonly Button _shuttleButton;
        private readonly Button _closureButton;
        private readonly Button _payDebtButton;

        public ControlledAccessManagementView(
            ParkUiFactory ui,
            Transform parent,
            Action close,
            Action openGeothermal,
            Action<string, AccessPermitPlan> setPlan,
            Action<AccessStaffingPriority> setStaffing,
            Action dispatchShuttle,
            Action emergencyClosure,
            Action payDebt)
        {
            Root = ui.Panel(
                parent,
                "Controlled Public Access",
                Vector2.zero,
                Vector2.one,
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero,
                ParkUiTheme.ModalScrim);

            RectTransform card = ui.Panel(
                Root,
                "Controlled Public Access Card",
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(1180f, 690f),
                Vector2.zero,
                ParkUiTheme.Panel,
                addShadow: true);

            ui.Text(
                card,
                "Controlled Public Access Title",
                "TRAILS & VISITORS",
                ParkUiTheme.DisplaySize,
                TextAnchor.MiddleLeft,
                new Vector2(26f, -18f),
                new Vector2(620f, 40f),
                ParkUiTheme.Ink,
                FontStyle.Bold);
            ui.Text(
                card,
                "Controlled Public Access Subtitle",
                "Welcome the people who fund the restoration without crowding away the wildness they came to see.",
                ParkUiTheme.BodySize,
                TextAnchor.MiddleLeft,
                new Vector2(28f, -57f),
                new Vector2(920f, 30f),
                ParkUiTheme.MutedInk);
            ui.Button(
                card,
                "Open Geothermal Operations From Access",
                "GEYSER CARE",
                new Vector2(132f, 38f),
                new Vector2(-166f, -22f),
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                () => openGeothermal(),
                ParkUiButtonTone.Neutral,
                12);
            ui.Button(
                card,
                "Close Controlled Public Access",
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
                "Controlled Public Access Network Summary",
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
                "VISITOR RIDGE TRAIL",
                "Durable paths and eager guests make this the stronger earner, but an open gate can quickly crowd the view.",
                new Vector2(28f, -132f),
                setPlan);
            CreateDistrictCard(
                ui,
                card,
                ParkContentIds.QuietMeadowParcel,
                "QUIET MEADOW TRAIL",
                "Wildlife and open grass are the attraction here. Timed Tickets or Quiet Passes protect what guests came to see.",
                new Vector2(598f, -132f),
                setPlan);

            RectTransform footer = ui.Panel(
                card,
                "Controlled Public Access Footer",
                new Vector2(0f, 0f),
                new Vector2(1f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(-56f, 142f),
                new Vector2(0f, 18f),
                ParkUiTheme.PanelMuted);
            ui.Text(
                footer,
                "Access Staffing Label",
                "RANGER GUEST CARE  —  assigning a team reserves 1 power and adds upkeep",
                12,
                TextAnchor.MiddleLeft,
                new Vector2(16f, -8f),
                new Vector2(680f, 20f),
                ParkUiTheme.MutedInk,
                FontStyle.Bold);

            AccessStaffingPriority[] priorities =
            {
                AccessStaffingPriority.Unstaffed,
                AccessStaffingPriority.Balanced,
                AccessStaffingPriority.VisitorRidge,
                AccessStaffingPriority.QuietMeadow
            };
            for (int i = 0; i < priorities.Length; i++)
            {
                AccessStaffingPriority priority = priorities[i];
                Button button = ui.Button(
                    footer,
                    $"{ControlledPublicAccessSystem.StaffingName(priority)} Access Staffing",
                    ControlledPublicAccessSystem.StaffingDisplayName(priority).ToUpperInvariant(),
                    new Vector2(142f, 32f),
                    new Vector2(16f + i * 150f, -34f),
                    new Vector2(0f, 1f),
                    new Vector2(0f, 1f),
                    () => setStaffing(priority),
                    ParkUiButtonTone.Neutral,
                    11);
                _staffingButtons.Add(priority, button);
            }

            _responseSummary = ui.Text(
                footer,
                "Controlled Access Response Summary",
                string.Empty,
                12,
                TextAnchor.MiddleLeft,
                new Vector2(16f, -72f),
                new Vector2(590f, 54f),
                ParkUiTheme.Ink,
                FontStyle.Bold);
            _budgetSummary = ui.Text(
                footer,
                "Controlled Access Budget Summary",
                string.Empty,
                12,
                TextAnchor.UpperRight,
                new Vector2(612f, -8f),
                new Vector2(484f, 48f),
                ParkUiTheme.Ink,
                FontStyle.Bold);
            _shuttleButton = ui.Button(
                footer,
                "Dispatch Shuttle Wave",
                $"DISPATCH SHUTTLE  ${ParkTuning.PublicAccessShuttleCashCost}",
                new Vector2(216f, 38f),
                new Vector2(612f, -58f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                () => dispatchShuttle(),
                ParkUiButtonTone.Primary,
                11);
            _closureButton = ui.Button(
                footer,
                "Start Emergency Closure",
                "EMERGENCY CLOSURE",
                new Vector2(230f, 38f),
                new Vector2(838f, -58f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                () => emergencyClosure(),
                ParkUiButtonTone.Danger,
                11);
            _payDebtButton = ui.Button(
                footer,
                "Pay Public Access Debt",
                "PAY TRAIL UPKEEP",
                new Vector2(456f, 30f),
                new Vector2(612f, -102f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                () => payDebt(),
                ParkUiButtonTone.Attention,
                11);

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
            ControlledPublicAccessSnapshot access =
                snapshot.ControlledPublicAccess;
            string phase = access.IsEmergencyClosure
                ? $"<color=#C44639><b>EMERGENCY CLOSURE  {access.ClosureSecondsRemaining:0}s</b></color>"
                : access.IsRecovery
                    ? $"<color=#E0992D><b>STAGED REOPENING  {access.RecoverySecondsRemaining:0}s</b></color>"
                    : access.IsShuttleWaveActive
                        ? $"<color=#E86F2D><b>SHUTTLE WAVE  {access.ShuttleSecondsRemaining:0}s</b></color>"
                        : "<color=#3E9B4F><b>ROUTES OPEN</b></color>";
            _networkSummary.text =
                $"{phase}   |   PARK INCOME x{access.IncomeMultiplier:0.00}   " +
                $"|   GUEST MOOD {access.SatisfactionAdjustment:+0.0;-0.0;0.0}   " +
                $"|   GUEST CARE POWER {access.AdditionalPowerDemand}";

            for (int i = 0; i < access.Districts.Count; i++)
            {
                PublicAccessDistrictSnapshot route = access.Districts[i];
                if (!_districtCards.TryGetValue(
                        route.ParcelId,
                        out DistrictCard card))
                {
                    continue;
                }

                card.Status.text =
                    $"<b>{ControlledPublicAccessSystem.PermitDisplayName(route.PermitPlan).ToUpperInvariant()}</b>   " +
                    $"<color={LoadColor(route.LoadBand)}><b>{route.LoadBand.ToString().ToUpperInvariant()}</b></color>\n" +
                    $"TRAIL CROWDING {route.RouteLoad:0}%   WAITING {route.Queue:0.0}   " +
                    $"ENTRY {route.AdmissionCap} every {route.AdmissionInterval:0.00}s\n" +
                    $"SCENIC APPEAL {route.ScenicValue:0}%   GUEST CARE {route.ServiceCoverage:0}%\n" +
                    $"VISITOR SPENDING x{route.SpendingMultiplier:0.00}   " +
                    $"WILDLIFE STRESS {route.DisturbancePerSecond:+0.000;-0.000;0.000}/s";
                card.Explanation.text = Explanation(route);

                foreach (KeyValuePair<AccessPermitPlan, Button> pair in
                         card.PlanButtons)
                {
                    ParkUiFactory.SetButtonSelected(
                        pair.Value,
                        pair.Key == route.PermitPlan);
                    pair.Value.interactable =
                        !access.IsEmergencyClosure &&
                        (access.OperatingDebt == 0 ||
                         pair.Key == AccessPermitPlan.ConservationPass);
                }
            }

            foreach (KeyValuePair<AccessStaffingPriority, Button> pair in
                     _staffingButtons)
            {
                ParkUiFactory.SetButtonSelected(
                    pair.Value,
                    pair.Key == access.StaffingPriority);
                pair.Value.interactable =
                    !access.IsEmergencyClosure &&
                    (access.OperatingDebt == 0 ||
                     pair.Key == AccessStaffingPriority.Unstaffed);
            }

            _responseSummary.text =
                $"SHUTTLE  {(access.IsShuttleWaveActive ? "ACTIVE" : access.ShuttleCooldownSeconds > 0f ? $"READY IN {access.ShuttleCooldownSeconds:0}s" : "READY")}\n" +
                $"CLOSURES {access.EmergencyClosures}   WAVES {access.ShuttleWavesDispatched}";
            _budgetSummary.text =
                $"NEXT TRAIL UPKEEP  ${access.NextOperatingCost} IN " +
                $"{access.NextOperatingCostSeconds:0}s\n" +
                (access.OperatingDebt > 0
                    ? $"<color=#C44639><b>UNPAID ${access.OperatingDebt}  —  QUIET PASSES ENFORCED</b></color>"
                    : "UPKEEP PAID  —  entry plans operating normally");

            _shuttleButton.interactable =
                access.OperatingDebt == 0 &&
                access.StaffingPriority != AccessStaffingPriority.Unstaffed &&
                !access.IsEmergencyClosure &&
                !access.IsRecovery &&
                !access.IsShuttleWaveActive &&
                access.ShuttleCooldownSeconds <= 0f &&
                snapshot.Cash >= ParkTuning.PublicAccessShuttleCashCost;
            _shuttleButton.GetComponentInChildren<Text>().text =
                access.IsShuttleWaveActive
                    ? $"SHUTTLE ACTIVE  {access.ShuttleSecondsRemaining:0}s"
                    : access.ShuttleCooldownSeconds > 0f
                        ? $"SHUTTLE READY IN {access.ShuttleCooldownSeconds:0}s"
                        : $"DISPATCH SHUTTLE  ${ParkTuning.PublicAccessShuttleCashCost}";

            float highestLoad = 0f;
            for (int i = 0; i < access.Districts.Count; i++)
            {
                highestLoad = Mathf.Max(
                    highestLoad,
                    access.Districts[i].RouteLoad);
            }

            _closureButton.interactable =
                !access.IsEmergencyClosure &&
                !access.IsRecovery &&
                (snapshot.Pressure >= ParkTuning.PublicAccessClosurePressure ||
                 snapshot.PanickingVisitors >= 2 ||
                 highestLoad >= ParkTuning.PublicAccessClosureRouteLoad ||
                 access.IsShuttleWaveActive);
            _closureButton.GetComponentInChildren<Text>().text =
                access.IsEmergencyClosure
                    ? $"EVACUATING  {access.ClosureSecondsRemaining:0}s"
                    : access.IsRecovery
                        ? $"REOPENING  {access.RecoverySecondsRemaining:0}s"
                        : "EMERGENCY CLOSURE";

            _payDebtButton.gameObject.SetActive(access.OperatingDebt > 0);
            _payDebtButton.interactable =
                access.OperatingDebt > 0 &&
                snapshot.Cash >= access.OperatingDebt;
            _payDebtButton.GetComponentInChildren<Text>().text =
                $"PAY TRAIL UPKEEP  ${access.OperatingDebt}";
        }

        private void CreateDistrictCard(
            ParkUiFactory ui,
            RectTransform parent,
            string parcelId,
            string title,
            string description,
            Vector2 position,
            Action<string, AccessPermitPlan> setPlan)
        {
            RectTransform card = ui.Panel(
                parent,
                $"{DisplayName(parcelId)} Public Route",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(554f, 386f),
                position,
                ParkUiTheme.PanelRaised,
                addShadow: true);
            ui.Text(
                card,
                $"{DisplayName(parcelId)} Public Route Title",
                title,
                ParkUiTheme.TitleSize,
                TextAnchor.MiddleLeft,
                new Vector2(18f, -14f),
                new Vector2(510f, 30f),
                ParkUiTheme.Ink,
                FontStyle.Bold);
            ui.Text(
                card,
                $"{DisplayName(parcelId)} Route Tradeoff",
                description,
                12,
                TextAnchor.UpperLeft,
                new Vector2(18f, -46f),
                new Vector2(516f, 48f),
                ParkUiTheme.MutedInk);

            DistrictCard district = new DistrictCard();
            district.Status = ui.Text(
                card,
                $"{DisplayName(parcelId)} Route Status",
                string.Empty,
                14,
                TextAnchor.UpperLeft,
                new Vector2(18f, -104f),
                new Vector2(516f, 100f),
                ParkUiTheme.Ink);
            district.Explanation = ui.Text(
                card,
                $"{DisplayName(parcelId)} Route Explanation",
                string.Empty,
                12,
                TextAnchor.UpperLeft,
                new Vector2(18f, -208f),
                new Vector2(516f, 54f),
                ParkUiTheme.MutedInk);

            AccessPermitPlan[] plans =
            {
                AccessPermitPlan.OpenAdmission,
                AccessPermitPlan.TimedEntry,
                AccessPermitPlan.ConservationPass
            };
            for (int i = 0; i < plans.Length; i++)
            {
                AccessPermitPlan plan = plans[i];
                Button button = ui.Button(
                    card,
                    $"{DisplayName(parcelId)} {ControlledPublicAccessSystem.PermitName(plan)}",
                    ControlledPublicAccessSystem.PermitDisplayName(plan).ToUpperInvariant(),
                    new Vector2(166f, 40f),
                    new Vector2(18f + i * 174f, -280f),
                    new Vector2(0f, 1f),
                    new Vector2(0f, 1f),
                    () => setPlan(parcelId, plan),
                    plan == AccessPermitPlan.OpenAdmission
                        ? ParkUiButtonTone.Attention
                        : ParkUiButtonTone.Neutral,
                    11);
                district.PlanButtons.Add(plan, button);
            }

            ui.Text(
                card,
                $"{DisplayName(parcelId)} Plan Legend",
                "OPEN ENTRY: 6 guests / more income + stress    TIMED TICKETS: 4 / gentler waits    QUIET PASSES: 3 / habitat recovery",
                11,
                TextAnchor.UpperLeft,
                new Vector2(18f, -330f),
                new Vector2(516f, 38f),
                ParkUiTheme.MutedInk);
            _districtCards.Add(parcelId, district);
        }

        private static string Explanation(PublicAccessDistrictSnapshot route)
        {
            if (route.LoadBand >= RouteLoadBand.Crowded)
            {
                return
                    "WHY: guests are arriving faster than rangers can welcome them. Slow entry, send the team here, or close before the trail is overwhelmed.";
            }

            if (route.ServiceCoverage < 55f)
            {
                return
                    "WHY: this trail lacks guest care. Send rangers or add powered welcome facilities before the next shuttle.";
            }

            if (route.PermitPlan == AccessPermitPlan.ConservationPass)
            {
                return
                    "WHY: fewer footsteps let habitat recover and preserve the view, though the park welcomes fewer paying guests.";
            }

            return
                "WHY: arrivals and guest care are in balance. Watch the next shuttle and upkeep cycle before inviting more people.";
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

        private static string LoadColor(RouteLoadBand band)
        {
            switch (band)
            {
                case RouteLoadBand.Gridlocked:
                    return "#C44639";
                case RouteLoadBand.Crowded:
                    return "#E86F2D";
                case RouteLoadBand.Busy:
                    return "#E0992D";
                default:
                    return "#3E9B4F";
            }
        }
    }
}

# Unity UI V3 Implementation

> Status: polished first implementation slice complete; remaining V3 surfaces planned
>
> Source of truth: Figma `Wireframes v3 - Living Park Pass`
>
> Target: Unity-native runtime UI; do not generate or embed web UI

## Approved Figma Frames

File:
[Geyser Gardens - UI Wireframes](https://www.figma.com/design/GnYWYBWTZG7C468Oyvt6UQ)

| Screen | Figma node | Unity state | Status |
| --- | --- | --- | --- |
| Foundations | `18:5` | design tokens and reusable control states | Implemented |
| Observe | `20:5` | default play HUD | Implemented |
| Build | `22:5` | categorized build drawer and placement context | Implemented |
| Inspect | `23:5` | selected-structure diagnosis and actions | Planned |
| Crisis | `24:5` | priority re-ranking over the normal HUD | Planned |
| Management Overview | `25:5` | planning-pause landing tab | Planned |
| Management Districts | `26:5` | First Reopening and parcel stewardship | Legacy surface retained; migration planned |
| Management Research | `27:5` | Blueprint Lab and purchase detail | Legacy surface retained; migration planned |
| System Menu | `28:5` | paused save/load/settings/restart/quit surface | Implemented |

V3 replaces V1 and the superseded V2 dark pass. V3 information ownership,
screen hierarchy, interaction states, and Living Park direction are product
requirements. Exact pixel values may be adjusted for Unity readability and
responsive behavior without moving information to a different surface.

## Implemented First Slice

The first Unity slice now ships behind the existing `ParkHud` facade:

- `ParkUiTheme` owns the Living Park palette, typography roles, borders, control
  fills, radii, and severity colors;
- `ParkUiFactory` owns consistent runtime nine-sliced cards, text, rounded
  buttons, borders, shadows, tones, and selected states;
- `ParkHudShellView` configures `CanvasScaler` at `1440x810` and matches height
  so wide displays preserve the approved vertical regions;
- `TopStatusBarView`, three-card `LeftNavigationView`, card-based
  `PriorityRailView`, and full-width `ContextStripView` form the default Observe
  shell without enclosing the park in opaque side walls;
- `BuildDrawerView` replaces the permanent build wall with four category tabs,
  full build cards, purpose copy, cost/resource anatomy, status labels, and site
  tools while `PriorityRailView` collapses to one compact operations card;
- `SystemMenuView` owns pause-aware resume, save, load, guide, restart, and quit
  actions, explicit navigation, and restart confirmation while displaying
  Settings as an honest disabled future slot;
- `FieldGuideView` replaces the legacy onboarding encyclopedia with
  `Start Here`, `Controls`, and `Terms` disclosure levels plus clickable concept
  notes and the live Coach action;
- `CompactTooltipView` owns content-sized warm-paper field notes, semantic
  accents, disabled-control explanations, and edge-safe positioning;
- `ParkHudPresentationSnapshot` gathers the real first-slice display state;
- `ParkInputController` owns the V3 hotkeys and routes `Esc` through one
  top-surface policy;
- `ParkWorld.SetPaused`, `ParkWorld.QuitGame`, and the camera input-block
  callback keep system behavior behind runtime boundaries.

The Field Journal and Stewardship Board remain compatible and use the new
palette while their information migrates into later V3 surfaces. The rewritten
Guide and System Menu each own and restore their prior pause state so no
simulation time elapses behind a blocking instructional or system surface.

### Visual polish pass

The 2026-07-26 polish pass compared the live Game view directly with Figma nodes
`20:5` and `22:5`, then corrected the shared composition rather than applying
screen-specific decoration:

- the 56-pixel status bar now uses caption/data hierarchy and a compact pressure
  gauge;
- navigation and priorities are independent rounded paper cards, allowing park
  terrain to remain visible in the negative space;
- priority cards use semantic chips and narrow severity accents without
  changing gameplay ownership;
- the 48-pixel context strip owns mode, action guidance, and persistent shortcut
  reminders;
- build categories reveal only their own cards, and every card exposes its
  purpose, exact cost, specialty, and current readiness;
- the status bar adds a segmented pressure gauge, target band, colored power
  tile, and semantic resource marks without inventing new data;
- the Field Guide presents roughly one third of the former startup copy, moves
  controls and terms behind tabs, and opens colored concept notes on demand;
- tooltips shrink from a fixed `480x300` panel to a `336x64-228` content-sized
  field note with a semantic stripe and edge flipping;
- stable GameObject and control names remain intact for tests, tooltips, and
  future screen migrations.

## Unity Technology Decision

Implement V3 with the project's existing Unity-native uGUI stack:

- `Canvas`;
- `CanvasScaler`;
- `RectTransform`;
- `Image`;
- `Button`;
- `UnityEngine.UI.Text`;
- Unity Input System and EventSystem.

Do not import Figma-generated React, HTML, CSS, or Tailwind code. Do not add a
parallel browser UI or switch the project to UI Toolkit during this pass.

The first implementation should use authored or imported Unity `Font` assets
for the V3 families where licensing and readability permit. Keep text creation
behind one helper so a later TextMeshPro renderer upgrade does not alter
screen ownership or controller code.

Use a `1440x810` CanvasScaler reference resolution to match the approved frames,
with `Scale With Screen Size` matched to height. This prevents fixed vertical
regions from colliding as aspect ratio widens. Validate at:

- 1280x720;
- 1440x810;
- 1920x1080;
- one ultrawide viewport.

## Preserve the Gameplay Boundary

`ParkHud` remains the public facade used by `ParkWorld`, input, feedback, and
PlayMode tests. Existing calls remain compatible:

- `Initialize`;
- `ShowNotice`;
- `FlashPhoto`;
- `ShowVictory`;
- `RecordEvent`;
- `ToggleJournal`;
- `ToggleStewardshipBoard`;
- `ToggleHelp`;
- `CloseModals`;
- tooltip state and content.

The V3 rewrite may redirect legacy methods to the new surfaces:

- `ToggleJournal` opens Park Management on Ecology or Research;
- `ToggleStewardshipBoard` opens Park Management on Districts;
- `ToggleHelp` opens the Field Guide or contextual help;
- `CloseModals` closes the topmost Unity surface.

Presentation must not independently decide whether an action is affordable,
legal, powered, unlocked, complete, or persistent.

## Break Up the Current HUD

The current `ParkHud.cs` creates and refreshes every surface in one class. Keep
the facade but extract Unity-native views under
`Assets/GeyserGardens/Scripts/Runtime/Presentation/UI/`.

| View | Responsibility |
| --- | --- |
| `ParkUiTheme` | Living Park palette, typography roles, spacing, radii, severity tokens |
| `ParkUiFactory` | safe creation of panels, text, buttons, chips, bars, shadows, and tooltips |
| `ParkHudShellView` | Canvas, scaling, layering, safe area, modal ordering |
| `TopStatusBarView` | pressure, power, resources, time, weather, speed |
| `LeftNavigationView` | Build, Manage, Guide entry points |
| `PriorityRailView` | crisis, operation, Coach, and informational alert ranking |
| `ContextStripView` | Observe, placement, selection, and crisis summaries |
| `BuildDrawerView` | categories, build cards, repair/demolish tools |
| `InspectorView` | selected object state, cause, forecast, history, actions |
| `ManagementShellView` | planning pause, tabs, common header, close/restore speed |
| `OverviewView` | park summaries and links to owning tabs |
| `DistrictsView` | parcel comparison, stewardship, crew, routes, scars, ledger |
| `ResearchView` | project graph/list, selected research detail, purchasing |
| `SystemMenuView` | resume, save, load, settings, controls, restart, quit |
| `FieldGuideView` | scan-first onboarding, controls, glossary, concept disclosure |
| `CompactTooltipView` | content-sized hover explanation and exact blocker |
| `ToastAndTooltipView` | planned extraction of transient confirmations |

This is an ownership split, not a new gameplay layer. Each view receives
read-only presentation data and sends intent through `ParkWorld` commands.

## V3 Data Contract

V3 contains both currently authoritative values and previews of later Living
Geothermal District systems. The UI must never display invented live values.

### Available now

- pressure and pressure band;
- power load, capacity, reserve, and consumer activity;
- Cash, Sparks, Scrap, Prestige, and park rating;
- day phase, weather, speed, and pause;
- objective, Coach explanation, checklist, and focus action;
- active field operation and event history;
- visitor count, capacity, satisfaction, boredom, and access;
- wildlife views and conservation state;
- structure kind, damaged state, connected state, active/powered state, and
  legal interactions;
- parcel Stability, Habitat, Disturbance, policy, backlog, scars, and history;
- First Reopening phase, timer, crew, route, commitment, and certification;
- research costs, prerequisites, completion, and purchase commands.

### Needs a presentation snapshot

Add one read-only UI snapshot or adapter instead of allowing every view to query
`ParkSimulation` separately. It should group:

- park summary;
- selected object;
- priority items;
- build catalog state;
- management overview;
- district/operation state;
- research state;
- system and modal state.

Derived display values must still come from authoritative rules. Examples:

- power reserve = capacity minus demand;
- access blocker = parcel policy validator reason;
- build blocker = placement/unlock/affordability reason;
- research blocker = prerequisite or resource reason;
- surge timer and route consequence = First Reopening state and tuning.

### Future-only values in the V3 mock

These should be hidden, replaced with current real state, or marked as a future
slot until their systems exist:

- recurring net cash per day and category rates;
- numeric structure condition and condition loss per day;
- inspection due dates and maintenance forecasts;
- local network overload attribution;
- projected parcel deltas such as `48 -> 36` unless a deterministic forecast
  service computes them;
- future operations queues beyond the one current field crew;
- route load and queue-time analytics not yet simulated.

Do not hard-code mock numbers into production presentation code.

## Input and Navigation

V3 navigation becomes:

| Input | Unity action |
| --- | --- |
| `B` | toggle Build Drawer |
| `M` | toggle Park Management |
| `H` | contextual Guide |
| `Space` | pause/resume |
| `1`, `2`, `3` | simulation speed |
| `R` | rotate placement |
| Right-click | cancel current tool or step back |
| `Esc` | close top surface; otherwise open System Menu |

Keep temporary aliases for current shortcuts while tests and onboarding migrate.

## Implementation Order

### 1. Foundations

- Create the Living Park theme and reusable uGUI primitives.
- Import or author approved fonts and simple icons.
- Establish Canvas scaling, panel shadows, rounded-panel sprites, chips, metric
  bars, and button states.
- Preserve tooltip support on disabled controls.

### 2. Observe shell

- Implement Top Status Bar, Left Navigation, Priority Rail, and Context Strip.
- Bind only real simulation values.
- Keep current Coach focus, operation state, and event recording functional.

### 3. Build

- Replace the permanent build wall with the V3 drawer.
- Group current buildings into the four approved categories.
- Preserve unlock, cost, Scrap cost, selected, placement, repair, and demolish
  behavior.

### 4. Inspect and Crisis

- Add selection ownership in `ParkWorld`.
- Build the structure Inspector from current connected, powered, damaged, load,
  and interaction state.
- Re-rank the Priority Rail during surge/critical pressure without creating a
  second navigation system.
- Keep world focus and alert focus synchronized.

### 5. Park Management

- Implement the planning-pause shell and restore the previous speed on close.
- Build Overview with current authoritative summaries.
- Migrate Stewardship Board behavior into Districts.
- Migrate Blueprint Lab behavior into Research.
- Keep unimplemented tabs visible only when they have a useful empty or locked
  state; do not fabricate data.

### 6. System Menu and migration

- Move Save, Load, Restart, controls, and Quit out of the gameplay HUD.
- Redirect legacy Journal and Stewardship entry points.
- Update onboarding copy and help shortcuts.

### 7. Validation and polish

- Add PlayMode coverage for every V3 screen state and navigation route.
- Retain compatibility assertions for important legacy object names or replace
  them with stable V3 names in the same test change.
- Capture each approved V3 state at 1440x810 and 1280x720.
- Run full EditMode and PlayMode suites, scene validation, static gate, Windows
  build, and standalone smoke.

## First Implementation Slice

The first Unity slice implements:

1. Foundations;
2. Observe;
3. Build;
4. System Menu.

It replaces the always-visible build/save walls, proves responsive scaling and
the Living Park theme, and preserves the existing gameplay contracts. Inspect,
Crisis, and Park Management now build on this stable shell instead of
introducing another temporary HUD.

The first-slice Build Drawer intentionally uses compact text rows so the entire
current catalog remains visible without a scrolling dependency. Purpose and
unlock explanations are present in tooltips, but the approved visible icon,
one-line purpose, and power/capacity anatomy for each full build card remains a
separate visual-production pass.

# UI Information Architecture

> Status: approved; V3 Living Park Pass is the Unity implementation target
>
> Scope: information ownership, menu structure, interaction modes, data
> presentation, and teaching
>
> Unity implementation contract:
> `docs/Architecture/UnityUIV3Implementation.md`

## Wireframe Artifact

The first editable 1440x810 desktop wireframes are in:

[Geyser Gardens - UI Wireframes v1](https://www.figma.com/design/GnYWYBWTZG7C468Oyvt6UQ)

The file contains:

- Observe / Normal Operations;
- Build / Inspect;
- Park Management / First Reopening;
- a review guide describing the hierarchy question each state is testing.

These are deliberately low fidelity. Their muted palette differentiates status
and selection for testing, but it is not the proposed final visual language.

### Second pass (v2 structure, v3 mood)

The same file now contains two additional pages. `Wireframes v3 — Living Park
Pass` (mid-fidelity, 1440x810) is the current review surface. `Wireframes v2 —
dark pass (superseded by v3)` introduced the structure below but styled it as
a dark dashboard; it is kept only as a comparison reference.

Both pages share the same screens:

- 00 Foundations — palette, severity vocabulary, type ramp, controls, and the
  anatomy of a metric (value / band / trend / target / causes + forecast) and
  of an actionable alert (severity / place / time-to-consequence / one action);
- 01 Observe, 02 Build, 03 Inspect, 04 Crisis — the play HUD with a unified
  left navigation dock (Build / Manage / Guide), the Priority Rail, the
  Context Strip, and world feedback marks. Build and Inspect are separate
  states, and Crisis shows the same surfaces re-ranking with no new
  navigation;
- 05 Overview, 06 Districts (First Reopening), 07 Research — the Park
  Management shell: the default summarize-and-link tab, Stewardship as the
  first Districts screen, and the Field Journal split (research purchasing
  here; species records move to Ecology);
- 08 System Menu — Save, Load, Settings, Restart, and Quit behind Esc, out of
  the gameplay HUD;
- a review card under every screen recording its hierarchy test and what
  changed from v1.

v3 sets the visual direction earlier than the Pass 6 plan below, and the
direction is deliberate product intent: the game is about bringing life back
to nature, so the interface must feel vibrant, light, and alive — never a
dark ops dashboard. The Living Park language:

- daylight meadow world: sunlit greens, sandy trails, wildflowers,
  butterflies, steam visible in the sun, the prismatic pool in daytime color;
- warm paper surfaces (`#F4EFE3` canvas, `#FFFDF6` panels with soft shadows,
  radius 14–16) with moss-ink text (`#2A3326`);
- Leaf Green `#3E9B4F` for actions and growth, Geyser Orange `#E86F2D` for
  brand and attention, Pool Cyan `#21A8CF` for water, focus, and calm;
- severity as tinted chips on panels and solid badges on the world
  (Stable / Watch / At Risk / Critical wording unchanged);
- the pressure gauge reuses the pool's own prismatic band colors, so the
  landmark teaches the meter;
- type: Fraunces (display names and goals) + Space Grotesk (data) + Inter
  (UI), replacing the v2 dark-theme type feel;
- crisis reads urgent through warm red casts, routes, and rings while the
  park stays visibly alive underneath.

Treat the palette values as a strong proposal for review, not final art.
Information ownership still follows this document.

## Product Goal

The interface should make Geyser Gardens feel like a park the player is
operating, not a collection of counters surrounding a construction view.

At any decision point, the player should be able to answer:

1. What needs attention?
2. Where is it happening?
3. How urgent is it?
4. What can I do about it?
5. What will each choice cost or risk?
6. How will I know whether it worked?

The world should remain the primary surface. Persistent HUD elements should
support watching and acting. Large planning surfaces should hold comparison,
history, policy, and long-term decisions.

## Current-State Diagnosis

### Keep

- The top-level pressure, resource, time, and weather readout.
- The Restoration Coach pattern of `WHY`, `DO THIS`, and a live checklist.
- Tooltips that explain exact costs, prerequisites, and disabled controls.
- World feedback for parcel boundaries, gates, work, damage, and wildlife.
- The First Reopening comparison model: state, forecast, choice, consequence,
  and history in one place.
- Hotkeys for pause, speed, help, and cancel/back.

### Change

- The full build catalog permanently occupies the left edge even while the
  player is not building.
- Restoration Coach, Live Park Operations, and save controls divide the right
  edge into three equally persistent panels.
- Save, load, and restart are system actions but currently consume gameplay HUD
  space.
- The Field Journal combines species knowledge, park rating, incident count,
  resources, and research purchasing without one clear mental model.
- The Stewardship Board is effective but exists as a bespoke modal instead of
  the first part of a scalable management structure.
- The bottom instruction bar describes controls, but there is no selected-object
  inspector for status, cause, policy, or available actions.
- Many metrics show only a current value. A management decision usually also
  needs a trend, target, cause, and forecast.
- The event rail records what happened but does not consistently express
  severity, location, or the action that would address it.

## Information Layers

Every fact should have one primary home. Other surfaces may summarize or link
to it, but should not reproduce a second full version.

| Layer | Purpose | Typical information |
| --- | --- | --- |
| World | Locate and recognize | damage, queues, closures, active work, wildlife, parcel boundaries |
| HUD | Monitor and prioritize | safety, resources, time, urgent condition, current objective |
| Context | Diagnose and act | selected structure/parcel status, causes, local actions, tool state |
| Management | Compare and plan | districts, operations, visitors, ecology, research, history |
| System | Control the application | save, load, settings, restart, quit, controls |

The intended disclosure sequence is:

`glance -> hover -> inspect -> manage`

- Glance shows state and urgency.
- Hover defines a term or forecasts a simple consequence.
- Inspect explains a selected thing and exposes local actions.
- Manage compares multiple things or changes policy, staffing, and priorities.

## Core Interaction Modes

### Observe

The default mode. The park receives most of the screen. The HUD shows only
park-level status, the highest-priority situation, and the current goal.

### Build

Opens the Build Drawer and placement controls. The contextual strip shows
rotation, placement validity, cost, and cancel. Selecting a placed structure
switches to Inspect without requiring a separate tool.

### Inspect

Selecting a structure, visitor group, wildlife subject, or parcel opens one
Context Inspector. It explains status, important inputs and outputs, current
policy, and relevant actions.

### Manage

Opens Park Management for comparison, policy, staffing, scheduling, research,
and history. Park Management enters a planning pause by default and restores
the previous simulation speed when closed. Time controls remain visible.

### Crisis

Crisis is a priority state, not a separate navigation system. It raises a
critical situation card, highlights affected world objects, and opens the
relevant Operations or Districts detail when selected.

## Play HUD

The normal play view has four persistent regions.

```text
+--------------------------------------------------------------------------+
| SAFETY + CAPACITY        RESOURCES + RATES         TIME / SPEED / WEATHER |
+-------------+----------------------------------------------+-------------+
| [BUILD]     |                                              | PRIORITIES  |
| drawer only |                  PARK WORLD                  | goal        |
| when open   |                                              | operation   |
|             |                                              | alerts      |
+-------------+----------------------------------------------+-------------+
| CONTEXT: selected object, active tool, available actions                 |
+--------------------------------------------------------------------------+
```

### Top Status Bar

The top bar answers whether the park can keep operating.

#### Safety and capacity

- Geothermal Pressure: current percentage, named band, and trend.
- Power: used/capacity and reserve or deficit.
- A forecast marker when a known surge, blackout risk, or threshold is near.

Pressure and power belong together because most geothermal decisions trade one
against the other.

#### Resources

- Cash with net operating rate when recurring economy is active.
- Conservation Sparks.
- Voxel Scrap.
- Prestige and park rating as progression, visually separated from spendable
  resources.

The top bar shows balances and short rates. Transaction history and detailed
sources belong in Park Overview.

#### Time

- Day and day phase.
- Weather.
- Current simulation speed and pause state.

Pause and speed remain accessible while management screens are open.

### Priority Rail

The right side becomes one coordinated rail, not several unrelated permanent
panels.

Priority order:

1. Critical alert or active crisis.
2. Time-sensitive operation or forecast.
3. Current Restoration Coach goal.
4. Latest informational events.

Only the highest-priority card begins expanded. Other cards collapse to a
single readable row with status and timer. The player can pin the Coach open
during onboarding.

Every actionable alert includes:

- severity;
- affected parcel or structure;
- time to consequence when applicable;
- one primary action such as `Inspect`, `Open Operations`, or `Focus`.

The full event history belongs in Operations, not in the persistent HUD.

### Context Strip and Inspector

The bottom surface changes with the player’s current context.

| Context | Content |
| --- | --- |
| Nothing selected | primary controls and one contextual hint |
| Build tool | item, cost, scrap cost, rotation, placement validity, cancel |
| Structure selected | name, condition, connected/powered state, output or demand, actions |
| Parcel selected | access policy, three health metrics, trend, active work, open details |
| Wildlife selected | species, current need, habitat response, observation progress |
| Visitor selected | archetype, satisfaction, need, destination, obstruction |

The compact strip presents the top facts and actions. `Details` opens a
right-side Context Inspector without covering the park.

Repair and Demolish become contextual actions and optional global tools. They
should not read as buildable items.

## Build Drawer

`B` opens and closes the Build Drawer.

The catalog is grouped by player purpose:

| Category | Current content |
| --- | --- |
| Steam and Power | Steam Pipe, Manual Vent, Power Hub, Siphon Tank |
| Visitor Access | Viewing Platform, Voxel Beacon, Visitor Center, Rest Shelter |
| Ecology | Bison Bass Whistle, Fox Flute, Bloom Vent |
| Operations and Landmark | Ranger Station, Prismatic Apex |

Each catalog row or card shows:

- icon and name;
- cash and Scrap cost;
- power demand or capacity when relevant;
- one-line purpose;
- locked, affordable, or currently selected state.

Locked content remains visible and inspectable. Its tooltip states the exact
prerequisite and why the building will matter once unlocked.

The drawer remembers its category but closes when placement is cancelled twice,
Park Management opens, or the player explicitly closes it.

## Park Management

`M` opens the unified Park Management screen. This is the durable home for
planning systems introduced by future builds.

```text
PARK MANAGEMENT

[Overview] [Districts] [Operations] [Visitors] [Ecology] [Research]

+-------------------------+----------------------+-------------------------+
| summary / comparison    | selected detail      | forecast / actions      |
|                         |                      |                         |
+-------------------------+----------------------+-------------------------+
```

### Overview

Purpose: answer “How is the park doing, and what threatens the plan?”

Contents:

- safety and power summary;
- finances and recent net rate;
- visitation and satisfaction;
- ecological health by parcel;
- current campaign goal;
- active operation, crew work, and known forecast;
- top three actionable risks;
- recent major decisions.

Overview summarizes. It links to the owning tab for intervention.

### Districts

Purpose: compare land health and decide how each parcel is used.

The First Reopening Stewardship Board becomes the first Districts screen.

Contents:

- parcel comparison;
- Stability, Habitat, and Disturbance with trends and causes;
- access policy and admission effect;
- commitment and certification state;
- active work and repair backlog;
- visible and historical scars;
- local infrastructure and geothermal exposure;
- a parcel-specific decision ledger.

Future Living Geothermal Districts should extend this surface instead of adding
another standalone modal.

### Operations

Purpose: allocate limited response capacity and understand timed risk.

Contents:

- active and forecast operations on a timeline;
- surge route and expected impact;
- field crew assignment, target, time remaining, cost, and queue;
- damaged or inspection-due structures;
- incident severity and affected location;
- full chronological event log with filters;
- recovery actions and their expected result.

Operations owns cross-park timing and staff. Districts owns long-lived parcel
condition and policy.

### Visitors

Purpose: explain who is in the park, where they are going, and how access
choices affect income and habitat.

Contents now:

- current guests and capacity;
- satisfaction and boredom;
- platform admission and Quiet/Open Viewing;
- shelter and visitor-center availability;
- parcel access.

Future additions:

- queue length and wait time;
- route load;
- needs and service coverage;
- visitor archetype breakdown;
- spending by location;
- closures, permits, and timed entry.

### Ecology

Purpose: explain what wildlife needs and how the landscape is changing.

Contents:

- Bison, Red Fox, and Elk conservation records;
- observations and status;
- current blockers for the next valid sighting;
- habitat condition by parcel;
- pressure and disturbance tolerances;
- active restoration work;
- species and habitat trends when population systems arrive.

The current conservation half of the Field Journal moves here.

### Research

Purpose: compare upgrades before spending scarce conservation resources.

Contents:

- available Sparks and Scrap;
- prerequisite graph;
- completed, available, affordable, and locked states;
- exact effect and affected systems;
- purchase action and confirmation for scarce or irreversible choices.

The current blueprint half of the Field Journal moves here.

Finance does not need its own primary tab yet. Until operating costs, grants,
pricing, and contracts create real comparison work, finance belongs in
Overview. A dedicated Finance tab can be added without changing the shell.

## Coach, Field Guide, and Help

These surfaces teach different things.

| Surface | Owns |
| --- | --- |
| Restoration Coach | the next campaign action and its live completion state |
| Tooltip | definition, exact rule, cost, prerequisite, and immediate consequence |
| Field Guide | durable controls, glossary, pressure/power rules, species needs |
| Park Management | current park state, comparisons, policy, and history |

The Coach remains concise:

- `WHY`: one sentence connecting the task to the park.
- `DO THIS`: the immediate player action.
- `LIVE`: the authoritative checklist or blocker.
- `FOCUS`: opens or selects the correct control, object, or management tab.

The Coach is expanded for the first few onboarding steps and when a new major
system appears. At other times it may collapse into the Priority Rail.

`H` opens contextual help for the current mode. The full Field Guide contains
controls and durable system explanations. Mission history belongs in Overview,
not in Help.

The startup Field Guide follows the same disclosure ladder as the play HUD:

- `Start Here` contains only the restoration promise, three first-shift
  principles, and the live Coach action;
- colored, shaped concept chips preview a definition on hover and open a pinned
  field note on click;
- `Controls` uses scannable key/action rows;
- `Terms` owns durable definitions for Pressure, Power, Habitat Health, and Park
  Renown.

Normal tooltips are warm-paper field notes, not miniature menus. They size to
their content within a compact `336`-pixel width and `64-228`-pixel height,
flip around screen edges, and retain exact blockers on disabled controls. Color
is paired with a stripe, chip, label, or icon so it is never the only signal.

## System Menu

`Esc` closes the current drawer or modal. With no modal open, it opens the
paused System Menu.

System Menu contents:

- Resume.
- Save.
- Load.
- Settings.
- Controls.
- Restart Scenario.
- Quit.

Restart requires confirmation. Save, load, and restart leave the normal play
HUD.

## Data Presentation Contract

A raw value is not enough for a management decision. Important metrics should
use a consistent five-part model:

1. Current value.
2. Status band.
3. Trend or rate.
4. Target or next threshold.
5. Leading causes and forecast.

Example:

```text
STABILITY 62 / 100    RECOVERING    +3 / day
Certification target: 55
Closed access +2    Restore Habitat +1
Steam Pulse in 40s: forecast -12 if unshielded
```

Not every layer shows all five parts. The HUD may show value, band, and trend;
hover adds the threshold; Inspect or Management shows causes and forecast.

### Metric-specific rules

| Metric | Minimum useful display |
| --- | --- |
| Pressure | percent, band, direction, rate, time to critical when predictable |
| Power | used/capacity, reserve/deficit, unavailable consumers |
| Cash | balance, recent net rate, next committed cost |
| Sparks/Scrap | balance and relevant cost at the decision point |
| Stability/Habitat/Disturbance | value, health band, trend, top causes, forecast |
| Visitors | current/capacity, satisfaction, boredom, queue or admission state |
| Crew | task, target, remaining time, cost paid, next availability |
| Objective | requirement, current progress, exact blocker, focus action |
| Operation | phase, timer, affected area, chosen response, predicted consequence |

### Status language

- Pair color with an icon, label, or pattern; never rely on color alone.
- Use the same severity vocabulary everywhere:
  `Stable`, `Watch`, `At Risk`, `Critical`.
- Use arrows only for trend, not general positivity.
- Show positive and negative causes separately.
- Show predicted values as forecasts, never as current truth.
- Keep units explicit: seconds, guests, power, cash per interval, or points.
- Round display values consistently while simulation retains full precision.

### History and attribution

History should answer “Why is the park like this?”

- Minor transactions may remain summarized.
- Policy changes, commitments, surge routes, incidents, closures, repairs, and
  certifications receive durable entries.
- Each entry includes time, source, action, and consequence.
- Selecting an entry focuses the affected parcel or object when it still exists.

## World Feedback Contract

The world is the first diagnostic layer.

- Closed and Restricted access must be visible at trail gates.
- Active crew work must be visible at its target.
- Damage and scars must remain legible after the alert disappears.
- Structure power, damage, or disconnected states require restrained status
  markers visible at normal camera distance.
- Parcel selection reveals boundaries and local health, but unselected parcels
  should not permanently cover the landscape in gauges.
- Forecast risk should highlight affected parcels or network branches when the
  player hovers a response.
- Clicking a world alert or HUD alert should focus the same authoritative object.

## Migration From Current Surfaces

| Current surface | Target home |
| --- | --- |
| Top Status Bar | Play HUD top bar |
| Build and Guide panel | Build Drawer |
| Demolish and Repair rows | Context actions and optional global tools |
| Restoration Coach panel | Priority Rail goal card |
| Live Park Operations panel | Priority Rail summary plus Operations tab |
| Event rail | Operations history |
| Save/Load/Restart panel | System Menu |
| Bottom instruction bar | Context Strip |
| Field Journal species section | Ecology tab |
| Field Journal research section | Research tab |
| Park rating and incident count | Overview |
| Stewardship Board | Districts, with timing and crew details linked to Operations |
| Welcome guide | Contextual Help and Field Guide |
| Transient notice | Toast for confirmation; alert for actionable state |

## Navigation Contract

Proposed keyboard defaults:

| Input | Action |
| --- | --- |
| `B` | Build Drawer |
| `M` | Park Management |
| `H` | Contextual Help / Field Guide |
| `Space` | Pause/resume |
| `1`, `2`, `3` | Simulation speed |
| `R` | Rotate placement |
| Right-click | Cancel current tool or step back |
| `Esc` | Close/back; open System Menu when clear |

Existing `B` Stewardship and `C` Field Journal shortcuts should migrate only
when the replacement surfaces exist. During transition, old and new entry
points may call the same underlying screen.

## Validation Questions

The information architecture is successful when a player can complete these
tasks without guessing:

1. Find why pressure is rising and the time available before danger.
2. Find which structure caused a power deficit and what will recover it.
3. Select a building, understand whether it is working, and repair or remove it.
4. Compare Visitor Ridge and Quiet Meadow before committing.
5. Prepare for a surge and understand what a shield protects and harms.
6. Find why a parcel cannot open and the shortest recovery route.
7. Find why a research item is locked or unaffordable.
8. Find current visitor capacity, satisfaction, and access restrictions.
9. Find the next campaign action without keeping a large tutorial panel open.
10. Save or return to the game without searching the gameplay HUD.

During a 16:9 Observe state:

- the world should retain roughly three quarters of the usable screen;
- no more than one right-rail card should be fully expanded by default;
- critical status must be readable without opening a modal;
- every alert must lead to the affected object or owning management tab;
- no core action should require more than two navigation levels.

## Recommended Implementation Order

### Pass 1: UI state and information contract

- Define a UI-facing snapshot or view-model boundary for park summary,
  selection, alerts, and management tabs.
- Add derived display data such as trends, rates, thresholds, causes, and
  forecasts without moving authority into the HUD.
- Define modal, drawer, pause, and focus behavior.

### Pass 2: Play HUD shell

- Rebuild the top bar.
- Replace the three right-side panels with the Priority Rail.
- Move save/load/restart into the System Menu.
- Add the Context Strip.

### Pass 3: Build and Inspect

- Convert the permanent build list into categorized Build Drawer content.
- Add the selected-object and selected-parcel Context Inspector.
- Make world alerts and Coach focus select the relevant context.

### Pass 4: Park Management

- Establish the tab shell.
- Migrate Stewardship into Districts.
- Split Field Journal into Ecology and Research.
- Move operation timing and history into Operations.
- Add Overview using only currently authoritative data.

### Pass 5: Teaching and accessibility

- Collapse the Coach into the Priority Rail after early onboarding.
- Make Help contextual.
- Standardize tooltip, disabled-state, alert, focus, and confirmation behavior.
- Add keyboard focus, scalable text, non-color status cues, and reduced-motion
  hooks before final styling.

### Pass 6: Visual design

Only after the above structure is proven:

- establish typography and spacing scales;
- create the color and severity system;
- design icons and building thumbnails;
- define panel materials, borders, and visual identity;
- add transitions, graph styling, and responsive breakpoints;
- replace runtime placeholder assets without changing information ownership.

## Decision to Approve

Before visual design begins, confirm these structural choices:

- one world-first Play HUD;
- one contextual inspector;
- one Park Management hub with six tabs;
- Stewardship becomes Districts;
- Field Journal splits into Ecology and Research;
- Operations owns forecasts, crews, incidents, and history;
- save/load/restart move to the System Menu;
- Build becomes a drawer instead of a permanent wall;
- critical data follows value, status, trend, target, cause, and forecast.

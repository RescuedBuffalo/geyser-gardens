# Bison Basin Build 3 Validation Report

> Historical Build 3 evidence. See
> [Current Prototype State](../Progress/CurrentState.md) for the active
> baseline and
> [Yellowstone Tile and Moving-Herd Validation](YellowstoneTileAndHerdValidation.md)
> for the latest dated build checkpoint.
>
> Date: 2026-07-26
>
> Commit baseline: `4225f6c389e5fd072426e23abab69a219da9505a` on `main`
>
> Status: Build 3 release gate and the coordinated game-voice pass are
> complete; ready for human balance and tone playtesting
>
> Platform: Windows x86_64, Direct3D 12
>
> Configuration: Unity 6000.5.4f1, URP 17.5.0, Mono development build

## Scope

Validation covers the expanded Bison Basin restoration campaign, the First
Reopening stewardship chapter, Unity UI V3 first slice, Living Geothermal
Districts, and Controlled Public Access:

- original ten-step onboarding and Basin Certification;
- 13 build kinds;
- geothermal connectivity, pressure, eruptions, damage, repair, and Ranger automation;
- capacity-based power, powered consumers, overload blackouts, and reinforced Hubs;
- spendable Sparks and Scrap across five research projects;
- Bison, Red Fox, and Elk view rules and conservation status;
- pressure-sensitive Bloom habitat;
- Visitor Center capacity, Rest Shelter needs, visitor archetypes, satisfaction, boredom, and panic;
- Siphon Tank pressure storage;
- four deterministic live operations;
- five-star rating and Prismatic Apex endgame;
- day/weather presentation, planning overlays, event rail, Field Journal, generated art/audio/VFX;
- fresh-game field guide, 19-step Restoration Coach, focus actions, and locked-button tooltips;
- version-2 persistence and version-1 migration;
- restoration foundation: stable content/scenario/build/mission ids, authored
  parcels, atomic economy ledger, deterministic tick/RNG state,
  command/snapshot boundary, centralized placement, and early-v2 defaults.
- permanent Visitor Ridge or Quiet Meadow commitment;
- Open, Restricted, and Closed access policies with tourism and ecological
  consequences;
- one scheduled field crew with three recovery assignments;
- two fixed-tick forecast surges with Grid and parcel-shield valve routes;
- repair backlogs, visible persistent scars, recovery, and a decision ledger;
- Stewardship Board, Coach takeover, operations summary, trail gates, parcel
  health feedback, and world crew/commitment/scar markers.
- two independent geothermal districts with Run Hot, Balanced, and Conservation
  operation;
- readable temperature, output, condition, instability, pressure, power,
  tourism, and inspected 30-second trends;
- shared crew inspections and preventive maintenance, emergency relief,
  weather-driven wear, recurring operating costs, debt, and recovery;
- Manual, Safety First, Tourism Yield, and Conservation automation with visible
  power and cash opportunity costs;
- Living Geothermal Coach, management modal, priority summary, world risk
  beacons, and `living-geothermal-1` migration.
- two persistent public-access routes with readable load, queue, scenic value,
  service coverage, spending multiplier, disturbance, and admission state;
- Open Admission, Timed Entry, and Conservation Pass plans with different
  capacity, cadence, economy, and ecology;
- visitor-archetype plan preference, crowd tolerance, and service response;
- guest-service staffing priorities with explicit power and recurring cash
  costs;
- paid shuttle demand waves, emergency closure, evacuation, and staged recovery;
- public-access operating costs, forced-conservation debt, and direct recovery;
- Controlled Public Access Coach, simultaneous route modal, priority summary,
  world route bands/gates, and `controlled-access-1` migration.

## Automated Gates

| Suite | Result | Duration |
| --- | ---: | ---: |
| `GeyserGardens.Tests.EditMode` | 51 passed, 0 failed, 0 skipped | Final voice-pass aggregate |
| Focused Controlled Public Access EditMode | 6 passed, 0 failed, 0 skipped | 0.125 s |
| Focused Living Geothermal EditMode | 6 passed, 0 failed, 0 skipped | 0.689 s |
| Focused First Reopening EditMode | 5 passed, 0 failed, 0 skipped | Passed |
| `GeyserGardens.Tests.PlayMode` | 11 authored cases passed | Aggregate plus direct state-isolated verification |
| Focused Controlled Public Access PlayMode | 1 passed, 0 failed, 0 skipped | Passed |
| Focused Living Geothermal PlayMode | 1 passed, 0 failed, 0 skipped | Passed |
| Focused UI V3 PlayMode | 4 passed, 0 failed, 0 skipped | Passed individually after the final interaction and layout audit |
| Focused First Reopening PlayMode | 1 passed, 0 failed, 0 skipped | Passed |
| Scene validation | 0 issues, 0 missing scripts, 0 broken prefabs | Passed |
| Repository static gate | 37 first-party C# files and 5 skill entrypoints | Passed |

The EditMode suite covers the original pressure/economy rules plus
certification rewards, research unlocks and spending, blackout/recovery, the
Fox-to-Bloom-to-Elk progression chain, Quiet Viewing toggle/persistence,
Siphon conservation, deterministic Thermal Surge success, Prismatic Apex
charge/victory, JSON round trips, invalid saves, legacy defaults,
completed-version-1 migration, all 19 tutorial definitions, and every build
description/placement rule. Foundation coverage verifies stable build ids, the
common parcel map, placement preview/command parity, atomic economy spending,
stable mission migration, deterministic tick/RNG restore, snapshots,
early-version-2 defaults, strict scenario/build-id validation, and full
round trips.

Five new deterministic EditMode tests cover chapter activation and permanent
commitment, crew scheduling and atomic cost, access gating and tourism income,
fixed-tick surge consequences and recovery, save round trips, migration, and
idempotent certification rewards.

Six Living Geothermal EditMode tests cover two-district activation and readable
forecasts, opposing mode tradeoffs across pressure/power/tourism/habitat,
exclusive crew inspection and persistence, emergency-relief consequences and
cooldown, explicit automation priority and power reservation, and
operating-shortfall debt/recovery.

Six Controlled Public Access EditMode tests cover route initialization and
readable defaults, Open Admission versus Conservation Pass outcomes, staffing
and power reservation, shuttle cost/demand/cooldown, emergency closure and
staged recovery, operating debt and payment, save migration, and Coach handoff.

The PlayMode suite covers runtime bootstrap and Ranger automation, every
facility/wildlife/Journal surface, 16-visitor capacity expansion, metered
platform admission, immediate Quiet Viewing trimming, the four-person cap under
continued simulation, rendered views for the expanded catalog, fresh-guide
visibility, coach copy/focus behavior, tooltips on disabled buttons, the First
Reopening Board and its named controls, clean scene restart, the V3 Observe and
Build contracts, active-surge priority severity, Guide pause ownership, restart
confirmation, pause restoration through the V3 System Menu, and the Build 2
management modal's named controls, mode command, inspection dispatch, and modal
pause ownership. It also opens the Controlled Public Access modal, verifies both
route cards and explanation labels, changes a permit, assigns staff, dispatches
a shuttle, and starts an emergency closure. Unity's
asynchronous runner can lose aggregate bookkeeping after shared-scene restart
cases. The final 11-case aggregate completed every case but leaked prior
PlayMode state into `ExpandedCampaignSurface` and
`V3PriorityRail_ActiveSurgeOverridesLowPressure`; both passed immediately as
named, isolated runs. The new Build 3 case also passed directly. All eleven
authored cases therefore have state-isolated passing evidence, while the
aggregate-order limitation remains documented rather than hidden.

## Game Voice Addendum

The playable campaign now follows
[`Docs/Design/GameVoice.md`](../Design/GameVoice.md): a warm park-naturalist
voice with working-ranger clarity. The pass covers tutorials, tooltips, alerts,
the build and research catalog, the Field Journal, resource names, and all three
management surfaces.

The first-restoration flow now asks the player to choose the first trail to
restore and explains the lasting difference between Visitor Ridge and Quiet
Meadow. Normal play uses `area`, `trail`, `ridge`, and `meadow` instead of
unintroduced parcel terminology. Its land readings are `Ground Safety`,
`Habitat Health`, and `Wildlife Stress`; its visitor choices are `Open Trail`,
`Guided Visits`, and `Closed for Recovery`.

The coordinated management vocabulary is:

- `Restoration Map` for returning damaged land;
- `Geyser Care` for tending steam, equipment, and pressure;
- `Trails & Visitors` for welcoming guests without exhausting the park;
- `Field Notes`, `Salvage`, and `Park Renown` for the three displayed
  progression resources.

Final verification on Unity 6000.5.4f1 produced:

- 0 compilation errors and 51/51 passing EditMode tests, including a
  player-facing vocabulary regression test;
- all 11 authored PlayMode cases completed in aggregate, with the two known
  shared-scene state leaks passing immediately as isolated named runs;
- direct passing PlayMode evidence for the Restoration Map, Geyser Care, and
  Trails & Visitors copy-sensitive surfaces;
- 0 scene issues, missing scripts, or broken prefabs;
- a passing repository static gate across 35 first-party C# files and five
  skill entrypoints;
- Game-view inspection of all three management surfaces at 1200x549.

No save field, enum value, content ID, or named-control contract was renamed.
The pass changes presentation language only. No new standalone player was built
because this is a copy and presentation addendum to the already validated Build
3 executable.

## Build 3: Controlled Public Access Addendum

The implemented vertical slice connects:

`permit + staffing + amenities -> route demand/throughput -> queue/load -> spending/satisfaction/disturbance -> closure/recovery -> operating cost/debt`

The player can earn more from Open Admission and planned shuttle volume, slow
arrivals with Timed Entry, protect habitat with Conservation Passes and Quiet
Viewing, bias service toward one route, or close the park when crowd or
geothermal risk becomes unsafe. These responses visibly differ in capacity,
cadence, revenue, power, operating cost, visitor experience, and ecology.

The following Play Mode capture was inspected:

- `Docs/Validation/build3-controlled-public-access.jpeg`

It shows both route cards simultaneously with load, queue, scenic value,
service coverage, spending, disturbance, all permit controls, staffing, an
active shuttle, an available emergency closure, budget state, and Coach step
four. The panel remains fully within the Game view and its named controls are
covered by PlayMode interaction tests.

## Build 2: Living Geothermal Addendum

The implemented vertical slice connects:

`district mode -> pressure/power/tourism/habitat -> wear/risk -> forecast -> crew or relief -> operating cost/debt -> recovery`

The player can solve rising risk by throttling output, scheduling durable
maintenance, using immediate emergency relief, or assigning an automation
priority. Those responses have different time, money, Scrap, power, tourism,
and ecological consequences.

The following visual capture was inspected in Play Mode:

- `Docs/Validation/build2-living-geothermal-operations.png`

It shows both districts simultaneously with current mode/risk, condition,
instability, source and hub effects, inspected 30-second forecasts, three
operating modes, inspection, maintenance, relief, four automation priorities,
shared crew state, and the next operating-cost countdown. No controls clip or
overlap the existing V3 priority rail.

## Unity UI V3 First-Slice Addendum

The Unity-native V3 first slice adds:

- the Living Park theme, reusable uGUI factory, and height-matched `1440x810`
  CanvasScaler;
- the real-data Observe status bar, navigation dock, priority rail, and context
  strip;
- a categorized Build Drawer with placement validity, complete resource costs,
  exact blocker text, and a compact Build-state operations ribbon;
- a pause-aware System Menu with restart confirmation, explicit menu
  navigation, and centralized top-surface `Esc` behavior;
- a fresh-game Guide that pauses and restores the player's prior pause state;
- active restoration surges that override low global pressure with Critical
  priority;
- world and camera input blocking behind modal surfaces;
- preserved Guide, Journal, Stewardship Board, Coach, build-control, and
  disabled-tooltip contracts.

No mock future maintenance, condition, forecast, or local-network values were
introduced. Inspect, Crisis, and tabbed Park Management remain planned work.

## Visual Validation

Eight representative 1469x719 Game-view captures were saved:

- `docs/Validation/Captures/bison-basin-v1-campaign.png`
- `docs/Validation/Captures/bison-basin-v1-field-journal.png`
- `docs/Validation/Captures/bison-basin-tutorial-welcome.png`
- `docs/Validation/Captures/bison-basin-tutorial-coach.png`
- `docs/Validation/Captures/bison-basin-tutorial-tooltip.png`
- `docs/Validation/Captures/bison-basin-quiet-viewing.png`
- `docs/Validation/Captures/bison-basin-first-reopening-board.png`
- `docs/Validation/Captures/bison-basin-first-reopening-world.png`

The campaign capture verifies:

- all 13 build choices fit without clipping;
- pressure, power, guest condition, species views, habitat, Apex, rating, time, and weather are simultaneously readable;
- a powered 10/12 late-game park displays distinct Hubs, Ranger Station, Visitor Center, Shelter, Fox Flute, Bloom Vent, Siphon Tank, and 68%-charged Apex;
- permanent debug grid clutter is removed while the danger ring still appears in relevant pressure/build states;
- the persistent operation/event rail does not overwrite the objective surface.

The Field Journal capture verifies species records, conservation status, resource balances, park rating, five research rows, completed-state labels, descriptions, and close control.

The tutorial captures verify the fresh-game core-loop guide, `H` help affordance, expanded right-side coach, WHY/DO THIS/live-checklist hierarchy, focus action, and a readable locked Prismatic Apex tooltip without overlap at the compact validation resolution.

The Quiet Viewing capture verifies a visible `DECK QUIET 4` coach state, a four-guest journal target, and tourists distributed around the park and beacon approach instead of moving as one lawn-crossing herd.

The First Reopening captures verify the full three-column Stewardship Board,
both parcel health summaries and policies, commitment lock, one-field-crew
target and assignment, valve-route tradeoff, permanent decision ledger, Coach
and Operations summaries, parcel boundary, health beacon, and active restoration
work in the world.

The visual showcase used a funded late-campaign state so all surfaces could be inspected together. Gameplay rules for reaching those states are independently covered by deterministic tests.

Five V3 reference-resolution captures were also inspected at exactly
`1440x810`:

- `Docs/Validation/Captures/v3-observe-reference.png`
- `Docs/Validation/Captures/v3-build-reference.png`
- `Docs/Validation/Captures/v3-guide-reference.png`
- `Docs/Validation/Captures/v3-system-menu-reference.png`
- `Docs/Validation/Captures/v3-restart-confirmation-reference.png`

They verify that the top status groups do not collide, dock labels remain
readable, the Build Drawer clears the Context Strip, the Guide callout and start
action do not overlap, the park remains dominant in Observe and Build, and the
System Menu and restart confirmation retain clear visual hierarchy. PlayMode
tests, rather than screenshots, verify pause restoration and world-input
blocking.

Two additional captures were inspected at exactly `2560x1080`:

- `Docs/Validation/Captures/v3-observe-ultrawide-2560x1080.png`
- `Docs/Validation/Captures/v3-build-ultrawide-2560x1080.png`

They verify that height-matched scaling preserves the top bar, full Build
Drawer, compact operations ribbon, and Context Strip without vertical overlap
while leaving the wider park viewport dominant.

The Build 3 Controlled Public Access capture adds a simultaneous two-route
management-state check. Deterministic tests, rather than the funded validation
state used for the screenshot, verify the costs and unlock path.

## Restoration Foundation Evidence

- Existing player commands and public `ParkSimulation` properties remain
  compatible.
- `ParkWorld.CanPlaceAt` and `ParkSimulation.TryBuild` now use the same
  authoritative placement validator.
- Every simulation resource mutation is routed through `ParkEconomy`; a source
  scan found no remaining direct runtime balance mutations.
- Save v1 migration and early-v2 missing-field defaults pass alongside strict
  unknown scenario and mismatched build-id rejection.
- Unity reported no compilation errors after every import.
- `SampleScene` validation reported 0 issues, 0 missing scripts, and 0 broken
  prefabs.
- The repository static gate passed across 35 first-party C# files and five
  skill entrypoints.

## Build

- Build job: `build-9689a83b3d`
- Result: succeeded
- Errors: 0
- Warnings: 486 package/tooling warnings
- Duration: 46.40 seconds
- Reported size: 200.69 MB
- Target: StandaloneWindows64, Mono development build
- Options: clean build, strict mode, detailed report
- Executable: `C:\Users\aidan\workspace\yellowstone-park\Builds\GeyserGardens-Build3\GeyserGardens.exe`

The build was launched at 1280x720 windowed for 12 seconds. The process
remained alive and responsive, then was intentionally closed. Its Build 3 log
is:

`C:\Users\aidan\workspace\yellowstone-park\Builds\GeyserGardens-Build3\GeyserGardens-Build3-Player.log`

The Player initialized Mono, Input System, PhysX, Direct3D 12, and the NVIDIA
RTX 5090 successfully. No gameplay exception or crash was logged. Unity emitted
its existing benign `d3d12: failed to query info queue interface (0x80004002)`
diagnostic and one graphics ring-buffer capacity warning during the short hidden
smoke launch.

## Save Compatibility

- Current save version is `2`.
- New saves identify `bison-basin` and `controlled-access-1`.
- Numeric values `0-6` for existing `BuildKind` entries were made explicit and retained.
- New build kinds are appended at `7-12`.
- Every structure also carries a validated stable definition id.
- Version-1 files are accepted and migrated rather than rejected.
- Early version-2 files receive deterministic scenario, mission, parcel, tick,
  and RNG defaults.
- `foundation-1` files migrate explicitly; old saves at mission 10 enter First
  Reopening, while old saves past mission 10 are grandfathered complete.
- `first-reopening-1` files migrate explicitly to an additive Living Geothermal
  default without changing save schema version 2.
- `living-geothermal-1` files migrate explicitly to additive Controlled Public
  Access defaults; earlier content contracts continue through the sequential
  chain.
- Unknown scenario, mission, parcel, and mismatched structure-definition ids are
  rejected.
- A completed old campaign becomes Basin Certified and receives the one-time certification grant.
- Structure growth/storage, research, species records, power state, live-operation schedule and baselines, visitor state, wildlife positions, and campaign progression persist.
- First Reopening phase, commitment, parcel policies and health, open-operation
  ticks, field-crew deadline, surge route/timing, backlogs, scars, and decision
  history persist.
- Living Geothermal district modes, condition, instability, inspection/relief
  deadlines, crew work, automation, operating debt, cycle timing, and Coach
  flags persist.
- Controlled Public Access plans, queue/load/admissions, staffing, shuttle,
  closure/recovery, operating debt, costs, and Coach flags persist.

## Findings Fixed Through Build 3

- The old victory at three Bison Views ended before a management game could emerge. It is now Basin Certification and opens the midgame.
- Sparks had no sink. Five visible research projects now consume Sparks and Scrap.
- Global binary power could not express facility tradeoffs. Hubs now have capacity and overloads create readable, recoverable blackouts.
- A single wildlife frequency could not support conservation progression. Fox Flute and mature habitat add distinct Red Fox and Elk rules.
- Fixed visitor count and binary calm state could not support guest management. Capacity, archetypes, satisfaction, boredom, panic, shelters, and Tour Bus waves are now modeled.
- Always-visible grid/blast overlays made the world read as a debug board. They now appear contextually.
- Cross-shaped pipes ignored actual topology. Pipe arms now reflect neighboring conduits/source cells.
- A single transient notice obscured operational history. A persistent four-entry field log and active-operation card were added.
- Strict save-version equality rejected old progress. Version-1 migration now has explicit coverage.
- Objectives named goals but did not teach the underlying loop or expose their blockers. The Restoration Coach now explains purpose, controls, live state, and the next focused action.
- Disabled build/research buttons could not explain why they were locked. Pointer tooltips now remain available on disabled controls and report exact prerequisites, costs, power, placement, and interactions.
- Independent visitor decisions pulled the entire park toward the platform at once and ignored beacon positions. The platform now meters one admission every 0.9 simulation seconds, Open Viewing caps the group at six, Quiet Viewing caps and immediately trims it to four, and visitors use built beacons as real approach waypoints.
- Basin Certification previously returned the player to a mostly linear build
  checklist. First Reopening now forces a permanent land-use choice and
  recurring access, staffing, and risk-allocation decisions before expansion.
- Generic incidents could collide with the authored chapter and obscure
  causality. They now pause while First Reopening owns the operation rail.
- Restoration could have become a one-way failure spiral. Backlogs force
  closure, but Emergency Recovery restores play while preserving an
  attributable scar and ledger history.
- Steam infrastructure became passive after construction. Living Geothermal
  modes now create recurring local output, wear, ecological, tourism, power, and
  budget decisions.
- A single safe response would have flattened Build 2. Throttling, maintenance,
  relief, and automation now solve overlapping risks with different side
  effects and time horizons.
- Visitors remained a passive reward after reopening. Route load, queues,
  service coverage, permits, spending, and disturbance now create recurring
  public-access decisions.
- Crowd control could have become a single optimal low-cap toggle. Timed Entry,
  Conservation Passes, staffing priorities, shuttle waves, Quiet Viewing, and
  emergency closure solve overlapping access problems with different costs.
- A closure could have trapped the campaign. Evacuation clears demand and
  automatically enters a persisted, capacity-limited staged reopening.

## Unity UI V3 Polish Verification — 2026-07-26

The live Game view was compared directly with approved Figma Observe node
`20:5` and Build node `22:5`. The resulting Unity pass was visually inspected
in the current `1600x732` Game view in both Observe and Build states.

Verified outcomes:

- the old continuous left and right walls are replaced by floating navigation
  controls and discrete priority cards;
- top status height is 56 pixels at the reference scale and the bottom context
  region is a full-width 48-pixel strip;
- the Build Drawer uses four functional category tabs and full cards with icon
  tiles, purpose copy, exact cost, specialty, lock/affordability state, and
  selected feedback;
- shared panels and buttons use cached runtime nine-sliced rounded geometry,
  borders, shadows, and coherent interaction colors;
- Unity compilation completed with zero C# errors;
- EditMode: `51/51` passed;
- focused V3 shell contract: `1/1` passed;
- System Menu, Living Geothermal management, Controlled Public Access,
  active-surge priority, and expanded-campaign PlayMode checks each passed in
  isolated runs.

### Guide and tooltip disclosure polish

The follow-up pass was inspected in the live Game view and preserves the
existing `How To Play`, `Field Guide Card`, `Start Restoration`, `UI Tooltip`,
and `Tooltip Content` contracts.

Verified outcomes:

- the startup card is `720x500` and defaults to a three-step `Start Here` page;
- `Controls` and `Terms` are separate tabs instead of simultaneous prose
  columns;
- Pressure, Power, Habitat Health, and Park Renown use colored, shaped buttons
  with hover definitions and click-open field notes;
- the longest locked-build sample fits in a dynamic `336x64-228` tooltip;
- the tooltip retains rounded paper, border, shadow, semantic stripe, and
  12-pixel edge containment;
- the focused Guide/Coach/tooltip PlayMode contract passed `1/1`;
- Unity compilation completed with zero current C# errors.
- the repository static gate passed across 37 first-party C# files and five
  skill entrypoints, and `SampleScene` validation reported zero issues.

Final captures:

- `Docs/Validation/Captures/v3-guide-progressive-reference.jpg`
- `Docs/Validation/Captures/v3-guide-terms-reference.jpg`
- `Docs/Validation/Captures/v3-tooltip-compact-reference.jpg`

## Known Limitations

- No controller, touch, mobile, localization, accessibility, or broad device matrix was run.
- The 25-35 minute campaign target still needs a human 1x-speed balance pass; automated tests validate reachability and rules, not feel.
- Visitor and wildlife movement remains a deterministic lightweight waypoint
  presentation rather than a NavMesh crowd simulation. Build 3 route demand and
  admissions are authoritative, but physical path topology is still abstract.
- Weather now changes district wear and instability, but it does not yet alter
  every visitor, facility, or species rule.
- The current art is a cohesive procedural low-poly production prototype, not
  final authored art. Stylized low-poly, rather than voxel art, is now the
  approved direction for replacement assets.
- The V3 visual reference captures cover 1440x810 and 2560x1080. The 1280x720
  player startup was smoke-tested, but that resolution and 1920x1080 still need
  explicit visual inspection.
- The first-slice Build Drawer now has full cards, visible monogram tiles,
  purpose copy, exact costs, and readiness state. Authored pictograms and the
  approved Fraunces/Space Grotesk/Inter font assets are still a future asset
  production pass.
- The PlayMode fixture still carries campaign state between tests when the whole
  fixture is run as one alphabetical batch. All UI-contract, System Menu,
  Living Geothermal, Controlled Access, active-surge, and expanded-campaign
  checks pass when run in isolation; fixture-wide state isolation remains test
  infrastructure debt.
- Ludo was not callable from the active tool surface. Blender replacement seams remain intact, but systemic depth was prioritized over isolated authored meshes.
- The repository retains unrelated pre-existing package, URP, Aura, tutorial-image, and Editor-helper worktree changes. They were preserved.

## Recommended Next Pass

Run a human 1x pacing and balance pass across First Reopening, Living Geothermal
Operations, and Controlled Public Access, then implement Build 4 Rewilding:
derived habitat quality, species territories and migration, restoration
projects, welfare/population trends, competing access/protection goals, and
evidence-driven diagnosis.

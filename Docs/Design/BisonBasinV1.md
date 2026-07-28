# Bison Basin v1 Campaign

## Product Promise

Bison Basin is a compact park-management campaign where geothermal pressure is simultaneously a hazard, a utility, a habitat input, and the fuel for the final monument. The player should always be balancing at least two of these concerns:

`pressure -> power and lures -> guests and wildlife -> cash, prestige, Sparks, Scrap -> research and facilities -> Prismatic Apex`

The original three-view slice is preserved as onboarding. It now ends in Basin Certification rather than victory and opens a 25-35 minute restoration campaign.

## Onboarding Contract

The campaign objective remains the authoritative progression state. Presentation expands that same state into a Restoration Coach rather than maintaining a separate tutorial state machine.

Every one of the 19 steps provides:

- `WHY`: the system or strategic idea being taught;
- `DO THIS`: exact controls and success conditions;
- `LIVE CHECKLIST`: current counts, thresholds, connection, pressure, power, guest, wildlife, research, or Apex state;
- `FOCUS`: the appropriate build tool, Field Journal project, interaction mode, or field guide.

A fresh campaign opens a dismissible How to Play card. `H` reopens it and `C` opens the Field Journal. Hover tooltips remain available on disabled build and research buttons so lock and resource requirements are discoverable before the player can click them.

Tutorial dismissal is presentation-only and does not change save version `2`; returning players load directly into their saved campaign objective while a new restoration shows the guide again.

## Campaign Chapters

### 1. Commission the Basin

- Build outside the blast radius.
- Route four-way steam conduits.
- Commission a manual vent and Power Hub.
- Guide guests with two beacons.
- Activate Bison Bass and capture three Bison Views.
- Reach 36 prestige.

Reward: `$250`, `3` Conservation Sparks, `6` Voxel Scrap, two-star certification, Field Journal, live operations, and guest facilities.

### 2. First Reopening

Build 1 now intercepts the campaign at Basin Certification without renumbering
the legacy objective list. The player compares Visitor Ridge and Quiet Meadow,
commits one parcel, sets access, schedules one field crew, and prepares for two
forecast geothermal surges. Generic live operations pause until the selected
parcel is restored and certified.

The complete current contract is in
[FirstReopening.md](FirstReopening.md).

### 3. Broaden Conservation

- Power a Ranger Station.
- Research Fox Flute Calibration.
- Build and activate a Fox Flute.
- Document a Red Fox below 75 pressure with no more than four calm guests on the platform.
- Research Habitat Science.
- Mature a Bloom Vent by holding pressure from 45-75.
- Document returning elk.

Only one whistle frequency resonates at a time. Activating Fox Flute silences Bison Bass and vice versa.

### 4. Operate a Complete Park

- Power a Visitor Center and Rest Shelter.
- Keep power demand within capacity.
- Maintain visitor satisfaction and boredom through facilities and successful views.
- Click the Viewing Platform to switch between Open Viewing (six guests) and Quiet Viewing (four guests).
- Use Voxel Beacons as approach waypoints so guests arrive in staggered groups instead of crossing the park as one herd.
- Complete recurring field operations for cash, Sparks, and Scrap.
- Use Siphon Tanks to store high pressure and release it during low-pressure demand.

### 5. Charge the Prismatic Apex

The Apex unlocks after an elk view and 100 prestige. It costs `$420` and `8` Scrap, consumes three power, and charges only when:

- pressure is between 55 and 80;
- the grid is not blacked out;
- no guests are panicking;
- average satisfaction is at least 65;
- at least one Bloom Vent is mature;
- Bison, Red Fox, and Elk have all been documented.

Charge reaches 100, prestige reaches 140, and satisfaction remains at least 65 to earn the five-star ending.

## Build Catalog

| Structure | Cash | Scrap | Power | Purpose |
| --- | ---: | ---: | ---: | --- |
| Steam Pipe | 20 | 0 | 0 | Extends four-way connectivity |
| Manual Vent | 80 | 0 | 0 | Removes 35 pressure; 4-second cooldown |
| Power Hub | 120 | 0 | 0 | Supplies 4 power, or 6 with Reinforced Hubs |
| Viewing Platform | 150 | 0 | 0 | Guest and wildlife photo anchor; toggles Open (6) or Quiet (4) admission |
| Voxel Beacon | 40 | 0 | 0 | Adds an ordered approach waypoint for platform guests |
| Bison Bass Whistle | 100 | 0 | 0 | Attracts Bison; consumes steam |
| Ranger Station | 180 | 0 | 2 | Auto-vents at 82, or 78 with Ranger Dispatch |
| Fox Flute | 130 | 0 | 0 | Attracts Red Foxes; consumes steam |
| Bloom Vent | 160 | 0 | 1 | Grows habitat in the safe pressure band |
| Visitor Center | 240 | 0 | 2 | Adds six capacity and a spending multiplier |
| Rest Shelter | 120 | 0 | 1 | Reduces boredom and supports satisfaction |
| Siphon Tank | 220 | 4 | 0 | Stores 20 pressure above 60; releases 15 below 35 |
| Prismatic Apex | 420 | 8 | 3 | Whole-park mastery objective |

The kiosk reserves one power whenever a working Hub exists.

## Visitor Routing and Quiet Viewing

The platform admits one eligible visitor every 0.9 simulation seconds rather than pulling the whole park at once. Open Viewing holds up to six committed visitors. Clicking the built platform enables Quiet Viewing, immediately releases excess visitors back to the trail, and holds the group at four for the Red Fox rule. Clicking it again restores Open Viewing.

Visitors complete their current trail segment before approaching the platform. Built Voxel Beacons become real approach waypoints, ordered from the outer park toward the deck, so the player can shape a readable guest route instead of watching visitors cut directly across the lawn.

## Blueprint Lab

| Research | Sparks | Scrap | Effect |
| --- | ---: | ---: | --- |
| Fox Flute Calibration | 2 | 0 | Unlocks Fox Flute and Red Fox conservation |
| Habitat Science | 3 | 2 | Unlocks Bloom Vents and returning Elk |
| Reinforced Hubs | 0 | 4 | Raises Hub capacity from 4 to 6 and improves operating range |
| Ranger Dispatch | 3 | 3 | Earlier auto-venting and reduced eruption damage |
| Field Optics | 4 | 0 | Reduces photo dwell and cooldown; requires a Fox View |

Research and species records are presented in the Field Journal rather than hidden behind objective flags.

## Wildlife

| Species | Scenic rules | Reward | Conservation gain |
| --- | --- | --- | ---: |
| Bison | Active Bison Bass, safe platform, pressure below 95 | `$45`, 12 prestige, 1 Spark | 20 |
| Red Fox | Fox Flute, pressure at most 75, 1-4 calm guests | `$60`, 16 prestige, 2 Sparks | 20 |
| Elk | Mature habitat, pressure 35-75 | `$70`, 18 prestige, 2 Sparks | 20 |

Eruptions remove ten conservation status from every documented species and force wildlife to flee.

## Visitors

Visitors are Families, Photographers, or Naturalists. Each tracks boredom, satisfaction, panic, route progress, and photo state.

- Boredom rises while travelling.
- Rest Shelters reduce boredom and slowly recover satisfaction.
- Platform visits reduce boredom quickly.
- Perfect Views reduce boredom by 60 and add 18 satisfaction.
- Eruptions remove 20 satisfaction and add panic/boredom.
- Visitor Center capacity and Tour Bus operations add visible guest waves.

Tourist state, including satisfaction, boredom, position, route index, spawn
delay, platform visit/queue target, cooldown, waypoint progress, and panic, is
included in version-2 saves.

## Live Operations

Operations begin after certification and then cycle deterministically.

| Operation | Duration | Success | Reward |
| --- | ---: | --- | --- |
| Thermal Surge | 20 s | No eruption during increased generation | 4 Scrap |
| Tour Bus | 30 s | Satisfaction at least 60 | `$120` |
| Migration Window | 25 s | Capture any wildlife view | 2 Sparks |
| Ranger Inspection | 30 s | No eruption and average condition at least 80 | `$100`, 3 Scrap |

Failure never blocks progression; it only forfeits the bonus.

## Save Contract

- Save version is `2`.
- Scenario/content identity is `bison-basin` / `rewilding-1`.
- `foundation-1`, `first-reopening-1`, and `living-geothermal-1` remain explicit
  sequential migration sources; the schema version stays `2`.
- Existing `BuildKind` numeric values remain fixed; new kinds are appended.
- Structures also preserve stable definition ids and reject mismatched ids.
- Version-1 saves load through an explicit migration path.
- Early version-2 saves default missing scenario, parcel, mission, tick, and RNG
  foundation fields.
- All 19 legacy objective indices map to stable mission ids.
- Trailhead, Visitor Ridge, and Quiet Meadow parcel metrics persist.
- Simulation tick and deterministic RNG state persist for future forecasted
  events.
- A completed v1 vertical-slice save becomes a certified campaign and receives the certification grant once during migration.
- Structures preserve condition, cooldown, growth, stored pressure, and Apex charge.
- Research, species records, live-operation schedule/baselines, power state, park metrics, wildlife positions, and tourists persist.
- Connectivity and operational state are recalculated from authoritative structure state.

## Validation Targets

- No tutorial or research purchase can permanently soft-lock the park.
- Power overload is readable and immediately recoverable by reducing demand or adding capacity.
- Every spendable resource has at least one renewable source.
- Every scheduled failure has a recovery path.
- The full campaign can be completed from a fresh save without debug state.
- UI remains readable at 1280x720 and 1920x1080.
- EditMode covers deterministic rules, migration, and complete tutorial-catalog guidance; PlayMode covers runtime composition, the expanded catalog, wildlife, facilities, journal, fresh-guide/coach/tooltip behavior, and restart.

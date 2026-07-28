# Build 4: Rewilding — The Living Range

> Status: implemented on 2026-07-26; human 1x balance validation remains
>
> Player-facing surface: `Wildlife & Habitat`
>
> Content contract: `rewilding-1`
>
> Save schema: version `2`

## Player Promise

Visitor Ridge and Quiet Meadow are no longer static habitat meters. Together
they form one living range whose plants, water, cover, crossings, and wildlife
continue to change after the first Bison, Red Fox, and Elk journal entries are
complete.

The player chooses what each area is for, quiets trails long enough for ranger
work, repairs the limiting habitat, and watches animals breed, decline, or move
between the two ranges. Tourism still funds the work, but the most profitable
land use is not always the healthiest one.

The implemented recurring loop is:

`visitor access + geothermal care + season + stewardship goal`

`-> vegetation / water / shelter / connectivity / quiet / thermal safety`

`-> habitat health + species suitability`

`-> welfare + carrying capacity + population trend`

`-> migration, tourism, and the next restoration decision`

## Activation Gate

Rewilding begins automatically when all of the following are true:

- the Controlled Public Access Coach is complete;
- `Living Soil Study` (`HabitatScience`) has been researched;
- at least one Bison View has been recorded;
- at least one Red Fox View has been recorded;
- at least one Elk View has been recorded.

This gate ensures that Build 4 deepens known wildlife instead of introducing a
second, disconnected tutorial before the player understands the three species.

On activation, both areas begin on `Shared Landscape`. Their initial ecological
state is derived from the current saved park:

| Area | Vegetation | Water | Shelter | Connectivity | Invasive pressure |
| --- | ---: | ---: | ---: | ---: | ---: |
| Visitor Ridge | current Habitat Health minus 4 | 42 | 38 | 38 | 24 |
| Quiet Meadow | current Habitat Health plus 8 | 66 | 55 | 44 | 14 |

The initial estimated populations are:

| Species | Visitor Ridge | Quiet Meadow |
| --- | ---: | ---: |
| Bison | 4 | 2 |
| Red Fox | 1 | 2 |
| Elk | 1 | 3 |

Initial welfare is `54` in Visitor Ridge and `62` in Quiet Meadow. These are
population estimates, so fractional values are expected while the trend model
is running.

## Stewardship Goals

Each area has one persistent stewardship goal. Goals change both the habitat
and the tourism economy, so they are strategic land-use choices rather than
labels.

| Goal | Ecological effect | Tourism and capacity |
| --- | --- | --- |
| `Shared Landscape` | Small vegetation and shelter recovery; otherwise neutral | No modifier |
| `Scenic Welcome` | Bison gain `+4` suitability, but Red Fox and Elk lose `4`; route load erodes vegetation and shelter faster | `+10%` visitor income and `+2` visitor spaces |
| `Guard New Young` | `+8` species suitability, `+2` carrying capacity, faster vegetation and shelter recovery | `-4%` visitor income and `-1` visitor space |
| `Wildlife Refuge` | Red Fox gain `+10` suitability and other species gain `+6`; `+1` carrying capacity; faster vegetation, shelter, connectivity, and invasive recovery | `-8%` visitor income and `-2` visitor spaces |

Only one area may use `Scenic Welcome` at a time. The other area must remain a
quieter alternative for wildlife.

The combined tourism multiplier is clamped from `0.78x` to `1.18x`. Visitor
capacity adjustments from both goals are added together. Any active field
project temporarily removes one additional visitor space.

## Field Projects

All projects use existing Cash, Field Notes, and Salvage. Build 4 adds no new
currency.

| Field project | Cost | Crew time | Implemented result |
| --- | ---: | ---: | --- |
| `Read the Signs` | `$20 + 1 Field Note` | 10 seconds | Reveals exact limiting pressures for 60 seconds |
| `Reseed Native Meadow` | `$55 + 1 Field Note` | 25 seconds | `+18` vegetation, `+6` Habitat Health, `-2` Wildlife Stress |
| `Mend the Springline` | `$70 + 1 Salvage` | 30 seconds | `+20` water, `+4` shelter, `+3` Ground Safety, `+5` Habitat Health |
| `Restore the Underbrush` | `$45 + 1 Field Note` | 20 seconds | `-35` invasive pressure, `+10` vegetation, `+8` shelter, `+4` Habitat Health |
| `Open a Quiet Corridor` | `$90 + 2 Field Notes + 1 Salvage` | 35 seconds | `+35` target connectivity, `+25` neighboring connectivity, and lower Wildlife Stress in both areas |

Project benefits arrive throughout the crew timer. Habitat repair is therefore
visible, interruptible park work rather than an instant purchase.

`Read the Signs` may be performed while a route uses Open Entry. Every physical
restoration project requires the target route to use Timed Tickets or Quiet
Passes. `Open a Quiet Corridor` has the stronger requirement that:

- neither route uses Open Entry; and
- no shuttle wave is active.

Completing `Patient Observation` (`FieldOptics`) extends a field reading from
60 to 120 seconds and unlocks the population and habitat outlook. A field
reading without that research still reveals the current limiting pressure.

## One Shared Ranger Crew

Rewilding does not create a second crew pool. The same ranger crew is shared by:

- First Reopening land work;
- Geyser Care inspections and preventive care;
- habitat readings and restoration projects.

A habitat project blocks new First Reopening or Geyser Care assignments, and
those assignments block a habitat project. The blocker always names the current
work in player language.

This is a central Build 4 tradeoff: repairing a springline may leave a weakening
geyser uninspected, while emergency geothermal care may force habitat recovery
to wait through another wildlife check.

## Habitat Model

The habitat-health reading combines:

- existing Habitat Health at `22%`;
- existing Ground Safety at `10%`;
- vegetation at `18%`;
- water at `13%`;
- shelter at `13%`;
- connectivity at `12%`;
- quiet at `12%`;
- thermal safety at `10%`;
- invasive pressure as a `-10%` penalty;
- the current seasonal bonus.

### Quiet

Quiet begins at `100 - Wildlife Stress`. When Trails & Visitors is active:

- trail load removes `0.28` quiet per load point;
- Quiet Passes add `14` quiet;
- Open Entry removes another `8` quiet.

### Thermal safety

Pressure from `50%` through `70%` is the safest band. Every point outside that
band removes `1.5` thermal safety. Geyser instability removes another `0.20`
per point; High risk removes `10`, and Critical risk removes `18`.

At `85%` global pressure or High/Critical local geothermal risk, water and
vegetation also decline faster.

### Public access and natural change

- Open Entry lets route load erode vegetation and shelter while invasive growth
  accelerates.
- Quiet Passes improve vegetation and shelter and suppress invasive growth.
- invasive pressure rises naturally and rises faster on busy routes;
- connectivity slowly erodes without deliberate care;
- `Wildlife Refuge` is the strongest passive recovery goal.

An eruption removes `4` vegetation and `3` water from both areas, adds `3`
invasive pressure, removes `12` welfare from every territory, and removes
`0.15` estimated population from every territory. Recovery remains possible
through quieter access, safer geothermal operation, stewardship changes, and
field projects.

## Species Needs

All three species read the same land differently.

| Species | Strongest suitability drivers | Explicit early warning |
| --- | --- | --- |
| Bison | `32%` vegetation, `22%` habitat health, `18%` connectivity, `15%` thermal safety | Vegetation below `52` or connectivity below `45` |
| Red Fox | `34%` shelter, `28%` quiet, `18%` habitat health | Shelter below `48` or quiet below `52` |
| Elk | `30%` water, `20%` connectivity, `18%` habitat health, `18%` vegetation | Water below `52` or connectivity below `50` |

Every species also receives smaller contributions from the remaining relevant
conditions. Invasive pressure subtracts `0.08` suitability per point.

The UI names the limiting causes in park language:

- `unsafe geothermal heat`;
- `too many footsteps`;
- `thin native forage`;
- `a fading springline`;
- `too little cover`;
- `a broken wildlife crossing`;
- `hard seasonal weather`;
- `invasive growth`;
- `too many animals for the range`.

## Wildlife Checks, Population, and Recovery

A wildlife check occurs every `15` simulation seconds.

At each check:

1. welfare moves up to `12` points toward current suitability;
2. carrying capacity is recalculated;
3. population trend is recalculated;
4. each territory gains or loses one quarter of its per-minute trend;
5. one eligible migration may occur;
6. the Coach records whether all three species are steady or growing.

Base carrying capacity is:

`1 + floor(suitability / 15)`

`Guard New Young` adds `2`; `Wildlife Refuge` adds `1`; the final capacity is
clamped from `1` through `10`.

Population growth is centered on welfare `55`, reduced when a territory exceeds
carrying capacity, and clamped from `-1.2` through `+1.2` animals per minute. A
territory at zero population can begin returning at `+0.35` per minute once
welfare reaches `75`. This is the explicit recovery route for a species that
has left one area.

Trend labels use:

- `Growing` above `+0.08` per minute;
- `Declining` below `-0.08` per minute;
- `Stable` between those thresholds.

## Migration

Migration moves wildlife rather than deleting it when another area is clearly
better.

A species may migrate when:

- at least `0.75` animals remain in the source territory;
- the destination suitability is at least `8` points higher;
- average connectivity between both areas is at least `50`;
- the species is not inside its 30-second migration cooldown.

The transfer is the smaller of `1` animal or `25%` of the source population.
The visible migration state lasts `8` seconds so world feedback and the
management view can show the crossing.

Migration is both a recurring consequence and the fourth Coach lesson. It must
be attributable to the relative suitability and restored connection visible to
the player.

## Seasons

Each ecological season lasts `120` simulation seconds and follows the persisted
simulation tick.

| Season | Vegetation per second | Water per second | Habitat bonus | Habitat trend per minute |
| --- | ---: | ---: | ---: | ---: |
| `Spring Growth` | `+0.035` | `+0.022` | `+5` | `+1.2` |
| `High Summer` | `+0.008` | `-0.012` | `+1` | `+0.1` |
| `Dry Autumn` | `-0.012` | `-0.025` | `-4` | `-1.0` |
| `First Frost` | `-0.018` | `+0.004` | `-3` | `-0.55` |

First Frost reports `hard seasonal weather` as the limiting pressure whenever
shelter is below `60`.

The season and time remaining must remain visible in `Wildlife & Habitat`.
Seasonal decline is forecast pressure, not a surprise punishment.

## Restoration Coach

The five-stage Coach is derived from authoritative Rewilding state:

1. Give the two areas different stewardship goals.
2. Complete `Read the Signs`.
3. Complete any physical restoration project.
4. Restore enough connection and habitat to observe a migration.
5. Hold Bison, Red Fox, and Elk at Stable or Growing for two wildlife checks.

After stage five, wildlife remains a recurring management layer. The Coach
returns to the normal campaign instead of disabling Rewilding.

## UI Contract

`Wildlife & Habitat` should support the established
`glance -> hover -> inspect -> manage` disclosure ladder.

The management surface must show both area cards simultaneously. Each area card
owns:

- stewardship goal and its exact tourism/capacity tradeoff;
- Habitat Health, status, trend, and 30-second outlook;
- vegetation, water, shelter, connectivity, invasive pressure, quiet, and
  thermal safety;
- the limiting pressure after `Read the Signs`;
- active project, progress, remaining time, and shared-crew state;
- all five field-project actions with cost, time, effect, and exact blocker.

The species comparison must show:

- Bison, Red Fox, and Elk together;
- estimated total population;
- Visitor Ridge and Quiet Meadow territory populations;
- welfare;
- Stable, Growing, or Declining trend;
- suitability and carrying capacity by territory;
- primary territory and limiting pressure after a field reading;
- forecast population only when `Patient Observation` is complete;
- migration origin, destination, and remaining crossing time.

The normal HUD should not duplicate this table. It should surface only:

- the current season and next wildlife check when relevant;
- an active field project;
- a migration;
- the first declining species and one clear route to recovery;
- the active Rewilding Coach step.

## World Contract

World feedback must make the same state legible without becoming a second
simulation authority.

- Active project markers identify the crew, target area, and work progress.
- Vegetation, springline, underbrush, and corridor work should visibly improve
  the low-poly landscape throughout the timer.
- Migration should show moving tracks, a route pulse, or animal movement between
  the two areas for the full eight-second migration state.
- Territory presence should be readable around each species actor without
  requiring one rendered animal per estimated population point.
- Habitat warning colors must retain a label, icon, pattern, or world prop; color
  alone is insufficient.
- Authored Blender or Ludo assets must replace procedural props behind
  `RuntimeArtFactory` and actor contracts, never through simulation references to
  mesh hierarchy names.

## Save and Migration Contract

The JSON schema remains version `2`. The content contract advances sequentially:

`foundation-1`

`-> first-reopening-1`

`-> living-geothermal-1`

`-> controlled-access-1`

`-> rewilding-1`

A `controlled-access-1` save receives a default, uninitialized
`RewildingSaveState` and then begins normally when the activation gate is met.

The persisted state includes:

- initialization and tutorial flags;
- next wildlife-check tick;
- active project, target, start tick, completion tick, and completed count;
- wildlife-check, stable-check, and migration counts;
- both areas' stewardship goals and ecological components;
- invasive pressure and survey expiry;
- each species' population, welfare, trend, migration cooldown, and visible
  migration;
- all territory identities.

Restore code clamps bounded values, preserves future deadlines when valid, and
defaults expired timing safely. Save validation rejects unknown areas, duplicate
species or territories, invalid enums, non-finite values, and malformed active
projects.

## Game-Voice Examples

Good button:

> READ THE SIGNS — $20 + 1 FIELD NOTE — 10s

Good tooltip:

> The springline is fading. Elk follow reliable water and connected ground.
> Mend the Springline for $70 and 1 Salvage; the ranger crew will need 30
> seconds.

Good migration log:

> Elk followed the restored crossing from Visitor Ridge to Quiet Meadow.

Good decline alert:

> Red Fox are declining. Read the signs, quiet their range, or restore the
> missing habitat before the next check.

Good blocked-project message:

> Switch Quiet Meadow away from Open Entry before sending a restoration crew
> into the trail.

Avoid:

- `parcel suitability modifier`;
- `population tick failed`;
- `connectivity threshold unmet`;
- `assign ecology task`;
- unexplained internal enum or content-version names in normal play.

## Validation Checklist

### Deterministic EditMode

- [ ] activation requires Controlled Public Access completion, Living Soil
  Study, and all three documented species;
- [ ] initial area components and species populations match this document;
- [ ] only one area may use Scenic Welcome;
- [ ] all four goals produce their exact tourism, capacity, recovery,
  suitability, and carrying-capacity tradeoffs;
- [ ] every project spends the exact resources, runs for the exact fixed-tick
  duration, and applies its complete effect gradually;
- [ ] Open Entry blocks physical restoration but not Read the Signs;
- [ ] Quiet Corridor blocks on either Open Entry route or an active shuttle;
- [ ] First Reopening, Geyser Care, and Rewilding enforce one shared crew in both
  command directions;
- [ ] field readings last 60 seconds, or 120 with Patient Observation;
- [ ] Bison, Red Fox, and Elk prefer different implemented conditions;
- [ ] each season produces its implemented component and trend changes;
- [ ] carrying capacity, population growth, decline, zero-population return,
  and trend bands are deterministic;
- [ ] migration requires the `8`-point suitability gap, `50` connectivity,
  source population, and cooldown;
- [ ] an eruption applies the exact land, welfare, and population shock;
- [ ] the five Coach flags complete only from authoritative actions;
- [ ] capture/restore preserves active work, surveys, territories, migration,
  pulse timing, and tutorial progress;
- [ ] `controlled-access-1` migrates to `rewilding-1` without changing save
  schema version `2`;
- [ ] invalid Rewilding save data is rejected.

### PlayMode and Visual

- [ ] `Wildlife & Habitat` opens through the Coach and Manage navigation;
- [ ] both areas and all three species fit without clipping at `1440x810`;
- [ ] goal selection updates real tourism, capacity, and ecological readings;
- [ ] project buttons execute real commands and retain disabled-control
  tooltips;
- [ ] an active project visibly occupies the shared crew and progresses in the
  world and management view;
- [ ] a field reading reveals current causes, while the forecast remains locked
  without Patient Observation;
- [ ] migration is visible in the management view and world for eight seconds;
- [ ] a declining population creates one attributable priority card with a
  recovery action;
- [ ] the full EditMode and authored PlayMode baselines pass;
- [ ] `SampleScene` reports no missing scripts or broken prefabs;
- [ ] the repository static gate passes;
- [ ] a clean Windows x86_64 development build succeeds and the exact artifact
  smoke-launches without gameplay exceptions;
- [ ] a human 1x playthrough measures intervention frequency, project pacing,
  crew contention, seasonal readability, and whether more than one stewardship
  pattern is viable.

Automated checks prove rules and reachability. They do not establish final
campaign balance or fun.

### Current evidence

The 2026-07-26 implementation gate is recorded in
[Build 4 Rewilding Validation](../Validation/Build4RewildingValidation.md).
The focused Rewilding suites pass `9/9` EditMode and `1/1` PlayMode; the full
EditMode baseline passes `60/60`; scene validation, the repository static gate,
the Windows development build, standalone smoke launch, and a `1440x810` visual
inspection also pass. A human 1x balance playthrough remains intentionally open.

## Known Follow-Up Opportunities

- Replace single representative wildlife actors with low-cost herd and family
  group presentation without making GameObjects authoritative population.
- Add selected-animal Inspect cards that explain current need, territory,
  welfare, and response to the last player action.
- Tie individual wildlife-view frequency to a short-lived, attributable
  observation-pressure reading if Scenic Welcome remains too easy to exploit.
- Author area-specific springline, underbrush, reseeding, and corridor assets in
  Blender or Ludo and validate them under the actual isometric camera.
- Move hard-coded starting water, shelter, connectivity, and invasive values
  into authored scenario data when a second campaign needs different ecology.
- Tune the 15-second check and 120-second season cadence from human 1x evidence.
- Add multi-season grants, conservation partners, and verdict consequences in
  later builds without introducing them as a second Rewilding currency.
- Extend migration beyond the two-area Bison Basin graph only after the current
  cause-and-effect loop is proven readable.

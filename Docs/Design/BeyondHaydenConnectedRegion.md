# Beyond Hayden: Connected Region Activation

> Status: implementation contract
>
> Destination: Canyon Country, the first managed range beyond Buffalo Plains
>
> Spatial authority: the existing `LivingYellowstoneSystem` park-land save

## Player Promise

Read the damaged country beyond Buffalo Plains, choose how the park should
enter it, restore a continuous passage, and watch Juniper's herd and careful
visitor groups cross into the same living landscape.

This is not an area unlock or a second management board. Canyon Country is a
connected collection of authoritative Yellowstone lands. Each land remains one
selectable place for habitat, a natural feature, a trail, or a facility.

The repeated loop is:

`survey -> choose a passage -> restore connected ground -> extend ranger reach`

`-> wildlife crosses -> welcome limited visitors -> repair or close when worn`

## Why This Build Exists

The continuous map and 516 saved land records are already present, but only the
opening corridor is active. The shallow moment is therefore not missing map
size. It is that the wider park has no consequential work:

- dormant land cannot be surveyed or healed;
- route and habitat choices stop at the opening range;
- wildlife and visitors do not cross a meaningful regional boundary;
- damaged-to-lush art has too little active ground on which to tell a story.

This build strengthens the existing land, ranger crew, access, economy,
pollution, wildlife, visitor, save, Atlas, and dressing systems together.

## Opening Gate

Canyon Country becomes available after the chosen opening corridor reaches its
final named site. The player must be able to see and understand this gate in the
Restoration Map and LEAD Ranger Randy's guidance.

Surveying costs `$35` and `1 Conservation Credit`.

- Cash represents the field team's ordinary work.
- The Conservation Credit represents permission and ecological knowledge for a
  major range expansion.
- Failure to afford the survey is recoverable through the already-open visitor
  plan and wildlife documentation. The UI states the exact shortfall.

Surveying activates all `grand-canyon` non-lake lands already present in the
park authority. It does not create coordinates, load another scene, or reveal a
flat list of every land record.

## Passage Choice

After the survey, the player chooses one authored passage.

| Passage | Cost | Opportunity | Burden |
| --- | ---: | --- | --- |
| Scenic Rim | `$70` and `1 Credit` | stronger Scenic Appeal and visitor return | exposed ground wears faster under an Open Trail |
| Quiet Passage | `$50` and `2 Credits` | broader quiet-habitat recovery and easier bison movement | lower visitor return and one more land to restore |

Both passages begin beside the existing Buffalo Plains route and reach Canyon
Country through reciprocal saved trail edges.

### Scenic Rim

Six named lands form the visible working route:

1. Canyon Gate
2. Painted Turn
3. Lower Rim
4. Sunstone Shelf
5. East Rim Meadow
6. Antelope Watch

### Quiet Passage

Seven named lands form the visible working route:

1. Willow Gate
2. Raven Creek
3. Pine Shadow
4. Hidden Spring
5. Canyon Refuge
6. Juniper Crossing
7. North Refuge

Only these named route lands appear as management buttons. The surrounding
surveyed lands remain visible, saved, and ecologically active without becoming
a 26-button menu.

## Restoration and Visible Recovery

Named passage lands use the existing ranger work:

- Heal the Land;
- Lay a Ranger Trail;
- Raise a Field Station;
- Build a Quiet Shelter;
- Mend the Site.

Healing a passage land also sends a bounded recovery wave into nearby surveyed
Canyon Country. Adjacent damaged ground gains water, forage, shelter, quiet,
condition, and lower disturbance. Ground that crosses the recovery threshold
changes from damaged to recovering presentation.

This creates a growing connected landscape instead of isolated green hexes.
The simulation still records every land independently.

## Shared Movement Truth

Wildlife may choose only habitat connected to the currently reachable restored
land network. A high numerical habitat score beyond damaged or inaccessible
ground is not a valid destination.

The Cottonwood bison reach Canyon Country only when:

- restored habitat forms a continuous crossing from Buffalo Plains;
- the destination has enough forage, water, quiet, and condition;
- disturbance and pollution do not make the route unsafe.

Visitor groups use reciprocal trail edges. Once the new passage is connected,
they travel into Canyon Country under the existing Visitor Plan. Scenic Rim
produces more income and wear; Quiet Passage favors wildlife and slower,
guided access.

## Recovery Choices

Over-opening Canyon Country must not create an unrecoverable loss. The player
can:

- Keep It Quiet and allow condition, quiet, and forage to recover;
- move to Ranger-Guided visits for a middle path;
- Mend a worn named site;
- build a Quiet Shelter on connected ground;
- restore polluted land or offset infrastructure spatially.

The UI and field log state which land is worn, why wildlife stopped crossing,
and which recovery choices are currently valid.

## Player Guidance

Randy adds four concise beats after the opening corridor:

1. finish the passage out of Buffalo Plains;
2. survey Canyon Country;
3. choose Scenic Rim or Quiet Passage;
4. heal and connect the named lands until Juniper's herd crosses.

Every beat points to the Restoration Map and shows exact progress, cost, or
blocking cause. The game never asks the player to interpret internal region ids,
route masks, adjacency, or tile records.

## Persistence and Compatibility

Regional survey, passage choice, changed land state, route edges, active work,
access pressure, pollution, wildlife destinations, and movement counts persist
inside `LivingYellowstoneSaveState`.

The content contract advances to `regional-activation-1`. Saves from
`world-hex-construction-1` migrate additively:

- the existing seven managed lands remain exact;
- all dormant park land remains exact;
- Canyon Country begins unsurveyed;
- no passage is chosen;
- no currency is spent during migration.

Save schema remains version 2.

## Depth Score

| Category | Score | Evidence |
| --- | ---: | --- |
| Recurrence | 2 | access, wear, repair, habitat, and route use continue |
| Alternatives | 2 | two viable passages and three visitor plans |
| Tradeoff | 2 | income, Credits, quiet, wear, and habitat compete |
| Integration | 2 | land, crew, visitors, wildlife, economy, pollution, saves |
| Legibility | 2 | map state, dressing, routes, guidance, and field log agree |
| Recovery | 2 | closure, guided access, repair, shelter, and restoration |
| Evolution | 2 | use, pollution, and recovery change the best visitor plan |
| Testability | 2 | deterministic rules, migration, interaction, and movement |

Total: `16 / 16`.

## Definition of Done

- Survey activates the existing Grand Canyon land records without a second map.
- Both passage commitments are affordable, distinct, and persistent.
- At least 26 Canyon Country lands change visibly as recovery spreads.
- Named passage sites use reciprocal saved trail edges.
- Juniper's herd cannot choose unreachable habitat and can cross after the
  passage becomes healthy.
- Visitor groups travel into the connected range and create income plus wear.
- Pollution continues to reduce the same habitat and movement calculations.
- Randy explains the next physical action and the recovery path.
- New, migrated, and round-tripped saves validate.
- Focused EditMode and PlayMode evidence, the full suites, scene validation,
  a strict Windows build, and a smoke launch are recorded.

# Living Yellowstone Milestone

> Status: land authority complete; authored-route player flow superseded by
> open park planning on 2026-07-28
>
> Scope: authoritative Hayden Valley corridor, camera-local natural-detail
> streaming, park-wide dormant land authority, and the Buffalo Plains
> pollution/map-mode pass, plus Canyon Country survey and route activation

## Milestone Result

The north/south Hayden and Canyon passages described below are now the legacy
foundation beneath
[`OpenParkPlanningAndVisitorWays.md`](../Design/OpenParkPlanningAndVisitorWays.md).
They proved saved land, ecology, movement, and recovery, but their preselected
routes felt railroaded. Normal play now begins at South Gate and asks the
player to lay roads and trails freely across the same authoritative land.

The First Meadow now opens directly into one saved Hayden Valley range. The
player chooses the quiet northern wildlife corridor or the water-rich southern
wetland route, restores and connects six named sites, builds field facilities,
sets access, and watches guests and four wildlife groups respond to that same
state.

Slices 1 through 4 below are implemented at foundation scale. The first
world-scale rollout now activates Canyon Country using the dormant park land
without widening the management screen into hundreds of buttons.

## Why This Comes Next

Before this milestone, the prototype had two strong halves that did not share
one spatial truth:

- the park is one continuous Yellowstone-shaped hex landscape with authored
  dressing and moving wildlife;
- construction, access, habitat management, visitors, and saves still operate
  primarily on the older local Bison Basin grid.

That split makes the map beautiful but strategically quiet. A built tile can
change its presentation, and a herd can cross the park, but neither is yet
making a saved ecological or operating decision from the same world state.

That gap is now closed for the First Meadow, its first expansion corridor, and
the first 26-land connected region. The rest of Yellowstone can adopt the same
survey, authored-passage, recovery-wave, and connected-movement contract
without multiplying spatial authorities.

## Player Promise

Restore and open the first connected stretch of Yellowstone beyond the First
Meadow. Choose which landscape to reconnect, place field work and visitor
access directly on the land, and watch wildlife and guests respond to the same
routes, barriers, habitat, and policies.

The player chooses one initial expansion:

| Direction | Opportunity | Burden |
| --- | --- | --- |
| North: quiet wildlife corridor | stronger bison and elk movement, shelter, and long-term resilience | slower tourism return, longer crew travel, more forest upkeep |
| South: water and wetland route | scenic trail demand, geese, water recovery, and earlier visitor income | higher disturbance, fragile banks, queues, and seasonal access pressure |

Both choices must be viable. The difference should be visible in the landscape,
animal movement, visitor flow, finances, and work queue rather than only in a
summary modifier.

## Authoritative Tile Contract

Every playable corridor hex receives a stable coordinate and saved gameplay
state:

- biome and regional influence;
- discovery and stewardship status;
- natural, restoring, built, or damaged presentation state;
- habitat water, forage, shelter, quiet, thermal safety, and connectivity;
- access policy and visitor capacity;
- structure or field-project occupancy;
- route edges and barriers;
- maintenance condition and current crew work.

Simulation owns this state. `YellowstoneTileDressingLayer` reads it and swaps
replaceable art; it never becomes the save authority.

The local two-metre construction grid remains available only as a compatibility
adapter while old structures migrate. New corridor work resolves to stable
Yellowstone hexes and uses one shared placement/adjacency query.

## Connected Systems

### Restoration and construction

- Select a tile or connected cluster in the world.
- Preview cost, habitat effect, access effect, crew travel, and blocked rules.
- Commit field work or a compatible built dressing.
- Show work traces during restoration and a durable changed landscape after it.

### Trails, guests, and tourism

- Trails write edges to the same hex graph used by placement.
- Visitors choose reachable destinations rather than following a separate
  decorative route.
- Capacity, queues, spending, disturbance, and emergency closure derive from
  the path and access policy actually visible in the world.

### Habitat and wildlife

- Habitat quality aggregates from the occupied tile and connected neighbors.
- Bison, elk, fox families, and geese choose group destinations from water,
  forage, shelter, quiet, season, barriers, and recent disturbance.
- Map groups remain lightweight representative actors, but their anchors and
  destinations now come from deterministic simulation state.
- Large populations split among connected anchors instead of expanding one
  formation indefinitely.

### Operations and recovery

- The existing ranger crew pays travel time between assignments.
- Maintenance and damage attach to the tile or route that caused them.
- Closing a trail, restoring habitat, rerouting access, or accepting slower
  income are distinct recovery options.
- Existing Cash, Conservation Credits, and Salvage pay for the work; this milestone adds
  no currency.

## UI and World Feedback

The normal view remains the primary decision surface:

- hover or select a tile for one compact land card;
- color overlays show one question at a time: access, habitat, route load,
  maintenance, or wildlife movement;
- route previews show reachability and expected disturbance before commitment;
- herd markers show current destination and the strongest reasons for moving;
- the Park Atlas shows the same saved state at lower detail, never a second
  management board;
- the Restoration Coach introduces tile selection, a route tradeoff, and how to
  diagnose an animal avoiding the corridor.

Terminology must follow `Docs/Design/GameVoice.md`. Normal player-facing copy
should say land, range, trail, site, or route rather than tile id, parcel,
district, adjacency graph, or content contract.

## Implementation Slices

### Slice 1: saved land authority

Status: implemented.

- Add a world-tile state DTO keyed by `YellowstoneHexCoordinate`.
- Persist changed tiles and route edges with safe defaults for existing
  `yellowstone-foundation-1` saves.
- Expose read-only tile snapshots and commands through the existing simulation
  boundary.
- Drive natural/restoring/built/damaged dressing from snapshot state.

### Slice 2: one complete expansion choice

Status: implemented.

- Make the First Meadow and its north/south neighboring clusters selectable.
- Migrate restoration projects and a small compatible structure set.
- Add costs, crew travel, access policy, route building, and visible recovery.
- Prove both expansion directions without exposing the whole park.

### Slice 3: shared movement truth

Status: implemented for representative visitor groups and bison, elk, red fox
families, and Canada geese.

- Route visitors across saved edges.
- Replace fixed mammal presentation loops with deterministic habitat
  destinations.
- Give geese a managed role only if the southern wetland route creates a real
  recurring decision; otherwise keep them ambient.
- Make local and map wildlife proxies yield from the same group identity.

### Slice 4: streaming and rollout

Status: scale foundation implemented.

- Stream and pool authored natural dressing around local and travel camera
  radii.
- Keep the complete low-detail surface, route network, built landmarks, and
  herd presence visible in the Atlas.
- Profile the current 214-candidate dressing set before increasing density.
- Extend persistent land authority across all 516 eligible non-lake hexes and
  14 named regions without introducing a parallel spatial system.
- Keep only the seven opening-range sites active in the current management
  surface; dormant regional activation remains the next gameplay build.

### Slice 5: Buffalo Plains and infrastructure cost

Status: implemented at foundation scale.

- Reframe the opening range as Buffalo Plains, a connected collection of hexes
  guided by LEAD Ranger Randy.
- Make every eligible land hex capable of one natural composition while the
  camera streams only its local working set.
- Show bison as a 5–20 member representative herd and keep geese over lake
  habitat rather than thermal ground.
- Hide buried steamlines in Landscape mode and paint them only in Steamlines
  mode or during placement.
- Add saved pollution to every land hex, with Habitat Health and wildlife
  suitability consequences.
- Expose Pollution as a dedicated batched map mode and provide spatial cleanup
  through restoration, shelters, repairs, and Bloom Vents.
- Protect the first required Scenic Overlook from an economy softlock.

## Depth Score

| Category | Score | Reason |
| --- | ---: | --- |
| Recurrence | 2 | land, routes, habitat, and upkeep require repeated choices |
| Alternatives | 2 | north and south support different viable strategies |
| Tradeoff | 2 | ecology, income, access, travel, and maintenance compete |
| Integration | 2 | connects construction, crew, visitors, economy, ecology, wildlife, and saves |
| Legibility | 2 | the world and overlays show cause, forecast, and result |
| Recovery | 2 | closure, rerouting, restoration, and deferred growth remain available |
| Evolution | 2 | season, use, habitat, and movement change the best response |
| Testability | 2 | state, routing, persistence, interaction, and pacing can be measured |

Total: `16 / 16`.

The score identifies a strong vertical slice; it does not establish that the
loop is fun. Human playtesting remains required.

## Definition of Done

- The First Meadow and one chosen expansion corridor use saved world-tile state.
- The player makes a legible north-versus-south commitment with no dominant
  answer in the first 1x balance pass.
- Restoration, at least three compatible build/project kinds, and trail edges
  use stable Yellowstone coordinates.
- Visitors reach world-tile destinations over the visible route graph.
- At least two wildlife groups change destination because of habitat,
  disturbance, season, barrier, or player work.
- Local, travel, and Atlas views show the same authoritative land, routes,
  structures, and herd destinations.
- Saving outside the First Meadow restores exact changed tiles, paths,
  structures, habitat, and group destinations.
- A failed or over-opened corridor has at least two clear recovery choices.
- Focused deterministic, save-migration, PlayMode interaction, scene, build,
  smoke, performance, and human 1x pacing evidence is recorded.

## Completion Status

Implemented and automatically verified:

- saved six-site north and south corridor definitions on stable Yellowstone
  coordinates;
- restoration, ranger trails, field stations, quiet shelters, repair, shared
  crew work, condition, access, recurring income, disturbance, and recovery;
- visible visitor groups routed across connected sites;
- deterministic bison, elk, red fox family, and Canada geese destinations from
  habitat and disturbance;
- one world/Atlas/management snapshot authority with save round-trip and
  sequential content migration;
- park-wide dormant land authority for 516 eligible hexes across 14 regions,
  with exact migration of existing seven-site saves;
- camera-local and travel detail working sets, pooled authored variants, Atlas
  release, persistent built landmarks, and measured editor performance;
- Landscape, Steamlines, and Pollution map modes over one shared simulation;
- deterministic connected-infrastructure pollution, habitat and wildlife
  consequences, cleanup offsets, and additive save persistence;
- authoritative one-feature-per-land occupancy for new build-catalog
  construction, with buried Steamline co-location and legacy-save
  compatibility;
- an opening protected from the first-overlook cash softlock, with slower
  pressure escalation and faster map zoom;
- deterministic 1x route profiles showing both openings establish in 49.6
  seconds, with the north leaving more cash and the south producing a higher
  20-second return;
- an eight-beat Restoration Coach spanning the Hayden opening, Canyon survey,
  passage choice, route restoration, and Juniper's crossing;
- Canyon Country survey over 26 existing saved lands, with exact Cash and
  Conservation Credit costs;
- a six-site Scenic Rim and seven-site Quiet Passage with distinct tourism,
  wear, quiet-habitat, and recovery profiles;
- regional restoration waves into adjacent Canyon lands, connected visitor
  routing, and habitat-graph wildlife crossing;
- a Unity-native management surface with separate Buffalo Plains and Canyon
  tabs that never exposes the full park land list;
- full deterministic and PlayMode coverage, scene validation, a strict Windows
  development build, and standalone smoke evidence.

Still required before calling the entire park-scale promise complete:

- additional regional activations beyond Canyon Country;
- production-density damaged, overgrown, littered, recovering, and lush tile
  variants;
- a continuous camera-travel profile after final production-density vegetation,
  collider, and wildlife LOD are present;
- a human 1x north-versus-south pacing and fun verdict;
- authored production art for the route markers, facilities, visitors, and
  wildlife actors.

## Explicit Non-Goals

- full-park content density in the first slice;
- new currencies;
- a large building catalog;
- decorative species without management consequences;
- individual simulation agents for every animal or visitor;
- a separate Atlas simulation;
- Build 5 crisis events before the shared spatial loop is proven.

# Yellowstone World Foundation

> Status: implementation contract
>
> Milestone: Foundation Rework — The First Meadow
>
> Reference: the illustrated Yellowstone map supplied by the user on
> 2026-07-26

## New North Star

Geyser Gardens is a Yellowstone-scale restoration tycoon where the player
changes damaged land, watches wildlife return, and eventually decides how much
tourism and infrastructure that recovery can bear.

The opening promise is positive:

`observe the land -> restore something physical -> watch the world answer`

`-> welcome wildlife -> become attached -> share the place carefully`

Geothermal pressure remains an important park system, but it is not the
opening antagonist. The player first learns that Yellowstone is a living place
worth caring for. Risk arrives later as a consequence of ambition, visitor
growth, infrastructure, weather, and geothermal use.

## World Scale

The current `52 x 44` unit tabletop becomes one detailed local district inside
a much larger park.

- Authored park footprint: approximately `440 x 330` Unity units.
- One connected pointy-top hex field covers that footprint; regions are
  metadata and visual influences, not separate boards or levels.
- First detailed place: Buffalo Plains in Hayden Valley, formed from a
  connected collection of world hexes.
- Normal play camera: approximately `24-56` orthographic units so the player
  reads dozens of hexes and moving groups by default.
- Travel camera: up to `110` orthographic units while panning between regions.
- Park Atlas: a deliberate temporary overview, not the normal play scale.
- One Unity unit remains one authored world metre for asset consistency, while
  distances between Yellowstone landmarks are compressed for playability.

The player should never see the whole park during ordinary local play. Distant
mountains, steam columns, lake water, valleys, and forest silhouettes establish
that the active meadow is one place inside a much larger landscape.

## Yellowstone Layout

The first blockout follows the supplied map's relative geography rather than
attempting survey-grade GIS accuracy.

| Region | Approximate world position | Landmark role |
| --- | ---: | --- |
| Mammoth Hot Springs | `(-150, 120)` | pale terraces and north entrance |
| Gallatin Range | `(-92, 126)` | northwestern mountain silhouette |
| Norris Geyser Basin | `(-72, 62)` | branching steam landmark |
| Madison Valley | `(-126, 15)` | western river and travel corridor |
| Old Faithful | `(-112, -64)` | major southwest steam landmark |
| West Thumb | `(-38, -102)` | thermal shoreline |
| Yellowstone Lake | `(30, -66)` | largest navigational landmark |
| Hayden Valley | `(24, 12)` | First Meadow and first wildlife district |
| Grand Canyon | `(55, 68)` | warm rock cleft and waterfall |
| Mount Washburn | `(78, 108)` | central high landmark |
| Tower-Roosevelt | `(116, 90)` | northeast travel junction |
| Lamar Valley | `(154, 72)` | broad wildlife expansion region |
| East Entrance | `(185, -10)` | distant eastern gate |
| South Entrance | `(-2, -150)` | lake-river departure |

Roads, rivers, and trails connect these regions as readable leading lines.
Future playable districts can add authored detail to a cluster of world tiles
without moving its stable identity or park position.

## Continuous World Surface

The Yellowstone map is one world. It must not be presented as a collection of
floating regional islands, separate terrain discs, or scene-sized area boards.

- `YellowstoneContinuousMap` deterministically generates the complete clipped
  hex field from the authored park outline.
- Every tile has one stable axial coordinate, world centre, dominant regional
  influence, biome, and terrain height.
- Meadow, forest, highlands, thermal ground, canyon, and lake form one connected
  surface.
- Named places such as Hayden Valley, Lamar Valley, Old Faithful, and Mammoth
  remain stable navigation and simulation identities, but their edges blend
  across adjacent tiles.
- Ordinary tile seams are hairlines. Regional influence changes receive only a
  slightly stronger line.
- Policy, danger, ecological condition, selection, and construction previews
  may temporarily color borders. Borders must communicate state rather than
  imply walls.
- Roads, rivers, trails, labels, mountains, thermal landmarks, and local habitat
  art sit on the same surface.
- Atlas labels appear only at park-map zoom and disappear during local
  management.

The current implementation establishes the authoritative visual and lookup
surface. The established Bison Basin simulation still uses its local placement
grid. The next spatial milestone is to make world tiles authoritative for
full-park construction, access, habitat, ownership, and save data rather than
maintaining a second local-only spatial model.

## First Meadow Player Contract

The First Meadow precedes building, visitors, pressure management, and
scheduled crises on a new save.

The player arrives in damaged Buffalo Plains and meets the self-appointed LEAD
Ranger Randy. Randy introduces four world projects:

1. **Free Buffalo Creek** — remove the stones blocking the dry springline.
2. **Seed the Grazing Ground** — establish native grasses and meadow plants.
3. **Shelter the Winter Range** — restore cover around the meadow edge.
4. **Open Randy's Screened Path** — invite the first visitors only after the
   herd has settled.

The first three projects may be completed in any order. They require the one
visible ranger crew, but no cash or abstract resource. This opening teaches
care and world interaction before introducing economy.

Each project must:

- begin by clicking its physical location in the world;
- show the ranger travelling or working at the site;
- change form, color, motion, and sound throughout its short timer;
- produce a visible wildlife response before the next project is required;
- remain readable without opening a management modal.

### Response cadence

| Moment | Required response |
| --- | --- |
| First click | crew marker, work props, short confirmation |
| Within 3 seconds | water, plants, or shelter visibly begins changing |
| First project complete | tracks and distant wildlife signs appear |
| Second project complete | the first bison scouts enter the meadow |
| Third project complete | the full Cottonwood Herd arrives and settles |
| Trail complete | a small visitor group enters along the screened route |

The herd contains five recognizable presentation actors:

- **Juniper**, the matriarch;
- **Sage**, an adult bull;
- **Willow**, an adult cow;
- **Flint**, a yearling;
- **Pebble**, a calf.

These names and roles are presentation identity, not a second population
simulation. The authoritative First Meadow state owns how many herd members
have arrived and whether the herd is scouting, settling, or at home.

## World Response States

The meadow is built from layered states instead of one ambient decoration pass.

### Spring

- dry: pale stone, cracked ground, no water motion;
- recovering: a narrow mineral-blue channel grows through the site;
- restored: pooled water, wet banks, reeds, and a drinking point.

### Forage

- bare: exposed soil and sparse gray stems;
- recovering: green patches spread outward from the work site;
- restored: varied grass heights, sage, flowers, insects, and grazing behavior.

### Windbreak

- damaged: fallen logs and an open, wind-scoured edge;
- recovering: ranger work props and young shrubs;
- restored: clustered lodgepole pines, shrubs, logs, and calf-resting cover.

### Trail

- closed: an abandoned route and weathered barrier;
- recovering: ranger work, screening fence, and repaired surface;
- open: a narrow visitor line to a small overlook, separated from the herd's
  favored grazing and drinking space.

## Camera and Navigation

- WASD, arrows, and middle-mouse drag continue to pan.
- Mouse wheel continues to zoom.
- `Q` and `E` continue to rotate the management camera.
- `F` returns to the First Meadow.
- `Tab` toggles the Park Atlas overview.
- `V` cycles Landscape, buried Steamlines, and Pollution.
- Camera pan bounds cover the authored park, not only Bison Basin.
- Pan speed scales with zoom so crossing the park does not require minutes.
- Far clipping and atmosphere must preserve distant landmark silhouettes.

The Park Atlas is a spatial orientation tool. It may show the whole park, but
normal building and world interaction remain blocked while the atlas is open.

## Relationship to Existing Systems

- New saves complete the First Meadow before the original construction
  campaign becomes available.
- Existing saves migrate with the First Meadow marked complete; no established
  park is reset.
- The current Bison Basin simulation remains the detailed Hayden Valley
  district and retains deterministic authority.
- Visitors remain absent until the screened trail opens.
- The existing bison actor becomes the herd's lead actor after arrival; four
  lighter presentation actors create group scale.
- The Build Drawer may be opened during the meadow chapter, but construction
  controls explain that the ranger's first work is on the land.
- First Reopening's scripted surge chapter is no longer the product direction.
  It remains compatible with old saves while its content is reorganized into
  later, player-caused park events.

## Technical Boundaries

- `FirstMeadowSystem` owns deterministic opening state, Juniper's staged herd
  return, and save validation.
- `LivingYellowstoneSystem` owns saved per-hex pollution, habitat consequences,
  wildlife suitability, and cleanup.
- `ParkSimulation` exposes meadow commands and includes it in snapshots,
  tutorial selection, tick, capture, and restore.
- `YellowstoneWorldLayout` owns stable region identities and compressed park
  positions.
- `YellowstoneContinuousMap` owns the deterministic connected tile data,
  clipping, biome assignment, regional influence, and terrain height.
- `YellowstoneContinuousWorldRenderer` batches the complete field, light
  borders, roads, river, labels, and park-scale landmarks.
- `YellowstonePollutionOverlay` batches the pollution map-mode surface and owns
  no gameplay state.
- `YellowstoneOverworldView` is the composition seam for that renderer rather
  than a region-island generator.
- `FirstMeadowView` owns clickable restoration sites and layered response art.
- `ParkWorld` remains the command bridge and composition root.
- `RuntimeArtFactory` remains the authored-asset replacement seam.
- Simulation never inspects generated mesh names or hierarchy.

## Performance Contract

The map uses combined meshes and shared materials rather than one GameObject per
tile. It does not create dense vegetation across all `440 x 330` units.

- The full terrain field uses one renderer with six biome submeshes.
- Light tile and region borders use one additional batched renderer.
- Detailed vegetation exists only near the active district.
- Distant regions use clustered silhouettes and broad landforms.
- No per-frame full-scene searches.
- Meadow refreshes apply only when its snapshot changes materially.
- Later authored districts should use chunk visibility or LOD before adding
  production-density vegetation.

## Art Production Brief

The first improved asset package should contain:

1. lodgepole pine cluster in three silhouettes;
2. sagebrush and native meadow plant cluster;
3. mineral spring rock and reed cluster;
4. ranger tool cache and restoration work markers;
5. Yellowstone trail barrier and screened fence kit;
6. a stylized low-poly bison family reference and eventual rigged actors.

Every brief must request:

- stylized low-poly geometry;
- crisp, faceted silhouettes readable from an isometric camera;
- warm matte earth and vegetation colors;
- restrained URP-compatible materials;
- grounded pivots and real-world scale;
- no voxel, pixel-art, photoreal, or glossy toy treatment.

Scenario currently requires choosing a project before generation. Ludo callable
availability must be verified. Generated assets should enter behind the
existing art-factory and actor contracts only after in-Unity inspection.

## Depth Score

| Category | Score | Reason |
| --- | ---: | --- |
| Recurrence | 2 | observe, restore, and read wildlife response repeats |
| Alternatives | 2 | first-three project order changes the visible arrival |
| Tradeoff | 2 | one crew and later trail placement shape timing and space |
| Integration | 2 | land, wildlife, visitors, tutorial, camera, and future economy |
| Legibility | 2 | world form and behavior carry cause and consequence |
| Recovery | 2 | incomplete land can always be restored through another site |
| Evolution | 2 | wildlife arrival changes the best next action |
| Testability | 2 | state rules, world interaction, and response timing are assertable |

Total: `16 / 16`.

The score does not prove fun. Human validation must answer whether the player
notices each transformation, anticipates the herd, recognizes individuals, and
cares about opening the trail.

## Definition of Done

- A fresh game begins in the First Meadow with no visitors and no crisis timer.
- Yellowstone renders as one connected tile field with no floating region
  landforms.
- All six biomes and at least twelve regional influences occur in the connected
  field.
- Local play and the Park Atlas show the same terrain, roads, river, and lake.
- Atlas labels are legible in overview and absent at local zoom.
- The whole park cannot fit in the normal local camera.
- The player can pan to recognizable Yellowstone regions and return with `F`.
- `Tab` provides an intentional park overview.
- The first three world projects can be completed in any order.
- Water, forage, and shelter each transform visibly during work.
- Bison arrive as a five-member herd across the restoration sequence.
- The screened trail opens only after the herd settles.
- Construction remains unavailable until the meadow chapter completes.
- New meadow state saves and restores; old saves default complete.
- Focused EditMode and PlayMode coverage passes.
- The startup scene validates and a Game-view capture proves scale and response.

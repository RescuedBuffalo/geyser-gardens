# Yellowstone Tile Art and Herd Scale

Status: foundation contract and first production kit

## Critical separation: land is tiled, wildlife is not

Animals are never painted into a tile texture, baked into a tile mesh, or
owned by a built/natural tile variant. Tiles communicate land and construction
state. Wildlife is a separate moving presentation layer.

At park scale, each species is represented by one or more lightweight group
anchors travelling between habitat regions. Visible animals hold formation
around the anchor and animate locally; they are not one navigation agent per
population unit. When a group enters the detailed First Meadow zone at local
camera scale, the map actor yields to the existing interactive local proxy.
This prevents duplicate herds while retaining whistle, viewing, and scenic-zone
gameplay.

## The map unit

The continuous Yellowstone map uses pointy-top hexes with an 8.5 m radius.
Each tile is therefore about 17 m corner-to-corner, 14.72 m flat-to-flat, and
188 m² in surface area.

A tile is a **small simulation and construction unit**, not a visible diorama
base and not a whole district. Connected collections form named places such as
Buffalo Plains. Repeated natural features must compose across their hidden
boundaries, while each land still resolves one primary gameplay story:

- a sage meadow pocket;
- a lodgepole grove;
- a thermal spring edge;
- a ranger field station in meadow;
- a screened trailhead in forest;
- a quiet wildlife-viewing shelter.

The combined continuous terrain mesh remains the geographic authority. Tile
art is a dressing layer placed on top of it. A build changes the dressing; it
does not replace the terrain mesh, roads, river, borders, or regional identity.
This keeps the map seamless and prevents cracks between individually modelled
hex slabs.

## Tile presentation state

Every playable tile is expected to resolve to one presentation state:

| State | Visual meaning | Dressing behavior |
| --- | --- | --- |
| Natural | Undeveloped Yellowstone landscape | Biome-appropriate natural dressing |
| Restoring | Field work is underway | Natural dressing plus restrained work traces |
| Built | An operational project occupies the land | Swap to the matching built dressing |
| Damaged | The land or facility is impaired | Scarred or dormant variant, without changing terrain |

The visual identity is stable and data-driven: biome selects the natural
family, while project/build kind selects the built family. Presentation assets
are replaceable. Simulation and save data must never depend on mesh names,
children, material slots, or authored hierarchy.

Living Yellowstone now gives all 516 eligible land hexes a stable saved record,
while seven opening-range sites are active management. The next construction
milestone must make selected-hex occupancy authoritative for all new
construction; the compatibility two-metre placement grid is too fine and
allows multiple structures to collapse into one map hex.

## Composition and density budgets

Built tiles must still look like Yellowstone:

- primary structure: at most 30–35% of the readable footprint;
- retained native vegetation or exposed natural land: 40–60%;
- paths, service access, decks, and work edges: the remainder;
- tallest everyday landmark: about 4.5 m, except trees and intentional lookout
  features;
- dressing footprint: remain inside a 7.1 m radius so adjacent tiles do not
  visibly collide;
- no modelled hex side wall, terrain slab, or thick diorama base.

Every non-lake tile is eligible for natural presentation. Meadow and built
compositions can still swap per land, while Woodland uses deterministic
world-space sampling and combined meshes so trees flow across land boundaries.
Thermal compositions appear once per connected basin. Lake tiles carry one
continuous water surface and external shoreline rather than land dressing or
internal grid lines. Full rules live in
[`LandscapeCohesion.md`](LandscapeCohesion.md).

One authored dressing prefab should normally be one grounded combined mesh
with a small material set. Reuse meshes and materials. Avoid one GameObject per
grass blade, rock, or tree at runtime.

## Camera scale and LOD

The existing camera bands become an art budget:

| Camera band | Orthographic size | Presentation |
| --- | ---: | --- |
| Ground/local | below 56 | Full dressing and representative herd members |
| Travel | 56–110 | Simplified dressing; herds remain grouped silhouettes |
| Atlas | 110 and above | Terrain, routes, region labels, build landmarks, herd presence/direction |

The implemented natural-detail working set uses an 86-world-unit local radius
and 118-world-unit travel radius. Natural authored variants are pooled when they
leave the working set. Atlas uses a zero natural-detail radius, while managed
built sites and the three established landmarks remain. The cohesive Woodland
canopy follows those same bands and rebuilds only after meaningful camera
movement or a Woodland state change. A camera must move at least eight world
units or cross a band before the set is recomputed; movement updates are
throttled to 0.15 seconds.

The atlas communicates **where a herd is and where it is going** with a
scale-aware group silhouette and a small moving marker. At travel and local
scales, the actual low-poly animals become readable. Natural micro-dressing may
hide at atlas scale while built landmarks and moving wildlife markers remain
legible.

## Herd presentation

Population remains a simulation number. The player sees a representative
group led by one behavioral anchor; visible members use deterministic formation
offsets and inexpensive local motion. They do not each own pathfinding,
territory selection, save state, or ecology logic.

Local representative targets:

| Species | Visible group | Typical spacing | Notes |
| --- | ---: | ---: | --- |
| Bison | 5–20 per occupied range | about 2.0 m | 15–25% calves; broad loose wedge |
| Elk | 7–14 per occupied tile | about 1.5 m | long, flowing group with juveniles |
| Red fox | 2–4 per den/family group | about 1.2 m | Foxes are a family group, not a herd |

Large populations span connected habitat tiles. A single 17 m tile should
never contain thirty full-size bison. The local presentation budget is about
32 visible wildlife members per active region; additional population becomes
neighboring herd anchors, distant group silhouettes, or atlas markers.

For the current prototype:

- local bison, elk, and fox actors retain gameplay behavior and scenic-zone
  contracts, with inexpensive follower visuals when a group is present;
- a separate Yellowstone map layer owns park-scale route movement for bison,
  elk, and fox-family groups;
- Canada geese fly a visible V formation whose size changes by ecology season;
- bison, elk, and fox visibility/counts resolve from the existing First Meadow
  and Rewilding snapshots;
- geese are ambient seasonal presentation outside active stewardship, but
  Living Yellowstone gives the group a saved destination when a managed wetland
  provides enough water, quiet, forage, and shelter.

Current routes connect stable named regions. Future route selection should use
habitat quality, water, disturbance, season, adjacency, barriers, and player
decisions rather than fixed loops.

## First production kit

The deterministic Blender recipe in
`Tools/Blender/build_yellowstone_tile_kit.py` produces:

- `Tile_MeadowNatural`;
- `Tile_PineGroveNatural`;
- `Tile_ThermalNatural`;
- `Tile_RangerFieldStation`;
- `Tile_ScreenedTrailhead`;
- `Tile_QuietViewingShelter`.

Each asset is grounded, flat shaded, exported as GLB, retained as an inspectable
`.blend`, geometry-audited to JSON, and rendered from validation angles.
Runtime integration loads the imported models from
`Resources/YellowstoneTileArt` and falls back to palette-driven procedural
dressing when an authored model is absent.

## Depth scorecard

This pass is primarily an art/content and presentation foundation, so it does
not pretend to add a complete strategy layer by itself.

- core loop impact: 1 now, 2 once construction writes tile state;
- meaningful choices: 1 now, 3 when habitat/building trade-offs occupy hexes;
- persistence/progression: 0 now, 3 when tile state is saved;
- world reactivity: 3 because the same land visibly changes state;
- systemic interaction: 2 because biome and build family resolve appearance;
- replayability: 1 now, 3 with alternative layouts and adjacency;
- clarity: 4 because one tile communicates one land story;
- production risk: moderate, controlled by shared meshes, capped density, and
  procedural fallback.

The natural follow-up is not “more decorative tiles” alone. It is to make hex
selection, adjacency, ecology disturbance, visitor access, maintenance, and
restoration state converge on this same tile authority.

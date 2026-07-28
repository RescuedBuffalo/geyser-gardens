# Buffalo Plains Opening and Pollution

> Status: active product and implementation contract
>
> Date: 2026-07-27

## Player Promise

Yellowstone has been closed after years of climate damage, unmanaged tourism,
neglect, and failing infrastructure. The player is the new superintendent. The
job is to make the park healthy enough for wildlife to return, then welcome
only enough tourism to fund the next piece of conservation.

The opening loop is:

`read damaged land -> choose one repair -> watch the land answer`

`-> bring Juniper home -> open careful access -> fund the next recovery`

Geothermal engineering supports this loop. It is not a separate button-clicking
minigame and it must not demand attention every few seconds.

## Opening Chapter

The first managed place is **Buffalo Plains**. A place is a connected collection
of hexes; it is not one oversized tile. Each hex communicates one primary land
story or use:

- grassland, forest, water, thermal ground, or damaged habitat;
- a geyser, spring, or other natural feature;
- one restored habitat project;
- one visitor or ranger facility;
- one utility or conservation project.

The player normally sees dozens of hexes. Animals read as small moving groups at
that scale and become recognizable individuals when the camera moves closer.

**LEAD Ranger Randy** introduces the superintendent to the plains. “Lead” is a
self-appointed title; every ranger is simply a ranger. Randy gives one short,
physical instruction at a time and explains why it matters.

The first four acts are:

1. free Buffalo Creek;
2. seed the grazing ground;
3. shelter the winter range;
4. open Randy's screened path after the herd settles.

The player may complete the first three in any order. The land loses visible
garbage, dead growth, and abandonment as work progresses. Water, dense plants,
insects, trees, and animal behavior replace that damage.

## Juniper and the Herd

Juniper is the first bison reintroduced to the park, not a generic wildlife
counter. She leads the Cottonwood Herd into Buffalo Plains after the player has
personally repaired the habitat.

The simulation may continue to use population groups, but presentation must
support attachment:

- Juniper keeps a stable name and role;
- the nearby herd is visible as 5-20 moving bison, depending on population and
  camera scale;
- closer views reveal individual bodies and eventually life state;
- later health, breeding, poaching, aging, and death systems should refer back
  to known animals instead of replacing them with anonymous totals.

## Economy and Recovery

Two currencies carry the conservation-tourism tradeoff:

- **Cash** pays wages, maintenance, ordinary field work, and visitor services.
  Careful tourism is its main recurring source.
- **Conservation Credits** unlock ambitious recovery: new connected ranges,
  species searches, breeding and reintroduction programs, and major ecological
  projects.

The opening Scenic Overlook cannot softlock the player. Randy's reopening grant
covers the first required overlook if the player has already spent the visible
cash. Subsequent construction uses the real economy.

## Buried Steamlines

Thermal pipes are steamlines buried below the landscape.

- They do not replace a tile's visible natural or built composition.
- Normal Landscape mode hides them.
- Steamlines mode paints the routes and junctions over the land.
- Placement temporarily exposes the network even outside Steamlines mode.
- The pipe collider and network state remain available while its normal visual
  is hidden.

This keeps the landscape beautiful without making infrastructure strategically
free.

## Pollution

Steam infrastructure creates a local environmental burden. Each functional,
connected structure affects its nearest land hex and adjacent hexes.

Current relative sources:

| Source | Pollution role |
| --- | --- |
| Buried steamline | persistent low local leakage and construction burden |
| Relief Valve | concentrated venting burden |
| Geothermal Hub | moderate operating burden |
| Steam Reservoir | low contained burden |
| Prismatic Apex | moderate late-game burden |
| Bloom Vent | active pollution cleanup |

Pollution is saved per Yellowstone land hex from 0 to 100. It reduces Habitat
Health and makes a site less attractive to wildlife. Pollution mode renders
clear escalating ground bands; Landscape mode preserves the authored world.

The first offsets are intentionally spatial:

- restore damaged land;
- build or preserve Quiet Viewing Shelter habitat;
- repair damaged sites;
- use Bloom Vents where infrastructure concentration is unavoidable;
- route steamlines away from the healthiest migration and breeding ground.

This is a planning mechanic, not a periodic “clean pollution” button. Later
depth should add wetlands, native planting, ranger monitoring, maintenance
quality, seasonal plume movement, and species-specific sensitivity.

## Map Modes

`V` cycles three mutually exclusive questions:

1. **Landscape** — what exists here and what is alive?
2. **Steamlines** — where does buried geothermal infrastructure connect?
3. **Pollution** — which land is carrying the cost of that infrastructure?

Map modes must change what information is emphasized, never swap to a second
map or a separate simulation.

## Camera and Scale

- The default camera shows a meaningful collection of tiles, not one giant
  “area.”
- Mouse-wheel zoom responds quickly across local, travel, and Atlas scale.
- Bison can read as small brown pieces in a 5-20 member herd at management
  scale.
- Closer zoom reveals individual representative actors.
- `F` returns to Buffalo Plains; `Tab` remains the full Park Atlas.

## Implementation Boundaries

- `LivingYellowstoneSystem` owns per-hex pollution, Habitat Health effects,
  cleanup, wildlife suitability, and persistence.
- `SteamNetworkModel` owns connected infrastructure; pipes remain structures
  rather than visible land occupancy.
- `YellowstonePollutionOverlay` is a batched read-only presentation of saved
  pollution.
- `StructureView` hides or reveals underground infrastructure by map mode.
- `YellowstoneTileDressingLayer` owns replaceable natural and built art, not
  ecology.
- `FirstMeadowSystem` owns opening progress and Juniper's staged herd return.
- `ParkHud` and `LeftNavigationView` expose one current action and the three map
  questions in player language.

## Next Depth Gates

1. Add dense damaged/natural variants so every restoration visibly changes a
   full composition rather than only a marker.
2. Give Juniper persistent health, age, relationships, veterinary events, and
   breeding history.
3. Add species sensitivity, then make maintenance and habitat buffers
   recurring operating choices.
4. Activate the next connected range without introducing an “area tile” or a
   separate management board.

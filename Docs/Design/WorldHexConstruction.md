# World-Hex Construction

> Implemented: 2026-07-27
>
> Content contract: `world-hex-construction-1`

## Player Promise

Construction now happens on the same continuous Yellowstone landscape that
wildlife, restoration, pollution, and travel use. The player chooses one
visible piece of land, sees what already belongs there, and commits one primary
surface use.

This replaces new use of the two-metre prototype grid. That grid remains only
as a compatibility coordinate for structures loaded from older saves.

## Land Rules

Every solid Yellowstone hex has two deliberately different planning layers:

1. **Surface use** — at most one building, habitat project, or ranger field
   site can define the land.
2. **Buried route** — at most one Steamline can cross below that same land.

The buried layer is the only exception to one-feature-per-land occupancy.
Steamlines do not erase vegetation or consume the surface slot, but their
pollution still affects that hex and its neighbors.

The geyser and open water cannot be built over. Scenic Overlooks still respect
the geyser safety ring. Construction is limited to Buffalo Plains and land that
rangers have reopened through Living Yellowstone.

## Reciprocal Authority

The rule is enforced in both directions:

- a surface building blocks later habitat or field work on that ground;
- an active or completed Living Yellowstone project blocks later surface
  construction;
- a buried Steamline may coexist with either;
- removing a surface building releases the surface slot;
- removing a Steamline releases only the buried route.

Simulation state, not dressing or colliders, decides each conflict.

## Placement Language

Build mode now:

- snaps the cursor to the nearest Yellowstone land center;
- highlights the full land footprint instead of a tiny cell;
- reports `LAND READY` or a specific blocker;
- names the biome or ranger site;
- states whether the project claims the surface or stays buried;
- shows current local pollution before the player commits.

The UI does not introduce “hex,” “tile,” “parcel,” or grid-coordinate jargon.

## Network Rules

New Steamlines and geothermal structures connect across the six neighboring
Yellowstone lands. A surface conduit and buried Steamline on the same land
share connectivity. The old cardinal fine-grid network is evaluated separately
for legacy structures so existing campaigns retain their exact topology.

Both networks originate at the same geyser source and feed the same pressure,
power, condition, pollution, and structure systems.

## Persistence and Migration

Save schema remains version 2. `StructureState` adds:

- `HasWorldTile`;
- `WorldQ`;
- `WorldR`.

New structures set those fields and keep a derived `Cell` only for older
systems that still consume approximate world position. Saves from
`living-yellowstone-2` migrate to `world-hex-construction-1`; their existing
structures remain `HasWorldTile = false` and preserve their original grid
coordinates and connectivity.

Validation permits one surface structure and one buried Steamline at the same
Yellowstone coordinate, but rejects duplicate surface uses, duplicate buried
routes, lake coordinates, invalid land coordinates, duplicate ids, and all
previous malformed legacy-grid cases.

## Presentation

Surface construction changes the selected land to an occupied low-poly
footprint and places the interactive structure at the terrain height.
Demolition returns the land to the Living Yellowstone dressing chosen by its
ecology/project state.

Steamline objects remain hidden in Landscape mode and visible in Steamlines
mode. Pollution mode continues to read saved per-land pollution rather than
presentation objects.

## Next Art Gate

The occupancy and replacement seam is now authoritative. The next art pass
should replace the generic occupied footprint with authored, biome-aware
damaged, cleared, building, and recovering compositions while retaining the
same simulation coordinate and collision-free surface slot.

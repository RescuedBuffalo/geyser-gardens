# Landscape Cohesion

> Implemented: 2026-07-27
>
> Scope: derived natural-feature presentation; no save or simulation migration

## Player Promise

Yellowstone is still built from individually selectable lands, but repeated
natural features read as one place:

- neighboring water becomes one lake with a continuous shore;
- neighboring forest and highland land becomes one flowing woodland;
- thermal ground reads as a basin rather than one identical pool per land;
- borders describe a change in landscape, not the hidden construction grid.

The player can still select, restore, pollute, build on, and route through each
land independently. Visual cohesion never merges simulation ownership.

## Derived Feature Topology

`YellowstoneContinuousMap` derives five presentation features from the six
authoritative biomes:

| Biome | Landscape feature |
| --- | --- |
| Meadow | Meadow |
| Forest, Highlands | Woodland |
| Thermal | Thermal |
| Canyon | Canyon |
| Lake | Water |

Six-neighbor flood fill produces deterministic connected components for those
features. The components are read-only derived data. They are not saved and do
not replace the existing world coordinate, biome, region, occupancy, ecology,
or route authority.

## Surface and Boundary Rules

The complete terrain remains one combined six-material mesh.

- No line is drawn between neighboring lands in the same landscape feature.
- A restrained line separates different land features.
- Water-to-land edges use a dedicated warm shoreline submesh.
- The outside park edge remains the strongest boundary.
- Region changes do not cut a solid line through one lake or woodland.

Water tiles therefore share one level material surface and one external
shoreline instead of showing a hex around every piece of the lake.

## Flowing Woodland

The former `Tile_PineGroveNatural` per-land repetition is retired when the
authored lodgepole source meshes are readable.

`YellowstoneTileDressingLayer` now:

- samples a deterministic world-space lattice at `6.8` metre spacing;
- applies stable jitter, rotation, and scale without global random state;
- accepts samples from every visible natural Woodland land;
- uses mature, young, or wind-scoured authored lodgepole forms for Natural,
  Restoring, or Damaged land;
- excludes Built land so construction still clears its selected footprint;
- combines every visible tree by shared material into a few runtime meshes;
- rebuilds only when the camera crosses a streaming threshold or woodland
  presentation state changes;
- clears the canopy in the Park Atlas with the rest of natural micro-detail.

Because sampling is in world space rather than land-centred space, trunks and
crowns flow across hidden land boundaries. If the authored single-tree sources
cannot be read, the previous pooled pine-grove dressing remains the fallback.

## Thermal Accents

The authored thermal composition appears once at the derived centre of each
connected thermal basin rather than once on every thermal land. Broad thermal
color still comes from the shared terrain mesh.

## Performance Contract

- No per-tree GameObject is created.
- Visible trees are combined into one renderer per authored material.
- Runtime meshes use 32-bit indices and are disposed when rebuilt or destroyed.
- Natural detail retains the existing local, travel, and Atlas radii.
- Camera movement and land-state changes are the only rebuild triggers.

The inspected opening view held 97 authored trees across 32 Woodland lands in
four material batches.

## Compatibility

This pass changes presentation and derived queries only:

- save schema remains version 2;
- content contract remains `world-hex-construction-1`;
- world coordinates, placement, pollution, wildlife destinations, and routes
  are unchanged;
- wildlife remains a separate moving layer and is never baked into landscape
  meshes.

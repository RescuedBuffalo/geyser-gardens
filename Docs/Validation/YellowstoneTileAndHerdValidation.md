# Yellowstone Tile Dressing and Moving Herd Validation

> Date: 2026-07-27
>
> Unity: 6000.5.4f1
>
> Scene: `Assets/Scenes/SampleScene.unity`

## Outcome

The continuous Yellowstone map now has its first authored low-poly dressing
kit, and wildlife has been explicitly separated from tile art. Natural and
built dressing sits above the shared terrain mesh. Bison, elk, red fox
families, and Canada geese are moving group actors that travel across the park.
No animal is painted into a tile texture or baked into a tile model.

## Generated art

The two `gpt-image-2` reference sheets are preserved in:

- `Assets/GeyserGardens/Art/Generated/YellowstoneTileKit/References/YellowstoneTileKit_Concept.png`;
- `Assets/GeyserGardens/Art/Generated/YellowstoneTileKit/References/YellowstoneHerdDensity_Concept.png`.

Prompt lineage is recorded beside them in `References/README.md`.

`Tools/Blender/build_yellowstone_tile_kit.py` deterministically produced six
grounded, flat-shaded dressing-only assets. None contains a hex slab:

| Asset | Triangles | Materials | Approximate bounds (m) |
| --- | ---: | ---: | --- |
| `Tile_MeadowNatural` | 556 | 6 | 12.53 x 10.97 x 1.04 |
| `Tile_PineGroveNatural` | 840 | 5 | 10.97 x 9.51 x 5.75 |
| `Tile_ThermalNatural` | 436 | 5 | 11.08 x 8.56 x 1.08 |
| `Tile_RangerFieldStation` | 318 | 8 | 10.43 x 8.87 x 3.68 |
| `Tile_ScreenedTrailhead` | 636 | 7 | 12.99 x 9.78 x 4.61 |
| `Tile_QuietViewingShelter` | 378 | 7 | 9.95 x 9.93 x 3.48 |

Inspectable `.blend` sources, GLBs, JSON geometry reports, and seven-view
renders are retained under:

- `Assets/GeyserGardens/Art/Generated/YellowstoneTileKit/`;
- `Docs/Validation/GeneratedArt/YellowstoneTileKit/BlenderProduction/`;
- `Captures/GeneratedArt/YellowstoneTileKit/BlenderProduction/`.

Unity imported all six GLBs through glTFast. The original art integration
reported 213 natural instances plus three built landmarks. Living Yellowstone's
scale pass now exposes 214 natural candidates but holds only the camera-local
working set resident: 15 natural models plus three landmarks in the opening
view, and zero natural models plus three landmarks in Atlas.

## Runtime contracts

`YellowstoneTileDressingLayer`:

- keeps the continuous terrain, roads, river, and borders untouched;
- scatters natural biome dressing with deterministic density;
- exposes natural/restoring/built/damaged tile presentation state;
- swaps only the dressing model for built variants;
- streams natural micro-detail inside local and travel radii;
- pools released authored variants and does no stationary-camera rescans;
- releases natural micro-detail in the Park Atlas while landmarks remain;
- has a palette-driven fallback if an authored resource is unavailable.

`YellowstoneMapHerdLayer`:

- creates separate bison, elk, red fox family, and Canada geese actors;
- moves each group between stable named Yellowstone regions;
- derives bison/elk/fox counts and migration speed from existing campaign
  snapshots;
- renders five-to-ten bison, seven-to-fourteen elk, two-to-four foxes, and
  seven-to-fourteen seasonal geese without one navigation agent per animal;
- uses a loose mammal formation and a flying goose V formation;
- yields mammal rendering to interactive local proxies near First Meadow;
- adds a small scale-aware map marker at travel/Atlas zoom.

Canada geese remain seasonal representative actors outside Hayden. Inside
Living Yellowstone they now receive a saved managed destination from water,
quiet, forage, disturbance, and quiet-shelter state.

## Automated validation

| Gate | Result |
| --- | --- |
| Compilation and Console | passed; zero first-party errors |
| Focused EditMode | 2/2 passed, job `87bb2b1e3511474d988f5d9414fc452c` |
| Full EditMode | 68/68 passed, job `0f349faa518a4ed4aa621fece177d227` |
| Focused moving-herd PlayMode | 1/1 passed, job `36c2886eb2bc48f0b861b8d47ea3197e` |
| Full PlayMode | runner reached 13/15 authored cases; aggregate Quiet Viewing setup reported 0 visitors |
| Direct Quiet Viewing rerun | 1/1 passed, job `f699280f7fd04627b780a122e3795b83` |
| Scene validation | zero issues, missing scripts, or broken prefabs |
| Repository static gate | passed; 50 first-party C# files and 5 skill entrypoints |

The first focused PlayMode launch (`732858ca95ab497484f3d7a5c55d7d91`)
failed to initialize during a Unity domain reload; its immediate isolated
rerun passed. The full-suite Quiet Viewing result is the repository's known
shared-scene/aggregate bookkeeping behavior; the exact failed case passed
directly.

The global `git diff --check` still reports pre-existing trailing whitespace in
`ProjectSettings/PackageManagerSettings.asset:39`. This pass did not alter that
unrelated serialized setting.

## Visual evidence

- [Bison herd at travel scale](../../Captures/YellowstoneTileAndHerds/yellowstone_bison_herd_travel_final.png)
- [Canada geese flock at travel scale](../../Captures/YellowstoneTileAndHerds/yellowstone_geese_flock_travel_final.png)
- [All group locations at Atlas scale](../../Captures/YellowstoneTileAndHerds/yellowstone_all_herds_atlas_showcase_v2.png)

The travel captures verify actual animal geometry, group density, separation
from tile dressing, and the authored natural tile kit. At Atlas scale, animals
collapse toward group silhouettes and colored moving markers.

## Build and smoke

| Item | Evidence |
| --- | --- |
| Build job | `build-047feaf741` |
| Target | Windows x86_64 development, clean + strict + detailed report |
| Result | succeeded; 0 errors, 487 package/shader warnings |
| Duration | 44.76 seconds |
| Size | 202.17 MB |
| Artifact | `C:/Users/aidan/workspace/yellowstone-park/Builds/GeyserGardens-TileHerds-Dev/GeyserGardens.exe` |
| Smoke | exact executable remained alive for 12 seconds |
| Player log | `GeyserGardens-TileHerds-Player.log` |

The smoke log contains no gameplay exception, assertion, missing-reference, or
crash. It does contain the host's benign D3D12 info-queue query message and a
graphics ring-buffer advisory.

## Remaining work

- Replace procedural animal bodies with authored bison, elk, fox, and goose
  models while preserving the group-anchor contract.
- Extend saved habitat-driven destinations beyond the opening Hayden range so
  fixed regional loops become fallback presentation only.
- Split very large populations across connected herd anchors.
- Activate the dormant 516-hex saved land contract as connected regional
  projects without presenting it as a flat tile list.
- Add collider streaming, stronger vegetation instancing, and final wildlife
  LOD before multiplying dressing density beyond the present 214 candidates.
- Expand geese ecology only when later wetlands add recurring management
  consequences.

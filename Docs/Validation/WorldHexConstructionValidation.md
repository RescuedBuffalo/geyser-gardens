# World-Hex Construction Validation

> Validation date: 2026-07-27

## Automated Evidence

| Gate | Result |
| --- | --- |
| Unity compile | Passed; 0 compiler errors |
| Focused EditMode | 5 passed, 0 failed (`c37566d62d97488dad2336456e603e4d`) |
| Full EditMode | 87 passed, 0 failed, 0 skipped (`3c717800e99f4f7588569241a6178fe1`) |
| Focused placement PlayMode | 1 passed, 0 failed (`f084c63a2aff4e2d9d680f111de2259f`) |
| Buffalo Plains/runtime regression group | 6 passed, 0 failed (`4263c412ca33439c9d060d0a9353f3d2`) |

The focused deterministic tests prove:

- one surface use plus one buried route may share a Yellowstone land;
- duplicate surface uses and duplicate Steamlines are rejected;
- hex-neighbor geothermal connectivity reaches the source;
- Living Yellowstone projects and build-catalog structures reserve the surface
  reciprocally;
- version-2 save/load preserves new coordinates;
- `living-yellowstone-2` structures migrate as exact legacy-grid compatibility
  data.

The focused runtime test proves:

- `ParkWorld` places both layers on the selected Yellowstone coordinate;
- the structure view uses the authoritative land center and terrain height;
- the occupied dressing replaces the natural dressing;
- a second surface choice is blocked in the live Unity composition.

## Manual and Build Evidence

| Gate | Result |
| --- | --- |
| Scene validation | `SampleScene` clean; 0 issues, missing scripts, or broken prefabs |
| Visual QA | Live Game view at 1200x549 showed a land-scale placement highlight, `LAND READY`, surface-use forecast, and local pollution before placement |
| Strict Windows build | `build-77fb2f90d1`; forced all-asset compile followed by Windows x86_64 development, clean + strict, 0 errors, 202.29 MB |
| Standalone smoke | Exact player responsive at 1280x720 after 9 seconds; no exception/assertion/missing-reference/fatal/crash pattern |
| Runtime assembly SHA-256 | `448EB3AAA14B2B9522358C20216BE318E418BC220B45A5F826446357FABB9BB6` |
| Repository static gate | Passed; 56 first-party C# files and 5 skill entrypoints checked |

The aggregate PlayMode wrapper again exposed its known shared-scene ordering
problem: two tests that pass in the authoritative named runtime group observed
leftover state when all nineteen tests shared restart/teardown. The exact
six-test group passed after the final code, and the new placement test passed
both alone and inside that group.

## Captures

- [Surface build and buried route](../../Captures/WorldHexConstruction/world_hex_surface_and_buried_route-1.png)
- [Land-scale placement preview](../../Captures/WorldHexConstruction/world_hex_land_preview-1.png)

The standalone Player log also contained Unity's graphics ring-buffer capacity
warning on the local RTX 5090. It did not produce a managed exception, crash,
hang, or failed smoke gate; performance/graphics-buffer profiling remains a
separate optimization task.

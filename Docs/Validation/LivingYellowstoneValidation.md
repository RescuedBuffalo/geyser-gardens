# Living Yellowstone Validation

> Date: 2026-07-27
>
> Unity: 6000.5.4f1
>
> Content contract: `living-yellowstone-2`
>
> Save schema: version 2

## Validated Player Contract

After the First Meadow, the player can:

1. compare and commit either the north wildlife corridor or south wetland
   route;
2. select any of six named sites directly on the continuous map;
3. restore land, connect ranger trails, build a field station or quiet viewing
   shelter, and repair worn sites with the shared ranger crew;
4. choose Protected Range, Ranger-Guided Visits, or Open Trail access;
5. see connected visitor groups, income, disturbance, condition, built
   dressing, and wildlife destinations respond to that same saved state;
6. save and restore the exact route, projects, route edges, access, work,
   ecology, and bison, elk, red fox family, and Canada geese destinations;
7. retain one park-wide land contract covering all 516 eligible non-lake hexes
   and 14 named regions without showing dormant places as an opening menu.
8. cycle Landscape, buried Steamlines, and Pollution without leaving the shared
   world;
9. see connected geothermal infrastructure create saved local pollution that
   lowers Habitat Health and wildlife suitability, then offset it with
   restoration, quiet shelters, repair, or Bloom Vents.

A fresh campaign now begins in Buffalo Plains with LEAD Ranger Randy, names
Juniper as the first reintroduced bison, shows dozens of hexes at management
scale, keeps the Guide closed and simulation running, and protects the first
required Scenic Overlook from a cash softlock.

The northern and southern routes are separate viable data definitions. The
southern coordinates bend west around Yellowstone Lake instead of drawing a
route through the lake.

## Authority and Recovery

`LivingYellowstoneSystem` owns the corridor and the dormant park land around
it. It stores stable coordinates, region identity, managed activation,
reciprocal route masks, land/project state, access, habitat drivers, site
condition, disturbance, pollution, timers, crew work, and wildlife
destinations.

A fresh commitment creates 516 authoritative land records. Seven are managed
opening-range sites; 509 remain dormant. `living-yellowstone-1` saves with only
seven entries migrate by preserving those exact entries and filling the
remaining land from deterministic biome and region defaults. Lake hexes never
become buildable land.

Presentation remains replaceable:

- `LivingYellowstoneWorldLayer` renders sites, route segments, state feedback,
  built dressing, and lightweight visitor groups;
- `YellowstoneMapHerdLayer` moves representative wildlife actors toward saved
  destinations;
- `LivingYellowstoneManagementView` explains route, site, work, access,
  visitor, income, and habitat state;
- `YellowstoneTileDressingLayer` swaps art from snapshots and owns no gameplay.

Natural dressing now uses a camera-local working set. Local view uses an
86-world-unit radius, travel view uses 118, and Atlas uses zero natural
micro-detail. Released authored variants are pooled by asset name; built
landmarks remain resident. The streamer updates only after a view-band change
or meaningful camera movement, with a short throttle while moving.

Buried steamlines remain simulation structures but hide their renderers in
Landscape and Pollution modes. Steamlines mode paints the connected network.
`YellowstonePollutionOverlay` reads quantized pollution bands into one batched
four-submesh surface and owns no gameplay state.

Open access can wear a connected site into a damaged state. The player can
recover by protecting the range, choosing ranger-guided visits, restoring land,
or assigning repair work. The milestone adds no new currency.

## Automated Evidence

| Gate | Result |
| --- | --- |
| Unity compile | clean; 0 first-party errors after final opening, pollution, map-mode, camera, save, UI, and test changes |
| EditMode | 82 passed, 0 failed, 0 skipped; job `a2e46a2464694739a53a48e27eb251e5` |
| PlayMode, Buffalo Plains feature group | 5 passed, 0 failed, 0 skipped; job `4c7c930070a748ad97c7f9f35167d5cf` |
| PlayMode, fresh-campaign onboarding | 1 passed; job `7c0738f081484d209c1de9336b299f20` |
| PlayMode, bootstrap path | 1 passed; job `fc709d151526482aa22d12cafe503f0b` |
| PlayMode, scene restart | 1 passed; job `04a734a89bc74425b8af27257ecf999f` |
| PlayMode, First Meadow authored art | 1 passed; job `77399bed3ad643f8b989f7556c51009f` |
| PlayMode, expanded campaign surface | 1 passed; job `25608ff35f344ea7b57a3139b80e22c7` |
| PlayMode, fresh guide and tooltips | 1 passed; job `dbe74fb07c1642e0b2adbcb59139c4b0` |
| PlayMode, Quiet Viewing | 1 passed; job `667023b126b44221815ac434be8ad507` |
| PlayMode, First Reopening | 1 passed; job `7147f4dae2034333b71deb4eafcb3c17` |
| PlayMode, Priority Rail refresh | 1 passed; job `036db1275d754d48845f5911884a623a` |
| Scene validation | 0 issues, 0 missing scripts, 0 broken prefabs |
| Repository static gate | passed; 55 first-party C# files and 5 skill entrypoints checked |

There are now 18 authored PlayMode cases. Unity's aggregate wrapper is not the
authoritative verdict for this file: several historical cases deliberately
restart or mutate one shared scene, and aggregate teardown can overlap later
coroutines. The affected Atlas and surge tests pass in the exact named feature
group, while the fresh restart-sensitive onboarding case passes alone.

Living Yellowstone EditMode coverage includes:

- north and south connected-land definitions and different costs;
- ranger work order, restoration, reciprocal trail connection, and facility
  construction;
- open-access income and wear versus protected recovery;
- deterministic wildlife movement toward improved habitat;
- exact save round-trip and `yellowstone-foundation-1` migration;
- exact seven-site `living-yellowstone-1` migration into 516 land records
  without changing active routes or managed-site state;
- a deterministic 1x opening plan for both directions;
- rejection of invalid route masks and coordinates.
- connected-steamline pollution, Habitat Health and wildlife penalties, Bloom
  Vent cleanup, and exact pollution save round-trip;
- a zero-cash first-overlook path proving the opening grant prevents the
  tutorial softlock.

The runtime test proves that the management view and map share one range,
commitment changes the visible route from twelve candidates to six active
sites, wildlife receives an authoritative destination, ranger work begins, and
the management view does not pause the simulation.

The streaming runtime test proves that only a subset of natural candidates is
resident locally, a stationary camera does not keep scanning, Atlas releases
all natural detail while retaining three built landmarks, and returning local
reuses pooled models.

## Measured Streaming Profile

These are single-frame Unity Editor snapshots on the same machine and paused
opening-guide state. They are useful directional evidence, not a hardware
minimum-spec benchmark.

| Counter | Before | After | Change |
| --- | ---: | ---: | ---: |
| Resident natural dressing | 213 | 15 of 214 candidates | -93.0% |
| Triangles rendered | 192,149 | 181,457 | -5.6% |
| Vertices rendered | 300,046 | 276,692 | -7.8% |
| SRP Batcher draws | 1,060 | 977 | -7.8% |
| Shadow casters | 638 | 555 | -13.0% |
| CPU total counter | 1.708 ms | 1.626 ms | -4.8% |
| CPU render thread | 0.691 ms | 0.605 ms | -12.5% |
| GPU frame timing | 0.220 ms | 0.207 ms | -6.0% |

Atlas retained three built landmarks, held zero natural detail, and pooled the
15 local instances. After the idle fix, a stationary local view remained at
two total streaming refreshes instead of rescanning on a timer.

## Deterministic 1x Balance Evidence

The measured opening plan restores and connects two sites, raises one quiet
shelter, and enables ranger-guided access. Both routes complete at real 1x
simulation speed in 49.6 seconds and satisfy the Restoration Coach.

| Route | Cash after opening | Wildlife moves | Reach | Return / 20s |
| --- | ---: | ---: | ---: | ---: |
| North wildlife corridor | $461 | 1 | 3 regions | $9 |
| South wetland route | $447 | 1 | 2 regions | $11 |

The north preserves $14 more cash. The south earns $2 more each income cycle
and specifically makes restored wetland plus a quiet shelter attractive to
geese; the northern shelter produces the stronger fox response.

A further 180-second deterministic access profile showed:

| Route / access | Cash earned | Site condition | Disturbance | Wildlife moves |
| --- | ---: | ---: | ---: | ---: |
| North, ranger-guided | $73 | -3.24 | +10.80 | 1 |
| North, open trail | $102 | -13.50 | +43.20 | 2 |
| South, ranger-guided | $99 | -3.24 | +10.80 | 1 |
| South, open trail | $136 | -17.28 | +55.30 | 2 |

This establishes reachability and a measurable tradeoff. It is not a human
judgment that the timing, reward, or choices feel fun.

## Build and Smoke

| Item | Evidence |
| --- | --- |
| Build job | `build-4688d1e4e4` |
| Target | Windows x86_64 development player |
| Options | clean build, strict mode, detailed report |
| Result | succeeded in 64.15 seconds, 0 errors, 202.28 MB |
| Artifact | `C:/Users/aidan/workspace/yellowstone-park/Builds/GeyserGardens-BuffaloPlains-Pollution-Dev/GeyserGardens.exe` |
| Executable SHA-256 | `3F0C17085D75EFA926E91C6097DB4E05532B5986F4E3F7927E6A6413BC8C35F2` |
| Smoke | exact player alive and responsive at 1280x720 after 12 seconds |
| Log scan | no managed exception, assertion, missing reference, fatal error, stack trace, or crash pattern |

The smoke log is stored beside the external build as
`buffalo-plains-pollution-player.log`. Build output is intentionally outside
the repository. The build reported 488 warnings from imported Sentis shader
variants and zero build errors; no first-party C# error was present.

## Visual Inspection

The fresh opening was inspected live at 1692x774. The camera showed dozens of
continuous hexes around Buffalo Plains, dense streamed land dressing, the river
and nearby water, Randy and the four restoration sites, stable 28% pressure,
the Cash/Conservation Credits/Salvage bar, and Randy's single Step 1 action. The
Guide was closed and the simulation was running.

The live management surface was inspected at desktop resolution with:

- a compact route commitment comparison;
- a six-site list and selected-site habitat/condition card;
- large work actions with exact costs;
- three access choices;
- visitor and income summaries;
- four wildlife destinations, suitability, and movement reasons.

## Remaining Gates

This is a production-shaped vertical slice with a scale foundation, not
full-park completion.

- All eligible park land uses the new persistence contract, but only the first
  six-site Hayden corridor is active gameplay.
- New build-catalog construction now occupies authoritative Yellowstone land;
  only structures loaded from earlier saves retain compatibility-grid
  placement.
- Pollution has spatial planning and cleanup but not yet maintenance quality,
  seasonal plume movement, wetland buffers, or species-specific sensitivity.
- Final production-density vegetation, collider streaming, wildlife LOD, and a
  continuous camera-travel capture remain.
- Visitor groups represent route load; they are not full individual schedules.
- Wildlife populations remain abstract groups rather than one simulated agent
  per animal.
- Route markers, facilities, visitors, and wildlife still use replaceable
  low-poly prototype art.
- Deterministic 1x balance is measured; human pacing, clarity, and fun remain
  unmeasured.

# Beyond Hayden Connected-Region Validation

> Date: 2026-07-28
>
> Unity: 6000.5.4f1
>
> Content contract: `regional-activation-1`
>
> Save schema: version 2

## Validated Player Contract

After completing the opening Hayden route, the player can:

1. spend `$35` and one Conservation Credit to survey Canyon Country;
2. reveal all 26 existing Canyon lands without creating a second map or save
   authority;
3. compare and commit the six-site Scenic Rim for `$70` and one Conservation
   Credit or the seven-site Quiet Passage for `$50` and two Conservation
   Credits;
4. restore named sites, lay reciprocal ranger trails, build field facilities,
   set access, and recover from wear through the existing Living Yellowstone
   work loop;
5. see restoration spread from the authored passage into adjacent damaged
   Canyon land;
6. route visitor groups across the selected connected passage;
7. bring bison into Canyon Country only after a continuous restored and safe
   habitat path exists;
8. save and restore the survey, passage choice, projects, crossings, route
   edges, ecology, access, and all park land exactly.

LEAD Ranger Randy extends the opening guidance through survey, passage choice,
route restoration, and Juniper's first crossing. The management view exposes
only the authored six or seven passage sites, never the 516-land authority as a
flat list.

The authoritative design contract is
[`Docs/Design/BeyondHaydenConnectedRegion.md`](../Design/BeyondHaydenConnectedRegion.md).

## Authority and Persistence

`LivingYellowstoneSystem` remains the sole rule authority. The regional build
adds survey, approach, regional project, crossing, recovery-wave, visitor wear,
and habitat-reachability state to the same saved land graph used in Hayden.
`ConnectedRegionCatalog` contains stable Canyon route coordinates, names, and
costs.

`LivingYellowstoneWorldLayer`, `LivingYellowstoneManagementView`, visitor
groups, and wildlife actors only present the resulting snapshot. The Park Atlas
remains a camera mode over the same world.

`world-hex-construction-1` saves migrate additively to
`regional-activation-1`. Existing land and player resources are preserved,
Canyon Country defaults to unsurveyed, and save schema remains version 2.

## Automated Evidence

| Gate | Result |
| --- | --- |
| Unity compile | clean; 0 first-party compilation errors |
| Connected-region focused EditMode | 19 passed, 0 failed, 0 skipped; job `3164144a85d34b92aa094601c9ce4bf2` |
| Living Yellowstone plus connected-region PlayMode | 2 passed, 0 failed, 0 skipped; job `1427b88d58b349fc8fb3231ac9f2aae5` |
| Full EditMode | 95 passed, 0 failed, 0 skipped; job `3741b89d305d4cbf8cf2e0d73952e850` |
| Aggregate PlayMode | succeeded with 17 authored cases plus the project wrapper and no failures; job `6a848e50e6de46bf997227be6cbd7452` |
| Restart-sensitive PlayMode cases omitted by aggregate wrapper | 3 passed, 0 failed, 0 skipped; job `35f6fe2e1a3341c380547deaa90b9f30` |
| Total authored PlayMode coverage | all 20 cases passed across the aggregate and named restart-sensitive group |
| Scene validation | 0 issues, 0 missing scripts, 0 broken prefabs |
| Repository static gate | passed; 58 first-party C# files and 5 skill entrypoints checked |

Focused deterministic coverage proves:

- both authored passage catalogs are contiguous and stable;
- survey is blocked before the opening route reaches Canyon Country;
- survey and both approach costs use the existing Cash and Conservation Credit
  ledger;
- surveying activates exactly 26 existing Canyon lands;
- both approaches can be fully restored and connected;
- recovery reaches Canyon land outside the named passage;
- bison cannot teleport across unrestored land and can cross once habitat is
  connected;
- survey, approach, projects, crossings, and all land round-trip exactly;
- the previous content contract migrates to an unsurveyed regional default.

PlayMode coverage proves that the survey and approach actions are available
through the real HUD, the Canyon tab exposes the selected authored passage, the
summary reports the choice, and the world markers read the same state.

The historical PlayMode file deliberately restarts and mutates one shared
scene. Unity's aggregate wrapper returned 17 authored tests and its project
wrapper, omitting three known restart-sensitive cases. Those exact three cases
passed together in the named follow-up job; no failed authored case is hidden by
the split.

## Build and Smoke

| Item | Evidence |
| --- | --- |
| Build job | `build-0df609473a` |
| Target | Windows x86_64 development player |
| Options | clean build, strict mode, detailed report |
| Result | succeeded in 29.88 seconds, 0 errors, 202.33 MB |
| Warnings | 487 imported/render-pipeline warnings; no build error |
| Artifact | `C:/Users/aidan/workspace/yellowstone-park/Builds/GeyserGardens-BeyondHayden-Dev/GeyserGardens.exe` |
| Executable SHA-256 | `3F0C17085D75EFA926E91C6097DB4E05532B5986F4E3F7927E6A6413BC8C35F2` |
| Runtime DLL SHA-256 | `18FE693E45868EB766020FF42E6EAAD676270D1765CFCD0E02DC54A6AFCA02CB` |
| Smoke | exact player alive and responsive at 1280x720 after 12 seconds |
| Log scan | 0 exception, assertion, missing-reference, fatal-error, stack-trace, crash, or build-failure matches |

The smoke log is stored beside the build as
`beyond-hayden-player.log`. Build output remains outside the repository.

## Visual Inspection

The first three Scenic Rim sites were restored and connected in a seeded live
session. Visual inspection confirmed:

- Canyon Country reads as one continuous damaged ochre landscape rather than a
  detached region board;
- green recovery follows the route and changes neighboring land;
- the opening Hayden route, river, forest, and Canyon remain spatially
  continuous;
- regional markers are small management-scale pins rather than land-sized
  discs;
- the Restoration Map separates Buffalo Plains and Canyon into clear tabs;
- the Canyon list contains named passage sites, exact costs, route progress,
  recovering-land count, and Juniper's crossing status.

Durable captures:

- `Captures/beyond-hayden-restoration-map.jpeg`
- `Captures/beyond-hayden-ui-and-world.jpeg`
- `Captures/beyond-hayden-world-local.png`
- `Captures/beyond-hayden-world-small-markers.png`

## Remaining Gates

This validates system reachability, interaction, persistence, presentation,
build health, and standalone startup. It does not establish that the route
costs, work duration, recovery speed, tourism return, or Juniper crossing feel
fun at human 1x play.

Before Build 5, the highest-value remaining gates are:

- replace procedural Canyon damage and recovery with production-density
  low-poly overgrowth, litter, erosion, cleared land, and lush habitat variants;
- run human 1x pacing and clarity passes for both Scenic Rim and Quiet Passage;
- profile a continuous camera journey after final vegetation, collider, and
  wildlife LOD density is present;
- replace prototype route markers, facilities, visitor groups, and wildlife
  representatives with final authored art.

# Yellowstone World Foundation Validation

> Date: 2026-07-26
>
> Unity: 6000.5.4f1, Windows Editor, URP
>
> Startup scene: `Assets/Scenes/SampleScene.unity`

## Scope

This report covers the Yellowstone-scale overworld, camera navigation, First
Meadow opening, visible habitat transformation, staged Cottonwood Herd return,
new-save gate, old-save migration, tutorial rewrite, and art-production brief.

## Automated Evidence

| Gate | Result |
| --- | --- |
| Unity compilation | passed with no first-party errors |
| Focused First Meadow EditMode | 6 passed, 0 failed, job `7bbe19deabe240b6bce071b350b88bd6` |
| Full EditMode | 66 passed, 0 failed, job `918b2d48c6e94d7a963da62e5a74aad1` |
| Affected legacy PlayMode paths | Bootstrap, First Reopening, Fresh Campaign, and priority-rail paths passed directly |
| Aggregate PlayMode discovery | 12 cases discovered; the Unity runner still misattributes one shared-scene visitor-capacity assertion even though `ExpandedCampaignSurface_RendersFacilitiesWildlifeAndJournal` passes alone in job `b312ddf07f2c42d58c1487f7a3c095af` |
| Save compatibility | `rewilding-1` migration marks the First Meadow complete and advances content to `yellowstone-foundation-1` |
| Windows development build | succeeded, job `build-b401eb32f0`, 0 errors, 200.84 MB |
| Standalone smoke | `GeyserGardens.exe` remained responsive after 8 seconds; Player log reached input and scene initialization with no managed exception |

The aggregate PlayMode bookkeeping issue is not presented as a clean pass. It
is a known shared-scene runner behavior already documented in the repository.
The exact source test and all directly affected opening paths have passing
named-test evidence.

Build artifact:

`C:/Users/aidan/workspace/yellowstone-park/Builds/GeyserGardens-YellowstoneFoundation/GeyserGardens.exe`

## Visual Evidence

- `Captures/yellowstone-foundation-guide-2.png`: rewritten scan-first opening
  guide and restoration coach.
- `Captures/first-meadow-final.png`: local Hayden Valley view with four physical
  field signs, damaged landscape layers, and no opening visitors.
- `Captures/yellowstone-atlas-final.png`: park-scale silhouette, regional
  landforms, road graph, Yellowstone Lake, river, and tiny local meadow.

The visual pass proves the required scale break: the First Meadow is a small
district inside the park and the whole park no longer fits the ordinary local
camera. It also makes the remaining weakness explicit. The regional map is a
production blockout, not a convincing final Yellowstone landscape. Region
labels, landmark silhouettes, forest massing, road hierarchy, and lake shape
need authored assets and an Atlas-specific presentation pass.

## Interaction and Rule Checks

- a fresh `ParkWorld` explicitly opts into the First Meadow opening;
- construction and visitors remain unavailable until it is complete;
- spring, forage, and windbreak can be selected in any order;
- a second simultaneous crew project is rejected;
- the Screened Trail rejects early activation;
- project progress and remaining time round-trip through save state;
- the second habitat completion returns two scouts;
- the third habitat completion returns five herd members;
- trail completion releases the existing management campaign;
- `F` returns to the meadow and `Tab` toggles the Atlas;
- world interaction is ignored while the Atlas is open.

## Asset Tool Status

- Scenario connected and exposed two projects: `the-long-watch` and
  `Default Project`.
- Scenario requires an explicit user project choice before generation, so no
  generation job was submitted.
- The Ludo Unity plugin is present, but no callable Ludo MCP tool surfaced in
  this run.
- Production-ready briefs were added at
  `Docs/Art/YellowstoneAssetGenerationBriefs.md`.

## Remaining Human Checks

1. Complete all four meadow projects at 1x speed and judge whether each change
   becomes obvious within three seconds.
2. Decide whether the Cottonwood Herd's arrival creates enough anticipation and
   attachment.
3. Inspect `Tab` and `F` at the target 1440x810 and 1920x1080 resolutions.
4. Choose the Scenario project, generate the First Meadow Habitat Kit first,
   and compare it against the procedural fallback in the local camera.
5. Give the Atlas its own label, icon, fog, and region-selection presentation
   after the authored landmark kit exists.

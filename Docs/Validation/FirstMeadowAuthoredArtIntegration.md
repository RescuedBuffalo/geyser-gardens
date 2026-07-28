# First Meadow Authored Art Integration

> Date: 2026-07-27
>
> Scope: Blender production variants, Unity import, restoration-state swapping,
> runtime fallback, visual QA, and focused PlayMode coverage

## Outcome

The First Meadow now uses authored low-poly art for its three restoration
projects. Water, forage, and shelter change visibly in the world while the
player works:

- the mineral spring swaps from dry stone and dust, through a blue trickle, to
  a restored pool with reeds;
- sparse grass gives way to recovering and healthy native meadow clusters;
- young lodgepole pines grow into a mixed mature and wind-scoured windbreak;
- fallen logs remain as calf cover and habitat structure.

The procedural trail, herd, and rest of the Yellowstone blockout remain in
place. If any required prefab cannot load, `FirstMeadowView` keeps the complete
procedural habitat presentation and logs one warning.

## Production Assets

`Tools/Blender/build_first_meadow_asset_kit.py` is the deterministic Blender
5.1 recipe. It keeps modular `.blend` sources for editing, exports one mesh per
GLB for a predictable Unity renderer contract, produces seven review views per
asset, and writes machine-readable audit reports.

| Runtime asset | Triangles | Materials | Unity use |
| --- | ---: | ---: | --- |
| `MineralSpring_Dry` | 536 | 4 | Initial spring |
| `MineralSpring_Recovering` | 642 | 7 | Work in progress |
| `MineralSpring_Restored` | 842 | 8 | Flowing, planted spring |
| `NativeMeadow_Sparse` | 468 | 7 | Early forage |
| `NativeMeadow_Recovering` | 988 | 8 | Mid-restoration forage |
| `NativeMeadow_Healthy` | 1,770 | 8 | Healthy forage |
| `LodgepolePine_Young` | 808 | 4 | Early windbreak |
| `LodgepolePine_Mature_Optimized` | 1,328 | 4 | Restored windbreak |
| `LodgepolePine_WindScoured` | 1,168 | 4 | Restored silhouette variety |
| `LodgepolePine_Fallen` | 172 | 3 | Shelter and deadwood |

Two additional review assets preserve the Scenario lineage:

- `LodgepolePine_Mature_Clean` removes the detached 27-triangle speck from the
  accepted Scenario pine and retains its 10,804-triangle hero silhouette;
- `NativeMeadowCluster_Grounded` closes the accepted Scenario meadow underside
  with a soil plug, but remains a higher-cost review candidate at 7,440
  triangles.

Source, export, and report locations:

- editable sources:
  `Assets/GeyserGardens/Art/Generated/YellowstoneFoundation/FirstMeadowHabitatKit/BlenderSource/`;
- one-renderer GLBs:
  `Assets/GeyserGardens/Art/Generated/YellowstoneFoundation/FirstMeadowHabitatKit/Processed/BlenderProduction/`;
- machine reports:
  `Docs/Validation/GeneratedArt/FirstMeadow/BlenderProduction/`;
- Blender review renders:
  `Captures/GeneratedArt/FirstMeadow/BlenderProduction/`.

## Unity Contract

The ten runtime wrappers live in:

`Assets/GeyserGardens/Resources/FirstMeadowArt/`

Every wrapper is grounded and resolves to one renderer. The final restored
First Meadow authored layer has 23 enabled renderers: one spring, twelve meadow
clusters, seven standing pines, and three fallen logs.

`FirstMeadowAuthoredArt.TryCreate` loads the full set once and refuses a partial
replacement. `FirstMeadowView.Refresh` then drives authored state from the same
persisted spring, forage, and windbreak progress used by gameplay. No
simulation, command, objective, or save-schema change was required.

The isolated review scene is:

`Assets/GeyserGardens/Art/Review/FirstMeadowProductionArtReview.unity`

## Evidence

| Gate | Result |
| --- | --- |
| Blender generation | 12/12 assets exported with seven-view audits |
| Unity production review scene | 0 issues, 0 missing scripts, 0 broken prefabs |
| Unity `SampleScene` | 0 issues, 0 missing scripts, 0 broken prefabs |
| Runtime resource audit | 10/10 prefabs, one renderer each |
| Focused authored-art PlayMode test | 1 passed, 0 failed (`2aad6373970445c5b829a75509143662`) |
| Direct Quiet Viewing regression | 1 passed, 0 failed (`22e9f86e139d4013b6d97d9ce483df12`) |
| Repository static gate | 45 first-party C# files and 5 skill entrypoints passed |
| Windows development build | `build-3388490470`, 0 errors, 201.8 MB |
| Standalone smoke | Exact development player responsive at 1280x720 after 12 seconds; no managed exception or crash pattern in its log |
| Unity console | 0 first-party gameplay or compilation errors; build output contains third-party Unity AI/Sentis shader warnings |

The full-suite PlayMode aggregate retains the existing shared-scene runner
problem: it reports the visitor-capacity assertion from
`ExpandedCampaignSurface_RendersFacilitiesWildlifeAndJournal` under the wrong
case and sees 10 agents where the isolated test expects 16. The runner summary
still reports `Passed` with zero total tests. Both the new authored-art case and
the nearby Quiet Viewing regression pass in clean direct runs, so this is
recorded as test-harness debt rather than hidden as a green aggregate gate.

Visual evidence:

- production lineup:
  `Captures/GeneratedArt/FirstMeadow/Unity/first_meadow_production_review_final.png`;
- fresh-game habitat:
  `Captures/GeneratedArt/FirstMeadow/Unity/first_meadow_runtime_authored_initial.png`;
- restored habitat:
  `Captures/GeneratedArt/FirstMeadow/Unity/first_meadow_runtime_authored_restored-1.png`;
- close reviews:
  `first_meadow_spring_states_close.png`,
  `first_meadow_meadow_states_close.png`, and
  `first_meadow_pine_variants_close.png`.

## Remaining Art Debt

- Material submeshes still cost one draw per material even though each asset is
  now one renderer. A shared atlas is the next optimization before broad park
  scattering.
- The current density is appropriate for the First Meadow opening, not the
  eventual full Yellowstone map. Regional vegetation needs LOD groups,
  instancing, and density tiers.
- The Scenario pine and meadow remain useful hero candidates but are too
  expensive for repeated background use.
- Water uses a deliberately simple opaque stylized material. Final production
  water can add restrained transparency and motion after the broader lighting
  language is stable.

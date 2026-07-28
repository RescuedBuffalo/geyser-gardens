# First Meadow Habitat Kit: Scenario Generation Manifest

> Generated: 2026-07-27
>
> Scenario team: `team_BNAyn8xCxEe9XFAWaQ9Br5B3`
>
> Scenario project: `proj_ryjpDKRsfqpprW6M7Z69w1Wj` (`Default Project`)
>
> Art authority:
> `Docs/Art/YellowstoneAssetGenerationBriefs.md`

## Shared Direction

Stylized low-poly 3D assets for a hopeful Yellowstone restoration tycoon:
crisp faceted silhouettes, warm matte natural colors, restrained variation,
grounded proportions, readable at a 45-degree isometric camera, and compatible
with Unity URP. No voxel art, text, logos, photorealism, glossy plastic, or
presentation bases.

## Concept Sheets

All three sheets were generated with GPT Image 2
(`model_openai-gpt-image-2`) at `2048 x 2048`, high quality, and an opaque
warm-ivory background.

| Sheet | Scenario asset | Local file | Review |
| --- | --- | --- | --- |
| Spring and wet bank | `asset_ApgNRCWqr7rCA7d6exCg1owv` | `Concepts/FirstMeadow_SpringWetBank_Concept.png` | Accepted as visual authority; water-edge slabs still need modular pivot cleanup |
| Native vegetation | `asset_Rn84GCUuWE2eb3QA3kre7DBo` | `Concepts/FirstMeadow_NativeVegetation_Concept.png` | Accepted |
| Windbreak, trail, and tools | `asset_uEfcDbwU6isvVfDzm8R9rCe8` | `Concepts/FirstMeadow_WindbreakTrailTools_Concept.png` | Accepted |

The sheet prompts requested separate reusable modules, isometric and
orthographic reads, strong low-poly silhouettes, and no labels, terrain slab,
characters, or baked background.

## Isolated 3D References

GPT Image 2 used the accepted sheets as references to create single-object
images suitable for image-to-3D generation.

| Candidate | Scenario asset | Local file | Review |
| --- | --- | --- | --- |
| Mature lodgepole pine | `asset_BLj6tsGmdMT4Ac2BZfCUdAnj` | `References/LodgepolePine_Reference.png` | Accepted |
| Mixed native meadow cluster | `asset_mSqWErvZ4hSDCRKgW8vVGbQa` | `References/NativeMeadowCluster_Reference.png` | Accepted |
| Restored mineral spring | `asset_2tQ3YSgBPDnyfSAmZkktGjym` | `References/RestoredSpring_Reference.png` | Accepted as reference only |

The isolated prompts requested one centered object, a neutral background,
ground contact, no terrain tile, and no extra views or detached props.

## Scenario 3D Generations

Tripo P1 image-to-3D (`model_tripo-p1-image-to-3d`) generated textured PBR
GLBs with geometry-priority alignment, image autofix, real-world auto sizing,
and deterministic seeds.

| Candidate | Scenario asset | Raw GLB | Face limit | Seed | Decision |
| --- | --- | --- | ---: | ---: | --- |
| Mature lodgepole pine | `asset_YEKyxz7Y5ECwJp94jH5cfgf2` | `Models/LodgepolePine_Mature_Scenario.glb` | 12,000 | 27,101 | Accepted after Blender and Unity intake |
| Mixed native meadow cluster | `asset_jejVxmUUvKyvnoupYCbK6UxF` | `Models/NativeMeadowCluster_Scenario.glb` | 8,000 | 27,102 | Accepted only as a ground-seated prop |
| Restored mineral spring | `asset_FARkeeUzqoxoBsSPRBJKnVsc` | `Models/RestoredMineralSpring_Scenario.glb` | 14,000 | 27,103 | Rejected: open bank and missing water surfaces |

## Blender Intake

`Tools/Blender/inspect_generated_glb.py` preserves each raw GLB, centers and
grounds a normalized copy, applies the target real-world height, forces flat
planar shading, reports mesh/material/bounds data, and renders isometric plus
six-side review images.

| Candidate | Normalized size | Triangles | Materials | Blender decision |
| --- | --- | ---: | ---: | --- |
| Mature lodgepole pine | `3.632 x 8.000 x 3.875 m` | 10,831 | 1 | Accepted; a tiny floating speck is visible in the audit render but not at gameplay distance |
| Mixed native meadow cluster | `2.050 x 1.100 x 2.052 m` | 7,388 | 1 | Accepted for ground-only placement; underside is hollow and may show black backfaces |
| Restored mineral spring | `3.085 x 1.200 x 3.409 m` | 11,847 | 1 | Rejected; top and underside views reveal large holes and no complete water surface |

Full machine reports live in
`Docs/Validation/GeneratedArt/FirstMeadow/`. Review renders live in
`Captures/GeneratedArt/FirstMeadow/`.

## Unity Intake

The two accepted normalized GLBs were imported with glTFast and wrapped in
grounded prefabs because the imported GLB root remains bounds-centered:

- `Assets/GeyserGardens/Art/Prefabs/YellowstoneFoundation/FirstMeadowHabitatKit/LodgepolePine_Mature_Prefab.prefab`
- `Assets/GeyserGardens/Art/Prefabs/YellowstoneFoundation/FirstMeadowHabitatKit/NativeMeadowCluster_Prefab.prefab`

The wrapper roots stay at ground height. Their nested model offsets are `4.0 m`
and `0.55 m`, respectively. Unity renderer-bounds validation measured:

- pine: `minY=0.0000`, `maxY=8.0000`;
- meadow: `minY=0.0000`, `maxY=1.1000`.

The isolated review scene is:

`Assets/GeyserGardens/Art/Review/FirstMeadowArtReview.unity`

These prefabs passed the initial import and visual QA. They remain preserved as
higher-detail Scenario candidates.

## Blender Production Continuation

`Tools/Blender/build_first_meadow_asset_kit.py` used the accepted concepts and
intake findings to create a coherent runtime set:

- dry, recovering, and restored mineral springs built as closed modular
  geometry;
- sparse, recovering, and healthy native meadow clusters;
- young, optimized mature, wind-scoured, and fallen lodgepole forms;
- cleaned and grounded versions of the accepted Scenario candidates.

The editable `.blend` sources live in `BlenderSource/`; final one-mesh GLBs
live in `Processed/BlenderProduction/`. Seven-view renders and JSON geometry
reports are stored under
`Captures/GeneratedArt/FirstMeadow/BlenderProduction/` and
`Docs/Validation/GeneratedArt/FirstMeadow/BlenderProduction/`.

Ten grounded runtime prefabs now live in
`Assets/GeyserGardens/Resources/FirstMeadowArt/`. `FirstMeadowAuthoredArt`
requires the complete set, then drives spring, forage, windbreak, and shelter
visibility from the existing restoration snapshot. If any prefab is missing,
`FirstMeadowView` retains the procedural presentation.

The isolated production review scene is
`Assets/GeyserGardens/Art/Review/FirstMeadowProductionArtReview.unity`.
Integration evidence is recorded in
`Docs/Validation/FirstMeadowAuthoredArtIntegration.md`.

# First Meadow Scenario Art Validation

> Date: 2026-07-27
>
> Scope: Scenario concept generation, image-to-3D candidates, Blender intake,
> and Unity import proof
>
> Runtime integration: completed in a subsequent Blender production pass

## Outcome

The Scenario intake produced three approved concept sheets and two grounded,
reusable Unity prefab candidates. The generated mineral spring mesh was
rejected after multi-angle inspection rather than being allowed into the game
with broken surfaces. This document preserves that intake decision; the later
production variants and runtime replacement are validated in
[`FirstMeadowAuthoredArtIntegration.md`](FirstMeadowAuthoredArtIntegration.md).

## Accepted Unity Prefabs

| Prefab | Unity GUID | Size | Triangles | Constraint |
| --- | --- | --- | ---: | --- |
| `LodgepolePine_Mature_Prefab.prefab` | `e53ac5b1827c70c419f40d5e9dba87c4` | `3.632 x 8.000 x 3.875 m` | 10,831 | Minor distant floating speck remains in source mesh |
| `NativeMeadowCluster_Prefab.prefab` | `cee6c702e9e36484aafcf11664a71ec1` | `2.050 x 1.100 x 2.052 m` | 7,388 | Ground-seated use only; underside is not presentation-ready |

Both prefabs use one mesh and one material. Their zero-height wrapper roots
compensate for glTFast's bounds-centered imported roots.

## Rejected Candidate

`RestoredMineralSpring_Normalized.glb` is not approved for Unity use.
The generated stones and reeds are plausible, but the bank and water became
open surfaces. Top and underside views expose large holes, and the pool is not
a complete renderable water surface. The raw file, normalized copy, reference,
and renders remain preserved as reproducible failure evidence.

## Evidence

### Scenario

- GPT Image 2 concept sheets: 3 completed;
- GPT Image 2 isolated references: 3 completed;
- Tripo P1 textured GLBs: 3 completed;
- accepted 3D candidates: 2;
- rejected 3D candidates: 1.

Scenario asset lineage and model parameters are recorded in
`Assets/GeyserGardens/Art/Generated/YellowstoneFoundation/FirstMeadowHabitatKit/ScenarioGenerationManifest.md`.

### Blender

`Tools/Blender/inspect_generated_glb.py` ran against all three GLBs and produced:

- normalized, grounded copies;
- exact mesh, triangle, material, and bounds reports;
- isometric, front, back, left, right, top, and bottom renders.

The script was corrected for Blender 5.1's `BLENDER_EEVEE` engine identifier
and now documents `--python-exit-code 1` for reliable automation failures.

### Unity

- imported pine GLB GUID: `611a0f8dc403ad648be58c4fa64ca05f`;
- imported meadow GLB GUID: `8fcfa91d5d4ef684faa69add7825d590`;
- pine grounded prefab bounds: `minY=0.0000`, `maxY=8.0000`;
- meadow grounded prefab bounds: `minY=0.0000`, `maxY=1.1000`;
- `FirstMeadowArtReview.unity`: `0` issues, `0` missing scripts,
  `0` broken prefabs;
- `SampleScene.unity` reloaded after review: `0` issues,
  `0` missing scripts, `0` broken prefabs;
- no Geyser Gardens console errors were present after intake.

The final Unity capture is:

`Captures/GeneratedArt/FirstMeadow/Unity/first_meadow_grounded_prefabs_final.png`

## Follow-up Decision

The identified gaps were closed in Blender without weakening the original
review standard:

- the accepted pine was cleaned and complemented by young, optimized mature,
  wind-scoured, and fallen variants;
- sparse, recovering, and healthy meadow-density variants were authored;
- the spring was rebuilt as deliberate closed modular geometry in dry,
  recovering, and restored states;
- all ten production variants were grounded, reduced to one Unity renderer per
  prefab, and integrated behind a full-set procedural fallback.

The Scenario pine and meadow remain preserved as higher-detail review
candidates rather than repeated runtime vegetation.

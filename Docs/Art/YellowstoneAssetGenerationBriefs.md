# Yellowstone Asset Generation Briefs

> Status: First Meadow concept, production, and runtime integration completed
>
> Visual authority: `Docs/Design/ArtDirection.md`
>
> World authority: `Docs/Design/YellowstoneWorldFoundation.md`

## Shared Art Direction

Every generated asset belongs to one world: a warm, hopeful, stylized
low-poly Yellowstone restoration game. The visual target combines the inviting
miniature landscapes and strong silhouettes of TerraScape with Solarpunk's
gentle nature, readable animals, and optimistic craft.

Use this shared direction in every prompt:

> Stylized low-poly 3D game asset for a beautiful Yellowstone restoration
> tycoon. Crisp faceted silhouette, warm matte natural colors, restrained
> hand-painted variation, readable from a 45-degree isometric camera, grounded
> real-world proportions, production-friendly topology, and URP-compatible
> materials. Calm, hopeful, tactile, and ecological. No voxel art, pixel art,
> photorealism, glossy plastic, exaggerated mobile-toy proportions, text,
> logos, or baked background.

## Package 1: First Meadow Habitat Kit

This is the first production priority because it replaces the most visible
procedural shapes in the new opening.

### Assets

1. dry and flowing mineral-spring modules;
2. wet-bank stones, reeds, and shallow-water edge modules;
3. native bunchgrass, sagebrush, wildflower, and gray-stem clusters;
4. young, mature, and fallen lodgepole-pine clusters;
5. weathered logs and calf-resting shelter;
6. ranger shovel, mattock, seed satchel, tool cache, and work marker;
7. narrow compacted-earth trail, timber screen, post, rope, and closed gate.

### Generation prompt

> Create a modular First Meadow restoration environment kit using the shared
> Yellowstone art direction. Show ecological succession: dry spring stones can
> become a narrow clear mineral-blue channel with reeds; bare soil can become
> varied native bunchgrass, sagebrush, and small wildflowers; a wind-scoured
> edge can become young lodgepole pines, shrubs, fallen logs, and protected
> calf cover. Include a small ranger tool cache and a screened wildlife-viewing
> trail kit. Keep every silhouette uncluttered and readable at isometric game
> distance. Separate reusable modules, no terrain slab, no characters, no text.

### Unity contract

- one metre equals one Unity unit;
- pivots at ground contact or a logical snap end;
- forward axis `+Z`, up axis `+Y`;
- separate meshes for dry/recovering/restored layers;
- `GLB` or `FBX`;
- one shared 1024 atlas preferred, two maximum;
- opaque URP Lit materials; transparent water may use one separate material;
- target 150-1,500 triangles per small prop and 3,500 per large cluster;
- no colliders or lights baked into source files.

## Package 2: Cottonwood Herd

The five bison need a common species language but recognizable individual
silhouettes.

### Cast

- Juniper: broad adult cow, composed matriarch;
- Sage: heavier adult bull, taller hump and darker forequarters;
- Willow: lean adult cow, warm mid-brown coat;
- Flint: long-legged yearling with a narrower chest;
- Pebble: small cinnamon calf with an oversized soft head silhouette.

### Generation prompt

> Create a cohesive five-member low-poly Yellowstone bison family using the
> shared art direction: Juniper the calm matriarch, Sage the heavy bull, Willow
> the lean adult cow, Flint the long-legged yearling, and Pebble the cinnamon
> calf. Anatomically grounded American bison with distinctive shoulder humps,
> heavy forequarters, smaller hindquarters, short curved horns, and shaggy head
> planes expressed through geometry rather than hair cards. The family should
> feel gentle and observant, not cute like plush toys. Neutral standing poses,
> separate models, consistent material palette, rig-ready topology, no base.

### Unity contract

- grounded pivot between the hooves;
- 1.6-2.0 metre adult shoulder scale; calf proportionally smaller;
- clean leg, neck, tail, jaw, and shoulder deformation loops;
- target 6,000-12,000 triangles per adult and 4,000-8,000 for the calf;
- one 1024 or 2048 color atlas for the family;
- initial animation set: idle breathe, graze, walk, trot, drink, look, lie down;
- import behind the existing lead-agent and companion-view contracts.

## Package 3: Yellowstone Regional Atlas Kit

This package turns the current spatial blockout into a map players can learn
and eventually travel through.

### Assets

1. irregular regional ground and forest-edge chunks;
2. three mountain silhouettes and a canyon rim;
3. Mammoth terrace landmark;
4. Norris branching steam landmark;
5. Old Faithful cone and steam landmark;
6. Yellowstone Lake shore, island, and river modules;
7. road, bridge, trail, entrance, and ranger-sign modules;
8. distant pine clusters in three densities.

### Generation prompt

> Create a modular low-poly Yellowstone regional-map kit using the shared art
> direction. It should read like a handcrafted relief map that becomes a real
> landscape when the camera descends: irregular forest and meadow chunks,
> layered mountain silhouettes, warm canyon rock, pale Mammoth terraces,
> restrained geyser mineral forms, turquoise Yellowstone Lake shoreline,
> winding river, narrow roads, timber bridges, trail junctions, and entrance
> markers. Strong large shapes, minimal tiny detail, consistent scale, separate
> modules, no labels or text, no rectangular presentation base.

### Unity contract

- broad landscape chunks should use 50-100 metre modular footprints;
- landmarks stay legible at `176` orthographic units;
- local districts must support replacement without moving stable region ids;
- distant chunks require LOD-ready topology and shared materials;
- no monolithic full-park mesh;
- no generated collision until gameplay routes are authored.

## Package 4: Restoration Crew

### Generation prompt

> Create a small low-poly Yellowstone restoration field crew using the shared
> art direction: two practical park stewards in muted green, ochre, denim, and
> canvas workwear, broad-brim field hats, boots, gloves, radio, water bottle,
> and compact packs. Grounded modern conservation workers, capable and warm,
> not military and not theme-park mascots. Neutral rig-ready poses with a small
> modular tool set: shovel, mattock, seed satchel, hand saw, and survey flag.

### Unity contract

- adult height approximately 1.75 metres;
- humanoid-compatible rig where possible;
- target 8,000-15,000 triangles per character;
- shared material atlas;
- no facial detail that disappears at the normal isometric distance.

## Intake and Review

Generated files should enter:

`Assets/GeyserGardens/Art/Generated/YellowstoneFoundation/<package>/`

Never replace runtime views immediately. First:

1. preserve the raw generated file and prompt beside it;
2. normalize scale, rotation, pivots, materials, and filenames;
3. create a prefab in
   `Assets/GeyserGardens/Art/Prefabs/YellowstoneFoundation/`;
4. inspect silhouette at local, travel, and Atlas camera scales;
5. measure triangle, material, texture, and draw-call cost;
6. connect it behind `RuntimeArtFactory`, `FirstMeadowView`, or
   `YellowstoneOverworldView`;
7. retain the procedural fallback until the authored prefab passes validation.

Scenario's `Default Project` is the approved generation target. The first pass
produced three accepted concept sheets, two accepted grounded Unity prefab
candidates, and one rejected mineral-spring mesh. Full lineage, prompts,
asset ids, model settings, and intake decisions live in
`Assets/GeyserGardens/Art/Generated/YellowstoneFoundation/FirstMeadowHabitatKit/ScenarioGenerationManifest.md`.

The accepted Scenario candidates are the mature lodgepole pine and mixed
native meadow cluster. They remain preserved as higher-detail hero candidates.
The first image-to-3D spring stays rejected because its water and bank contain
large open surfaces.

The follow-up Blender production recipe at
`Tools/Blender/build_first_meadow_asset_kit.py` created the required spring,
meadow-density, lodgepole, and fallen-log variants as grounded one-renderer
assets. Ten prefabs now load from
`Assets/GeyserGardens/Resources/FirstMeadowArt/` and replace the procedural
spring, forage, and windbreak only when the complete set is available. See
`Docs/Validation/FirstMeadowAuthoredArtIntegration.md` for budgets, fallback
behavior, tests, and captures.

Ludo's Unity plugin is installed, but no callable Ludo MCP surface was present
when the original briefs were authored. Aura and Blender remain valid fallback
and cleanup routes.

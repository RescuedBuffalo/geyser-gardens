# Animal Lives and Herd Lineage Validation

> Date: 2026-07-28
>
> Unity: 6000.5.4f1
>
> Scene: `Assets/Scenes/SampleScene.unity`

## Validated Contract

- The Cottonwood Herd is stored as persistent individuals rather than a single
  population number.
- Juniper, Sage, Willow, Flint, and Pebble have stable identities, ages,
  health, familiarity, life notes, and parent links.
- Care posture changes visitor income and herd welfare instead of acting as a
  cosmetic label.
- Ranger checkups spend cash and improve a selected animal's condition.
- A family watch requires quiet ground, adequate habitat, low pollution, low
  disturbance, cash, conservation credit, and a healthy unrelated pair.
- Pregnancy, birth, death, treatment, and field history survive JSON save/load.
- The living record exposes the rules and consequences without making the
  player infer them from map motion.
- Bison, elk, foxes, and geese use one shared faceted low-poly presentation kit
  across the local world, moving herds, and companion herd.

## Automated Evidence

| Gate | Result |
| --- | --- |
| Compilation | no first-party compile errors |
| Animal Lives EditMode | 4 passed, 0 failed; job `96e067b0b11247e6a0716412d94fe5dd` |
| Full EditMode | 99 passed, 0 failed, 0 skipped; job `ab29671e62d6416e843c032715000d7f` |
| Herd-record PlayMode | 1 passed, 0 failed; job `c5e0e18dcc544b10834d4f9db9f96245` |
| Bootstrap regression PlayMode | 1 passed, 0 failed; job `9f74bf4bffb84c0e9b40056d35ebb3b5` |
| Moving-wildlife regression PlayMode | 1 passed, 0 failed; job `637181ac759642f9bf72d42ff637279b` |
| Priority-rail regression PlayMode | 1 passed, 0 failed; job `c32972542f5a4d8391ed4a9e70ed12a0` |
| Scene validation | 0 issues, 0 missing scripts, 0 broken prefabs |
| Repository static gate | passed; 62 first-party C# files and 5 skill entrypoints checked |

The herd-record PlayMode path opens the record from Wildlife & Habitat, selects
Juniper, verifies the founder lineage and five living animals, switches to
Quiet Family Ground, starts a valid family watch, and verifies the cash and
conservation-credit costs.

The aggregate PlayMode wrapper was also attempted. It retains the documented
shared-scene bookkeeping problem: restarts and deliberately persistent camera
or campaign state can be attributed to later coroutines. Direct named cases are
the authoritative evidence for this presentation and interaction pass.

## Art Evidence

The visual pipeline produced three durable references:

- [`AnimalLives_Ludo_Concept.webp`](GeneratedArt/AnimalLives_Ludo_Concept.webp):
  Ludo exploration of the friendly faceted Yellowstone wildlife language;
- [`AnimalKit_Blender_Preview.png`](GeneratedArt/AnimalKit_Blender_Preview.png):
  Blender-authored bison, elk, red fox, and Canada goose kit;
- [`AnimalLives_HerdRecord.jpeg`](GeneratedArt/AnimalLives_HerdRecord.jpeg):
  the live Unity record at game resolution.

The runtime kit has recognizable silhouettes at management scale and enough
anatomy to reward zooming closer: bison hump, beard, horns, muzzle, ears, eyes,
hooves and tail; elk neck and antlers; fox ears and brush; goose cheek, bill,
wings and feet. The matching `.blend` and exported `.glb` files are retained
under `Assets/GeyserGardens/ArtSource/Wildlife/` for future rigging and polish.

## Build and Smoke

| Item | Evidence |
| --- | --- |
| Build job | `build-7d7dc88337` |
| Target | Windows x86_64 development player |
| Options | clean build, strict mode, detailed report |
| Result | succeeded in 24.14 seconds; 0 errors, 487 imported package/shader warnings |
| Size | 202.38 MB |
| Artifact | `C:/Users/aidan/workspace/yellowstone-park/Builds/GeyserGardens-AnimalLives-Dev/GeyserGardens.exe` |
| Smoke | exact player remained alive and responsive for 12 seconds at 1280x720 |
| Log scan | 0 exception, assertion, missing-reference, fatal, crash, or build-failure matches |
| Executable SHA-256 | `3F0C17085D75EFA926E91C6097DB4E05532B5986F4E3F7927E6A6413BC8C35F2` |
| Runtime DLL SHA-256 | `354576F479C53AF6FCC7D7A473AC5DEDDDF66E541B86B0A65D4167A95852158A` |

Unity's Editor Console retains imported Sentis shader warnings from package
compilation. Filtering the Console to `Assets/GeyserGardens` returned zero
first-party errors.

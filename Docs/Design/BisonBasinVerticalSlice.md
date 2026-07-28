# Bison Basin Vertical Slice

## Product Promise

Geyser Gardens is a readable isometric park-management game where geothermal danger becomes useful infrastructure. The player routes pressure, guides visitors, and attracts wildlife to create safe, spectacular photo moments.

The Bison Basin slice proves one complete dependency chain:

`geyser pressure -> pipes -> vent/hub/whistle -> safe tourists + attracted bison -> Perfect View -> cash, prestige, conservation -> optional ranger automation`

## Player Experience

The player begins with a park entrance, a looping path, one active geyser, one kiosk, and a roaming bison. A short objective chain teaches:

1. Build a viewing platform.
2. Lay a connected steam line.
3. Install and use a manual vent before the geyser erupts.
4. Add a power hub so the kiosk earns income.
5. Add a Bison Bass whistle and attract the bison.
6. Guide visitors with beacons.
7. Trigger three Perfect Views.
8. Reach the prestige target without allowing park condition to collapse.

After the second Perfect View, the player can reinvest the photo rewards in a Ranger Station that automates emergency venting. This is a relief valve for the final stretch, not a prerequisite for victory.

The scenario should take roughly 7-10 minutes on a first play and 4-6 minutes after learning.

## Controls

- Left mouse: place the selected structure or interact with a placed structure.
- Right mouse / Escape: cancel the active build tool.
- Middle mouse drag or WASD / arrow keys: pan.
- Mouse wheel: zoom.
- Q / E: rotate the isometric camera by 90 degrees.
- Space: pause or resume.
- 1 / 2 / 3: normal, fast, and very-fast simulation speed.
- R: rotate placement where relevant.

## Build Palette

| Structure | Cost | Function |
| --- | ---: | --- |
| Pipe | 20 | Extends a steam network through four-way grid adjacency |
| Manual Vent | 80 | Drains 35 pressure on interaction; 4-second cooldown |
| Power Hub | 120 | Consumes pressure and powers the nearby kiosk |
| Viewing Platform | 150 | Tourist destination and Perfect View anchor |
| Beacon | 40 | Increases the utility of nearby visitor destinations |
| Bison Whistle | 100 | Consumes steam to attract the bison while connected |
| Ranger Station | 180 | Unlocks after two Perfect Views; auto-operates a ready vent at 82% while a hub is working |

The player starts with 700 cash. Demolition refunds 50% for undamaged structures. The Ranger Station remains locked until two photo rewards have made its optional purchase affordable, preventing an early tutorial-budget soft lock.

## Simulation Contract

The slice uses a deterministic fixed-step simulation at 5 ticks per second.

### Steam Network

- Pressure range: 0-100.
- Geyser generation: +6 pressure/second.
- Connected hub draw: -2.5 pressure/second.
- Active whistle draw: -1 pressure/second.
- Passive vent leak: -0.25 pressure/second.
- Manual vent action: -35 pressure.
- Stable: 0-54.
- Warm: 55-74.
- Critical: 75-94.
- Eruption imminent: 95-99.
- Eruption: at 100, pressure resets to 35.
- Before a connected functional manual vent is commissioned, the source runs at 5% generation so the opening tutorial cannot erupt while the player is reading.

Connectivity is four-way grid adjacency. A structure is connected when a path of pipe-capable cells reaches the fixed geyser source cell. The first slice intentionally models one network-level pressure value rather than directional fluid dynamics.

### Failure And Recovery

An eruption:

- deals 35 condition damage to connected structures;
- panics visitors for 8 seconds;
- makes the bison flee for 10 seconds;
- visibly marks damaged structures; structures stop functioning below 50 condition;
- disables the kiosk while its hub is nonfunctional or pressure is outside its working band;
- removes 8 prestige, never below zero.

Damaged structures remain recoverable. Clicking one in Repair mode costs 25% of its build price and restores full condition. Early failures cannot permanently soft-lock the scenario.

### Power And Economy

- A connected, healthy hub is working at pressure 20-85.
- The kiosk earns 2 cash per served visitor every 5 seconds while powered.
- Perfect View reward: 45 cash, 12 prestige, 1 conservation spark.
- Repeated Perfect Views have an 8-second global cooldown.

### Ranger Automation

- The Ranger Station unlocks after two Perfect Views and costs 180.
- It is powered whenever at least one healthy connected hub is working.
- At 82 pressure or above, it operates the first connected, healthy manual vent whose cooldown is ready.
- Automated vents use the same 35-pressure drain and 4-second cooldown as manual interaction.
- The station cannot rescue an unpowered network, a broken/disconnected vent, or a vent still cooling down.
- A cyan radar pulse, status light, world burst, sound, and HUD notice communicate an automated operation.
- Automated vent count and station state survive save/load; older version-1 saves default the new counter to zero.

### Visitors

- 10 visitors spawn in staggered waves.
- Visitors follow the entrance-path-platform-exit loop.
- Beacons add destination utility but do not directly generate money or satisfaction.
- Visitors can photograph only while calm, at a platform, and during a valid vista.
- Panic temporarily overrides all destination behavior and sends visitors toward the entrance.

### Bison

States: Roam, Curious, Attracted, Observing, Fleeing, Recovering.

- A connected active Bison Bass whistle attracts the bison toward the platform.
- The bison must remain inside the scenic radius for 2 seconds before the vista becomes valid.
- Eruptions and unsafe nearby pressure force Fleeing.
- Wildlife preference is shown in the HUD; the initial slice does not punish hidden frequency guessing.

### Perfect View

A vista is valid when:

- a healthy viewing platform exists;
- the platform is outside the geyser danger radius;
- the bison is inside the platform scenic radius;
- at least one calm visitor is on the platform;
- the geyser is active but not erupting;
- park pressure is below 95.

The first valid photograph after cooldown emits a flash, crowd response, floating reward text, cash, prestige, and conservation.

## Presentation Contract

- The approved world style is stylized low-poly 3D, not voxel art; the durable
  visual rules live in `Docs/Design/ArtDirection.md`.
- Chunky toy-diorama silhouettes with crisp planar forms.
- Basalt, deep pine, and warm path colors remain matte.
- Manufactured structures are darker and glossier.
- Steam state uses turquoise, orange, violet, plus icon/text labels so pressure is not color-only.
- Pipes visibly pulse when connected.
- Powered structures illuminate or animate.
- Steam effects never obscure the build grid or warning UI.
- Perfect Views receive the strongest feedback: camera-safe flash, reward burst, and clear audio cue.
- A powered Ranger Station has a rotating/pulsing rooftop radar and cyan status light; both go inert when its hub is unavailable.

## Architecture Contract

- Plain C# owns deterministic pressure, economy, objectives, and persistence DTOs.
- `ParkWorld` is the scene composition root and authoritative runtime owner.
- MonoBehaviours bridge input, transforms, UI, audio, particles, and world presentation.
- A runtime art factory builds placeholder low-poly assets from reusable
  meshes/materials.
- Authored Blender/Ludo assets can replace factory output behind the same structure/view contracts.
- No new package dependencies are required.

## Acceptance Criteria

- The game starts from build index 0 without manual Inspector wiring.
- The camera supports pan, zoom, rotation, pause, and speed changes.
- Placement snaps to a visible grid and rejects occupied/invalid cells.
- Pressure rises predictably and has world plus HUD feedback.
- Connected vents and hubs change network behavior.
- Manual venting can prevent an eruption.
- Ignoring pressure causes a readable eruption, damage, panic, and wildlife flight.
- A connected hub powers the kiosk and produces income.
- Beacons influence visitors toward the viewing platform.
- The connected whistle attracts the bison.
- A safe geyser/bison/visitor composition triggers Perfect View rewards.
- The Ranger Station stays locked until two Perfect Views, then auto-vents only with a working hub and a ready connected vent.
- The objective tracker advances and detects victory.
- Save/load restores build state and progression without Unity object references.
- Restart creates a clean deterministic scenario.
- EditMode tests cover core simulation boundaries.
- Play Mode smoke validation exercises the core loop with no new Console errors.

## Deferred Until After First Playable

- ranger dispatch, staffing, and upgrade depth beyond emergency auto-venting
- Fox frequency and second wildlife species
- technology tree and Codex perks
- multiple steam networks and branch balancing
- second biome
- flora heat sinks
- people movers
- equipment, crafting, and consumables
- full campaign and Prismatic Apex

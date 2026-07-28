# Runtime Architecture

## Ownership

The game uses a deterministic core with Unity adapters around it.

```text
Input / HUD
    |
    v
ParkWorld (composition and commands)
    |
    v
ParkSimulation facade
    |
    +--> ParkScenario + ParkMapState
    +--> ParkEconomy + MissionProgress + deterministic state
    +--> SteamNetworkModel (authoritative rules)
    |
    +--> FirstReopeningSystem + LivingGeothermalSystem
    +--> ControlledPublicAccessSystem + RewildingSystem
    +--> FirstMeadowSystem + LivingYellowstoneSystem
    +--> AnimalLivesSystem
    |
    +--> ParkSaveData (versioned JSON DTO)
    |
    +--> IParkCommands + ParkSnapshot
    |
    v
Park events and authoritative snapshots
    |
    v
World actors / RuntimeArtFactory / ParkHud / feedback
```

No presentation component should independently decide whether the player can
afford, place, unlock, power, complete, or persist something.

## Assemblies

| Assembly | Path | Responsibility |
| --- | --- | --- |
| `GeyserGardens.Runtime` | `Assets/GeyserGardens/Scripts/Runtime/` | Core simulation, runtime orchestration, input, UI, and presentation |
| `GeyserGardens.Tests.EditMode` | `Assets/GeyserGardens/Tests/EditMode/` | Deterministic rules, migration, and persistence |
| `GeyserGardens.Tests.PlayMode` | `Assets/GeyserGardens/Tests/PlayMode/` | Runtime composition, interaction, rendered surfaces, and restart |

## Source Map

### Core

- `ParkTypes.cs`: stable enums, state records, events, and tuning/catalog rules.
- `ParkContentIds.cs`: stable scenario, build, and content identifiers.
- `ParkScenario.cs`: scenario catalog, authored parcel map, spatial queries, and
  parcel state.
- `ParkEconomy.cs`: atomic typed resource mutations and runtime transaction
  ledger.
- `MissionProgress.cs`: stable objective ids and legacy-index compatibility.
- `DeterministicSimulationState.cs`: persisted fixed-step tick and RNG state.
- `ParkSnapshot.cs`: command interface and reader-facing simulation snapshot.
- `ParkPlacementValidator.cs`: legacy-grid preview/execution placement rules;
  continuous-land rules live at the `ParkSimulation` command boundary.
- `SteamNetworkModel.cs`: authoritative Yellowstone surface/buried occupancy,
  six-neighbor geothermal connectivity from the opening source and any
  player-chosen strong thermal land, compatibility-grid topology, structures,
  operating state, and cloning.
- `FirstReopeningSystem.cs`: authored parcel reopening, surge, crew, and
  consequence chapter.
- `LivingGeothermalSystem.cs`: recurring district modes, forecasts, condition,
  weather wear, crew work, relief, costs, debt, and automation.
- `ControlledPublicAccessSystem.cs`: persistent route demand, queues, permit
  plans, staffing, shuttle waves, closure/recovery, ecology, costs, debt, and
  Coach state.
- `RewildingSystem.cs`: habitat drivers, stewardship goals, field work,
  seasonal wildlife populations, welfare, carrying capacity, and migration.
- `AnimalLivesSystem.cs`: persistent named animals, parentage, age, health,
  familiarity, treatment, herd care posture, pregnancy, births, remembered
  deaths, deterministic grazing/rest/water/family/care rhythms, saved needs and
  range destinations, bounded history, validation, and migration-safe
  capture/restore.
- `FirstMeadowSystem.cs`: order-independent opening restoration projects,
  visible work progress, staged herd return, and trail readiness.
- `LivingYellowstoneSystem.cs`: park-wide land state; the active South Gate
  road/trail graph; derived visitor route, capacity, return, traffic pollution,
  habitat and geothermal readings; plus legacy north/south Hayden and Canyon
  route compatibility, regional recovery, shared ranger work, cleanup, Habitat
  Health, and deterministic wildlife reachability and destinations.
- `ConnectedRegionCatalog.cs`: authored Canyon Country survey cost, Scenic Rim
  and Quiet Passage definitions, stable route coordinates, and approach costs.
- `YellowstoneWorldLayout.cs`: stable named Yellowstone region identities and
  compressed park positions.
- `YellowstoneContinuousMap.cs`: deterministic world hexes, biome/regional
  influence, coordinate lookup, adjacency, park silhouette, and derived
  connected landscape-feature clusters.
- `ParkSimulation.cs`: fixed-step campaign authority, economy, pressure, power,
  objectives, research, wildlife rewards, incidents, and tutorial contracts.
- `ParkSaveData.cs`: serialized DTO and save-version boundary.

### Runtime

- `GeyserGardensBootstrap.cs`: creates the game root before/after scene load.
- `ParkWorld.cs`: Unity composition root, fixed-step driver, command bridge,
  agent/view synchronization, save/load coordination, and live environment.
- `ParkInputController.cs`: mouse and keyboard intent.
- `IsometricCameraController.cs`: broad management-scale framing, exponential
  zoom, scale-aware pan, camera rotation, and explicit local/Atlas state.

### Presentation

- `RuntimeArtFactory.cs`: replaceable procedural meshes and materials.
- `LowPolyAnimalFactory.cs`: shared low-sided faceted bison, elk, fox, and
  goose anatomy used by local agents, the First Meadow, and park-scale herds.
- `WorldActors.cs`: structure, visitor, and wildlife visual behavior.
- `YellowstoneContinuousWorldRenderer.cs`: combined park terrain, light
  regional borders, river, lake, labels, and broad landmarks. It does not draw
  a road until the player builds one.
- `YellowstoneTileDressingLayer.cs`: replaceable natural/built dressing above
  continuous terrain with camera-local pooling and explicit camera binding;
  it also batches authored lodgepole sources into one deterministic
  world-space canopy across Woodland boundaries; never simulation or wildlife
  authority.
- `YellowstonePollutionOverlay.cs`: one batched, quantized four-band mesh that
  reads saved land pollution only in Pollution map mode.
- `LivingYellowstoneWorldLayer.cs`: lightweight visitor groups over the
  simulation's built route. Legacy authored corridor markers and route lines
  remain available only when open planning is disabled.
- `YellowstoneMapHerdLayer.cs`: population-scaled group actors that accept
  authoritative Living Yellowstone destinations, render named Cottonwood
  records first, keep young beside their saved mothers, and procedurally express
  activity and condition while retaining park-scale fallback routes.
- `RepresentativeWildlifeHerd.cs`: inexpensive follower formations around one
  authoritative local behavior anchor.
- `UI/AnimalLivesView.cs`: paged Cottonwood living record, lineage and
  condition detail, care posture, ranger checkup, and family-watch actions.
- `ParkHud.cs`: HUD, build palette, journal, coach, help, modal ownership, and
  tooltips.
- `LeftNavigationView.cs`: primary navigation plus the Landscape, Steamlines,
  and Pollution map-mode cycle.
- `UI/GeothermalManagementView.cs`: Unity-native two-district operating,
  forecast, intervention, automation, and budget surface.
- `UI/ControlledAccessManagementView.cs`: Unity-native two-route permit,
  service, shuttle, closure, recovery, and budget surface.
- `UI/LivingYellowstoneManagementView.cs`: Unity-native land reading and visitor
  way surface for open planning, with legacy north/south and Canyon stewardship
  UI retained behind the compatibility mode.
- `WorldFeedback.cs`: notices, particles, audio, and event presentation.

## Startup and Scene Contract

`Assets/Scenes/SampleScene.unity` is build index 0. Runtime initialization creates
the Bison Basin root if it is absent. The scene must retain a Camera and main
Directional Light, but gameplay should not require manual Inspector wiring.

This runtime composition is deliberate during rapid prototyping. If the project
moves to authored scenes or prefabs, preserve a single explicit composition root
and do not duplicate simulation state in serialized MonoBehaviours.

## Simulation Contract

- The core advances at five deterministic ticks per second.
- `ParkWorld` accumulates Unity frame time and advances the simulation.
- Random-looking events must remain deterministic from persisted state or an
  explicit seed.
- Player commands return a success/failure reason suitable for UI.
- Events communicate consequences; polling presentation state must not mutate
  gameplay.

## Persistence Contract

The current save version is 2. Version-1 and early-version-2 files remain
accepted. `BuildKind` values are serialized numbers and stable string
definition ids; existing values must not be reordered or reused. Saves now also
carry scenario/content ids, simulation tick/RNG state, completed objective ids,
parcel metrics, First Reopening state, and Living Geothermal district,
inspection, crew, budget, automation, and tutorial state. They also carry
Controlled Public Access route, permit, staffing, shuttle, closure/recovery,
budget, and tutorial state; Rewilding ecology and crew work; the First Meadow
restoration opening; and Living Yellowstone land metrics, open-planning mode,
legacy corridor state, projects, access, active work, income cadence, and
wildlife destinations. Roads and trails persist through normal
`StructureState` world coordinates; their route and capacity are derived on
load. It also records Canyon survey state, the selected
regional approach, completed regional projects, and wildlife crossings. Living
Yellowstone is joined by `AnimalLivesSaveState`: a stable Cottonwood roster,
parents, generation, age, condition, familiarity, treatment, pregnancy,
living status, current activity, forage/rest needs, current range, migration
destination, and a bounded life-event history. Population ecology remains in
Rewilding; named animals remain a separate attachment layer rather than
becoming hundreds of simulation agents. Living
Yellowstone now records every one of the
516 eligible non-lake Yellowstone hexes with a stable coordinate, region,
activation state, dormant ecological baseline, and additive pollution value.
New structures persist `HasWorldTile`, `WorldQ`, and `WorldR`; structures from
older saves retain their exact grid coordinates and legacy topology.
The seven opening-range sites and the selected six- or seven-site Canyon
passage are authored management entries; all 26 surveyed Canyon lands use the
same DTO, so later regional rollout needs neither a second land type nor a
whole-save conversion. Persistent additions require:

1. a DTO field or compatible representation;
2. a default for old saves;
3. export and restore wiring;
4. clone/round-trip coverage;
5. migration tests when semantics change.

Unknown scenario, parcel, mission, or structure-definition ids are rejected.
Connectivity and operational state remain derived.

Pollution is additive save state and defaults to zero for old files, so it does
not require a schema or content-version bump. Functional connected geothermal
structures affect the nearest land hex and its neighbors during deterministic
Living Yellowstone ticks. Habitat Health and wildlife suitability read that
saved value. Presentation never derives pollution from renderer visibility.

Version-1 saves are intentionally accepted and migrated.
The current content version is `open-park-planning-1`; `foundation-1`,
`first-reopening-1`, `living-geothermal-1`, `controlled-access-1`,
`rewilding-1`, `yellowstone-foundation-1`, `living-yellowstone-1`,
`living-yellowstone-2`, `world-hex-construction-1`, and
`regional-activation-1`, `animal-lives-1`, and `living-herd-1` are recognized
sequential migration sources. The regional migration preserves the full land
authority and defaults Canyon Country to unsurveyed without spending player
resources. The animal-lives migration adds an empty living record and restores
founders from exact First Meadow progress. The open-planning migration enables
the South Gate contract without replacing structures, ecology, or living
records. Save schema remains version 2.

## Extension Seams

### New Structure

Append its `BuildKind`, add tuning/catalog metadata, add simulation behavior,
create its runtime view, expose guidance, and cover placement/unlock/persistence.

### New Wildlife or Habitat Rule

Keep attraction and reward truth in `ParkSimulation`; use world actors only for
movement and presentation. Wildlife must remain separate from tile dressing:
never bake an animal into a natural/built tile variant. Add visible
requirements to the journal and coach. Bison, elk, red fox families, and Canada
geese now receive saved habitat destinations inside Living Yellowstone. Their
representative actors remain presentation; broader population ecology outside
the corridor should reuse the same destination contract rather than creating
individual simulation agents. Named-animal features should extend
`AnimalLivesSystem` only where attachment changes a player decision. Do not
duplicate Rewilding population or territory truth in individual records.

### Authored Art

Replace `RuntimeArtFactory` output behind the existing structure/view contracts.
Import stylized low-poly Blender/Ludo assets with stable scale, pivots,
materials, and prefab boundaries. The approved visual rules live in
`Docs/Design/ArtDirection.md`; voxel art is no longer the world direction. Do
not couple rules to mesh hierarchy names.

### Deeper Simulation

Prefer adding state to the deterministic core, common parcel model, economy
ledger, and stable mission/scenario identities. Present it through
`ParkSnapshot` and existing events. If a deeper system invalidates the
single-network or runtime-composition assumptions, document the new contract
before migrating.

The [Living Yellowstone milestone](../Roadmap/LivingYellowstoneMilestone.md)
implements this rule for the first Hayden corridor and the park-scale land
contract: world-site state, route edges, access, work, habitat reachability,
regional recovery, and destinations enter the deterministic core and save DTO
before presentation reads them. Canyon Country is the first regional consumer
of that contract.
`YellowstoneTileDressingLayer` now keeps camera-local and travel working sets,
pools released authored natural variants, and unloads natural micro-detail in
the Atlas while built landmarks remain. It still owns no gameplay. Future
regional passes must activate land inside the existing authority for 516 land
hexes. Do not turn `YellowstoneTileDressingLayer`,
`LivingYellowstoneWorldLayer`, or `YellowstoneMapHerdLayer` into a parallel
authority.

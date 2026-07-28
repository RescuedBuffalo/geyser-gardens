# Geyser Gardens Documentation

This folder is the durable handoff for the Unity prototype. Start with the
current state, then follow the document for the kind of work being done.

## Current State

- [Current prototype status](Progress/CurrentState.md): what exists, what passed,
  what is shallow, and the current repository risks.
- [Open park planning and visitor ways](Design/OpenParkPlanningAndVisitorWays.md):
  free land planning, South Gate, roads, trails, traffic pollution, habitat
  and geothermal readings, visitor routing, and compatibility.
- [Open park planning validation](Validation/OpenParkPlanningValidation.md):
  focused rule, migration, runtime, visual, build, and smoke evidence.
- [Yellowstone World Foundation](Design/YellowstoneWorldFoundation.md):
  park-scale layout, First Meadow opening, world-response contract, camera, and
  compatibility rules.
- [Buffalo Plains opening and pollution](Design/BuffaloPlainsOpeningAndPollution.md):
  active opening narrative, one-feature-per-hex scale, Juniper, currency,
  buried steamlines, map modes, pollution, and next depth gates.
- [World-hex construction](Design/WorldHexConstruction.md): authoritative
  surface occupancy, buried-route exception, preview language, connectivity,
  and save compatibility.
- [World-hex construction validation](Validation/WorldHexConstructionValidation.md):
  deterministic, runtime, scene, build, smoke, and visual evidence.
- [Landscape cohesion](Design/LandscapeCohesion.md): connected natural-feature
  topology, continuous water and shorelines, flowing woodland, thermal-basin
  accents, and streaming rules.
- [Landscape cohesion validation](Validation/LandscapeCohesionValidation.md):
  deterministic, runtime, visual, scene, build, and smoke evidence.
- [Beyond Hayden connected region](Design/BeyondHaydenConnectedRegion.md):
  Canyon Country survey, Scenic Rim and Quiet Passage, regional recovery,
  visitor routing, wildlife crossing, costs, and completion gates.
- [Beyond Hayden validation](Validation/BeyondHaydenValidation.md):
  deterministic, persistence, interaction, visual, scene, build, and smoke
  evidence for the first connected regional activation.
- [Animal lives and herd lineage](Design/AnimalLivesAndHerdLineage.md):
  persistent Cottonwood individuals, parents, births, health, care postures,
  treatment, living-record UI, and the shared faceted wildlife kit.
- [Animal lives and herd lineage validation](Validation/AnimalLivesAndHerdLineageValidation.md):
  deterministic lineage and care evidence, live UI and art captures, scene
  validation, Windows build, and standalone smoke results.
- [Living herd validation](Validation/LivingHerdValidation.md): saved daily
  behavior, family formation, visible condition, named migration, focused
  runtime evidence, and current regression gates.
- [Depth roadmap](Roadmap/DepthRoadmap.md): prioritized next milestones and
  definitions of done.
- [Living Yellowstone milestone](Roadmap/LivingYellowstoneMilestone.md):
  implemented Hayden corridor, camera-local streaming, park-wide land
  authority, and first Canyon Country regional rollout.
- [Living Yellowstone validation](Validation/LivingYellowstoneValidation.md):
  authoritative route, work, access, visitor, wildlife, persistence, UI, test,
  scene, build, smoke, and visual evidence.
- [Yellowstone foundation validation](Validation/YellowstoneWorldFoundationValidation.md):
  current compile, test, save, visual, and asset-tool evidence for the new map
  and opening.
- [Continuous Yellowstone map validation](Validation/YellowstoneContinuousMapValidation.md):
  connected tile-field architecture, automated gates, Atlas/local captures,
  clean build, standalone smoke, and the remaining simulation migration.
- [Yellowstone tile and moving-herd validation](Validation/YellowstoneTileAndHerdValidation.md):
  latest compile/test/build checkpoint, first Blender map-dressing kit, tile
  replacement seam, moving bison/elk/fox/geese groups, captures, and standalone
  evidence.
- [Build 4 validation](Validation/Build4RewildingValidation.md): historical
  Rewilding automated, visual, build, and standalone evidence.
- [First Meadow Scenario art validation](Validation/FirstMeadowScenarioArtValidation.md):
  generated concept lineage, Blender multi-angle review, accepted grounded
  prefabs, and the rejected mineral-spring mesh.
- [First Meadow authored-art integration](Validation/FirstMeadowAuthoredArtIntegration.md):
  Blender production variants, Unity runtime state swapping, fallback,
  performance contract, tests, and visual evidence.
- [Build 3 validation](Validation/BisonBasinValidationReport.md): prior campaign,
  UI V3, geothermal, and public-access evidence.

## Product and Design

- [Game voice](Design/GameVoice.md): active language authority for menus,
  tutorials, tooltips, alerts, building names, research, and terminology.
- [World art direction](Design/ArtDirection.md): approved stylized low-poly
  visual language, asset rules, replacement pipeline, and explicit retirement
  of the earlier voxel-art concept.
- [Yellowstone asset briefs](Art/YellowstoneAssetGenerationBriefs.md):
  production-ready prompts and Unity import contracts for the first authored
  habitat, map, and Cottonwood Herd packages.
- [Yellowstone tile art and herd scale](Design/YellowstoneTileArtAndHerdScale.md):
  17-metre tile composition, build-state replacement, dressing density,
  connected-feature cohesion, dynamic wildlife separation, group scale, and
  LOD budgets.
- [Bison Basin v1](Design/BisonBasinV1.md): implemented 19-step restoration
  campaign and system rules.
- [Build 1: First Reopening](Design/FirstReopening.md): parcel stewardship,
  field-crew, surge, access, consequence, and migration rules.
- [Build 2: Living Geothermal Districts](Design/LivingGeothermalDistricts.md):
  district modes, inspections, maintenance, emergency relief, operating budget,
  automation, forecasting, and recovery rules.
- [Build 3: Controlled Public Access](Design/ControlledPublicAccess.md): route
  load, queues, permits, visitor preferences, staffing, shuttle waves,
  emergency closure, operating budget, and recovery rules.
- [Build 4: Rewilding](Builds/Build4-Rewilding.md): stewardship goals,
  habitat drivers, field readings and projects, seasons, welfare, populations,
  migration, recovery, and the shared ranger crew.
- [UI information architecture](Design/UIInformationArchitecture.md): proposed
  HUD, menus, information ownership, data language, navigation, and staged UI
  migration before visual styling.
- [Original vertical slice](Design/BisonBasinVerticalSlice.md): the first playable
  contract and deferred ideas. Treat it as history where v1 differs.

## Engineering

- [Runtime architecture](Architecture/RuntimeArchitecture.md): ownership,
  assemblies, data flow, persistence, and extension seams.
- [Unity UI V3 implementation](Architecture/UnityUIV3Implementation.md):
  approved Figma frames, Unity-native view boundaries, real-data contract,
  migration order, and validation gates.
- [Restoration foundation](Architecture/RestorationFoundation.md): stable
  identities, parcels, economy ledger, mission compatibility, deterministic
  state, command/snapshot seams, and save-v2 defaults.
- [Unity project context](AI/UnityProjectContext.md): machine-oriented environment
  and tool snapshot.
- [Agent tooling](Tools/AgentTooling.md): Unity, Aura, Ludo, Blender, and vendored
  skill inventory.
- [Root agent instructions](../AGENTS.md): mandatory workflow and repository
  constraints for future agents.

## Maintenance

Update `Progress/CurrentState.md` after milestone-level changes. Treat
`Design/GameVoice.md` as the authority for all new player-facing language.
Update the validation report only with evidence from an actual run. When
implementation changes a gameplay contract, update the matching design document
in the same change.

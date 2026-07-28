# Geyser Gardens Agent Guide

These instructions apply to the entire repository.

## Start Here

Before changing the game, read:

1. `Docs/README.md`
2. `Docs/Progress/CurrentState.md`
3. `Docs/Architecture/RuntimeArchitecture.md`
4. `Docs/Design/GameVoice.md` for any player-facing language
5. `Docs/Design/ArtDirection.md` for any world, asset, VFX, or visual work
6. `Docs/Design/YellowstoneWorldFoundation.md` for map, camera, opening, herd,
   or local-district work
7. `Docs/Roadmap/LivingYellowstoneMilestone.md` and
   `Docs/Validation/LivingYellowstoneValidation.md` for the implemented Hayden
   loop, camera-local detail streaming, and park-wide land authority
8. `Docs/Design/OpenParkPlanningAndVisitorWays.md` for the active free-planning,
   road, trail, visitor-route, traffic-pollution, and geyser-choice contract
9. `Docs/Design/BeyondHaydenConnectedRegion.md` and
   `Docs/Validation/BeyondHaydenValidation.md` for Canyon Country survey,
   passage activation, recovery, and connected movement
10. `Docs/Design/AnimalLivesAndHerdLineage.md` for named animals, lineage,
   care, breeding, save rules, and the wildlife art seam
11. The design document relevant to the requested system
12. `Docs/Validation/YellowstoneTileAndHerdValidation.md`

For Unity implementation, also follow
`Skills/geyser-gardens-unity-workflow/SKILL.md`. For progression, balance, or
"make it deeper" work, follow `Skills/geyser-gardens-depth-design/SKILL.md`
before proposing systems.

## Repository Reality

- This is a Unity 6000.5.4f1 URP project.
- The first-party game lives under `Assets/GeyserGardens/`.
- `Assets/Scenes/SampleScene.unity` is the build-index-0 startup scene.
- `GeyserGardensBootstrap` constructs the playable park at runtime.
- The current prototype was built on top of the initial commit and is not yet
  represented by a clean commit history. Treat all existing changes as valuable.
- Package, URP, Aura, Ludo, tutorial-image, and Editor-helper changes may be
  unrelated to the task. Inspect before touching and never discard them casually.
- Do not edit or commit `Library/`, `Temp/`, `Logs/`, build output, or local user
  settings.

## Architecture Rules

- Keep deterministic game rules in plain C# under `Scripts/Runtime/Core/`.
- Keep scene composition and Unity lifecycle work in `Scripts/Runtime/Runtime/`.
- Keep meshes, actors, feedback, and HUD code in
  `Scripts/Runtime/Presentation/`.
- Route player actions through `ParkWorld` into `ParkSimulation`; do not let a
  presentation component become a second gameplay authority.
- Derive HUD state, tutorial checklists, and tooltips from authoritative rules.
- Keep player-facing language consistent with `Docs/Design/GameVoice.md`; do not
  leak stable internal terms such as parcel, district, commitment, or content
  contract into normal play.
- Preserve the runtime-art replacement seam so authored Blender or Ludo assets
  can replace procedural visuals without rewriting simulation code.
- The approved world style is stylized low-poly 3D, not voxel art. Follow
  `Docs/Design/ArtDirection.md` for asset briefs and visual review.
- Do not hand-edit Unity scene, prefab, material, or `.asset` YAML when an
  Editor-safe operation is available.

## Compatibility Rules

- `BuildKind` numeric values are save data. Keep existing values fixed and append
  new kinds.
- Treat other serialized enums and bit flags with the same caution.
- Current saves are version 2 and must continue accepting version-1 migration.
- Current content is `open-park-planning-1`; preserve the explicit sequential
  migration
  from `foundation-1`, `first-reopening-1`, `living-geothermal-1`, and
  `controlled-access-1` through `rewilding-1`, `yellowstone-foundation-1`, and
  `living-yellowstone-1`, `living-yellowstone-2`,
  `world-hex-construction-1`, `regional-activation-1`, `animal-lives-1`,
  then `living-herd-1` and `open-park-planning-1`.
- New construction must use authoritative Yellowstone land coordinates.
  `GridCoord` placement remains only for focused legacy tests and saves created
  before `world-hex-construction-1`.
- If persistent state changes, update the DTO, clone/round-trip behavior,
  migration defaults, and EditMode tests together.
- Preserve the deterministic five-ticks-per-second simulation unless a design
  change explicitly replaces it and tests prove the new timing.

## Gameplay Quality Bar

Every new system must create a player decision, communicate that decision, and
feed at least one existing loop. A backend-only counter is not finished gameplay.

For player-facing mechanics, include:

- a visible state and consequence;
- clear controls, tooltip, or coach guidance;
- a recoverable failure path;
- deterministic rule coverage;
- a PlayMode or visual check when presentation or interaction changes.

Prefer deepening connected loops over adding isolated buildings, currencies, or
species. Use the depth scorecard in the repo-local design skill.

## Unity Workflow

1. Check the connected Unity instance and Editor state.
2. Inspect relevant source, tests, scene resources, and Console state.
3. Make scoped text edits with `apply_patch`.
4. After C# changes, force or await compilation and read Console errors.
5. Run focused tests while iterating.
6. Run the full project EditMode and PlayMode baselines before handoff when
   shared gameplay code changed. The current inventory is 106 EditMode tests and
   23 authored PlayMode tests. Scene-restart and shared-state cases can
   confuse aggregate runner bookkeeping, so retain direct named-test evidence
   for any aggregate-only failure.
7. Validate `SampleScene` for missing scripts and broken prefabs.
8. For a releasable gameplay change, make a clean Windows x86_64 development
   build and smoke-launch the exact artifact.
9. Update the relevant progress, design, and validation docs.

The current standalone output convention is:

`C:\Users\aidan\workspace\yellowstone-park\Builds\GeyserGardens-OpenPlanning-Dev\GeyserGardens.exe`

The editor menu entries under `Geyser Gardens/Build` and
`Geyser Gardens/Validate` provide the reusable strict Windows build and
configured-scene integrity gates.

Run the repository static gate with:

`powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Skills\geyser-gardens-unity-workflow\scripts\check_project.ps1`

It supplements Unity compilation and tests; it does not replace them.

## Tool and Asset Guidance

- Prefer Unity MCP resources for current Editor state and Unity MCP tools for
  mutations, tests, scene validation, and builds.
- Use Aura for Unity visual inspection/generation only after verifying the
  current connection and target.
- Ludo is present in `Assets/LudoAIPlugin/`, but callable availability can vary.
  Verify before planning around it.
- For Blender work, use the vendored Blender Superskill and inspect exports in
  Unity before replacing runtime art.
- Vendored third-party skills are snapshots, not automatically updated
  dependencies. See `Docs/Tools/AgentTooling.md`.

## Git and Documentation Hygiene

- Check `git status` before and after work.
- Preserve unrelated user changes and avoid broad formatting or asset
  reserialization.
- Do not normalize the existing tutorial PNG or unrelated package files.
- Do not use destructive cleanup commands.
- Keep `Docs/Progress/CurrentState.md` current after milestone-level work.
- Put durable design intent in `Docs/Design/`, architecture contracts in
  `Docs/Architecture/`, evidence in `Docs/Validation/`, and future priorities in
  `Docs/Roadmap/`.
- Report exactly which tests/builds ran; do not imply human balance validation
  from automated reachability tests.

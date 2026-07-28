# Unity Project Context

<!-- unity-onboarding:generated:start -->

## Project Summary

- Project root: `C:\Users\aidan\workspace\yellowstone-park\geyser-gardens`
- Product: Geyser Gardens, an isometric geothermal park-management game.
- Current milestone: Living Yellowstone authoritative Hayden Valley corridor;
  production-density streaming and full-park rollout are next.
- Last analyzed: 2026-07-27
- Last analyzed commit: `4225f6c` (`main`, aligned with `origin/main`);
  the playable prototype remains uncommitted on top of that baseline

## Confirmed Environment

- Unity version: 6000.5.4f1 (revision d550df8bd089)
- Render pipeline: Universal Render Pipeline 17.5.0, linear color space
- Input system: Input System package only (`activeInputHandler = 1`)
- Target platforms: Windows Editor and Windows x86_64 development player confirmed

## Important Packages And Frameworks

| Area | Finding | Confidence | Evidence |
| --- | --- | --- | --- |
| Rendering | URP 17.5.0 with PC and Mobile pipeline assets | Confirmed | `Packages/manifest.json`, `Assets/Settings/` |
| Input | Input System 1.19.0 | Confirmed | `Packages/manifest.json`, `ProjectSettings/ProjectSettings.asset` |
| Navigation | AI Navigation 2.0.13 installed, not yet used by first-party code | Confirmed | `Packages/manifest.json`, empty gameplay baseline |
| UI | uGUI 2.5.0 and UI Toolkit modules available | Confirmed | package inventory and live API reflection |
| Tests | Unity Test Framework 1.7.0 | Confirmed | `Packages/manifest.json` and live test resource |
| Editor automation | MCP for Unity 10.1.1-beta.1 and Aura 1.1.0 | Confirmed | package inventory and live Editor probes |
| Asset generation | Unity AI Assistant and Aura generation services installed | Confirmed | package inventory |
| Networking | No gameplay networking runtime | Confirmed | package inventory and first-party asset scan |

## Directory Structure

| Path | Purpose | Confidence | Evidence |
| --- | --- | --- | --- |
| `Assets/Scenes/` | Scene assets; currently only the template scene | Confirmed | asset scan |
| `Assets/Settings/` | URP renderer and quality assets | Confirmed | repository |
| `Assets/TutorialInfo/` | Unity template tutorial content, not gameplay | Confirmed | script and asset scan |
| `Assets/GeyserGardens/` | First-party campaign gameplay, generated materials, presentation, and tests | Confirmed | implemented Bison Basin v1 |
| `Docs/AI/` | Persistent AI-readable project context | Confirmed | this document |
| `Docs/Design/` | Product and vertical-slice specifications | Confirmed | Bison Basin architecture and implemented Ranger automation |

## Assembly Boundaries

| Assembly | Responsibility | Key references | Notes |
| --- | --- | --- | --- |
| `GeyserGardens.Runtime` | Domain rules, runtime orchestration, generated presentation, input, UI, save data | `Unity.InputSystem`, `UnityEngine.UI` | First-party runtime boundary |
| `GeyserGardens.Tests.EditMode` | Deterministic simulation and persistence tests | `GeyserGardens.Runtime`, NUnit | Editor-only test boundary |
| `GeyserGardens.Tests.PlayMode` | Runtime bootstrap, interaction, and restart tests | `GeyserGardens.Runtime`, Unity Test Framework | Player test boundary |

## Scenes And Startup Flow

- Build scenes: `Assets/Scenes/SampleScene.unity` enabled at index 0.
- Startup scene: `SampleScene`.
- Scene loading flow: a runtime initializer creates the Bison Basin root after the scene loads when one is not already present. This deliberately avoids broad template-scene serialization while the slice is rapidly evolving.
- The startup flow must keep one Camera and one main Directional Light.

## Architecture

| Pattern | Finding | Confidence | Evidence |
| --- | --- | --- | --- |
| Domain/presentation split | Deterministic pressure, economy, power, research, wildlife rewards, incidents, objectives, and persistence remain plain C# | Confirmed | v1 campaign implementation |
| Composition root | One `ParkWorld` owns runtime services and scene composition | Confirmed | vertical-slice implementation contract |
| Event-driven HUD | UI, 19-step coach progress, and tooltips derive from authoritative simulation snapshots and rules | Confirmed | v1 campaign and guided onboarding |
| Runtime placeholder art | A factory creates reusable low-poly meshes/materials until authored assets replace them; stylized low-poly, not voxel art, is the approved world direction | Confirmed | `Docs/Design/ArtDirection.md` and vertical-slice implementation contract |
| Continuous world authority | Deterministic Yellowstone hex data feeds one combined terrain; all 516 eligible land hexes now persist region and dormant ecology state, while the First Meadow and first six-site Hayden corridor activate route, work, access, visitor, and wildlife destination play | Confirmed | `LivingYellowstoneSystem`, runtime layers, and Living Yellowstone validation |
| Persistence DTO | Versioned JSON DTO is separate from Unity scene objects | Confirmed | vertical-slice implementation contract |

## Coding Conventions

- Namespace style: `GeyserGardens.<Area>`.
- Serialized fields: private fields with `[SerializeField]` only when authoring references are required.
- Runtime state: private owner with read-only public properties and intent-revealing commands.
- Async: not required for the initial deterministic slice.
- Comments/docs: explain domain constraints and Unity lifecycle intent, not obvious statements.

## Testing And Validation

- EditMode tests: 80 passing tests covering the prior campaign, restoration
  foundation, First Reopening, Living Geothermal Districts, Controlled Public
  Access, Rewilding, Yellowstone world continuity, representative wildlife,
  Living Yellowstone routes/work/access/wildlife/persistence, deterministic
  consequences and recovery, save migration, and idempotent rewards.
- PlayMode tests: 17 authored cases cover
  bootstrap/core interaction, the expanded structure/wildlife/facility/Journal
  surface, metered platform admission and Quiet Viewing, onboarding, the
  Stewardship and geothermal management surfaces, Unity UI V3, scene restart,
  Controlled Public Access interaction, Wildlife & Habitat, the First Meadow,
  the continuous map, moving park-scale wildlife, camera-local detail
  streaming, and Living Yellowstone map/management authority. The aggregate
  runner still loses its summary around
  scene restarts; all scene-sensitive cases retain direct named-test evidence.
- CI/build validation: not configured yet.
- Latest local gate: Unity compile, Console review, EditMode and focused
  PlayMode tests, scene validation, clean Windows development build, and
  standalone launch passed on 2026-07-27.

## Available Unity Tooling

| Capability | Status | Evidence |
| --- | --- | --- |
| `unity.connection.status` | available | live `geyser-gardens@3cf59346` heartbeat |
| `unity.editor.version` | available | live Editor state reports 6000.5.4f1 |
| `unity.console.read` | available | warning baseline read successfully |
| `unity.scene.list` | available | build and loaded scenes read successfully |
| `unity.scene.inspect` | available | template hierarchy read successfully |
| `unity.buildsettings.read` | available | build index 0 confirmed |
| `unity.gameobject.inspect` | available | hierarchy and component metadata available |
| `unity.asset.search` | available | scene/script/prefab scans completed |
| `unity.package.read` | available | 49 installed packages listed |
| `unity.tests.list` | available | test resource connected |
| `unity.tests.run` | exercised | 80 EditMode passed; all 17 authored PlayMode cases passed through one nine-case batch plus exact scene-sensitive cases |
| `unity.playmode.read` | available | Editor state connected |
| `unity.profiler.read` | exercised | matched before/after local-view and Atlas counters recorded for Living Yellowstone streaming |

## Important Constraints

- Preserve the user's existing package/tool setup and Unity migration changes.
- Do not hand-edit `.unity`, `.prefab`, `.asset`, or `.mat` YAML when an Editor-safe or runtime alternative exists.
- The current branch contains uncommitted package, URP migration, and Aura setup changes that predate gameplay work.
- `Packages/Aura/` is a generated log folder without a package manifest and causes non-fatal Package Manager warnings.
- The current Git LFS setup misclassifies the unchanged tutorial PNG; do not normalize unrelated files during gameplay work.
- Avoid new packages for the first slice.

## Latest Build

- Target: Windows x86_64, Mono development build.
- Artifact: `C:\Users\aidan\workspace\yellowstone-park\Builds\GeyserGardens-LivingYellowstone-Dev\GeyserGardens.exe`.
- Final build job: `build-06d630eb5d`; strict clean build, 0 errors,
  51.46 seconds, 202.25 MB.
- Final result: zero build errors; standalone Input System, PhysX, Mono, and
  Direct3D 12 initialization confirmed; player remained alive after 12 seconds.
- Final Player log: `C:\Users\aidan\workspace\yellowstone-park\Builds\GeyserGardens-LivingYellowstone-Dev\living-yellowstone-scale-player.log`.
- Detailed evidence: `Docs/Validation/LivingYellowstoneValidation.md`.

## Unknowns And Confidence

- Final target platforms, performance budgets, store targets, and control schemes beyond keyboard/mouse are unknown.
- Cloud-backed Unity AI services may be limited by current account/project-ID warnings.
- Ludo AI, Scenario, Aura, Blender, and Unity MCP availability can vary by
  session and must be checked before relying on a specific generation path.

## Source Files Inspected

- `ProjectSettings/ProjectVersion.txt`
- `ProjectSettings/ProjectSettings.asset`
- `ProjectSettings/GraphicsSettings.asset`
- `ProjectSettings/QualitySettings.asset`
- `ProjectSettings/EditorBuildSettings.asset`
- `Packages/manifest.json`
- `Packages/packages-lock.json`
- `Assets/Scenes/SampleScene.unity`
- first-party asset/script inventory under `Assets/`
- live Unity Editor state, scene hierarchy, build settings, package list, tests, and Console

<!-- unity-onboarding:generated:end -->

---
name: geyser-gardens-unity-workflow
description: Implement, debug, extend, and validate the Geyser Gardens Unity project while preserving its deterministic simulation, runtime composition, save compatibility, player guidance, and dirty-worktree safety. Use for changes under Assets/GeyserGardens, Unity MCP operations, gameplay or UI fixes, tests, builds, persistence, authored-asset integration, and milestone documentation in this repository.
---

# Geyser Gardens Unity Workflow

Use this workflow as the project-specific layer above general Unity guidance.

## 1. Establish the Baseline

Read the root `AGENTS.md`, `Docs/Progress/CurrentState.md`, and the relevant
design document. Read `references/project-map.md` when ownership or file routing
is unclear. Check `git status`; preserve unrelated Unity/package changes.

Verify the Unity instance, Editor mode, compilation state, active scene, and
Console before mutation. Inspect relevant Unity resources before using tools.

## 2. Trace the Complete Player Flow

Follow the shared contract instead of patching only the visible symptom:

`input/HUD -> ParkWorld command -> ParkSimulation rule -> event/state -> actor/HUD`

For persistent state, also trace:

`simulation state -> ParkSaveData -> JSON -> migration/default -> restore`

Identify every player-facing explanation that must change: objective, coach,
journal, help, tooltip, notice, and live checklist.

## 3. Implement in the Correct Layer

- Put deterministic truth in `Core/`.
- Put Unity lifecycle and scene composition in `Runtime/`.
- Put visuals and HUD behavior in `Presentation/`.
- Keep presentation dependent on authoritative state, not duplicated rules.
- Use `apply_patch` for source and documentation.
- Use Unity-safe tools for scenes, prefabs, materials, and serialized assets.
- Append serialized enum values; never reorder them.

When integrating Blender/Ludo art, preserve the existing view contract and keep
simulation independent of mesh hierarchy.

## 4. Validate Proportionally

Run focused EditMode tests for deterministic rules and persistence while
iterating. Run PlayMode tests for runtime interaction or presentation. After
each C# edit, wait for compilation and inspect Console errors before using new
types.

Before a gameplay handoff, follow `references/validation-gates.md`. Run the fast
static script:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File `
    .\Skills\geyser-gardens-unity-workflow\scripts\check_project.ps1
```

Do not treat that script as a substitute for Unity tests.

## 5. Prove the Player Experience

For interaction/UI work, reach the state in Play Mode and inspect a readable
Game-view capture. Verify the player can answer:

- What state am I in?
- What can I do?
- Why would I do it?
- What changed after I acted?
- How do I recover?

## 6. Update the Handoff

Update the relevant design contract when rules change. Update
`Docs/Progress/CurrentState.md` for milestone work and the validation report only
with actual run evidence. Report preserved unrelated changes and the exact
artifact tested.

# Open Park Planning Validation

> Date: 2026-07-28
>
> Feature: free Yellowstone planning, Park Roads, Ranger Trails, visitor route
> authority, traffic pollution, habitat/geothermal readings, and local geyser
> sources

## Automated Coverage

`OpenParkPlanningTests` covers:

- disconnected roads are rejected;
- two roads and two trails grow from South Gate;
- the saved visitor network derives route, capacity, visitors, and tutorial
  completion;
- ordinary tourist infrastructure can follow the built access into remote
  land;
- used roads create more pollution than a trail-only land;
- strong thermal land can begin a local Geothermal Hub and Steamline network;
- `living-herd-1` migrates to `open-park-planning-1`.

## Editor Compile

The Unity 6000.5.4f1 editor compiled the runtime and test assemblies with zero
Console errors after the feature integration.

## Final Gate

| Gate | Result |
| --- | --- |
| Project static gate | Passed; 63 first-party C# files and 5 repository skill entrypoints checked |
| Full EditMode | 106 passed, 0 failed, 0 skipped |
| Focused Open Park Planning PlayMode | 1 passed, 0 failed, 0 skipped |
| Authored PlayMode discovery | 23 cases discovered |
| Scene integrity | 1 configured scene, 3 authored GameObjects, 0 missing scripts |
| Strict Windows development build | Succeeded with 0 errors; 212,297,362 bytes |
| Standalone smoke | Exact player alive and responsive after 15 seconds at 1280x720 |
| Runtime assembly SHA-256 | `93F6DA9AAC05D48CF9DFC7F441578B211264C54814A2A5B4BF946D10038B03A0` |

The focused PlayMode test is
`OpenParkPlanning_RoadsAndTrailsReplaceAuthoredRoutes`. It proves that the
runtime can:

- restore a fresh open-planning campaign;
- build two connected Park Roads from South Gate and branch two Ranger Trails;
- derive five daily visitor-throughput units from the saved network;
- complete both opening lessons;
- hide the legacy First Meadow visitor loop;
- render two Road views, two Trail views, and the South Gate entrance; and
- present the open-planning and visitor-flow language in the management panel.

The full command-line PlayMode wrapper discovered all 23 authored cases but
returned its documented zero-executed aggregate result. This fixture shares and
restarts one scene, so the exact named run remains the authoritative evidence
for this changed path; the zero-test aggregate is not represented as a pass.

## Visual QA

The live 1440x810 Game view was inspected at atlas and close planning scales.
The authored region-to-region connector ribbons are absent. South Gate is a
clear starting landmark, the old local visitor loop is inactive, and the built
network reads as a continuous warm gravel road branching into a narrower earth
trail. Visitors visibly follow the saved network.

The management readout showed:

- 2 Road segments;
- 2 Trail segments;
- 5 visitors per day of throughput;
- 8 present visitors;
- 8 of 16 flow in use; and
- 0.30 pollution per second from current road traffic.

Arbitrary land inspection also exposed exact habitat, geothermal, access,
disturbance, and pollution readings rather than requiring a preselected area.

## Player Build

The strict Windows x86_64 development player is:

`C:\Users\aidan\workspace\yellowstone-park\Builds\GeyserGardens-OpenPlanning-Dev\GeyserGardens.exe`

The exact executable remained alive and responsive for the bounded smoke
window. Its player log reached Direct3D 12, assembly reload, PhysX, and input
initialization without a managed exception, assertion, missing reference,
fatal error, build failure, or crash match. Unity emitted one non-fatal initial
graphics ring-buffer advisory; it did not prevent startup or responsiveness.

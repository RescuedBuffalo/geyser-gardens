# Landscape Cohesion Validation

> Date: 2026-07-27
>
> Unity: 6000.5.4f1
>
> Scene: `Assets/Scenes/SampleScene.unity`

## Validated Contract

- Connected water lands render without internal grid lines and use one
  shoreline submesh.
- Forest and highland lands share the Woodland feature and one world-space
  authored canopy.
- The canopy is deterministic, clears for the Park Atlas, and returns when the
  local camera returns.
- Built woodland land remains independently replaceable.
- Thermal art is reduced to one central accent per connected basin.
- Simulation, persistence, wildlife, and construction continue to use the
  existing per-land authority.

## Automated Evidence

| Gate | Result |
| --- | --- |
| Final compilation and Console | clean; zero first-party errors |
| Full EditMode | 89 passed, 0 failed, 0 skipped; job `0d7fc213d08b4c868d8bcaf98609c395` |
| Cohesion/runtime PlayMode group | 3 passed, 0 failed, 0 skipped; job `75d7017a08294efaaf8de2dc19f0a3b8` |
| Scene validation | 0 issues, 0 missing scripts, 0 broken prefabs |
| Repository static gate | passed; 57 first-party C# files and 5 skill entrypoints checked |

The PlayMode group covers:

1. the six-biome terrain plus three-submesh feature-boundary renderer;
2. a non-empty shoreline;
3. a multi-land, multi-batch forest canopy;
4. separation between the canopy and moving wildlife;
5. local streaming, Atlas release, and local restoration.

The aggregate PlayMode wrapper was also attempted. As documented for this
shared-scene file, it raced a scene restart and later camera state: the
individual Atlas streaming case reported the previous local count and the
priority-rail case referenced a destroyed HUD. The exact three-case cohesion
group passed together after the final code change and is the authoritative
feature evidence.

## Live Inspection

The opening management view contained:

- 97 authored lodgepole trees;
- 32 Woodland lands represented by that one flowing canopy;
- 4 combined material batches;
- 79 other camera-local natural compositions;
- 3 persistent built landmarks.

The woodland reads as a continuous belt rather than repeated centred groves.
Yellowstone Lake reads as one uninterrupted body with a shoreline only around
its outside. The final capture is
[`landscape_cohesion_management_view-1.png`](../../Captures/LandscapeCohesion/landscape_cohesion_management_view-1.png).

## Build and Smoke

| Item | Evidence |
| --- | --- |
| Build job | `build-3f8d355bf9` |
| Target | Windows x86_64 development player |
| Options | clean build, strict mode, detailed report |
| Result | succeeded in 58.54 seconds; 0 errors, 493 imported package/shader warnings |
| Size | 202.3 MB |
| Artifact | `C:/Users/aidan/workspace/yellowstone-park/Builds/GeyserGardens-LandscapeCohesion-Dev/GeyserGardens.exe` |
| Smoke | exact player remained alive and responsive for 10 seconds at 1280x720 |
| Log scan | no managed exception, assertion, missing reference, fatal error, build failure, or crash pattern |
| Executable SHA-256 | `3F0C17085D75EFA926E91C6097DB4E05532B5986F4E3F7927E6A6413BC8C35F2` |
| Runtime DLL SHA-256 | `B9A0AEC7F5FFC4BBAB0EAA091D15F7E79EFFD21C90019D9924CA4D9C6CC21BD0` |

The Player log contains the host's existing D3D12 info-queue advisory and no
gameplay exception.

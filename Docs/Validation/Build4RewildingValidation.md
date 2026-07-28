# Build 4 Rewilding Validation

> Date: 2026-07-26
>
> Commit baseline: `4225f6c389e5fd072426e23abab69a219da9505a` on
> `main`; the playable prototype remains uncommitted above that baseline
>
> Status: implementation and technical release gates pass; human 1x pacing and
> balance validation remain
>
> Platform: Unity 6000.5.4f1, URP 17.5.0, Windows x86_64, Direct3D 12

## Scope

Build 4 turns the previously documented wildlife into a recurring management
system:

- Visitor Ridge and Quiet Meadow form a connected living range with six visible
  habitat drivers plus Habitat Health;
- four stewardship goals trade tourism and visitor space against recovery,
  breeding, and protection;
- one shared ranger crew reads signs and performs four gradual restoration
  projects;
- Bison, Red Fox, and Elk retain suitability, carrying capacity, welfare,
  population trends, territories, migration, decline, and recovery;
- fifteen-second wildlife checks and two-minute seasons drive deterministic
  ecological change;
- public access and geothermal care affect habitat, while stewardship affects
  income and capacity;
- the Unity-native Wildlife & Habitat surface, Coach, priority rail, world
  markers, and representative wildlife expose those rules without making scene
  objects authoritative.

The authoritative gameplay contract is
[Build 4: Rewilding — The Living Range](../Builds/Build4-Rewilding.md).

## Automated Evidence

| Gate | Result |
| --- | --- |
| Unity compile | No first-party compilation errors |
| Full EditMode | 60 passed, 0 failed, 0 skipped; job `84abaeef8f3d4e22b6cbb406c558fe71` |
| Focused Rewilding EditMode | 9 passed, 0 failed, 0 skipped; job `495a87a973564bb0a4a99492bfe2fae6` |
| Focused Rewilding PlayMode | 1 passed, 0 failed, 0 skipped; job `70288e5f21ef4de5a0c03f86c9e81876` |
| Full authored PlayMode | 10 of 12 passed in the aggregate run; both aggregate-only failures passed in direct state-isolated reruns |
| Scene validation | 0 issues, 0 missing scripts, 0 broken prefabs |
| Repository static gate | 40 first-party C# files and 5 skill entrypoints passed |
| Scoped diff check | `Assets/GeyserGardens`, `Docs`, `AGENTS.md`, and `README.md` passed |

The nine focused deterministic tests cover activation, the four stewardship
tradeoffs, resource-atomic project start and shared-crew rejection, gradual
project effects and exact completion timing, fixed-tick season and wildlife
progression, migration and recovery, diagnosis and forecast rules, save
round-trip, and invalid-state rejection. The existing migration suite also
confirms a `controlled-access-1` save receives valid `rewilding-1` defaults
without increasing save schema version 2.

The PlayMode slice proves that the player can open Wildlife & Habitat, read the
ecological explanation, select Quiet Meadow, choose Wildlife Refuge, begin Read
the Signs, and see the shared crew become occupied.

### Aggregate PlayMode note

The full PlayMode job `02bebd3c91dd44819b581d0854f675b7` passed ten cases and
reported two failures in older tests:

- `ExpandedCampaignSurface_RendersFacilitiesWildlifeAndJournal` observed power
  capacity `11` instead of `12`;
- `V3PriorityRail_ActiveSurgeOverridesLowPressure` did not observe the expected
  `CRITICAL` text before its assertion.

Both tests passed unchanged when rerun directly
(`357fe57e0fd14e1d961f996a9016aee9` and
`7988225809bf4342a29fe07a8785184d`). This is retained as PlayMode suite-isolation
technical debt rather than represented as a Build 4 gameplay regression.

## Visual Evidence

![Wildlife and Habitat field reading](Captures/Build4/rewilding-field-reading.png)

The `1440x810` Game view was inspected in an authored Build 4 state. It showed:

- both habitat cards and all three species without clipping;
- the selected Quiet Meadow's six color-coded drivers, limiting sign, current
  pace, and thirty-second outlook;
- all four stewardship choices with Wildlife Refuge visibly selected;
- a live Mend the Springline project at `17%`, with cost and time visible;
- compact cross-navigation back to Geyser Care and Trails & Visitors.

The live world view was also inspected with an active restoration project.
Habitat status rings, the project marker, territory-presence pips, the shared
crew marker, and representative wildlife territory shifts were visible. The QA
state intentionally omitted power infrastructure, so the inspected world was in
blackout; that was authored test state, not a Rewilding fault.

## Windows Build and Smoke

- Build job: `build-b843d944b1`
- Result: succeeded
- Errors: 0
- Warnings: 486 package/tooling warnings
- Duration: 40.41 seconds
- Reported size: 200.8 MB
- Target: StandaloneWindows64, Mono development build
- Options: clean build, strict mode, detailed report
- Executable:
  `C:\Users\aidan\workspace\yellowstone-park\Builds\GeyserGardens-Build4\GeyserGardens.exe`

The player was launched windowed at `1280x720` for twelve seconds. It remained
alive and responsive, then only that smoke-test process was closed. The Player
log contains no gameplay exception, fatal error, or crash pattern:

`C:\Users\aidan\workspace\yellowstone-park\Builds\GeyserGardens-Build4\GeyserGardens-Build4-Player.log`

Unity emitted the same benign Direct3D info-queue diagnostic and graphics
ring-buffer warning seen in the prior build.

## Remaining Human Gate

Automated checks prove deterministic rules, persistence, UI reachability, and a
bootable player. They do not establish the final rhythm or fun. A human
one-times-speed campaign pass should measure:

- how often the landscape asks for intervention;
- whether field-project time and cost feel consequential without stalling;
- whether shared-crew contention creates readable priorities;
- whether the two-minute season is legible;
- whether Scenic Welcome, Guard New Young, and Wildlife Refuge all support
  viable park strategies;
- whether population decline feels attributable and recoverable.

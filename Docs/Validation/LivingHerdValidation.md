# Living Herd Validation

> Date: 2026-07-28
>
> Unity: 6000.5.4f1
>
> Content contract: `living-herd-1`
>
> Save schema: version 2

## Validated Player Contract

The Cottonwood Herd is no longer a set of names attached only to a modal.
Juniper, Sage, Willow, Flint, Pebble, and later calves are the first actual
bison pieces in the park-scale herd. Population ecology can add anonymous
representative pieces behind them without turning every population member into
a full simulation agent.

Each named animal now saves:

- current grazing, resting, water, nursing, watch, travel, or care activity;
- forage and rest needs;
- current Yellowstone range;
- any active range destination and travel completion;
- the existing identity, parents, age, condition, familiarity, treatment,
  pregnancy, and life history.

Young animals occupy a mother-relative formation pocket. Living Yellowstone
remains the authority for the bison destination; the named records attach to
that destination, travel as one family, and arrive without identity loss.

Condition is visible without opening the record. Grazing lowers the head,
resting lowers the body, watch behavior scans the range, and an animal below 55
condition receives a warm ground marker. Below 45 it conserves strength.
A ranger checkup immediately changes it to a resting recovery pose.

The herd record now reports the selected animal's present activity, a
plain-language naturalist note, and its current range or destination.

## Authority and Performance

`AnimalLivesSystem` owns deterministic behavior, needs, range attachment, save
state, validation, and restore defaults. `YellowstoneMapHerdLayer` only reads
snapshots and procedurally poses a bounded group. It owns no condition,
migration, ecology, or breeding truth.

The actor budget remains twenty bison pieces. Named living animals take the
first slots; the existing population-to-representative conversion fills any
remaining visible slots. There is still one moving group anchor and no
per-animal pathfinder, NavMesh agent, or per-frame simulation allocation.

## Automated Evidence

| Gate | Result |
| --- | --- |
| Unity compile | clean; zero first-party Console errors after simulation, presentation, UI, save, and test changes |
| Full EditMode | 102 passed, 0 failed, 0 skipped; job `262c6cd504954b33b16dac1bc3e0b699` |
| Animal lives EditMode | 7 passed, 0 failed, 0 skipped; job `eeb5c8cf1ecf4025812cc1070d738ee7` |
| Named-herd PlayMode | 1 passed, 0 failed, 0 skipped; job `a23dc7c139ba42aeb13341e1a496c02f` |
| Existing wildlife and herd-record PlayMode | 2 passed, 0 failed, 0 skipped; job `3ffff76dac6448ab9b36f9509797363d` |
| Aggregate-affected named PlayMode group | 4 passed, 0 failed, 0 skipped; job `f6b8f21511d2432c94c7dc6621f4b06c` |
| Scene validation | 0 issues, 0 missing scripts, 0 broken prefabs |
| Repository static gate | passed; 62 first-party C# files and 5 skill entrypoints checked |

The deterministic tests prove:

- all five founders receive and preserve a range destination;
- every named animal enters travel when the bison destination changes;
- every animal arrives on the same saved coordinate without changing identity
  or parentage;
- behavior needs and range survive JSON capture and restore;
- low condition selects the care activity;
- ranger treatment produces the resting recovery activity;
- `animal-lives-1` saves advance to `living-herd-1` without replacing named
  records.

The runtime test proves:

- all five named founders bind to visible bison pieces;
- anonymous population pieces can remain behind them;
- Pebble stays in Juniper's family pocket and is visibly smaller;
- Juniper's saved care activity reaches the actor;
- the on-map care marker becomes visible.

The full 22-case PlayMode aggregate reproduced four known shared-scene
bookkeeping failures: accumulated local herd actors, Atlas streaming state,
priority-rail timing, and a modal state check after scene mutation. The
aggregate wrapper still reported a zero-count passed summary despite listing
those failures. The exact four affected cases pass together in job
`f6b8f21511d2432c94c7dc6621f4b06c`; the moving-wildlife case also passes in
job `3ffff76dac6448ab9b36f9509797363d`. Named tests remain the repository's
authoritative PlayMode evidence.

## Build, Smoke, and Visual Evidence

| Item | Evidence |
| --- | --- |
| Build job | `build-be08d5889e` |
| Target | Windows x86_64 development player |
| Options | clean build, strict mode, detailed report |
| Result | succeeded in 24.33 seconds, 0 errors, 202.39 MB |
| Artifact | `C:/Users/aidan/workspace/yellowstone-park/Builds/GeyserGardens-LivingHerd-Dev/GeyserGardens.exe` |
| Executable SHA-256 | `3F0C17085D75EFA926E91C6097DB4E05532B5986F4E3F7927E6A6413BC8C35F2` |
| Runtime DLL SHA-256 | `553AD5510E39D1018D95792AB4CA44D2B105A5E271B1E38544E2A4E61D94E539` |
| Smoke | exact player alive and responsive at 1280x720 after 12 seconds |
| Log scan | zero exception, assertion, missing-reference, build-failure, fatal-error, or crash matches |

The final live captures are:

- `Docs/Validation/GeneratedArt/living-herd-map-scale.png`;
- `Docs/Validation/GeneratedArt/living-herd-record.png`.

The record capture proves the new `NOW` line fits the existing biography card
without overlapping condition, treatment, or stewardship actions. It shows
Juniper at water on Buffalo Plains with a short naturalist note. The map-scale
capture confirms the group remains a small strategy-scale element inside the
continuous landscape rather than becoming an oversized hero unit.

## Remaining Limits

This is a legible family-group layer, not a zoological agent simulation.
Individuals do not yet form learned friendships, dominance relationships, or
multi-herd social networks. The current poses are procedural and intentionally
replaceable by authored skeletal animation. Foxes, elk, and geese still use
population ecology and representative group actors until a future milestone
earns individual attachment through player decisions.

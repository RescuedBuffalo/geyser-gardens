# Restoration Foundation

> Implemented: 2026-07-26
> Compatibility boundary: save version 2 with version-1 and early-version-2 defaults

## Purpose

This foundation lets Bison Basin grow into a restoration campaign without
turning each new parcel, scenario, mission, or resource change into a
cross-cutting rewrite.

It deliberately preserves the existing playable API:

```text
ParkWorld -> ParkSimulation -> SteamNetworkModel
```

`ParkSimulation` remains the compatibility facade. New systems sit behind it,
and current HUD, input, runtime actors, and tests continue to use the same
commands and public properties.

## Stable Content Identity

`ParkContentIds` assigns stable string ids to:

- the `bison-basin` scenario;
- the current `living-geothermal-1` content contract and its recognized
  `foundation-1` and `first-reopening-1` migration sources;
- every serialized `BuildKind`;
- the campaign-complete mission state.

Existing numeric `BuildKind` values remain unchanged. `StructureState` now
stores both the legacy enum and a stable definition id. Save validation rejects
unknown or mismatched pairs rather than silently substituting content.

## Scenario and Spatial Model

`ParkScenarioCatalog` owns scenario identity, deterministic seed, map bounds,
source cell, and authored parcel definitions.

The initial Bison Basin map contains:

| Parcel id | Display name | Initial bias |
| --- | --- | --- |
| `trailhead` | Trailhead | public entrance and damaged access |
| `visitor-ridge` | Visitor Ridge | revenue and disturbance |
| `quiet-meadow` | Quiet Meadow | habitat recovery |

Every parcel has authoritative Stability, Habitat, and Disturbance values in
`ParkMapState`. These values currently establish persistence and inspection
seams; First Reopening will make them player-controlled.

The same `ParkMapDefinition` answers boundary, parcel, adjacency, visitor-path,
and source-cell queries. Future thermal districts, access zones, wildlife
corridors, and Ranger work zones should reference stable parcel/cell ids rather
than introducing parallel spatial models.

## Economy Boundary

`ParkEconomy` owns all spendable balances:

- Cash;
- Conservation Sparks;
- Voxel Scrap.

Multi-resource spending is atomic. Every mutation records a typed reason,
source id, sequence, delta, and resulting balance in a bounded runtime ledger.
Existing `ParkSimulation.Cash`, `Conservation`, and `Scrap` properties remain
read-only adapters.

Prestige, conservation status, satisfaction, habitat, pressure, and Ranger
capacity remain metrics or limits, not currencies.

## Mission Compatibility

`MissionCatalog` maps all 19 legacy objective indices to stable objective ids.
`MissionProgress` owns the completed-id set and derives the current linear
objective.

Old saves with only `ObjectiveIndex` are expanded deterministically. New saves
write both the compatibility index and completed stable ids. Existing coach,
journal, objective copy, and completion predicates remain unchanged.

## Deterministic State

`DeterministicSimulationState` persists:

- the fixed-step simulation tick;
- a non-zero deterministic random state.

The current incident cycle remains unchanged. New random-looking restoration
events must draw from this persisted state rather than Unity randomness.

## Command and Snapshot Boundary

`IParkCommands` defines the mutation surface for building, interaction,
research, repair, demolition, parcel commitment/policy, shared field-crew work,
surge routing, district operating modes, emergency relief, automation, and
operating-debt recovery. `ParkSimulation` implements it.

`ParkSnapshot` provides a stable read model containing scenario/content
identity, simulation tick, current mission id, resources, prestige, pressure,
parcel state, the First Reopening chapter snapshot, and the Living Geothermal
operations snapshot. `ParkWorld.Commands` and `ParkWorld.Snapshot` expose these
seams without changing existing callers.

Construction preview and execution now share `ParkPlacementValidator`.
`ParkWorld.CanPlaceAt` delegates to `ParkSimulation.CanBuild`, removing the
previous duplicate path, blast-radius, occupancy, unlock, and affordability
rules.

## Save Contract

Save version remains `2` because all additions are backward-compatible fields.
New saves include:

- `ScenarioId`;
- `ContentVersion`;
- `SimulationTick`;
- `RandomState`;
- `CompletedObjectiveIds`;
- parcel metric records;
- stable structure definition ids.
- nested First Reopening phase, decision, crew, valve, and consequence state.
- nested Living Geothermal district, inspection, crew, budget, automation, and
  tutorial state.
- nested Controlled Public Access route, permit, staffing, shuttle, closure,
  recovery, budget, and tutorial state.
- nested Rewilding habitat components, goals, surveys, active project,
  populations, territories, trends, migration, and tutorial state.

The current content contract is `rewilding-1`. The earlier
`foundation-1`, `first-reopening-1`, `living-geothermal-1`, and
`controlled-access-1` contracts remain recognized sequential migration
sources, not parallel runtime variants.

Loading behavior:

1. Version 1 migrates through the existing campaign grant path.
2. Early version-2 JSON defaults missing foundation fields.
3. Unknown scenarios, mission ids, parcel ids, or mismatched build ids fail
   validation.
4. Derived connectivity and activity are still recomputed.
5. Restoring a save into the wrong scenario is rejected.

## Extension Rules

- Add scenario content through `ParkScenarioCatalog`; do not add scenario
  conditionals to presentation code.
- Use the existing parcel model for every new spatial system.
- Route every spendable-resource mutation through `ParkEconomy`.
- Add missions with stable ids and keep legacy index adapters until old saves
  are retired.
- Persist deterministic event state before using it in gameplay.
- Keep `ParkSimulation` as the facade while extracting one cohesive subsystem
  at a time.

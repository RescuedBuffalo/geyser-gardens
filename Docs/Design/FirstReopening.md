# Build 1: First Reopening

## Player Promise

First Reopening begins the moment Bison Basin earns Basin Certification. The
geyser damage has made the park unsafe for wildlife and visitors; the player
must restore one public parcel without sacrificing the whole landscape to
tourism.

The chapter is a five-minute deterministic stewardship scenario layered into
the existing campaign:

`diagnose -> commit -> prepare -> survive -> recover -> certify`

It temporarily owns Restoration Coach guidance and pauses generic field
operations. It does not insert or renumber any of the 19 stable campaign
missions.

## The Parcel Choice

The commitment is permanent for this chapter.

| Parcel | Starting identity | Opportunity | Risk |
| --- | --- | --- | --- |
| Visitor Ridge | 48 Stability, 34 Habitat, 70 Disturbance | `$22` recurring open-access income and existing visitor infrastructure | weaker ground and more restoration work |
| Quiet Meadow | 62 Stability, 68 Habitat, 22 Disturbance | safer recovery and a larger certification Prestige reward | `$14` recurring income and ecological risk if used as a relief sink |

Both parcels close when the chapter begins. The committed parcel becomes
Restricted; the other remains Closed.

## Access Policy

| Policy | Public use | Ecological behavior |
| --- | --- | --- |
| Closed | no platform admission or parcel income | Stability and Habitat recover; Disturbance falls |
| Restricted | platform admission capped at four | Habitat recovers slowly; Disturbance rises slowly |
| Open | normal platform capacity and parcel income | Stability and Habitat decline; Disturbance rises |

Restricted access requires at least 35 Stability, 20 Habitat, no more than 90
Disturbance, and no repair backlog. Open requires 55 Stability, 30 Habitat, no
more than 80 Disturbance, and no repair backlog.

The committed parcel must eventually remain Open for 100 simulation ticks.

## One Field Crew

Only one assignment can run at a time. Cost is paid atomically when dispatched.

| Assignment | Time | Cost | Result |
| --- | ---: | ---: | --- |
| Stabilize Ground | 30 s | `$60` | `+18 Stability`, `-4 Habitat`, `+6 Disturbance` |
| Restore Habitat | 36 s | `$50` | `+16 Habitat`, `-12 Disturbance` |
| Emergency Recovery | 40 s | `$80`, `2 Scrap` | clears backlog, `+20 Stability`, `+8 Habitat`, `-12 Disturbance` |

The single crew makes preparation a scheduling decision rather than a free
repair button. Assignments and their absolute completion ticks survive save and
load.

## Forecast Surges

The chapter schedules two fixed-tick events:

| Event | Forecast | Active |
| --- | ---: | ---: |
| Steam Pulse | 150 s | 20 s |
| Fault Rebound | 120 s after Steam Pulse | 25 s |

Steam Pulse adds `2.5 pressure/second`; Fault Rebound adds `3.5`. Both also
damage parcel Stability. Open parcels take the most damage and Closed parcels
the least.

Before a surge, the player chooses:

- Grid Route: full power, but full pressure and parcel exposure.
- Shield Visitor Ridge: `-2` available power while active, lower pressure,
  greatly reduced Ridge damage, transferred ecological risk in Quiet Meadow.
- Shield Quiet Meadow: the inverse tradeoff.

The valve locks while a surge is active. Routing both surges into the same
unprotected parcel can create a persistent Steam-Scalded Ground scar.

## Consequences and Recovery

An eruption, critically low Stability, or repeated relief discharge creates a
repair backlog and forces that parcel Closed. The scar is visible in the world
and its origin remains in the persisted decision ledger.

Emergency Recovery clears the active backlog and permits reopening. Historical
scar count is retained, so repair restores play without erasing the story of
the decision.

## Certification

First Reopening certifies after both surges when the committed parcel:

- is Open;
- has at least 55 Stability and 32 Habitat;
- has no more than 85 Disturbance;
- has no repair backlog;
- has completed 100 open-operation ticks;
- has no active field-crew assignment.

Certification grants `$180`, `2` Conservation Sparks, `3` Voxel Scrap, and
either `8` Prestige for Visitor Ridge or `12` for Quiet Meadow. Generic field
operations then resume and the existing Ranger Station mission can advance.

## Presentation Contract

- `B` opens the Stewardship Board.
- Operations always shows the next surge, current route, field crew, committed
  parcel, and the two access policies.
- The Board presents parcel metrics, policy controls, crew assignments, valve
  choices, and a persistent decision ledger.
- Restoration Coach focus opens the Board without choosing on the player's
  behalf.
- World parcel boundaries, trail gates, health bars, crew markers, commitment
  markers, and steam scars visualize authoritative state.
- Closed parcels block platform admission; Restricted parcels cap admission at
  four.

## Persistence

Save schema version remains `2`; the content contract advances from
`foundation-1` to `first-reopening-1`, then migrates additively to Build 2's
`living-geothermal-1` and Build 3's `controlled-access-1`.

- uncertified old saves retain normal onboarding and activate the chapter on
  certification;
- old saves at mission index 10 begin First Reopening;
- old saves past mission index 10 are grandfathered with the chapter complete;
- forecasts, policies, crew work, valve route, metrics, scars, and decision
  history round-trip;
- migration and certification rewards are idempotent.

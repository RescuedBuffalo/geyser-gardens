# Build 3: Controlled Public Access

> Status: implemented
>
> Content contract: `controlled-access-1`
>
> Activation: completes the Living Geothermal Coach

## Player Promise

Turn Bison Basin's reopened paths into a circulation economy without letting
profitable crowds destroy the scenery and habitat that visitors came to see.

The player operates Visitor Ridge and Quiet Meadow simultaneously. Each route
shows its permit plan, route load, queue, scenic value, service coverage,
admission cadence, spending multiplier, and ecological pressure. Changes affect
visitor admissions and world movement in the same session.

## Core Decision

Visitor Ridge is the durable revenue route. Quiet Meadow has stronger scenic
and habitat value.

The player can concentrate demand in a high-service district for reliable
income, or meter and disperse visitors to preserve the park. Neither answer is
permanently correct:

- shuttle waves, weather, geothermal pressure, staffing, powered amenities,
  Quiet Viewing, and existing parcel health change the best response;
- open routes can be profitable while degrading Habitat and increasing
  Disturbance;
- conservative routes recover ecology but sacrifice volume and can leave
  operating costs underfunded.

## Permit Plans

Each district has one persistent permit plan.

| Plan | Deck cap | Admission cadence | Economy | Ecology |
| --- | ---: | ---: | --- | --- |
| Open Admission | 6 | 0.65 seconds | Highest demand and base yield | Highest route load, disturbance, and habitat loss |
| Timed Entry | 4 | 1.15 seconds | Moderate yield and stable throughput | Lower disturbance |
| Conservation Pass | 3 | 1.55 seconds | Lowest immediate volume | Can reduce Disturbance and restore Habitat |

The existing Viewing Platform Quiet Viewing mode remains an ongoing control.
Its four-person cap still applies, reduces route pressure, and adds habitat
recovery. The effective platform capacity is the strictest active parcel,
permit, recovery, closure, and Quiet Viewing limit.

The first Coach step completes only after the two districts use different plans,
ensuring that the player sees a real comparison.

## Visitor Archetypes

Existing visitor archetypes now have access preferences and crowd tolerances:

- Families prefer Open Admission, value service coverage, and lose
  satisfaction on under-staffed routes.
- Photographers prefer Timed Entry and tolerate the busiest routes.
- Naturalists prefer Conservation Passes and react earliest to crowding.

Platform admission first selects a visitor whose preference matches the active
route plan, then falls back to any eligible visitor. Route load and service
coverage alter individual satisfaction and boredom while they move through the
park.

## Route Simulation

Each district models recurring arrival demand and staffed throughput.

Route load is driven by:

- the district queue;
- guests currently committed to the platform;
- an active shuttle wave;
- permit cadence;
- Quiet Viewing.

Queue growth has an explainable cause: arrivals exceeded staffed throughput.
Powered Visitor Centers and Rest Shelters improve service coverage. Staffing
then determines where that coverage is strongest.

The route bands are:

- Clear: below 40%;
- Busy: 40-64%;
- Crowded: 65-84%;
- Gridlocked: 85% or higher.

Parcel borders use the route band while Controlled Public Access is active.
Trail gates use the active permit plan and close fully during evacuation.
Geothermal risk remains visible on each parcel's health beacon.

## Staffing

Guest-service staffing has four persistent priorities:

- Unstaffed;
- Balanced;
- Ridge Priority;
- Meadow Priority.

Staffed access reserves one power and adds `$6` to each 20-second operating
cycle. Balanced staffing improves both routes. A district priority gives strong
coverage to one route and only limited support to the other.

This is deliberately an operating choice rather than a new staff currency.
Blackouts and missing amenities lower service coverage, exposing why a queue is
forming.

## Shuttle Waves

A shuttle costs `$30`, brings six additional visitors for 20 seconds, and has a
30-second scheduling cooldown.

Shuttles require staffed access, no operating debt, and an open/recovered park.
They boost the tourism multiplier while sharply increasing arrivals and route
load. This creates a planned stress test rather than a random crowd spike.

## Emergency Closure and Recovery

Emergency Closure becomes available when any of these is true:

- global pressure is at least 70%;
- at least two visitors are panicking;
- a route is at least 70% loaded;
- a shuttle wave is active.

Closure:

- immediately sets admission capacity to zero;
- ends an active shuttle arrival;
- clears most queued demand;
- visibly closes both route gates;
- suspends ordinary live incidents;
- sacrifices visitor satisfaction and tourism income.

Evacuation lasts 12 seconds. A 10-second staged reopening follows at a maximum
two-person platform cap and slower admission cadence. Normal permits return
automatically, so closure cannot trap campaign progress.

## Operating Budget

Every 20 seconds, the system pays:

- `$4` per Open Admission district;
- `$7` per Timed Entry district;
- `$5` per Conservation Pass district;
- `$6` when guest-service staffing is active.

A shortfall becomes explicit public-access debt. Both routes are forced to
Conservation Passes and staff become Unstaffed. The player can pay the debt from
the same management view, then choose a new operating strategy.

## Restoration Coach

The five-stage Controlled Public Access Coach teaches:

1. give the two routes different permit plans;
2. staff guest services;
3. dispatch a shuttle wave;
4. use Emergency Closure and finish staged recovery;
5. pay a full operating cycle without debt.

After all five stages, Coach ownership returns to the existing campaign
objective. The system continues as recurring management.

## Persistence

Save schema remains version 2. The additive state persists:

- initialization;
- district permit plans, queues, route load, admissions, and attributable
  disturbance;
- staffing priority;
- operating debt and next cost;
- shuttle duration and cooldown;
- closure and recovery timers;
- tutorial flags and response history.

`living-geothermal-1` migrates explicitly to `controlled-access-1`.
`foundation-1` and `first-reopening-1` continue through the full sequential
migration chain.

## Evidence Contract

Deterministic tests cover:

- route creation and readable defaults;
- Open Admission versus Conservation Pass tradeoffs;
- staffing, power reservation, shuttle cost, visitor demand, and cooldown;
- closure, zero admissions, staged reopening, and recovery;
- operating shortfall, forced conservation, debt payment;
- save migration and Coach handoff.

PlayMode coverage opens the Unity management surface, verifies both route cards
and explanatory metrics, changes a permit, assigns staff, dispatches a shuttle,
and starts an emergency closure.

Automated reachability does not validate final pacing. Human 1x playtesting
should tune arrival rates, operating costs, and how often intervention feels
necessary.

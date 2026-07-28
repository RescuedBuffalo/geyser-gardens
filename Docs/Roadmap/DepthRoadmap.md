# Geyser Gardens Depth Roadmap

## North Star

Geyser Gardens is a restoration-management game about making a damaged
geothermal park healthy enough for wildlife and safe enough for visitors.
Tourism funds recovery, but every reopening also creates traffic, disturbance,
maintenance, and political pressure.

The campaign should combine:

- the readable construction and animal welfare of a zoo builder;
- the satisfying unlock-and-expand cadence of a tycoon game;
- the forecasts, hard priorities, and recoverable consequences of a crisis
  survival game;
- the original Bison Basin loop of routing steam, restoring habitat, attracting
  wildlife, and earning conservation progress.

Depth should come from systems pulling on one another. New content should create
new decisions, not only extend the catalog.

## Foundation: Restoration Platform

Status: complete.

The foundation makes later depth safe to build:

- stable scenario, content, build, and mission identifiers;
- one authored parcel and spatial-query model;
- an atomic, auditable multi-resource economy;
- stable mission progress behind the existing tutorial index;
- persisted deterministic simulation tick and random state;
- a command boundary and read-only park snapshot;
- one placement validator shared by previews and committed builds;
- backward-compatible version-2 save defaults and version-1 migration.

The playable Bison Basin campaign and its existing public simulation surface
remain intact.

## World Build: Continuous Yellowstone

Status: connected visual foundation, authoritative Hayden Valley corridor,
camera-local detail streaming, and park-wide land persistence implemented;
playable connected-region rollout is next.

Turn the park from a local board surrounded by a map into one playable
landscape. Civilization and TerraScape are the spatial references: cells create
readable adjacency and ownership, while their edges remain map language rather
than physical walls.

### Implemented foundation

- one deterministic connected pointy-top hex field clipped to Yellowstone's
  authored silhouette;
- six terrain biomes and fourteen blended regional influences;
- batched terrain and border meshes;
- integrated roads, river, lake, terrain height, labels, and landmarks;
- the First Meadow displayed on the same surface as the Park Atlas;
- scale-aware labels and subtle status-driven parcel overlays;
- direct connectivity and runtime-presentation tests.

### Implemented vertical slice: Living Yellowstone corridor

The first complete world-tile contract is now proven in a connected Hayden
Valley corridor:

- give each corridor tile a stable identity, land condition, access policy,
  habitat values, occupancy, and discovery state;
- migrate restoration projects, structures, trails, and visitors from local
  coordinates to the shared hex graph;
- let the player choose a northward wildlife corridor or southward wetland
  connection, with different tourism, habitat, distance, and upkeep costs;
- make bison, elk, fox, and goose movement respond to habitat, water, quiet,
  season, barriers, and player work instead of fixed presentation loops;
- persist authoritative tile and route state while keeping meshes and group
  members replaceable presentation;
- stream and pool natural detail around the camera while the low-detail park
  surface and Atlas overlays stay continuously visible;
- persist dormant land records for all 516 eligible Yellowstone hexes across
  14 regions, without exposing hundreds of inactive sites in the opening UI.

The complete contract is specified in
[Living Yellowstone](LivingYellowstoneMilestone.md).

### Meaningful decision

Choose whether the first expansion protects a quiet northward wildlife
corridor or restores the water-rich southern route. Either can succeed, but
they produce different visitor demand, habitat resilience, crew travel, and
operating burdens.

### Definition of done

- The player can build and restore across the First Meadow and one connected
  expansion corridor without loading a separate area.
- Local and Atlas views show the same authoritative structures and land state.
- Region borders never block placement or movement by themselves.
- Tile-cluster access and ecological overlays explain why land is available,
  protected, recovering, or unsafe.
- A save made after expanding beyond the First Meadow restores exact tile,
  structure, route, and habitat state.
- Visitors and at least two wildlife groups use the same saved adjacency and
  barrier truth that the player changes.
- A continuous camera journey through the corridor remains responsive with
  production-density detail streaming.
- Both route choices are viable in a human 1x playtest and create visibly
  different park stories.

### Implemented world build: connected region activation

The corridor's save, land, and streaming contract now activates Canyon Country
as the first playable region beyond Hayden. After connecting the opening range,
the player spends `$35` and one Conservation Credit to survey 26 existing
Canyon lands, then chooses the six-site Scenic Rim or seven-site Quiet Passage.
Restoration spreads beyond the named passage sites, visitors use the connected
route, and bison cross only when the saved habitat graph is continuous. The
Park Atlas remains an overlay on the same simulation rather than a separate
board.

The management surface exposes only the authored passage, never all 516 land
records as a flat menu. Future regions must retain this pattern: an authored
decision, a recoverable burden, map cause-and-effect, and the same
route/access/work/wildlife authority already proven in Hayden and Canyon.

## Build 1: First Reopening

Status: implemented; automated, visual, build, and human 1x balance validation
are the remaining milestone gates.

Give the player one complete restoration-management story before expanding the
park.

### Player promise

Rehabilitate two damaged parcels, open one of them to a limited number of
visitors, and keep the first public day from undoing the recovery.

### Systems

- Give `visitor-ridge` and `quiet-meadow` visible Stability, Habitat, and
  Disturbance states.
- Add Open, Restricted, and Closed access policies per parcel.
- Forecast two geothermal surges early enough for the player to prepare.
- Add one field crew with travel time and one active assignment at a time.
- Add a basic valve or reroute choice that trades power, pressure, and recovery.
- Make admission and visitor routes respect parcel policy.
- Connect guest spending to open capacity and park satisfaction.
- Leave one attributable scar, repair backlog, or habitat setback when the
  player accepts risk.

### Meaningful decision

Open Visitor Ridge for stronger revenue while Quiet Meadow continues recovering,
or protect the ridge and accept slower funding. Neither choice should be a trap.

### Definition of done

- The player can explain why each parcel is healthy, closed, or at risk.
- The surge forecast creates at least two viable preparations.
- The crew cannot solve every problem simultaneously.
- Closing or restricting a parcel visibly changes visitors, revenue, and
  disturbance.
- A failed response is recoverable and clearly linked to a prior decision.
- A fresh 1x playthrough establishes the intended opening-hour pace.

### Implemented scope

- one permanent Visitor Ridge versus Quiet Meadow commitment;
- Open, Restricted, and Closed policies with platform admission and ecological
  effects;
- one exclusive field crew and three paid assignments;
- fixed-tick 150/20/120/25-second forecast and surge phases;
- Grid versus two parcel-shield valve routes with power, pressure, and
  transferred ecological risk;
- repair backlogs, persistent historical scars, and recoverable certification;
- decision ledger, Stewardship Board, Coach focus, Operations summary, and
  procedural parcel/crew/gate/scar world feedback;
- explicit `foundation-1` to `first-reopening-1` chapter migration, now followed
  by the Build 2 and Build 3 content migrations while save schema remains
  version 2.

## Build 2: Living Geothermal Districts

Turn the steam network from a construction puzzle into an operating system.

> Status: implemented on 2026-07-26.

### Systems

- Give geothermal sources readable temperature, output, pressure, and
  instability trends.
- Add valves, relief routing, inspection, and maintenance windows.
- Make structures accumulate condition loss from use, weather, and unsafe
  pressure.
- Expand the field crew into limited repair, inspection, and restoration tasks.
- Add operating costs and a short-term forecast panel.
- Let automation policies prioritize safety, tourism, or conservation without
  removing tradeoffs.

### Meaningful decision

Run the network hot to power amenities and fund recovery, throttle it to protect
habitat, or spend scarce crew time reinforcing the vulnerable district.

### Definition of done

- The player can trace a pressure or power problem to its source.
- At least two interventions solve the same incident with different side
  effects.
- Maintenance can be deferred, but the growing risk is legible.
- Automation has an explicit workload, priority, and opportunity cost.

### Implemented scope

- Visitor Ridge and Quiet Meadow have independent Run Hot, Balanced, and
  Conservation operating modes;
- each district exposes temperature, output, condition, instability, risk,
  source-pressure contribution, local Hub adjustment, tourism effect, and
  30-second trends;
- weather deterministically changes district wear and instability;
- connected structures accumulate local operating wear and become visibly
  damaged below 80% condition;
- the one shared field crew performs paid inspections and preventive
  maintenance, with persisted task ownership and deadlines;
- emergency relief removes 20 global pressure at a visible local ecological and
  infrastructure cost;
- operating costs recur every 20 seconds; shortfalls create exact debt, force
  Conservation mode, and retain a direct pay-and-recover path;
- Manual, Safety First, Tourism Yield, and Conservation automation priorities
  reevaluate every 10 seconds while reserving one power and `$4` per cycle;
- a five-stage Coach, priority summary, simultaneous two-district modal, world
  risk beacons, crew marker, and named controls expose every decision;
- deterministic system tests, PlayMode interaction coverage, and
  `foundation-1 -> first-reopening-1 -> living-geothermal-1` migration ship
  without increasing save schema version 2.

## Build 3: Controlled Public Access

Make visitors a management layer rather than a moving score source.

> Status: implemented on 2026-07-26.

### Systems

- Add observable route load, queues, scenic value, and service coverage.
- Make visitor archetypes choose destinations and tolerate conditions
  differently.
- Introduce permits, timed viewing, shuttle waves, and emergency closures.
- Connect crowd density to spending, satisfaction, habitat disturbance, and
  evacuation difficulty.
- Give amenities staffing and operating requirements.
- Keep Quiet Viewing useful as an ongoing tool, not a solved tutorial toggle.

### Meaningful decision

Concentrate visitors in durable high-service zones for reliable income, or
disperse them toward scenic habitat at higher ecological and operational risk.

### Definition of done

- The player can identify why a crowd or queue formed.
- At least two circulation interventions have different costs.
- Visitor behavior responds visibly within the same session.
- A profitable layout can still be ecologically irresponsible.
- Emergency closure and recovery work without trapping the campaign.

### Implemented scope

- Visitor Ridge and Quiet Meadow expose persistent route load, queue, scenic
  value, service coverage, spending multiplier, disturbance, and admission
  state;
- Open Admission, Timed Entry, and Conservation Passes have distinct capacity,
  cadence, revenue, and ecological outcomes;
- Families, Photographers, and Naturalists prefer different plans and respond
  differently to crowding and weak services;
- Unstaffed, Balanced, Ridge Priority, and Meadow Priority staffing trade one
  reserved power and recurring cash for route throughput and service;
- paid shuttle waves create a deliberate 20-second demand and revenue spike;
- Emergency Closure reacts to pressure, panic, route load, or an active
  shuttle, then restores access through a persisted staged reopening;
- Quiet Viewing remains an effective capacity and habitat-management control;
- recurring costs, debt, forced Conservation Passes, and direct debt payment
  keep failure recoverable and attributable;
- a simultaneous two-route Unity management view, world gates/borders,
  archetype behavior, priority rail, tooltip, and five-stage Coach expose the
  system;
- deterministic and PlayMode coverage plus
  `foundation-1 -> first-reopening-1 -> living-geothermal-1 -> controlled-access-1`
  migration ship without increasing save schema version 2.

## Build 4: Rewilding

> Status: implemented on 2026-07-26; human 1x pacing and final visual balance
> validation remain.

Make conservation an evolving ecological system.

### Systems

- Derive habitat quality from pressure, disturbance, shelter, water, vegetation,
  connectivity, and season.
- Let species establish territories, migrate between parcels, and avoid unsafe
  or crowded areas.
- Add restoration projects such as reseeding, wetland repair, quiet corridors,
  and invasive control.
- Add welfare and population trends, not only first-sighting objectives.
- Create competing viewing, breeding, and protection goals.
- Turn research into field knowledge that improves diagnosis and interventions.

### Meaningful decision

Protect connected habitat for long-term resilience, or use a recovered parcel
for public access that funds faster work elsewhere.

### Definition of done

- At least three species prefer meaningfully different conditions.
- Guest success can create a visible ecological downside.
- Wildlife continues to matter after its journal entry is complete.
- Population changes can be diagnosed from evidence available to the player.
- Habitat damage takes time and deliberate work to reverse.

### Implemented scope

- Visitor Ridge and Quiet Meadow now form one persistent living range with
  vegetation, water, shelter, connectivity, invasive pressure, quiet, thermal
  safety, Habitat Health, trends, field readings, and seasonal change;
- Shared Landscape, Scenic Welcome, Guard New Young, and Wildlife Refuge create
  explicit wildlife, tourism-income, capacity, and recovery tradeoffs;
- Read the Signs, native reseeding, springline repair, underbrush recovery, and
  Quiet Corridor projects spend existing resources and improve the land
  throughout a fixed-tick crew timer;
- the same ranger crew is exclusive across First Reopening, Geyser Care, and
  Rewilding, so a habitat response has a visible operational opportunity cost;
- Bison, Red Fox, and Elk have distinct suitability, carrying capacity,
  welfare, population trends, territories, migration, decline, and recovery;
- two-minute seasons and fifteen-second wildlife checks keep the ecosystem
  changing after journal discovery, while Field Optics improves diagnosis and
  outlooks;
- stewardship choices feed visitor capacity and income, and public-access load
  feeds quiet, vegetation, shelter, and wildlife wellbeing;
- the Unity-native Wildlife & Habitat surface, concise Coach, priority rail,
  project and territory world markers, and moving representative wildlife
  expose the system without making presentation authoritative;
- deterministic coverage and PlayMode interaction coverage protect the loop,
  and `controlled-access-1 -> rewilding-1` migrates without increasing save
  schema version 2.

## Animal Lives: Cottonwood Herd

> Status: first vertical slice implemented on 2026-07-28.

Turn the first reintroduced bison from a population icon into animals whose
lives can anchor later conservation and crisis decisions.

### Implemented scope

- Juniper, Sage, Willow, Flint, and Pebble persist with stable identities,
  parentage, generation, age, life stage, health, ranger familiarity,
  treatments, pregnancy, life events, and living status;
- deaths leave the animal in the lineage archive instead of deleting the
  campaign's history;
- Shared Range, Trailside Viewing, and Quiet Family Ground trade tourism income
  against condition, young-animal support, and breeding;
- a paid ranger checkup is the direct recovery action;
- a clean, quiet, healthy range and an unrelated adult pair gate a paid family
  watch;
- deterministic gestation creates a named saved calf whose starting health
  reads the land;
- the Cottonwood Herd management surface exposes the roster, parents,
  biography, condition, exact blockers, and care actions;
- local and park-scale wildlife now share one more appealing faceted low-poly
  anatomy kit, with durable Ludo direction and Blender source files;
- content advances to `animal-lives-1` without increasing save schema version
  2.

### Next depth gate

Human-playtest whether one checkup, one care posture change, and one calf create
attachment without becoming maintenance spam. Add visible named-animal
selection, gait animation, and animal-specific world feedback before expanding
the individual model to foxes, elk, or geese.

## Build 5: Crisis Operations

Add Frostpunk-like priority decisions without turning the park into a punishment
machine.

### Systems

- Introduce multi-day cold snaps, fire weather, contamination, quake swarms, and
  tourism shocks.
- Forecast probability and severity with uncertainty rather than hidden dice.
- Add an incident board for crew, power, evacuation, wildlife, and public
  communication priorities.
- Add temporary emergency policies with explicit costs and constituencies.
- Track trust among visitors, conservation partners, staff, and regulators.
- Let damage create persistent but repairable landscape and reputation changes.

### Meaningful decision

During a cascading event, choose which people, habitat, and infrastructure are
protected first. A good outcome should reflect preparation and priorities, not
perfect micromanagement.

### Definition of done

- A crisis stresses at least three established systems at once.
- Forecasts make the result attributable while preserving uncertainty.
- Every major loss has a recovery route.
- Emergency powers solve an immediate problem while creating a later cost.
- The park's condition after the event tells the story of the player's choices.

## Build 6: Bison Basin Resilience Verdict

Turn the first campaign into a replayable management scenario.

### Systems

- Add multi-season funding, restoration, and visitation targets.
- Branch park identity through policy and infrastructure commitments.
- Judge ecological health, public access, financial resilience, safety, and
  trust separately.
- Add grants, donors, regulators, local businesses, and conservation partners
  as sources of constraints and opportunity.
- Offer several viable end states instead of one universal score ladder.
- Use end-of-campaign maps and timelines to show what recovered, what was lost,
  and why.

### Viable identities

- Conservation Reserve: slow access growth, strong habitat, grant dependence.
- Public Wonder: high capacity and income, heavy service and disturbance burden.
- Resilient Utility Park: robust geothermal operations and emergency readiness.
- Balanced Commons: harder to optimize, but durable across all verdict axes.

### Definition of done

- At least three identities can complete the campaign.
- No single rating or currency hides major failures.
- End states reflect accumulated decisions, not only final inventory.
- A second run offers materially different priorities and recovery stories.

## Later Campaigns

New regions should remix the proven systems instead of discarding them.

- Frost-Bite: winter access, frozen infrastructure, migration corridors, and
  hard seasonal deadlines.
- Night-Bloom: nocturnal ecology, dark-sky tourism, predator conflict, and
  limited observation windows.
- Cascading Caldera: linked districts where failures and evacuations propagate.
- Prismatic Apex: a capstone landscape requiring mastery of geothermal,
  ecological, visitor, and crisis systems.

Each campaign should add one signature system and reuse the common scenario,
parcel, mission, economy, command, snapshot, and save contracts.

## Cross-Cutting Gates

Every build must:

- integrate at least three existing systems;
- present a real alternative with a different cost or consequence;
- expose cause, current state, forecast, and result;
- include a clear recovery path;
- preserve save compatibility or ship an explicit migration;
- use deterministic simulation tests for the decision loop;
- validate the relevant scene and presentation;
- receive a human 1x playtest before balance is declared complete;
- leave `ParkSimulation`, `IParkCommands`, and `ParkSnapshot` as coherent
  gameplay-facing contracts.

## Explicit Deferrals

Do not prioritize a larger build catalog, extra currencies, decorative animal
variety, a second campaign, or multiplayer until the Living Yellowstone
corridor proves that land restoration, access, tourism, and wildlife movement
share one authoritative world-tile loop and the existing campaign receives a
human 1x pacing pass.

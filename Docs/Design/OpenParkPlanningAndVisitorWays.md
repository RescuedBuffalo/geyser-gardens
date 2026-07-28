# Open Park Planning and Visitor Ways

> Status: implemented foundation
>
> Content contract: `open-park-planning-1`
>
> Replaces in normal play: preselected north/south Hayden corridors and visible
> candidate-route lines

## Player Promise

Yellowstone is open land, not a list of areas waiting to be unlocked in order.
The superintendent reads the ground, chooses which geysers are worth drawing
power from, decides where future habitat belongs, and builds the access that
makes later work possible.

The map offers opportunities rather than prescribed routes:

- strong thermal land can begin a local buried Steamline network;
- every solid land has a deterministic habitat reading for bison, elk, foxes,
  or geese;
- Park Roads bring higher visitor volume and funding but create traffic
  pollution;
- Ranger Trails carry fewer people on foot with a lighter ecological burden;
- visitor facilities and conservation work can follow the access the player
  actually built.

## Spatial Contract

South Gate at Yellowstone coordinate `(5, -12)` is the only starting anchor.
It is a visibly dressed arrival court on the southern park boundary and is not
a buildable land use.

`ParkRoad` and `RangerTrail` are normal saved `StructureState` records on
authoritative Yellowstone coordinates:

- one visitor way occupies the land's primary surface use;
- a buried Steamline may still share that land;
- a first Park Road must neighbor South Gate;
- later Park Roads must neighbor a connected Park Road;
- a Ranger Trail may begin beside South Gate, a connected Park Road, or a
  connected Ranger Trail;
- disconnected pieces cannot be placed;
- all other remote construction must be on or beside connected visitor access.

Connectivity, visitor routes, capacity, income, and pollution are derived from
saved structures. The presentation never owns a second route graph.

## Roads

A Park Road costs `$18`.

Each connected road segment contributes three units of traffic capacity after
the first gate allowance. Roads only create traffic pollution when a complete
road-and-trail visitor route attracts people. Each used road then adds pollution
to its own land and a smaller amount to all six neighbors during the ecology
cycle.

This makes road length and placement consequential:

- more road supports more arrivals and later tourist facilities;
- concentrating traffic protects distant habitat but intensifies pollution
  along the corridor;
- spreading roads opens more building fronts but scars more land;
- Bloom Vents and later restoration can offset the damage, but do not erase the
  road's ongoing burden.

## Ranger Trails

A Ranger Trail costs `$8`.

Each connected trail segment contributes two units of walking capacity. Trails
create local disturbance and quiet loss when visitors use them, but do not add
the road's exhaust pollution source.

Visitors follow the connected route from South Gate to the strongest
reachable trail destination. The current lightweight visitor groups animate
over this derived route. There are no pre-authored tourist corridors in open
planning.

## Land Reading

Selecting any solid land opens one field reading:

- biome and coordinate;
- water, forage, shelter, and quiet;
- the best-fitting future wildlife habitat and its potential;
- current pollution and disturbance;
- geothermal potential;
- whether a Geothermal Hub can begin a local network there;
- current road/trail access and traffic.

Habitat potential is deterministic and planning-facing. It does not create an
animal habitat by itself. A future habitat-construction milestone will turn the
reading into restoration, enclosure-free range, breeding, and reintroduction
decisions.

## Geothermal Choice

Thermal land with a geothermal potential of at least `82` is a local source.
A functional Geothermal Hub placed there begins a connected buried Steamline
network without requiring a line back to Buffalo Plains.

Weak or non-thermal ground still needs power delivered through a connected
Steamline. The Steamlines and Pollution map modes remain the diagnostic
surfaces for that decision.

## Visitor Economy

A visitor route requires at least one connected Park Road and one connected
Ranger Trail. Current foundation formulas are:

- road capacity: `2 + road lands * 3`;
- trail capacity: `1 + trail lands * 2`;
- route flow: the smaller capacity, capped at `16`;
- visible representative visitors: flow capped at `8`;
- twenty-second return: visitor spending plus a small route-length bonus.

These numbers establish a tunable simulation seam, not final balance. Later
tourist infrastructure will add parking, shuttle access, Welcome Lodges,
overlooks, ranger-guided tours, congestion, and service needs without replacing
the route authority.

## Presentation Contract

- The broad map keeps only light ecological and regional boundaries.
- Static region-to-region road ribbons are retired.
- North/south candidate lines, markers, labels, and colliders are hidden in
  open-planning campaigns.
- Built roads and trails use six reciprocal low-poly branches so adjacent
  pieces read as one continuous way. Roads read as warm gravel with pale
  shoulders; narrower earthen trails use small green edge stones.
- Visitor groups move over the same route returned by the simulation.
- The Build drawer separates `ACCESS` from `GUESTS`.
- LEAD Ranger Randy teaches two actions: open South Gate with two Road
  stretches, then branch two Trail stretches from that access.

## Compatibility

The old Hayden and Canyon route systems remain loadable for focused legacy
tests and exact old state. `OpenPlanningEnabled` selects the new player-facing
contract.

`BuildKind` values remain append-only:

- `ParkRoad = 13`
- `RangerTrail = 14`

`living-herd-1` saves migrate to `open-park-planning-1`, enable open planning,
and retain every existing structure, animal, ecology reading, and operation.
Save schema remains version 2.

## Next Depth Seams

The next builds should deepen this authority rather than add another map:

1. habitat designation and restoration on freely reached land;
2. parking, shuttles, visitor centres, overlooks, and trailheads whose capacity
   reads the built route;
3. traffic congestion, seasonal closures, ranger patrol coverage, and road
   maintenance;
4. animal range barriers and crossings that react to roads, trails, habitat,
   pollution, and herd lineage;
5. road removal, rewilding, and public-transit alternatives as recovery paths.

# Current Prototype State

> Snapshot: 2026-07-28
>
> Milestone: Open Park Planning and Visitor Ways
>
> Product assessment: the game now opens as a conservation story in Buffalo
> Plains, gives the player one clear LEAD Ranger Randy instruction at a time,
> protects the first required overlook from an economy softlock, and presents
> Juniper as the first reintroduced bison. The camera begins at management
> scale with faster travel across one continuous Yellowstone field. Buried
> steamlines are visible only in their map mode, create saved local pollution,
> and reduce habitat and wildlife suitability until restoration, shelter,
> repair, or Bloom Vents offset them. New construction now selects the
> continuous Yellowstone land itself: one primary surface use per hex, with one
> buried Steamline allowed below it. Existing fine-grid saves retain their
> exact positions through a compatibility path. Repeated natural land now
> composes visually: lake lands share one shoreline, forest and highland land
> carries one flowing authored canopy, and thermal basins no longer repeat one
> pool on every land. Canyon Country is now the first playable region beyond
> Hayden: the player surveys 26 connected lands, chooses a six-site Scenic Rim
> or seven-site Quiet Passage, restores a named route, and brings visitors and
> the Cottonwood Herd across the same saved land graph. Juniper, Sage, Willow,
> Flint, and Pebble now persist as individuals with age, health, parentage,
> ranger familiarity, treatment, pregnancy, births, and remembered deaths. A
> dedicated herd record connects those lives to habitat, pollution,
> disturbance, tourism, and funding. The shared runtime wildlife kit now uses
> faceted animal anatomy rather than cube placeholders, with durable Ludo and
> Blender source references ready for later rigging. Those named records now
> drive the visible bison pieces: the herd grazes, rests, drinks, watches,
> nurses, crosses the range together, keeps young beside their mothers, and
> visibly slows when an animal needs care.
> The active campaign no longer asks the player to commit to a pre-authored
> north or south route. South Gate is the only starting anchor: saved Park
> Roads and Ranger Trails grow from the access the player actually builds,
> visitors follow that derived network, road traffic funds restoration while
> polluting its corridor, and ordinary construction can follow access into
> otherwise open Yellowstone land. Every land reading now exposes its best
> future wildlife habitat and geothermal promise. Strong thermal ground can
> host a Geothermal Hub that begins a local buried Steamline network.
> Git baseline: initial commit `4225f6c`; current prototype work is uncommitted

## What Is Playable

Geyser Gardens now opens in the damaged First Meadow in Hayden Valley. The
player restores water, forage, and shelter directly in the world, watches the
five-member Cottonwood Herd return, and opens a screened trail before the
established Bison Basin management campaign begins. The broader campaign still
supports geothermal infrastructure, pressure and power, visitors, research,
wildlife, restoration operations, habitat management, and the Prismatic Apex.

The campaign contains:

- a `440 x 330` compressed Yellowstone overworld built as one deterministic,
  connected hex field with fourteen named regional influences, six biomes, an
  irregular park silhouette, roads, river, lake, mountain, and thermal
  landmarks;
- Buffalo Plains as a connected opening place made from many land hexes rather
  than one oversized “area” tile;
- a four-project, world-clicked First Meadow opening with gradual water,
  vegetation, windbreak, crew, trail, and herd feedback;
- the named Cottonwood Herd: Juniper, Sage, Willow, Flint, and Pebble;
- a persistent living record for those bison, including parents, generation,
  age, life stage, health, familiarity, treatments, pregnancy, births, and an
  archive that keeps deceased animals in the family story;
- saved daily behavior, forage/rest needs, range and destination for each named
  animal, with identity-preserving migration and mother-relative young;
- Shared Range, Trailside Viewing, and Quiet Family Ground postures that trade
  herd condition and breeding opportunity against visitor income;
- paid ranger checkups and a habitat-gated family watch that creates
  deterministic saved calves rather than adding population invisibly;
- LEAD Ranger Randy as the concise opening guide, with one physical action at a
  time and an intentionally self-appointed title;
- free Yellowstone planning from South Gate, with no visible candidate
  corridors or required north/south commitment;
- saved Park Roads and Ranger Trails whose reciprocal six-neighbor network
  drives reachability, visitor flow, income, disturbance, and traffic
  pollution;
- deterministic per-land habitat and geothermal readings, including selectable
  strong geysers that can begin local buried Steamline networks;
- representative visitor groups that follow the player-built route, plus saved
  bison, elk, red fox family, and Canada geese habitat destinations;
- the retired Hayden/Canyon authored-route systems retained as compatibility
  data for exact old saves and focused tests, not as the active player path;
- faster local, travel, focus, and Park Atlas camera scales, with dozens of
  land hexes visible by default;
- 19 guided objectives with explanations, live checklists, and focus actions;
- 15 buildable structure kinds;
- authoritative Yellowstone-land placement for all new construction, with one
  surface use, one optional buried Steamline, reciprocal ranger-project
  conflicts, land-scale previews, and biome/pollution forecasts;
- pressure, eruptions, damage, repair, connectivity, power capacity, and
  blackouts;
- Bison, Red Fox, and Elk documentation rules;
- visitor archetypes, capacity, satisfaction, boredom, panic, shelters, platform
  metering, and beacon waypoint routing;
- five research purchases using Conservation Credits and Salvage;
- four timed operations, a park rating, and a Prismatic Apex endgame;
- version-2 JSON persistence with version-1 migration;
- two recurring geothermal operating districts with condition, instability,
  weather trends, forecasting, maintenance, relief, automation, and debt;
- two recurring public-access routes with route load, queues, permit plans,
  visitor preferences, staffing, shuttles, closure/recovery, ecology, revenue,
  recurring costs, and debt;
- two evolving habitats and three persistent species populations with
  stewardship goals, field readings, seasonal needs, projects, welfare,
  carrying capacity, migration, decline, and recovery;
- authored low-poly spring, forage, windbreak, and shelter art in the First
  Meadow, with runtime-generated placeholder art elsewhere;
- six authored low-poly map-dressing models for meadow, pine, thermal, ranger
  station, screened trailhead, and quiet viewing shelter;
- separate moving park-scale bison, elk, red-fox-family, and Canada-geese group
  actors, with population-scaled formations, local/atlas presentation, and a
  shared faceted anatomy kit with readable heads, eyes, ears, horns, antlers,
  hooves, tails, and wings;
- Landscape, Steamlines, and Pollution map modes on one shared world;
- underground steamlines that remain invisible in Landscape mode while their
  functional network is painted in Steamlines mode;
- saved per-hex pollution from connected geothermal infrastructure, with
  Habitat Health, wildlife suitability, cleanup, map-overlay, and save/load
  consequences;
- runtime-generated UI, audio cues, particles, lighting, weather, day phase,
  and planning overlays.

The approved world-art direction is now stylized low-poly 3D rather than voxel
art. The current procedural presentation already follows that direction
closely, so no gameplay, save, or asset migration is required at this stage.
Future authored Blender, Ludo, Aura, and Scenario assets must follow
[`Docs/Design/ArtDirection.md`](../Design/ArtDirection.md).

## Progress by Pass

### Open Park Planning and Visitor Ways

The active post-meadow game now begins from land rather than a route menu:

- South Gate at `(5, -12)` is the only access anchor and is visibly dressed
  at Yellowstone's southern boundary;
- the first Park Road must touch the gate and later road must grow from
  connected road;
- Ranger Trails can branch from the gate, road, or connected trail;
- all visitor ways are normal saved Yellowstone surface structures, while one
  buried Steamline may still pass underneath;
- remote tourist, ranger, habitat, and geothermal construction must follow the
  access the player built;
- roads carry three capacity per land and trails carry two, so the smaller side
  of the network limits visitor flow;
- traffic creates saved road and roadside pollution only when visitors use a
  complete road-and-trail route;
- visitors animate over the simulation's derived route instead of an authored
  decorative line;
- selecting any solid land shows habitat fit, water, forage, shelter, quiet,
  pollution, disturbance, geothermal potential, power-source viability, and
  current access;
- a Geothermal Hub on strong thermal ground begins a local Steamline network;
- static park-road ribbons and north/south candidate lines, markers, labels,
  and colliders are absent from open-planning play;
- the Build drawer separates ACCESS from GUESTS, and Randy teaches two connected
  road pieces followed by two connected trail pieces.

The active content contract is `open-park-planning-1`. `living-herd-1` saves
migrate additively and retain all existing ecology, infrastructure, operations,
and animal records. The detailed contract is
[`Docs/Design/OpenParkPlanningAndVisitorWays.md`](../Design/OpenParkPlanningAndVisitorWays.md).

### Buffalo Plains Opening and Pollution

The latest pass reorganizes the first minutes around conservation and visible
land instead of recurring pressure clicks:

- the opening place is Buffalo Plains, a collection of connected hexes;
- every eligible land hex can carry natural dressing while structures and
  projects resolve as one primary land story;
- Randy introduces the new superintendent, explains why the land matters, and
  keeps the Priority Rail to one current action;
- Juniper is named in the world as the first reintroduced bison and leads a
  five-member opening herd, while park-scale bison formations can show up to 20
  representatives;
- visible neglect, litter, dead growth, and bare ground recede as the first
  three habitat projects advance;
- the first Scenic Overlook receives a reopening grant when necessary, so
  spending cash before that objective cannot trap the tutorial;
- pressure rises slowly enough to support planning, and an established
  Hub/Valve/Call network is nearly pressure-neutral;
- mouse-wheel zoom is exponential and the normal camera opens at a broader
  management scale;
- Canada geese travel only between lake habitats and settle onto the water
  instead of hovering indefinitely over a thermal feature;
- `V` cycles Landscape, Steamlines, and Pollution;
- buried steamlines render only while placing infrastructure or in Steamlines
  mode;
- connected infrastructure pollutes its nearest hex and neighbors;
- pollution lowers Habitat Health and wildlife suitability, persists in saves,
  and is reduced by land restoration, quiet shelters, repairs, and Bloom Vents.

The authoritative contract is
[`Docs/Design/BuffaloPlainsOpeningAndPollution.md`](../Design/BuffaloPlainsOpeningAndPollution.md).

### Continuous Yellowstone Map

The regional-island blockout has been replaced by one connected world surface:

- more than 450 deterministic hex tiles are clipped to the authored
  Yellowstone silhouette;
- Meadow, Forest, Highlands, Thermal, Canyon, and Lake biomes share the same
  mesh and flow directly into one another;
- fourteen named places remain stable identities and map influences without
  becoming separate boards;
- hidden land seams disappear inside one natural feature, while restrained
  boundaries and a dedicated shoreline describe actual landscape changes;
- roads, the Yellowstone River, the lake, thermal features, mountains, and
  park labels follow the terrain;
- the First Meadow now sits directly on the same tile field used by the Park
  Atlas; its old circular ground, rectangular route, and cliff fence are gone;
- the local visitor route now follows an irregular path, and parcel boundaries
  remain faint unless crowding, geothermal danger, or active restoration makes
  them relevant;
- region labels are scale-aware: visible in the Atlas and hidden at local
  management zoom;
- the field and borders are combined meshes rather than hundreds of tile
  GameObjects.

This is now both a spatial-data foundation and one authoritative gameplay
slice. The First Meadow and first Hayden expansion use stable Yellowstone
coordinates. Every eligible non-lake hex now has deterministic saved land,
region, ecology, and activation defaults, while established Bison Basin
structures still use their compatibility models. Canyon Country now proves the
first connected regional activation inside this contract without creating a
second board or spatial system.

### Cohesive Natural Landscapes

The latest art-system pass keeps each land authoritative while removing the
repeated-board look:

- Meadow, Woodland, Thermal, Canyon, and Water are derived presentation
  features built from connected six-neighbor components;
- no border is drawn between neighboring lands in the same feature;
- Yellowstone Lake is one water surface with one external shoreline;
- Forest and Highlands share a deterministic world-space lodgepole canopy;
- the canopy uses mature, young, and wind-scoured authored sources for Natural,
  Restoring, and Damaged land;
- visible trees are combined by material instead of creating one GameObject per
  tree;
- Built woodland land clears its own footprint without changing adjacent land;
- the Park Atlas releases the canopy and local view restores it;
- one authored thermal accent sits at the centre of each connected basin rather
  than repeating on every thermal land.

The inspected opening view held 97 trees across 32 Woodland lands in four
material batches. Save schema and content contract are unchanged. The durable
contract and evidence live in
[`Docs/Design/LandscapeCohesion.md`](../Design/LandscapeCohesion.md)
and
[`Docs/Validation/LandscapeCohesionValidation.md`](../Validation/LandscapeCohesionValidation.md).

### Tile Dressing and Moving Wildlife

The first park-map art pass now treats tiles and wildlife as separate layers:

- every eligible non-lake hex can host one natural land composition, acquired
  only inside camera-local or travel radii;
- three existing-park landmark tiles demonstrate the built replacement
  contract;
- the broader opening view streams a local subset plus three landmarks rather
  than keeping the whole park resident;
- released natural models are pooled by authored variant and reused while
  panning; a stationary camera does not rescan the park;
- the six grounded Blender-authored GLBs still load from
  `Resources/YellowstoneTileArt`;
- natural micro-dressing is fully released in the Park Atlas while built
  landmarks remain;
- bison, elk, red fox families, and Canada geese are independent moving group
  actors, never part of a tile mesh or texture;
- the three managed mammals retain park-scale fallback loops outside Hayden,
  then yield to saved Living Yellowstone destinations inside the first range;
- geese fly above the terrain in a V formation and choose calm water from the
  same saved habitat state;
- local groups and map groups use representative visible members instead of
  one expensive agent per simulated animal.

The current animal shapes are now a shared faceted low-poly runtime kit rather
than separate cube placeholders. Outside the first Hayden corridor, park-scale
loops remain presentation fallbacks and full population ecology is still
abstract. The durable scale design and earlier evidence live in
[`Docs/Design/YellowstoneTileArtAndHerdScale.md`](../Design/YellowstoneTileArtAndHerdScale.md)
and
[`Docs/Validation/YellowstoneTileAndHerdValidation.md`](../Validation/YellowstoneTileAndHerdValidation.md).

### Animal Lives and Herd Lineage

The Cottonwood Herd now bridges population ecology and animals the player can
care about:

- the five founders receive stable saved identities, parentage, ages, health,
  familiarity, treatment history, life events, and living status;
- Juniper and Sage are Flint and Pebble's known parents, while Willow's separate
  recovery lineage gives the first family watch a safe unrelated pairing;
- Shared Range balances access, Trailside Viewing raises visitor income by 12%
  while wearing on condition, and Quiet Family Ground lowers income by 12%
  while protecting young and allowing a family watch;
- a `$35` ranger checkup is the direct recovery action, while habitat repair
  remains the efficient long-term answer;
- a `$70` plus one-Conservation-Credit family watch requires healthy, clean,
  quiet land and creates a deterministic named calf after 900 ticks;
- calf health reads habitat and pollution at birth, and deaths remain in the
  family archive;
- the Unity-native Cottonwood Herd screen shows the roster, parents, biography,
  current activity and place, condition, pregnancy, range posture, exact
  blockers, and actions without turning wildlife into inventory;
- `LowPolyAnimalFactory` now supplies one faceted visual language to local and
  park-scale bison, elk, foxes, and geese;
- named bison occupy the first park-scale herd slots, animate through grazing,
  water, rest, watch, nursing, travel, and care poses, and retain anonymous
  population pieces behind them for 5–20-animal scale;
- a Ludo concept sheet is saved locally, and Blender 5.1 generated a durable
  `.blend`, four GLBs, and a review render from the checked-in recipe.

The authoritative contract is
[`Docs/Design/AnimalLivesAndHerdLineage.md`](../Design/AnimalLivesAndHerdLineage.md).

### Living Yellowstone (legacy route foundation)

This authored north/south and Canyon route slice established the saved
park-land, ecology, visitor, and wildlife authority used by open planning. Its
route-choice UI and visible candidate lines are now retired from normal play.
The systems remain loadable for exact old state and focused regression tests.

After restoring the First Meadow, the Restoration Coach now asks where the
park should grow:

- the north wildlife corridor is cheaper, quieter, and stronger for bison and
  elk shelter, but returns tourism more slowly;
- the south wetland route offers water, geese, scenery, and earlier income, but
  suffers greater disturbance and wear;
- committing creates six stable saved sites on the continuous map, with the
  southern route bending around Yellowstone Lake rather than crossing it;
- Restore Land, Lay Ranger Trail, Ranger Field Station, Quiet Viewing Shelter,
  and Repair Site all occupy the same ranger crew used by the established
  campaign;
- Protected Range, Ranger-Guided Visits, and Open Trail trade recovery and
  quiet against visitors, recurring income, disturbance, and condition;
- route masks are reciprocal and saved, connected reachability is derived, and
  damaged sites remain recoverable;
- bison, elk, red fox families, and Canada geese choose destinations from
  water, forage, shelter, quiet, and disturbance;
- map site markers, built dressing, visitor groups, wildlife actors, the Atlas,
  management screen, and save/load all read the same simulation snapshot;
- a concise four-step guide teaches commitment, two recovered sites, three
  connected sites plus one facility, access, and visible wildlife movement;
- after Hayden is connected, Randy directs a Canyon Country survey, explains
  the exact Cash and Conservation Credit cost, and asks the superintendent to
  choose the higher-tourism Scenic Rim or quieter-habitat Quiet Passage;
- the selected passage exposes only six or seven named work sites while all 26
  Canyon lands remain saved and visible on the continuous map;
- recovery spreads from restored passage sites into adjacent Canyon land, and
  bison only cross after a continuous safe habitat path exists.

The saved authority now contains all 516 non-lake Yellowstone hexes across all
14 named regions. Seven places form the opening Hayden range. Surveying Canyon
Country activates its 26 existing land records, then the selected six- or
seven-site passage becomes the authored management route; the rest of the park
remains dormant. Old saves preserve exact work, ecology, routes, access, and
wildlife destinations while receiving an unsurveyed Canyon default.

The content contract is `regional-activation-1`. Save schema remains version 2
with additive sequential migrations through `living-yellowstone-2` and
`world-hex-construction-1`.

### Yellowstone World Foundation

The newest pass replaces the small-tabletop premise with a two-scale world:

- `YellowstoneWorldLayout` owns stable regional identities and compressed
  positions based on the supplied illustrated Yellowstone map;
- the former `52 x 44` tabletop is now Hayden Valley's detailed local district
  inside a roughly `440 x 330` park;
- `F` returns to the First Meadow, while `Tab` toggles a deliberate Park Atlas;
- new saves begin before construction, visitors, pressure problems, or crisis
  timers;
- Wake the Spring, Bring Back the Forage, and Raise a Windbreak may be
  completed in any order with one visible field crew;
- the first project reveals signs, the second brings two scouts, and the third
  brings the full five-bison herd;
- the Screened Trail remains locked until the habitat work is complete;
- existing `rewilding-1` saves migrate forward with the meadow already
  restored;
- this foundation advanced through `yellowstone-foundation-1`; the current
  connected-region content contract is `regional-activation-1`, while save
  schema remains version 2.

The blockout is intentionally an authored-asset replacement surface rather
than final art. Generation and import briefs live in
[`Docs/Art/YellowstoneAssetGenerationBriefs.md`](../Art/YellowstoneAssetGenerationBriefs.md).

### First Meadow Authored Habitat

Scenario's `Default Project` contains three approved 2K First Meadow concept
sheets plus isolated pine, meadow, and spring references. The accepted Scenario
pine and meadow were preserved as hero candidates; the open-surface spring was
rejected.

A deterministic Blender 5.1 production pass now supplies dry, recovering, and
restored spring and meadow states plus young, optimized mature, wind-scoured,
and fallen lodgepole forms. Ten grounded Resources prefabs replace the
procedural spring, forage, and windbreak only when the entire authored set
loads. Their state follows persisted restoration progress without changing
simulation or saves. The fully restored authored layer uses 23 enabled
renderers; the procedural trail, herd, and broader park remain intact.

Full lineage and integration evidence are in
[`Docs/Validation/FirstMeadowScenarioArtValidation.md`](../Validation/FirstMeadowScenarioArtValidation.md)
and
[`Docs/Validation/FirstMeadowAuthoredArtIntegration.md`](../Validation/FirstMeadowAuthoredArtIntegration.md).

### Vertical Slice

The first pass proved the core dependency chain:

`pressure -> connected infrastructure -> safe viewing -> wildlife photo -> rewards`

It established deterministic simulation, runtime composition, placement,
camera/input, save/load, presentation feedback, and automated tests.

### Bison Basin v1

The second pass converted the short slice into a broader management campaign:
capacity-based power, research spending, three species, habitat growth, visitor
facilities, live operations, Siphon storage, rating, Apex progression, and
expanded presentation.

### Onboarding and Crowd Control

The latest passes added the Restoration Coach, field guide, disabled-control
tooltips, clearer recovery instructions, and four-person Quiet Viewing for the
Red Fox objective. Platform admissions are staggered, Open Viewing caps at six,
Quiet Viewing caps at four, and visitors use beacons as approach waypoints
instead of crossing the park as one herd.

The current Guide is now a scan-first `Start Here / Controls / Terms` surface
instead of a full-screen rulebook. Its first page contains only three
first-shift principles and the live Coach action; four colored concept chips
open durable field notes. Hover explanations now use content-sized warm-paper
cards rather than fixed `480x300` panels, retain exact disabled-control
blockers, and flip safely at screen edges.

### Restoration Foundation

The latest engineering pass established the seams required for the
restoration-first roadmap without changing the playable campaign:

- stable scenario, content, build, parcel, and mission ids;
- three authored Bison Basin parcels with persisted Stability, Habitat, and
  Disturbance state;
- one atomic Cash/Sparks/Scrap economy ledger;
- stable mission progress behind the legacy objective index;
- persisted simulation tick and deterministic random state;
- `IParkCommands` and `ParkSnapshot` boundaries;
- one placement validator shared by preview and execution;
- backward-compatible version-2 defaults plus stricter save validation.

### Build 1: First Reopening

The first restoration-management chapter now begins at Basin Certification:

- commit once to Visitor Ridge or Quiet Meadow;
- manage Open, Restricted, and Closed access;
- schedule one field crew across stabilization, habitat restoration, and
  emergency recovery;
- prepare for two persisted fixed-tick geothermal surges;
- choose full-power Grid Route or shield one parcel while accepting two-power
  load and transferred ecological damage;
- earn parcel tourism income without letting access undo the restoration;
- recover from repair backlogs while retaining visible and persisted scars;
- certify the reopening, resume field operations, and continue the original
  19-mission campaign.

The Stewardship Board, Restoration Coach, Operations rail, trail gates, parcel
boundaries, metric bars, crew markers, and scar props expose the chapter's
cause-and-effect state.

### Unity UI V3: Polished First Slice

The approved Figma V3 direction now has a functional Unity-native first slice:

- a `1440x810` uGUI shell using the Living Park palette and height-matched
  scaling that keeps the vertical contract intact on ultrawide displays;
- a top status bar bound to real pressure, power, resources, rating, day,
  weather, speed, and pause state, now with a segmented pressure target band and
  colored resource marks;
- three separate floating Build, Manage, and Guide cards that leave the world
  visible between controls;
- a live priority rail made from discrete paper cards, severity chips, and
  color-coded edge accents; it preserves the Restoration Coach, park operations,
  district entry point, and field log, then collapses to one operations card
  while the Build Drawer is open;
- a full-width Observe context strip with a clear mode chip plus exact placement
  cell, rotation, validity, and blocker feedback, including every required
  resource cost;
- a categorized Build Drawer with visible monogram icon tiles, one-line purpose
  copy, cost/resource anatomy, readiness or lock state, repair, and removal;
- reusable runtime nine-sliced cards, rounded controls, borders, soft shadows,
  hover/pressed states, and less muddy disabled controls across all uGUI
  surfaces;
- a real System Menu with resume, save, load, guide, restart confirmation, and
  quit actions, plus explicit keyboard/controller navigation within the menu;
- centralized `Esc`, `B`, `M`, and `H` behavior with camera and world input
  blocked behind modal surfaces;
- pause ownership for both the fresh-game Guide and System Menu, restoring the
  player's prior pause state when each surface closes;
- a compact progressive Field Guide and content-sized tooltip contract with
  stable object names and explicit PlayMode geometry checks;
- priority severity that treats a live restoration surge as Critical even when
  global pressure is still low;
- compatibility with the existing Journal, Stewardship Board, Coach focus
  actions, and stable PlayMode object names.

Inspect, Crisis prioritization, and the full tabbed Park Management migration
remain the next V3 surfaces.

### Game Voice and Language

The playable campaign now has one active language authority and a coordinated
copy pass across its highest-friction surfaces:

- a warm park-naturalist voice with working-ranger clarity;
- `Restoration Map`, `Geyser Care`, and `Trails & Visitors` as the three
  management fantasies;
- player-readable land health (`Ground Safety`, `Habitat Health`, and
  `Wildlife Stress`) instead of unexplained simulation fields;
- a first-restoration choice that explains Visitor Ridge versus Quiet Meadow
  without exposing parcel or commitment jargon;
- more evocative building and research names with exact mechanical
  descriptions;
- `Field Notes`, `Salvage`, and `Park Renown` as the displayed resource names;
- stable internal IDs, enum values, save fields, and named-control contracts.

The authority is [`Docs/Design/GameVoice.md`](../Design/GameVoice.md). Future UI,
tutorial, journal, alert, and narrative copy should be reviewed against it.

### Build 2: Living Geothermal Districts

After First Reopening certification, Visitor Ridge and Quiet Meadow become
independently operated geothermal districts:

- Run Hot, Balanced, and Conservation modes create different pressure, output,
  local hub-capacity, tourism, habitat, disturbance, wear, and operating-cost
  outcomes;
- district temperature, output, condition, instability, risk, and 30-second
  trends are readable in a simultaneous two-card management view;
- a paid 15-second Inspection uses the only field crew and reveals precise
  forecasts for 60 seconds;
- 25-second Preventive Maintenance restores district and structure condition,
  reduces instability, improves the parcel, and clears repair backlog;
- Emergency Relief cuts global pressure immediately but damages local
  Stability, Habitat, Disturbance, and infrastructure;
- structures now accumulate mode- and weather-driven condition loss;
- recurring 20-second operating cycles can create explicit debt, force both
  districts into Conservation, and be recovered by paying the debt;
- Manual, Safety First, Tourism Yield, and Conservation automation priorities
  have visible rules, a one-power reservation, and recurring cash overhead;
- one shared crew is enforced across Build 1 and Build 2;
- the five-stage Coach, priority rail, world risk beacons, crew marker, tooltip,
  save migration, and named modal controls expose the system end to end.

At the Build 2 boundary the content contract became `living-geothermal-1`.
Save schema remained version 2, with explicit migration from both
`foundation-1` and `first-reopening-1`.

### Build 3: Controlled Public Access

After the Living Geothermal Coach, Visitor Ridge and Quiet Meadow become a
circulation economy:

- both routes expose load, queue, scenic value, service coverage, spending,
  disturbance, permit cadence, and current admission state;
- Open Admission, Timed Entry, and Conservation Passes trade capacity and
  revenue against congestion and ecological recovery;
- Families, Photographers, and Naturalists prefer different plans and tolerate
  crowds and weak services differently;
- guest-service staffing reserves one power and adds operating cost, with
  Balanced, Ridge Priority, and Meadow Priority coverage choices;
- a paid shuttle brings a deliberate 20-second demand and revenue surge;
- Emergency Closure responds to pressure, panic, crowding, or an active shuttle,
  then recovers automatically through a two-person staged reopening;
- existing Quiet Viewing remains a live crowd-control and habitat-recovery tool;
- 20-second operating cycles can create explicit debt, force Conservation
  Passes, and be recovered through direct payment;
- the simultaneous two-route management view, world gates and route bands,
  priority rail, tooltips, archetype behavior, and five-stage Coach expose the
  system end to end.

Build 3's content contract was `controlled-access-1`. Save schema remains
version 2, with sequential migration from `foundation-1` through
`first-reopening-1` and `living-geothermal-1`.

### Build 4: Rewilding

After the Trails & Visitors Coach and Living Soil Study, the two public areas
become one living range:

- each area exposes vegetation, water, shelter, connectivity, invasive
  pressure, quiet, thermal safety, Habitat Health, trend, and a survey-gated
  diagnosis;
- Shared Landscape, Scenic Welcome, Guard New Young, and Wildlife Refuge trade
  tourism income and visitor space against habitat recovery and species needs;
- Read the Signs, native reseeding, springline repair, underbrush recovery, and
  Quiet Corridor projects improve the landscape gradually while occupying the
  same ranger crew used by earlier restoration and geyser care;
- Bison, Red Fox, and Elk now retain estimated populations, welfare, carrying
  capacity, territory suitability, trends, and migration after their journal
  entries are complete;
- fifteen-second wildlife checks and two-minute seasons create recurring,
  attributable changes rather than hidden random events;
- public-access load and geothermal care feed habitat quality, while
  stewardship choices feed visitor capacity and income;
- Wildlife & Habitat presents both areas and all three species together, with
  compact driver bars, field causes, outlooks, exact project costs, and
  cross-navigation to the earlier management surfaces;
- the low-poly world shows habitat status, active work, territory presence, and
  representative animals shifting between ranges without turning GameObjects
  into simulation truth.

The Rewilding management layer remains intact beneath the `animal-lives-1`
content contract. Save schema remains version 2, with sequential migration
through `rewilding-1`, `yellowstone-foundation-1`, `living-yellowstone-1`,
`living-yellowstone-2`, `world-hex-construction-1`,
`regional-activation-1`, `animal-lives-1`, `living-herd-1`, and
`open-park-planning-1`.

## Verified Current Baseline

| Gate | Result |
| --- | --- |
| Unity compile | No compilation errors |
| Current EditMode baseline | 106 passed, 0 failed, 0 skipped in a clean Unity 6000.5.4f1 project copy |
| Living-herd focused EditMode | 7 passed, 0 failed (`eeb5c8cf1ecf4025812cc1070d738ee7`) |
| Connected-region focused EditMode | 19 passed, 0 failed, 0 skipped (`3164144a85d34b92aa094601c9ce4bf2`) |
| Connected-region focused PlayMode | Living Yellowstone and Canyon interaction cases: 2 passed, 0 failed (`1427b88d58b349fc8fb3231ac9f2aae5`) |
| Current authored PlayMode evidence | 23 cases are authored. The new Open Park Planning path passed directly, 1 passed and 0 failed; the prior 22 cases retain their named-run evidence |
| Landscape cohesion PlayMode group | 3 passed, 0 failed, 0 skipped (`75d7017a08294efaaf8de2dc19f0a3b8`) |
| World-land construction focused EditMode | 5 passed, 0 failed (`c37566d62d97488dad2336456e603e4d`) |
| World-land construction focused PlayMode | 1 passed, 0 failed (`f084c63a2aff4e2d9d680f111de2259f`) |
| Current Buffalo Plains/runtime group | 6 passed, 0 failed (`4263c412ca33439c9d060d0a9353f3d2`) |
| Buffalo Plains runtime group | 5 passed, 0 failed, 0 skipped: opening art, map modes, wildlife, Atlas streaming, and Priority Rail (`4c7c930070a748ad97c7f9f35167d5cf`) |
| Fresh-campaign onboarding | 1 passed, 0 failed (`7c0738f081484d209c1de9336b299f20`) |
| Aggregate PlayMode note | The command-line wrapper discovered all 23 authored cases but returned its known zero-executed aggregate result; exact named groups remain authoritative because the file shares and restarts one scene |
| Current scene validation | 1 configured scene, 3 authored GameObjects, 0 missing scripts |
| Current Windows development build | strict clean Windows x86_64 development build, 0 errors, 212,297,362 bytes |
| Current standalone smoke | Open Park Planning player remained alive and responsive at 1280x720 for 15 seconds; 0 exception, assertion, missing reference, fatal error, build failure, or crash matches |
| Current executable SHA-256 | `3F0C17085D75EFA926E91C6097DB4E05532B5986F4E3F7927E6A6413BC8C35F2` |
| Current runtime DLL SHA-256 | `93F6DA9AAC05D48CF9DFC7F441578B211264C54814A2A5B4BF946D10038B03A0` |
| Current visual QA | At 1440x810, South Gate, connected gravel Roads, narrower earth Trails, visitors following the saved network, hidden legacy connector routes, and the open-planning management readout all passed atlas and close-view inspection |
| Continuous-map focused EditMode | 1 passed, 0 failed (`af3c462012d84b4a9425f85ac3cb2da8`) |
| Continuous-map focused PlayMode | 1 passed, 0 failed (`30148829a7a1499abca68606e6656679`) |
| Focused Yellowstone foundation | 6 passed, 0 failed, 0 skipped (`7bbe19deabe240b6bce071b350b88bd6`) |
| Focused Build 4 EditMode | 9 passed, 0 failed, 0 skipped (`495a87a973564bb0a4a99492bfe2fae6`) |
| Focused Build 4 PlayMode | 1 passed, 0 failed, 0 skipped (`70288e5f21ef4de5a0c03f86c9e81876`) |
| Focused Build 3 | 6 EditMode and 1 PlayMode passed |
| Focused Build 2 | 6 EditMode and 1 PlayMode passed |
| Focused UI V3 | 4 passed individually after the final interaction and layout audit |
| Focused First Reopening | 5 EditMode and 1 PlayMode passed |
| Scene validation | 0 issues, 0 missing scripts, 0 broken prefabs |
| Focused First Meadow authored art | 1 passed, 0 failed, 0 skipped (`2aad6373970445c5b829a75509143662`) |
| Continuous-map Windows development build | `build-2b55fe12d6`, 0 errors, 189.37 MB |
| Continuous-map standalone smoke | exact player remained alive and responsive after 12 seconds; no managed exception or fatal crash pattern |
| First Meadow Windows development build | `build-3388490470`, 0 errors, 201.8 MB |
| First Meadow standalone smoke | Exact player responsive at 1280x720 after 12 seconds; no managed exception or crash pattern in Player log |
| Windows build | `build-b843d944b1`, 0 errors, 200.8 MB |
| Standalone smoke | Build 4 player alive and responsive at 1280x720 after 12 seconds; no gameplay exception or crash pattern in Player log |
| Yellowstone Windows build | `build-b401eb32f0`, 0 errors, 200.84 MB |
| Yellowstone standalone smoke | player process remained responsive after 8 seconds; Player log reached input and scene initialization with no managed exception |
| Visual QA | Wildlife & Habitat inspected at 1440x810 with both habitat cards, three species, six drivers, a diagnosis, outlook, goals, and active field work visible; world territory and project feedback inspected live |

Full evidence is in
[`Docs/Validation/BeyondHaydenValidation.md`](../Validation/BeyondHaydenValidation.md),
[`Docs/Validation/LivingYellowstoneValidation.md`](../Validation/LivingYellowstoneValidation.md),
and
[`Docs/Validation/YellowstoneTileAndHerdValidation.md`](../Validation/YellowstoneTileAndHerdValidation.md),
with historical system evidence in
[`Docs/Validation/Build4RewildingValidation.md`](../Validation/Build4RewildingValidation.md).

## Why It Still Feels Shallow

The prototype has many systems, but most are solved once and then become passive.
The main gap is decision density, not feature count.

- The global pipe topology is still permissive even though district operating
  modes now create competing local source, infrastructure, tourism, and habitat
  priorities.
- Most buildings have one function and little upgrade, staffing, maintenance, or
  operating-policy choice.
- Research is a short linear purchase list rather than a strategic build
  identity.
- Live operations now offer overlapping responses, but they are still
  deterministic event templates rather than compound, multi-system crises.
- Public access now has routes, queues, amenity coverage, staffing, permits, and
  congestion, but route topology and amenity placement remain lightweight.
- The Cottonwood Herd now has persistent health, age, parents, births,
  treatment, death, daily rhythms, family formation, and named migration, but
  detailed genetics, learned social bonds, predation, poaching, and disease
  remain deliberately abstract.
- Fox, elk, and goose lives still exist only through population ecology and
  representative actors; the individual record has intentionally proven one
  emotionally important herd before expanding to every species.
- Weather now affects district wear and instability, but species, visitors, and
  facilities still react only lightly to it.
- Build 3 adds recurring access decisions and archetype preferences, but pricing,
  destination variety, staff roles, and facility upgrades remain shallow.
- Build 4 adds recurring ecological decisions, but its two-area graph,
  representative animal actors, and hard-coded Bison Basin starting ecology
  are still a first production slice.
- Living Yellowstone owns the full 516-hex land contract and now activates
  Hayden plus the first 26-land Canyon region, but the remaining regions still
  need authored discovery burdens, route choices, projects, and ecology.
- Living Yellowstone visitors are representative route groups rather than
  individually simulated guests with destination schedules.
- Camera-local detail streaming is implemented across all eligible land hexes;
  vegetation variety, collider streaming, wildlife LOD,
  and a continuous camera-travel capture at final production density remain.
- Most of the wider park still uses procedural placeholder landmarks and lacks
  authored vegetation, wildlife density, and discoverable sites.
- Pollution now creates a real spatial habitat cost, but maintenance quality,
  wetland and planting buffers, plume forecasts, species sensitivity, and
  seasonal movement remain future depth.

Adding more isolated content without addressing these points will make the game
wider but not meaningfully deeper.

## Immediate Product Direction

Human-playtest the new herd loop at 1x through one care change, one checkup, and
one calf, then give named animals visible selection/highlight and gait
animation in the world. In parallel, replace the procedural
damaged/recovering Canyon presentation with production-density low-poly
variants and profile a continuous camera journey. Once animal attachment,
land change, and route tradeoffs are visibly legible, begin **Build 5: Crisis
Operations** with crises that can threaten animals the player already knows.

## Repository Risks

- The working tree contains the entire prototype plus unrelated Unity/package
  setup changes on top of the initial commit. Do not reset or clean it.
- There is no configured CI gate.
- Deterministic 1x opening and 180-second access profiles are recorded, but a
  human pacing and fun verdict has not been measured.
- Runtime land and structure art outside the First Meadow habitat is still
  intentionally replaceable low-poly placeholder art. Wildlife now has a more
  appealing shared faceted kit and Blender source, but still needs skeletal
  rigs, gaits, LODs, and material atlasing.
- Ludo, Aura, Blender, and Unity MCP availability can drift between sessions;
  verify connections rather than assuming them.
- The build artifact lives outside the repository and is not source control.

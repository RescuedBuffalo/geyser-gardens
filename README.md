# Geyser Gardens

Geyser Gardens is a playable isometric conservation-management game built in
Unity. It now opens on one continuous, Yellowstone-shaped low-poly landscape:
restore a damaged Hayden Valley meadow, bring back a named bison herd, choose a
quiet northern wildlife corridor or scenic southern wetland route, and grow a
living park where habitat, access, ranger work, visitors, and tourism funding
pull against one another.

![Continuous Yellowstone Park Atlas](Captures/YellowstoneContinuousMap/yellowstone_continuous_atlas_showcase.png)

![Moving bison herd at travel scale](Captures/YellowstoneTileAndHerds/yellowstone_bison_herd_travel_final.png)

![Bison Basin v1 campaign](Docs/Validation/Captures/bison-basin-v1-campaign.png)

![Bison Basin guided onboarding](Docs/Validation/Captures/bison-basin-tutorial-welcome.png)

![Living Geothermal Operations](Docs/Validation/build2-living-geothermal-operations.png)

![Controlled Public Access](Docs/Validation/build3-controlled-public-access.jpeg)

![Wildlife and Habitat](Docs/Validation/Captures/Build4/rewilding-field-reading.png)

## Play

1. Open this folder in Unity 6000.5.4f1.
2. Open `Assets/Scenes/SampleScene.unity`.
3. Press Play. The campaign bootstraps without Inspector wiring.

The Windows x86_64 build is located at:

`C:\Users\aidan\workspace\yellowstone-park\Builds\GeyserGardens-LivingYellowstone-Dev\GeyserGardens.exe`

## Controls

- Left mouse: place or interact.
- Right mouse / Escape: cancel the active tool.
- WASD / arrow keys / middle-mouse drag: pan.
- Mouse wheel: zoom.
- Q / E: rotate the isometric camera.
- R: rotate the placement ghost.
- F: return to the First Meadow.
- Tab: toggle the Park Atlas.
- Space: pause or resume.
- 1 / 2 / 3: simulation speed.
- C: open or close the Field Journal and Blueprint Lab.
- H: open or close the How to Play field guide.
- M: open the current Living Yellowstone, First Reopening, Geyser Care, Trails
  & Visitors, or Wildlife & Habitat management surface.

## Guided Onboarding

A fresh restoration opens with a one-screen field guide explaining the core loop, pressure, power, wildlife rules, and controls. During play, the persistent Restoration Coach turns each of the 19 campaign objectives into:

- a short explanation of why the step matters;
- exact mouse/keyboard instructions;
- a live checklist built from authoritative simulation state;
- a focus button that selects the required structure, opens the relevant research, or clears the tool for an interaction.

Hover any build or research button—even a disabled one—to see its purpose,
cost, power effect, placement rule, interaction, and exact lock or resource
blocker. Blackouts and dangerous pressure warnings also describe the recovery
action rather than only reporting the problem.

## Campaign

A new restoration begins before construction, guests, or a crisis timer. Wake
the spring, restore forage, and raise a windbreak in any order; the Cottonwood
Herd returns in stages, and the Screened Trail opens only after the land can
support it.

The restored meadow then opens into Living Yellowstone. Commit either the
quieter northern wildlife corridor or the water-rich southern wetland route;
heal the land, connect ranger trails, build one field facility, choose how
visitors enter, and watch bison, elk, red fox families, and Canada geese move
toward the habitat you create.

The next ten objectives are the original Bison Basin onboarding: build a safe
platform, commission a vent and power hub, guide guests with beacons, tune
Bison Bass, and capture three Bison Views. Completing them awards Basin
Certification, `$250`, three Conservation Sparks, and six Voxel Scrap.

Certification begins the management campaign:

- Commit and prepare one damaged district for the First Reopening.
- After certification, operate Visitor Ridge and Quiet Meadow in Run Hot,
  Balanced, or Conservation mode.
- Inspect risk, schedule preventive maintenance, or use emergency relief while
  managing a shared field crew, recurring costs, and recoverable operating debt.
- Reserve power for Safety, Tourism, or Conservation automation priorities.
- Set different Open Admission, Timed Entry, or Conservation Pass plans for the
  two routes.
- Staff guest services, improve amenity coverage, schedule shuttle waves, and
  use emergency closure with staged recovery when crowd or geothermal pressure
  becomes unsafe.
- Choose how Visitor Ridge and Quiet Meadow should be cared for, read the
  landscape, and send the shared ranger crew to restore native plants, water,
  shelter, or a quiet wildlife corridor.
- Watch Bison, Red Fox, and Elk populations respond to habitat, seasons,
  geothermal safety, public access, and migration between the two ranges.
- Power a Ranger Station and manage a real capacity budget.
- Spend Sparks and Scrap on five research projects.
- Calibrate a Fox Flute, switch the platform to four-person Quiet Viewing, and document Red Foxes under their quieter viewing rules.
- Grow Prismatic habitat with a pressure-sensitive Bloom Vent.
- Bring elk back to the basin and expand the Conservation Codex.
- Build a Visitor Center and Rest Shelter while avoiding a blackout.
- Respond to Thermal Surges, Tour Buses, Migration Windows, and Ranger Inspections.
- Store or release pressure with a Siphon Tank.
- Hold the complete park in balance while charging the Prismatic Apex.

## Major Systems

- One connected `440 x 330` Yellowstone overworld with more than 450
  deterministic hexes, six biomes, fourteen named regional influences, roads,
  river, lake, thermal landmarks, and local/travel/Atlas camera scales.
- A world-clicked First Meadow restoration opening with gradual habitat change,
  one visible crew, a named five-bison herd, and a gated Screened Trail.
- One authoritative six-site Hayden Valley range with a north/south commitment,
  saved land and reciprocal trails, restoration and facilities, a shared ranger
  crew, access plans, wear and recovery, visitor groups, income, and
  habitat-driven wildlife destinations.
- Six authored Blender tile-dressing models that replace natural or built
  dressing without breaking the continuous terrain.
- New construction snaps to that same landscape: one primary building,
  habitat, or field use per land hex, with one buried Steamline allowed below
  it and older grid-built saves preserved exactly.
- Separate moving bison, elk, red fox family, and Canada geese groups; wildlife
  is never painted or baked into map tiles.
- A persistent Cottonwood Herd living record: Juniper, Sage, Willow, Flint,
  Pebble, and future calves retain parentage, age, health, familiarity,
  treatment, pregnancy, life events, and remembered deaths.
- Shared Range, Trailside Viewing, and Quiet Family Ground postures plus ranger
  checkups and a habitat-gated family watch connect animal lives to tourism,
  pollution, disturbance, conservation funding, and the land.
- One shared faceted low-poly runtime animal kit for local and park-scale
  bison, elk, red foxes, and Canada geese, backed by a durable Blender source
  file and four GLBs.
- Thirteen buildable structures with cash, unlock, power, steam, and Scrap constraints.
- Bison, Red Fox, and Elk with distinct attraction and scenic requirements.
- Three visitor archetypes with boredom, satisfaction, panic, facility needs, and staggered platform admission.
- Clickable Open Viewing (six guests) and Quiet Viewing (four guests), with beacons used as real approach waypoints.
- Four-power hubs, overload blackouts, powered consumers, and reinforced-hub research.
- Five spendable research projects in a persistent Field Journal.
- Pressure-sensitive habitat growth, conservation status, and wildlife photo rewards.
- Deterministic timed operations with success checks and recoverable failure.
- Two living geothermal districts with local output, temperature, condition,
  instability, weather-driven trends, inspections, maintenance, relief, and
  explicit automation tradeoffs.
- Two public-access routes with visible queues, load, scenery, service coverage,
  visitor preferences, permit cadence, spending, disturbance, staffing,
  shuttles, closure, recovery, recurring costs, and debt.
- Two connected habitat areas with visible ecological drivers, four stewardship
  goals, five field projects, seasons, welfare, population trends, carrying
  capacity, and deterministic migration.
- Five-star park rating and a whole-park Prismatic Apex endgame.
- Dynamic day phase, weather, fog, lighting, planning overlays, event history, and generated audio/VFX.
- Version-2 JSON saves with automatic migration of completed version-1 campaigns.

## Documentation

- [Documentation index and current status](Docs/README.md)
- [Current prototype progress](Docs/Progress/CurrentState.md)
- [Animal lives and herd lineage](Docs/Design/AnimalLivesAndHerdLineage.md)
- [Animal lives and herd lineage validation](Docs/Validation/AnimalLivesAndHerdLineageValidation.md)
- [Gameplay depth roadmap](Docs/Roadmap/DepthRoadmap.md)
- [Living Yellowstone milestone](Docs/Roadmap/LivingYellowstoneMilestone.md)
- [Living Yellowstone validation](Docs/Validation/LivingYellowstoneValidation.md)
- [World-hex construction](Docs/Design/WorldHexConstruction.md)
- [World-hex construction validation](Docs/Validation/WorldHexConstructionValidation.md)
- [Runtime architecture](Docs/Architecture/RuntimeArchitecture.md)
- [Future-agent repository guide](AGENTS.md)
- [Bison Basin v1 design](Docs/Design/BisonBasinV1.md)
- [Build 2: Living Geothermal Districts](Docs/Design/LivingGeothermalDistricts.md)
- [Build 3: Controlled Public Access](Docs/Design/ControlledPublicAccess.md)
- [Build 4: Rewilding](Docs/Builds/Build4-Rewilding.md)
- [Build 4 validation](Docs/Validation/Build4RewildingValidation.md)
- [World art direction](Docs/Design/ArtDirection.md)
- [Continuous world foundation](Docs/Design/YellowstoneWorldFoundation.md)
- [Tile art and moving-herd contract](Docs/Design/YellowstoneTileArtAndHerdScale.md)
- [Latest tile and herd validation](Docs/Validation/YellowstoneTileAndHerdValidation.md)
- [Original vertical-slice contract](Docs/Design/BisonBasinVerticalSlice.md)
- [Unity project context](Docs/AI/UnityProjectContext.md)
- [Validation report](Docs/Validation/BisonBasinValidationReport.md)

## Art Direction

The approved world direction is stylized low-poly 3D, not voxel art. The
current build already uses a compatible package-free procedural pipeline:
generated URP materials, primitive-based structures and wildlife, synthesized
feedback audio, particles, and runtime-composed uGUI. Every gameplay object
still sits behind stable structure/wildlife view contracts, so authored
Blender, Ludo, Aura, or Scenario assets can replace the procedural models
without rewriting the simulation.

The park map now also loads a first six-model Blender tile-dressing kit and
keeps wildlife on a separate dynamic layer. Bison and elk herds, red fox
families, and seasonal Canada geese physically travel between Yellowstone
regions; animals are not painted into map tiles. Their earlier cube
placeholders now share a low-sided faceted anatomy kit with eyes, ears, muzzles,
hooves, horns, antlers, tails, and wings. The Cottonwood Herd adds persistent
individual identity without turning every visible group member into a
simulation agent. Population ecology stays authoritative in the deterministic
core, while the runtime kit and checked-in Blender animal sources remain
replaceable presentation.

See the authoritative
[world art-direction guide](Docs/Design/ArtDirection.md) for visual pillars,
asset rules, and the treatment of existing `Voxel Scrap` and `Voxel Beacon`
names.

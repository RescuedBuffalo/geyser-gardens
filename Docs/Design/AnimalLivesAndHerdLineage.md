# Animal Lives and Herd Lineage

> Status: implemented living-herd slice
>
> Content contract: `living-herd-1`
>
> First herd: Cottonwood bison

## Player Promise

Juniper is not a bison-shaped resource token. She is the first animal the
player reintroduced to Buffalo Plains, an adult cow with a known history,
health, family, and place in the herd. The park remembers the animals the
player raises, treats, protects, and eventually loses.

This milestone keeps the existing population and representative-herd systems.
It adds an individual layer where identity matters most instead of replacing
the park with hundreds of independent animal agents.

## First Living Record

The Cottonwood founders enter the record as the First Meadow returns:

| Animal | Life | Family and role |
| --- | --- | --- |
| Juniper | adult cow, first reintroduced bison | Flint and Pebble's mother; the herd's familiar lead |
| Sage | adult bull | Flint and Pebble's father; keeps the windward edge |
| Willow | adult cow from a separate recovery herd | unrelated founder available for the first family watch |
| Flint | yearling bull | Juniper and Sage's older young |
| Pebble | calf | Juniper and Sage's youngest |

Every saved animal carries a stable id, name, species, sex, parents, generation,
age, health, ranger familiarity, life stage, treatments, pregnancy, mate,
expected-birth tick, living status, last life event, current activity, forage
and rest needs, current range, and any migration destination. Deceased animals
stay in the record so their descendants and story do not disappear.

## Living Herd Behavior

The individual record is now the first layer rendered by the park-scale bison
herd. Population ecology can still add anonymous representative pieces behind
the named family, up to the existing bounded group budget, but Juniper, Sage,
Willow, Flint, Pebble, and later calves are the first visible members.

Each living bison follows a deterministic rhythm of:

- crossing the range;
- grazing;
- resting;
- taking water;
- nursing;
- keeping watch;
- conserving strength when condition is poor.

Forage and rest needs progress in deterministic simulation ticks and persist.
They are deliberately observations, not two more meters the player must click
to refill. Habitat, pollution, disturbance, care posture, and ranger treatment
remain the decisions that shape condition.

Calves and yearlings occupy a stable formation pocket beside their saved
mother. When the authoritative Living Yellowstone bison destination changes,
every named animal receives the same saved destination, visibly travels, then
arrives without changing identity, parentage, health, or history. No
per-animal pathfinder is introduced.

At strategy zoom the group remains readable as small pieces. Closer in, named
animals receive compact field labels with their current activity. Grazing
lowers the head, resting lowers the body, adults scan while keeping watch, and
an ailing animal slows, carries its head low, and gains a warm ground marker.
Treatment changes the animal to a resting recovery pose immediately.

## Player Decisions

### Care posture

The player sets one care posture for the Cottonwood range:

| Posture | Benefit | Cost |
| --- | --- | --- |
| Shared Range | balanced condition and access | no special advantage |
| Trailside Viewing | 12% more visitor income | close company slowly wears on herd condition |
| Quiet Family Ground | young animals recover faster and family watches become possible | 12% less visitor income |

Changing posture is free because it represents ranger and access priorities,
not a new building or currency sink. Its ongoing opportunity cost is the
important choice.

### Ranger checkup

A `$35` field checkup restores 24 condition, improves ranger familiarity, and
adds a treatment to the animal's history. It is unavailable for animals already
in excellent condition. Treatment is a recovery path, not a substitute for
repairing polluted or disturbed habitat.

### Family watch

A family watch deliberately begins the next generation. It requires:

- Quiet Family Ground;
- Habitat Health of at least 55;
- pollution below 28;
- disturbance below 62;
- one healthy adult cow and bull;
- no existing pregnancy;
- an unrelated pairing under the current parent/sibling checks;
- `$70` and one Conservation Credit.

The first eligible pairing is Willow and Sage. Gestation is 900 deterministic
ticks. The calf's stable id, deterministic name, sex, generation, parents, and
starting health are saved. Starting health reads the land at birth, so clean,
healthy habitat changes the life entering the herd.

## Living Consequences

Animal condition pulses every 150 deterministic ticks and reads:

- Rewilding Habitat Health and bison welfare when available;
- saved Living Yellowstone bison suitability;
- saved park-wide pollution;
- average disturbance on managed land;
- the selected care posture;
- extra support for calves and yearlings on Quiet Family Ground;
- eruption shock;
- old-age cost after eighteen years.

One game year is 4,800 ticks. Death is deterministic, remains rare for healthy
animals, and only occurs when condition is exhausted or a very old animal is
already in poor condition. A death removes the animal from the living count but
not the record.

## Interface

`Wildlife & Habitat` owns the entry point because herd care depends on the same
landscape. `The Cottonwood Herd` is a dedicated Unity-native modal with:

- a paged living and remembered roster;
- life stage, sex, age, generation, parents, condition, familiarity, treatment,
  pregnancy, and last field note for the selected animal;
- current activity, plain-language behavior note, and current range or
  destination;
- the three range postures with explicit tourism and welfare tradeoffs;
- ranger checkup and family-watch actions with exact requirements;
- habitat, pollution, disturbance, young count, and average condition in one
  scan-first strip.

The screen pauses simulation while open and returns to `Wildlife & Habitat`.
All commands route through `IParkCommands` and `ParkSimulation`; the view owns no
gameplay state.

## Presentation and Scale

Wildlife stays separate from land dressing. Population systems continue to own
ecology and carrying capacity; one group anchor continues to move a bounded
number of representative members. Named individuals do not each receive a
park-scale pathfinder.

`LowPolyAnimalFactory` supplies one faceted runtime kit for:

- Juniper and the local Cottonwood followers;
- the four First Meadow companion bison;
- park-scale bison and elk herds;
- red fox families;
- Canada geese.

The kit uses low-sided faceted meshes, readable eyes, ears, muzzles, hooves,
horns, antlers, tails, wings, and species markings instead of the previous cube
and smooth-sphere placeholders. Bison keep a broad rear, high woolly shoulder,
low head, beard, and curved horn silhouette at strategy zoom.

The durable source package is:

- `Assets/GeyserGardens/ArtSource/Wildlife/YellowstoneAnimalKit.blend`;
- four exported GLBs under `ArtSource/Wildlife/Exports`;
- `Tools/Blender/build_yellowstone_animal_kit.py`;
- the local Ludo direction sheet and Blender review render under
  `Docs/Validation/GeneratedArt`.

The runtime kit is immediately playable. The Blender source remains the
refinement seam for future rigging, gait animation, LODs, material atlasing,
and authored prefab replacement.

## Persistence

Save schema remains version 2. `AnimalLivesSaveState` is additive and includes
the animal roster and bounded 48-entry history. Content advances from
`regional-activation-1` to `animal-lives-1`, then `living-herd-1`; older
campaigns keep every named record and establish their first daily rhythm and
current bison range on the first restored simulation tick.

Serialized enums are append-only. Validation rejects duplicate ids, unknown
species or sex values, non-finite health/age/familiarity, self-parentage,
missing parent or mate references, and invalid pregnancies.

## Intentional Deferrals

This pass does not add:

- individual simulation for every fox, elk, goose, or population member;
- detailed genetics, coat inheritance, pedigree coefficients, or stud-book UI;
- poaching, infectious disease, predation, capture, transport, quarantine, or
  release operations;
- hands-on veterinary minigames;
- authored skeletal rigs or bespoke gait clips. The current procedural pose
  layer is intentionally replaceable behind the same behavior snapshot.

Those features should extend the living-record contract only when they create a
decision connected to land, staff, access, funding, or crisis management.

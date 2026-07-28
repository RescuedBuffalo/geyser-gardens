# Geyser Gardens Game Voice

> Status: active player-facing language authority
>
> Applies to: menus, buttons, tooltips, tutorials, alerts, building and research
> names, journal entries, objectives, and future dialogue

## The Voice

Geyser Gardens speaks like a warm park naturalist with the clarity of a working
ranger. It sees restoration as care rather than conquest. It is hopeful without
becoming sugary, knowledgeable without sounding institutional, and evocative
without hiding what the player must do.

The player should feel that the park is alive, wounded, and worth understanding.
They should never feel as though they are operating a developer console.

## The Core Pattern

Most game copy follows this order:

1. Name the living place, visible problem, or desired outcome.
2. Explain why it matters in the park.
3. State the concrete action, cost, threshold, or consequence.

Good:

> A brighter flow powers more of the park, but the ground and machinery tire
> sooner. Set Visitor Ridge to Run Bright and watch its 30-second outlook.

Avoid:

> Increase district output. This raises instability and tourism modifiers.

Numbers remain exact. The voice changes the frame around them, not the rule.

## Four Speaking Modes

### Park UI: ranger clear

Buttons, headers, resource bars, and status labels are brief and concrete. Prefer
verbs and outcomes.

- `RESTORE THIS AREA FIRST`
- `SEND RANGER CREW`
- `PAY TRAIL UPKEEP`
- `GROUND SAFETY 54/100`

### Restoration Guide: naturalist teacher

Tutorials explain the ecological or human reason first, then give one practical
instruction. The guide may use a gentle image, but must answer both "why?" and
"what now?"

The opening guide is **LEAD Ranger Randy**. “Lead” is self-appointed; every
ranger is simply a ranger. The joke gives Randy warmth, but his instructions
remain concise and competent. He calls the player Superintendent, points to one
physical place, explains what is wrong there, and gives one action.

### Field Journal: observant and patient

Wildlife and research language may be more lyrical. Animals remain wild animals,
not mascots or resources. The journal describes invitation, distance, signs,
habitat, and behavior rather than capture or ownership.

### Field Log: calm ranger dispatch

Alerts state what happened, its immediate consequence, and the recovery path.
They do not shout unless the player must act immediately.

## Player-Facing Vocabulary

Internal identifiers remain stable for saves, tests, and simulation. Only their
presentation changes.

| Internal term | Player-facing term |
| --- | --- |
| Parcel | area, trail, ridge, or meadow |
| Area | a named connected collection of land tiles |
| Tile / hex | land, ground, site, or the visible feature on it |
| District | area, geyser, or trail |
| Parcel commitment | choose where restoration begins |
| Access policy | Visitor Plan |
| Open | Open Trail |
| Restricted | Guided Visits |
| Closed | Closed for Recovery |
| Stability | Ground Safety |
| Habitat | Habitat Health |
| Disturbance | Wildlife Stress |
| Repair backlog | Repairs Needed |
| Surge route | Steam Diversion |
| Grid Route | Feed the Grid |
| Shield | Protect |
| Living Geothermal Operations | Geyser Care |
| Controlled Public Access | Trails & Visitors |
| Operating cycle | next upkeep |
| Operating debt | unpaid upkeep |
| Automation priority | Ranger Care Plan |
| Route load | Trail Crowding |
| Visitor throughput | Visitor Flow |
| Visitor way | Park Road or Ranger Trail |
| Geothermal source tile | Strong geyser ground |
| Queue | Waiting |
| Service coverage | Guest Care |
| Scenic value | Scenic Appeal |
| Spending multiplier | Visitor Spending |
| Conservation Sparks | Conservation Credits |
| Voxel Scrap | Salvage |
| Prestige | Park Renown |

The words on the left may remain in code, save data, tests, technical
documentation, and developer diagnostics. They should not appear unexplained in
normal play.

Cash funds ordinary work and maintenance. Conservation Credits fund ambitious
recovery, range expansion, species searches, and reintroduction. Do not shorten
Credits to an unexplained icon-only counter during onboarding.

## Naming Rules

Buildings use a memorable park name before an engineering classification:
`Steamline`, `Relief Valve`, `Scenic Overlook`, `Trail Marker`, `Ranger
Outpost`, `Welcome Lodge`, `Park Road`, `Ranger Trail`.

Research names describe a field of learning rather than an unlock transaction:
`Foxcall Study`, `Living Soil Study`, `Patient Observation`.

Management surfaces name the player fantasy:

- `Restoration Map` is where damaged land returns.
- `Geyser Care` is where living geothermal sources are tended.
- `Trails & Visitors` is where people are welcomed responsibly.

## Tone Guardrails

Use:

- warm, grounded language;
- active verbs;
- place names;
- cause and consequence;
- exact costs, timers, limits, and thresholds;
- restrained moments of beauty.

Avoid:

- unexplained system nouns such as parcel, cadence, multiplier, throughput,
  backlog, or automation;
- phrases that expose implementation, such as scenario state, content contract,
  grid adjacency, flag, or modifier;
- treating wildlife as inventory;
- corporate tourism language;
- jokes during danger or ecological loss;
- purple prose on buttons and live checklists.

## Review Checklist

Before shipping new player-facing copy, verify:

- Can a first-time player name the thing without knowing the code term?
- Does the copy say why the choice matters?
- Is the next action unmistakable?
- Are all numbers and consequences still exact?
- Does the same concept use the same name in the menu, tutorial, tooltip, alert,
  and journal?
- Would a ranger or naturalist plausibly say it?
- Does any internal identifier leak into normal play?

## Compatibility Rule

Do not rename serialized enums, save fields, content IDs, GameObjects used as
test contracts, or deterministic simulation types merely to match this guide.
Add or change display-name helpers and presentation strings instead.

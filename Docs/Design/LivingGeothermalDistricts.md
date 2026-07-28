# Build 2: Living Geothermal Districts

> Status: implemented on 2026-07-26
>
> Content contract: `living-geothermal-1`
>
> Save schema: version 2, backward-compatible additive state

## Player Promise

After certifying the First Reopening, the geothermal network becomes something
the player operates rather than a construction puzzle they have already solved.
Visitor Ridge and Quiet Meadow each expose output, temperature, condition,
instability, pressure contribution, local hub effect, tourism effect, and a
short forecast.

The recurring decision is:

- run hotter to support tourism and local hub capacity;
- hold a balanced operating plan;
- throttle a district to protect habitat and reduce wear;
- spend the one shared field crew on diagnosis or durable prevention;
- open emergency relief for immediate safety at an ecological cost;
- reserve power for automation that follows one explicit priority.

## Activation

Living Geothermal Operations activates once the First Reopening reaches
`Complete`. It does not interrupt or replace the existing 19-mission campaign.
The Manage action and `M` key then open the new operations modal instead of the
historical First Reopening Stewardship Board.

Existing `foundation-1` and `first-reopening-1` saves migrate to
`living-geothermal-1` while retaining save version 2. A completed First
Reopening initializes both districts in Balanced mode.

Build 3 advances the current content contract to `controlled-access-1` through
an additive sequential migration. Living Geothermal state and save schema
version 2 remain intact.

## District Operating Modes

| Mode | Source | Base output | Base temperature | Structure wear | Open-district tourism | Habitat direction | Cycle cost |
| --- | ---: | ---: | ---: | ---: | ---: | --- | ---: |
| Run Hot | `+0.90%/s` | `120%` | `86 C` | `-0.12/s` | `+12%` | declining | `$12` |
| Balanced | `0` | `90%` | `65 C` | `-0.045/s` | neutral | slightly declining | `$8` |
| Conservation | `-0.75%/s` | `60%` | `44 C` | `-0.015/s` | `-8%` | recovering | `$5` |

Output scales with district infrastructure condition. Instability raises the
reported temperature. Steam Mist raises instability; Rain Shower reduces
instability but accelerates wear; Prismatic Skies reduce wear. These changes use
the same deterministic 80-second weather cycle as the world presentation.

A functional connected Power Hub in the district gains one capacity in Run Hot
and loses one capacity in Conservation. The global capacity floor remains zero.

## Diagnosis and Forecasting

The management view always identifies the current risk band:

- Stable;
- Watch;
- High;
- Critical.

An Inspection costs `$25`, occupies the only field crew for 15 seconds, reduces
instability slightly, and unlocks an exact 30-second condition, instability, and
pressure forecast for 60 seconds. Without an active inspection, the UI labels
the forecast as unverified rather than presenting false precision.

The live world reinforces this state through district boundary and health-beacon
materials. Structure accents remain healthy through routine wear and change to
damaged below 80% condition.

## Interventions

### Preventive Maintenance

- Cost: `$70 + 1 Voxel Scrap`.
- Crew time: 25 seconds.
- Restores 35 district and structure condition.
- Removes 25 instability.
- Improves Stability and Habitat, lowers Disturbance, and clears the parcel
  repair backlog.

Maintenance is a slow, durable response with direct money, material, and crew
opportunity costs.

### Emergency Relief

- Immediate global pressure change: `-20%`.
- Cooldown: 30 seconds per district.
- Reduces local instability by 14.
- Costs 6 Stability, 5 Habitat, 10 Disturbance, and 5 district/structure
  condition.

Relief is the fast response. It can solve the same pressure risk as throttling or
maintenance, but it transfers the cost into the local restoration.

### Shared Crew

The Build 2 crew and First Reopening crew are the same exclusive resource. A new
assignment is rejected while either system owns it. Crew task, parcel, and
deadline persist.

## Operating Budget and Recovery

Every 20 simulation seconds, the park pays the sum of both district-mode costs.
Non-manual automation adds `$4` and reserves one power.

If the park cannot pay:

- the exact cycle cost becomes operating debt;
- both districts enter Conservation mode;
- each loses 5 condition and gains 8 instability;
- manual output increases are locked until the debt is paid.

The debt can be paid from the same management view. This creates a readable
failure state and direct recovery rather than a silent or terminal spiral.

## Automation Priorities

| Priority | Rule | Opportunity cost |
| --- | --- | --- |
| Manual | Player owns both modes | no automation power/cash cost |
| Safety First | Conservation below 60 condition or above 60 instability; otherwise Balanced | `1` power + `$4/cycle` |
| Tourism Yield | Run Hot in open, healthy districts; throttle unsafe districts | `1` power + `$4/cycle` |
| Conservation | Quiet Meadow Conservation; Visitor Ridge Balanced unless debt forces both safe | `1` power + `$4/cycle` |

Automation reevaluates every 10 simulation seconds. Manual mode changes are
disabled while a non-manual priority owns the valves, preventing hidden control
conflicts.

## Guidance and Presentation

The five-stage Living Geothermal Coach teaches:

1. choose contrasting operating modes;
2. inspect a district;
3. choose emergency relief or durable maintenance;
4. set an automation priority;
5. sustain a paid operating cycle without debt/backlogs, then return the Coach
   to the main campaign while recurring district state remains on the
   Operations rail.

The Unity-native modal shows both districts simultaneously, plus:

- global source, hub, tourism, and weather effects;
- current and inspected forecast state;
- all mode and intervention controls;
- shared crew state;
- automation priority and explicit cost;
- next cycle cost and countdown;
- operating debt and recovery action.

The interface follows the Living Park V3 design system. World feedback remains
stylized low-poly and uses the existing replaceable runtime-art seam.

## Depth Score

The implemented slice scores `16/16` on the repository depth scorecard:

- recurring interaction;
- multiple valid alternatives;
- meaningful side effects;
- integration across pressure, power, economy, habitat, disturbance, structures,
  weather, and crew;
- UI and world legibility;
- recoverable failure;
- evolving deterministic conditions;
- deterministic rule coverage plus PlayMode interaction coverage.

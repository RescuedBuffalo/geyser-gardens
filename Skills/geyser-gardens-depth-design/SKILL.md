---
name: geyser-gardens-depth-design
description: Design and evaluate deeper Geyser Gardens gameplay by turning feedback such as shallow, repetitive, passive, or solved into connected management decisions with visible causes, tradeoffs, recovery, and validation. Use for progression proposals, economy tuning, visitor systems, wildlife ecology, operations, maintenance, research branches, replayability, milestone planning, and deciding what to build next.
---

# Geyser Gardens Depth Design

Use this process before adding a large system or content set.

## 1. Diagnose the Shallow Moment

Name the exact repeated player behavior and when it becomes solved. Inspect the
implemented design, rules, UI, and tests. Separate:

- missing explanation;
- insufficient tuning;
- low decision frequency;
- no meaningful alternative;
- weak systemic consequence;
- insufficient content variety.

Do not prescribe a new feature until the category is clear.

## 2. Map the Existing Loop

Write the current action-to-consequence chain. Mark where the player chooses,
waits, reacts, or merely watches. Identify resources and systems that already
touch the chain.

Prefer a change that strengthens at least three existing systems. For example,
visitor congestion can affect spending, wildlife disturbance, and incident
response; it is stronger than adding a separate crowd currency.

## 3. Score the Proposed Depth

Read `references/depth-scorecard.md` and score each candidate. Reject candidates
that add breadth without a recurring decision. Choose the smallest vertical
slice that proves the tradeoff.

## 4. Specify the Player Contract

Define:

- what the player observes;
- what alternatives are available;
- the cost and consequence of each;
- how quickly feedback arrives;
- how failure is diagnosed and recovered;
- how the system changes an existing strategy;
- what persists and how old saves default.

Include tutorial, tooltip, journal, forecast, or world feedback requirements.

## 5. Define Evidence Before Implementation

Specify deterministic rule tests, PlayMode interaction checks, and human
playtest questions. Use measurable outcomes such as intervention frequency,
cash pressure, queue time, wildlife disturbance, recovery time, and strategy
diversity.

Automated reachability proves rules, not fun or campaign pacing.

## 6. Keep the Roadmap Honest

Update `Docs/Roadmap/DepthRoadmap.md` when priorities change and
`Docs/Progress/CurrentState.md` when a milestone lands. Avoid promising a second
biome or large catalog until recurring management loops are proven in Bison
Basin.

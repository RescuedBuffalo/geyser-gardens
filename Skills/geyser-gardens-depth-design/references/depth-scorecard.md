# Depth Scorecard

Score each category from 0 to 2.

| Category | 0 | 1 | 2 |
| --- | --- | --- | --- |
| Recurrence | One-time unlock/check | Occasional | Repeated management decision |
| Alternatives | One correct action | Different timing | Distinct viable strategies |
| Tradeoff | Free upside | Minor cost | Meaningful opportunity cost |
| Integration | Isolated counter | Touches one loop | Connects three or more systems |
| Legibility | Hidden cause | UI-only clue | World/UI cause and consequence |
| Recovery | Fail state or reload | Generic repair | Player-chosen recovery path |
| Evolution | Solved once | Numbers scale | Conditions alter the best response |
| Testability | Subjective only | Rule can be asserted | Rule plus interaction and metric |

Interpretation:

- 0-7: breadth or content, not a depth milestone.
- 8-11: useful supporting feature; tighten tradeoffs.
- 12-16: strong candidate for a vertical depth slice.

Also apply two vetoes:

1. Reject a proposal that requires a new currency when an existing resource can
   express the tradeoff.
2. Reject a proposal whose state cannot be explained to the player at the moment
   of decision.

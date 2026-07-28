# Validation Gates

Choose the strongest applicable gate.

## Documentation Only

- Run the repository static script.
- Check links and paths.
- Confirm no source or serialized asset changed unintentionally.

## Deterministic Rule or Persistence

- Compile with zero first-party errors.
- Run focused EditMode tests.
- Run all EditMode tests before handoff.
- Add round-trip and old-save coverage for persistent state.

## Runtime Interaction or Presentation

- Complete the deterministic gates.
- Run focused PlayMode coverage.
- Run the full PlayMode suite before handoff.
- Exercise the state in Play Mode and inspect the Game view.
- Validate the startup scene.

## Releasable Gameplay Milestone

- Complete all prior gates.
- Clean Windows x86_64 development build in strict mode.
- Smoke-launch the exact executable for at least 10 seconds.
- Scan the Player log for exceptions, crashes, assertions, missing references,
  and build failures.
- Record job, counts, duration, artifact, and limitations in the validation
  report.

Current expected baseline:

- EditMode: 23 tests.
- PlayMode: 5 tests.
- Scene: zero missing scripts or broken prefabs.

Counts can grow. A lower count requires investigation, not silent acceptance.

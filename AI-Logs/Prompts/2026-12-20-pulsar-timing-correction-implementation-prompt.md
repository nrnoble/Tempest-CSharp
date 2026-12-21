# Tempest C#: Correct Excessive Production Pulsar Timing

Implement the established Pulsar timing correction for production Levels 33-99
and prepare the candidate for Neal's manual acceptance.

## Scope and constraints

- Replace the production 33-99 phase/countdown combination with one centralized,
  cadence-aware ROM signed-accumulator oscillator.
- Use pulse beats `$04` for Levels 33-48, `$06` for Levels 49-64, and `$08` for
  Levels 65-99.
- Translate the nominal 27.34375 ROM update cadence to the deterministic C# 60 Hz
  fixed step without cumulative drift.
- Derive destructive state from the oscillator sign and remove the independent
  39-update destructive countdown as authority for Levels 33-99.
- Preserve Levels 17-32 at 120/16 and diagnostic Level 200, including audio,
  overrides, death/reconstruction, and synchronized lifecycle behavior.
- Preserve Pulsar collision/damage, counts, admission, movement, unrelated enemy
  timing, audio event-entry semantics, deterministic recording format, and all
  unrelated gameplay.
- Preserve the legacy lifecycle behavior that the 33-99 oscillator continues
  when no Pulsars are active.
- The technical starting point is
  `AI-Logs/Reports/2026-12-20-pulsar-timing-root-cause-investigation-report.md`;
  do not repeat that completed root-cause investigation.

## Validation

- Add deterministic focused tests for beat selection, signed boundaries,
  transitions, complete cycles, duty cycles, safe intervals, consecutive cycles,
  fixed-step conversion, integration, audio event entry, and unchanged Level
  17/200 behavior.
- Reuse relevant Pulsar behavior, lifecycle, collision, audio, and Level 200
  tests.
- Run focused tests, a fresh Release build, and `git diff --check`.
- Use bounded operations. Do not launch the interactive game or MAME.
- Do not run the full solution suite unless a concrete regression justifies it.

## Repository and acceptance boundary

- Inspect and preserve the dirty starting worktree and index.
- Do not stage, commit, or push.
- Do not modify the unrelated firing pilot.
- Create the paired implementation report with exact timing and validation
  results, identify remaining limitations, and mark manual acceptance pending.
- Neal will manually test Levels 17, 33, 49, 65, 81, and 200; Levels 65 and 81
  are the primary playability targets.

TEMPEST-END-PULSAR-TIMING-CORRECTION-IMPLEMENTATION

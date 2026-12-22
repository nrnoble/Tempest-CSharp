# Tempest C#: Configurable Pulsar Sound Duration Diagnostic

Add a development-only `--sound-duration` command-line option controlling the
maximum audible duration of one ROM-informed Pulsar sound event in milliseconds.

## Existing behavior to determine

Inspect and report the current Pulsar audio lifecycle, including:

- the safe-phase start event;
- destructive-phase and other authoritative stop conditions;
- the safe-phase duration;
- prepared PCM buffer duration;
- effect of the existing 100 ms playback guard;
- expected audible duration, without inferring it from buffer length alone;
- differences for Levels 17, 33, 49, 65, 81, and diagnostic Level 200.

## Command-line requirements

- Accept positive finite invariant-culture numeric millisecond values from 100
  through 2000 inclusive.
- Required examples include 200, 300, 350, 400, 500, 1000, and 2000 ms.
- Reject zero, negatives, NaN, Infinity, non-numeric input, missing values,
  duplicates, inline values, and values outside the supported range.
- Omitting the option must preserve the existing level-dependent lifecycle
  exactly; do not introduce an arbitrary production default.
- `--modulation` and `--sound-duration` must remain independent.

## Duration semantics

The option is a maximum audible duration, not a loop duration. One legitimate
safe-phase audio start produces one bounded interval. Effective audible duration
is the minimum of the requested duration and the remaining valid audio-active
interval. Destructive phase entry, last-Pulsar removal, player death, level
exit, Game Over, and wave replacement remain authoritative stop conditions.
The sound must not restart during the same safe phase.

Measure duration in actual audible playback time excluding pause. Pause/resume
must preserve the remaining duration. Do not use the Raylib playback rate to
implement duration, add a second audio lifecycle, add a thread, or repeatedly
regenerate buffers during gameplay. Reuse existing ownership, cancellation,
and deterministic timing.

## Preservation constraints

Do not modify bonus-life synthesis/events, Pulsar gameplay oscillation, safe or
destructive timing, damage, collision, movement, supply, Super Zapper, death or
reconstruction, recording behavior, attract mode, or leaderboard behavior.
Preserve one global Pulsar program, safe-phase start, destructive-phase stop,
last-Pulsar cancellation, pause/resume, and existing Raylib integration.

The Level 17 MAME reference at `TEMP/Sounds/MAME-Pulse.wav` is read-only and
suggests an approximately 350 ms event with roughly 293 ms of strong stepped
content. It is diagnostic context, not a production default. Do not perform
another waveform investigation.

## Focused validation

Add deterministic coverage for omitted and explicit parsing, invalid and
duplicate values, explicit 200/300/350/500/1000 ms behavior, safe-phase start,
expiration, no restart, destructive and lifecycle stops, default preservation,
pause/resume semantics, combined modulation frequencies 30.76/50/60 Hz, and
independence. Run the existing POKEY, bonus-life, audio-event, Pulsar timing,
and collision regressions. Run a fresh Release build and `git diff --check`.
Do not run the full solution suite without a concrete regression reason.
Do not launch the interactive game or MAME.

Use explicit command bounds. Do not report incomplete work as passing.

## Repository and reporting boundaries

Inspect and preserve all unrelated tracked and untracked work. Do not reset,
clean, stash, overwrite, stage, commit, or push. Do not use another worktree.
Create the paired report at
`AI-Logs/Reports/2026-12-21-pulsar-sound-duration-diagnostic-report.md`
and do not modify historical reports.

The report must document representative default safe/buffer/audible durations,
changed files, supported range, duration semantics, modulation independence,
pause/resume behavior, exact validation, limitations, and task-appropriate
manual launch commands. Mark `MANUAL ACCEPTANCE: PENDING` and do not claim
arcade-fidelity acceptance.

TEMPEST-END-PULSAR-SOUND-DURATION-DIAGNOSTIC

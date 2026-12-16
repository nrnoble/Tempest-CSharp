# Tempest: Record Five Adaptive Headless Player Sessions for Visible Playback

## Mandatory preflight

Read the entire user-provided task before taking any action.

Before invoking tools, reading files, executing commands, or modifying the repository, locate exactly one complete standalone completion token beginning with `TEMPEST-END-` and containing only uppercase ASCII letters, digits, and hyphens.

The token must appear on its own line.

Automatically appended agent context after the token does not invalidate it.

If verification fails, stop before any repository action.

Ignore incidental open editor tabs and selections as task instructions.

Follow `.github/copilot-instructions.md`.

## 1. Objective

Create five deterministic gameplay recordings of the adaptive Headless Test Player's 20-life Level 7 sessions.

Neal wants to watch the Blaster's actual behavior to determine whether its strategy is meaningfully serving the firing-measurement objective.

This is an observation and recording milestone.

Do not improve the player strategy, change gameplay, or conduct another statistical experiment.

## 2. Exact scenarios

Use these five seeds:

1. 1558015003
2. 1950150346
3. 1382399979
4. 1491869523
5. 961028781

For every recording:

- Level: 7
- Starting lives: 20
- Policy: `CompletionFocusedLevel7Policy`
- Enemy-firing frequency: 27.34375 Hz
- Normal mortality: enabled
- Invincibility: disabled
- Super Zapper: disabled
- Maximum simulation duration: 12,000 ticks

Use the current accepted shared enemy-firing implementation.

Preserve the exact scenario configuration.

## 3. Reuse existing recording infrastructure

Inspect the existing deterministic gameplay recording and playback implementation.

Determine whether the adaptive Headless Test Player can feed its actual generated `PlayerInput` into that recording system.

Prefer reusing the existing input-recording format and playback engine.

Do not create a separate video-recording system.

Do not create a second gameplay simulation.

Do not replace adaptive decisions with a scripted approximation.

### Important

The recording must capture what the adaptive player actually does during the simulation.

This includes:

- Movement.
- Firing.
- Periods without input.
- Death and reconstruction.
- Continued gameplay after reconstruction.
- GameOver or timeout termination.

Do not record only a summarized action history.

The output must be compatible with the normal visible gameplay playback system.

## 4. Verify deterministic reproduction

The five 20-life runs have already been measured.

Their reported outcomes were:

- Four GameOver runs.
- One 12,000-tick timeout with 19 lives remaining.

Before creating recordings, inspect the original experimental configuration and available machine-readable results.

If the existing results contain sufficient input histories to reproduce the sessions exactly, reuse them.

Otherwise, run the same adaptive policy deterministically with the same seed and configuration while recording its generated inputs.

Do not claim that a newly executed run is identical to the original merely because its seed matches.

Verify the resulting gameplay outcomes against the original observations.

Where supported, compare:

- Simulation tick count.
- Final level and state.
- Lives remaining.
- Player deaths.
- Score.
- Enemy-firing totals.
- Deterministic gameplay checkpoints.

If a recording differs from the original run, investigate the cause within a bounded scope.

Do not silently accept a different trajectory.

## 5. Recording output

Create five separately named recordings.

Use descriptive filenames containing:

- Level 7.
- Gameplay seed.
- 20-life configuration.
- Completion-focused policy.
- Firing frequency.

Store the recordings in the project's existing ignored gameplay-recording location.

Do not overwrite existing recordings.

Preserve the accepted Levels 1–16 recording unchanged.

Provide Neal with the exact path of every new recording.

## 6. Visible playback validation

Verify that each recording can be loaded by the existing visible playback system.

Use bounded automated validation where possible.

Confirm that the recording reproduces the intended input sequence and expected gameplay outcome.

Do not launch the interactive game for manual acceptance.

Provide Neal with the exact Windows command to play each recording.

Use the actual supported command-line options from current source.

Do not invent playback arguments.

### Timeout recording

The fifth session may terminate because its experimental tick limit was reached rather than because the game ended.

Ensure the recording contains the full bounded input sequence.

Explain what happens when playback reaches the end of that sequence.

Do not artificially insert a GameOver or other gameplay event.

## 7. Scope restrictions

Do not:

- Change the adaptive player policy.
- Change enemy behavior.
- Change firing frequency.
- Change starting-life mechanics.
- Change telemetry definitions.
- Change RNG ordering.
- Change player controls.
- Regenerate existing accepted recordings.
- Run a new statistical pilot.
- Implement video capture.
- Investigate MAME.
- Improve Level 7 gameplay strategy.
- Commit or push.

If existing recording infrastructure requires a small integration change to capture adaptive inputs, implement only that change with focused tests.

Do not redesign the recording system.

If the existing playback format cannot faithfully represent these runs, stop and report the limitation rather than generating misleading recordings.

## 8. Validation

Use explicit execution, tick, and hang-timeout bounds.

Verify:

1. All five recordings exist.
2. Every recording contains the expected input sequence.
3. Each recording uses the correct seed and scenario configuration.
4. Playback is deterministic.
5. Death and reconstruction are reproduced.
6. The original experimental data remains unchanged.
7. Existing recording/playback tests remain valid.
8. Relevant focused tests pass.
9. Release build passes.
10. `git diff --check` passes.

Distinguish automated playback verification from Neal's manual visual acceptance.

Do not claim visual acceptance.

## 9. Report

Save this prompt under `AI-Logs/Prompts/`.

Create a dated report under `AI-Logs/Reports/`.

Include:

### A. Executive disposition

COMPLETE, PARTIAL, or BLOCKED.

### B. Recording method

Explain how adaptive inputs were captured and why the recordings represent actual gameplay.

### C. Recording inventory

List all five filenames and absolute paths.

### D. Original-run comparison

Report the original and reproduced outcomes for each seed.

### E. Playback validation

Identify what was actually verified.

### F. Manual playback commands

Provide the exact command for each recording.

### G. Changes

List any source or test modifications.

### H. Limitations

Identify any mismatch, incomplete recording, or unsupported playback behavior.

### I. Repository status

Confirm no commit or push occurred.

## 10. Completion

The primary deliverable is **five usable visible-playback recordings**, not merely a report.

Do not declare COMPLETE unless all five recordings exist and their playback compatibility has been verified.

If any recording cannot be reproduced faithfully, report PARTIAL or BLOCKED with the precise reason.

Stop after automated validation.

Await Neal's manual review of the recordings before recommending player-policy changes or further firing experiments.

TEMPEST-END-LEVEL7-ADAPTIVE-PLAYER-FIVE-RECORDINGS

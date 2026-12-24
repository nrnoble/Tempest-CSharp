# Tempest C#: Continuous Visible Test Player and Gameplay Recording

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete user-provided completion token beginning with `TEMPEST-END-` appears on a line by itself.

The token may contain only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not appended agent context.

If exactly one valid complete token cannot be identified, stop before any project or repository action and explain why.

## 1. Objective

Implement two narrowly scoped development-only integration changes:

1. Remove the artificial Level 99 terminal boundary from the visible adaptive Test Player.
2. Enable the existing `--record-gameplay` recording system when using `--visible-test-player`.

The Test Player should continue through normal production gameplay progression until Neal exits or normal Game Over occurs.

When recording is enabled, the existing gameplay recording system should capture the adaptive controller's actual player inputs.

**Do not modify the accepted adaptive controller strategy.**

Do not introduce new targeting, movement, defensive, or Super Zapper behavior.

Do not modify production gameplay mechanics.

Do not perform Git closeout, commit, or push.

## 2. Accepted baseline

Review the current relevant implementation and recent Test Player integration reports.

Consult historical reports only when necessary.

### Manual acceptance

Neal has manually tested the adaptive Test Player through all 99 production levels.

He completed two full 99-level campaigns using different seeds without losing a life.

The predictive Tanker targeting refinement has passed manual acceptance.

The recent Fuseball and rim-Flipper safety corrections have also passed manual acceptance.

The accepted controller includes:

- Predictive Flipper targeting.
- Global offensive rim-Flipper targeting.
- Predictive Tanker attack planning.
- Precise Fuseball targeting.
- Predictive Fuseball rim-arrival safety.
- Predictive Spiker interception.
- Pulsar timing and avoidance.
- Tanker-released Pulsar anticipation.
- Complete-route maneuver planning.
- Safe exit routing.
- Emergency and end-of-wave Super Zapper.

**The entire adaptive strategy is frozen for this milestone.**

Do not reopen accepted gameplay investigations.

## 3. Remove the Level 99 stopping boundary

The existing visible Test Player currently stops after completing Level 99.

This was a development-only testing boundary.

Neal no longer wants that restriction.

### Required behavior

When using:

`--visible-test-player`

the controller should:

1. Start at the requested level.
2. Play normally.
3. Continue through natural production level progression.
4. Continue beyond Level 99 when production gameplay permits.
5. Stop only through normal Game Over or existing user quit controls.

### Important distinction

**Remove the Test Player's artificial Level 99 terminal restriction, not production level progression.**

Do not modify the production level sequence.

Do not invent new levels.

Do not alter existing level cycling or post-Level-99 behavior.

Reuse whatever production progression already supports.

### Preserve existing options

Continue supporting:

- `--visible-test-player`
- `--level N`
- `--speed X`
- `--test-player-seed N`

Preserve:

- Existing direct-level validation.
- Existing speed validation.
- Existing seed format.
- Default deterministic seed.
- Twenty starting lives.
- Normal damage.
- Invincibility disabled.

Do not modify ordinary human gameplay.

## 4. Preserve bounded headless testing

The removal of the visible Level 99 boundary must not accidentally create unbounded automated test execution.

### Requirements

- Keep existing headless tick limits.
- Keep existing per-level bounds.
- Keep explicit process-duration timeouts.
- Preserve bounded deterministic test campaigns.
- Preserve existing test-only terminal boundaries where needed for automated validation.

Distinguish:

**Visible adaptive gameplay:** Continues until normal session termination.

**Headless automated validation:** Remains explicitly bounded.

Do not make headless tests run indefinitely.

## 5. Enable `--record-gameplay`

Allow the existing gameplay recording option to operate alongside:

`--visible-test-player`

Example:

`--visible-test-player --record-gameplay`

### Requirements

Reuse the existing recording infrastructure.

Do not create a separate Test Player recording format.

Do not introduce a new recording engine.

Do not modify the accepted recorded-input playback system.

### Record actual controller actions

Capture the same ordinary player-input actions that production gameplay receives from the adaptive controller.

Include, as supported by the existing recording format:

- Blaster movement.
- Fire.
- Super Zapper.
- Normal level transitions.
- Other recorded player actions already supported by the system.

The recording must represent actual executed inputs, not hypothetical planned controller actions.

### Timing

Preserve the existing fixed-step input recording semantics.

Do not change:

- Simulation timing.
- Input application order.
- Player movement.
- Player firing.
- Enemy behavior.
- RNG state.

Recording must not alter adaptive controller decisions.

## 6. Recording lifecycle

Recording should begin through the existing `--record-gameplay` mechanism.

It should continue across natural level transitions, including beyond Level 99.

When the session ends normally:

- Finalize the recording.
- Preserve the recorded input.
- Use existing file naming and output conventions.
- Ensure the resulting file can be opened by the existing playback system.

### User termination

The existing quit controls must remain functional.

If Neal quits the visible Test Player, the recording should finalize through the normal recording lifecycle.

Do not require the Test Player to reach Game Over to save the recording.

### Long sessions

The Test Player may now continue indefinitely.

Preserve existing recording limits and file-handling conventions.

Do not introduce an unrelated recording-management system.

Do not silently discard recorded input.

If the existing recording system has a material duration, size, or finalization limitation, report it accurately.

## 7. Playback compatibility

The recorded adaptive gameplay should be compatible with the existing deterministic playback system.

### Required behavior

A recording produced by the visible Test Player should:

1. Use the established recording format.
2. Preserve the recorded player-input sequence.
3. Preserve normal level transitions.
4. Support existing playback commands.
5. Avoid introducing Test Player-specific playback behavior.

Do not change recorded-input schemas unless an existing compatibility defect makes it unavoidable.

If a schema change would be required, stop and report the issue rather than broadening scope automatically.

## 8. Recording and deterministic seeds

Preserve existing seed behavior.

The recording should capture or retain whatever initial conditions the current recording format requires for deterministic playback.

Do not assume that recording only player actions is sufficient if the existing playback system also requires seed or initial-state metadata.

Inspect the current recording implementation.

Use its established initialization and playback contract.

Do not invent new metadata fields unnecessarily.

Do not inspect future RNG outcomes.

## 9. Recording must not alter gameplay

Verify that enabling recording does not change:

- Adaptive target selection.
- Movement decisions.
- Firing decisions.
- Super Zapper decisions.
- RNG progression.
- Simulation timing.
- Level progression.
- Collision outcomes.

The visible Test Player should behave identically with and without recording when initial conditions are the same.

Recording must remain observational.

## 10. Focused automated validation

### Continuous visible progression

Verify:

1. Visible Test Player no longer stops after Level 99.
2. Normal production progression continues.
3. Existing quit controls remain functional.
4. Normal Game Over remains functional.
5. Ordinary human gameplay remains unchanged.
6. Direct-level selection remains functional.
7. Seed and speed options remain functional.
8. Twenty starting lives and normal damage remain unchanged.

### Headless bounds

Verify:

1. Existing headless runs remain bounded.
2. Existing automated terminal conditions remain functional.
3. Per-level tick limits remain enforced.
4. Process-duration timeouts remain enforced.
5. No test accidentally runs indefinitely.

### Recording

Verify:

1. `--record-gameplay` is accepted with `--visible-test-player`.
2. Recording captures actual adaptive movement.
3. Recording captures actual Fire actions.
4. Recording captures Super Zapper actions when used.
5. Recording continues across level transitions.
6. Recording finalizes on normal user quit.
7. Recording finalizes on normal Game Over.
8. Existing recording format is preserved.
9. Existing playback accepts the recording.
10. Playback reproduces recorded inputs under the established deterministic contract.
11. Recording does not alter controller decisions or RNG state.

### Regression protection

Run focused tests covering:

- Visible adaptive Test Player initialization.
- Direct-level selection.
- Seed handling.
- Speed control.
- Recording.
- Playback.
- Level progression.
- Quit behavior.
- Game Over.
- Existing bounded headless execution.
- Accepted adaptive controller behavior.

Avoid unrelated full solution suites.

## 11. Bounded integration validation

Use existing automated test infrastructure.

Do not launch the interactive game.

### Continuous progression

Use a deterministic test state near the Level 99 completion boundary.

Verify that the visible Test Player integration no longer forces a terminal stop.

Confirm that normal production progression occurs.

Do not run an unbounded visible session.

### Recording round trip

Use a small bounded adaptive gameplay scenario.

1. Initialize the accepted adaptive controller.
2. Enable the existing recording mechanism.
3. Run a bounded sequence of simulation ticks.
4. Finalize the recording.
5. Replay using the existing playback mechanism.
6. Compare recorded inputs and relevant deterministic outcomes.

Include at least one level transition when practical.

Do not require a full 99-level recording for automated validation.

Use explicit tick and process-duration bounds.

Do not create large recording artifacts.

## 12. Repository and scope protection

Inspect starting Git status.

Preserve unrelated tracked and untracked work.

Do not reset, clean, stash, delete, or overwrite unrelated files.

Do not stage, commit, or push.

Do not create another worktree.

Do not modify:

- Adaptive targeting.
- Defensive strategies.
- Enemy movement.
- Enemy firing.
- Production collision.
- Production level configuration.
- RNG behavior.
- Existing playback semantics.
- MAME MCP.
- ROM/reference assets.

Do not reopen historical enemy-firing pilot work.

Do not treat unrelated files merely open in VS Code as task input.

No image or frame analysis is authorized.

Follow existing Windows-security and stall self-stop instructions.

All potentially long operations must have explicit time, tick, iteration, or process bounds.

Stop stalled operations rather than waiting indefinitely.

Do not report canceled, blocked, or timed-out commands as passed.

## 13. Build and verification

Run a fresh Release build.

Run:

`git diff --check`

Verify that changes are limited to:

- Visible Test Player terminal-boundary integration.
- Existing recording integration.
- Necessary CLI parsing.
- Focused tests.
- Relevant user documentation.

Do not modify production gameplay to make recording work.

## 14. Documentation and reporting

Save this prompt under:

`AI-Logs/Prompts`

Create one concise paired implementation report under:

`AI-Logs/Reports`

Use matching descriptive date-prefixed filenames.

Do not rewrite historical reports.

Document:

1. Files changed.
2. How the Level 99 visible terminal boundary was removed.
3. How normal production progression is preserved.
4. How bounded headless testing remains protected.
5. How `--record-gameplay` integrates with the adaptive controller.
6. Recording output and finalization behavior.
7. Playback compatibility.
8. Deterministic behavior with and without recording.
9. Focused test results.
10. Release build result.
11. Remaining limitations.

Clearly distinguish implementation facts from manual acceptance.

Mark:

**MANUAL ACCEPTANCE: PENDING for continuous visible gameplay and recording integration.**

The accepted Levels 1–99 adaptive controller strategy remains unchanged.

## 15. Manual launch commands

Provide verified PowerShell commands using the repository's actual project path.

Include:

### Continuous visible Test Player

`dotnet run --project src\Tempest.Game -- --visible-test-player`

### Visible Test Player with recording

`dotnet run --project src\Tempest.Game -- --visible-test-player --record-gameplay`

### Start at Level 65 with recording

`dotnet run --project src\Tempest.Game -- --visible-test-player --level 65 --test-player-seed 4225 --record-gameplay`

### Slow observation with recording

`dotnet run --project src\Tempest.Game -- --visible-test-player --level 65 --speed 0.5 --record-gameplay`

Correct these examples if the actual recording option requires additional arguments or different syntax.

Provide the existing playback command for the resulting recording.

Do not launch the interactive game.

Neal will perform manual acceptance.

## 16. Completion criteria

The candidate is ready for manual acceptance when:

1. Visible adaptive gameplay no longer stops artificially after Level 99.
2. Normal production progression continues.
3. Existing quit and Game Over behavior remains functional.
4. Headless automated runs remain bounded.
5. `--record-gameplay` works with `--visible-test-player`.
6. Actual adaptive inputs are recorded.
7. Recording continues across level transitions.
8. Recording finalizes on normal session termination.
9. Existing playback accepts the recording.
10. Deterministic playback behavior is preserved.
11. Recording does not alter adaptive decisions.
12. Accepted targeting and defensive strategies remain unchanged.
13. Focused automated tests pass.
14. Release build succeeds.
15. Unrelated worktree contents remain preserved.
16. The implementation report is complete.

Do not perform Git closeout.

Do not introduce unrelated strategy improvements.

Stop after implementation, focused validation, and reporting.

Neal will determine whether the continuous visible Test Player and recording integration are acceptable through manual testing.

TEMPEST-END-CONTINUOUS-TEST-PLAYER-GAMEPLAY-RECORDING
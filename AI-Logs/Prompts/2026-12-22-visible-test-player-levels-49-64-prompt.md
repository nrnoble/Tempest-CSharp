# Tempest C#: Extend Visible Adaptive Test Player Through Level 64

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete user-provided completion token beginning with `TEMPEST-END-` appears on a line by itself.

The token may contain only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not appended agent context.

If exactly one valid complete token cannot be identified, stop before any project or repository action and explain why.

## 1. Objective

Extend the existing development-only visible adaptive Test Player to support Levels 1–64.

This is a **minimal level-access and terminal-boundary extension**.

The objective is to allow Neal to observe how the already accepted controller performs on Levels 49–64, particularly with the increased Fuseball population.

Do not modify Test Player strategy.

Do not introduce new targeting, movement, defensive, or Super Zapper behavior.

Do not change production gameplay.

Do not perform Git closeout, commit, or push.

## 2. Accepted baseline

Review the current relevant implementation and:

`AI-Logs/Reports/2026-12-22-adaptive-test-player-levels-1-48-final-closeout-report.md`

Consult earlier implementation reports only if necessary.

Neal has manually accepted the adaptive Test Player through Level 48.

The controller has completed multiple campaigns with nearly perfect gameplay, including death-free runs.

The accepted implementation includes:

- Predictive Flipper targeting.
- Tanker targeting.
- Precise Fuseball targeting.
- Fuseball rim-occupancy safety.
- Global Spiker firing correction.
- Ascending-only Spiker targeting.
- Pulsar timing and avoidance.
- Tanker-released Pulsar anticipation.
- Complete-route offensive maneuver planning.
- Decisive one-lane-per-tick movement.
- Projectile-aware firing.
- Open-tube rim-Flipper tactical defense.
- Emergency Super Zapper behavior.

**The Levels 1–48 controller strategy is frozen for this milestone.**

Do not retune it.

Do not reopen accepted investigations.

## 3. Extend direct starting-level support

Preserve:

`--visible-test-player`

Extend:

`--level N`

to accept production Levels 1 through 64 inclusive in visible Test Player mode.

Examples:

`--visible-test-player --level 49`

`--visible-test-player --level 56`

`--visible-test-player --level 64`

### Requirements

- Use the existing production direct-level initialization mechanism.
- Do not create a separate level initialization system.
- Preserve existing level-specific enemy supply and behavior.
- Preserve the selected level's geometry and presentation.
- Preserve the default starting Level 1 when `--level` is omitted.
- Reject Level 65 and other invalid visible Test Player starting levels.
- Preserve ordinary human gameplay's existing direct-level behavior.

Do not change production level configuration.

## 4. Natural progression and terminal boundary

Extend the visible Test Player's terminal boundary from Level 48 to Level 64.

Examples:

- Start Level 1: progress naturally through Level 64.
- Start Level 33: progress naturally through Level 64.
- Start Level 49: progress naturally through Level 64.
- Start Level 56: progress naturally through Level 64.
- Start Level 64: play Level 64 only.

After completing Level 64:

- Enter the existing visible Test Player terminal state.
- Do not initialize Level 65.
- Preserve existing terminal presentation behavior.

Normal human gameplay must continue beyond Level 64 without this development-only boundary.

If all lives are lost before completion, preserve normal Game Over.

Do not automatically restart.

## 5. Preserve existing options

Continue supporting:

- `--visible-test-player`
- `--level N`
- `--speed X`
- `--test-player-seed N`

Preserve:

- Existing speed format and validation.
- Existing deterministic seed format.
- Default seed 4225.
- Twenty starting lives.
- Normal damage.
- Invincibility disabled.
- Existing deterministic gameplay behavior.

Do not change RNG initialization.

Do not change the fixed simulation tick.

Do not alter the Test Player's decision-making based on presentation speed.

## 6. Fuseball observation objective

Levels 49–64 contain substantially more Fuseballs than earlier levels.

Neal expects more Fuseballs to reach the rim.

This milestone is intended to observe the existing controller under those conditions.

### Preserve the established safety rule

**A Fuseball below the rim does not block Blaster movement.**

The Blaster may cross lanes containing Fuseballs that remain inside the tube.

**A Fuseball occupying the rim makes its lane temporarily impassable.**

The Blaster must not enter or cross that occupied lane.

Once the Fuseball retreats sufficiently below the rim, the lane becomes passable again.

Preserve the existing production-derived collision conditions.

### Preserve targeting

The existing Test Player already demonstrates precise Fuseball interception.

Neal has observed the controller waiting for an appropriate firing opportunity and destroying a Fuseball deep inside the tube with a single well-timed shot.

Do not redesign this targeting behavior.

Do not increase Fuseball priority automatically.

Do not introduce new Fuseball movement prediction.

Do not inspect future random-number outcomes.

### Higher-level observation

The increased Fuseball population may create:

- More temporary rim barriers.
- More restricted movement routes.
- More difficult offensive positioning.
- Greater enemy accumulation.
- Increased defensive pressure.
- More Super Zapper use.

These are possible outcomes, not established defects.

Do not preemptively modify the strategy.

If the controller struggles, record the observed limitation without attempting an automatic correction.

## 7. Preserve all other strategies

Do not modify:

- Flipper targeting.
- Tanker targeting.
- Spiker firing.
- Pulsar targeting.
- Tanker-released Pulsar safety.
- Projectile-aware firing.
- Offensive maneuver planning.
- Open-tube rim defense.
- Enclosed-tube defense.
- Super Zapper strategy.
- Level-exit strategy.

Do not attempt to make Levels 49–64 play perfectly before Neal observes them.

The purpose is to evaluate the existing accepted controller.

## 8. Focused automated validation

Keep validation proportional to this small integration change.

### Command-line and initialization tests

Verify:

1. Default visible Test Player starts at Level 1.
2. Direct Level 49 start works.
3. Direct Level 56 start works.
4. Direct Level 64 start works.
5. Level 65 is rejected in visible Test Player mode.
6. Existing lower-level direct starts remain valid.
7. Seed selection works.
8. Speed control works.
9. Twenty starting lives are preserved.
10. Normal damage remains enabled.
11. Invincibility remains disabled.

### Progression tests

Verify:

1. Natural progression uses existing production transitions.
2. The selected starting level is honored.
3. Level 64 completion reaches the terminal state.
4. Level 65 is not initialized.
5. Ordinary human gameplay can progress beyond Level 64.

### Regression protection

Run focused tests covering:

- Existing visible Test Player initialization.
- Direct-level selection.
- Seed handling.
- Speed control.
- Level progression.
- Terminal boundaries.
- Accepted Levels 1–48 controller behavior.

Do not run broad solution suites merely for reassurance.

Do not reopen historical enemy-firing pilot work.

## 9. Bounded automated gameplay

Run a small representative deterministic sample.

Include:

1. One accepted lower-level baseline.
2. Direct Level 49 start.
3. Direct Level 56 start.
4. Direct Level 64 start.

Use different valid seeds where useful.

Record:

- Starting level.
- Seed.
- Highest level reached.
- Completion, Game Over, or timeout.
- Lives remaining.
- Score.
- Simulation ticks.
- Any available Fuseball rim-blocking telemetry.
- Any available Super Zapper telemetry.

Use existing telemetry only.

Do not add new diagnostic systems.

Do not require zero deaths.

Do not require every sample to complete Level 64.

Do not treat imperfect higher-level gameplay as an integration failure unless evidence identifies a defect in the requested level-access or terminal-boundary change.

All runs must have explicit tick and process-duration bounds.

Do not launch the interactive game.

Neal will perform visible manual testing.

## 10. Repository and scope protection

Inspect starting Git status.

Preserve unrelated tracked and untracked work.

Do not reset, clean, stash, delete, or overwrite unrelated files.

Do not stage, commit, or push.

Do not create another worktree.

Do not modify:

- Accepted Test Player strategy.
- Production enemy movement.
- Production enemy timing.
- Production collision.
- Enemy supply.
- Level geometry.
- Recorded-input formats.
- MAME MCP.
- ROM/reference assets.
- Historical enemy-firing pilot artifacts.

Do not treat unrelated files merely open in VS Code as task input.

No image or frame analysis is authorized.

Follow existing Windows-security and stall self-stop instructions.

Use explicit bounds for potentially long operations.

Stop stalled operations rather than waiting indefinitely.

Do not report canceled, blocked, or timed-out commands as passed.

## 11. Build and verification

Run a fresh Release build.

Run:

`git diff --check`

Verify that the changes are limited to:

- Visible Test Player level-access integration.
- Level 64 terminal boundary.
- Necessary focused tests.
- Directly relevant command-line documentation.

Do not modify strategy code merely to make a higher-level run succeed.

## 12. Documentation and report

Save this prompt under:

`AI-Logs/Prompts`

Create one concise paired implementation report under:

`AI-Logs/Reports`

Use matching descriptive date-prefixed filenames.

Do not rewrite historical reports.

Document:

1. Files changed.
2. Direct-level support through Level 64.
3. Level 64 terminal behavior.
4. Seed and speed compatibility.
5. Confirmation that controller strategy was unchanged.
6. Focused test results.
7. Bounded gameplay results.
8. Release build result.
9. Any observed higher-level strategy limitations.
10. Remaining validation or implementation issues.

Mark:

**MANUAL ACCEPTANCE: PENDING for Levels 49–64.**

The existing Levels 1–48 controller remains manually accepted.

Do not claim higher-level gameplay acceptance before Neal confirms it.

## 13. Manual launch commands

Provide verified PowerShell commands using the repository's actual project path.

Include:

### Start at Level 49

`dotnet run --project src\Tempest.Game -- --visible-test-player --level 49`

### Start at Level 56

`dotnet run --project src\Tempest.Game -- --visible-test-player --level 56`

### Start at Level 64

`dotnet run --project src\Tempest.Game -- --visible-test-player --level 64`

### Level 56 at half speed with another seed

`dotnet run --project src\Tempest.Game -- --visible-test-player --level 56 --speed 0.5 --test-player-seed 12345`

Correct these examples if actual project conventions require different syntax.

Do not launch the interactive game.

Neal will evaluate the visible Test Player.

## 14. Completion criteria

This milestone is implementation-complete when:

1. Visible direct starts support Levels 1–64.
2. Level 65 is rejected as a visible starting level.
3. Natural progression stops after Level 64.
4. Level 65 is not initialized.
5. Existing seed selection works.
6. Existing speed control works.
7. Twenty starting lives and normal damage remain unchanged.
8. Accepted Levels 1–48 controller strategy remains unchanged.
9. Fuseball targeting and rim-safety rules remain unchanged.
10. Production gameplay remains unchanged.
11. Focused integration tests pass.
12. Bounded gameplay results are reported accurately.
13. Release build succeeds.
14. Unrelated worktree contents remain preserved.
15. The implementation report is complete.

Do not perform Git closeout.

Do not implement additional Fuseball strategies.

Do not extend beyond Level 64.

Stop after implementation, focused validation, and reporting.

Neal will determine whether the existing Test Player handles Levels 49–64 acceptably through manual observation.

TEMPEST-END-VISIBLE-TEST-PLAYER-LEVELS-49-64
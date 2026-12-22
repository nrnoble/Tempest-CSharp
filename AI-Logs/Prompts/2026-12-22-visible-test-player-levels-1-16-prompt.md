# Tempest C#: Extend Visible Adaptive Test Player to Levels 1–16

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete token beginning with `TEMPEST_` appears on a line by itself in the user-provided task.

The token must be complete and follow the established `TEMPEST-END-` format.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the user's token without invalidating it.

This check detects incomplete or truncated user instructions, not appended agent context.

If the check fails, stop before any project or repository action and explain why.

## Objective

Extend the existing visible adaptive Test Player to support:

1. Starting directly at any selected Level 1–16 using `--level N`.
2. Adjusting visible gameplay speed using the existing `--speed` option.
3. Continuing natural progression through Level 16.
4. Stopping after Level 16 without entering Level 17.
5. Preserving deterministic seed selection using `--test-player-seed`.

**This is a configuration and integration milestone, not a Test Player strategy-development milestone.**

Do not redesign or retune the controller.

## 1. Accepted implementation baseline

Review the relevant implementation and:

`AI-Logs/Reports/2026-12-22-test-player-tactical-planning-levels-1-5-report.md`

Neal has completed extensive manual testing of the Levels 1–5 visible Test Player using multiple seeds.

**MANUAL ACCEPTANCE: PASSED.**

Neal reports:

- Gameplay was approximately 99% perfect.
- Predictive Flipper targeting was exceptionally accurate.
- Flippers and Tankers were consistently destroyed well before reaching the rim, often before reaching half the tube depth.
- Blaster movement and offensive maneuver execution worked extremely well.
- Multiple deterministic seeds produced similarly excellent results.
- Rare extra shots and possible minor Spiker targeting improvements were considered trivial.

**No further strategy changes are authorized for Levels 1–5.**

Preserve the accepted:

- Predictive targeting.
- Full-route maneuver planning.
- One-lane-per-tick movement.
- Target persistence.
- Projectile-aware firing.
- Rim-Flipper defense.
- Emergency-only Super Zapper behavior.
- Enemy targeting priorities.

Do not reopen these systems merely to optimize them.

## 2. Direct starting-level selection

Enable the existing `--level N` option when combined with:

`--visible-test-player`

Support Levels 1 through 16 inclusive.

Examples:

`--visible-test-player --level 1`

`--visible-test-player --level 6`

`--visible-test-player --level 12`

`--visible-test-player --level 16`

### Requirements

- Use the existing production direct-level initialization mechanism.
- Do not create a separate level initialization system.
- Preserve the selected level's normal enemy supply, timing, geometry, presentation, and gameplay behavior.
- Start the Test Player with 20 lives.
- Keep normal damage enabled.
- Keep invincibility disabled.
- Preserve the existing deterministic seed mechanism.
- Reject invalid starting levels using the project's established command-line validation conventions.

When `--level` is omitted, preserve the current default starting behavior at Level 1.

Do not change how `--level` works during ordinary human gameplay.

## 3. Visible gameplay speed

Enable the existing `--speed` option in visible Test Player mode.

Example:

`--visible-test-player --level 12 --speed 0.5`

### Requirements

- Reuse the existing supported speed-control mechanism.
- Do not introduce a separate Test Player speed system.
- Preserve the existing supported speed format, range, and validation rules.
- Preserve normal speed when the option is omitted.
- Ensure the Test Player and game simulation remain synchronized.
- Slower visible playback must not change the controller's simulation-tick decisions.
- Do not alter production enemy speeds, movement rules, firing cadence, or collision behavior.
- Preserve deterministic behavior for identical seeds and simulation settings.

The purpose of `--speed` is to let Neal observe complex gameplay more closely.

If the existing option has limitations or different semantics, document them accurately rather than silently changing production behavior.

## 4. Deterministic seed compatibility

Preserve:

`--test-player-seed N`

The existing supported format is a decimal integer from 0 through 2147483647.

The default seed is 4225.

Examples:

`--visible-test-player --level 6 --test-player-seed 12345`

`--visible-test-player --level 12 --speed 0.5 --test-player-seed 8675309`

Ensure the seed option works correctly with both `--level` and `--speed`.

Do not change the RNG implementation, seed interpretation, or existing deterministic behavior.

## 5. Natural progression and stopping boundary

The visible Test Player should continue naturally from its selected starting level through Level 16.

Examples:

- Start Level 1: play Levels 1–16.
- Start Level 6: play Levels 6–16.
- Start Level 12: play Levels 12–16.
- Start Level 16: play Level 16 only.

After completing Level 16:

- Stop at the existing visible Test Player terminal boundary.
- Do not initialize Level 17.
- Preserve the existing terminal presentation behavior.

If all lives are lost before Level 16, preserve normal Game Over behavior.

Do not silently restart, grant additional lives, or enable invincibility.

### Important

Do not modify normal human campaign progression.

The Level 16 terminal boundary applies only to this opt-in visible Test Player mode.

## 6. Higher-level strategy scope

Levels 6–16 introduce additional gameplay conditions.

The existing controller may encounter situations it cannot handle optimally.

**That is acceptable for this milestone.**

Do not introduce:

- New Pulsar targeting.
- New Pulsar avoidance.
- New offensive priorities.
- New defensive strategies.
- New Super Zapper strategies.
- New movement-planning algorithms.
- New enemy prediction systems.

Do not attempt to make Levels 6–16 play perfectly before Neal observes them.

The objective is to expose the existing accepted controller to these levels so Neal can identify any meaningful limitations.

If a higher-level run fails because of an existing strategy limitation, report the observation without automatically expanding implementation scope.

Only correct defects directly preventing the requested command-line options, level initialization, speed control, or terminal boundary from working.

## 7. Focused validation

Keep validation proportional to this small integration change.

### Command-line validation

Verify:

1. Default visible Test Player starts at Level 1.
2. `--level 6` starts at Level 6.
3. `--level 12` starts at Level 12.
4. `--level 16` starts at Level 16.
5. Invalid starting levels are rejected.
6. `--speed` is accepted with visible Test Player mode.
7. Invalid speed values follow existing validation rules.
8. Seed selection works with both options.
9. Existing ordinary gameplay CLI behavior remains unchanged.

### Level progression

Verify:

1. Selected starting level is honored.
2. Natural progression uses existing production transitions.
3. Twenty starting lives are preserved.
4. Normal damage remains enabled.
5. Level 16 completion reaches the terminal boundary.
6. Level 17 is never initialized by the visible Test Player.
7. Normal human gameplay can still progress beyond Level 16.

### Regression protection

Run focused tests covering:

- Visible Test Player initialization.
- Existing seed selection.
- Existing Levels 1–5 controller behavior.
- Direct-level initialization.
- Speed control.
- Terminal-level stopping.
- Normal campaign progression.

Avoid unnecessary full solution test suites.

### Bounded automated gameplay

Use a small, representative deterministic sample to verify integration.

Include at least:

- One start within Levels 1–5.
- One start within Levels 6–15.
- One direct Level 16 start.

Use explicit tick and process-duration limits.

Do not require successful completion of all 16 levels.

Do not treat gameplay deaths, strategy limitations, or timeouts as evidence that the new CLI integration is defective unless the evidence supports that conclusion.

Report actual outcomes accurately.

Do not launch the interactive game.

Neal will perform visible manual testing.

## 8. Repository and scope protection

Inspect starting Git status.

Preserve unrelated tracked and untracked changes.

Do not reset, clean, stash, delete, or overwrite unrelated work.

Do not stage, commit, or push.

Do not create another worktree.

Do not modify:

- Accepted Levels 1–5 targeting strategy.
- Production gameplay mechanics.
- Enemy timing.
- Enemy supply.
- Level geometry.
- MAME MCP.
- ROM or reference assets.
- Recorded-input formats.
- Historical enemy-firing pilot artifacts.

Do not treat unrelated files merely open in VS Code as task input.

No image or frame analysis is authorized.

Follow existing project instructions for Windows security restrictions and stalled operations.

All potentially long operations must have explicit bounds.

If validation is blocked, stop and report the precise limitation rather than repeatedly retrying.

Run a fresh Release build and `git diff --check`.

## 9. Documentation and report

Save this prompt under:

`AI-Logs/Prompts`

Create one concise corresponding implementation report under:

`AI-Logs/Reports`

Use matching descriptive date-prefixed filenames.

Do not rewrite historical reports.

The report should identify:

1. Files changed.
2. How `--level` was enabled.
3. How `--speed` was enabled.
4. How seed compatibility was preserved.
5. How the Level 16 terminal boundary works.
6. Focused test results.
7. Release build result.
8. Bounded automated gameplay results.
9. Any known higher-level strategy limitations.
10. Any blocked or incomplete validation.

Clearly distinguish implementation verification from gameplay acceptance.

Mark:

**MANUAL ACCEPTANCE: PENDING**

Neal has already accepted Levels 1–5. This pending status applies only to the new Levels 1–16 integration and higher-level observation.

## 10. Manual launch commands

Provide verified PowerShell launch commands using the repository's actual project path.

Include:

### Default Level 1

`dotnet run --project src\Tempest.Game -- --visible-test-player`

### Start at Level 6

`dotnet run --project src\Tempest.Game -- --visible-test-player --level 6`

### Start at Level 12, half speed

`dotnet run --project src\Tempest.Game -- --visible-test-player --level 12 --speed 0.5`

### Start at Level 16 with a different seed

`dotnet run --project src\Tempest.Game -- --visible-test-player --level 16 --test-player-seed 12345`

Correct these examples if the actual project conventions require different syntax.

Do not launch the interactive game.

Neal will run these commands and visually evaluate the controller.

## 11. Completion criteria

This milestone is implementation-complete when:

1. `--level` works with visible Test Player mode.
2. Levels 1–16 are valid starting levels.
3. `--speed` works with visible Test Player mode.
4. Existing deterministic seed selection remains functional.
5. Twenty starting lives and normal damage are preserved.
6. Natural progression works.
7. The controller stops after Level 16.
8. Level 17 is not initialized.
9. Accepted Levels 1–5 strategy remains unchanged.
10. Ordinary human gameplay remains unchanged.
11. Focused automated validation passes.
12. Release build succeeds.
13. Unrelated worktree contents remain preserved.
14. The implementation report includes working launch commands.

Do not require perfect gameplay on Levels 6–16.

Do not add strategy improvements during this milestone.

Do not perform Git closeout.

Stop after implementation, focused validation, and reporting.

Neal will perform manual gameplay acceptance before deciding whether any higher-level strategy improvements are necessary.

TEMPEST-END-VISIBLE-TEST-PLAYER-LEVELS-1-16
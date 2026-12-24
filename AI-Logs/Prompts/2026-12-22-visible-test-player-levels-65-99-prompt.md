# Tempest C#: Extend Visible Adaptive Test Player Through Level 99

## Mandatory task-integrity check

Read the complete task before acting. Verify that exactly one standalone
completion token beginning with `TEMPEST-END-` appears near the end and
contains only uppercase ASCII letters, digits, and hyphens after the prefix.
Stop before repository action if that integrity check fails.

## Objective

Extend the existing development-only visible adaptive Test Player to support
the complete accepted production campaign through Level 99. This is a minimal
level-access and terminal-boundary extension.

Required behavior:

1. Support visible direct starts at Levels 1-99.
2. Allow natural progression through Level 99.
3. Stop after completing Level 99.
4. Preserve seed and speed options.
5. Preserve the accepted controller strategy unchanged.

Do not modify production gameplay, introduce new Test Player behavior, commit,
push, or perform Git closeout.

## Accepted baseline

Review the current implementation and:

`AI-Logs/Reports/2026-12-22-visible-test-player-levels-49-64-final-closeout-report.md`

Neal manually accepted the adaptive Test Player through Level 64. The Levels
1-64 controller strategy is frozen, including predictive Flipper and Tanker
targeting, precise Fuseball targeting and rim safety, Pulsar timing and cargo
anticipation, global/ascending-only Spiker targeting, complete-route planning,
projectile-aware firing, rim defense, and Super Zapper behavior.

## Direct-level and progression requirements

Preserve `--visible-test-player` and extend `--level N` to Levels 1-99 inclusive.
Use existing production direct-level initialization and preserve selected-level
enemy supply, timing, geometry, presentation, and gameplay behavior. Default to
Level 1 when `--level` is omitted. Reject Level 100 and other invalid visible
Test Player starts without changing ordinary human direct-level behavior.

Start Levels 1, 49, 65, 80, 90, or 99 must progress normally through 99. A
Level 99 start plays only Level 99. Completing Level 99 enters the existing
visible terminal state, initializes no Level 100, and preserves terminal
presentation. Losing all lives preserves normal Game Over and does not restart.
The development-only boundary must not be imposed on human gameplay.

## Preserved options and policy

Continue supporting:

- `--visible-test-player`
- `--level N`
- `--speed X`
- `--test-player-seed N`

Preserve speed validation, deterministic seed validation, default seed 4225,
20 starting lives, normal damage, disabled invincibility, deterministic RNG
initialization, and fixed simulation-tick behavior. Controller decisions must
not change with visible presentation speed.

Do not retune target ranking, Fuseball logic, Flipper prediction, Tanker
targeting, Spiker firing, Pulsar timing or avoidance, rim defense, Super Zapper,
one-lane-per-tick movement, projectile-aware firing, route planning, or exit
strategy because higher-level play is imperfect. Higher-level observations are
not established defects.

Preserve Fuseball safety: below-rim Fuseballs do not block Blaster movement;
rim-occupying Fuseballs make a lane temporarily impassable until they retreat.
Do not inspect future RNG outcomes.

## Focused validation

Verify:

1. Default start at Level 1.
2. Direct starts at 65, 80, 90, and 99.
3. Level 100 rejection.
4. Existing lower-level starts.
5. Seed and speed controls.
6. Twenty lives, normal damage, and disabled invincibility.
7. Selected starting level and production transitions.
8. Level 99 completion terminal state with no Level 100.
9. Ordinary human gameplay remains unaffected.
10. Accepted Levels 1-64 controller behavior.

Run a bounded deterministic gameplay sample at one lower-level baseline and
direct starts 65, 80, 90, and 99. Record start, seed, highest level, completion,
Game Over or timeout, lives, score, ticks, Fuseball rim-blocking telemetry, and
Super Zapper telemetry using existing telemetry only. Set explicit tick and
process bounds. Do not launch the interactive game.

Run a fresh Release build and `git diff --check`. Do not run the broad solution
test suite merely for reassurance.

## Repository protection

Inspect starting Git status. Preserve unrelated tracked and untracked work. Do
not reset, clean, stash, delete, overwrite, stage, commit, or push. Do not
create another worktree or inspect unrelated protected visual assets.

Do not modify accepted strategy, production movement/timing/collision/supply,
geometry, recording formats, MAME MCP, ROM/reference assets, or historical
enemy-firing pilot artifacts.

## Documentation and reporting

Save this prompt as:

`AI-Logs/Prompts/2026-12-22-visible-test-player-levels-65-99-prompt.md`

Create:

`AI-Logs/Reports/2026-12-22-visible-test-player-levels-65-99-report.md`

Document changed files, direct-level support, terminal behavior, option
compatibility, unchanged controller strategy, focused test and bounded gameplay
results, Release build, higher-level observations, remaining issues, and Git
disposition.

Mark:

`MANUAL ACCEPTANCE: PENDING for Levels 65-99.`

The existing Levels 1-64 controller remains manually accepted.

## Manual handoff commands

```powershell
dotnet run --project src\Tempest.Game -- --visible-test-player --level 65
dotnet run --project src\Tempest.Game -- --visible-test-player --level 80
dotnet run --project src\Tempest.Game -- --visible-test-player --level 90
dotnet run --project src\Tempest.Game -- --visible-test-player --level 99
dotnet run --project src\Tempest.Game -- --visible-test-player --level 80 --speed 0.5 --test-player-seed 12345
```

Do not launch them for acceptance. Stop after implementation, focused
validation, and reporting.

TEMPEST-END-VISIBLE-TEST-PLAYER-LEVELS-65-99

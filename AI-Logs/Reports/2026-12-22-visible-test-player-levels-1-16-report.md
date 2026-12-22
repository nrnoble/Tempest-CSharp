# Visible Test Player Levels 1-16 Integration

## Executive Summary

Extended the accepted visible adaptive Test Player integration to direct-start
at any production Level 1-16, use the existing visible `--speed` mechanism, and
continue through Level 16 before stopping. The accepted Levels 1-5 targeting
and maneuver policy was not changed.

Implementation verification passed. **MANUAL ACCEPTANCE: PENDING** for the new
Levels 1-16 integration and higher-level observation.

## Starting State and Scope

- Branch: `master`, tracking `origin/master`.
- Starting HEAD: `04d7c2b3cd04d1a5fc4f775fc1c03288e49564c3`.
- The worktree was materially dirty at task start. Existing tracked and untracked
  work, including the manually accepted Levels 1-5 implementation, was preserved.
- Scope: opt-in visible Test Player CLI/startup/progression integration only.
- No strategy retuning, production gameplay change, recording-format change,
  MAME MCP change, image analysis, interactive launch, Git staging, commit, or
  push was performed.

## Implementation

### `--level`

Visible Test Player mode now composes with `--level N` for Levels 1-16. The
existing `TryParseStartingLevel` production parser remains the initializer for
level validity, while visible mode adds its own terminal range of 1-16.
Omitting `--level` remains Level 1. `--start-level` and scenario selectors remain
incompatible.

The selected level is passed to
`VisibleAdaptivePlayerController`, which creates its `TempestGame` with the
existing production `startingProductionLevel` path. Ordinary human gameplay
continues to use the existing parser and unbounded production progression.

### `--speed`

Visible mode accepts the existing `--speed` option and continues to use
`InteractiveSpeedOptions` and `Raylib.SetTargetFPS`. Speed remains an
interactive presentation multiplier from 0.25 through 4.0. It does not enter
the controller or game state, so each rendered/host-speed setting still advances
the same fixed simulation tick and makes the same tick-based policy decisions.

### Seed, lives, and damage

- `--test-player-seed` retains its decimal `0..2147483647` contract.
- Default seed remains 4225.
- Seed selection works with `--level` and `--speed`.
- Visible starts retain 20 lives, normal damage, and no invincibility.

### Terminal boundary

The shared `TempestGame` terminal boundary is set to displayed Level 16 only for
the visible controller. Completion of Level 16 enters the normal `Complete`
state and cannot initialize Level 17. The controller's maximum total tick bound
now scales from its selected starting level through Level 16, with the existing
12,000-tick per-level bound.

Normal human gameplay has no visible-player terminal argument and remains able
to progress beyond Level 16.

## Changed Files

- `README.md`
- `src/Tempest.Game/Debug/DebugController.cs`
- `src/Tempest.Game/Debug/VisibleAdaptivePlayerController.cs`
- `src/Tempest.Game/Program.cs`
- `tests/Tempest.Game.Tests/VisibleAdaptivePlayerTests.cs`
- `AI-Logs/Prompts/2026-12-22-visible-test-player-levels-1-16-prompt.md`
- `AI-Logs/Reports/2026-12-22-visible-test-player-levels-1-16-report.md`

## Validation

### Focused integration regressions

Command:

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Release --filter "FullyQualifiedName~VisibleAdaptivePlayerTests|FullyQualifiedName~InteractiveSpeedOptionsTests|FullyQualifiedName~DebugControllerTests" --no-restore --verbosity minimal
```

Result: **PASS** — 166 passed, 0 failed, 0 skipped.

Coverage includes default Level 1, direct Levels 1/6/12/16, rejected Levels
0/17/100, visible `--speed`, seed combinations, 20 lives, normal damage, the
Level 16 completion boundary, no Level 17 initialization, and ordinary CLI
contracts.

### Bounded automated gameplay

The representative runs were bounded to 2,000 controller ticks and executed
twice per seed. The test process was bounded by its 240-second command limit.
These samples verify integration and determinism, not complete higher-level
campaign success.

| Start | Seed | Outcome at bound | Highest level | Level | Lives | Score |
|---:|---:|---|---:|---:|---:|---:|
| 1 | 4225 | Running | 3 | 3 | 20 | 3,625 |
| 6 | 12345 | Running | 7 | 7 | 20 | 8,889 |
| 16 | 8675309 | Running | 16 | 16 | 20 | 11,242 |

Each repeat matched outcome, ticks, lives, score, and starting seed. No sample
initialized a level beyond 16.

### Release build and repository checks

- Fresh non-incremental Release solution build: **PASS**.
- Build warnings/errors: **0 / 0**.
- `git diff --check`: **PASS**.
- Interactive window launched: **NO**.
- Files staged: **NONE**.
- Commit/push: **NOT PERFORMED**.

## Known Higher-Level Strategy Limitations

No new Pulsar targeting, avoidance, offensive priorities, defensive behavior,
Super Zapper strategy, or movement/prediction logic was added. Deaths, stalls, or
suboptimal behavior on Levels 6-16 remain observation findings unless evidence
shows that CLI initialization, speed pacing, seed compatibility, or the terminal
boundary itself is defective.

## Manual Launch Commands

```powershell
dotnet run --project src\Tempest.Game -- --visible-test-player
dotnet run --project src\Tempest.Game -- --visible-test-player --level 6
dotnet run --project src\Tempest.Game -- --visible-test-player --level 12 --speed 0.5
dotnet run --project src\Tempest.Game -- --visible-test-player --level 16 --test-player-seed 12345
```

**MANUAL ACCEPTANCE: PENDING**

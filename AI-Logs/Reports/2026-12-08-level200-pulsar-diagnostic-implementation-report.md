# Level 200 Pulsar Diagnostic Implementation Report

Date: 2026-12-08
Classification: DEVELOPMENT-ONLY

## Executive Summary

Implemented an isolated direct-start Level 200 Pulsar diagnostic using the Level 17
arena/presentation owner. Level 200 is outside campaign progression and uses 25
Pulsar identities with a maximum concurrency of 3. No production behavior for
Levels 1-99 was changed.

## Starting State and Authority

- Starting HEAD: `f9ed24d`
- Starting branch: `master`
- Starting upstream: `origin/master`
- Starting worktree already contained unrelated modifications and untracked files,
  including `.gitignore`, `.cursor/`, existing AI-Logs files, and
  `tests/Tempest.Game.Tests/TestResults/`.
- Current authority: the substantive task prompt and local repository instructions.
- The prompt contained exactly one valid standalone completion token:
  `TEMPEST-END-LEVEL200-PULSAR-DIAGNOSTIC-IMPLEMENTATION-COMPLETE`

## Architecture

Level 200 is represented explicitly by
`LevelConfiguration.Level200PulsarDiagnostic`. It is marked:

- `IsDevelopmentOnly`
- `IsTerminalDiagnostic`
- `IsPulsarOnlyDiagnostic`
- `PresentationOwnerLevelOverride = 17`
- `MaximumPulsars = 3`
- `EnemySupply = 25`

`LevelProgression.GetDirectStartLevel(200)` provides the diagnostic only to
`--start-level`. `GetProductionLevel(200)` and normal progression remain null.
The direct-start parser accepts only `--start-level 200`; `--level 200` remains
rejected.

## Level 17 Reuse

Level 200 reuses Level 17's canonical definition, shape, player lane setup,
palette index, effective presentation owner, geometry/projection dispatch,
Pulsar movement, pulse accumulator step, and lane-flip interval. Existing
rendering callers now use `EffectivePresentationLevel` for Level 200 palette
roles while retaining displayed Level 200 for the diagnostic HUD identity.

## Pulsar-Only Identity and Accounting

The existing production `Level3WaveLedger` is used. Level reset preselects all 25
original identities as Pulsars and allocates no Tanker cargo. The diagnostic
Pulsar admission override limits active Pulsars to 3 while retaining the existing
Egg, hatching, destruction/rim-clear, ledger, re-entry, and completion paths.
No random species selector is used to create Level 200 actors.

No Tanker, Flipper, Fuseball, or Spiker admission is possible in the diagnostic
ledger or identity set.

## Baseline Pulsar Configuration

Level 200 exposes the existing Level 17-compatible baseline:

- Movement: `ThresholdHeight = null`, `FixedSpeed = 1`, `DeepSideTowardRimSpeed = 1`
- Pulse accumulator step: `1`
- Lane-flip interval: `50` ticks
- Level 17 raw Pulsar flip rate: `0x28`
- Level 17 raw pulse beat: `0x04`
- Medium Pulsar firing: disabled
- Maximum active Pulsars: `3`
- Wave supply: `25`

This baseline is DEVELOPMENT-ONLY and is not claimed as arcade-fidelity acceptance.

## Completion and Terminal Behavior

The existing ledger completion check remains responsible for unresolved originals,
reserve identities, Eggs, active actors, and re-entry obligations. The
diagnostic sets normal tube exit behavior and terminal behavior after successful
exit. `NaturalProgressionEnabled` is false for direct Level 200 startup, and
the complete/exit path sets the diagnostic terminal state instead of creating
Level 201 or looping to Level 99.

Restart from the diagnostic LevelComplete state reinitializes Level 200 with a
fresh 25-Pulsar ledger.

## Production Isolation

The implementation does not modify the Level 1-99 production chain, Level 99
terminal behavior, campaign progression, 81-96 gameplay pools, or unsupported
Level 100+ startup validation. Level 200 is excluded from `GetProductionLevel`.
Only explicit `--start-level 200` resolves it.

## Changed Files

- `src/Tempest.Game/Levels/LevelConfiguration.cs`
- `src/Tempest.Game/Levels/LevelProgression.cs`
- `src/Tempest.Game/Levels/Level.cs`
- `src/Tempest.Game/Levels/Level3WaveLedger.cs`
- `src/Tempest.Game/Debug/DebugController.cs`
- `src/Tempest.Game/TempestGame.cs`
- `src/Tempest.Game/Rendering/AtariHudVector.cs`
- `src/Tempest.Game/Rendering/VectorRenderer.cs`
- `tests/Tempest.Game.Tests/Level200PulsarDiagnosticTests.cs`
- `AI-Logs/Prompts/2026-12-08-level200-pulsar-diagnostic-implementation-prompt.md`
- `AI-Logs/Reports/2026-12-08-level200-pulsar-diagnostic-implementation-report.md`

## Validation

- PASS: 79 focused Level 200, Level 17, Level 81-99, and startup tests.
- PASS: 2,610 full test-project tests.
- PASS: Release build for `Tempest.Game.csproj`, 0 warnings and 0 errors.
- PASS: `git diff --check`.
- PASS: real startup/admission smoke test observed Pulsar hatching through the
  production Egg and actor lifecycle and enforced the observed maximum of 3.
- PASS: full-suite campaign/profile recording coverage already present in the
  test project completed without failures.

## Manual Acceptance

Manual observation status: PENDING.

Neal's task-appropriate commands:

```text
dotnet run --project src\Tempest.Game -- --start-level 200
dotnet run --project src\Tempest.Game -- --start-level 200 --invincible
```

Do not accept Pulsar fidelity yet. The invincible command is for observing the
Level 200 environment and identifying current Pulsar defects.

## Final Git State

- No staging, commit, or push was performed.
- Pre-existing unrelated worktree and protected/untracked material was preserved.
- Final worktree contains the implementation and test files plus the two required
  AI-Logs records.

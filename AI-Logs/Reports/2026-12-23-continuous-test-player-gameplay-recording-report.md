# Continuous Visible Test Player Gameplay Recording Implementation Report

## Executive Summary

Implementation candidate completed. The visible adaptive Test Player now
continues through the existing production Level 99 repeat until normal Game
Over or user quit. Headless campaigns retain their explicit Level 99 and tick
boundaries. `--record-gameplay <file>` can accompany
`--visible-test-player` and records the controller's production-gated inputs
through the existing recording format.

**MANUAL ACCEPTANCE: PENDING for continuous visible gameplay and recording integration.**

The accepted Levels 1-99 adaptive controller strategy is unchanged.

## Starting State and Authority

- Branch/upstream: `master` / `origin/master`.
- Starting HEAD: `0c3ae7d1d18c26d3ed1b831c0e324fbf70b92ade`.
- The worktree was materially dirty before this milestone. Existing tracked and
  untracked work was preserved.
- Current accepted controller scope is Levels 1-99, with the adaptive strategy
  frozen for this task.
- Recent implementation authority included the Levels 65-99 and rim-Flipper
  safety reports from 2026-12-22 and 2026-12-23.
- Completion token:
  `TEMPEST-END-CONTINUOUS-TEST-PLAYER-GAMEPLAY-RECORDING`.

## Scope and Design

- Visible `VisibleAdaptivePlayerController` instances are continuous by
  default. They do not pass a terminal level into `TempestGame`, so completing
  Level 99 uses the existing production repeat behavior.
- `boundedCampaign: true` is retained as an explicit headless/test-only mode.
  The headless campaign runner selects it, preserving Level 99 completion,
  per-level tick limits, total tick limits, and wall-clock timeout handling.
- The controller exposes a single recording-compatible startup configuration:
  requested production level, 20 lives, rim speed 1.0, and the Test Player seed.
- `Step(PlayerInputRecorder?)` captures the already-gated `PlayerInput` and
  restart flag after the same `RunOneStep` call used without recording.
  Mismatched recording startup metadata is rejected before simulation advances.
- The visible program passes the recorder only in record mode. Production
  gameplay, adaptive decisions, RNG consumption, and input order are unchanged.
- Visible Game Over exits the controlled session after the final frame; normal
  quit already exits the main loop. Both paths reach the existing recording
  finalization and `GameplayRecordingFile.SaveNew` path.

## Changed Files

- `src/Tempest.Game/Debug/VisibleAdaptivePlayerController.cs`
- `src/Tempest.Game/Debug/HeadlessAdaptiveCampaignRunner.cs`
- `src/Tempest.Game/Debug/DebugController.cs`
- `src/Tempest.Game/Program.cs`
- `tests/Tempest.Game.Tests/VisibleAdaptivePlayerTests.cs`
- `README.md`
- This prompt/report pair under `AI-Logs/Prompts/` and `AI-Logs/Reports/`.

No adaptive targeting, movement, defense, Super Zapper policy, production
gameplay, level configuration, RNG, collision, enemy, ROM, or MAME source was
changed.

## Focused Validation

Focused CLI, visible integration, and recording/playback tests:

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Release `
  --filter "FullyQualifiedName~VisibleAdaptivePlayerTests|FullyQualifiedName~DebugControllerTests|FullyQualifiedName~GameplayRecordingTests" `
  --logger "console;verbosity=minimal" --blame-hang-timeout 3m
```

**PASS — 320 passed, 0 failed.**

Coverage includes:

- continuous Level 99 production repeat;
- explicit bounded Level 99 test mode;
- direct-level, speed, and seed handling;
- `--visible-test-player` plus `--record-gameplay <file>`;
- matching 20-life startup metadata and deterministic seed;
- actual controller movement/fire capture;
- recording/playback input round trip;
- identical controller decisions and relevant deterministic outcomes with and
  without recording.

Bounded runner verification:

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Release --no-restore `
  --filter "FullyQualifiedName~HeadlessRunnerReportsAnExplicitWallClockTimeout|FullyQualifiedName~FullCampaignSeed4225RunsTwiceWithMatchingDeathTelemetry" `
  --logger "console;verbosity=minimal" --blame-hang-timeout 2m
```

**PASS — 2 passed, 0 failed.**

A broader `HeadlessPlayerMilestone5Tests` plus death-telemetry run produced
45 passes and one unrelated failure in
`CorrectedPilotCsvArtifactsPreserveSavedRowsAndStableSchemas` (expected saved
row count 11203, current artifact 11166). That artifact assertion was outside
this milestone and the existing dirty CSV/report state was left unchanged.
The required bounded-run tests above were rerun independently and passed.

## Build and Diff Verification

Fresh non-incremental Release build:

```powershell
dotnet build TempestCSharp.slnx --configuration Release --no-incremental
```

**PASS — 0 warnings, 0 errors.**

`git diff --check`: **PASS.** Only pre-existing line-ending warnings for dirty
documentation files were emitted.

## Recording and Playback Compatibility

- Recording remains format version 2.
- Recording startup retains the visible Test Player's exact level, 20 lives,
  rim speed, and seed.
- Executed movement, Fire, Super Zapper, and restart fields are captured through
  the existing `PlayerInputFrame` schema.
- Loaded playback accepts and reproduces the tested bounded adaptive sequence.
- No Test Player-specific playback behavior or metadata schema was introduced.
- Recording still uses the existing configured duration/size/file handling and
  therefore has no new long-session management layer.

## Manual Acceptance Commands

The repository's existing recording option requires an explicit file path, so
the requested recording examples are corrected accordingly.

```powershell
dotnet run --project src\Tempest.Game -- --visible-test-player

dotnet run --project src\Tempest.Game -- `
  --visible-test-player `
  --record-gameplay Temp\GameplayRecordings\adaptive-continuous.json

dotnet run --project src\Tempest.Game -- `
  --visible-test-player --level 65 --test-player-seed 4225 `
  --record-gameplay Temp\GameplayRecordings\adaptive-level65.json

dotnet run --project src\Tempest.Game -- `
  --visible-test-player --level 65 --speed 0.5 `
  --record-gameplay Temp\GameplayRecordings\adaptive-level65-slow.json
```

Playback:

```powershell
dotnet run --project src\Tempest.Game -- `
  --playback-file Temp\GameplayRecordings\adaptive-level65.json
```

Copilot did not launch the interactive game.

## Remaining Limitations and Git Disposition

- Manual continuous visible gameplay and file lifecycle acceptance remain
  pending.
- No staging, commit, or push was performed.
- No files were reset, cleaned, stashed, deleted, or overwritten.
- Substantial unrelated tracked and untracked work remains preserved.

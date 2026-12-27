# Gameplay Speed and Paused Single-Step Implementation Report

## Executive summary

Implemented the authorized observation-control milestone without changing fixed
simulation ticks, gameplay rules, adaptive decisions, enemy behavior, recording
formats, or production levels. Interactive speed is now held as an exact decimal
percentage, Up/Down Arrow adjusts it by one percentage point, the existing
far-left diagnostics show `Speed: N%`, and F9-paused normal/adaptive live play
advances exactly one ordinary simulation tick per Right Arrow press.

Manual acceptance remains pending.

## Starting state

- Branch: `master`
- Upstream: `origin/master`
- HEAD: `6d7bb64c77f9ecdeb2821188f84752bd6b1237eb`
- HEAD subject: `Close out accepted headless testing and level reconstruction improvements`
- Tracked worktree and index were clean at start.
- Pre-existing untracked `.cursor/`, AI-Logs, `TEMP`-adjacent project artifacts,
  and `tests/Tempest.Game.Tests/TestResults/` were preserved and ignored.
- No protected screenshots, recordings, videos, or `TEMP/myNotes.md` were
  inspected or modified.

## Existing functionality reused

- `InteractiveSpeedOptions` command-line initialization and accepted Raylib FPS
  pacing limits.
- `VisiblePlaybackController` and `GameplayPlaybackSession` pause, forward,
  reverse, grouped, reconstruction, completion, and live-handoff behavior.
- `VisibleAdaptivePlayerController.Step` for the normal adaptive policy decision
  and production update.
- Existing `TempestGame.RunOneStep`, normal `InputSystem.ReadPlayer`, attract
  player flow, rendering loop, and far-left vector diagnostic renderer.

## Implementation changes

- Added shared `InteractiveSpeedController` state. Its decimal percentage avoids
  floating-point accumulation; runtime controls clamp to the existing 25%–400%
  range and update Raylib target FPS without changing simulation semantics.
- Added global Up/Down speed input before mode-specific dispatch, so normal live
  play, visible adaptive Test Player, and playback share the same runtime path.
- Added `Speed: N%` to the existing diagnostic area and placed it below any
  wave/test-status lines to avoid overlap.
- Added paused live Right Arrow handling. The pause remains latched, and only
  one existing simulation call runs for each press.
- The paused normal-game input path suppresses only Right Arrow movement from the
  resulting `PlayerInput`; other ordinary input remains available.
- The visible adaptive paused step calls `VisibleAdaptivePlayerController.Step`
  directly, preserving the normal policy and recording behavior.
- Attract-managed ordinary player gameplay supports the same one-tick paused
  step through its existing `AdvancePlayerGame` path.
- Recorded playback remains on its existing controller and retains Right,
  Shift+Right, Left, Shift+Left, final-boundary, and reconstruction semantics.
- README now documents Up/Down speed adjustment, speed display, F9 live pause,
  paused Right single-step, and unchanged playback controls.

## Changed tracked paths

- `README.md`
- `src/Tempest.Game/AttractMode/AttractFlowCoordinator.cs`
- `src/Tempest.Game/Debug/InteractiveSpeedOptions.cs`
- `src/Tempest.Game/Program.cs`
- `src/Tempest.Game/Rendering/VectorRenderer.cs`
- `src/Tempest.Game/Systems/InputSystem.cs`
- `tests/Tempest.Game.Tests/AtariHudVectorTests.cs`
- `tests/Tempest.Game.Tests/AttractModeTests.cs`
- `tests/Tempest.Game.Tests/InputSystemTests.cs`
- `tests/Tempest.Game.Tests/InteractiveSpeedOptionsTests.cs`
- `tests/Tempest.Game.Tests/VisibleAdaptivePlayerTests.cs`

Required AI-Log paths:

- `AI-Logs/Prompts/2026-12-26-gameplay-speed-paused-single-step-prompt.md`
- `AI-Logs/Reports/2026-12-26-gameplay-speed-paused-single-step-report.md`

## Automated validation

Final primary focused control selection:

- Command: filtered `dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Release`
  covering speed options/controller, input controls, diagnostics, paused normal
  and adaptive stepping, and recorded forward/reverse navigation.
- Result: **PASS**
- Passed: 88
- Failed: 0
- Skipped: 0
- Duration: 226 ms

Surrounding pause/playback/reconstruction selection:

- Covered playback sessions, recording playback/speed invariants, paused live and
  playback captures, attract pause, and bounded adaptive reconstruction tests.
- Result: **PASS**
- Passed: 30
- Failed: 0
- Skipped: 0
- Duration: 7 s

Fresh Release build:

- Command: `dotnet build TempestCSharp.slnx --configuration Release --no-incremental --nologo`
- Result: **PASS**
- Warnings: 0
- Errors: 0
- Elapsed: 2.83 s

`git diff --check`: **PASS**.

## Reverse stepping

Live reverse stepping is **deferred**. Existing infrastructure supports reverse
only through recorded-input reconstruction; no live snapshot history is present.
Adding it would require a new snapshot/recording architecture outside this
milestone.

## Manual acceptance

Status: **PENDING NEAL MANUAL ACCEPTANCE**.

Normal gameplay at half speed:

```powershell
dotnet run --project src\Tempest.Game -- --speed 0.5
```

Visible adaptive Test Player at normal speed:

```powershell
dotnet run --project src\Tempest.Game -- --visible-test-player --speed 1
```

Existing recorded-file playback:

```powershell
dotnet run --project src\Tempest.Game -- --playback-file Temp\GameplayRecordings\<recording>.json
```

Checklist:

1. Confirm the initial `Speed: 50%` or `Speed: 100%` diagnostic.
2. Press Up and Down and confirm exact 1% changes.
3. Pause normal gameplay with F9, press Right Arrow, and confirm one tick while
   remaining paused.
4. Repeat with the visible adaptive Test Player.
5. With playback paused by Space, confirm Right/Left and Shift+Left still work.

## Git disposition

No files were staged, committed, or pushed. Index and tracked worktree changes
remain as candidate implementation work for manual acceptance. Durable behavior
documentation and development-note closeout updates remain deferred.

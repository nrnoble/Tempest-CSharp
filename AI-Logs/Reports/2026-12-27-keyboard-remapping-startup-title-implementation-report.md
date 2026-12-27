# Keyboard Remapping and Startup Title Implementation Report

## Executive summary

**Implementation candidate: PASS**

Implemented the bounded keyboard remapping and title-first normal startup milestone. Normal interactive attract launches now begin in the existing title-animation phase, retain its existing timing and 180-tick completed-frame hold, and then enter the initial attract demonstration. Pressing `1` interrupts the title and uses the existing start/starting-level-selection path.

Manual acceptance remains **PENDING**.

## Starting state and scope

- Branch: `master`
- Starting HEAD: `e4e1b1454cbd10377902e243abb284c44de6cf4c`
- Upstream: `origin/master`
- The task started with a tracked modification in `tests/Tempest.Game.Tests/AttractModeTests.cs` and unrelated untracked files. That tracked diff was preserved exactly and was not incorporated into this milestone's edits.
- No staging, commit, or push was performed.
- No protected screenshots, recordings, videos, ROMs, or private scratchpads were inspected or modified.

## Design and implementation

### Keyboard controls

- `1` now maps to the existing attract-mode start command.
- F5 now maps to existing live pause/resume behavior.
- F6 now maps to the existing Tempest-owned live screenshot behavior.
- F9 and F10 are no longer polled for pause/screenshot.
- F3/F4 behavior and R/P end-of-game replay/restart behavior remain unchanged.
- The starting-level selection, player-game factory, score/lives initialization, and gameplay entry paths were not redesigned.

### Startup title approach

Selected approach: initialize the existing `AttractFlowCoordinator` directly in its existing title phase for normal interactive startup.

Rationale:

- Reuses the existing title renderer, animation timing, completed-title hold, and attract transitions.
- Avoids a duplicate startup-animation implementation.
- Keeps the already-created initial attract demonstration dormant until the title finishes, so simulation/RNG state is not advanced by the presentation.
- After the title, the coordinator transitions to the same initial demonstration through the existing black transition.

Normal interactive arguments request title-first startup. Explicit `--level`, playback, headless modes, and development modes retain existing startup behavior.

## Changed paths

Task-owned tracked changes:

- `src/Tempest.Game/Systems/InputSystem.cs`
- `src/Tempest.Game/AttractMode/ApplicationFlowPhase.cs`
- `src/Tempest.Game/AttractMode/AttractFlowCoordinator.cs`
- `src/Tempest.Game/Program.cs`
- `tests/Tempest.Game.Tests/InputSystemTests.cs`
- `tests/Tempest.Game.Tests/PlaybackScreenshotCaptureTests.cs`
- `README.md`

Task-owned new files:

- `tests/Tempest.Game.Tests/StartupTitleFlowTests.cs`
- `AI-Logs/Prompts/2026-12-27-keyboard-remapping-startup-title-implementation-prompt.md`
- `AI-Logs/Reports/2026-12-27-keyboard-remapping-startup-title-implementation-report.md`

## Automated validation

### Focused controls and startup regressions

Command:

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Release --filter "FullyQualifiedName~StartupTitleFlowTests|FullyQualifiedName~InputSystemTests|FullyQualifiedName~PlaybackScreenshotCaptureTests|FullyQualifiedName~AttractModeTests|FullyQualifiedName~StartingLevelSelectionTests|FullyQualifiedName~VisibleWindowControllerTests|FullyQualifiedName~MouseCaptureControllerTests" --verbosity minimal
```

Result: **PASS** — 177 passed, 0 failed, 0 skipped.

This run includes the pre-existing `AttractModeTests.cs` worktree correction without modifying it.

### Direct-level and title-renderer regressions

Command:

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Release --no-build --filter "FullyQualifiedName~DirectLevelStartupTests|FullyQualifiedName~AttractTitleVectorRendererTests" --verbosity minimal
```

Result: **PASS** — 130 passed, 0 failed, 0 skipped.

### Fresh Release build

Command:

```powershell
dotnet build TempestCSharp.slnx --configuration Release --no-incremental --verbosity minimal
```

Result: **PASS** — 0 warnings, 0 errors.

### Diff validation

`git diff --check` completed with **PASS** and no whitespace errors.

## Limitations and unresolved items

- Automated validation covers state transitions and key mapping, not Raylib physical-key hardware delivery or perceptual title timing.
- Manual startup, presentation, and control acceptance is required.
- No durable behavior-spec/development-note acceptance updates were made.

## Manual acceptance

Launch from the repository root:

```powershell
dotnet run --project src\Tempest.Game --configuration Release
```

Verify:

1. Normal startup plays the existing title animation.
2. The completed title holds naturally, then attract gameplay begins.
3. `1` immediately starts the existing level-selection sequence from the title.
4. Starting-level selection behaves unchanged.
5. F5 pauses/resumes.
6. F6 captures a screenshot.
7. F3 fullscreen and F4 mouse release/recapture remain accepted.
8. Normal gameplay remains unchanged.

Manual acceptance status: **PENDING**.

# F3 Fullscreen and F4 Mouse Capture Implementation Report

## Executive summary

- **CANDIDATE IMPLEMENTED**: F3 uses Raylib borderless windowed mode with
  application-owned window geometry restoration.
- **CANDIDATE IMPLEMENTED**: F4 releases the mouse cursor once and recaptures
  automatically on the next focus regain.
- Visible presentation now derives from one responsive host layout while the
  accepted 1600x1280 layout and hidden MP4 exporter remain fixed.
- Focused automated validation and the fresh Release build passed.
- The bounded full-suite run was **TIMEOUT/PARTIAL** after reporting unrelated
  existing bonus/exit assertion failures; it did not complete.
- Manual visual acceptance remains **PENDING**. No interactive game was launched.

## Starting state and authority

- Task class: candidate implementation.
- Branch: `master...origin/master`.
- HEAD: `8c3d25b2273d3c15ad8df4835a4765a6c8d3811b`.
- Authority: accepted feasibility report
  `2026-12-27-fullscreen-mouse-capture-feasibility-investigation-report.md`.
- Completion token: exactly one valid standalone
  `TEMPEST-END-FULLSCREEN-MOUSE-CAPTURE-IMPLEMENTATION`.
- Pre-existing tracked modification preserved:
  `tests/Tempest.Game.Tests/AttractModeTests.cs`.
- Pre-existing untracked material was preserved, including `.cursor/`, AI-Logs,
  `TEMP/`, `UserData/`, and test-result material.
- No stage, commit, or push occurred.

## Implementation

### Responsive visible layout

- Added `VisibleHostLayout`, which uniformly fits the 3:4 portrait and 4:3
  legacy canvases into the active host dimensions.
- The layout derives integer-aligned viewport/scissor coordinates, portrait and
  playfield cameras, HUD camera, and legacy camera from the same fit.
- The 1600x1280 result exactly retains:
  - 960x1280 portrait viewport;
  - left 320/top 0;
  - output scale 1.6;
  - existing playfield/HUD/legacy camera values.
- Representative 1920x1080 uses an 810x1080 portrait viewport at left 555.
- Gameplay, visible diagnostics, gameplay HUD, attract HUD/title, leaderboard,
  starting-level menu, and playback overlays consume the active visible layout.
- The hidden video exporter continues to use the fixed
  `DisplayConfiguration` values and was not changed.
- Screenshots continue to capture the complete active framebuffer, including
  fullscreen margins.

### F3 window behavior

- `VisibleWindowController` tracks a rising-edge F3 request.
- Before entering borderless fullscreen it saves width, height, position, and
  monitor index.
- Entry calls `Raylib.ToggleBorderlessWindowed()`.
- Exit toggles back and explicitly calls `SetWindowSize` and
  `SetWindowPosition` with the saved geometry.
- Up to three bounded restoration attempts are allowed for a frame-boundary
  transition.
- Active layout refreshes from actual Raylib screen dimensions each frame when
  they change.

### F4 and focus behavior

- `MouseCaptureController` models captured and released states.
- F4 calls `EnableCursor`/`ShowCursor` only once for a release request.
- Repeated F4 presses are inert.
- Focus loss leaves the cursor released.
- The first focused transition calls `DisableCursor`/`HideCursor`.
- Input state is updated at the acquisition boundary:
  - unfocused gameplay receives neutral live input without pausing simulation;
  - released capture produces zero mouse movement;
  - pending deltas are consumed at transitions;
  - the first post-recapture delta is suppressed;
  - held-key repeaters and menu/player press state require release before use.
- Playback, adaptive strategy, fixed-step timing, recording format, and normal
  sensitivity are unchanged.

## Changed paths

### Production

- `README.md`
- `src/Tempest.Game/Program.cs`
- `src/Tempest.Game/Rendering/VisibleHostLayout.cs`
- `src/Tempest.Game/Rendering/DisplayConfiguration.cs`
- `src/Tempest.Game/Rendering/VectorRenderer.cs`
- `src/Tempest.Game/Rendering/LeaderboardVectorRenderer.cs`
- `src/Tempest.Game/Systems/VisibleWindowController.cs`
- `src/Tempest.Game/Systems/InputSystem.cs`
- `src/Tempest.Game/AttractMode/AttractPresentation.cs`
- `src/Tempest.Game/AttractMode/AttractTitleVectorRenderer.cs`
- `src/Tempest.Game/AttractMode/StartingLevelSelectionVectorRenderer.cs`

### Tests and records

- `tests/Tempest.Game.Tests/FullscreenMouseCaptureTests.cs`
- This prompt/report pair.

The pre-existing `AttractModeTests.cs` modification remains unedited by this
candidate.

## Validation

### Focused responsive/input suite

Command:

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --nologo --no-restore --filter FullyQualifiedName~FullscreenMouseCaptureTests --verbosity minimal
```

Result: **PASS** — 18 passed, 0 failed.

### Focused presentation/input/playback/export regressions

The bounded combined filter covered display configuration, input, attract
title/HUD, leaderboard, starting-level, visible playback, playback session, and
video export tests.

Result: **PASS** — 248 passed, 0 failed for the command executed after the
initial 15-test candidate; the final geometry additions were then rerun in the
18-test command above.

### Focused flow/playback regressions

The bounded second filter covered attract flow, gameplay/headless playback,
playback screenshots, pause, and speed-related tests.

Result: **PASS** — 225 passed, 0 failed.

### Final held-input/menu revalidation

After extending the same release gate to leaderboard and starting-level held
controls, the bounded fullscreen/input/attract/leaderboard/selection filter was
rerun.

Result: **PASS** — 174 passed, 0 failed.

### Full test project

A single full-project run was started with a 600-second wait. After more than
ten minutes it had reported these failures and had not completed:

- `BonusLivesComposesWithExistingStartupAndRecordingOptions`:
  unknown gameplay file option `--ScoreSize`.
- Two Level 4 Spike-exit expectation mismatches.
- Four simulation exit timing/geometry expectation mismatches.

The run was stopped and is **TIMEOUT/PARTIAL**, not a pass. The failing tests
exercise unrelated existing option parsing and gameplay exit values, not the
new window/layout/capture paths. They were not modified.

### Release build

Command:

```powershell
dotnet build TempestCSharp.slnx --configuration Release --no-incremental --nologo --no-restore
```

Result: **PASS** — 0 warnings, 0 errors.

### Diff integrity

`git diff --check`: **PASS**.

## Known limitations

- Exact multi-monitor target selection, HiDPI scaling, and OS decoration restore
  were not exercised in an interactive runtime.
- Raylib/GLFW transition timing is handled by the bounded restoration mechanism
  but requires Neal's desktop runtime verification.
- The full test project did not complete and reported unrelated failures.

## Manual acceptance

Manual acceptance: **PENDING**.

Exact normal launch:

```powershell
dotnet run --project src\Tempest.Game
```

Neal should verify:

1. F3 scales the entire portrait presentation to available monitor height
   without clipping/stretching.
2. F3 restores the exact 1600x1280 window position and appearance.
3. F4 releases the visible cursor, allows selecting another application,
   recaptures after focus return, and causes no unexpected Blaster movement.

## Disposition

- Candidate implementation is mechanically validated.
- No visual behavior claim is made from automated geometry alone.
- No durable behavior-specification/development-note closeout update is due.
- No stage, commit, or push performed.
- Next step: Neal's manual acceptance run above.

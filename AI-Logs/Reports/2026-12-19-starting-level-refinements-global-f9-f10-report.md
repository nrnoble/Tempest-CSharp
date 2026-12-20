# Starting-Level Refinements and Global F9/F10 Report

## Executive summary

Status: **PASS - manual acceptance PENDING**

Implemented the four authorized corrections without altering the starting-level
catalog, score/bonus lifecycle, gameplay systems, or existing screenshot
subsystem. No staging, commit, push, MAME access, or interactive-game launch was
performed.

## Starting state

- Branch: `master`
- HEAD at start: `3f2ba8f2121339bc0fd12c3ddf0f234a35e8e4e0`
- Tracking: `master...origin/master`
- The repository already contained substantial tracked and untracked work,
  including the accepted starting-level implementation and overlapping attract,
  input, program, and test edits. Those files were integrated without reverting
  unrelated changes.

## Files changed for this correction

- `src/Tempest.Game/AttractMode/StartingLevelSelection.cs`
- `src/Tempest.Game/AttractMode/StartingLevelSelectionVectorRenderer.cs`
- `src/Tempest.Game/AttractMode/AttractFlowCoordinator.cs`
- `src/Tempest.Game/Program.cs`
- `tests/Tempest.Game.Tests/StartingLevelSelectionTests.cs`
- `tests/Tempest.Game.Tests/AttractModeTests.cs`
- Paired files under `AI-Logs/Prompts/` and `AI-Logs/Reports/`

## Four-column layout

- Reduced the visible window from five choices to four.
- Retained the existing choice, tube, text, and highlight dimensions.
- Recentered the four columns at portrait-space centers 90, 230, 370, and 510.
- Preserved clamped selection and one-choice scrolling.
- Verified that the final window is Levels 63, 65, 73, and 81 and all rendered
  choice elements remain in the 600-unit portrait viewport.

## Bonus formatting

- Replaced grouped number formatting with invariant uninterrupted decimal
  formatting.
- Covered all 28 catalog bonuses and asserted absence of spaces and commas.
- Numeric catalog values and bonus-award logic remain unchanged.

## Countdown disablement

- Added `CountdownEnabledByDefault = false`.
- The production session retains the existing ten-second fixed-update logic but
  does not decrement or time out while disabled.
- Countdown rendering is omitted while disabled.
- Explicit enabled construction remains supported and covered by tests.
- Global pause freezes the enabled countdown without catch-up.

## Global F9 integration

- `AttractFlowCoordinator` now owns the application-level pause state.
- F9 freezes black transitions, attract demonstrations, attract leaderboard,
  title animation, final white-title hold, starting selection, player gameplay,
  Game Over presentation/animation, and post-game leaderboard.
- Paused updates reject Start, Restart, player, leaderboard, selection, and
  transition inputs.
- The application continues drawing the frozen presentation.
- Mouse deltas and confirmation edges are discarded/reset; player Fire remains
  suppressed until released.
- The direct non-attract live pause mechanism remains unchanged.

## Global F10 integration

- F9/F10 controls are read at the attract application's global frame boundary.
- F10 requests are propagated through every coordinator phase and rendered
  through the existing post-render callback points.
- Capture remains available while paused and does not update simulation or
  presentation state.
- Existing screenshot destination, naming, format, and unique-file policy remain
  unchanged.

## Automated validation

### Focused correction suite

Command:

`dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --no-restore --filter "FullyQualifiedName~StartingLevelSelectionTests|FullyQualifiedName~AttractModeTests|FullyQualifiedName~InputSystemTests|FullyQualifiedName~PlaybackScreenshotCaptureTests" --blame-hang-timeout 2m -v minimal`

Result: **PASS** - 139 tests, 0 failed.

### Neighboring regressions

Command:

`dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --no-restore --filter "FullyQualifiedName~AttractTitleVectorRendererTests|FullyQualifiedName~GameOverVectorBurstSequenceTests|FullyQualifiedName~LeaderboardModelTests|FullyQualifiedName~LeaderboardRenderingTests|FullyQualifiedName~GameplayRecordingTests" --blame-hang-timeout 2m -v minimal`

Result: **PASS** - 107 tests, 0 failed.

### Release build

Command:

`dotnet build TempestCSharp.slnx -c Release --no-restore -t:Rebuild -v minimal`

Result: **PASS** - 0 warnings, 0 errors.

### Diff check

`git diff --check` completed successfully; the only output was an unrelated
existing line-ending warning for `Tempest Headless Test Player Design Plan.md`.

## Remaining issues

- No automated validation issues remain.
- The worktree still contains the pre-existing unrelated modifications and
  untracked files observed at task start.
- No files were staged, committed, or pushed.

## Manual acceptance

Status: **PENDING**

Launch command:

`dotnet run --project src\Tempest.Game`

Neal must verify: four complete choices, final-choice visibility, bonus
formatting, no countdown/timeout, Fire confirmation, global F9 pause/resume,
global F10 capture, and preservation of accepted gameplay.

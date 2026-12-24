# Test Player Starting Lives CLI Implementation Report

## Summary

The adaptive Test Player now defaults to 3 starting lives in visible and headless modes, while
the existing `--lives N` option overrides that default in either mode. The selected count reaches
gameplay initialization and v2 recording startup metadata; accepted recording/playback format and
adaptive behavior remain unchanged.

**MANUAL ACCEPTANCE: PENDING for the starting-lives configuration change.**

All previously accepted adaptive gameplay strategies remain manually accepted.

## Starting state and scope

- Branch: `master`
- Upstream: `origin/master`
- Starting HEAD: `0c3ae7d1d18c26d3ed1b831c0e324fbf70b92ade`
- The worktree already contained related and unrelated tracked/untracked work. It was preserved.
- This milestone did not stage, commit, push, reset, clean, stash, or create a worktree.
- The implementation did not alter accepted adaptive targeting/movement, enemy behavior,
  collision, production levels, bonus lives, RNG behavior, playback semantics, MAME, or ROM data.

## Implementation

Changed:

- `src/Tempest.Game/Debug/DebugController.cs`
  - Added one strict shared `--lives` parser.
  - Preserved the established positive-integer range and existing ordinary-game fallback.
  - Allowed validated `--lives` with visible Test Player mode.
- `src/Tempest.Game/Debug/VisibleAdaptivePlayerController.cs`
  - Changed the Test Player default from 20 to 3.
  - Added explicit selected-life construction while retaining normal damage.
- `src/Tempest.Game/Debug/HeadlessAdaptivePlayerCli.cs`
  - Removed the Test Player `--lives` conflict.
  - Propagated validated starting lives into the bounded headless runner.
- `src/Tempest.Game/Debug/HeadlessAdaptiveCampaignRunner.cs`
  - Propagated selected starting lives into the controller.
- `src/Tempest.Game/Program.cs`
  - Used the resolved visible Test Player life count for both gameplay startup and recording
    metadata.
  - Updated command help to describe the 3-life default and override.
- `tests/Tempest.Game.Tests/VisibleAdaptivePlayerTests.cs`
  - Added visible/headless CLI, initialization, invalid-input, and recording/playback coverage.
- `tests/Tempest.Game.Tests/AdaptiveDeathTelemetryTests.cs`
  - Made established 20-life bounded campaign/telemetry scenarios explicit.
- `README.md`
  - Updated Test Player defaults, override examples, and visible/headless behavior.
- This prompt/report pair under `AI-Logs/`.

Existing version-2 recordings retain their `StartingLives` field and load behavior. No new
recording field or format version was introduced.

## Validation

### Focused automated tests: PASS

Command:

`dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj -c Release` with a filter covering:

- Visible default and 3/5/20 overrides.
- Headless default and 3/5/20 parsing.
- Missing, duplicate, zero, negative, and invalid values.
- Visible recording metadata/playback for 3/5/20 lives.
- Existing v2 recording format/default tests.
- Ordinary human starting lives.
- Normal life loss, Game Over restart, and bonus-life behavior.
- The bounded headless runner timeout/initialization path.

Result: 67 passed, 0 failed, 0 skipped, 230 ms.

### Release build: PASS

Command:

`dotnet build TempestCSharp.slnx -c Release --no-incremental`

Result: final rebuild succeeded with 0 warnings and 0 errors in 2.57 seconds.

### CLI rejection probe: PASS

Invalid headless `--lives 0` produced:

`--lives requires a positive integer value.`

The process exited with code 2, matching the established invalid-command exit code.

### Diff validation: PASS

`git diff --check` completed successfully. It emitted only pre-existing line-ending notices for
three unrelated modified documentation files.

No full 99-level campaign or unrelated full solution test suite was run.

## Manual commands

Default three-life Test Player:

`dotnet run --project src\Tempest.Game -- --visible-test-player`

Twenty-life Test Player:

`dotnet run --project src\Tempest.Game -- --visible-test-player --lives 20`

Five-life Test Player:

`dotnet run --project src\Tempest.Game -- --visible-test-player --lives 5`

Five lives with gameplay recording:

`dotnet run --project src\Tempest.Game -- --visible-test-player --lives 5 --record-gameplay Temp\GameplayRecordings\adaptive-five-lives.json`

The interactive game was not launched.

## Limitations and remaining action

- Automated checks establish the selected startup values and recording contract.
- Manual acceptance of the visible starting-lives behavior remains pending for Neal.
- No commit, push, or Git closeout was performed.

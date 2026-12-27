# Independent Headless Runner Range and Graceful-Stop Report

## Executive summary

Implemented the independent headless runner improvements:

- Configurable campaign ranges through `--starting-level N` and
  `--ending-level N`, with default Levels 1-96.
- A nonblocking, idempotent Q stop request that applies only to the independent
  headless runner and finishes the active campaign before session termination.
- Extended campaign, session, and replay metadata for range, lives, and
  `GracefulStopRequested`.
- README operator guidance and focused automated coverage.

Adaptive strategy, production level definitions, ordinary gameplay, and the
accepted Option C reconstruction implementation were not changed.

## Starting state and authority

- Branch: `master`, tracking `origin/master`.
- HEAD: `3c90bd92999990469ae0d0cc3aed6de561cfa0c6`.
- Starting worktree contained active uncommitted milestone work, including
  Option C reconstruction and headless failure recording.
- The task was a candidate implementation with no commit/push authorization.
- Levels 1-99 remain accepted production levels; this task changes only the
  independent runner's routine default boundary to Level 96 as a
  `PROJECT DECISION`.
- Manual acceptance is pending.

## Implementation

### Graceful termination

Added `IHeadlessCampaignSessionStopRequest` and a console implementation used
only by `HeadlessCampaignSessionCli`. The implementation:

- Polls `Console.KeyAvailable` on the campaign thread.
- Never blocks on background input tasks.
- Disables polling after expected redirected/unavailable-console exceptions.
- Acknowledges the first Q request exactly once.
- Polls during simulation to notice Q, but passes no Q cancellation token to
  the active campaign.
- Persists the completed campaign before selecting
  `GracefulStopRequested`.
- Leaves Ctrl+C's cancellation token and `Interrupted` path separate.

### Level range

`HeadlessCampaignSessionOptions` now validates and carries an ending level.
The default is Level 1 through Level 96. The CLI supports:

- `--starting-level N`
- `--ending-level N`
- Existing `--level N` as a starting-level compatibility alias

The selected endpoint is passed to the bounded headless controller, maximum
tick budget, production terminal boundary, result records, summary records,
and failure replay metadata. Each seed constructs a fresh controller at the
selected starting level. Option C reconstruction is not invoked.

## Changed paths

- `src/Tempest.Game/Debug/HeadlessCampaignSessionStopRequest.cs`
- `src/Tempest.Game/Debug/HeadlessCampaignSessionRunner.cs`
- `src/Tempest.Game/Debug/HeadlessCampaignSessionCli.cs`
- `src/Tempest.Game/Debug/HeadlessCampaignSessionResultWriter.cs`
- `src/Tempest.Game/Debug/HeadlessAdaptiveCampaignRunner.cs`
- `src/Tempest.Game/Debug/VisibleAdaptivePlayerController.cs`
- `src/Tempest.Game/Program.cs`
- `tests/Tempest.Game.Tests/HeadlessCampaignSessionTests.cs`
- `tests/Tempest.Game.Tests/HeadlessCampaignFailureReplayTests.cs`
- `tests/Tempest.Game.Tests/VisibleAdaptivePlayerTests.cs`
- `README.md`

## Focused validation

The final focused compatibility command selected session, failure replay,
playback, Option C reconstruction, and bounded-headless tests:

- **PASS:** 90 tests passed, 0 failed, 0 skipped.
- Duration: 1m 32s.
- Configuration: Release.

Coverage includes:

- Q during a campaign, current campaign completion, no subsequent campaign,
  final persistence, graceful summary status, repeated Q, and unavailable
  console input.
- Existing Ctrl+C interruption semantics.
- Defaults 1-96, explicit 17-32, single-level ranges, explicit Level 99 end,
  invalid ranges, fresh seeds, selected endpoint, lives, and metadata.
- Failure replay recording, replay terminal metadata, playback compatibility,
  and Option C reconstruction.

An initial wider focused command produced:

- 92 passed and 2 failed.
- The two failures were
  `VisibleModeUsesExpectedProductionBoundariesAndNormalDamage` and
  `DirectLevelSixStartUsesNormalProductionBoundaries`.
- Both expect 20 visible-player lives, while the pre-existing current HEAD
  controller default is 3 and README/runner behavior already uses 3. This
  mismatch was not introduced by this task and was left unchanged. Direct
  adaptive strategy continuity is covered by the 90 passing compatibility
  tests, including recording/playback behavior and Option C reconstruction.

## Build and diff checks

- Fresh non-incremental Release build:
  `dotnet build TempestCSharp.slnx --configuration Release --no-restore --target:Rebuild`
  - **PASS**
  - 0 warnings
  - 0 errors
- `git diff --check`
  - **PASS**

## Git disposition

No files were staged, committed, or pushed. Unrelated tracked and untracked
work was preserved. The required prompt/report pair is present under AI-Logs.
No historical AI report was modified.

## Manual commands

Default range:

```powershell
dotnet run --project src\Tempest.Game\Tempest.Game.csproj --configuration Release --no-build -- --headless-campaign-runner --session-duration 1h --starting-seed 1235
```

Custom range:

```powershell
dotnet run --project src\Tempest.Game\Tempest.Game.csproj --configuration Release --no-build -- --headless-campaign-runner --starting-level 17 --ending-level 32 --session-duration 1h --starting-seed 1235 --lives 5
```

Press Q in the interactive PowerShell console. Neal should see an
acknowledgement, the active campaign finish, its JSONL campaign/death/failure
records persist, summary files finalize with `GracefulStopRequested`, and the
process exit without starting another seed. Ctrl+C remains a separate
interruption operation.

## Manual acceptance and limitations

Automated validation is complete for the scoped headless path. No interactive
game was launched. Manual long-duration/session acceptance remains pending with
Neal. Durable behavior-specification and development-note updates are deferred
until that acceptance.

The unrelated two-test visible default-life mismatch remains documented above
and is not changed by this milestone.

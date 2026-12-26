# Adaptive Test Player Attract-Mode Implementation Report

## Executive summary

Candidate implementation is complete. Attract mode now creates a fresh adaptive
Test Player demonstration, independently selects Level 1-16, advances ordinary
gameplay through the accepted next-level approach, preserves one destination
arrival frame, and then follows the existing black-screen and leaderboard
sequence. No commit, push, or interactive launch was performed.

## Starting state

- HEAD/baseline: `4c87651e7360ff4841dc453e25c8f130b0ebfdef`
- Branch/upstream: `master` / `origin/master`
- Tracked worktree and index were clean at start.
- Unrelated untracked AI logs, `.cursor/`, MAME plans, and test results were
  preserved.

## Implementation

- Replaced `AttractDemonstrationCatalog.cs` and its recording manifest/loader with
  [AdaptiveAttractDemonstration.cs](../../src/Tempest.Game/AttractMode/AdaptiveAttractDemonstration.cs).
- Added an attract-only factory whose cryptographic index and seed sources are
  independent of production gameplay RNG. Tests inject both sources.
- Reused `VisibleAdaptivePlayerController` and its existing
  `AdaptiveOffensivePlayerPolicy` unchanged.
- Kept normal gameplay configuration, three starting lives, natural progression,
  damage, deaths, Game Over, scoring, collision, and invincibility off.
- Kept the existing attract audio-session mute behavior and start/coin input
  routing unchanged.
- Changed `AttractFlowCoordinator` to request a newly constructed demonstration
  whenever a demonstration cycle begins.
- Removed attract-mode's output-copy dependency on the four recording JSON
  assets. The source files and shared recording/playback implementation remain
  unchanged and supported.
- Added a handoff guard: after the approach reaches the destination `Playing`
  state, one frame is rendered without advancing gameplay; the next attract
  update hands control to the existing black transition.
- A controller Game Over does not complete the demonstration, reset, recover, or
  enter the leaderboard.

## Files changed

- `src/Tempest.Game/AttractMode/AdaptiveAttractDemonstration.cs`
- `src/Tempest.Game/AttractMode/AttractDemonstrationCatalog.cs` (obsolete file
  removed)
- `src/Tempest.Game/AttractMode/AttractFlowCoordinator.cs`
- `src/Tempest.Game/Program.cs`
- `src/Tempest.Game/Tempest.Game.csproj`
- `tests/Tempest.Game.Tests/AttractModeTests.cs`
- `tests/Tempest.Game.Tests/AttractTitleVectorRendererTests.cs`
- `tests/Tempest.Game.Tests/BonusLifeTests.cs`

## Validation

Focused test command:

```text
dotnet test .\tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Debug --filter "FullyQualifiedName~AttractModeTests|FullyQualifiedName~AttractTitleVectorRendererTests|FullyQualifiedName~BonusLifeTests.PauseAndResumeDoNotRepeatAnAward|FullyQualifiedName~GameplayPlaybackSessionTests|FullyQualifiedName~GameplayInputTests.SeededExitMovementAndApproachReachTheSameProductionLevelTwo|FullyQualifiedName~ExitLaneControlTests.OrdinaryExitUsesNormalMovementThroughoutBothTravelPhasesAndReachesApproach" --blame-hang-timeout 3m --no-restore
```

Result: **PASS** — 134 passed, 0 failed, 0 skipped, about 5 seconds.

The focused set includes:

- All 16 starting levels, each with seed 4225 and a 12,000-simulation-tick
  development bound.
- Level completion, full exit/approach progression, destination arrival, and no
  controller update on the handoff frame.
- Independent repeated and all-16 level selection.
- Invalid random-source rejection.
- Fresh controller/policy/game instances, invincibility off, normal lives, and
  natural progression.
- Terminal Game Over without hidden recovery.
- Existing attract timings, black screen, leaderboard, title, pause, start
  interruption, and real-player separation.
- Ordinary playback-session tests and production exit/approach regression tests.

Release build:

```text
dotnet build .\TempestCSharp.slnx --configuration Release --no-restore --no-incremental
```

Result: **PASS** — 0 warnings, 0 errors.

`git diff --check`: **PASS**.

No broad solution test suite, 50-death stress test, MAME investigation, visual
calibration, or interactive game launch was performed.

## Manual acceptance

Status: **PENDING NEAL ACCEPTANCE**.

Launch normal attract mode with:

```powershell
dotnet run --project src\Tempest.Game
```

Manual evaluation remains responsible for random Level 1-16 selection, visible
adaptive aggression, normal gameplay/audio presentation, deaths, full transition
arrival, black screen, leaderboard, continued cycling, and coin/start behavior.

## Repository disposition

No staging, commit, or push occurred. The scoped tracked changes and new source
file remain in the worktree, together with the required prompt/report pair.
Pre-existing unrelated untracked material remains untouched. The candidate is
ready for manual acceptance and is not closed out.

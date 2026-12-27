# Option C: Deterministic Level-Entry Reconstruction

## Executive summary

Implemented the accepted same-instance Option C design. A visible adaptive
launch can now reconstruct a seeded bounded campaign without rendering, stop
at the first natural entry into the requested displayed level, retain the
original `TempestGame` and `AdaptiveOffensivePlayerPolicy`, attach visible
audio, and open the normal renderer paused at `LevelState.Approach`.

No game, controller, strategy, enemy, timing, level-configuration, recording,
or durable behavior-specification change was made. Manual acceptance remains
pending. No interactive game was launched. Nothing was staged, committed, or
pushed.

## Starting state and authority

- Baseline HEAD: `3c90bd92999990469ae0d0cc3aed6de561cfa0c6`
  (`Close out accepted independent headless campaign runner`).
- Branch/tracking: `master` / `origin/master`.
- The task started with accepted uncommitted Milestone 2 changes in the
  tracked worktree and unrelated untracked material. Those files were preserved
  and integrated where required.
- Authority: accepted Approach C architecture in
  `2026-12-26-level-state-restoration-investigation-report.md`.
- Accepted range: production Levels 1-99; Level 99 is terminal for bounded
  reconstruction testing. Ordinary visible direct play retains its existing
  Level 99 repeat behavior.
- Freshness: implementation uses current active source and the existing
  Milestone 2 worktree.

## Implementation design

### Reconstruction boundary

`VisibleAdaptiveLevelReconstructor.Run` advances one existing bounded
`VisibleAdaptivePlayerController` through the normal `Step` path. It returns
immediately when that same controller observes the requested displayed level.
That step includes the normal production transition and leaves:

- the newly initialized level in `LevelState.Approach`;
- `CurrentApproach` and transition state at entry;
- the inherited seeded RNG stream;
- score, lives, player position, Super Zapper, and global simulation state;
- the existing policy and its active/counter state;
- the original campaign start/terminal configuration.

The runner rejects a target at or before the original start, a target outside
Levels 1-99, an already-passed target, or a controller that stopped before the
target. It has the existing five-minute default wall-clock bound plus the
controller's fixed per-level and campaign tick bounds. Ctrl+C cancels after the
current reconstruction tick.

### Audio and visible handoff

Reconstruction uses `SilentAudioEvents`. At handoff,
`VisibleAdaptivePlayerController.SetAudioEvents` rebinds the existing game
through `TempestGame.SetAudioEvents`; the latter prepares current-level audio
parameters without replaying historical `Play` events. The normal renderer
then receives `controller.Game`.

Program reconstruction occurs before window/audio initialization. The visible
loop starts with `livePaused = true`, an initial global tick equal to the
controller's existing tick, and normal adaptive continuation after Space.

### Command line

Added:

```powershell
--visible-test-player --reproduce-level N --test-player-seed SEED
```

`--level` and `--lives` describe the original campaign start. A target must be
greater than that start and reachable through natural progression. Combining
reconstruction with `--record-gameplay` is rejected because a recording from
the visible boundary cannot omit the original controller prefix without
misrepresenting its startup metadata.

Visible adaptive default lives now consistently use the accepted
three-life Test Player default in visible recording startup and normal
runtime initialization.

## Files changed for this milestone

### Added

- `src/Tempest.Game/Debug/VisibleAdaptiveLevelReconstructor.cs`
- `tests/Tempest.Game.Tests/VisibleAdaptiveLevelReconstructionTests.cs`
- `AI-Logs/Prompts/2026-12-26-option-c-level-entry-reconstruction-prompt.md`
- `AI-Logs/Reports/2026-12-26-option-c-level-entry-reconstruction-report.md`

### Updated

- `src/Tempest.Game/Debug/DebugController.cs`
- `src/Tempest.Game/Debug/VisibleAdaptivePlayerController.cs`
- `src/Tempest.Game/Program.cs`
- `src/Tempest.Game/TempestGame.cs`
- `README.md`

Existing Milestone 2 tracked and untracked changes remain present and were not
rewritten or staged.

## Deterministic validation

### Entry and continuation comparison

The focused tests compare uninterrupted and reconstructed controllers for:

- early target: seed 4225, start Level 1, target Level 2;
- middle target: seed 12345, start Level 32, target Level 33;
- high/RNG-sensitive target: seed 8675309, start Level 98, target Level 99.
- full original-start high-level target: seed 1, start Level 1, target Level 83.

At entry they compare displayed/effective configuration, state, approach
progress, global tick, level-relative tick, score, lives, player lane,
lane position, depth, Super Zapper, active entity counts, remaining/reserve
ledgers, public policy counters/state, active maneuvers, and retained private
policy identity/life fields. The 98-to-99 case also exercises the production
Level 99 effective-configuration random selection.

After entry, each pair advances 600 fixed updates and compares every adaptive
input, restart input, state, transition, actor counts, score/lives, player
state, and controller/policy state after each tick.

Observed automated entry results:

| Seed | Original start | Target | Entry tick | Score | Lives | Reconstruction elapsed |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 4225 | 1 | 2 | 666 | 1725 | 3 | 0.098 s |
| 12345 | 32 | 33 | 1369 | 9637 | 3 | 0.409 s |
| 8675309 | 98 | 99 | 1496 | 17585 | 3 | 1.163 s |
| 1 | 1 | 83 | 119653 | 1027622 | 54 | 46.791 s |

All pairs reached the same exact boundary and remained identical through the
continuation interval.

The full Level 1-to-83 fixture advances an uninterrupted controller and the
new reconstruction path independently, compares the exact Level 83 entry, and
then verifies 120 identical adaptive continuation updates.

### Death and handoff checks

A deterministic production projectile fixture is applied identically after a
reconstructed Level 2 entry. Both uninterrupted and reconstructed games
produce the same `EnemyProjectile` player-death cause and `PlayerDying` state
on the same fixed update.

Audio handoff tests verify that the visible sink receives current
configuration preparation while zero historical `Play` events are emitted.
Cancellation and wall-clock timeout return explicit bounded outcomes without
advancing the controller.

The older `AI-Logs` seed-1 Level 72 death report was checked as a possible
natural fixture. On the current active source the campaign did not reproduce
that historical death before the bounded controller terminated, so it was
classified as a stale/or superseded oracle and was not retained as a test.

## Automated validation

### Focused reconstruction tests

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Release --no-build --no-restore --filter "FullyQualifiedName~VisibleAdaptiveLevelReconstructionTests" --verbosity minimal
```

Result: **PASS** — 13 passed, 0 failed, 0 skipped, including the separately
reported bounded full-campaign fixture.

### Focused reconstruction and frozen regressions

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Release --no-build --no-restore --filter "FullyQualifiedName~VisibleAdaptiveLevelReconstructionTests|FullyQualifiedName~HeadlessCampaignSessionTests|FullyQualifiedName~HeadlessCampaignFailureReplayTests|FullyQualifiedName~GameplayRecordingTests|FullyQualifiedName~HeadlessGameplayPlayback|FullyQualifiedName=Tempest.Game.Tests.VisibleAdaptivePlayerTests.VisibleModeCliIsBoundedAndRejectsPrivilegedOverrides|FullyQualifiedName=Tempest.Game.Tests.VisibleAdaptivePlayerTests.VisibleModeRecordingCapturesExecutedInputsWithoutChangingPlayback|FullyQualifiedName=Tempest.Game.Tests.VisibleAdaptivePlayerTests.VisibleRecordingAndPlaybackPreserveSelectedStartingLives|FullyQualifiedName=Tempest.Game.Tests.VisibleAdaptivePlayerTests.HeadlessModeUsesSelectedStartingLives" --verbosity minimal
```

Result: **PASS** — 134 passed, 0 failed, 0 skipped, 1 minute 43 seconds.

### Release build

```powershell
dotnet build TempestCSharp.slnx --configuration Release --no-restore --target Rebuild --verbosity minimal
```

Result: **PASS** — 0 warnings, 0 errors, 2.92 seconds.

### Diff

`git diff --check`: **PASS** before final report creation. No stage, commit,
or push was performed.

## Performance observations

- Focused one-level reconstructions completed in 0.098-1.163 seconds.
- A full bounded Level 1-to-83 reconstruction completed in 46.791 seconds at
  tick 119653, before a 120-update identical continuation comparison.
- The long Level 1-to-72 historical death probe was stopped after its active
  source run completed without the expected death; it is not used as a
  performance oracle.
- The implementation retains the accepted approximately one-minute high-level
  startup expectation and provides two-second progress reporting, a five-minute
  default wall-clock bound, existing tick bounds, and graceful cancellation.

## Manual acceptance handoff

Exact command for the requested example:

```powershell
dotnet run --project src\Tempest.Game --configuration Release --no-build -- --visible-test-player --reproduce-level 83 --test-player-seed 1235
```

For a non-default original campaign start:

```powershell
dotnet run --project src\Tempest.Game --configuration Release --no-build -- --visible-test-player --level 20 --lives 7 --reproduce-level 83 --test-player-seed 1235
```

The console reports the original seed/start/lives, target, progress, exact
entry tick, score, lives, elapsed time, and success. The window opens paused
on the target approach; press Space to continue adaptive play.

Manual checklist:

1. Confirm reconstruction reports the intended seed, original start/lives, and
   requested level.
2. Confirm the visible window opens paused at target-level approach rather than
   at Level 1 or the historical death frame.
3. Confirm no preceding-level audio is replayed.
4. Press Space and confirm the existing adaptive Test Player continues
   normally.
5. For a campaign with a current active-source known death, confirm the same
   tactical sequence and death occur.
6. Verify the console tick/score/lives entry values match the original
   headless campaign evidence.

Manual acceptance: **PENDING NEAL ACCEPTANCE**.

## Limitations and unresolved items

- Automated validation ran the full Level 1-to-83 headless reconstruction and
  continuation. It intentionally did not create an interactive window.
- Historical Level 72 seed-1 death evidence is not current-source reproducible
  and is unsuitable as an immutable natural-death fixture.
- Exactness is conditional on the same executable/source revision, startup
  level/lives, seed, and policy/configuration. Historical sessions from a
  changed source can diverge.
- Durable behavior/development-note updates are deferred until manual
  acceptance.

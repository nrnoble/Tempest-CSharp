# Milestone 2: Deterministic Failure Recording and Visible Reproduction

## Executive summary

Implemented an opt-in failure-replay path for the independent headless campaign
runner. `--record-campaign-failures` retains the exact adaptive inputs from the
campaign's original launch and saves an existing-format gameplay recording only
when the campaign contains a death, timeout, interruption, exception, or
otherwise meaningful terminal failure.

The result, death, and failure JSON records reference the same campaign replay.
The recording carries campaign/event metadata and restores the bounded campaign's
Level 99 terminal boundary. Normal visible playback consumes it through the
existing renderer, controls, audio path, and startup configuration while the
console and window title identify the seed and failure replay.

Manual acceptance remains pending. No interactive game was launched.

## Starting state

- Baseline commit: `3c90bd92999990469ae0d0cc3aed6de561cfa0c6`
- Branch/tracking: `master` / `origin/master`
- Tracked worktree: clean at task start
- Accepted production range: Levels 1-99; Level 99 terminal for bounded
  campaign testing.
- Unrelated pre-existing untracked material was preserved.
- No commit, stage, or push was performed.

## Recording and reproduction design

- `HeadlessAdaptiveCampaignRunner` optionally creates one `PlayerInputRecorder`
  from the original campaign startup.
- Adaptive input capture occurs before `TempestGame.RunOneStep`, preserving the
  failing input if simulation throws during that update.
- The full input prefix is retained in memory until the campaign outcome is
  known. The writer persists it only for investigation-worthy outcomes, so
  successful death-free campaigns create no replay artifact.
- One replay per failed/death-containing campaign supports multiple death
  events without duplicating its input history.
- Optional version-2 gameplay-recording metadata records:
  seed, original level/lives, terminal Level 99, result-file association,
  recording duration, event classification, event tick, replay boundary, and
  source revision.
- Playback restores the bounded terminal boundary in addition to the existing
  seed/startup/input state. This avoids direct higher-level startup and
  preserves inherited RNG, score, lives, controller consequences, and campaign
  state.
- Visible file playback uses the normal game, rendering, audio, and controls.
  Failure replays are identified in startup output and the window title.

## Files changed

### Production

- `src/Tempest.Game/Debug/GameplayFailureReplayMetadata.cs`
- `src/Tempest.Game/Debug/GameplayRecordingFile.cs`
- `src/Tempest.Game/Debug/GameplayPlaybackSession.cs`
- `src/Tempest.Game/Debug/HeadlessAdaptiveCampaignRunner.cs`
- `src/Tempest.Game/Debug/HeadlessCampaignSessionCli.cs`
- `src/Tempest.Game/Debug/HeadlessCampaignSessionResultWriter.cs`
- `src/Tempest.Game/Debug/HeadlessCampaignSessionRunner.cs`
- `src/Tempest.Game/Debug/HeadlessGameplayPlaybackRunner.cs`
- `src/Tempest.Game/Debug/VisibleAdaptivePlayerController.cs`
- `src/Tempest.Game/Program.cs`
- `src/Tempest.Game/TempestGame.cs`

### Tests and documentation

- `tests/Tempest.Game.Tests/HeadlessCampaignFailureReplayTests.cs`
- `tests/Tempest.Game.Tests/HeadlessCampaignSessionTests.cs`
- `README.md`
- `AI-Logs/Prompts/2026-12-26-milestone-2-deterministic-failure-reproduction-prompt.md`
- `AI-Logs/Reports/2026-12-26-milestone-2-deterministic-failure-reproduction-report.md`

## Focused test coverage

The new tests cover:

- reproducible death recording and replay;
- campaign/death/failure association through `recordingFile`;
- multiple deaths sharing one replay;
- timeout persistence and association;
- exceptional termination persistence and replay consumption;
- no replay output for successful death-free campaigns;
- deterministic adaptive-input replay of score, level, lives, lane, and
  position;
- preservation of adaptive controller behavior when recording is enabled.

## Validation

### Focused automated validation

Final bounded filter, after the implementation and rebuild:

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Release --no-build --no-restore --filter "FullyQualifiedName~HeadlessCampaign|FullyQualifiedName~GameplayRecording|FullyQualifiedName~HeadlessGameplayPlayback|FullyQualifiedName=Tempest.Game.Tests.VisibleAdaptivePlayerTests.VisibleModeRecordingCapturesExecutedInputsWithoutChangingPlayback|FullyQualifiedName=Tempest.Game.Tests.VisibleAdaptivePlayerTests.VisibleRecordingAndPlaybackPreserveSelectedStartingLives|FullyQualifiedName=Tempest.Game.Tests.VisibleAdaptivePlayerTests.HeadlessModeUsesSelectedStartingLives" --verbosity minimal
```

Result: **PASS** — 120 passed, 0 failed, 0 skipped, 1 second.

The individual recording/playback compatibility gate also passed 99/99, and
the targeted adaptive compatibility gate passed 7/7. The narrower campaign gate
passed 14/14.

An earlier combined filter including the entire long-running
`VisibleAdaptivePlayerTests` class was voluntarily stopped after six minutes
without output progress. It is **CANCELED**, not a pass. The relevant
recording/adaptive cases were then isolated and passed.

### Release build

```powershell
dotnet build TempestCSharp.slnx --configuration Release --no-restore --target Rebuild --verbosity minimal
```

Result: **PASS** — 0 warnings, 0 errors, 2.64 seconds.

### Runtime demonstration

Generated a bounded real campaign timeout:

```powershell
dotnet run --project src\Tempest.Game\Tempest.Game.csproj --configuration Release --no-build -- --headless-campaign-runner --session-duration 10s --starting-seed 1235 --seed-count 1 --campaign-timeout-seconds 1 --record-campaign-failures --output-directory <session-artifact-root>
```

Observed outcome: `WallClockTimeout`, 2,761 ticks, Level 4, score 8,303, 3 lives,
and no deaths. The command exited 1 as designed for a bounded failure.

The generated recording was then consumed by the runtime:

```powershell
dotnet run --project src\Tempest.Game\Tempest.Game.csproj --configuration Release --no-build -- --headless-playback <recording> --boundary 2761 --json
```

Result: **PASS**. Playback completed at boundary 2,761 and reproduced Level 4,
score 8,303, 3 lives, lane 13, player depth 400, and the same active entity
state from the campaign result.

Representative artifact:

`C:\Users\nrnob\.copilot\session-state\7c0bbd3f-d6d1-427f-b7e1-bce35f907799\files\m2-e2e\session-20261226-183301997-seed-1235\replays\campaign-seed-1235.json`

### Diff validation

`git diff --check`: **PASS**.

## Known limitations

- Failure replay is intentionally a full campaign prefix. Long failed campaigns
  can produce large JSON recordings and normal visible playback may require
  watching from the original start to a late event.
- A controller/snapshot exception before the failing tick's input is available
  can reproduce the state leading to the exception but not execute the omitted
  controller action in visible gameplay.
- Failure recording remains opt-in to preserve Milestone 1's normal unattended
  output behavior.

## Manual acceptance

Status: **PENDING NEAL ACCEPTANCE**.

Suggested checklist:

1. Run an unattended campaign with `--record-campaign-failures`.
2. Select one `recordingFile` from `campaigns.jsonl`, `deaths.jsonl`, or
   `failures.jsonl`.
3. Launch visible playback and confirm normal rendering/audio and the
   failure-replay title.
4. Use Space, Left, and Right to inspect the event neighborhood.
5. Confirm the visible event agrees with its result metadata.

No interactive launch, commit, or push was performed.

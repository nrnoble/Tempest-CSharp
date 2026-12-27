# Milestone 2: Failure-Playback Deserialization Correction

## Executive summary

Corrected the Milestone 2 visible failure replay loading defect. The supplied
recording now deserializes, initializes the normal visible playback path, and
reproduces its Level 4 terminal state headlessly without modifying the
recording. Manual visual acceptance remains pending.

## Starting state

- Baseline HEAD: `3c90bd92999990469ae0d0cc3aed6de561cfa0c6`
- Branch/tracking: `master` / `origin/master`
- The task started with the uncommitted Milestone 2 production/test work already
  present.
- Unrelated tracked modifications and untracked material were preserved.
- No stage, commit, or push was performed.

## Root cause

The supplied recording was produced when `FailureReplay.PrimaryEvent` was
included in JSON output, but the current
`GameplayFailureReplayMetadata` contract had no corresponding bindable member.
`GameplayRecordingFile` deliberately uses
`JsonUnmappedMemberHandling.Disallow`, so strict deserialization rejected the
serialized property before window initialization.

The artifact, metadata source, and build timestamps corroborate a contract
drift: the recording predates the final metadata source state, while the
rebuilt assembly used the memberless strict contract. A JSON value was
therefore serializable by the earlier contract but not mappable by the final
visible-playback contract.

## Correction

- Restored `PrimaryEvent` as a public `init`-capable property on
  `GameplayFailureReplayMetadata`.
- Derived it from the first event when loading older metadata that omitted the
  property, preserving compatibility while allowing explicit serialized
  `PrimaryEvent` values to bind normally.
- Added a shared `GameplayPlaybackSession.FromRecording` initialization seam
  carrying failure metadata's terminal Level 99 boundary.
- Wired both visible playback and `HeadlessGameplayPlaybackRunner` through that
  seam.
- Preserved visible CLI gameplay-setting overrides by applying them to the
  loaded recording before the shared session is created.

## Files changed for this correction

- `src/Tempest.Game/Debug/GameplayFailureReplayMetadata.cs`
- `src/Tempest.Game/Debug/GameplayPlaybackSession.cs`
- `src/Tempest.Game/Debug/HeadlessGameplayPlaybackRunner.cs`
- `src/Tempest.Game/Program.cs`
- `tests/Tempest.Game.Tests/HeadlessCampaignFailureReplayTests.cs`
- This prompt/report pair

## Regression coverage

Added actual serialized-JSON coverage that:

- passes an on-disk version-2 file through `--playback-file` command parsing;
- loads `FailureReplay.PrimaryEvent`;
- constructs the playback session through the shared visible/headless
  initialization seam;
- completes playback through `HeadlessGameplayPlaybackRunner` twice;
- verifies repeated final state equivalence;
- verifies ordinary version-2 recordings without failure metadata remain
  compatible.

Existing generated timeout replay coverage now also verifies that the serialized
and deserialized `PrimaryEvent` survives the writer/reader round trip.

## Validation

### Focused tests

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Release --no-restore --filter "FullyQualifiedName~HeadlessCampaignFailureReplayTests|FullyQualifiedName~GameplayRecordingTests|FullyQualifiedName~HeadlessGameplayPlaybackTests|FullyQualifiedName~GameplayPlaybackSessionTests" --verbosity minimal
```

Result: **PASS** - 117 passed, 0 failed, 0 skipped.

### Fresh Release build

```powershell
dotnet build TempestCSharp.slnx --configuration Release --no-restore --target Rebuild --verbosity minimal
```

Result: **PASS** - 0 warnings, 0 errors.

### Original recording: JSON deserialization and headless reproduction

```powershell
dotnet run --project src\Tempest.Game\Tempest.Game.csproj --configuration Release --no-build -- --headless-playback "C:\Users\nrnob\.copilot\session-state\7c0bbd3f-d6d1-427f-b7e1-bce35f907799\files\m2-e2e\session-20261226-183301997-seed-1235\replays\campaign-seed-1235.json" --boundary 2761 --json
```

Result: **PASS** - deserialization succeeded; boundary 2761 completed with
Level 4, score 8,303, 3 lives, lane 13, player depth 400, and the recorded
entity state.

An earlier headless launch executed concurrently with the Release rebuild failed
because the rebuild temporarily removed the executable; it was rerun after the
build completed and passed as recorded above.

### Original recording: visible initialization

The built executable was started with the actual `--playback-file` dispatch and
supervised for eight seconds, then explicitly terminated by process ID.

Result: **PASS** - the previous exception did not occur. The process remained
running after:

- raylib GLFW platform initialization;
- display/OpenGL initialization;
- audio initialization;
- failure metadata output for campaign seed 1235 and
  `WallClockTimeout` boundary 2761;
- normal visible playback controller construction.

This establishes playback initialization, not manual visual fidelity.

### Diff checks

`git diff --check`: **PASS**.

## Original artifact status

The original generated recording was not modified. It now passes JSON
deserialization, headless deterministic reproduction, and bounded visible
playback initialization.

## Remaining limitations

- Neal's manual visual acceptance remains pending.
- No interactive game was left running.
- No files were staged, committed, or pushed.
- An automated bounded launch cannot establish the subjective correctness of
  presentation or event visibility.

## Manual verification command

```powershell
dotnet run --project src\Tempest.Game\Tempest.Game.csproj --configuration Release --no-build -- --playback-file "C:\Users\nrnob\.copilot\session-state\7c0bbd3f-d6d1-427f-b7e1-bce35f907799\files\m2-e2e\session-20261226-183301997-seed-1235\replays\campaign-seed-1235.json"
```

TEMPEST-END-MILESTONE-TWO-PLAYBACK-DESERIALIZATION-CORRECTION

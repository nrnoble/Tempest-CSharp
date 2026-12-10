# Level 200 Pulsar Recording and Playback Round-Trip Correction Report

Date: 2026-12-09

## Executive summary

The Level 200 recording/playback round trip is implemented and mechanically validated.
The exact failing command now has parser coverage, Level 200 fixed-step timing metadata is
persisted in the existing v2 recording document, visible and headless playback reconstruct the
same startup configuration, and no staging, commit, or push was performed.

Manual gameplay and audio acceptance remains PENDING.

## Starting state and authority

- Starting branch: `master`
- Starting tracking: `master...origin/master`
- HEAD at task start: `f9ed24d Clarify final index state in closeout report`
- The task started with substantial pre-existing tracked and untracked work. The implementation
  preserved unrelated edits and did not reset, clean, stash, or stage work.
- Authority: the supplied substantive task plus the current
  `.github/copilot-instructions.md`.
- Completion token: exactly one standalone valid
  `TEMPEST-END-LEVEL200-PULSAR-RECORDING-PLAYBACK-ROUNDTRIP-CORRECTION-COMPLETE`.

## Exact failure and first missing integration point

Before correction, Neal's exact command:

`dotnet run --project src/Tempest.Game -- --start-level 200 --lives 20 --pulsar-cycle-ms 1200 --pulsar-hazard-ms 600 --pulsar-audio-rate 1 --record-gameplay .\Temp\GameplayRecordings\lvl-17.json`

produced:

`Unknown gameplay file option or argument '--pulsar-cycle-ms'.`

The first missing integration point was the recording-file parser in
`DebugController.TryParseGameplayFileCommand`: it supported the live Pulsar parsers and startup
fields but did not recognize or consume the three Pulsar options in its gameplay-file branch.
It also did not carry effective values into `GameplayFileCommand`. Separately,
`GameplayRecordingFile.SaveNew` and the v2 deserializer did not serialize or restore the
existing `GameplayStartupConfiguration.PulsarCycleUpdates`,
`PulsarHazardUpdates`, and `PulsarPulseAudioRate` fields.

## Recording schema

The existing format remains `tempest-gameplay-input`, `CurrentFormatVersion = 2`; no format
version bump was required. The v2 document is now extended with optional Level 200 metadata:

- `PulsarCycleUpdates`: nullable integer, exact fixed-simulation update count for the complete
  global cycle
- `PulsarHazardUpdates`: nullable integer, exact fixed-simulation update count for the
  destructive interval
- `PulsarPulseAudioRate`: nullable float, semantic Pulse playback-rate configuration

For Level 200, save normalizes and persists the effective fixed-step values using
`PulsarCycleUpdates ?? PulsarCycleBaselineUpdates` and
`PulsarHazardUpdates ?? PulsarPulseBaselineUpdates`, plus the effective audio rate. This avoids
re-parsing 1200 ms/600 ms values during playback. For 1200 ms and 600 ms at 60 updates/second,
the authoritative persisted values are 72 cycle updates and 36 hazard updates.

Production recordings omit these fields. A v2 document containing any of these fields on a
non-Level-200 startup is rejected during deserialization. Existing v1/v2 recordings without the
optional fields remain valid; absent fields resolve to the established Pulsar defaults and do not
reinterpret old recordings as Level 200.

## Visible and headless restoration

Recording startup construction already receives the quantized values from the live parser.
`GameplayRecordingFile.SaveNew` persists the effective startup metadata. `LoadVersion2`
reconstructs `GameplayStartupConfiguration`, and visible playback and
`GameplayPlaybackSession` create `TempestGame` through the ordinary startup path. Headless
`HeadlessGameplayPlaybackRunner` accepts the same `GameplayRecording` object and constructs the
same `GameplayPlaybackSession` with silent audio.

Playback overrides for all three Pulsar options are explicitly rejected. The recording owns the
startup configuration. Headless playback also rejects these options explicitly.

## Source and test changes

Source:
- `src/Tempest.Game/Debug/DebugController.cs`
- `src/Tempest.Game/Debug/GameplayRecordingFile.cs`
- `src/Tempest.Game/Debug/GameplayStartupConfiguration.cs`
- `src/Tempest.Game/Debug/HeadlessGameplayPlaybackCli.cs`
- `src/Tempest.Game/Program.cs`

Tests:
- `tests/Tempest.Game.Tests/DebugControllerTests.cs`
- `tests/Tempest.Game.Tests/GameplayRecordingTests.cs`
- `tests/Tempest.Game.Tests/HeadlessGameplayPlaybackTests.cs`
- `tests/Tempest.Game.Tests/Level200PulsarDiagnosticTests.cs`

Coverage added or extended includes exact and reversed gameplay-file option composition,
malformed and duplicate-level behavior, playback override rejection, hazard/cycle validation,
v2 serialization/deserialization, non-Level-200 metadata rejection, visible playback startup,
headless CLI rejection, live-versus-recorded deterministic summaries, headless five-second smoke,
Pulsar-only envelope, and fixed-step cycle/hazard restoration.

## Validation

Exact parser reproduction before fix: **PARTIAL / reproduced**
- The exact command reached the parser and failed as reported.

Focused parser, recording, playback, and Level 200 tests: **PASS**
- 191 tests passed.

Campaign/profile and recording/playback regressions: **PASS**
- 131 tests passed across campaign/profile, recording, visible playback, and headless playback
  selections.

Full solution test suite: **PASS**
- 2633 tests passed, 0 failed.

Fresh non-incremental Release build: **PASS**
- `dotnet build TempestCSharp.slnx -c Release --no-incremental`
- 0 warnings, 0 errors.

`git diff --check`: **PASS**
- No whitespace errors.

No protected gameplay recordings or TEMP/user assets were overwritten or intentionally
inspected for this correction. Generated test recordings were written only to test-managed
temporary directories and deleted by test cleanup where applicable.

## Manual handoff

Record:

`dotnet run --project src/Tempest.Game -- --start-level 200 --lives 20 --pulsar-cycle-ms 1200 --pulsar-hazard-ms 600 --pulsar-audio-rate 1 --record-gameplay .\Temp\GameplayRecordings\lvl-17.json`

Visible playback:

`dotnet run --project src/Tempest.Game -- --playback-file .\Temp\GameplayRecordings\lvl-17.json`

Headless playback:

`dotnet run --project src/Tempest.Game -- --headless-playback .\Temp\GameplayRecordings\lvl-17.json --json`

Neal should verify:
- recording starts Level 200 correctly;
- the exact recording command no longer rejects the cycle/hazard options;
- visible playback returns to Level 200 automatically;
- playback uses the recorded 72-cycle-update / 36-hazard-update effective timing;
- audible pulse rate matches the recorded calibration;
- the rendering/rhythm matches the recorded session;
- Pulsars remain the only enemies;
- playback navigation remains normal where applicable.

Manual validation status: **PENDING**

## Git state and disposition

Final worktree: substantial pre-existing tracked/untracked work remains, plus the current
implementation and AI-Log files. No unrelated work was reset or cleaned.

- Staged: no
- Committed: no
- Pushed: no

Next unsupported campaign level remains outside this development-only correction. Production
Levels 1-99 behavior was not changed.

# Pulsar Sound Duration Diagnostic Implementation Report

## Executive summary

Implemented the development-only `--sound-duration` option. Omitted input
preserves the existing safe-phase Pulsar audio lifecycle and PCM guard exactly.
Explicit input limits one sound event to the shorter of the requested duration
and the current safe interval. Existing gameplay and lifecycle cancellation
remain authoritative.

No interactive game or MAME process was launched. No files were staged,
committed, or pushed.

## Starting state

- Branch: `master`
- Upstream: `origin/master`
- Starting HEAD: `1ed4bee33052ad6508c170afa7cfef4039934875`
- The worktree already contained substantial tracked and untracked work,
  including the immediately preceding Pulsar/POKEY audio work. All unrelated
  files were preserved.
- Candidate scope: audio-only development diagnostic.
- Frozen production behavior: gameplay, levels, actors, timing, collisions,
  recording, attract mode, and leaderboard.

## A. Existing duration

The sound starts only through the existing safe-phase
`StartPulsarAudioProgramForSafePhase` event. It normally ends on destructive
phase entry. The one global sound is also stopped when the last Pulsar is
removed, the player dies, level exit begins, or the fresh wave/lifecycle is
replaced.

The default prepared PCM remains the safe-phase duration plus the existing
100 ms playback guard. The guard is not ordinarily audible: destructive phase
entry stops playback at the safe-phase boundary. PCM durations below are
quantized at 22,050 samples/s and may exceed the ideal duration by less than one
sample interval (approximately 0.0454 ms).

| Level | Safe-phase duration | Default PCM buffer | Expected default audible duration |
|---|---:|---:|---:|
| 17 | 104 updates / 1733.333 ms | approximately 1833.333 ms | 1733.333 ms |
| 33 | 33 ROM passes / 1206.857 ms | approximately 1306.857 ms | 1206.857 ms |
| 49 | 23 ROM passes / 841.143 ms | approximately 941.143 ms | 841.143 ms |
| 65 | 17 ROM passes / 621.714 ms | approximately 721.714 ms | 621.714 ms |
| 81 | 17 ROM passes / 621.714 ms | approximately 721.714 ms | 621.714 ms |
| 200 | 104 updates / 1733.333 ms | approximately 1833.333 ms | 1733.333 ms |

Early termination remains authoritative. A sound ends sooner than these
maxima if the destructive phase begins or a lifecycle cancellation condition
occurs. When an explicit duration is shorter than the safe interval, the
finite PCM buffer ends naturally; the existing `pulsarAudioActive` state
prevents a second start during that same safe phase.

## B. Implementation

Changed task files:

- `src/Tempest.Game/Debug/DebugController.cs`
- `src/Tempest.Game/Program.cs`
- `src/Tempest.Game/Systems/AudioSystem.cs`
- `src/Tempest.Game/Systems/TempestAudioPrograms.cs`
- `tests/Tempest.Game.Tests/PulsarAudioDurationTests.cs`
- `README.md`
- `AI-Logs/Prompts/2026-12-21-pulsar-sound-duration-diagnostic-prompt.md`
- this report

### Command-line parsing

- Option: `--sound-duration <milliseconds>`
- Supported inclusive range: 100 through 2000 ms
- Invariant-culture finite numeric values are required.
- Zero, negative, NaN, Infinity, non-numeric, missing, inline, duplicate, and
  out-of-range values are rejected.
- The option is accepted as audio-only for interactive recording/playback
  command lines and is not recording metadata.

### Duration semantics

- Omitted option: preserve the current safe-duration-plus-100-ms PCM.
- Explicit option: prepare a finite buffer for
  `min(requested duration, safe duration)`.
- The sound begins at the existing safe-phase event.
- Buffer exhaustion ends the sound approximately at the requested duration.
- Destructive entry and all existing cancellation paths still stop playback
  immediately.
- No replay or looping occurs when a shortened buffer ends.
- Multiple Pulsars continue to share the one global program.

### Modulation and playback

The existing eight-step ROM-derived volume sequence is unchanged. Modulation
and duration use independent cache inputs and may be combined at 30.76, 50, or
60 Hz without changing one another.

Duration is not implemented by modifying Raylib playback rate. For compatibility
with the existing audio-rate diagnostic, explicit duration buffer length is
scaled for the selected playback rate so the resulting audible limit remains
the requested duration.

### Pause and resume

No wall-clock duration timer was introduced. The existing finite Raylib sound
cursor is paused and resumed through `PauseAllSounds` and `ResumeAllSounds`;
paused time therefore does not consume the remaining buffer. Each prepared
buffer is cached by safe duration, modulation, duration request, and playback
rate, so gameplay does not regenerate PCM per update.

## C. Validation

### Focused test gate

Command:

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Release --filter "FullyQualifiedName~PulsarAudioDurationTests|FullyQualifiedName~PulsarAudioModulationTests|FullyQualifiedName~PokeyAudioSynthesisTests|FullyQualifiedName~AudioEventTests|FullyQualifiedName~BonusLifeTests|FullyQualifiedName~PulsarBehaviorProductionTests|FullyQualifiedName~PulsarTimingProductionCorrectionTests|FullyQualifiedName~GameplayRecordingTests|FullyQualifiedName~Level200PulsarDiagnosticTests" --blame-hang-timeout 5m --no-restore
```

Result: **PASS**

- Passed: 316
- Failed: 0
- Skipped: 0
- Duration: 1 second

Coverage includes:

- omitted, 100/200/300/350/400/500/1000/2000 ms parsing;
- invalid, missing, inline, and duplicate options;
- representative default level durations;
- explicit PCM bounds and sample quantization;
- destructive-phase upper bound;
- modulation/duration independence;
- compatibility with the existing playback-rate diagnostic;
- safe-phase start, non-restart, destructive stop, last-Pulsar stop, death
  stop, multiple-Pulsar sharing, and level-exit cancellation;
- bonus-life PCM and POKEY regressions;
- Pulsar gameplay timing, collisions/damage behavior, recording compatibility,
  and Level 200 diagnostics.

### Fresh Release build

Command:

```powershell
dotnet build TempestCSharp.slnx --configuration Release --no-incremental --no-restore
```

Result: **PASS**

- Warnings: 0
- Errors: 0

### Diff integrity

Command:

```powershell
git --no-pager diff --check
```

Result: **PASS**. The command exited successfully and reported only pre-existing
line-ending normalization warnings in unrelated dirty files.

## Remaining limitations

- Actual Raylib audible cutoff and pause/resume behavior were not manually
  heard in this milestone.
- The full solution suite was intentionally not run.
- The PCM duration can exceed the requested ideal by less than one 22.05 kHz
  sample interval.
- No arcade-fidelity default is asserted; this remains a listening/calibration
  diagnostic.

## D. Manual acceptance

**MANUAL ACCEPTANCE: PENDING**

From PowerShell:

```powershell
dotnet run --project C:\Users\nrnob\source\repos\Tempest\src\Tempest.Game\Tempest.Game.csproj -- --start-level 17 --lives 20 --sound-duration 200
dotnet run --project C:\Users\nrnob\source\repos\Tempest\src\Tempest.Game\Tempest.Game.csproj -- --start-level 17 --lives 20 --sound-duration 300
dotnet run --project C:\Users\nrnob\source\repos\Tempest\src\Tempest.Game\Tempest.Game.csproj -- --start-level 17 --lives 20 --sound-duration 350
dotnet run --project C:\Users\nrnob\source\repos\Tempest\src\Tempest.Game\Tempest.Game.csproj -- --start-level 17 --lives 20 --sound-duration 400
dotnet run --project C:\Users\nrnob\source\repos\Tempest\src\Tempest.Game\Tempest.Game.csproj -- --start-level 17 --lives 20 --sound-duration 500
dotnet run --project C:\Users\nrnob\source\repos\Tempest\src\Tempest.Game\Tempest.Game.csproj -- --start-level 17 --lives 20
```

Combined modulation checks:

```powershell
dotnet run --project C:\Users\nrnob\source\repos\Tempest\src\Tempest.Game\Tempest.Game.csproj -- --start-level 17 --lives 20 --modulation 30.76 --sound-duration 350
dotnet run --project C:\Users\nrnob\source\repos\Tempest\src\Tempest.Game\Tempest.Game.csproj -- --start-level 17 --lives 20 --modulation 50 --sound-duration 350
dotnet run --project C:\Users\nrnob\source\repos\Tempest\src\Tempest.Game\Tempest.Game.csproj -- --start-level 17 --lives 20 --modulation 60 --sound-duration 350
```

## Git disposition

- No staging, commit, or push performed.
- Unrelated pre-existing tracked and untracked work remains preserved.
- The final worktree remains dirty with both pre-existing and candidate files.

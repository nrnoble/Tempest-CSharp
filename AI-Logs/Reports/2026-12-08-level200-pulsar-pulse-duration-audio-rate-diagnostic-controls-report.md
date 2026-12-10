# Level 200 Pulsar Pulse-Duration and Audio-Rate Diagnostic Controls

Date: 2026-12-08
Classification: DEVELOPMENT-ONLY

## Executive Summary

Added two Level 200-only diagnostic command-line controls:

- `--pulsar-pulse-duration-ms <value>`
- `--pulsar-audio-rate <value>`

The controls preserve the existing 181-update/3016.667-ms pulse-start
cadence and the one shared visual/destructive pulse window. They do not alter
production Levels 1-99 timing or pitch/rate.

## Starting State and Freshness

- Starting branch: `master`
- Starting HEAD: `f9ed24d`
- Starting upstream: `origin/master`
- Starting worktree already contained tracked and untracked unrelated changes.
- The authoritative timing investigation
  `AI-Logs/Reports/2026-12-08-pulsar-audio-visual-destructive-boundary-waveform-duration-investigation-report.md`
  remains the basis for baseline values.
- No protected recording, screenshot, private scratchpad, or raw ROM copy was
  consulted or modified for implementation.
- No staging, commit, or push was performed.

## Implemented CLI Options

### Pulse duration

`--pulsar-pulse-duration-ms` requires `--start-level 200`, is parsed in invariant
culture, and accepts finite positive milliseconds. It uses deterministic fixed-step
rounding to the nearest 60 Hz update:

`effectiveUpdates = round(requestedMilliseconds * 60 / 1000)`

Ties round away from zero. At least one update is used for a positive value.
The effective nominal duration is `effectiveUpdates / 60 * 1000` ms.

The maximum accepted duration is 180 updates / 3000 ms. Values reaching or
overlapping the 181-update next-start interval are rejected. Values of one to
180 updates are structurally supported. The command reports malformed,
non-finite, negative, zero, production-level, and overlapping values instead
of clamping them.

### Audio playback rate

`--pulsar-audio-rate` requires `--start-level 200`, is parsed in invariant
culture, and accepts finite positive values. `1.0` preserves the existing
WAV behavior. `SetSoundPitch` is applied through the existing Raylib sound voice
path and is not coupled to pulse-duration quantization.

The interface is a small defaulted audio-command seam:
`ConfigurePlaybackRate(AudioEvent, float)`. `AudioSystem` applies the selected
pitch to every `PulsarPulse` playback voice, while production construction
explicitly/defaults to rate `1.0`.

## Effective Baseline

- Fixed simulation: 60 Hz
- Current pulse start interval: 181 updates / 3016.667 ms
- Baseline active window: 39 updates / 650 ms
- Complete source WAV: 266.667 ms
- Meaningful-content WAV estimate: 257.596 ms
- Default audio rate: `1.0`

## Startup Diagnostic Output

Level 200 startup prints one concise DEVELOPMENT-ONLY line containing requested
pulse duration, effective update count and nominal milliseconds, requested audio
rate, theoretical complete-WAV duration at that rate, meaningful-content
duration at that rate, and the existing pulse-start interval.

## Audio and Asset Isolation

- `sfx/pulse.wav` was not modified.
- The complete source WAV remains in the existing asset and is not cropped or
  rewritten.
- Only the `PulsarPulse` sound voice configuration receives the diagnostic
  rate.
- Other audio events, master volume, pulse volume, and production Levels 1-99
  retain existing behavior.
- Audio is still triggered once at the shared pulse-window start and is not used
  to end visual or destructive state.

## Pulse Semantic Coupling

The existing `Pulsing` state is now backed by one shared fixed-update countdown
for Level 200. The visual pulse and destructive lane eligibility consume the same
state and cannot have separate diagnostic durations. The diagnostic countdown
does not alter `pulsePhase`, the 181-call start interval, lane-flip cadence,
Pulsar movement, or re-entry safety.

## Tests and Validation

### Focused tests

PASS: 20 Level 200 diagnostic tests, including:

- direct-start Level 200 isolation;
- fixed-step duration quantization;
- Level 200-only CLI validation;
- malformed/non-finite/overlapping rejection;
- visual/destructive shared update windows;
- Level 200-only playback-rate configuration;
- three representative five-second fixed-step smoke configurations.

### Full test suite

PASS: `dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --no-restore`

- Failed: 0
- Passed: 2626
- Skipped: 0
- Total: 2626

### Release build

PASS: `dotnet build src\Tempest.Game\Tempest.Game.csproj --configuration Release --no-restore`

- 0 warnings
- 0 errors

### Diff and frozen compatibility

PASS: `git diff --check`

The full suite includes existing production compatibility, direct-level startup,
Level 17, Level 99, campaign/profile, and recording coverage. No production
Pulsar timing or Level 17 timing was changed.

## Suggested Manual Probe Commands

Small pulse-duration progression:

```text
dotnet run --project src\Tempest.Game -- --start-level 200 --lives 20 --pulsar-pulse-duration-ms 267 --pulsar-audio-rate 1.0
dotnet run --project src\Tempest.Game -- --start-level 200 --lives 20 --pulsar-pulse-duration-ms 300 --pulsar-audio-rate 1.0
dotnet run --project src\Tempest.Game -- --start-level 200 --lives 20 --pulsar-pulse-duration-ms 500 --pulsar-audio-rate 1.0
dotnet run --project src\Tempest.Game -- --start-level 200 --lives 20 --pulsar-pulse-duration-ms 650 --pulsar-audio-rate 1.0
```

Useful exact fixed-step mappings:

| Requested ms | Effective updates | Effective nominal ms |
|---:|---:|---:|
| 267 | 16 | 266.667 |
| 300 | 18 | 300.000 |
| 500 | 30 | 500.000 |
| 650 | 39 | 650.000 |

Audio-rate progression for a 650-ms hazard candidate:

```text
dotnet run --project src\Tempest.Game -- --start-level 200 --lives 20 --pulsar-pulse-duration-ms 650 --pulsar-audio-rate 1.0
dotnet run --project src\Tempest.Game -- --start-level 200 --lives 20 --pulsar-pulse-duration-ms 650 --pulsar-audio-rate 0.75
dotnet run --project src\Tempest.Game -- --start-level 200 --lives 20 --pulsar-pulse-duration-ms 650 --pulsar-audio-rate 0.5
```

Analytical complete-WAV-to-650-ms comparison:

```text
dotnet run --project src\Tempest.Game -- --start-level 200 --lives 20 --pulsar-pulse-duration-ms 650 --pulsar-audio-rate 0.410256
```

This last rate is an extreme analytical comparison only. It is not a
recommended arcade-correct pitch.

## Changed Files

- `src/Tempest.Game/Debug/DebugController.cs`
- `src/Tempest.Game/Debug/GameplayStartupConfiguration.cs`
- `src/Tempest.Game/Program.cs`
- `src/Tempest.Game/Systems/AudioEvents.cs`
- `src/Tempest.Game/Systems/AudioSystem.cs`
- `src/Tempest.Game/TempestGame.cs`
- `tests/Tempest.Game.Tests/Level200PulsarDiagnosticTests.cs`
- `AI-Logs/Prompts/2026-12-08-level200-pulsar-pulse-duration-audio-rate-diagnostic-controls-prompt.md`
- `AI-Logs/Reports/2026-12-08-level200-pulsar-pulse-duration-audio-rate-diagnostic-controls-report.md`

## Manual Acceptance

Manual calibration is PENDING. Neal should identify a candidate pulse-duration
and audio-rate pair. No production Pulsar timing or production pitch acceptance
is established by this implementation.

Task-appropriate launch command:

```text
dotnet run --project src\Tempest.Game -- --start-level 200 --lives 20 --pulsar-pulse-duration-ms 300 --pulsar-audio-rate 1.0
```

Do not launch the interactive game automatically. Neal will perform manual
MAME/arcade comparison.

## Final Git State

- No staging was performed.
- No commit was performed.
- No push was performed.
- Existing unrelated tracked/untracked work was preserved.
- `sfx/pulse.wav` remained unchanged.

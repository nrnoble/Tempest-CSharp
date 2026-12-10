# Level 200 Pulsar Diagnostic-Control Semantic Correction Report

## Status

- Classification: **DEVELOPMENT-ONLY**
- Scope: Level 200 diagnostic controls and Level 200 shared-cycle mechanics only
- Manual calibration: **PENDING**
- No production timing acceptance
- No staging, commit, or push

## Executive Summary

The misleading `--pulsar-pulse-duration-ms` model was removed from the CLI and replaced with independent Level 200 controls for total cycle and destructive hazard duration. Level 200 now uses one shared fixed-update cycle with one rendering cycle, one destructive interval, and one centrally dispatched PulsarPulse audio event per cycle.

## Prior Misleading Semantics

The former `--pulsar-pulse-duration-ms` appeared to control whole visual oscillation count or oscillator period. It was tied to a free-running pulse-phase window and did not represent the desired global-cycle/safe-interval/destructive-interval model.

## Obsolete-Option Handling

`--pulsar-pulse-duration-ms` is rejected clearly. It does not act as an alias and does not preserve old rendering-oscillator semantics. The error directs users to `--pulsar-cycle-ms` and `--pulsar-hazard-ms`.

## Corrected CLI Controls

- `--pulsar-cycle-ms <value>`: complete global cycle duration
- `--pulsar-hazard-ms <value>`: destructive interval duration
- `--pulsar-audio-rate <value>`: Level 200 PulsarPulse playback rate only
- Both timing controls are accepted only with `--start-level 200`
- Hazard duration must quantize below the total cycle duration

## Fixed-Step Conversion

Requested milliseconds are converted to fixed updates using:

`round(requestedMilliseconds * 60 / 1000, MidpointRounding.AwayFromZero)`

The implementation reports requested milliseconds, effective updates, effective nominal milliseconds, effective safe updates, and the audio WAV duration in startup output. No sub-update timing or wall-clock timing is introduced.

## Global-Cycle Representation

Level 200 uses `pulsePhase` in the range `0` through `PulsarCycleUpdates - 1`, `PulsarCycleUpdates`, `PulsarHazardUpdates`, and `PulsarSafeUpdates`. Hazard state begins at `PulsarSafeUpdates` and ends when the phase wraps. The state is idle/reset while no Pulsars are active.

## Rendering-Cycle Ownership

Level 200 `PulseZh` derives from the shared normalized global-cycle position with one sine half-cycle producing the complete rendering deformation cycle. It does not use the former 90-update modulo oscillator that could repeat inside a global cycle.

## First-Pulsar Safe-Cycle Initialization

The first active Pulsar initializes the global cycle at phase zero. The initialization cycle is fully safe, emits no destructive state and no audio, and the first hazard begins after the configured safe interval at the following global-cycle boundary. Later Pulsars join the active shared cycle without resetting it.

## Destructive Boundaries

The hazard becomes active when the shared phase reaches `PulsarSafeUpdates`. Visible pulse presentation, lane collision eligibility, and audio begin on that transition. It becomes inactive immediately when the cycle wraps, and the next cycle repeats from the safe portion.

## Lane-Flip Gating

Level 200 settled Pulsar lane-flip initiation is blocked while `Pulsing` is true. Lane pauses and rim pauses already underway are not reversed or canceled. Mid-flip Pulsars remain non-destructive until fully landed. Existing Blaster-influenced lane-selection behavior remains unchanged.

## Audio-Rate Application

`--pulsar-audio-rate` remains Level-200-only and configures only `AudioEvent.PulsarPulse`. Complete `sfx/pulse.wav` playback is retained; collision and the destructive interval do not query audio-device completion.

## Files Changed

- `src/Tempest.Game/Debug/DebugController.cs`
- `src/Tempest.Game/Debug/GameplayStartupConfiguration.cs`
- `src/Tempest.Game/Program.cs`
- `src/Tempest.Game/TempestGame.cs`
- `src/Tempest.Game/Gameplay/Pulsar.cs`
- `tests/Tempest.Game.Tests/Level200PulsarDiagnosticTests.cs`
- This prompt and report

## Validation

- Focused Level 200 test class: **PASS**, 18 tests
- Full Release test project: **PASS**, 2624 tests
- Release solution build: **PASS**, 0 warnings, 0 errors
- `git diff --check`: **PASS**

## Frozen-Behavior Evidence

Levels 1–99 retain the existing production pulse branch. Level 200 is development-only. No production timing constants, lane-selection strategy, Level 17 behavior, or Level 99 terminal behavior was changed. `sfx/pulse.wav` was not modified.

## Suggested Manual Commands

Base translated timing:

`dotnet run --project src/Tempest.Game -- --start-level 200 --lives 20 --pulsar-cycle-ms 3016.667 --pulsar-hazard-ms 650 --pulsar-audio-rate 1`

Shorter-cycle comparison:

`dotnet run --project src/Tempest.Game -- --start-level 200 --lives 20 --pulsar-cycle-ms 1200 --pulsar-hazard-ms 650 --pulsar-audio-rate 1`

Shorter-hazard comparison:

`dotnet run --project src/Tempest.Game -- --start-level 200 --lives 20 --pulsar-cycle-ms 3016.667 --pulsar-hazard-ms 300 --pulsar-audio-rate 1`

Candidate near the source-WAV duration:

`dotnet run --project src/Tempest.Game -- --start-level 200 --lives 20 --pulsar-cycle-ms 3016.667 --pulsar-hazard-ms 266.667 --pulsar-audio-rate 1`

Audio-rate comparison:

`dotnet run --project src/Tempest.Game -- --start-level 200 --lives 20 --pulsar-cycle-ms 3016.667 --pulsar-hazard-ms 650 --pulsar-audio-rate 0.41025`

Effective baseline: 181 cycle updates / 3016.667 ms, 39 hazard updates / 650 ms, 142 safe updates / 2366.667 ms.

## Manual Acceptance

Neal should compare only Level 17/Level 200 diagnostic behavior:

- one rendering cycle per global cycle
- one destructive pulse per global cycle
- one full safe cycle before the first pulse
- settled Pulsars hold lanes during the pulse
- mid-flip Pulsars remain non-destructive
- sound, visible danger, and destructive state begin/end together
- safe movement resumes immediately at the pulse end
- lane-selection behavior remains otherwise normal

## Final Git State

No staging, commit, or push was performed. Existing unrelated worktree changes remain preserved.

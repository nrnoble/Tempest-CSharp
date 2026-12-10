# Level 200 Restore White/Green Unsafe-Lane Alternation

## Executive Summary

Implemented the requested Level 200-only unsafe-lane alternation candidate:

- Hazard updates 0-1: white
- Hazard updates 2-3: green
- Hazard updates 4-5: white
- Hazard updates 6-7: green
- Hazard updates 8-9: white
- Hazard updates 10-11: green
- Hazard updates 12-13: white
- Hazard updates 14-15: green

Neal's manual confirmation that the underlying Level 200 eligibility regression is fixed remains authoritative and is recorded as accepted in the task prompt. Manual perceptual acceptance of the new flicker remains pending.

## Authority and Scope

The production Levels 1-99 behavior is frozen. This change affects only the narrow Level 200 unsafe-lane rail color policy. It does not modify eligibility, `Pulsar.IsLanePulsing`, height threshold semantics, lateral-transition exclusions, rim suppression, geometry, draw ordering, deformation, timing, hazard duration, audio, glyph colors, movement, collision, lane selection, recording schema, or playback.

## Source Change

The authoritative seam is `PulsarPresentationPolicy.ResolveLanePulseColor(int hazardPhaseIndex)` in [PulsarPresentationPolicy.cs](../../src/Tempest.Game/Rendering/PulsarPresentationPolicy.cs).

The method now derives one shared global pair:

- `(hazardPhaseIndex / 2) % 2 == 0` => `LanePulseColor`
- otherwise => `Color.Green`

The existing Level 200 lane boundary renderer continues to pass the destructive-hazard index derived from `PulsePhase - PulsarSafeUpdates`. No wall-clock, render-frame, per-Pulsar, random, or audio-derived phase was introduced.

No eligibility or rim-suppression source changed in this task. [VectorRenderer.cs](../../src/Tempest.Game/Rendering/VectorRenderer.cs) continues to use `PulsarPresentationPolicy.IsSettledLaneEligible` and its existing resolved primitive/rim suppression path.

## Tests Changed

Updated [Level200PulsarDiagnosticTests.cs](../../tests/Tempest.Game.Tests/Level200PulsarDiagnosticTests.cs) to verify:

- the exact 16-update white/green sequence;
- simultaneous global phase for multiple Pulsars;
- shared adjacent-lane boundaries;
- mid-flip exclusion;
- rim suppression and safe restoration;
- solid glyph behavior outside lane alternation.

Names and assertions were limited to the Level 200 presentation policy.

## Automated Validation

- Focused Level 200 suite: PASS, 40 tests.
- Recording/playback suite: PASS, 92 tests.
- Level 17 plus Level 200 focused suite: PASS, 58 tests.
- Fresh non-incremental Release build: PASS, 0 warnings and 0 errors.
- Complete Release solution suite: PASS, 2654 tests.
- `git diff --check`: PASS.

The existing Level 200 16-update test and shared-phase tests passed.

## Live Capture Validation

The app was launched from the Release build with:

`dotnet run --project src/Tempest.Game/Tempest.Game.csproj -c Release --no-build -- --start-level 200 --lives 20 --pulsar-cycle-ms 1200 --pulsar-hazard-ms 266.667 --pulsar-audio-rate 1 --capture-live-at-tick <tick>`

Using the established Raylib live capture path, final-frame PNGs were produced with console state and ticks.

Captured destructive frames:

- Tick 116: Pulsing=True, pulsePhase=69, hazard index 13, edge 12/14 plus eligible states: green-phase image.
- Tick 118: Pulsing=True, pulsePhase=66, hazard index 10, edge 1/11/13: green-phase image.
- Tick 120: Pulsing=True, pulsePhase=64, hazard index 8, edge 2/11/13: white-phase image.
- Tick 122: Pulsing=True, pulsePhase=56, hazard index 0, edge 7/4 plus eligible states: white-phase image.
- Tick 124: Pulsing=True, pulsePhase=62, hazard index 6, edge 2/3/15: green-phase image.
- Tick 126: Pulsing=True, pulsePhase=57, hazard index 1, edge 0/8: white-phase image.

Safe-state captures:

- Tick 1500: Pulsing=False, pulsePhase=40.
- Tick 1572: Pulsing=False, pulsePhase=40.

Screenshot hashes:

- `live-level-200-tick-000116-002.png`: `72C36D8C5A6F925AA80E6074911C36BF1B7CB41AC3908F3903B09BB82A0ECDF5`
- `live-level-200-tick-000118-001.png`: `351B0844364BFB5044FD7339638A29A678F06CB88ECAC31A6E67FA807FD99D33`
- `live-level-200-tick-000120-001.png`: `90CF6705338D49A27BFA73F7F2965FB2DDF38520D45CD0B78535BD6AF13B2ACA`
- `live-level-200-tick-000122-001.png`: `624E454822A1C905916E14CB51409D024D3A530E8028E144053CEFD1A1ADE114`
- `live-level-200-tick-000124-001.png`: `A65AA6CD9290BAA642D100392BC7F7B7059DA22F065A471DE6A9C001072C2DA6`
- `live-level-200-tick-000126-001.png`: `72107E27AE07A8203B72AFA71B309BBC19AB4C7DEAB16229F31AA4BA59C388D7`
- `live-level-200-tick-001500-001.png`: `32409EAA6B04EC82A1280904C4981E912812FD7A85F59161DC92E2E0A32FB32A`
- `live-level-200-tick-001572-001.png`: `5D69757D69B37BBAB40DEFCDD198368C7CCFDA4100CD315DAD9C00E09EA2E6FA`

The frame inspection and bounded pixel sampling showed destructive images with substantial green or white lane content, while the safe captures showed ordinary presentation with no destructive white lane warning. The same-lane consecutive visual sequence could not be completed because foreground live input was interrupted; the report therefore does not claim that exact same-lane UI capture requirement passed.

## Recording and Playback

Recording/playback metadata and round-trip tests pass. No recording schema or frame-input changes were made. The pulse phase remains derived from simulation updates, so playback restores the same deterministic hazard phase.

## Production Protection

Level 17 focused tests pass and the production Levels 1-99 frozen regressions were not changed. The full 2654-test Release suite passes.

## Manual Handoff

Neal should judge the live build with:

`dotnet run --project src/Tempest.Game -- --start-level 200 --lives 20 --pulsar-cycle-ms 1200 --pulsar-hazard-ms 266.667 --pulsar-audio-rate 1`

Manual acceptance is **PENDING**:

1. Is white/green flicker clearly visible during destructive pulses?
2. Does cadence look reasonably like MAME?
3. Do lane rails return to normal immediately after pulse?
4. Does the near/top rim remain absent throughout the pulse?
5. Does everything else still play as expected?

## Git State

No files were staged, committed, or pushed.

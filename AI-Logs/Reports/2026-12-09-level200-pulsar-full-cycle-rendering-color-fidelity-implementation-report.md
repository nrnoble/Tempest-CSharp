# Level 200 Pulsar Full-Cycle Rendering and Color-Fidelity Implementation Report

Date: 2026-12-09

## Executive summary

Implemented the requested DEVELOPMENT-ONLY Level 200 Pulsar presentation candidate:

- omitted options now default to 72 cycle updates, 16 hazard updates, and audio rate 1.0;
- the Level 200 glyph policy is yellow in safe state and white in destructive state;
- settled Level 200 Pulsar lanes alternate white/green with a two-update hold;
- the shared rendering cycle has one flat interval and one full-peak region in the hazard;
- mid-flip Pulsars remain excluded from lane pulse presentation;
- production Levels 1-99 paths retain their existing pulse timing, glyph, lane, and color behavior.

Neal's manual visual acceptance remains PENDING.

## Classification and authority

- Scope: `DEVELOPMENT-ONLY`, Level 200 only.
- Manual MAME timing: ARCADE-OBSERVED by Neal: 72 frames per cycle and 16 frames destructive.
- Frame sequence authority: only the authorized `TEMP/Screenshots/Level-17-MAME/Level-17 Full Pulse Cycle/lvl17-frame_1406.png` through `lvl17-frame_1498.png` sequence was inspected.
- No unrelated screenshots, protected recordings, or private scratchpads were used.
- No production Level 17 timing or rendering change is claimed as accepted.

## Authorized frame evidence

### Selected 72-frame interval

The visual sequence contains a clearly identified 16-frame destructive run:

- destructive white-glyph run: `lvl17-frame_1407.png` through `lvl17-frame_1422.png`;
- immediately following safe/context interval: `lvl17-frame_1423.png` through `lvl17-frame_1498.png`.

Combining the 16-frame destructive run with the following 56-frame interval gives:

- selected candidate 72-frame interval: `lvl17-frame_1407.png` through `lvl17-frame_1478.png`;
- candidate index range: MAME 0-71 if the destructive portion is placed first;
- destructive interval: MAME index 0-15;
- safe interval: MAME index 16-71.

This visual interval is treated as the closest exact 72-frame observation consistent with Neal's measured count. The sequence's later frames do not establish a second complete 72-frame boundary with equal confidence, so `lvl17-frame_1479.png` through `lvl17-frame_1498.png` are retained as adjacent-cycle/context evidence rather than forced into the same cycle. The exact boundary between adjacent cycles remains uncertain when aligned to the implementation's safe-first orientation.

### Lane cadence

The destructive run visually repeats in short groups consistent with the measured approximately two-frame alternation. Pixel and frame inspection shows settled lane-line state changing across the run. The implementation anchors the candidate to destructive-pulse start:

- destructive phase indices 0-1: white;
- destructive phase indices 2-3: green;
- destructive phase indices 4-5: white;
- destructive phase indices 6-7: green;
- destructive phase indices 8-9: white;
- destructive phase indices 10-11: green;
- destructive phase indices 12-13: white;
- destructive phase indices 14-15: green.

This two-update hold is deterministic and reset by the shared hazard start. The exact MAME first lane color is retained as a candidate mapping: white at destructive start.

## Required frame observation table

The selected interval and adjacent context were reduced to consecutive visual states rather than listing unrelated enemy/player state:

| Inclusive MAME frames | Selected interval index | State | Glyph color | Lane-line state | Approximate deformation |
|---|---:|---|---|---|---|
| 1406 | prior context | prior safe/context | yellow | normal | around prior peak/decline context |
| 1407-1408 | 0-1 | destructive early | white | white phase | high peak |
| 1409-1410 | 2-3 | destructive early/mid | white | green phase | high peak |
| 1411-1412 | 4-5 | destructive mid | white | alternating | high peak |
| 1413-1414 | 6-7 | destructive mid | white | alternating | high peak |
| 1415-1416 | 8-9 | destructive mid | white | alternating | high peak |
| 1417-1418 | 10-11 | destructive late | white | alternating | high peak |
| 1419-1420 | 12-13 | destructive late | white | alternating | high peak |
| 1421-1422 | 14-15 | destructive end | white | alternating; no pulse after 1422 | high peak |
| 1423-1430 | 16-23 | decline | yellow | no destructive lane pulse | large to moderate |
| 1431-1439 | 24-32 | decline | yellow | no destructive lane pulse | moderate to low |
| 1440-1455 | 33-48 | flat/minimum region | yellow | no destructive lane pulse | minimum/low |
| 1456-1461 | 49-54 | minimum/early rebuild | yellow | no destructive lane pulse | low, beginning rebuild |
| 1462-1472 | 55-65 | rebuild | yellow | no destructive lane pulse | rising |
| 1473-1478 | 66-71 | late rebuild/context | yellow | no destructive lane pulse | late rebuild toward next peak |
| 1479-1496 | adjacent context | rebuild/context | yellow/occasional context | no confirmed new destructive run | rebuild/rotation context |
| 1497-1498 | adjacent context | next destructive/context evidence | white in visible Pulsar glyph | alternating candidate | rising/peak context |

The table excludes the player, score, and unrelated enemy movement. It describes only Pulsar glyph, affected settled lane presentation, and deformation appearance visible in the authorized sequence.

## Representative frame mapping

| MAME frame | Observed C# semantic phase | Expected glyph | Expected lane color | Deformation |
|---|---|---|---|---|
| 1407 | destructive start | white | phase 0, white | peak |
| 1409 | early destructive | white | phase 2, green | peak |
| 1412 | destructive | white | alternating | peak |
| 1422 | destructive end | white | final alternating phase | peak |
| 1423 | first safe update after the observed pulse | yellow | none | decline begins |
| 1456-1461 | flat/minimum region | yellow | none | flat/low |
| 1462 | rebuild | yellow | none | rebuilding |
| 1478 | late rebuild/context | yellow | none | late rebuild |

The implementation uses the safer semantic orientation:

- cycle index 0: first safe update;
- cycle indices 1-55: safe/decline/flat/rebuild-to-safe region;
- cycle indices 56-71: destructive interval;
- cycle index 71 is the final hazard update;
- wrap begins a new 72-update cycle;
- lane phase index is reset to 0 at index 56.

This is distinct from the visually selected segment's MAME destructive-first listing. It is an explicit candidate orientation for the 72-update implementation, not a claim that the MAME sequence establishes that exact orientation.

## Prior C# rendering defect

Before this change, Level 200 used:

- a one-half-cycle sine oscillator for `PulseZh`;
- one nominal cycle spanning the total 72/181 update value;
- `Pulsing` at the safe/hazard boundary;
- white Pulsar glyphs during hazard;
- lane alternation based on `PulsePhase % 8`, yielding a four-update color hold rather than a confirmed two-update hold;
- candidate defaults of 181 cycle updates and 39 hazard updates.

The sine profile could peak near the wrong phase, did not provide the observed flat/minimum interval as a stable state, and was not explicitly coupled to a piecewise arcade-observed deformation profile.

## Implemented deformation profile

Level 200 now uses a concise, deterministic piecewise profile normalized to the configured cycle duration:

1. safe decline from full previous peak toward flat;
2. a flat/minimum interval;
3. rebuilding begins in the latter cycle interval;
4. the full peak is reached and held across the latter half of the hazard;
5. the cycle wraps to the next decline.

The implementation scales the safe decline and flat regions with configured cycle/safe durations; the hazard rebuild occupies the first half of the hazard and full peak holds for the latter half. It does not create an independent oscillator. Production pulse clocks and curves remain unchanged.

## Rendering and policy changes

- Added [PulsarPresentationPolicy.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Rendering/PulsarPresentationPolicy.cs) with:
  - safe glyph yellow;
  - destructive glyph white;
  - lane pair white/green;
  - two-update lane hold;
  - settled-lane eligibility;
- Updated [VectorRenderer.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Rendering/VectorRenderer.cs) to apply the policy only to development-only Level 200.
- Updated [TempestGame.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/TempestGame.cs) to expose cycle index, normalized position, deformation amount, lane hold index, and a shared piecewise profile.
- Updated [Pulsar.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Gameplay/Pulsar.cs) lane-flip blocking remains integrated with destructive hazard state.
- Candidate defaults are 72/16/1.0. Existing explicit overrides remain available and recording metadata remains authoritative.

## Recording and playback

The startup, recording, visible playback, and headless playback paths preserve exact fixed-step cycle/hazard values and audio rate. Candidate defaults apply only when omitted for development-only Level 200 startup; stored recording metadata is not replaced.

## Validation

### Focused validation

PASS:

- 22/22 Level 200 Pulsar diagnostic tests;
- candidate timing/cardinality;
- glyph policy;
- lane cadence;
- first-Pulsar initialization;
- settled/mid-flip lane eligibility;
- representative headless diagnostic configurations.

### Full validation

PASS:

- full solution suite: 2636/2636 tests;
- clean non-incremental Release build: 0 warnings, 0 errors;
- `git diff --check`: PASS.

A build/test pass does not establish visual acceptance.

## Source and test files changed

- [DebugController.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Debug/DebugController.cs)
- [GameplayStartupConfiguration.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Debug/GameplayStartupConfiguration.cs)
- [GameplayRecordingFile.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Debug/GameplayRecordingFile.cs)
- [Program.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Program.cs)
- [PulsarPresentationPolicy.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Rendering/PulsarPresentationPolicy.cs)
- [VectorRenderer.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Rendering/VectorRenderer.cs)
- [TempestGame.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/TempestGame.cs)
- [Level200PulsarDiagnosticTests.cs](/C:/Users/nrnob/source/repos/Tempest/tests/Tempest.Game.Tests/Level200PulsarDiagnosticTests.cs)
- [implementation prompt](/C:/Users/nrnob/source/repos/Tempest/AI-Logs/Prompts/2026-12-09-level200-pulsar-full-cycle-rendering-color-fidelity-implementation-prompt.md)

## Manual acceptance

Manual acceptance: `PENDING`.

Do not launch interactive Tempest or MAME through Copilot.

Live command:

```text
dotnet run --project src/Tempest.Game -- --start-level 200 --lives 20 --pulsar-cycle-ms 1200 --pulsar-hazard-ms 266.667 --pulsar-audio-rate 1
```

Recording command:

```text
dotnet run --project src/Tempest.Game -- --start-level 200 --lives 20 --pulsar-cycle-ms 1200 --pulsar-hazard-ms 266.667 --pulsar-audio-rate 1 --record-gameplay .\Temp\GameplayRecordings\lvl-17-rendering.json
```

Playback command:

```text
dotnet run --project src/Tempest.Game -- --playback-file .\Temp\GameplayRecordings\lvl-17-rendering.json
```

Manual checklist:

- safe Pulsars are yellow;
- destructive Pulsars are white;
- settled lane lines alternate white/green for two updates;
- one full deformation peak occurs per cycle;
- peak is in the destructive interval;
- a completely flat/minimum state occurs once;
- rebuilding moves toward the next peak;
- audio completes with the 16-update visual/destructive pulse;
- movement becomes safe after the pulse;
- settled Pulsars do not flip during the pulse;
- mid-flip Pulsars remain non-destructive;
- live record and playback present the same cycle.

No production Level 17 timing or rendering acceptance is reported.

## Final Git state

- HEAD: `f9ed24debfa44e1ee309a160c6521f087589251e`;
- branch: `master`;
- tracking: `origin/master`;
- no files were staged;
- no commit or push was performed;
- unrelated pre-existing worktree changes were preserved;
- this implementation and paired AI records remain unstaged.

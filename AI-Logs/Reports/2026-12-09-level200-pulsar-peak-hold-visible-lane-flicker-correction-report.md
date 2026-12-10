# Level 200 Pulsar Peak-Hold and Visible Lane-Flicker Correction Report

Date: 2026-12-09

## Executive summary

Implemented the two requested DEVELOPMENT-ONLY Level 200 presentation corrections:

- Pulsar deformation reaches full peak at destructive hazard update 0 and remains exactly at full peak for all 16 candidate hazard updates.
- Level 200 Pulsar lane-pulse rendering now submits the pulse overlay from the last lane/rail pass, preserving the existing two-update white/green cadence and preventing ordinary rail passes from masking it.

Manual acceptance remains PENDING. No interactive game or MAME launch was performed.

## Starting state and authority

- Task class: small DEVELOPMENT-ONLY correction/bugfix.
- Level 200 remains direct-start only; production Levels 1-99 remain frozen.
- Candidate timing remains 72 cycle updates, 16 hazard updates, and audio rate 1.0.
- Newly confirmed MAME behavior supplied by Neal:
  - full deformation peak on the first destructive frame;
  - peak held through the complete destructive interval;
  - normal spatial movement continues;
  - glyph remains white;
  - settled lane borders alternate white/green;
  - first safe update returns the glyph to yellow and restores ordinary lane borders.
- The Level 200 candidate timing and 72/16 mapping remain DEVELOPMENT-ONLY translations pending manual acceptance.

## Manual findings recorded

Neal reported that the overall Level 200 candidate is close but identified two defects:

1. The deformation rebuilt through the first half of the hazard and reached full peak only later.
2. The intended lane-border alternation was not perceptibly visible during manual gameplay, despite automated policy coverage.

Neal also confirmed the Level 17 MAME destructive-pulse behavior described above and supplied it as ARCADE-OBSERVED evidence.

## Pre-fix final-renderer reproduction

The prior implementation exposed a policy seam that computed and submitted white/green rail overlays, but the automated coverage did not prove that the intended submissions remained the final rail submissions. Its draw-frame order submitted `DrawPulsingLaneBoundaries` immediately after `DrawTube`, before player, Pulsar, destruction, and later presentation passes.

The production seam now has focused capture coverage that combines:

- ordinary `DrawTube` rail submissions;
- `DrawPulsingLaneBoundaries` submissions;
- settled Pulsar lane eligibility;
- final lane-boundary index matching.

The first visible-loss risk was the integration order: lane pulse submissions were not guaranteed to remain the last rail pass through the renderer. The correction moved the pulse-overlay pass to the last lane/rail pass before HUD/frame completion.

## Deformation correction

`ResolveLevel200Deformation` now:

- declines once during the safe portion;
- reaches and holds zero for one flat/minimum region;
- rebuilds once toward full peak;
- reaches full peak exactly at hazard entry;
- holds exactly `12f` for every one of 16 default hazard updates;
- leaves peak on the first update after the hazard by wrapping to the safe decline profile;
- does not create a second oscillator or peak.

Pulsar movement is unchanged. `UpdatePulsars` continues to update height, state, direction, flips, and lane pursuit while `PulseZh` remains fixed at peak.

## Lane-flicker correction

The existing Level 200 policy remains:

- safe glyph yellow;
- destructive glyph white;
- lane phase 0-1 white;
- lane phase 2-3 green;
- lane phase 4-5 white;
- lane phase 6-7 green;
- lane phase 8-9 white;
- lane phase 10-11 green;
- lane phase 12-13 white;
- lane phase 14-15 green.

The two full-depth boundaries for each settled lane receive the same candidate color. Multiple landed Pulsars resolve through the shared pulse phase. Mid-flip Pulsars remain excluded by existing settled-lane eligibility.

`VectorRenderer` now submits `DrawPulsingLaneBoundaries` after ordinary tube, Blaster, Super Zapper, enemy, player, and destruction passes so the white/green rail submissions remain final.

## Files changed

- [TempestGame.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/TempestGame.cs)
- [VectorRenderer.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Rendering/VectorRenderer.cs)
- [Level200PulsarDiagnosticTests.cs](/C:/Users/nrnob/source/repos/Tempest/tests/Tempest.Game.Tests/Level200PulsarDiagnosticTests.cs)
- [prompt record](/C:/Users/nrnob/source/repos/Tempest/AI-Logs/Prompts/2026-12-09-level200-pulsar-peak-hold-visible-lane-flicker-correction-prompt.md)

## Validation

PASS:

- focused Level 200 Pulsar suite: 25/25 tests;
- affected renderer/recording selection: 129/129 tests;
- full solution suite: 2639/2639 tests;
- fresh non-incremental Release rebuild: 0 warnings, 0 errors;
- `git diff --check`.

Production-path coverage includes:

- first complete safe initialization;
- hazard entry;
- 16-update peak hold;
- lane phase submissions;
- hazard end and safe restoration;
- multiple natural Pulsars;
- mid-flip exclusion;
- player/tube/Pulsar rendering seam;
- recording startup and headless playback regressions.

## Recording and playback

No recording values or round-trip semantics were changed. Existing recording/playback tests remain green. Test-managed fixtures only were used; protected Neal recordings were not read or overwritten.

## Frozen Levels 1-99

No production Level 17 or Levels 1-99 pulse timing, glyph, deformation, palette, or rendering behavior was changed. The final overlay-pass move is gated through existing Level 200 Pulsar/approach conditions and does not reorder production-level rail submission logic.

The previous report remains historical: it reported a candidate implementation that rebuilt through the hazard. This correction supersedes that specific deformation finding only.

## Manual acceptance

Manual validation remains PENDING.

Live command:

```text
dotnet run --project src/Tempest.Game -- --start-level 200 --lives 20 --pulsar-cycle-ms 1200 --pulsar-hazard-ms 266.667 --pulsar-audio-rate 1
```

Neal's manual checklist remains:

1. safe Pulsars are yellow;
2. pulse start is already at full deformation peak;
3. peak remains visually unchanged throughout the destructive pulse;
4. Pulsar spatial movement continues;
5. glyph remains white during the pulse;
6. settled lane borders visibly alternate white/green;
7. two-update candidate cadence remains perceptible;
8. lane remains destructive during the pulse;
9. safe update immediately restores yellow and ordinary rails;
10. recording/playback reproduce the presentation.

The yellow/white transition fade is not implemented and remains deferred. No intermediate palette values were introduced.

## Git disposition

- no staging;
- no commit;
- no push;
- no interactive game or MAME launch.

# Level 200 Pulsar Solid-White Lane Diagnostic Report

Date: 2026-12-09

## Executive summary

The Level 200 development-only lane presentation experiment now resolves every
destructive hazard update to solid white. Alternation is disabled only for
Level 200. The policy retains its existing green phase field and infrastructure
for later restoration, but `ResolveLanePulseColor` now always returns the
Level 200 first/white lane color.

Automated validation establishes that the white policy reaches the final
Pulsar lane-boundary submission seam. Manual perception remains PENDING.

This solid-white mode is a diagnostic experiment, not the final MAME fidelity
target. The previous white/green target remains the intended later restoration.

## Prior manual finding

Neal manually tested the previous Level 200 correction and reported that no
perceptible lane-border flicker or destructive-lane color change was visible,
despite automated final-submission coverage. This finding remains the reason
for the solid-white diagnostic and is not a reason to change the two-update
cadence globally.

## Narrow source change

Changed only:

- `PulsarPresentationPolicy.ResolveLanePulseColor`

The method now validates the hazard phase index and returns
`FirstLanePulseColor`, which is `Color.White` for `PulsarPresentationPolicy.Level200`.
The existing `AlternatingLanePulseColor` and phase infrastructure remain intact
and harmless for later restoration.

No production Level 17 policy or production Level 1-99 rendering behavior was
changed.

## Alternation and renderer evidence

For hazard indices 0 through 15, the policy and final submission tests require
`Color.White`. No green destructive-lane result is accepted. The existing
`VectorRenderer.DrawPulsingLaneBoundaries` submission remains the last lane/rail
pass before frame completion.

The affected settled Pulsar lane boundaries are its exact occupied lane
boundaries: lane index `EdgeIndex` and `NextEdge(EdgeIndex)`. Only fully landed,
eligible Pulsars are included. Mid-flip, lane-pause, and flipping state are
excluded by `PulsarPresentationPolicy.IsSettledLaneEligible`.

Synthetic two-Pulsar and three-Pulsar renderer cases verify two white
boundaries per owned lane and no extra overlay actor count. The first safe
update submits no Pulsar lane overlay, restoring ordinary tube presentation.

## Deformation, timing, and glyph preservation

The existing Level 200 deformation behavior is unchanged:

- full peak on destructive hazard update 0;
- full peak held for all 16 hazard updates;
- spatial movement continues;
- first safe update leaves the peak;
- the existing global one-cycle deformation profile remains unchanged.

Timing remains:

- 72 cycle updates;
- 16 hazard updates;
- 56 safe updates;
- nominal 1200 ms cycle;
- nominal 266.667 ms hazard;
- audio rate 1.0.

Safe glyph is yellow and destructive glyph is white. This change does not alter
that glyph transition model.

## Recording and playback

No recording schema or persisted timing fields were changed. Visible and
headless playback continue through the existing startup and deterministic
fixed-step reconstruction paths. The solid-white lane policy is state-derived
and therefore reconstructable without a framebuffer or schema extension.

Protected Neal recordings were not read or overwritten. Test recordings and
generated test output remain test-managed.

## Validation

PASS:

- focused Level 200 solid-white and diagnostic suite: 26/26 tests;
- full solution suite: 2640/2640 tests;
- fresh non-incremental Release build: 0 warnings, 0 errors;
- `git diff --check`.

Coverage includes policy resolution for indices 0-15, final renderer
submissions, two-Pulsar and three-Pulsar boundaries, mid-flip exclusion,
deformation peak hold, safe restoration, recording/playback, and existing
Level 200 runtime smoke paths.

## Frozen Levels 1-99 evidence

The source change is gated to `PulsarPresentationPolicy.Level200` and affects
no production level. The full suite includes existing frozen production
contracts and passed unchanged. Production Level 17 lane alternation,
presentation, timing, and palette behavior were not modified.

## Manual handoff

Live diagnostic command:

```text
dotnet run --project src/Tempest.Game -- --start-level 200 --lives 20 --pulsar-cycle-ms 1200 --pulsar-hazard-ms 266.667 --pulsar-audio-rate 1
```

Existing recording forms remain:

```text
dotnet run --project src/Tempest.Game -- --record-gameplay .\Temp\GameplayRecordings\lvl-200-solid-white.json --start-level 200 --lives 20 --pulsar-cycle-ms 1200 --pulsar-hazard-ms 266.667 --pulsar-audio-rate 1
dotnet run --project src/Tempest.Game -- --playback-file .\Temp\GameplayRecordings\lvl-200-solid-white.json
dotnet run --project src/Tempest.Game -- --headless-playback .\Temp\GameplayRecordings\lvl-200-solid-white.json --json
```

Manual result: **PENDING**

Neal should answer only:

**During the unsafe/destructive interval, do the affected Pulsar lane borders
now become clearly and continuously white?**

Secondary checks: white Pulsar glyph during hazard, fixed deformation peak,
continued Pulsar movement, first safe update restores yellow glyph and ordinary
borders, and unrelated lanes remain ordinary.

## Git disposition

- no staging;
- no commit;
- no push;
- no interactive Tempest launch;
- no MAME launch.

The implementation leaves substantial pre-existing tracked and untracked
worktree state untouched except for the narrow diagnostic source/test changes
and this prompt/report pair.

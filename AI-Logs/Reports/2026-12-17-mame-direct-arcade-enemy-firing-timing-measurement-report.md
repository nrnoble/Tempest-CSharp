# Tempest MAME MCP: Direct Arcade Enemy-Firing Timing Measurement

Date: 2026-12-17

Result: **MEASUREMENT SUCCESSFUL WITH HARVEST-FRAME LIMITATION**

## Executive result

One bounded recorded-input `tempest2` run captured 5,810 events with zero
dropped events. Active `state_04` execution was approximately **27.32 Hz**
over completed Levels 1-3. This is statistically consistent with the nominal
27.34375 Hz ROM timebase and materially different from the C# accepted 20 Hz
shared opportunity cadence.

The exact per-hit emulated timestamp remains unavailable: event
`harvest_emu_time_s` and `harvest_frame` are harvest-time observations, not
instruction-accurate hit timestamps. The cadence is therefore a defensible
aggregate-frame measurement, not a claim about exact individual intervals.

## Starting state and scope

- Tempest branch/worktree: `master` at `f782218a14170f94109bd0953c74c1834263960c`.
- The Tempest worktree already contained numerous tracked and untracked
  changes. They were preserved; no C# or production MAME source was edited.
- MAME MCP repository: clean `master` at
  `77a432d6d818c265a136e091e842c34a624350f0`, exactly the accepted commit
  named by the task.
- No tests, commit, push, ROM/recording/EAROM changes, screenshots, or video
  analysis were performed.

## Environment and capture

- MAME: 0.289
- Driver: `tempest2`
- CPU: `:maincpu` (MOS 6502)
- Recording:
  `C:\Users\nrnob\Downloads\MAME089\inp\MCP-TestFile1.inp`
- Automatic EAROM seeding: succeeded; source unchanged
- Session: `s1797578080-248217`
- Run: `tempest2-20261217-231440-31c848`
- Experiment: `exp-s1797578080-248217-001`
- Host duration: 107.467 seconds
- Playback emulated interval: frame 0 through frame 6069,
  101.1666667 seconds
- Completion: natural `playback_completed`, exit code 0
- Event count: 5,810 observed/captured, 0 dropped, 0 evidence errors
- Cleanup: all four breakpoints cleared and verified

The single multi-location capture sampled four hit-time bytes on every event:
`$0000`, `$0005`, `$0046`, and `$0048`.

## Breakpoint meanings

| Location | Meaning | Active events |
|---|---|---:|
| `$970B` | `state_04` active gameplay-pass entry | 2,116 |
| `$A2A6` | shared `enm_shoot` routine entry | 2,116 |
| `$A2CC` | eligible random firing trial | 1,191 |
| `$A2F9` | successful enemy-projectile allocation | 65 |

The `$970B` and `$A2A6` counts are exactly equal and paired in event order:
`enm_shoot` executes once for every captured normal `state_04` pass.

## Active-play validation

**MEASURED:** active events satisfied all four required conditions:

```text
$0000 == $04
($0005 & $80) != 0
($0005 & $40) != 0
$0048 > 0
```

All active samples had `$0005=$C0`. The 90 initial `state_04` samples had
`$0005=$00` and therefore were excluded as attract-mode execution.

Within Levels 1-3, one 55-frame gap coincided with a one-life decrement and no
`state_04` execution:

| Displayed level | Pre-gap lives | Post-gap lives | Excluded gap |
|---:|---:|---:|---:|
| 1 | 5 | 4 | 55 frames |
| 2 | 4 | 3 | 55 frames |
| 3 | 3 | 2 | 55 frames |

These reconstruction intervals, the 217-frame initial attract-to-player gap,
and the 250-262 frame between-level gaps were excluded from active
denominators.

## Active Level 1-3 measurements

Cadence below uses recurring active intervals: the sum of frame spans inside
each contiguous active `state_04` segment, divided by 60. For the shared
routine cadence, the interval estimate uses the number of inter-hit
intervals, avoiding a first/last boundary bias.

| Displayed level | Active duration | `$A2A6` calls | Routine cadence | `$A2CC` trials | Trial rate | `$A2F9` allocations | Allocation rate |
|---:|---:|---:|---:|---:|---:|---:|---:|
| 1 | 19.6833 s | 540 | 27.33 Hz | 491 | 24.94/s | 17 | 0.864/s |
| 2 | 32.0667 s | 879 | 27.35 Hz | 502 | 15.65/s | 28 | 0.873/s |
| 3 | 22.7000 s | 621 | 27.27 Hz | 175 | 7.71/s | 18 | 0.793/s |
| Combined 1-3 | 74.4500 s | 2,040 | **27.32 Hz** | 1,168 | 15.69/s | 63 | 0.846/s |

**DERIVED:** Level 4 entered late and supplied only 76 routine calls over
2.7333 seconds. Its interval cadence was 27.44 Hz with 23 trials and 2
allocations, but it is a partial, short sample and is not included in the
completed-level aggregate.

The active segment frame deltas were consistently 2 or 3 frames, which is
the expected frame-level pattern for a nominal 27.34375 Hz routine on a
60 Hz display clock. Exact individual timing variation is **NOT MEASURED**
because the MCP does not store the emulated clock at breakpoint execution.

## C# comparison

**DERIVED:** The completed-level aggregate of 27.32 Hz differs from:

| Reference | Difference |
|---:|---:|
| 27.34375 Hz | -0.0234 Hz, approximately -0.086% |
| 20 Hz | +7.32 Hz, approximately +36.6% |

Thus the measured arcade shared routine cadence is directly compatible with
27.34375 Hz and not with 20 Hz.

This comparison is about **firing-routine opportunities**, which is the
quantity represented by C#'s `EnemyFiringOpportunityScheduler`. It is not a
comparison of actual projectile frequency. Aggregate arcade allocations were
0.846/s for Levels 1-3 and depend on eligibility, cooldown, randomness, shot
capacity, population, and other level-specific behavior.

## Integrity classification

- **MEASURED:** event counts, exact event order, per-event hit-time active RAM
  values, level/lives identity, zero-drop status, and active-segment frame
  observations.
- **DERIVED:** active durations, routine/trial/allocation frequencies,
  Level 1-3 aggregate cadence, and comparison percentages.
- **INCONCLUSIVE:** exact sub-frame or individual hit-to-hit timing.
- **NOT MEASURED:** per-enemy firing behavior, Tanker/Spiker-specific
  intervals, or exhaustive firing statistics for all levels.

## Practical recommendation

Do not change production C# gameplay automatically from this task, because the
20 Hz default remains an explicitly accepted project translation. The direct
arcade evidence now supports a separate fidelity question: if C# intends the
shared enemy-firing opportunity clock to reproduce the ROM's `enm_shoot`
invocation cadence, 27.34375 Hz is the matching value. Any production change
still requires a separately authorized candidate, full relevant validation,
and Neal's manual gameplay acceptance.

## Raw evidence and final state

- Manifest:
  `C:\Users\nrnob\Tools\mame-mcp\runs\sessions\tempest2-20261217-231440-31c848\evidence\exp-s1797578080-248217-001\manifest.json`
- Events:
  `C:\Users\nrnob\Tools\mame-mcp\runs\sessions\tempest2-20261217-231440-31c848\evidence\exp-s1797578080-248217-001\events.jsonl`

The managed process ended cleanly and `stop_session` confirmed that no MAME
sessions remained. The source repositories remained uncommitted and
pre-existing work was preserved.

TEMPEST-END-MAME-ARCADE-ENEMY-FIRING-TIMING-MEASUREMENT

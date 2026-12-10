# Level 200 Restore White/Green Unsafe-Lane Pulse Alternation

## FAIL-CLOSED PRECHECK

Read this entire substantive task before taking any project or repository action.

Verify exactly one valid standalone completion token beginning with `TEMPEST-END-` appears on a line by itself and satisfies the current local `.github/copilot-instructions.md`.

If the check fails, STOP before any project or repository action.

Read and follow the current local project instructions.

# Task class

**TINY LEVEL-200-ONLY PRESENTATION CHANGE.**

The underlying Level 200 Pulsar lane-eligibility regression is now manually confirmed fixed.

Neal reports that Level 200 again plays as expected:

- below-rim eligible Pulsars correctly produce unsafe-lane presentation;
- affected longitudinal lane boundaries visibly turn white;
- affected near/top rim connector disappears;
- safe state restores normal presentation;
- current timing, deformation, audio, movement, and gameplay are working well.

Do not reopen or reinterpret any of that behavior.

The only requested change is:

> During the destructive pulse, alternate the two affected lane boundaries between white and green.

# Scope

Change only the Level 200 destructive-lane rail color selection.

Do not change:

- Pulsar eligibility;
- `Pulsar.IsLanePulsing`;
- height > 16 semantics;
- state eligibility;
- lateral-transition exclusion;
- near/top rim suppression;
- tube geometry;
- drawing path;
- draw ordering;
- deformation;
- cycle duration;
- hazard duration;
- audio;
- Pulsar glyph colors;
- movement;
- collision;
- lane selection;
- first-Pulsar safe cycle;
- death/re-entry;
- recording/playback;
- production Levels 1–99.

Do not stage, commit, or push.

Do not launch MAME.

A bounded live Level 200 launch/capture is authorized for visual verification.

# Current known-good Level 200 behavior

Preserve the currently accepted diagnostic foundation exactly.

Candidate/default timing remains:

- total cycle = 72 C# updates;
- destructive interval = 16 C# updates;
- safe interval = 56 C# updates;
- nominal cycle calibration = 1200 ms;
- nominal hazard calibration = approximately 266.667 ms;
- audio rate = 1.0.

Pulsar presentation remains:

- safe glyph = yellow;
- destructive glyph = white;
- full deformation peak at destructive start;
- full peak held throughout destructive interval;
- Pulsar spatial movement continues;
- near/top rim connector omitted for an eligible unsafe lane;
- connector restored immediately at pulse end.

Do not retune these values.

# Requested lane-color behavior

For Level 200 only, replace the temporary solid-white unsafe-lane diagnostic with:

**white -> green -> white -> green**

during the destructive interval.

Both longitudinal boundaries of each eligible unsafe Pulsar lane must use the same color simultaneously.

Do not independently phase the two boundaries.

Do not independently phase different Pulsars.

All eligible unsafe Pulsar lanes use one shared global color phase.

# Candidate cadence

Neal's MAME frame inspection indicates that each color appears to be held for approximately two extracted AVI frames before switching.

Use the current Level 200 16-update destructive interval as the candidate C# translation:

- hazard updates 0-1: white
- hazard updates 2-3: green
- hazard updates 4-5: white
- hazard updates 6-7: green
- hazard updates 8-9: white
- hazard updates 10-11: green
- hazard updates 12-13: white
- hazard updates 14-15: green

This is a DEVELOPMENT-ONLY candidate translation.

Neal does not require frame-perfect AVI-to-C# equivalence.

Manual perceptual acceptance remains authoritative.

# Phase ownership

Anchor the white/green phase directly to the shared Level 200 destructive-hazard index.

Do not use:

- wall clock;
- rendering frame count;
- an independent oscillator;
- `timectr`;
- per-Pulsar counters;
- random phase;
- audio playback position.

The first destructive update is white.

The phase resets at every destructive-pulse start.

This prevents drift.

# Safe state

Outside the destructive interval:

- do not render white/green Pulsar lane warning;
- ordinary existing Level 17/200 lane/tube colors remain visible;
- near/top rim connector is present;
- safe Pulsar glyph remains yellow.

At the first safe update following hazard update 15:

- alternation ends immediately;
- ordinary rail colors return;
- suppressed near/top rim connector returns.

No residual white/green update.

# Eligibility must remain untouched

The current manually accepted Level 200 eligibility rule remains authoritative.

Do not modify it.

An unsafe lane requires the current shared Level 17-style strict pulse foundation plus Level-200 lateral-transition exclusions.

Specifically preserve:

- below-rim eligible Pulsars above the current strict threshold can mark a lane unsafe;
- outer-rim arrival is not required;
- Climbing and Descending single-lane states remain eligible as currently implemented;
- RimPause remains eligible as currently implemented;
- LanePause remains excluded as currently implemented;
- Flipping remains excluded;
- FlippingWithoutClimb remains excluded;
- Terminal remains excluded.

Do not reinterpret "fully landed" again.

# Rim suppression remains untouched

The near/top rim connector suppression now works correctly.

Do not modify its predicate or rendering path.

During both white and green phases:

- affected near/top rim connector remains absent.

The connector must not flicker.

Only the two longitudinal boundaries alternate colors.

# Rendering architecture remains untouched

Use the current known-good Level 200 rendering path.

Do not:

- add another overlay;
- add another primitive resolver;
- reorder draw calls;
- duplicate the Level 17 renderer;
- modify the shared rail/rim architecture.

The only semantic change should be:

**current unsafe-lane color = solid white**

becomes:

**current unsafe-lane color = shared white/green phase**

Everything downstream remains the same.

# Preferred implementation point

Use the existing narrow Level-200 presentation color policy, such as `ResolveLanePulseColor`, if that is still the authoritative color-selection seam.

If recent cleanup changed the authoritative seam, identify the current equivalent and modify only that color decision.

Do not resurrect obsolete experimental mechanisms.

# Production Level 17 remains frozen

Do not change Level 17's existing pulse-color behavior.

Do not copy Level 200's diagnostic alternation into production Level 17 in this task.

Level 17 remains an engineering/visual reference only.

Production Levels 1–99 remain unchanged.

# Automated tests

## Exact 16-update color sequence

For Level 200, verify:

- 0 -> white
- 1 -> white
- 2 -> green
- 3 -> green
- 4 -> white
- 5 -> white
- 6 -> green
- 7 -> green
- 8 -> white
- 9 -> white
- 10 -> green
- 11 -> green
- 12 -> white
- 13 -> white
- 14 -> green
- 15 -> green

First safe update:

- no pulse-lane alternation;
- ordinary color restored.

## Multiple Pulsars

Verify two or three simultaneous eligible Pulsars:

- all unsafe lanes use the same phase;
- all corresponding lane boundaries switch together;
- no per-Pulsar phase offset.

## Shared boundaries

If adjacent eligible Pulsar lanes share one physical boundary:

- render the shared physical boundary once;
- use the current global white/green phase;
- do not create conflicting duplicate colors.

## Mid-flip exclusions

Verify currently ineligible lateral-transition states do not receive white/green lane presentation.

Do not change state eligibility while writing these tests.

## Rim suppression

Verify near/top rim connector remains suppressed through:

- white phase;
- green phase.

Verify it returns only when the destructive pulse ends.

# Live framebuffer verification

This is mandatory because previous rendering work demonstrated that internal tests alone are insufficient.

After a fresh Release build:

1. use the established bounded live-UI observability tools;
2. find a Level 200 destructive interval with an eligible below-rim Pulsar;
3. capture consecutive real final-framebuffer images spanning at least:
- one white phase;
- following green phase;
- following white phase.

Prefer exact destructive indexes such as:

- hazard index 0 or 1;
- hazard index 2 or 3;
- hazard index 4 or 5.

For every capture record:

- simulation tick;
- hazard index;
- Pulsar lane;
- Pulsar height;
- Pulsar state;
- expected color;
- screenshot path/hash.

# Required actual-image validation

VSC must inspect the real captured PNGs.

Confirm visually and/or with bounded pixel sampling that:

- first captured unsafe lane is white;
- following captured unsafe lane is green;
- following captured unsafe lane returns white;
- the same physical lane boundaries are being inspected;
- near/top rim connector remains absent in each destructive capture;
- unrelated lanes retain ordinary presentation.

Do not report the task ready merely because `ResolveLanePulseColor` returns alternating values.

Actual framebuffer evidence is required.

# Safe-state capture

Also capture the first safe state after a destructive interval if practical.

Confirm:

- ordinary rail color returns;
- near/top rim connector returns;
- Pulsar glyph is yellow;
- no white/green lane pulse remains.

# Recording/playback

Preserve recording/playback completely.

Run existing Level 200 round-trip tests.

Visible playback must reproduce the same white/green lane phase at the same recorded cycle boundary.

Headless playback must retain identical deterministic hazard phase.

Do not modify recording schema.

Do not overwrite Neal's recordings.

# Runtime smoke

Run the existing Level 200 smoke through:

- first safe cycle;
- destructive white phase;
- destructive green phase;
- next white phase;
- pulse end;
- safe restoration;
- multiple Pulsars where available;
- lane flips and exclusions;
- death/re-entry;
- recording/playback restoration.

# Manual handoff

Do not require Neal to determine whether the implementation reached the actual framebuffer. VSC must establish that first.

After successful live framebuffer validation, provide:

`dotnet run --project src/Tempest.Game -- --start-level 200 --lives 20 --pulsar-cycle-ms 1200 --pulsar-hazard-ms 266.667 --pulsar-audio-rate 1`

and the current record/playback commands.

Ask Neal to judge only:

1. Is white/green flicker now clearly visible during destructive pulses?
2. Does the cadence look reasonably like MAME?
3. Do lane rails return to normal immediately after pulse?
4. Does the near/top rim remain absent throughout the pulse?
5. Does everything else still play as expected?

Manual acceptance remains pending.

# Required records

Save:

`AI-Logs/Prompts/2026-12-09-level200-restore-white-green-unsafe-lane-alternation-prompt.md`

Create:

`AI-Logs/Reports/2026-12-09-level200-restore-white-green-unsafe-lane-alternation-report.md`

The report must include:

- Neal's manual confirmation that the underlying regression is fixed;
- exact narrow source change;
- authoritative color-selection seam;
- 16-update candidate sequence;
- proof eligibility was not changed;
- proof rim suppression was not changed;
- source and tests changed;
- automated validation;
- live capture ticks/hazard indexes;
- screenshot paths/hashes;
- VSC's actual-image findings for white -> green -> white;
- safe-state restoration evidence;
- recording/playback regression;
- production Levels 1–99 protection;
- manual commands;
- manual acceptance PENDING;
- no staging, commit, or push.

# Validation

Run bounded:

1. focused color-policy tests;
2. 16-update sequence tests;
3. multiple-Pulsar shared-phase tests;
4. shared-boundary tests;
5. mid-flip exclusion regression;
6. rim suppression regression;
7. Level 200 focused suite;
8. recording/playback regression;
9. fresh non-incremental Release build;
10. bounded real-UI white/green/white capture;
11. actual PNG inspection;
12. Level 17 focused regression;
13. production Levels 1–99 frozen regression selection;
14. full solution suite;
15. `git diff --check`.

# Stop conditions

Stop when:

1. only the Level 200 unsafe-lane color selection changed;
2. candidate cadence is white x2 / green x2 throughout the 16-update hazard;
3. all eligible Pulsar lanes share one global phase;
4. current eligibility is unchanged;
5. current rim suppression is unchanged;
6. actual final framebuffer captures visibly prove white -> green -> white;
7. safe framebuffer restores ordinary lane presentation;
8. timing/deformation/audio remain unchanged;
9. recording/playback remains intact;
10. Level 17 remains unchanged;
11. production Levels 1–99 remain unchanged;
12. required validation passes;
13. paired records are complete;
14. Neal receives the manual retest command.

Do not change eligibility.

Do not change rendering architecture.

Do not implement yellow/white transition fading.

Do not propagate this to production Level 17.

Do not commit or push.

TEMPEST-END-LEVEL200-RESTORE-WHITE-GREEN-UNSAFE-LANE-ALTERNATION-COMPLETE
# Level 200 Pulsar Peak-Hold and Visible Destructive-Lane Flicker Correction

## FAIL-CLOSED PRECHECK

Read this entire task before any project or repository action.

Verify exactly one valid standalone `TEMPEST-END-...` completion token appears on a line by itself under the current `.github/copilot-instructions.md`.

Read and follow the current local project instructions.

If preflight fails, STOP before project/repository action.

# Task class

**SMALL DEVELOPMENT-ONLY CORRECTION / BUGFIX.**

Correct only two manually demonstrated Level 200 presentation defects:

1. Pulsar deformation is not at full peak for the entire destructive interval.
2. The intended white/green destructive-lane rail alternation is not visibly appearing during real manual gameplay.

Do not redesign the Pulsar timing system.

Do not redo the palette.

Do not change production Levels 1–99.

Do not stage, commit, or push.

Do not launch interactive Tempest or MAME.

# Current manual result

Neal manually tested the current Level 200 rendering candidate.

Overall progress is good.

The current candidate timing is close to MAME:

- total cycle candidate: 1200 ms / 72 C# fixed updates;
- destructive interval candidate: approximately 266.667 ms / 16 C# fixed updates;
- audio rate: 1.0.

Neal is not requiring literal frame-perfect C# equivalence to AVI/MAME frames.

The 72/16 mapping remains a DEVELOPMENT-ONLY candidate translation pending final manual acceptance.

# Newly confirmed MAME destructive-pulse behavior

Neal rechecked Level 17 in MAME.

For the entire MAME destructive pulse:

- the Pulsar rendering is already at **full deformation peak on the first destructive frame**;
- the Pulsar remains at full deformation peak for the complete destructive interval;
- the Pulsar itself continues normal spatial movement while its deformation remains at peak;
- therefore "hold at peak" applies only to Pulsar deformation/shape, not movement;
- the Pulsar glyph remains white;
- the fully landed Pulsar's lane remains destructive;
- the affected lane borders alternate white/green;
- once the destructive interval ends, the Pulsar becomes yellow and the lane borders immediately return to their ordinary Level 17/200 color scheme.

Treat this as new ARCADE-OBSERVED behavior supplied by Neal.

# Important terminology

Neal uses "frames" when describing MAME because the evidence was extracted from an AVI recording.

Do not claim that one MAME AVI frame is necessarily identical to one C# simulation update.

The current 72-update / 16-update C# translation is close and useful for calibration, but exact frame equivalence is not required.

Do not reopen timing calibration merely because the source evidence is described in AVI frames.

# Defect 1: deformation enters hazard below full peak

The current implementation report says the Level 200 piecewise deformation profile uses:

- safe decline;
- flat/minimum;
- rebuild;
- rebuild through the first half of the hazard;
- full peak only during the latter half of the hazard.

That conflicts with Neal's MAME observation.

Correct Level 200 so:

**On the first destructive update, Pulsar deformation is already at full peak.**

Then:

**Hold exactly that full-peak deformation for every destructive update.**

For the current 16-update candidate hazard:

- hazard update 0: full peak;
- hazard updates 1 through 15: same full peak;
- first safe update after hazard: leave the peak and begin the next safe deformation progression.

Do not freeze Pulsar movement.

Pulsar:

- height/depth movement;
- ordinary eligible state updates;
- player-relative behavior already established;
- other spatial movement

must continue normally where current gameplay allows.

Only the deformation/arch presentation is held at peak.

# Safe-cycle deformation

Preserve the currently improved one-cycle model outside the hazard:

- exactly one rendering cycle per global cycle;
- one decline;
- one flat/minimum region;
- one rebuild;
- one full peak per cycle.

Adjust the safe rebuild so it reaches full peak **before or exactly at hazard entry**, never halfway through the hazard.

Do not introduce another oscillator.

Do not create a second peak.

Do not redesign vector geometry.

# Defect 2: no visible lane flicker in manual gameplay

Neal reports:

> No flickering is perceptible on the Pulsar lane borders while the lane is unsafe.

This is a manual-validation failure even though automated policy tests passed.

The previous report claims Level 200 should submit a two-update:

**white, white, green, green, repeat**

lane-border sequence during the 16-update destructive interval.

Do not immediately change that cadence.

First reproduce and trace why this policy is not visible through the actual production renderer.

# Required renderer-path reproduction

Before changing the rendering integration, construct the smallest headless/production-path reproduction that inspects the **actual final line submissions** for a fully landed Level 200 Pulsar lane during the destructive interval.

Do not test only `PulsarPresentationPolicy`.

For consecutive destructive updates, capture the final submitted colors for the two full-depth rails/boundaries belonging to the Pulsar lane.

The reproduction must establish what the real renderer submits at:

- hazard update 0;
- hazard update 1;
- hazard update 2;
- hazard update 3;
- and enough subsequent updates to cover the complete 16-update hazard.

Expected candidate pattern:

- updates 0-1: white;
- updates 2-3: green;
- updates 4-5: white;
- updates 6-7: green;
- updates 8-9: white;
- updates 10-11: green;
- updates 12-13: white;
- updates 14-15: green.

If the actual final submissions already alternate correctly, trace whether another later draw pass submits ordinary rails over them or otherwise visually masks them.

Identify the first point where the intended color is lost.

# Potential integration causes to inspect

Without assuming one is the cause, inspect:

- Pulsar lane eligibility predicate;
- full-landed versus mid-flip determination;
- lane-height/pulse-region eligibility;
- rail indices selected;
- whether the correct two longitudinal lane boundaries are being targeted;
- ordinary tube drawing order;
- Blaster occupied-lane highlight precedence;
- Super Zapper precedence;
- Pulsar overlay drawing order;
- whether ordinary rails are redrawn after the pulse overlay;
- whether the current Level 200 palette policy returns colors but those colors never reach final draw submission;
- whether white and green submissions exist but are masked by another color pass;
- whether both lane boundaries actually receive the candidate color.

Do not rebuild the Level 17 palette.

# Color scope

The existing Level 17/200 color scheme remains authoritative.

This correction uses existing colors only.

For Level 200:

- safe Pulsar glyph: existing yellow;
- destructive Pulsar glyph: existing white;
- destructive lane rail pair: existing white + existing green;
- ordinary safe lane rails: existing Level 17/200 normal color scheme.

Do not:

- derive RGB values from screenshots;
- create new palette colors;
- recalibrate red tube color;
- change Blaster colors;
- change unrelated entity colors;
- investigate later palette blocks;
- implement later Pulsar color pairs.

# Lane flicker acceptance target

During an eligible destructive pulse, the Pulsar lane boundaries must visibly change from their ordinary safe color scheme and alternate:

**white ↔ green**

at the current two-update candidate cadence.

Neal expects this to be perceptibly flickering during gameplay.

We are not yet changing the cadence based merely on the absence of current visible flicker.

First make the intended two-update alternation genuinely reach the visible renderer.

After manual play, Neal will decide whether the cadence itself needs adjustment.

# Settled-lane eligibility

Preserve:

- only a fully landed Pulsar may make a lane destructive;
- mid-flip Pulsar remains non-destructive;
- mid-flip Pulsar does not receive destructive lane-border presentation;
- a settled Pulsar does not begin a new lane flip during an active destructive interval.

Do not change lane-selection behavior.

# Hazard end

At the first safe update after the destructive interval:

- Pulsar glyph becomes yellow;
- full-peak hold ends;
- destructive collision ends;
- white/green lane alternation ends;
- ordinary Level 17/200 lane colors return immediately;
- safe deformation progression resumes;
- lane-flip initiation may resume according to current behavior.

There must be no one-update residual pulse color or hazard.

# Yellow/white transition fade remains deferred

Neal has additionally observed that MAME briefly transitions/fades between yellow and white around safe/destructive boundaries.

Do **not** implement that refinement in this correction unless the current already-implemented palette machinery produces it naturally with no added complexity.

For this milestone use the established semantic states:

- yellow = safe;
- white = destructive.

Record the transition fade as a later small visual-fidelity refinement.

Do not invent intermediate RGB values.

# Preserve candidate timing and audio

Do not change:

- default candidate cycle updates = 72;
- default candidate hazard updates = 16;
- safe updates = 56;
- audio rate = 1.0;
- complete WAV behavior;
- audio trigger boundary;
- recording metadata semantics.

Do not edit `pulse.wav`.

# Preserve recording/playback

The recording/playback round trip is now manually reported fixed.

Do not regress it.

Verify:

- record stores 72/16/1.0 when those values are active;
- visible playback restores them;
- visible playback shows the same full-peak hazard and lane flicker as live play;
- headless playback restores the same deterministic cycle state;
- pause/forward/reverse playback controls remain unchanged.

Use test-managed recordings only.

Do not overwrite Neal's recording files.

# Required tests: peak hold

For default Level 200 candidate timing:

- first hazard update has full deformation peak;
- every one of 16 hazard updates has exactly the same full peak;
- Pulsar gameplay height/depth can still change through those updates;
- no second peak exists elsewhere in the 72-update cycle;
- first safe update exits peak;
- flat/minimum still occurs once;
- rebuild reaches full peak before the next hazard starts.

# Required tests: real renderer lane output

Do not stop at policy tests.

Assert final renderer line submissions for an eligible settled Pulsar lane.

Across 16 hazard updates verify:

- correct two lane boundary indices;
- both lane boundaries receive the candidate pulse color;
- candidate white/green sequence reaches the final submission seam;
- no later ordinary redraw masks the intended result;
- safe update restores normal rail colors.

Also verify:

- two simultaneously landed Pulsars use the same white/green phase;
- three landed Pulsars use the same phase;
- mid-flip Pulsar does not receive lane pulse colors.

# Required rendering-order regression

If the fix changes rendering order or precedence, protect:

- Blaster lane highlight;
- ordinary tube rendering;
- Super Zapper rendering;
- Pulsar lane rendering;
- normal safe state;
- production Levels 1–99.

Do not globally reorder unrelated vector passes unless necessary.

Prefer a narrow Level 200 Pulsar presentation integration correction.

# Runtime smoke

Run the Level 200 production-path smoke through:

- first complete safe initialization;
- first destructive hazard;
- full 16-update peak hold;
- visible lane color alternation state at every candidate phase;
- hazard end;
- next safe interval;
- second hazard;
- multiple Pulsars where deterministic setup allows;
- at least one mid-flip Pulsar state;
- player/tube/Pulsar rendering;
- recording startup;
- playback restoration.

Any exception or non-Pulsar identity is failure.

# Frozen production zone

Levels 1–99 remain frozen.

Do not change production:

- Level 17 Pulsar deformation;
- Level 17 Pulsar glyph colors;
- Level 17 lane colors;
- Level 17 timing;
- other palette families;
- production audio;
- recording behavior.

This remains Level-200-only.

# Manual handoff

Do not launch the game.

Provide Neal:

`dotnet run --project src/Tempest.Game -- --start-level 200 --lives 20 --pulsar-cycle-ms 1200 --pulsar-hazard-ms 266.667 --pulsar-audio-rate 1`

and record/playback equivalents.

Manual checklist:

1. safe Pulsars are yellow;
2. at pulse start, Pulsar is already at full deformation peak;
3. full peak remains visually unchanged for entire destructive pulse;
4. Pulsar movement continues while shape stays at peak;
5. Pulsar remains white throughout pulse;
6. settled lane borders visibly flicker white/green;
7. flicker cadence appears approximately two frames/updates per color;
8. lane remains destructive while warning is present;
9. pulse end immediately returns Pulsar to yellow;
10. lane rails immediately return to ordinary color scheme;
11. movement is safe after pulse;
12. recording and playback reproduce the same presentation.

Manual acceptance remains pending.

# Required records

Save:

`AI-Logs/Prompts/2026-12-09-level200-pulsar-peak-hold-visible-lane-flicker-correction-prompt.md`

Create:

`AI-Logs/Reports/2026-12-09-level200-pulsar-peak-hold-visible-lane-flicker-correction-report.md`

Report:

- Neal's exact manual findings;
- newly confirmed MAME peak-hold rule;
- pre-fix final-renderer reproduction;
- first reason lane color was not visible;
- exact correction;
- final renderer submissions before/after;
- peak-hold behavior;
- movement-during-peak evidence;
- files changed;
- focused validation;
- runtime smoke;
- recording/playback regression;
- frozen Levels 1–99 evidence;
- manual commands;
- manual validation PENDING;
- transition fade explicitly deferred;
- no staging, commit, or push.

# Validation

Run bounded:

1. production-path lane-color reproduction;
2. peak-hold focused tests;
3. final renderer line-submission tests;
4. settled/mid-flip eligibility tests;
5. multiple-Pulsar synchronized color-phase tests;
6. Level 200 runtime smoke;
7. recording/visible-playback/headless-playback regression;
8. affected renderer regression selection;
9. production Levels 1–99 frozen regression selection;
10. full solution suite;
11. fresh non-incremental Release build;
12. `git diff --check`.

# Git scope

Small Level 200 correction, tests, and paired AI records only.

Do not stage, commit, or push.

# Stop conditions

Stop when:

1. first destructive Level 200 update is full deformation peak;
2. full peak holds for every destructive update;
3. Pulsar spatial movement remains active;
4. white destructive glyph lasts complete hazard;
5. final rendered lane rails actually alternate white/green;
6. two-update candidate cadence is preserved;
7. safe update immediately restores yellow glyph and normal rails;
8. mid-flip Pulsar remains non-destructive and has no lane warning;
9. recording/playback remains intact;
10. production Levels 1–99 remain unchanged;
11. runtime smoke passes;
12. required validation completes;
13. paired records are complete;
14. Neal receives manual retest commands.

Do not tune the color cadence yet.

Do not implement yellow/white transition fading.

Do not change production Level 17.

Do not commit or push.

TEMPEST-END-LEVEL200-PULSAR-PEAK-HOLD-VISIBLE-LANE-FLICKER-CORRECTION-COMPLETE
# Level 200 Pulsar Diagnostic-Control Semantic Correction

## FAIL-CLOSED PRECHECK

Read this entire substantive task before taking any project or repository action.

Verify exactly one valid standalone completion token beginning with `TEMPEST-END-` appears on a line by itself and satisfies the current local `.github/copilot-instructions.md`.

If the token check fails, STOP before project or repository action.

Read and follow the current local project instructions, especially the correction/bugfix, DEVELOPMENT-ONLY, deterministic-validation, playable-runtime-smoke, frozen-production, protected-asset, AI-Log, and repository-safety requirements.

# Task class

**SMALL DEVELOPMENT-ONLY DIAGNOSTIC CORRECTION.**

Correct the semantics of the Level 200 Pulsar calibration controls.

The current `--pulsar-pulse-duration-ms` behavior is misleading and no longer represents the behavior Neal is trying to calibrate.

Do not apply timing changes to production Levels 1–99.

Do not establish final arcade timing values.

Do not modify `pulse.wav`.

Do not stage, commit, or push.

Do not launch interactive Tempest or MAME.

# Current project state

Production Levels 1–99 remain accepted and frozen.

Level 200 is a DEVELOPMENT-ONLY Pulsar diagnostic with:

- Level 17 gameplay/presentation environment;
- exactly 25 Pulsar identities;
- MaximumPulsars = 3;
- no Tankers or Tanker cargo;
- no Flippers, Fuseballs, or Spikers;
- Pulsar-only identity preserved through repeated Blaster death and re-entry;
- direct-start-only access;
- normal completion and Blaster exit;
- no Level 201.

Preserve all of this behavior.

# Current diagnostic-control defect

The existing option:

`--pulsar-pulse-duration-ms`

appears to control the period of a repeating visual deformation oscillator.

Observed diagnostic behavior includes:

- approximately 1000 ms producing one visible rendering/deformation cycle per second;
- approximately 500 ms producing two cycles per second;
- approximately 100 ms producing ten cycles per second.

That interpretation is not the desired Level 17/Level 200 model.

A destructive-pulse-duration option must not mean:

> Number or speed of whole visual oscillations within one second.

The current diagnostic was useful because it exposed the timing problem, but its semantic model is now superseded by Neal's frame-by-frame MAME observations.

# Current preserved investigation facts

The current audio investigation established:

- `sfx/pulse.wav` is the Pulsar sound;
- complete WAV duration is 266.667 ms;
- meaningful content is approximately 257.6 ms under the documented analysis threshold;
- current C# audio and hazard begin on the same simulation update;
- current C# hazard duration is 39 updates / 650 ms;
- current C# pulse-start interval is 181 updates / 3016.667 ms;
- the WAV ends about 383.333 ms before the current C# hazard;
- the current 650 ms hazard and 3016.667 ms cycle are PROJECT TRANSLATIONS, not accepted arcade timing;
- visual and destructive eligibility consume the same shared global pulse state;
- audio-device completion must not drive collision.

Preserve these as diagnostic facts.

Do not treat the current durations as final targets.

# Neal's ARCADE-OBSERVED behavior model

Treat the following as direct Neal-supplied MAME observations at the stated specificity.

## One global synchronized cycle

All active Pulsars share one global cycle/rhythm.

Individual Pulsars may make different lane decisions, but their pulse and rendering timing belong to the same global cycle.

Do not create:

- per-Pulsar pulse clocks;
- per-Pulsar rendering-cycle phases;
- random pulse offsets;
- staggered Pulsar pulses;
- independent audio events for individual Pulsars.

## One rendering cycle per global cycle

One complete Pulsar rendering/deformation cycle appears to have the same duration as one complete global Pulsar cycle.

The rendering must not free-run through multiple arch/deformation oscillations inside one global cycle.

Changing the total global cycle duration should change the speed of the one complete rendering cycle.

It must not change the number of rendering cycles within that global cycle.

## One destructive pulse per global cycle

For the Level 17/Level 200 family, one complete global cycle contains exactly one destructive pulse interval.

The remainder of the cycle is safe.

Conceptually:

`Total cycle = destructive pulse interval + safe interval`

There must not be:

- multiple destructive pulse events within one complete cycle;
- multiple audio triggers within one complete cycle;
- multiple complete rendering cycles within one complete cycle.

## Audio boundary

The Pulsar sound plays once for the destructive interval.

The audio, visible danger indication, and destructive collision state must:

- begin together;
- end together at the same perceived moment.

The end of the audible pulse is the player's safe-movement cue.

Do not clip or abruptly stop the source WAV as the preferred solution.

Do not make simulation collision depend on querying whether the audio device is still playing.

## First-Pulsar startup

When the first Pulsar appears in the tube:

- do not begin an immediate destructive pulse;
- initialize one complete safe cycle first;
- begin the first destructive pulse only at the following global cycle boundary.

This rule is part of the diagnostic behavior to represent and test.

## Lane landing and flipping

A Pulsar lane becomes destructive only after the Pulsar has fully landed in that lane.

A Pulsar in the process of flipping between lanes is not destructive.

A Pulsar may remain in the same lane for multiple cycles.

Lane-selection behavior appears influenced by the Blaster's rim location.

Current lane-selection behavior appears sufficiently consistent and is frozen for this task.

Do not redesign lane selection.

## No flip initiation during destructive pulse

Once a destructive pulse begins:

- a settled Pulsar remains in its lane for the duration of that pulse;
- a settled Pulsar must not initiate a new lane flip until the destructive pulse has ended.

A Pulsar that was already mid-flip when the pulse began remains non-destructive while the flip is incomplete.

# Correct diagnostic model

Replace the misleading calibration concept with two independent Level 200 DEVELOPMENT-ONLY timing controls:

1. **Total global cycle duration**
2. **Destructive pulse duration within that total cycle**

Preferred command-line names:

`--pulsar-cycle-ms <value>`

`--pulsar-hazard-ms <value>`

If current CLI naming conventions strongly require different names, use equally clear names and document them.

The semantic relationship is:

`safe interval = total cycle duration - destructive pulse duration`

There is exactly one rendering cycle and one destructive pulse per total cycle.

# Remove or reject obsolete semantics

The existing:

`--pulsar-pulse-duration-ms`

must no longer retain its misleading behavior.

Choose the safest option based on current CLI compatibility:

- remove it and reject it with a clear message explaining the replacement controls; or
- retain it only as an explicitly deprecated alias for `--pulsar-hazard-ms` if no ambiguity remains.

Do not preserve its current rendering-oscillator semantics.

Do not silently reinterpret old commands without reporting the change.

The implementation report must state the chosen compatibility behavior.

# Fixed-step conversion

Both diagnostic values are requested in milliseconds but must be represented deterministically in fixed simulation updates.

For each option:

- reject non-finite values;
- reject zero or negative values;
- convert requested milliseconds to integer fixed updates using a documented deterministic rule;
- report requested milliseconds;
- report resulting update count;
- report effective nominal milliseconds.

Do not convert simulation behavior to wall-clock timing.

Do not imply sub-update gameplay precision.

# Structural validation

Require:

`hazard updates < total cycle updates`

Reject configurations where:

- destructive duration equals total cycle duration;
- destructive duration exceeds total cycle duration;
- either duration is structurally invalid;
- the resulting safe interval is zero or negative.

Do not silently clamp values.

Do not impose arbitrary narrow aesthetic limits.

Report the practical tested range.

# Global cycle state

For Level 200 only, introduce or correct a semantic shared-cycle state capable of expressing:

- current update within total cycle;
- normalized cycle position where useful;
- whether the destructive interval is active;
- safe/destructive boundary transitions;
- first-Pulsar initialization state.

Do not broadly redesign production Pulsar timing.

The Level 200 diagnostic may use the smallest DEVELOPMENT-ONLY policy or configuration seam needed to represent this model.

# Cycle orientation

Use a simple, documented cycle orientation.

The implementation must make it unambiguous:

- where the safe portion begins;
- where the destructive portion begins;
- where the cycle wraps;
- when audio triggers;
- when lane flipping becomes allowed/blocked.

Prefer an orientation that naturally supports:

1. first Pulsar appears;
2. one complete safe cycle runs;
3. first destructive interval begins;
4. subsequent cycles repeat consistently.

Do not invent an immediate first pulse.

# Rendering-cycle correction

Correct Level 200 diagnostic rendering so one complete Pulsar deformation cycle maps to one complete global cycle.

The rendering phase must derive from the shared global cycle position.

Do not derive the Level 200 Pulsar deformation from a second free-running modulo/oscillator that can complete multiple rendering cycles during one global cycle.

Preserve the existing Pulsar vector geometry unless a narrow phase-input adjustment is required.

Do not redesign the glyph.

The objective is to correct what drives the glyph's cycle, not to create new geometry.

# Rendering evidence boundary

The supplied MAME screenshots are authorized reference evidence for this task.

They establish:

- multiple Pulsar deformation states exist across one complete cycle;
- a visually distinct destructive pulse state exists;
- rendering is related to the shared global cycle.

They do not establish exact frame spacing by themselves unless filenames/current task evidence explicitly proves consecutiveness.

Do not fit arbitrary geometry constants to isolated screenshots.

Use them to validate state ordering and shared-cycle ownership.

# Destructive interval and rendering

The destructive interval must remain a semantic part of the same global cycle that drives rendering.

At destructive-pulse start:

- settled Pulsars enter their pulse presentation;
- eligible lanes become destructive;
- one shared sound event is triggered.

At destructive-pulse end:

- pulse presentation ends;
- destructive eligibility ends;
- safe interval begins immediately;
- lane-flip initiation may resume.

No obsolete remainder of the previous hazard window may remain destructive.

# Lane-flip gating

Add the narrow Level 200 diagnostic rule:

- settled Pulsars may not initiate a new lane flip while the shared destructive interval is active.

Do not cancel or reverse a lane flip already underway when the destructive interval begins.

A mid-flip Pulsar remains non-destructive until it fully lands and is otherwise eligible.

Do not make all Pulsars flip together.

Do not change the existing Blaster-influenced lane-selection strategy.

# First-Pulsar initialization

When Level 200 has no active Pulsars, the diagnostic may remain inactive or reset according to the narrowest clean architecture.

When the first Pulsar becomes active:

- initialize the global cycle at the beginning of a complete safe cycle;
- do not trigger audio;
- do not set destructive pulse presentation;
- do not make a lane pulse-destructive;
- allow the full configured safe-cycle initialization to complete;
- trigger the first destructive pulse only at the following cycle boundary.

Define behavior for additional Pulsars that appear after the first:

- they join the existing shared global cycle;
- they do not reset or restart it;
- they do not trigger separate audio;
- they do not receive individual cycle phases.

# Audio-rate handling

Retain a Level 200 DEVELOPMENT-ONLY audio calibration control only if it remains useful.

Preferred existing option:

`--pulsar-audio-rate <value>`

The control must:

- affect only Level 200 PulsarPulse playback;
- preserve the complete source WAV;
- not clip or stop playback early;
- not affect other sounds;
- not affect Levels 1–99;
- trigger once per destructive interval;
- remain independent during calibration unless a future accepted implementation derives it automatically.

Audio playback completion does not determine the simulation hazard boundary.

# Diagnostic startup output

On Level 200 startup with the diagnostic controls, print one concise DEVELOPMENT-ONLY line showing:

- requested cycle milliseconds;
- effective cycle updates;
- effective cycle milliseconds;
- requested hazard milliseconds;
- effective hazard updates;
- effective hazard milliseconds;
- effective safe updates;
- effective safe milliseconds;
- audio rate;
- theoretical complete-WAV duration at that rate;
- one rendering cycle per global cycle;
- one destructive pulse per global cycle.

Do not print every frame or every cycle.

# Suggested baseline behavior

Do not claim a new arcade baseline.

If no new options are supplied, preserve the current Level 200 effective timing as closely as practical while expressing it through the corrected semantic model:

- total cycle: current 181-update interval;
- destructive interval: current 39-update window;
- one rendering cycle per the full total cycle;
- audio rate: current 1.0.

This is only a backward-compatible diagnostic starting point.

It is not arcade acceptance.

If preserving the existing start phase exactly conflicts with the required first-safe-cycle rule, prefer the newly established first-safe-cycle diagnostic behavior and report that deliberate diagnostic correction.

# Representative calibration probes

Provide Neal with a small, useful set of commands after implementation.

The commands should vary:

- total cycle duration;
- destructive duration;
- audio rate.

Do not provide dozens of combinations.

Include:

- current translated timing expressed through the corrected model;
- one shorter-cycle comparison;
- one shorter-hazard comparison;
- one candidate near the original WAV duration;
- one audio-rate comparison if useful.

Choose values that map cleanly to fixed updates and clearly report effective values.

Do not label any probe as arcade-correct.

# Required mechanism tests

Add deterministic tests proving:

## Cycle cardinality

For several cycle/hazard combinations:

- exactly one complete rendering cycle occurs per total global cycle;
- exactly one destructive interval occurs per total global cycle;
- exactly one shared PulsarPulse audio event occurs per destructive interval;
- no extra rendering cycles occur when cycle duration is shortened;
- no extra audio trigger occurs within one cycle.

## Boundaries

Prove exact update boundaries for:

- safe-cycle start;
- destructive start;
- destructive end;
- next cycle boundary.

Verify:

- visible destructive state and collision hazard begin together;
- visible destructive state and collision hazard end together;
- the first safe update is non-destructive;
- the next cycle repeats without drift.

## First-Pulsar rule

Prove:

- first Pulsar appearance starts a complete safe cycle;
- no immediate pulse/audio/destruction occurs;
- first destructive pulse begins only after the complete safe initialization cycle;
- subsequent Pulsars join the existing cycle without resetting it.

## Rendering

Prove:

- one shared rendering phase belongs to the complete cycle;
- all active Pulsars consume the same global rendering-cycle position;
- changing total cycle duration changes rendering speed, not cycle count;
- changing hazard duration does not create another rendering oscillator;
- rendering remains finite and valid.

## Lane behavior

Prove:

- a mid-flip Pulsar is non-destructive during a pulse;
- a lane becomes destructive only after the Pulsar has fully landed and is otherwise eligible;
- a settled Pulsar does not initiate a new lane flip during the destructive interval;
- normal lane-decision behavior resumes during the safe interval;
- a Pulsar may remain in the same lane across multiple cycles.

Do not rewrite lane-selection behavior merely to make tests deterministic. Use controlled state/test seams.

## Audio

Verify:

- one centrally dispatched audio event per destructive interval;
- requested Level 200 audio rate reaches the selected playback voice/command;
- complete WAV playback is not deliberately clipped;
- other sounds remain unchanged;
- production Pulsar sound remains unchanged.

Do not attempt to validate physical speaker timing in unit tests.

# Runtime smoke gate

Add or extend the Level 200 headless production-path smoke so representative corrected configurations survive at least the equivalent of five simulated seconds.

Exercise:

- direct startup;
- first Pulsar admission;
- complete first safe cycle;
- first destructive pulse;
- audio command;
- rendering-cycle progression;
- destructive end and safe movement boundary;
- at least one subsequent complete cycle;
- up to three Pulsars;
- lane flipping where deterministic state permits;
- player, tube, Egg, and Pulsar rendering;
- no Tankers or other species;
- no unhandled exceptions.

If a selected long cycle does not permit two full cycles within five simulated seconds, use a longer explicit bounded update count for that test rather than weakening the required cycle coverage.

# Frozen production compatibility

Levels 1–99 remain frozen.

The correction must not change:

- production Pulsar cycle timing;
- production Pulsar rendering;
- production pulse hazard;
- production audio rate;
- production lane selection;
- production first-Pulsar behavior;
- Level 17 production behavior;
- Level 99 terminal behavior;
- accepted campaign/profile recordings.

Level 200 is the only supported target for the corrected diagnostic controls.

# CLI behavior

Validate that:

- `--pulsar-cycle-ms` is accepted only with `--start-level 200`;
- `--pulsar-hazard-ms` is accepted only with `--start-level 200`;
- `--pulsar-audio-rate` remains Level-200-only;
- options compose with `--lives 20`;
- options compose with `--invincible` where currently supported;
- malformed/non-finite/invalid values are rejected clearly;
- hazard >= cycle is rejected;
- production levels reject the diagnostic options;
- obsolete `--pulsar-pulse-duration-ms` follows the documented removal/deprecation policy.

# Manual handoff

Do not launch Tempest.

After successful automated validation, provide Neal:

1. the base Level 200 command;
2. a concise set of corrected calibration commands;
3. the effective update/ms values for each command;
4. a short observation checklist.

The checklist should ask Neal to compare against MAME Level 17:

- one rendering cycle per global cycle;
- one destructive pulse per global cycle;
- first Pulsar gets a full safe cycle before first pulse;
- settled Pulsars hold lanes during the pulse;
- mid-flip Pulsars remain non-destructive;
- sound starts and ends with the destructive indication;
- movement becomes immediately safe when the sound/pulse ends;
- lane-selection behavior remains otherwise normal.

Do not ask Neal to accept production Pulsar timing.

Ask only for a candidate Level 17/Level 200 diagnostic combination:

- total cycle duration;
- destructive duration;
- audio rate/pitch assessment.

# Required records

Save this prompt as:

`AI-Logs/Prompts/2026-12-09-level200-pulsar-diagnostic-control-semantic-correction-prompt.md`

Create:

`AI-Logs/Reports/2026-12-09-level200-pulsar-diagnostic-control-semantic-correction-report.md`

The report must include:

- DEVELOPMENT-ONLY classification;
- the prior misleading control semantics;
- Neal's latest MAME-derived behavior model;
- exact obsolete-option handling;
- corrected CLI controls;
- fixed-step conversion policy;
- global-cycle representation;
- rendering-cycle ownership;
- first-Pulsar safe-cycle initialization;
- destructive interval boundaries;
- lane-flip gating;
- audio-rate application;
- confirmation `pulse.wav` unchanged;
- changed files;
- focused test results;
- headless runtime-smoke results;
- frozen Levels 1–99 evidence;
- suggested manual commands;
- manual calibration PENDING;
- no production timing acceptance;
- final Git/worktree state;
- no staging, commit, or push.

# Git scope

Diagnostic correction and automated validation only.

Do not stage, commit, or push.

Preserve unrelated worktree changes and protected assets.

# Stop conditions

Stop when:

1. misleading `--pulsar-pulse-duration-ms` semantics are removed or safely deprecated;
2. Level 200 has explicit total-cycle and destructive-duration controls;
3. one complete rendering cycle occurs per total global cycle;
4. one destructive pulse occurs per total global cycle;
5. audio triggers once per destructive pulse;
6. visible and destructive boundaries remain identical;
7. the first Pulsar receives one complete safe cycle before the first destructive pulse;
8. settled Pulsars do not initiate flips during the destructive interval;
9. mid-flip Pulsars remain non-destructive;
10. existing lane-selection strategy remains unchanged;
11. Level 200 remains Pulsar-only with 25 identities and maximum 3 active;
12. Levels 1–99 remain unchanged;
13. representative corrected configurations pass the runtime smoke gate;
14. required automated validation completes;
15. paired AI records are complete;
16. Neal has clear corrected calibration commands.

Do not implement final arcade timing values.

Do not propagate timing to production Levels 17–99.

Do not implement later timing families.

Do not commit or push.

TEMPEST-END-LEVEL200-PULSAR-DIAGNOSTIC-CONTROL-SEMANTIC-CORRECTION-COMPLETE
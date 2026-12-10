# Level 200 Pulsar Pulse-Duration and Audio-Rate Diagnostic Controls

## FAIL-CLOSED PRECHECK

Read this entire substantive task before any project or repository action.

Verify exactly one valid standalone `TEMPEST-END-...` completion token appears on a line by itself and satisfies the current local `.github/copilot-instructions.md`.

If the precheck fails, STOP before repository/project action.

Read and follow the current local project instructions, especially the DEVELOPMENT-ONLY, deterministic-validation, frozen-production, runtime-smoke, protected-asset, AI-Log, and Git-safety requirements.

# Task class

**BOUNDED DEVELOPMENT-ONLY DIAGNOSTIC IMPLEMENTATION.**

Add temporary diagnostic controls for Level 200 only so Neal can manually calibrate:

1. shared Pulsar visual/destructive pulse duration;
2. complete `pulse.wav` playback duration/rate/pitch.

Do not apply these controls to production Levels 1–99.

Do not change the source WAV.

Do not stage, commit, or push.

Do not launch interactive Tempest.

# Current established diagnostic state

Level 200 is the DEVELOPMENT-ONLY Pulsar laboratory:

- Level 17 gameplay/presentation environment;
- 25 total Pulsar identities;
- MaximumPulsars = 3;
- Pulsars only;
- no Tankers or Tanker cargo;
- no Flippers, Fuseballs, or Spikers;
- Pulsar-only identity preserved through repeated Blaster death/re-entry;
- direct-start-only;
- normal completion and Blaster exit;
- no Level 201.

Preserve all of these behaviors.

# Current timing facts

Use the current investigation as authority:

`AI-Logs/Reports/2026-12-08-pulsar-audio-visual-destructive-boundary-waveform-duration-investigation-report.md`

Current Level 200 C# behavior:

- fixed simulation = 60 Hz;
- shared Pulsar pulse starts at the false→true edge of `Pulsing`;
- visual and destructive states use the same shared pulse state;
- audio is triggered on that same start update;
- current hazard/visual duration = 39 updates / nominal 650 ms;
- `pulse.wav` complete source duration = 266.667 ms;
- normal WAV playback pitch/rate = 1.0;
- WAV playback ends substantially before the current hazard ends.

The current 39-update / 650-ms hazard duration is **not accepted as arcade-correct**.

Do not make it a production constant as part of this task.

# Objective

Give Neal a simple way to vary Level 200 pulse duration and audio playback rate independently while playing the diagnostic.

The controls exist only to answer:

- What visual/destructive hazard duration feels and looks correct compared with MAME Level 17?
- What full-WAV playback rate makes the audible pulse end at the same perceived moment?
- Is the resulting coupled pitch acceptable?
- What candidate Level 17 timing should later become the basis for a real correction?

This task is a calibration tool, not the final Pulsar correction.

# Core semantic invariant

Regardless of diagnostic duration:

**visual pulse and destructive pulse must remain exactly the same shared semantic window.**

The diagnostic must never allow separate controls for:

- visual duration versus destructive duration.

One diagnostic pulse-duration value controls both.

Do not make destruction depend on audio playback completion.

# Global synchronization invariant

All active Pulsars continue sharing one global synchronized pulse rhythm.

Do not introduce:

- per-Pulsar pulse clocks;
- per-Pulsar duration;
- per-Pulsar phase;
- randomized phase;
- audio-trigger differences between Pulsars.

The diagnostic changes the shared Level 200 pulse window only.

# Diagnostic controls

Add two explicit DEVELOPMENT-ONLY command-line options for Level 200.

Use clear names consistent with current CLI conventions.

Preferred semantics:

`--pulsar-pulse-duration-ms <value>`

and:

`--pulsar-audio-rate <value>`

If current CLI architecture strongly favors a different but equally clear naming convention, use that convention and document it.

These options must be valid only with the Level 200 diagnostic.

Do not make them general production Pulsar options.

# Diagnostic pulse-duration option

`--pulsar-pulse-duration-ms` controls the Level 200 shared visual/destructive hazard duration.

Requirements:

- value is interpreted as requested nominal milliseconds;
- convert it deterministically into fixed-step simulation timing;
- resulting effective duration must be reported/loggable in exact updates and nominal milliseconds;
- visual and destructive boundaries remain identical;
- pulse start timing remains on the existing shared global rhythm unless separately altered by explicit future work;
- safe interval adjusts as a consequence of the changed duration;
- no overlap into the next pulse should be silently allowed.

Do not convert the entire Pulsar system to elapsed wall-clock timing.

Preserve fixed-step deterministic simulation.

# Fixed-step quantization

Because simulation runs at a fixed update rate, arbitrary millisecond values will not necessarily map exactly to simulation updates.

Implement a clear deterministic conversion policy.

Document:

- requested milliseconds;
- resulting integer update count;
- effective nominal milliseconds.

Prefer a simple predictable rounding policy already consistent with project timing conventions.

Do not represent sub-update precision as real gameplay precision if simulation cannot express it.

# Safe diagnostic range

Do not impose an arbitrary narrow aesthetic limit.

Reject only values that are structurally invalid or unsafe for this diagnostic.

At minimum reject:

- non-finite values;
- zero/negative duration;
- values that would make the pulse extend through or beyond the entire shared pulse interval unless current diagnostic architecture can represent that safely and explicitly.

Report the practical supported/tested range.

Do not silently clamp.

# Audio-rate option

`--pulsar-audio-rate` controls the complete Level 200 Pulsar WAV playback speed/pitch using the existing sound capability where safely available.

Semantic interpretation:

- `1.0` = original WAV playback;
- `< 1.0` = slower/longer/lower-pitched playback if that is the actual verified Raylib behavior;
- `> 1.0` = faster/shorter/higher-pitched playback if that is the actual verified Raylib behavior.

Use the current repository's Raylib-cs API.

Do not upgrade or replace the audio library.

# Preserve complete waveform

The diagnostic audio-rate control must:

- play the complete source WAV;
- not crop it;
- not stop it early at the hazard boundary;
- not rewrite or generate a modified WAV;
- not modify `sfx/pulse.wav`.

This calibration intentionally lets Neal hear the pitch consequence of changing playback rate.

# Audio pitch/rate isolation

Apply the diagnostic rate only to the Level 200 `PulsarPulse` sound.

Do not change:

- other sounds;
- normal Pulsar audio in Levels 1–99;
- master volume;
- pulse volume;
- production pitch/rate.

Restore/default to the existing 1.0 behavior outside Level 200.

If the audio system uses pooled Pulsar sound aliases/voices, ensure the diagnostic playback rate is consistently applied to the voice actually selected for Level 200 playback.

# Audio trigger remains semantically centralized

Maintain one shared audio trigger per Level 200 shared pulse-window start.

Do not allow each Pulsar actor to trigger its own sound.

If current implementation already centralizes the trigger at `TempestGame`, preserve that architecture.

# No automatic coupling yet

Do not automatically calculate audio rate from the requested pulse duration in this first diagnostic.

Neal needs to tune and judge the two controls independently.

For example, Neal may want to compare:

- shorter hazard with rate 1.0;
- same hazard with slower WAV;
- another duration/rate combination.

A later accepted implementation may derive audio treatment from semantic pulse duration.

This task should not pre-decide that relationship.

# Useful initial probe values

The report should provide a small set of suggested manual probes based on measured existing values.

Include:

- current baseline:
- pulse duration = 650 ms
- audio rate = 1.0

Also provide several diagnostic pulse durations that meaningfully bracket the existing WAV duration and current C# hazard.

For example, choose a bounded small set around:

- approximately the source WAV duration;
- an intermediate duration;
- current 650 ms duration.

Choose exact probe values based on a useful fixed-step update mapping rather than arbitrary decimal precision.

For every suggested duration report the corresponding update count/effective milliseconds.

For audio rate, include:

- 1.0 baseline;
- a few moderate stretch values;
- the analytically calculated value that would make the complete 266.667-ms WAV approximately fill the current 650-ms window, clearly labeled as an extreme analytical comparison rather than a recommended final setting.

Do not overwhelm Neal with dozens of combinations.

# Diagnostic output

On Level 200 startup with either new option, print one concise DEVELOPMENT-ONLY diagnostic line containing:

- requested pulse duration;
- effective pulse-duration updates;
- effective nominal pulse duration;
- requested audio rate;
- theoretical full-WAV duration at that rate;
- theoretical meaningful-content duration if practical from existing constants;
- current pulse-start interval.

Do not spam output every frame or every pulse.

If no overrides are supplied, either omit the line or clearly state baseline values once.

# Optional keyboard tuning

Do **not** add live keyboard tuning in this task unless the current diagnostic architecture already has an obvious, isolated control mechanism that requires trivial work.

CLI relaunches are adequate for the first calibration and provide deterministic, reproducible comparisons.

Prefer keeping this task small.

# Current rhythm behavior remains unchanged except duration

Do not change:

- pulse start interval;
- lane-flip cadence;
- flip→pulse relationship;
- shared phase reset/wrap;
- individual Pulsar movement;
- Pulsar state machine;
- re-entry safety;
- collision eligibility rules other than the shared pulse window's calibrated duration;
- Level 200 maximum Pulsars;
- Level 200 identity behavior.

This diagnostic varies only:

1. shared Level 200 pulse/hazard duration;
2. Level 200 pulse WAV playback rate.

# Important distinction: duration vs cadence

Changing pulse duration must not automatically change the time between pulse starts.

For this diagnostic:

- pulse **start interval/cadence** remains at the existing Level 200 baseline;
- pulse **active duration** becomes adjustable.

This lets Neal isolate pulse width from overall rhythm frequency.

A later flip/pulse correction can address pulse-start cadence.

# Destructive boundary tests

Add deterministic tests proving, for several diagnostic pulse durations:

- visual pulse begins on the same update as destructive pulse;
- visual pulse ends on the same update as destructive pulse;
- the next update is safe from the shared Pulsar lane hazard;
- no later remainder of the old 39-update window stays destructive;
- changing duration does not alter Pulsar synchronization.

Test fixed-step boundary updates explicitly.

# Audio tests

Do not attempt to test actual speaker timing.

Test the deterministic audio command/configuration boundary.

Verify:

- one PulsarPulse audio event on pulse start;
- diagnostic audio rate reaches the selected playback voice/API;
- no extra trigger occurs during one pulse;
- all Level 200 Pulsars still share that one audio event;
- production Levels 1–99 retain audio rate 1.0/current behavior;
- other audio events are unchanged.

If the Raylib wrapper cannot be tested directly without a device, introduce the smallest DEVELOPMENT-ONLY or injected audio-command seam needed to verify the requested rate reaches playback.

Do not redesign AudioSystem broadly.

# CLI validation

Verify:

- Level 200 accepts both diagnostic options;
- options compose with `--lives 20`;
- options compose with `--invincible` where currently supported;
- malformed values are rejected clearly;
- non-finite values are rejected;
- invalid duration/rate values are rejected rather than clamped;
- production Levels 1–99 reject or ignore these options according to the narrowest existing CLI convention.

Prefer explicit rejection outside Level 200 so diagnostic options cannot accidentally influence production gameplay.

# Playable runtime smoke gate

Add/extend Level 200 headless production-path coverage so each representative diagnostic configuration survives at least the equivalent of the first five simulated seconds without unhandled exceptions.

Exercise:

- approach/presentation;
- player rendering;
- Pulsar hatching;
- up to three Pulsars;
- repeated pulse starts/ends where the selected timing permits;
- audio-event dispatch/configuration;
- destructive boundary transitions;
- normal Level 200 isolation.

Use fixed simulation updates, not wall-clock waits.

This smoke test does not establish audio fidelity.

# Frozen production compatibility

Levels 1–99 remain frozen.

Verify that the diagnostic controls do not change:

- production pulse duration;
- production audio rate;
- production audio events;
- Level 17 behavior;
- Level 99 behavior;
- accepted campaign/profile recordings.

Do not update production Pulsar timing yet.

# Manual calibration handoff

Do not launch Tempest.

After automated validation, provide Neal a concise calibration guide.

Base command:

`dotnet run --project src\Tempest.Game -- --start-level 200 --lives 20`

Example form:

`dotnet run --project src\Tempest.Game -- --start-level 200 --lives 20 --pulsar-pulse-duration-ms 300 --pulsar-audio-rate 1.0`

Use actual finalized option names.

Recommend only a small progression of trials.

The goal is for Neal to determine:

1. pulse/hazard duration that visually and rhythmically matches MAME Level 17;
2. audio rate that makes the complete audible cue end at the safe boundary;
3. whether the resulting pitch is acceptable;
4. whether an offline pitch-preserving WAV variant appears necessary.

# Manual acceptance criterion for calibration

Do not ask Neal to accept production Pulsar behavior.

Ask Neal to identify a candidate diagnostic pair:

- pulse duration;
- audio rate.

The desired perceptual target is:

> When the shared audible Pulsar cue ends, the visual white-lane/destructive pulse has ended at the same perceived moment, and movement is immediately safe until the next pulse.

The diagnostic must preserve:

- global synchronization;
- 25 Pulsars total;
- maximum 3;
- Pulsar-only identity;
- established Level 200 death/re-entry isolation.

# Required records

Save:

`AI-Logs/Prompts/2026-12-08-level200-pulsar-pulse-duration-audio-rate-diagnostic-controls-prompt.md`

Create:

`AI-Logs/Reports/2026-12-08-level200-pulsar-pulse-duration-audio-rate-diagnostic-controls-report.md`

The report must include:

- DEVELOPMENT-ONLY classification;
- starting state/freshness;
- implemented CLI options;
- fixed-step duration conversion policy;
- safe option ranges;
- effective baseline values;
- audio-rate application path;
- confirmation source WAV unchanged;
- startup diagnostic-output format;
- tests and exact validation results;
- headless five-second playable runtime smoke;
- frozen Levels 1–99 evidence;
- suggested manual probe commands;
- manual calibration PENDING;
- no production timing acceptance;
- changed files;
- final Git/worktree state;
- no staging, commit, or push.

# Git scope

Diagnostic implementation and automated validation only.

Do not stage, commit, or push.

# Stop conditions

Stop when:

1. Level 200 supports a DEVELOPMENT-ONLY shared pulse-duration override;
2. visual and destructive boundaries remain exactly coupled;
3. Level 200 supports an independent pulse WAV playback-rate override;
4. complete WAV playback is preserved;
5. WAV asset remains unchanged;
6. pulse-start cadence remains unchanged;
7. global Pulsar synchronization remains unchanged;
8. production Levels 1–99 remain unaffected;
9. representative diagnostic combinations pass the five-second headless runtime smoke;
10. required automated validation completes;
11. paired AI records are complete;
12. Neal has clear commands for manual MAME calibration.

Do not implement the final Pulsar timing correction.

Do not implement later timing-family values.

Do not begin the re-entry-safety correction.

Do not commit or push.

TEMPEST-END-LEVEL200-PULSAR-PULSE-DURATION-AUDIO-RATE-DIAGNOSTIC-CONTROLS-COMPLETE
# Level 200 Solid-White Destructive-Lane Diagnostic

## FAIL-CLOSED PRECHECK

Read this entire substantive task before taking any project or repository action.

Verify exactly one valid standalone completion token beginning with `TEMPEST-END-` appears on a line by itself and satisfies the current local `.github/copilot-instructions.md`.

If the check fails, STOP before any project or repository action.

Read and follow the current local project instructions.

# Task class

**VERY SMALL DEVELOPMENT-ONLY DIAGNOSTIC CORRECTION.**

Temporarily replace Level 200's white/green destructive-lane alternation with **solid white lane borders for the complete destructive interval**.

This is a diagnostic experiment intended to determine why Neal cannot perceive the supposed white/green rail flicker.

Do not change production Levels 1–99.

Do not redesign the Pulsar renderer.

Do not change the current 72/16 timing candidate.

Do not change Pulsar deformation.

Do not change audio.

Do not stage, commit, or push.

Do not launch interactive Tempest or MAME.

# Current manual finding

The previous Level 200 correction reports that eligible settled Pulsar lanes alternate:

- hazard updates 0-1: white;
- 2-3: green;
- 4-5: white;
- 6-7: green;
- continuing through the 16-update destructive interval.

Automated tests report that these colors reach the final rendering submission seam.

However, Neal has manually tested the real game after that correction and reports:

**No perceptible lane-border flicker or destructive-lane color change is visible.**

Treat that manual result as authoritative evidence that the intended warning presentation is not currently visible as expected.

Do not assume the problem is the two-update cadence.

# Diagnostic objective

For Level 200 only, remove alternation from the experiment.

During the entire destructive interval, every eligible fully landed Pulsar lane must have both longitudinal/full-depth lane boundaries rendered:

**SOLID WHITE**

for every destructive update.

No green phase.

No alternation.

No changing cadence.

The expected visible result should be unmistakable:

- ordinary lane colors during safe state;
- immediate solid-white affected lane borders at destructive start;
- solid white continuously throughout the complete hazard;
- ordinary existing lane colors immediately restored at hazard end.

# Why this diagnostic matters

This experiment should distinguish between two classes of problem.

## Outcome A: solid white becomes clearly visible

If Neal can now clearly see the eligible Pulsar lane switch to solid white during the hazard, then:

- the Pulsar lane-overlay path is reaching the visible renderer;
- the correct lane boundaries are probably being targeted;
- safe/destructive eligibility is probably working;
- the prior problem is likely related to alternation cadence, color switching, or perceptual characteristics of the alternating effect.

Do not draw that conclusion automatically in code or the report. Report only what automated evidence establishes and leave perceptual confirmation to Neal.

## Outcome B: solid white is still not visible

If Neal still sees no lane-color change, then alternating white/green was not the fundamental problem.

The remaining investigation should focus on:

- wrong rail indices;
- wrong lane ownership;
- eligibility never becoming true in real play;
- overlay submissions being masked;
- later redraw;
- presentation/projection mismatch;
- incorrect color application;
- another actual framebuffer-visible integration issue.

Do not attempt to solve those hypothetically in this task.

The purpose is to obtain a decisive A/B observation.

# Preserve deformation correction

The current Level 200 deformation behavior remains unchanged:

- full peak is reached on destructive hazard update 0;
- full peak remains fixed for all 16 candidate hazard updates;
- Pulsar spatial movement continues;
- the first safe update leaves the peak;
- one decline, one minimum/flat region, one rebuild, and one full peak occur per global cycle.

Do not touch `ResolveLevel200Deformation` unless compilation mechanically requires it, and if so preserve its effective behavior exactly.

# Preserve Pulsar glyph colors

Keep:

- safe Pulsar glyph = yellow;
- destructive Pulsar glyph = white.

This task changes only the destructive **lane-border** color behavior.

Do not modify the yellow/white glyph transition model.

The subtle MAME yellow-to-white/white-to-yellow transition remains deferred.

# Preserve destructive eligibility

Solid white applies only where the existing Level 200 destructive-lane policy says an actual settled Pulsar owns an unsafe lane.

Preserve:

- fully landed Pulsar required;
- shared hazard must be active;
- mid-flip Pulsar is non-destructive;
- mid-flip Pulsar gets no destructive lane-border warning;
- settled Pulsar does not initiate a new lane flip during the hazard;
- multiple settled Pulsars may mark multiple lanes simultaneously.

Do not make every tube lane white.

# Exact diagnostic rule

For Level 200:

## Safe state

Use ordinary existing Level 17/200 tube/lane presentation.

No solid-white Pulsar lane overlay.

## Destructive state

For each eligible fully landed Pulsar:

- identify the exact two full-depth longitudinal boundaries of the Pulsar's occupied lane;
- render both boundaries white;
- keep both white for every destructive update.

For the current default 16-update hazard:

- updates 0 through 15 inclusive: white;
- first safe update: ordinary colors restored.

# Remove alternation only at the narrowest point

Prefer changing the Level 200 `PulsarPresentationPolicy` or equivalent Level-200-specific lane-color resolver so destructive lane color always resolves to white.

Do not remove the white/green infrastructure globally.

Do not delete potentially useful phase/state support if it can remain harmless for later restoration.

The previous white/green behavior is still the intended MAME fidelity target and may return after this diagnostic identifies the visibility issue.

Comment the temporary diagnostic clearly enough that it cannot later be mistaken for accepted Level 17 behavior.

# Preserve candidate timing

Do not change:

- default cycle = 72 updates / nominal 1200 ms;
- default hazard = 16 updates / nominal 266.667 ms;
- safe interval = 56 updates;
- audio rate = 1.0;
- pulse sound trigger;
- complete WAV behavior.

Explicit CLI overrides remain supported.

# Preserve recording/playback

Recording and playback must remain functional.

A recorded Level 200 session must display the same solid-white destructive lane presentation during visible playback.

Headless playback must preserve the same deterministic lane-warning policy/state, although no physical framebuffer is required there.

Do not modify recording schema or persisted timing values.

Do not overwrite Neal's recordings.

# Required automated tests

## Solid-white policy

For Level 200:

- safe state returns no destructive white overlay;
- every destructive hazard index resolves lane warning to white;
- there is no green destructive-lane result during this diagnostic;
- first safe update after hazard removes the white overlay.

## Final renderer submissions

Again test the actual final renderer submission seam, not merely the color resolver.

For an eligible settled Pulsar lane:

- both correct full-depth lane boundaries end with white as their final hazard-state submission;
- verify representative hazard updates including 0, 1, 2, 3, middle, and 15;
- no later rail submission replaces those lines before frame completion;
- first safe update restores normal presentation.

## Multiple Pulsars

Verify two and three eligible settled Pulsars:

- each owned lane receives both white boundaries;
- unrelated lanes do not become white merely because another Pulsar exists.

## Mid-flip

Verify mid-flip Pulsar:

- no solid-white lane warning;
- remains non-destructive according to current Level 200 behavior.

# Optional diagnostic telemetry

If useful and extremely small, permit one bounded DEVELOPMENT-ONLY diagnostic seam or test output that reports:

- Pulsar lane index;
- boundary indices;
- eligibility;
- final submitted color.

Do not spam the interactive console every frame.

Do not add a permanent verbose runtime mode unless needed to isolate the issue.

# Runtime smoke

Run the existing Level 200 integrated smoke through:

- complete first safe cycle;
- destructive pulse;
- full 16-update peak hold;
- solid-white lane-warning state;
- hazard end;
- ordinary safe presentation;
- second pulse;
- multiple Pulsars where deterministic state allows;
- mid-flip state;
- recording/playback reconstruction.

Any runtime exception or non-Pulsar identity remains failure.

# Frozen production behavior

Levels 1–99 must remain unchanged.

Do not change:

- production Level 17 lane colors;
- production Pulsar rendering;
- production palette behavior;
- later palette blocks;
- Level 17 timing;
- production audio;
- production recording behavior.

This solid-white experiment is Level-200-only.

# Manual handoff

Do not launch Tempest.

Give Neal:

`dotnet run --project src/Tempest.Game -- --start-level 200 --lives 20 --pulsar-cycle-ms 1200 --pulsar-hazard-ms 266.667 --pulsar-audio-rate 1`

Also provide the existing recording/playback forms.

Ask only:

**During the unsafe/destructive interval, do the affected Pulsar lane borders now become clearly and continuously white?**

Secondary checks:

- Pulsar glyph remains white during hazard;
- full deformation peak remains held;
- Pulsar movement continues;
- first safe update restores yellow glyph and ordinary lane borders;
- unrelated lanes remain ordinary.

Do not ask Neal to judge the white/green cadence in this diagnostic because alternation is intentionally disabled.

# Required report

Save:

`AI-Logs/Prompts/2026-12-09-level200-pulsar-solid-white-lane-diagnostic-prompt.md`

Create:

`AI-Logs/Reports/2026-12-09-level200-pulsar-solid-white-lane-diagnostic-report.md`

The report must include:

- exact purpose of the diagnostic;
- prior manual finding of no perceived flicker;
- exact narrow source change;
- confirmation alternation was disabled only for Level 200;
- final renderer-submission evidence;
- affected boundary indices;
- deformation/timing preservation;
- recording/playback preservation;
- tests and validation;
- frozen Levels 1–99 evidence;
- manual command;
- manual result PENDING;
- explicit statement that solid white is a diagnostic, not the final MAME fidelity target;
- no staging, commit, or push.

# Validation

Run bounded:

1. Level 200 solid-white policy tests;
2. final renderer lane-submission tests;
3. multiple-Pulsar tests;
4. mid-flip exclusion tests;
5. Level 200 runtime smoke;
6. recording/playback regressions;
7. affected renderer tests;
8. production Levels 1–99 frozen regressions;
9. full solution suite;
10. fresh non-incremental Release build;
11. `git diff --check`.

# Stop conditions

Stop when:

1. every eligible Level 200 destructive lane resolves to solid white throughout the hazard;
2. final renderer submissions prove both lane boundaries remain white;
3. green alternation is disabled only for Level 200;
4. first safe update restores ordinary rails;
5. peak-hold correction remains intact;
6. Pulsar movement remains intact;
7. mid-flip behavior remains intact;
8. recording/playback remains intact;
9. Levels 1–99 remain unchanged;
10. required validation passes;
11. paired AI records are complete;
12. Neal receives the manual diagnostic command.

Do not attempt another white/green implementation in this task.

Do not change the two-update cadence globally.

Do not implement transition fading.

Do not change production Level 17.

Do not commit or push.

TEMPEST-END-LEVEL200-PULSAR-SOLID-WHITE-LANE-DIAGNOSTIC-COMPLETE
# Tempest C#: Pulsar Audio Fidelity Investigation Using MAME Reference

**Task:** Focused, read-only investigation of the unsuccessful ROM-informed Pulsar sound.

**Objective:** Determine why the current C# POKEY-generated Pulsar sound resembles static rather than the original arcade game's distinctive rhythmic, rattlesnake-like sound.

Use the newly supplied MAME audio recording and waveform screenshot as primary audible-reference evidence.

Do not implement corrections during this task.

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete token beginning with `TEMPEST-` appears on a line by itself.

The token must begin with `TEMPEST-END-` and contain only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not appended agent context.

If the check fails, stop before any project action and explain why.

## 1. Current project status

The Tempest C# project implements Levels 1–99.

All required gameplay functionality is complete.

The accepted Pulsar gameplay-timing correction is closed.

The bonus-life scoring and presentation milestone is also closed.

The recent POKEY audio implementation introduced a managed C# synthesizer for:

1. Bonus-life audio.
2. Pulsar audio.

Neal has now manually evaluated both sounds.

### Bonus-life sound

**MANUAL ACCEPTANCE: PASS.**

Neal reports that the new ROM-informed bonus-life sound is nearly identical to the reference WAV.

Preserve it exactly.

Do not modify bonus-life synthesis, its ROM register program, sound timing, or playback behavior.

### Pulsar sound

**MANUAL ACCEPTANCE: FAILED FOR AUDIO FIDELITY.**

Neal reports that:

- The new POKEY-generated Pulsar sound is worse than the previous implementation.
- It resembles static noise.
- It lacks the recognizable rhythmic character of the arcade sound.
- The previous `pulse.wav` was also an unsatisfactory temporary approximation.
- Neither version is acceptable as the final Pulsar sound.

Neal describes the original arcade sound as resembling a **rattlesnake**.

The distinctive rhythmic rattling is essential to the game's audio character.

The objective is not merely to reduce noise or adjust loudness.

It is to reproduce the original sound's recognizable rhythmic structure.

## 2. Required investigation references

Read the completed reports:

`AI-Logs/Reports/2026-12-21-pokey-bonus-pulsar-audio-investigation-report.md`

`AI-Logs/Reports/2026-12-21-pokey-bonus-pulsar-audio-implementation-report.md`

Reuse their established ROM findings.

Do not repeat the broad POKEY investigation.

Inspect the current C# synthesis and audio-event paths only as needed.

Use the project-local Atari ROM disassembly to verify specific disputed interpretations.

Do not conduct unrelated ROM research.

## 3. New MAME audio reference

Neal supplied:

`TEMP/Sounds/MAME-Pulse.wav`

This file is explicitly authorized for audio analysis.

It contains an original MAME Pulsar sound recording.

Treat it as a primary audible-reference source.

### Important recording qualifications

The file contains:

- Leading silence.
- Trailing silence.
- An unwanted pop at the beginning.
- An unwanted pop at the end.

These are recording artifacts.

Ignore them when analyzing the Pulsar sound.

Do not treat the total WAV duration as the duration of the sound.

Do not mistake the recording pops for POKEY waveform behavior.

Preserve the original WAV unchanged.

### Level 17 timing observation

Neal has clarified that the actual Pulsar sound shown in the waveform is approximately:

**0.35 seconds long.**

This represents one observed Pulsar sound on MAME Level 17.

Treat this as direct reference evidence.

It is not necessarily the duration of:

- The complete Pulsar gameplay cycle.
- The destructive phase.
- The safe phase.
- Pulsar sounds on every other level.

Do not automatically equate these quantities.

## 4. Authorized waveform screenshot

Neal supplied:

`UserData/Screenshots/PulseWaveForm.png`

This image is explicitly authorized for inspection.

Do not inspect unrelated screenshots, images, video frames, or contact sheets.

### Visible characteristics

The screenshot shows:

- An initial irregular waveform region.
- Repeated sharply defined amplitude changes.
- Short plateaus at different amplitude levels.
- A recurring stepped waveform structure.
- Approximately 0.35 seconds of meaningful sound.

Neal describes the audible effect as rattlesnake-like.

Investigate whether the visible steps correspond to the ROM's repeating POKEY volume sequence.

Do not assume that correspondence without measurement.

The waveform screenshot is useful supporting evidence.

Use the WAV itself for quantitative analysis.

## 5. Analyze the meaningful MAME sound

Perform bounded audio analysis of the supplied WAV.

Determine:

1. Sample rate and channel count.
2. Approximate meaningful-signal boundaries.
3. Duration of the audible Pulsar event.
4. Repeating amplitude-envelope pattern.
5. Dominant modulation frequency.
6. Repetition stability.
7. Noise spectrum and tonal components.
8. Attack and termination characteristics.
9. Whether the rhythmic structure is primarily amplitude modulation, noise gating, or another mechanism.

Exclude leading/trailing silence and recording pops.

Use a bounded analysis window.

Do not modify the reference WAV.

If analysis requires intermediate files, keep them outside protected user directories and do not stage or commit them.

Avoid generating extensive visual reports.

A concise numerical description is preferred.

## 6. Analyze the current C# Pulsar synthesis

Inspect:

`src/Tempest.Game/Systems/PokeyAudioSynthesis.cs`

`src/Tempest.Game/Systems/TempestAudioPrograms.cs`

`src/Tempest.Game/Systems/AudioSystem.cs`

`src/Tempest.Game/Systems/AudioEvents.cs`

Relevant Pulsar audio integration in:

`src/Tempest.Game/TempestGame.cs`

Determine how the current implementation generates the Pulsar waveform.

Examine:

- POKEY clock progression.
- 28-clock prescaling.
- AUDF2 divider behavior.
- AUDC2 distortion interpretation.
- 5-bit polynomial gating.
- 17-bit polynomial generation.
- Noise-output selection.
- Volume progression.
- PCM averaging.
- DC removal.
- Attack/release processing.
- Output scaling.
- Playback start and stop behavior.

Identify the actual C# output characteristics rather than relying solely on intended code behavior.

Where practical, produce a bounded in-memory diagnostic waveform from the existing synthesizer without modifying production source.

Compare its envelope and rhythmic structure with the MAME reference.

Do not introduce new permanent test infrastructure during this read-only investigation.

## 7. Verify ROM volume modulation

The previous investigation identified:

- POKEY #2.
- Channel 2.
- AUDF2 = $02.
- AUDC2 volume sequence:

`$01, $03, $05, $07, $09, $0B, $0D, $0F`

The sequence repeats at approximately:

**30.76 Hz**, assuming the nominal 246.09375 Hz sound-sequencer cadence.

Investigate whether:

1. The C# implementation produces this sequence correctly.
2. The sequence produces corresponding amplitude changes in the generated PCM.
3. Those changes survive averaging and filtering.
4. The MAME waveform exhibits a comparable repetition frequency.
5. The MAME waveform's stepped pattern matches the expected volume progression.

Separate ROM-backed facts from calculated expectations.

If the measured MAME modulation differs, investigate the discrepancy rather than forcing the recording to match the current interpretation.

## 8. Verify polynomial-noise behavior

The current synthesizer implements a subset of POKEY noise generation.

Determine whether its output matches the relevant POKEY behavior.

Focus on:

- 17-bit polynomial feedback.
- 5-bit polynomial gating.
- Polynomial initialization.
- Clock advancement.
- Output selection.
- AUDC distortion decoding.
- Relationship between divider ticks and polynomial output.

Use existing reference implementations only where necessary.

Relevant sources include:

- The local Atari ROM disassembly.
- Existing POKEY investigation findings.
- `mrk-its/web-pokey`.
- `qarl/arcade-js`.
- Relevant Tempest FPGA POKEY implementations.

Do not repeat broad GitHub searches.

Do not copy third-party code.

Do not introduce dependencies.

## 9. Investigate filtering and output processing

The current implementation includes:

- Box-average downsampling.
- DC removal.
- Attack/release shaping.
- Gain clamping.
- PCM16 output.

Determine whether these operations suppress or obscure the intended rhythmic modulation.

In particular, distinguish:

1. Incorrect raw POKEY waveform generation.
2. Correct raw waveform but incorrect output filtering.
3. Correct synthesis but incorrect volume envelope.
4. Correct waveform but incorrect playback timing.
5. A combination of these problems.

Do not assume the synthesizer is wrong merely because the final sound is wrong.

Use evidence to isolate the responsible stage.

## 10. Reconsider Pulsar audio-event timing

The previous investigation concluded that:

- Audible POKEY programming begins on safe-phase entry.
- Destructive-phase entry mutes or terminates it.

The implementation follows that interpretation.

However, Neal's MAME recording shows approximately 0.35 seconds of one Pulsar sound on Level 17.

Determine whether the observed duration and audible structure are consistent with the current phase-trigger interpretation.

Investigate whether:

- The sound starts at the correct phase boundary.
- The sound should persist for the entire safe interval.
- The ROM sound program contains internal timing or termination behavior not fully represented in C#.
- The current playback buffer or stop mechanism changes the audible result.

Do not reverse the current audio trigger policy without evidence.

Do not change the accepted gameplay oscillator.

If the MAME recording alone cannot establish phase alignment, explicitly identify that limitation.

Do not infer phase timing solely from the WAV duration.

## 11. Determine the root cause

Produce a prioritized explanation for why the C# sound lacks the arcade's rhythmic rattling.

For each plausible cause, identify:

- Supporting evidence.
- Contradictory evidence.
- Whether the problem occurs in raw synthesis, filtering, or playback.
- Whether it explains the measured MAME/C# difference.
- The smallest corrective action.

Distinguish:

- Established defects.
- Strong hypotheses.
- Remaining uncertainty.

Avoid speculative parameter tuning.

Do not continue indefinitely narrowing insignificant uncertainties.

## 12. Recommend a focused correction

Recommend the smallest justified C#/.NET correction.

Preserve:

- Successful bonus-life sound.
- Shared POKEY architecture.
- Existing Raylib integration.
- Accepted Pulsar gameplay timing.
- All other gameplay behavior.

Do not introduce:

- Native libraries.
- Other programming languages.
- External binaries.
- New audio frameworks.
- A complete POKEY emulator unless demonstrably necessary.

If the defect is in the shared synthesizer, recommend a correction that preserves the already accepted bonus-life output.

If necessary, isolate Pulsar-specific synthesis behavior rather than changing unrelated sound generation.

Do not implement the correction during this investigation.

## 13. Proposed validation

Recommend focused automated tests for a later implementation.

Include:

1. Correct polynomial sequences.
2. Correct AUDC distortion behavior.
3. Correct volume progression.
4. Measurable rhythmic modulation.
5. Comparison with the MAME reference.
6. Correct output filtering.
7. Correct playback duration.
8. Correct audio start/stop behavior.
9. One global sound for multiple Pulsars.
10. No changes to gameplay timing.
11. No changes to bonus-life audio.

Use deterministic tests where possible.

Do not require waveform samples to match MAME byte-for-byte.

Prefer meaningful comparisons of modulation, envelope, spectrum, and timing.

## 14. Repository protection

This is a read-only investigation.

Do not:

- Modify production source.
- Modify tests.
- Change audio files.
- Add dependencies.
- Modify the MAME reference.
- Modify the waveform screenshot.
- Change gameplay timing.
- Stage, commit, or push.
- Launch the interactive game.
- Launch MAME.
- Begin another broad audio investigation.

Preserve unrelated worktree contents.

Do not reset, clean, stash, or overwrite files.

Do not treat unrelated files merely open in VS Code as task input.

No unrelated image/frame analysis is authorized.

## 15. Reporting

Save the substantive prompt under:

`AI-Logs/Prompts`

Create one corresponding concise investigation report under:

`AI-Logs/Reports`

Use descriptive date-prefixed paired filenames.

Do not modify historical reports.

The report must include:

### A. Executive conclusion

- Root cause established, probable, or unresolved.
- Recommended next action.

### B. MAME reference analysis

- Meaningful audio duration.
- Excluded recording artifacts.
- Modulation frequency.
- Envelope structure.
- Relevant spectral characteristics.

### C. Current C# analysis

- Raw synthesis behavior.
- Volume modulation.
- Polynomial behavior.
- Filtering effects.
- Playback behavior.

### D. ROM reconciliation

- Relevant register program.
- Expected modulation.
- Agreement or disagreement with MAME evidence.

### E. Recommended correction

- Smallest justified change.
- Expected audible improvement.
- Risks to the accepted bonus-life sound.
- Risks to Pulsar gameplay timing.

### F. Validation plan

- Focused automated tests.
- Manual listening comparison.

### G. Repository status

Confirm:

- No production or test modifications.
- No dependencies added.
- No Git staging, commit, or push.
- Protected reference files preserved.

## 16. Completion criteria

The investigation is complete when:

1. The meaningful MAME Pulsar waveform has been analyzed.
2. Recording artifacts are excluded.
3. The approximately 0.35-second Level 17 observation is correctly interpreted.
4. The rhythmic modulation is measured where possible.
5. The current C# output is characterized.
6. ROM volume and polynomial behavior are reconciled with the evidence.
7. The likely cause of the static-like sound is identified or uncertainty is bounded.
8. A focused correction is recommended.
9. Regression safeguards are proposed.
10. Existing gameplay and repository contents remain unchanged.

Do not implement the recommendation.

Do not initiate another investigation automatically.

Stop after completing the investigation report.

Neal will review the findings before authorizing implementation.

TEMPEST-END-PULSAR-AUDIO-RHYTHM-INVESTIGATION
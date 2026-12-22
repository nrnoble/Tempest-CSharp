# Tempest C#: Atari POKEY Audio Fidelity Investigation

**Task:** Focused, read-only investigation of the original Atari Tempest POKEY sound generation.

**Objective:** Determine how the arcade game generates its bonus-life and Pulsar sounds, evaluate relevant open-source POKEY implementations, and recommend the smallest maintainable C#/.NET approach for improving audio fidelity.

Do not implement audio changes during this task.

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete token beginning with `TEMPEST-` appears on a line by itself.

The token must begin with `TEMPEST-END-` and contain only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not appended agent context.

If the check fails, stop before any project action and explain why.

## 1. Project context

The Tempest C# project implements the complete production campaign, Levels 1–99.

All required gameplay functionality has been implemented. Remaining milestones concern fidelity improvements and corrections.

Recently completed and manually accepted milestones include:

- Corrected production Pulsar gameplay timing.
- Configurable score-based bonus lives.
- Starting-level completion bonus-life correction.
- Separate starting-level completion life.
- Arcade-style bonus-life tube-color animation.
- Programmatically synthesized bonus-life sound.

The current synthesized bonus-life sound works and is acceptable to Neal.

However, it does not sound sufficiently close to the original arcade effect.

Neal also wants to improve the existing Pulsar sound.

These are audio-fidelity improvements, not functional blockers.

Preserve all accepted gameplay and presentation behavior.

## 2. Mandatory architectural constraints

**The Tempest project must remain entirely C#/.NET.**

Do not introduce:

- JavaScript runtime dependencies.
- Python runtime dependencies.
- Native C/C++ libraries.
- Rust binaries.
- FPGA components.
- External non-.NET executables.
- Native audio-emulation DLLs.
- Additional language runtimes.

Existing accepted project dependencies and audio infrastructure remain available.

Do not replace or redesign the existing audio architecture without evidence that doing so is necessary.

Open-source implementations in other languages may be inspected as technical references.

Their code must not be copied, translated, vendored, or incorporated during this investigation.

Any future implementation must be maintainable C# using .NET-compatible facilities.

Prefer a small, reusable solution over a complete POKEY emulator unless evidence establishes that broader emulation is necessary.

## 3. Investigation scope

Investigate two sounds:

### A. Bonus-life sound

Determine how original Atari Tempest generates the sound played when an additional life is awarded.

Focus on:

- POKEY chip selection.
- Audio channels.
- Frequency registers.
- Distortion settings.
- Volume settings.
- Register update sequence.
- Pitch progression.
- Duration.
- Envelope or amplitude progression.
- Multiple-channel interaction, if present.

Compare the findings with the current C# synthesized effect.

### B. Pulsar sound

Determine how the arcade generates the characteristic Pulsar audio.

Focus on:

- POKEY channels.
- Frequency and distortion.
- Pulse-related pitch changes.
- Sound duration.
- Audio update cadence.
- Relationship between Pulsar gameplay state and sound state.
- Whether the sound restarts or changes continuously.
- How overlapping Pulsars affect audio.

Do not assume that each Pulsar independently generates a separate sound.

Establish the actual ROM-backed relationship.

### Scope restriction

Do not investigate every Tempest sound effect.

Do not begin a whole-game audio redesign.

The objective is to understand and improve these two specific sounds.

## 4. Primary evidence: Atari ROM

Use the existing project-local Atari Tempest disassembly.

The ROM is the primary authority for the game's sound-programming behavior.

Identify the routines responsible for:

1. Bonus-life sound activation.
2. Pulsar sound activation.
3. POKEY register writes.
4. Frequency and distortion changes.
5. Volume and duration control.
6. Sound termination or replacement.

Trace the relevant execution paths sufficiently to explain how each effect is generated.

Identify:

- Relevant ROM addresses.
- Routine names.
- POKEY register addresses.
- Constants.
- Tables.
- Update cadence.
- Sound state transitions.

Distinguish direct ROM evidence from interpretation.

### Important distinction

Separate:

**Game sound programming**

The register values and update sequences written by Tempest.

**POKEY sound synthesis**

How the chip transforms those register values into audible waveforms.

Do not confuse a ROM frequency-register value with an actual audio frequency in Hz without applying the relevant POKEY clock and divider behavior.

Do not infer a waveform from register values alone when distortion or polynomial behavior is involved.

## 5. Current C# audio architecture

Inspect the existing audio implementation.

Relevant areas may include:

- AudioSystem.
- BonusLifeAudioSynthesis.
- Pulsar audio preparation.
- Audio event dispatch.
- Sound caching.
- Raylib integration.
- Existing pitch-preservation processing.

Determine:

1. How the bonus-life sound is currently generated.
2. How the Pulsar sound is currently generated.
3. Which parts are based on arcade evidence.
4. Which parts are approximations.
5. Which POKEY characteristics are missing.
6. Whether existing audio infrastructure can support more faithful synthesis.
7. Whether a shared C# synthesis component would benefit both sounds.

Do not modify source code.

### Preserve accepted Pulsar behavior

The corrected Pulsar gameplay oscillator is complete and manually accepted.

Do not change:

- Pulsar cycle timing.
- Destructive-phase timing.
- Safe-phase timing.
- Enemy movement.
- Damage.
- Synchronization.
- Level configurations.

Audio fidelity must be improved independently of gameplay mechanics.

The previously accepted Level 200 diagnostic audio preparation is also protected.

## 6. Reference audio

The existing bonus-life reference is:

`sfx/bonus.wav`

This file is explicitly authorized for audio inspection.

It is read-only reference material.

Compare its measurable characteristics with the current synthesized implementation.

Consider:

- Duration.
- Pitch contour.
- Harmonic or noise character.
- Amplitude envelope.
- Repeated tonal patterns.
- Relative loudness.

Do not assume that a perceptually similar waveform necessarily reproduces POKEY behavior correctly.

If existing Pulsar audio references are explicitly identified in current project documentation, they may be considered as references.

Do not search unrelated user media directories for additional recordings.

Do not inspect screenshots, video frames, or unrelated image assets.

No image/frame analysis is authorized for this task.

## 7. GitHub reference investigation

Evaluate a small, representative selection of existing open-source POKEY implementations.

These are investigation sources only.

### Tempest-specific references

**Videodr0me/Arcade-Tempest_MiSTer**

https://github.com/Videodr0me/Arcade-Tempest_MiSTer

Purpose:

- Tempest arcade hardware integration.
- POKEY implementation.
- Chip clocking and register interface.

**blahm1dplays/Arcade-Tempest_MiSTer**

https://github.com/blahm1dplays/Arcade-Tempest_MiSTer

Purpose:

- Alternative Tempest hardware implementation.
- Dual-POKEY integration.
- Arcade-specific sound behavior.

**qarl/arcade-js**

https://github.com/qarl/arcade-js

Purpose:

- Tempest-specific software audio synthesis.
- Dual-POKEY voice handling.
- Potentially useful examples of a limited synthesis implementation.

### General-purpose POKEY references

**mrk-its/web-pokey**

https://github.com/mrk-its/web-pokey

Purpose:

- Software POKEY emulation.
- Frequency dividers.
- Polynomial noise generation.
- Linked channels.
- High-pass filtering.
- Register-driven synthesis.

**nmikstas/atari_pokey**

https://github.com/nmikstas/atari_pokey

Purpose:

- Hardware-oriented POKEY recreation.
- Chip-level timing and signal behavior.

**ivop/pokeysynth**

https://github.com/ivop/pokeysynth

Purpose:

- POKEY sound synthesis.
- Practical sound-generation techniques.

### Evaluation criteria

For each useful reference, determine:

1. Which POKEY features it implements.
2. Whether those features matter for the two Tempest sounds.
3. Whether the implementation is complete or approximate.
4. Whether its behavior is documented or tested.
5. Whether its design can inform a clean C# implementation.
6. Whether its license permits future reuse or adaptation.

Do not assume all implementations are equally accurate.

Do not assume GitHub code is authoritative over the Atari ROM.

### Investigation limits

Inspect the most relevant source files rather than entire repositories.

Avoid broad repository cloning or exhaustive code searches.

Stop once sufficient evidence exists to recommend an architecture.

Do not import external code.

Do not modify GitHub repositories.

## 8. POKEY characteristics to evaluate

Investigate only the chip features relevant to the two target effects.

Potential characteristics include:

- Audio frequency dividers.
- Channel clock selection.
- AUDF register interpretation.
- AUDC register interpretation.
- AUDCTL configuration.
- Distortion modes.
- Polynomial noise generators.
- Channel linking.
- High-pass filtering.
- Volume-only operation.
- Output mixing.
- Nonlinear output characteristics.
- Register-write timing.

These are candidate investigation areas.

Do not implement every feature merely because it exists in POKEY.

Identify which features the original Tempest sounds actually use.

The goal is to reproduce the required behavior with minimal unnecessary complexity.

## 9. Evaluate C# implementation alternatives

Compare three approaches.

### Option A: Improve existing procedural synthesis

Retain the current audio architecture.

Improve the bonus-life and Pulsar waveforms using ROM-informed frequency, distortion, and envelope behavior.

Advantages may include:

- Small implementation.
- Low maintenance.
- Minimal integration changes.

Potential limitation:

- Incomplete POKEY waveform fidelity.

### Option B: Small reusable C# POKEY-inspired synthesizer

Implement only the POKEY features needed by the two sounds.

Possible components:

- Register-driven frequency control.
- Relevant distortion and polynomial modes.
- Deterministic waveform generation.
- Volume and envelope handling.
- Multiple-channel mixing where required.

This is the preferred candidate if the evidence supports it.

### Option C: More complete managed C# POKEY emulation

Implement a broader set of POKEY audio behavior in managed C#.

Consider this only if Options A and B cannot reasonably reproduce the two effects.

Do not recommend a complete emulator merely because existing reference projects implement one.

### Required recommendation

Compare:

- Expected fidelity.
- Complexity.
- Maintainability.
- Integration effort.
- Runtime performance.
- Testing requirements.
- External dependencies.
- Future usefulness for other Tempest sounds.

Recommend one approach with clear technical justification.

Do not implement it.

## 10. Audio timing and determinism

Evaluate how future POKEY-informed synthesis should interact with the existing simulation.

Important considerations:

- Game simulation runs at a deterministic fixed-step cadence.
- Audio samples are generated at a much higher rate.
- POKEY register updates may occur at game-state boundaries.
- Audio sample generation must not alter gameplay timing.
- Multiple sound events may overlap.
- Existing sound events must remain reliable.

Recommend an architecture that separates:

1. Game sound-event generation.
2. POKEY register or sound-state progression.
3. Audio sample generation.
4. Playback through existing audio infrastructure.

Do not introduce unnecessary real-time threading or complex synchronization.

Determine whether precomputed in-memory sound buffers are sufficient or whether continuous synthesis is required for either effect.

Preserve deterministic behavior wherever practical.

## 11. Licensing and provenance

For each GitHub implementation considered useful, record:

- Repository name.
- Relevant source file.
- License and applicable notices, if identifiable.
- Whether code reuse or translation would be permitted.
- Any uncertainty.

Do not copy source code into Tempest.

Do not reproduce substantial copyrighted source material in the report.

Use concise explanations of algorithms and behavior.

A clean C# implementation informed by documented hardware behavior is preferable to an unnecessary third-party dependency.

If licensing is unclear, recommend reference-only use pending clarification.

## 12. Investigation boundaries

This is a read-only investigation.

Authorized:

- Inspect existing project source.
- Inspect local ROM disassembly.
- Inspect authorized audio reference.
- Inspect selected public GitHub repositories.
- Perform bounded audio measurements or calculations.
- Produce an evidence-based report.

Not authorized:

- Modify production code.
- Modify tests.
- Change audio files.
- Add dependencies.
- Download or vendor third-party libraries into the repository.
- Introduce native binaries.
- Modify gameplay timing.
- Stage, commit, or push Git changes.
- Launch the interactive game.
- Perform unrelated ROM investigations.

No MAME MCP development is authorized.

If direct MAME audio measurements would materially resolve an important uncertainty, identify the proposed measurement in the report rather than expanding this task into MCP implementation.

The only authorized repository file creation is the paired AI prompt/report documentation.

Preserve the existing dirty worktree and unrelated assets.

Do not treat unrelated open VS Code files as task input.

## 13. Execution efficiency

Keep the investigation bounded and proportional.

Recommended order:

1. Locate the relevant ROM sound routines.
2. Understand current C# synthesis.
3. Identify missing POKEY features.
4. Inspect selected GitHub references.
5. Compare implementation alternatives.
6. Produce one actionable recommendation.

Do not repeatedly investigate already-established findings.

Do not run the full solution test suite.

Do not perform broad audio-system audits.

Use explicit timeouts for commands and bounded analyses.

Follow existing Windows-security and stall self-stop instructions.

If an investigation path becomes unproductive, stop that path and report the limitation.

Do not wait indefinitely for interactive input.

## 14. Required report

Save this substantive prompt under:

`AI-Logs/Prompts`

Create one corresponding investigation report under:

`AI-Logs/Reports`

Use descriptive date-prefixed paired filenames.

Do not modify historical reports.

The report should contain:

### A. Executive conclusion

- Recommended C# synthesis approach.
- Expected fidelity improvement.
- Whether broader POKEY emulation is necessary.
- Remaining uncertainty.

### B. Bonus-life sound

- ROM routines and addresses.
- Register programming.
- Timing and pitch behavior.
- Comparison with current synthesis.
- Missing characteristics.

### C. Pulsar sound

- ROM routines and addresses.
- Register programming.
- Relationship to Pulsar gameplay.
- Comparison with current synthesis.
- Missing characteristics.

### D. GitHub reference evaluation

For each relevant project:

- Repository and source locations.
- Useful implementation characteristics.
- Accuracy or completeness limitations.
- Licensing considerations.
- Relevance to C#.

### E. Architecture recommendation

Compare Options A, B, and C.

Recommend the smallest maintainable C#/.NET implementation capable of achieving useful fidelity improvements.

Identify likely production files or components affected by a future implementation.

### F. Proposed validation

Recommend focused automated tests covering:

- Frequency generation.
- Relevant distortion modes.
- Envelope behavior.
- Sample generation.
- Channel mixing.
- Event triggering.
- Audio duration.
- Determinism.
- Existing audio regression protection.
- Unchanged Pulsar gameplay timing.

### G. Manual acceptance

Define practical listening comparisons for Neal.

Use the supplied bonus WAV and original MAME gameplay as references.

Neal's listening remains the final audio-fidelity authority.

### H. Repository status

Confirm:

- No production files modified.
- No tests modified.
- No dependencies added.
- No external binaries introduced.
- No Git staging, commit, or push.
- Unrelated worktree changes preserved.

## 15. Completion criteria

The investigation is complete when:

1. Relevant Tempest bonus-life sound programming is identified or remaining uncertainty is bounded.
2. Relevant Pulsar sound programming is identified or remaining uncertainty is bounded.
3. Required POKEY synthesis features are understood.
4. Current C# audio limitations are documented.
5. Selected GitHub implementations are evaluated.
6. Licensing considerations are recorded.
7. A maintainable C#/.NET approach is recommended.
8. Implementation scope is bounded.
9. Focused automated validation is proposed.
10. Manual listening criteria are documented.
11. Existing gameplay and repository contents remain unchanged.

Do not implement the recommendation.

Do not initiate a second investigation automatically.

Stop after completing the investigation report.

Neal will review the findings before authorizing any audio implementation.

TEMPEST-END-POKEY-BONUS-PULSAR-AUDIO-INVESTIGATION
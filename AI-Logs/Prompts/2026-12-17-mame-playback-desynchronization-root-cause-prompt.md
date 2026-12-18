# Tempest MAME MCP: Diagnose Major Recorded-Input Playback Desynchronization

**Task type:** Focused, read-only root-cause investigation

**Scope:** MAME MCP playback initialization and execution environment

**Objective:** Identify the most likely demonstrated cause of major recorded-input playback divergence and determine the smallest justified correction.

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing repositories, locate the unique completion token near the end of this task.

Verify that exactly one complete token beginning with `TEMPEST-` appears on a line by itself. The token must begin with `TEMPEST-END-` and contain only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects truncated or incomplete user instructions, not automatically appended context.

If exactly one valid token cannot be found, stop before any project or repository action and explain why.

## 1. Background

The MAME MCP now supports optional native recorded-input playback.

Its implementation has successfully demonstrated:

- Playback-file loading.
- Automatic initial Spacebar acknowledgment.
- Debugger bridge connectivity.
- Active player-controlled gameplay.
- Breakpoint installation and cleanup.
- Normal playback completion.
- Managed process cleanup.

The automated test suite previously passed 484 tests with 18 skipped.

However, both supplied recordings have demonstrated major gameplay divergence under MCP-controlled playback.

### Original recording

`C:\Users\nrnob\Downloads\MAME089\inp\MAME-Lvl1-3-1.inp`

This recording was originally created at 0.5 speed.

It successfully replays Levels 1-3 during Neal's normal manual MAME playback but becomes desynchronized under MCP playback.

### New recording

`C:\Users\nrnob\Downloads\MAME089\inp\MCP-TestFile1.inp`

Neal reset MAME to default settings and recorded this file at normal speed.

During normal manual playback, it:

1. Completes Level 1.
2. Completes Level 2.
3. Completes Level 3.
4. Exits Level 3.
5. Begins Level 4.
6. Ends approximately 1-2 seconds into Level 4.

During MCP playback, however:

- Level 1 begins successfully.
- The Blaster moves and fires.
- The gameplay diverges substantially.
- All five lives are eventually lost on Level 1.
- The recording continues to its normal endpoint without completing the expected levels.

The latest validation confirmed:

- Active Level 1 at frame 730.
- Zero lives remaining by frame 3151.
- No verified Level 2 or Level 3 progression.
- Normal recording completion at frame 6070.
- Normal process exit and cleanup.

## 2. Critical clarification from Neal

**The playback is not merely one or two frames out of synchronization.**

Neal directly observed that Blaster movement and firing are substantially different from the expected recorded gameplay.

The discrepancy appears almost immediately after Level 1 begins.

The actual cause may occur before gameplay begins.

A small initial timing or state difference could theoretically lead to substantial later divergence, but that is not established.

Do not assume that this is a minor frame-offset problem.

Do not attempt arbitrary millisecond delays, frame shifts, input offsets, or timing compensation.

The objective is to determine why the same recorded inputs produce substantially different gameplay under MCP control.

**No additional recording files are needed or requested.**

Do not recommend creating another recording.

## 3. Environment

MAME version: 0.289

Executable:

`C:\Users\nrnob\Downloads\MAME089\mame.exe`

Driver:

`tempest2`

Installed MCP:

`C:\Users\nrnob\Tools\mame-mcp`

Primary recording:

`C:\Users\nrnob\Downloads\MAME089\inp\MCP-TestFile1.inp`

Known successful manual launch:

`C:\Users\nrnob\Downloads\MAME089\mame.exe tempest2 -playback MCP-TestFile1.inp`

The manual launch uses MAME's installation directory as the working directory.

The MCP uses isolated session directories and explicitly constructed configuration paths.

The MCP also enables its plugin and debugger infrastructure and automatically acknowledges the initial playback prompt.

These differences are candidates for investigation, not established causes.

## 4. Investigation strategy

This investigation must be evidence-driven and narrowly bounded.

**Start with the existing source, launch metadata, MAME configuration, and preserved execution evidence.**

Do not immediately run another complete playback.

The objective is to identify a concrete difference capable of explaining major input or gameplay divergence.

Prioritize the following areas in order.

### A. Compare effective MAME launch environments

Reconstruct the effective manual and MCP launch configurations.

Compare:

- Executable identity and version.
- ROM driver and ROM search paths.
- Working directory.
- Configuration search paths.
- Effective MAME options.
- Input configuration.
- Controller mappings.
- Analog spinner settings.
- DIP-switch settings.
- NVRAM and persistent machine state.
- Plugin and debugger startup options.
- Recording playback options.

Do not limit the comparison to command-line arguments.

Determine which configuration files and settings MAME actually loads in each environment.

Distinguish differences that merely affect presentation from differences capable of changing emulated gameplay or input interpretation.

Do not assume every configuration difference is relevant.

### B. Examine recorded-input interpretation

Investigate how MAME 0.289 reads and applies native `.inp` recordings.

Focus on:

- Input-port initialization.
- Recorded digital button states.
- Recorded analog spinner values.
- Analog sensitivity and related configuration.
- Input playback frame alignment.
- Playback initialization.
- Whether configuration differences can change the interpretation of recorded inputs.

Tempest uses spinner movement, so analog input interpretation deserves particular attention.

Determine whether the MCP environment could interpret the same recorded spinner values differently from normal manual playback.

Use MAME source or existing local documentation where available.

Do not speculate about MAME internals without supporting evidence.

### C. Compare initial machine state

Determine whether manual and MCP playback begin from equivalent emulated machine states.

Examine relevant differences involving:

- Machine reset and initialization.
- Persistent state.
- DIP switches.
- Game options.
- Initial player state.
- Random-number-generator initialization, if relevant.
- Playback startup sequence.

Do not assume random-number differences are responsible.

Investigate them only insofar as available evidence establishes a plausible mechanism.

### D. Examine MCP startup behavior

Review the current MCP playback initialization sequence.

Specifically determine whether:

- Debugger startup changes when emulation begins.
- Automatic Spacebar acknowledgment occurs at the appropriate stage.
- Playback input consumption begins before or after acknowledgment.
- MCP startup can introduce unintended emulated input.
- Any initialization step advances emulation unexpectedly.
- The debugger/plugin environment could affect recorded-input interpretation.

The previous implementation established that the bridge connects and playback completes.

Do not repeat those basic capability investigations.

Focus on differences capable of changing gameplay.

### E. Examine existing failure evidence

Review the preserved evidence from the two failed playback validations.

Identify whether existing logs, metadata, RAM samples, or configuration records establish:

- A specific configuration mismatch.
- A different initial machine state.
- An input interpretation discrepancy.
- An unexpected startup transition.
- Another concrete cause of divergence.

The earliest documented failed gameplay state is not necessarily the first divergent frame.

Do not claim to have identified the first divergent frame without direct evidence.

Do not perform frame-by-frame visual analysis.

## 5. Bounded experimental validation

This is primarily a read-only investigation.

A new runtime experiment is permitted only if source and existing evidence identify a specific, testable hypothesis.

Before running it, state:

1. The exact hypothesis.
2. The evidence supporting it.
3. What result would support or reject it.
4. Why existing evidence cannot answer the question.

Prefer a short controlled experiment over another complete playback.

Use the existing `MCP-TestFile1.inp` recording.

Do not create additional recordings.

Do not run repeated trial-and-error experiments.

If a runtime test is justified:

- Preserve the recording.
- Preserve existing MAME configuration.
- Preserve unrelated sessions.
- Use explicit startup and execution timeouts.
- Stop if meaningful progress stalls.
- Clean up only the owned process.
- Record the result whether successful or unsuccessful.

Do not use screenshots, image analysis, or video frames unless explicitly supplied and authorized in this task.

No such visual assets are authorized here.

If the cause can be established from existing evidence, do not run another playback merely to increase confidence.

## 6. Avoid previously exhausted approaches

Do not repeat the following without new evidence:

- Creating another recording.
- Testing the old recording at another speed.
- Copying only `tempest2.cfg` into the MCP session directory.
- Disabling the debugger as a generic diagnostic.
- Repeating full playback solely to reconfirm Level 1 failure.
- Arbitrarily adjusting timing or input delays.
- Investigating unrelated Tempest gameplay behavior.

The earlier implementation already tested copying `tempest2.cfg` and running without the debugger. Neither resolved the original recording's divergence.

These negative results must be respected.

## 7. Determine the smallest justified correction

If a specific cause is identified, explain:

- What differs between manual and MCP playback.
- Why that difference affects recorded gameplay.
- Which MCP component is responsible.
- The smallest maintainable correction.
- How the correction could be validated.
- What existing functionality must remain unchanged.

Do not implement the correction during this investigation.

If the evidence is inconclusive, identify the strongest remaining hypothesis and the single most useful discriminating test.

Do not produce a broad list of speculative future investigations.

Do not recommend another investigation merely because uncertainty remains.

## 8. Scope restrictions

Do not modify:

- Tempest C# gameplay.
- The accepted 20 Hz enemy-firing cadence.
- MAME executable or ROM files.
- Existing recordings.
- Existing MAME configuration.
- MCP production source.
- MCP test source.
- Existing historical reports.

Do not:

- Implement a correction.
- Add new playback features.
- Change debugger instrumentation.
- Perform arcade firing-frequency measurements.
- Recalibrate gameplay.
- Stage, commit, or push.

Preserve all existing worktree and index changes.

Follow established Windows security and bounded-execution policies.

## 9. Report

Save this prompt under `AI-Logs/Prompts`.

Create a corresponding date-prefixed investigation report under `AI-Logs/Reports`.

The report should be concise and decision-oriented.

Include:

### A. Confirmed findings

Identify relevant differences between manual and MCP playback.

For each important difference, state whether it is:

- VERIFIED.
- SUPPORTED BUT NOT PROVEN.
- RULED OUT.
- UNKNOWN.

### B. Root-cause assessment

Answer:

1. Is a concrete cause of playback divergence established?
2. Is there evidence of different recorded-input interpretation?
3. Is there evidence of different initial machine state?
4. Is there evidence that MCP startup changes playback behavior?
5. Which identified difference best explains the observed major divergence?

Do not present a hypothesis as a confirmed cause.

### C. Recommended action

Provide one of:

**CAUSE IDENTIFIED:** Specify the smallest correction and validation.

**CAUSE NOT ESTABLISHED, DISCRIMINATING TEST AVAILABLE:** Specify one narrowly bounded test and the result that would settle the question.

**INCONCLUSIVE:** Explain the specific limitation without recommending open-ended investigation.

### D. Implementation readiness

State whether the evidence is sufficient to proceed directly to a bounded MCP correction milestone.

If not, identify exactly what missing evidence prevents that decision.

Do not initiate implementation.

## 10. Completion criteria

This investigation is complete when the available evidence has been used to determine the most defensible next action for correcting MCP playback divergence.

Success does not require proving every possible cause.

The investigation must not become an open-ended effort to explain all MAME playback behavior.

The objective remains reliable MCP playback of Neal's existing recording, ultimately enabling direct arcade enemy-firing timing measurements.

The accepted Tempest C# gameplay remains unchanged.

Stop after investigation and reporting.

TEMPEST-END-MAME-PLAYBACK-DESYNCHRONIZATION-ROOT-CAUSE

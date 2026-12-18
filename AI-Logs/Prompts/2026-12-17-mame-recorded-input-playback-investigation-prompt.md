# Tempest MAME MCP: Recorded-Input Playback Investigation

**Task type:** Read-only investigation. Do not implement changes.

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing repositories, locate the completion token near the end of this task.

Verify that exactly one complete token beginning with `TEMPEST-` appears on a line by itself. The token must begin with `TEMPEST-END-` and contain only uppercase ASCII letters, digits, and hyphens.

VS Code-generated reminders, tagged-file information, attachment metadata, or other automatically appended agent context may follow the token. Such context does not invalidate the token.

This check detects incomplete or truncated user instructions, not automatically appended context.

If the required token is missing, incomplete, or duplicated, stop before taking any project action and explain the problem.

## Background

The previous MAME MCP arcade enemy-firing timing experiment captured debugger events but failed to establish a valid continuous gameplay interval.

Neal subsequently identified a likely explanation: MAME may have remained in attract mode throughout the experiment.

During attract mode, Tempest demonstrates gameplay for approximately 10–20 seconds, displays the leaderboard, displays the Tempest title, and repeats.

Consequently, observing enemies and gameplay on screen does not prove that an actual player-controlled game has started.

We want to investigate using an existing MAME recorded-input file to establish reproducible gameplay without relying on MCP-generated coin and start inputs.

## Environment

MAME version: 0.289

Executable:

`C:\Users\nrnob\Downloads\MAME089\mame.exe`

ROM driver:

`tempest2`

Recorded-input file:

`C:\Users\nrnob\Downloads\MAME089\inp\MAME-Lvl1-3-1.inp`

Known working command:

`C:\Users\nrnob\Downloads\MAME089\mame.exe tempest2 -playback MAME-Lvl1-3-1.inp`

MAME requires appropriate working-directory and configuration resolution. Launching the executable from an unrelated directory has previously caused ROM-resolution failures.

The investigation must preserve these requirements.

## Investigation objectives

### 1. Examine existing MCP launch architecture

Locate the current MAME MCP implementation and determine:

- How MAME processes are launched.
- How executable paths, working directories, ROM names, and command-line arguments are constructed.
- Whether arbitrary MAME command-line arguments are already supported.
- Whether recorded-input playback could be enabled through existing configuration.
- Whether the MCP assumes that coin and start inputs must be generated programmatically.

Identify the relevant files, methods, and configuration mechanisms.

Do not modify them.

### 2. Investigate recorded-input playback compatibility

Determine whether the existing MCP can launch:

`tempest2 -playback MAME-Lvl1-3-1.inp`

Investigate whether MAME requires the filename, an absolute path, or particular working-directory handling.

Verify that the recording exists and inspect only the metadata necessary to establish compatibility.

Do not modify, replace, regenerate, or overwrite the recording.

Determine whether playback:

- Reproduces the recorded coin/start sequence.
- Enters actual gameplay rather than remaining in attract mode.
- Advances through the recorded gameplay.
- Ends normally when the recording finishes.
- Requires any special MCP process-lifecycle handling.

Distinguish behavior verified directly from behavior inferred from documentation or source code.

### 3. Investigate debugger instrumentation compatibility

Determine whether recorded-input playback can operate simultaneously with the existing MCP debugger instrumentation.

Specifically examine compatibility with the previously used breakpoints:

- `$A2A6`
- `$A2CC`
- `$A2F9`

Determine whether breakpoint collection could interfere with playback timing, synchronization, or completion.

Do not assume that breakpoint execution counts directly represent enemy firing frequency.

Identify what each breakpoint measures according to available code or existing investigation evidence.

### 4. Establish reliable measurement boundaries

Investigate how the MCP could distinguish:

1. Initial attract-mode presentation.
2. Recorded gameplay.
3. Game Over or recording completion.
4. Any subsequent attract-mode presentation.

Determine whether the recording or existing MCP instrumentation provides a reliable way to establish the active-gameplay interval.

Do not use the presence of visible enemies, the appearance of a tube, or a single unverified RAM byte as sufficient proof of active gameplay.

Prefer deterministic evidence over estimated transition times.

The objective is to prevent another experiment from combining gameplay and attract-mode events into one timing measurement.

### 5. Assess implementation requirements

Determine the smallest maintainable MCP modification, if any, needed to support optional recorded-input playback.

Preserve:

- Existing interactive MAME sessions.
- Existing debugger instrumentation.
- Existing process cleanup.
- Existing session and evidence management.
- Existing safety and timeout behavior.

Recorded-input playback should be optional, not a replacement for normal interactive operation.

Do not implement the modification during this investigation.

## Execution boundaries

This is primarily a source and architecture investigation.

You may perform one short, bounded playback compatibility test if it is necessary and can be conducted safely without modifying persistent files or disrupting existing sessions.

Before such a test:

- Confirm that no unrelated managed MAME session would be disturbed.
- Use explicit execution and process timeouts.
- Preserve the original recording.
- Avoid any operation that could overwrite recording data.
- Do not run an extended gameplay measurement.
- Do not perform repeated trial-and-error experiments.

If a safe compatibility test cannot be performed, report the limitation and continue with source-based findings.

Do not modify:

- The Tempest C# game.
- The MAME executable or ROM files.
- The recorded-input file.
- MCP production source.
- Existing configuration.
- Existing historical reports.

Do not commit or push.

Do not inspect unrelated screenshots, images, or video frames.

## Deliverable

Create a concise investigation report under `AI-Logs/Reports` using a descriptive date-prefixed filename.

Preserve this task prompt under `AI-Logs/Prompts` using a corresponding filename.

The report must answer:

1. **Can the current MCP already launch recorded-input playback?** YES / NO / PARTIAL / UNKNOWN.
2. **Does the supplied recording successfully enter actual gameplay?** VERIFIED / NOT VERIFIED / FAILED.
3. **Can debugger instrumentation coexist with playback?** YES / NO / UNVERIFIED.
4. **Can active-gameplay boundaries be established reliably?** YES / NO / PARTIAL / UNKNOWN.
5. **Is an MCP modification necessary?** YES / NO / UNKNOWN.
6. **What is the smallest recommended implementation?**

Include relevant source locations and evidence.

Clearly distinguish verified findings from hypotheses.

If implementation is recommended, provide a bounded implementation outline suitable for one subsequent milestone.

Do not initiate implementation.

Do not recommend additional investigations unless a specific unresolved technical issue genuinely prevents the implementation decision.

## Success criteria

The investigation is complete when we can make a practical decision about adding optional MAME recorded-input playback to the MCP.

We are not attempting to determine the arcade firing frequency during this milestone.

The existing C# production default of 20 Hz remains unchanged and manually accepted.

The next milestone, if justified, will implement recorded-input playback so that a later controlled experiment can measure actual arcade enemy-firing timing.

TEMPEST-END-MAME-RECORDED-INPUT-PLAYBACK-INVESTIGATION

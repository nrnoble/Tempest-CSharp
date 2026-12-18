# Tempest MAME MCP: Implement Recorded-Input Playback

**Milestone:** Optional MAME recorded-input playback support

**Task type:** Implementation and bounded automated validation

**Scope:** MAME MCP only. Do not modify Tempest C# gameplay.

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing repositories, locate the completion token near the end of this task.

Verify that exactly one complete token beginning with `TEMPEST-` appears on a line by itself. It must begin with `TEMPEST-END-` and contain only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachments, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions.

If the token is missing, incomplete, or duplicated, stop before taking any project action and explain why.

## 1. Background

The completed recorded-input playback investigation established that the MAME MCP currently lacks a public playback parameter, although its underlying launcher already supports additional MAME command-line arguments.

The investigation recommended adding a validated optional playback-file parameter to the existing session API.

The previous playback compatibility probe did not establish a debugger bridge connection. It did not establish that playback itself was incompatible.

Neal has now supplied additional direct observations about how the recording behaves.

### Verified manual playback behavior

When Neal launches MAME with the recording:

1. MAME loads the recorded-input file.
2. MAME pauses and waits for any key to begin playback.
3. Neal presses Spacebar.
4. Recorded gameplay begins.
5. The recording completes Levels 1, 2, and 3.
6. The Blaster exits Level 3 and transitions toward Level 4.
7. Playback ends immediately before Level 4 gameplay begins.

The recording lasts approximately **75 seconds**.

These observations are the expected playback behavior, not a request to modify the recording.

## 2. Environment

MAME version: 0.289

Executable:

`C:\Users\nrnob\Downloads\MAME089\mame.exe`

Driver:

`tempest2`

Recording:

`C:\Users\nrnob\Downloads\MAME089\inp\MAME-Lvl1-3-1.inp`

Known manual launch command:

`C:\Users\nrnob\Downloads\MAME089\mame.exe tempest2 -playback MAME-Lvl1-3-1.inp`

Installed MCP:

`C:\Users\nrnob\Tools\mame-mcp`

The MCP currently uses isolated session directories and explicitly configured ROM and plugin paths.

Preserve that architecture.

Use the recording's absolute path when launching managed playback.

Do not relocate, regenerate, overwrite, or modify the recording.

## 3. Implementation objective

Implement optional recorded-input playback through the existing MCP session-management architecture.

The new capability must:

- Accept an optional playback-file path.
- Launch MAME using native recorded-input playback.
- Handle the initial acknowledgment required to begin playback.
- Preserve existing debugger and MCP communication.
- Allow normal recorded gameplay to proceed without injected gameplay inputs.
- Detect and report playback completion.
- Preserve normal interactive MCP sessions when playback is not requested.

Do not introduce a separate playback subsystem unless existing architecture genuinely requires it.

## 4. Extend start_session

Add an optional `playback_file` parameter to the existing `start_session` tool.

When omitted:

- Preserve the existing command construction.
- Preserve normal interactive behavior.
- Preserve existing debugger initialization.
- Preserve existing session lifecycle and cleanup.

When supplied:

1. Validate that the path is absolute.
2. Verify that the file exists and is a regular `.inp` file.
3. Reject invalid paths and unsupported arguments.
4. Pass the validated path through SessionManager to the existing launcher.
5. Append the native MAME arguments:

`-playback "C:\Users\nrnob\Downloads\MAME089\inp\MAME-Lvl1-3-1.inp" -exit_after_playback`
6. Record playback mode and the recording path in existing session metadata.
7. Preserve existing debugger, plugin, ROM, and session-directory configuration.

Do not expose arbitrary MAME command-line arguments through the public MCP API.

Use existing launcher argument handling rather than constructing an unsafe shell command.

## 5. Handle the initial playback acknowledgment

**This is a critical requirement.**

Neal's manual playback pauses after loading the recording and waits for a keypress.

Pressing Spacebar starts playback.

Investigate the actual startup sequence within the existing MCP launch and debugger architecture, then implement the smallest reliable mechanism for handling this acknowledgment.

Important constraints:

- Distinguish the MAME playback acknowledgment from the MCP debugger's initial paused state.
- Do not assume that debugger resume and keyboard acknowledgment are the same operation.
- Do not assume that the existing `press_inputs` tool can satisfy a MAME frontend prompt.
- Determine whether acknowledgment can be supplied through an existing MAME input mechanism, process interface, or another supported method.
- Do not send Spacebar repeatedly.
- Do not inject arbitrary gameplay inputs.
- Do not modify the recording.
- Do not disable the debugger or MCP plugin merely to bypass startup.
- Do not weaken process isolation or security protections.

If playback acknowledgment requires a new mechanism, implement it narrowly and only for playback sessions.

Avoid relying on foreground-window focus or uncontrolled desktop keyboard injection if a more deterministic mechanism is available.

If no safe and reliable acknowledgment mechanism can be established, stop with a clear BLOCKED or PARTIAL result rather than claiming successful playback.

The previous bridge timeout is a known integration concern. Diagnose it within this implementation milestone using bounded validation rather than launching another open-ended investigation.

## 6. Playback lifecycle

Support normal completion using:

`-exit_after_playback`

When MAME reaches the end of the recording:

- Recognize the expected process exit.
- Preserve the actual exit code.
- Distinguish normal playback completion from crashes, timeouts, and unexpected termination.
- Preserve available session and capture evidence.
- Release debugger resources and bridge ownership.
- Clean up only resources belonging to the managed session.

Do not classify every process exit as successful playback completion.

A zero exit code alone must not be treated as proof that Levels 1–3 were replayed successfully.

Preserve existing error handling and cleanup behavior for ordinary interactive sessions.

## 7. Gameplay verification

Use the supplied recording for bounded integration validation.

The expected progression is:

**Level 1 → Level 2 → Level 3 → Level 3 exit → transition toward Level 4 → recording ends.**

The recording lasts approximately 75 seconds.

Distinguish emulated playback duration from host-wall duration. Debugger instrumentation and startup overhead may make wall-clock execution longer.

Do not impose a 25-emulated-second limit on the full recording validation.

Use explicit, reasonable bounds for:

- Startup.
- Bridge connection.
- Initial acknowledgment.
- Playback execution.
- Process termination.
- Cleanup.

A shorter bounded startup test is acceptable before attempting full playback.

### Verify actual gameplay

The previous timing experiment may have remained in attract mode.

The investigation established that:

- `$0000 = $04` alone does not prove player-controlled gameplay.
- `$0005` bit `$80` distinguishes player control from attract mode.
- `$0005` bit `$40` indicates an active playing state.
- `$0048` contains Player 1 lives.
- `$0046` contains Player 1 level information.

Use the ROM-backed multi-field gameplay predicate identified in the investigation to distinguish active gameplay from attract-mode demonstrations.

Verify the expected level progression using appropriate game-state evidence.

Do not infer successful playback solely from a visible tube, moving enemies, or a process that remains alive for 75 seconds.

If the full recording cannot be completed safely within the validation bounds, report exactly how far playback progressed and what was verified.

Do not claim full playback success without sufficient evidence.

## 8. Preserve debugger instrumentation

Recorded-input playback must remain compatible with the existing MCP debugger and instrumentation architecture.

The previously investigated firing locations are:

- `$A2A6`: shared enemy-shoot routine entry.
- `$A2CC`: eligible firing trial.
- `$A2F9`: successful enemy-shot allocation count increment.

Do not change their meanings or existing capture behavior.

This milestone should establish that debugger communication remains functional during playback.

A short, bounded breakpoint compatibility check is sufficient.

Do not perform an extended enemy-firing frequency experiment.

Do not implement hit-time timestamp enhancements during this milestone.

Those are separate concerns for subsequent measurement work.

## 9. Automated tests

Add focused automated tests covering:

1. Existing interactive sessions remain unchanged when playback is omitted.
2. Valid playback paths are accepted.
3. Invalid or missing recording paths are rejected.
4. Only the intended playback arguments are added.
5. Argument handling preserves spaces in Windows paths.
6. Playback metadata is retained correctly.
7. Startup and acknowledgment failures are handled safely.
8. Expected playback completion is distinguished from unexpected termination.
9. Existing debugger and session cleanup remain functional.
10. Playback does not introduce additional gameplay inputs after initialization.

Run relevant existing tests and the focused new tests.

Use bounded test execution and explicit timeouts.

Do not treat canceled, timed-out, blocked, or incomplete tests as passing.

If Windows Application Control or another security mechanism blocks an executable or generated artifact, follow existing project security instructions. Do not bypass or weaken security protections.

## 10. Scope restrictions

Do not modify:

- Tempest C# gameplay.
- The accepted 20 Hz production enemy-firing cadence.
- MAME ROM files.
- The MAME executable.
- The supplied `.inp` recording.
- Existing historical investigation reports.
- Unrelated MCP functionality.

Do not add:

- Arbitrary MAME argument passthrough.
- A new gameplay controller.
- New enemy-firing algorithms.
- Arcade timing calibration.
- Hit-time timestamp instrumentation.
- Unrelated session-management redesigns.

Preserve pre-existing worktree changes.

Do not stage, commit, or push without separate authorization.

Do not inspect unrelated screenshots, images, or video frames.

## 11. Documentation and reporting

Save this prompt under `AI-Logs/Prompts` and create a corresponding date-prefixed implementation report under `AI-Logs/Reports`, following the established project workflow.

Use the appropriate existing repository locations without creating duplicate documentation structures.

The report must include:

### Implementation

- Files changed.
- Public API changes.
- Playback argument construction.
- Initial acknowledgment mechanism.
- Playback lifecycle handling.
- Backward compatibility.

### Validation

- Automated test results.
- Integration test results.
- Whether the debugger bridge connected.
- Whether the initial playback acknowledgment succeeded.
- Whether actual player-controlled gameplay was verified.
- Highest verified level reached.
- Whether the recording completed normally.
- Process exit status and cleanup results.

### Limitations

Clearly distinguish:

- VERIFIED.
- PARTIAL.
- BLOCKED.
- NOT TESTED.

If a runtime problem prevents full validation, identify the exact failure and the smallest remaining corrective action.

Do not initiate another broad investigation.

## 12. Completion criteria

This milestone is accepted for implementation review when:

1. Optional recorded-input playback is implemented.
2. Existing interactive MCP behavior remains unchanged.
3. The initial playback acknowledgment is handled reliably.
4. The supplied recording can start without Neal manually pressing Spacebar.
5. Debugger communication remains operational.
6. Actual player-controlled gameplay can be distinguished from attract mode.
7. Playback completion is handled correctly.
8. Focused automated tests pass.
9. Any incomplete integration validation is explicitly reported.

The desired integration result is successful automated playback through Levels 1–3, ending before Level 4 gameplay begins.

Do not claim that result unless it is verified.

Do not begin arcade enemy-firing frequency measurements during this milestone.

Stop after implementation, bounded validation, and reporting.

TEMPEST-END-MAME-RECORDED-INPUT-PLAYBACK-IMPLEMENTATION
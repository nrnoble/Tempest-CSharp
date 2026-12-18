# Tempest MAME MCP: Implement Playback NVRAM Seeding and Validate Synchronization

**Task type:** Bounded implementation and integration validation

**Scope:** MAME MCP playback initialization only

**Objective:** Preserve deterministic recorded-input playback by initializing managed MAME sessions with the appropriate Tempest EAROM state.

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing repositories, locate the unique completion token near the end of this task.

Verify that exactly one complete token beginning with `TEMPEST-` appears on a line by itself. It must begin with `TEMPEST-END-` and contain only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not automatically appended context.

If exactly one valid token cannot be found, stop before any project or repository action and explain why.

## 1. Background and accepted evidence

The previous investigation identified a concrete cause of recorded-input playback desynchronization.

The MCP launches MAME using an isolated, initially empty NVRAM directory.

Normal manual MAME playback uses persistent Tempest EAROM state from:

`C:\Users\nrnob\Downloads\MAME089\nvram\tempest2\earom`

MAME's native `.inp` recordings preserve recorded input states but do not include the machine's persistent NVRAM.

The previous controlled investigation compared:

- MCP playback with blank isolated NVRAM.
- MCP playback with the manual installation's EAROM copied into the isolated session before launch.

At approximately frame 3151:

**Blank NVRAM**

- Level 1.
- Zero lives.
- Game Over.

**Seeded EAROM**

- Active Level 2.
- Three lives remaining.

The investigation also demonstrated substantial gameplay RAM differences beginning before Level 1 gameplay.

Neal has now directly confirmed that the EAROM-seeded playback appeared correctly synchronized.

**Treat this as accepted manual observational evidence.**

Do not repeat the root-cause investigation.

The remaining work is to implement the demonstrated correction in the MCP's normal playback launch path and validate the complete recording.

## 2. Environment

MAME version: 0.289

Executable:

`C:\Users\nrnob\Downloads\MAME089\mame.exe`

Driver:

`tempest2`

Installed MCP:

`C:\Users\nrnob\Tools\mame-mcp`

Primary recording:

`C:\Users\nrnob\Downloads\MAME089\inp\MCP-TestFile1.inp`

Source EAROM:

`C:\Users\nrnob\Downloads\MAME089\nvram\tempest2\earom`

The existing MCP launcher creates isolated per-session directories.

Preserve this architecture.

## 3. Implementation objective

For native recorded-input playback sessions, initialize the session's isolated NVRAM from the appropriate existing MAME installation state before launching the emulator.

The implementation must:

1. Preserve normal interactive MCP sessions.
2. Preserve isolated session ownership.
3. Avoid modifying the original EAROM.
4. Avoid sharing writable NVRAM directly with the manual MAME installation.
5. Preserve existing playback arguments and startup acknowledgment.
6. Preserve debugger, plugin, capture, and process lifecycle behavior.
7. Report whether NVRAM seeding succeeded.

Do not redesign the MCP launcher or session manager.

## 4. Implement playback-specific NVRAM seeding

Use the existing session initialization path.

When `playback_file` is omitted:

- Preserve the current isolated NVRAM behavior.
- Do not automatically copy installation NVRAM.
- Do not change normal interactive launch arguments.

When `playback_file` is supplied:

1. Resolve the existing configured MAME installation directory.
2. Identify the relevant per-system NVRAM source.
3. For `tempest2`, use the existing `nvram\tempest2\earom` file.
4. Verify that the source exists and is a regular file.
5. Create the corresponding directory beneath the managed session's isolated NVRAM location.
6. Copy the required NVRAM into that directory before launching MAME.
7. Preserve the original source file unchanged.
8. Continue with the existing native playback launch.

Use normal filesystem copy operations.

Do not use symbolic links, junctions, or direct writable references to the installation's live NVRAM.

Do not overwrite unrelated session files.

Keep the implementation maintainable and avoid hardcoding Neal's Windows username into production source.

Use existing configured MAME paths to derive the source location.

### Missing source behavior

For this milestone, playback requiring the existing Tempest EAROM must fail clearly if the source is unavailable.

Do not silently fall back to blank NVRAM.

Report the missing path and explain that deterministic playback cannot be established without the required initial state.

Do not invent or synthesize EAROM contents.

Do not introduce a general NVRAM migration or synchronization subsystem.

## 5. Preserve reproducibility evidence

Extend existing launch/session metadata to record:

- Whether playback is enabled.
- Whether NVRAM seeding was requested.
- The source NVRAM path.
- The isolated destination path.
- Whether the copy succeeded.
- The source file's size and SHA-256 hash.
- Any validation or copy failure.

Avoid duplicating existing metadata fields unnecessarily.

The hash is for reproducibility and verification, not security authentication.

The source file must remain unchanged.

If the existing architecture provides an appropriate place to preserve the copied EAROM as session evidence, use it without creating unnecessary duplicate copies.

## 6. Preserve existing playback behavior

Do not modify the previously accepted playback implementation unnecessarily.

Retain:

- Optional `playback_file` support.
- Absolute-path validation.
- MAME-compatible input-directory and playback arguments.
- Automatic initial Spacebar acknowledgment.
- Existing debugger initialization.
- Existing bridge communication.
- Existing capture infrastructure.
- `-exit_after_playback`.
- Expected playback-completion classification.
- Existing process ownership and cleanup.

Do not add arbitrary MAME argument passthrough.

Do not introduce gameplay input injection.

Do not compensate with frame offsets, timing delays, spinner sensitivity changes, or altered playback speed.

## 7. Automated tests

Add focused tests covering:

1. Playback with valid source EAROM copies it to the correct isolated destination.
2. Copied contents match the source exactly.
3. The source EAROM remains unchanged.
4. Missing source EAROM produces an explicit failure.
5. Copy failure prevents MAME launch.
6. Normal interactive sessions do not seed NVRAM.
7. Session metadata accurately records seeding.
8. Source paths containing spaces work correctly.
9. Existing playback arguments remain unchanged.
10. Existing debugger and cleanup behavior remains functional.

Run the relevant existing MCP test suite.

Use explicit execution timeouts.

Report actual pass, fail, and skip counts.

Do not classify blocked or incomplete tests as passing.

## 8. Full recorded-input integration validation

After automated tests pass, perform one bounded full playback using:

`C:\Users\nrnob\Downloads\MAME089\inp\MCP-TestFile1.inp`

The recording was created at normal speed after resetting MAME to default settings.

Neal manually verified that it:

1. Completes Level 1.
2. Completes Level 2.
3. Completes Level 3.
4. Exits Level 3.
5. Begins Level 4.
6. Ends approximately 1–2 seconds after Level 4 begins.

The recording contains approximately 6,070 emulated frames.

### Required verification

Confirm:

- Source EAROM was copied successfully.
- The original source EAROM remains unchanged.
- MAME launches successfully.
- Automatic playback acknowledgment succeeds.
- Debugger bridge connects.
- Actual player-controlled gameplay begins.
- Level 1 completes.
- Level 2 completes.
- Level 3 completes.
- Level 4 begins.
- Playback reaches its natural endpoint.
- MAME exits normally.
- MCP cleanup completes successfully.

Use the established ROM-backed gameplay-state predicate and level information.

Do not rely solely on process exit code or elapsed time.

### Execution bounds

Allow sufficient time for approximately 6,070 emulated frames plus startup and debugger overhead.

Use an explicit overall host-wall timeout of approximately 240 seconds unless a documented existing limit requires a reasonable adjustment.

Do not use a 25-emulated-second limit.

Do not perform repeated full-playback runs merely to increase confidence.

If a specific failure occurs, preserve the evidence and stop.

Do not enter a retry loop.

## 9. Regression protection

Verify that:

- Existing interactive MCP sessions retain their original behavior.
- Existing playback startup and acknowledgment still work.
- Debugger bridge communication remains functional.
- Existing breakpoint/capture tests continue passing.
- Expected playback completion is still distinguished from unexpected termination.
- No unrelated process or session is disturbed.
- No original NVRAM or recording file is modified.

No new arcade timing measurements are authorized during this milestone.

Do not modify Tempest C# gameplay or its accepted 20 Hz enemy-firing cadence.

## 10. Documentation and reporting

Save this prompt under `AI-Logs/Prompts`.

Create a corresponding date-prefixed implementation report under `AI-Logs/Reports`.

Update the MAME MCP README only where necessary to explain the new playback-specific NVRAM behavior.

Do not modify historical reports.

The report must include:

### Implementation

- Files changed.
- NVRAM source-resolution logic.
- Copy destination.
- Failure handling.
- Metadata changes.
- Backward compatibility.

### Automated validation

- Tests executed.
- Pass/fail/skip counts.
- Relevant regression results.

### Integration validation

- Recording used.
- Source EAROM verification.
- Session identifier.
- Startup and acknowledgment results.
- Debugger bridge status.
- Verified level progression.
- Highest player-controlled level reached.
- Playback completion frame.
- Process exit code.
- Cleanup results.

### Final disposition

Use:

**PASS:** NVRAM seeding works, existing functionality is preserved, and the recording successfully progresses through Levels 1–3 into Level 4.

**PARTIAL:** Implementation succeeds but full progression cannot be verified.

**FAIL:** The implementation or playback demonstrably fails.

**BLOCKED:** Required validation cannot execute.

Distinguish automated verification from Neal's previously reported manual synchronization acceptance.

Do not claim new manual acceptance unless Neal explicitly provides it.

## 11. Scope restrictions

Do not modify:

- Tempest C# production source.
- The accepted 20 Hz firing cadence.
- MAME executable.
- ROM files.
- Original EAROM.
- Recorded-input files.
- Existing historical investigation reports.
- Unrelated MCP functionality.

Do not stage, commit, or push.

Preserve pre-existing worktree and index changes.

Do not inspect unrelated screenshots, images, or video frames.

Follow established Windows security and bounded-execution policies.

## 12. Completion criteria

The milestone is complete when:

1. Playback-specific NVRAM seeding is implemented.
2. Source EAROM remains unchanged.
3. Interactive MCP sessions remain unaffected.
4. Focused automated tests pass.
5. The full recording is validated through Level 4 entry, or any limitation is reported accurately.
6. Session metadata records the NVRAM initialization.
7. The implementation report is complete.

Do not begin the arcade enemy-firing timing experiment.

Stop after implementation, validation, and reporting.

TEMPEST-END-MAME-PLAYBACK-NVRAM-SEEDING-CORRECTION
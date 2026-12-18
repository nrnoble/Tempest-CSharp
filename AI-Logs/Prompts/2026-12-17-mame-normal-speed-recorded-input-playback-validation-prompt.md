# Tempest MAME MCP: Validate Normal-Speed Recorded-Input Playback

## Task identity

- Task type: Bounded integration validation
- Scope: Existing MAME MCP playback implementation
- Objective: Verify reliable recorded gameplay using `MCP-TestFile1.inp`.
- Milestone: Validation only
- Source/test/configuration edits: Not authorized
- Commit/push: Not authorized
- Manual acceptance boundary: Do not launch the interactive game for C# gameplay acceptance.
- AI-Log pair: `2026-12-17-mame-normal-speed-recorded-input-playback-validation-prompt.md` / `2026-12-17-mame-normal-speed-recorded-input-playback-validation-report.md`

## Recording and environment

- MAME version: 0.289
- Executable: `C:\Users\nrnob\Downloads\MAME089\mame.exe`
- Driver: `tempest2`
- Installed MCP: `C:\Users\nrnob\Tools\mame-mcp`
- Recording: `C:\Users\nrnob\Downloads\MAME089\inp\MCP-TestFile1.inp`
- Expected duration: approximately 110 seconds of normal-speed gameplay
- Do not modify, overwrite, regenerate, relocate, or substitute the recording.
- Do not investigate or modify the original recording.

## Preflight requirements

1. Verify exactly one valid standalone completion token before repository/tool action.
2. Verify that the recording exists as a regular `.inp` file.
3. Read its header metadata and confirm embedded driver and MAME version.
4. Confirm the installed MCP exposes `playback_file`.
5. Confirm playback launch retains `-exit_after_playback`.
6. Confirm no unrelated managed MAME session would be disturbed.
7. Preserve all pre-existing worktree changes.

## Single bounded execution

Launch one managed MCP session for `tempest2` using the verified absolute recording path, existing debugger/plugin configuration, and automatic playback acknowledgment. Do not inject Coin, Start, movement, Fire, or other gameplay inputs. Use an explicit overall validation bound of approximately 240 host-wall seconds. Do not perform repeated retries, extended breakpoint capture, enemy-firing frequency calculations, or timestamp-instrumentation changes.

## Progression and debugger verification

Verify player-controlled progression through Level 1, Level 2, Level 3, Level 3 exit, and Level 4 entry using MCP-accessible game state. Use the established active-play predicate involving `$0000`, `$0005`, `$0046`, and `$0048`; do not treat `$0000 = $04` alone as proof of active play. Use level-transition evidence to confirm each level and record the highest verified player-controlled level.

Confirm the debugger bridge remains responsive through existing state reads and detect any unexpected Level 1 failure, repeated Blaster death, Game Over, early termination, or materially premature ending. Do not require frame-perfect comparison.

## Completion verification

Confirm normal `-exit_after_playback` termination, recorded exit code, expected-completion classification, debugger/process cleanup, preservation of evidence, and absence of disturbance to unrelated processes.

## Required report

The paired report must record:

- recording path, file existence, metadata, embedded driver/version;
- MCP session ID, launch/acknowledgment, emulated and host-wall duration, final frame, exit code, cleanup;
- Level 1/2/3 and Level 4 entry as PASS, FAIL, or NOT VERIFIED;
- highest verified player-controlled level and unexpected Game Over status;
- final disposition: PASS, PARTIAL, FAIL, or BLOCKED;
- earliest discrepancy and smallest justified next action if validation fails;
- Git/worktree disposition and no-commit/no-push status.

If successful, playback is suitable for the next arcade timing-measurement milestone, but that measurement must not begin in this milestone. Do not attribute the old recording's desynchronization to its 0.5-speed capture.

TEMPEST-END-MAME-NORMAL-SPEED-PLAYBACK-VALIDATION

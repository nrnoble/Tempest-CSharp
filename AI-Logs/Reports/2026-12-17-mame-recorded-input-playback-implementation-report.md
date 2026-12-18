# Tempest MAME MCP Recorded-Input Playback Implementation

Date: 2026-12-17

Status: **PARTIAL - implementation and lifecycle validated; supplied recording did not reproduce the reported Levels 1-3 progression**

## Executive summary

Optional recorded-input playback was implemented in the installed MAME MCP at
`C:\Users\nrnob\Tools\mame-mcp`.

Verified:

- `start_session` accepts an optional validated absolute `.inp` path.
- The path reaches the managed launcher without exposing arbitrary MAME arguments.
- MAME 0.289 receives native recorded-input options while preserving isolated ROM, plugin, debugger, state, and evidence configuration.
- Visible Windows playback receives one process-targeted Space acknowledgment without foreground-focus or gameplay-input injection.
- The debugger bridge connects during playback.
- A bounded breakpoint capture at `$A2A6` records and cleans up correctly during playback.
- Normal playback completion is distinguished from an unexpected process exit.
- The supplied recording exits normally with code 0 after approximately 74 seconds.

Not verified:

- The supplied recording's expected Level 1 -> Level 2 -> Level 3 progression.

Automated RAM-state evidence showed active Level 1 gameplay, followed by all five lives being exhausted at approximately frame 2667. The process then completed the remaining recorded-input frames and exited normally. The highest player-controlled level verified was **Level 1**.

No Tempest C# gameplay source was changed. No stage, commit, or push was performed.

## Starting state

- Tempest repository HEAD: `8c5c4fdfd7f3100d84bae1de96eba39820f8b20c`, branch `master`, tracking `origin/master`.
- The Tempest worktree already contained substantial unrelated tracked and untracked work. It was preserved.
- Installed MAME MCP HEAD: `2042e079c6b88c0bbad609caf59311b5cd35d447`, branch `master`, tracking `origin/master`.
- The MAME MCP was already dirty in:
  - `README.md`
  - `src/mame_mcp/launcher.py`
  - `src/mame_mcp/server.py`
  - `src/mame_mcp/session.py`
  - `tests/test_session.py`
- Those pre-existing visible-mode edits were preserved and integrated.
- MAME: 0.289, `tempest2`.
- Recording: `C:\Users\nrnob\Downloads\MAME089\inp\MAME-Lvl1-3-1.inp`.

## Implementation

### Public API

`start_session` now has:

```text
playback_file: str | None = None
```

When supplied, the server:

1. Requires an absolute path.
2. Requires a `.inp` suffix.
3. Resolves the path with `strict=True`.
4. Requires a regular file.
5. Retains the resolved absolute path in session and launch metadata.

When omitted, the existing interactive launch shape is unchanged.

### Launcher arguments

MAME 0.289 rejected a direct absolute `-playback` value in bounded probes:

```text
Fatal error: Input file C:\...\MAME-Lvl1-3-1.inp not found
```

It accepted the absolute recording directory plus basename:

```text
-input_directory C:/.../inp
-playback MAME-Lvl1-3-1.inp
-exit_after_playback
```

The MCP API still validates and stores the absolute recording path. The launcher translates it only at the native MAME argument boundary. Arguments are passed as a process argument list, preserving spaces and avoiding shell construction.

### Initial acknowledgment

For visible Windows playback sessions, the new `winui` helper:

1. Waits for MAME to open the recording (`Input file:` in the session output).
2. Re-verifies the exact MAME process by image, creation time, and bridge-port ownership.
3. Finds exactly one visible MAME window owned by that PID.
4. Posts one Space key-down/key-up pair directly to that window.
5. Never changes foreground focus and sends no emulated machine-port input.

If the acknowledgment cannot be established, startup is failed and the owned process is cleaned up.

Headless `-video none` playback does not use the UI acknowledgment path.

### Lifecycle and completion

Playback session metadata includes:

- playback enabled/disabled;
- absolute recording path;
- acknowledgment method and result when applicable.

An exit is classified as:

```text
playback_completed
```

only when:

- the session was configured for playback;
- exit code is 0;
- MAME's session output contains `Exiting MAME now...`.

A zero exit code alone remains an unexpected exit. Expected completion releases bridge resources and preserves the run/evidence directory.

## Files changed for this milestone

Installed MAME MCP:

- `src/mame_mcp/server.py`
  - public `playback_file` parameter;
  - playback metadata in `list_sessions`.
- `src/mame_mcp/session.py`
  - path validation;
  - session metadata;
  - acknowledgment orchestration;
  - expected completion classification.
- `src/mame_mcp/launcher.py`
  - typed playback option;
  - MAME-compatible input-directory/basename arguments;
  - playback launch metadata.
- `src/mame_mcp/winui.py`
  - one-time process-targeted Windows Space acknowledgment.
- `tests/test_session.py`
  - path, argument, metadata, acknowledgment failure, cleanup, and lifecycle tests.
- `scripts/mcp_session_e2e.py`
  - public-tool schema expectation.
- `README.md`
  - optional playback and absolute-path translation documentation.

Tempest continuity records:

- `AI-Logs/Prompts/2026-12-17-mame-recorded-input-playback-implementation-prompt.md`
- `AI-Logs/Reports/2026-12-17-mame-recorded-input-playback-implementation-report.md`

## Automated validation

### Unit suite

Command:

```text
.\.venv\Scripts\python.exe -m pytest -q
```

Result: **PASS**

```text
484 passed, 18 skipped in 16.87s
```

Focused coverage includes:

- interactive launch unchanged when playback is omitted;
- valid and invalid playback paths;
- regular `.inp` file requirement;
- Windows paths containing spaces;
- exact native playback arguments;
- playback metadata;
- one-time acknowledgment;
- acknowledgment failure cleanup;
- false/failed acknowledgment rejection;
- expected playback completion versus unexpected exit;
- no `input_press` operation added to initialization;
- existing debugger cleanup behavior.

### Python and diff checks

Result: **PASS**

- Modified Python modules compiled successfully with `py_compile`.
- `git diff --check` completed without errors.

## MAME integration validation

### Startup and acknowledgment

Result: **VERIFIED**

Managed startup returned:

- state: `ready`;
- debugger state: `debugger_stopped`;
- bridge clock: frame 0;
- debugger available: yes;
- playback acknowledgment: one process-window Space message sent;
- process-owned cleanup after the bounded startup test: verified.

### Debugger bridge during playback

Result: **VERIFIED**

A bounded capture at `$A2A6` used:

- 3 maximum events;
- 20-second host limit;
- memory samples for `$0000`, `$0005`, `$0046`, and `$0048`.

The capture:

- armed successfully;
- recorded 3/3 events;
- observed active gameplay state in the captured samples;
- dropped 0 events;
- cleared the breakpoint;
- restored the borrowed debugger temporary;
- completed with cleanup verified.

### Active gameplay and progression

Result: **PARTIAL / expected progression NOT VERIFIED**

ROM-backed active-play predicate:

```text
state[$0000] == $04
AND ($0005 & $80) != 0
AND ($0005 & $40) != 0
p1_lives[$0048] > 0
```

Managed playback results:

- active Level 1 gameplay first observed at approximately frame 191;
- Level 1 remained active through multiple lives;
- lives changed 5 -> 4 -> 3 -> 2 -> 1 -> 0;
- no active Level 2 or Level 3 sample was observed;
- Game Over/player-control end occurred after approximately frame 2667;
- the process continued through the remaining recording and exited naturally.

Highest player-controlled level verified: **Level 1**.

### Normal playback completion

Result: **VERIFIED**

- Process exit: 0.
- MAME output included `Exiting MAME now...`.
- Session exit reason: `playback_completed`.
- No failure record.
- Host-wall duration: approximately 74 seconds.
- Total playback frames reported by MAME: 4487.
- Cleanup: no owned process remained and no cleanup failure was reported.

### Configuration and debugger controls

To isolate the progression discrepancy, two bounded controls were performed:

1. A playback run with MAME's existing `tempest2.cfg` copied into the isolated session directory.
2. A playback run with the bridge plugin but without `-debug`.

Both reproduced the same Level 1 death progression and natural recording completion. This rules out those two simple explanations. It does not establish why the manual observation reported Levels 1-3.

## Limitations and disposition

| Area | Disposition |
| --- | --- |
| Optional API and validation | VERIFIED |
| Native argument construction | VERIFIED |
| Windows path preservation | VERIFIED |
| Initial visible playback acknowledgment | VERIFIED |
| Headless interactive backward compatibility | VERIFIED by unit suite |
| Debugger bridge during playback | VERIFIED |
| Breakpoint installation/cleanup during playback | VERIFIED |
| Active-gameplay discrimination | VERIFIED |
| Natural process completion | VERIFIED |
| Levels 1-3 replay | NOT VERIFIED |
| Level 4 transition boundary | NOT TESTED; Level 3 was not reached |
| Tempest C# gameplay | NOT TESTED / not in scope |

The milestone is suitable for implementation review and automated playback use, but the desired integration result through Levels 1-3 is **PARTIAL**, not accepted. The smallest remaining action is to compare the manual launch's live MAME state and input/provider context at the start of the same recording, focused specifically on why the recording reaches Game Over in Level 1 despite the reported manual result.

## Git and repository disposition

- No files were staged.
- No commit was created.
- No push was performed.
- The Tempest repository remains dirty from unrelated pre-existing work.
- The MAME MCP remains dirty with its pre-existing visible-mode edits plus this playback implementation.
- The recording, MAME executable, ROMs, and existing MAME configuration were not modified.
- No screenshots or video frames were inspected.

Manual acceptance remains pending. No interactive Tempest C# game launch was performed.

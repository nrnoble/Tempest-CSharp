# Tempest MAME MCP Playback NVRAM Seeding Correction Report

## Final disposition: PASS

Playback-specific Tempest EAROM seeding is implemented and the full recorded-input run was mechanically verified. Existing functionality was preserved, the original EAROM was unchanged, and `MCP-TestFile1.inp` progressed through Levels 1-3 and entered Level 4 before MAME reached the recording's natural 6,070-frame endpoint.

This is automated implementation and synchronization validation. It does not claim new manual acceptance from Neal. Neal's previously reported manual synchronization acceptance of the EAROM-seeded condition remains the accepted observational evidence for the root-cause conclusion.

## Starting state and scope

- Task class: Bounded implementation and integration validation.
- Scope: MAME MCP playback initialization only.
- Tempest repository: `master`, tracking `origin/master`, HEAD `8c5c4fdfd7f3100d84bae1de96eba39820f8b20c`.
- Installed MAME MCP: `master`, tracking `origin/master`, HEAD `2042e079c6b88c0bbad609caf59311b5cd35d447`.
- Both worktrees had substantial pre-existing tracked and untracked changes. They were preserved.
- Exactly one standalone `TEMPEST-END-MAME-PLAYBACK-NVRAM-SEEDING-CORRECTION` token was present.
- No stage, commit, or push was authorized or performed.

No Tempest C# production or test source, MAME executable, ROM, original EAROM, recording, historical report, firing cadence, screenshot, or video was modified. No arcade firing-timing experiment was begun.

## Implementation

### Files changed for this milestone

In the installed MAME MCP:

- `src/mame_mcp/launcher.py`
- `src/mame_mcp/session.py`
- `tests/test_session.py`
- `README.md`

In the Tempest continuity log:

- `AI-Logs/Prompts/2026-12-17-mame-playback-nvram-seeding-correction-prompt.md`
- `AI-Logs/Reports/2026-12-17-mame-playback-nvram-seeding-correction-report.md`

### NVRAM source resolution

The launcher now has an explicit playback NVRAM mapping for `tempest2`:

- Source: `<configured MAME executable directory>\nvram\tempest2\earom`
- Destination: `<managed run directory>\home\nvram\tempest2\earom`

The source is derived from the configured executable path; no Windows username is hardcoded. Normal interactive sessions do not request or perform seeding.

### Copy and validation behavior

Before `Popen`:

1. The required source is checked as an existing file.
2. Its bytes, size, and SHA-256 are read.
3. The isolated per-system destination directory is created.
4. A normal file copy is performed.
5. The destination is verified byte-for-byte against the source snapshot.
6. The source is read again and verified unchanged.

The operation does not use a link, junction, or direct writable reference to the installation NVRAM.

Missing source, unreadable source, directory-creation failure, copy failure, destination mismatch, or source change produces `playback_nvram_seed_failed`. The session manager records the failure and does not launch MAME. There is no silent blank-NVRAM fallback for Tempest playback.

### Metadata

Launch and session playback metadata now report:

- playback enabled;
- whether NVRAM seeding was requested;
- source path;
- isolated destination path;
- copy success;
- source size;
- source SHA-256;
- source-unchanged result;
- copy/validation failure when applicable.

The metadata is stored in the normal `launch.json` and propagated through session summaries. Failure metadata remains available in the failed session record.

### Backward compatibility

The implementation retained:

- absolute `.inp` path validation;
- `-input_directory` plus recording basename;
- `-playback`;
- `-exit_after_playback`;
- visible-window Space acknowledgment;
- debugger initialization;
- plugin and bridge operation;
- expected playback-completion classification;
- process identity and cleanup behavior;
- blank isolated NVRAM for interactive sessions.

## Automated validation

### Full MCP test suite

Command form:

```text
python -m pytest -q
```

The process was externally bounded to 180 seconds.

Result:

- **490 passed**
- **0 failed**
- **18 skipped**
- **PASS**

Covered focused behavior included:

- valid EAROM copy to the isolated `home\nvram\tempest2` destination;
- exact byte match;
- source contents unchanged;
- source paths containing spaces;
- explicit missing-source failure;
- copy failure before `Popen`;
- interactive sessions not invoking seeding;
- launch/session metadata propagation;
- exact existing playback argument order;
- playback acknowledgment and lifecycle regressions;
- debugger/capture cleanup regressions.

`git diff --check` completed successfully with no whitespace errors.

## Integration validation

### Recording and environment

- Recording: `C:\Users\nrnob\Downloads\MAME089\inp\MCP-TestFile1.inp`
- MAME: `C:\Users\nrnob\Downloads\MAME089\mame.exe`
- MAME version: 0.289
- Driver: `tempest2`
- Integration wall-clock bound: 240 seconds
- Internal playback bound: 230 seconds
- Full run attempts reaching emulated playback: **1**

An earlier compatibility start contacted a long-lived MCP tool process that had stale imported code, so it omitted the new seeding metadata. That session was stopped before it was resumed and no emulated playback frame ran. The actual validation launched once through a fresh manager process importing the updated implementation.

### Session

- Session: `s1797554965-1c3d9f`
- Run: `tempest2-20261217-164924-ddab22`
- PID: 78276
- Port: 54222
- Run directory: `C:\Users\nrnob\Tools\mame-mcp\runs\sessions\tempest2-20261217-164924-ddab22`

### NVRAM verification

- Source: `C:\Users\nrnob\Downloads\MAME089\nvram\tempest2\earom`
- Destination: `C:\Users\nrnob\Tools\mame-mcp\runs\sessions\tempest2-20261217-164924-ddab22\home\nvram\tempest2\earom`
- Source and copied size: 64 bytes
- Source before SHA-256: `546a7d767adca6e395eefb67890eadadfc35681b54b8e3cd1bcbe56ecdbecafb`
- Copied SHA-256: `546a7d767adca6e395eefb67890eadadfc35681b54b8e3cd1bcbe56ecdbecafb`
- Source after SHA-256: `546a7d767adca6e395eefb67890eadadfc35681b54b8e3cd1bcbe56ecdbecafb`
- Seeding result: **PASS**
- Original EAROM unchanged: **PASS**

### Startup

- MAME launch: **PASS**
- ROM verification: `1 romsets found, 1 were OK`
- Visible playback acknowledgment: **PASS**
- Acknowledgment method: one Space through the owned MAME process window
- Debugger bridge: **PASS**
- Post-resume state: `running`
- Gameplay input injection: none
- No test hooks or active instrumentation were present.

### Level progression

The established ROM-backed active-play predicate was:

- game state `$0000 = $04`;
- flags `$0005 = $C0`.

Observed player-controlled levels:

| Level | First verified active sample | P1 level index | Lives |
|---:|---:|---:|---:|
| 1 | frame 523 | `$00` | 5 |
| 2 | frame 2063 | `$01` | 4 |
| 3 | frame 4296 | `$02` | 3 |
| 4 | frame 5913 | `$03` | 2 |

The sequence shows Level 1 completion into Level 2, Level 2 completion into Level 3, Level 3 completion into Level 4, and active player-controlled Level 4. Highest verified player-controlled level: **Level 4**.

### Natural playback endpoint

MAME output recorded:

- `Total playback frames: 6070`
- `Exiting MAME now...`
- `Average speed: 100.00% (100 seconds)`

Final playback frame: **6070**  
Process exit code: **0**  
MCP exit reason: **`playback_completed`**

The last sampled bridge frame was 5913 because Level 4 was entered shortly before natural input EOF; MAME's own playback output independently confirmed the 6,070-frame endpoint.

### Cleanup

- In-flight calls drained: **PASS**
- Capture cleanup: not required
- Held-input cleanup: not required
- Process had exited naturally before stop: **PASS**
- Cleanup failures: none
- Remaining managed sessions: none
- Unrelated processes/sessions disturbed: none

## Regression disposition

- Existing interactive blank-isolated-NVRAM behavior: preserved.
- Existing playback argument construction: preserved and test-protected.
- Existing visible playback acknowledgment: preserved.
- Debugger bridge and cleanup: exercised and passing.
- Playback completion remains distinguished from unexpected exit.
- No gameplay input, timing offset, frame compensation, spinner change, speed change, Tempest C# change, or enemy-firing change was introduced.

## Evidence classification

- **ARCADE-OBSERVED:** Neal's previously accepted observation that the manually NVRAM-seeded playback was correctly synchronized.
- **ROM-BACKED:** active-play predicate using game state/flags, plus P1 level and lives fields.
- **PROJECT DECISION:** playback requiring Tempest EAROM fails explicitly when the source is unavailable.
- **DEVELOPMENT-ONLY:** focused test fixtures and launch fault injection.

## Final Git and repository disposition

- No files staged.
- No commit created.
- No push performed.
- Tempest C# worktree changes remained pre-existing and untouched.
- MAME MCP changes remain in the installed MCP worktree without commit.
- Pre-existing unrelated MCP modifications in `scripts/mcp_session_e2e.py`, `src/mame_mcp/server.py`, and untracked `src/mame_mcp/winui.py` were preserved.
- The long-lived MCP tool service used by the VS Code process has stale imported code until that service is restarted; source-level implementation and a fresh-process integration run are complete.

## Manual acceptance

Manual final acceptance remains pending as a separate project action. No new manual acceptance is claimed.

## Completion

**PASS:** NVRAM seeding works, existing functionality is preserved, and the recording successfully progresses through Levels 1-3 into Level 4 and reaches its natural 6,070-frame completion.

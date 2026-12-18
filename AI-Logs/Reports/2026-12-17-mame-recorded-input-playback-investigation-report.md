# Tempest MAME MCP Recorded-Input Playback Investigation

Date: 2026-12-17

Status: **INVESTIGATION COMPLETE — implementation decision available**

## Decision summary

1. **Can the current MCP already launch recorded-input playback? — NO**
2. **Does the supplied recording successfully enter actual gameplay? — NOT VERIFIED**
3. **Can debugger instrumentation coexist with playback? — UNVERIFIED**
4. **Can active-gameplay boundaries be established reliably? — PARTIAL**
5. **Is an MCP modification necessary? — YES**
6. **Smallest recommended implementation:** add one optional, validated playback-file parameter to `start_session`; convert it to an absolute path, add `-playback <path>` plus `-exit_after_playback`, retain the existing debugger/plugin/session lifecycle, and distinguish expected playback completion in session results. Do not expose arbitrary MAME arguments.

No C# production behavior, MCP source, MAME files, ROMs, configuration, or recording was changed. No commit or push was performed.

## Starting state and authority

- Repository: `master` at `8c5c4fdfd7f3100d84bae1de96eba39820f8b20c`, tracking `origin/master`.
- The worktree and index already contained substantial unrelated work. It was preserved; only the required prompt/report pair was added.
- Installed server: `C:\Users\nrnob\Tools\mame-mcp`, commit `2042e079c6b88c0bbad609caf59311b5cd35d447`.
- MAME: 0.289, driver `tempest2`, executable `C:\Users\nrnob\Downloads\MAME089\mame.exe`.
- No managed MAME session was active before the optional bounded probe.
- Protected scratchpads and unrelated screenshots/video assets were not inspected.

## 1. Existing MCP launch architecture

### Verified

The public MCP `start_session` tool accepts only:

- `system: str`
- `ready_timeout_s`

Its tool documentation explicitly says executable, ROM paths, and MAME arguments are fixed by server configuration. It exposes no playback-file or arbitrary-argument field.

Relevant source:

- `C:\Users\nrnob\Tools\mame-mcp\src\mame_mcp\server.py`, `start_session()` (lines 312-326)
- `C:\Users\nrnob\Tools\mame-mcp\src\mame_mcp\session.py`, `SessionManager._start_attempt()` (lines 562-568)

The production session path calls the launcher with:

- configured executable and ROM path;
- per-session run directory and bridge port;
- debugger enabled;
- the production `mamemcp` plugin;
- current visible/headless setting;
- **no `extra` arguments**.

The lower-level launcher is more capable:

- `launcher.build_command()` constructs the fixed MAME command.
- It already has an internal `extra: list[str] | None` parameter and appends it at the end of the command.
- `launcher.launch()` accepts that `extra` list.

Relevant source:

- `C:\Users\nrnob\Tools\mame-mcp\src\mame_mcp\launcher.py`, `build_command()` (approximately lines 199-226)
- `C:\Users\nrnob\Tools\mame-mcp\src\mame_mcp\launcher.py`, `launch()` (approximately lines 229-297)

Thus the launcher primitive can carry playback options, but the managed MCP production API does not expose or pass them. Existing `start_session` therefore cannot launch native `.inp` playback.

### Process and path construction

The managed launcher:

- runs MAME from `run_dir\home`, not from the MAME installation directory;
- explicitly supplies the MAME installation's ROM path;
- explicitly supplies both the MCP plugin directory and MAME's own plugin directory;
- isolates `-homepath`, `-inipath`, `-cfg_directory`, NVRAM, snapshots, state, diffs, and comments beneath the session run directory;
- detaches stdin and records stdout/stderr to session output;
- tracks process identity and bridge-port ownership;
- starts MAME stopped in the debugger.

This isolation is why a bare `MAME-Lvl1-3-1.inp` name cannot be assumed compatible with a managed session. MAME's default configuration reports `input_directory inp`, which is relative to the launch context. The existing managed launch has its own isolated working directory and does not map the MAME installation's `inp` directory.

An absolute playback path is the maintainable choice. The supplied recording's directory can remain unchanged and read-only.

### Inputs

The MCP does not require programmatic Coin/Start for normal operation in an architectural sense; it merely exposes those operations through `press_inputs`/`press_sequence`. Existing gameplay experiments used those tools, but no production code depends on their use. Native playback would replace that particular startup method for playback sessions only.

## 2. Recording metadata and playback compatibility

### Verified metadata

The recording exists:

- Path: `C:\Users\nrnob\Downloads\MAME089\inp\MAME-Lvl1-3-1.inp`
- Length: 31,322 bytes
- Header magic: `MAMEINP\0`
- Embedded system: `tempest2`
- Embedded MAME version string: `MAME 0.289 (mame0289)`
- The compressed payload begins at offset 64 (`zlib` header `78 9c`) and expands to 511,518 bytes.
- No recording content was modified, replaced, or regenerated.

MAME 0.289 advertises:

- `-playback` — playback an input file
- `-exit_after_playback` — close the program at the end of playback
- `-seconds_to_run` — limit emulated execution

### Runtime result

One bounded compatibility probe was attempted through the lower-level launcher, using:

- the absolute recording path;
- `-exit_after_playback`;
- a 25-emulated-second bound;
- the normal MCP debugger/plugin arguments;
- a 30-second bridge connection timeout;
- a 45-second overall observation bound;
- a temporary run directory.

No unrelated managed MAME session was active. The exact temporary process was cleaned up and its temporary directory was removed.

The probe did not establish a bridge session, so it did not obtain a gameplay-state sample or breakpoint result. The timeout was not followed by a retry. This is a **NOT VERIFIED** result, not evidence that the recording itself is invalid or that MAME playback is incompatible.

Consequently:

- Reproduction of Coin/Start was not verified.
- Entry into player-controlled gameplay was not verified.
- Recording advancement and normal playback completion were not verified.
- Whether the supplied recording needs ordinary `tempest2.cfg`/DIP state remains unknown.
- The known working command from the MAME installation directory remains evidence supplied by the task, not a result re-established here.

## 3. Debugger instrumentation compatibility

### Semantics of the three locations

Local ROM authority establishes:

| Address | Meaning | Not equivalent to |
|---|---|---|
| `$A2A6` | Entry to the shared `enm_shoot` routine | Actual projectile frequency |
| `$A2CC` | POKEY-random firing trial after eligibility and delay checks | A successfully created projectile |
| `$A2F9` | Increment of active enemy-shot count after successful allocation | A routine pass or firing trial |

Primary local evidence:

- `Reference/arcade/Tempest Rom Source code.md` around lines 3019-3025 (`state_04` call order)
- `Reference/arcade/Tempest Rom Source code.md` around lines 4546-4583 (`enm_shoot`)

### Compatibility evidence

The MCP instrumentation is not inherently tied to `start_session` input generation. It operates in the debugger-enabled MAME process:

- breakpoint/watchpoint installation does not change execution state;
- after each recorded hit, the plugin's action issues `g`;
- the capture records event sequence, selected hit-time registers/memory, and cleanup status;
- MAME emulated time and host-wall time are separate.

Relevant source:

- `C:\Users\nrnob\Tools\mame-mcp\plugin\mamemcp\init.lua`, `start_experiment()` (approximately lines 1199-1441)
- `C:\Users\nrnob\Tools\mame-mcp\plugin\mamemcp\init.lua`, event harvesting and manifest semantics (approximately lines 1120-1165, 1300-1345)

Playback and instrumentation should be able to coexist mechanically because playback feeds MAME's emulated input stream while the debugger observes CPU execution. However, this run did not reach the bridge, and no recording session with these locations was established. The required classification is therefore **UNVERIFIED**.

Breakpoints can reduce host throughput because each hit stops and resumes MAME and is harvested through the debugger console. That does not, by itself, change emulated-time ordering; it can still affect host completion bounds, `max_wall_seconds`, and bridge responsiveness. Event `harvest_emu_time_s`/`harvest_frame` values are explicitly harvest-time observations, not hit-time timestamps, so they cannot establish exact per-hit cadence.

## 4. Reliable measurement boundaries

### Why the old gate was insufficient

ROM comments and code establish:

- `gamestate=$04` means playing **including attract mode**.
- `$0005` bit `$80` is set when the player is controlling the game and clear in attract mode.
- `$0005` bit `$40` is set while the player is playing and clear when dead/entering score.
- P1 lives are at `$0048`.
- P1 level is at `$0046`; current internal level is also available at `$009F`.

Source: `Reference/arcade/Tempest Rom Source code.md`, RAM declarations around lines 20-69.

The reliable minimum active-play gate is therefore a **multi-field predicate**, not visible enemies, a tube, credits, or `gamestate=$04` alone:

```text
gamestate == $04
AND ($0005 & $80) != 0
AND ($0005 & $40) != 0
AND p1_lives > 0
```

For a Level 1 recording, the sample should also be tied to `p1_level`/`curlevel` semantics established for that recording.

### Current boundary capability

| Boundary | Current capability |
|---|---|
| Initial attract mode | **Yes, at sampled instants**: reject when player-control/playing bits are clear |
| Recorded active gameplay | **Partial**: establish with repeated multi-field reads or hit-time memory samples, not with visual presentation |
| Game Over / death | **Partial**: detect state/flag transitions, but a single sample is not a precise transition timestamp |
| Recording completion | **Potentially yes**: `-exit_after_playback` plus a normal process exit is a deterministic end condition, but not directly verified for this recording |
| Subsequent attract mode | Prevent by adding `-exit_after_playback`; otherwise MAME can continue after input EOF |

The existing capture tool's exact sequence numbers can preserve event order. A future capture can include state-transition/boundary instrumentation alongside `$970B` and the firing sites, with `$0000`, `$0005`, `$0046`, and `$0048` captured as memory fields. That is sufficient to classify ordered events by active-player state more defensibly than a single RAM read.

It is still not enough for an exact emulated-time rate because the event's clock/frame fields are captured at harvest time. A precise hit-time active interval requires a small instrumentation enhancement: record `emu_clock()` at the hit in the debugger action, or add equivalent hit-time boundary timestamps. This is separate from the narrow playback-launch modification and should not be hidden inside it.

## 5. Process lifecycle implications

Using `-exit_after_playback` is important:

- without it, reaching the end of a recording may return MAME to ordinary execution and later attract mode;
- with it, MAME exits when the recorded input stream is exhausted;
- this gives the capture a deterministic outer bound, but does not prove the whole recording is player-controlled gameplay.

Existing process cleanup is reusable. The session manager already handles unexpected managed-process exit and owns only the process it created. For playback, the smallest maintainable enhancement should label a normal exit after an enabled `-exit_after_playback` session as expected playback completion while retaining the existing identity checks, timeout, termination, and evidence paths.

## 6. Recommended implementation milestone

Implement one bounded optional playback capability without arbitrary command passthrough:

1. Extend `start_session` with an optional `playback_file` string.
2. When omitted, preserve the current launch command and interactive behavior exactly.
3. When present:
   - resolve an existing regular `.inp` file;
   - require an absolute path (or resolve only under an explicitly configured recording directory);
   - reject directories, missing files, option-like strings, and unrelated MAME argv;
   - append `-playback <absolute_path>` and `-exit_after_playback`;
   - record the playback path and mode in `launch.json` and session snapshots.
4. Carry a typed playback option through `SessionManager` to `launcher.launch(extra=...)`; do not expose a generic `extra_args` field.
5. Preserve debugger startup, plugin loading, port ownership, cleanup, capture/evidence handling, and startup/stop timeouts.
6. Mark a normal MAME exit caused by configured playback completion as expected; retain exit code and evidence in session history.
7. Add focused launcher/session tests for:
   - no playback preserves the exact old interactive command;
   - playback appends only the intended two options;
   - absolute-path and file validation;
   - startup failure cleanup;
   - expected playback completion;
   - no effect on existing debugger/capture operations.

The later timing experiment should still use the multi-field active-play gate and report recording completion separately from active gameplay. If exact emulated-time boundary timing is required, add hit-time clock capture as a separately bounded instrumentation change.

## Validation and disposition

- No automated build or test suite was run; no production/test source changed.
- The one allowed playback probe used explicit 25-emulated-second, 30-second bridge, and 45-second observation bounds.
- The probe reached neither gameplay nor instrumentation verification and was not retried.
- Temporary probe output was removed.
- The supplied recording remained unchanged.
- Existing unrelated repository changes were preserved.
- No Git stage, commit, or push occurred.

**Disposition:** a practical decision is available. Optional playback should be implemented in a separate milestone, using a typed validated path rather than arbitrary MAME arguments. Active-gameplay classification remains partially supported today and requires the ROM-backed multi-field gate; exact hit-time boundary measurement is not supplied by the current event manifest.

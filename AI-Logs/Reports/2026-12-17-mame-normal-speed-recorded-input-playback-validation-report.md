# MAME Normal-Speed Recorded-Input Playback Validation Report

## Final disposition: FAIL

The MCP launched, acknowledged, played, and normally completed `MCP-TestFile1.inp`, and the managed process exited cleanly as expected. Gameplay synchronization nevertheless failed: player-controlled Level 1 was verified early in the run, but by emulated frame 3151 the player had zero lives, the P1 level field still identified Level 1, and the ROM-backed active-play predicate was false. The run did not verify completion of Level 1 or entry into Levels 2-4.

The recorded-input playback implementation remains suitable for continued investigation but this recording did not reproduce the expected progression in this controlled MCP run. No retry was performed.

## Starting state and scope

- Task class: Bounded integration validation
- Scope: Existing MAME MCP playback implementation
- Source/configuration/recording modifications: None
- Git commit/push: Not authorized and not performed
- The repository began with unrelated tracked and untracked changes and a staged index. They were preserved.
- Exactly one standalone `TEMPEST-END-MAME-NORMAL-SPEED-PLAYBACK-VALIDATION` token was present before action.

## Recording verification

| Item | Result |
|---|---|
| Full path | `C:\Users\nrnob\Downloads\MAME089\inp\MCP-TestFile1.inp` |
| Existence/type | PASS - existing regular `.inp` file |
| Size | 39,900 bytes |
| INP header | `MAMEINP`, version 3.0 |
| Created timestamp in recording | `Thu Dec 17 15:37:03 2026` |
| Embedded driver | `tempest2` |
| Embedded MAME version | `MAME 0.289 (mame0289)` |
| Recording total | 6,070 playback frames |
| Recording modified | No |
| Substituted recording | No |

The installed MCP source exposed `start_session(..., playback_file=...)`. Launch metadata confirmed the arguments:

- `-input_directory C:/Users/nrnob/Downloads/MAME089/inp`
- `-playback MCP-TestFile1.inp`
- `-exit_after_playback`

## Session and execution

| Item | Result |
|---|---|
| MCP session ID | `s1797551862-0f1927` |
| Run ID | `tempest2-20261217-155741-6f2c33` |
| Driver | `tempest2` |
| Process | PID 82464 |
| Start | 2026-12-17 23:57:41 UTC |
| Ready | 2026-12-17 23:57:42 UTC |
| End | 2026-12-17 23:59:44 UTC |
| Host-wall duration | 123 seconds |
| Final playback frame | 6,070 |
| Approximate final emulated duration | 101.17 seconds at 60 frames/s |
| MAME-reported duration | `100 seconds`; average speed `100.00%` |
| Initial launch | PASS |
| Automatic playback acknowledgment | PASS; one Space via the owned process window message |
| Gameplay input injection | None |
| Debugger bridge | Responsive throughout the sampled run |
| Process exit code | 0 |
| MCP exit reason | `playback_completed` |
| Expected playback completion marker | Present: `Exiting MAME now...` |
| Process termination at completion | PASS; process had already exited normally |
| MCP cleanup | PASS; in-flight calls drained, no capture/input cleanup remained, no cleanup failures |
| Unrelated processes/sessions disturbed | None |
| Bounded-retry behavior | One launch only; no retry |

Preserved run directory:

`C:\Users\nrnob\Tools\mame-mcp\runs\sessions\tempest2-20261217-155741-6f2c33`

Preserved evidence directory:

`C:\Users\nrnob\Tools\mame-mcp\runs\sessions\tempest2-20261217-155741-6f2c33\evidence`

## ROM-backed active-play evidence

The active-play gate used the established ROM-backed predicate:

```text
$0000 == $04
AND ($0005 & $80) != 0
AND ($0005 & $40) != 0
$0048 > 0
```

At emulated frame 730 / 12.1833 seconds:

| RAM field | Value |
|---|---:|
| `$0000` game state | `$04` |
| `$0005` flags | `$C0` |
| `$0046` P1 level index | `$00` (Level 1) |
| `$0048` P1 lives | `$05` |

Result: active player-controlled Level 1.

At emulated frame 3151 / 52.5333 seconds:

| RAM field | Value |
|---|---:|
| `$0000` game state | `$0A` |
| `$0005` flags | `$00` |
| `$0046` P1 level index | `$00` (Level 1) |
| `$0048` P1 lives | `$00` |

Result: not active play; the player state had been exhausted while the P1 level field still identified Level 1. This is the earliest verified gameplay discrepancy. At frame 5500 / 91.6833 seconds, playback was still running, but a later read also remained outside the active-play state before normal input EOF.

This evidence is sufficient to reject successful synchronization for the requested progression. It does not establish the cause of the divergence.

## Gameplay progression

| Required milestone | Result | Evidence |
|---|---|---|
| Level 1 active play | PASS | Active predicate true at frame 730, P1 level index `$00`, five lives |
| Level 1 completion | FAIL | By frame 3151, P1 lives were zero and P1 level was still index `$00` |
| Level 2 | NOT VERIFIED | No active Level 2 evidence before the player state was exhausted |
| Level 3 | NOT VERIFIED | No active Level 3 evidence |
| Level 4 entry | NOT VERIFIED | No active Level 4 evidence |
| Highest verified player-controlled level | Level 1 | Active predicate and P1 level index `$00` at frame 730 |
| Unexpected Game Over | YES | P1 lives reached zero during Level 1; active control was lost |

## Debugger compatibility

- `session_info` and `read_memory` remained responsive while MAME was running.
- No breakpoints or watchpoints were installed.
- No extended capture or firing-frequency experiment was run.
- No event timestamp instrumentation was changed.
- Existing state reads had no material instrumentation overhead.

## Conclusion

**FAIL.** Managed MCP playback itself operated and completed normally, but the normal-speed recording did not reproduce the expected Levels 1-3 progression and Level 4 entry. The smallest justified next action is to investigate why this same recording becomes desynchronized under the managed MCP launch environment, beginning with the first transition from the verified active Level 1 state to player-state exhaustion.

Preserve the MCP implementation and recording unchanged. No arcade timing measurement was begun. This result does not establish that the original recording's 0.5-speed capture caused its synchronization problem.

## Changed paths and Git disposition

Current task created:

- `AI-Logs/Prompts/2026-12-17-mame-normal-speed-recorded-input-playback-validation-prompt.md`
- `AI-Logs/Reports/2026-12-17-mame-normal-speed-recorded-input-playback-validation-report.md`

No production source, test, MAME, ROM, or recording files were changed. No files were staged. No commit or push was performed. Pre-existing worktree and index states were preserved.

TEMPEST-END-MAME-NORMAL-SPEED-PLAYBACK-VALIDATION

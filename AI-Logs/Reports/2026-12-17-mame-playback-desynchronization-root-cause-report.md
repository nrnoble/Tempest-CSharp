# Tempest MAME MCP Playback Desynchronization Root-Cause Report

Date: 2026-12-17

Status: **CAUSE IDENTIFIED - BOUNDED CORRECTION READY; NOT IMPLEMENTED**

## Executive summary

The demonstrated cause is the MCP launch's isolated, initially empty machine NVRAM directory.

The manual installation has persistent Tempest EAROM state at:

`C:\Users\nrnob\Downloads\MAME089\nvram\tempest2\earom`

The failed MCP playback launched with a new isolated NVRAM directory and no pre-existing `tempest2/earom`. MAME's native `.inp` format records the input-port stream and recorded analog state, but it does not record NVRAM. Tempest reads EAROM while initializing. That changed Tempest/POKEY state before gameplay, and the recorded gameplay then diverged substantially despite identical recorded inputs.

A bounded paired probe established the mechanism:

- Blank and valid-EAROM starts were byte-identical at frame 0.
- By frame 61, 299 bytes of main RAM differed, including pre-game selection state.
- By frame 731, 159 bytes differed, including enemy/pending-enemy state, while the visible level and lives summary fields still happened to match.
- The original blank-NVRAM validation was at Level 1 with zero lives by frame 3151.
- Replaying with the current valid manual EAROM seeded into the isolated MCP home reached frame 3152 in active Level 2 with three lives.

No Tempest C# gameplay, MAME executable, ROM, recording, MCP production source, MCP test source, or existing historical report was changed.

## Starting state and scope

- Task class: focused, read-only root-cause investigation.
- Tempest repository: `master`, tracking `origin/master`, HEAD `8c5c4fdfd7f3100d84bae1de96eba39820f8b20c`.
- The Tempest worktree already had substantial tracked and untracked changes; they were preserved.
- Installed MAME MCP: `master`, tracking `origin/master`, HEAD `2042e079c6b88c0bbad609caf59311b5cd35d447`.
- The MCP already had unrelated modified files for playback implementation; they were preserved.
- Exactly one valid standalone `TEMPEST-END-MAME-PLAYBACK-DESYNCHRONIZATION-ROOT-CAUSE` token was present.
- No commit, push, or staging was authorized or performed.

## Confirmed findings

### Executable, ROM, and effective options

**VERIFIED**

- Manual and MCP playback use `C:\Users\nrnob\Downloads\MAME089\mame.exe`.
- Both use MAME 0.289, driver `tempest2`, and the same ROM path.
- The preserved MCP launch verified the ROM set.
- `mame.exe tempest2 -showconfig` comparison showed the installation and isolated MCP environments identical except for path-valued options: `homepath`, `inipath`, `cfg_directory`, and `nvram_directory`.

The MCP command adds `-debug`, the MCP plugin, visible D3D window settings, `-sound none`, and `-skip_gameinfo`. A prior no-debugger result did not resolve the original recording. The paired NVRAM experiment used the same debugger/plugin/visual/audio settings for both conditions, so those differences cannot explain the paired divergence.

### Recorded-input interpretation

**VERIFIED**

MAME 0.289 `ioport.cpp` records and replays, for every port and every frame:

- the port default value;
- the digital state;
- analog accumulator and previous values;
- analog sensitivity;
- analog reverse state.

The file also records exact emulated frame time and stops playback with `Out of sync` if the time no longer matches.

Therefore:

- **DIP-switch configuration mismatch: RULED OUT.**
- **Spinner sensitivity/controller mapping mismatch: RULED OUT.**
- **Generic host input-device reinterpretation: RULED OUT.**

The failed run consuming all 6,070 frames and reporting no playback sync error is consistent with these recorded states being applied correctly.

### Initial persistent machine state

**VERIFIED**

- Manual playback starts in `C:\Users\nrnob\Downloads\MAME089` and reads `nvram\tempest2\earom`.
- The MCP redirects `nvram_directory` into a newly created per-session home.
- The MCP launcher creates the home and evidence directories but does not seed the machine's NVRAM.
- The failed session consequently started without the manual EAROM file and created its own later.
- MAME loads NVRAM after input setup and before machine reset/game execution.
- The native `.inp` header/stream contains no NVRAM snapshot.

The ROM uses EAROM for high-score initials/scores and switched-on time. Its checksum/init path can initialize those values differently when the file is absent. Tempest gameplay subsequently reads POKEY random registers for enemy selection and movement. The bounded experiment demonstrates that this different pre-game path changes gameplay RAM, not merely presentation or high-score display.

### MCP startup behavior

**SUPPORTED BUT NOT PROVEN**

Playback acknowledgment is posted after `Input file:` appears but before the MCP bridge becomes ready. This happens much earlier than a human would react to the visible prompt. However:

- both paired NVRAM conditions used the same automatic acknowledgment sequence;
- only the NVRAM condition changed;
- the valid-EAROM condition progressed to Level 2 at the prior failure checkpoint.

Therefore the acknowledgment sequence is not the demonstrated cause and does not justify a timing delay or frame offset.

The plugin was not state-neutral for general input operations, but the failed playback used no `press_inputs`, `write_memory`, checkpoint load, or other state mutation. RAM reads and session-info requests are the only production calls involved in the validation evidence.

## Bounded runtime validation

The experiment used `MCP-TestFile1.inp`, the production MCP launcher, debugger, plugin, visible mode, and the same MAME arguments. It used isolated session-owned directories. No screenshot, video, or image analysis was performed.

The only changed initial condition was pre-copying the current manual `nvram\tempest2\earom` into the seeded run's home.

### Paired early checkpoints

| Frame target | Blank frame | Seeded frame | Different main-RAM bytes |
|---:|---:|---:|---:|
| 0 | 0 | 0 | 0 |
| 60 | 61 | 61 | 299 |
| 120 | 121 | 121 | 344 |
| 300 | 301 | 301 | 369 |
| 730 | 731 | 731 | 159 |

At frame 731 both summary fields reported active Level 1 and five lives, but enemy/pending-enemy and other gameplay state differed. This matches the user's observation that high-level startup appeared normal while play diverged immediately.

### Prior failure checkpoint

Preserved blank-NVRAM evidence at approximately frame 3151:

- game state `$0000 = $0A`
- flags `$0005 = $00`
- P1 level `$0046 = $00`
- lives `$0048 = $00`

Seeded valid-EAROM evidence at frame 3152:

- game state `$0000 = $04`
- flags `$0005 = $C0`
- P1 level `$0046 = $01` (Level 2)
- lives `$0048 = $03`

This is a direct pass/fail discriminator for the missing-NVRAM mechanism.

## Root-cause assessment

1. **Is a concrete cause established?**  
   Yes. Missing playback-equivalent persistent EAROM state changes pre-game initialization and subsequent deterministic gameplay state.

2. **Is there evidence of different recorded-input interpretation?**  
   No. MAME stores and restores the processed digital and analog port state in the `.inp` file.

3. **Is there evidence of different initial machine state?**  
   Yes. Manual playback has persistent `tempest2` EAROM; MCP playback starts without it.

4. **Is there evidence MCP startup changes playback behavior?**  
   It changes NVRAM initialization through isolation. The debugger/plugin and acknowledgment sequence were held constant in the successful discriminator and are not the demonstrated cause.

5. **Which difference best explains the observed major divergence?**  
   The isolated blank NVRAM causing a different Tempest EAROM initialization path and downstream POKEY/ROM random timing.

## Recommended action

**CAUSE IDENTIFIED**

Smallest maintainable correction:

1. For native recorded-input playback sessions only, seed the isolated session's per-machine NVRAM directory from the playback environment's equivalent MAME NVRAM before MAME starts.
2. Preserve isolated-session ownership by copying into `run_dir/home/nvram/<system>`; do not point a managed session directly at the installation's live NVRAM.
3. Represent the source policy explicitly in launch metadata so a playback run records whether and from where NVRAM was seeded.
4. Treat an expected-but-missing playback NVRAM as an explicit reproducibility condition, not a silent fresh-machine fallback.

For this existing recording, the required source is the manual MAME installation's current `nvram\tempest2\earom`, which produced active Level 2 at the previous blank-session failure checkpoint.

Validation for the correction milestone:

1. unit-test NVRAM copy and no-copy paths;
2. verify live installation NVRAM remains unchanged;
3. run the existing recording with managed MCP playback;
4. confirm Level 1 completion and Levels 2/3 progression;
5. confirm normal frame-6070 playback completion and cleanup;
6. confirm ordinary non-playback sessions retain fresh isolated NVRAM.

Do not compensate with input offsets, delays, arbitrary frame shifts, or spinner tuning.

## Implementation readiness

The evidence is sufficient to proceed directly to a bounded MCP correction milestone.

The correction must be in the MAME MCP launcher/session initialization layer. Tempest C# gameplay is unaffected.

Manual final acceptance remains pending even after automated playback validation. The current investigation did not run the full 6,070-frame recording with NVRAM seeding, so the expected Level 3 completion and Level 4 entry still need the correction milestone's validation.

## Changed paths and Git disposition

This task created only:

- `AI-Logs/Prompts/2026-12-17-mame-playback-desynchronization-root-cause-prompt.md`
- `AI-Logs/Reports/2026-12-17-mame-playback-desynchronization-root-cause-report.md`

Experiment artifacts were kept in the session workspace, not the Tempest repository or MCP production tree.

No source, test, recording, ROM, MAME config, or historical report was modified. No files were staged. No commit or push was performed.

TEMPEST-END-MAME-PLAYBACK-DESYNCHRONIZATION-ROOT-CAUSE

# Level 17 vs. Level 200 Live-UI Rendering Observability Investigation

## Executive summary

Outcome: **COMPLETE LIVE-UI EVIDENCE**.

The real Raylib/GLFW window was launched, PrintWindow captured the window for bounded Level 17 and Level 200 runs, and a development-only exact-tick seam captured the normal Raylib final framebuffer for both levels. The captures were inspected and correlated with bounded runtime state.

The most important finding is a pulse/state-alignment discrepancy, not evidence of a separate native draw pass:

- Level 200 has confirmed `Pulsing=true` frames, but the sampled destructive frames did not contain a settled Pulsar at `Height >= Level.Depth`.
- A later sampled frame had rim-height Pulsars at or above 224, but `Pulsing=false`.
- Therefore the current Level 200 settled-lane eligibility predicate is not simultaneously true in the tested ticks.
- The actual Level 200 and Level 17 screenshot content does not show the expected white longitudinal boundaries or rim-connector suppression in the selected destructive frames.

No gameplay or rendering correction was implemented. Only a development-only exact-tick capture seam was added.

## Starting Git/worktree state

- Branch: `master`
- Tracking: `master...origin/master`
- HEAD: `f9ed24debfa44e1ee309a160c6521f087589251e`
- The worktree already contained substantial tracked and untracked changes.
- Repository and protected local material were preserved.
- No reset, clean, stash, overwrite, stage, commit, or push was performed.

## Capability audit

Tools already available:

- .NET 10 host with installed .NET 8/9/10 SDKs and runtimes.
- Raylib-cs application and existing Raylib `TakeScreenshot`.
- Raylib F9 pause and F10 live screenshot controls.
- Existing playback-screenshot capture path.
- Windows PrintWindow and Windows drawing APIs through PowerShell.
- ffmpeg for bounded montage generation.
- VS Code/.NET tooling; debugger attachment was not used because the exact-tick raylib seam was sufficient.

No additional software was required or installed.

## UI launches and process bounds

Successful bounded launch commands:

- `src\Tempest.Game\bin\Release\net9.0\Tempest.Game.exe --start-level 17 --invincible`
- `src\Tempest.Game\bin\Release\net9.0\Tempest.Game.exe --start-level 200 --invincible`

Additional exact-tick captures used:

- `Tempest.Game.exe --start-level 17 --invincible --capture-live-at-tick <N>`
- `Tempest.Game.exe --start-level 200 --invincible --capture-live-at-tick <N>`

Every launch was bounded to at most 60 seconds. PrintWindow capture runs were 12 or 30 seconds. Exact-tick runs exited after rendering the requested tick. No Tempest process remained after termination or normal exact-tick exit.

## Build/binary identity

- Repository: `C:\Users\nrnob\source\repos\Tempest`
- Project: `src\Tempest.Game\Tempest.Game.csproj`
- Configuration: Release
- Build command: `dotnet build .\src\Tempest.Game\Tempest.Game.csproj -c Release --no-incremental`
- Build result: success, 0 warnings, 0 errors.
- Process executable: `src\Tempest.Game\bin\Release\net9.0\Tempest.Game.exe`
- Working directory: repository root
- Raylib startup reported working directory and successful framebuffer/audio initialization.

The exact-tick executable was built from the current source and wrote screenshots through Raylib's normal final-frame capture path.

## Screenshot and visual evidence

Captures inspected:

- MAME reference: `TEMP\Screenshots\Level-17-MAME\Level-17 Full Pulse Cycle\lvl17-frame_1409.png`
- Level 17 exact destructive probe: `UserData\Screenshots\live-level-17-tick-000280-001.png`
- Level 200 exact destructive probe: `UserData\Screenshots\live-level-200-tick-000200-001.png`
- Level 200 near-rim probe: `UserData\Screenshots\live-level-200-tick-000324-001.png`
- Level 200 rim/safe probe: `UserData\Screenshots\live-level-200-tick-000340-001.png`
- 30-second window-contact sheets for Level 17 and Level 200.

The MAME reference visibly establishes a settled white destructive pulse, pulse-white unsafe longitudinal boundaries, and a suppressed near/top connector.

The exact-tick PNGs visibly contain the complete tube, actors, HUD, and final Raylib presentation. The selected Level 17 and Level 200 destructive screenshots did not visibly show white lane-boundary replacement or rim-connector suppression.

Pixel-level observation was secondary and objective in scope: only these generated captures were inspected; no unrelated screenshots or protected recordings were analyzed.

## Runtime correlation

Level 17 at tick 280:

- `Pulsing=true`
- pulse phase 99
- effective presentation 17
- Pulsars included edge 10 at height 167/Flipping, edge 8 at 133/Climbing, edge 14 at 138/Climbing, edge 10 at 116/LanePause, and edge 4 at 116/RimPause.
- No logged Pulsar reached `Height >= 224` in this sample.

Level 200 at tick 200:

- `Pulsing=true`
- pulse phase 68
- effective presentation 17
- Pulsars at heights 114, 95, and 75.
- No logged Pulsar reached rim settlement.

Level 200 at tick 324:

- `Pulsing=true`
- pulse phase 57
- Pulsars at heights 219, 187, and 186.
- Near rim, but still below settlement threshold 224.

Level 200 at tick 340:

- `Pulsing=false`
- pulse phase 5
- Pulsars at heights 230 (RimPause), 215 (Climbing), and 224 (RimPause).
- Rim settlement exists, but the destructive pulse is off.

Additional Level 200 samples at ticks 328/332 showed `Pulsing=true` with heights 182/194/197 and 207/179/134. Tick 336 showed the pulse off with heights 202/212/193. Tick 380 showed rim-height Pulsars and `Pulsing=false`.

This behavior is inconsistent with the desired simultaneous unsafe-lane presentation condition.

## First actual visual divergence

The first supported divergence is timing/predicate alignment rather than a native draw-layer surprise:

- In the current tested Level 200 state, destructive pulses occur below settlement or the rim is settled after the pulse.
- Consequently no sampled Level 200 frame exercised the intended settled-unsafe-lane and rim-suppression branch.
- The selected real-frame captures therefore match the manual report: no visible white lane boundaries and no suppressed near/top rim connector.

## Why prior automated evidence was misleading

The evidence authority was previously the internal primitive/seam path. It did not prove the complete final native framebuffer. This investigation establishes the missing layer:

- an internal primitive assertion can pass while the real UI never reaches the predicate;
- an internal state value can be interpreted as destructive while no settled rim eligibility exists;
- `Pulsing=true` alone is insufficient for Level 200 lane presentation because the separate height/state gate excludes unsettled Pulsars;
- stale binaries or duplicate repositories were not selected as causes because the exact-tick executable came from the current Release output and Raylib itself produced the captured PNG.

No unsupported secondary cause was claimed.

## Missing capability

No missing capability or install requirement was found. Windows UI capture, Raylib final-frame capture, exact-tick exits, runtime correlation, and PNG inspection were all available.

## Evidence-supported next correction

The next correction should address the first incorrect mechanism: align destructive pulse eligibility with settled rim Pulsars or independently establish why the height gate must change.

The immediate investigation result does not authorize a rendering correction by itself. It supports a narrowly scoped follow-up on Level 200 pulse timing/settlement transition, preserving Level 17 behavior.

## Source/instrumentation changed

- Added `--capture-live-at-tick <N>` help text, parsing, bounded runtime-state logging, normal Raylib capture, and capture-triggered exit in [Program.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Program.cs).
- No gameplay enemy, pulse, collision, audio, movement, or rendering code was changed.
- No existing Pulsar policy or VectorRenderer code was changed.

## Validation

- Release build: PASS, 0 warnings and 0 errors.
- Focused tests: PASS, 53 passed, 0 failed, 0 skipped.
- `git diff --check`: PASS.
- Actual UI processes: no orphan Tempest process remained.
- Captured PNGs: non-empty and inspectable.
- No gameplay recording was modified.

## Artifacts

Generated captures and montages remain under ignored/local paths. Key SHA-256 hashes:

- `UserData\Screenshots\live-level-17-tick-000280-001.png`
  - `46F5BA1BC09C428D6B7B952BBDAC9947121EAA3EF3AB24EA771D3D554728351`
- `UserData\Screenshots\live-level-200-tick-000200-001.png`
  - `4DCEE2B7F9F6FF55F8C5B4FEF5AF2DB56FB80868F9CCD44AB82887A3DC9EF8D1`
- `UserData\Screenshots\live-level-200-tick-000324-001.png`
  - `23BF669B565D87BD566C6CA0CEAC45ABC759C94E005C438145A1487619BDD3F`
- `UserData\Screenshots\live-level-200-tick-000340-001.png`
  - `0A56CBF9D22CCC6F8BE1E7DA507F9E4CA13C2DD89128EEB69AB83FB4541897AE`

The full hashes for files with exact output are recorded in the terminal/tool history. The mountages are:

- `TEMP\Diagnostics\Level200LiveRendering\Level17FullCycle-montage.png`
- `TEMP\Diagnostics\Level200LiveRendering\Level200FullCycle-montage.png`

## Git disposition

- No staging, commit, or push.
- Existing worktree changes were preserved.
- The prompt and this report are the required paired AI-Logs records.
- The exact-tick seam remains as a development-only source change pending separate acceptance.

## Manual acceptance

Manual acceptance remains pending. Neal should inspect the exact-tick screenshots and confirm whether a more appropriate tick or a longer deterministic recording is needed to capture the full settled destructive cycle.

# Tempest C# Recreation

Personal C# recreation guided first by observed Atari Tempest gameplay, with Mark Incitti's Tempest 3.1 BlitzMax project as an engineering reference.

## Initial goal
Get one tube playable with player movement, shooting, a Flipper, collision, scoring, and a fixed 60 Hz simulation.

## VS Code
Install the current .NET SDK and Microsoft's C# Dev Kit extension, then open this folder in VS Code.

```powershell
dotnet build
dotnet test
dotnet run --project src/Tempest.Game
```

## Code organization
- `Program.cs` composes the game, input and renderer, and owns the window and frame loop.
- `TempestGame.RunOneStep` advances one gameplay tick without calling Raylib.
- `Gameplay` owns player movement, shots and the Flipper state machine.
- `Levels` defines wave configuration and owns the current `Level` runtime, geometry, Egg sequences and accounting.
- `Systems/InputSystem.cs` samples Raylib input; `ScoreSystem.cs` owns the score.
- `Rendering/VectorRenderer.cs` draws the tube, entities, explosion and HUD.

During active play, the tick processes player/firing and zap input, shots and
bullets, an early completion check, Egg release/update/hatching, enemy updates
and collisions, all-rim completion, Hurry-Up, and the final completion check.
The frame loop retains one simulation tick per frame at the existing 60 FPS target.

The Blaster's occupied lane is highlighted by its two full-depth tube
boundaries. Current Levels 1-3 use yellow; the highlight follows the player's
indexed lane through normal play and the incoming-level approach. Pulsar
overlays take visual precedence, while the lane highlight remains visible over
the ordinary/Super Zapper tube colors. Neal manually accepted this C# rendering
across the implemented boards and interactions as visually identical to Atari.
Later palette colors and cycling remain deferred and have not been validated.

## Audio effects

The game uses the authoritative WAV files intended for Git tracking in the repository-root
`sfx/` directory. The build links them into `sfx/` under the application output;
runtime loading uses the application base directory, not the current working
directory. `AudioSystem` owns the Raylib sounds and is disposed before the audio
device closes. Headless `TempestGame` instances use a silent audio-event sink,
so tests do not initialize Raylib audio or decode WAV files.

Audio events are attached to existing gameplay transitions and do not change
simulation behavior. Player firing restarts one persistent voice; all other
effects retain bounded four-voice overlap. The architecture, headless seam,
overlap bounds, and output-copy/loading strategy are **PROJECT DECISIONS**.
Incitti WAV mappings and single-channel shot restart are **REFERENCE VERIFIED**.
On 2026-11-03, Neal **MANUALLY ACCEPTED / ARCADE VERIFIED** the implemented
effects and timing, including isolated, sustained, and final-after-release
Blaster shots, with no observed gameplay regression. PlayerShot's accepted
single-voice stop/restart behavior is frozen: do not tune its WAV, pitch,
volume, or firing cadence.
`bonus.wav` remains a required asset intended for Git, with semantic support
but no playback until the actual score-threshold extra-life milestone exists.
See the audio-effects section in
`TEMPEST-DEVELOPMENT-NOTES.md` for the event mappings and deferred bonus-life
sound.

## Level configuration and wave lifecycle

`LevelConfiguration.Level1` explicitly records internal/displayed identity
0/1, board/palette 0/0, the existing closed Level 1 geometry, depth/position,
player start, ten-unit supply, Egg pacing/sequences, standard exit policy and
Flipper-only normal composition. `LevelConfiguration.Level2Square` is the
single production Level 2 object and also powers the direct development
launches. `Level` remains the mutable per-wave runtime.

Normal play progresses through production Levels 1-8 only after each
successful standard or Avoid Spikes exit completes its travel. Wave clear and
exit delay do not commit progression; score and current lives carry unchanged.
Fresh-level initialization installs the incoming production wave, restores two
Super Zapper charges, clears its flash, and starts the interactive approach.
Level 8 is terminal by **PROJECT DECISION**: pressing R there starts a fresh
Level 1 campaign with reset score and configured starting lives. Game Over in
a normal campaign also restarts at Level 1. Neal has manually accepted
production Level 8, including its open tube and orientation, spinner direction
and endpoint behavior, gameplay, active-exit firing and Spike interactions.
This is acceptance of the visible C# gameplay, not a claim of exact arcade
emulation.
The natural Level 6 -> 7 -> 8 handoffs are covered by automated progression
tests. Natural progression
enters an interactive approach state for each incoming production level. Neal
manually accepted the current approach presentation in normal campaign play:
no ExitZoom handoff discontinuity, projection flash, wrong board, Blaster jump
or new problem was observed. He found it impressive and close to remembered
Atari behavior; this is qualitative acceptance, not a measured fidelity
percentage or measurement of Atari projection parameters. Neal has now also
manually accepted the refined elevated approach, brighter 288-point starfield,
distant tube and rim-attached spinner-movable Blaster, recharge message, and
smooth arrival. No further tuning of this accepted transition is requested.

The closed definition has 16 ordered vertices and 16 playable lanes. The
topology metadata distinguishes these counts: an open definition with 16
vertices would expose 15 playable lanes, but open-tube gameplay is not
implemented. Four Eggs start active and six remain in reserve. The 50-tick
release cadence, four-active-Egg cap and deterministic spawn/direction
sequences are current project decisions, not claims about literal Incitti
behavior. Every 50 active ticks, the oldest roaming Egg is selected to
approach, with at most two approaching or ready to hatch.

Life reconstruction retains the same `Level` and configuration. Unresolved
enemies return through fresh Eggs while destroyed/rim-cleared outcomes, score,
charges, Hurry-Up state and persistent Spikes keep their established
lifetimes. Surviving Spikes also remain registered as shot targets after
production-ledger reconstruction. Hatching converts an Egg without changing
the remaining-enemy count.
The HUD's ACTIVE counter includes active Eggs and active enemies.

Tests run headlessly without initializing a Raylib window. Visual appearance
and spinner feel outside the accepted controls still require manual gameplay
testing.

## Window and display presentation

The accepted windowed client area is 1600 x 1280 with a centered 960 x 1280
portrait viewport. F3 enters borderless fullscreen and uniformly fits the
complete portrait presentation to the active host, preserving gameplay
geometry, HUD proportions, and aspect ratio. Pressing F3 again restores the
original window size and position. This is accepted project-selected window
behavior, not an Atari arcade-behavior claim.

F4 explicitly releases mouse capture and shows the cursor so focus can move to
other applications. When Tempest regains focus, capture and cursor confinement
are restored automatically. Capture transitions discard stale mouse delta and
hold-state input so recapture does not move the Blaster or activate a control
unintentionally.

Neal manually accepted both controls on 2026-12-27. F3 preserved the normal
windowed presentation and provided proportional fullscreen scaling with normal
gameplay. F4 allowed cursor/focus release and restored normal confined Blaster
control after returning focus. Focused automated tests protect responsive
layout, exact window restoration, cursor-state transitions, and transition
input suppression.

Neal also manually accepted the keyboard remapping, Enter-to-exit removal,
and title-first normal startup on 2026-12-27.

## Controls

- Normal interactive launches first play the existing Tempest title animation,
  then continue into the ordinary attract-mode sequence. Pressing **1** during
  the animation or any later attract presentation immediately opens the
  existing starting-level selection sequence.
- **Fire:** left/right Ctrl or left mouse button (existing arcade Fire input).
- **Movement:** horizontal spinner/mouse movement or Left/Right arrow keys.
- **Super Zapper:** Space or right mouse button, during eligible active play.
- **Start game:** 1.
- **Restart/Replay:** R or P, only at Game Over or Level Complete.
  Both invoke the same existing restart/replay behavior; neither starts a
  new game during active play, death or exit travel. Hold does not repeat.
- **Gameplay speed:** Up Arrow increases and Down Arrow decreases interactive
  pacing by one percentage point, from 25% through 400%. The far-left
  diagnostics show the current whole-number `Speed: N%` value.
- **Pause / single step:** F5 pauses normal live gameplay and the visible Test
  Player. While paused, Right Arrow runs exactly one ordinary simulation tick
  and remains paused. Recorded playback continues to use Space for
  pause/resume and its existing forward/reverse navigation.
- **Screenshot:** F6 requests a Tempest-owned live screenshot.
- **Borderless fullscreen:** F3 toggles a borderless, aspect-correct fullscreen
  presentation. Press F3 again to restore the original window geometry.
- **Release mouse:** F4 releases mouse capture and shows the cursor. Select
  another application as needed; returning focus to Tempest restores capture
  and cursor confinement.
- **Quit:** Escape or window close; both use normal application shutdown.

P remains an additive controller-friendly restart alias. V intentionally has
no production action because a physical controller button emits V. Enter has no
application-exit action; during leaderboard initials entry it still confirms
the selected character. These are control conveniences, not arcade-verified
gameplay rules. All other controls remain unchanged. Escape and window-close
behavior are preserved.

## Development-only direct campaign startup

`--level N` starts a fresh game directly at an implemented production level.
Production starts follow the ordinary campaign progression; `--level` is not a
selector that makes production starts terminal. The current production chain is Levels 1–25, with Level 25 terminal for the
current production scope:

```powershell
dotnet run --project src\Tempest.Game -- --level 5 --lives 10
```

This selects the real production configuration and state, not a separate test
level. `--start-level N` is the production-campaign-only alternative: it starts
a fresh game at N and follows normal campaign progression. Both selectors
currently accept the same production levels and have the same continuing behavior.
Level-specific `--levelN-test` and scenario selectors remain separate
development diagnostics, not production campaign selectors. `--lives` remains
available in either argument order.

## Development-only adaptive Test Player

**DEVELOPMENT-ONLY / NEAL-MANUAL-ACCEPTANCE: PASS.** The adaptive Test Player
is complete and accepted. Its deterministic policy covers predictive Tanker,
Flipper, rim-Flipper, Fuseball, Spiker, and Pulsar decisions; projectile
defense; complete-route movement; safe exits; and emergency/end-of-wave Super
Zapper use. These are development-tool controller strategies, not original
arcade AI or arcade-fidelity claims.

`--visible-test-player` starts at Level 1 with 3 lives by default, uses normal
damage, and continues through production progression until Game Over or the
user quits. `--lives N` overrides the starting life count; this development
selector does not change ordinary human gameplay defaults. Level 99 retains
the production repeat behavior, so visible play can continue beyond Level 99.
`--level N` selects a production start from 1 through 99, and `--speed` changes
visible pacing without changing fixed-step decisions.

```powershell
dotnet run --project src\Tempest.Game -- --visible-test-player
dotnet run --project src\Tempest.Game -- --visible-test-player --level 65
dotnet run --project src\Tempest.Game -- --visible-test-player --lives 20
dotnet run --project src\Tempest.Game -- --visible-test-player --lives 5 --record-gameplay Temp\GameplayRecordings\adaptive-five-lives.json
dotnet run --project src\Tempest.Game -- --visible-test-player --level 80 --speed 0.5 --test-player-seed 12345
dotnet run --project src\Tempest.Game -- --visible-test-player --level 65 --test-player-seed 4225 --record-gameplay Temp\GameplayRecordings\adaptive-level65.json
dotnet run --project src\Tempest.Game -- --playback-file Temp\GameplayRecordings\adaptive-level65.json
```

To reproduce a later campaign failure without visibly playing every preceding
level, specify the original campaign start and the requested natural entry:

```powershell
dotnet run --project src\Tempest.Game -- --visible-test-player --reproduce-level 83 --test-player-seed 1235
dotnet run --project src\Tempest.Game -- --visible-test-player --level 20 --lives 7 --reproduce-level 83 --test-player-seed 1235
```

`--reproduce-level` must follow the original `--level` (Level 1 when omitted).
The original `TempestGame`, seeded RNG, score, lives, and
`AdaptiveOffensivePlayerPolicy` are advanced headlessly through the ordinary
fixed-step campaign and stop immediately when the requested level enters
`LevelState.Approach`. Rendering and audio are initialized only afterward, so
historical audio is not replayed. The visible window opens paused at that exact
boundary; press Space to continue the same adaptive decisions. Ctrl+C cancels
reconstruction safely, and reconstruction is bounded by the existing
five-minute wall-clock and per-campaign simulation limits. This mode cannot be
combined with `--record-gameplay`.

Visible recording uses the ordinary fixed-step recording format and captures the
adaptive controller's executed, production-gated inputs. The explicit recording
file path is required. Normal quit and Game Over finalize the recording, and
ordinary playback reproduces the recorded deterministic input sequence.

## Silent offline playback video export

An existing deterministic gameplay recording can be converted to a silent MP4
without opening the interactive game window or pacing conversion in real time:

### Default naming

```powershell
dotnet run --project src\Tempest.Game -- --export-playback-video "Temp\GameplayRecordings\adaptive level65.json"
```

When the output argument is omitted, the exporter replaces the recording's
final `.json` extension with `.mp4` in the same directory. Existing completed
files are never overwritten: the first available numeric suffix is used, in
the order `recording.mp4`, `recording-2.mp4`, `recording-3.mp4`, and so on.

### Explicit naming

```powershell
dotnet run --project src\Tempest.Game -- --export-playback-video "recording.json" "output.mp4"
```

An explicit output path is used exactly as provided. If that destination
already exists, export fails instead of appending a suffix or overwriting it.

FFmpeg is resolved as `ffmpeg.exe` through `PATH`. To select an explicit
executable instead, provide its full path:

```powershell
dotnet run --project src\Tempest.Game -- --export-playback-video "Temp\GameplayRecordings\adaptive-level65.json" --ffmpeg-path "C:\Tools\ffmpeg\bin\ffmpeg.exe"
```

The exporter replays every recorded fixed simulation tick, renders the accepted
normal gameplay and HUD into a hidden Raylib render texture, and streams the
centered 960x1280 portrait crop directly to FFmpeg. Output is H.264 in a standard
MP4 container, YUV420p, 960x1280, 3:4, and 60 FPS. Development diagnostics,
playback controls, and audio are not included. The input recording and existing
playback format are unchanged.

Conversion runs as fast as simulation, GPU readback, and software encoding
permit; it is not artificially limited to real time and does not claim a speed
target. Progress and final throughput measurements are printed. Startup checks
verify the selected FFmpeg executable and its `libx264` encoder. Missing or
incompatible FFmpeg, invalid recordings or paths, existing outputs, encoder
failures, cancellation, and nonzero FFmpeg exits are reported as failures.
Incomplete temporary output is removed, and the requested MP4 is finalized only
after FFmpeg exits successfully.

This development mode cannot be combined with `--start-level`, playback,
scenario, or invincibility selectors. Headless automated validation uses the
same policy and `--lives N` option but retains explicit tick/process limits and
the Level 99 test boundary. Interactive visible gameplay is not prerecorded
playback. `--test-player-seed` accepts a decimal integer from 0 through
2147483647, defaults to 4225, and is valid only with `--visible-test-player` or
`--headless-test-player`. The effective seed is printed at startup.

Neal completed multiple deterministic-seed campaigns through Level 99 without
losing a life. With the final three-life integration, he also completed Levels
1-99, continued approximately 20 levels beyond Level 99 without a death, and
verified the `--lives N` override. Automated tests establish mechanics and
determinism only; they do not independently establish these manual gameplay
observations. Minor strategy refinements are indefinitely deferred.

## Unattended headless campaign testing

Build the Release executable once:

```powershell
dotnet build TempestCSharp.slnx --configuration Release --no-restore
```

Then run sequential, independent adaptive campaigns from a normal terminal.
Omit `--seed-count` to continue with the next seed until the session duration
expires. Each campaign has its own five-minute wall-clock limit unless
`--campaign-timeout-seconds` overrides it; the existing per-level and campaign
simulation tick limits remain active. The default campaign range is Levels 1-96.

```powershell
# Five-minute trial using the default Levels 1-96.
dotnet run --project src\Tempest.Game\Tempest.Game.csproj --configuration Release --no-build -- --headless-campaign-runner --session-duration 5m --starting-seed 1235

# One-hour session.
dotnet run --project src\Tempest.Game\Tempest.Game.csproj --configuration Release --no-build -- --headless-campaign-runner --session-duration 1h --starting-seed 1235

# Four-hour session.
dotnet run --project src\Tempest.Game\Tempest.Game.csproj --configuration Release --no-build -- --headless-campaign-runner --session-duration 4h --starting-seed 1235
```

Use `--seed-count N` to stop after N sequential seeds, `--lives N` to change
starting lives, and `--starting-level N` with `--ending-level N` to select any
valid range from Levels 1 through 99. Either boundary may be omitted:
the starting default is 1 and the ending default is 96. `--level N` remains
available as a compatibility alias for `--starting-level N`. Each seed starts
fresh at the selected starting level; inherited state from earlier levels is
not reconstructed. For example:

```powershell
# Independent fresh-seed campaigns over Levels 17-32 with five lives.
dotnet run --project src\Tempest.Game\Tempest.Game.csproj --configuration Release --no-build -- --headless-campaign-runner --starting-level 17 --ending-level 32 --session-duration 1h --starting-seed 1235 --lives 5
```

Successful completion of the configured ending level completes the bounded
campaign. Levels 97-99 remain available when explicitly selected; routine
unattended collection intentionally ends at Level 96 unless requested otherwise.
The default is three starting lives. Change the destination with
`--output-directory <path>`; the default root is
`UserData\HeadlessCampaigns`. Each invocation creates a unique
`session-...` subdirectory, so existing result files are preserved.

Add `--record-campaign-failures` when a session should retain deterministic
visible replays for investigation:

```powershell
dotnet run --project src\Tempest.Game\Tempest.Game.csproj --configuration Release --no-build -- --headless-campaign-runner --session-duration 1h --starting-seed 1235 --record-campaign-failures
```

With this option, the runner retains one in-memory input history per active
campaign and writes it only when that campaign contains a Blaster death, times
out, is interrupted, or throws an unexpected exception. Successful death-free
campaigns produce no replay file. A campaign with multiple deaths uses one
recording, and every death and result record references that same file.

In an interactive PowerShell console, press Q to request a normal stop. The
runner acknowledges the request, allows the current campaign to finish, writes
its complete result, updates the session summary, and then exits without
starting another seed. If Q is pressed between campaigns, the next campaign
does not start. Redirected or unavailable console input is ignored safely.
The summary reports the distinct `GracefulStopRequested` completion reason.

Ctrl+C remains a separate immediate interruption path: the current simulation
tick ends, the current campaign is marked `Interrupted`, and pending result
records are flushed. A timed-out or interrupted campaign is not reported as a
successful completion.

The result directory contains:

- `campaigns.jsonl`: one incremental record per attempted campaign, including
  seed, starting and ending levels, starting lives, completed or failure level,
  death count, outcome, and completion status.
- `deaths.jsonl`: one record per Blaster death, including seed, level, global
  tick, level-relative tick, score, lives, and available production cause data.
- `failures.jsonl`: runtime exceptions and their available simulation context.
- `summary.json` and `summary.txt`: final counters plus the configured range and
  normal session termination reason.
- `replays\campaign-seed-N.json`: the deterministic input recording and
  campaign-boundary metadata for an opted-in campaign with a recorded failure.
- `summary.json` and `summary.txt`: session totals and investigation seeds.
- `session-start.json`: startup identity and configuration.

For example, list all death records in PowerShell:

```powershell
$session = (Get-ChildItem UserData\HeadlessCampaigns\session-* -Directory |
    Sort-Object LastWriteTime | Select-Object -Last 1).FullName
Get-Content "$session\deaths.jsonl" | ForEach-Object {
    $_ | ConvertFrom-Json
}
Get-Content "$session\summary.txt"
```

`recordingFile` in a campaign, death, or failure record is relative to the
session directory. Replay it with the normal visible presentation and existing
playback controls:

```powershell
$record = Join-Path $session (Get-Content "$session\campaigns.jsonl" |
    ConvertFrom-Json |
    Where-Object recordingFile |
    Select-Object -First 1).recordingFile
dotnet run --project src\Tempest.Game -- --playback-file $record --speed 1
```

The window title and startup console identify the campaign seed and classify
each recorded event. Use Space to pause, Right to step forward, and Left to
reconstruct backward while paused. `--speed` changes visible pacing only.

Rerun one exact seed headlessly with the existing bounded single-seed command:

```powershell
dotnet run --project src\Tempest.Game\Tempest.Game.csproj --configuration Release --no-build -- --headless-test-player --test-player-seed 1235 --level 1 --lives 3 --headless-timeout-seconds 300
```

Failure replay always begins at the campaign's original starting level and seed.
Starting directly at a higher level starts a fresh game and RNG stream; it does
not recreate score, lives, controller state, RNG consumption, or inherited
state from a natural campaign. The recording is therefore a full campaign prefix
rather than a compact higher-level snapshot and may be large for a long failed
campaign. It reproduces fixed-step input and campaign state; normal playback
may still require watching from the beginning to reach a late failure.

## Development-only global invincible Blaster diagnostic

`--invincible` makes the active Blaster immune to enemy destruction while
preserving enemy simulation and player controls. It is a valueless
`DEVELOPMENT-ONLY` runtime option with no level restrictions: every currently
supported level and every later supported level inherits the shared behavior
automatically. It does not enable unsupported levels.

```powershell
dotnet run --project src\Tempest.Game -- --start-level 25 --lives 10 --invincible
dotnet run --project src\Tempest.Game -- --start-level 25 --lives 10
```

The option suppresses the normal Blaster-destruction transition, life decrement,
death presentation and re-entry. Enemy movement, firing, targeting, collision
evaluation and normal wave obligations remain active. Invincibility is not saved
as ordinary recording metadata; a recording captures input and startup, while
runtime invincibility can be enabled separately for live or playback sessions.

Neal manually accepted starting at Level 10 and continuing to Level 11, and
normal progression from Level 9 through 10, 11, 12 and 13 with score, lives,
and active-level presentation carried. Level 13 is accepted for its genuine
identity, closed-tube gameplay, spinner, enemy mix and behaviors, starting
Spikes, firing and Super Zapper, death/re-entry, wave completion, Level 13
HUD, and normal Atari Playing presentation after calibration. Level 14 is
implemented and manually accepted using its genuine open shape-row-15 tube.
Level 15 follows Level 14 and retains its previously accepted gameplay and
presentation. Level 10's preserved Level-7-like gameplay remains a PROJECT
TRANSLATION, not an established arcade-mechanics claim.

Level 16 is implemented from closed ROM shape row 11, including its ordered
self-touching 16-lane geometry and production wave policy. Neal has manually
accepted Level 16 gameplay and Atari presentation; it follows Level 15 and is
an accepted production level. Its accepted defaults are Y gain
`1.1`, scale `1`, vertical offset `100`, and depth-Y gain `1`. The four
`--tube-*` options remain runtime overrides. These are manually accepted
presentation settings, not ROM metadata.

The Atari presentation and per-level calibrations for production Levels 1–25
are manually accepted. Neal also manually accepted selecting that same
presentation by default for ordinary interactive gameplay after playing the
complete current production campaign, Levels 1–25, under the promoted default.
The default-selection promotion changes no accepted projection, calibration,
gameplay, or HUD behavior. `--atari-presentation` remains a valueless
compatibility alias and is redundant for ordinary interactive launches.

`--baseline-portrait-presentation` is a development-only A/B diagnostic for
the old portrait world projection with the same portrait viewport. It is
distinct from `--legacy-presentation`, which retains the separate legacy
4:3 presentation. `--portrait-perspective` applies only alongside the
explicit baseline diagnostic. Level 17 production and cycle-1 presentation are
implemented and manually accepted. Level 18 production and cycle-1 presentation
are implemented and manually accepted, remain terminal, and reuse canonical
Shape 2/Level 2 square geometry. Level 19+ remain unimplemented.

```powershell
dotnet run --project src\Tempest.Game -- --start-level 16
```

`--background-opacity` remains a global development-only diagnostic with the
ordinary opaque-black default `1`; it has no Level-16-specific default.

For Level 14, this launch uses its accepted Atari-presentation defaults without
explicit calibration overrides:

```powershell
dotnet run --project src\Tempest.Game -- --level 14
```

Neal manually accepted this development startup and the then-current
controller exit controls on 2026-11-06. The Enter-to-exit portion was
removed by the accepted 2026-12-27 correction; Escape/window close remain.
During those earlier sessions, the game also unexpectedly
exited on multiple occasions and the console ended with
`INFO: Window closed successfully`. This observation is unresolved,
non-blocking, and deferred; no cause has been established. It did not isolate
a level or trigger, and no relationship to the separate Level 5-specific
observation below has been established.

`--level` and `--start-level` cannot be combined. Both accept recording; file
playback owns its recorded startup and rejects either selector. As with
existing production starts, restarting after Game Over or a terminal
production level starts a fresh Level 1 campaign. Atari presentation and its
explicit calibration overrides follow their existing active-level and
override rules.

```powershell
dotnet run --project src\Tempest.Game -- --start-level 11
```

## Development-only tube presentation calibration

`--background-opacity <0..1>` is a development-only whole-background
transparency control for manual visual overlay calibration. It defaults to 1
(opaque black), accepts finite invariant-culture values from 0 through 1, and
does not require Atari presentation. Values below 1 request Raylib's
transparent framebuffer before window creation and change only the black
background clear alpha; Tempest vector graphics keep their existing colors
and opacity. It does not load or automatically align a MAME/reference image,
change geometry, or affect recording data. Headless playback rejects the
option because it has no window. Window compositing support may vary by
platform and window mode; ordinary windowed use is the target.

F6 screenshots use Raylib's current-screen framebuffer capture, not a desktop
capture, so they do not include applications behind the window. A probe using
the current Raylib 6.0 runtime and Raylib-cs 8.1.0 found fully transparent
clear pixels saved with PNG alpha 255; screenshots remain opaque Tempest-only
images rather than desktop composites.

Ordinary interactive gameplay selects the already accepted Atari
presentation, and the renderer automatically uses the manually selected
first-pass Y gain, uniform scale, and vertical offset for the displayed
level. Neal manually accepted this default-selection promotion after
successfully playing production Levels 1–16. The values and evidence
classification are recorded in the
[behavior specification](TEMPEST-BEHAVIOR-SPEC.md#first-pass-per-level-atari-presentation-calibration).
They are presentation-only project decisions based on Neal's manual visual
selection, not ROM-derived gameplay geometry. This promotion does not retune
any accepted presentation values.

The independent `--tube-y-gain`, `--tube-scale`, and
`--tube-vertical-offset` diagnostics remain available as absolute overrides
for their corresponding dimensions. An omitted option keeps that level's
selected value. Y gain and uniform scale accept positive finite values;
vertical offset accepts any finite signed value in logical screen coordinates
(positive moves down and negative moves up). There is no automatic
repositioning or recentering. Overrides remain presentation-only and are not
stored in gameplay recordings.

`--tube-depth-y-gain <value>` is a development-only, generally available
Atari-presentation calibration control that independently scales the adapter's
depth-dependent vertical contribution: `1` preserves current
behavior, `0` removes that contribution, fractions reduce it, values above 1
exaggerate it, and negative values reverse it. It accepts any finite signed
invariant-culture value; extreme values may move geometry off screen or exceed
representable projected coordinates. It does not change model geometry, the
near-rim anchor, common placement, HUD, or the far/near depth-size ratio.
It requires the effective Atari presentation and `--level`, `--start-level`,
or `--playback-file`, and is not recorded. It works with the normal
interactive default or the compatibility alias, but not with the baseline
portrait or legacy 4:3 diagnostic. Levels 7-15 use
the camera-origin term; Levels 1-6 use separate projection paths and the
control has no effect on them. Levels 7-15 scale the camera-origin term;
Level 16 scales its depth-dependent model-Y displacement from the near rim
because its raw camera height is centered and has no camera-origin drift. Its
accepted Level 16 default is `1`; this remains independent of `--tube-y-gain`,
`--tube-scale`, and `--tube-vertical-offset`. The default is `1` except on
Level 13, where the manually accepted default is `0.3`. This
non-neutral Level 13 value is a manually accepted PROJECT TRANSLATION, not an
Atari ROM constant. The same shared world mapping is used during Playing,
Approach and ExitZoom; the latter retains its existing focal compensation.
The option accepts any finite signed value, subject to representable
projection behavior.
Run `dotnet run --project src\Tempest.Game -- --help` for the diagnostic's
command-line summary without opening a game window.

The fixed yellow viewport calibration guides are development-only and normally
off. Add `--calibration-guides` to restore them for calibration and
screenshots; they require the accepted Atari presentation and stay fixed
independently of the tube diagnostics.

For example:

```powershell
dotnet run --project src\Tempest.Game -- --level 2
dotnet run --project src\Tempest.Game -- --level 7 --tube-scale 1.1
dotnet run --project src\Tempest.Game -- --level 7 --tube-y-gain 1 --tube-scale 1 --tube-vertical-offset 0

# Explicit A/B options: old portrait world projection, or the distinct legacy 4:3 presentation.
dotnet run --project src\Tempest.Game -- --baseline-portrait-presentation
dotnet run --project src\Tempest.Game -- --legacy-presentation
```

## Production Level 1 four-Flipper maximum

Normal production Level 1 now permits at most four concurrent active
Flippers, both in the default campaign and when started directly with
`--level 1`. The limit of four is **ROM-LISTING-BACKED /
REV-2-BINARY-CONFIRMED**. Level 1 still has ten original Flipper obligations.
When four Flippers are active, ready Eggs remain unresolved and hatch through
the normal path as a slot opens. This waiting-Egg mechanism is a **PROJECT
TRANSLATION**, not a claim about the ROM's literal pending-entry mechanism.

The accepted four starting Eggs, six reserve originals, 50-tick release and
approach scheduling, geometry, movement, firing, shots, scoring, collisions,
Super Zapper, 2.5 rim calibration, and death/re-entry behavior remain unchanged.
The ROM's separate global `max_enm` gate is not implemented. Production Level 2
has a separately accepted four-Flipper maximum; its policy and final manual
acceptance are documented below.

**MANUALLY ARCADE-FIDELITY ACCEPTED:** Neal's final production play confirmed
that fewer Flippers occupy the tube, ready Eggs wait and later hatch, all ten
obligations resolve, and the wave retains substantial threat without feeling
artificially sparse. Enemy bullets remain visible and behave normally; rim
pursuit remains threatening, and stationary defense is not trivially safe.
Spinner control, player firing, Super Zapper, and death/re-entry remain
normal. Normal Level 1 completion and natural Level 1-to-2 progression passed
with Level 2 unchanged. Neal also played and recorded the production campaign
through Levels 1-8 with no blocking regression observed.

The four-Flipper limit is **ROM-LISTING-BACKED /
REV-2-BINARY-CONFIRMED**. Waiting in C#'s existing `ReadyToHatch` Egg state is
a **PROJECT TRANSLATION**, not the ROM's literal pending-entry mechanism.
Manual acceptance validates the production feel and behavior, not literal
equivalence of every hidden Level 1 timing value. Production Level 2's
separately accepted four-Flipper maximum is documented below; the global
`max_enm` gate remains **DEFERRED**.

Start the normal production campaign or direct Level 1 with:

```powershell
dotnet run --project src\Tempest.Game -- --lives 10 --spinner-sensitivity 1
dotnet run --project src\Tempest.Game -- --level 1 --lives 10 --spinner-sensitivity 1
```

## Development-only interactive pacing diagnostic

Use `--speed <multiplier>` to change the requested real-time pace of interactive
gameplay without changing any simulation-tick behavior:

```powershell
dotnet run --project src\Tempest.Game -- --speed 1 --lives 10
dotnet run --project src\Tempest.Game -- --speed 0.95 --lives 10
dotnet run --project src\Tempest.Game -- --speed 0.9 --lives 10
dotnet run --project src\Tempest.Game -- --speed 0.5 --lives 10
dotnet run --project src\Tempest.Game -- --speed 2 --lives 10
dotnet run --project src\Tempest.Game -- --level 7 --speed 0.95 --lives 10
dotnet run --project src\Tempest.Game -- --level 7 --speed 2 --lives 10
dotnet run --project src\Tempest.Game -- --playback-file Temp\GameplayRecordings\level5.json --speed 0.5
dotnet run --project src\Tempest.Game -- --record-gameplay Temp\GameplayRecordings\level5-speed.json --level 5 --lives 10 --speed 0.9
```

The supported range is 0.25 through 4.0 inclusive. Omitting the option and
`--speed 1` both request the accepted normal 60-FPS host-loop target. Other
targets are `60 * multiplier`, rounded to the nearest integer FPS with exact
halves rounded away from zero. Each ordinary loop still runs one simulation
step and one draw; thus 0.5 requests 30 FPS and 2 requests 120 FPS. The
simulation remains per-tick and unchanged, so tick-driven movement, firing,
timers, enemies, effects, transitions and scoring all slow down or speed up
together in wall-clock time. Input is sampled at the new loop cadence and can
therefore be less frequent at slower settings. Rendering remains coupled to
that cadence. Up and Down Arrow adjust the same selected percentage by one
point without accumulating floating-point drift; holding either key repeats at
a controlled rate after a short initial delay. The far-left diagnostics show
the active `Lives: N` value immediately above `Speed: N%` and update from live
game state. When live gameplay or the visible adaptive Test Player is paused,
hold Right Arrow to advance repeated individual simulation ticks while keeping
pause active. Paused recorded-file playback uses the same held forward-step
behavior; its existing grouped-forward and reverse navigation remain unchanged.
Live manual play, the visible adaptive Test Player and recorded-file playback
share the speed control.

This is a **DEVELOPMENT / DIAGNOSTIC PROJECT FEATURE**, not Atari behavior or
a difficulty setting, and does not imply the accepted normal speed needs
retuning. It is a requested rate rather than a real-time guarantee: a host
that cannot sustain the target runs slower, with no catch-up simulation.
Audio samples retain normal playback rate and pitch; only event spacing
changes. Visible recording and playback use the selected interactive pacing,
but recordings still contain per-tick input only and never store `--speed`.
Headless playback rejects `--speed` and remains unthrottled. Neal manually
accepted the feature after testing live gameplay and existing recorded-gameplay
files at slower and faster speeds. He reported no problems; recordings play
correctly, and pause, forward/grouped stepping and reverse scrubbing retain
their simulation-boundary behavior at different selected speeds. Faster
recorded playback is especially useful for quickly inspecting several levels,
and the diagnostic is expected to help with harder future levels.

The accepted default remains 1.0. Neal subjectively thought approximately
0.95 might feel slightly closer to his arcade machine, but the difference is
minor and is not evidence to retune normal gameplay or establish arcade timing.

## Development-only live spinner/mouse sensitivity

Use `--spinner-sensitivity <multiplier>` to scale live horizontal mouse input
used as the game's spinner control:

```powershell
dotnet run --project src\Tempest.Game -- --level 1 --lives 10 --spinner-sensitivity 0.5
dotnet run --project src\Tempest.Game -- --record-gameplay Temp\GameplayRecordings\spinner-half.json --level 1 --lives 10 --spinner-sensitivity 0.5
dotnet run --project src\Tempest.Game -- --playback-file Temp\GameplayRecordings\spinner-half.json
```

The default is `1.0`, preserving current behavior; accepted values are finite
invariant-culture multipliers from `0.1` through `4.0`, inclusive. The physical
USB spinner is presented to the game as horizontal mouse movement, so the
multiplier affects its live `Raylib.GetMouseDelta().X` sample and also applies
to ordinary horizontal mouse movement. Vertical mouse movement is irrelevant.
Sensitivity changes magnitude only: clockwise/counter-clockwise semantics and
Level 8 endpoint behavior remain unchanged. Keyboard, controller, firing and
Super Zapper inputs are unaffected. No movement clamp, smoothing, dead zone or
filter is added.

The multiplier is applied before the same effective input reaches simulation
and live recording. Recordings therefore store the scaled per-tick horizontal
input without adding sensitivity metadata; visible and headless playback do not
rescale recorded input and reject this live-only option. Input diagnostic mode
also rejects it because that mode does not perform gameplay movement. It is
independent of `--speed`, and does not change Windows pointer settings or
device configuration.

This is a **DEVELOPMENT / DIAGNOSTIC / MANUAL-CALIBRATION PROJECT FEATURE**,
not Atari ROM behavior, an arcade difficulty setting, or automatic hardware
calibration. **MANUALLY ACCEPTED BY NEAL:** the feature works correctly, all
manual tests passed, clockwise/counter-clockwise behavior remains correct, and
no blocking gameplay regression was found. Neal manually tested approximately
`0.8` and found it improved control with his physical spinner. This is a
manually observed optional calibration alternative, not a universal,
arcade-verified, ROM-backed, accepted-default, or required hardware value; the
default remains `1.0`, and no further tuning is required for this milestone.

## Development-only recorded gameplay

Record a normal production game to an ignored, disposable path and replay it
later:

```powershell
dotnet run --project src\Tempest.Game -- --record-gameplay Temp\GameplayRecordings\level1.json
dotnet run --project src\Tempest.Game -- --playback-file Temp\GameplayRecordings\level1.json
dotnet run --project src\Tempest.Game -- --record-gameplay Temp\GameplayRecordings\level5.json --level 5 --lives 10
dotnet run --project src\Tempest.Game -- --playback-file Temp\GameplayRecordings\level5.json
dotnet run --project src\Tempest.Game -- --record-gameplay Temp\GameplayRecordings\level5-fast-rim.json --level 5 --lives 10 --rim-speed 2.5
```

The recording file stores its production starting level, effective lives,
rim-speed multiplier, random seed and one effective input/restart frame per
simulation tick. Playback restores those simulation values and uses the same
production initialization path as a normal or `--level N` start. Recording
options may follow the mode/path in any order; duplicate, malformed, unknown
or special-scenario options are rejected. Playback does not accept
`--level`, `--lives`, `--rim-speed` or special-scenario overrides. The
renderer-only `--game-over-density N` may be supplied to either mode and is not
stored in the recording.

New files use format version 2. Existing version-1 files remain readable as
Level 1, 3 lives and rim speed 1.0, with their recorded seed and inputs. Files
are saved only on normal window close and existing output files are never
overwritten. Bare filenames resolve under
`<development root>\UserData\GameplayRecordings\` for recording, visible
playback and headless playback. Explicit relative paths such as
`Temp\GameplayRecordings\level1.json` remain relative to the process working
directory, and absolute paths remain unchanged. Keep disposable development
recordings under ignored `Temp\`; existing files are not moved or rewritten.
The development root is the process working directory. A future packaged
standalone build can provide its own application data root beside its binaries.

### Shared deterministic playback session and visible controls (Phase 2 — manually accepted)

**PHASE 1 AUTOMATED ACCEPTANCE PASSED. VISIBLE RECORDED-PLAYBACK CONTROLS
PHASE 2: MANUALLY ACCEPTED.**

`GameplayPlaybackSession` is the reusable, Raylib-independent execution seam
for a validated recording. Boundary 0 is the restored startup state before
frame 0; each `StepForward` consumes one frame and calls the production
`TempestGame.RunOneStep` once, so consuming frame N produces boundary N+1.
`RunToBoundary(N)` uses those same steps and accepts only boundaries from 0
through the recording duration. Its immutable `GameplayStateSummary` reports
recording/startup metadata and a bounded set of current game values, including
stably ordered Flipper identity, movement and pivot diagnostics.

Visible `--playback-file` execution now uses the shared session for its
recording cursor, boundary, frame selection, playback gates, `RunOneStep` call
and completion state. The visible playback controller owns only pause state,
forward-step commands and one-time completion reporting; Raylib polling,
rendering, window/audio lifecycle and live-input handoff remain in `Program.cs`.
The compatible built-in `--gameplay-playback` Level 1 profile uses the same
session. The Level 4 built-in profile retains its terminal diagnostic startup,
which the production session does not model.

Neal manually accepted the initial visible playback and its navigation
refinement. Space toggles pause/resume on a press edge. While paused, each
Right Arrow tap advances exactly one ordinary recorded simulation tick; one
tick per tap is ideal. Holding Right repeats that same +1 operation on Raylib's
native keyboard-repeat events, and releasing it stops stepping. This is an
effective scrubbing workflow: move quickly through uninteresting portions,
release near an event, then inspect it one tick at a time. Neal accepts the
native repeat cadence as-is; its incidental resemblance to real-time playback
is not a speed requirement and must not be tuned toward real time.

Shift+Right advances five sequential ordinary simulation ticks, and each
native repeat event while Shift is held starts another five-tick group.
Groups stop at the recording duration without consuming a nonexistent frame.
Running playback still advances one ordinary recorded frame per loop
iteration, ignoring additional Right navigation. Debugger controls remain
outside `PlayerInput` and recording files. Each forward tick executes the
ordinary production simulation and audio behavior. Pausing keeps the window
responsive and redraws the same game state without advancing simulation,
cursor, tick-based presentation or simulation audio; existing voices may
finish naturally. The accepted uppercase `PAUSED  boundary / duration`
status reflects the current boundary.

Completion is reported once. If a paused step reaches the final boundary, that
state remains visible and paused; further Right input does nothing there.
Space resumes to the existing live-input path on the following outer
iteration, restoring ordinary controls such as Space for Super Zapper and
Left/Right movement. Recording v1/v2 schemas and gameplay behavior are
unchanged.

### Recorded-playback backward scrubbing — Phase 3B manually accepted

**REVERSE RECORDED-PLAYBACK SCRUBBING PHASE 3B: MANUALLY ACCEPTED.** Neal
tested the real 12,761-tick `levels1-7.json` recording and reports, "This is
perfect. It does everything I need it to do." He especially values holding
Shift for faster navigation. The accepted editing-style workflow is to hold
Left or Right to scrub, release near an event, tap an arrow for exact
one-tick inspection, and hold Shift with an arrow for repeated five-tick
groups; Space remains pause/resume. Native keyboard-repeat timing is unchanged.

While paused, Left tap/repeat reconstructs -1 boundary and Shift+Left
tap/repeat reconstructs -5 ticks, clamped at boundary zero. Right tap/repeat
continues +1 ordinary tick and Shift+Right tap/repeat continues +5 sequential
ordinary ticks. The accepted round trips are N -> Left -> N-1 -> Right -> N
and N -> Shift+Left -> N-5 -> Shift+Right -> N. At the final recorded
boundary, the paused debugger remains in control and can still rewind.

Backward navigation creates a fresh session from recorded startup, replays
ordinary recorded frames from boundary zero to the exact target, then replaces
the visible session. It does not reverse simulation operations. Reconstruction
uses silent audio, renders no intermediate ticks, and displays only the target
state in the existing Raylib window; the paused boundary/duration overlay
follows that state. Normal audio resumes for visible forward steps, including
after repeated reconstructions. Debugger controls remain outside `PlayerInput`
and do not alter recording contents. Recording v1/v2, metadata, frames,
strict validation, read-only playback and the Phase 3A
`--headless-playback`, `--boundary` and `--json` semantics are unchanged.

Neal confirms replay-from-start remains responsive while scrubbing the long
recording, so snapshots are not currently needed. No benchmark was run or is
claimed; snapshots remain deferred unless a demonstrated future need arises.
Phase 3B does not change the one-way live-input handoff: after resume into
unrecorded play, arrows return to movement and Space to Super Zapper, and live
gameplay cannot be rewound.

### Paused recorded-playback screenshots (manually accepted)

**PAUSED-PLAYBACK SCREENSHOT/PLAYBACK MILESTONE: MANUALLY ACCEPTED (2026-11-07).**
During visible file playback only, while paused, **Ctrl+Shift+S** requests one
Tempest-owned capture. Either left/right Control and left/right Shift are
accepted; S uses a press edge. Raylib-cs 8.1 `TakeScreenshot(string)` runs
after drawing the PAUSED boundary/duration overlay and before `EndDrawing`
presents the frame. Neal confirmed correct saves under repository-root
`UserData\Screenshots\`, capture only during paused visible file playback,
working pause/resume and forward/reverse stepping, and valid saved gameplay
images at the selected playback boundaries. This is accepted C# development
tooling, not ROM-backed behavior or new arcade fidelity evidence.

The installed Raylib-cs 8.1.0 package uses native Raylib 6.0. Its `rcore.c`
hardcodes F12 to write `screenshotNNN.png` in the process working directory.
Raylib-cs exposes no supported runtime switch to disable that behavior, so F12
remains native and is not a Tempest command. Neal's diagnostic established
that the prior physical screenshot attempt produced exactly one logical F12
event, no F11 event, no Tempest capture request, and native
`screenshot000.png`. The earlier F11/F9 key assumptions were therefore
discarded.

The Ctrl+Shift+S chord avoids relying on the function-key mapping. The project
has no conflicting S or Ctrl+Shift+S command; although Ctrl normally fires during live play,
the paused file-playback path does not read `PlayerInput`. No global keyboard
hooks or OS interception are used.

For one bounded chord/output check, add `--screenshot-key-diagnostic` to the
visible playback command. After the first S or F12 press edge, it samples
Control, Shift, S and F12 for 18 frames, reports once, compares native
`screenshotNNN.png` files with the diagnostic-start baseline (including
overwrites), and reports the request, Raylib-relative path, expected full
destination, project-file existence and length. It does not log unrelated keys
or run continuously. The no-flag default remains quiet. Run:

```powershell
dotnet run --project src\Tempest.Game -- --playback-file Temp\GameplayRecordings\levels1-7.json --screenshot-key-diagnostic
```

The screenshot destination is `<development root>\UserData\Screenshots\`,
where the current development root is the process working directory. When
launched from the repository root, this creates `UserData\Screenshots\`
beside `Temp\`, not beneath `bin\Debug\net9.0\`. The directories are created
only on the first accepted capture; a screenshot does not create
`UserData\GameplayRecordings\`. .NET uses the absolute path for directory
creation, unique-name reservation, and output verification. Raylib receives
only a forward-slash relative path such as
`UserData/Screenshots/playback-level-2-boundary-000988.png`; Raylib 6 mangles
an absolute Windows path by prefixing the process working directory. The
development root is deliberately distinct from `AppContext.BaseDirectory`,
which remains the application binary root. Packaging can later provide an
appropriate application data root for a standalone build. The root-level
`UserData/` rule in `.gitignore` excludes generated screenshots and user data.
Directories are created only when the relevant output is requested, and
current build output directories are already ignored by Git.

The pre-correction diagnostic proved Ctrl+Shift+S is detected (Control and
Shift observed, one S press edge), F12 was false, a project capture request was
created, and no generic native screenshot appeared. The screenshot then failed
because the absolute Windows destination passed to Raylib was mangled. The
corrected handoff now passes Raylib a relative path while .NET verifies the
full path. Neal's final manual acceptance confirms successful boundary-aware
PNGs under repository-root `UserData\Screenshots\` and valid saved images at
the selected boundaries. Collision-safe repeat suffixes remain covered by
automated tests. The project capture is active only for paused visible
file playback, remains outside `PlayerInput`, and does not move simulation,
cursor or RNG state. Running playback, live gameplay and headless playback do
not request captures. Capture failures report both paths without resuming or
advancing playback. No recording format or gameplay/playback semantics changed.

### Live screenshots

During live play, **F5** toggles pause and **F6** requests a Tempest-owned
screenshot. While paused, Right Arrow advances one ordinary simulation tick
using the normal manual input path or the adaptive Test Player policy and the
game remains paused. Right Arrow retains its ordinary movement behavior while
unpaused. F6 remains available while paused; repeated captures at the
unchanged simulation tick receive distinct
`live-level-<level>-tick-<tick>-NNN.png` names beneath the development root's
`UserData\Screenshots\` directory. Run the game from the repository root to
keep that directory beside `Temp\`. Raylib's native **F12** shortcut is
separate and writes `screenshotNNN.png` in the process working directory; it
is not the Tempest capture command.

The separate Blaster-hit enemy explosion remains deferred; Neal observes a
brief arcade explosion while the current C# enemy disappears immediately.

**RECORD / PLAYBACK VERSION 2: MANUALLY ACCEPTED.** Neal manually tested a
direct production Level 5 recording and separate playback. Playback restored
Level 5 and 10 lives and reproduced Blaster movement/firing, Super Zapper use,
any recorded deaths, and Level 5 enemy/Spike behavior. Progression to Level 6
was verified if reached in the recording, and live control resumed normally
when recorded input ended. Neal reported no problems. This accepts the C#
record/playback behavior; it is not additional evidence of arcade internals.
Version-1 files retain their established Level 1, 3-life, rim-speed-1.0
startup and are not rewritten.

### Headless recorded-playback diagnostics (Phase 3A — manually accepted)

**HEADLESS RECORDED-PLAYBACK RUNNER PHASE 3A: MANUALLY ACCEPTED.** Neal
tested the runner with real recordings under the ignored
`Temp\GameplayRecordings\` directory. A request for boundary 4820 of the
7,260-tick `testlevel5-3.json` recording reached exactly 4820, leaving 2,440
frames with `RequestedBoundaryReached`; running it to completion reached
7,260/7,260 with zero remaining frames and `RecordingCompleted`. Its final
state was Level 7 Complete, score 21,805 and 8 lives. Boundary 999,999 was
rejected with exit code 5 and the valid range `0 through 7260`.

The 797-tick `level1.json` recording completed at 797/797, ending in Level 2
Approach with score 1,725 and 20 lives. The 12,761-tick `levels1-7.json`
recording completed at 12,761/12,761, ending in Level 7 Complete with score
39,545 and 15 lives. Neal observed no perceptible delay in ordinary use; no
formal timing measurement or benchmark was made or is required.

`HeadlessGameplayPlaybackRunner` is the reusable in-process analysis API. It
loads a validated v1/v2 recording or accepts a validated `GameplayRecording`,
then delegates every recorded frame to the same `GameplayPlaybackSession`
used by visible playback. Boundary 0 is startup before frame 0; after D frames
the runner is at boundary D. Targets outside `0..DurationTicks` are rejected,
not clamped. Completion runs every recorded frame even through Game Over,
Level Complete, death or other non-Playing states. There is no live-input
handoff.

The development-only CLI runs before Raylib window, audio-device, input,
renderer or frame-pacing initialization. It uses `SilentAudioEvents`, performs
sequential simulation without real-time delays, and reads the recording
without changing it. It reports either concise text or an explicit,
camel-cased JSON diagnostic schema containing boundary/completion metadata,
selected immutable game-state values and stably ordered Flipper details.
Failures use nonzero exit codes: 2 invalid command, 3 recording load/validation,
4 simulation exception (full exception details), and 5 out-of-range boundary.

```powershell
dotnet run --project src\Tempest.Game -- --headless-playback <recording-file>
dotnet run --project src\Tempest.Game -- --headless-playback <recording-file> --boundary 4820 --json
```

For investigation, run separate deterministic commands for boundaries N-1,
N and N+1; compare the JSON `stateSummary` values around the first
suspected change and add a focused typed regression test when warranted.
In-process callers may use the optional boundary observer to collect immutable
summaries; there is no assertion language or first-divergence command.
VS Code Copilot can use fresh runs at N-1/N/N+1 to inspect the same recording
Neal scrubs visually, then add a focused typed regression test for confirmed
behavior. Recording v1/v2 compatibility, schemas and accepted Phase 2
controls (Space pause/resume, Right +1 and Shift+Right +5) are unchanged.
Playback remains read-only; generated recordings were not staged. Phase 3B
backward visual scrubbing is manually accepted, using deterministic
replay-from-start reconstruction; snapshots remain deferred because Neal
accepted its responsiveness on the real long recording. Paused-playback
screenshot capture and its corrected UserData output are manually accepted
as of 2026-11-07, including pause/resume and forward/reverse stepping. The
observed immediate disappearance of a Blaster-hit enemy, versus the arcade's brief
small explosion, remains a separate deferred visual-fidelity issue.

### Level 5 post-death invalid-direction fix (manually accepted)

Neal's failure trace identified an unhandled
`ArgumentOutOfRangeException("direction")` from `Flipper.BeginPivot()` into
`Level.CalculateDirectedLaneTransition()`. A production-realistic regression
reproduced it after a Tanker released cargo, a cargo Flipper caused death, and
unresolved cargo returned through a fresh Egg after re-entry. The reconstructed
Flipper had the default `Direction == 0`; Level 5's `$53` Spike-sensitive
policy could begin its below-rim pivot before assigning a direction.

Fresh Level 5 cargo now receives a valid reference-shortest direction when it
is reconstructed, and `BeginPivot()` rejects any invalid direction before
building a lane transition. The strict geometry guard remains in place; `$53`,
its Spike gate and timing are unchanged. Neal extensively tested Level 5,
repeated the former failure sequence without recurrence, verified death/re-entry,
ordinary gameplay and Level 5-to-6 progression, and observed no obvious Flipper,
Spike, Tanker or cargo regression. All other currently implemented production
levels were also manually tested without an unexpected exit or obvious
neighboring-level regression. Recording and playback were retested; a supplied
Level 5 playback completed after 7,260 simulation ticks, resumed live controls,
and later exited with `Exit reason: WindowShouldClose`, without an exception.
Neal accepted the correction. Manual testing does not claim to isolate every
automated cargo identity or direction edge case. This is a C# state-initialization
defect and fix, not new evidence of arcade behavior; the normal-exit diagnostic
and ordinary uncaught-exception visibility remain intact. See the paired
AI report for validation results.

## Development-only controller input diagnostic

From the repository root in PowerShell:

```powershell
dotnet run --project src\Tempest.Game -- --input-diagnostic |
    Tee-Object -FilePath "$env:TEMP\Tempest-controller-input.txt"
```

`--input-diagnostic` opens a standalone **DEVELOPMENT ONLY** Raylib window
at the game's size, cursor capture and 60 FPS target. It runs no simulation,
spends no charges and assigns no controller buttons. Launch it by itself;
gameplay options are not used in this mode (conflicting scenario flags are
still rejected). Normal launches and all existing controls are unchanged.

Only test button input: all keyboard input delivered to this diagnostic is
logged, so do not type private text. Click the diagnostic window and verify
`FOCUS focused=True`. The terminal/file holds the full log; the window shows
recent lines and a live frame counter.

1. First use the ordinary keyboard: tap Space, R and Enter; hold/release Ctrl.
2. Then test controller buttons in this order: P, Enter, Space, Ctrl, Alt,
   Shift, Z, X, C, V, 1, 5. Test the two unknown small red buttons afterward.
3. For each button, tap twice about a second apart; then hold for two seconds
   and release. Leave a three-second gap before the next button. Note the
   order and any button with no output. Do not move the spinner while testing.
4. Close with ordinary keyboard Escape or the window X. Send the captured
   log and the physical-button/order notes, including any focus loss and
   whether holding a button produced repeats or a sustained held key.

`STATE` records Raylib down/pressed/released/repeat flags; `KEY_QUEUE` records
queued key codes even when no sampled press edge survives; `CHAR_QUEUE`
records Unicode text (`U+0020` is Space). `MOUSE` records mouse-button flags.
Matching frame numbers show signals observed together. `HEARTBEAT` confirms
focus and held keys during quiet/held intervals. Escape is still Raylib's
default close key, so its press can close before a diagnostic event line.
This log is evidence of what Raylib exposes, not raw USB/Windows messages or
proof of the controller's input mechanism. Neal's physical test confirmed
ordinary key events. The standalone diagnostic retains its original
observations: V and Enter are logged, not used for production gameplay actions,
so both physical inputs remain inspectable. The two volcano Player 1/2 buttons
produced no observable Raylib event; further investigation is deferred.

## Level 2 square/canflip and direct development access

```powershell
dotnet run --project src/Tempest.Game -- --level2-test --lives 10
```

`--level2-test` is **DEVELOPMENT ONLY** direct access to the same closed
16-lane square, 12-unit Flipper-only configuration used by natural progression.
B2 enables the validated below-rim canflip behavior using B1's square endpoint
hinges. Flippers choose direction after their first climb update, retain it
across below-rim pivots and pauses. At the first rim pursuit turn they choose a
direction from the then-current Blaster lane and keep it even if the Blaster
crosses behind and the opposite route becomes shorter; Neal's arcade observation
now confirms this closed-rim behavior on the currently implemented Levels 1-5.
This does not establish an identical rule at every later difficulty level.
On future open/unconnected tubes, physical endpoints can legitimately require
reversal. Neal recalls Level 8 as the first open normal-progression board and
V-shaped; that recollection predates the accepted ROM-derived Level 8
implementation documented below. The observation verifies persistence, not
the hidden selection tick. Climb/pivot increments of
2/8 and lane/rim pauses of 21/24 are **REFERENCE VERIFIED**, not arcade-measured
tuning. The recreation
preserves two-lane shot acceptance during pivots and completed-pivot player
safety; Incitti's destination-only shot ownership is not silently imported.
Normal Level 1 progresses automatically to this Level 2 after successful
travel. Natural Level 2 now progresses to Level 3 after its successful exit;
`--level2-test` itself remains terminal and replayable with R and does not
enable campaign progression. Natural Level 3 now progresses through the
accepted Level 4 configuration after its successful exit. Level 4 is
followed by production Level 5 after a successful Avoid Spikes exit, then
production Level 6 after another successful Avoid Spikes exit. Level 6 is
terminal for this milestone; R starts a fresh natural campaign at Level 1.

Score and current lives carry unchanged into each natural level, including
Levels 5 and 6. The Super Zapper is restored to two charges on fresh-level setup.
There is no level-completion bonus, bonus
life, source `startbonus`, Begin/Ready entry animation, entry-position shift
or audio. These are incomplete presentation/economy features, not claims of
arcade-equivalent behavior. Level 1 remains the default with no flags.
`--level2-test` is mutually exclusive with the Spiker, Tanker, Fuseball and
Pulsar scenarios; it may be combined with `--lives` or the orthogonal
`--enemy-bullets-test` option. Those other development scenarios remain
terminal and replay their selected scenario.

### Production Level 2 four-Flipper maximum

```powershell
dotnet run --project src\Tempest.Game -- --lives 10 --spinner-sensitivity 1
dotnet run --project src\Tempest.Game -- --level 2 --lives 10 --spinner-sensitivity 1
dotnet run --project src\Tempest.Game -- --record-gameplay Temp\GameplayRecordings\level2-four-flipper-production.json --level 2 --lives 10 --spinner-sensitivity 1
dotnet run --project src\Tempest.Game -- --playback-file Temp\GameplayRecordings\level2-four-flipper-production.json
```

**ROM-LISTING-BACKED / REV-2-BINARY-CONFIRMED:** Production Level 2 retains its
original 12 Flippers and permits at most four concurrently active. This
maximum is four across Easy, Medium, and Hard. It applies to natural Level
1-to-2 progression, generic `--level 2`, death/re-entry, and production
recording/playback startup. The old `--level2-four-flipper-cap-test`
comparison option has been removed because its accepted behavior is now
ordinary production behavior.

**PROJECT TRANSLATION:** The existing active Flipper collection controls
hatch eligibility. At four active Flippers, an otherwise-ready Egg remains
unresolved in `ReadyToHatch` until a slot opens. It is not discarded, scored,
returned to reserve, or rerolled; blocked waiting consumes no hatch
randomness. The ROM-backed value does not establish that the ROM uses this
same C# waiting-Egg representation or timing.

The canonical Level 2 supply and schedule remain unchanged: four starting
Eggs, eight reserve originals, 50-active-tick reserve release, maximum Egg
queue four, maximum approaching/ready Eggs two, existing approach cadence,
and deterministic spawn lanes. Canflip, movement, firing, two-shot capacity,
77-tick C# holdoff, visible enemy bullets, collision, 2.5 rim-speed
calibration, rim pursuit, scoring, lives, Super Zapper, death/re-entry, and
recording schema remain unchanged. No cap metadata or recording version
change was added. The separate ROM `max_enm` gate is not implemented; its
table value six uses an inclusive comparison and does not independently
constrain Flipper-only Level 2. Production Level 1 remains accepted and
unchanged; Levels 3-8 do not inherit this policy.

Neal's manual A/B comparison of normal production Level 2 against the
four-Flipper diagnostic **passed strongly**: fewer Flippers, below-rim pivots,
converging threats and grouped rim arrivals; more useful breathing room;
continued dangerous rim pursuit and normal visible enemy bullets; and the full
12-enemy wave entering as capacity opened without feeling artificially sparse.
The promoted normal-production Level 2 also passed manual gameplay acceptance
and feels much closer to the original arcade. Canflip remains accepted, and
existing recording files play back without error. Production Level 2 is
**MANUALLY ARCADE-FIDELITY ACCEPTED**.

The tiny deep-end mark observed while the cap holds a ready Egg is an
**EXPECTED/HARMLESS PROJECT PRESENTATION**: it is the real unresolved Egg at
height zero, not an enemy or collision defect. Do not hide, move, or remove it.
If visible cap-blocked Eggs become a recurring presentation across future
production levels, revisit that concern separately (**DEFERRED**). Neal has a
**VAGUE ARCADE RECOLLECTION / UNVERIFIED** that he may have seen something
similar. A waiting object could be consistent with the arcade, but if so might
be rare in ordinary play because destroying active enemies opens capacity
before an Egg remains visibly blocked for long. This is not arcade
verification, nor evidence that the C# red mark or waiting-object model
matches the original.

Production Level 1 remains unchanged, and Levels 3-8 remain unchanged. Any
later-level concurrency work requires separate investigation and manual
acceptance. The global ROM `max_enm` gate remains unimplemented.

Neal completed B2 manual validation on 2026-10-31. He found the broad below-rim
lane changes consistent with Atari Level 2: straight-side and corner flips
looked mechanically sensible, with no snapping or wrong-lane landing. Active
turns did not visibly retarget halfway through; later transitions may respond
to the then-current Blaster position. Below-rim visual crossing was not lethal,
rim pursuit and completed-pivot behavior remained normal, and no crash occurred
or B1 renderer-crash recurrence was observed. These qualitative observations
are **ARCADE VERIFIED** where applicable, not measurements of exact tuning,
geometry math, shot bands or internal state.

Neal subsequently completed end-to-end manual validation of the natural
Level 1-to-2 transition. He confirmed automatic square Level 2 entry without a
Level Complete/R pause, updated identity and immediate square rendering,
unchanged score and remaining lives, four visible Eggs, the 12-unit wave, two
usable Super Zapper charges, normal validated canflip behavior, and no
observed regression. In his run, 10 starting lives became 8 after two Level 1
deaths and Level 2 began with 8; this is an example, not a fixed life rule.
These broad observable results are **ARCADE VERIFIED** within that manual
comparison; exact transition ticks and implementation internals are not.

Atari has a brief between-level approach through space with an interactive
distant Blaster before combat engagement. The C# approach translates only the
incoming tube/player projection, freezes the incoming wave, and permits
spinner, left-stick and keyboard rim movement while suppressing fire and
Super Zapper. Neal manually accepted the combined perspective/starfield
presentation: tiny point stars begin during late exit, continue across the
handoff, diminish before arrival, and surround the distant tube and its
spinner-movable Blaster. `SUPERZAPPER RECHARGE` appears lower-center while the
normal top HUD remains visible. Atari frames establish the point-star
presentation and message; Neal observes blue stars on exits 1-4 and a
white/red/green/blue mixture from exit 5 onward.

The accepted **PROJECT DECISIONS** are 288 deterministic stars, a centralized
1.6x clamped RGB gain, a 960-unit initial depth offset, a 96-unit approach-only
vertical bias, and a 181-update smoothstep approach. The first visible star
occurs on ExitZoom update 65; 59 remaining exit intervals plus 181 approach
updates give approximately four seconds at the normal 60-FPS cadence.
The frame-paced runtime does not catch up after slow frames. Stars are gone
at approach tick 154; bias and depth offset reach exactly zero at arrival.
These constants/distribution/interpolation choices are not measured Atari
values. The goal is Neal-accepted arcade fidelity with reasonable compromises,
not frame-perfect equivalence; do not keep tuning this accepted presentation.
Exiting Level 4 into Level 5 remains blue because star color is keyed to the
exited level.
Audio playback uses the accepted sound-effects system; fidelity tuning and
score-threshold bonus-life audio remain deferred.

## Level 3 plus-board geometry diagnostic

```powershell
dotnet run --project src/Tempest.Game -- --level3-geometry-test --lives 10
```

`--level3-geometry-test` is **DEVELOPMENT ONLY**. It exposes the single
source-derived, closed 16-lane Level 3 plus-board configuration for rendering,
rim movement, Eggs, shots, Flipper canflip pivots, Super Zapper flash and
projection checks. Its controlled Flipper-only setup uses the project's
deterministic Egg schedule; it is not a production Level 3 mixed wave and does
not claim the eventual Level 3 composition or Egg schedule. Tanker-cargo
geometry is covered by headless tests only in this checkpoint; it is not
graphically included in this diagnostic.

The diagnostic is terminal and R replays it; Game Over restart stays on the
same board. It conflicts with other scenario-selection flags and composes
with `--lives` and the existing optional `--enemy-bullets-test`. Normal play
progresses through Level 1 to terminal Level 7. Production
Tanker mixed-wave access is provided separately below; the diagnostic remains
Flipper-only. Level 1/2 wave policy and
progression remain unchanged, but C1.5 changed directed enemy pivot
geometry/timing. Neal manually validated and passed the inward-pivot,
directed-sweep and geometry behavior for Level 1, Level 2, the Level 3
diagnostic, Pulsars and Tanker cargo. See
`TEMPEST-BEHAVIOR-SPEC.md` for the precise **ARCADE VERIFIED** observations;
automated geometry and source-derived values do not extend that evidence.

## Direct Level 3 mixed-wave access

```powershell
dotnet run --project src/Tempest.Game -- --level3-test --lives 10
```

`--level3-test` is **DEVELOPMENT ONLY** direct graphical access to the existing
`LevelConfiguration.Level3Mixed` model. It displays Level 3, uses the production
randomized mixed Flipper/Tanker wave and remains terminal when launched
directly. Natural campaign progression now enters this same model from Level
2; direct access remains isolated and does not enable progression. The window
title and HUD label direct access as a Level 3 mixed-wave test. The HUD uses
the Level 3 identity ledger's unresolved
original and cargo counts and includes Eggs, Flippers and Tankers in its active
count.

Production Tanker bullets use the existing renderer path and are visible
without `--enemy-bullets-test`. This direct diagnostic does not enable the
natural-campaign Flipper firing phase. On
successful completion, R replays a fresh Level 3 mixed wave while retaining
score and lives. Game Over restart follows the existing full new-game behavior.
Neal manually accepted the visible graphical behavior across multiple runs,
including production Tanker bullets, both Tanker cargo release paths,
Super Zapper behavior, death/re-entry, and completion/replay. No crashes or
other observed problems were reported; the overall rating was **5/5 —
"Impressive."** This accepts the visible C# behavior, not unknown Atari
internals. Existing **REFERENCE VERIFIED** and **PROJECT DECISIONS** evidence
classifications are unchanged.

## Isolated Level 4 production candidate

```powershell
dotnet run --project src/Tempest.Game -- --level4-test --lives 10
```

`--level4-test` is **DEVELOPMENT ONLY** direct access to Level 4; it does not
enable or replace natural campaign progression. Natural Level 3 -> Level 4
and the diagnostic use the same accepted production configuration and
gameplay. The configuration uses the source-derived closed 16-lane binoculars
board, 17 original enemy obligations, four initial Eggs, and 16 persistent
height-60 Spikes. Its randomized eligible originals are Flippers, Tankers, and
Spikers; Tankers carry two Flippers. Fuseballs and Pulsars are excluded. Level 4 uses
the spike-avoid exit; a successful natural exit installs Level 5, while the
direct diagnostic remains terminal and replays Level 4 on R.
A prominent **Avoid Spikes** warning remains through the configured avoidance
interval and controllable pretravel delay, then hides when exit travel begins.
Exit policy is configured independently of Spike presence. Levels 1-3 have no
Spikes in the verified current natural progression; Level 4 is its first
normal Spike level, and many later levels also contain Spikes. Incitti's Levels
4-7 use the spike-avoid policy, and the Level 4 configuration opts into it.
Later Spike-bearing levels may use a standard exit without this warning. Neal
recalls recycled Levels 17 and 18 without Spikes, so Spike presence must remain
explicit per level rather than inferred from a permanent
`displayedLevel >= 4` rule. Neal recalls Level 8 as an open, V-shaped board;
the later ROM-derived Level 8 implementation and its accepted open-rim
behavior are documented below. Other later levels remain unimplemented.

Neal manually accepted the natural Level 1 -> Level 2 -> Level 3 -> Level 4
campaign, late-wave Spiker behavior, and overall Level 4 feel. Level 4 -> 5
and Level 5 have completed manual acceptance. Neal also played Level 6 multiple
times and accepted it with no gameplay issues observed. Later focused
exit validation split: post-death Spike shooting passed, but sustained firing
could erase a long Spike before contact and exit safely. That long-Spike result
failed manual acceptance. Neal has since passed manual revalidation: during
continuous fire the Blaster continues down-tube travel, reaches the remaining
long Spike, and is destroyed; a short Spike can still be cleared before
contact. This observable result is **ARCADE VERIFIED**. The C# four-update
exit cooldown and swept contact ordering remain **PROJECT DECISIONS**, not
claims about Atari internals. These observations do not establish general
arcade fidelity or Atari's hidden identity accounting. The direct diagnostic
remains development-only.
Source findings are **REFERENCE VERIFIED**; C# implementation choices remain
project decisions.

Incitti calls the Spiker a Spinner. On retreat it leaves the persistent Spike,
removes the unresolved enemy from `enemiesleft`, and returns one unit to
`eggsleft`; it does not score a kill. Each later Egg hatch runs the general
picker again. That picker excludes Spikers when
`enemiesleft + egg_list.Count() < 4` or more than three Spikers are active.
Equality at four still permits Spikers. The listed Egg count includes
approaching/hatching Eggs; unreleased `eggsleft` reserve does not participate.
Active Tanker cargo count as enemies after materialization, while bullets and
Spikes do not; a zapped enemy remains counted until its delayed removal.
The C# ledger therefore preserves the original ID and unresolved status on
retreat, clears the runtime type selection, then applies the same general
picker when that ID hatches again. This is a project representation of the
reference lifecycle, not a claim about Atari's hidden identity mechanism.

During the configured Avoid Spikes interval and pretravel delay, rim movement
remains available but new firing is disabled. Firing becomes available on the
first update after down-tube exit travel begins. Shots already in flight when
Avoid Spikes starts are retained and continue moving, including through
reverse/retry; firing is also suppressed during the life-loss interval. This
visible firing boundary follows Neal's direct arcade observation, which
differs from Incitti's general firing eligibility in these states. A shot in
a Spike's lane and below its tip shortens it by 10 and scores 1; zero-or-less
removes the Spike. Exit shots use a Spike-only collision path, so they cannot
resolve enemy identities or run enemy simulation. Neal's visible Atari
observation is that endless final-Spiker recycling is wrong; the hidden
mechanism that prevents it is not arcade-verified. Neal's post-death manual
check confirmed that Spike shooting resumes after reconstruction and shortened
height persists. The first long-Spike manual check found that sustained firing
could erase an initially long Spike and exit safely, which failed arcade
acceptance. Close-range shot-slot recycling was the initial hypothesis; C#
tracing found the 10-shot cap was not the bottleneck because shots recycled
before it mattered. The effective three-update cooldown allowed 10-point Spike
damage every three updates, slightly faster than 3/3.2-unit exit travel. Exit
firing now has a four-update cooldown, and player contact is swept against the
pre-shot Spike tip before shot processing. Thus same-update damage cannot
retroactively rescue the Blaster; a short Spike can still be cleared before
contact. These are implementation decisions, not claims about Atari's hidden
ordering. Neal's final manual revalidation confirmed the remaining long Spike
is lethal during continuous fire and post-death shooting preserves shortened
height.

Production Tanker bullets remain enabled, and source-backed Spiker retreat
bullets are supported in this candidate. Ordinary and cargo Flippers remain
silent in production, including Level 4; this preserves the accepted Level 1-3
policy rather than introducing a Level-4-only Flipper bullet unlock. Incitti
allows ordinary Flipper bullets from earlier levels, so this is a documented
**PROJECT DECISION** and known source discrepancy, not an arcade-fidelity
claim. `--enemy-bullets-test` remains an orthogonal development option.

## Spiker development wave

Normal startup still runs the validated Flipper-only Level 1. To explicitly run
the development scenario on the same tube:

```powershell
dotnet run --project src/Tempest.Game -- --spiker-test
```

This is not arcade Level 1 progression. It retains the ten-enemy supply, starts
height-60 green spikes on every lane, and enables Spikers alongside Flippers.
Spikers use an assigned development speed of 3; hatch/retreat decisions vary
between runs. Green spirals build persistent green spikes with white tips.
Spikers award 50 points; spike hits award 1 point and shorten the spike by 10.
The final hatch selections exclude Spikers when active enemies plus Eggs fall
below four, following the source's end-of-wave restriction.

In this separate Spiker diagnostic, after the wave resolves movement and
firing remain enabled during a 151-update avoidance interval, the 21-update
exit delay, and zoom. Avoid or shoot remaining spikes. Hitting one during
travel costs one life and reverses the zoom before an exit retry; spikes
persist. R replays after completion and restarts after Game Over. Omit the flag
to return to normal Level 1. No other enemy types, next level, bonus, or audio
are implemented.

## Flipper bullet development

Flipper-fired enemy bullets are disabled in normal Level 1. To test them:

```powershell
dotnet run --project src/Tempest.Game -- --enemy-bullets-test
dotnet run --project src/Tempest.Game -- --enemy-bullets-test --lives 10
dotnet run --project src/Tempest.Game -- --spiker-test --enemy-bullets-test --lives 10
```

The flag is independent of `--spiker-test`; Spiker test runs do not fire Flipper
bullets unless both flags are supplied. Enabled Flippers receive 1-3 rounds,
fire while climbing or after pause transitions, and send bullets outward toward
the rim. Shoot bullets for 25 points or move off their lane near the rim.

## Tanker development wave

Tankers are not included in normal Level 1. To run the controlled single-Tanker
wave with an extended life count:

```powershell
dotnet run --project src/Tempest.Game -- --tanker-test --lives 10
```

The scenario starts one Tanker carrying two Flippers; other original wave slots
remain Flippers. The Tanker climbs on one lane and releases two live Flippers on
opposite adjacent lanes near the rim. Each child follows the project-selected
outward lane route away from the Tanker's former lane, while its spatial pivot
swings inward into the web. It keeps its direction through below-rim
pivot/pause cycles without tracking the Blaster; rim pursuit then latches its
direction separately from that cargo route. Neal verified the cargo survival
and no-mid-tube-pursuit behavior;
Neal has since manually confirmed the inward arc, stable below-rim direction,
correct rim behavior and preserved outward lane route. The exact intermediate
arcade lane sequence and timing remain unknown.
Shoot the Tanker for 200 points, or let it release naturally for no Tanker
score. Children remain independently shootable. Tankers and Flippers fire no
bullets unless `--enemy-bullets-test` is combined with this scenario; Tankers
are silent with `--tanker-test` alone.
`--tanker-test` cannot be combined with `--spiker-test`.

Historical cargo-direction checkpoint validation: 56 focused Tanker/cargo
tests, 29 Super Zapper tests, 28 Flipper tests, and 321 full-suite tests passed.
Those counts and the checkpoint-era pending status are historical; later
manual results and current validation are recorded in the behavior
specification and milestone reports.

## Fuseball development wave

```powershell
dotnet run --project src\Tempest.Game -- --fuseball-test --lives 10
```

This development-only wave hatches all ten ordinary enemy units directly as
Fuseballs on the existing tube. It keeps the established Egg release schedule
and uses Incitti's unscaled 3.3 climb speed; it is not arcade level composition.
The flag is mutually exclusive with `--spiker-test` and `--tanker-test`.
`--enemy-bullets-test` adds no firing to this Fuseball-only wave.

Compare lateral boundary travel, climb/descent phases, five-color vector
animation, and the 250–1250 height-based score labels. Shots hit only inside
`1 < w < 7` and strictly within 16 depth units below a Fuseball. Only lateral
travel at the rim is lethal. Source `cnt > 8` means lateral steps are actually
nine updates apart (the earlier analysis called this eight); vertical duration
is rerolled each update. Surviving units return as fresh Eggs after life loss.
Normal Level 1 remains unchanged. This scenario does not add Tanker cargo,
audio or progression.

## Pulsar runtime calibration diagnostics

These DEVELOPMENT-ONLY options apply to direct production starts at Levels
17-99 and to development Level 200:

- `--pulsar-cycle-ms <value>` overrides the effective global Pulsar cycle.
- `--pulsar-hazard-ms <value>` overrides the destructive interval.
- `--pulsar-audio-rate <value>` changes post-preparation playback rate only.
- `--modulation <1..120>` changes the ROM-derived Pulsar eight-step volume
  program's complete repetition frequency; the default is approximately
  30.76 Hz and the register sequence remains unchanged.
- `--sound-duration <100..2000>` limits the audible duration of one safe-phase
  Pulsar sound event in milliseconds. Omission preserves the existing
  level-dependent safe-phase lifecycle.

Cycle and hazard are independently quantized to deterministic fixed updates.
The hazard must remain shorter than the effective cycle. A supplied override
remains active through natural progression in the same live session. Normal
production defaults are used when no option is supplied. Playback restores
effective recording metadata and rejects the cycle, hazard, and playback-rate
overrides. `--modulation` and `--sound-duration` are audio-only listening
overrides and may be supplied for interactive playback without changing
recording identity. A requested sound duration does not override entry into the
destructive phase or other lifecycle cancellation; the effective limit is the
shorter of the requested duration and the remaining valid safe interval. The
sound does not restart during that safe phase. Pause and resume retain the
remaining finite-buffer playback time.

```powershell
dotnet run --project src\Tempest.Game -- --start-level 17 --lives 20 --pulsar-cycle-ms 1500
dotnet run --project src\Tempest.Game -- --start-level 17 --lives 20 --pulsar-hazard-ms 400
dotnet run --project src\Tempest.Game -- --start-level 33 --lives 20 --pulsar-cycle-ms 1500 --pulsar-hazard-ms 266.667 --pulsar-audio-rate 1.2
dotnet run --project src\Tempest.Game -- --start-level 17 --lives 20 --modulation 60
dotnet run --project src\Tempest.Game -- --start-level 17 --lives 20 --modulation 50 --sound-duration 350
dotnet run --project src\Tempest.Game -- --start-level 200 --lives 20 --pulsar-cycle-ms 2000 --pulsar-hazard-ms 266.667 --pulsar-audio-rate 1
```

These values are diagnostic examples, not arcade timing targets.

## Pulsar development wave

```powershell
dotnet run --project src/Tempest.Game -- --pulsar-test --lives 10
```

This isolated wave hatches all ten ordinary Egg units directly as Pulsars on
the existing closed tube. Pulsars use the source's 51-update decision check,
18-tick lane pause, 14-tick rim pause, and shared 181-update pulse clock.
Pulse hazards are lane-wide; shots must pass the strict 0-to-16 height band
and award 200 points. The clock and enemies freeze during the existing
60-update player-death interval. `--pulsar-test` is mutually exclusive with
the Spiker, Tanker and Fuseball scenarios; `--lives` composes, and
`--enemy-bullets-test` does not arm Pulsars.

Compare the glyph, lane flashing, movement, collision and re-entry with Atari
Tempest manually. This is not normal Level 17 composition and does not add
Tanker cargo, audio, open-tube rendering or progression.

## Source-derived hurry-up in the direct development waves

`--fuseball-test` and `--pulsar-test` now use Incitti's latched `rimit` rule.
At the end of an active simulation tick, after Egg approach/hatching, enemy
updates and player-collision checks, hurry-up activates only when reserve Eggs
and active Eggs are exhausted and an active enemy remains below depth 400.
The last hatchling receives its ordinary update on that trigger tick; enemy
updates begin using the latch on the next tick.

At a lateral-boundary decision, hurried Fuseballs climb even if the ordinary
random result selected descent. Climbing applies the existing 3.3 term twice
(6.6 per climbing update), clamped at the rim. Existing descent and nine-update
lateral cadence are unchanged. Hurried Pulsars choose the top-end lane-flip
branch instead of descent, keeping one-unit movement, existing pauses, lane
transfer and the shared pulse timing/rendering.

The latch survives the full player-death freeze and fresh-Egg reconstruction;
R after Game Over or Level Complete clears it on restart/replay. It adds no
score, kills or accounting changes. Below-rim survivors retain this Hurry-Up
behavior; after Egg sources are exhausted, the separate all-rim completion
path takes precedence when every active enemy reaches the rim.
Normal Level 1, Spiker and Tanker scenarios do not enable hurry-up.

This is source-derived behavior in artificial development compositions.
Neal later manually tested both scenarios: observed Fuseball late-wave
acceleration matched his Atari expectation, while the exact Pulsar redirect,
trigger ticks and latch timing remain reference/project decisions rather than
arcade-verified details. See the behavior specification for the evidence
boundary.

## Player-death enemy retraction

**ARCADE VERIFIED:** Neal observed active enemies retracting backward/down the
tube when the Blaster is destroyed. They are inactive during that presentation,
and existing Spikes remain fixed on the web. The full retraction takes no more
than approximately two seconds; this is a qualitative upper bound, not an
exact measurement or frame count.

The C# presentation keeps the existing 60-update death/re-entry lifecycle.
At the fixed 60 Hz simulation rate, a linear render-only depth offset spans one
tube depth during those updates. This deterministic one-second tuning is a
**PROJECT DECISION**, not an arcade-exact curve or duration. Enemy gameplay
positions, lanes, identities, accounting and score remain frozen/unchanged;
Flippers, Tankers, Spikers, Fuseballs and Pulsars share the offset. Spikes,
Eggs, projectiles and hazards keep their existing separate presentation and
lifecycle policies.

Incitti provides a **REFERENCE VERIFIED** shared projection/depth-shift clue,
not a dedicated enemy-specific retreat routine. Neal manually accepted the
visible C# retraction on Levels 1-3 and the Spiker/Spike and Game Over/restart
scenarios. The separate Atari Blaster-location death animation remains deferred
until arcade footage establishes its geometry and timing.

## Super Zapper

The source-derived Super Zapper works in normal Level 1, natural Levels 2
through 7, and every existing development wave. Space or the right mouse button
activates it on a press edge. Each fresh Level setup provides two charges; ordinary life
loss preserves the remaining charge. Natural Level 1-to-2 progression restores
two charges and clears flash state through fresh-wave initialization; Level
2-to-3, 3-to-4, 4-to-5, 5-to-6, and 6-to-7 use the same boundary. Normal Game Over and
terminal Level 7 R start a new campaign. Fresh Level 3 and Level 4 charge states are project
decisions, not a new manual arcade observation. Development replay keeps its
established fresh-charge behavior. The first use assigns
delays 4, 6, 8, ... to accepted enemies in source insertion order. The second
use selects one eligible enemy using Incitti's literal lane-distance, height
and type comparisons, then assigns delay 4.

Eligible enemies keep moving during their countdown. A player shot, Spiker
retreat, or Tanker natural release can resolve a pending target first. Zap
expiry awards the normal enemy-specific score once; EnemyBullets and spikes are
unaffected. Fuseball expiry uses its current height for both score and popup.

In `--tanker-test`, carrier zap expiry awards 200 and materializes two distinct
unresolved cargo IDs as adjacent Flippers with eight-update zap timers. Their
mandatory initial pivot follows the project-selected outward lane route away
from the Tanker's former lane, but the spatial arc is inward into the web. Their
direction stays fixed below the rim, then resumes player pursuit at the rim.
Their timers begin on the next simulation tick.
Neal manually confirmed that their visible pivots swing inward through the
web while their established outward lane route remains correct.
Cargo remains unresolved until a normal outcome or timer expiry; life loss
reconstructs each unresolved ID as a fresh Egg and discards its pending timer.
Completion remains blocked until all original slots and materialized cargo
resolve.

**MANUAL ACCEPTANCE: PASS.** Neal manually tested the corrected Super Zapper
visual presentation and reports that it is very good. The ROM-backed active
color sequence is `0,1,2,3,4,5,6,1` on unoccupied longitudinal rails, selected
from the free-running global `timectr & 7` phase rather than an activation-
relative phase. Pulsar lane handling takes precedence; occupied Blaster
boundaries remain yellow; near/far rim connections retain normal coloring;
players and enemies retain their ordinary colors; and normal rail colors
return when the presentation ends. Both successful uses share the same rule.

The C# mappings (white, yellow, green, red, cyan, magenta, blue) are PROJECT
TRANSLATIONS to existing colors, not proven Atari RGB values. The available
ROM listing omits the packed palette bytes, so exact Atari RGB output remains
UNKNOWN. The existing 60-display-step envelope and Super Zapper gameplay
semantics are unchanged; no charge counter or icons are drawn.

Historical Super Zapper checkpoint validation: 29 focused tests and 318 full
suite tests passed; the build had no warnings or errors. Neal later manually
validated Super Zapper use in all five existing scenarios. Exact selection
comparisons, timer values, accounting and timing remain source/project details,
not arcade-verified. Audio, charge HUD, new enemy types, Level 3 and broader
campaign progression remain out of scope.

## Tanker-cargo direction correction

The Tanker-cargo correction preserves normal Flippers and Super Zapper
semantics. Manual validation confirmed that cargo no longer tracks the Blaster
below the rim, then exposed a separate shot-collision problem: the source-
derived inward lane route put both children on the Tanker's lane and allowed a
second in-flight shot to destroy them. Cargo keeps the project-selected
outward lane route and fixed below-rim direction; this route is independent of
the spatial pivot side, which now swings inward into the web. Neal confirmed
both released Flippers should survive and appear in distinct non-Tanker lanes.
Neal has since manually validated the corrected inward arc, the distinct
non-Tanker lanes and the preserved outward lane route. The exact arcade
intermediate lane sequence and timing remain unknown. See
`AI-Logs/Reports/2026-10-30-tanker-cargo-direction-correction-report.md`.

## All-rim completion

**ARCADE VERIFIED:** Neal observed that, after reserve and incoming Eggs are
exhausted, the Blaster may exit when every remaining enemy reaches the rim;
those enemies disappear without needing individual kills. The recreation keeps
kill-scored destruction separate from non-kill rim clears. A rim clear awards
no score, creates no Fuseball kill popup, and does not increment
`EnemiesDestroyed`; the remaining-enemy HUD uses the combined unresolved count.

The implementation checks post-update enemy heights against `Level.Depth`
(400) after player/enemy, bullet and spike collisions. This exact threshold,
state-agnostic enemy list, update ordering and pending-zap handling are
**REFERENCE VERIFIED / PROJECT DECISION**, not arcade-verified details.
Flippers, Tankers, Spikers, Fuseballs and Pulsars qualify; bullets and Spike
hazards do not. A below-rim Fuseball or Pulsar keeps the existing Hurry-Up
behavior. Tanker latent or queued cargo blocks completion until represented;
each live cargo identity is resolved separately. Spiker exit keeps persistent
Spike hazards, and reverse/retry does not resurrect rim-cleared enemies.

For manual validation, run:

```powershell
dotnet run --project src/Tempest.Game -- --level4-test --lives 10
dotnet run --project src\Tempest.Game -- --lives 10
dotnet run --project src\Tempest.Game -- --fuseball-test --lives 10
dotnet run --project src\Tempest.Game -- --pulsar-test --lives 10
dotnet run --project src\Tempest.Game -- --tanker-test --lives 10
dotnet run --project src\Tempest.Game -- --spiker-test --lives 10
```

Let all incoming Eggs clear and observe whether rim enemies disappear without
kill score; verify a below-rim survivor delays exit, Hurry-Up yields to later
rim completion, Tanker cargo below the rim blocks, pending Super Zapper targets
do not score after rim clear, and Spike hazards remain during the Spiker exit.
Same-tick player-collision precedence and exact arcade timing still need
hands-on comparison.

Neal manually accepted the combined Spike lifecycle correction: post-death
shooting preserves shortened height, continuous fire cannot safely erase a
long Spike before contact, and a short Spike can be destroyed before contact.
Automated coverage also protects retry persistence and final-life Game Over.

## Reference mapping
- `tempest.bmx` -> gameplay and state behavior
- `transformfunctions.bmx` -> `Rendering/Projection.cs`
- `vectorfont.bmx` -> `Rendering/VectorFont.cs`
- levelset files -> `Levels/LevelLoader.cs` / data files later

The repository-specific Copilot guidance is in `.github/copilot-instructions.md`.

## Production Levels 5 and 6

Natural Level 4 completion now commits to Level 5 only after a successful
Avoid Spikes exit. Level 5 uses the Original Arcade cross from
`Reference/incitti/levelsets/levelset1.txt` (the unrelated custom `levelset5.txt`
is not this campaign's board): progression/display/board/palette identity
4/5/4/0, closed 16-lane geometry, center Y 415, offset -90, 20 original
obligations, four initial Eggs, 16 reserve, and 16 starting height-60 Spikes.
It reuses the accepted Flipper/Tanker/Spiker composition, ledger, Spike exit,
Super Zapper, audio, and approach systems; Pulsars and Fuseballs remain
disabled. The Level 4 -> 5 transition uses blue stars because the rule follows
the exited level. Its 151-update Avoid Spikes wait is preserved.

Level 5 now progresses naturally to Level 6 only after its successful Spike
exit travel. Level 6 is the Original Arcade triangle from
`Reference/incitti/levelsets/levelset1.txt`: progression/display/board/palette
5/6/5/0, closed 16-lane geometry, center Y 360, offset -40, 22 original
obligations, four initial Eggs, 18 reserve, and 16 starting height-60 Spikes.
Its exact ordered vertices are
`(-116,145), (-171,145), (-137,72), (-102,0), (-68,-72), (-34,-145),
(0,-218), (34,-145), (68,-72), (102,0), (137,72), (171,145), (116,145),
(54,145), (0,145), (-54,145)`.

The accepted production composition makes Flippers, Tankers, and Spikers
eligible; Fuseballs and Pulsars are excluded. Level 6 Flippers use the
source-derived turn/pause values 9 degrees, 20 lane updates, and 23 rim
updates, plus the production firing values of 65-update successful-shot
holdoff and three active enemy shots. The C# production picker is deliberately
preserved, including its existing candidate-3-as-Tanker behavior; this is not
literal Incitti picker equivalence or new arcade verification. Level 6 uses a
71-update Avoid Spikes wait. Levels 4 and 5 retain 151 updates.

The existing successful-exit boundary installs a fresh Level 6 wave and
ledger, carries score and lives, restores two Super Zapper charges, clears
stale runtime targets, and begins the interactive approach. Exiting Level 5
uses the existing mixed-color starfield. At this earlier implementation
checkpoint, Level 6 was temporarily terminal; Level 7 production progression
below supersedes that boundary.

Direct Level 6 access is **DEVELOPMENT ONLY** and uses the same production
configuration and Flipper firing phase without enabling campaign progression:

```powershell
dotnet run --project src\Tempest.Game -- --level6-test --lives 10
```

The direct test replays Level 6 on completion and restarts Level 6 after Game
Over. At that checkpoint, natural terminal Level 6 restarted a fresh Level 1
campaign; current natural Level 6 progression enters Level 7. The focused
Level 6/progression/exit suites passed 86 tests; the final solution run passed
all 719 tests, and the solution build succeeded with zero warnings or errors.
**LEVEL 6 MANUAL ACCEPTANCE: PASS (2026-11-04).** Neal played Level 6 multiple
times, found no gameplay issues, and accepted it as the next production
campaign milestone. At that checkpoint, Levels 1-6 were the accepted production
campaign foundation and Level 7 was unimplemented; the production Level 7
section below supersedes that status. This accepts the C# gameplay, not
arcade verification of exact timing, random composition, Spiker speed, firing
constants, internal accounting, or other hidden mechanics.

## Production Level 7 clover

Natural Level 6 completion installs Level 7 only after its successful Avoid
Spikes exit travel. The immutable production configuration uses Original
Arcade board 6: progression/display/board/palette 6/7/6/0, closed 16-lane
geometry, center Y 310, offset -10, depth 400, ready position 50, player lane
7 at 0.5, 20 original obligations (four initial Eggs and 16 reserve), and 16
height-60 starting Spikes. The source-ordered vertices are:

```text
(-160,160), (-179,44), (-89,0), (-179,-44), (-160,-160),
(-44,-179), (0,-89), (44,-179), (160,-160), (179,-44),
(89,0), (179,44), (160,160), (44,179), (0,89), (-44,179)
```

The ROM-backed supply of 20 intentionally takes precedence over Incitti's
conflicting 25-original formula. Level 7's ordinary bottom-entry picker is
ROM-shaped and Level-7-only: ordinary Flippers have a zero minimum and cannot
be selected; Tankers use a 1/2 minimum/maximum and Spikers a 2/4
minimum/maximum, with six active enemy slots. Tankers carry Flippers and
consume one generic pending unit; their two children are accounted separately
when released. Pulsars and Fuseballs remain excluded. Flipper firing uses
successful-shot holdoff 62 and active-shot capacity 3. Avoid Spikes threshold
30 means 31 avoidance updates, followed by the unchanged 21-update pretravel.
Levels 4/5 retain 151 updates and Level 6 retains 71.

**ARCADE VERIFIED:** Neal observed that individual Flippers do not enter
Level 7 from the bottom, Tankers do and release Flippers, and the visible
below-rim lane-change sequence is `2-3-2-2-2`. These observations were
manually confirmed during final acceptance and supersede the earlier
implementation interpretation of a repeating two/three route.
The ROM's `$24` movement program is separately **ROM-BACKED** as
2/reverse/3/reverse; the direct arcade observation takes precedence for this
Level 7 correction. C# applies the observed five-block sequence with
per-Flipper route state and reversals at block boundaries. The fixed initial
physical direction `+1`, the route's repeat boundary, and numeric 60-Hz
cadence (9-degree turn and 2-height climb increments) are **PROJECT
APPROXIMATIONS**, not arcade-verified timing or handedness. Existing rim
pursuit remains separate and unchanged.

**ROM-BACKED:** Level 7 death reconstruction combines unresolved active and
pending quantities into generic supply; it does not restore species or
movement state. A one-unit selection starts as a Spiker. When a Spiker reaches
the no-pending conversion point, the same unit can become a Flipper-carrying
Tanker at the bottom, with no extra wave unit. In C#, unresolved species are
cleared in the Level 7 ledger, released cargo units become generic re-entry
records, and Tanker cargo remains two distinct children outside the carrier's
pending-unit decrement. The C# conversion occurs at the existing Spiker
return-to-bottom boundary; mapping ROM along-coordinate `$f2`/`$f0` to that
height-zero transition is a **PROJECT APPROXIMATION**, not literal ROM timing.
Natural/near-rim cargo keeps its existing path; deep player-shot Level 7 cargo
uses the scoped programmed route and `Height <= 370` remains a named
**PROJECT APPROXIMATION** for the ROM coordinate threshold.

The safe Level 6 -> 7 boundary carries score/lives, creates a fresh ledger,
Spikes, enemies and two Super Zapper charges, clears stale state, and uses the
accepted mixed-color approach with rim movement but no firing or Zapper use.
At the Level 7 implementation checkpoint, Level 7 was terminal; the current
Level 8 production milestone supersedes that boundary. The isolated
`--level7-test` remains a terminal diagnostic and replays Level 7.
`--level7-test` is **DEVELOPMENT ONLY** and uses the production configuration,
movement, cargo policy, firing and normal gameplay systems; it is isolated
from natural progression and composes with `--lives`.

Automated validation for the arcade correction passed 37 focused Level 7/firing
tests, 190 focused Level 1-7 and shared-seam regression tests, and all 743
solution tests. `dotnet build TempestCSharp.slnx` succeeded with zero
warnings/errors, and `git diff --check` passed. **LEVEL 7 MANUAL ACCEPTANCE:
PASS.** Neal, an experienced original Tempest arcade player, judged the
gameplay extremely difficult to distinguish from the arcade. This is a
perceptual acceptance judgment, not cycle-exact equivalence. The exact
one-enemy death/re-entry visual case was not manually reproduced and remains
non-blocking; its ROM-backed behavior and automated tests are separate
evidence. Levels 1-6 were not intentionally retuned. No Level 8, reference,
recording, video/frame or audio implementation change was made.

```powershell
dotnet run --project src\Tempest.Game -- --level7-test --lives 10
dotnet run --project src\Tempest.Game -- --lives 10
```

## Production Level 8 ROM-derived open tube

The local Rev 2 CPU ROM resolves displayed Level 8 (zero-based level 7) to
shape row 7, an open polyline of 16 ordered vertices and 15 playable lanes.
Raw coordinates, point order, quantized angle sectors, open flag, and the
Level 8 supply/type/movement values are **REV-2-BINARY-CONFIRMED**. The C#
geometry centers raw bytes around `$80` and scales by `25/14` to a 200-unit
extent; its placement, initial Blaster lane, color mapping, and Spike-height
mapping are **PROJECT TRANSLATIONS**, whose resulting presentation and
gameplay Neal has manually accepted. ROM presentation values remain data, not
literal C# pixels or RGB: scale `$18`, Y3D `$B0`, Y2D `$0060`, Flipper scale
`$0240`, tube-color index `$05`, and Level 1-16 color block
`00 04 08 0C C3 07 0B 0B`.

The tube uses consecutive lanes 0-14 only. Blaster movement clamps at either
open endpoint; enemies and Tanker cargo do not wrap across the gap; rendering
omits the false closing rim edge. Level 8 uses Medium/default supply 24, a
six-active creation gate, Tankers 1/2, Spikers 2/4, no ordinary Flippers,
Pulsars, or Fuseballs, and two Flipper cargo units per Tanker. Natural/shallow
cargo follows straight `$07`; the selector reserves latent and active cargo
against the five-Flipper type maximum. Deep player-shot cargo at or beyond ROM
along `$20` uses the repeating move/flip `$19` program. Starting ROM Spike `$C8`
maps to a project height of approximately 71.42857 on lanes 0-14. Death
reconstruction is generic; Level 7 progresses naturally into Level 8, and
Level 8 is terminal with no Level 9.

The candidate is available for direct testing and recording:

```powershell
dotnet run --project src\Tempest.Game -- --level 8 --lives 10
dotnet run --project src\Tempest.Game -- --level 8 --lives 10 --speed 0.75
```

**MANUALLY ARCADE-FIDELITY ACCEPTED:** Neal reports that the ROM-derived tube
shape and corrected orientation are accepted; the open endpoints, clockwise/
counter-clockwise spinner behavior, endpoint clamping/reversal, and absence of
wrap across the gap are correct. Level 8 gameplay, active-exit firing, shot
movement and Spike interaction, exit Spike hazards, and corrected retry
behavior pass, with no remaining blocking Level 8 gameplay issue. A
Levels 1-7 recorded-playback regression check, pause/resume, forward/reverse
stepping, and `--speed` also passed manually. These observations accept the
resulting C# production behavior, not literal ROM coordinate transforms,
colors, timing constants, or hidden hardware behavior. Automated tests cover
natural Level 7-to-8 progression; it is not separately claimed as a manual
scenario. No Level 9 is implemented.

Sound-effect volume balance remains a separate, non-blocking deferred issue
across the current game. Neal specifically identified the enemy-destruction/
explosion effect when a Blaster shot destroys an enemy as significantly too
loud relative to other effects. It is not yet established whether any other
effects need adjustment. Windows volume adjustment is an acceptable temporary
workaround. No audio change is authorized or included in this closeout; see
the deferred audio-fidelity note in `TEMPEST-DEVELOPMENT-NOTES.md`.

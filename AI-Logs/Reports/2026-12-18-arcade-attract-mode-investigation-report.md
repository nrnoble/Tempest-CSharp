# Full Arcade-Style Attract Mode Investigation Report

## Executive summary

**Disposition: READY FOR A BOUNDED CANDIDATE IMPLEMENTATION.**

The Atari ROM does not use a separate demo engine. It runs ordinary gameplay with a non-player-control flag, routes the Blaster through a simple attract controller, suppresses score and Super Zapper behavior, and returns to a leaderboard/title loop after the demo's only life ends. The repeated ROM-backed cycle is:

`attract gameplay -> leaderboard -> animated title -> attract gameplay`

A cold start enters attract gameplay directly. Start buttons interrupt the front-end cycle when credits permit and enter normal play.

For the first C# milestone, use a seeded deterministic `GameplayPlaybackSession` with the already accepted Level 1 playback profile. Do not reuse the current Test Player: it is test-owned timing-data infrastructure and would require a production extraction plus strategy and presentation work unrelated to this milestone. Keep the demo as a separate game session owned by a small front-end coordinator. That coordinator will also own title, attract leaderboard, post-game return, player interruption, and construction of a clean live game. Combat and level code remain unchanged.

No MAME session, interactive game launch, screenshot/frame analysis, recording playback, or test execution was performed.

## Starting state and authority

- Current branch: `master`.
- Starting HEAD: `82bad701937dcc160acc2fdadbe6044105e22ebf`.
- Configured upstream: `origin/master`.
- Starting status: already dirty. Tracked changes included durable documentation, `Program.cs`, `TempestGame.cs`, firing/debug files, and tests. Numerous untracked AI-Logs and local tooling files were already present.
- Index state: no staged files reported.
- The task has one valid standalone `TEMPEST-END-ARCADE-ATTRACT-MODE-INVESTIGATION` token.
- Scope: read-only investigation plus the required prompt/report files.
- Current accepted boundary: Levels 1-99; Level 99 terminal; Level 100+ unsupported.
- The leaderboard, initials entry, HUD, Game Over, and 20-Hz firing baseline remain frozen.
- No commit or push was authorized.

Authority used in order:

1. Local Atari ROM disassembly.
2. Current C# production source and tests.
3. Durable accepted project documentation.

There was no task-supplied arcade observation or visual reference to classify as direct observation.

## A. Arcade attract sequence

### 1. Shared attract and real gameplay state

**ROM-BACKED**

- General state `$04` is playing, explicitly including attract mode (`Reference/arcade/Tempest Rom Source code.md:23`).
- Bit 7 of `$05` distinguishes player control: set during a player-controlled game and clear during attract mode (`Reference/arcade/Tempest Rom Source code.md:44`).
- State `$04` calls the ordinary movement, firing, enemy creation/movement, enemy-shot, player-shot collision, and level-life machinery (`Reference/arcade/Tempest Rom Source code.md:3016-3024`).

Therefore, an attract implementation should simulate the normal `TempestGame`, not create a second gameplay engine.

### 2. Repeated sequence

**ROM-BACKED**

The final-life state selects the next presentation based on player-control state:

- Attract final death enters `state_14`; player-controlled final death enters the normal Game Over/high-score path (`Reference/arcade/Tempest Rom Source code.md:9230-9265`).
- `state_14` selects timed presentation state `$0A`, sets its next state to `$1A`, uses countdown `$A0`, and selects display mode `$0A` (`Reference/arcade/Tempest Rom Source code.md:9248-9261`).
- Display mode `$0A` routes to the high-score renderer (`Reference/arcade/Tempest Rom Source code.md:6000-6046`, `Reference/arcade/Tempest Rom Source code.md:6458-6478`).
- `state_1A` selects the next timed presentation, sets its next state to `$00`, countdown `$DF`, and title display mode `$12` (`Reference/arcade/Tempest Rom Source code.md:6319-6330`).
- Title display mode `$12` runs the expanding logo routine; it later switches to display mode `$14`, which runs the contraction/final title routine (`Reference/arcade/Tempest Rom Source code.md:6332-6376`, `Reference/arcade/Tempest Rom Source code.md:6477-6478`).
- State `$00` initializes the next game/attract setup (`Reference/arcade/Tempest Rom Source code.md:9123-9137`).

**Repeated cycle:** `attract gameplay -> leaderboard -> animated title -> attract gameplay`.

**ROM-BACKED**

Cold startup enters the ordinary initialization state and then the attract setup; it does not require showing title or leaderboard first. Thus the ROM-equivalent repeated sequence should be modeled as demo-first, with title and leaderboard appearing after demo termination.

### 3. Timing

**ROM-BACKED for values; APPROXIMATION for C# wall-clock mapping**

- Leaderboard countdown: `$A0` (160 decimal).
- Title countdown: `$DF` (223 decimal).
- Timed state `$0A` decrements only when `timectr` passes its configured mask (`Reference/arcade/Tempest Rom Source code.md:8980-8991`).
- The attract leaderboard sets the mask to 1, so both countdowns advance on alternating timectr values.

The local evidence establishes countdown values and the alternating condition, but not a sufficiently verified mapping from the original main-loop/IRQ cadence to the C# 60-Hz loop. For the first implementation, use explicit fixed-step presentation durations of approximately:

- 320 updates for leaderboard (`5.33 s` at C# 60 Hz).
- 446 updates for title (`7.43 s` at C# 60 Hz).

Classify these as **PROJECT TRANSLATION / APPROXIMATION**, not exact arcade seconds. They preserve the ROM's 160/223 relationship.

The title itself is animated within its hold: its scale/counter grows, then the follow-on routine contracts/finishes it. Exact palette cycling and small-scale animation details remain visual calibration work.

### 4. Title presentation

**ROM-BACKED**

- The ROM contains dedicated vector geometry for the seven-letter `TEMPEST` logo (`Reference/arcade/Tempest Rom Source code.md:2063-2106`).
- The logo routine is driven by title display modes `$12` and `$14` with changing scale/extent fields.
- The ROM title path includes Atari copyright text at the end of the title draw routine (`Reference/arcade/Tempest Rom Source code.md:6350-6377`, `Reference/arcade/Tempest Rom Source code.md:6390-6415`).
- Credit wording, `INSERT COINS`, `PRESS START`, `CREDITS`, coinage, and copyright are stored in shared message tables (`Reference/arcade/Tempest Rom Source code.md:10132-10314`).

**PROJECT DECISION**

For the first implementation, render `TEMPEST` as an explicitly defined vector logo on the accepted portrait canvas. It may use the ROM letter geometry rather than inventing a bitmap or sprite. Reusing `VectorFont` is acceptable for prompts and copyright text, while the distinctive logo should not depend on the generic font if the ROM segments can be translated directly.

Optional later refinements: exact title reveal color/brightness, sparkle, prompt flash cadence, and precise placement.

### 5. Leaderboard presentation

**ROM-BACKED**

- The leaderboard screen appears once in each completed attract cycle.
- The ROM display routine draws `HIGH SCORES`, eight rank rows, initials, and scores (`Reference/arcade/Tempest Rom Source code.md:5999-6048`).
- Attract leaderboard rendering uses the current persistent high-score table; it is not an initials-entry state.
- The attract table exits by the timed state transition, not by score qualification.

**PROJECT DECISION**

Reuse `LeaderboardVectorRenderer.Render` and `LeaderboardVectorRenderer.Draw` unchanged. Construct an ordinary `LeaderboardScreenModel` with `LeaderboardScreenPhase.Display`, current persisted leaderboard, no highlighted rank, and entered score zero. Do not route attract through `LeaderboardPostGameController`, because that controller intentionally represents a completed human game.

The existing accepted renderer's all-blue ordinary rows and `PRESS START` prompt are compatible. ROM-specific highlighting is not needed for attract.

### 6. Automated gameplay demonstration

**ROM-BACKED**

The original is not recorded human input:

- In attract mode, `move_player` selects the active enemy nearest the top of the tube and requests movement toward that enemy's lane; closed/open topology handling remains in the ordinary movement code (`Reference/arcade/Tempest Rom Source code.md:3039-3130`).
- When player-controlled mode is set, movement instead consumes spinner input (`Reference/arcade/Tempest Rom Source code.md:3042-3070`).
- `player_fire` has a non-player branch and fires from an attract-specific state condition involving `$0106` and nearby enemy projectiles (`Reference/arcade/Tempest Rom Source code.md:4500-4537`).
- The non-player branch does not read the player's fire button.
- Super Zapper processing is gated by the player-control bit and therefore is unavailable during attract mode (`Reference/arcade/Tempest Rom Source code.md:5237-5268`).
- Score addition is gated by player control, so attract kills and level awards do not add player score (`Reference/arcade/Tempest Rom Source code.md:9303-9309`).
- The attract start path assigns one life and chooses a random level from the first eight possible values (`Reference/arcade/Tempest Rom Source code.md:2323-2396`, especially `2369-2396`).
- Enemies, projectiles, collisions, ordinary level simulation, and lifecycle code are shared with player play.

**ROM-BACKED / C# DIFFERENCE**

The ROM demo uses normal simulation but a small demo-specific movement/fire policy. It is therefore not exactly equivalent to a real player's recorded input stream. A deterministic C# recording will reproduce normal gameplay driven by real inputs, but it is a deliberate first-milestone translation, not a claim of ROM-identical attract control.

The demo uses a one-life session; its final death ends the demo and enters leaderboard transition without human Game Over qualification. Score remains zero.

### 7. Player interaction and credits

**ROM-BACKED**

- Start is checked globally when credits are available, before presentation/game-state dispatch.
- Start 1 and Start 2 consume credits and set the player-control bit, initialize a real game, and leave the attract cycle (`Reference/arcade/Tempest Rom Source code.md:8993-9050`).
- With no credits, the ROM presents `INSERT COINS`; with credits it presents `PRESS START` (`Reference/arcade/Tempest Rom Source code.md:5310-5331`).
- Spinner/fire alone do not start the game in the ROM.

**PROJECT DECISION**

The C# project should remain credit-free. Treat its existing `R`/`P` restart aliases as the start action while any attract presentation is active. Do not make ordinary spinner motion or Fire start a game. Enter remains the accepted quit input. Ignore/discard attract-time live movement so stale mouse delta cannot affect the first live frame.

## B. Existing C# capabilities

### Fixed-step simulation and rendering

`TempestGame.RunOneStep` is the correct production simulation seam. It advances one deterministic update, owns player/enemy/projectiles/collisions/death/level progression, and is independent of Raylib rendering (`src/Tempest.Game/TempestGame.cs:806-925`).

`VectorRenderer.SetGame` exists because a playback coordinator may replace the active session's game. The renderer reads gameplay state and does not simulate it. A front-end coordinator can therefore swap between a demo and a live game without modifying gameplay code.

### Current composition root

`Program.cs` currently:

- Parses development/playback modes.
- Constructs one `TempestGame`.
- Constructs one `VectorRenderer`.
- Creates the accepted leaderboard post-game controller only for ordinary live production.
- Reads inputs and calls `RunOneStep` directly.
- Draws either post-game leaderboard or gameplay.

The default app starts gameplay immediately. It has no reusable pre-game presentation coordinator. Attract integration therefore belongs in `Program.cs` composition plus a few new front-end classes, not in `TempestGame`.

### Accepted leaderboard

- `ArcadeLeaderboard` owns immutable ranked entries and qualification.
- `JsonLeaderboardStore` handles persistent load/save.
- `LeaderboardPostGameController` owns human-game initials entry and restartable post-game display.
- `LeaderboardScreenModel` is independent enough to represent an attract table.
- `LeaderboardVectorRenderer` already renders an eight-row leaderboard without requiring a game.

The existing leaderboard can be reused without redesigning its ranking, persistence, initials, or geometry.

### Deterministic playback

- `PlayerInputReplay` is tick-indexed and deterministic for the same runtime, seed, configuration, and compatible simulation.
- `GameplayPlaybackProfile.Level1Profile` is an accepted 240-tick Level 1 profile with a fixed seed and ordinary movement/fire/zap inputs (`src/Tempest.Game/Debug/GameplayPlayback.cs`).
- `GameplayPlaybackSession` restores a seeded production startup configuration and executes through the same `TempestGame.RunOneStep` seam.
- `GameplayPlaybackSession.ApplyPlaybackInputGates` suppresses input during death/exit and handles restart input at terminal states.
- `VisiblePlaybackController` is a debugger-oriented pause/scrub controller; it intentionally owns live-input handoff and is not the attract-mode owner.
- Strict versioned file recordings are available, but the first attract implementation should not depend on an external local recording.

This is enough to run a built-in demonstration without changing the recording schema.

### Test Player status

The adaptive player lives in the test project:

- `IAdaptivePlayerPolicy`
- `CompletionFocusedLevel1Policy`
- `CompletionFocusedLevel7Policy`
- `AdaptiveHeadlessRunHarness`

These are read-only production-derived policies for Level 1 and Level 7 firing-data measurement. They support no full production campaign and explicitly lack completed Pulsar/Fuseball play, broad offensive targeting, visible play, and expert presentation. No production player-controller interface exists under `src/Tempest.Game`.

Reusing it would require extracting test code into production, broadening policy coverage, and deciding ownership between simulation snapshots and visible timing. That is a different milestone.

## C. Demonstration approach

| Approach | Benefits | Costs/limitations | Recommendation |
|---|---|---|---|
| Deterministic playback | Already production-compatible, deterministic, easy to test, isolated seed, accepted visible demonstration, no strategy development | Not ROM-identical attract steering/fire; bounded recording may end before natural demo death | **Use first** |
| Existing adaptive Test Player | Variable self-play and future adaptive path | Test-owned, Level 1/7-oriented, incomplete actor coverage, not a presentation player, requires production extraction | Defer |
| Minimal ROM-like demo policy | Best ROM semantic match and no recording dependency | New controller logic, lane/enemy semantics, firing-condition interpretation, longer validation | Optional later, only if deterministic demo proves insufficient |

### Recommended first implementation

Use a `GameplayPlaybackSession` backed by `GameplayPlayback.Level1Profile` or an internal attract-specific seed/input profile using the same existing `PlayerInputReplay` type.

Recommended lifecycle:

1. Construct the demo session with the profile's fixed seed.
2. Step exactly one recorded frame per outer fixed-step iteration.
3. At the recording's terminal boundary, end the demo without handing off to live input.
4. Transition to attract leaderboard, then title.
5. Construct a fresh demo session at the start of the next demo phase.

This profile is a **PROJECT DECISION**, not arcade behavior evidence. It preserves the future option to replace the input source with an adaptive production-safe controller.

## D. Smallest maintainable implementation design

### 1. Front-end coordinator

Add a narrow class such as `ApplicationFlowCoordinator` with phases:

- `AttractDemo`
- `AttractLeaderboard`
- `AttractTitle`
- `PlayerGame`
- `PlayerPostGame`

Do not create a generic state-machine framework. The coordinator owns:

- Current active `TempestGame`.
- Optional demo `GameplayPlaybackSession`.
- `LeaderboardPostGameController`.
- Current persisted leaderboard.
- Tick counters for title/leaderboard presentation.
- Transition decisions.

The coordinator does not own individual combat state.

### 2. Shared screen/session abstraction

Use small explicit interfaces or adapter records only where they remove branching from `Program`:

- Demo stepping: consume `PlayerInputFrame`.
- Live stepping: consume sampled `PlayerInput`.
- Rendering selection: `DrawGameplay`, `DrawAttractLeaderboard`, `DrawAttractTitle`.

Keep the first implementation concrete if an interface would only have one implementation.

### 3. Title presentation

Add:

- `AttractTitleScreenModel`, containing elapsed/transition progress.
- `AttractTitleVectorRenderer.Render`, producing finite line segments in the portrait logical canvas.
- Optional typed title strokes for the ROM-derived logo.

Use `DisplayConfiguration.ExperimentalPortraitHudCamera`, existing `VectorFont` for non-logo text, and existing palette colors. Do not change `VectorRenderer` projection or `DisplayConfiguration`.

### 4. Leaderboard reuse

When entering `AttractLeaderboard`, create:

```text
LeaderboardScreenModel(
    Display,
    loadedPersistedLeaderboard,
    highlightedRank: null,
    cursorIndex: 0,
    initials: "   ",
    enteredScore: 0)
```

Render with the accepted `LeaderboardVectorRenderer`.

`LeaderboardPostGameController` remains exclusively for human completed games.

### 5. Demo state and rendering

Use the accepted `GameplayPlaybackSession` for simulation ownership. The active demo `TempestGame` is installed in the existing `VectorRenderer` via `SetGame`.

Do not add `IsAttractMode` branches to Flipper, enemy, collision, score, or level classes. If the display must suppress level digits during demo, add a renderer-only presentation flag in the coordinator/renderer boundary; do not modify simulation.

### 6. Start and interruption

The coordinator should consume `R`/`P` on any attract phase:

1. Discard one frame of live mouse/spinner input.
2. Abandon the demo session.
3. Construct a completely new live `TempestGame`.
4. Reset post-game/leaderboard controller state.
5. Enter `PlayerGame`.

No credit system is required. Fire, spinner, keyboard movement, Super Zapper, and playback controls do not start a game during attract mode.

### 7. Return after Game Over

Preserve the accepted human Game Over, initials entry, and display flow. After the accepted leaderboard display has been inactive for a front-end timeout:

`PlayerPostGame -> AttractDemo`

An explicit `R`/`P` during allowed post-game display starts a new live game immediately. This adds the requested attract return without changing score qualification or ranking.

The post-game timeout is **PROJECT DECISION** and may use the same 320-tick attract leaderboard duration. Do not add an automatic reset to `TempestGame`; let the coordinator discard the completed session.

### 8. Random and persistent-state isolation

- Demo `GameplayStartupConfiguration` uses a fixed profile seed.
- Live startup selects/owns its own seed only when a player starts.
- Demo and live sessions never share a `Random` instance.
- The coordinator never calls `LeaderboardPostGameController.BeginCompletedGame` for a demo.
- Demo frames do not pass through `PlayerInputRecorder`.
- Demo playback never calls `GameplayRecordingFile.SaveNew`.
- Demo code cannot save settings or update `JsonLeaderboardStore`.
- Discarding the demo session prevents its RNG, level, lives, score, and entity state from entering live play.
- The next live renderer binds to the fresh live game before normal input is accepted.

### 9. Future adaptive demo

Keep the demo input source replaceable: deterministic profile first, then a production-owned `IDemoInputSource` only if adaptive attract play is separately authorized. A future controller can return ordinary `PlayerInput`; it must not be merged with the gameplay engine and must receive its own isolated `TempestGame`.

## E. Demo isolation

| Concern | Isolation mechanism |
|---|---|
| Leaderboard qualification | Demo transitions never call `BeginCompletedGame`; persist only through the human post-game controller |
| Initials entry | Coordinator never enters initials state for demo |
| Lives/score/progression | Separate demo `TempestGame` instance; discarded at transition |
| Recordings | No recorder attached to demo |
| Persistent settings | Coordinator does not write settings |
| Demo RNG leakage | Fixed seeded demo and independent fresh live seed/game instance |
| Demo input leakage | Front-end consumes start edge and discards mouse delta before live start |
| Player controls | Live input is read only in `PlayerGame`; demo uses profile frames |
| Real-game restart | Existing post-game restart path remains human-owned |
| Renderer stale state | Rebind `VectorRenderer.SetGame` before drawing the next session |

## F. Material uncertainties

1. **ROM timing-to-seconds mapping — NON-BLOCKING.** Countdown constants are clear; exact Atari main-loop period is not established by the bounded local evidence. Use the documented 320/446 C# tick translation and tune manually.
2. **Title visual details — NON-BLOCKING.** Exact logo reveal colors, sparkle, prompt flash, and placement need manual arcade comparison if fidelity beyond the ROM geometry is desired.
3. **Attract firing condition details — NON-BLOCKING.** The ROM's non-player firing branch is identified, but its `$0106` semantic is not fully needed for a deterministic-playback first milestone.
4. **Cold-start experience — PROJECT DECISION.** ROM enters attract gameplay directly. The first implementation should preserve this unless Neal specifically requests a title-first presentation.
5. **Demo HUD level digits — NON-BLOCKING.** The ROM suppresses some human-only HUD data. The first milestone can use the accepted gameplay renderer; renderer-only suppression may be added as presentation refinement.

No uncertainty above blocks the proposed coordinator/playback design. No additional MAME observation is required before implementation.

## G. Recommended implementation milestone

### Scope

Implement one production attract cycle:

1. Demo-first cold startup.
2. Seeded deterministic demo playback.
3. Attract leaderboard.
4. Animated title.
5. Repeat.
6. `R`/`P` interruption from any attract phase into a fresh real game.
7. Return to attract mode after accepted human post-game leaderboard inactivity.

### Main components

- `ApplicationFlowCoordinator` or equivalently named concrete front-end coordinator.
- Small `AttractPhase` enum.
- `AttractTitleScreenModel`.
- `AttractTitleVectorRenderer`.
- A coordinator-owned demo `GameplayPlaybackSession`.
- Minimal `Program.cs` input/render dispatch through the coordinator.
- Focused tests for phase transitions, interruption, duration, fresh session ownership, and persistence isolation.

### Required behavior

- No demo score persists.
- No demo initials entry occurs.
- No demo recording is written.
- Demo RNG cannot affect the next live game.
- Leaderboard and Game Over existing rendering remains unchanged.
- Starting live play always creates a clean Level 1 production game.
- Development/playback modes keep their existing behavior and do not enter attract mode unless explicitly included.

### Automated validation

1. Coordinator transition tests from demo completion to leaderboard to title to new demo.
2. Timing boundary tests for leaderboard/title ticks.
3. Interruption tests for every attract phase.
4. Fresh live-start game/seed isolation tests.
5. Assertions that demo completion never invokes leaderboard qualification/store save.
6. Title rendering finite-geometry and logical-viewport bounds.
7. Existing leaderboard, playback, Game Over, and input regression tests.
8. Focused full solution suite appropriate to substantial shared `Program` integration.
9. Fresh Release build and `git diff --check`.

### Manual acceptance

Manual acceptance remains pending. After automated validation, the implementation milestone should provide a task-specific default launch command:

```powershell
dotnet run --project src\Tempest.Game
```

Neal should accept:

- Attract sequence and pacing.
- Title readability/placement.
- Reuse of leaderboard.
- Demo plausibility.
- Start responsiveness.
- Clean transition to live play.
- Return to attract after post-game idle.

The implementation agent must not launch the interactive game.

### Explicit exclusions

- No coin/credit hardware simulation.
- No Test Player production extraction.
- No adaptive, ML, or MAME shared controller.
- No new recording format.
- No external/user recording dependency.
- No gameplay, enemy, firing, HUD, leaderboard ranking, persistence, or Game Over behavior changes.
- No screenshots or automatic visual-reference tuning.
- No exact ROM timing claim.
- No commit or push unless separately authorized.

## Validation and Git actions

- Validation status: **PASS — READ-ONLY INVESTIGATION COMPLETE**.
- Automated gameplay tests: not run, as prohibited/unnecessary for a design-only task.
- Interactive gameplay: not launched.
- MAME/MAME MCP: not used.
- Recordings: not run or modified.
- Protected visuals: not inspected.
- Code/tests/durable docs: not modified.
- Git actions: status inspection only; no stage, commit, fetch, pull, or push.
- Remaining work: candidate implementation and Neal's later manual acceptance.

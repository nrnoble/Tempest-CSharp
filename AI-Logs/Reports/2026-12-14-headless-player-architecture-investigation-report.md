# 2026-12-14 Headless Player Architecture Investigation

## 1. Executive conclusion

Milestone 2 is feasible with a small development/test harness around the existing production simulation. The real step boundary is `TempestGame.RunOneStep(PlayerInput, bool)`, and the existing `GameplayPlaybackSession` already demonstrates the same fixed-step, seeded, direct-level startup, and input-gate pattern needed by an adaptive player.

The smallest safe design is a test-project/player-harness loop that constructs `GameplayStartupConfiguration`, creates `TempestGame`, supplies a normal `PlayerInput` each tick, observes a read-only snapshot, and applies a tick limit. The player policy should live in the test project or other development-only assembly, not in production gameplay actors. No production source or gameplay behavior needs to change for Milestone 2.

**Readiness decision: READY FOR MILESTONE 2**

No blocking architecture question was found. One non-blocking open question remains: the harness should first benchmark actual headless throughput before selecting a run count or timeout strategy.

## 2. Starting Git state

- Branch: `master`
- HEAD: `282992d4dee502192f92279a7fd30c0eb929cbd2`
- HEAD subject: `Checkpoint enemy-firing candidate before headless-player work`
- Upstream: `origin/master`
- Local tracking: ahead `1`, behind `0`
- Pre-existing tracked changes:
  - `.gitignore`
  - `AI-Logs/Reports/2026-12-14-enemy-firing-pre-headless-player-checkpoint-report.md`
- Pre-existing untracked items include `.cursor/`, several AI-Log prompts/reports, screenshots, and `tests/Tempest.Game.Tests/TestResults/`.
- Protected `TEMP/`, `UserData/`, and gameplay recording contents were not inspected.

Explicit checkpoint confirmation: `282992d4dee502192f92279a7fd30c0eb929cbd2` is the firing checkpoint immediately preceding this milestone. The worktree is currently at that commit and remains ahead of `origin/master`.

## 3. Existing headless execution architecture

Relevant components:

- `TempestGame.RunOneStep(...)` is the real fixed-step simulation entry point.
- `GameplayStartupConfiguration` restores level, lives, rim speed, seed, and development overrides.
- `GameplayPlaybackSession` constructs `TempestGame` with the startup configuration and silently advances it through one production step per frame.
- `HeadlessGameplayPlaybackRunner` runs `GameplayPlaybackSession` without presentation or native input.
- `HeadlessGameplayPlaybackCli` exposes `--headless-playback` for recording replay only.
- The test project already uses `TempestGame` directly in headless unit and integration tests.

A whole level can be advanced headlessly. Existing calls can step until recording completion, an explicit boundary, or a test-level game-over/level-complete condition. No adaptive runner currently exists.

The existing `HeadlessGameplayPlaybackRunner` is recording-specific: it stops according to the recording duration and has no adaptive input provider or scenario run limit.

## 4. Existing input model

`PlayerInput` is the normal gameplay semantic input:

- `Fire`
- `MouseDeltaX`
- `Left`
- `Right`
- `ZapPressed`
- `ControllerAxis`

`InputSystem.ReadPlayer(...)` samples Raylib keyboard, mouse, and controller state, while `TempestGame.UpdatePlayerMovement(...)` applies keyboard/controller/spinner semantics and `UpdatePlayerFiring(...)` applies fire and cooldown logic.

The adaptive player should create `PlayerInput` and pass it to `RunOneStep`. It should not mutate `Player` or other gameplay entities. `RestartPressed` is a separate event used only by game over, level complete, and restart behavior.

In normal play, input is sampled once and passed before the one-step simulation update. The interactive loop also gates input during death and exit states; an adaptive harness should reuse the same gate semantics rather than issuing movement/firing during frozen states.

## 5. Recording/playback injection path

`PlayerInputFrame` stores a simulation tick, `PlayerInput`, and `RestartPressed`. `PlayerInputReplay` maps fixed ticks to frames and provides default input for omitted frames. `PlayerInputRecorder` appends frames in simulation-tick order. `GameplayRecordingFile` persists seed, startup configuration, duration, and every frame in versioned JSON.

`GameplayPlaybackSession.StepForward()` obtains the frame for `CurrentBoundary`, applies the shared playback gates, calls `RunOneStep(...)`, and increments the boundary. `ApplyPlaybackInputGates(...)` suppresses input during game over, level complete, death, and noninteractive exit states.

The same `PlayerInput`/`RunOneStep` boundary can support adaptive play. Prerecorded replay should retain its fixed-frame and duration semantics. A future adaptive provider can be independent:

- replay provider: returns a stored frame by tick;
- adaptive provider: observes a snapshot and returns a new `PlayerInput` for the tick.

The provider abstraction should remain above `TempestGame` and should not alter recording code.

## 6. Direct-level startup path

`GameplayStartupConfiguration` validates and carries:

- starting displayed level;
- starting lives;
- rim speed;
- seed;
- supported diagnostics and overrides;
- enemy-firing opportunity cadence.

`GameplayStartupConfiguration.ResolveStartingConfiguration()` uses the direct production level resolver. `TempestGame(GameplayStartupConfiguration, ...)` constructs the same seeded startup used by recording/session infrastructure.

The direct-level constructor is already able to initialize a fresh production level and natural progression. It can safely underlie a headless scenario without duplicating initialization.

## 7. RNG and seed architecture

There is currently one shared gameplay `Random` injected into `TempestGame`. `GameplayStartupConfiguration.RandomSeed` creates `new Random(seed)` before startup construction. `NextRandomInclusive(...)` delegates all gameplay selection through that stream. The current constructor also permits `Random?` for direct tests and falls back to `Random.Shared` when no seed is supplied.

Live interactive startup currently uses `Random.Shared` unless a deterministic seed is supplied by a recording or direct configuration. Recording version 2 stores `RandomSeed`, and the playback session requires replay seed and startup seed to match.

For reproducible headless runs:

- scenario startup must require or explicitly generate an seed;
- all random-dependent gameplay must continue to use the existing shared stream;
- the actual seed must be recorded or reported for randomized runs;
- player policy must consume no RNG state.

No additional RNG redesign is indicated. Randomized runs can generate a seed and pass it into `GameplayStartupConfiguration`; fixed seed banks can pass exact values.

## 8. Available game-state inventory

### Already externally/test-accessible

- Player lane and lane offset: `Player.EdgeIndex`, `Player.EdgePosition`
- Player depth: `Player.Depth`
- Lives: `Player.Lives`
- Score: `ScoreSystem.Score`
- Super Zapper charges and display state: `TempestGame.SuperZapperChargesRemaining`, `SuperZapper`
- Player shots: `TempestGame.Shots`
- Enemy bullets: `TempestGame.EnemyBullets`
- Eggs, Flippers, Spikers, Tankers, Fuseballs, Pulsars, Spikes: public lists
- Active enemy count/ledger fields on `TempestGame` and `Level`
- Level state, GameOver, LevelComplete, death ticks, exit state
- Current displayed level, lane count, continuous/open tube, adjacent lane methods
- Remaining enemy/reserve/cargo information
- Current tick must be supplied by the harness/session; `TempestGame.simulationUpdate` is private

### Internally accessible to the test assembly

- `InternalsVisibleTo("Tempest.Game.Tests")` exists.
- Existing internal collision/firing telemetry and several development-only facilities are already visible to tests.
- No broad visibility change is needed for the Milestone 2 player.

### Candidate narrow read-only snapshot

For future code cleanliness, a test/development snapshot could project selected public state into immutable `...Summary` types. The existing `GameplayStateSummary` is close for Flippers and counts, but it is tied to playback/session boundaries and does not expose every species or projectile deeply.

Milestone 2 could initially use a narrow snapshot interface in the test project or a minimal development snapshot added in `Debug/`. No private entity mutation is needed.

### Inappropriate for the player

- Future RNG values
- Hidden random draws
- Future enemy selections or spawn queues
- Internal ledger identities that a human could not reasonably perceive
- Destruction/telemetry fields whose purpose is to drive the player decision

## 9. Recommended player observation boundary

The eventual player should observe:

- blaster lane/position, alive/death/exit state;
- score/lives;
- charge availability;
- active player shots;
- visible enemies and enemy projectiles;
- lane, depth/height, rim state, and enemy species;
- spikes and threats near the rim;
- level/wave progress;
- current tick and configured run limit.

Precise numerical lane/height values are legitimate for a headless harness. A fair player policy should not read future ledger values, RNG state, or hidden pending selections. Public production state plus a narrow snapshot is sufficient.

## 10. Recommended player input boundary

Use the existing `PlayerInput` directly. It already expresses no-movement/movement/fire/Zapper semantics and is consumed by `RunOneStep`.

The future policy can return `PlayerInput` each tick; prerecorded replay remains a separate frame provider. Scenario control should remain outside the policy and the policy should not receive desired statistics or firing-cadence targets.

`RestartPressed` remains harness/controller state, not ordinary player policy.

## 11. Recommended location/assembly ownership

Milestone 2 ownership recommendation:

- Player policy: test project or dedicated development infrastructure outside gameplay actors.
- Scenario configuration: test/development assembly, composed from `GameplayStartupConfiguration`.
- Run harness: test/development assembly around `TempestGame.RunOneStep`.
- Telemetry: independent observer callbacks receiving run/tick snapshots, not player decisions.

`InternalsVisibleTo` is already configured for tests. The smallest solution should not expose private gameplay fields or add production policy classes. A narrow snapshot interface is only justified if the test state construction becomes repeated or intrusive.

## 12. Super Zapper policy feasibility

The existing input seam supports the Zapper directly with `PlayerInput.ZapPressed`, and `SuperZapperChargesRemaining` exposes remaining charges. `TempestGame.SuperZapper`, enemy lists, and enemy bullets expose enough state to support future policies.

The policy modes remain feasible:

- Disabled: never set `ZapPressed`;
- Emergency only: later policy can inspect lives, enemy height/lane, bullets, and rim threats;
- Expert/normal: later policy can combine emergency use with late-level cleanup;
- Test-directed: scenario policy controls a tick or explicit activation permission.

Milestone 2 should begin with Disabled. A final emergency heuristic was not designed in this investigation.

## 13. Level 1 proof-of-concept feasibility

Level 1 uses 16 lanes, a closed tube, 10 ordinary enemies, 4 initial Eggs, and Flippers only. It has no Tankers, Spikers, Fuseballs, Pulsars, or initial Spikes.

A Level 1 policy needs to:

- move toward the closest/most immediate threat or an enemy's lane;
- fire while enemies are in the lane or approaching the rim;
- avoid enemy bullets and rim collisions;
- track the current enemy/lane state rather than use a fixed script;
- remain bounded and stop on GameOver or completion.

Likely failure modes include overcommitting across lane boundaries, firing outside the shot envelope, ignoring rim threats, and poor projectile avoidance.

Super Zapper can remain disabled. Whole-level completion is mechanically detectable through `LevelComplete`/`State == Complete` and the exit sequence; for a simple pass/fail contract the harness should require stable complete state, not merely absence of game over.

A suitable maximum tick bound should be selected during Milestone 2 and should cover Level 1 approach, wave, and ExitZoom while remaining far below an unbounded soak. It should be a scenario field, not hard-coded in policy.

## 14. Tube topology/movement findings

Level 1 has 16 playable lanes and a closed tube. `Level.PlayableLaneCount`, `Level.Continuous`, `TryGetAdjacentLane`, and `FindShortestDirection` provide generic topology queries.

Player movement is represented by `EdgeIndex`, continuous `EdgePosition`, and `MoveAlongTube`. `TryGetAdjacentLane` correctly returns no neighbor for open endpoints.

Milestone 2 can target closed-tube Level 1 but should retain generic lane-distance and adjacent-lane logic. It should not use visual rail coordinates or a 16-lane constant in the policy.

## 15. Telemetry reuse opportunities and gaps

Existing reusable facilities:

- `GameplayStateSummary` and boundary observers;
- public actor lists and level accounting;
- `Level14TankerFiringTelemetry` as an existing actor/event example;
- destruction/effect collections;
- score/lives/level-state fields.

Gaps:

- no general actor identity/admission/firing lifecycle event stream;
- no generic run-result record;
- no seed bank or random-run provenance type;
- no public simulation tick counter;
- no reusable adaptive run harness;
- `GameplayStateSummary` is bounded but playback-oriented and incomplete for arbitrary actors/projectiles.

The Milestone 3 architecture can add independent run observers and actor event observers. It should not couple player decisions to telemetry.

## 16. Enemy-firing statistical experiment feasibility

The firing cadence is already configurable as `GameplayStartupConfiguration.EnemyFiringOpportunityHz`, and `EnemyFiringOpportunityScheduler` is constructed directly from it. `TempestGame.EnemyFiringOpportunityHz` exposes the effective cadence.

A future headless scenario can therefore compare candidates in-process by constructing separate `GameplayStartupConfiguration` values with the same seed and player policy. It does not require interactive process launches or recording CLI runs.

The minimal future seam is a scenario loop that can:

- set the firing opportunity Hz;
- supply fixed seeds or seed samples;
- retain seed and per-run outcomes;
- collect actor firing events independently of the player policy.

The current firing default remains `27.34375 Hz`, and no change was made.

## 17. Performance

Established facts:

- Interactive rendering uses `SetTargetFPS(...)` and a Raylib window loop.
- `RunOneStep(...)` contains simulation logic and does not require rendering.
- `GameplayPlaybackSession` and `HeadlessGameplayPlaybackRunner` already bypass presentation and audio, using silent audio and recorded input.
- An adaptive headless harness would also bypass windowing/audio and could execute fixed steps as fast as the process can.

Unknown:

- actual throughput for whole-level simulations;
- cost of snapshot allocation and actor scans;
- whether debugger/test-host overhead materially limits hundreds or thousands of runs.

No benchmark exists from this investigation, so no speed claim is made. Milestone 2 should include an explicit but bounded benchmark or first implementation criterion for steps/second before multi-seed Milestone 4. Randomized samples appear practical once a low-cost snapshot and loop exist, but the benchmark is needed to establish scale.

## 18. Determinism requirements and risks

A fixed-seed adaptive run requires:

- identical startup level/configuration/lives/rim speed;
- identical seed;
- identical policy and policy configuration;
- identical firing cadence and diagnostic overrides;
- identical tick order and input sampling;
- identical active state before each step;
- identical step count.

The main nondeterminism sources are:

- live/default construction using `Random.Shared`;
- wall-clock input if live mode is mixed into the scenario;
- policy external state or nondeterministic policy logic;
- thread scheduling or parallel test execution;
- interactive rendering FPS only affects wall-clock pacing, not `RunOneStep` sequence.

The harness should isolate policy state per run and use scenario-owned seeds.

## 19. Blast-radius analysis

Minimal architecture should leave these systems unchanged:

- normal manual input;
- production recording/replay;
- direct-level startup;
- deterministic playback;
- existing headless playback;
- diagnostic CLI;
- gameplay RNG;
- enemy-firing candidate;
- accepted Levels 1-99.

Only a future harness would add code outside normal gameplay. Reuse of `PlayerInput`, `GameplayStartupConfiguration`, and `RunOneStep` minimizes blast radius. A new adaptive provider should compose with rather than replace playback input, and telemetry observers should remain independent.

## 20. Smallest recommended Milestone 2 architecture

Milestone 2 should add, only in a later authorized milestone:

1. A test/development-only adaptive session loop around `GameplayStartupConfiguration` and `TempestGame`.
2. A fixed-seed scenario result with:
   - seed;
   - level;
   - starting conditions;
   - tick limit;
   - completion/death/timeout outcome;
   - final snapshot.
3. A simple read-only snapshot consumed by a Level 1 policy.
4. A Level 1 policy that returns existing `PlayerInput`.
5. Super Zapper Disabled only.
6. A bounded loop terminating on `LevelComplete`, `GameOver`, or scenario tick limit.

This is sufficient to prove fixed-seed whole-level completion without changing recording, RNG, or production gameplay.

## 21. Likely Milestone 2 files/components

No files change in this investigation. Likely future candidates:

- `tests/Tempest.Game.Tests/` for policy, scenario, and harness tests;
- `src/Tempest.Game/Debug/` for an optional development-only adaptive session/snapshot if test-only ownership is insufficient;
- `Tempest.Game.csproj` only if a development harness is promoted beyond tests;
- no change needed in `Gameplay/` actors for the proof of concept.

The exact implementation location should remain test-first until repeated non-test users justify production assembly support.

## 22. Specific tests Milestone 2 should add

- fixed seed Level 1 creates restored startup and advances from boundary zero;
- policy receives and consumes only `PlayerInput`;
- movement and firing produce equivalent state to direct `RunOneStep`;
- input gates match existing gameplay/death/exit behavior;
- fixed seed is reproduced across two runs;
- Level 1 completion is detected;
- GameOver is detected;
- tick limit produces timeout rather than success;
- disabled Zapper never sets `ZapPressed`;
- open/closed topology logic is not Level-1-constant in the policy;
- no interactive presentation or audio dependency is required.

## 23. Deferred features

Defer to later milestones:

- seed banks and random-seed aggregation;
- actor-lifecycle telemetry;
- player death result ambiguity and sampling rules;
- Emergency and Expert Zapper heuristics;
- Test-directed Zapper;
- harder-level policy improvements;
- firing-cadence experiment automation;
- performance benchmarking beyond a baseline Milestone 2 smoke measure;
- general CLI/headless process integration;
- per-level winning scripts.

## 24. Risks/open questions

- The snapshot should expose enough threat information without becoming a mutable or omniscient gameplay view.
- Level 1 policy quality is unproven; reasonable seed completion does not establish general policy robustness.
- A tick limit can prevent a slow policy from learning, but an overly short limit may create false timeout/negative behavior.
- Randomized runs require a random-seed bank and reporting policy.
- Future telemetry should distinguish ordinary destruction, rim clearing, Zapper destruction, and death/reconstruction.
- No benchmark currently establishes practical run volume.

## 25. AI-Log and protected-material status

The substantive prompt was preserved at `AI-Logs/Prompts/2026-12-14-headless-player-architecture-investigation-prompt.md`.

No protected gameplay recordings, screenshots, videos, `TEMP/myNotes.md`, or unrelated user assets were inspected.

## 26. Explicit confirmation

- No production source changed.
- No tests changed.
- No gameplay behavior changed.
- No enemy firing behavior or cadence changed.
- No protected recording changed.
- No headless-player implementation started.
- No interactive game launched.
- No commit created.
- No push performed.

## 27. Next step

Proceed to a separately authorized Milestone 2 implementation focused on a fixed-seed Level 1 proof of concept with Super Zapper disabled. Manual acceptance is not requested by this investigation.

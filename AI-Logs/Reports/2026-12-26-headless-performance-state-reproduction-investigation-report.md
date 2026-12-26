# Headless Performance and Deterministic Level Reproduction Investigation

## A. Executive findings

Status: **READ-ONLY INVESTIGATION PASS**.

1. **Ten-minute preparation delay:** the existing headless runner itself starts
   directly in `Program` before Raylib, audio, rendering, or input setup. A
   fresh Release build measured 7.462 seconds. Available AI-Logs do not contain
   a measured Copilot preparation trace, so the reported ten minutes cannot be
   reconstructed or attributed to particular steps. Source discovery and
   repeated build/report work are plausible explanations, but not established
   causes. The repository has sufficient implementation, but not one obvious
   README/help quick-start for the headless adaptive command.
2. **Three-second versus 50–60-second campaign time:** the historical
   2.983–2.998-second values were averages for 1→96 campaigns at an earlier
   accepted controller revision. The comparable 1→99 historical seed-4225 run
   was 7.611 seconds. Later controller work added about 1,000 lines of
   prediction, route validation, proactive escape, and safety evaluation.
   Current seed-220 1→99 execution measured 70.107 seconds for 147,544 ticks,
   approximately 2,105 ticks/second. The slowdown is therefore real for the
   current policy, but the original three-second average and the newer run are
   not equivalent workloads or controller revisions.
3. **Cross-level state:** one `System.Random` instance, score, lives, global
   counters, the adaptive policy object, policy metrics, and controller
   telemetry persist. Each fresh level replaces the `Level` and its actor
   population, resets its clocks/ledgers/timers, resets the Blaster position,
   restores two Zappers, and clears shots/projectiles. Controller maneuver
   state has state-dependent clearing rather than one explicit level-boundary
   reset.
4. **Smallest reliable Level 87 reproduction:** use the existing deterministic
   input-recording/playback model, record the full adaptive campaign from Level
   1, and add a visible playback boundary fast-forward so the game reconstructs
   to a selected tick before opening/continuing visibly. Same-seed direct
   Level 87 startup is insufficient. A fresh level-entry checkpoint is exact
   but larger because RNG and controller state must also be captured/restored.

No production code, tests, configuration, Git history, or recordings were
modified. No interactive game was launched. The paired prompt is
[2026-12-26-headless-performance-state-reproduction-investigation-prompt.md](../Prompts/2026-12-26-headless-performance-state-reproduction-investigation-prompt.md).

## B. Canonical headless command

After a fresh Release build:

```powershell
dotnet build TempestCSharp.slnx --configuration Release --no-restore
dotnet run --project src\Tempest.Game\Tempest.Game.csproj --configuration Release --no-build -- --headless-test-player --level 1 --lives 3 --test-player-seed 1235 --headless-timeout-seconds 300
```

For a changed source tree, omit `--no-build`; one incremental build is then
included automatically. A rebuild is not required before every unchanged run.

Supported behavior:

- `--headless-test-player`: required mode selector.
- `--level N`: supported start, 1 through 99. `--start-level` conflicts with
  this mode.
- No end-level option exists. The bounded runner's terminal boundary is Level
  99.
- `--test-player-seed N`: 0 through `int.MaxValue`; default 4225.
- `--lives N`: positive starting lives; default 3.
- `--headless-timeout-seconds N`: positive process wall-clock limit; default
  300 seconds. Separately, a run is bounded by 12,000 ticks per level and
  `12,000 * (100 - startLevel)` total ticks.
- Output is written to stdout. There is no implicit report/JSON recording file.
- The command uses normal damage, silent audio, and the production adaptive
  policy.

The mode is dispatched from
[`Program.cs`](../../src/Tempest.Game/Program.cs), parsed by
[`HeadlessAdaptivePlayerCli.cs`](../../src/Tempest.Game/Debug/HeadlessAdaptivePlayerCli.cs),
and executed by
[`HeadlessAdaptiveCampaignRunner.cs`](../../src/Tempest.Game/Debug/HeadlessAdaptiveCampaignRunner.cs).

## C. Preparation overhead

### Established facts

- The headless branch runs before Raylib window creation, audio-device setup,
  renderer setup, input polling, and target-FPS pacing.
- The executable is `src\Tempest.Game`.
- No test host is required for a normal headless adaptive CLI run.
- Current fresh solution build: **PASS**, 0 warnings, 0 errors, 7.462 seconds.
- The Release build generated no tracked source changes.
- The `--help` text explains visible Test Player use but does not show the
  complete headless command. `README.md` documents visible Test Player examples
  and nearby headless behavior, but the exact canonical CLI is easier to find
  in historical reports than in one primary quick-start.
- A fresh Copilot session therefore has to discover or search for the entry
  point, arguments, bounds, build configuration, and output meaning unless a
  prior handoff is available.

### Not established

There is no timestamped tool/session trace proving how the reported ten minutes
were spent. Repeated source discovery, report reading, build repetition,
temporary harness creation, or tool startup are hypotheses only. The reports
record execution results, not Copilot preparation phases.

### Smallest documentation improvement

Add one current README quick-start containing the canonical build-once/run-many
commands and list the mode in `--help`. This would reduce discovery time without
changing runtime behavior. It was not implemented.

## D. Execution performance

### Bounded current measurement

Configuration:

- Current `master` source at `4cb716ca4f8dc44095461c334626ee5d7197005d`.
- Release, existing project, no custom benchmark code.
- Seed 220, start Level 1, 3 lives, timeout 300 seconds.
- `dotnet run ... --no-build`.

Result:

```text
HEADLESS-ADAPTIVE-CAMPAIGN seed=220 start=1 outcome=CompletedThroughTerminalLevel ticks=147544 simulatedSeconds=2459.067 elapsed=70.107s level=99 highestLevel=99 score=1326861 lives=69 deaths=0
```

Throughput during the runner stopwatch interval:

- `147,544 / 70.107 = approximately 2,105 simulation ticks/second`.

Timing boundaries:

- 7.462 seconds measured solution build time.
- 70.107 seconds CLI-measured campaign step-loop time.
- Therefore a build-plus-run invocation in this session would be approximately
  77.6 seconds, excluding user-shell overhead between commands.
- The campaign stopwatch starts after construction of the
  `VisibleAdaptivePlayerController`; it excludes initial game/controller
  construction and is not a full-process timer.
- No Debug-versus-Release comparison was performed. Relevant historical and
  current campaign results are Release results.

### Historical comparison

| Evidence | Range | Ticks/workload | Recorded wall time | Approx. throughput |
|---|---:|---:|---:|---:|
| 2026-12-23 bounded archive | 1–96 | 44 completed campaigns; 6,577,685 total across the experiment | average 2.983 s/campaign | approximately 48,000–50,000 ticks/s |
| 2026-12-23 active source | 1–96 | 10,628,799 across 72 completed/one incomplete campaign | average 2.998 s completed campaign | same order |
| 2026-12-23 seed 4225 | 1–99 | 150,407 | 7.611 s | approximately 19,760 ticks/s |
| 2026-12-24 seed 220 | 1–99 | 148,353 | 65.642 s | approximately 2,260 ticks/s |
| Current seed 220 | 1–99 | 147,544 | 70.107 s | approximately 2,105 ticks/s |

The 2026-12-23 measurements are not equivalent to current runs:

- the approximately three-second values ended at Level 96 and used an older
  controller revision;
- the active-source experiment noted a concurrent 20-Hz firing default rather
  than the accepted 27.34375-Hz default;
- the newer measurements include Level 97–99 and later accepted survival
  refinements;
- seeds and trajectories differ.

However, the seed-4225 1→99 result versus the later 1→99 results demonstrates
that workload length alone does not explain the current order-of-magnitude
increase.

### Source-supported explanation

From commit `74381e745c9011a3d39567b91a55125b62b3fa32` to current HEAD, the
adaptive policy gained 999 lines in one accepted controller refinement commit.
The current per-tick path can construct:

- 220-update Flipper, Fuseball, Pulsar, pulse, and firing trajectories;
- 60-update safe-reachable-lane searches;
- projected collision/threat scans;
- repeated proposed-input survivability validation;
- Tanker cargo-release and Pulsar-cargo envelopes;
- proactive validated escape planning;
- up to 220-update Spiker attack simulations.

These allocations and nested prediction loops sit outside production simulation
and are development-only controller cost. They are the strongest current-source
explanation for the campaign cost. No profile was captured, so no exact fraction
of 70.107 seconds is assigned to an individual helper.

## E. RNG behavior

### Initialization and ownership

The headless controller constructs one seeded `System.Random` and passes it to
`TempestGame`:

- `VisibleAdaptivePlayerController` stores the seed and owns the campaign.
- `HeadlessAdaptiveCampaignRunner` repeatedly calls `Step()` on that same
  controller/game.
- `TempestGame` stores the injected `Random` in one private field.
- The same instance is used for every fresh level; no level reseed occurs.
- A fresh `Level` receives `NextRandomInclusive`, which closes over that same
  random instance.

Current random consumers include:

- production Level 99 effective-gameplay and tube selection;
- production Egg lane/direction selection;
- Egg approach/admission decisions;
- enemy/species-specific selections and movement parameters;
- Fuseball/Pulsar/Tanker/Flipper behavior choices;
- Flipper/Tanker/Spiker firing probability;
- ammunition and firing-timer values;
- game-over burst presentation.

The adaptive controller does not call randomness. It reads deterministic
snapshots and returns deterministic decisions for the same current state.

### Cross-level behavior

On natural progression, the random stream is not reseeded:

```text
new Random(seed)
    -> Level 1 construction and play consume values
    -> Level 2 construction and play continue the same stream
    -> ...
    -> Level 87 begins at the advanced stream position
```

On direct Level 87 startup with the same seed:

```text
new Random(seed)
    -> Level 87 construction is the first gameplay consumer
```

These two runs therefore diverge at the RNG ordering and values. They also
diverge for non-RNG reasons listed in the state inventory.

`System.Random` does not expose a project-supported state snapshot API, and
this code currently records only the original seed. Consequently RNG-state
restoration is not available without a cloneable/custom random wrapper or a
serialized equivalent.

## F. Inherited state inventory

| State | Natural level entry | Direct-level start | Owner/reset point |
|---|---|---|---|
| Random stream | Preserved and advanced | Starts from the original seed | `TempestGame` random field; never reseeded by `InitializeFreshWave` |
| Lives | Preserved, including bonus/threshold awards | Starts at CLI lives | `Player`; changed by death and bonuses |
| Score | Preserved | Starts at 0 in current Test Player | `ScoreSystem` |
| Bonus-life threshold count | Preserved | Recomputed from initial score | `ScoreSystem` |
| Blaster lane/position | Reset to level configuration | Same fixed reset | `InitializeFreshWave -> ResetPlayerPosition` |
| Blaster depth | Reset to 400 | Reset to 400 | `Player.ResetPosition` |
| Active shots and enemy projectiles | Cleared | Start empty | `InitializeFreshWave` |
| Shot reload state | Reset to initial ready value | Same | `shotTimer = 4` in `ResetPlayerPosition` |
| Super Zapper | Reset to 2 charges and no flash | Reset to 2 | `SuperZapper.Reset` |
| Score/life animation | Reset per wave/tube | Start reset | `BonusLifeTubeColorAnimation`; `InitializeFreshWave` |
| Current enemies/Eggs/ledgers | Rebuilt for the new level | Built for direct config | New `Level` construction |
| Spikes | Fresh level-configured Spikes | Same | `Level.Reset` |
| Firing opportunity scheduler | Reset but enabled for new level | Starts reset | `InitializeFreshWave` |
| Pulse phase/oscillator | Reset for new level | Starts from level config | `InitializeFreshWave` |
| Persistent simulation update | Continues incrementing | Starts at 0 | `TempestGame.simulationUpdate`; only `ResetGame` resets it |
| Controller global tick | Continues | Starts at 0 | `VisibleAdaptivePlayerController.Ticks` |
| Controller per-level tick | Reset after detected level change | 0 | `VisibleAdaptivePlayerController.levelTicks` |
| Controller policy and metrics | Same policy object persists | New policy | `AdaptiveOffensivePlayerPolicy` |
| Active target/maneuver state | Not explicitly cloned/reset at transition; state handling clears or invalidates stale plans | Starts empty | Policy private fields and public maneuver properties |
| Recent decision telemetry | Rolling history persists unless displaced | Empty | `VisibleAdaptivePlayerController.telemetryHistory` |
| Death events | Persist for the run | Empty | `VisibleAdaptivePlayerController.deathEvents` |
| Last snapshot/input | Replaced on every step | None until first step | `VisibleAdaptivePlayerController` |
| OS/gamepad input edges | Not part of headless campaign | Not part of headless campaign | Headless runner supplies policy input directly |

The level-completion flow awards any applicable score/life before constructing
the new wave. The fresh `Level` consumes its initial random values, then the
Blaster and level-local runtime fields reset. Destroyed/previous-level actors
do not carry into the new level.

## G. Blaster starting lane

1. **Does it begin each level in a fixed lane?** Yes. Current production
   configurations use the canonical initial lane 7 and position 0.5. Repeated
   configurations resolve the same canonical shape metadata.
2. **Does the lane carry from the previous level?** No.
3. **Can the exit/approach sequence determine it?** No. Exit movement changes
   lane and depth, but `InitializeFreshWave` then calls
   `ResetPlayerPosition` with the new configuration's fixed lane/offset.
4. **Does direct-level initialization differ naturally?** Not for initial
   Blaster lane, offset, or depth. Both use `InitializeFreshWave`.
5. **Can a different starting lane change decisions?** The controller takes
   player lane directly from the snapshot and uses it for routes, targets,
   threats, adjacent-lane choices, and Zapper targeting. Source behavior
   therefore demonstrates that lane is decision input. A specific Level 87
   trajectory difference was not measured in this investigation.

Thus the Blaster's exit lane is **not** the explanation for direct-versus-natural
divergence. RNG state, score/lives, and controller history are the important
inherited differences.

## H. Reproduction alternatives

### Option A: RNG-state restoration

Result: **insufficient by itself**.

Restoring only the original seed does not put the stream at the Level 87 entry
position. Restoring the advanced RNG stream solves only random sequencing. A
direct Level 87 run would still begin with direct-start score/lives and a new
controller, while the natural campaign may enter with bonus lives, accumulated
score, policy counters, maneuver/private previous-life state, controller tick
history, and other campaign counters.

If the exact failure depends only on production simulation state after level
construction, RNG plus the inherited player/campaign/controller state may be
enough. No current API can save or restore it.

### Option B: Level-entry checkpoint

Result: **exact, but not the smallest current path**.

A simulation-only checkpoint at the Level N boundary should include:

- effective Level configuration, including random Level 99 resolution;
- cloneable RNG state;
- score and score-threshold accounting;
- lives;
- global simulation/controller tick metadata;
- controller `AdaptiveOffensivePlayerPolicy` private state and metrics;
- pending campaign-only completion bonus state if applicable;
- enough level construction state to reproduce fresh Eggs/ledgers exactly.

It need not serialize rendering, Raylib, audio buffers, or OS input. Capturing
immediately before `InitializeFreshWave` may reduce the actor graph, because
the preceding level runtime is discarded and the new level can be rebuilt.
Capturing after entry requires all mutable actors/ledger/timers or a custom
restore path.

Advantages:

- direct deterministic continuation at Level 87;
- supports resuming the adaptive policy, not just replaying recorded inputs;
- bounded, render-independent debugging.

Limitations:

- `System.Random` state must become cloneable;
- controller checkpoint/cloning must cover private mutable fields;
- schema/versioning is required;
- exact fresh-level construction consumes random values and must be ordered
  correctly;
- larger validation surface than input replay.

### Option C: Recorded-input playback

Result: **smallest reliable approach with existing infrastructure**.

The existing format stores:

- original seed;
- production starting level/lives;
- rim speed, firing cadence, Pulsar/other startup metadata;
- bonus-life interval;
- every executed `PlayerInput` and restart edge, in tick order.

Starting from Level 1, replaying that full stream reconstructs the same game
state without serializing actors or RNG state. It avoids exposing `Random`
internals. The existing playback session also supports exact boundaries and
reconstruction to prior boundaries.

Exact-input playback has two important limitations:

1. It cannot be sliced to direct Level 87 without a separate state checkpoint;
   input frames from Level 87 assume the natural inherited state.
2. It preserves the executed decisions, not a rerunnable copy of the adaptive
   policy state. The adaptive controller is no longer consulted during
   playback.

For observing a known death, exact-input replay is preferable: it removes policy
re-evaluation as a second variable. For continuing adaptive decisions, a full
checkpoint is required.

The recording does not currently encode a source/policy fingerprint, so replay
determinism should be validated under the source revision that generated it.

## I. Recommended implementation plan

Do not implement a broad gameplay-state serializer first.

### Minimal maintainable workflow

1. **Headless recording**
   - Permit a headless campaign to capture executed frames through the existing
     `PlayerInputRecorder`.
   - Keep `--headless-test-player --record-gameplay <file>` separate from the
     visible mode and preserve atomic/non-overwrite behavior.
   - Continue writing the death summary with global/level tick.
2. **Boundary fast-forward**
   - Add a visible `--playback-file <file> --boundary N`-style startup path.
   - Use `GameplayPlaybackSession.RunToBoundary` or
     `ReconstructToBoundary` before the visible loop begins.
   - Start visible playback at `N - leadTicks` so Neal can observe the event
     itself, then continue through exact recorded frames.
3. **Repeatable inspection**
   - Preserve existing pause/step controls.
   - Reconstruct from startup for backward/repeat seeks using the existing
     deterministic mechanism; no mutable snapshots are needed.
4. **Optional later checkpoint**
   - Implement only if Neal explicitly needs to resume the adaptive controller
     from the level boundary rather than replay exact recorded input.
   - Introduce a small cloneable RNG abstraction and a simulation/controller
     checkpoint DTO at that point.

Expected locations:

- [`HeadlessAdaptivePlayerCli.cs`](../../src/Tempest.Game/Debug/HeadlessAdaptivePlayerCli.cs)
- [`HeadlessAdaptiveCampaignRunner.cs`](../../src/Tempest.Game/Debug/HeadlessAdaptiveCampaignRunner.cs)
- [`VisibleAdaptivePlayerController.cs`](../../src/Tempest.Game/Debug/VisibleAdaptivePlayerController.cs)
- [`PlayerInputRecorder.cs`](../../src/Tempest.Game/Systems/PlayerInputRecorder.cs)
- [`GameplayPlaybackSession.cs`](../../src/Tempest.Game/Debug/GameplayPlaybackSession.cs)
- [`Program.cs`](../../src/Tempest.Game/Program.cs)
- focused headless/playback tests

Validation strategy:

- same seed/source produces identical full campaign result and death tick;
- headless playback to the death boundary matches captured state;
- visible playback fast-forward reaches exactly the requested boundary;
- repeated reconstruction reproduces the same frames and inputs;
- fixed earlier accepted recordings remain unchanged;
- existing direct-level startup and campaign progression contracts remain
  passing.

Manual acceptance remains required for the visible event presentation and
whether the workflow is practical. The recommended change is development-tool
scope and must not alter production gameplay or timing.

Main regression risks:

- source changes invalidating an older recording despite matching seed;
- confusing boundary tick semantics by one frame;
- accidentally saving partial files on failure/quit;
- coupling playback startup to rendering/audio;
- adding checkpoint state that silently omits private controller or RNG state.

## J. Unresolved questions

1. The exact internal allocation of the ten-minute Copilot preparation period
   is unavailable from current logs.
2. The contribution of each predictive policy helper to the 70-second runtime
   requires a separate bounded profiler pass if optimization is later
   requested.
3. For a generic level-87 snapshot, the project has not selected a serialized
   random-state representation or a checkpoint versioning policy.
4. It is not established whether Neal wants the visible session to replay exact
   recorded inputs or resume adaptive decision-making. This choice determines
   whether fast-forward recording playback or a true checkpoint is required.

## K. Validation and repository disposition

Automated/source validation:

- Fresh Release build: **PASS**, 0 warnings, 0 errors.
- Bounded current headless campaign: **PASS**, completed through Level 99 in
  70.107 seconds.
- No test suite was run because this task requested source analysis and one
  bounded performance measurement; no implementation changed.
- No recording, screenshot, image, video, MAME, or interactive launch was
  performed.

Repository:

- Starting branch: `master`, tracking `origin/master`.
- Starting HEAD: `4cb716ca4f8dc44095461c334626ee5d7197005d`.
- Tracked worktree and index were clean at start.
- Pre-existing unrelated untracked `.cursor/`, AI-Logs, test-result, and local
  material was preserved.
- Only the required prompt/report files were created.
- No staging, commit, or push occurred.

**Manual acceptance:** not requested for this investigation. Implementation is
blocked pending Neal's review and authorization.

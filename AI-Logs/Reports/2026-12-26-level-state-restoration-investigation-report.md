# Deterministic Level-State Restoration Investigation

## Executive summary

**Conclusion: CONDITIONALLY FEASIBLE.**

Tempest can reproduce a high-level campaign death without visibly executing
the preceding levels, but an exact launch cannot be implemented by direct
startup at the death level with only the original seed. The game RNG has
advanced, score/lives and global simulation state have changed, and the
adaptive policy retains nontrivial decision state across level transitions.

The smallest reliable live-adaptive approach is **Approach C: headless
reconstruction with the existing controller and game instances, followed by
visible continuation from the requested level entry**. It reuses the existing
fixed-step production simulation, consumes the same seeded randomness, retains
the same `AdaptiveOffensivePlayerPolicy`, and avoids a snapshot format. Current
evidence indicates a full Level 1 through Level 99 reconstruction can take
roughly one minute on the observed workstation class, with actual duration
depending on controller workload and machine speed. This is a startup delay,
not visible earlier-level replay.

Approach D is the best fallback when exact recorded playback of the original
death is sufficient: the Milestone 2 input recording can reconstruct the
original `TempestGame` boundary headlessly and then continue only the recorded
tail visibly. It does not preserve a live adaptive policy object and therefore
does not by itself satisfy "continue recomputing adaptive decisions" after the
restored boundary.

**Disposition:** implementation is ready for Neal's authorization, subject to
the same-source/configuration condition and a focused level-entry
determinism validation.

## Starting state and scope

- Baseline HEAD: `3c90bd92999990469ae0d0cc3aed6de561cfa0c6`
  (`Close out accepted independent headless campaign runner`).
- Branch/tracking: `master` / `origin/master`.
- The investigation included current unstaged Milestone 2 source and tests.
- No stage, commit, push, production edit, or test edit was performed.
- Required AI-Logs prompt/report files are the only repository additions from
  this investigation.
- Unrelated tracked and untracked files were preserved.
- No visual assets, protected scratchpads, full campaigns, seed sweeps, or
  interactive game launches were used.
- Accepted production range remains Levels 1-99; Level 99 is terminal for
  bounded campaign testing.

## Current architecture evidence

### Campaign and controller ownership

`HeadlessAdaptiveCampaignRunner.Run` creates one
`VisibleAdaptivePlayerController`, optionally attaches one
`PlayerInputRecorder`, and repeatedly calls `controller.Step`.
The runner therefore already uses the adaptive controller and normal production
simulation; it does not maintain a separate headless game model.

Relevant source:

- `src/Tempest.Game/Debug/HeadlessAdaptiveCampaignRunner.cs`
- `src/Tempest.Game/Debug/HeadlessCampaignSessionRunner.cs`
- `src/Tempest.Game/Debug/VisibleAdaptivePlayerController.cs`

`VisibleAdaptivePlayerController` owns:

- one `TempestGame`;
- one `AdaptiveOffensivePlayerPolicy`;
- global tick count;
- level-relative tick count;
- original seed and starting metadata;
- telemetry and outcome tracking.

Each `Step` captures an `AdaptiveOffensiveSnapshot`, asks the policy for one
input, applies playback gating, executes `TempestGame.RunOneStep`, then checks
level/outcome boundaries. Recording before simulation preserves a failing
input if the update throws.

### Fixed-step simulation

`TempestGame.RunOneStep` is the shared fixed-step entry point. The visible
game calls it either directly or through
`VisibleAdaptivePlayerController.Step`; headless campaign execution calls the
same controller step. Presentation speed selection controls how often the
visible loop runs; it does not alter a simulation update.

`GameplayPlaybackSessionTests.PlaybackBoundaryStateIsIndependentOfInteractiveSpeedSelection`
protects fixed boundary equivalence across interactive speed choices.

### Level-entry behavior

Natural progression occurs in
`TempestGame.CompleteSuccessfulExit`:

1. the current level's completion bonus is considered;
2. the terminal boundary is checked;
3. the next production configuration is passed to
   `InitializeFreshWave(beginApproach: true)`.

`InitializeFreshWave` constructs a new `Level`, resets the wave's active enemy
objects, firing scheduler, pulses, Super Zapper, player position, shots, death
presentation, exit state, and wave ledgers. It intentionally does **not**
reset:

- the single `Random` stream;
- score;
- remaining lives;
- global `simulationUpdate`;
- the controller policy object;
- campaign startup and terminal configuration.

The new level begins in `LevelState.Approach`. Enemy gameplay remains fresh
and begins after the approach, while player movement is allowed during the
transition.

Consequently, the exact requested restoration point is the tick boundary
immediately after `VisibleAdaptivePlayerController.Step` observes the
displayed level changing. That boundary includes the fresh target-level
approach state.

## Randomness and determinism

### Production RNG

`TempestGame` owns a single mutable `System.Random`. The startup constructor
creates it as `new Random(startupConfiguration.RandomSeed)`, and gameplay
consumers receive `NextRandomInclusive` through the level, enemy firing, wave
selection, and level-99 effective-configuration path.

The production `Level` receives `TempestGame.NextRandomInclusive`; the
`Random.Shared` fallback in `Level` is not selected by the normal production
game constructor. Normal direct/campaign gameplay therefore uses one seeded
stream.

Important implications:

- Reusing the same seed at a later direct level starts a **new** RNG stream.
- Direct startup consumes values only for that level's initialization and
  cannot recover the original inherited RNG position.
- `System.Random` does not expose a supported portable state export for this
  path. A checkpoint would need either a custom stateful PRNG abstraction or
  history replay to recover the position.
- Level 99 is especially sensitive because its effective configuration is
  resolved through `NextRandomInclusive` during fresh-wave initialization.

### Controller determinism

The policy uses snapshot state, deterministic ordering, and explicit counters;
it has no clock or external input dependency. Existing tests compare two
controllers with the same seed/configuration and assert stable outcome, ticks,
lives, and score for bounded samples. Milestone 2 also verifies that adding
recording does not change adaptive inputs or game state, and that replaying
the recording reproduces Level, score, lives, lane, and position.

Current evidence supports deterministic fixed-step trajectories for the same
source revision and input boundary. It does not prove cross-runtime or
cross-source byte-for-byte reproducibility.

### Headless versus visible randomness

Headless and visible adaptive execution use the same controller and game
constructor. The audio sink differs, but audio methods do not supply gameplay
randomness or controller decisions. A silent reconstruction can therefore
advance the same simulation and later switch the audio sink, provided the
rendering or audio layer is not allowed to provide additional simulation
inputs.

This is the key compatibility condition for Approach C.

## Minimum restoration state

### Essential persistent state for exact continuation

At the precise fresh-level entry boundary, exact continued adaptive gameplay
requires:

1. **Seeded RNG state after target-level initialization**
   - A seed alone is insufficient.
   - For reconstruction, retaining the existing `TempestGame` provides this
     without exposing random state.
2. **Score and remaining lives**
   - Score is retained across waves.
   - Lives include prior deaths and bonus-life awards.
   - The score system's awarded bonus threshold can be reconstructed from
     score plus the configured bonus-life interval, but reconstruction is
     simpler by retaining the existing object.
3. **Effective current-level identity and initialization**
   - This includes any random Level 99 resolution and the original
     start/terminal campaign configuration.
4. **Global simulation/controller time**
   - The game `simulationUpdate` persists.
   - Controller `Ticks` is included in snapshots and decision-plan diagnostics.
   - Level-relative time is reset on the displayed-level change, but it is
     not the sole controller clock.
5. **Adaptive policy decision state**
   - `selectedTargetIdentity`;
   - `completedTankerIdentity` and lane;
   - `previousLives`;
   - active ordinary maneuver, including route/index/stage/planned and
     committed shots/absolute tick data;
   - active open-rim defense maneuver;
   - active exit-route plan until the policy clears it;
   - policy counters that are not usually decision inputs but are persistent
     controller state.
6. **Target-level boundary state**
   - `LevelState.Approach` and the newly constructed transition model;
   - terminal Level 99 campaign boundary;
   - original startup level/lives/configuration and source revision.

### Reconstructible state

At the beginning of a newly initialized level, the following can be derived by
calling the normal production transition logic and do not need a snapshot
format:

- tube geometry and canonical/effective level configuration;
- initial active Egg count and release ledger;
- reserve enemy identity supply;
- configured starting Spikes;
- empty runtime actor/projectile lists;
- reset Super Zapper charges;
- reset player lane, position, depth, shot capacity, and shot timer;
- reset pulse/firing scheduler state;
- fresh level approach model and transition presentation state.

Running the normal prefix to the transition is safer than duplicating these
rules in a restorer.

### Irrelevant presentation and history state

These are not required to reproduce future simulation:

- renderer objects and viewport calibration;
- audio buffers/device state;
- historical screen contents;
- death telemetry history and result JSON;
- `GameplayStateSummary`, which is intentionally diagnostic and bounded;
- campaign wall-clock timing and session files.

Historical audio events must not be replayed. The reconstructed game should
retain a silent sink until the visible session takes ownership.

### Unresolved dependencies

The policy has **no explicit level-change reset**. At its next call during a
new level's approach, it may continue or abandon an active maneuver after
examining the new snapshot. Enemy identity values are level-local and can
overlap, so code analysis alone does not prove that stale maneuver state is
always irrelevant at the transition.

This is not a blocker for Approach C because the same policy survives exactly
as it did in the original run. It is a blocker for claiming that a fresh
policy plus exact game replay is equivalent to the live adaptive campaign.

## Alternative comparison

| Approach | Deterministic reliability | Complexity / maintenance | Runtime and storage | Assessment |
| --- | --- | --- | --- | --- |
| **A. Fresh direct-level start** | Low. Fresh RNG, score, lives, policy, global time, and approach state differ from a natural campaign. | Low; already exists. | Immediate; no additional storage. | Useful for isolated level tuning, not original-death reproduction. |
| **B. Level-entry checkpoint** | Potentially high if every required state is explicitly modeled. | High. `System.Random` and policy/game private state need supported serialization or capture. Ongoing maintenance as entities and policies evolve. | Constant restoration time. Storage could be small at level entry, but a new durable schema/versioning burden is required. | Technically possible but disproportionate to the current requirement. |
| **C. Headless reconstruction** | Highest for live adaptive continuation because it retains the original game, RNG, and policy instance and follows the normal transition. | Medium-small. Needs a stop-at-level-entry seam, silent/visible audio handoff, and CLI/status reporting. | Approximately 150k simulation updates to Level 99. Historical campaign evidence showed roughly 148k updates and about 65 seconds, with meaningful machine/controller variance. Memory is one normal controller/game; no recording required. | **Preferred.** Exact with the same source, configuration, seed, starting level/lives, and controller policy. |
| **D. Recorded-input reconstruction** | High for an exact recorded `TempestGame` trajectory and visible tail. Conditional for a newly recomputed adaptive policy, because policy state is absent. | Low-medium using `GameplayPlaybackSession.ReconstructToBoundary`; requires a level-entry locator and continuation mode. | Likely faster than recomputing policy plans because the prefix only applies validated inputs. Requires the existing full-input recording, currently large for high-level campaigns. | Best fallback for deterministic visible playback, not a live-adaptive checkpoint. |

## Recommendation

Use Approach C for a new launch mode such as:

`--visible-test-player --reproduce-level <N> --test-player-seed <seed>`

The launch should:

1. construct `VisibleAdaptivePlayerController` from the original seed,
   original starting level, original starting lives, original bounded/terminal
   configuration, and the normal adaptive policy;
2. use `SilentAudioEvents` during reconstruction;
3. run `Step()` until the game first enters displayed Level N and stop at the
   immediate post-transition boundary;
4. switch the existing `TempestGame` to the normal audio sink;
5. assign that same controller/game to the existing renderer and enter the
   visible loop at that exact boundary.

Do not reconstruct the target game, instantiate a fresh policy, or
reseed at Level N.

If a one-minute launch delay is operationally unacceptable, Approach D is the
smallest exact alternative **only if playback of the original recorded input
tail is accepted**. It should not be described as a live adaptive continuation
unless the controller state is also reconstructed.

## Expected reproduction accuracy and performance

- **Accuracy, Approach C:** exact deterministic continuation is expected for
  the same executable/source revision, original seed, original campaign start
  options, controller policy, and fixed-step configuration. It preserves
  inherited RNG, score/lives, transition, and policy state without a custom
  restorer.
- **Accuracy, Approach D:** exact game trajectory for the recorded input
  stream, subject to the same format/source assumptions; policy continuation
  is not reconstructed.
- **Level 99 performance:** historical evidence used approximately 148,353
  updates and 65.642 seconds for a Level 1-99 adaptive campaign
  (approximately 2,260 updates/second). Earlier and later observations show
  substantial wall-clock variation, so implementation should report progress,
  preserve a cancellation path, and not promise a hard startup duration.
- **Target level 83:** expected to be lower than the full Level 99 cost but
  still dominated by the adaptive planning performed through the preceding
  levels.

## Proposed implementation scope

### Required components

1. A reconstruction request model/CLI parser:
   - seed;
   - original starting level/lives;
   - requested reproduction level;
   - bounded campaign/terminal level;
   - optional progress output.
2. A small `VisibleAdaptivePlayerController` seam:
   - advance until the first requested-level entry;
   - reject missing, lower, skipped, or already-past targets;
   - stop only after the controller's level-change detection;
   - support replacing `SilentAudioEvents` with the visible audio sink.
3. A `Program` startup branch:
   - create the silent controller;
   - reconstruct before normal visible simulation;
   - reuse the controller and `controller.Game`;
   - keep the current visible step/render path unchanged after handoff.
4. Focused tests only; no gameplay or presentation changes.

### Expected file changes

- `src/Tempest.Game/Debug/VisibleAdaptivePlayerController.cs`
- `src/Tempest.Game/Program.cs`
- likely `src/Tempest.Game/Debug/DebugController.cs` for option parsing
- `tests/Tempest.Game.Tests/VisibleAdaptivePlayerTests.cs`
- a small CLI/parser test file if existing parser organization warrants it
- `README.md` for the new launch form
- new AI-Logs prompt/report pair for the implementation milestone

No recording schema change or production snapshot format is expected.

### Validation strategy

1. Unit contract:
   - same seed/start options, uninterrupted controller and reconstructed
     controller;
   - compare exact state at selected Level N entry.
2. State contract:
   - displayed level, level state/approach, score, lives, player position,
     Super Zapper, global tick, RNG-dependent level identity, and policy state.
3. Behavioral contract:
   - run both controllers for a fixed tail after entry and compare every
     executed input plus key gameplay outcomes.
4. Death contract:
   - use one bounded fixture seed with a known later-level death or a
     deterministic synthetic campaign fixture;
   - reconstruct to that level and verify the same death cause/tick/level.
5. Frozen behavior:
   - run applicable adaptive/campaign/playback regressions.
6. Fresh Release build and `git diff --check`.
7. No accepted recording should be regenerated to fit candidate output.

The validation must compare controller inputs after handoff, not only score or
level, because a fresh-policy launch could produce similar coarse state while
diverging tactically.

### Manual acceptance procedure

After automated validation:

1. run a real headless campaign with failure recording and record the seed,
   original starting level/lives, death level, and source revision;
2. launch the proposed visible reconstruction mode for that same seed and
   level;
3. confirm the visible session starts at the level's approach, not at the death
   frame;
4. confirm the adaptive Test Player follows the same tactical sequence and
   reproduces the death;
5. Neal performs final perceptual acceptance. Copilot must not launch the
   interactive game.

### Risks and unknowns

- Full reconstruction can take approximately a minute at a Level 99 target;
  startup progress/cancellation is required for usability.
- Exactness depends on using the same source revision and all gameplay
  configuration fields. A future policy change invalidates historical death
  reproduction unless the original revision is retained.
- A source-level proof does not establish that every controller transition is
  state-free. The same-instance design sidesteps this, but a test should verify
  the first several post-entry decisions and their resulting state.
- `IAudioEvents` replacement must not reset, duplicate, or feed simulation
  state. Only the sink reference should change.
- Bounded campaign terminal Level 99 semantics must be retained during
  reconstruction and visible continuation.

## Readiness

**Implementation ready: YES**, for an explicitly authorized, candidate
implementation milestone using Approach C.

No production behavior is known to require a persistent level snapshot.
Approach C is the smallest exact live-adaptive solution and directly reuses the
existing game/controller ownership model. Manual acceptance remains pending
until Neal verifies the known high-level death through the proposed visible
launch mode.

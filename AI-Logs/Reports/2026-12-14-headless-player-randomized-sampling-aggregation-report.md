# 2026-12-14 Headless Player Randomized Sampling and Aggregation

## 1. Executive status

**COMPLETE FOR MILESTONE 4**

The adaptive Level 1 headless test infrastructure now supports a bounded,
reproducible randomized seed sample, complete run accounting, compact per-run
records, descriptive aggregate metrics, independent replay, and shared-seed
A/B pairing. Existing fixed-seed and telemetry behavior remain intact.

## 2. Starting Git state

- Branch: `master`
- HEAD: `282992d4dee502192f92279a7fd30c0eb929cbd2`
- Subject: `Checkpoint enemy-firing candidate before headless-player work`
- Upstream: `origin/master`
- Local tracking: ahead `1`, behind `0`
- Pre-existing tracked changes:
  - `.gitignore`
  - `AI-Logs/Reports/2026-12-14-enemy-firing-pre-headless-player-checkpoint-report.md`
- Pre-existing untracked items include `.cursor/`, AI-Logs,
  screenshots, and `tests/Tempest.Game.Tests/TestResults/`.
- Protected `TEMP/`, `UserData/`, gameplay recordings, screenshots, videos,
  and ROM/reference assets were not modified or used.

## 3. Firing checkpoint

Explicit confirmation: checkpoint
`282992d4dee502192f92279a7fd30c0eb929cbd2`
remained the unchanged gameplay base.

No enemy-firing production source, firing default, `--enemy-firing-hz`
behavior, projectile capacity, RNG ordering, or global simulation timing
changed.

## 4. Exact files changed

Added:
- `AI-Logs/Prompts/2026-12-14-headless-player-randomized-sampling-aggregation-prompt.md`
- `AI-Logs/Reports/2026-12-14-headless-player-randomized-sampling-aggregation-report.md`
- `tests/Tempest.Game.Tests/HeadlessPlayerMilestone4Tests.cs`

Modified:
- `tests/Tempest.Game.Tests/HeadlessLevel1PlayerTests.cs`
  - Added deterministic player-death counting to `AdaptiveRunResult`.
- `tests/Tempest.Game.Tests/HeadlessPlayerMilestone3Tests.cs`
  - Marked ambiguous enemy-firing actor attribution as unknown.
  - Added direct A/B execution from a shared generated-seed list.

No production source file was changed.

## 5. Randomized seed-generation design

`AdaptiveGeneratedSeedSet.Generate` is a reusable test-project component.
It initializes `System.Random` explicitly with the sampling seed and consumes
only that generator to produce gameplay seeds. It never consumes
`Random.Shared`, the Tempest gameplay RNG, or the player policy RNG.

The sampling seed and gameplay seed are separate values:

- Sampling seed: controls ordered generation of the candidate gameplay-seed
  set.
- Gameplay seed: passed directly to `GameplayStartupConfiguration.RandomSeed`
  and used by the production simulation.

## 6. Seed ranges and reproducibility

- Sampling seed range: `0` through `int.MaxValue`.
- Gameplay seed range: `0` through `int.MaxValue`.
- Unique gameplay seeds are preferred within a batch.
- The duplicate policy is `RejectAndRegenerate`: duplicates from the sampling
  sequence are skipped and regenerated deterministically.
- Seed order is significant and retained in the result report.
- Reproducing a seed set requires the same sampling seed and run count.
- Sampling failure after 128 attempts per requested seed throws a visible
  failure instead of returning an incomplete sequence.

## 7. Duplicate-seed policy

Each generated gameplay seed is added to a set before admission. Duplicate
results are skipped without replacement; the sampling sequence remains
ordered and can be replayed. The implementation does not silently return
fewer seeds than requested.

## 8. Randomized scenario representation

`AdaptiveRandomizedExperimentScenario` composes:

- existing `AdaptiveLevelScenario`;
- `AdaptiveSamplingConfiguration`;
- sampling mode;
- per-run execution timeout;
- overall experiment timeout.

The existing scenario still carries Level, policy profile, tick limit,
starting lives, rim speed, invincibility diagnostic, Zapper policy, and
enemy-firing opportunity cadence.

## 9. Multi-run execution architecture

`AdaptiveRandomizedExperimentRunner`:

1. Generates the complete seed set.
2. Constructs a fresh `AdaptiveLevelScenario` for each seed.
3. Constructs a fresh `AdaptiveHeadlessRunHarness`.
4. Constructs a fresh `CompletionFocusedLevel1Policy` per runner invocation.
5. Constructs a fresh actor observer per run.
6. Executes the real `RunOneStep` fixed-step simulation.
7. Retains the result or classifies an infrastructure failure.
8. Continues until complete or an overall/per-run bound is reached.

Mutable simulation, player policy, observer, and telemetry state are not
shared between runs.

## 10. Per-run and overall bounds

- Every run retains the existing positive 30,000-tick default scenario bound
  unless the scenario supplies another positive tick bound.
- Per-run wall-clock timeout: 10 seconds in the sample scenario.
- Overall experiment wall-clock timeout: 300 seconds in the sample scenario.
- Requested-run maximum: 10,000.
- Telemetry retains only compact event streams and run-level results.

## 11. Complete population accounting

The report exposes:

- requested run count;
- generated seed count;
- attempted run count;
- Completed count;
- GameOver count;
- Timeout count;
- infrastructure failure count;
- missing run count;
- total accounted-for runs.

The total equals attempted runs plus missing runs. An infrastructure failure
is recorded in attempted runs but never included as a gameplay outcome.
Unattempted seeds remain missing rather than being silently dropped.

## 12. Outcome and infrastructure-error classification

Gameplay outcomes remain `Completed`, `GameOver`, and `Timeout`.
Infrastructure exceptions are `InfrastructureFailure` records that retain
the seed, elapsed time, and exception classification/message. Per-run wall
timeouts are also infrastructure failures. Early overall timeout marks the
experiment `PARTIAL` and leaves remaining runs missing.

## 13. Aggregate metrics and denominators

The reusable aggregate excludes infrastructure failures from gameplay
statistics and uses every valid `Completed`, `GameOver`, and `Timeout`
result as an ordinary gameplay run.

Aggregates include:

- completed/game-over/timeout counts and percentages;
- average, minimum, maximum, and median ticks;
- average and median score;
- average final lives;
- total and average player deaths;
- total Super Zapper activations;
- total simulation ticks;
- wall elapsed and approximate aggregate throughput.

Outcome percentages use valid gameplay-result count as denominator.
Infrastructure failures and missing runs are reported separately.

## 14. Empty and undefined statistics

With no valid gameplay results, tick and score aggregates are `null`/unavailable
and percentages are zero. Median calculation also reports unavailable for an
empty sample. No aggregate uses `NaN` or `Infinity` for an undefined sample.

## 15. Deterministic randomized-experiment repeat

A focused test ran two fresh 4-run experiments with identical sampling
configuration and confirmed:

- identical ordered gameplay seeds;
- identical per-seed terminal outcome;
- identical ticks, lives, score, state, displayed level, and deaths;
- identical aggregate Completed, GameOver, Timeout, and average values.

Elapsed wall-clock timing and throughput remain intentionally nondeterministic
and were excluded from equality assertions.

## 16. Individual generated-run reproduction

A selected seed from a fresh randomized experiment was rerun independently
with the same scenario, policy, tick limit, firing cadence, mortality mode,
and Zapper policy. The replay matched outcome, ticks, lives, score, final
state, and displayed level.

## 17. Fixed seed-bank regression

- Seed `4225` remained `Completed`.
- Seed `1981` remained `GameOver`.
- No seed was retried or replaced.
- Fixed seed-bank execution and the Milestone 3 runner remain functional.

## 18. A/B shared-seed compatibility

Milestone 3 fixed-seed pairing remains intact. A direct
`AdaptiveABExperimentRunner.Run(IReadOnlyList<int> gameplaySeeds, ...)`
overload creates one scenario entry per shared seed and applies variant
configuration independently. A randomized 2-seed pairing test confirmed
that both variants received the same ordered seed set.

No enemy-firing A/B experiment or arcade-fidelity conclusion was performed.

## 19. Telemetry passivity

The `IAdaptiveRunObserver` path remains independent of `IAdaptivePlayerPolicy`.
Observer-enabled and observer-disabled gameplay tests remain deterministic.
Observers receive real post-step state and do not enter player decisions.

## 20. Actor attribution limitations

The existing Flipper-to-bullet correlation heuristic was not extended.
For `AdaptiveActorEventKind.EnemyFired`, source attribution is now explicitly
unknown/ambiguous (`Species = "Unknown"`,
`ActorId = "UnknownFiringActor:<lane>"`) and projectile identity is retained.
No ambiguous event is promoted to a confirmed actor-specific repeat shot.

## 21. Scenario metadata

The implementation retains and reports:

- scenario and policy identity;
- `CompletionFocusedLevel1` scenario method;
- starting Level 1;
- normal mortality / existing invincibility diagnostic;
- Super Zapper `Disabled`;
- effective enemy-firing opportunity cadence;
- tick limit and variant configuration.

Ordinary Milestone 4 samples used normal mortality and Disabled Zapper.

## 22. Actual small randomized Level 1 sample

- Sampling seed: `20261214`
- Requested runs: `20`
- Generated seeds: `56949186, 73466669, 1116720103, 1962781038,
  1605334660, 87293827, 485589603, 1403751779, 1836196131, 204861784,
  76821391, 1271696300, 1972256301, 2027129539, 1884832377,
  1084929230, 902277391, 106957686, 1172761880, 547405860`
- Attempted runs: `20`
- Completed: `12`
- GameOver: `8`
- Timeout: `0`
- Infrastructure failures: `0`
- Missing runs: `0`
- Completed percentage: `60%`
- GameOver percentage: `40%`
- Average ticks: `1333.25`
- Minimum ticks: `1093`
- Maximum ticks: `1651`
- Median ticks: `1221.5`
- Average score: `1680`
- Median score: `1687.5`
- Average final lives: `1.1`
- Total player deaths: `38`
- Average deaths per run: `1.9`
- Super Zapper activations: `0`
- Total simulation ticks: `26,665`
- Execution duration: approximately `103.1413 ms`
- Approximate aggregate throughput: `258,528.834` steps/second

This is a C# automated-player sample, not an arcade-fidelity measurement.

## 23. Focused test counts

- Milestone 4 class: `14` tests.
- Combined Milestone 2-4 headless set: `38` passed.
- Exact relevant headless/playback/input/Level 1 set:
  `112` passed, `0` failed.
- Fresh Release build: `0` warnings, `0` errors.

## 24. Relevant regression validation

The exact focused set covering:

- Milestone 2/3/4 headless classes;
- headless playback;
- playback session;
- gameplay input;
- Level 1 Flipper cap;
- Level 1 enemy-bullet rendering

passed `112/112`.

A broader accidental substring filter also matched unrelated Level 15 tests
and found five existing Level 15 Fuseball failures. It was not used as an
acceptance oracle and did not involve changed code. The task-specific exact
regression set passed.

## 25. Release build

Fresh non-incremental Release build result:

- Solution: `TempestCSharp.slnx`
- Result: succeeded
- Warning count: `0`
- Error count: `0`
- Time: `1.76` seconds

## 26. git diff --check

`git diff --check` passed with no whitespace errors.

## 27. Known limitations

- The aggregate is only as representative as the completion-focused Level 1
  policy and the fixed startup methodology.
- Wall-clock elapsed and throughput vary by host.
- Enemy-firing event actor identity remains unknown/ambiguous.
- Larger randomized samples are intentionally deferred.
- The infrastructure timeout is wall-clock bounded but does not cancel a
  currently executing synchronous simulation call.

## 28. Explicitly deferred

- authoritative Tanker/Spiker firing attribution;
- preserve-enemies policy;
- deliberate-death policy;
- invincibility experiments;
- harder-level policy;
- actual firing-cadence calibration;
- visible adaptive play;
- machine learning.

## 29. Recommended next milestone

Milestone 5 should add a production-authoritative enemy-firing event hook and
actor/lifetime accounting only after its scope is explicitly authorized.
Milestone 4 infrastructure can then provide a reproducible shared seed set for
the actual firing-cadence experiment without changing the policy or firing
defaults.

## 30. Explicit confirmations

- No interactive game launched.
- No gameplay recording was modified.
- No firing behavior or firing default changed.
- No production gameplay source changed.
- No files were staged.
- No commit was created.
- No push was performed.

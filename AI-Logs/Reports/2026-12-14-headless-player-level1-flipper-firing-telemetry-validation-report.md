# Level 1 Flipper Firing Telemetry Validation

## 1. Executive status

**VALIDATION COMPLETE**

The bounded Level 1 validation captured 17 real successful Flipper shots from
production gameplay, all with confirmed source actors. Historical shot counts
reconciled after every correlated projectile had disappeared. Fresh-start
repeatability and telemetry-on/off passivity passed. No gameplay or firing
behavior was changed.

## 2. Starting Git state

- Branch: `master`
- HEAD: `282992d4dee502192f92279a7fd30c0eb929cbd2`
- Subject: `Checkpoint enemy-firing candidate before headless-player work`
- Upstream: `origin/master`
- Tracking: 1 ahead, 0 behind
- No staged changes.
- Pre-existing tracked worktree modifications: `.gitignore`,
  `AI-Logs/Reports/2026-12-14-enemy-firing-pre-headless-player-checkpoint-report.md`,
  and `src/Tempest.Game/TempestGame.cs`.
- Pre-existing untracked work included `.cursor/`, prior AI-Logs, screenshots,
  the candidate telemetry source and headless-player tests, and
  `tests/Tempest.Game.Tests/TestResults/`. These were preserved. The existing
  tracked source edit and untracked candidate code were read as the current
  worktree authority and were not edited by this validation.

## 3. Scope and authority

This was validation only, not a gameplay implementation or acceptance task.
The current worktree, the preceding
[preservation-policy report](./2026-12-14-headless-player-flipper-telemetry-preservation-policy-report.md),
its paired prompt, and current repository instructions were reviewed. No prior
architectural investigation was repeated.

The user-provided prompt was preserved byte-for-byte at
[the paired prompt](../Prompts/2026-12-14-headless-player-level1-flipper-firing-telemetry-validation-prompt.md).

## 4. Exact files changed

- `AI-Logs/Prompts/2026-12-14-headless-player-level1-flipper-firing-telemetry-validation-prompt.md`
  - Exact copy of the supplied task.
- `AI-Logs/Reports/2026-12-14-headless-player-level1-flipper-firing-telemetry-validation-report.md`
  - This validation report.

No production source, tests, configuration, or gameplay recordings were changed.
A temporary diagnostic runner was created under the session files directory,
outside the repository, and removed after validation.

## 5. Level 1 scenario configuration

- Production level: 1, using the existing `CompletionFocusedLevel1Policy`
- Seed: `4225`
- Tick limit: `30,000`; the run completed after 1,095 ticks
- Mortality: normal; invincibility disabled
- Super Zapper: disabled
- Startup and simulation: existing fixed-step production game startup and
  input gates
- Requested/default firing-opportunity cadence: `27.34375 Hz`
- Result: `Completed`; 2 lives remaining; 1 player death; score 1,700
- The established seed `4225` produced ample evidence, so seed `1981` and other
  seeds were not attempted.

## 6. Authoritative firing-event mechanism

In the current [production Flipper firing path](../../src/Tempest.Game/TempestGame.cs),
the eligibility/height and delay checks, pressure roll, and capacity check
precede creation of an `EnemyBullet`. The game adds the created projectile to
the active bullet and collision collections, reloads the firing delay, and
then calls `RecordEnemyFired(flipper, bullet)`. The observer consumes that
source event and uses the actual actor reference; it does not guess from lane,
height, or proximity. All 17 recorded events had `ConfirmedSource=true`.

Ordinary and cargo Flippers are handled by this shared firing path. This
Level 1 scenario contained ordinary Flippers only; cargo-specific behavior was
not exercised or added.

The firing hook is after actual projectile allocation. An attempt, pressure
roll, or capacity rejection alone cannot become a successful-shot event.
Tanker and Spiker source hooks and actor-lifetime semantics were not modified.

## 7. Historical shot accounting and projectile correlation

All 17 successful shot events remained in the event/history records even
though none of their correlated projectiles remained active at run completion.
For every Flipper lifetime, the event count and ordered shot ticks matched the
history count (`historyMismatchCount=0`). Seventeen of seventeen correlated
projectiles were absent from the final active-projectile set.

## 8. Successful Level 1 Flipper events

Every event below was confirmed at the successful allocation path. All were
recorded at the scenario's requested `27.34375 Hz`; the event field reported
the scheduler's fixed-point effective rate of `27.343769073486328 Hz` (see
known limitations).

| Tick | Source actor / lifetime | Original/gameplay identity | Lane | Height | Projectile |
|---:|---|---|---:|---:|---|
| 64 | Flipper-0 / generation 0 | unavailable | 2 | 2 | EnemyBullet-0 |
| 115 | Flipper-1 / generation 0 | unavailable | 8 | 4 | EnemyBullet-1 |
| 152 | Flipper-0 / generation 0 | unavailable | 2 | 178 | EnemyBullet-2 |
| 188 | Flipper-2 / generation 0 | unavailable | 11 | 2 | EnemyBullet-3 |
| 260 | Flipper-1 / generation 0 | unavailable | 8 | 294 | EnemyBullet-4 |
| 281 | Flipper-2 / generation 0 | unavailable | 11 | 188 | EnemyBullet-5 |
| 321 | Flipper-3 / generation 0 | unavailable | 9 | 120 | EnemyBullet-6 |
| 330 | Flipper-4 / generation 0 | unavailable | 0 | 86 | EnemyBullet-7 |
| 356 | Flipper-5 / generation 0 | unavailable | 4 | 38 | EnemyBullet-8 |
| 436 | Flipper-7 / generation 0 | unavailable | 6 | 46 | EnemyBullet-9 |
| 488 | Flipper-5 / generation 0 | unavailable | 4 | 302 | EnemyBullet-10 |
| 523 | Flipper-9 / generation 0 | unavailable | 11 | 20 | EnemyBullet-11 |
| 562 | Flipper-8 / generation 0 | unavailable | 11 | 198 | EnemyBullet-12 |
| 694 | Flipper-10 / generation 0 | unavailable | 0 | 2 | EnemyBullet-13 |
| 782 | Flipper-10 / generation 0 | unavailable | 0 | 178 | EnemyBullet-14 |
| 821 | Flipper-12 / generation 0 | unavailable | 1 | 8 | EnemyBullet-15 |
| 892 | Flipper-13 / generation 0 | unavailable | 15 | 2 | EnemyBullet-16 |

`OriginalSlotId` is unavailable for ordinary Level 1 Flippers: ordinary Level 1
and Level 2 Eggs use `OriginalSlotId=-1`, and the observer only supplies an
ordinary Flipper gameplay identity when that ID is nonnegative. The observer
left identity unavailable rather than fabricating one. The physical key and
lifetime generation remain present in each event.

## 9. Per-seed Flipper distribution

For seed `4225`:

- Physical Flipper instances observed: **14**
- Fired zero times: **2**
- Fired exactly once: **7**
- Fired exactly twice: **5**
- Fired three or more times: **0**
- Total successful Flipper shots: **17**
- Confirmed repeat-fire physical actors: **5**
- Unknown-attribution firing events: **0**
- Fully observed lifetimes: **10**
- Interrupted/incomplete lifetimes: **4**
- Terminations: `DestroyedByPlayerShot: 10`;
  `PlayerDeathReconstructionInterrupted: 4`

The four reconstruction-interrupted lifetimes were marked incomplete, not
counted as complete observations. All observed Flipper lifetime generations
were generation 0; no same-physical-Flipper re-entry occurred in this sample.
No arcade-equivalent repeat-fire percentage is inferred.

## 10. Deterministic repeat

Two fresh seed-4225 runs matched:

- outcome, tick count, lives, deaths, and score;
- per-tick captured gameplay state and player input;
- the ordered Flipper firing-event and actor-lifetime event sequences;
- physical actor keys, lifetime generations, projectile keys, and termination
  classifications.

Both completed at tick 1,095 with 2 lives, 1 death, and score 1,700. Elapsed
wall-clock time was excluded.

## 11. Telemetry passivity

Equivalent fixed-seed runs were made with telemetry capture/observation enabled
and disabled. They matched exactly on:

- the captured gameplay RNG call/result sequence: **571 simulation-time calls
  in each run**;
- per-tick gameplay frames, including player state, Flipper state and shot
  delay, bullets, eggs, spikes, score, remaining enemies, reserve, and game
  state;
- ordered player inputs;
- outcome, ticks, lives, deaths, score, and final state.

The RNG wrapper observed calls after the normal seeded game startup. Startup
was identical in both runs; telemetry capture was enabled only after
construction. The external probe used existing production types and the
existing headless policy, snapshot, observer, and input-gate paths; it added
no production instrumentation.

## 12. Tanker/Spiker attribution and headless regressions

**PASS**: the focused combined headless-player regression run passed **58
tests**, with 0 failures and 0 skips. It covered the current Level 1/headless
foundation suite and Milestone 3, 4, and 5 tests, including source attribution,
historical projectile disappearance, actor lifetimes, deterministic runs,
telemetry passivity, and the Tanker/Spiker preservation scenario.

The cadence-variant A/B comparison tests were excluded to honor this task's
explicit prohibition on comparing `20 Hz` and `27.34375 Hz`. There is no
standalone Milestone 2-named test file; the existing Level 1/headless
foundation tests were included. The Level 1 playback-input-gate regression
`SharedPlaybackGatesSuppressInputDuringDeathAndExit` passed.

**PASS**: the separate selected production Flipper firing subset passed **14
tests**, including the production-level holdoff/capacity data cases, guaranteed
first Level 1 shot, projectile movement speed, pressure/capacity behavior, and
the height eligibility cutoff. This run overlaps tests in the 58-test run.

The historical `SuccessfulShotsRemainInHistoriesAfterTheirProjectilesDisappear`
test covers Tanker/Spiker sources; the Level 1 event probe independently
verified the same historical accounting for Flippers.

## 13. Level 7 interpretation

Zero Flipper shots in a particular Level 7 run is compatible with Neal's
ARCADE-OBSERVED Level 7 behavior: individual Flippers do not enter directly
from the bottom, but appear after Tanker release, often in the upper half of
the tube. Unless a Tanker is destroyed deep in the tube, released Flippers can
have little opportunity to fire before reaching the rim. A zero-shot Level 7
run alone is not evidence of a Flipper firing defect. This observation was not
extrapolated to other Tanker-bearing levels.

## 14. Release build and whitespace

- **PASS** — `dotnet build TempestCSharp.slnx --configuration Release --no-incremental --no-restore`
  completed with 0 warnings and 0 errors.
- **PASS** — final `git diff --check` and `git diff --cached --check` reported
  no whitespace errors. A direct trailing-whitespace scan of both new records
  also found no matches.

## 15. Known limitations and unresolved evidence

- This is one bounded Level 1 seed and is not an arcade repeat-fire rate
  estimate.
- No Flipper fired three or more times in this sample; no such count was
  required.
- Same-physical-Flipper lifetime-generation increments were not exercised;
  this run observed generation 0 only.
- Scenario configuration is exactly `27.34375 Hz`, while the firing-event
  cadence field reports `27.343769073486328 Hz`. The existing scheduler rounds
  its fixed-point increment and derives its effective `OpportunityHz` from
  that integer increment. This validation reports both values and does not
  change or recalibrate the scheduler.
- No 20 Hz comparison, broad seed search, campaign-profile run, or full
  unrelated solution test suite was performed.

## 16. Recommended next step

No telemetry or firing change is indicated by this validation. Treat the
Level 1 successful-shot attribution and history path as validated for this
bounded scenario. Any firing-cadence calibration or broader arcade sampling
requires a separate authorized task.

## 17. Explicit confirmations

- No interactive game launched.
- No gameplay recording or accepted campaign profile modified.
- No Flipper, Tanker, or Spiker firing behavior changed.
- No firing default or firing scheduler changed.
- No production or test source changed by this task.
- No commit made.
- No push made.

The new prompt and report remain uncommitted. All pre-existing worktree
modifications and unrelated untracked material remain preserved.

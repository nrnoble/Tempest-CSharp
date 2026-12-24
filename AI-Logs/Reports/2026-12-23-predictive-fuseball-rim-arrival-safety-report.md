# Predictive Fuseball Rim-Arrival Safety Report

## Executive Summary

Implemented time-aware Fuseball rim-arrival safety for the development-only
adaptive Test Player. Production Fuseball movement, collision, RNG, firing, and
progression were not changed.

The corrected seed-4225 Levels 1-99 campaign completed through terminal Level 99
with zero deaths in 150,299 simulation updates (2,504.983 simulated seconds).
The final CLI run completed in 8.476 seconds wall clock with score 1,296,950
and 84 lives. The repeated campaign test produced the same 150,299 updates,
score, lives, and zero-death outcome.

All three baseline deaths were classified as confirmed preventable controller
decisions after replaying a production-legal same-tick alternative.

**IMPLEMENTATION/INVESTIGATION PASS. MANUAL ACCEPTANCE: PENDING for Fuseball
rim-arrival safety.**

## Starting State and Scope

- Branch/upstream: `master` / `origin/master`.
- Starting HEAD: `0c3ae7d1d18c26d3ed1b831c0e324fbf70b92ade`.
- The worktree was materially dirty before this milestone. Existing tracked and
  untracked controller, production, test, documentation, `.cursor`, AI-log,
  recording, and asset work was preserved.
- Current accepted baseline: Levels 1-99, with Level 99 terminal.
- No production gameplay correction, Git staging, commit, push, interactive
  launch, image analysis, ROM inspection, MAME work, or worktree cleanup
  occurred.

## Production Fuseball Movement and Collision Facts

- `Lateral` advances `W` once every nine updates. On a lateral movement update,
  an unresolved random decision can preserve or change the current direction.
- At `W` 0/8, a movement that crosses a radial boundary changes lane and then
  selects an ordinary `Climbing` or `Descending` excursion, unless Hurry-Up
  forces `Climbing`.
- `Climbing` applies the configured speed, or twice that speed during Hurry-Up.
  The vertical-duration decision is redrawn during movement; continuation is
  possible only while the current state tick remains no greater than 75.
- A climbing Fuseball that reaches the rim with positive ordinary supply
  resumes lateral movement after the production endpoint handling. A
  zero-pending-supply terminal transition becomes `TerminalRimward` and is not
  a lateral rim collision.
- A Fuseball is collision-eligible only at rim depth 400 in `Lateral` state,
  with `W` 2-6, in the Blaster's exact lane.
- Production update order moves the Blaster before Fuseballs, updates
  Fuseballs, and then checks Flippers, Fuseballs, Pulsars, projectiles, and
  Spikes. The controller cannot escape on the same Fuseball collision evaluation
  after entering the lethal lane.

## Safety Prediction Design

The accepted `PredictTrajectory` midpoint path remains available for precise
offensive Fuseball targeting. Safety no longer treats that approximation as a
predicted RNG outcome.

The new read-only safety calculation:

1. Uses current lane, depth, `W`, state, `StateTicks`, direction-independent
   boundary alternatives, speed, Hurry-Up, and terminal-supply eligibility.
2. Does not call, inspect, clone, or manipulate the gameplay RNG.
3. Returns an earliest production-legal rim-collision tick for each relevant
   lane; unresolved choices use the optimistic/earliest safety branch.
4. Treats a known mandatory pre-rim reversal as unavailable for this climb.
5. Treats `TerminalRimward` as non-colliding with the rim-player rule.
6. Replaces the safety-bound state from a fresh production snapshot every
   controller update, so leaving the state later restores lane access.
7. Bounds all values to the existing 220-update prediction horizon.

The route planner, stationary-hold defense, rim-Flipper maneuver paths, Pulsar
exit routes, and other complete-route checks consume the same lane safety
predicate. Below-rim passage remains available until a possible collision
overlaps the Blaster's actual projected occupancy tick.

## Baseline Death Findings

### Level 79, tick 113401

- Fuseball original identity 23 occupied lane 4 at depth 400.
- Immediate state: `Lateral`, `W=1`, `StateTicks=8`, direction +1.
- The next production lateral update could produce `W=2`, making the held lane
  lethal before the controller acted.
- Production-legal alternatives:
  - move from lane 4 to lane 3: no same-tick death;
  - move from lane 4 to lane 5: no same-tick death.
- Classification: **confirmed preventable controller decision**.

### Level 95, tick 141971

- Fuseball original identity 3 was already in lane 4 at depth 400.
- Immediate state: `Lateral`, `W=2`, `StateTicks=8`.
- The controller moved from lane 3 into lane 4 while pursuing a Pulsar.
  Existing midpoint safety prediction allowed the lateral direction/random
  branch that moved this already-dangerous lane occupancy out of the sampled
  path.
- Production-legal alternative: remain in lane 3 for the update; no same-tick
  death.
- Classification: **confirmed preventable controller decision**.

### Level 99, tick 149790

- Fuseball original identity 21 occupied lane 8 at depth 400.
- Immediate state: `Lateral`, `W=1`, `StateTicks=8`, direction +1.
- The next production lateral update could produce `W=2` while the Blaster
  remained stationary.
- Production-legal alternatives:
  - move from lane 8 to lane 7: no same-tick death;
  - move from lane 8 to lane 9: no same-tick death.
- Classification: **confirmed preventable controller decision**.

## Implementation

Task-owned changes:

- `src/Tempest.Game/Gameplay/Fuseball.cs`
  - Added deterministic earliest-rim-collision bounds.
  - No gameplay update or collision behavior changed.
- `src/Tempest.Game/Debug/AdaptiveOffensivePlayer.cs`
  - Captures the safety bounds.
  - Applies them to complete-route and lane safety checks.
  - Evacuates a stationary Blaster on the first unsafe next update when a safe
    adjacent lane exists.
  - Preserves offensive targeting, route planning, Pulsar handling, exit, and
    Super Zapper policy.
- `tests/Tempest.Game.Tests/FuseballTerminalMovementTests.cs`
  - Covers deep below-rim passage, mandatory reversal, uncertain committed
    arrival, lateral lane drift, and terminal rimward exclusion.
- `tests/Tempest.Game.Tests/VisibleAdaptivePlayerTests.cs`
  - Covers unsafe future entry, stationary evacuation, and restored safe
    passage.
- `tests/Tempest.Game.Tests/AdaptiveDeathTelemetryTests.cs`
  - Protects the corrected seed-4225 campaign from Fuseball death regression.
- `AI-Logs/Prompts/2026-12-23-predictive-fuseball-rim-arrival-safety-prompt.md`
- `AI-Logs/Reports/2026-12-23-predictive-fuseball-rim-arrival-safety-report.md`

## Focused Validation

Fuseball prediction plus adaptive-player contracts:

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj `
  --configuration Release --no-restore `
  --filter "FullyQualifiedName~FuseballTerminalMovementTests|FullyQualifiedName~VisibleAdaptivePlayerTests" `
  --logger "console;verbosity=minimal" `
  --blame-hang-timeout 5m
```

Result: **PASS - 159 passed, 0 failed.**

Focused strategy regressions covering Fuseball targeting, complete-route
planning, rim-Flipper offense, Tanker targeting, Spiker/Pulsar behavior, safe
exit, Super Zapper, progression, and Level 99:

Result: **PASS - 463 passed, 0 failed.**

## Deterministic Full-Campaign Comparison

### Baseline

- Stop: completed through Level 99.
- Updates: 150,407.
- Score: 1,300,262.
- Lives: 82.
- Deaths: 3, all Fuseball.
- Deaths: Level 79/tick 113401, Level 95/tick 141971,
  Level 99/tick 149790.

### Corrected candidate

- Stop: completed through Level 99.
- Updates: 150,299.
- Simulated duration: 2,504.983 seconds.
- Final CLI wall-clock duration: 8.476 seconds.
- Score: 1,296,950.
- Lives: 84.
- Deaths: 0.

The repeated campaign telemetry test matched the candidate outcome exactly and
completed in 11.197 seconds total for the two bounded runs; its detailed run
reported 7.689 seconds for the first run.

Result: **PASS - repeated seed 4225 campaigns were deterministic and contained
no Fuseball deaths.**

## Build and Diff Validation

Fresh non-incremental Release build:

```powershell
dotnet build TempestCSharp.slnx --configuration Release --no-incremental
```

Result: **PASS - 0 warnings, 0 errors.**

An initial test/build concurrency attempt was not counted as validation because
the parallel commands contended for `Tempest.Game.sourcelink.json`; the test
was rerun serially after the build and passed.

`git diff --check`: **PASS.** Only pre-existing line-ending warnings for the
modified documentation files were emitted. The index remained empty.

## Remaining Limitations and Manual Acceptance

- Future Fuseball random direction and vertical-duration choices remain
  unknown. The safety value is intentionally a lower bound, not a prediction
  of a future RNG result.
- The route can remain conservative while a possible earliest arrival still
  lies inside the maneuver horizon; each subsequent production snapshot
  reevaluates the bound.
- No arbitrary safety delay or blanket ascending-Fuseball exclusion was
  introduced.
- Accepted precise Fuseball targeting, Super Zapper policy, and other Test
  Player strategies remain unchanged.
- **MANUAL ACCEPTANCE: PENDING for Fuseball rim-arrival safety.**
- Suggested exact-campaign visual acceptance command:

```powershell
dotnet run --project src\Tempest.Game -- `
  --visible-test-player --level 1 --test-player-seed 4225
```

- Focused direct-start comparisons may additionally begin at Levels 79, 95,
  and 99; these are not the same campaign states as the deterministic
  seed-4225 reproduction.
- Copilot did not launch the interactive game.

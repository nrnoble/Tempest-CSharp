# Visible Test Player Levels 33-48 Implementation

## Executive Summary

Extended the development-only visible adaptive Test Player through Level 48,
corrected shared Spiker firing-plan execution, and verified the existing
Fuseball below-rim/rim-occupancy split under higher-level populations.

Automated implementation and bounded campaign validation passed. No production
enemy gameplay behavior, collision, supply, timing, or lifecycle was changed.

**MANUAL ACCEPTANCE: PENDING for Levels 33-48.**

The previously accepted Levels 1-32 controller strategy remains accepted.

## Starting State and Scope

- Branch: `master`, tracking `origin/master`.
- Starting HEAD: `04d7c2b3cd04d1a5fc4f775fc1c03288e49564c3`.
- The worktree was materially dirty before this milestone. Existing tracked
  and untracked work was preserved.
- Scope: development-only adaptive controller, visible Test Player integration,
  directly related README text, focused tests, and required AI-Logs.
- Frozen Levels 1-32 behavior was retained except for the authorized global
  Spiker execution correction.
- No interactive launch, image analysis, reset, clean, stash, worktree,
  staging, commit, or push occurred.

## Root Cause and Correction

The Spiker shot budget was recomputed from volatile snapshot state after every
tick. `FiringEligible` can change after an enemy shot, and in-flight player
shots can disappear after clearing an obstruction. The controller therefore
could reduce a committed plan and clear the maneuver before executing the
intended sequence.

The previous uncertainty formula also used the greater of current obstructions
or one possible extra enemy shot. It did not add both when one or more
obstructions already existed.

The correction:

- plans one ordinary hit plus every current obstructing enemy projectile plus
  one possible additional Spiker projectile;
- preserves the planned and committed shot counts inside the active maneuver;
- accounts for player shots already in the target lane when the maneuver starts;
- advances committed shots only when the policy actually requests a fire;
- waits for normal shot availability/cooldown and shot capacity;
- prevents ordinary target-ranking changes from interrupting an ascending
  Spiker commitment;
- retains retreat, destruction, infeasibility, and urgent-defense interruption
  paths;
- leaves the Spiker at its existing lowest baseline offensive priority.

The Spiker remains offense-eligible only while `Building`. Retreating Spikers
are not pursued. The shared correction applies across all production levels
and does not change Spiker lifecycle or enemy supply.

## Fuseball Safety and Targeting

Fuseball route safety continues to use the exact production collision
predicate: `Lateral`, exact rim depth, and vulnerable `W` range. Below-rim
Fuseballs, including approaching and descending Fuseballs, remain passable.
A rim-occupied lane remains impassable until forecast production state retreats
or otherwise releases the collision restriction.

Focused tests now explicitly cover deep below-rim, approaching-rim, and
descending Fuseballs crossing a complete route. Existing precise Fuseball
offensive targeting and vulnerability logic were not changed. The controller
only gains development telemetry for attack commits, shots, and completed
plans.

## Visible Level 48 Integration

- Direct visible starts accept Levels 1-48.
- The terminal development boundary is Level 48.
- Visible starts retain 20 lives, normal damage, no invincibility, seed
  selection, and speed control.
- Natural progression stops after successful Level 48 completion.
- Level 49 is not initialized by the visible controller.
- Ordinary human campaign progression remains unbounded by this development
  controller.
- Existing 12,000-tick per-level and start-to-terminal total limits remain
  bounded and now extend through Level 48.

## Changed Paths

- `src/Tempest.Game/Debug/AdaptiveOffensivePlayer.cs`
- `src/Tempest.Game/Debug/VisibleAdaptivePlayerController.cs`
- `src/Tempest.Game/Debug/DebugController.cs`
- `src/Tempest.Game/Program.cs`
- `tests/Tempest.Game.Tests/VisibleAdaptivePlayerTests.cs`
- `README.md`
- `AI-Logs/Prompts/2026-12-22-visible-test-player-levels-33-48-prompt.md`
- `AI-Logs/Reports/2026-12-22-visible-test-player-levels-33-48-report.md`

## Focused Validation

Focused adaptive player tests: **PASS - 74 passed, 0 failed**.

The broader accepted-controller regression selection covered visible
policy/CLI, debug parsing, Headless milestones 1/3/4/5, and the accepted
Levels 1-32 controller contracts. The unrelated known protected-CSV assertion
`HeadlessPlayerMilestone5Tests.CorrectedPilotCsvArtifactsPreserveSavedRowsAndStableSchemas`
was excluded and not modified.

Result: **PASS - 259 passed, 0 failed, 0 skipped**.

Focused coverage includes:

- additive Spiker plans for zero, one, and multiple enemy projectiles;
- persistent ascending-Spiker commitment;
- ordinary priority-change retention;
- reload waiting and existing player-shot accounting;
- ascent-only selection and retreat termination;
- unchanged Spiker baseline priority;
- below-rim Fuseball passage;
- approaching/descending Fuseball passage;
- exact rim Fuseball route barriers;
- closed/open route handling and safe retreat;
- accepted Fuseball, Flipper, Tanker, Pulsar, and rim-defense behavior;
- direct Levels 33, 40, and 48 plus lower-level starts;
- rejected Level 49;
- 20 lives, normal damage, seed, speed, and terminal-boundary behavior.

## Bounded Automated Gameplay

All runs were bounded development-only simulations. No interactive window was
launched.

| Start | Seed | Outcome | Highest | Ticks | Max ticks | Lives | Score | Fuseball rim blocks | Fuseball commits/shots/completed | Spiker commits/shots/completed/abandoned | Zappers |
|---:|---:|---|---:|---:|---:|---:|---:|---:|---|---|---:|
| 1 | 4225 | Completed Level 48 | 48 | 74,274 | 576,000 | 36 | 521,947 | 0 | 389 / 366 / 365 | 775 / 1,135 / 722 / 85 | 8 |
| 17 | 12345 | Completed Level 48 | 48 | 51,496 | 384,000 | 29 | 408,026 | 0 | 355 / 312 / 311 | 437 / 579 / 415 / 40 | 4 |
| 33 | 24680 | Completed Level 48 | 48 | 27,398 | 192,000 | 22 | 269,382 | 81 | 293 / 249 / 248 | 172 / 228 / 166 / 9 | 0 |
| 40 | 31415 | Completed Level 48 | 48 | 16,906 | 108,000 | 16 | 147,758 | 0 | 151 / 132 / 132 | 147 / 202 / 140 / 7 | 0 |
| 48 | 8675309 | Completed Level 48 | 48 | 2,326 | 12,000 | 18 | 16,178 | 0 | 16 / 17 / 17 | 36 / 51 / 34 / 3 | 0 |

The Spiker abandoned event counter includes destruction, retreat, urgent
defense, and infeasible/safety termination; it is not a count of ordinary
target-priority preemption. Focused tests verify that ordinary target changes
do not interrupt a valid ascending-Spiker commitment.

Fuseball rim barriers were exercised by the direct Level 33 sample without a
stall or timeout. No sampled run entered Level 49, reached Game Over, or timed
out. The Levels 33-48 samples used no Super Zapper.

## Build and Repository Checks

- Fresh non-incremental Release solution build: **PASS**
- Release warnings/errors: **0 / 0**
- `git diff --check`: **PASS**
- Interactive game launched: **NO**
- Stage/commit/push: **NOT PERFORMED**
- Unrelated pre-existing tracked and untracked work: **PRESERVED**

## Remaining Limitations

- Automated campaigns establish mechanical controller behavior, not visual or
  perceptual gameplay acceptance.
- Spiker attack abandonment telemetry combines all permitted interruption
  reasons and is not a lifecycle or enemy-supply measurement.
- No production Spiker lifecycle hypothesis was established or changed.
- Existing conservative future Fuseball/Pulsar trajectory uncertainty remains
  unchanged.

## Manual Launch Commands

```powershell
dotnet run --project src\Tempest.Game -- --visible-test-player --level 33
dotnet run --project src\Tempest.Game -- --visible-test-player --level 33 --speed 0.5
dotnet run --project src\Tempest.Game -- --visible-test-player --level 40 --test-player-seed 12345
dotnet run --project src\Tempest.Game -- --visible-test-player --level 48
```

**MANUAL ACCEPTANCE: PENDING for Levels 33-48.**

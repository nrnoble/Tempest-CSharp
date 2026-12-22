# Open-Tube Rim-Flipper Tactical Defense Correction

## Executive Summary

Implemented a candidate correction for the development-only adaptive Test
Player on open, non-enclosed tubes. The policy now evaluates hold-and-fire,
movement-and-fire, bounded reload waiting, legal timed pivot passage, and
short persisted routes before Super Zapper. Enclosed-tube policy remains on
the original adjacent-lane decision path.

**MANUAL ACCEPTANCE: PENDING for the open-tube rim-defense correction.**

The existing Levels 1-48 Test Player remains the accepted regression baseline.
No production gameplay mechanic was changed.

## Starting State and Scope

- Branch/upstream: `master` / `origin/master`.
- Starting HEAD:
  `04d7c2b3cd04d1a5fc4f775fc1c03288e49564c3`.
- The repository was materially dirty before this task. Existing tracked and
  untracked work in controller-adjacent files, production files, tests,
  durable documents, AI logs, `.cursor`, and diagnostics was preserved.
- Candidate implementation only. Levels 1-48 remain supported; Level 48
  remains terminal.
- No stage, commit, push, stash, reset, clean, worktree, or interactive-game
  launch occurred.
- No image, recording, screenshot, video, MAME, ROM, or private-scratchpad
  inspection occurred.

## Confirmed Cause

The prior investigation's implementation findings were confirmed:

1. Immediate rim defense selected a safe adjacent move even when the same
   current-lane shot could intercept the Flipper.
2. Reload timing and route persistence were not part of that branch.
3. `IsLaneSafeAtTick` conservatively reserved both pivot lanes for the full
   flip, while production collision is completion-driven.
4. Open endpoint route ordering could repeatedly favor increasing lane order.

The exact historical retreat or Zapper incidents were not reproduced, so this
report does not claim that any previously observed Zapper activation was
unnecessary.

## Baseline Focused Scenarios

Focused scenarios now cover:

1. Level 40 endpoint 14 with a Flipper pivoting 13 -> 14 and a shot available:
   hold/fire selected; the shot is interceptable from lane 14.
2. The same production pivot with a Fuseball barrier in lane 14: move/fire
   selected; the shot is created for lane 14 before movement into lane 13.
3. A one-update reload wait with a later safe interception: hold returns no
   input, then fires immediately when capacity becomes available.
4. A collision before delayed reload interception: no wait is selected.
5. Endpoint 14 under a 13 -> 14 production pivot with firing unavailable:
   route enters lane 13 during the active pivot and remains there through
   completion in lane 14.
6. A short 14 -> 13 -> 12 route when lane 13 becomes hazardous after the
   timed passage tick: the route persists across two bounded moves.
7. A second rim threat occupying lane 13: passage is rejected and Super Zapper
   is used.
8. Existing Level 1 enclosed-tube behavior: safe move plus predictive Fire is
   unchanged; the new open-rim counters remain unused.

## Design and Implementation

### Snapshot telemetry

`TempestGame` exposes read-only internal shot-capacity and reload remaining
state. The adaptive snapshot captures that state without changing production
firing capacity, cooldown, shot creation, or update order.

### Open-only tactical policy

The new planner is gated by `!level.Continuous`. Its priority is:

1. Hold and fire.
2. Fire while moving along a complete safe short route.
3. Wait for a real, bounded reload.
4. Timed pivot passage or another short safe route.
5. Super Zapper.

Open routes are limited to three lane transitions. Every route checks movement
ticks and a bounded destination-hold horizon for Flippers, projectiles,
Fuseballs, Pulsars, and spikes. Route ties prefer greater endpoint clearance
rather than the prior fixed adjacent-direction order. Selected multi-step
routes persist and are discarded or replanned on a material safety change.

### Timed pivot semantics

The open planner uses a separate lane-safety path that permits traversal while
a Flipper forecast remains in `Flipping`. Forecasts that have completed keep
the ordinary occupancy rule in the destination lane. This is a
controller-side interpretation of existing `CompletedIntoPlayer` production
semantics; production collision code was not modified.

### Firing and reload

Interception forecasting accepts a shot-release delay. Reload waiting is
limited to the production cooldown's remaining one-to-three-tick interval and
requires actual shot capacity. Holding or movement firing is allowed only
when the predicted interception remains valid. Movement-plus-Fire retains the
production pre-movement lane.

## Files Changed

- `src/Tempest.Game/Debug/AdaptiveOffensivePlayer.cs`
  - open-only defensive planner, route persistence, reload-aware interception,
    timed pivot safety, endpoint routing, and diagnostic counters.
- `src/Tempest.Game/TempestGame.cs`
  - read-only shot capacity/reload telemetry only.
- `tests/Tempest.Game.Tests/VisibleAdaptivePlayerTests.cs`
  - focused open-rim policy and production-semantic tests.
- Paired prompt/report AI log files for this milestone.

## Focused Automated Validation

### Adaptive Test Player

Command used with isolated output because an existing `Tempest.Game` process
held the repository Debug output:

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --no-restore -c Debug -p:UseAppHost=false -p:OutputPath="<session-output>" --filter "FullyQualifiedName~VisibleAdaptivePlayerTests" --blame-hang-timeout 2m -v minimal
```

Result: **PASS — 90 passed, 0 failed, 0 skipped.**

The class includes the focused new cases plus Levels 1-48 direct-level,
seed/speed, deterministic, terminal-boundary, offense, Fuseball, Spiker,
Pulsar, Tanker-cargo, and bounded campaign contracts.

### Production Flipper Timing and Collision

Result: **PASS — 4 passed, 0 failed.**

Contracts covered:

- shootability from both lanes during a visible pivot;
- legal movement beneath a pivot and departure before completion;
- collision on the player lane at completion;
- final-pivot-tick shot resolution before player collision.

### Bounded Gameplay Samples

Five 2,000-tick samples were deterministic and passed:

- Seed 4225, Level 1 -> Level 3 at tick 2,000, 20 lives.
- Seed 12345, Level 17 -> Level 18 at tick 2,000, 20 lives.
- Seed 24680, Level 33 -> Level 34 at tick 2,000, 21 lives.
- Seed 31415, Level 40 -> Level 41 at tick 2,000, 20 lives, no Zapper.
- Seed 8675309, Level 48 completed in 1,346 ticks, 20 lives.

Five bounded campaign samples reached explicit terminal outcomes:

- Level 1 / seed 4225: Level 48 complete, 70,883 ticks, 45 lives.
- Level 17 / seed 12345: Level 48 complete, 50,228 ticks, 40 lives.
- Level 33 / seed 24680: Level 48 complete, 24,843 ticks, 33 lives.
- Level 40 / seed 31415: Level 48 complete, 14,371 ticks, 27 lives,
  zero Zappers.
- Level 48 / seed 8675309: complete, 1,346 ticks, 20 lives, zero Zappers.

These automated samples do not establish perceptual acceptance.

### Release Build

Fresh non-incremental Rebuild to isolated output:

Result: **PASS — 0 warnings, 0 errors.**

### Diff Hygiene

`git diff --check`: **PASS**. The only emitted warnings were existing
line-ending normalization notices for unrelated tracked documents.

## Enclosed-Tube Preservation

The new branch is never entered for a continuous tube. The original
`TryGetSafeAdjacentLane`/Fire-or-move/Zapper rim logic remains intact for
enclosed tubes. The pre-existing Level 1 move-and-fire contract passed in the
90-test adaptive suite.

## Super Zapper Result

Super Zapper remains an emergency fallback. The open planner no longer zaps
until hold/fire, move/fire, bounded reload wait, timed passage, and short-route
alternatives have been evaluated. The blocked two-Flipper endpoint test still
requires and activates Zapper.

## Remaining Limitations

- Neal's exact historical retreat states were unavailable, so no claim is made
  that the corrected route is the required historical choice in every observed
  case.
- Timed passage uses deterministic snapshot predictions, matching the existing
  controller architecture; it is not an exhaustive runtime search.
- Production update and collision methods were exercised directly in bounded
  tests without inserting invalid actors into the live Level 3+ identity
  ledger.
- Manual visible acceptance remains required.

## Manual Launch Handoff

Run from `C:\Users\nrnob\source\repos\Tempest`:

```powershell
dotnet run --project src\Tempest.Game -- --visible-test-player --level 40
dotnet run --project src\Tempest.Game -- --visible-test-player --level 41 --speed 0.5
dotnet run --project src\Tempest.Game -- --visible-test-player --level 43 --test-player-seed 12345
dotnet run --project src\Tempest.Game -- --visible-test-player --level 47
```

Do not treat these commands as already executed.

## Git Disposition

- No files staged.
- No commit or push requested or performed.
- Unrelated worktree and untracked contents remain preserved.

**MANUAL ACCEPTANCE: PENDING for the open-tube rim-defense correction.**

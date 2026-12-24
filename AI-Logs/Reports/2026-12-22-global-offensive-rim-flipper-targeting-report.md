# Global Offensive Rim-Flipper Targeting Report

## Executive Summary

Implemented a candidate-only correction to the adaptive Test Player. Rim
Flippers can now become deliberate offensive targets across enclosed and open
tubes. The controller can persist a safe route toward a predicted interception,
while existing immediate-defense behavior still overrides unsafe attacks.

No production gameplay, collision, movement, firing, tube geometry, or enemy
supply code was changed.

**IMPLEMENTATION CANDIDATE COMPLETE. MANUAL ACCEPTANCE: PENDING for global
offensive rim-Flipper targeting.**

## Starting State and Authority

- Branch/upstream: `master` / `origin/master`.
- Starting HEAD: `0c3ae7d1d18c26d3ed1b831c0e324fbf70b92ade`.
- The worktree was materially dirty before this milestone. Existing tracked and
  untracked controller, production, test, documentation, AI-log, `.cursor`,
  diagnostic, and asset work was preserved.
- Baselines consulted:
  - `2026-12-22-open-tube-rim-flipper-defense-correction-report.md`
  - `2026-12-22-safe-exit-and-end-wave-super-zapper-report.md`
- Private scratchpads, image/frame assets, MAME, ROM files, recordings, and
  unrelated open files were not inspected.
- Levels 1-99 remain the accepted controller baseline outside this focused
  candidate. Level 99 remains terminal.

## Existing Decision Behavior and Root Cause

The prior policy had two related limitations:

1. The immediate-rim branch was defensive. On continuous tubes, a safe adjacent
   move was preferred even when an ordinary interception was possible.
2. The generic maneuver planner treated a rim Flipper as an unsafe stationary
   occupancy even when that Flipper was the selected target and the predicted
   shot would resolve before the relevant collision boundary. The open-tube
   defense branch already carried a narrow identity exception, but it was not a
   global offensive plan and did not normally pursue a non-threatening rim
   target.

Offensive Super Zapper evaluation occurred before ordinary ranked maneuver
selection. A viable rim offense therefore needed to be evaluated ahead of that
decision so a charged Zapper did not automatically win.

These are implementation findings, not ROM or arcade behavior claims.

## Design and Implementation

- Reused the existing ranked target and persistent maneuver architecture.
- Added a bounded rim-Flipper planner that:
  - considers source and destination lanes from the predicted pivot trajectory;
  - uses existing continuous/open topology route construction;
  - accounts for shot capacity, bounded reload, movement time, shot travel,
    predicted interception, route hazards, and a safe firing window;
  - ignores the selected Flipper as an occupancy hazard only during its active
    pivot or at/after the predicted shot interception;
  - persists multi-lane routes and revalidates the firing position;
  - releases the target when it disappears or the plan is no longer viable.
- Evaluates viable rim offense before immediate rim retreat on continuous tubes
  and before end-of-wave offensive Super Zapper selection.
- Preserves the accepted open-tube hold/fire, move/fire, bounded reload wait,
  timed passage, and short-route fallback.
- Keeps immediate projectile, Pulse, and other survival checks authoritative.
- Added diagnostics for rim-Flipper attack commits, shots, and completed plans.

## Tube Topology

- Enclosed tubes retain wrapping and evaluate the existing opposite-direction
  route where applicable. A player-lane-15 to lanes-0/1 wrap was covered.
- Open tubes retain endpoints and do not wrap. A level-40 route ending at
  endpoint lane 14 was covered.
- Both topologies use the same offensive targeting objective and planner;
  topology differences remain limited to legal route construction.

## Super Zapper Interaction

Focused tests used equivalent enclosed- and open-tube states with 0, 1, and 2
charges. With a viable rim attack, the controller selected offense and did not
activate Super Zapper. The scenarios with 2 charges also contained enough active
population to satisfy the prior end-of-wave population test.

Existing tests still establish:

- emergency Zapper activation when no viable shot or escape exists;
- no waste on one easy enemy;
- preservation of the accepted end-of-wave offensive Zapper population and
  enemy-entry checks;
- preservation of charge-strength behavior.

## Files Changed

Task-owned hunks:

- `src/Tempest.Game/Debug/AdaptiveOffensivePlayer.cs`
  - global rim offense planning, interception-safe target occupancy,
    persistence/revalidation, and diagnostics.
- `tests/Tempest.Game.Tests/VisibleAdaptivePlayerTests.cs`
  - enclosed/open offense, Super Zapper parity, wrap/endpoints, route
    persistence, release, and completed-shot-plan coverage.
- `AI-Logs/Prompts/2026-12-22-global-offensive-rim-flipper-targeting-prompt.md`
- `AI-Logs/Reports/2026-12-22-global-offensive-rim-flipper-targeting-report.md`

Unrelated pre-existing hunks in the modified source and test files were
preserved.

## Focused Validation

Adaptive controller:

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Release --no-restore --filter "FullyQualifiedName~VisibleAdaptivePlayerTests" --logger "console;verbosity=minimal" --blame-hang-timeout 2m
```

Result: **PASS - 137 passed, 0 failed, 0 skipped.**

Focused frozen-strategy regressions:

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Release --no-restore --filter "FullyQualifiedName~ArcadeFlipperFiringTests|FullyQualifiedName~Level2CanFlipTests|FullyQualifiedName~RimPursuitTests|FullyQualifiedName~Level6TankerCargoMovementTests|FullyQualifiedName~FuseballTerminalMovementTests|FullyQualifiedName~Level7SpikerFiringTests|FullyQualifiedName~PulsarBehaviorProductionTests|FullyQualifiedName~Level36PulsarCargoLifecycleTests|FullyQualifiedName~ExitLaneControlTests|FullyQualifiedName~SuperZapperTests|FullyQualifiedName~DirectLevelStartupTests|FullyQualifiedName~Level81Through99ProductionTests" --logger "console;verbosity=minimal" --blame-hang-timeout 3m
```

Result: **PASS - 337 passed, 0 failed, 0 skipped.**

Covered production Flipper timing/collision, rim pursuit, Tanker/Fuseball/Pulsar/
Spiker behavior, exit routing, Super Zapper, supported direct levels, and Level
81-99 terminal production contracts.

## Bounded Automated Gameplay

The existing bounded 2,000-tick deterministic sample was rerun for 12 seeds and
starting levels, with every repeated outcome, life count, score, and tick count
matching. Representative results:

| Seed | Start | Topology sample | Ticks | Ending level | Lives | Offensive rim commits / shots / completed plans | Zappers |
|---:|---:|---|---:|---:|---:|---:|---:|
| 4225 | 1 | enclosed | 2000 | 3 | 20 | 0 / 0 / 0 | 0 emergency, 2 offensive |
| 31415 | 40 | open | 2000 | 41 | 21 | 0 / 0 / 0 | 0 emergency, 1 offensive |
| 31415 | 90 | canonical open Level 10 shape | 2000 | 91 | 20 | 1 / 2 / 2 | 0 emergency, 1 offensive |
| 8675309 | 99 | terminal sample | 1662 | 99 complete | 20 | 0 / 0 / 0 | 0 emergency, 1 offensive |

The Level 90 sample is the bounded production run that exercised the new rim
offense path. The completed-plan counters record issued predicted-shot plans;
they are not asserted as a direct destruction ledger.

Focused bounded policy scenarios additionally covered:

- a non-threatening Flipper on enclosed and open tubes with 0, 1, or 2 Zapper
  charges;
- movement toward a predicted pivot interception;
- a multi-lane route completed before firing;
- enclosed wrapping from lane 15 through lane 0;
- open endpoint lane 14;
- hold/fire and movement/fire through existing tests;
- unsafe emergency fallback requiring Super Zapper;
- target disappearance followed by ordinary below-rim targeting.

No claim of improved tactical effectiveness is made from these automated
samples. Manual perception and playability remain pending.

## Build and Diff Verification

Fresh non-incremental Release build:

```powershell
dotnet build TempestCSharp.slnx --configuration Release --no-incremental
```

Result: **PASS - 0 warnings, 0 errors.**

`git diff --check`: **PASS.** Only existing line-ending warnings appeared for
unrelated tracked documentation files.

## Remaining Limitations

- Manual acceptance is pending.
- The deterministic predictor remains bounded and does not exhaustively solve
  every possible future hazard arrangement.
- A viable ordinary rim attack remains secondary to immediate projectile,
  destructive Pulse, collision-avoidance, and route-safety requirements.
- Synthetic focused scenarios establish controller mechanics; bounded campaign
  samples do not establish perceptual acceptance or exhaustive arcade parity.

## Manual Launch Handoff

Run from `C:\Users\nrnob\source\repos\Tempest`. Copilot did not launch the
interactive game.

```powershell
dotnet run --project src\Tempest.Game -- --visible-test-player --level 1
dotnet run --project src\Tempest.Game -- --visible-test-player --level 40
dotnet run --project src\Tempest.Game -- --visible-test-player --level 41 --speed 0.5
dotnet run --project src\Tempest.Game -- --visible-test-player --level 89
```

Levels 40 and 41 exercise open-tube behavior; Levels 1 and 89 exercise enclosed
continuous-rim behavior.

## Git Disposition

- No staging, commit, push, stash, reset, clean, worktree creation, or
  interactive-game launch occurred.
- Existing unrelated tracked and untracked work remains preserved.

**MANUAL ACCEPTANCE: PENDING for global offensive rim-Flipper targeting.**

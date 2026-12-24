# Adaptive Test Player Rim-Flipper Final-Step Safety Correction

## Executive Summary

Implemented the focused Test Player correction for the confirmed Level 92
rim-Flipper final-step death. A rim-Flipper maneuver now revalidates the next
movement step using actual shot availability, the Flipper's immediate
production transition, and the production shot-before-enemy-update ordering.

An unavailable or late shot no longer grants permission to enter the lethal
lane. A newly available shot or a valid in-flight shot can still support the
movement when it is predicted to intercept before collision. Offensive
rim-Flipper pursuit, timed passage, wrapping, and accepted controller behavior
remain active.

No production gameplay, Tanker planning, collision, firing, geometry, supply,
recording, ROM, or MAME code was changed.

## Starting State and Authority

- Branch/upstream: `master` / `origin/master`.
- Starting HEAD:
  `0c3ae7d1d18c26d3ed1b831c0e324fbf70b92ade`.
- The worktree was materially dirty before this milestone. Existing tracked and
  untracked work was preserved.
- Current accepted controller scope: Levels 1-99; Level 99 terminal.
- Primary evidence:
  `2026-12-23-level-92-death-and-tanker-attack-investigation-report.md`.
- The Level 92 death is an implementation/controller finding, not a production
  gameplay or arcade-behavior change.

## Confirmed Root Cause

The moving maneuver's planned-interception exemption remained active through
the final route step. At the reproduced state, player-shot reload had one
update remaining, no shot could be issued, and the controller still entered
Lane 9 while the Flipper completed its pivot from Lane 10 into Lane 9.

The controller did not distinguish:

- a safe lane entry without firing;
- a collision prevented by an actually available new shot;
- a collision prevented by a valid existing shot;
- a proposed interception that could not occur before collision.

## Implementation

Task-owned behavior changes are in:

- `src/Tempest.Game/Debug/AdaptiveOffensivePlayer.cs`
- `tests/Tempest.Game.Tests/VisibleAdaptivePlayerTests.cs`

The controller now:

1. Revalidates each immediate rim-Flipper route step.
2. Detects whether the next Flipper transition will complete into the player's
   intended lane.
3. Allows movement without firing when no immediate lethal Flipper transition
   exists.
4. Requires an actually available, production-valid shot when movement safety
   depends on firing.
5. Evaluates the shot from its real origin lane and the production
   shot-before-Flipper-update ordering.
6. Considers existing in-flight shots, while rejecting late or obstructed
   shots and avoiding duplicate firing when an existing shot protects the step.
7. Invalidates the old route and resumes defensive alternatives/replanning
   when the immediate step is unsafe.
8. Retains complete-route planning, offensive pursuit, open/enclosed topology,
   timed passage, Super Zapper, Fuseball, Pulsar, Spiker, Tanker, and exit
   behavior.

Tanker shot planning was not changed.

## Focused Tests

Added coverage for:

- the Level 92-shaped final move from Lane 10 toward Lane 9 with one reload
  update remaining;
- a valid movement-plus-Fire interception;
- a valid existing in-flight interception;
- a late existing shot that cannot protect the movement;
- an existing shot blocked by an enemy projectile;
- continued offensive route behavior for enclosed/open tubes and wrapping.

Adaptive controller validation:

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Release --no-restore --filter "FullyQualifiedName~VisibleAdaptivePlayerTests" --logger "console;verbosity=minimal" --blame-hang-timeout 2m
```

Result: **PASS - 145 passed, 0 failed, 0 skipped.**

Focused frozen-strategy validation:

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Release --no-restore --filter "FullyQualifiedName~ArcadeFlipperFiringTests|FullyQualifiedName~Level2CanFlipTests|FullyQualifiedName~RimPursuitTests|FullyQualifiedName~Level6TankerCargoMovementTests|FullyQualifiedName~FuseballTerminalMovementTests|FullyQualifiedName~Level7SpikerFiringTests|FullyQualifiedName~PulsarBehaviorProductionTests|FullyQualifiedName~Level36PulsarCargoLifecycleTests|FullyQualifiedName~ExitLaneControlTests|FullyQualifiedName~SuperZapperTests|FullyQualifiedName~DirectLevelStartupTests|FullyQualifiedName~Level81Through99ProductionTests" --logger "console;verbosity=minimal" --blame-hang-timeout 3m
```

Result: **PASS - 342 passed, 0 failed, 0 skipped.**

## Deterministic Campaign

Command:

```powershell
dotnet run --project src\Tempest.Game -- `
  --headless-test-player --level 65 `
  --test-player-seed 4225 `
  --headless-timeout-seconds 300
```

The process was separately bounded to 360 seconds.

### Baseline

- Outcome: completed through terminal Level 99.
- Death count: 1.
- Death: Level 92, global tick 48,480, cause `RimFlipper`.
- Final score: 560,685.
- Final lives: 47.
- Total updates: 62,068.
- Wall-clock: 5.087 seconds reported.

### Candidate

- Outcome: completed through terminal Level 99.
- Death count: 0.
- Death causes: none.
- Level 92: no death.
- Final score: 545,165.
- Final lives: 47.
- Total updates: 62,604.
- Wall-clock: 4.893 seconds reported.

Result: **PASS for the required bounded campaign comparison.** The later
deterministic score/tick divergence was not forced to match the prior baseline.

## Build and Diff Verification

Fresh non-incremental Release build:

```powershell
dotnet build TempestCSharp.slnx --configuration Release --no-incremental
```

Result: **PASS - 0 warnings, 0 errors.**

`git diff --check`: **PASS.** Only pre-existing line-ending warnings appeared
for unrelated tracked documentation files.

## Git and Scope Disposition

- No production gameplay behavior was changed.
- No Tanker attack-planning code was changed.
- No interactive game, MAME, ROM, image, or frame analysis was launched.
- No staging, commit, push, stash, reset, clean, or new worktree occurred.
- Existing unrelated tracked and untracked work remains preserved.
- The paired prompt is:
  `AI-Logs/Prompts/2026-12-23-adaptive-rim-flipper-final-step-safety-correction-prompt.md`.

## Manual Acceptance

Run from `C:\Users\nrnob\source\repos\Tempest`:

```powershell
dotnet run --project src\Tempest.Game -- `
  --visible-test-player --level 65 `
  --test-player-seed 4225
```

Copilot did not launch the interactive game.

**MANUAL ACCEPTANCE: PENDING for the rim-Flipper final-step safety correction.**

The existing Levels 1-99 controller remains the accepted baseline outside this
focused candidate.

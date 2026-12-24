# Predictive Spiker Interception and Firing-Plan Refinement Report

## Executive Summary

The adaptive Test Player now predicts the complete ascending-Spiker firing
sequence against production shot, enemy-projectile, Spike-growth, and collision
ordering behavior. It still gives Spikers the lowest offensive priority, adds
one allowance for possible future Spiker fire, and releases its active Spiker
commitment as soon as the calculated sequence has been issued.

**IMPLEMENTATION CANDIDATE COMPLETE. MANUAL ACCEPTANCE: PENDING for the
Spiker interception refinement.**

The manually accepted Levels 1-99 controller remains the baseline outside this
focused correction. No production gameplay behavior was changed. No staging,
commit, or push was performed.

## Starting State and Authority

- Branch: `master`, tracking `origin/master`.
- Starting HEAD: `0c3ae7d1d18c`.
- The worktree already contained substantial unrelated tracked and untracked
  work, including controller, gameplay, documentation, test, AI-log, and local
  asset changes.
- Accepted baseline:
  `AI-Logs/Reports/2026-12-22-visible-test-player-levels-65-99-report.md`.
- Existing controller source was treated as the current task-start authority.
- Private scratchpads, image/frame assets, MAME, ROM files, and unrelated
  recordings were not inspected.

## Scope and Design

The correction is global through the shared adaptive controller:

1. Snapshot capture now retains read-only collision-order positions for
   Spikers, Spikes, and enemy projectiles.
2. Spiker planning simulates bounded candidate firing sequences using production
   fixed-step rules:
   - player shots move before collision;
   - collisions resolve in insertion order;
   - one shot resolves only one target;
   - bullets advance after player-shot collision;
   - ascending Spikers move and extend their Spike after collision;
   - a shortened Spike can regrow later in that update;
   - depleted Spikes can be recreated after the Spiker in collision order.
3. The first sequence that predicts a Spiker hit is retained as the ordinary
   plan.
4. Existing player shots count only when the simulation predicts they contribute;
   one additional in-flight shot may satisfy the mandatory speculative-fire
   allowance. Other ordinary shots are not double-counted.
5. The final Spiker plan adds one shot for possible future Spiker fire. RNG
   outcomes are not inspected or predicted.
6. Once the final Spiker shot is issued, the active Spiker maneuver is cleared
   immediately; the controller does not wait for impact.
7. Urgent defense, retreat transitions, plan invalidation, reload, capacity,
   and maneuver safety retain their existing behavior.

## Verified Production Behavior

**ROM/arcade provenance was not investigated for this task.**

Production-code facts:

- A player shot moves 6 depth units and checks collision before Spiker update.
- Spike and Spiker collision both use strict `shot.Height < target.Height`.
- Player-shot collision checks production objects in
  `developmentCollisionOrder`, not nearest-depth order.
- A Spike hit shortens it by 10 and consumes the shot.
- A Spiker hit consumes the shot, removes the Spiker, and leaves its Spike.
- During ascent, a Spiker then grows by its configured speed. If its existing
  Spike remains behind the Spiker, the Spike tip can be restored to
  `Spiker.Height - 4`.
- A shot crossing the Spiker and a preceding 4-unit-shorter Spike in the same
  6-unit movement can therefore hit the Spike instead of the Spiker.

These are **production-code facts**, distinct from Neal's manual observation.
They confirm that Neal's Spike-growth/interception hypothesis is a real
production failure mechanism, but do not prove it explains every previously
observed miss.

## Shot Budget and Target Release

The planner distinguishes:

- an ordinary player-shot hit on the Spiker;
- a predicted Spike hit;
- a predicted enemy-projectile interception;
- an existing useful player shot;
- the one-shot possible-future-Spiker-fire allowance.

Focused tests verify:

- no obstruction: ordinary body hit plus one future-fire shot;
- one and two existing enemy-projectile obstructions;
- a preceding regrowing Spike that absorbs early shots and requires a longer
  ordinary sequence;
- existing in-flight shots and reload delay;
- no premature reduction of an active plan;
- no duplicate attack for the in-flight safety allowance;
- ordinary score changes do not interrupt the active plan;
- retreating Spikers are not pursued;
- final issuance clears the Spiker commitment before impact.

Spiker baseline priority remains unchanged and is still lower than Flipper,
Tanker, Fuseball, and Pulsar offense.

## Files Changed

Task-owned hunks:

- `src/Tempest.Game/Debug/AdaptiveOffensivePlayer.cs`
  - collision-order snapshot data;
  - bounded Spiker firing-sequence simulation;
  - Spike/projectile contribution accounting;
  - post-issuance commitment release.
- `src/Tempest.Game/TempestGame.cs`
  - read-only shot-limit/cooldown exposure and collision-order lookup.
- `tests/Tempest.Game.Tests/VisibleAdaptivePlayerTests.cs`
  - Spiker plan, regrowth, reload, in-flight, and release regression coverage.
- `AI-Logs/Prompts/2026-12-22-predictive-spiker-interception-refinement-prompt.md`
- `AI-Logs/Reports/2026-12-22-predictive-spiker-interception-refinement-report.md`

Unrelated pre-existing hunks in the same worktree were preserved.

## Focused Validation

Adaptive controller:

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Release --filter "FullyQualifiedName~VisibleAdaptivePlayerTests" --logger "console;verbosity=minimal"
```

Result: **PASS — 112 passed, 0 failed**.

Production Spiker collision/growth/firing:

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Release --filter "FullyQualifiedName~SimulationTests.Spiker|FullyQualifiedName~SimulationTests.SpikeShot|FullyQualifiedName~EnemyDestructionEffectTests.SpikerBodyShot|FullyQualifiedName~Level7SpikerFiringTests|FullyQualifiedName~Level16ProductionTests.Spikers|FullyQualifiedName~Level14ProductionTests.LevelFourteenSpikerFiring" --logger "console;verbosity=minimal"
```

Result: **PASS — 34 passed, 0 failed**.

The focused class also protects Flipper prediction, Tanker targeting,
Fuseball/rim barriers, Pulsar timing and cargo safety, projectile-aware firing,
Super Zapper, seed/speed handling, open-tube defense, and Level 99 terminal
behavior.

## Bounded Automated Gameplay

Twelve deterministic 2,000-tick samples all matched a second run with the same
seed and passed. Representative Spiker-active samples:

| Start | Seed | Highest | Lives | Spiker commits | Shots issued | Plans complete | Abandoned |
|---:|---:|---:|---:|---:|---:|---:|---:|
| 49 | 1234 | 50 | 20 | 18 | 26 | 18 | 0 |
| 56 | 2468 | 57 | 20 | 20 | 43 | 20 | 0 |
| 64 | 98765 | 65 | 20 | 19 | 41 | 16 | 16 |
| 65 | 13579 | 66 | 20 | 37 | 53 | 37 | 0 |
| 80 | 24680 | 80 | 20 | 26 | 70 | 24 | 9 |
| 90 | 31415 | 91 | 19 | 19 | 62 | 18 | 1 |
| 99 | 8675309 | 99 | 19 | 25 | 80 | 21 | 11 |

Each run was explicitly bounded at 2,000 ticks. Abandonments are permitted
interruptions for retreat, destruction, safety, or invalidation; they are not
reported as completed plans.

The focused synthetic growth scenario used a Spiker at height 250, speed 2,
and a preceding Spike initially at height 246. The exact collision/growth
simulation required an ordinary three-shot sequence before the mandatory
one-shot future-fire allowance, and observed Spike interception. The
obstruction cases verified budgets of:

- 2 shots: no obstruction plus future-fire allowance;
- 3 shots: one projectile obstruction plus allowance;
- 4 shots: two projectile obstructions plus allowance.

These tests establish planner mechanics. They do not claim a measured
across-campaign improvement in Spiker destruction effectiveness.

## Build and Diff Validation

Fresh non-incremental Release build:

```powershell
dotnet build TempestCSharp.slnx --configuration Release --no-incremental
```

Result: **PASS — 0 warnings, 0 errors**.

`git diff --check`: **PASS**. Existing unrelated line-ending warnings were
reported for documentation files not owned by this task.

## Remaining Limitations

- Future Spiker retreat and firing remain random production behavior. The
  planner does not inspect or manipulate future RNG outcomes.
- The mandatory future-fire allowance is intentionally issued even when the
  ordinary sequence is predicted to destroy the Spiker.
- Exact arcade fidelity and perceived controller effectiveness require Neal's
  manual acceptance.
- The bounded samples did not require every campaign to complete without
  deaths.

## Git Disposition

- Nothing staged.
- No commit created.
- No push performed.
- No files reset, cleaned, stashed, deleted, or overwritten.
- Unrelated tracked and untracked work remains preserved.

## Manual Acceptance and Next Step

**MANUAL ACCEPTANCE: PENDING for the Spiker interception refinement.**

Verified launch commands:

```powershell
dotnet run --project src\Tempest.Game -- --visible-test-player --level 7
dotnet run --project src\Tempest.Game -- --visible-test-player --level 33
dotnet run --project src\Tempest.Game -- --visible-test-player --level 65
dotnet run --project src\Tempest.Game -- --visible-test-player --level 90
```

Copilot did not launch the interactive game. Neal will perform visual
acceptance.

# Safe Exit Routing and End-of-Wave Super Zapper Report

## Executive Summary

The adaptive Test Player now evaluates the complete movement route and future
Blaster depth before selecting an exit lane, calculates purposeful Spike
shortening from production shot movement/collision/reload rules, and can make a
conservative offensive Super Zapper decision after all enemy-entry obligations
are resolved. Emergency Super Zapper behavior remains first in the decision
order.

**IMPLEMENTATION CANDIDATE COMPLETE. MANUAL ACCEPTANCE: PENDING for the
safe-exit and end-of-wave Super Zapper improvements.**

The manually accepted Levels 1-99 controller remains the baseline outside this
change. Production gameplay mechanics were not changed. No staging, commit, or
push was performed.

## Starting State and Authority

- Branch: `master`, tracking `origin/master`.
- Starting HEAD: `0c3ae7d1d18c26d3ed1b831c0e324fbf70b92ade`.
- The worktree already contained substantial unrelated tracked and untracked
  controller, gameplay, documentation, test, AI-log, and local-asset work.
- Current source plus
  `AI-Logs/Reports/2026-12-22-predictive-spiker-interception-refinement-report.md`
  were treated as the task-start controller authority.
- Private scratchpads, image/frame assets, MAME, ROM files, and unrelated
  recordings were not inspected.

## Verified Production Behavior

These are confirmed production-code facts, not new ROM or arcade claims:

- Exit travel reduces Blaster depth by 3 until projection `ZOffset` crosses the
  production -40 boundary, then by 3.2.
- `ExitZoom` checks the current lane for Blaster/Spike contact before player
  shots update and before player input movement occurs. A shot fired on that
  update cannot save an already-lethal crossing.
- Spike contact uses the production strict `Spike.Height > Player.Depth` rule,
  including depth crossing during ExitZoom.
- Player shots move 6 depth units per update. A Spike hit uses strict
  `shot.Height < spike.Height`, shortens by 10, and consumes the shot.
- Player-shot reload is 3 simulation updates. Shot capacity remains the
  existing production limit.
- Avoid-Spikes preparation restores Blaster depth to the rim and disables
  ordinary firing during preparation; active ExitZoom firing remains enabled.

## Root Cause and Design

The existing exit controller ranked a preferred destination lane and followed
the first legal route, but did not test intermediate lanes at their future
ExitZoom depth. Its Zoom firing behavior used an existing-shot count heuristic
rather than calculating whether the production collision, shot travel, shot
capacity, and reload sequence could establish clearance.

The correction:

1. Preserves the existing destination ranking when the complete route is safe.
2. Tests every route lane at every predicted future collision depth, including
   closed wrapping and open-tube endpoints.
3. Persists a viable route while it remains safe and replans on material hazard
   changes.
4. Simulates existing shots and the minimum additional shots required to keep
   the selected destination safe through completion.
5. Fires only when calculated additional clearance remains and ordinary
   production firing is available.
6. Holds safely while reloading or waiting for predicted clearance; ExitZoom
   continues so this is bounded by actual exit duration.

## Enemy-Entry Completion and Super Zapper

The new offensive option uses a read-only snapshot of production admission
state. It is blocked by original reserves, cargo re-entry reserves, Eggs,
pending Pulsar admissions, pending shot-released cargo activation, latent
Tanker cargo, or pending ledger activation.

This condition is deliberately not the ordinary level-completion condition;
active enemies may remain inside the tube or on the rim.

Offensive activation is considered only after the existing emergency path.
It requires:

- a positive Super Zapper charge;
- all enemy-entry obligations resolved;
- a meaningful active population for the two-charge multi-clear case, or
  concrete rim congestion.

It does not activate for zero targets or one easy target. The normal Super
Zapper player action and production charge behavior are unchanged.

## Files Changed

Task-owned hunks:

- `src/Tempest.Game/Debug/AdaptiveOffensivePlayer.cs`
  - production-state snapshot extensions;
  - persistent complete-route exit planning;
  - bounded production-order Spike/shot exit simulation;
  - calculated Spike-clearing fire decisions;
  - offensive end-of-wave Super Zapper selection and diagnostics.
- `src/Tempest.Game/TempestGame.cs`
  - read-only enemy-entry obligation exposure.
- `tests/Tempest.Game.Tests/VisibleAdaptivePlayerTests.cs`
  - exit route, Spike depth, existing-shot, reload, replanning, wrapping,
    endpoint, integrated exit, entry-obligation, charge, and Zapper coverage.
- `AI-Logs/Prompts/2026-12-22-safe-exit-and-end-wave-super-zapper-prompt.md`
- `AI-Logs/Reports/2026-12-22-safe-exit-and-end-wave-super-zapper-report.md`

Unrelated pre-existing hunks in these and other files were preserved.

## Focused Validation

Adaptive controller:

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Release --filter "FullyQualifiedName~VisibleAdaptivePlayerTests" --logger "console;verbosity=minimal"
```

Result: **PASS - 128 passed, 0 failed**.

Exit, production Spike, Super Zapper, wave-ledger, and terminal-level
regressions:

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Release --filter "FullyQualifiedName~ExitLaneControlTests|FullyQualifiedName~ExitZoomFocalCompensationTests|FullyQualifiedName~SuperZapperTests|FullyQualifiedName~Level3WaveLedgerTests|FullyQualifiedName~Level81Through99ProductionTests|FullyQualifiedName~SimulationTests.SpikeShot|FullyQualifiedName~SimulationTests.Spike" --logger "console;verbosity=minimal"
```

Result: **PASS - 160 passed, 0 failed**.

The existing controller class also protects Flipper, Tanker, Fuseball, Spiker,
Pulsar, rim defense, seed/speed, and Level 99 behavior.

## Bounded Automated Gameplay

Integrated exit samples (260-tick maximum, seed 4225, Level 7, 20 starting
lives):

| Scenario | Start lane | Selected lane | Route | Relevant heights | Planned / issued clears | Outcome | Lives |
|---|---:|---:|---|---|---|---|---:|
| Unsafe intermediate Spike | 7 | 6 | 7 -> 6 | lane 7: 380; lane 8: 399; lane 6: 1 | 0 / 0 | complete in 124 ticks | 20 |
| Required Spike clearing | 7 | 7 | hold lane 7 | lane 7: 390; other lanes: 399 | 39 / 39 | complete in 124 ticks | 20 |

Representative 2,000-tick campaign samples:

| Seed | Start | Highest | Ending level | Lives | Offensive Zappers | Emergency Zappers | Exit no-safe |
|---:|---:|---:|---:|---:|---:|---:|---:|
| 4225 | 1 | 3 | 3 | 20 | 2 | 0 | 0 |
| 24680 | 33 | 34 | 34 | 21 | 0 | 2 | 0 |
| 13579 | 65 | 66 | 66 | 20 | 1 | 0 | 0 |
| 8675309 | 99 | 99 | 99 | 19 | 0 | 2 | 0 |

All four remained running at the explicit 2,000-tick bound. The existing
13-case bounded gameplay selection also completed with deterministic repeated
outcomes.

## Build and Diff Validation

Fresh non-incremental Release build:

```powershell
dotnet build TempestCSharp.slnx --configuration Release --no-incremental
```

Result: **PASS - 0 warnings, 0 errors**.

`git diff --check`: **PASS**. Existing unrelated line-ending warnings were
reported for documentation files not owned by this task.

## Remaining Limitations

- Automated mechanics and bounded samples do not establish complete
  arcade-fidelity or play-feel acceptance.
- The 2,000-tick campaign samples did not complete the full campaign and did
  not require zero deaths.
- No route is claimed to exist for every synthetic hazard arrangement. When no
  safe route can be established, the policy reports the bounded no-safe
  decision rather than knowingly crossing a lethal lane.
- Offensive Zapper value is intentionally narrow and tactical; it is not a
  future-level resource optimizer.

## Git Disposition

- Nothing staged.
- No commit created.
- No push performed.
- No files reset, cleaned, stashed, deleted, or overwritten.
- Unrelated tracked and untracked work remains preserved.

## Manual Acceptance and Next Step

**MANUAL ACCEPTANCE: PENDING for the safe-exit and end-of-wave Super Zapper
improvements.**

Verified PowerShell launch commands:

```powershell
dotnet run --project src\Tempest.Game -- --visible-test-player --level 7
dotnet run --project src\Tempest.Game -- --visible-test-player --level 33
dotnet run --project src\Tempest.Game -- --visible-test-player --level 65
dotnet run --project src\Tempest.Game -- --visible-test-player --level 90
```

Copilot did not launch the interactive game. Neal will perform visual
acceptance.

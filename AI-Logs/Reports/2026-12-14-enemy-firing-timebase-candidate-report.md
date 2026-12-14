# Enemy Firing Timebase Candidate Report

Date: 2026-12-14

## Executive status

**PARTIAL**

The bounded implementation and focused automated firing validation are complete enough for a manual-cadence handoff, but the protected campaign profile mismatch and broader suite failures remain. Manual acceptance remains pending.

## Starting state

- Branch: `master`
- HEAD: `b513df6eddf85a5df3085ae9fda4f03277ac5b26`
- upstream: `origin/master`
- The worktree was already extensively modified and contained untracked AI-Logs, `.cursor/`, screenshots, test-result, and implementation material.
- Pre-existing unrelated work was preserved. No source normalization or cleanup was performed.
- No files were staged and no commit or push occurred.

## Evidence and authority

Used the current production source, the 2026-12-14 firing-cadence and shared-governor investigation reports, their paired prompts, the protected campaign profile contract, and the local Atari disassembly.

No Internet disassembly or ROM binary was used.

## Scheduler design

- Added `EnemyFiringOpportunityScheduler` in [EnemyFiringGovernor.cs](../../src/Tempest.Game/Gameplay/EnemyFiringGovernor.cs).
- Representation: fixed-point fractional scheduling at 1/1,048,576 resolution. Each 60-Hz host update adds a cadence-derived fixed-point increment; one firing pass occurs whenever the accumulator reaches a whole opportunity unit.
- This is deterministic for fixed cadence and fixed update sequence, independent of wall-clock timers or rendering timing.
- Default: `27.34375 Hz`.
- Classification: `PROJECT TRANSLATION / candidate calibration value`, derived from the nominal ROM gate calculation. It is not a measured MAME or arcade state-04 runtime cadence.
- The global simulation remains 60 Hz.

## CLI behavior

Added `--enemy-firing-hz <positive finite value>`.

- Default: 27.34375 Hz.
- Fixed override example: `--enemy-firing-hz 30.5`.
- Invalid, zero, negative, nonnumeric, NaN, and infinite values are rejected through the established CLI error path.
- Normal production starts accept it.
- Recording startup metadata persists a non-default override; default-only recordings omit it.
- Added startup and recording support through `GameplayStartupConfiguration` and `GameplayRecordingFile`.

## Tanker integration

Production Tankers continue to use `EnemyFiringGovernor`.

- Tanker movement still updates every active 60-Hz simulation update.
- The governor is evaluated only on a scheduler-produced firing opportunity.
- Shot-delay state advances only on that pass.
- Legacy Tanker ammunition/cargo/death/admission behavior was not changed.

## Spiker integration

Production Spikers continue to use the shared production firing governor.

- Spiker movement and lifecycle updates remain unchanged.
- Governor evaluation occurs only on a scheduler-produced firing opportunity.
- Existing `Building`/`Retreating` eligibility translation remains unchanged.
- The unresolved exact ROM `$0283/$80` suppression mapping remains unresolved.

## Shot-delay semantics

Before successful shot allocation:

1. lifecycle, height, and opportunity eligibility;
2. decrement shot delay only on firing opportunity passes;
3. if ready, perform pressure/random evaluation;
4. if accepted, check shared projectile capacity;
5. success reloads the configured holdoff;
6. pressure rejection or lack of capacity leaves holdoff ready for a later opportunity.

Raw holdoff values were not changed.

## ROM ordering correction

The governor now evaluates the random pressure draw before checking shared projectile capacity.

At full capacity, an eligible ready actor now consumes the random value, then rejects without reloading delay. RNG consumption under saturation is intentionally changed from the old governor.

## Deterministic Level 3 reproduction

The previous investigation established candidate three-shot Tanker boundaries at 1989, 2069, and 2144.

For this candidate, an exact Level 3 recording replay/tick trace was not captured in a new durable test. A deterministic fixed-cadence repeat-opportunity seam was added instead.

The seam uses the Level 3 holdoff value of 74 ticks, the 27.34375-Hz candidate cadence, and no lifetime/ammunition rule. It permits at least three repeat opportunities in a 600-host-update window.

This mechanic test does not claim the exact 1989/2069/2144 or replacement host boundaries.

It is also not evidence that any Tanker is automatically limited to or guaranteed to fire three shots.

## Campaign-profile result

- Last passing checkpoint: `Level 3 / Playing`
- First failing checkpoint: `Level 3 / ExitZoom`
- Missing expected recording frame: `2643`
- Earliest recording divergence was not re-measured by an independent boundary trace in this candidate run.
- The protected `lvl1-16.json` and profile were not regenerated or modified.
- The mismatch remains an authorized candidate consequence unless manual/corrective evidence establishes otherwise.

## Previously failing nine-test subset

The exact nine-test subset run produced:

- 7 failed
- 2 passed

The failures remain concentrated in current Level 15 identity/Fuseball and Level 26 cargo reconstruction expectations; the Level 200 and Level 7 tests in the subset passed.

No identity, reconstruction, Fuseball, Level 200, or Level 26 production behavior was changed in this milestone.

## Validation

### Focused

- Enemy-firing governor suite: 30 passed, 0 failed.
- Tanker/Spiker and relevant production regression subset: 520 passed, 0 failed.

### Campaign

- Campaign profile: 1 failed, 4 passed.

### Nine-test subset

- 7 failed, 2 passed.

### Full solution

- 2740 passed, 10 failed, 0 skipped.

The full-suite failures include the protected campaign mismatch, Level 15 identity/Fuseball failures, Level 26 cargo reconstruction failures, and two Level 6 Flipper firing tests.

The Level 6 failures and Level 15/26 failures are not accompanied by broad evidence of a direct scheduling implementation defect in this milestone; no accepted Flipper or identity/lifecycle production behavior was changed.

### Build and diff

- Release build: succeeded, 0 warnings, 0 errors.
- `git diff --check`: passed.

## Changed files

Primary implementation and test files:

- [EnemyFiringGovernor.cs](../../src/Tempest.Game/Gameplay/EnemyFiringGovernor.cs)
- [TempestGame.cs](../../src/Tempest.Game/TempestGame.cs)
- [DebugController.cs](../../src/Tempest.Game/Debug/DebugController.cs)
- [GameplayStartupConfiguration.cs](../../src/Tempest.Game/Debug/GameplayStartupConfiguration.cs)
- [GameplayRecordingFile.cs](../../src/Tempest.Game/Debug/GameplayRecordingFile.cs)
- [Program.cs](../../src/Tempest.Game/Program.cs)
- [EnemyFiringGovernorTests.cs](../../tests/Tempest.Game.Tests/EnemyFiringGovernorTests.cs)
- [Level7SpikerFiringTests.cs](../../tests/Tempest.Game.Tests/Level7SpikerFiringTests.cs)
- [Level9ProductionTests.cs](../../tests/Tempest.Game.Tests/Level9ProductionTests.cs)
- [Level9SpikerProjectileRelativeSpeedTests.cs](../../tests/Tempest.Game.Tests/Level9SpikerProjectileRelativeSpeedTests.cs)

Pre-existing dirty and untracked repository material was preserved.

## Manual acceptance

**PENDING**

No arcade-correctness conclusion is made from automated tests or the selected 27.34375-Hz value.

## Manual launch/calibration commands

Default candidate:

```powershell
dotnet run --project src\Tempest.Game -- --level 7 --enemy-firing-hz 27.34375
dotnet run --project src\Tempest.Game -- --level 15 --enemy-firing-hz 27.34375
```

Small bounded alternatives:

```powershell
dotnet run --project src\Tempest.Game -- --level 7 --enemy-firing-hz 25
dotnet run --project src\Tempest.Game -- --level 7 --enemy-firing-hz 30
dotnet run --project src\Tempest.Game -- --level 15 --enemy-firing-hz 25
dotnet run --project src\Tempest.Game -- --level 15 --enemy-firing-hz 30
```

Neal should compare:

- Tanker shots over an individual Tanker lifetime;
- spacing between repeat Tanker shots;
- overall enemy-projectile pressure;
- whether Spikers continue firing naturally;
- whether firing approaches MAME without becoming too sparse.

## Unresolved facts

- Actual runtime arcade/MAME `state_04` cadence;
- whether 27.34375 Hz is any better than another calibration value;
- exact `$0283/$80` Spiker suppression mapping;
- eventual accepted-recording and profile disposition;
- exact new Level 3 replay boundary/shot trace under the scheduler.

## Explicit closing facts

- No interactive game was launched by the agent.
- `lvl1-16.json` was not regenerated or modified.
- No commit or push occurred.

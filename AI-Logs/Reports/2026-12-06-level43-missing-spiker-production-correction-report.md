# Level 43 Missing Spiker Production Correction Report

**Status:** Automated validation PASS; manual acceptance pending.

## Manual evidence and acceptance status

- Neal reports that Levels 39-42 otherwise pass manual gameplay testing.
- Level 43 otherwise plays correctly, but no Spiker appears.
- The immediately preceding Tanker cargo identity runtime crash is manually
  confirmed fixed.
- Levels 39-43 remain unaccepted because Level 43 Spiker occurrence is not yet
  manually retested.
- Levels 1-38 remain accepted production.
- No interactive game or MAME was launched.

## Starting state and authority

- Branch: `master`
- HEAD and tracking: unchanged from the Levels 39-43 candidate baseline.
- The worktree already contained the unaccepted Levels 39-43 candidate,
  `.gitignore` modification, `.cursor/`, workspace-normalization records,
  protected assets, and unrelated AI records.
- Required authority files and reports were read before repository action:
  `.github/copilot-instructions.md`,
  `AI-Logs/Reports/2026-12-06-level39-43-bounded-production-implementation-report.md`,
  `AI-Logs/Reports/2026-12-06-level39-43-tanker-cargo-identity-crash-correction-report.md`,
  and their corresponding prompts.
- This task did not repeat Level 43 configuration extraction and did not change
  presentation, cargo, speeds, progression, or starting Spike configuration.

## Fail-first production reproduction

A focused real-production test was added to
`tests/Tempest.Game.Tests/Level39Through43ProductionTests.cs`.

Before correction, `Level43RealProductionCanSelectAndAdmitOneSharedSpiker`
ran the real Level 43 `TempestGame` production path and failed:

- Expected Level 43 ledger Spiker count: `1`
- Actual: `0`

This reproduced the missing Spiker through normal production selector/Egg
admission rather than direct Spiker construction.

## Exact root cause

`Level39Through43WaveSelection.SelectOriginalType` configured
`MaximumSpikers(43) = 1`, but it never included `Level3OriginalType.Spiker` in
its available choices and accepted no active-Spiker count. It also omitted
Spiker from `CanAdmitOriginalType`.

The shared Egg hatch/materialization path already supported
`Level3OriginalType.Spiker`, including ledger commitment and the existing
`Spiker` actor. Therefore the missing admission choice, rather than a missing
Level 43 actor or a configuration-only eligibility flag, prevented normal
production from admitting Spiker 43.

The correction also added a 39-43 Spiker materialization guard so no policy
can admit a Spiker above `MaximumSpikers(43)` or outside physical capacity.

## Correction

The 39-43 selector now:

- accepts active simultaneous Spikers;
- adds Spiker to available choices only at `MaximumSpikers(displayedLevel)`;
- returns no Spiker for Levels 39-42 where the maximum is zero;
- reserves one physical slot for a Spiker.

The 39-43 production hatch guard now:

- rejects a Spiker when the Level 43 maximum is reached;
- rejects a Spiker when physical capacity cannot admit it;
- reuses the existing shared `Spiker` actor;
- reuses the existing accepted Level 27 reusable Spiker speed translation;
  without creating Level-43-specific movement or projectile behavior.

No Level 43-specific actor or lifecycle was created.

## Source and test files changed

- `src/Tempest.Game/Levels/Level39Through43WaveSelection.cs`
  - active-Spiker selector input;
  - Level 43 available Spiker choice;
  - 39-42 remain zero;
  - Spiker physical-capacity accounting.
- `src/Tempest.Game/TempestGame.cs`
  - pass runtime Spiker count to the 39-43 selector;
  - enforce 39-43 maximum/capacity at hatch;
  - reuse existing shared Spiker behavior/speed translation.
- `tests/Tempest.Game.Tests/Level39Through43ProductionTests.cs`
  - real Level 43 production Egg/admission Spiker reachability;
  - maximum-one production admission;
  - existing shared actor and Spike/shot relationship assertions;
  - Levels 39-42 real-production no-Spiker controls.
- `AI-Logs/Prompts/2026-12-06-level43-missing-spiker-production-correction-prompt.md`
  - exact paired user prompt.

## Proof of production Spiker admission

A deterministic test prepares real production minima in the Level 43 ledger,
uses a real Egg, invokes the actual Level 43 `CreateLevel3MixedEnemy`
production factory, and verifies:

- the admitted object is the existing shared `Spiker`;
- the original is committed as `Level3OriginalType.Spiker`;
- the existing starting-Spike lane/hazard remains present;
- shared enemy-shot movement is faster than shared Spiker movement;
- a second production Egg cannot admit a Spiker while one is active.

This test exercises the real production Egg/admission path and does not directly
instantiate a Spiker for admission.

## Maximum-one and Level 39-42 accounting

- Level 43 `MaximumSpikers = 1` remains enforced in the selector and hatch guard.
- The fail-first and post-correction test proves a second Egg is not admitted
  as a Spiker while the first shared Spiker is active.
- Real-production controls for Levels 39-42 run without selecting or
  materializing Spikers.
- Static and production selector suites continue to report 0 for Levels 39-42
  and 1 for Level 43.

## Shared Spiker behavior reuse

The correction does not modify `Spiker`, Spike growth, collision, score,
player-death/re-entry, Super Zapper, or firing implementation. Existing shared
Spiker behavior is used unchanged. Level 43 enemy-shot speed remains 5 host
units, and the reusable Spiker movement remains below that in the test.

## Tanker cargo and related regressions

- The frozen Tanker cargo identity suite passed: 74/74.
- The candidate and cargo correction remain intact.
- No cargo vector or typed-cargo lifecycle source was changed.

## Validation

- **PASS** - focused Levels 39-43 production suite: 8/8.
- **PASS** - Tanker cargo identity suite: 74/74.
- **PASS** - candidate and representative accepted Spiker/cargo suite:
  101/101.
- **PASS** - shared Level 7/9 Spiker firing and relative-projectile suites:
  80/80.
- **PASS** - campaign/profile filter: 17/17.
- **PASS** - protected Level 17-origin playback: 2609/2609 with
  `RecordingCompleted`; final expected state and telemetry were unchanged.
- **PASS** - complete solution suite: 2450 passed, 0 failed, 0 skipped.
- **PASS** - clean `dotnet clean` completed using supported SDK arguments.
- **PASS** - fresh non-incremental Release build: 0 warnings, 0 errors.
- **PASS** - `git diff --check`.
- An initial clean attempt using unsupported `--no-restore` was rejected with
  MSB1001; this was not a pass and was rerun successfully without that switch.

Protected profile/recording files were not modified or regenerated.

## Manual retest command

```powershell
dotnet run --project src\Tempest.Game\Tempest.Game.csproj -- --start-level 43 --lives 10
```

Observation mode:

```powershell
dotnet run --project src\Tempest.Game\Tempest.Game.csproj -- --start-level 43 --lives 10 --invincible
```

Neal should verify:

- a Spiker appears during normal Level 43 gameplay;
- never more than one Spiker is simultaneous;
- existing Spiker movement and Spike growth operate normally;
- Spiker projectile travels faster up the tube;
- destruction, death/re-entry, Super Zapper, and wave completion remain normal;
- the Tanker cargo crash remains fixed;
- Levels 39-42 remain no-Spiker.

Manual acceptance remains pending. Automated PASS does not claim manual
acceptance.

## Worktree/index state

- Branch: `master`
- Index: empty
- The `.gitignore` modification and existing candidate/unrelated work remain
  preserved.
- No protected asset was modified.
- No staging, commit, or push was performed or authorized.

**NOT COMMITTED / NOT PUSHED**

LEVEL 43 SPIKER PRODUCTION CORRECTED — READY FOR MANUAL RETEST

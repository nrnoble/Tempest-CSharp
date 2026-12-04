# Level 33 Fuseball Tanker Cargo-Release Behavior Correction

## Executive summary

**Task classification:** Level 33 candidate gameplay bug fix  
**Manual behavior failure:** Neal reported that Fuseball-carrying Tankers do not release two Fuseballs when destroyed by a Blaster shot or when reaching the rim/top.  
**Disposition:** Candidate corrected and mechanically validated. Manual gameplay acceptance remains pending.

## Starting state

- The work continued in `C:\Users\nrnob\source\repos\Tempest-Level33`.
- The worktree was detached at `8df8ded499074418b9658d54eb56020ae3b784c6`.
- The candidate had unstaged tracked modifications and untracked Level 33 implementation/test/AI-Log files.
- The original `Tempest` worktree was not modified.
- MaximumFuseballs was 2 in the candidate.
- No MAME, ROM, screenshot, or video investigation was performed.

## Evidence and reproduction

ARCADE-OBSERVED / NEAL MANUAL MAME VERIFICATION:

- Manual Blaster destruction did not release Fuseball cargo.
- Manual rim/top arrival did not release Fuseball cargo.

Candidate fail-first live tests were added to drive `RunOneStep()` with a real Level 33 Fuseball-carrying Tanker and real game collections:

- Blaster shot destruction: PASS after the fixture supplied a valid below-Tanker shot height.
- Rim/top arrival: PASS.

The live trigger tests therefore did not reproduce the reported absence of both Fuseballs in the isolated simulation. Their passing result means the earlier direct causal claim remains unverified rather than disproven; it does not establish that the manual candidate behavior is identical in every runtime setup.

A separate fail-first species-capacity test failed before the correction:

- Four active Fuseballs plus a Fuseball Tanker release incorrectly attempted to materialize two more.
- This reproduced an enforcement defect in the typed-cargo release seam.

## First causal divergence

The confirmed mechanical divergence was at the Level 33 typed-cargo release capacity boundary:

1. `Level33WaveSelection.MaximumFuseballs` remained 2 instead of the corrected 5.
2. `ReleaseTankerCargo` calculated physical child capacity but did not apply the Level 33 Fuseball species cap.
3. Direct and latent/cargo Fuseballs could therefore be considered independently instead of preserving an enforceable maximum active Fuseball population.

The two live manual trigger behaviors did not isolate a separate downstream Fuseball-factory, ledger, pending-activation, or runtime-list defect in the bounded production fixtures. No first causal divergence for the exact manual no-release symptom could be established from the available headless semantics; it remains MANUAL-VERIFICATION REQUIRED.

## Correction

- Updated `Level33WaveSelection.MaximumFuseballs` from 2 to 5.
- Updated the Level 33 production capability tuple and selector expectations.
- Updated the current implementation report's adopted Level 33 Fuseball table from 2 to 5.
- Clamped Fuseball cargo child materialization by the remaining Level 33 Fuseball species capacity after active Fuseballs and pending shot-released cargo are counted.
- Preserved the existing Flipper cargo path, existing Fuseball actor, cargo identity, owner/ordinal ledger, pending-shot activation, natural rim release, and runtime representation.
- No Pulsar or mixed cargo behavior was changed.

Identity/capacity semantics:

- Latent identities come from the existing Tanker cargo pair.
- Materialization retains cargo-unit IDs and owner/ordinal data.
- It does not allocate ordinary-original IDs during release.
- Physical and Fuseball-species capacity both bound materialization.
- Direct and cargo Fuseballs coexist under the corrected 5-unit Level 33 cap.

## Why earlier tests passed

The prior typed-cargo tests covered ledger allocation, factory/materialization, isolated state transitions, pending activation when explicitly invoked, Super Zapper stillborn resolution, and player-death/re-entry. They did not exercise one complete live Blaster-shot or rim/top production path.

The new tests use real Level 33 production state and `RunOneStep()`:

- `ProductionBlasterShotReleasesTwoExistingFuseballCargoIdentities`
- `ProductionRimArrivalReleasesTwoExistingFuseballCargoIdentities`
- `FuseballCargoReleaseDoesNotExceedMaximumFuseballs`

The prior Blaster test called `ReleaseTankerCargo` with `TankerReleaseKind.PlayerShotDestruction` and then separately invoked `ActivateShotReleasedCargo`; it did not prove that a real shot-collision update and same-tick activation pipeline worked end-to-end. The rim test now proves the real update threshold and natural release path.

## Regression coverage

- Added production Blaster and rim/top live release tests.
- Added Fuseball maximum/capacity coverage.
- Preserved existing homogeneous pair, owner, ordinal, species, Super Zapper, and player-death cargo tests.
- Straight07 fresh-cargo re-entry remains protected by the existing five-level regression.
- Flipper cargo release remains protected by existing cargo lifecycle coverage.

## Validation

- **PASS — fail-first Blaster live test:** two existing Fuseballs became active through the live shot/collision and activation pipeline.
- **PASS — fail-first rim live test:** two existing Fuseballs became active through the live rim/update pipeline.
- **PASS — Fuseball capacity fail-first:** failed before correction, then passed after MaximumFuseballs and species clamping.
- **PASS — focused Level 33 cargo/configuration:** 25/25.
- **PASS — cargo, policy, zapper, and frozen-level focused regressions:** 91/91.
- **PASS — campaign profile:** 5/5 through temporary protected-recording junction.
- **PASS — protected Level 17-origin playback:** 2609/2609, `RecordingCompleted`, no recording modification.
- **PASS — full solution suite:** 2300/2300 with protected campaign recording junction.
- **PASS — fresh non-incremental Release rebuild:** 0 warnings, 0 errors.
- **PASS — `git diff --check`:** no whitespace errors.

The first full-suite run without the protected recording junction failed only two campaign tests with `Accepted campaign recording was not found`; rerunning with the temporary junction passed all 2300 tests.

## Files changed

- `src/Tempest.Game/Levels/Level33WaveSelection.cs`
- `src/Tempest.Game/TempestGame.cs`
- `tests/Tempest.Game.Tests/Level33CargoLifecycleTests.cs`
- `tests/Tempest.Game.Tests/Level33ProductionTests.cs`
- `AI-Logs/Prompts/2026-12-03-level33-implementation-prompt.md` was not rewritten because it is historical.
- `AI-Logs/Reports/2026-12-03-level33-implementation-report.md`
- `AI-Logs/Prompts/2026-12-04-level33-fuseball-cargo-release-behavior-correction-prompt.md`
- `AI-Logs/Reports/2026-12-04-level33-fuseball-cargo-release-behavior-correction-report.md`

## Manual handoff

From `C:\Users\nrnob\source\repos\Tempest`:

```powershell
dotnet run --project ..\Tempest-Level33\src\Tempest.Game -- --start-level 33 --lives 10
```

Observation mode:

```powershell
dotnet run --project ..\Tempest-Level33\src\Tempest.Game -- --start-level 33 --lives 10 --invincible
```

Retest:

- Destroy a Fuseball Tanker and verify two Fuseballs release.
- Reach the rim/top with a Fuseball Tanker and verify two Fuseballs release.
- Verify MaximumFuseballs is 5.
- Verify released Fuseballs retain existing behavior.
- Verify Flipper Tankers continue releasing two Flippers.
- Verify no Pulsar or mixed cargo appears.
- Verify Straight07 death/re-entry remains crash-free.

Manual acceptance remains pending.

## Final Git state

- Worktree: `C:\Users\nrnob\source\repos\Tempest-Level33`
- HEAD: detached at `8df8ded499074418b9658d54eb56020ae3b784c6`
- The candidate remains unstaged and uncommitted.
- Nothing was staged, committed, or pushed.
- The original worktree was not modified.

LEVEL 33 FUSEBALL CARGO RELEASE BEHAVIOR CORRECTED — READY FOR MANUAL RETEST

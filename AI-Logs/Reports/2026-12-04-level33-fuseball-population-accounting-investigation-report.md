# Level 33 Fuseball Population-Accounting Fail-First Investigation

## Executive summary

**Task class:** Read-only gameplay bug investigation with temporary test diagnostics  
**Manual defect:** Neal's report that a Fuseball-carrying Tanker releases no Fuseballs on Blaster-shot destruction or rim/top arrival remains authoritative and unresolved. This investigation did not retest or correct those behaviors.  
**Result:** The proposed latent-cargo exclusion theory is disproved for the current Level 33 selector/admission path. Existing unresolved Fuseball cargo identities are included as species obligations immediately when the Tanker is committed. Normal direct admission reaches, but does not exceed, `MaximumFuseballs = 5`.

The prior release correction is not accepted as a gameplay fix. No production source or permanent test was changed.

## Starting state and authority

- Worktree: `C:\Users\nrnob\source\repos\Tempest-Level33`
- HEAD: detached at `8df8ded499074418b9658d54eb56020ae3b784c6`
- The pre-existing candidate had extensive unstaged Level 33 and architecture changes plus untracked candidate reports/tests. These were present at task start and preserved.
- The index was empty at task start. The original `Tempest` worktree was not modified.
- Read the Level 33 implementation report and prior Fuseball cargo-release correction report named by the task.
- Confirmed `MaximumFuseballs` is 5; it was not changed or reinvestigated.
- No ROM, MAME, screenshots, videos, palette, speed, movement, or unrelated subsystem investigation was performed.

## Population categories

These are separate counts, not interchangeable actor or physical-slot totals:

- **Active direct Fuseballs:** Fuseball actors representing unresolved original Fuseball identities.
- **Pending direct Fuseballs:** direct originals awaiting activation; none arose in the diagnostic.
- **Latent Fuseball cargo:** allocated cargo identities owned by a Fuseball Tanker and still in `Latent` state.
- **Released/pending cargo Fuseballs:** cargo identities represented by active Fuseball actors or pending shot activation.
- **Unresolved direct obligations:** `Level3WaveLedger.CountUnresolvedOriginalsOfType(Fuseball)`.
- **Unresolved cargo obligations:** `Level3WaveLedger.CountUnresolvedCargoSpecies(Fuseball)`, including latent cargo.
- **Effective selector count:** `GetLevel33FuseballUnits(ledger)`, the sum of unresolved direct obligations and unresolved Fuseball cargo obligations.
- **Physical active actors:** current gameplay actor lists; latent cargo is not an active actor or active physical slot.

The effective Fuseball species count is not the global physical-slot count.

## Diagnostic method

A temporary test created ordinary Level 33 original Eggs through the existing `Level.UpdateEggRelease` path, advanced real Eggs to `ReadyToHatch`, then passed them through `Level.HatchReadyMixedEnemies` with the production `CreateLevel3MixedEnemy` and `AddHatchedEnemy` methods. A bounded deterministic `Random` selected the sequence needed to exercise a Fuseball Tanker followed by direct admissions. No actors were manually inserted.

The temporary test was run and then deleted. The only lasting files added for this task are the required prompt and report.

## Scenario A — admission reservation

The production selector first admitted one Pulsar and one direct Fuseball, then admitted a Fuseball-carrying Tanker. Immediately before that Tanker, the unresolved direct Fuseball count was 1 (within the requested limit of 3 or fewer).

Immediately after Tanker admission:

| Category | Count |
|---|---:|
| Active direct Fuseballs | 1 |
| Pending direct Fuseballs | 0 |
| Latent Fuseball cargo identities | 2 |
| Released/pending cargo Fuseballs | 0 |
| Unresolved direct Fuseball obligations | 1 |
| Unresolved Fuseball cargo obligations | 2 |
| Effective selector count | 3 of 5 |

The two cargo identities are created by `Level3WaveLedger.CommitOriginalAsTanker` and are counted as unresolved Fuseball species by `GetLevel33FuseballUnits` before either cargo identity is materialized. Therefore, the selector does not regard this state as full at five; it does reserve the two identities, raising its effective count from 1 to 3 immediately.

**Scenario A: PASS.** Latent cargo increases the effective Fuseball obligation count at admission.

## Scenario B — direct admission after latent cargo exists

With the two Fuseball cargo identities still latent, the normal Level 33 production selector admitted two additional direct Fuseballs. It then reached:

| Category | Count |
|---|---:|
| Active direct Fuseballs | 3 |
| Pending direct Fuseballs | 0 |
| Latent Fuseball cargo identities | 2 |
| Released/pending cargo Fuseballs | 0 |
| Unresolved direct Fuseball obligations | 3 |
| Unresolved Fuseball cargo obligations | 2 |
| Effective selector count | 5 of 5 |

The next original was admitted as a Pulsar, not a direct Fuseball. At the cap, the selector's effective Fuseball count remained 5. No production path reached 5 direct Fuseballs plus 2 latent cargo identities, or any equivalent unresolved Fuseball identity total above 5.

**Direct Fuseballs can be admitted after latent cargo exists, but only into the remaining species capacity.** Here two direct admissions used the two open places, bringing the sum to exactly five; subsequent direct Fuseball availability was exhausted.

**Scenario B: PASS; no over-admission reproduced.**

## Effective availability and earliest causal seam

`TempestGame.GetLevel33FuseballUnits` computes:

```text
unresolved original Fuseball identities
+ unresolved Fuseball cargo identities
```

`Level33WaveSelection.SelectOriginalType` uses this effective count for direct Fuseball availability. The Tanker path passes the same ledger-derived value to `SelectTankerCargoSpecies`; that selector permits a Fuseball pair only when the existing unresolved Fuseball obligation count plus two does not exceed `MaximumFuseballs`.

The Tanker is committed to the ledger as a Tanker with two typed cargo identities before the factory returns the actor. Those cargo entries start in `Latent` state, and `CountUnresolvedCargoSpecies` includes them because they are not terminal.

The earliest accounting seam that would have needed to omit latent cargo is therefore `GetLevel33FuseballUnits` / `CountUnresolvedCargoSpecies`. Current code does not omit it. No incorrect accounting divergence was found in the theory's proposed admission chain.

## Scenario C and release-time clamp

Scenario C was **not run**: Scenario B did not reproduce over-admission, and the task directs stopping at the first contradictory fact rather than broadening the release investigation.

The bounded production state nevertheless permits the exact clamp calculation to be checked without triggering another release path:

- Active Fuseball actors before release: 3.
- Pending shot-released Fuseball cargo before release: 0.
- Release clamp's species capacity: `max(0, 5 - 3 - 0) = 2`.
- Physical child capacity after removing the Tanker: 2.
- Resulting child capacity: `min(2, 2) = 2`.

Thus, for the measured reachable state, the release-time clamp would allow both already-existing cargo identities to materialize; it would not suppress them. The clamp counts active and shot-pending actors rather than latent obligations, but the selector has already reserved those latent obligations, leaving exactly two units of headroom at release.

The existing `FuseballCargoReleaseDoesNotExceedMaximumFuseballs` test also passed. Its fixture manually supplies four active Fuseballs before a two-unit latent cargo release; that is not evidence that normal production admission can reach an over-cap state. It protects the clamp's cap behavior, not the disputed production reservation theory.

## Validation

- **PASS — temporary production-path diagnostic:** 1 passed, 0 failed. Covered admission reservation, post-cargo direct selection, exact unresolved identity counts, and reachable release-capacity arithmetic.
- **PASS — existing `ProductionTankerDispatchSelectsOneTypedFuseballCargoPair`:** 1 passed.
- **PASS — existing `FuseballCargoReleaseDoesNotExceedMaximumFuseballs`:** 1 passed.
- **PASS — `git diff --check`.**
- No full suite, Release build, campaign profile, protected playback, interactive game, MAME, or ROM work was run.
- No production source was changed. The temporary diagnostic test was removed.

## Final worktree and disposition

- Added the exact supplied prompt at `AI-Logs/Prompts/2026-12-04-level33-fuseball-population-accounting-investigation-prompt.md`; its SHA-256 matched the read-only attachment.
- Added this report.
- The pre-existing candidate work remains untouched and unstaged; nothing was staged, committed, or pushed.
- Manual gameplay acceptance remains pending, and Neal's reported no-release behavior remains a blocking defect.
- No correction surface is recommended from this theory; the source already accounts for latent Fuseball identities during selector/admission.
- The release-time clamp remains unchanged.

## Theory disposition

**THEORY DISPROVED**

The first contradictory fact is that immediately after a Fuseball Tanker is admitted, `GetLevel33FuseballUnits` counts both latent Fuseball cargo identities. The production selector then admits direct Fuseballs only until the combined unresolved total reaches 5. The proposed latent-exclusion → direct over-admission → release-clamp suppression chain is not present in the measured production path.

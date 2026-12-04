# Tempest Post-Level-32 Architecture Validator Experiment Report

Date: 2026-12-03

## Executive summary

PASS for a narrow, read-only `LevelPolicyValidator` and capability inventory prototype.

The experiment establishes that construction-time validation can detect:

- missing or contradictory primary ROM wave-policy dispatch;
- shared-center endpoint-hinge configurations missing ROM lane-angle metadata;
- lane-angle metadata/count mismatches;
- unresolved effective gameplay tuning;
- loss of the Level 32 terminal boundary.

The prototype does not alter `LevelConfiguration` ownership, simulation, actor lifecycles, RNG, update order, rendering, recording, or progression behavior.

The Level 27/28 compatibility pairing is intentionally retained by the validator rather than being treated as accidental overlap.

## Starting state

- Starting branch: `master`
- Starting and final baseline HEAD: `0d76e904faabd72630d50e52a42420903ca81020`
- Starting upstream: `origin/master`
- Starting status: pre-existing tracked modifications under `.github/copilot-instructions.md` and the Level 30/31 closeout reports, plus extensive unrelated untracked AI, reference, scratch, and protected-local material.
- Index/staging: no staged changes.
- The HEAD exactly matched the architecture-assessment baseline.
- Master and `origin/master` were both at `0d76e904faabd72630d50e52a42420903ca81020`.

## Git synchronization findings

Normal `git fetch --prune --tags` succeeded. The fetch discovered `origin/experiment/architecture-redesign`.

- Remote experiment branch tip: `0d76e904faabd72630d50e52a42420903ca81020`
- Remote master tip: `0d76e904faabd72630d50e52a42420903ca81020`
- Local master: `0d76e904faabd72630d50e52a42420903ca81020`
- Master versus remote experiment: 0 commits ahead / 0 commits behind.
- Remote experiment versus master: identical merge-base/tip.
- The experiment branch had no local branch before this task.

A local `experiment/architecture-redesign` branch was created tracking `origin/experiment/architecture-redesign`. No merge, rebase, reset, pull, push, force operation, stash, or file overwrite was performed.

## Architecture assessment state

`TEMPEST-ARCHITECTURE-ASSESSMENT.md` was present as an untracked project-root file. It was not present on master or the remote experiment branch. It remains untracked and preserved. No reconciliation commit was created because the branch and master already contained the identical accepted baseline and the required update was only the preserved untracked assessment.

The experiment did not modify the assessment. Its hypothesis that construction-time validation is the safest first prototype is consistent with the implementation and source evidence.

## Baseline manifest

- Repository: `nrnoble/Tempest-CSharp`
- Production checkpoint: Levels 1-32 accepted and Level 32 terminal.
- Level 33 and later: unsupported.
- Current experiment branch: `experiment/architecture-redesign`
- Master/production recovery authority remains at the accepted Level 32 baseline commit.
- Relevant authority documents read:
  - `.github/copilot-instructions.md`
  - `TEMPEST-BEHAVIOR-SPEC.md`
  - `TEMPEST-DEVELOPMENT-NOTES.md`
  - `TEMPEST-POST-LEVEL32-ARCHITECTURE-EXPERIMENT-PLAN.md`
  - `TEMPEST-ARCHITECTURE-ASSESSMENT.md`
  - `AI-Logs/Reports/2026-12-03-level32-final-closeout-report.md`
- Production configuration and progression:
  - 32 contiguous production definitions from `LevelConfiguration.Level1` through `LevelConfiguration.Level32Production`
  - `LevelProgression.GetLastProductionLevel()` resolves to Level 32
  - `LevelProgression.GetProductionLevel(33)` resolves to null
- Existing accepted deterministic campaign gate:
  - `TEMP/GameplayRecordings/lvl1-16.json`
  - `CampaignProfileTests.AcceptedRecordingMatchesEveryCheckpointAndFinalTelemetry`
- Relevant Level 31/32 contracts:
  - `Level31ProductionTests`
  - `Level32ProductionTests`
  - repeated-shape/presentation, canonical metadata, transition, host-speed, composition, and invincibility contracts

## Architecture inventory

Semantic responsibility inventory:

- Core level identity/data: `LevelConfiguration` construction properties, `LevelDefinition`, board/palette identity, effective gameplay parameter override, exit policy, and supply.
- Wave selection: per-level `LevelNWaveSelection` classes plus concrete `UsesLevelN...RomWavePolicy` selectors.
- Actor tuning: `FlipperConfiguration`, holdoff, maximum enemy shots, bullet speed, and Pulsar/Fuseball/Spiker tuning.
- Movement: `FlipperPivotGeometry`, `BelowRimFlipperProgram`, `RomFlipperLaneAngles`, and Tanker cargo movement policies.
- Cargo/reconstruction/lifecycle: `UsesLevel16FlipperCargoReuse`, Tanker cargo routing, `UsesGenericRomDeathReconstruction`, and terminal conversions.
- Presentation: `LevelDefinition`, canonical repeated-shape owners, ROM presentation metadata, and Atari calibration.
- Progression/completion: `LevelProgression` identity chain and terminal `null` return after Level 32.

Important actual source findings:

- `LevelConfiguration` remains the central construction/catalog/compatibility record. This validator does not split or migrate those roles.
- Primary ROM wave selectors are independently supplied Boolean properties. Reflection can inventory and count exact `UsesLevelNRomWavePolicy` names safely.
- Level 31 deliberately combines `UsesLevel11ParameterDevelopmentBaseline` with `UsesLevel31RomWavePolicy`.
- Level 32 deliberately combines `UsesLevel11ParameterDevelopmentBaseline`, `UsesLevel32RomWavePolicy`, and Level 16 cargo reuse.
- Level 28 intentionally combines the Level 27 and Level 28 ROM-wave selectors; it was not treated as accidental overlap.
- Level 32 repeated Level 16 presentation and Flipper/cargo semantics but also requires `RomFlipperLaneAngles` for shared-center endpoint-hinge pivots.
- Level 31 reuses Level 15 presentation/pivot behavior and has distinct host tuning selector dispatch.
- `TempestGame` contains many level-identity and range predicates, but no validator implementation changed any consumer.

## Confirmed invariants

1. `LevelProgression` must contain contiguous displayed production levels 1 through 32.
2. Level 32 must be terminal and Level 33 must remain unresolved as production.
3. Every ROM-wave-policy level from 7 through 32, except the established Level 15 baseline, must expose exactly one primary exact `UsesLevelNRomWavePolicy`, with the documented Level 27/28 compatibility pair exception.
4. `EndpointHinge` plus a continuous tube with repeated vertices requires `RomFlipperLaneAngles`.
5. If present, `RomFlipperLaneAngles.Count` must equal `PlayableLaneCount`.
6. Effective gameplay tuning resolution must not throw for holdoff or enemy-shot capacity.
7. Flipper climb speed and depth must be positive and finite.

Evidence:

- Level 32 closeout/source: omitted lane-angle metadata caused an invalid shared-center pivot path.
- Level 31/32 tests establish distinct primary selectors and host tuning.
- `Level.TryGetRomSharedCenterAnglePath` directly requires lane-angle metadata for continuous repeated vertices and uses it only in the endpoint-hinge path.
- Existing production progression and 31/32 closeout contracts establish the terminal boundary.

## Rejected or uncertain invariants

- “Every Boolean combination must be mutually exclusive” — rejected. Level 31/32 intentionally combine baseline and level-specific policy properties.
- “Every EndpointHinge configuration requires lane-angle metadata” — rejected after tests showed this is not a general requirement. The safe condition is a continuous repeated-tube endpoint-hinge path.
- “The Level 27/28 pair is two contradictory policies” — rejected. Current source intentionally establishes a compatibility pairing.
- Any universal actor-tuning bundle — deferred. The current source contains heterogeneous project translations and compatibility baselines that are not ready for one coercive schema.
- Canonical presentation binding was inventoried but not made a new universal construction invariant because the existing catalog and tests already own that stronger shape/presentation contract.

## Decision gate

PASS for the narrow validator/capability inventory.

The validator is practical, source-backed, and does not require exceptions that merely reproduce arbitrary current branching. It is also diagnostic enough to identify level, invariant, and policy/metadata detail.

The experiment does not yet support migrating policy ownership or introducing semantic adapters.

## Implementation

Added:

- [LevelPolicyValidator.cs](../../src/Tempest.Game/Levels/LevelPolicyValidator.cs)
- [LevelPolicyValidatorTests.cs](../../tests/Tempest.Game.Tests/LevelPolicyValidatorTests.cs)

The implementation provides:

- production-level capability inventory;
- one-level and production validation;
- diagnostic issue records;
- primary exact-policy discovery through public property reflection;
- repeated-vertex/shared-center metadata validation;
- terminal-boundary validation;
- effective tuning resolution checks.

No existing source or test was rewritten to satisfy the validator.

## Validation

### PASS: focused validator tests

- 5/5 passed.
- Covered accepted production pass, missing lane-angle metadata, contradictory policy selection, Level 31/32 regression classes, and capability inventory.

### PASS: relevant configuration and regression gate

- 39/39 passed.
- Included `LevelPolicyValidatorTests`, `LevelConfigurationTests`, `Level31ProductionTests`, `Level32ProductionTests`, and `CampaignProfileTests`.

### PASS: full solution suite

- 2,271/2,271 tests passed.
- 0 failures or skips.

### PASS: fresh Release build

- `dotnet build TempestCSharp.slnx --configuration Release --no-incremental`
- 0 warnings, 0 errors.

### PASS: deterministic campaign gate

- The campaign/profile regression in the 39-test scoped gate passed.
- No recording or profile was modified or regenerated.

### PASS: diff check

- `git diff --check` passed.

## Deterministic compatibility

No effective gameplay or presentation source was changed, so the campaign/profile oracle and full suite remain compatible. The accepted `lvl1-16` profile test passed in the scoped gate. There was no recording mismatch or expected-oracle update.

## Files changed

- Added `src/Tempest.Game/Levels/LevelPolicyValidator.cs`
- Added `tests/Tempest.Game.Tests/LevelPolicyValidatorTests.cs`
- Added this report
- Added `AI-Logs/Prompts/2026-12-03-architecture-validator-experiment-prompt.md`

No assessment or production authority document was changed.

## Final Git state

- Current branch: `experiment/architecture-redesign`
- HEAD: `0d76e904faabd72630d50e52a42420903ca81020`
- Upstream: `origin/experiment/architecture-redesign`
- Ahead/behind: 0/0.
- Master: `0d76e904faabd72630d50e52a42420903ca81020`
- Staging: empty.
- Tracked pre-existing modifications remain in `.github/copilot-instructions.md`, the Level 30 closeout report, and the Level 31 closeout report.
- Unrelated untracked AI logs, process audits, reference/user assets, and the architecture assessment remain untracked or outside the experiment change set.
- Added source/test/report/prompt files remain untracked at closeout; no stage or commit was performed.

## Blocked or unresolved

No validation blocker remains. A pre-existing interactive executable lock was stopped by exact PID 71428 before the retry; the retry and subsequent validations passed.

Manual acceptance: not required for this invariant-only change. The interactive game was not launched.

## Recommended next architecture decision

**Retain only the validator/capability inventory.**

This milestone supports validation and capability visibility, but it does not establish that broader semantic adapters or policy bundles improve consumer complexity enough to justify migration. The evidence is sufficient to retain the narrow prototype and defer adapter/catalog migration until a separately authorized follow-up.

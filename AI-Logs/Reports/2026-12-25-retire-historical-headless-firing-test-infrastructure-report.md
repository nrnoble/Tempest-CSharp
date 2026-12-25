# Retire Historical Headless Firing Test Infrastructure

## Status

**IMPLEMENTATION COMPLETE; commit and push closeout performed after this
report was staged.** The final commit hash, exact push command/result, remote
verification, and final Git state are reported in the task closeout message.

## Starting state

- Branch/upstream: `master` / `origin/master`.
- Starting HEAD: `83a260cc7ed9fbbecbfe56bc2ed417fc754d675a`
  (`Reconcile accepted documentation and repository ignore rules`).
- Starting index: empty.
- Starting tracked modifications: the seven files classified by the
  `2026-12-25-final-source-test-worktree-reconciliation-report.md`.
- The two unrelated production modifications in `DebugController.cs` and
  `Program.cs` remained present and were preserved.
- The starting untracked historical files included
  `CorrectedLevel7FiringTimingPilotTests.cs` and
  `CrossLevelFiringTimingValidationTests.cs`.

## Cleanup boundary

Deleted obsolete untracked source files:

- `tests/Tempest.Game.Tests/CorrectedLevel7FiringTimingPilotTests.cs`
- `tests/Tempest.Game.Tests/CrossLevelFiringTimingValidationTests.cs`

Removed all identified historical firing-pilot working-tree hunks from:

- `tests/Tempest.Game.Tests/DebugControllerTests.cs`
  - removed duplicated cadence/recording/playback composition tests;
  - removed protected-recording pilot cadence tests;
  - removed the pilot-only repository-root helper.
- `tests/Tempest.Game.Tests/HeadlessLevel1PlayerTests.cs`
  - removed support for pilot-only Levels 8/12/16, starting-level completion
    stopping, and pilot outcome/lives/transition fields.
- `tests/Tempest.Game.Tests/HeadlessPlayerMilestone3Tests.cs`
  - removed pilot-only displayed-level, actor-height, shot-ordinal,
    lifetime-start/end, and level-completion censoring telemetry.
- `tests/Tempest.Game.Tests/HeadlessPlayerMilestone4Tests.cs`
  - removed pilot-only composite seed/variant/species/origin identities and
    associated aggregation/correction tests.
- `tests/Tempest.Game.Tests/HeadlessPlayerMilestone5Tests.cs`
  - removed the original-pair pilot CSV generation, immutable-artifact
    checks, matched-seed recording generation, and related CSV helpers.

The five tracked test files now match `HEAD`. Because these removals restored
pre-existing uncommitted pilot edits to the committed baseline, they do not
appear as tracked deletions in the cleanup commit. The two deleted pilot files
were untracked, so their physical deletion is also not represented as a Git
tree deletion. The paired AI-Logs files record the cleanup, while production
source and unrelated worktree changes are deliberately excluded.

## Dependency verification and preserved coverage

- No remaining source/test references were found for:
  - `CorrectedLevel7FiringTimingPilotTests`
  - `CrossLevelFiringTimingValidationTests`
  - `AdaptivePhysicalActorCompositeIdentity`
  - `StopAtStartingLevelCompletion`
- Shared committed Headless helpers and current behavioral tests were
  preserved.
- `EnemyFiringGovernorTests` continues to cover the shared 20 Hz cadence,
  governor behavior, projectile capacity, and deterministic firing.
- `GameplayRecordingTests` continues to cover recording cadence metadata,
  version-1/version-2 legacy playback fallback, and cadence round-tripping.
- `EnemyFiringCliTests` continues to cover recording/playback composition,
  invalid values, duplicate rejection, and explicit CLI override precedence.
- Passive production telemetry remains covered by current firing/governor
  contracts.
- Current adaptive controller behavior remains covered by focused
  `VisibleAdaptivePlayerTests`, including selected lives, movement/maneuver
  invariants, active replanning, and Pulsar cargo safety.
- Pulsar cargo lifecycle and tanker projectile lead coverage remain unchanged.

No production gameplay, RNG, collision, recording/playback, controller,
Super Zapper, Pulsar, telemetry, or presentation code was changed.

## Validation

Fresh Release build:

```powershell
dotnet build TempestCSharp.slnx -c Release --no-restore --no-incremental -v minimal
```

Result: **PASS — 0 warnings, 0 errors.**

Focused VSTest regression run:

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj -c Release --no-restore --no-build `
  --filter "FullyQualifiedName~EnemyFiringGovernorTests|FullyQualifiedName~EnemyFiringCliTests|FullyQualifiedName~GameplayRecordingTests|FullyQualifiedName~TankerProjectileLeadTests|FullyQualifiedName~Level36PulsarCargoLifecycleTests|FullyQualifiedName~VisibleAdaptivePlayerTests.VisibleModeUsesSelectedStartingLives|FullyQualifiedName~VisibleAdaptivePlayerTests.SelectedManeuverMovesOneLanePerTickWithoutKeyInput|FullyQualifiedName~VisibleAdaptivePlayerTests.ActiveManeuverReplansWhenANewThreatBlocksTheRemainingRoute|FullyQualifiedName~VisibleAdaptivePlayerTests.PotentialPulsarCargoCancelsUnsafeSpikerManeuverAndPreservesFire" `
  --blame-hang-timeout 3m -v minimal
```

Result: **PASS — 136 passed, 0 failed, 0 skipped.**

Dependency and whitespace verification:

- deleted files absent: **PASS**;
- deleted-infrastructure symbol search: **PASS, no references**;
- `git diff --check`: **PASS**;
- `git diff --cached --check`: required after selective staging.

No broad solution suite, 50-death stress test, MAME work, image/frame
analysis, or interactive gameplay launch was performed.

## Selective staging and closeout

Stage only:

- this report;
- `AI-Logs/Prompts/2026-12-25-retire-historical-headless-firing-test-infrastructure-prompt.md`.

Do not stage:

- `src/Tempest.Game/Debug/DebugController.cs`;
- `src/Tempest.Game/Program.cs`;
- `.cursor`, MAME plans/configuration, recordings, CSV datasets, user data,
  audio, ROM/reference material, `TestResults`, or historical AI-Logs.

Commit subject:

`Retire obsolete headless enemy-firing test infrastructure`

Manual acceptance: **not applicable** for this repository-maintenance cleanup.

## Preserved limitations and ambiguity

- The historical CSV reports, gameplay recordings, MAME material, user data,
  audio assets, generated `TestResults`, and unrelated AI-Logs remain
  preserved.
- The committed Headless milestone test files and shared helpers remain in the
  repository; only the identified uncommitted firing-specific pilot additions
  were removed.
- The two unrelated production worktree modifications remain preserved and
  unstaged.

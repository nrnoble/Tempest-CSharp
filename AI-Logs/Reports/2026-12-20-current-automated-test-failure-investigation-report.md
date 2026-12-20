# Current Automated Test Failure Investigation

## Executive summary

**Disposition: INVESTIGATION COMPLETE / NO PRODUCTION DEFECT ESTABLISHED.**

A fresh bounded Release suite completed with **3,027 passed, 23 failed, and 0
skipped (3,050 total)**. No test host, build, timeout, or security restriction
occurred. All 23 failures are explained by stale/over-constrained test
expectations or test-harness artifacts:

- 16 deterministic fixtures inherit the newly accepted 20 Hz production firing
  default but assert setup/timing outcomes established with the former
  27.34375 Hz default.
- 1 A/B fixture no longer creates a variant difference because both variants
  resolve to 20 Hz.
- 1 Level 200 HUD test expects `"00"` although accepted live formatting renders
  200 as `"0"`.
- 5 artifact-generating tests fail because their protected output files already
  exist and the tests intentionally refuse overwrite.

No production or test source was changed.

## Starting state and preservation

- Branch: `master`
- HEAD: `20b5b95ba2ef3b2c9b6d01eba8cd9ead62ab5f0f`
  (`Record starting-level closeout verification`)
- Upstream: `origin/master`, matching at investigation start
- Index: empty
- Tracked worktree: 17 pre-existing modified files, including gameplay
  firing/recording code and headless/telemetry tests
- Untracked work: substantial pre-existing AI logs, protected/user material,
  `.cursor`, and two added firing tests
- Existing `src/Tempest.Game/bin`, `src/Tempest.Game/obj`,
  `tests/Tempest.Game.Tests/bin`, `tests/Tempest.Game.Tests/obj`, and
  `tests/Tempest.Game.Tests/TestResults` artifacts were preserved

## A. Current test baseline

Command run:

```text
dotnet test TempestCSharp.slnx --configuration Release --nologo --results-directory "<session-current-test-baseline>" --logger "console;verbosity=minimal" --logger "trx;LogFileName=current-test-baseline.trx" --blame-hang-timeout 3m
```

Execution bounds:

- VSTest per-test hang limit: 3 minutes
- Whole-process bound: 15 minutes
- Actual duration: 24 seconds
- Result: completed normally, process exit code 1 because 23 tests failed

Counts:

```text
Passed:   3027
Failed:     23
Skipped:     0
Total:    3050
```

There were no test-host, build, Application Control, Smart App Control, missing
dependency, timeout, crash, or environmental failures. Restore and Release
compilation completed as part of the test command.

## B. Failure inventory and classification

### 1. Cadence-sensitive deterministic fixtures — 16 failures

**Classification: obsolete test expectations / test fixture defects.**

These tests cover identity, reconstruction, movement, life reset, or telemetry
but implicitly use the production default. Their exact random checkpoints and
tick counts were established when that default was 27.34375 Hz. Production now
correctly uses the accepted 20 Hz project translation, so the shared firing RNG
stream and opportunity timing alter fixture setup before the intended
assertion.

Failures:

1. `Level15TubeCandidateTests.DirectFuseballShotResolvesItsOriginalIdentity`
2. `Level15FuseballPolicyTests.LevelFifteenBaselineSelectsFuseballAndKeepsItNonterminalWhileSupplyRemains`
3. `Level16ProductionTests.TerminalLevelSixteenSpikerConvertsThroughTheProductionLedger`
4. `Level15TubeCandidateTests.DirectFuseballReconstructsAsTheSameGenericOriginalAfterDeath`
5. `Level15TubeCandidateTests.SeededDirectStartCandidateWaveConservesEveryIdentityBeyondStartup`
6. `Level15TubeCandidateTests.DirectFuseballZapResolvesItsOriginalIdentity`
7. `HeadlessPlayerMilestone5Tests.CapacityRejectedTankerAttemptDoesNotCreateEventOrReloadDelay`
8. `HeadlessPlayerMilestone5Tests.SameLaneTankerAndSpikerShotsRetainTheirActualActorIdentities`
9. `HeadlessPlayerMilestone5Tests.UnknownAttributionRemainsUnknownForAnOtherwiseRealCapturedShot`
10. `Level200PulsarDiagnosticTests.RepeatedPlayerDeathReconstructionKeepsMixedLevel17IdentityThroughProductionAdmission`
11. `Level26ProductionTests.ReleasedCargoReconstructsAsGenericObligationsAfterProductionPlayerDeath(True)`
12. `Level26ProductionTests.ReleasedCargoReconstructsAsGenericObligationsAfterProductionPlayerDeath(False)`
13. `Level2CanFlipTests.LastSafePivotTickShotWinsOrDeathKeepsCanonicalRenderableState(True, False)`
14. `Level3MixedWaveTests.ConsecutiveOrdinaryDeathsConserveSeveralCarriersCargoEggsAndReentryReserve`
15. `Level7FlipperMovementTests.DeepPlayerShotCargoUsesProgramAndDeathReconstructsItAsGenericSupplyWithoutOldRouteState`
16. `SimulationTests.ProductionLifeResetClearsBulletsAndRearmsFreshFlipper`

Representative immediate mismatches:

- Level 15 expects `Approaching`; current seeded fixture reaches `Roaming`.
- Several Fuseball/ledger tests find no expected Fuseball at the fixed tick.
- Tanker/Spiker identity fixtures observe `Egg` instead of `Escaped`, no
  conversion, missing shot events, or fewer expected projectiles.
- Reset fixtures observe fresh shot delay `0` where they expect the old
  deterministic `77` or `80` ticks.
- Headless three-tick telemetry probes expect two Tanker fires plus one Spiker
  fire, an assumption no longer valid under the accepted 20 Hz opportunity
  schedule.

Evidence:

- `EnemyFiringGovernor.cs` changes the shared default from 27.34375 to 20 Hz.
- `TEMPEST-BEHAVIOR-SPEC.md` and `TEMPEST-DEVELOPMENT-NOTES.md` classify 20 Hz
  as the accepted provisional production project translation for Levels 1-99.
- The durable notes already record the five Level 15 and two Level 26 failures
  as established baseline conditions after the cadence promotion.
- Earlier bounded investigations classify the Level 200 survival failure as a
  probable firing consequence and the Level 15 fixtures as coupled to the
  shared random/firing stream.
- The current production diff has no other gameplay semantic change on these
  paths; the added telemetry fields are observational and existing
  telemetry-passivity coverage passes.

### 2. Invalid A/B variant fixture — 1 failure

**Classification: test fixture defect.**

`HeadlessPlayerMilestone4Tests.GeneratedSeedSetCanBePairedAcrossABVariants`
throws `Neither A/B variant changes the shared base scenario.`

The base scenario now resolves to the 20 Hz default. Variant A is currently a
no-op labeled 27.34375 Hz, while Variant B explicitly selects 20 Hz. Both
therefore produce 20 Hz. The test runner correctly rejects the invalid A/B
experiment.

### 3. Obsolete Level 200 HUD expectation — 1 failure

**Classification: obsolete test expectation.**

`Level200PulsarDiagnosticTests.ConfigurationReusesLevel17ArenaAndPulsarBaseline`
expects `"00"` from `FormatFixedTwoPositionLevel(200)`, but the current
accepted formatter returns `"0"`.

Existing accepted two-position HUD behavior displays levels 1, 7, and 9 without
leading zeros. The formatter intentionally takes `displayedLevel % 100` and
uses ordinary decimal formatting. Therefore Level 200 rendering as `"0"` is
internally consistent; the test's `"00"` expectation is stale.

### 4. Protected output collisions — 5 failures

**Classification: test harness defects.**

All five fail before validating behavior because repeatable automated tests
write to fixed repository/user paths and intentionally refuse overwrite:

1. `CorrectedLevel7FiringTimingPilotTests.TwentyFourHzExtensionUsesImmutableAcceptedArtifactsAndTwentyNewRuns`
2. `CorrectedLevel7FiringTimingPilotTests.CorrectedTwentyLifeLevelSevenOnlyFiringPilot`
3. `HeadlessPlayerMilestone5Tests.FivePostProjectileDefenseLevel7RecordingsAreCreatedAndReplay`
4. `HeadlessPlayerMilestone5Tests.FivePostRimFlipperStrategyLevel7RecordingsReplayThroughPlaybackSession`
5. `HeadlessPlayerMilestone5Tests.FivePostProspectiveLaneSafetyLevel7RecordingsReplayThroughPlaybackSession`

The first two target existing AI-Log CSV artifacts; the final three target
existing `UserData/GameplayRecordings` files. Their refusal to overwrite is
correct for immutable artifacts, but fixed-output generation is not a
repeatable normal test-suite operation.

## C. Recommended corrections

### Priority 1: isolate generated artifacts — resolves 5 failures

- Move generation/replay scratch output to a per-test temporary directory.
- Alternatively, separate explicit artifact-generation workflows from the
  normal suite and add read-only validation of immutable accepted artifacts.
- Keep existing AI-Log and `UserData` files unchanged and never auto-regenerate
  them.

Regression risk: low. Validate the five tests in isolation and verify existing
artifacts remain byte-for-byte untouched.

### Priority 2: pin or retarget cadence-sensitive fixtures — resolves 16 failures

For tests whose intended invariant is not the production cadence:

- pass `enemyFiringOpportunityHz: 27.34375` explicitly, preserving the fixture
  seed, tick checkpoints, and historical expected state;
- preserve the small set of dedicated tests that already verify the accepted
  20 Hz production default;
- for the Level 200 soak, use a forced death/reconstruction sequence or the
  explicit fixture cadence so random survival is not part of an identity test;
- for the three headless telemetry tests, pin their cadence or replace the
  hard-coded three-step assumption with a bounded wait for the required
  opportunities.

For any test genuinely intended to validate 20 Hz production behavior, create a
new 20 Hz expectation from independently established behavior rather than
weakening the existing lifecycle/identity invariant.

Regression risk: low to moderate because deterministic timing and random draw
streams are involved. Run the 16 tests as one focused Release filter, then
shared firing, lifecycle, identity, and recording regression groups.

### Priority 3: repair the A/B fixture — resolves 1 failure

Make Variant A explicitly set 27.34375 Hz rather than relying on the old
default:

```text
scenario with { EnemyFiringOpportunityHz = 27.34375 }
```

Keep Variant B explicitly at 20 Hz and retain assertions that reported scenario
values differ.

Regression risk: low. Validate the A/B runner and generated-seed pairing tests.

### Priority 4: update the Level 200 HUD assertion — resolves 1 failure

Change the test expectation from `"00"` to `"0"`, unless a separate
implementation decision explicitly reopens accepted single-digit level
formatting. Do not change production formatting merely to satisfy this stale
assertion.

Regression risk: very low. Validate Level 200 and HUD formatting tests together.

## D. Prioritization

1. Artifact isolation/reclassification: deterministic suite hygiene and
   protection of immutable user artifacts.
2. Cadence fixture correction: largest common-cause cleanup and the most
   important lifecycle/identity regression coverage.
3. A/B variant explicitness: prevents a false experiment from silently
   comparing identical configurations.
4. HUD expectation: isolated one-line stale test correction.

No production correction is currently justified by this baseline.

## E. Remaining uncertainty

The Level 200 repeated-reconstruction test's exact lethal event was not traced
in this read-only investigation. Prior bounded evidence identifies the shared
firing RNG stream as the probable cause and does not establish a ledger defect.
If the recommended fixture isolation does not restore the test, a focused
single-test trace should identify the first lethal event before any production
change is considered.

No new ROM question is required to address the 23 current failures.

## Validation and repository disposition

- Full Release suite: **FAIL** solely because of the 23 classified tests.
- Required baseline completed; it was not rerun.
- No production, test, durable documentation, recording, or protected asset
  changed.
- No interactive game or MAME process was launched.
- No staging, commit, or push occurred.
- Manual acceptance: **not applicable / not requested** for this read-only
  investigation.
- Next step: separately authorize the bounded correction cycle above.

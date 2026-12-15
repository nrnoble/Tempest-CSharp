# Tempest: Headless Player Test Failure Reconciliation

## A. Executive conclusion

**READY WITH DOCUMENTED BASELINE FAILURES.** The ten full-suite failures are
classified: one is the established Level 3 / ExitZoom accepted-recording
mismatch; the other nine were already present at the pre-telemetry firing
checkpoint and recur with the same assertions now. No evidence attributes a
failure to the new telemetry instrumentation. This accepts the measurement
infrastructure as a passive observer of current C# behavior; it does not accept
that behavior as arcade-faithful.

## B. Failure classification

The nine non-playback failures were compared in the 2026-12-14 bounded
pre-telemetry checkpoint: baseline and candidate each had **9 failed, 48
passed**, with the same test names and diagnostics. “Baseline” here means that
recorded provisional firing checkpoint, not a claim that the gameplay behavior
matches Atari or the accepted recording.

| Test | Current failed assertion / error | Subsystem and test path | Prior evidence and classification | Blocks telemetry? |
|---|---|---|---|---|
| `CampaignProfileTests.AcceptedRecordingMatchesEveryCheckpointAndFinalTelemetry` | The campaign comparison fails at Level 3 / `ExitZoom`; expected boundary 2643 is absent. Last passing checkpoint is Level 3 / `Playing` (boundary 1949). | Deterministic accepted-recording/profile comparison; playback infrastructure. | Same first/last checkpoint signature documented before this milestone. **KNOWN BASELINE.** Recording preserved; playback synchronization was not re-investigated. | No |
| `ArcadeFlipperFiringTests.DirectLevel6DiagnosticUsesLevel6AdmissionAndReplaysLevel6` | `Assert.Single(game.EnemyBullets)` fails because the collection is empty (`ArcadeFlipperFiringTests.cs:315`). | Direct production Level 6 admission/firing scenario; expects a Tanker projectile after hatching. | Named in the prior 54/56 Flipper-firing run and in the identical pre-telemetry nine-failure set. **PRE-EXISTING GAMEPLAY-TEST FAILURE; not a telemetry regression.** | No |
| `ArcadeFlipperFiringTests.NaturalLevel6UsesLevelSixAdmissionAndFiringConfiguration` | `Assert.Single(game.EnemyBullets)` fails because the collection is empty (`ArcadeFlipperFiringTests.cs:389`). | Natural production progression to Level 6 and firing scenario; expects a Tanker projectile. | Same prior evidence as the direct Level 6 case. **PRE-EXISTING GAMEPLAY-TEST FAILURE; not a telemetry regression.** | No |
| `Level15FuseballPolicyTests.LevelFifteenBaselineSelectsFuseballAndKeepsItNonterminalWhileSupplyRemains` | At tick 126, `Assert.Single(game.Eggs, egg => egg.OriginalSlotId == 4)` finds no match (`Level15FuseballPolicyTests.cs:19`). | Fixed-seed Level 15 mixed-wave Egg/Fuseball policy and identity. | Same named failure in the pre-telemetry comparison. **PRE-EXISTING SEEDED GAMEPLAY FAILURE.** The expected setup is not reached; this does not establish a Fuseball behavior defect. | No |
| `Level15TubeCandidateTests.SeededDirectStartCandidateWaveConservesEveryIdentityBeyondStartup` | At tick 126, the expected Egg for original slot 4 is absent (`Level15TubeCandidateTests.cs:63`). | Fixed-seed Level 15 wave setup and identity-conservation scenario. | Same named failure in the pre-telemetry comparison. **PRE-EXISTING SEEDED GAMEPLAY FAILURE.** The assertion fails before its later conservation loop. | No |
| `Level15TubeCandidateTests.DirectFuseballZapResolvesItsOriginalIdentity` | Setup expects the sole Fuseball to have original slot 4; actual slot is 3 (`Level15TubeCandidateTests.cs:106`). | Direct `TempestGame` Level 15 Fuseball identity, before zap resolution. | Same named failure in the pre-telemetry comparison. **PRE-EXISTING SEEDED SETUP FAILURE.** | No |
| `Level15TubeCandidateTests.DirectFuseballReconstructsAsTheSameGenericOriginalAfterDeath` | Setup expects the sole Fuseball to have original slot 4; actual slot is 3 (`Level15TubeCandidateTests.cs:168`). | Direct `TempestGame` Level 15 identity before death/reconstruction. | Same named failure in the pre-telemetry comparison. **PRE-EXISTING SEEDED SETUP FAILURE.** | No |
| `Level15TubeCandidateTests.DirectFuseballShotResolvesItsOriginalIdentity` | After the fixture's direct Fuseball updates, `W` is 3 rather than the expected 2 (`Level15TubeCandidateTests.cs:195`); the shot/identity-resolution assertions are not reached. | Direct `TempestGame` Level 15 Fuseball movement/setup and shot test. | Same named failure in the pre-telemetry comparison. **PRE-EXISTING GAMEPLAY TEST FAILURE.** The precise cause of this setup mismatch was not isolated. | No |
| `Level26ProductionTests.ReleasedCargoReconstructsAsGenericObligationsAfterProductionPlayerDeath(resolveOneCargoBeforeDeath: false)` | The pre-death assertion expects the Tanker original state `Escaped`, but observes `Egg` (`Level26ProductionTests.cs:384`). | Level 26 production Tanker/cargo lifecycle before planned player death. | Same case in the pre-telemetry comparison. Earlier analysis considered a firing consequence plausible but did not trace the event. **PRE-EXISTING GAMEPLAY FAILURE; immediate cause unresolved, not attributable to telemetry.** | No |
| `Level26ProductionTests.ReleasedCargoReconstructsAsGenericObligationsAfterProductionPlayerDeath(resolveOneCargoBeforeDeath: true)` | Same assertion: expected `Escaped`, observed `Egg` (`Level26ProductionTests.cs:384`). | Same Level 26 scenario with one cargo unit resolved before the planned death. | Same case in the pre-telemetry comparison. **PRE-EXISTING GAMEPLAY FAILURE; immediate cause unresolved, not attributable to telemetry.** | No |

### Test-path and instrumentation distinction

The Level 6, Level 15, and Level 26 cases construct and step `TempestGame`
directly. They do not use `AdaptiveHeadlessRunHarness`, and none enables
`EnableEnemyActorTelemetryCapture`. The five Level 15 cases therefore do **not**
test adaptive Test Player recognition of Fuseballs. The telemetry harness is
opt-in; separate telemetry passivity coverage and the milestone's 69-test
focused run passed. The current rerun reproduces the gameplay assertions, not a
failure to collect telemetry.

## C. Fuseball finding

**Are the Level 15 Fuseball failures caused by missing adaptive Test Player
support for Fuseballs? No.** The failing tests directly drive the game with
`TempestGame` and fixed `Random(4)` fixtures. They do not run the adaptive
player. Several fail before their intended Fuseball action because the expected
seeded Egg/Fuseball identity or movement setup differs. The exact upstream
cause of those setup differences remains outside this reconciliation.

## D. Routine validation recommendation

Exclude only
`CampaignProfileTests.AcceptedRecordingMatchesEveryCheckpointAndFinalTelemetry`
from routine measurement-milestone pass/fail gating until its separate accepted
recording reconciliation. Do not exclude all playback tests. Keep the Level 6,
Level 15, and Level 26 tests in the regression suite and report their known
pre-existing failures; do not hide them by changing filters.

## E. Measurement readiness and next milestone

Measurement readiness is **READY**: the milestone reported 69 focused tests
passing, including telemetry passivity checks, and its Release build passing
with zero warnings/errors. The nine gameplay failures already existed before
telemetry; the Level 3 recording mismatch has an established baseline
signature. None directly demonstrates incorrect measurement or event capture.
The complete suite is therefore not green, but that does not invalidate passive
measurement infrastructure.

Arcade fidelity is **not assessed** by this result. The ROM behavior and
whether current C# firing matches it remain separate questions. Proceed with
the **read-only Atari ROM Flipper firing investigation**; do not add a gameplay
implementation based on these failures.

## F. Validation and repository status

### Evidence inspected

- The telemetry aggregation milestone report and its focused validation /
  passivity results.
- The 2026-12-14 firing divergence, headless-player validation follow-up, and
  Flipper telemetry-preservation reports. The latter records both Level 6
  failures before telemetry; the follow-up records the same nine Level
  6/15/26 failures in baseline and candidate.
- Current test source for the campaign profile, Level 6 firing, Level 15
  Fuseball/identity, and Level 26 cargo reconstruction assertions.
- Current telemetry call sites and opt-in capture entry point.
- Initial and post-rerun Git status; branch `master`, HEAD
  `282992d4dee502192f92279a7fd30c0eb929cbd2`, tracking `origin/master`,
  one commit ahead at entry. Existing tracked modifications and untracked
  files were present before this task.

### Tests and checks executed

- **Bounded targeted rerun:** only the nine named non-playback failing test
  cases, `--no-build --no-restore --blame-hang-timeout 2m`; **9 failed, 0
  passed**, reproducing the assertions above. Results were directed to a
  unique temporary directory outside the repository.
- **Not rerun:** full solution, 69-test focused milestone group, Release
  build, and campaign playback. The focused run/build results are prior
  milestone evidence, not new validation in this reconciliation.
- No interactive game or manual gameplay test was performed.
- `git diff --check`: **PASS** after adding the logs. Explicit trailing-
  whitespace checks on both untracked log files also **PASS**.

### Files and preservation

- Added this report and its paired prompt only.
- No production code, tests, configuration, recordings, or existing reports
  were modified by this task. No files were staged, committed, or pushed.
- The pre-existing worktree changes and untracked artifacts remain untouched.
- The targeted test-result output was written outside the repository.

**Disposition:** Await Neal's review. The only task-specific exclusion
recommendation is the named Level 3 accepted-recording profile test; retain
other playback coverage and the nine gameplay regression tests.

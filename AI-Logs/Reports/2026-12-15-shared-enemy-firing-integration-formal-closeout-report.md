# Tempest: Shared Enemy-Firing Integration Formal Closeout

## A. Executive disposition

**PARTIAL** - Manual acceptance is explicit and the implementation/validation
scope is complete, but the full suite retains eight known failures and the
immutable Levels 1-16 recording diverges at Level 1 / ExitZoom. No newly
introduced gameplay fix is authorized or performed.

## B. Accepted implementation

Ordinary Flippers, Tankers, and production Spikers now participate in one
shared firing-opportunity phase. The implementation reuses
`EnemyFiringOpportunityScheduler`, `EnemyFiringGovernor`, per-actor delay
state, shared enemy projectile capacity, shared pressure thresholds,
random-before-capacity ordering, and one gameplay RNG stream.

The C# evaluation order is Tankers, then Flippers, then Spikers. This is a
deterministic project translation, not a claim of ROM slot-order fidelity.
The ROM establishes a shared `enm_shoot` mechanism but exact MAME runtime
timing and exact slot-to-C# ordering remain unresolved.

The nominal default remains approximately 27.34375 Hz, documented as a project
timing translation rather than a measured MAME frequency.

## C. Manual acceptance

Neal explicitly accepted the implemented correction:

- Manual gameplay: PASS
- New bugs: NONE
- Regressions: NONE
- Overall firing behavior: improved compared with the beginning of the
  Tanker/Flipper firing investigation
- Exact MAME comparison: remains subjective and unquantified

This acceptance does not establish exact arcade frequency or statistical
equivalence.

## D. Automated validation

Fresh focused validation:

- 568 passed
- 0 failed
- 0 skipped
- Covers shared opportunity scheduling, Flipper/Tanker/Spiker firing,
  mixed-species capacity, delay/RNG order, headless telemetry passivity,
  fixed-seed behavior, cargo, and lifecycle regressions.

Fresh full solution:

- 2799 passed
- 8 failed
- 0 skipped
- 2807 total

Fresh Release build:

- `dotnet build TempestCSharp.slnx -c Release --no-restore`
- PASS
- 0 warnings
- 0 errors

Fresh whitespace validation:

- `git diff --check`
- PASS

## E. Known discrepancies

The immutable accepted Levels 1-16 recording remains unchanged. It now fails
first at Level 1 / ExitZoom, expected recording frame 635; the last passing
checkpoint is Level 1 / Playing. Later checkpoints are not claimed as
validated after that mismatch.

Fresh full-suite failures:

- Five Level 15 Fuseball/identity failures:
  - `DirectFuseballShotResolvesItsOriginalIdentity`
  - `LevelFifteenBaselineSelectsFuseballAndKeepsItNonterminalWhileSupplyRemains`
  - `DirectFuseballReconstructsAsTheSameGenericOriginalAfterDeath`
  - `SeededDirectStartCandidateWaveConservesEveryIdentityBeyondStartup`
  - `DirectFuseballZapResolvesItsOriginalIdentity`
- Two Level 26 cargo-reconstruction failures:
  - `ReleasedCargoReconstructsAsGenericObligationsAfterProductionPlayerDeath`
    for both `resolveOneCargoBeforeDeath` values
- One Level 1 campaign-profile recording divergence

The implementation report's prior Level 6 firing failures did not recur. The
Level 15 and Level 26 signatures remain in the known baseline categories.

## F. Documentation

Updated:

- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- `Tempest Headless Test Player Design Plan.md`

Preserved:

- Shared-firing implementation report
- Atari ROM Flipper-firing investigation report
- Shared-firing implementation prompt
- Formal closeout prompt

## G. Git closeout

- Starting HEAD: `12703b7be50d1aa5345f34aff44df5f944818a7e`
- Implementation commit: `f92714e153ec325d0fe03655554cff52148a84b5`
- Branch: `master`
- Tracked upstream: `origin/master`
- Remote: `https://github.com/nrnoble/Tempest-CSharp.git`
- Push result: `12703b7..f92714e master -> master`
- Local HEAD and `origin/master`: identical at the implementation commit
- Remaining tracked worktree:
  - `.gitignore` modification remains pre-existing and uncommitted
- Remaining unrelated untracked work includes `.cursor/`, existing dated
  AI-Logs, screenshots, and `tests/Tempest.Game.Tests/TestResults/`
- No protected TEMP/UserData or gameplay recording material was committed
- Pre-existing `.gitignore` modification: not staged or committed
- Protected TEMP/UserData, screenshot, `.cursor`, ROM, and recording material:
  preserved and not committed

## H. Deferred work

- Statistical firing-frequency comparison
- Exact MAME runtime timing investigation
- Pulsar/Fuseball ROM shooter-flag interpretation
- Broader Test Player enemy-awareness and adaptive strategies
- Visible adaptive gameplay
- Machine-learning attract-mode exploration

Pulsar and Fuseball conventional-firing behavior was not changed.

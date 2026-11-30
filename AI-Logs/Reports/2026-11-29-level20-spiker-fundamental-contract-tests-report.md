# Level 20 Fundamental Spiker Contract Tests

Date: 2026-11-29

Status: **TEST-INTEGRATION MILSTONE COMPLETE - KNOWN INSTANT-FILL CONTRACT FAILS**

## 1. Executive summary

Added permanent Level 20 end-to-end Spiker/Spike contract coverage without
production behavior changes. The focused Level 20 production class produced
38 PASS and 1 FAIL: Contract 8, the semantic no-instant-multi-lane-fill
corridor, fails against the rolled-back candidate baseline. The remaining
fundamental contracts and the no-Spike negative-fixture replay passed.

## 2. Prompt preflight

- Exactly one valid standalone completion token was verified:
  `TEMPEST-END-LEVEL20-SPIKER-FUNDAMENTAL-CONTRACT-TESTS-COMPLETE`.
- This was a test-infrastructure milestone.
- No production gameplay correction or lifecycle translation was authorized.
- Levels 1-19 remained frozen.
- Level 21+ remained unsupported.
- Both bug recordings remained negative fixtures.
- No interactive game was launched.
- No staging, commit, or push was performed.

## 3. Starting Git/worktree state

- Branch: `master`
- HEAD: `35f63b70be890fbf93bb07f31a8dea2b04ab3d51`
- Tracking: `origin/master`
- Ahead/behind: `0/0`
- The starting worktree already contained tracked Level 20, presentation,
  campaign, and test modifications, plus untracked candidate records and
  protected reference material.
- This milestone added test methods and the required AI-Log prompt/report.

## 4. Current Level 20 baseline

- Level 20 Spiker movement is `1.5f`.
- Ordinary Blaster fire remains destroyable.
- Enemy projectile host speed is `3.0f`.
- Functional persistent Spike state exists.
- The rolled-back instant sequential lane-fill defect remains open.
- Level 20 remains manually unaccepted.

## 5. Authority/freshness classification

- The three required rollback/investigation reports:
  **PROJECT/ROM authority records according to their own classifications**.
- Existing production behavior: **PROJECT TRANSLATION**.
- Synthetic contract tests: **DEVELOPMENT-ONLY**.
- Negative recordings: immutable fixtures, not accepted behavior oracles.
- The accepted campaign profile/recording: accepted project regression
  authority.

## 6. Fundamental behavior clarification

The tests represent Spikers as moving actors that create persistent lane
Spikes, which participate in collision and remain below the rim. Rim contact
and permanent rim parking are not treated as normal below-rim lifecycle.
Ordinary destroyability and projectile lead are retained.

## 7. Valid-corridor definition

The contract suite samples active climb, persistent lane state, collision,
rim constraints, destroyability, projectile lead, completable identity,
starting-Spike distinction, and absence of successive instant near-rim lane
fill. Exact visual growth curves are not asserted.

## 8. Starting-Spike false-positive risk

Contract 10 snapshots all Level 20 starting lanes before Spiker interaction,
then exercises `Spiker.Update` and requires lane state to change dynamically.
It does not use `Spike.Height > 0` at startup as proof by itself.

## 9. Contract 1 result

**PASS** - a real Level 20 `Spiker.Update` path changes persistent lane
state during dynamic interaction, and the resulting lane state remains
associated with the Spike lane and participates in `Spike.IsHitBy`.

## 10. Contract 2 result

**PASS** - ordinary updates produce multiple monotonic Spike-tip changes
before the first known lifecycle transition, with each observed growth delta
bounded by the `1.5f` Spiker operation and without a near-rim jump in this
pre-hop window.

## 11. Contract 3 result

**PASS** - a production `TempestGame.RunOneStep` player shot in a lane
with nonzero Spike state collides with the Spike through the production
target-collision path, shortens it by 10, and removes the shot.

## 12. Contract 4 result

**PASS** - repeated actor updates preserve strictly below-rim Spike tips.

## 13. Contract 5 result

**PASS** - repeated Spiker updates keep the actor below the actual rim
boundary; the baseline transition moves it back to the finite return height
rather than leaving it parked at the rim.

## 14. Contract 6 result

**PASS** - ordinary Shot collision remains capable of destroying lower and
higher legitimate Spiker climb positions.

## 15. Contract 7 result

**PASS** - current projectile lead remains `3.0f > 1.5f` across production
cadence updates.

## 16. Contract 8 result

**FAIL - KNOWN INSTANT-FILL DEFECT** - one 400-update Spiker baseline
scenario fills 16 lanes at or above `rim - 4`, violating the semantic
corridor that successive destination lanes must not be instantaneously
filled near-rim through hop state transfer. Production was not changed.

## 17. Contract 9 result

**PASS** - unresolved Spiker identity remains visible while active and is
resolvable by ordinary destruction/ledger resolution. The test uses no Super
Zapper or timeout waiver.

## 18. Contract 10 result

**PASS** - starting `$E0` lane state is snapshotted independently of
`Spiker.OriginalSlotId`; later Spiker updates are required to change
persistent dynamic lane state.

## 19. Negative instant-fill fixture result

**PASS fixture replay; FAIL semantic contract** -
`lvl-20-instantSpikers.json` loads and replayed deterministically to the
requested 400-boundary window. Contract 8 separately detected the known
instant lane-fill defect. The fixture remains immutable and is not an accepted
growth oracle.

## 20. Negative no-Spike fixture result

**PASS** - `lvl-20-InvisibleSpikes.json` loads and replayed to boundary 400;
active Spiker heights remained below the rim and functional Spike state
remained present. The fixture remains immutable; this is a replay/observability
check against the rolled-back baseline, not manual acceptance.

## 21. Current-baseline classification

- Contract 1: PASS
- Contract 2: PASS
- Contract 3: PASS
- Contract 4: PASS
- Contract 5: PASS
- Contract 6: PASS
- Contract 7: PASS
- Contract 8: FAIL - KNOWN INSTANT-FILL DEFECT
- Contract 9: PASS
- Contract 10: PASS

## 22. Expected known failures

Only Contract 8 is an expected known failure. It precisely represents the
open instant sequential lane-fill defect.

## 23. Newly discovered failures

None. The remaining contracts pass and no other fundamental contract failure
was observed.

## 24. Production integration versus helper coverage

Dynamic growth, rim actor state, rim Spike state, and no-instant-fill behavior
exercise production `Spiker.Update` and real persistent `Level.Spikes`.
Functional collision exercises production `TempestGame.RunOneStep` and
`CheckShotAgainstDevelopmentTargets`/`HitSpike`. Pure mapper and ledger
assertions supplement, rather than replace, those integration paths.

## 25. Tests added/changed

Added 10 contract tests plus 2 negative-fixture replay tests to
`tests/Tempest.Game.Tests/Level20ProductionTests.cs`.

## 26. Production source unchanged

No production source was edited by this milestone. The existing worktree
already contains pre-milestone tracked production diffs; this task did not
change or absorb those diffs.

## 27. Accepted campaign profile result

PASS: the `CampaignProfileTests` filter passed 5/5, including the accepted
recording's all-checkpoint and final-telemetry comparison.

## 28. Recordings/profile unchanged

PASS:

- `TEMP/GameplayRecordings/lvl1-16.json`: unchanged
  SHA-256 `753BE87494690F73BAAB87B0B972EFF2DC7ABFC6EF6AD48117735F1E12E5978A`.
- `tests/Tempest.Game.Tests/TestData/lvl1-16-profile.json`: unchanged
  SHA-256 `E744E55A133B63BA840F1DA41C6EEC741C03A954089F23B9B69210C7BE286C86`.
- Both negative fixtures: unchanged, preserving their known SHA-256 values.

## 29. `git diff --check`

PASS: no whitespace errors.

## 30. Future correction gate

The next production correction must pass in this order:

1. Fundamental Level 20 Spiker contracts.
2. Both negative fixtures.
3. Level 20 candidate tests.
4. Accepted-contract tests.
5. 32-checkpoint campaign profile.
6. Broader/full validation.

A production correction is not ready for manual testing until all
non-conditional fundamental contracts pass.

## 31. Durable-contract recommendations

After Neal manually accepts Level 20, consider promoting these species
semantics to durable requirements: functional persistent lane Spikes, repeated
ordinary-growth progression, Spike/Spiker strict below-rim invariants,
destroyability, projectile lead, lifecycle completion, and no instant
successive lane fill. Keep exact ROM lane sequence and growth curves
conditional on future ROM/manual evidence.

## 32. Unresolved test-observability issues

No stop-condition observability blocker was found. The suite uses real
production update and collision seams and does not require production changes
for state observation.

## 33. Stage/commit/push

No staging, commit, or push occurred.

## 34. Level 20 acceptance status

Level 20 remains manually unaccepted.

## 35. Level 21+ untouched

Level 21+ was not changed or extended.

## 36. Recommended next step

Do not authorize another lifecycle correction in this report. Preserve this
contract suite and the open Contract 8 failure, then return only with a
separate bounded correction milestone.

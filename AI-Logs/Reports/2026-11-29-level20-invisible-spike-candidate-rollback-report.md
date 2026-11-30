# Level 20 Invisible-Spike Candidate Rollback

Date: 2026-11-29

Status: **ROLLBACK COMPLETE - AUTOMATED VALIDATION PASS; MANUAL LEVEL 20 ACCEPTANCE REMAINING**

## 1. Executive summary

Rolled back only the latest Level 20 persistent-state correction. The rejected
`UpdatePersistentSpikeTip`/delayed-normal-comparison integration was removed,
restoring the prior Level 20 candidate baseline in which the source lane and
hop destination are handled by the earlier envelope implementation.

The rollback intentionally restores the earlier instant sequential lane-fill
defect. It does not claim final Level 20 Spiker correctness.

## 2. Prompt preflight

- Exactly one valid standalone completion token was verified:
  `TEMPEST-END-LEVEL20-INVISIBLE-SPIKE-CANDIDATE-ROLLBACK-COMPLETE`.
- This was a surgical rollback milestone.
- Only the latest persistent-state correction was rejected.
- Levels 1-19 were frozen.
- Level 21+ remained unsupported.
- Earlier valid Level 20 candidate work was preserved.
- No interactive game launch was performed.
- No staging, commit, or push was performed.
- Historical prompt/report artifacts were preserved.

## 3. Starting Git/worktree state

- Branch: `master`
- HEAD: `35f63b70be890fbf93bb07f31a8dea2b04ab3d51`
- Tracking: `origin/master`
- Ahead/behind: `0/0`
- Existing tracked modifications remained across campaign, presentation, Level
  20, and test files.
- Existing untracked candidate source, tests, prompts, reports, and protected
  reference material remained.
- Protected recordings, UserData, Videos, and private scratchpads were not modified.

## 4. Manual rejection evidence

Neal manually observed the post-correction Level 20 Spiker head climb to and remain
on the rim, move under the Blaster, and be destroyed by a shot without creating
a Spike behind it. Shots fired down the same lane continued until they hit another
visible object and did not collide with an unseen obstacle.

## 5. Functional-not-invisible Spike distinction

The defect was not merely rendering: no functional Spike state or collision
obstacle was created in the lane. The rollback therefore removed the candidate
integration that produced this no-Spike/rim-stranded-Spiker outcome.

## 6. Level-20-only scope

The manual defect was reported as Level 20 only. Levels 1-19 were not changed.
Level 21+ remained unsupported and untouched.

## 7. Authority/freshness classification

- Manual no-Spike/rim-stranded evidence: **ARCADE-OBSERVED/MANUAL REJECTION**.
- Latest correction: **REJECTED BY MANUAL GAMEPLAY**.
- Earlier byte trace: **ROM-BACKED** for the traced instruction flow.
- Earlier Level 20 candidate implementation: **PROJECT TRANSLATION**.
- Synthetic tests: **DEVELOPMENT-ONLY**.
- Campaign profile/recording: **accepted project regression authority**.

## 8. Supersedes/does-not-supersede

### Supersedes

- The automated PASS disposition of the rejected persistent-state correction as
  acceptable gameplay evidence.
- Delayed `$F1`/normal-tip handling that produced absent functional Spike state.

### Does not supersede

- `$F0/$F1/$F2` byte trace.
- Earlier instant-fill investigation.
- Level 20 speed correction.
- Ordinary destroyability correction.
- Composition/selector correction.
- Shape 4 presentation.
- Campaign profile infrastructure.
- Authority/freshness/process rules.
- Levels 1-19 accepted behavior.

## 9. Desired rollback target

Restore the exact pre-correction candidate state for the persistent source/
destination transition while preserving all earlier Level 20 work.

## 10. Hunk ownership inventory

- **KEEP:** Level 20 speed, destroyability, composition, cargo, selector,
  starting Spikes, envelope policy, Shape 4, and presentation.
- **ROLLBACK:** `UpdatePersistentSpikeTip`, pending normal-comparison state,
  delayed normal `$F1` integration, source/destination replacement semantics,
  and tests/assertions added solely for those semantics.
- **TEST-ONLY REJECTED CANDIDATE:** direct persistent-tip, destination-seed,
  re-hop persistent-state, and near-rim-fill assertions from the latest correction.
- **UNRELATED:** all earlier/frozen Level 1-19 and presentation work.

## 11. Production hunks retained

Retained the narrow `RomNearRim` policy, `$D0` / `1.5f` speed, positive finite
speed validation, projectile `3.0f`, ordinary destroyability, composition,
cargo, and Level 20 lane selection.

## 12. Production hunks reverted

Removed `romHopReturnPendingNormalComparison` and the
`UpdatePersistentSpikeTip` helper. Restored the prior near-rim source
`Height - 4` transition, hop-return behavior, and immediate destination
`$F1` seed behavior.

## 13. Test hunks retained

Retained Level 20 speed, positive movement, starting Spike, near-rim reach,
lane selection, pending behavior, terminal conversion, composition, cargo,
ordinary destroyability, projectile lead, and campaign/profile coverage.

## 14. Test hunks reverted

Removed tests specifically introduced by the rejected persistent-state candidate:
actor-comparison source tips, zero-source next-comparison behavior, nonzero
destination hop preservation, rapid re-hop persistent-state, zero-destination
next-normal-update seed behavior, and the negative near-rim-fill invariant.

## 15. `UpdatePersistentSpikeTip` disposition

Removed. It belonged only to the rejected persistent-state correction.

## 16. `romHopReturnPendingNormalComparison` disposition

Removed. It delayed the latest candidate's normal-tip comparison until the tick
after hop return and was not retained in the pre-correction baseline.

## 17. Delayed `$F1` disposition

Rolled back. The prior candidate's immediate/normal-update timing is restored;
no future Spiker/Spike lifecycle correction is made here.

## 18. Prior visible/collidable Spike behavior restoration

The source lane again receives the prior Level 20 persistent Spike transition,
and nonzero/zero lane state again participates in the pre-correction hop path.

## 19. Instant-fill defect status

The earlier instant sequential near-rim lane-fill defect is intentionally open
and may reproduce again.

## 20. Level 20 speed preservation

Raw `$D0`, host `1.5f`, positive finite movement, and enemy projectile `3.0f`
remain unchanged.

## 21. Destroyability preservation

Ordinary player-shot destroyability remains unchanged.

## 22. Composition/selector preservation

Supply 23, physical envelope 7, Tanker 1-1, Spiker 1-2, Pulsar 2-2,
Fuseball absence, and the ordinary-Flipper exclusion remain intact.

## 23. Cargo preservation

Tanker cargo and cargo Flipper identity handling remain unchanged.

## 24. Levels 4-16 freeze

Levels 4-16 `ExistingAccepted` behavior was not changed.

## 25. Levels 17-19 ineligibility

Levels 17-19 remain Spiker-free and unchanged.

## 26. Focused validation

PASS: `Level20ProductionTests` 27/27.
PASS: Levels 17-19 contract tests 49/49.
PASS: Campaign/profile and gameplay-recording tests 58/58.

## 27. 32-checkpoint campaign result

PASS: the campaign/profile test group preserved the accepted 32-checkpoint
oracle. The known good recording and profile hashes remained:

- Recording: `753BE87494690F73BAAB87C...` / full SHA-256 in validation record
- Recording:
  `753BE87494690F73BAAB87B0B972EFF2DC7ABFC6EF6AD48117735F1E12E5978A`
- Profile:
  `E744E55A133B63BA840F1DA41C6EEC741C03A954089F23B9B69210C7BE286C86`

The profile and source recording have no git diff.

## 28. Level 17-origin recording

PASS:

- 2,609/2,609 frames
- `RecordingCompleted`
- displayed Level 18 `PlayerDying`
- score `8175`
- lives `8`

## 29. Full-suite result

PASS: 2146/2146 tests, 0 failed, 0 skipped.

## 30. Release-build result

PASS: fresh non-incremental Release build succeeded with
`0 Warning(s)` and `0 Error(s)`.

## 31. `git diff --check`

PASS: no whitespace errors.

## 32. Both bug fixtures unchanged

PASS:

- `lvl-20-instantSpikers.json`: preserved, SHA-256
  `E82176366F89060C043B9789752312F8575ADEDB45FE90C2FB6D72A8B1D3F9B4`.
- `lvl-20-InvisibleSpikes.json`: preserved, SHA-256
  `60D9FCFFE92E533DBAB105A89D48EFDED328124D2708CB51E7A5F12B980E9992`.

## 33. Accepted-good recording/profile unchanged

PASS:

- `lvl1-16.json`: unchanged.
- `lvl1-16-profile.json`: unchanged.

## 34. Automated coverage gap

The newest no-Spike/manual defect had been covered only by candidate semantics
without an integration test proving that real Spiker ascent creates nonzero
functional Spike state, participates in collision, grows progressively, does not
connect to the rim, and leaves the Spiker from rim retention. That real
integration coverage was not implemented in this rollback.

## 35. Remaining open defect

The exact correct Level 20 Spiker/Spike lifecycle remains unresolved. The earlier
instant sequential lane-fill defect is intentionally restored as the open
diagnostic baseline.

## 36. Manual commands

Direct Level 20:

```text
dotnet run --project src\Tempest.Game -- --start-level 20 --lives 10
```

Earlier instant-fill fixture:

```text
dotnet run --project src\Tempest.Game -- --playback-file TEMP\GameplayRecordings\Tests\lvl-20-instantSpikers.json
```

Rejected no-Spike fixture:

```text
dotnet run --project src\Tempest.Game -- --playback-file TEMP\GameplayRecordings\Tests\lvl-20-InvisibleSpikes.json
```

## 37. Manual acceptance status

Level 20 remains manually unaccepted.

## 38. Final Git/worktree state

Branch: `master`

HEAD: `35f63b70be890fbf93bb07f31a8dea2b04ab3d51`

Existing tracked/untracked candidate work remains. The rollback changes only the
two production rollback targets and removes the latest test methods from the
candidate test file.

## 39. Stage/commit/push

No staging, commit, or push occurred.

## 40. Level 21+ untouched

Level 21+ remains unsupported and untouched.

## 41. Recommended next step

Neal should manually use the direct Level 20 command or bug-fixture playbacks.
Do not authorize another Spiker lifecycle correction within this rollback.

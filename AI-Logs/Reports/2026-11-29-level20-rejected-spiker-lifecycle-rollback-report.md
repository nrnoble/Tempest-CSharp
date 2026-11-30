# Level 20 Rejected Spiker Lifecycle Rollback

Date: 2026-11-29

Status: **PASS - rejected lifecycle removed; speed correction and recording gates preserved**

## 1. Executive summary

The 2026-11-28 generic maximum-height candidate was rolled back while retaining
the earlier Level 20 `$D0` / `1.5f` speed correction and unrelated Level 20 work.
The recording regression is restored exactly.

## 2. Starting Git/worktree state

- Branch: `master`
- HEAD: `35f63b70be890fbf93bb07f31a8dea2b04ab3d51`
- Upstream: `origin/master`
- Ahead/behind: `0/0`
- Index: no staged changes
- Existing tracked and untracked Level 20 candidate changes were present.
- Protected TEMP, recordings, UserData, Videos, ROM/reference material, and
  private scratchpad material were preserved.

## 3. Manual rejection evidence

Neal rejected the generic maximum-height/lifecycle candidate because it caused
Level 4 and other earlier-level regressions and inappropriate long Spikes.
The candidate was not established as correct for Level 20.

## 4. Reason for rollback

The candidate replaced the successful shared retreat lifecycle with a global
near-rim hop/boundary model and altered earlier-level expectations. The exact
recording gate fell from Level 17 Playing to Level 7 Game Over.

## 5. Desired pre-correction target

The target is the successful 2026-11-28 generic speed-correction state: positive
Level 20 movement and destroyability, old shared Spiker retreat lifecycle,
pre-correction earlier-level behavior, and no near-rim lifecycle candidate.

## 6. Changed-hunk ownership inventory

- **KEEP - earlier Level 20 implementation:** mapping, Shape 4 reuse, palette,
  supply, ranges, starting Spikes, Tanker cargo, Pulsars, firing, progression.
- **KEEP - speed correction:** raw `$D0`, pair `$FE80`, host `1.5f`,
  positive invariant, ordinary-shot consequence, projectile lead.
- **ROLLBACK - rejected candidate:** boundary mapper, hop state, shortest-lane
  behavior, global lifecycle policy, and associated test expectations.
- **UNRELATED - preserve untouched:** presentation, palette, HUD, Tanker,
  Flipper, Pulsar, and Level 21 boundary.

## 7. Production hunks retained

Retained `ActiveSpikerSpeedResolver`, Level 20 `1.5f` resolution, positive
constructor validation, and the rest of the earlier Level 20 candidate.

## 8. Production hunks reverted

Restored `Spiker.cs` to the pre-correction climb/growth/`Growth > 100`/
retreat/return lifecycle while retaining positive finite speed validation.
Removed `SpikerRomBoundaryMapper.cs`, `NearRimHop`, shortest-lane selection,
ROM deep/near-rim clamps, and global `UsesSharedSpikerLifecyclePolicy`.

## 9. Test hunks retained

Retained Level 20 raw `$D0`, `$FE80`, `1.5f`, positive movement, growth,
ordinary shot, projectile lead, completion-ledger, and eligibility coverage.
Earlier Level 17-19 and Super Zapper coverage remained intact.

## 10. Test hunks reverted

Reverted rejected near-rim/hop, shortest-lane, and global lifecycle expectations
in candidate-touched Level 4/7/9/15/16/20/shared test areas. The SimulationTests
and Level15/Level7/Level9/Level4 test files were restored to their
pre-correction candidate state.

## 11. AI-Logs preserved

Preserved the rejected 2026-11-28 prompt/report pair and root-cause reports.
Created the required 2026-11-29 rollback prompt/report pair.

## 12. SpikerRomBoundaryMapper disposition

Removed from production.

## 13. NearRimHop disposition

Removed from `SpikerState`; no candidate hop behavior remains.

## 14. Shortest-lane disposition

Removed from `Spiker.Update`; no generic shortest-lane hop candidate remains.

## 15. Pending-supply lifecycle disposition

Restored the existing level-specific pending-supply behavior and
`ReturnedToReserve` restart semantics.

## 16. Level 15 control restoration

Restored Level 15 terminal test and control behavior to pre-correction semantics.

## 17. Levels 4-16 restoration

Restored earlier synthetic retreat and lifecycle expectations; no global
near-rim behavior remains.

## 18. Level 20 speed resolver preservation

`ActiveSpikerSpeedResolver` remains positive and eligibility-gated.

## 19. Level 20 `$D0`/1.5 preservation

Raw `$D0`, cracked pair `$FE80`, ROM magnitude `1.5`, and host `1.5f` remain.

## 20. Ordinary-shot destroyability preservation

The positive-height ordinary shot path remains unchanged and Level 20 normal
shot destroyability is retained.

## 21. Projectile lead preservation

Enemy-shot host movement remains `3.0f`, greater than Spiker `1.5f`.

## 22. Focused tests

PASS: 199 focused tests covering Level 20, Levels 15/16, 7/9, 17-19, and
Super Zapper.

## 23. `lvl1-16.json` exact result

PASS:
- 35,350/35,350 frames
- `RecordingCompleted`
- displayed Level 17 Playing
- score 134039
- lives 9

## 24. `lvl-17-test.json` exact result

PASS:
- 2,609/2,609 frames
- `RecordingCompleted`
- Level 18 PlayerDying
- score 8175
- lives 8

## 25. Full-suite result

PASS: 2129 passed, 0 failed, 0 skipped.

## 26. Release-build result

PASS: fresh non-incremental Release build succeeded with 0 warnings and 0 errors.

## 27. `git diff --check`

PASS: no whitespace errors.

## 28. Remaining Level 20 maximum-height defect

The earlier premature maximum-height/retreat defect intentionally remains open.
No claim of Level 20 maximum-height acceptance is made.

## 29. Final Git/worktree state

Branch: `master`

HEAD: `35f63b70be890fbf93bb07f31a8dea2b04ab3d51`

The rejection rollback remains uncommitted, with no staged changes.

## 30. Stage/commit/push

None.

## 31. Level 21+

Untouched and unsupported.

## 32. Recommended next step

A future narrower Level 20 maximum-height correction may begin only after Neal
authorizes it. No manual gameplay launch is required for this rollback task.

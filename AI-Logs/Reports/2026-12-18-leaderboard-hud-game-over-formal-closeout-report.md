# Leaderboard, HUD, and Game Over Formal Closeout

## Disposition

**PARTIAL:** The accepted milestone is documented and ready for selective
Git closeout; commit, push, and remote-verification results are pending.

## Accepted functionality

- **Leaderboard:** Eight descending ranked entries; stable equal-score
  placement; three-character spinner/Fire initials entry; timeout preservation;
  persistence of all eight entries; post-game integration; corrected factory
  initials; accepted compact vector presentation and white qualifying-score
  highlighting.
- **Active gameplay HUD:** Dynamic leaderboard high score and initials,
  rightmost high-score/level alignment, visible initials spacing, corrected
  active-score placement, and no leading zero for single-digit levels.
- **Game Over tube placement:** The legacy Level 6 projection exception was
  removed. Game Over states preserve the accepted active-gameplay tube
  presentation.

## Manual acceptance

Neal explicitly accepted the leaderboard functionality, persistence, and visual
presentation; the corrected HUD ("Looks perfect"); and the Level 6 Game Over
projection correction ("The bug has been corrected"). Neal tested Game Over on
Levels 1-16 and repeated-Shape-6 Levels 22, 38, 54, 70, and 86. No further
visual refinement or manual retest is requested. This does not claim that every
production level was individually tested.

## Automated validation

These are completed milestone results and were not rerun as a combined closeout
suite:

- Leaderboard visual/factory-initials focused tests: **110 passed**; fresh
  Release build passed with zero warnings/errors.
- Active-gameplay HUD focused Release tests: **83 passed**; Release build
  passed with zero warnings/errors.
- Level 6 Game Over focused renderer tests: **81 passed**; broader
  presentation/Game Over tests: **458 passed**; fresh non-incremental Release
  build passed with zero warnings/errors.

The closeout performs only documentation and Git-integrity validation.

## Documentation

Updated:

- `TEMPEST-BEHAVIOR-SPEC.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`

The durable records distinguish ROM-backed leaderboard mechanics from the C#
persistence and timeout decisions, record the accepted HUD alignment and
dynamic sourcing, and record the bounded Game Over correction acceptance.

## Git

- Branch: `master`
- Starting HEAD: `f782218a14170f94109bd0953c74c1834263960c`
- Upstream: `origin/master`
- Files committed: pending
- Push result: pending
- Remote verification: pending
- Remaining unrelated worktree changes: preserved; exact final list pending

## Boundaries

No gameplay, actor, firing, level configuration, projection calibration, Test
Player, recording, MAME, or user leaderboard data changes were introduced by
this closeout. Attract mode, score dates, advanced Test Player strategy work,
and further enemy-firing timing investigation remain deferred. The accepted
20 Hz production firing cadence remains unchanged.

TEMPEST-END-LEADERBOARD-HUD-GAMEOVER-FORMAL-CLOSEOUT-REPORT

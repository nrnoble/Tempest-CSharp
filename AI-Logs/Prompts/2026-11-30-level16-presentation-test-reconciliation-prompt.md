# Level 16 Presentation-Test Reconciliation

Date: 2026-11-30

## Task

Reconcile the one failing test that blocked Level 22 final closeout:
`Level16AtariPresentationTests.DepthYGainChangesOnlyLevelSixteenDepthDependentModelYProjection`
in `tests/Tempest.Game.Tests/Level16AtariPresentationTests.cs`.

Determine whether it reveals a real regression in accepted Level 16 production
presentation or an obsolete test assumption under canonical-shape production
ownership. Read completely the Level 22 final closeout report and both named
Level 21 production/final-closeout reports before diagnosing. Establish accepted
Level 16 presentation from durable documentation and current production code,
not from this failing test alone.

## Scope and constraints

- Levels 1–21 remain frozen accepted production; Level 22 remains a manually
  accepted candidate awaiting closeout; Level 23+ is unsupported.
- Do not reopen Level 22, change its production/gameplay/presentation, visually
  retune Level 16, launch the game, stage, commit, or push.
- Shape-specific production geometry, placement, scale, projection, calibration,
  and local presentation offsets belong to canonical shape identity.
- If a genuine production regression is demonstrated, change only its smallest
  generic seam and preserve repeated-shape equivalence.
- If the test oracle is stale, change only the narrowly required test/oracle;
  do not change production to satisfy obsolete behavior.
- Establish the exact test path, displayed level, canonical shape/owner,
  calibration, assertions, historical origin, actual production dispatch, and
  effective output. Do not infer the cause from coordinate magnitude.
- End the diagnosis with exactly one required classification:
  `REAL LEVEL 16 PRODUCTION REGRESSION`, `STALE LEVEL 16 TEST ORACLE`, or
  `TEST/PRODUCTION MISMATCH UNRESOLVED`.

## Validation and acceptance

Run the exact failing test, all `Level16AtariPresentationTests`, actual
production repeated-shape presentation tests, accepted presentation coverage
for Levels 1–21, the focused Level 22 closeout gate, the full solution suite, a
fresh non-incremental Release build, and `git diff --check`. Require zero test
failures and build errors, no changed accepted campaign/profile expectations,
and no Level 22 production changes.

Do not launch the game. Existing Neal manual acceptance remains the fidelity
authority; this task does not close Level 22. If all reconciliation validation
passes, report exactly:
`LEVEL 16 PRESENTATION RECONCILED — LEVEL 22 CLOSEOUT MAY RESUME`

Save a paired report recording authority, test and production paths, historical
origin, classification, correction, changed-file status, validation, and
whether Level 22 closeout may resume.

TEMPEST-END-LEVEL16-PRESENTATION-TEST-RECONCILIATION-COMPLETE

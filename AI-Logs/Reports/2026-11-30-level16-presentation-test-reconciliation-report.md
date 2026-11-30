# Level 16 Presentation-Test Reconciliation — Report

Date: 2026-11-30

Prompt: [2026-11-30-level16-presentation-test-reconciliation-prompt.md](../Prompts/2026-11-30-level16-presentation-test-reconciliation-prompt.md)

## Outcome

The reported failure was not a stable Level 16 production regression and did
not demonstrate an obsolete canonical-shape expectation. Repeated full-suite
execution exposed test interference from process-global mutable projection
state: the Level 16 test and the Level 6/22 repeated-production-output test
failed concurrently, while their focused runs passed. The reported differing
X coordinates cannot be caused by `tubeDepthYGain`, which changes only the
projection's Y component.

The affected actual-production presentation test classes now join the existing
non-parallel `Level 2 tests` collection. That collection already documents
that the shared `Projection` state must not race with projection tests. No
production code or assertions were changed. Five consecutive full-suite runs
and a full Release suite passed after this test-isolation correction.

## Starting state and scope

- Branch `master`, HEAD `fe55b22be5558b7c91785703c8f9e42ca147f955`,
  tracking `origin/master`.
- The worktree already contained uncommitted Level 22 candidate changes and
  unrelated untracked local reference material. Those were preserved.
- No Level 22 production source, gameplay, calibration, canonical geometry, or
  accepted campaign/profile expectation was changed in this reconciliation.
- No game was launched. No files were staged, committed, or pushed.

## Authority

Read completely:

- [Level 22 final closeout report](2026-11-30-level22-final-closeout-report.md)
- [Level 21 production tube regression report](2026-11-29-level21-production-tube-regression-report.md)
- [Level 21 final closeout report](2026-11-29-level21-final-closeout-report.md)

The durable accepted Level 16 record in
[TEMPEST-BEHAVIOR-SPEC.md](../../TEMPEST-BEHAVIOR-SPEC.md) establishes Neal's
manual acceptance of the Level 16 tube presentation and calibration:
Y gain `1.1`, scale `1`, vertical offset `100`, depth-Y gain `1`. Its
implementation entry records that Level 16's ROM camera height equals the
model-frame center and that its depth-Y diagnostic scales projected model-Y
displacement relative to the near rim. This is distinct from camera-origin
drift used by Levels 7–15.

The permanent invariant in
[TEMPEST-DEVELOPMENT-NOTES.md](../../TEMPEST-DEVELOPMENT-NOTES.md) assigns
effective production presentation to canonical shape identity. The Level 21
correction/report confirms projection dispatch and local offsets use canonical
owners and repeated-shape coverage captures production `DrawTube` output.

## Failing-test audit

The test in
[Level16AtariPresentationTests.cs](../../tests/Tempest.Game.Tests/Level16AtariPresentationTests.cs)
creates a Level 16 `TempestGame`, captures a baseline `VectorRenderer.DrawTube`
result using accepted defaults, then captures the same tube with
`tubeDepthYGain: 0`. Its assertions require:

- line 1 near-start position unchanged;
- far-end X unchanged;
- far-end Y changed;
- near-start Y unchanged.

`CaptureTube` is only a line collector; it does not call an adapter-only
projection helper or hard-code a coordinate. It exercises the real renderer
and production dispatch. The expected values are calculated from the baseline
capture, not manually hard-coded output.

Displayed Level 16 maps to ROM shape row 11, whose first displayed owner is
Level 16. The accepted calibration is `(1.1, 1, 100, 1)`. Production resolves
canonical owner 16, uses the generic adapter path (the dedicated Level 5/6
paths do not apply), and calls `AtariPresentationAdapter.Project` with Level 16
metadata, the `(25/14, -1)` model frame, the Level 16 Y gain, and the selected
depth-Y gain.

For the near rail at line index 1, stable production `DrawTube` coordinates
were:

| Case | Near start | Far end |
|---|---|---|
| Accepted depth-Y gain 1 | `(363.63635, 502.5)` | `(395.5793, 412.4608)` |
| Override depth-Y gain 0 | `(363.63635, 502.5)` | `(395.5793, 502.5)` |

After the production portrait playfield camera, these become approximately:

| Case | Near start | Far end |
|---|---|---|
| Accepted depth-Y gain 1 | `(738.90907, 791.24000)` | `(792.57322, 639.97414)` |
| Override depth-Y gain 0 | `(738.90907, 791.24000)` | `(792.57322, 791.24000)` |

This is the accepted near-rim anchor plus far-depth model-Y behavior; the
depth-Y override does not alter X.

## Failure diagnosis and history

The Level 16 assertion originated in commit `0334658` on 2026-11-24, before
the Level 21 canonical-owner dispatch correction. That history alone does not
make it stale: the Level 16 canonical owner is still Level 16, and the test's
near/far Y invariant matches the accepted Level 16 behavior. The test
exercises production dispatch rather than an obsolete helper-only path.

The closeout's reported vectors differed in X as well as Y. A bounded repeat
of the full suite reproduced failures in both this test and
`Level22ProductionTests.LevelSixAndTwentyTwoProduceEquivalentProductionPresentation`.
Their focused runs passed. `VectorRenderer` reads the process-global mutable
`Projection.K` and `Projection.ZOffset`; other tests animate or override these
values. The Level 16, Level 19 repeated-shape, and Level 22 repeated-shape
production test classes were not members of the existing serialized
`"Level 2 tests"` collection. Their concurrent captures therefore compared
outputs produced under different global projection states. This accounts for
the impossible X mismatch without changing or invalidating the accepted
Level 16 model-Y rule.

## Required classification

## `TEST/PRODUCTION MISMATCH UNRESOLVED`

This is the only supplied label that does not falsely classify the issue as
either a production regression or an obsolete displayed-level assumption. The
technical cause was test-only shared-state interference; the test's behavioral
oracle remains valid.

## Correction

Added `[Collection("Level 2 tests")]` to:

- `Level16AtariPresentationTests`
- `Level19ProductionTests` (owns dynamic repeated-shape production comparisons)
- `Level22ProductionTests` (owns Level 6/22 production-output equivalence)

This uses the repository's existing serialization mechanism for shared
projection state. Production changed: **no**. Test files changed: **yes**.
Assertions/oracle changed: **no**. Level 22 production changed: **no**.

## Validation

| Gate | Result |
|---|---|
| Exact failing test | **PASS — 1/1** |
| All `Level16AtariPresentationTests` | **PASS — 17/17** |
| Actual-production repeated-shape tests | **PASS — 8/8** |
| Accepted presentation-named coverage | **PASS — 278/278** |
| Focused Level 22 closeout gate | **PASS — 548/548** |
| Full Debug suite, five bounded repetitions | **PASS — 2,145/2,145 each run** |
| Fresh non-incremental Release solution build | **PASS — 0 warnings, 0 errors** |
| Full Release suite | **PASS — 2,145/2,145** |
| `git diff --check` | **PASS** |

Repeated-shape safeguards pass for the supported actual-production pairs,
including Level 5/21 and Level 6/22. No accepted campaign/profile expectations
changed. No source production files were changed by this task.

## Closeout relationship

Level 22 manual acceptance remains valid. This reconciliation does not close
Level 22. The focused Level 22 gate, repeated-shape safeguards, Debug suite,
Release build, and Release suite all pass after the test-isolation correction.

LEVEL 16 PRESENTATION RECONCILED — LEVEL 22 CLOSEOUT MAY RESUME

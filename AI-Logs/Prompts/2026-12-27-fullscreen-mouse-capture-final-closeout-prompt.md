# Tempest: Final Closeout of F3 Fullscreen and F4 Mouse Capture

## Objective

Consolidate the manually accepted F3 borderless fullscreen and F4
mouse-release/recapture milestone. Both features passed Neal's manual
acceptance. No further implementation or investigation is authorized.

## Accepted behavior

F3 enters borderless fullscreen, uniformly scales the complete portrait
presentation without changing geometry or aspect ratio, and restores the
original windowed size and position. F4 releases and shows the mouse cursor
for use outside Tempest, and focus return restores hidden, confined capture and
normal Blaster control without unintended movement.

The F4 correction must preserve the Raylib cursor-mode fix: capture uses
`DisableCursor()` without a subsequent `HideCursor()`, because the latter
replaces confinement with hidden-only mode.

## Scope and preservation

Review the active implementation and these historical records:

- `2026-12-27-fullscreen-mouse-capture-feasibility-investigation-report.md`
- `2026-12-27-fullscreen-mouse-capture-implementation-report.md`
- `2026-12-27-f4-mouse-recapture-confinement-correction-report.md`

Preserve the original paired prompts and do not modify historical reports.
Use actual current HEAD rather than assuming repository state. Protect all
unrelated tracked and untracked work, especially the separate uncommitted
`tests/Tempest.Game.Tests/AttractModeTests.cs` correction. Do not launch the
interactive game.

## Durable documentation

Update `TEMPEST-DEVELOPMENT-NOTES.md` and `TEMPEST-BEHAVIOR-SPEC.md`, and make
only necessary README consistency corrections. Classify the behavior as
project-selected window/input behavior, describe the implementation details
and focused automated evidence separately, and record Neal's completed manual
acceptance. Do not claim Atari arcade verification.

## Validation and publication

Run only bounded focused F3/F4 regression tests, an appropriate fresh Release
build, and `git diff --check`. Do not repeat the full solution test suite or
historical investigations. Selectively stage only the accepted implementation,
correction, focused tests, necessary README changes, durable documentation,
and these four prompt/report pairs: feasibility, implementation, correction,
and consolidated closeout. Review the staged file list and staged diff.

Create one commit with subject:

`Close out accepted fullscreen and mouse capture controls`

Push to `origin master`. Verify the commit, exact push result, matching
`HEAD`/`origin/master`, 0/0 divergence, clean index, and preservation of the
unrelated tracked and untracked work. Save the paired report at:

`AI-Logs/Reports/2026-12-27-fullscreen-mouse-capture-final-closeout-report.md`

TEMPEST-END-FULLSCREEN-MOUSE-CAPTURE-CLOSEOUT

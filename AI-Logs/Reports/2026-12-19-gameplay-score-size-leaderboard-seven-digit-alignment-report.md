# Gameplay Score Size and Leaderboard Seven-Digit Alignment Report

## Summary

Candidate implementation completed for the two score-presentation defects. Gameplay
score rendering is right-anchored from actual ROM glyph bounds, a bounded
`--ScoreSize` multiplier affects only the active gameplay score, and all leaderboard
rows use one geometry-derived right edge. Underlying scoring, maximum-score rules,
ranking, and persistence were not changed.

Manual acceptance: **PENDING**.

## Starting State and Scope

- Repository: `master...origin/master`.
- The worktree and index already contained substantial unrelated work. Those changes
  were preserved and not staged.
- Authorized scope: focused gameplay-score and leaderboard presentation corrections,
  tests, prompt/report records, focused validation, and Release build.
- No MAME investigation, interactive launch, score-system change, recording change,
  staging, commit, or push was performed.
- The two explicitly named screenshots were not present in the workspace, so visual
  analysis was not available. The correction used the supplied measurements and the
  existing vector geometry.

## Root Cause and Correction

The gameplay score used a six-position fixed field. At the accepted scale, six digits
occupied 204 logical pixels around a 192.5 right anchor, placing the first digit left
of the portrait viewport. The old helper also measured the field rather than the
currently visible score glyphs.

The gameplay score now:

- Formats the presentation-only decimal score without changing score storage.
- Measures actual ROM glyph stroke bounds.
- Places the visible right edge at the existing 192.5 anchor.
- Extends additional digits leftward.
- Applies scale to glyph dimensions and 24-unit digit spacing.
- Supports a seven-digit presentation fixture while preserving score calculations.

The current production default remains multiplier `1`.

## `--ScoreSize`

Added `--ScoreSize <value>` using invariant numeric parsing.

- Default: `1`
- Bounded accepted range: `0.5` through `1.5`
- Accepted examples: `0.9`, `0.8`
- Rejected: missing, duplicate, equals-form, zero, negative, non-numeric, NaN,
  infinity, and out-of-range values.
- Composition: the multiplier applies to the active gameplay score scale only.

## Tested Gameplay Score Scales

- Five digits at `1`: fully visible.
- Six digits at `0.9`: fully visible; left edge approximately `8.9`.
- Seven digits at `0.8`: fully visible; left edge approximately `0.5`.
- At `1`, the six-digit score geometry would still extend left of the viewport;
  therefore the production default was intentionally unchanged for manual review.
- Right-edge assertions passed for `99999`, `100000`, `123269`, `999999`, and
  `9999999` across tested scales.

These are **PROJECT TRANSLATION** geometry choices, not claims of arcade-observed
score sizing.

## Leaderboard Correction

Leaderboard row scores now:

- Use the existing vector font geometry.
- Render from one common right edge.
- Use the shared row renderer for attract display, post-game display, and initials
  entry.
- Preserve rank origin, initials origin, row spacing, colors, highlighting, ranking,
  and persistence.
- Preserve the existing row font size.

The six-digit score start was shifted by two character advances, from 310 to
approximately 336.4 visible-left placement for a six-digit all-wide fixture. The
shared right edge is approximately 413.4 logical pixels.

For a seven-digit score:

- Visible left edge: approximately 323.2.
- Initials right edge for `WWW`: approximately 277.4.
- Visible separation: approximately 45.8.
- Required two-character minimum: 26.4.
- Right edge: approximately 413.4.
- Entire score remains inside the 600-wide portrait logical viewport.

Presentation-only tests cover `99999`, `100000`, `141925`, `999999`, and `9999999`
without raising `LeaderboardEntry.MaximumScore`.

## Files Changed

- `src/Tempest.Game/Program.cs`
- `src/Tempest.Game/Debug/DebugController.cs`
- `src/Tempest.Game/Rendering/AtariHudVector.cs`
- `src/Tempest.Game/Rendering/VectorFont.cs`
- `src/Tempest.Game/Rendering/LeaderboardVectorRenderer.cs`
- `tests/Tempest.Game.Tests/DebugControllerTests.cs`
- `tests/Tempest.Game.Tests/AtariHudVectorTests.cs`
- `tests/Tempest.Game.Tests/LeaderboardRenderingTests.cs`
- `AI-Logs/Prompts/2026-12-19-gameplay-score-size-leaderboard-seven-digit-alignment-prompt.md`
- This report.

## Validation

Focused score, leaderboard, and CLI tests:

- **PASS**: 159 tests, 0 failed.

Requested regression surfaces covering vector font, attract HUD/flow, leaderboard
model/persistence, starting-level completion bonuses, and direct/start-level
startup:

- **PASS**: 248 tests, 0 failed.

Fresh non-incremental Release build:

- **PASS**: 0 warnings, 0 errors.

`git diff --check`:

- **PASS**; only an unrelated existing line-ending warning for
  `Tempest Headless Test Player Design Plan.md` was emitted.

No unrelated full solution test suite or extended gameplay campaign was run.

## Manual Acceptance

Manual acceptance remains **PENDING**. The interactive game was not launched.

Suggested comparison commands:

```text
dotnet run --project src\Tempest.Game -- --ScoreSize 0.9
dotnet run --project src\Tempest.Game -- --ScoreSize 0.8
```

Neal should compare score size, fixed right anchor, six/seven-digit visibility,
leaderboard row alignment, initials separation, and right-edge clipping.

## Git Disposition

- No files staged.
- No commit created.
- No push performed.
- Existing unrelated tracked and untracked work was preserved.

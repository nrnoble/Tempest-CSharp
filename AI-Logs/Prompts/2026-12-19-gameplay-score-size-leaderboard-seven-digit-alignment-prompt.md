# Tempest C#: Correct Gameplay Score Clipping and Leaderboard Alignment

**Task:** Focused rendering corrections and automated validation.

**Objective:** Correct two existing score-presentation defects:

1. Gameplay scores lose leading digits when they become too wide.
2. Leaderboard scores are not consistently right-justified, and the score column needs additional horizontal space for seven-digit scores.

Introduce an adjustable gameplay-score scale and correct leaderboard score-column placement without changing scoring mechanics.

**This prompt replaces the previous, unexecuted score-rendering prompt.**

Do not perform Git closeout.

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete token beginning with `TEMPEST-` appears on a line by itself.

The token must begin with `TEMPEST-END-` and contain only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not appended agent context.

If the check fails, stop before any project or repository action and explain why.

## 1. Accepted baseline

The C# Tempest project includes:

- Production Levels 1–99.
- Accepted arcade-style attract mode.
- Recorded gameplay demonstrations.
- Leaderboard presentation.
- ROM-informed animated TEMPEST title.
- Three-second final white-title hold.
- Red PRESS START overlay.
- Starting-level selection with 28 ROM-defined choices.
- One-time additive starting-level completion bonuses.
- Four-column starting-level selection.
- Temporarily disabled selection countdown.
- Global F9 pause/resume.
- Global F10 screenshot capture.

Neal has manually accepted the recent starting-level refinements and reports no new regressions.

The two score-rendering defects existed before those refinements.

Preserve all accepted behavior.

## 2. Authorized visual references

Neal supplied two screenshots:

- `Leaderboard-TopScoresNotCorrectlyAligned.png`
- `ScoreBeingClippedwhenOver100K.png`

These screenshots are explicitly authorized for inspection.

Use them only to understand the identified rendering defects.

Do not inspect unrelated repository screenshots, video frames, or visual assets.

Do not launch MAME or perform another ROM investigation.

## 3. Defect A: Gameplay score clipping

### Observed problem

When the gameplay score reaches six digits, the leading digit can extend beyond the visible viewport.

Example:

Actual score:

`123269`

Visible score:

`23269`

The leading `1` is clipped.

Neal suspects that the score rendering is too large for the available space.

The correction must provide adjustable score scaling and preserve a fixed right-hand anchor.

## 4. Add --ScoreSize diagnostic option

Introduce the command-line option:

`--ScoreSize`

Required semantics:

Value | Meaning

1 | Current score size

0.9 | 90% of current size

0.8 | 80% of current size

Default:

`--ScoreSize 1`

Use the existing command-line parsing conventions.

Accept fractional values using invariant numeric parsing.

Reject:

- Zero.
- Negative values.
- NaN.
- Infinity.
- Non-numeric input.

Use a reasonable bounded positive range appropriate for this diagnostic.

Do not introduce a new configuration framework.

### Scope

The option must affect only the active gameplay score.

It must not scale:

- Lives.
- Level indicators.
- Player initials.
- High-score display.
- Leaderboard.
- PRESS START.
- Starting-level selection.
- Game Over text.
- Other HUD elements.

Preserve the existing gameplay score color and vector font.

## 5. Right-anchored gameplay score

Neal explicitly requires:

**The rightmost gameplay-score digit must retain its existing screen position when the score scale changes.**

Additional digits must extend leftward.

### Required implementation

1. Identify the intended existing right-hand score anchor.
2. Preserve that anchor.
3. Calculate the actual rendered width of the score.
4. Position the score relative to its right edge.
5. Apply score scaling to glyph dimensions and spacing.
6. Keep the complete score inside the viewport at an appropriate scale.

Use the existing vector font's geometry and spacing conventions.

Do not assume that shrinking the text alone fixes incorrect alignment.

Correct the anchoring behavior first.

Do not reposition the entire HUD.

Do not modify the global portrait viewport.

## 6. Seven-digit gameplay-score rendering

The rendering should accommodate up to seven decimal digits.

Representative values:

- `99999`
- `100000`
- `123269`
- `999999`
- `9999999`

### Requirements

- All digits remain visible at an appropriate score scale.
- The rightmost digit stays anchored.
- Additional digits extend leftward.
- The score remains readable.
- No unintended clipping occurs.
- The score does not overlap unrelated HUD elements at the intended accepted scale.

### Important restriction

**Do not change the underlying score system.**

Do not modify:

- Maximum score.
- Score storage.
- Score calculations.
- Starting-level bonuses.
- Leaderboard persistence.
- Extra-life behavior.

Seven-digit rendering support is preparation for possible future score-system expansion.

It is not authorization to implement that expansion.

### Manual calibration

Keep the production default at `1`.

Neal will manually compare scales such as `0.9` and `0.8`.

Report which tested scales accommodate six-digit and seven-digit scores.

Do not automatically promote a new default.

Do not introduce automatic score scaling unless required by existing rendering architecture.

## 7. Defect B: Leaderboard score alignment

### Observed problem

Leaderboard scores with different digit lengths do not share a consistent right edge.

Six-digit scores appear misaligned relative to shorter scores.

The existing score column also needs more horizontal room to accommodate seven-digit scores.

### Required correction

**Right-justify all leaderboard scores against one common right-hand anchor.**

Every row must use the same right edge regardless of score length.

Do not center-justify scores.

Do not use different hardcoded horizontal offsets for different digit counts.

Calculate the rendered width using the existing vector font geometry.

## 8. Move leaderboard score column rightward

Neal explicitly requests that the third leaderboard column, containing scores, be shifted approximately **two digit-widths to the right**.

This provides additional space for seven-digit scores.

### Required appearance

Correct:

`NRN  9999999`

Incorrect:

`NRN9999999`

Incorrect:

`RN9999999`

Incorrect:

`NR9999999`

Incorrect:

`NRN999999`

### Positioning requirements

1. Preserve the rank column.
2. Preserve the three-character initials column.
3. Move the score column approximately two existing digit-widths to the right.
4. Right-justify all scores against the new common right edge.
5. Preserve at least two character-widths of visible separation between the initials and a seven-digit score.
6. Keep the entire seven-digit score inside the viewport.
7. Ensure the first digit does not overlap or obscure the initials.
8. Ensure the final digit is not clipped at the right edge.

### Critical layout constraint

The requested two-digit shift is an initial positioning target.

It must not cause the score to extend beyond the right viewport boundary.

Calculate actual vector-text bounds before settling the new anchor.

The final placement must satisfy both:

**Left boundary:** Adequate separation from initials.

**Right boundary:** Complete score remains inside the viewport.

Do not solve right-edge clipping by allowing the score to overlap initials.

Do not solve initials overlap by pushing score digits outside the viewport.

If the existing leaderboard geometry cannot satisfy both constraints at its current font size, determine the smallest leaderboard-score-only presentation adjustment needed.

Preserve the existing font size if the required spacing can be achieved through column repositioning alone.

Do not modify the rank or initials layout.

Do not redesign the entire leaderboard.

## 9. Shared leaderboard rendering

Apply the correction to:

- Attract-mode leaderboard.
- Post-game leaderboard.
- Leaderboard presentation during initials entry, where applicable.

Use the existing shared leaderboard renderer.

Preserve:

- Existing vector font.
- Existing colors.
- Row spacing.
- Rank positions.
- Initials positions.
- Highlighting behavior.
- Leaderboard ranking.
- Leaderboard persistence.

Do not create separate score-alignment implementations for different leaderboard phases.

## 10. Seven-digit leaderboard rendering

Ensure the score-column rendering calculation supports seven digits.

Test:

- `99999`
- `100000`
- `141925`
- `999999`
- `9999999`

For seven-digit scores:

- All seven digits must be visible.
- The rightmost digit must align with shorter scores.
- The first digit must not overlap initials.
- The score must remain inside the viewport.

If the existing leaderboard model cannot represent seven-digit values, use a presentation-only test fixture.

Do not change score storage or persistence to accommodate the fixture.

## 11. Preserve accepted systems

Do not modify:

- Starting-level selection.
- Starting-level completion bonuses.
- ScoreSystem calculations.
- Score limits.
- Extra-life behavior.
- Gameplay simulation.
- Enemy behavior.
- Production enemy-firing cadence.
- Level configurations.
- Recorded gameplay files.
- Attract-mode sequencing.
- Title animation.
- Final white-title hold.
- PRESS START overlay.
- Global F9/F10.
- Game Over lifecycle.
- Leaderboard ranking.
- Leaderboard persistence.

The arcade's general score-based extra-life system remains deferred to a future milestone.

Do not implement it here.

## 12. Focused automated validation

Add or adjust tests for both corrections.

### Gameplay score

Verify:

1. Default scale is `1`.
2. `--ScoreSize 0.9` is accepted.
3. `--ScoreSize 0.8` is accepted.
4. Invalid scale values are rejected.
5. Only gameplay score rendering is scaled.
6. Rightmost digit remains anchored.
7. Five-digit scores remain correctly positioned.
8. Six-digit scores remain fully visible at a suitable scale.
9. Seven-digit scores remain fully visible at a suitable scale.
10. No unintended clipping or overlap occurs.

### Leaderboard

Verify:

1. Scores are right-justified.
2. All rows share the same rightmost coordinate.
3. Five-digit scores remain correctly positioned.
4. Six-digit scores remain correctly positioned.
5. Seven-digit scores remain fully visible.
6. The score column is positioned farther right.
7. At least two character-widths separate initials from a seven-digit score.
8. Initials remain completely visible.
9. The rightmost digit remains inside the viewport.
10. Rank and initials positions remain unchanged.
11. Row spacing and colors remain unchanged.
12. Attract and post-game presentations share the corrected alignment.

### Regression protection

Run relevant tests covering:

- Gameplay HUD vector rendering.
- Command-line parsing.
- Leaderboard vector rendering.
- Attract leaderboard.
- Game Over leaderboard.
- Starting-level completion-bonus scoring.
- Direct-level startup.

Run a fresh Release build.

Run `git diff --check`.

Use explicit timeouts.

Do not run unrelated full solution suites or extended gameplay campaigns.

Do not launch the interactive game for manual acceptance.

## 13. Scope restrictions

Do not:

- Change score calculations.
- Change maximum score.
- Modify leaderboard persistence.
- Modify leaderboard ranking.
- Introduce score-based extra lives.
- Change gameplay mechanics.
- Change global display dimensions.
- Modify MAME MCP.
- Perform another ROM investigation.
- Stage, commit, or push.

Preserve all pre-existing worktree and index changes.

## 14. Documentation and reporting

Save the substantive prompt under:

`AI-Logs/Prompts`

Create one corresponding concise implementation report under:

`AI-Logs/Reports`

Use descriptive date-prefixed filenames.

Do not modify historical reports.

The report should include:

- Files changed.
- Root cause of gameplay score clipping.
- Score anchor correction.
- `--ScoreSize` implementation.
- Tested gameplay score scales.
- Seven-digit gameplay-score rendering.
- Leaderboard right-alignment correction.
- New leaderboard score-column position.
- Seven-digit leaderboard spacing and clipping validation.
- Focused test results.
- Release build result.
- Any unresolved limitations.

Mark manual acceptance as **PENDING**.

Provide example launch commands:

`dotnet run --project src\Tempest.Game -- --ScoreSize 0.9`

`dotnet run --project src\Tempest.Game -- --ScoreSize 0.8`

Neal will manually compare score size, positioning, and leaderboard alignment.

Do not choose a new production default without Neal's acceptance.

## 15. Completion criteria

The candidate is ready for manual acceptance when:

1. Gameplay score rendering is right-anchored.
2. `--ScoreSize` adjusts only gameplay score size.
3. Six-digit scores remain fully visible at an appropriate scale.
4. Seven-digit gameplay scores can be rendered without clipping at an appropriate scale.
5. Leaderboard scores are right-justified.
6. The leaderboard score column has been shifted rightward.
7. Seven-digit leaderboard scores remain fully visible.
8. At least two character-widths separate initials and a seven-digit score.
9. No leaderboard initials or score digits are clipped.
10. Attract and post-game leaderboards use the corrected layout.
11. Existing score calculations and persistence remain unchanged.
12. Accepted gameplay and attract behavior remain unchanged.
13. Relevant automated validation passes.

If implementation or validation is blocked, preserve the worktree and report the limitation.

Do not initiate another correction cycle automatically.

Stop after implementation, focused validation, and reporting.

TEMPEST-END-GAMEPLAY-SCORE-SIZE-LEADERBOARD-SEVEN-DIGIT-ALIGNMENT
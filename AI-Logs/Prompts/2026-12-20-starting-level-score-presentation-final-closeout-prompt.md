# Tempest C#: Starting-Level Selection and Score Presentation Final Closeout

## Task

Perform streamlined final validation, durable documentation, selective Git
commit, and push for the manually accepted starting-level selection, global
F9/F10, score-presentation, and StartingScore diagnostic milestones.

## Authorized final adjustment

Preserve the accepted functionality and both command-line diagnostics. Promote
the accepted production `ScoreSize` default from `1.0` to `0.75` through the
existing configuration mechanism. Do not alter HUD anchoring, vector geometry,
score arithmetic, leaderboard limits, or deferred extra-life behavior.

## Acceptance and preservation

Manual acceptance is complete. Preserve all 28 ROM-defined starting levels and
exact bonuses, four visible columns, clamped spinner navigation, Fire
confirmation, selected-level startup, one-time additive completion bonuses,
the disabled hidden countdown with retained reactivation implementation, global
F9/F10 behavior, right-anchored gameplay score, right-justified leaderboard,
six-digit display, `--ScoreSize`, `--StartingScore`, normal scores above
999999, and leaderboard rejection above 999999.

Do not request or perform interactive gameplay testing.

## Validation

Run bounded focused tests for the default change and relevant neighboring
regressions, then a fresh Release build and `git diff --check`. Do not run the
full suite unless a material failure requires it. Preserve unrelated known
failures and worktree changes.

## Documentation and continuity

Update `TEMPEST-DEVELOPMENT-NOTES.md` and `TEMPEST-BEHAVIOR-SPEC.md` with concise
accepted behavior and evidence classification. Review the existing
2026-12-19 starting-level, F9/F10, score-rendering, and StartingScore reports.
Create one concise closeout report with validation and Git results.

## Git closeout

Inspect and preserve the materially dirty starting worktree. Selectively stage
only the authorized starting-level, F9/F10, score-rendering, ScoreSize,
StartingScore, focused tests, durable documentation, and relevant prompt/report
records. Exclude enemy-firing, Test Player, MAME MCP, timing experiments,
recordings, temporary files, and unrelated changes. Mixed files require
selective staging. Commit with `Complete starting-level selection and score
presentation`, push to the configured upstream, and verify HEAD/upstream and
final index/worktree state.

If authorized and unrelated changes cannot be separated safely, stop and
report the conflict. Do not discard unrelated work.

TEMPEST-END-STARTING-LEVEL-SCORE-PRESENTATION-FINAL-CLOSEOUT

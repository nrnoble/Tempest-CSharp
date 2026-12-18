# Tempest C#: Implement Arcade Leaderboard

**Task type:** Bounded implementation and automated validation

**Milestone:** Arcade leaderboard

**Objective:** Implement the complete functional arcade-style leaderboard
established by
`AI-Logs/Reports/2026-12-18-arcade-leaderboard-investigation-report.md`.

## Scope

Implement:

- eight-entry descending leaderboard and stable equal-score insertion;
- three-character spinner/fire initials entry;
- 3,072-update timeout with qualifying-score and confirmed-initials
  preservation;
- versioned local JSON persistence through `ApplicationPaths`;
- atomic saves and safe malformed-file fallback without startup overwrite;
- an independent vector leaderboard screen based on
  `TEMP\Screenshots\Leaderboard.png`;
- post-Game-Over integration after the accepted text and celebration;
- persisted top score and initials in the existing HUD;
- focused ranking, initials, persistence, integration, and rendering tests.

Persist all eight entries across launches. Keep Test Player, playback,
recording, and development diagnostics from unintentionally writing Neal's
real leaderboard. Preserve the existing Game Over celebration exactly.
Do not modify gameplay, levels, enemies, firing, recordings, MAME integration,
Test Player strategy, or attract mode.

## Visual boundary

Use only the explicitly authorized
`TEMP\Screenshots\Leaderboard.png` reference. Reuse vector rendering and font
infrastructure. Make one good implementation attempt rather than pixel-perfect
calibration. Neal's manual comparison is final and remains pending.

## Validation

Run focused leaderboard and neighboring accepted contracts, relevant
regressions, the full solution suite, a fresh non-incremental Release build,
and `git diff --check`. Report failures truthfully and stop rather than
correcting unrelated behavior.

## Constraints and closeout

- Levels 1-99 are accepted and frozen; Level 99 is terminal.
- No commit, push, or staging.
- Preserve all pre-existing worktree changes.
- Save this prompt and a corresponding implementation report.
- Do not modify durable accepted-behavior documentation before manual
  acceptance.
- Do not launch the interactive game for Neal.

Manual acceptance: PENDING. Provide the exact launch command and expected
qualifying/nonqualifying behavior in the report.

TEMPEST-END-ARCADE-LEADERBOARD-IMPLEMENTATION

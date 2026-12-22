# Visible Adaptive Test Player: Levels 17-32

## Objective

Extend the accepted visible adaptive Test Player from Levels 1-16 through
Level 32 without changing ordinary production gameplay or the accepted
Levels 1-16 strategy.

Add narrowly scoped tactical handling for:

1. Fuseballs occupying the rim.
2. Ascending versus retreating Spikers.
3. Projectile-aware Spiker attacks.
4. Pulsar destructive-pulse timing.
5. Pulsar movement and predictive interception.
6. Safe movement, firing, and escape around Pulsars.

Preserve `--visible-test-player`, `--level N`, `--speed X`, and
`--test-player-seed N`; visible play must start with 20 lives, normal damage,
and no invincibility, progress naturally, stop after Level 32, and never
initialize Level 33. Preserve normal human campaign progression.

## Scope and safety

- Extend the existing full-route planner; do not redesign accepted targeting,
  one-lane-per-tick movement, Flipper interception, Tanker targeting,
  Fuseball targeting, rim defense, or emergency-only Super Zapper policy.
- Treat a rim Fuseball as a temporary movement barrier under production
  collision rules and evaluate complete routes.
- Offensively target only Spikers in `Building`; abandon pursuit when they
  retreat and keep the existing projectile/possible-fire shot allowance.
- Use current production Pulsar state, global pulse phase, movement, collision,
  and lane eligibility. Do not alter production pulse timing or damage.
- A Pulsar maneuver must account for attack completion and safe exit before a
  destructive interval. Use existing movement only and stop prediction at an
  unknown future random state decision.
- Preserve unrelated tracked/untracked work. Do not launch the interactive
  game, create a worktree, reset/stash/clean, or stage/commit/push.

## Validation

Add focused tests for Fuseball barriers, Spiker ascent/retreat and shot
budget, Pulsar timing, route rejection, safe attack/retreat, predictive lane
changes, obstruction planning, simultaneous movement/fire, no unnecessary
Super Zapper, direct levels, seed/speed, and the Level 32 boundary.

Run scoped accepted-contract regressions, bounded deterministic samples for a
lower-level baseline, Level 17, a middle Levels 17-32 level, and direct Level
32, then run a fresh non-incremental Release build and `git diff --check`.
Automated validation is not manual fidelity acceptance.

## Reporting and manual acceptance

Create matching date-prefixed prompt/report files under `AI-Logs/Prompts` and
`AI-Logs/Reports`. Record changed files, behavior, tests, bounded gameplay
results, Release build, limitations, and final Git disposition.

Mark the candidate:

**MANUAL ACCEPTANCE: PENDING for Levels 17-32.**

The previously accepted Levels 1-16 strategy remains accepted. Provide
verified PowerShell launch commands for Levels 17, 24, and 32, but do not run
the interactive game.

TEMPEST-END-TEST-PLAYER-LEVELS-17-32

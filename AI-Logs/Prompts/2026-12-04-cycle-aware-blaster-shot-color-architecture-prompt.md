# Cycle-Aware Blaster-Shot Color Architecture

## Objective

In the current Level 33 candidate worktree, separate shared player-shot vector
geometry from presentation-cycle color ownership. Preserve the current colors
exactly: index 8 `(255, 176, 0, 255)` and index 1 `(255, 64, 0, 255)` for
Cycles 0 (Levels 1-16), 1 (17-32), and 2 (33-48). These equal values are a
temporary PROJECT DECISION, not arcade-verified cycle colors.

## Scope and constraints

- Work only in `C:\Users\nrnob\source\repos\Tempest-Level33`; preserve all
  existing candidate changes and do not copy files into the original worktree.
- Keep geometry shared, avoid displayed-level-specific color branches, and
  route rendered group colors through the cycle-aware presentation seam.
- Do not change Level 33's terminal boundary or add Levels 34-48 support.
- Do not investigate ROM palette bytes, launch MAME, inspect images/video, or
  launch the interactive game.
- Do not change shot geometry, timing, capacity, collisions, scoring, Blaster
  behavior, enemy shot colors, or any visible player-shot output for Levels
  1-33.
- Preserve Neal's existing Level 33 gameplay acceptance; no new manual gameplay
  acceptance is required if automated tests prove exact color equality.
- Record the project decision and deferred per-cycle arcade-color research in
  the durable behavior documentation.
- Nothing may be staged, committed, or pushed.

## Required validation

Run focused player-shot rendering and cycle palette tests; verify Levels 1, 16,
17, 32, and 33; run the applicable presentation regressions and full solution
suite with a bounded hang timeout; perform a fresh non-incremental Release
build and `git diff --check`. Do not regenerate recordings/profiles.

Write a paired report at
`AI-Logs/Reports/2026-12-04-cycle-aware-blaster-shot-color-architecture-report.md`,
including changed files, geometry/output preservation, exact cycle values,
validation results, unresolved arcade-color research, final worktree and
staging state, and Level 33 closeout readiness. End with exactly one task
completion outcome.

TEMPEST-END-CYCLE-AWARE-BLASTER-SHOT-COLOR-ARCHITECTURE-20261204

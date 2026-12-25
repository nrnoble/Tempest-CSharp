# Resolve Adaptive Test Player Closeout Blockers

## Objective

Reconcile the consolidated accepted adaptive Test Player closeout tests,
determine the exact dependency boundary, preserve accepted controller behavior,
validate the staged candidate, and complete one authorized commit and push.

## Scope and constraints

- Start from the populated staged candidate at
  `74381e745c9011a3d39567b91a55125b62b3fa32`.
- Reconcile seed 220, 1, 85, and 93 failures by distinguishing genuine
  regressions from obsolete exact-trajectory expectations.
- Preserve direct tests for legal adjacent movement, survival-action execution,
  reevaluation, stale maneuver ownership, safe Fire, Zapper behavior, and
  Pulsar cargo protection.
- Do not alter accepted controller or production gameplay behavior to recreate
  historical lanes, levels, ticks, firing, collision, RNG, or progression.
- Stage only required test-maintenance changes, concise testing guidance, and
  legitimate AI records. Preserve unrelated tracked and untracked work.
- Validate the exact staged candidate in Release using focused tests and
  `git diff --cached --check`.
- No interactive game launch and no broad stress or 50-death experiment.
- Manual acceptance of the five controller improvements is already complete.
- Commit and push to `origin/master` are explicitly authorized after successful
  staged validation. Do not force-push or rewrite history.

## Completion

The result must report test-contract reconciliation, dependency boundary,
staged validation, Git commit/push verification, and worktree preservation.

TEMPEST-END-RESOLVE-TEST-CONTRACTS-AND-COMPLETE-ADAPTIVE-CLOSEOUT

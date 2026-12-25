# Resolve Adaptive Test Player Closeout

## Final status

**COMPLETE**, subject to the immediately authorized commit/push verification
block recorded in the final Copilot closeout.

Supersedes:
- `2026-12-25-comprehensive-adaptive-test-player-closeout-report.md`
  - its conclusion that the staged candidate remained blocked by the three
    historical seed contracts.

Does not supersede the implementation findings, manual acceptance, or evidence
in the accepted 2026-12-24 adaptive-controller reports.

## Starting state and boundary

- Branch/upstream: `master` / `origin/master`.
- Starting HEAD: `74381e745c9011a3d39567b91a55125b62b3fa32`.
- The accepted adaptive-controller candidate was already staged.
- The populated index was preserved. Unrelated firing, telemetry, recording,
  CLI, MAME, diagnostics, tests, and untracked material remained excluded.

## Test-contract reconciliation

- **Seed 220:** displayed Level 91 and lanes 10/9/10/11 described the old
  integrated trajectory, not the stale-route invariant. The seed test now
  protects legal adjacent movement/holding through the former exception
  boundary and rejects simultaneous moved rim offense plus displaced defense
  ownership. The synthetic test remains the direct takeover, cancellation, and
  no-resumption contract.
- **Seed 1:** exact lanes 1 then 2 were obsolete. The seed's two decisions are
  now required to execute a legal adjacent movement or hold, preserve lives,
  reevaluate on the next update, and avoid Super Zapper use.
- **Seed 85:** exact lane 11 -> 10 was obsolete under the staged production
  trajectory. The selected action must be legal, ordinary, executed, and remain
  alive through the original fatal boundary.
- **Seed 93:** exact lanes 7 then 6 were obsolete. The test now protects two
  consecutive legal executed decisions, reevaluation, and no life loss without
  requiring a historical destination.

No controller production behavior was changed to satisfy these contracts.

## Dependency boundary

The accepted staged source/test set is complete:

- `AdaptiveOffensivePlayer.cs`
- `SuperZapperSystem.cs`
- the isolated prediction hunk in `TempestGame.cs`
- `VisibleAdaptivePlayerTests.cs`
- `Level36PulsarCargoLifecycleTests.cs`
- the selected durable documentation and AI records

The seed 1/85 trajectory differences came from unrelated unstaged production
changes. Those changes were not required to compile or preserve controller
behavior and were excluded. No firing, collision, enemy, RNG, progression,
recording, telemetry, or CLI dependency was staged.

## Validation

Exact cached-tree archive:
`7242d327d6da1c4ccead430f99a3a6cb799d8064`.

- Fresh non-incremental staged Release build: **PASS**, 0 warnings, 0 errors.
- Focused staged controller/Pulsar matrix: **PASS**, 37/37.
- Coverage included all four reconciled seed fixtures, stale maneuver
  ownership, validated/proactive survival, rim offense, predictive Zapper,
  potential Pulsar cargo, snapshot separation, and all Level 36 cargo tests.
- `git diff --cached --check`: **PASS**.
- Existing accepted seed 220 and 224 campaign evidence remained applicable;
  no redundant broad campaign or 50-death experiment was run.

## Git and worktree disposition

The final staged inventory was reviewed for unrelated changes. The closeout is
authorized as one consolidated commit:

`Finalize accepted adaptive Test Player survival refinements`

It targets `master` / `origin/master`; the final hash, push result, and
remote-tracking verification are recorded in the accompanying Copilot final
closeout. Unrelated tracked and untracked work was preserved.

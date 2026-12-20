# Starting-Level Selection and Score Presentation Final Closeout

## Executive summary

**AUTOMATED CLOSEOUT PASS; Git closeout pending.** Neal completed manual
acceptance for the starting-level selection, global F9/F10, gameplay-score
presentation, leaderboard alignment, and `--StartingScore` milestones. The final
authorized code adjustment promotes the production gameplay score multiplier
from `1.0` to `0.75`.

## Starting state and authority

- Branch/upstream: `master` tracking `origin/master`.
- Starting HEAD: `3f2ba8f2121339bc0fd12c3ddf0f234a35e8e4e0`.
- The repository began materially dirty with overlapping tracked and untracked
  enemy-firing, Test Player, MAME MCP, timing, and continuity work.
- Manual acceptance was complete in the supplied task; no interactive game was
  launched.
- Existing 2026-12-19 implementation reports were reviewed, including the
  StartingScore report.

## Final adjustment

- Changed `ScoreSizeOptions.DefaultMultiplier` to `0.75`.
- Applied the resolved default/override to the production HUD calibration path.
- Updated CLI help and the focused default assertion.
- Preserved explicit multipliers from `0.5` through `1.5`.

## Accepted functionality preserved

- Exact 28-choice ROM-defined starting-level catalog and exact bonuses.
- Four fully visible selection columns, spinner scrolling, Fire startup, and
  one-time additive completion bonus.
- Disabled/hidden production countdown with retained implementation.
- Existing direct-level startup.
- Global F9 pause/resume and F10 capture across application presentations.
- Stable right edge for active gameplay score and right-justified leaderboard.
- `--ScoreSize` and `--StartingScore` diagnostics.
- Unclamped normal gameplay scores above 999999 and the existing 999999
  leaderboard limit.

## Durable documentation

Updated:

- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-BEHAVIOR-SPEC.md`

The durable records distinguish ROM-backed catalog data, project decisions and
translations, diagnostic-only behavior, Neal's completed manual acceptance,
and the deferred score-threshold extra-life milestone.

## Validation

Focused closeout regressions:

```text
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Release --no-restore --filter "FullyQualifiedName~DebugControllerTests|FullyQualifiedName~AtariHudVectorTests|FullyQualifiedName~LeaderboardRenderingTests|FullyQualifiedName~StartingScoreDiagnosticTests|FullyQualifiedName~StartingLevelSelectionTests|FullyQualifiedName~AttractModeTests|FullyQualifiedName~InputSystemTests|FullyQualifiedName~DirectLevelStartupTests" --blame-hang-timeout 2m --verbosity minimal
```

Result: **PASS** - 391 passed, 0 failed.

Fresh Release build:

```text
dotnet build TempestCSharp.slnx --configuration Release --no-restore --no-incremental --verbosity minimal
```

Result: **PASS** - 0 warnings, 0 errors.

`git diff --check`: **PASS**. The only output was the unrelated pre-existing
line-ending warning for `Tempest Headless Test Player Design Plan.md`.

## Git disposition

Selective staging and staged-diff verification are pending at report creation.
The closeout will exclude pre-existing enemy-firing, Test Player, MAME MCP,
timing-experiment, recording, temporary, and other unrelated changes. Commit,
push, and synchronization results will be recorded in the continuation update.

## Remaining work

- Selectively stage and review the authorized milestone.
- Commit and push the accepted closeout.
- Record the exact commit/push verification and remaining unrelated worktree
  state.

# Starting-Level Selection and Score Presentation Final Closeout

## Executive summary

**COMPLETE.** Neal completed manual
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

Selective staging and staged-diff review included only the authorized
starting-level, global F9/F10, score-rendering, leaderboard, ScoreSize,
StartingScore, focused-test, durable-document, and relevant AI-Log work.

Milestone commit:

```text
e15ec851e4781b8358190736a11fc005f22e0f74
Complete starting-level selection and score presentation
```

Push command:

```text
git push origin master
```

Result:

```text
To https://github.com/nrnoble/Tempest-CSharp.git
   3f2ba8f..e15ec85  master -> master
```

Post-push verification fetched `origin` and confirmed:

- branch `master`, upstream `origin/master`;
- local HEAD and remote-tracking `e15ec851e4781b8358190736a11fc005f22e0f74`;
- `git rev-list --left-right --count HEAD...origin/master`: `0 0`;
- clean index with no staged paths;
- 17 intentionally retained tracked worktree modifications;
- 126 intentionally retained untracked files.

The remaining tracked changes are the pre-existing enemy-firing, Test Player,
MAME MCP, timing/recording, mixed continuity, and unrelated documents observed
before this closeout. No such change was staged with the milestone commit.

## Remaining work

- No automated validation or Git closeout work remains.
- Manual acceptance is complete; do not launch the interactive game for
  additional closeout testing.

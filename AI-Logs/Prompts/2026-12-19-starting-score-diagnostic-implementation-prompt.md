# Tempest C#: Add --StartingScore Diagnostic Option

## Task

Implement a small, focused diagnostic command-line option that initializes a normal diagnostic gameplay session with a specified score. The goal is to let Neal observe existing scoring and HUD behavior when ordinary gameplay crosses 1,000,000.

Do not change the score system's arithmetic, limits, rollover behavior, rendering rules, or leaderboard behavior. Do not perform Git closeout.

## Scope and baseline

- Production Levels 1-99 are the accepted gameplay range.
- Preserve the current `--ScoreSize 0.75` diagnostic and its existing default behavior.
- The current score behavior at 1,000,000 has not been manually established.
- Expose that behavior without changing it.
- Preserve all pre-existing worktree and index changes.
- Do not stage, commit, or push.

## Command-line option

Add:

```text
--StartingScore 999100
```

Accepted integer values are 0 through 999999 inclusive. Reject negative values, values above 999999, fractions, non-numeric values, missing values, inline values, and duplicate occurrences. Do not silently clamp invalid values.

When supplied, use the existing direct diagnostic gameplay path, construct a normal gameplay session, initialize the player score exactly once, and continue ordinary scoring through the existing `ScoreSystem`.

`--StartingScore` must bypass attract mode and starting-level selection navigation. If no explicit `--level` is supplied, retain the existing default gameplay level for this diagnostic path. Do not invent another level-selection policy.

The option must remain compatible with existing direct diagnostic arguments, including:

```text
--level 9 --StartingScore 999100
--level 9 --StartingScore 999100 --speed 1
--level 9 --StartingScore 999100 --invincibility
--level 9 --StartingScore 999100 --ScoreSize 0.75
--level 9 --StartingScore 999100 --speed 1 --invincibility --ScoreSize 0.75
```

Preserve lives, direct-level selection, speed, invincibility, presentation diagnostics, and other compatible diagnostic settings. The option must have no effect on ordinary startup when omitted.

## Initialization semantics

Use the smallest maintainable supported score-initialization mechanism. Do not simulate initialization with artificial enemy kills.

Initialization must not:

- trigger enemy destruction;
- generate score audio;
- award extra lives;
- trigger starting-level completion bonuses;
- modify enemy behavior or progression;
- generate gameplay telemetry representing earned points.

Initialization is a starting condition only. Subsequent normal scoring must remain unchanged.

## Protected behavior

Do not implement or correct rollover. Do not introduce modulo arithmetic, new clamping, seven-digit score storage, score resets, new limits, or score-based extra lives.

Keep the following concepts distinct:

1. the numeric `ScoreSystem` value;
2. gameplay HUD score text;
3. leaderboard score conversion or validation.

Preserve leaderboard ranking, persistence, validation, presentation, qualification, and initials entry. Preserve invincible sessions continuing without Game Over or leaderboard flow.

Do not modify:

- score addition or reset behavior;
- score rollover or maximum behavior;
- HUD rendering or score size behavior;
- leaderboard behavior;
- starting-level selection;
- starting-level completion bonuses;
- attract demonstrations;
- recordings;
- enemy behavior;
- firing cadence;
- level configuration;
- Game Over presentation;
- global F9/F10;
- MAME MCP.

## Required code-inspection findings

Inspect and report, without changing:

- whether `ScoreSystem` applies a numeric limit or wrap;
- whether HUD gameplay formatting applies a separate display limit;
- whether leaderboard validation applies a separate limit.

Classify these as code-inspection findings, not runtime observations. If existing code prevents reaching 1,000,000 internally, report it rather than altering the score system.

## Focused validation

Add focused tests for:

- parsing 0, 999100, and 999999;
- negative, above-maximum, missing, non-numeric, fractional, duplicate, and inline values;
- direct diagnostic startup and default Level 1 behavior when no level is explicit;
- explicit `--level`, `--speed`, invincibility, `--ScoreSize`, and lives compatibility;
- no startup effect when omitted;
- exact-once initialization;
- no score-related audio or extra-life side effects;
- ordinary scoring after initialization;
- unchanged numeric arithmetic, HUD formatting, and leaderboard validation.

Run focused regressions for command-line parsing, direct-level startup, score/HUD behavior, starting-level completion bonuses, invincibility, attract startup, and leaderboard compatibility. Use explicit timeouts. Do not run unrelated full solution suites or extended campaigns.

Run a fresh non-incremental Release build and `git diff --check`. Do not launch the interactive game.

## Documentation and reporting

Save this substantive prompt in:

```text
AI-Logs/Prompts/2026-12-19-starting-score-diagnostic-implementation-prompt.md
```

Create the paired implementation report:

```text
AI-Logs/Reports/2026-12-19-starting-score-diagnostic-implementation-report.md
```

The report must list changed files, CLI and initialization mechanisms, compatibility, focused validation, Release build, code-inspection findings, unresolved limitations, and manual acceptance status.

Manual acceptance: **PENDING**.

Recommended manual command:

```text
dotnet run --project src\Tempest.Game -- --level 9 --StartingScore 999100 --ScoreSize 0.75
```

Do not claim that the score wraps until runtime behavior is established.

Stop after candidate implementation, focused validation, and reporting. If blocked, preserve the worktree and report the exact limitation.

TEMPEST-END-STARTING-SCORE-DIAGNOSTIC-IMPLEMENTATION

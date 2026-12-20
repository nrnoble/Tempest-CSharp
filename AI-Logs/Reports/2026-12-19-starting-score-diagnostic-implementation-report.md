# Starting Score Diagnostic Implementation Report

## Executive summary

Candidate implementation is complete for the `--StartingScore` diagnostic option. It accepts 0 through 999999, bypasses attract/start-selection navigation, initializes a normal direct gameplay session exactly once, and leaves ordinary score addition, HUD rendering, and leaderboard validation unchanged.

Manual acceptance: **PENDING**.

## Starting state and authority

- Branch: `master`
- Upstream: `origin/master`
- Starting HEAD: `3f2ba8f2121339bc0fd12c3ddf0f234a35e8e4e0`
- The task has one valid standalone completion token: `TEMPEST-END-STARTING-SCORE-DIAGNOSTIC-IMPLEMENTATION`.
- Scope: candidate implementation; Levels 1-99 remain frozen.
- The repository already contained substantial tracked and untracked work. It was preserved, and no unrelated files were reverted, staged, committed, or pushed.

## Files changed

Production:

- `src/Tempest.Game/Debug/DebugController.cs`
  - Added `TryParseStartingScore`.
  - Added `--StartingScore` to immediate-execution startup classification.
- `src/Tempest.Game/Program.cs`
  - Added help text and parser invocation.
  - Passed the parsed value into normal direct game construction.
- `src/Tempest.Game/Systems/ScoreSystem.cs`
  - Added construction-time diagnostic initialization limited to 0-999999.
  - Kept `Add`, `Reset`, and level-bonus arithmetic unchanged.
- `src/Tempest.Game/TempestGame.cs`
  - Added an optional `startingScore` constructor parameter.
  - Constructs `ScoreSystem` once with that initial value.

Tests:

- `tests/Tempest.Game.Tests/StartingScoreDiagnosticTests.cs`
  - Added focused parsing, startup, compatibility, side-effect, arithmetic, HUD, and leaderboard tests.

Continuity records:

- `AI-Logs/Prompts/2026-12-19-starting-score-diagnostic-implementation-prompt.md`
- `AI-Logs/Reports/2026-12-19-starting-score-diagnostic-implementation-report.md`

## Command-line implementation

`--StartingScore`:

- accepts integer values from 0 through 999999;
- rejects negative and above-maximum values;
- rejects non-integer/non-numeric values;
- rejects missing values;
- rejects inline `=` values;
- rejects duplicates;
- participates in immediate diagnostic startup, so the run bypasses attract and starting-level selection.

With no explicit level, the existing direct diagnostic construction still uses the normal Level 1 configuration. With `--level N`, the existing direct production level is retained. `--speed`, invincibility, `--ScoreSize`, lives, and ordinary direct-level options remain independently parsed and compatible.

Recording/playback identity was not changed.

## Score initialization mechanism

`ScoreSystem` now has a construction-time initial value. `TempestGame` creates that `ScoreSystem` once, after command-line validation. This is a starting condition rather than an award path.

Tests confirm that construction:

- applies the requested score once;
- preserves lives;
- emits no score-related audio;
- does not alter score merely by running the first simulation step;
- allows later `Add` calls to continue through the existing accumulator.

The existing `ResetGame` path retains its prior behavior and resets score to zero for a normal restart.

## Existing behavior identified by code inspection

These are **code-inspection findings**, not manual runtime observations.

### Numeric score

- `ScoreSystem.Add(int points)` performs ordinary `int` addition.
- There is no six-digit modulo, clamp, or one-million boundary in normal addition.
- Starting at 999900 and adding 150 produces an internal value of 1000050 in the focused test.
- The existing `int` accumulator still has ordinary C# integer-range behavior outside this milestone; this task did not alter it.

### HUD score

- Active gameplay HUD formatting uses the full decimal numeric text from `AtariHudVector.FormatGameplayScore`.
- It has no separate six-digit display limit; 1000000 formats as seven digits.
- The separate fixed six-position formatter remains unchanged and modulo-formats at 1,000,000. This formatter is not the active gameplay score formatter.

### Leaderboard

- `LeaderboardEntry.MaximumScore` remains 999999.
- Leaderboard qualification and insertion reject scores outside the existing 0-999999 range.
- A one-million score therefore does not qualify under current code.
- No leaderboard or post-game logic was changed.

## Focused automated validation

All commands completed with explicit test hang bounds.

### New focused tests

Command:

```text
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Release --filter "FullyQualifiedName~StartingScoreDiagnosticTests" --blame-hang-timeout 2m --verbosity minimal
```

Result: **PASS** - 14 passed, 0 failed.

### Relevant regression set

Covered:

- `DebugControllerTests`
- `DirectLevelStartupTests`
- `AtariHudVectorTests`
- `StartingLevelSelectionTests`
- `InvincibleDiagnosticsTests`
- `AttractModeTests`
- `LeaderboardModelTests`
- `LeaderboardPersistenceTests`
- `StartingScoreDiagnosticTests`

Result: **PASS** - 378 passed, 0 failed.

### Fresh Release build

Command:

```text
dotnet build TempestCSharp.slnx --configuration Release --no-incremental --no-restore --verbosity minimal
```

Result: **PASS** - 0 warnings, 0 errors.

### Diff validation

`git diff --check`: **PASS**. The command reported only an unrelated pre-existing line-ending warning for `Tempest Headless Test Player Design Plan.md`.

## Git disposition

- No files staged.
- No commit created.
- No push attempted.
- Pre-existing tracked and untracked changes remain present.
- This report does not authorize closeout.

## Unresolved limitations

- Runtime/manual behavior when the score crosses 1,000,000 is still unknown.
- The code currently permits the internal score to reach 1,000,000, renders it as seven digits in active gameplay, and rejects it for leaderboard qualification. These findings do not establish Neal's accepted visual or gameplay behavior.
- No interactive game was launched.

## Manual acceptance handoff

Manual acceptance: **PENDING**.

Recommended command:

```text
dotnet run --project src\Tempest.Game -- --level 9 --StartingScore 999100 --ScoreSize 0.75
```

Earn points through normal gameplay and observe the transition across 1,000,000. Do not infer rollover from this implementation report.

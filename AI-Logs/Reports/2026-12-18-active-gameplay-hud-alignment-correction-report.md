# Active Gameplay HUD Alignment Correction

## Status

Candidate implemented and mechanically validated.

Manual acceptance: **PENDING**

## Scope and disposition

- Corrected only active gameplay HUD layout and display formatting.
- Preserved leaderboard ranking, persistence, initials entry, presentation, and
  post-game behavior.
- Did not launch the interactive game.
- Did not stage, commit, or push.
- Preserved pre-existing worktree and index changes.

## Files changed

- `src/Tempest.Game/Rendering/AtariHudVector.cs`
- `tests/Tempest.Game.Tests/AtariHudVectorTests.cs`
- `tests/Tempest.Game.Tests/StartLevelTests.cs`
- `AI-Logs/Prompts/2026-12-18-active-gameplay-hud-alignment-correction-prompt.md`
- This report

The existing `LeaderboardVectorRenderer` was not modified.

## HUD alignment changes

- Shifted the active-score right anchor from `250` to `192.5`, matching the
  corrected screenshot's left-hand score placement.
- Right-anchored the visible dynamic high-score digits to the fixed
  rightmost-level-digit center. The level counter no longer moves when the
  score digit count changes.
- Added a 10 logical-unit vector-layout gap before initials.
- Reused the existing initials rendering and dynamic leaderboard values.
- Changed the level display formatter so Levels 1-9 render without a leading
  zero while Levels 10-99 remain two-digit values. Single-digit levels use the
  right-hand position of the existing two-position field.

Evidence classification: the screenshot-derived layout coordinates are a
**PROJECT TRANSLATION** of Neal's authoritative corrected HUD target.

## Automated validation

Focused Release test command:

```text
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj -c Release --filter "FullyQualifiedName~AtariHudVectorTests|FullyQualifiedName~LeaderboardRenderingTests|FullyQualifiedName~StartLevelTests" --nologo
```

Result: **PASS** — 83 passed, 0 failed, 0 skipped.

Coverage includes:

- visible high-score/initials spacing;
- rightmost high-score/level alignment for two-, five-, and six-digit scores;
- corrected active-score anchor;
- level formatting for 1, 7, 9, 10, 16, and 99;
- dynamic high-score and initials rendering;
- existing leaderboard rendering contracts;
- existing HUD scale, reserve-life, deterministic-rendering, and direct-start
  contracts.

Release build:

```text
dotnet build TempestCSharp.slnx -c Release --no-restore --nologo
```

Result: **PASS** — 0 warnings, 0 errors.

Diff check:

```text
git diff --check
```

Result: **PASS** — no whitespace errors. Git reported pre-existing line-ending
warnings for the unrelated `Tempest Headless Test Player Design Plan.md`.

## Remaining limitations and manual acceptance

Automated geometry tests establish the requested anchors and formatting but do
not replace visual acceptance. Pixel-perfect matching was not required. Manual
visual comparison remains PENDING.

Exact task-appropriate manual launch:

```text
dotnet run --project src\Tempest.Game -c Release -- --level 1
```

Neal should compare the active HUD with
`UserData\Screenshots\HUD-Correction.png`. No automatic visual refinement or
game launch was performed.

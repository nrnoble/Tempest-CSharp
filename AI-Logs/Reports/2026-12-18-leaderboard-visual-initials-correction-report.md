# Leaderboard Visual Fidelity and Factory Initials Correction Report

## Executive summary

**Disposition:** Candidate implementation and bounded automated validation are
**PASS**. The leaderboard now uses the compact MAME reference layout and
correct display-order factory initials. Existing valid leaderboard JSON is
preserved without unsafe migration. Manual visual and gameplay acceptance is
**PENDING**.

No staging, commit, or push was performed.

## Starting state

- Branch/upstream: `master` / `origin/master`.
- Starting HEAD: `f782218a14170f94109bd0953c74c1834263960c`.
- The worktree was materially dirty before this task, including an existing
  untracked leaderboard implementation and unrelated tracked firing,
  headless-player, rendering, documentation, and test work.
- The starting worktree and index were preserved.
- Accepted frozen production range: Levels 1-99; Level 99 terminal; Level
  100+ unsupported.

## Visual changes

- Reduced the `HIGH SCORES` heading from scale 7 to 4.25 and moved it below
  the compact arcade-style status area.
- Added centered green top-score/initials output from the active leaderboard.
- Added a small live completed-score value at the upper left.
- Added red `PRESS START` at the target-relative status position while
  retaining the existing R/P restart input mapping.
- Reduced row scale and vertical advance, moved the rank/initials columns
  together, and moved the score column closer to the initials.
- Added the period glyph and displayed ranks `1.` through `8.`.
- Replaced restart/credit footer text with compact cyan
  `BONUS EVERY 20000`.
- Removed `1 PLAYER`, `PRESS R TO RESTART`, and `CREDITS 1` from rendering.
- Kept gameplay rendering and the leaderboard renderer independent.

## Factory initials and persistence

The factory initialization boundary now stores decoded display-order values:

`EJD`, `DES`, `RRR`, `MPH`, `DFT`, `SDL`, `MJP`, `BEH`.

This is intentionally local to factory creation. Rendering and JSON handling
do not reverse initials, and player-entered values remain unchanged.

Existing persisted records are not migrated. The current schema lacks
provenance that could distinguish a player-created `DJE`/`SED` record from a
previously generated reversed factory record, and score equality is not a safe
identity signal. Loads preserve valid saved values and do not rewrite the
file. New missing-file factory initialization uses the corrected values.

## Changed paths

Production:

- `src/Tempest.Game/Leaderboard/ArcadeLeaderboard.cs`
- `src/Tempest.Game/Leaderboard/LeaderboardPostGameController.cs`
- `src/Tempest.Game/Rendering/LeaderboardVectorRenderer.cs`
- `src/Tempest.Game/Rendering/VectorFont.cs`

Tests:

- `tests/Tempest.Game.Tests/LeaderboardModelTests.cs`
- `tests/Tempest.Game.Tests/LeaderboardPersistenceTests.cs`
- `tests/Tempest.Game.Tests/LeaderboardRenderingTests.cs`

AI records:

- `AI-Logs/Prompts/2026-12-18-leaderboard-visual-initials-correction-prompt.md`
- `AI-Logs/Reports/2026-12-18-leaderboard-visual-initials-correction-report.md`

## Validation

### Focused leaderboard and neighboring contracts: PASS

```text
dotnet test .\tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --filter "FullyQualifiedName~Leaderboard|FullyQualifiedName~ApplicationPathsTests|FullyQualifiedName~AtariHudVectorTests|FullyQualifiedName~VectorFontTests|FullyQualifiedName~PlayerDeathPresentationTests.FinalLifeRunsVectorGameOverPresentationBeforeTerminalRestart|FullyQualifiedName~InputSystemTests" --no-restore -v minimal
```

Result: **110 passed, 0 failed**.

Coverage includes corrected factory order, EJD/DES regressions, unchanged
player initials, preserved legacy-looking saved initials, ordinary JSON
round-trip, qualification/ranking, entry timeout, all-eight persistence,
independent rendering, rank periods, required/removed text, compact bounds,
HUD sourcing, Game Over sequencing, and existing input behavior.

### Fresh Release build: PASS

```text
dotnet build .\TempestCSharp.slnx -c Release --no-restore --no-incremental -v minimal
```

Result: **0 warnings, 0 errors**.

### Diff integrity: PASS

`git diff --check` completed successfully. It reported only the pre-existing
LF-to-CRLF warning for
`Tempest Headless Test Player Design Plan.md`.

## Limitations and remaining acceptance

- Existing saved reversed-looking factory entries remain unchanged because
  safe identity cannot be established.
- Automated geometry checks establish the intended normalized layout, not
  perceptual equivalence to the MAME screenshot.
- No unrelated full-suite or extended gameplay campaign was run.

Manual acceptance status: **PENDING**.

Exact launch command:

```text
dotnet run --project .\src\Tempest.Game\Tempest.Game.csproj
```

Neal must evaluate heading scale/placement, row size and spacing, column
alignment, top status, `PRESS START`, `BONUS EVERY 20000`, corrected factory
initials, and preservation of leaderboard functionality and persistence.

TEMPEST-END-LEADERBOARD-VISUAL-AND-INITIALS-CORRECTION-REPORT

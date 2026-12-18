# Arcade Leaderboard Implementation Report

## Executive summary

**Disposition:** PARTIAL - candidate implementation complete; focused
mechanical and neighboring contracts pass; fresh Release build passes; the
full solution suite is red in 22 unrelated pre-existing dirty-worktree gameplay
and headless tests. Manual gameplay/visual acceptance remains **PENDING**.

No commit, push, or staging was performed.

## Starting state and authority

- Branch/upstream: `master` / `origin/master`.
- Starting HEAD: `f782218a14170f94109bd0953c74c1834263960c`.
- Starting worktree: materially dirty, including tracked firing, telemetry,
  recording, headless-player, documentation, and test changes plus unrelated
  untracked files.
- Accepted frozen production range: Levels 1-99; Level 99 terminal; Level
  100+ unsupported.
- Authority: the paired leaderboard investigation report and the task's
  explicit PROJECT DECISIONS.
- Only the authorized `TEMP\Screenshots\Leaderboard.png` image was inspected.

## Implementation

### Model and ranking

- Added a validated `LeaderboardEntry` for six-digit arcade scores and
  three A-Z/space initials.
- Added an immutable exactly-eight-entry `ArcadeLeaderboard`.
- Factory values translate the ROM's three `$01` BCD score bytes as `010101`
  (`10101` in the project's six-position field) and reverse the ROM storage
  order of the documented default initials.
- Ranking is descending and stable: an equal-score new entry is inserted
  behind every existing equal entry.
- Qualification requires a score strictly greater than rank 8.
- Post-game flow tracking prevents the same completed game from being
  submitted repeatedly.

### Initials entry

- Spinner movement supports both directions and wraps A-Z-space.
- Fire uses a press edge with an initial held-fire suppression latch.
- Three confirmations complete the initials.
- Timeout is exactly 3,072 fixed simulation updates (51.2 seconds at 60 Hz).
- Timeout preserves confirmed characters and fills unfinished positions with
  spaces.
- Completion and timeout both finalize and display the qualifying score.

### Persistence

- Path: `UserData\Leaderboard\leaderboard.json`.
- Format: `tempest-arcade-leaderboard`, schema version 1.
- All eight entries are stored.
- Strict validation covers schema version, entry count, score range,
  initials, and descending order.
- Missing files use factory entries without creating a file.
- Malformed, incompatible, or invalid files fall back to factory entries with
  an explicit warning and remain unchanged during load.
- Saves use a same-directory temporary file, flush-to-disk, and atomic
  replacement.
- Playback, recording, and development/headless diagnostic launches do not
  enter the production persistence path.

### Game Over integration

- `TempestGame`'s accepted Game Over text duration and vector celebration were
  not changed.
- Only terminal `GameOver` is observed by the composition-root controller.
- Qualifying scores enter initials entry after the celebration.
- Nonqualifying scores proceed directly to the leaderboard.
- Gameplay is not advanced while the leaderboard screen is active.
- R/P restart is accepted only on the completed leaderboard display.
- Held fire cannot confirm a first initials position when carried over from
  gameplay.

### Rendering

- Added an independent `LeaderboardVectorRenderer` using existing vector-font
  geometry and portrait presentation.
- The screen draws a red `HIGH SCORES` heading, eight blue ranked rows,
  initials and fixed six-position scores, white qualifying-row highlighting,
  a yellow initials cursor, entry instructions, and restart/credit text.
- Rendering does not depend on a `TempestGame` or active level.
- Extended the vector font to cover all A-Z initials and leaderboard text.
- The existing HUD now resolves high score and initials from the active
  leaderboard while retaining its existing anchors and scales.

## Changed paths

Production:

- `src/Tempest.Game/Leaderboard/ArcadeLeaderboard.cs`
- `src/Tempest.Game/Leaderboard/InitialsEntrySession.cs`
- `src/Tempest.Game/Leaderboard/ILeaderboardStore.cs`
- `src/Tempest.Game/Leaderboard/JsonLeaderboardStore.cs`
- `src/Tempest.Game/Leaderboard/LeaderboardEntry.cs`
- `src/Tempest.Game/Leaderboard/LeaderboardPostGameController.cs`
- `src/Tempest.Game/Leaderboard/LeaderboardScreenModel.cs`
- `src/Tempest.Game/ApplicationPaths.cs`
- `src/Tempest.Game/Program.cs`
- `src/Tempest.Game/Systems/InputSystem.cs`
- `src/Tempest.Game/Rendering/AtariHudVector.cs`
- `src/Tempest.Game/Rendering/LeaderboardVectorRenderer.cs`
- `src/Tempest.Game/Rendering/VectorFont.cs`
- `src/Tempest.Game/Rendering/VectorRenderer.cs`

Tests:

- `tests/Tempest.Game.Tests/ApplicationPathsTests.cs`
- `tests/Tempest.Game.Tests/LeaderboardModelTests.cs`
- `tests/Tempest.Game.Tests/LeaderboardPersistenceTests.cs`
- `tests/Tempest.Game.Tests/LeaderboardRenderingTests.cs`

AI records:

- `AI-Logs/Prompts/2026-12-18-arcade-leaderboard-implementation-prompt.md`
- `AI-Logs/Reports/2026-12-18-arcade-leaderboard-implementation-report.md`

## Validation

### Focused contracts: PASS

Final focused command:

```text
dotnet test tests/Tempest.Game.Tests/Tempest.Game.Tests.csproj --filter "FullyQualifiedName~Leaderboard|FullyQualifiedName~ApplicationPathsTests|FullyQualifiedName~AtariHudVectorTests|FullyQualifiedName~VectorFontTests|FullyQualifiedName~PlayerDeathPresentationTests.FinalLifeRunsVectorGameOverPresentationBeforeTerminalRestart|FullyQualifiedName~InputSystemTests" --no-restore -v minimal
```

Result: **105 passed, 0 failed**.

Coverage includes stable ranking and equal scores, qualification boundaries,
three-character completion, both spinner directions and wrapping, fire edges,
held-fire suppression, timeout/partial initials, all-eight persistence, load
fallbacks, atomic replacement, no-store diagnostics, one-shot completion,
nonqualifying display, independent rendering, all alphabet initials, persisted
HUD sourcing, the accepted final-death sequence, and existing input behavior.

### Full solution suite: FAIL (unrelated pre-existing baseline)

Command:

```text
dotnet test TempestCSharp.slnx -c Debug --no-restore -v minimal
```

Result: **2,870 passed, 22 failed, 0 skipped**.

Failures are in the pre-existing dirty firing/production/headless areas:
Level 15, Level 16, Level 26, Level 200, Level 2/3/7 movement and identity,
corrected Level 7 firing pilots, Simulation, and HeadlessPlayer milestone 4/5.
None of the focused leaderboard tests failed, and this milestone did not edit
the failing gameplay systems. Per scope, these unrelated failures were not
corrected or rewritten into passing tests.

### Fresh Release build: PASS

Command:

```text
dotnet build TempestCSharp.slnx -c Release --no-restore --no-incremental -v minimal
```

Result: **0 warnings, 0 errors**.

### Diff integrity: PASS

`git diff --check` completed without whitespace errors. It emitted only the
pre-existing line-ending warning for
`Tempest Headless Test Player Design Plan.md`.

## Manual acceptance

**Status: PENDING.**

Exact launch command:

```text
dotnet run --project .\src\Tempest.Game\Tempest.Game.csproj
```

Expected behavior:

- A score greater than the rank-8 score (`010101` / 10,101 in the factory list)
  enters the eight-row leaderboard after the accepted Game Over celebration,
  presents three spinner-selected initials, confirms with fire, saves, and
  highlights the inserted row.
- A score at or below rank 8 skips initials entry and displays the unchanged
  leaderboard after the accepted celebration.
- R or P restarts only from the completed leaderboard display.

Neal must judge the title/row spacing, vector lettering, blue row tone,
qualifying highlight, cursor clarity, informational text, and transition feel.
Automated validation does not establish visual acceptance.

## Git disposition and next step

- Staging: none.
- Commit/push: not authorized; none performed.
- Pre-existing tracked and untracked work was preserved.
- Durable behavior documentation was not changed.
- Next step: Neal's manual gameplay/visual acceptance. Because the unrelated
  full-suite failures remain, the overall automated candidate is **PARTIAL**,
  not a clean milestone closeout.

TEMPEST-END-ARCADE-LEADERBOARD-IMPLEMENTATION-REPORT

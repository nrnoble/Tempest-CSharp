# Leaderboard Fifteen-Entry Dated Initials Implementation Report

## Status

PASS - focused candidate implementation and automated validation complete. Manual gameplay acceptance remains pending.

## Starting state

- Branch: `master`, tracking `origin/master`.
- Starting HEAD: `0ad8ada063e47533cb658715fcd9c57a1d557a5c`.
- The active working tree already contained the keyboard initials-entry candidate in `InitialsEntrySession`, `LeaderboardPostGameController`, `InputSystem`, `Program`, and focused tests.
- Unrelated tracked and untracked files were preserved.

## Root cause and ranking classification

The reported replacement symptom was an initials-session initialization/display defect, not a ranking insertion defect:

- `InitialsEntrySession` started with `AAA`, so the selected new rank immediately appeared to contain player initials inherited from a default active selection.
- `ArcadeLeaderboard.TryInsert` already inserted the provisional record and shifted lower-ranked entries.
- The corrected session starts with three spaces. Its provisional table remains separate from `Current` until completion, so interrupted entry cannot commit provisional initials.
- Ranking behavior was extended for a capacity of 15 and covered at top, middle, final qualifying rank, full displacement, and nonqualification. Existing equal-score ordering remains unchanged.

Classification: initials initialization defect; insertion/ranking needed capacity extension and regression protection, not a replacement correction.

## Implementation

- Expanded leaderboard capacity to 15 while allowing empty and partially populated persisted tables.
- Preserved factory defaults as the eight ROM-backed historical defaults; the renderer supplies the remaining blank rank positions.
- Changed each initials session to start with three spaces while preserving keyboard, spinner, Fire, Enter, release gating, and mixed-input behavior.
- Added optional `SubmittedDate` to leaderboard entries.
- Assigned a local calendar date only at completed submission through an injectable deterministic date provider.
- Added strict `MMM-DD-YYYY` uppercase invariant-culture formatting.
- Kept persisted format version 1 for a small compatibility extension: optional `Date` fields load on new saves, while legacy entries without dates load as absent.
- Omitted missing dates from saved JSON and displayed no placeholder text.
- Added a vector-font hyphen glyph and compacted the existing leaderboard layout to display all 15 rank positions with initials, score, and date columns.

## Files changed

- `src/Tempest.Game/Leaderboard/ArcadeLeaderboard.cs`
- `src/Tempest.Game/Leaderboard/InitialsEntrySession.cs`
- `src/Tempest.Game/Leaderboard/LeaderboardEntry.cs`
- `src/Tempest.Game/Leaderboard/LeaderboardPostGameController.cs`
- `src/Tempest.Game/Leaderboard/JsonLeaderboardStore.cs`
- `src/Tempest.Game/Rendering/LeaderboardVectorRenderer.cs`
- `src/Tempest.Game/Rendering/VectorFont.cs`
- `tests/Tempest.Game.Tests/InputSystemTests.cs`
- `tests/Tempest.Game.Tests/LeaderboardModelTests.cs`
- `tests/Tempest.Game.Tests/LeaderboardPersistenceTests.cs`
- `tests/Tempest.Game.Tests/LeaderboardRenderingTests.cs`
- Existing active-source modifications in `Program.cs` and `InputSystem.cs` were preserved and validated as part of this milestone.

## Automated validation

Focused VSTest command:

```text
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Release --filter "FullyQualifiedName~LeaderboardModelTests|FullyQualifiedName~LeaderboardPersistenceTests|FullyQualifiedName~LeaderboardRenderingTests|FullyQualifiedName~InputSystemTests" --verbosity minimal
```

Result: PASS, 95 passed, 0 failed, 0 skipped.

Fresh Release build:

```text
dotnet build TempestCSharp.slnx --configuration Release --no-incremental --verbosity minimal
```

Result: PASS, 0 warnings, 0 errors.

Additional gate:

```text
git diff --check
```

Result: PASS.

Focused tests cover blank/no-inheritance sessions, keyboard/spinner/mixed input, Enter behavior, ranking/ties/displacement, empty/partial/full capacity, 15-record persistence, deterministic dates, legacy missing dates, and 15-row/date layout.

## Manual acceptance

Not performed. The interactive game was not launched.

Manual launch:

```text
dotnet run --project src\Tempest.Game
```

Checklist:

1. New initials entry begins blank.
2. Enter `N`, confirm, `R`, confirm, `N`, confirm.
3. Verify spinner selection and Fire confirmation.
4. Verify mixed keyboard/spinner operation.
5. Verify top/middle/final insertion and lowest-record displacement.
6. Verify all fifteen rank positions are visible without overlap.
7. Verify a new record displays the local date as `MMM-DD-YYYY`.
8. Verify historical records without dates leave the date column blank.
9. Restart and verify ranking, initials, and dates persist.
10. Verify Enter still exits normally outside initials entry.

## Limitations and repository disposition

- No durable behavior documentation was updated; acceptance is still required before that closeout.
- No stage, commit, or push was performed.
- Unrelated tracked and untracked work remains unchanged.
- The current next unsupported level boundary remains Level 100+; this milestone does not change gameplay levels.

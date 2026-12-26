# Leaderboard Keyboard Initials Entry - Candidate Implementation Report

## Executive summary

Candidate implementation is ready for manual acceptance. A-Z keyboard presses
now select into the existing initials state, and Enter confirms through the
existing confirmation lifecycle. Spinner and Fire remain on the same state and
path. Enter is reserved for initials confirmation only while that state is
active; normal exit behavior remains unchanged afterward.

## Starting state and scope

- Baseline: `0ad8ada063e47533cb658715fcd9c57a1d557a5c`
- Branch/upstream: `master` / `origin/master`
- Starting tracked worktree and index: clean.
- Existing unrelated untracked historical files were preserved.
- Accepted production range remains Levels 1-99; Level 99 is terminal.
- Scope: candidate implementation only. No interactive launch, stage, commit,
  push, or durable accepted-behavior update.

## Implementation

- `LeaderboardInput` carries an optional directly selected letter.
- `InputSystem.ReadLeaderboard` recognizes A-Z press edges and maps both physical
  lowercase and uppercase keyboard entry to the same uppercase letter.
- Fire and Enter use separate release-gated press edges so holding either
  cannot repeatedly confirm positions.
- `InitialsEntrySession` updates the existing current-position array with
  normalized ASCII A-Z input. Invalid characters are ignored; selection does
  not advance the cursor.
- Spinner movement and keyboard selection can be applied sequentially to the
  same current position. A selected keyboard letter wins if both inputs are
  present in one update.
- `LeaderboardPostGameController` forwards the selected letter through the
  existing confirmation/submission path.
- `Program` suppresses Enter-to-exit only when the active post-game controller
  is accepting initials. Window-close handling is unchanged.

## Changed files

- `src/Tempest.Game/Systems/InputSystem.cs`
- `src/Tempest.Game/Leaderboard/InitialsEntrySession.cs`
- `src/Tempest.Game/Leaderboard/LeaderboardPostGameController.cs`
- `src/Tempest.Game/Program.cs`
- `tests/Tempest.Game.Tests/InputSystemTests.cs`
- `tests/Tempest.Game.Tests/LeaderboardModelTests.cs`

## Validation

Focused Release test command:

```text
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Release --filter "FullyQualifiedName~InputSystemTests|FullyQualifiedName~LeaderboardModelTests|FullyQualifiedName~LeaderboardPersistenceTests|FullyQualifiedName~AttractModeTests" --blame-hang-timeout 2m --verbosity minimal
```

Result: **PASS** - 149 passed, 0 failed, 0 skipped, 4 seconds.

Coverage includes case-insensitive A/N/Z selection, no automatic advancement,
invalid-character rejection, keyboard/spinner replacement, mixed confirmation,
held Enter edge suppression, three-initial completion, persistence, active
Enter precedence, exit behavior after submission, and attract/input regressions.

Fresh non-incremental Release build:

```text
dotnet build src\Tempest.Game\Tempest.Game.csproj --configuration Release --no-restore --no-incremental --verbosity minimal
```

Result: **PASS** - 0 warnings, 0 errors.

`git diff --check`: **PASS**.

## Manual acceptance

Status: **PENDING NEAL MANUAL ACCEPTANCE**.

Normal launch command:

```text
dotnet run --project src\Tempest.Game
```

Manual checklist:

1. N, Enter; R, Enter; N, Enter produces `NRN`.
2. Spinner selection and Fire confirmation still work.
3. Keyboard and spinner can be mixed without resetting selection.
4. Enter does not exit during initials entry.
5. Enter retains normal exit behavior elsewhere.
6. Leaderboard presentation, qualification, ranking, and persistence are
   unchanged.

No interactive game was launched during this task.

## Repository disposition

- No files staged.
- No commit created.
- No push performed.
- The six intended tracked source/test files are modified.
- This prompt/report pair is present as untracked AI-Log continuity material.
- Pre-existing unrelated untracked files and generated test-result history
  remain untouched.

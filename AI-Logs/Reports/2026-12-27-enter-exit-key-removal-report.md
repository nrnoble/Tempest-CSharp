# Enter-to-Exit Key Removal Report

## Status

**IMPLEMENTATION COMPLETE; MANUAL ACCEPTANCE PENDING**

## Starting state

- Branch: `master`, tracking `origin/master`.
- HEAD: `e4e1b1454cbd10377902e243abb284c44de6cf4c`.
- The worktree already contained the accepted keyboard-remapping/startup-title
  implementation, its focused tests, and README updates.
- The separate uncommitted correction in
  `tests/Tempest.Game.Tests/AttractModeTests.cs` was preserved untouched.
- Other unrelated tracked and untracked files were preserved.

## Scope and implementation

- Removed Enter polling from the global application-quit path in `InputSystem`.
- Removed `QuitReason.Enter` and the obsolete leaderboard-reservation branch from
  the `Program` quit loop.
- Main Enter/Return and keypad Enter now produce no application-exit request.
- `Raylib.WindowShouldClose()` remains the application-close signal, preserving
  normal window-close and existing Raylib Escape behavior.
- The existing leaderboard `ReadLeaderboard` Enter press-edge remains separate
  and continues to confirm the selected initial.
- Added stable constants/tests for the accepted 1/F3/F4/F5/F6 mappings.
- Updated only the obsolete Enter-to-exit README controls text.

## Changed files

- `src/Tempest.Game/Systems/InputSystem.cs`
- `src/Tempest.Game/Program.cs`
- `tests/Tempest.Game.Tests/InputSystemTests.cs`
- `tests/Tempest.Game.Tests/LeaderboardModelTests.cs`
- `README.md`
- `AI-Logs/Prompts/2026-12-27-enter-exit-key-removal-prompt.md`
- `AI-Logs/Reports/2026-12-27-enter-exit-key-removal-report.md`

## Validation

Focused test command:

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Debug --no-restore --filter "FullyQualifiedName~InputSystemTests|FullyQualifiedName~StartupTitleFlowTests|FullyQualifiedName~StartingLevelSelectionTests|FullyQualifiedName~LeaderboardModelTests|FullyQualifiedName~FullscreenMouseCaptureTests|FullyQualifiedName~PlaybackScreenshotCaptureTests"
```

Result: **PASS — 158 tests passed, 0 failed, 0 skipped**.

The first test iteration failed two assertions after a test-data edit affected
the Enter and restart expectation rows. The test data was corrected without a
production-code change, and the bounded rerun passed completely.

Release build:

```powershell
dotnet build TempestCSharp.slnx --configuration Release --no-restore
```

Result: **PASS — 0 warnings, 0 errors**.

`git diff --check`: **PASS**.

The full solution test suite was not run. Interactive gameplay was not launched.
The separately modified `AttractModeTests.cs` remained untouched.

## Limitations and acceptance

- Automated tests establish the corrected input routing. They do not establish
  perceptual gameplay acceptance.
- Manual acceptance is required for normal Enter behavior, 1/F5/F6, leaderboard
  initials confirmation, and unchanged gameplay.
- Durable behavior-specification and development-note updates remain deferred
  until the final consolidated milestone closeout.

## Manual handoff

From the repository root:

```powershell
dotnet run --project src\Tempest.Game --configuration Release
```

Manual acceptance status: **PENDING**

## Git disposition

No files were staged, committed, or pushed.

# Level 33 Straight07 Re-entry Runtime Correction

Supersedes:
- `2026-12-03-level33-implementation-report.md`
  - Its final `LEVEL 33 STABLE FOR MANUAL TESTING` disposition is superseded by the newly observed runtime crash and this correction.

Does not supersede:
- The approved Level 33 configuration, palette classification, typed-cargo decisions, or evidence provenance in the implementation report.

## Executive summary

**Task class:** Candidate runtime correction
**Outcome:** Fixed. Fresh Straight07 Tanker cargo now starts on its straight-climb leg instead of entering a Level 8 pivot state without a transition.
**Acceptance:** Automated validation passed. Neal's manual acceptance remains pending.

## Starting state

- Work remained in the isolated `Tempest-Level33` linked worktree, detached at production `master` commit `8df8ded499074418b9658d54eb56020ae3b784c6`.
- The prior Level 33 candidate changes were present and unstaged; the index was empty. The original `Tempest` worktree was not modified.
- The runtime exception was reported by Neal while running the candidate. Copilot did not launch the interactive game.
- No ROM, MAME, screenshot, or protected recording investigation was performed.

## Cause and classification

The failure occurs when unresolved Flipper cargo is reconstructed as a fresh Egg after player death:

1. Level 33 selects `TankerCargoMovementProgram.Straight07` for Flipper cargo.
2. `TempestGame.CreateLevel3MixedEnemy` passed that program to `Flipper.CreateFreshTankerCargo`.
3. The fresh-cargo factory treated `Straight07` as the Level 8 cargo route, setting `Level8StraightTurning`.
4. Unlike a newly released Tanker child, a fresh re-entry Flipper has no active release transition. Its first update reached `ContinueLevel8CargoPivot`, which threw the reported exception.

**Classification:** This is a new Level 33 integration bug, not a regression from an accepted Level 33 baseline; Level 33 had not previously been supported. The Level 8-specific assumption in the shared fresh-cargo factory predated Level 33. A fail-first theory reproduced the same exception for production Levels 14, 20, 25, and 30, which also select `Straight07` for fresh cargo re-entry. This therefore also exposed a latent re-entry defect in those existing paths; it was not caused by changing their level configurations.

## Correction

- `Flipper.CreateFreshTankerCargo` now initializes `Straight07` and `Level17Straight07` as a straight climb with the configured initial direction. This route needs no release transition.
- The separate `Flipper.CreateTankerCargo` release path remains unchanged: a newly released child retains its real Tanker release transition and existing initial pivot behavior.
- Added an end-to-end Level 33 player-death/re-entry test and a focused regression theory for Levels 14, 20, 25, 30, and 33. The tests preserve the `Straight07` policy identity and verify that a fresh actor advances without a Level 8 pivot.

## Validation

- **FAIL-FIRST reproduced:** Before the fix, the production Level 33 death/re-entry test threw the exact reported `A Level 8 Flipper turn requires an active transition` exception. The five-level theory failed for Levels 14, 20, 25, 30, and 33.
- **PASS — focused typed-cargo lifecycle tests:** 13 passed.
- **PASS — accepted Levels 1–16 campaign profile:** 5 passed; protected data was accessed through a temporary junction that was removed after the run.
- **PASS — protected Level 17-origin playback:** completed at boundary 2609/2609 with `RecordingCompleted`; input recording was not modified.
- **PASS — full solution suite:** `dotnet test TempestCSharp.slnx --no-restore --blame-hang-timeout 5min`; 2,297 passed, 0 failed, 0 skipped.
- **PASS — fresh non-incremental Release rebuild:** `dotnet build TempestCSharp.slnx -c Release --no-restore -t:Rebuild`; 0 warnings, 0 errors.
- **PASS — `git diff --check`.**

The fix changes only fresh-cargo re-entry for Straight07 movement: the prior behavior at those paths was an exception, not functioning accepted gameplay. The accepted campaign profile and protected Level 17-origin playback remained unchanged. No interactive gameplay acceptance is claimed.

## Files changed

- `src/Tempest.Game/Gameplay/Flipper.cs`
- `tests/Tempest.Game.Tests/Level33CargoLifecycleTests.cs`
- `AI-Logs/Prompts/2026-12-04-level33-straight07-reentry-runtime-correction-prompt.md`
- `AI-Logs/Reports/2026-12-04-level33-straight07-reentry-runtime-correction-report.md`

## Remaining manual acceptance

Neal should rerun Level 33 and verify that Flipper Tanker cargo survives player death and re-enters without a crash, while retaining the expected straight climb and rim handoff. Other Level 33 visual and gameplay acceptance remains pending.

From `C:\Users\nrnob\source\repos\Tempest`:

```powershell
dotnet run --project ..\Tempest-Level33\src\Tempest.Game -- --start-level 33 --lives 10
```

The candidate remains unstaged and uncommitted. No changes were made to the original worktree.

LEVEL 33 STABLE FOR MANUAL TESTING

# Level 33 Straight07 re-entry runtime correction

## User-reported failure

From `C:\Users\nrnob\source\repos\Tempest`, the user ran:

```powershell
dotnet run --project ..\Tempest-Level33\src\Tempest.Game -- --start-level 33 --lives 10
```

The application initialized, then terminated with:

```text
Unhandled exception. System.InvalidOperationException:
A Level 8 Flipper turn requires an active transition.
   at Flipper.ContinueLevel8CargoPivot(...)
   at Flipper.UpdateLevel8ConstantFlipRoute(...)
   at Flipper.Update(...)
   at TempestGame.UpdateFlippers()
   at TempestGame.RunOneStep(...)
```

## Authorized scope

Fix the runtime error in the Level 33 candidate worktree. Trace and report the first incorrect assumption; clarify whether the observed failure is a new Level 33 bug or a regression, and explain the cause. Preserve accepted Levels 1–32 behavior where no prior bug is being fixed. If the same defect affects existing Straight07 policies, establish the affected paths and keep any correction constrained to the shared root cause.

Add focused regression coverage that reproduces the failure before the fix and verifies typed Flipper cargo re-entry after player death. Update the implementation record through a dated corrective report rather than rewriting the historical implementation report. Include supersedes/does-not-supersede scope, evidence, validation, unresolved issues, and Neal's remaining manual acceptance.

Do not launch the interactive game, alter protected recordings or user material, investigate new ROM/arcade behavior, or stage, commit, or push. Run focused tests, the accepted Levels 1–16 campaign profile, protected Level 17-origin playback, the full solution suite with a bounded hang timeout, a fresh non-incremental Release rebuild, and `git diff --check`. Manual acceptance remains pending.

TEMPEST-END-LEVEL33-RUNTIME-CORRECTION-20261204

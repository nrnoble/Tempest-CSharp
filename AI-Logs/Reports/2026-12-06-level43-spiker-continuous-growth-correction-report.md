# Level 43 Spiker Continuous-Growth Correction Report

Date: 2026-12-06

## Executive summary

Level 43 now suppresses the shared interim `Growth > 100` retreat decision
through a level-specific configuration policy. A surviving Level 43 Spiker
continues building until the existing maximum height (`Level.Depth - 4`)
rather than voluntarily retreating at a shorter height and beginning another
growth attempt. Earlier levels retain the existing default Spiker behavior.

## Authority and scope

- Completion token: `TEMPEST-END-LEVEL43-SPIKER-CONTINUOUS-GROWTH-FIX`
- Scope: bounded Level 43 Spiker continuous-growth correction.
- Git boundaries: implementation and automated validation only; no staging,
  commit, push, reset, restore, stash, clean, rebase, or history rewrite.
- Manual testing: prohibited by this prompt; manual acceptance remains Neal's
  responsibility.

## Evidence and root cause

**ARCADE-OBSERVED / SUPPLIED BY NEAL:** Level 43 permits at most one Spiker and
one admitted Spiker grows its Spike continuously to maximum height unless
destroyed before reaching it. The previous reversed-spinner concern was
incorrect and was withdrawn; spinner/input behavior was not changed.

**C# defect found:** `Spiker.Update` used the shared `Growth > 100 &&
shouldRetreat()` check to transition a Building Spiker to Retreating. This
could interrupt Level 43 growth below maximum height and later restart growth.
The test existing the first short-retreat callback was the mechanism exposed
by the correction.

**No shared behavior rewrite:** The core retreat mechanic remains unchanged
for all callers. `Spiker.Update` now accepts an explicit
`allowInterimGrowthRetreat` switch whose default remains enabled. Level 43
configuration disables it.

## Implementation

- Added `LevelConfiguration.SuppressInterimSpikerGrowthRetreat`.
- Set the policy only on `Level43Production`.
- Passed the policy from `TempestGame.UpdateSpikers` into `Spiker.Update`.
- Preserved the existing maximum-height branch and normal retreat/destruction
  lifecycle.
- Preserved Level 43's one-Spiker concurrency cap and existing admission
  selection.

## Tests

Updated `Level39Through43ProductionTests` with
`Level43SpikerGrowsContinuouslyToExistingMaximumHeight`, covering:

- the Level 43 configuration policy;
- growth beyond the old 100-unit threshold while remaining in Building;
- arrival at the existing maximum height;
- final Retreating transition only at maximum height;
- retained hit eligibility and normal Zap destruction timer behavior.

Existing coverage in the same class continues to protect Level 43's
one-Spiker maximum and admission behavior.

## Validation

- PASS: focused Level 39-43 production tests: 9 passed.
- PASS: shared Spiker and earlier-level regressions:
  Level 7, 20, 21, 22, 24, and 39-43: 45 passed.
- PASS: complete automated suite: 2451 passed, 0 failed.
- PASS: fresh `dotnet build TempestCSharp.slnx -c Release --no-restore`
  with 0 warnings and 0 errors.
- PASS: `git diff --check`.
- Not run: interactive game launch, per scope.

## Manual acceptance

Manual gameplay acceptance remains pending. Neal should launch:

```text
dotnet run --project src\Tempest.Game -- --start-level 43
```

Verify only one Spiker at a time, sustained growth to maximum Spike height,
normal shot destruction before maximum, and unchanged spinner control.

## Documentation

No current, non-historical Level 43 document was found to contain the
withdrawn reversed-spinner concern. No speculative durable behavior update
was made before manual acceptance.

## Git state

- Branch: `master`
- HEAD: `bcccb4efacff43b0be4ed750d4702220dcd8b2c7`
- Tracking: `origin/master`
- Index: no staged changes
- Worktree: substantial pre-existing modifications and untracked files remain
  in addition to this correction

## Changed files

This correction changed:

- `src/Tempest.Game/Gameplay/Spiker.cs`
- `src/Tempest.Game/Levels/LevelConfiguration.cs`
- `src/Tempest.Game/TempestGame.cs`
- `tests/Tempest.Game.Tests/Level39Through43ProductionTests.cs`
- `AI-Logs/Prompts/2026-12-06-level43-spiker-continuous-growth-correction-prompt.md`
- `AI-Logs/Reports/2026-12-06-level43-spiker-continuous-growth-correction-report.md`

## Unresolved and next step

No automated blocker remains. Manual Level 43 gameplay acceptance is the next
step. Level 44 work was not started. Final closeout/durable acceptance update
must wait for Neal's manual decision.

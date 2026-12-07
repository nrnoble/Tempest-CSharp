# Level 43 Spiker Lane-Cycle Correction Report

Date: 2026-12-06

## Executive summary

Corrected the remaining Level 43 lane-reuse defect. A Level 43 Spiker identity
now retains its selected lanes and, after returning to the bottom, restarts in
a random playable lane that was not selected earlier in the current lane cycle.
After all 16 lanes are used, the next cycle may begin and lane reuse becomes
eligible again.

The existing continuous-growth policy remains active, so the Spiker still
grows to maximum height in one attempt unless destroyed.

## Scope and authority

- Completion token: `TEMPEST-END-SPIKER-BEHAVIOR-CORRECTION`
- Neal supplied manual MAME behavior for the lane cycle.
- Scope is a bounded Level 43 re-entry correction.
- No spinner/input, enemy maxima, firing, scoring, Super Zapper, completion,
  transition, or unrelated enemy behavior was changed.
- No commit, push, staging, or destructive Git operation was performed.

## Root cause

The continuous-growth correction prevented the interim retreat. Its re-entry
path still called `RestartForPendingSupply()`, which retained the live
Spiker's existing `EdgeIndex`. This preserved lane reuse after the Spiker
retreated to height zero.

The defect was not ordinary admission: Level 43 Egg admission already selected
its own lane. The defect was the live Spiker re-entry lifecycle.

## Implementation

- Added `LevelConfiguration.CycleSpikerThroughUnselectedLanes`.
- Enabled the policy only on `Level43Production`.
- Added `Spiker.RestartForPendingSupplyAtNextUnselectedLane(...)`.
- The live Spiker tracks selected lanes internally.
- Candidates exclude previously selected lanes until a full playable-lane cycle
  is exhausted.
- A full cycle resets for the next cycle.
- `TempestGame.UpdateSpikers` invokes the lane-cycle method only for Level 43;
  earlier policies continue calling `RestartForPendingSupply()`.
- The existing no-repeat default for earlier levels remains unchanged.

## Tests

Updated `Level39Through43ProductionTests`:

- Added `Level43SpikerRecycleVisitsUnselectedLanesBeforeRepeating`.
- The test verifies that 16 consecutive recycled selections are distinct and
  that the next cycle begins after all lanes are exhausted.
- Updated the production-admission test to verify that
  `UpdateSpikers` changes the live Spiker from lane 7 on re-entry.
- Retained the continuous-growth and normal Zap/destruction coverage.

## Validation

- PASS: focused Level 39-43 tests: 10 passed.
- PASS: shared Spiker and earlier-level regressions: 51 passed.
- PASS: complete suite: 2452 passed, 0 failed.
- PASS: fresh Release solution build: 0 warnings, 0 errors.
- PASS: `git diff --check`.
- Not run: interactive gameplay, per scope.

## Manual acceptance

Manual acceptance remains Neal's responsibility. Launch Level 43 with:

```text
dotnet run --project src\Tempest.Game -- --start-level 43
```

Verify:

- a surviving Spiker grows continuously to maximum height;
- after bottom retreat it changes to a lane not used in the current cycle;
- lanes are not repeated until all playable lanes have been visited;
- a shot destroying the Spiker interrupts growth normally;
- only one Spiker is active and spinner/input behavior remains unchanged.

## Documentation

No previously established durable Level 43 behavior document was found that
records the corrected lane rule. This implementation remains candidate behavior
pending Neal's manual acceptance; no accepted-behavior documentation was
rewritten.

## Git state

- Branch: `master`
- HEAD: `bcccb4efacff43b0be4ed750d4702220dcd8b2c7`
- Tracking: `origin/master`
- Index: no staged changes
- Worktree: substantial pre-existing modifications and untracked files remain
  in addition to this correction.

## Changed files

- `src/Tempest.Game/Gameplay/Spiker.cs`
- `src/Tempest.Game/Levels/LevelConfiguration.cs`
- `src/Tempest.Game/TempestGame.cs`
- `tests/Tempest.Game.Tests/Level39Through43ProductionTests.cs`
- `AI-Logs/Prompts/2026-12-06-level43-spiker-lane-cycle-correction-prompt.md`
- `AI-Logs/Reports/2026-12-06-level43-spiker-lane-cycle-correction-report.md`

## Next step

No automated blocker remains. Manual Level 43 gameplay acceptance is the next
step. Level 44 work was not started.

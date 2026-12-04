# Level 33 Fuseball Cargo Release Position Investigation

## Executive summary

**Task class:** Temporary-diagnostic gameplay bug investigation with bounded candidate correction  
**Manual defect:** Neal's repeated observation that neither Blaster destruction nor rim/top arrival visibly releases Fuseball Tanker cargo remains authoritative.  
**Disposition:** `THEORY CONFIRMED`. Both production release paths created the cargo identities, but placed them two lanes from the Tanker and at depth 0. The narrow placement correction is in place and automated validation passed. Manual retest and acceptance remain pending.

## Starting state and authority

- Continued in `C:\Users\nrnob\source\repos\Tempest-Level33`, detached at `8df8ded499074418b9658d54eb56020ae3b784c6`.
- The worktree already contained extensive unstaged Level 33 candidate changes and untracked candidate files, including the implementation, tests, and three required prior reports. The index was empty. These changes were preserved; nothing was staged, committed, or pushed.
- Read the Level 33 implementation report, the prior cargo-release behavior correction report, and the population-accounting investigation report named by the task. The current population-accounting result remains settled and was not reopened.
- The original `Tempest` worktree was not modified. The two protected recordings were only read through a temporary junction, which was removed after validation.
- No ROM, MAME, image, video, rendering, or unrelated Level 33 configuration investigation was performed. No interactive game was launched.

## Manual defect and theory

The manual report remains that Fuseball-carrying Tankers release no Fuseballs visibly at the expected location, both when destroyed by a Blaster shot and when reaching the rim/top. The tested, explicitly unproven theory was that actors might materialize at an unexpected lane/depth rather than at the Tanker's release position.

The earlier automated live-release tests proved identity activation and actor count, but did not assert lane or height. They therefore passed while cargo appeared away from the expected release point.

## Production diagnostic scenarios

The tests selected a Tanker and its homogeneous cargo pair through the Level 33 production selector/factory, then used the real `RunOneStep()` shot-collision or natural-rim release path. The Tanker was placed at lane 0 through the existing test seam to exercise closed-tube wraparound.

Level 33 is continuous. Its production lane helpers give `PreviousEdge(0) = 15` and `NextEdge(0) = 1`. The Tanker release result contains these adjacent `SourceLane` values and farther `DestinationLane` values 14 and 2.

| Release path / cargo control | Tanker before release | Cargo IDs | Actual child lanes/depth before correction | Expected Flipper-equivalent lanes/depth |
|---|---|---|---|---|
| Blaster shot / Fuseball | lane 0, depth 50 | 4, 5 | lanes 14, 2; depth 0 | lanes 15, 1; depth 50 |
| Rim/top / Fuseball | lane 0, depth 384; update adds 3.09375 | 4, 5 | lanes 14, 2; depth 0 | lanes 15, 1; depth 387.09375 |
| Blaster shot / Flipper control | lane 0, depth 50 | 4, 5 | lanes 15, 1; depth 50 | lanes 15, 1; depth 50 |
| Rim/top / Flipper control | lane 0, depth 384; update adds 3.09375 | 4, 5 | lanes 15, 1; depth 387.09375 | lanes 15, 1; depth 387.09375 |

The pre-correction Fuseball values were captured by fail-first assertions in both real production release paths. Both Flipper controls passed at the expected positions.

## First causal divergence and depth ownership

`Tanker.ReleaseCargo` owns release geometry: it selects both adjacent lanes using the existing closed-tube `PreviousEdge` / `NextEdge` helpers and copies the Tanker's current `Height` into each `TankerCargoSpawn`.

The Flipper factory consumes `SourceLane` and `Height`. The Fuseball branch in `TempestGame.ReleaseTankerCargo` instead constructed a regular Fuseball from `DestinationLane` and did not pass the spawn height. The Fuseball constructor therefore left `Height` at its ordinary-entry default of 0. This was the first causal divergence: typed Fuseball cargo substituted ordinary Fuseball entry placement for Tanker release placement.

## Theory disposition

**`THEORY CONFIRMED`**

- Actual Fuseball cargo: lanes 14 and 2, depth 0 for both shot destruction and natural rim release.
- Expected and Flipper-control placement: adjacent lanes 15 and 1, inheriting Tanker depth 50 or 387.09375 respectively.
- The lane and depth discrepancies explain why correctly active actors were not visible at the expected Tanker release position. Manual retest is still required to establish that the user's observed defect is resolved.
- No independent divergence investigation was needed; the first causal difference was directly established. No rendering investigation was performed.

## Correction

- Added `Fuseball.CreateTankerCargo(TankerCargoSpawn, int)` to construct cargo at the spawn's `SourceLane` and `Height`.
- Routed the typed Fuseball branch of `TempestGame.ReleaseTankerCargo` through that factory.
- Tanker lane selection/release geometry, Flipper behavior, ordinary/direct Fuseball construction, typed identity, capacity, and activation behavior were not redesigned.
- Added permanent production-path coordinate assertions for both Fuseball release paths and both Flipper controls. The lane-0 cases protect closed-tube wraparound and cargo identity-to-lane ordering.

## Why earlier automated fixtures missed the defect

Earlier release fixtures asserted that the two existing cargo IDs became active Fuseball actors. They did not compare each actor's lane and depth with the Tanker's release result or with working Flipper cargo. The actors were present and correctly typed, so those identity/lifecycle assertions could pass despite the wrong placement.

## Validation

- **PASS — fail-first coordinate diagnostics:** before the production correction, Blaster release produced lanes 14/2 and depth 0 instead of 15/1 and depth 50; rim release produced lanes 14/2 and depth 0 instead of 15/1 and depth 387.09375. Both Flipper control paths preserved the expected values.
- **PASS — Level 33 cargo lifecycle:** 18/18.
- **PASS — Level 33 production, cargo lifecycle, and policy validator tests:** 34/34.
- **PASS — cargo-focused regressions across supported levels:** 179/179 (`FullyQualifiedName~Cargo`).
- **PASS — accepted campaign profile:** 5/5, using the protected `lvl1-16.json` recording read-only.
- **PASS — protected Level 17-origin playback:** 2,609/2,609 frames, zero remaining, `RecordingCompleted`; final state Level 18 / `PlayerDying`.
- **PASS — full solution suite:** 2,302 passed, 0 failed, 0 skipped, with a five-minute hang bound.
- **PASS — fresh non-incremental Release rebuild:** 0 warnings, 0 errors.
- **PASS — `git diff --check`.**
- The temporary test-only mismatch caused by leaving the selected Tanker's original Egg registered was corrected in the fixture to mirror production hatch removal; no production behavior was changed for that setup issue.

## Files changed for this task

- `src/Tempest.Game/Gameplay/Fuseball.cs`
- `src/Tempest.Game/TempestGame.cs`
- `tests/Tempest.Game.Tests/Level33CargoLifecycleTests.cs`
- `AI-Logs/Prompts/2026-12-04-level33-fuseball-release-position-investigation-prompt.md`
- `AI-Logs/Reports/2026-12-04-level33-fuseball-release-position-investigation-report.md`

Other pre-existing Level 33 candidate changes remain untouched.

## Manual handoff and final worktree state

Manual gameplay acceptance remains pending. From `C:\Users\nrnob\source\repos\Tempest`, retest the candidate with:

```powershell
dotnet run --project ..\Tempest-Level33\src\Tempest.Game -- --start-level 33 --lives 10
```

Observation mode:

```powershell
dotnet run --project ..\Tempest-Level33\src\Tempest.Game -- --start-level 33 --lives 10 --invincible
```

Focus on Blaster destruction below the rim and natural rim/top release. Confirm two Fuseballs appear in adjacent lanes at the Tanker's release depth, do not restart at the deep/bottom entry, remain visible, and behave normally. Compare with Flipper Tanker cargo.

The temporary recording junction was removed and both protected recordings remain available. The candidate remains detached and unstaged/uncommitted; nothing was pushed. Neal's manual retest is the remaining acceptance gate.

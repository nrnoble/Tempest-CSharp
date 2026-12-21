# Pulsar Timing Correction Implementation

Date: 2026-12-20

## A. Executive summary

Implemented the candidate correction for production Levels 33-99. The legacy
phase/countdown clock is no longer authoritative for those levels. A centralized
fixed-point oscillator now preserves the ROM signed-accumulator model and
nominal state-update cadence while Levels 17-32 and diagnostic Level 200 retain
their accepted 120/16 configured behavior.

**Disposition: CANDIDATE IMPLEMENTATION COMPLETE; AUTOMATED VALIDATION PASSED;
MANUAL ACCEPTANCE: PENDING.**

No MAME measurement was attempted. Timing conversion is documented as a
nominal ROM-derived **PROJECT TRANSLATION**, not measured arcade timing.

## B. Starting state and authority

- Branch: `master`
- Tracking branch: `origin/master`
- Starting HEAD:
  `3b1487766fca2b2b4a355a8b00b902a5648d4e4d`
- The worktree and index were already dirty, with numerous unrelated tracked
  changes and untracked files. The index was empty.
- Technical starting authority:
  `2026-12-20-pulsar-timing-root-cause-investigation-report.md`
- Accepted frozen production behavior: Levels 1-99; Level 99 terminal.
- Authorized scope: production Levels 33-99 only.
- No commit, push, stash, reset, cleanup, or staging occurred.
- No protected reference, recording, screenshot, video, or user-data file was
  modified.

## C. Changes made

### Production oscillator

Added `PulsarTimingOscillator`:

- signed accumulator initialized at `0xFF`/`-1`;
- pulse beat `$04`, `$06`, or `$08`;
- direction reversal at positive `$0F` and negative `$C1`/`-63`;
- destructive state derived directly from `PulseValue >= 0`;
- ROM-BACKED destructive pass relationships of 7/40, 5/28, and 3/20;
- 175/384 ROM passes per C# update, equivalent to nominal 27.34375 ROM passes/s
  divided by the 60 Hz fixed simulation;
- integer remainder retention, so no cumulative cadence drift.

`TempestGame.AdvancePulseClock` still runs once per active-play fixed step. It
selects the new oscillator only when the current displayed production level is
33-99 and no configured diagnostic override is active. The independent 39-tick
`productionPulseUpdatesRemaining` countdown remains only on the legacy
development/non-33-99 path and cannot control corrected production timing.

### Level-range configuration

`LevelConfiguration.ProductionPulsarPulseBeat` selects:

- Levels 33-48: `$04`
- Levels 49-64: `$06`
- Levels 65-99: `$08`

Levels 17-32 and Level 200 return no production ROM oscillator beat and retain
their configured 120/16 clock.

### Files changed by this milestone

- `src/Tempest.Game/Gameplay/PulsarTimingOscillator.cs`
- `src/Tempest.Game/Levels/LevelConfiguration.cs`
- `src/Tempest.Game/TempestGame.cs`
- `tests/Tempest.Game.Tests/PulsarTimingProductionCorrectionTests.cs`
- `AI-Logs/Prompts/2026-12-20-pulsar-timing-correction-implementation-prompt.md`
- `AI-Logs/Reports/2026-12-20-pulsar-timing-correction-implementation-report.md`

Pre-existing unrelated changes in `TempestGame.cs` were retained unchanged.

## D. Timing results

Nominal ROM durations are not direct MAME measurements. C# transition durations
alternate between adjacent integer fixed-step counts because the 27.34375 Hz
nominal cadence is fractional relative to 60 Hz.

| levels | beat | observed C# cycle | observed C# destructive | observed C# safe | nominal duration (cycle/hazard/safe) | destructive duty |
|---|---:|---:|---:|---:|---|---:|
| 17 | configured | 120 updates | 16 updates | 104 updates | 2000.000 / 266.667 / 1733.333 ms | 13.3% |
| 33-48 | `$04` | 87-88 updates | 15-16 updates | 72-73 updates | 1462.857 / 256.000 / 1206.857 ms | 17.5% |
| 49-64 | `$06` | 61-62 updates | 11 updates | 50-51 updates | 1024.000 / 182.857 / 841.143 ms | 17.9% |
| 65-99 | `$08` | 43-44 updates | 6-7 updates | 37-38 updates | 731.429 / 109.714 / 621.714 ms | 15.0% |
| 200 | configured | 120 updates | 16 updates | 104 updates | 2000.000 / 266.667 / 1733.333 ms | 13.3% |

Representative integrated diagnostic update values are 88/15/72 for Level 33,
61/11/50 for Level 49, 44/7/37 for Levels 65/81, and 120/16/104 for Levels 17/200.
Exact elapsed reporting uses the fixed-point nominal durations rather than
claiming that the rounded update counts are the oscillator itself.

## E. Regression protection and lifecycle

Added deterministic tests for:

- each beat-selection range and representative Levels 17, 33, 48, 49, 64, 65,
  81, 99, and 200;
- signed positive/negative boundary reversal and full ROM cycles;
- 7/40, 5/28, and 3/20 destructive duty;
- exact 175/384 cadence remainders after 3,840 updates;
- long-run fixed-step deterministic behavior with no phase drift;
- exact 60 Hz transition sets for cycle, destructive, and safe intervals;
- integrated `TempestGame` oscillator state at Levels 33, 49, 65, and 81;
- continuation without Pulsars;
- synchronized multiple Pulsars and one audio event per hazard entry;
- unchanged Level 17 and Level 200 120/16 behavior.

The correction does not alter Pulsar movement, damage, collision region,
identity, counts, admission, Super Zapper resolution, Tanker cargo, or
death/reconstruction code. Existing tests for those paths were rerun.

Lifecycle consequences introduced by the timing correction:

- A fresh corrected wave initializes at safe signed value `-1`; the first ROM
  pass occurs on C# update 3 and can begin a destructive interval.
- As with the legacy 33-99 clock, the shared oscillator continues while no
  Pulsars exist. New admission therefore does not restart or resynchronize it.
- Destruction, temporary absence, death freeze, reconstruction, Super Zapper,
  and cargo release do not reset the oscillator. PlayerDying continues to freeze
  the single global clock call.
- Pulsar audio retains entry-edge semantics. Its recurrence frequency changes
  to the corrected legitimate hazard-entry frequency.

## F. Validation

Executed commands used bounded VSTest blame-hang timeouts.

1. New focused timing suite:
   - `PulsarTimingProductionCorrectionTests`
   - **PASS: 27 passed, 0 failed, 0 skipped**

2. Existing focused Pulsar/lifecycle suite:
   - `PulsarBehaviorProductionTests`
   - `Level200PulsarDiagnosticTests`
   - `SimulationTests`
   - `SuperZapperTests`
   - `AudioEventTests.PulsarPulseEventOccursOncePerEntryIntoPulseWindow`
   - **PASS: 446 passed, 0 failed, 0 skipped**

3. Affected production-level regressions:
   - Levels 33, 44-48, 49-64, 65-80, and 81-99 production/cargo groups
   - **PASS: 64 passed, 0 failed, 0 skipped**

4. Fresh non-incremental Release build:
   - `dotnet build TempestCSharp.slnx --configuration Release --no-incremental --no-restore`
   - **PASS: 0 warnings, 0 errors**

5. Whitespace:
   - `git diff --check`
   - **PASS**; only existing LF/CRLF conversion warnings for unrelated tracked
     documents were emitted.

An initial wider run of all `AudioEventTests` additionally found one unrelated,
reproducible pre-existing failure:
`ExitAndApproachTransitionsPlayOnceAndBonusLifeRemainsDeferred` expected 3 lives
and observed 8. That is in the already-dirty bonus-life workstream, outside this
milestone, and was not changed or masked. The scoped Pulsar audio test passed.

No full solution suite was run because no concrete correction-specific risk
required it.

## G. Git and closeout state

- No files were staged.
- No commit or push was performed.
- Unrelated tracked modifications and untracked files remain as found.
- `CorrectedLevel7FiringTimingPilotTests.cs` was not modified.

**MANUAL ACCEPTANCE: PENDING**

## H. Manual acceptance handoff

Run from the repository root:

```powershell
# Initial observation
dotnet run --project src\Tempest.Game -- --start-level 33 --lives 20 --invincible
dotnet run --project src\Tempest.Game -- --start-level 49 --lives 20 --invincible
dotnet run --project src\Tempest.Game -- --start-level 65 --lives 20 --invincible
dotnet run --project src\Tempest.Game -- --start-level 81 --lives 20 --invincible

# Frozen behavior checks
dotnet run --project src\Tempest.Game -- --start-level 17 --lives 20 --invincible
dotnet run --project src\Tempest.Game -- --start-level 200 --lives 20 --invincible

# Final normal-gameplay acceptance
dotnet run --project src\Tempest.Game -- --start-level 65 --lives 20
dotnet run --project src\Tempest.Game -- --start-level 81 --lives 20
```

Levels 65 and 81 are the primary targets. Verify that lane changes remain
possible during safe intervals while Pulsars remain dangerous. Do not classify
the timing as arcade-faithful until Neal manually accepts it.

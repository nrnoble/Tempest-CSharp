# Level 31 Flipper/Tanker Speed-Translation Correction

Date: 2026-12-03

## Executive summary

**PASS — Level 31 Flipper/Tanker host speed corrected; ready for Neal's manual
retest.** Changed `Level31WaveSelection.MediumFlipperTankerSpeed` from `5f` to
`3.09375f`. Raw Flipper speed `$60`, Level 31 projectile speed `5`, selector
dispatch/admission, species caps, Level 15 behavior/presentation, and accepted
Levels 1–30 remain protected.

The pre-change production characterization confirmed that Tanker and
projectile each moved at 5 and the shot gained no distance. The permanent
production regression now proves the Level 31 projectile stays ahead over
successive simulation updates. Manual acceptance remains pending.

## Authority and starting state

- Task: **Level 31 candidate bug fix**. Levels 1–30 are accepted/frozen;
  Level 31 remains unaccepted.
- Followed the controlling
  [speed-translation investigation](./2026-12-03-level31-speed-translation-regression-investigation-report.md)
  and
  [selector-dispatch correction](./2026-12-03-level31-selector-dispatch-correction-report.md).
  No speed investigation, MAME, ROM, or Level 20/21 runtime measurements were
  repeated.
- Branch `master`, HEAD `87d5853412f65b584d169d0b0b5d6afaa0b662cc`,
  tracking `origin/master`; index empty. The worktree was already dirty with
  unrelated tracked work and many untracked records. The Level 31 candidate
  source/test files were already untracked. All pre-existing work was
  preserved; nothing was staged, committed, or pushed.

## Change and regression coverage

- In the pre-change production characterization, a real Level 31 Tanker fired
  through the production path. The Tanker and projectile speeds were both
  `5`, and after eight updates projectile progress was not greater than Tanker
  progress (**PASS — 1/1**).
- Changed only the Level 31 Flipper/Tanker practical host translation to
  `3.09375f`; kept `FlipperSpeedRaw = 0x60`. The accepted projectile speed
  remains `5`, yielding configured relative speed `5 - 3.09375 = 1.90625`.
- Level 31’s Pulsar deep-side speed had been aliased to the Flipper/Tanker
  constant. Made its existing effective value (`5f`) explicit so the requested
  correction does not change Pulsar movement. The Level 31 config test
  protects that value.
- Added Level 31 to the existing production Tanker/projectile lead regression.
  It asserts lead after each of eight real simulation updates. The updated
  Level 31 configuration assertions protect the raw `$60`, corrected
  translation, projectile speed, unchanged Level 29 speed `3.375`, and Level
  30 speed `3.09375`.
- Selector concurrency/ownership remains covered. Manual caps remain
  Pulsars `4`, Fuseballs `1`, Spikers `1`; Tanker cargo remains two Flippers.
  Level 31 continues using accepted Level 15 Flipper semantics and presentation.

## Validation

| Gate | Result |
|---|---|
| Pre-change Level 31 production speed/lead characterization | **PASS — 1/1** |
| Level 31 speed translation/configuration | **PASS — 1/1** |
| Production Tanker/projectile lead, including Level 31 | **PASS — 8/8** |
| Level 31 selector/admission coexistence | **PASS — 1/1** |
| Level 31 species caps | **PASS — 1/1** |
| Tanker/two-Flipper cargo and Level 15 Flipper reuse | **PASS — 1/1** |
| Level 15↔31 presentation reuse | **PASS — 1/1** |
| Level 29/30 speed regressions | **PASS — 14/14** |
| Level 30→31 progression; Level 31 terminal / Level 32 unsupported | **PASS — 1/1** |
| Global Level 31 `--invincible` support | **PASS — 1/1** |
| Accepted Level 17–28 production tests | **PASS — 126/126** |
| Protected Levels 1–16 campaign profile | **PASS — 1/1**; all 32 checkpoints and final telemetry matched |
| Protected Level 17-origin recording | **PASS** — `TEMP\GameplayRecordings\lvl-17-test.json`; 2609/2609 frames, zero remaining, `RecordingCompleted`, Level 18 `PlayerDying` |
| Combined Level 31 and Tanker projectile regressions | **PASS — 19/19** |
| Full solution suite (`--blame-hang-timeout 5m`) | **PASS — 2,252/2,252** |
| Fresh non-incremental Release build | **PASS — 0 warnings, 0 errors** |
| `git diff --check` | **PASS** |
| Interactive game / MAME | **NOT RUN**, as required |

Protected profile and recording inputs were read-only and were not regenerated
or modified.

## Files changed

- `src/Tempest.Game/Levels/Level31WaveSelection.cs` — Level 31 Flipper/Tanker
  translation corrected; Pulsar speed explicitly retained at its existing
  effective value.
- `tests/Tempest.Game.Tests/Level31ProductionTests.cs` — corrected speed,
  raw input, nearby-level speeds, and Pulsar movement assertions.
- `tests/Tempest.Game.Tests/TankerProjectileLeadTests.cs` — added Level 31 to
  production Tanker-shot lead coverage.
- `AI-Logs/Prompts/2026-12-03-level31-speed-translation-correction-prompt.md`
  — task prompt record.
- `AI-Logs/Reports/2026-12-03-level31-speed-translation-correction-report.md`
  — this report.
- `AI-Logs/Process Audits/2026-12-03-level31-speed-translation-correction-process-audit.md`
  — process audit.

## Manual handoff and disposition

Automated validation is complete. Neal's manual retest is required; Level 31
remains an unaccepted candidate. Run:

```powershell
dotnet run --project src\Tempest.Game -- --start-level 31 --lives 10
dotnet run --project src\Tempest.Game -- --start-level 31 --lives 10 --invincible
dotnet run --project src\Tempest.Game -- --start-level 30 --lives 10
```

Confirm mixed-species admission, practical Tanker and below-rim Flipper climb,
clear Tanker projectile lead, preserved Level 15 Flipper behavior, unchanged
caps/cargo, wave completion, and Level 31 terminal behavior. Manual acceptance
is **PENDING**. Nothing was staged, committed, or pushed.

LEVEL 31 SPEED TRANSLATION CORRECTED — READY FOR MANUAL RETEST

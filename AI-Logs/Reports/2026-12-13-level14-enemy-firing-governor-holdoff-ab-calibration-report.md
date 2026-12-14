# Level 14 Enemy-Firing Governor and Holdoff A/B Calibration

Date: 2026-12-13

## Disposition

**DEVELOPMENT DIAGNOSTIC READY; MANUAL MAME CALIBRATION PENDING**

No candidate has been promoted to production gameplay.

## Starting Git State

- Branch: `master`
- HEAD: `b513df6eddf85a5df3085ae9fda4f03277ac5b26`
- Existing `.gitignore` modification and unrelated untracked `AI-Logs`, `.cursor`,
  screenshots, and TestResults content were preserved.
- No staging, commit, or push was performed.

## Controlling Evidence

- `2026-12-13-global-enemy-shot-firing-rom-investigation-report.md`
- `2026-12-13-atari-csharp-core-timebase-enemy-shot-holdoff-investigation-report.md`
- `2026-12-13-atari-state04-cadence-runtime-reconciliation-report.md`

The cadence reconciliation is controlling: 27.34375 Hz is nominal only, and the
1.536-second value is a DEVELOPMENT-ONLY nominal gate candidate, not arcade truth.

## Implementation

The opt-in CLI mode is:

- `--level14-rom-enemy-firing`
- `--level14-enemy-shot-holdoff-ms <value>`

The mode is valid only with direct `--level 14` or `--start-level 14` startup.
It is rejected during file playback, because diagnostic startup metadata restores
from the recording itself.

The default holdoff is 683.333 ms, quantized to 41 C# fixed updates. The nominal
1536-ms candidate quantizes to 92 updates with an effective value of 1533.333 ms.
Quantization uses the existing 60-fixed-update-second convention.

The diagnostic uses exact byte thresholds:

| Active shots | Threshold |
|---:|---:|
| 0 | `$00` |
| 1 | `$E0` |
| 2 | `$F0` |
| 3 | `$FA` |

The production Level 14 branch remains unchanged when the flag is absent.
The diagnostic currently routes Tankers only. Existing Flipper and Spiker movement,
life-cycle, and firing behavior remain unchanged.

### Governor Semantics

- A first eligible Tanker shot does not require a prior recharge to expire.
- Successful shots reload the per-Tanker recharge.
- A 41-update reload follows 42 eligible C# pass attempts under DEC/BPL-shaped
  countdown semantics.
- Random failures leave the Tanker immediately ready to retry on a later eligible pass.
- Full three-shot capacity prevents projectile creation without consuming recharge.
- Repeat shots emerge from recharge, eligibility, active-shot threshold, and capacity.
- No finite Tanker ammunition is used by the diagnostic repeat-firing path.
- The shared active `EnemyBullet` collection determines probability pressure and capacity.

## Recording and Playback

Gameplay startup metadata now stores:

- Level 14 diagnostic enabled/disabled;
- requested holdoff milliseconds;
- effective fixed-step holdoff updates.

Production recordings omit or preserve the default false metadata appropriately.
Diagnostic playback restores the startup metadata and rejects direct conflicting
diagnostic CLI timing arguments.

## Files Changed

- `src/Tempest.Game/Debug/DebugController.cs`
- `src/Tempest.Game/Debug/GameplayRecordingFile.cs`
- `src/Tempest.Game/Debug/GameplayStartupConfiguration.cs`
- `src/Tempest.Game/Gameplay/Tanker.cs`
- `src/Tempest.Game/Program.cs`
- `src/Tempest.Game/TempestGame.cs`
- `tests/Tempest.Game.Tests/Level14ProductionTests.cs`
- `AI-Logs/Prompts/2026-12-13-level14-enemy-firing-governor-holdoff-ab-calibration-prompt.md`
- `AI-Logs/Reports/2026-12-13-level14-enemy-firing-governor-holdoff-ab-calibration-report.md`

## Validation

- Focused Level 14 tests: PASS, 20/20.
- Level 13-15 and recording/playback focused tests: PASS, 140/140.
- Full solution test suite: PASS, 2721/2721.
- Fresh Release solution build: PASS, 0 warnings and 0 errors.
- `git diff --check`: PASS.

Coverage includes parser quantization, invalid/other-level rejection,
first-shot-ready behavior, 42-pass recharge semantics, exact thresholds,
three-shot capacity, failed-random-no-reload, telemetry, and recording round-trip.

## Manual Commands

Existing production control:

```text
dotnet run --project src\Tempest.Game\Tempest.Game.csproj -- --start-level 14
```

ROM governor plus 683.333-ms/41-update candidate:

```text
dotnet run --project src\Tempest.Game\Tempest.Game.csproj -- --start-level 14 --level14-rom-enemy-firing --level14-enemy-shot-holdoff-ms 683.333
```

ROM governor plus 1536-ms nominal candidate:

```text
dotnet run --project src\Tempest.Game\Tempest.Game.csproj -- --start-level 14 --level14-rom-enemy-firing --level14-enemy-shot-holdoff-ms 1536
```

## Manual Acceptance

MANUAL MAME CALIBRATION PENDING.

Neal should compare initial-shot frequency, second-shot frequency and apparent delay,
second-shot depth, late-wave repeat notices, shared shot pressure, and sparse/unnatural
feel. Do not promote any candidate until manual comparison is complete.

## Final Git State

No files were staged, committed, or pushed. Existing unrelated local changes remain
untouched.

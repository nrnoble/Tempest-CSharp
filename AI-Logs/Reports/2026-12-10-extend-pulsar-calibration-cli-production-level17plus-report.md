# Extend Pulsar Calibration CLI Overrides to All Production Levels 17+

## Executive summary

**Candidate implementation: PASS. Automated validation: PASS. Manual acceptance:
PENDING.**

The three existing Pulsar development diagnostics now accept production direct
starts at Levels 17-99 and development Level 200. Omitted options preserve
current production behavior: Levels 17-32 retain the 120/16 typed policy,
Levels 33-99 retain their existing legacy Pulsar timing, and Level 200 retains
its 120/16 diagnostic baseline. The override lifetime is the live session:
supplied values remain active through natural progression.

## Starting state and authority

- Branch: `master`, tracking `origin/master`.
- The working tree was already dirty; unrelated `.gitignore`, `.cursor/`,
  screenshots, existing Pulsar source changes, and prior AI-Logs were preserved.
- Starting scope: 17-99 production direct starts plus Level 200.
- No ROM/MAME timing research was used.
- No staging, commit, or push was performed.

## Clarified intent

The previous Level-200-only parser restriction came from the prior Level 200
diagnostic implementation and was not the intended scope. These options are
development diagnostics for isolating cycle, hazard, and playback-rate behavior
on production levels. They must not promote Level 17-32 timing into Levels
33-99 or alter enemy/wave configuration.

## Compatibility audit

- Levels 17-32 consume `PulsarBehaviorConfiguration.ProductionLevels17To32`
  with 120 cycle updates and 16 hazard updates.
- Level 200 also consumes the accepted 120/16 typed diagnostic configuration.
- Levels 33-99 currently use the legacy shared pulse clock in `TempestGame`
  with a 181-update cycle and 39-update pulse interval when no override is
  supplied.
- `--level N` and `--start-level N` both reach the same supported production
  Level 17-99 direct-start configurations; the existing mutual-exclusion rule
  remains unchanged.

The override implementation therefore uses typed behavior for 17-32/200 and
the existing legacy clock for 33-99. Supplying a cycle or hazard override
engages the fixed-step override clock for that session; omitted options leave
the legacy clock unchanged.

## Override lifetime

Runtime overrides are stored on `TempestGame` startup and remain active across
fresh waves and natural progression. This is the diagnostic session lifetime,
not a mutation of immutable level configuration objects.

## Implementation

- Generalized Pulsar parser compatibility and structural validation for
  production Levels 17-99 and Level 200.
- Added level-family default cycle/hazard resolution for 17-32, 33-99, and 200.
- Generalized startup validation, runtime resolution, startup diagnostics, and
  help text.
- Preserved `--level` and `--start-level` mutual exclusion and playback override
  rejection.
- Extended recording metadata to persist effective overrides for production
  Levels 17-99 and the existing Level 200 metadata behavior.
- Restored recorded overrides in visible/headless playback; playback remains
  owned by recording metadata.
- Kept audio initialization silent in headless playback through the existing
  silent-audio architecture.

## Files changed

- `src/Tempest.Game/Debug/DebugController.cs`
- `src/Tempest.Game/Debug/GameplayStartupConfiguration.cs`
- `src/Tempest.Game/Debug/GameplayRecordingFile.cs`
- `src/Tempest.Game/Debug/HeadlessGameplayPlaybackCli.cs`
- `src/Tempest.Game/TempestGame.cs`
- `src/Tempest.Game/Program.cs`
- `tests/Tempest.Game.Tests/DebugControllerTests.cs`
- `tests/Tempest.Game.Tests/GameplayRecordingTests.cs`
- `tests/Tempest.Game.Tests/Level200PulsarDiagnosticTests.cs`
- `tests/Tempest.Game.Tests/PulsarBehaviorProductionTests.cs`
- `README.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`

Prompt: `AI-Logs/Prompts/2026-12-10-extend-pulsar-calibration-cli-production-level17plus-prompt.md`

## Validation

- **PASS** — focused parser, recording, and production Pulsar gate: 227/227.
- **PASS** — full solution test suite: 2711/2711.
- **PASS** — fresh non-incremental Release build: 0 warnings, 0 errors.
- **PASS** — `git diff --check`.

## Manual acceptance

**PASS.** Neal subsequently manually tested the Level 17+ diagnostic CLI
extension and reported `This passes manual testing`. The accepted capability
includes production direct starts at Levels 17-99 and development Level 200,
while omitted options preserve existing production defaults.

Suggested commands:

```powershell
dotnet run --project src\Tempest.Game -- --start-level 17 --lives 20 --pulsar-cycle-ms 1500
dotnet run --project src\Tempest.Game -- --start-level 33 --lives 20 --pulsar-hazard-ms 400
dotnet run --project src\Tempest.Game -- --start-level 65 --lives 20 --pulsar-cycle-ms 2000 --pulsar-hazard-ms 266.667
dotnet run --project src\Tempest.Game -- --start-level 81 --lives 20 --pulsar-audio-rate 1.2
dotnet run --project src\Tempest.Game -- --start-level 99 --lives 20 --pulsar-cycle-ms 1500 --pulsar-hazard-ms 266.667 --pulsar-audio-rate 1
dotnet run --project src\Tempest.Game -- --start-level 200 --lives 20 --pulsar-cycle-ms 2000 --pulsar-hazard-ms 266.667 --pulsar-audio-rate 1
```

VS Code Copilot did not launch the interactive game for manual acceptance.

## Git disposition

No staging, commit, or push was performed. Existing dirty and untracked content
was not cleaned or absorbed.

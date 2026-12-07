# Levels 49-64 Combined Production Implementation Report

## Executive summary

Levels 49-64 are implemented as one bounded production candidate. They use
range-based supply and wave selection, the existing typed cargo/identity path,
first-cycle shape and Flipper programs, cycle-four presentation colors, and
natural/direct progression through Level 64. Level 65 remains unsupported.

The candidate is mechanically validated, but Neal's manual gameplay and visual
acceptance is pending. No interactive game was launched, and no files were
staged, committed, or pushed.

## Starting state and authority

- Branch: `master`, tracking `origin/master`.
- Starting HEAD: `c4905ede1ca8f59360244115d147e3e8f3f57724`.
- The index was clean. Pre-existing work included a modified `.gitignore`,
untracked `.cursor/`, workspace-normalization AI-Logs, investigation AI-Logs,
and `tests/Tempest.Game.Tests/TestResults/`; these were preserved.
- Read the Levels 49-64 investigation report and paired prompt, the accepted
  Levels 44-48 implementation/closeout, and the applicable project behavior,
  compatibility, testing, and AI-Logs instructions.
- The investigation settled the requested supplies, species parameters, and
  Spiker speed. It did not establish fixed whole-wave composition or
  re-prove new-cycle cargo. No further ROM investigation was performed.
- Used only the five explicitly authorized Neal-supplied screenshots
  (`MAME-0029.png` through `MAME-0033.png`) as color references. No ROM palette
  investigation or unrelated visual-asset inspection was performed.

## Implementation

### Wave configuration

`Level49Through64WaveSelection` provides base supply `displayedLevel - 18`,
the existing ROM-equivalent Hard adjustment, the per-species maxima/minima,
and the `$D0 -> 1.5f` Spiker speed translation. Hard supply uses
`n + (n >> 3) + ((n >> 2) & 1)`.

| Level | Base/medium | Hard |
|---:|---:|---:|
| 49 | 31 | 35 |
| 50 | 32 | 36 |
| 51 | 33 | 37 |
| 52 | 34 | 38 |
| 53 | 35 | 39 |
| 54 | 36 | 41 |
| 55 | 37 | 42 |
| 56 | 38 | 43 |
| 57 | 39 | 44 |
| 58 | 40 | 45 |
| 59 | 41 | 46 |
| 60 | 42 | 47 |
| 61 | 43 | 48 |
| 62 | 44 | 50 |
| 63 | 45 | 51 |
| 64 | 46 | 52 |

Shared maxima are Tankers 3, Flippers 5, Pulsars 3, Fuseballs 3, and Spikers 1.
Minimum/admission values are Tankers 1, Flippers 0, Pulsars 1, Fuseballs 1,
and Spikers 1. These remain independent of the aggregate admission limit and
are not treated as final wave totals.

New levels route through the existing typed cargo selector and identity
accounting. The existing homogeneous typed cargo vector (Flipper, Pulsar, or
Fuseball) is reused; no new species, mixed-pair behavior, probability model,
or fixed whole-wave composition was added. Exact new-cycle composition/cargo
equivalence remains unresolved as recorded by the investigation; implementation
does not claim exact ROM composition equivalence.

### Spikers and accepted behavior

Levels 49-64 use raw speed `$D0` and the established C# translation `1.5f`.
Levels 44-48 retain `$D8 -> 1.5625f`; Level 43 configuration and behavior were
not changed. The new configurations select the existing continuous-growth,
destruction-interruption, and surviving return/new-lane policies. The existing
per-cycle starting-spike-height helper is used instead of inheriting Level 44's
fixed starting height, preserving the established cycle pattern.

### Repeating shape cycle and presentation

Each displayed level reuses its corresponding first-cycle definition, canonical
shape identity, lane/player setup, spawn lanes, Flipper pivot metadata, and
below-rim Flipper program. No geometry or projection recalibration was added.
The production repeated-shape regression now exercises all supported repeats
through Level 64, including tube, player, Flipper, and Spike output.

The supplied screenshot colors are implemented as Neal-supplied visual
evidence / project translation, not ROM-backed palette data:

- cyan tube; blue lane highlight;
- green Flippers; magenta Pulsars; red Tankers;
- red score, cyan level HUD, blue reserve lives, yellow Eggs.

Pulsar body rendering remains white while pulsing. Player-shot colors resolve
to the existing previous-cycle palette; enemy-shot rendering was not changed.
No accepted HUD, geometry, projection, or placement calibration was changed.

### Progression and bounds

Natural progression connects Level 48 through each Level 49-64, direct startup
supports every level in the range, and Level 64 is terminal. Level 65 remains
unsupported by production configuration, direct startup, and CLI parsing.

## Changed files

Production:

- `src/Tempest.Game/Gameplay/Tanker.cs`
- `src/Tempest.Game/Levels/Level39Through43WaveSelection.cs`
- `src/Tempest.Game/Levels/Level44Through48WaveSelection.cs`
- `src/Tempest.Game/Levels/Level49Through64WaveSelection.cs` (new)
- `src/Tempest.Game/Levels/LevelConfiguration.cs`
- `src/Tempest.Game/Levels/LevelPolicyValidator.cs`
- `src/Tempest.Game/Levels/LevelProgression.cs`
- `src/Tempest.Game/Rendering/AtariHudVector.cs`
- `src/Tempest.Game/Rendering/CyclePaletteResolver.cs`
- `src/Tempest.Game/Rendering/VectorRenderer.cs`
- `src/Tempest.Game/TempestGame.cs`

Tests:

- `tests/Tempest.Game.Tests/DebugControllerTests.cs`
- `tests/Tempest.Game.Tests/DirectLevelStartupTests.cs`
- `tests/Tempest.Game.Tests/InputDiagnosticTests.cs`
- `tests/Tempest.Game.Tests/InvincibleDiagnosticsTests.cs`
- `tests/Tempest.Game.Tests/Level12ProductionTests.cs`
- `tests/Tempest.Game.Tests/Level13ProductionTests.cs`
- `tests/Tempest.Game.Tests/Level15TubeCandidateTests.cs`
- `tests/Tempest.Game.Tests/Level20ProductionTests.cs`
- `tests/Tempest.Game.Tests/Level21ProductionTests.cs`
- `tests/Tempest.Game.Tests/Level22ProductionTests.cs`
- `tests/Tempest.Game.Tests/Level23ProductionTests.cs`
- `tests/Tempest.Game.Tests/Level24ProductionTests.cs`
- `tests/Tempest.Game.Tests/Level25ProductionTests.cs`
- `tests/Tempest.Game.Tests/Level26ProductionTests.cs`
- `tests/Tempest.Game.Tests/Level27ProductionTests.cs`
- `tests/Tempest.Game.Tests/Level28ProductionTests.cs`
- `tests/Tempest.Game.Tests/Level29ProductionTests.cs`
- `tests/Tempest.Game.Tests/Level30ProductionTests.cs`
- `tests/Tempest.Game.Tests/Level31ProductionTests.cs`
- `tests/Tempest.Game.Tests/Level32ProductionTests.cs`
- `tests/Tempest.Game.Tests/Level33ProductionTests.cs`
- `tests/Tempest.Game.Tests/Level34ProductionTests.cs`
- `tests/Tempest.Game.Tests/Level35ProductionTests.cs`
- `tests/Tempest.Game.Tests/Level36Through38ProductionTests.cs`
- `tests/Tempest.Game.Tests/Level39Through43ProductionTests.cs`
- `tests/Tempest.Game.Tests/Level44Through48ProductionTests.cs`
- `tests/Tempest.Game.Tests/Level49Through64ProductionTests.cs` (new)
- `tests/Tempest.Game.Tests/LevelConfigurationTests.cs`
- `tests/Tempest.Game.Tests/LevelPolicyValidatorTests.cs`
- `tests/Tempest.Game.Tests/RomPresentationMetadataTests.cs`

Records:

- `AI-Logs/Prompts/2026-12-07-level49-64-combined-production-implementation-prompt.md`
- `AI-Logs/Reports/2026-12-07-level49-64-combined-production-implementation-report.md`

## Validation

- Focused Levels 49-64 configuration/presentation tests: **PASS**, 7 passed.
- Repeated-shape, Levels 44-48, Levels 49-64, and production-policy tests:
  **PASS**, 76 passed.
- Startup, policy, campaign-profile, and Levels 39-43 wave regressions:
  **PASS**, 91 passed.
- Composition/accounting checks exercised the new selector's per-species cap
  and aggregate-admission behavior, typed cargo species, and the existing
  full-suite cargo/identity safeguards. No fixed whole-wave species totals
  were asserted.
- Complete test suite, including the accepted `lvl1-16` campaign-profile
  playback: **PASS**, 2,510 passed, 0 failed, 0 skipped.
- Non-incremental Release solution build:
  **PASS**, 0 warnings, 0 errors.
- `git diff --check`: **PASS**.

During iteration, the first full suite run failed 16 tests. It exposed stale
Level 49 terminal expectations and the new range inheriting Level 44's
starting-Spike presence, which broke repeated-shape output for the first three
shapes. These were corrected by moving unsupported-boundary assertions to
Level 65 and using the existing displayed-level spike-height cycle helper.
Subsequent focused tests and the complete suite passed. Intermediate compile
errors from an unavailable `Color.Cyan` member and a misplaced local reference
were also corrected before successful builds.

## Manual acceptance and Git disposition

Manual gameplay and visual acceptance remain **PENDING**. VS Code Copilot did
not launch Tempest. Neal can start each level individually with:

```powershell
dotnet run --project src\Tempest.Game -- --start-level 49
dotnet run --project src\Tempest.Game -- --start-level 50
dotnet run --project src\Tempest.Game -- --start-level 51
dotnet run --project src\Tempest.Game -- --start-level 52
dotnet run --project src\Tempest.Game -- --start-level 53
dotnet run --project src\Tempest.Game -- --start-level 54
dotnet run --project src\Tempest.Game -- --start-level 55
dotnet run --project src\Tempest.Game -- --start-level 56
dotnet run --project src\Tempest.Game -- --start-level 57
dotnet run --project src\Tempest.Game -- --start-level 58
dotnet run --project src\Tempest.Game -- --start-level 59
dotnet run --project src\Tempest.Game -- --start-level 60
dotnet run --project src\Tempest.Game -- --start-level 61
dotnet run --project src\Tempest.Game -- --start-level 62
dotnet run --project src\Tempest.Game -- --start-level 63
dotnet run --project src\Tempest.Game -- --start-level 64
```

Final disposition: **candidate only**, Level 65 unsupported, no stage/commit/
push. The index remains clean; HEAD is unchanged. Pre-existing local changes
and untracked material listed above remain preserved.

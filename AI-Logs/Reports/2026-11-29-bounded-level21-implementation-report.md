# Bounded Level 21 Implementation Report

Date: 2026-11-29

Prompt:
- `AI-Logs/Prompts/2026-11-29-bounded-level21-implementation-prompt.md`

Investigation authority:
- `AI-Logs/Reports/2026-11-29-fresh-level21-rom-configuration-investigation-report.md`

## Scope

Implemented displayed Level 21 as a bounded production configuration while
preserving accepted Levels 1-20 behavior and leaving Level 22+ unsupported.

## Implementation

- Added `Level21WaveSelection` with the established ROM-backed medium/default
  composition and parameter values.
- Added `LevelConfiguration.Level21Production`:
  - displayed/effective level 21
  - Board 4
  - palette index 1
  - canonical Level 5 / Shape 5 definition
  - ordinary supply 24
  - seven-record physical envelope
  - Egg/admission values 4 active, 4 maximum, 2 approaching, 50-tick reserve
- Added natural Level 20 -> ExitZoom -> Level 21 -> Level 21 terminal progression.
- Added direct production startup for `--level 21` and `--start-level 21`.
- Added Level 21 terminal rejection for unsupported Level 22+ startup.
- Reused accepted Flipper, Tanker, Spiker, Pulsar, Egg, Spike, firing,
  cargo, ledger, reconstruction, and completion architecture.
- Configured the accepted Level 21 `$53` Spike-sensitive Flipper program,
  `$94` Flipper/Tanker speed, `$D0` Spiker speed, `$D8` starting Spikes,
  `$A0` Pulsar threshold, pulse/flip values, and medium firing holdoff/capacity.
- Reused canonical Shape 5 projection/model frame and added Level 5 <-> Level 21
  effective-output equivalence coverage.

## Non-Blocking Project Translations

- Mapped ROM-cracked `$94` magnitude mechanically to C# 3.375.
- Mapped Pulsar threshold `$A0` through the accepted host-height seam.
- Used the established C# 3.375 deep-side ratio candidate.
- Used the existing enemy-shot raw-speed convention of 3 host units.
- Used the existing raw `$14` holdoff-to-20-tick C# translation.

## Fundamental Regression Status

No fundamental actor regression was observed. The accepted actor families were
reused, and the implementation was configuration/integration work.

The fail-fast stability gate did not identify an existing architecture
incompatibility. Initial failures were stale terminal/presentation assertions
and were corrected in tests.

## Changed Files

Primary implementation:
- `src/Tempest.Game/Levels/Level21WaveSelection.cs`
- `src/Tempest.Game/Levels/LevelConfiguration.cs`
- `src/Tempest.Game/Levels/LevelProgression.cs`
- `src/Tempest.Game/TempestGame.cs`
- `src/Tempest.Game/Gameplay/Tanker.cs`
- `src/Tempest.Game/Levels/RomPresentationMetadata.cs`
- `src/Tempest.Game/Rendering/AtariPresentationAdapter.cs`

Focused coverage:
- `tests/Tempest.Game.Tests/Level21ProductionTests.cs`
- repeated-shape, direct-start, progression, recording, and presentation assertions
  were updated in directly related existing test files.

## Validation

PASS:
- focused Level 20/21 configuration tests: 14 passed
- expanded production/progression/campaign-profile/start-level tests: 282 passed
- full solution test suite: 2,136 passed, 0 failed
- fresh non-incremental Release build: succeeded with 0 warnings and 0 errors
- `git diff --check`: passed

Accepted recordings and profiles were not regenerated or modified.

## Process Convergence

Level 21 implementation converged on the existing production architecture with
zero additional behavior or lifecycle requirements.

**LEVEL 21 STABLE FOR MANUAL TESTING**

Manual acceptance remains pending.

Recommended direct startup:

```text
dotnet run --project src\Tempest.Game -- --start-level 21 --lives 10
```

Recommended natural transition:

```text
dotnet run --project src\Tempest.Game -- --start-level 20 --lives 10
```

No game process was launched. No files were staged, committed, or pushed.

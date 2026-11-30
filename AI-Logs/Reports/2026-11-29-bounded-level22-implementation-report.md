# Bounded Level 22 Implementation Report

Date: 2026-11-29

Prompt:
- `AI-Logs/Prompts/2026-11-29-bounded-level22-implementation-prompt.md`

Investigation authority:
- `AI-Logs/Reports/2026-11-29-fresh-level22-rom-configuration-investigation-report.md`
- `AI-Logs/Reports/2026-11-29-level22-tanker-cargo-encoding-investigation-1-report.md`
- `AI-Logs/Reports/2026-11-29-level22-tanker-cargo-encoding-investigation-2-report.md`

## Scope

Implemented displayed Level 22 as a bounded production configuration while
preserving accepted Levels 1-21 behavior and leaving Level 23+ unsupported.

## Cargo Authority

Cargo Investigation 2 is the controlling Level 22 cargo authority. The actual
Rev.2 table result is:

```text
tanker_load = [$01,$01,$01,$01]
```

The earlier `[$01,$01,$03,$03]` result is rejected as a wrong table-range
interpretation. Level 22 Tankers carry two Flippers; no Pulsar or Fuseball
Tanker cargo is active.

## Implementation

- Added `Level22WaveSelection` with the verified ROM-backed Level 22 medium
  values and mixed fixed/variable minimum/maximum selector semantics.
- Added `LevelConfiguration.Level22Production`:
  - displayed/effective level 22
  - cycle-local position 5
  - Board 5
  - cycle-1 palette
  - canonical Shape 6 / Level 6 definition
  - supply 25 and seven-record physical envelope
  - Egg/admission values: 4 initial, 4 maximum, 2 approaching, 50-tick reserve
    and hatch intervals, lanes 0-15, directions +1/-1
- Added natural Level 21 -> ExitZoom -> Level 22 Approach -> Level 22 Playing
  progression and direct startup through the production chain.
- Made Level 22 terminal and retained Level 23+ rejection.
- Reused the accepted Flipper, Tanker, Spiker, Pulsar, Fuseball, Egg,
  persistent Spike, firing, collision, ledger, reconstruction, completion,
  Super Zapper, rim-lifecycle, presentation, and deterministic architecture.
- Configured the accepted `$0B` Flipper program, `$94` 3.375 speed, `$D8`
  Spiker speed, `$D4` starting Spike payload, `$A0` Pulsar threshold,
  `$04` pulse beat, `$14` flip rate, medium Pulsar firing disabled, and the
  accepted medium firing values.
- Integrated one eligible ordinary Fuseball under the existing shared
  Fuseball actor/lifecycle. Fuseballs are not Tanker cargo.
- Extended the ROM tube/palette/canonical-presentation boundary through
  Level 22 and reused canonical Shape 6/Level 6 production presentation.
- Added Level 6 <-> Level 22 actual-production-renderer output coverage.

## Fundamental Regression Status

No Level 22 fundamental actor regression was observed. The implementation
converged on configuration and integration of existing actors.

## Changed Files

Primary implementation:
- `src/Tempest.Game/Levels/Level22WaveSelection.cs`
- `src/Tempest.Game/Levels/LevelConfiguration.cs`
- `src/Tempest.Game/Levels/LevelProgression.cs`
- `src/Tempest.Game/Levels/RomPresentationMetadata.cs`
- `src/Tempest.Game/Rendering/AtariPresentationAdapter.cs`
- `src/Tempest.Game/TempestGame.cs`

Focused coverage:
- `tests/Tempest.Game.Tests/Level22ProductionTests.cs`
- directly related Level 20/21, startup, progression, recording, and
  presentation boundary assertions.

## Validation

PASS:
- Level 22 focused configuration/integration tests: 7 passed
- Level 19-22 repeated-shape and frozen production tests: 34 passed
- campaign/profile/Level 17 coverage: 24 passed
- full solution suite: 2145 passed, 0 failed
- fresh non-incremental Release build: succeeded with 0 warnings and 0 errors
- `git diff --check`: passed

Repeated-shape actual-production-output coverage:
- Level 6 <-> Level 22 passed.
- Generic repeated production presentation coverage passed in the suite.

Accepted recordings and profiles were not regenerated or modified.

## Process Convergence

Level 22 implementation converged with no additional enemy lifecycle or
fundamental behavior requirements. The Tanker cargo blocker was closed by
Investigation 2 and was represented by the existing two-Flipper cargo route.

**LEVEL 22 STABLE FOR MANUAL TESTING**

Manual acceptance remains pending.

Recommended direct startup:

```text
dotnet run --project src\Tempest.Game -- --start-level 22 --lives 10
```

Recommended natural transition:

```text
dotnet run --project src\Tempest.Game -- --start-level 21 --lives 10
```

No game process was launched. No files were staged, committed, or pushed.

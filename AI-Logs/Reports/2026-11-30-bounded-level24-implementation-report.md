# Bounded Level 24 Implementation Report

Date: 2026-11-30
Slug: bounded-level24-implementation

## Disposition

**LEVEL 24 STABLE FOR MANUAL TESTING**

The implementation is complete and automated validation is passing. Manual
gameplay acceptance remains pending until Neal explicitly accepts Level 24.

## Scope

Implemented displayed Level 24 using the Level 24 ROM/configuration investigation
as immediate authority. The work reused the accepted 1-23 actor, ledger,
admission, firing, completion, rendering, and deterministic-simulation
architecture.

The implementation is configured as:

- Displayed level: 24
- Effective ROM parameter level: `$18`
- Cycle-local position: 7
- Canonical tube: Shape 8 / accepted Level 8
- Board: 7
- Palette: cycle 1
- Terminal Level 24; Level 25 remains unsupported

## Level 24 Values

- Ordinary supply: 27
- Physical envelope: 7
- Initial/maximum active Eggs: 4
- Maximum approaching Eggs: 2
- Reserve release: 50 ticks
- Hatch selection: 50 ticks
- Spawn lanes: 0-15
- Egg direction sequence: `+1,-1`

Species ranges:

- Flipper: 0-5 ordinary, excluded while minimum is zero
- Tanker: 1-1
- Spiker: 1-2
- Pulsar: 2-2
- Fuseball: 1-1

Tanker cargo remains the fixed `$01` pair of two Flippers.

## Speed and Actor Authority

- Ordinary Flipper movement remains the accepted `$19` constant-flip route,
  but ordinary Level 24 Flippers are excluded by the zero minimum.
- Level 24 Flipper/Tanker raw speed is `$9A`, host speed 3.1875.
- Spiker raw speed is `$D0`, host speed 1.5.
- Starting Spike raw state is `$C8`, translated by the accepted C# formula to
  approximately 71.42857.
- Pulsar threshold is `$A0`, pulse beat `$04`, flip rate `$28`; fixed Pulsar
  movement is 1.375 and the medium/default firing policy remains disabled.
- Fuseball uses the existing ordinary actor fundamentals. Raw `$40/$C0`
  remains a partial, non-blocking translation; no new Fuseball behavior was
  invented.

Firing uses the medium/default 20-tick holdoff, three simultaneous enemy-shot
slots, and the existing +3 depth-units/tick enemy-shot speed translation.

## Presentation

Level 24 reuses the accepted Level 8 production definition, calibration,
projection, model-frame mapping, and cycle-palette presentation. The repeated
shape safeguard now enrolls Level 8 / Level 24 and the production renderer
dispatches repeated Shape 8 presentation through the canonical owner.

The 8↔24 captured production-output comparison passes.

## Changed Files

Production:

- `src/Tempest.Game/Levels/Level24WaveSelection.cs`
- `src/Tempest.Game/Levels/LevelConfiguration.cs`
- `src/Tempest.Game/Levels/LevelProgression.cs`
- `src/Tempest.Game/Levels/RomPresentationMetadata.cs`
- `src/Tempest.Game/Rendering/AtariPresentationAdapter.cs`
- `src/Tempest.Game/Rendering/VectorRenderer.cs`
- `src/Tempest.Game/TempestGame.cs`

Tests and boundary updates:

- `tests/Tempest.Game.Tests/Level24ProductionTests.cs`
- Related direct-start, progression, metadata, and terminal-boundary tests

## Fundamental Regression Status

No fundamental actor regression was found. Level 24 uses the existing actor
lifecycles and shared ledger/admission contracts. The frozen Level 22
discrepancy remains untouched.

## Validation

- Level 24 focused tests: PASS
- Level 24 / frozen Level 23 / direct-start / repeated-shape gate: PASS
- Full test suite: PASS, 2163 passed, 0 failed
- Fresh non-incremental Release build: PASS, 0 warnings, 0 errors
- `git diff --check`: PASS

## Workflow Convergence

- `READY FOR BOUNDED LEVEL 24 IMPLEMENTATION`: satisfied
- `LEVEL 24 WORKFLOW CONVERGING`: satisfied
- No additional ROM investigation was required
- No source, tests, or protected reference material was modified outside the
  bounded implementation and current boundary updates
- No files were staged, committed, or pushed

## Manual Acceptance Handoff

Direct Level 24 startup:

```text
dotnet run --project src\Tempest.Game -- --start-level 24 --lives 10
```

Natural Level 23 to Level 24 transition:

```text
dotnet run --project src\Tempest.Game -- --start-level 23 --lives 10
```

Neutral acceptance focus:

- Canonical Shape 8 / Level 8 tube presentation
- Cycle palette
- Normal Level 23→24 transition
- No ordinary original Flippers
- One Tanker with two-Flipper cargo
- Normal Spikers
- Exactly two Pulsars
- One ordinary Fuseball
- Pulsars do not fire at medium/default
- Natural firing pressure and completable wave
- Level 24 terminal; Level 25 unsupported
- No regression in Levels 1-23

Manual gameplay acceptance is pending.

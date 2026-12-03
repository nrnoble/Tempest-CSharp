# Tempest Bounded Level 30 Implementation Report

Date: 2026-12-02

## Executive summary

**CANDIDATE IMPLEMENTATION COMPLETE - automated validation passed; manual
acceptance remains pending.** Level 30 production now exists, Level 31 remains
unsupported, and Levels 1-29 remain the frozen compatibility baseline except
for the authorized Level 29 to 30 progression boundary.

No MAME debugging, interactive-game launch, Flipper ROM behavior
investigation, Pulsar behavior investigation, or Fuseball behavior
investigation was performed.

## Starting state

- Accepted production: Levels 1-29.
- Terminal supported level: Level 29.
- Starting branch: `master`.
- Starting HEAD and `origin/master`: `cb63e8ff3b239683b789f7b76d2e9110de641de3`.
- Pre-existing tracked `.github/copilot-instructions.md` modification was
  preserved and excluded.
- Existing untracked AI-Logs, reference, MAME, TEMP/private, and local artifacts
  were preserved and excluded.

## Level 30 configuration sheet

| Field | Level 30 value | Authority/source | Existing C# representation | Evidence classification |
|---|---|---|---|---|
| Displayed/effective level | 30 | Local ROM table and effective-level convention | `Level30Production`, effective override 30 | ROM-BACKED DATA |
| Progression index | 29 | Production chain | `ProgressionIndex` | PROJECT DECISION |
| Canonical presentation | Level 14, shape row 15 | 27-32 canonical repeat | `Level14Production.Definition` | ACCEPTED REPEATED BEHAVIOR |
| Palette | Cycle 1, palette index 1 | 16-level ROM palette cycle | `PaletteIndex=1` | ROM-BACKED DATA |
| Ordinary supply | 29 | `wave_enemies` effective level range 28-30 | `OrdinaryEnemySupply` | ROM-BACKED DATA |
| Physical enemy slots | 7 | `max_enm=$06` | `MaximumPhysicalEnemySlots` | ROM-BACKED DATA |
| Flippers | 0-5; ordinary selection disabled | `min/max_flippers` and existing policy | `Minimum/MaximumFlippers` | ROM-BACKED DATA |
| Tankers | 1-2 | Effective Level 30 ROM row | `Minimum/MaximumTankers` | ROM-BACKED DATA |
| Spikers | 1-1 | Effective Level 30 ROM row | `Minimum/MaximumSpikers` | ROM-BACKED DATA |
| Pulsars | 1-3 | Minimum from Level 30 ROM row; maximum manually verified | `Minimum/MaximumPulsars` | ROM-BACKED DATA / NEAL MANUAL MAME VERIFICATION |
| Fuseballs | 1-1 | Minimum/current row and manually verified maximum | `Minimum/MaximumFuseballs` | ROM-BACKED DATA / NEAL MANUAL MAME VERIFICATION |
| MaximumFuseballs | 1 | Neal MAME verification controls | `Level30WaveSelection.MaximumFuseballs` | NEAL MANUAL MAME VERIFICATION / PROJECT ACCEPTANCE INPUT |
| MaximumPulsars | 3 | Neal MAME verification controls | `Level30WaveSelection.MaximumPulsars` | NEAL MANUAL MAME VERIFICATION / PROJECT ACCEPTANCE INPUT |
| Tanker cargo | Raw `$02`, `$03` | Effective Level 30 cargo rows | Cargo constants/lifecycle | ROM-BACKED DATA |
| Starting Spike | Raw `$A0`, host approximately 142.857 | `wave_spikeht` effective row | `StartingSpikeHeight` | ROM-BACKED DATA / PROJECT TRANSLATION |
| Flipper/Tanker speed | Raw `$9D`, host 3.09375 | `spd_flipper_lsb` effective row | `MediumFlipperTankerSpeed` | ROM-BACKED DATA / PROJECT TRANSLATION |
| Spiker speed | Raw `$D8`, host 1.5625 | `spd_spiker_lsb` effective row | `MediumSpikerSpeed` | ROM-BACKED DATA / PROJECT TRANSLATION |
| Flipper behavior | Accepted Level 14 semantics | Neal verified repeating relationship | `Level14Production.BelowRimFlipperProgram` | ACCEPTED REPEATED BEHAVIOR |
| Pulsar parameters | Threshold `$A0`, pulse beat `$04`, flip rate `$14`, firing disabled | Existing parameter row/configuration | `PulsarMovement` | ROM-BACKED DATA / EXISTING BEHAVIOR |
| Fuseball parameters | Movement flag `$40`, probability `$C0` | Existing effective row | Fuseball configuration constants | ROM-BACKED DATA / EXISTING BEHAVIOR |
| Firing | Holdoff 20 ticks, capacity 3 | Effective row and existing translations | `FlipperShotHoldoffTicks`, `MaximumActiveEnemyShots` | ROM-BACKED DATA / PROJECT APPROXIMATION |
| Enemy projectile | 5 host units/update | Accepted effective Levels 21-32 translation | `EnemyBulletMovementSpeed` | PROJECT TRANSLATION |
| Global invincibility | Supported on shared path | Existing development-only function | `TempestGame.Invincible` | DEVELOPMENT-ONLY |

## Enemy Composition Verification

**Result: PARTIALLY VERIFIED - NON-BLOCKING.**

The Level 30 row establishes 29 ordinary originals and seven physical enemy
slots. Ordinary Flipper selection remains disabled. Tankers, Spikers, Pulsars,
and Fuseballs remain eligible, with Level 30 minima 1/1/1/1 and maxima
2/1/3/1. Neal's manual MAME verification controls the 3 Pulsar maximum and
1 Fuseball maximum. Tanker cargo remains separate from ordinary supply and
uses raw cargo types `$02`/`$03`. Existing randomized selection and cargo
identity/lifecycle paths remain in use.

## Implementation

Added `Level30WaveSelection` and `Level30Production`, connected Level 29 to
Level 30 progression, direct startup, terminal/boundary checks, and existing
enemy selector, speed, shot, cargo, Pulsar, and Fuseball routing.

Level 30 uses the production Level 14 definition and accepted Level 14
Flipper/pivot/cargo reuse. It adds no Level-30-specific geometry, calibration,
projection, placement, or ExitZoom correction.

The pre-existing Level 29 2/2 Pulsar and 1/1 Fuseball configuration is unchanged.

## Validation

| Gate | Result |
|---|---|
| Level 30 focused tests | PASS - 6/6 |
| Level 28-30 progression/startup/invincibility | PASS - 93/93 |
| Immutable Levels 1-16 campaign profile | PASS - 5/5 |
| Protected Level 17-origin recording boundary 2609 | PASS - 2609/2609, Level 18 PlayerDying |
| Full solution suite | PASS - 2242/2242 |
| Fresh non-incremental Release build | PASS - 0 warnings, 0 errors |
| `git diff --check` | PASS |

No protected profile or recording was regenerated or modified.

## Manual handoff

Automated validation passes; manual acceptance remains pending.

```powershell
dotnet run --project src\Tempest.Game -- --start-level 30 --lives 10
dotnet run --project src\Tempest.Game -- --start-level 29 --lives 10
dotnet run --project src\Tempest.Game -- --start-level 30 --lives 10 --invincible
```

Manual acceptance focus:

- canonical Level 14 presentation;
- Level 30 1 Fuseball maximum;
- Level 30 3 Pulsar maximum;
- accepted Level 14 Flipper behavior;
- natural Tanker cargo;
- Level 29 to 30 transition;
- Level 30 terminal behavior;
- no regression in Levels 1-29.

## Git disposition

No files are staged. No commit or push was performed. The pre-existing
`.github/copilot-instructions.md` modification and all unrelated untracked
artifacts remain excluded.

**LEVEL 30 STABLE FOR MANUAL TESTING**

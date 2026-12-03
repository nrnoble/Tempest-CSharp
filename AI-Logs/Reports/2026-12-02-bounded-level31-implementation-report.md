# Tempest Bounded Level 31 Implementation Report

Date: 2026-12-02

## Executive summary

**CANDIDATE IMPLEMENTATION COMPLETE — automated validation PASS; manual acceptance pending.** Level 31 production is supported, Level 30 advances naturally to Level 31, Level 31 is terminal, and Level 32+ remains unsupported. Levels 1-30 configuration and gameplay remain frozen; only the authorized terminal/progression boundary advanced.

## Starting state and authority

- Accepted production: Levels 1-30; Level 30 terminal; Level 31+ unsupported.
- Branch: `master`; HEAD and `origin/master`: `87d5853412f65b584d169d0b0b5d6afaa0b662cc`.
- The existing Level 30 final-closeout report and current durable behavior/development records confirm this checkpoint.
- Pre-existing `.github/copilot-instructions.md` and Level 30 closeout-report modifications, and unrelated untracked AI logs, MAME/reference files, and user/local artifacts are preserved and excluded.
- The pre-edit configuration sheet below was recorded before production changes.
- No files are staged. No commit or push was performed.
- Level 30 manual caps are current for Level 30 only. The current task's manually verified Level 31 maxima control Level 31.

## Level 31 configuration sheet (prepared before production edits)

| Field | Level 31 value | Authority/source | Existing C# representation | Evidence classification |
|---|---|---|---|---|
| Displayed/effective level | 31 / 31 | Displayed campaign row and current effective-level convention | `DisplayedLevel`, `EffectiveGameplayParameterLevel` | ROM-BACKED DATA / PROJECT TRANSLATION |
| Progression index / Board index | 30 / 14 | Production chain; canonical Level 15 board reuse | `ProgressionIndex`, `BoardIndex` | PROJECT DECISION / ACCEPTED REPEATED BEHAVIOR |
| Presentation owner / palette | Level 15 / cycle 1 | Canonical shape cycle and second 16-level palette | `Level15Production.Definition`, `PaletteIndex` | ACCEPTED REPEATED BEHAVIOR / ROM-BACKED DATA |
| Ordinary original supply / physical slots | 31 / 7 | `wave_enemies` Level 31 entry; `max_enm=$06` | `OrdinaryEnemySupply`, `MaximumPhysicalEnemySlots` | ROM-BACKED DATA |
| Flippers | 0-5; ordinary selection disabled | Level 31 bounds; accepted Levels 27-32 policy | Selector bounds and `AllowsOrdinaryFlipperSelection` | ROM-BACKED DATA / ACCEPTED REPEATED BEHAVIOR |
| Tankers | 1-3 | Level 31 min/max rows | Selector bounds | ROM-BACKED DATA |
| Spikers | 1-1 | Level 31 min/max rows | Selector bounds | ROM-BACKED DATA |
| Pulsars | minimum 1; **maximum 4** | Level 31 minimum row; Neal's manual MAME verification controls the maximum | Selector bounds | ROM-BACKED DATA / NEAL MANUAL MAME VERIFICATION / PROJECT ACCEPTANCE INPUT |
| Fuseballs | minimum 1; **maximum 1** | Level 31 minimum row; Neal's manual MAME verification controls the maximum | Selector bounds | ROM-BACKED DATA / NEAL MANUAL MAME VERIFICATION / PROJECT ACCEPTANCE INPUT |
| Tanker cargo | raw `$02`, `$03` | Level 31 cargo table entries | Raw config constants; existing shared two-Flipper cargo lifecycle | ROM-BACKED DATA / ACCEPTED REPEATED BEHAVIOR |
| Starting Spike | raw `$A0`; about 142.857 host height | Level 31's cycle position in the existing ROM-backed Spike table | `StartingSpikeHeightForDisplayedLevel` | ROM-BACKED DATA / PROJECT TRANSLATION |
| Flipper/Tanker speed | raw `$60`; 5.0 host units/update | Level 31 speed row and existing fixed-point speed translation | `Flipper.ClimbSpeed`, Tanker climb speed | ROM-BACKED DATA / PROJECT TRANSLATION |
| Spiker speed | raw `$D8`; 1.5625 host units/update | Level 31 speed row; established C# translation used by accepted levels | `ActiveSpikerSpeedResolver` and Level-specific speed data | ROM-BACKED DATA / PROJECT TRANSLATION |
| Flipper behavior | Accepted Level 15 semantic behavior | Neal-verified Level 31 -> Level 15 relationship | Level 15 Flipper program and pivot settings | ACCEPTED REPEATED BEHAVIOR |
| Pulsar parameters | threshold `$A0`, pulse beat `$06`, flip rate `$14`, firing disabled | Level 31 parameter rows | Existing movement configuration; raw beat retained as evidence only, no Pulsar timing redesign | ROM-BACKED DATA / ACCEPTED REPEATED BEHAVIOR |
| Fuseball movement inputs | `$C0` / `$C0` | Level 31 movement rows | Raw config constants; shared Fuseball behavior | ROM-BACKED DATA / ACCEPTED REPEATED BEHAVIOR |
| Shot holdoff / active enemy-shot capacity | 20 ticks / 3 shots | Level 31 holdoff row `$14`; shot-last-slot index `$02` | `FlipperShotHoldoffTicks`, `MaximumActiveEnemyShots` | ROM-BACKED DATA / PROJECT TRANSLATION |
| Enemy projectile | raw speed `$C0`; accepted 5 host units/update | Existing shared effective-Level-21-32 translation | `EnemyBulletMovementSpeed` | PROJECT TRANSLATION |
| Global invincibility | Shared `--invincible` remains available | Existing shared supported-level path | `TempestGame.Invincible` | DEVELOPMENT-ONLY |

**Manual-authority conflict:** the ROM `max_fuzzballs` Level 31 range encodes a value of 3, while Neal's explicit Level 31 MAME-verified cap is 1. The manual value is controlling; the ROM discrepancy will be noted, not used to override it. The Level 31 Pulsar row is consistent with the manually verified maximum 4.

## Scope and evidence boundaries

- Use the ROM-derived local disassembly only for Level 31 configuration rows; do not investigate enemy fundamentals or decode Flipper movement.
- Reuse current Level 15 Flipper semantics and canonical presentation; no Level-31-specific geometry, calibration, placement, or ExitZoom correction.
- Preserve the shared 5-host-units/update projectile translation and global development-only `--invincible`.
- Level 30's accepted configuration remains frozen; only its terminal/progression boundary advances.
- Level 32 remains unsupported. No MAME or interactive-game launch.

## Implementation and validation

### Implementation

- Added Level 31 medium/default configuration and wired it through existing selectors, actor speed/cap paths, and shared production configuration.
- Reused the accepted Level 15 Flipper program/pivot and Tanker cargo behavior, with Level 31's own configured speed. Reused the canonical Level 15 definition, metadata, calibration, and cycle palette; no Level-31 presentation correction was introduced.
- Added Level 30 -> 31 progression and Level 31 direct-start support. Updated terminal/boundary assertions to treat Level 31 as terminal and Level 32 as unsupported. Existing Level 30 caps remain 3 Pulsars / 1 Fuseball.
- Added focused Level 31 configuration, manual cap, Flipper/cargo reuse, presentation, startup, progression, terminal, and invincibility tests. Existing production repeated-shape coverage now includes the Level 15/31 pair.
- An initial full-suite run found one obsolete test fixture still rejecting Level 31; it was corrected to reject Level 32. The final full suite passes.
- The local disassembly's Level 31 `max_fuzzballs` row says 3; Neal's manually verified Level 31 maximum of 1 controls. The raw Level 31 Pulsar maximum is 4 and agrees with Neal's verified maximum. Level 30 configuration was not changed.
- No Pulsar/Fuseball fundamental behavior, Flipper behavior, projectile movement, MAME behavior, or presentation behavior was re-investigated. No game or MAME was launched.

### Validation

| Gate | Result |
|---|---|
| Focused Level 31, Level 30/29, and repeated presentation tests | **PASS — 44/44** |
| Immutable Levels 1-16 campaign profile | **PASS — 5/5; profile bytes unchanged** |
| Protected Level 17-origin recording (`TEMP\GameplayRecordings\lvl-17-test.json`) | **PASS — boundary 2609/2609, 0 remaining frames, `RecordingCompleted`, Level 18 `PlayerDying`** |
| Full solution suite with bounded hang timeout | **PASS — 2,249/2,249** |
| Fresh non-incremental Release build | **PASS — 0 warnings, 0 errors** |
| `git diff --check` | **PASS** |

The protected profile/recording were not regenerated or modified. The recording was read-only headless playback.

### Final Git state

- Branch `master`, HEAD `87d5853412f65b584d169d0b0b5d6afaa0b662cc` (unchanged).
- No files staged; no commit or push.
- The pre-existing `.github/copilot-instructions.md` and Level 30 closeout-report modifications remain untouched by this task.
- Unrelated untracked prompts/reports, Process Audits, Session Thoughts, MAME/reference files, and local/user assets remain excluded.
- The Level 31 production source/tests and this task's prompt/report/audit remain unstaged.

## Manual handoff

Automated validation passes; manual acceptance remains pending. Neal's gameplay testing is still required. Use:

```powershell
dotnet run --project src\Tempest.Game -- --start-level 31 --lives 10
dotnet run --project src\Tempest.Game -- --start-level 30 --lives 10
dotnet run --project src\Tempest.Game -- --start-level 31 --lives 10 --invincible
```

Manual acceptance remains pending. Do not launch the game.

Manual focus: Level 15 canonical presentation; Level 31 wave/configuration; caps of 4 Pulsars and 1 Fuseball; Level 15 Flipper behavior; natural Tanker cargo; existing actor fundamentals; Tanker projectiles leading Tankers; Level 30 -> 31 progression; Level 31 terminal behavior; and no Levels 1-30 regressions.

**LEVEL 31 STABLE FOR MANUAL TESTING**

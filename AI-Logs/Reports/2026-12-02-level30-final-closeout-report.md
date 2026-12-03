# Tempest Level 30 Final Closeout Report

Date: 2026-12-02

## Executive summary

**MANUAL ACCEPTANCE — PASS.** Neal reported `LEVEL 30 MANUAL ACCEPTANCE —
PASS`. This closeout records accepted production Levels 1-30, Level 30 as the
terminal supported level, no current candidate, and Level 31+ unsupported.
No new gameplay investigation, gameplay correction, MAME launch, or interactive
game launch was performed.

## Starting state and authority

- Branch: `master`.
- Starting HEAD and `origin/master`:
  `cb63e8ff3b239683b789f7b76d2e9110de641de3`, the Level 29 report-sync commit.
- The Level 29 production commit
  `e34c2c36add4a561c7d7c3cefeb6ded271b8fd61` is its ancestor.
- Starting index was clean. Level 30 implementation source/tests were
  present as candidate changes; current Level 30 implementation report records
  their prior validation and pending manual acceptance.
- The tracked `.github/copilot-instructions.md` modification and unrelated
  untracked prompts/reports, Process Audits, Session Thoughts, MAME/reference
  material, protected recordings, and local user files were preserved and
  excluded.
- Current authority was the Level 30 implementation report, Level 29 final
  closeout, and current durable development/behavior records. No older
  conflicting Pulsar interpretation was reopened.

## Accepted Level 30 configuration

| Field | Accepted value |
|---|---|
| Displayed/effective level | 30 |
| Progression index / Board index | 29 / 13 |
| Canonical presentation owner / palette | Level 14 / second-cycle index 1 |
| Ordinary original supply / physical enemy slots | 29 / 7 |
| Flippers | 0-5; ordinary selection disabled |
| Tankers / Spikers / Pulsars / Fuseballs | 1-2 / 1-1 / 1-3 / 1-1 |
| MaximumPulsars / MaximumFuseballs | 3 / 1 |
| Tanker cargo | Raw `$02`, `$03` |
| Starting Spike | Raw `$A0`; host translation approximately 142.857 |
| Flipper/Tanker speed / Spiker speed | 3.09375 / 1.5625 |
| Pulsar threshold / pulse beat / flip rate | `$A0` / `$04` / `$14` |
| Pulsar firing | Disabled |
| Fuseball movement inputs | `$40` / `$C0` |
| Shot holdoff / enemy-shot capacity | 20 ticks / 3 |
| Enemy projectile | Shared 5 host units/update translation |

`MaximumPulsars = 3` and `MaximumFuseballs = 1` are
`NEAL MANUAL MAME VERIFICATION / PROJECT ACCEPTANCE INPUT`. They are accepted
configuration, not open investigation questions.

## Accepted behavior and evidence boundaries

- **Flippers and presentation:** Level 30 reuses accepted Level 14 Flipper
  behavior and the canonical Level 14 presentation. No Level-30-specific
  movement or presentation adjustment was added.
- **Levels 27-32 reuse policy:** fundamental enemy behavior is assumed stable
  unless Neal's manual gameplay identifies a concrete discrepancy.
  Corresponding Levels 11-16 Flipper behavior is reused; manual gameplay
  remains acceptance authority.
- **Projectiles:** effective Levels 21-32 retain the accepted 5 host
  units/update enemy-projectile translation. This is a PROJECT TRANSLATION,
  not exact fractional ROM equivalence.
- **Progression:** `Level 29 -> ExitZoom -> Level 30 Approach -> Level 30
  Playing`; Level 30 is terminal and Level 31+ is unsupported.
- Global `--invincible` remains DEVELOPMENT-ONLY and uses the shared
  supported-level path.
- Broader Pulsar behavior remains deferred until after Level 32. The shared
  Level 11/27 rim-entity rendering discrepancy remains deferred/non-blocking.

## Durable documentation

Updated `TEMPEST-DEVELOPMENT-NOTES.md` current checkpoint and accepted Level 30
record, and added the Level 30 final closeout section to
`TEMPEST-BEHAVIOR-SPEC.md`. Added the closeout prompt under
`AI-Logs/Prompts/2026-12-02-level30-final-closeout-prompt.md`. The bounded
Level 30 implementation prompt/report are included as current milestone
provenance; historical records were not rewritten.

## Validation

| Gate | Result |
|---|---|
| Level 30 focused production tests | **PASS — 6/6** |
| Pulsar maximum 3 / Fuseball maximum 1, Level 14 reuse, presentation, transition, terminal, projectile, cargo, and invincibility checks | **PASS — covered by the 6 Level 30 production tests** |
| Immutable Levels 1-16 campaign profile | **PASS — 5/5; accepted recording reached all checkpoints/final telemetry and profile bytes were unchanged** |
| Protected Level 17-origin recording | **PASS — headless playback reached boundary 2609/2609, 0 frames remaining, `RecordingCompleted`, Level 18 `PlayerDying`** |
| Full solution suite with 10-minute hang timeout | **PASS — 2,242/2,242** |
| Fresh non-incremental Release build | **PASS — 0 warnings, 0 errors** |
| `git diff --check` | **PASS** |

No campaign profile or protected recording was regenerated or modified. The
interactive game and MAME were not launched.

## Staged inventory and exclusions

The index contains exactly 32 authorized Level 30 milestone files:

- Production (5): `src/Tempest.Game/Gameplay/Tanker.cs`,
  `src/Tempest.Game/Levels/Level30WaveSelection.cs`,
  `src/Tempest.Game/Levels/LevelConfiguration.cs`,
  `src/Tempest.Game/Levels/LevelProgression.cs`, and
  `src/Tempest.Game/TempestGame.cs`.
- Tests (21): `DebugControllerTests.cs`, `DirectLevelStartupTests.cs`,
  `InputDiagnosticTests.cs`, `InvincibleDiagnosticsTests.cs`,
  `Level12ProductionTests.cs`, `Level13ProductionTests.cs`,
  `Level15TubeCandidateTests.cs`, `Level20ProductionTests.cs`,
  `Level21ProductionTests.cs`, `Level22ProductionTests.cs`,
  `Level23ProductionTests.cs`, `Level24ProductionTests.cs`,
  `Level25ProductionTests.cs`, `Level26ProductionTests.cs`,
  `Level27ProductionTests.cs`, `Level28ProductionTests.cs`,
  `Level29ProductionTests.cs`, `Level30ProductionTests.cs`,
  `LevelConfigurationTests.cs`, `RomPresentationMetadataTests.cs`, and
  `StartLevelTests.cs`, all under `tests/Tempest.Game.Tests/`.
- Durable documentation (2): `TEMPEST-DEVELOPMENT-NOTES.md` and
  `TEMPEST-BEHAVIOR-SPEC.md`.
- Level 30 records (4): the bounded implementation prompt/report and the
  final-closeout prompt/report under `AI-Logs/Prompts/` and
  `AI-Logs/Reports/`.

The tracked `.github/copilot-instructions.md` modification and unrelated
prompts/reports, Process Audits, Session Thoughts, MAME/reference files,
screenshots/videos, TEMP/private/user files, and other local artifacts remain
excluded. The staged diff was reviewed for the Level 30 caps, Level 14 Flipper
and presentation reuse, preserved Levels 21-32 projectile translation, the
Level 30 terminal boundary, absence of Level 31 production, and no unrelated
files. Staged `git diff --check`: PASS.

## Commit and remaining closeout actions

- Primary production commit: **PASS** —
  `0af4371bb1e6d416ab93454abbf6a5f93d809358`,
  `Complete accepted Level 30 production`.
- This report was updated immediately after the commit to record its actual
  SHA. This post-commit report synchronization is not part of the primary
  production commit.
- Push, independent GitHub verification, and final local-state capture have
  not yet been performed.

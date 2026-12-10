# Level 200 Mixed Level-17-Configuration Stress Diagnostic Report

Date: 2026-12-09

## Executive Summary

Level 200 is now a development-only mixed diagnostic using the current
production Level 17 enemy policy and arena/presentation owner. It uses 20
ordinary identities, retains the Level 17 Pulsar/Flipper/Tanker selectors,
uses Flipper Tanker cargo, and overrides the Pulsar active maximum to 5.
The production Level 17 configuration remains unchanged.

## Starting State and Authority

- Master tracking branch was `master...origin/master`.
- Existing relevant work was already present in the worktree.
- Current source is authority: `src/Tempest.Game/Levels/Level17WaveSelection.cs`,
  `src/Tempest.Game/Levels/LevelConfiguration.cs`,
  `src/Tempest.Game/Levels/Level.cs`, and `src/Tempest.Game/TempestGame.cs`.
- Historical reports were not used to set the mixed Level 200 values.

## Level 17 Source-Authority Table

| Behavior | Current source owner | Level 17 value/policy | Level 200 mixed diagnostic |
|---|---|---|---|
| Total supply | `Level17WaveSelection.OrdinaryEnemySupply` | 20 | 20 from `EnemySupply = Level17WaveSelection.OrdinaryEnemySupply` |
| Eligible species | `Level17WaveSelection.SelectOriginalType` | Pulsars, Tankers, Flippers; no eligible Spikers or Fuseballs | Reuses the selector; no Spikers or Fuseballs |
| Maximum/limit Pulsars | `Level17WaveSelection.MaximumPulsars` | 5 | Development override `MaximumPulsars = 5` |
| Maximum/limit Tankers | `Level17WaveSelection.MaximumTankers` | 1 | Reuses Level 17 limit |
| Maximum/limit Flippers | `Level17WaveSelection.MaximumFlippers` | 3 | Reuses Level 17 limit |
| Tanker cargo | `Level17WaveSelection.TankerCargoType` and selector | `$01` / Flipper cargo | Reuses Flipper cargo |
| Physical enemy gate | `Level17WaveSelection.MaximumPhysicalEnemySlots` | 7 | Reuses 7-slot gate |
| Active enemy shots | `Level17WaveSelection.DefaultMaximumActiveEnemyShots` | 3 | Reuses Level 17 value |
| Ordinary Flipper entry | `AllowsOrdinaryFlipperSelection = true` and selector | Directly eligible | Reuses ordinary admission |
| Pulsar entry | Level 17 selector plus Level 200 diagnostic gate | Level 17 selection; diagnostic timing gate overrides materialization | Only at a Level 200 safe-cycle start |
| Reconstruction | `Level.ResetAfterDeath` and `Level3WaveLedger.RebuildAfterDeath` | Preserve unresolved identities/cargo through ledger reconstruction | Mixed identities/cargo retain ledger reconstruction |

## Design and Source Changes

- Removed the Pulsar-only configuration commitment from Level 200.
- Level 200 now inherits `Level17Production` and overrides displayed identity,
  supply, presentation owner, terminal status, and Pulsar diagnostic cap.
- Removed the Pulsar-only ledger preselection method and Pulsar-only reset/
  reconstruction branches.
- Production Level 17 source/configuration was not changed.

## Mixed Composition and Identity Accounting

- The Ledger starts with 20 unselected ordinary identities.
- The existing Level 17 selector admits Pulsars, Tankers, and Flippers.
- Spiker and Fuseball eligibility remain dormant for Level 17 and are absent
  from the mixed Level 200 envelope.
- Tanker cargo remains the Level 17 Flipper cargo policy.
- The Pulsar gate blocks Level 200 Pulsar materialization outside
  `Level200SafeCycleStartsNow`; Tankers and Flippers do not use that gate.

## Prior Pulsar-Only Assumptions Removed

- Initial Ledger no longer contains 25 Pulsar identities.
- `EnemySupply` is 20 instead of arbitrary 25.
- The 5-Pulsar override replaced the old diagnostic 3-Pulsar cap.
- Tests no longer assert that every identity is Pulsar or that Tankers/Flippers
  are absent.

## Validation

1. Pre-change Level 200 baseline: PASS, 44/44.
2. Level 200 focused mixed suite: PASS, 45/45.
3. Level 17 focused suite: PASS, 18/18.
4. Full test project suite: PASS, 2659/2659.
5. Fresh Release rebuild: PASS, 0 warnings, 0 errors.
6. `git diff --check`: PASS.
7. Recording/playback round-trip test: PASS within the 45-test Level 200 suite.
8. Mixed 3000-tick envelope smoke: PASS in the focused suite.
9. Two-death reconstruction coverage: PASS in the repeated-death test.
10. Live UI smoke: PASS as bounded framebuffer observation. Two live frames
   showed the Level 200 tube, a Pulsar, mixed enemy activity, and destructive
   pulse presentation. The live process was stopped by PID after a close-control
   interruption.

The live UI run used the built Release executable. It did not launch with
Level 200 command-line arguments because the first UI launch was only an
executable launch; it nevertheless opened with the correct Development Level
200 window title and presentation.

## Recording and Playback

The existing startup/RNG metadata and recording schema were retained. The
Level 200 recording round-trip test passed and reproduced the deterministic
Level 200 state summary without a schema change.

## Manual Acceptance

Status: PENDING.

Manual retest command:

```text
dotnet run --project src/Tempest.Game -- --start-level 200 --lives 20 --pulsar-cycle-ms 1200 --pulsar-hazard-ms 266.667 --pulsar-audio-rate 1
```

Visible recording/playback forms should continue to use the existing project
recording controls; no new recording schema was introduced.

Neal should observe mixed natural Tankers/Flippers/Pulsars, no more than five
Pulsars, safe-cycle Pulsar entry, Pulsar timing/audio/deformation, unsafe-lane
white/green flicker, near/top rim suppression, normal Tanker/Flipper behavior,
two-death reconstruction, and deterministic playback.

## Git Disposition

- No staging performed.
- No commit performed.
- No push performed.
- Existing unrelated worktree changes were preserved.
- Production Level 17 and production Levels 1-99 source were not changed for
  this diagnostic configuration.

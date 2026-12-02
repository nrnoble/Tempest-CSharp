# Level 27 Final Closeout

Date: 2026-12-02

## Executive summary

**PASS — LEVEL 27 MANUAL ACCEPTANCE AND CLOSEOUT COMPLETE.**

Neal manually accepted Level 27 gameplay, playability/completion, Flipper
behavior, presentation/tube alignment, and overall manual acceptance.

- `LEVEL 27 MANUAL ACCEPTANCE — PASS`
- Accepted production: Levels 1-27
- Terminal supported level: Level 27
- Current candidate: none
- Level 28+: unsupported

## Final Level 27 configuration

- Displayed/effective level: 27
- Progression index: 26
- Canonical presentation owner: Level 11
- Ordinary original supply: 27
- Physical enemy-record envelope: 7
- Ordinary Flippers: ineligible/disabled
- Tanker: minimum 1, maximum 1
- Spiker: minimum 1, maximum 2
- Pulsar: minimum 2, maximum 2
- Fuseball: minimum 1, maximum 1
- Tanker cargo: one homogeneous pair of two Flipper identities
- Flipper/Tanker host speed: 3.09375
- Spiker host speed: 1.5
- Starting Spike host translation: approximately 114.286
- Enemy-shot holdoff: 20
- Active enemy-shot slots: 3

Level 27 uses accepted shared enemy configuration and selection semantics.
The implementation does not claim exact ROM final-total, ordering, or weighting
equivalence for variable composition.

## Accepted reuse and behavior

Level 27 reuses the accepted Level 11 semantic Flipper behavior and
`BelowRimFlipperProgram.Level11Repeating24`. No Level-27 Flipper strategy was
added. The canonical presentation owner is Level 11; the tube itself passed
manual comparison and no Level-27 geometry or calibration was added.

The stable effective-Level-21-through-32 projectile translation remains 5 host
units/update. Level 27 inherits the shared translation and no independent
Level-27 projectile speed tuning was introduced.

The global `--invincible` diagnostic remains development-only and supports
Level 27 through the shared supported-level path.

Natural progression remains
`Level 26 -> ExitZoom -> Level 27 Approach -> Level 27 Playing`.

## Deferred presentation and Pulsar issues

`SHARED LEVEL 11/27 RIM-ENTITY RENDERING DISCREPANCY — DEFERRED /
NON-BLOCKING`. Manual MAME comparison found vertically stretched/taller and
narrower rim Flippers on Levels 11 and 27 and similar apparent distortion for
Level 27 Pulsars. Pulsar pulsing makes the issue more noticeable. The tube
alignment itself is not defective and no rendering change was made.

Future investigation, if authorized, is constrained to shared entity rendering
and Incitti engineering comparison. It excludes ROM vector-drawing
investigation, MAME vector-renderer investigation, tube tuning, and reopening
Level 27 behavior.

Broader Pulsar gameplay behavior remains deferred until after Level 32 unless
Neal explicitly reopens it earlier. Level 27 Pulsars are accepted for this
milestone; the visual aspect issue is not conflated with Pulsar behavior.

## Levels 27-32 working assumption

Fundamental enemy behavior is treated as stable through the game until manual
testing demonstrates a concrete discrepancy. Levels 27-32 reuse accepted
enemy fundamentals and corresponding Levels 11-16 Flipper patterns. This is
a project working assumption/manual-validation strategy, not a claim of
whole-game ROM-proven invariance.

## Validation

| Gate | Result |
|---|---|
| Level 27 focused production tests | PASS — 7/7 |
| Level 27, Level 26, campaign profile, presentation gates | PASS — 41/41 |
| Protected campaign/profile and recording checks | PASS; no regeneration or input modification |
| Full solution suite with 10-minute hang timeout | PASS — 2217/2217 |
| Fresh non-incremental Release build | PASS — 0 warnings, 0 errors |
| `git diff --check` | PASS |

No interactive game or MAME session was launched.

## Documentation updates

Updated:

- `TEMPEST-BEHAVIOR-SPEC.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`

Recorded the Levels 1-27 checkpoint, Level 27 manual acceptance, canonical
Level 11 presentation and Flipper reuse, final Level 27 configuration, stable
higher-level projectile translation, terminal/unsupported boundaries,
Levels 27-32 reuse assumption, deferred rim-entity rendering discrepancy,
Incitti-only future rendering investigation boundary, and deferred Pulsar
behavior investigation.

## Git disposition

The closeout stages only coherent Level 27 implementation, tests, progression,
durable documentation, and relevant Level 27 AI-Log prompt/report artifacts.
Protected recordings/profile inputs, TEMP/private files, screenshots, videos,
MAME artifacts, the existing Process Audit, Session Thoughts, and unrelated
`.github` changes are excluded.

Primary closeout commit:

- SHA: `e7f4883ab119ef31c7d4cceb97e3d9efef16961a`
- Short SHA: `e7f4883`
- Message: `Complete accepted Level 27 production`
- Push: `master -> origin/master` succeeded

GitHub independently verified the commit SHA, message, parent, and changed
file set. Remote `master` and local `HEAD` are both `e7f4883`. The remote
production source, Level 27 test file, and durable development checkpoint
contain the accepted Level 27 configuration and terminal boundary.

## Final boundary

- Accepted production: Levels 1-27
- Terminal supported level: Level 27
- Current candidate: none
- Level 28+: unsupported

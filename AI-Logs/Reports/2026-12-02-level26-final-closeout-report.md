# Level 26 Final Closeout

Date: 2026-12-02

## Executive summary

**PASS — LEVEL 26 AND TANKER-SHOT CLOSEOUT COMPLETE.**

Neal accepted Level 26 gameplay, presentation/playability, Tanker-cargo Flipper
behavior, post-Blaster-death reconstruction, and the corrected Tanker
projectile lead. The durable checkpoint is now Levels 1-26 accepted, Level 26
terminal, and Level 27+ unsupported.

## Manual acceptance

- `LEVEL 26 MANUAL ACCEPTANCE — PASS`
- `TANKER-SHOT STABLE LEVELS 17-32 TRANSLATION MANUAL ACCEPTANCE — PASS`

Level 26 acceptance includes composition, Tanker cargo, cargo Flipper movement,
post-death reconstruction, presentation, playability, and completion.

## Final Level 26 authority

- Ordinary original Flippers are disabled.
- Tanker cargo carries two Flipper identities.
- Fuseballs are absent.
- Tanker cargo ROM movement `$87` maps to
  `PlayerRelativeFlipAwayFourAdvance`.
- The cargo route repeats flip-away and four post-flip advances, recalculates
  relative to the player, and hands off to the shared rim lifecycle.
- `UsesGenericRomDeathReconstruction` prevents individual cargo/bottom Flipper
  re-entry after accepted post-death reconstruction.
- Canonical presentation owner is displayed Level 10 with no Level-26-specific
  calibration.
- Natural progression is Level 25 -> ExitZoom -> Level 26 Approach -> Level 26
  Playing.

## Tanker-shot translation

Level 20 and Level 21 MAME runtime measurements established a practically
stable high-level projectile lead. The accepted C# translation is:

- Effective Levels 1-20: existing 3 host units/update enemy projectile
  movement.
- Effective Levels 21-32: shared 5 host units/update enemy projectile movement.

The value `5` is a practical PROJECT TRANSLATION, not a literal ROM conversion.
Tanker movement and firing cadence remain unchanged. The shared projectile path
was retained for Tanker, Spiker, and Flipper actors. Spiker projectiles remain
faster than their firing Spikers.

The broader Pulsar behavior issue remains deferred until after Level 32.

## Supersession

This closeout supersedes the candidate-ready/manual-pending dispositions in:

- `2026-12-01-level26-final-flipper-cargo-correction-report.md`
- `2026-12-01-level26-generic-reconstruction-policy-correction-report.md`
- `2026-12-02-tanker-shot-stable-levels17-32-translation-correction-report.md`

It does not rewrite historical reports or MAME investigation chronology.

## Validation

| Gate | Result |
|---|---|
| Level 26, Tanker projectile, invincibility focused tests | PASS — 28/28 |
| Campaign profile, Level 25/26, Tanker projectile gate | PASS — 30/30 |
| Full solution suite with 10-minute hang timeout | PASS — 2208/2208 |
| Fresh non-incremental Release build | PASS — 0 warnings, 0 errors |
| `git diff --check` | PASS |

No profile or recording was regenerated. VS Code Copilot did not launch the
interactive game or MAME.

## Durable documentation

Updated:

- `TEMPEST-BEHAVIOR-SPEC.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`

Recorded the Levels 1-26 accepted checkpoint, Level 26 terminal boundary,
manual acceptance, cargo source/movement, generic reconstruction, canonical
Level 10 presentation, stable high-level Tanker-shot translation, MAME
provenance boundary, `--invincible` development-only disposition, and deferred
Pulsar issue.

## Git disposition

Primary closeout commit:

- SHA: `cb22e48`
- Message: `Complete accepted Level 26 production`
- Push: `master -> origin/master` succeeded

The staged closeout excluded protected gameplay recordings/profile inputs,
screenshots, videos, TEMP/private files, MAME traces/dumps, Process Audits,
Session Thoughts, and unrelated `.github` changes.

This report is the archival closeout record; a small follow-up commit records
the report itself. The primary implementation and durable authority commit is
the coherent Level 26 checkpoint.

## Final boundary

- Accepted production: Levels 1-26
- Terminal supported level: Level 26
- Current candidate: none
- Level 27+: unsupported

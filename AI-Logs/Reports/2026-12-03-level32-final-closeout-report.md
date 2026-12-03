# Tempest Level 32 Final Closeout Report

Date: 2026-12-03

## Executive summary

**LEVEL 32 MANUAL ACCEPTANCE — PASS.** Neal reported acceptance after the
corrected Level 32 candidate restored Level 16 shared-center lane-angle
metadata and passed the previously crashing invincible startup/play test.
Closeout records accepted production Levels 1-32, Level 32 terminal, and
Level 33+ unsupported.

## Starting state and authority

- Branch: `master`.
- Starting HEAD and `origin/master`: `63fedfd3969499399559e84aabeba1f227c2e113`.
- The worktree contained pre-existing tracked and untracked changes, including
  an uncommitted Level 32 candidate and its closeout-eligible Level 32
  implementation/regression artifacts.
- Read the bounded Level 32 implementation report and Level 32 runtime
  regression-fix report. The runtime report supersedes stale candidate
  readiness claims.
- Read the Level 31 final closeout and current Level 32 relevant sections of
  the behavior and development records.
- No MAME or interactive game launch was performed.

## Accepted configuration

- Displayed/effective level and progression: 32 / 31.
- Board/palette: 15 / 1.
- Canonical presentation owner: Level 16.
- Ordinary original supply: 27; physical enemy slots: 7.
- Flippers: 0-5, ordinary selection disabled.
- Tankers: 1-1.
- Spikers: 1-2.
- Pulsars: 2-2.
- Fuseballs: 1-1.
- Tanker cargo: two Flipper identities, raw `$01`/`$01`.
- Raw Flipper/Tanker speed: `$8B`.
- Practical Flipper/Tanker host speed: 3.09375.
- Spiker host speed: 1.5.
- Starting Spike raw: `$A8`.
- Pulsar threshold/pulse beat/flip rate: `$A0`/`$04`/`$28`.
- Fixed/deep-side Pulsar speed: 1.375 / 5.0.
- Medium Pulsar firing disabled.
- Fuseball movement: `$40`/`$C0`.
- Shot holdoff: 20; enemy-shot capacity: 3.
- Enemy projectile: 5 host units/update with positive Tanker lead.

## Shared-center regression

The candidate reused Level 16 geometry, pivot mode, and below-rim/cargo
policy but omitted `RomFlipperLaneAngles`. The missing metadata could route
shared-center pivots through generic polygon-boundary endpoint calculation
and throw `InvalidOperationException`. Accepted production restores
`Level16Production.RomFlipperLaneAngles`. The generic fallback and exception
remain intentionally unchanged.

Dynamic Level 16 shared-center contracts cover relevant lanes/directions,
progress transitions, real Tanker-cargo projection, production draw callbacks,
Level 16 itself, and Level 32 canonical repetition.

## Durable updates

- `TEMPEST-DEVELOPMENT-NOTES.md`: checkpoint and accepted Level 32 record.
- `TEMPEST-BEHAVIOR-SPEC.md`: Level 32 manual acceptance and final closeout.
- `AI-Logs/Prompts/2026-12-03-level32-final-closeout-prompt.md`: paired prompt.

## Validation

- Focused Level 32/31/16/campaign/recording/playback gate: PASS, 270 tests.
- Full solution suite: PASS, 2,266 tests, 0 failures/skips.
- Fresh non-incremental Release rebuild: PASS, 0 warnings/errors.
- Protected Level 17-origin recording: PASS, 2,609/2,609 frames, completion
  reason `RecordingCompleted`, state progressed to Level 18 `PlayerDying`.
- `git diff --check`: PASS.
- MAME and interactive game: NOT RUN, as required.

## Staging, commit, push, and remote verification

**Staging and staged review — PASS.** The index contained exactly 39 coherent
Level 32 production, test, documentation, and paired AI-Log paths.
`git diff --cached --check` passed. Unrelated `.github` changes, Level 30/31
closeout edits, Process Audits, Session Thoughts, MAME/reference material,
protected recordings, screenshots/videos, TEMP/private files, and unrelated
historical work remained excluded.

**Primary production commit — PASS:**
`dbc9f8c9e006b1bd2ed0acd16d776c5df1704e0d`,
`Complete accepted Level 32 production`.

**Push — PASS:** `63fedfd..dbc9f8c` for `master -> origin/master`.

**Independent GitHub verification — PASS:** read-only Git verification and
GitHub API/raw-content retrieval confirm that remote `master` tip is
`dbc9f8c9e006b1bd2ed0acd16d776c5df1704e0d`, with message
`Complete accepted Level 32 production`. GitHub content confirms Level 32
production source, selector ownership, `RomFlipperLaneAngles`, 3.09375 host
speed, raw `$8B`, enemy projectile 5, Level 16 presentation/Flipper reuse,
Level 32 terminal support boundary, and Level 32 production tests.

## Final local repository state

- Branch: `master`.
- Final report-only synchronization commit:
  `b5837177d0220152c9cf0e9e2fcf0f8ea7ca53f4`,
  `Record Level 32 closeout commit and verification`.
- Reported synchronized `HEAD`/`origin/master`:
  `b5837177d0220152c9cf0e9e2fcf0f8ea7ca53f4`; no ahead/behind
  commits after the production push.
- Staging state: the report synchronization is separate from the production
  commit and does not include gameplay/source changes.
- Tracked worktree: pre-existing `.github/copilot-instructions.md`,
  Level 30/31 closeout-report edits, and this report synchronization remain
  outside the production commit.
- Untracked work: existing Process Audits, Session Thoughts, MAME/reference
  files, and protected local/user assets remain excluded and untouched.

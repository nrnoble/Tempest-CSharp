# Level 28 Final Closeout Report

Date: 2026-12-02

## Executive summary

**PASS - LEVEL 28 MANUAL ACCEPTANCE AND FINAL CLOSEOUT COMPLETE.**

- `LEVEL 28 MANUAL ACCEPTANCE - PASS`
- `LEVEL 28 FUSEBALL MAXIMUM CORRECTION: MANUAL ACCEPTANCE - PASS`
- Accepted production: Levels 1-28
- Terminal supported level: Level 28
- Current candidate: none
- Level 29+: unsupported

## Starting state and authority

Starting authority was the accepted Level 27 production closeout, the Level 28
implementation report, and the Fuseball maximum correction report. The
correction report supersedes the implementation report's historical
`MaximumFuseballs = 3` candidate. The worktree also contained unrelated
pre-existing `.github`, AI-Log, MAME/reference, TEMP/private, and asset changes;
these were preserved and excluded from this closeout staging boundary.

## Manual acceptance

Neal manually tested Level 28 and reports overall gameplay PASS. The only
required correction was Fuseball maximum 3 to 1. After correction, Neal manually
verified against MAME and manually play-tested the 1-1 Fuseball configuration;
it passes.

Evidence classification:
`NEAL MANUAL MAME VERIFICATION / PROJECT ACCEPTANCE CORRECTION`.

## Final Level 28 configuration

- Displayed/effective level: 28
- Progression index: 27
- Canonical presentation owner: Level 12
- Ordinary enemy supply: 29
- Physical enemy slots: 7
- Flipper bounds: 0-5, ordinary selection disabled
- Tanker bounds: 1-2
- Spiker bounds: 1-1
- Pulsar bounds: 1-3
- Fuseball bounds: 1-1
- Minimum/maximum Fuseballs: 1/1
- Flipper/Tanker host speed: 3.5
- Spiker host speed: 1.5625
- Starting Spike raw: $A8
- Tanker cargo raw types: $03, $01
- Pulsar threshold: $A0
- Pulsar flip rate: $14
- Fuseball movement: $40 / $C0
- Shot holdoff: 20 ticks
- Enemy-shot capacity: 3
- Enemy-projectile speed: 5 host units/update

## Reuse and deferred behavior

Level 28 reuses `BelowRimFlipperProgram.Level12ConstantFlip` and the canonical
Level 12 production presentation. It has no Level-28-specific tube geometry,
projection, calibration, placement, or ExitZoom correction.

The Levels 27-32 fundamental-enemy reuse strategy remains accepted. Broader
Pulsar gameplay remains deferred until after Level 32. The shared Level 11/27
rim-entity rendering discrepancy remains deferred and is not a Level 28 blocker.

Natural progression is
`Level 27 -> ExitZoom -> Level 28 Approach -> Level 28 Playing`.
Level 28 is terminal and Level 29+ is unsupported.

## Validation

| Gate | Result |
|---|---|
| Level 28 focused production/composition tests | PASS - 6/6 |
| Level 28 Fuseball 1-1 selector/cap test | PASS |
| Level 12 to 28 Flipper reuse test | PASS |
| Level 12 to 28 canonical presentation test | PASS |
| Level 27 to 28 progression and terminal tests | PASS |
| Level 29 unsupported/direct-start tests | PASS |
| Shared 21-32 projectile translation regressions | PASS |
| `--invincible` Level 28 support | PASS |
| Frozen Levels 1-27 accepted-contract coverage | PASS |
| Levels 1-16 campaign profile | PASS; protected profile unchanged |
| Protected Level 17-origin recording | PASS; protected recording unchanged |
| Full solution suite | PASS - 2224/2224 |
| Fresh non-incremental Release build | PASS - 0 warnings, 0 errors |
| `git diff --check` | PASS |

No MAME or interactive-game session was launched. No profile or recording was
regenerated.

## Documentation changes

Updated:

- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-BEHAVIOR-SPEC.md`

Recorded the Levels 1-28 checkpoint, manual acceptance, Fuseball 1-1 correction,
Level 12 Flipper/presentation reuse, final Level 28 configuration, stable
projectile translation, Levels 27-32 reuse strategy, terminal boundary, and
deferred Pulsar/rim-entity issues.

## Staged inventory

Staging is limited to the Level 28 production implementation and tests,
Level 27 to 28 progression and boundary updates, directly dependent shared
support, durable documentation, and relevant Level 28 AI-Log artifacts.

Excluded:

- `.github/copilot-instructions.md`
- Process Audits and Session Thoughts
- MAME recordings, traces/dumps, screenshots, videos
- TEMP/private scratchpads and local reference assets
- unrelated or rejected experiments

## Commit and push

- Closeout commit SHA: `fd917cf305631d915c9579b7eb42c8621304b9e7`
- Commit message: `Complete accepted Level 28 production`
- Push: **PASS** - `master -> origin/master`

## Independent GitHub verification

**PASS:** GitHub reports the closeout commit on `master` with the expected SHA
and message. Remote `master` resolves to the same SHA. The Level 28 production
configuration, Level 28 tests, and accepted Levels 1-28 durable checkpoint
were retrieved from the remote branch and verified.

## Final repository state

At closeout completion, local `master` and `origin/master` matched the closeout
commit, the staging area was clean, and no Level 28 changes remained unstaged.
The pre-existing `.github/copilot-instructions.md` modification and unrelated
untracked AI-Log, reference, MAME, TEMP/private, and local artifacts remained
untouched and outside the commit.

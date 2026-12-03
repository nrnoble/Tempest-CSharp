# Level 31 Selector-Dispatch Correction

Date: 2026-12-03

## Executive summary

**LEVEL 31 SELECTOR DISPATCH CORRECTED — READY FOR MANUAL RETEST.** Level 31's
production mixed-enemy factory now selects its own wave policy before the
shared Level 11 parameter-baseline branch. A production-path regression
observes a required non-Spiker species coexisting with exactly one Spiker.
The Level 11 parameter baseline remains enabled; configuration values,
enemy fundamentals, speed, and Levels 1–30 behavior were not changed.
Manual acceptance remains pending.

## Authority and starting state

- The [serialized-admission investigation](./2026-12-03-level31-serialized-enemy-admission-investigation-report.md)
  controlled the correction. It identified `CreateLevel3MixedEnemy` branch
  precedence as the first incorrect decision; the isolated Level 31 selector
  and configuration were not defended as sufficient integration evidence.
- The [bounded Level 31 implementation report](./2026-12-02-bounded-level31-implementation-report.md)
  remains historical candidate evidence. Neal's observed failure and the
  current investigation superseded its selector assumption. Level 31 remains
  a candidate; Levels 1–30 remain accepted/frozen; Level 32+ remains
  unsupported.
- Starting branch `master`, HEAD `87d5853412f65b584d169d0b0b5d6afaa0b662cc`,
  tracking `origin/master`; index empty. The worktree was already substantially
  dirty, including the untracked Level 31 candidate source/test and numerous
  unrelated tracked/untracked records and project changes. Those changes were
  preserved. No staging, commit, or push occurred.
- No ROM investigation, MAME launch, or interactive game launch was performed.

## Pre-change characterization

**PASS — 1/1.** Before changing dispatch, a bounded production test started a
Level 31 game and waited for its real production Spiker and ready Egg. At the
factory seam, the Level 11 selector's forced second-Spiker result conflicted
with Level 31's maximum-one admission guard; the factory returned `null`, and
the Egg identity remained `Unselected/Egg`. A comparison of the two selector
results established that Level 31's own policy offered required non-Spiker
choices. The full wave was not simulated.

## Change

### Production

Moved only the `UsesLevel31RomWavePolicy` selector branch within
`CreateLevel3MixedEnemy`, placing it before
`UsesLevel11RomWavePolicy || UsesLevel11ParameterDevelopmentBaseline`.
Level 31 therefore dispatches to `Level31WaveSelection.SelectOriginalType`;
other levels continue through their existing branches.

`UsesLevel11ParameterDevelopmentBaseline` remains enabled in Level 31
configuration for its other accepted shared consumers. The Level 31
configuration, caps, Tanker conversion/cargo behavior, Flipper program,
presentation, and speed were not changed.

### Regression coverage

In the existing untracked Level 31 candidate test file:

- Added a bounded natural production-path regression. It advances the Level
  31 simulation until one Spiker coexists with a Tanker, Pulsar, or Fuseball,
  proving production admission is no longer serialized as one Spiker at a
  time and the maximum-one Spiker constraint remains intact.
- Added factory-seam ownership checks using real production Eggs for Levels
  11, 15, and 30: Level 11 and Level 15 retain their intended Level 11
  baseline result, while Level 30 keeps its own selector result.
- Extended the Level 31/Level 15 Tanker reuse test to verify natural release
  still produces two cargo Flippers.

No species sequence is required by the concurrency regression.

## Validation

| Gate | Result |
|---|---|
| Pre-change production-path characterization | **PASS — 1/1** |
| Focused Level 31, Level 11, Level 15, Level 30, Level 16, and Level 18 tests | **PASS — 62/62** |
| Level 31 species bounds and manually verified caps | **PASS** — Pulsars 4, Fuseballs 1, Spikers 1 |
| Tanker/two-Flipper cargo and Level 15 Flipper reuse | **PASS** |
| Level 11/15/30 selector ownership | **PASS** |
| Level 30→31 progression; Level 31 terminal and Level 32 unsupported | **PASS** |
| Level 15↔31 presentation reuse | **PASS** |
| Stable projectile translation and global Level 31 `--invincible` | **PASS** |
| Protected Levels 1–16 profile | **PASS — 1/1**, checkpoints/final telemetry matched; profile unchanged |
| Protected Level 17-origin recording | **PASS** — headless playback reached 2609/2609 frames, zero remaining, `RecordingCompleted`, Level 18 `PlayerDying` |
| Full solution suite (`--blame-hang-timeout 5m`) | **PASS — 2,251/2,251** |
| Fresh non-incremental Release build | **PASS — 0 warnings, 0 errors** |
| `git diff --check` | **PASS** |
| MAME / interactive game | **NOT RUN**, as required |

During test refinement, an initial post-change scenario continued advancing
after a ready Egg was validly blocked by the full seven-slot field and reached
`PlayerDying`. This was a test-boundary error, not a production regression.
The permanent integration regression now stops at the first coexistence state;
the bounded pre-change factory characterization separately records the
original selector conflict.

Protected profile and recording inputs were read-only and were not regenerated
or modified.

## Scope and Git disposition

- Production change: selector dispatch precedence only.
- Directly related tests: Level 31 production admission, accepted Level 11/15/30
  selector ownership, and Level 31 two-Flipper cargo release.
- Level 31 manually verified caps remain unchanged: `MaximumPulsars = 4`,
  `MaximumFuseballs = 1`, `MaximumSpikers = 1`.
- Speed remains unchanged. Record:
  `LEVEL 31 SPEED TRANSLATION — SEPARATE MANUAL-RETEST FOLLOW-UP`.
- Existing unrelated worktree changes and local assets remain untouched.
- Nothing is staged, committed, or pushed.

## Manual handoff

Automated validation is complete; Neal's manual acceptance is still required.
Run:

```powershell
dotnet run --project src\Tempest.Game -- --start-level 31 --lives 10
dotnet run --project src\Tempest.Game -- --start-level 31 --lives 10 --invincible
dotnet run --project src\Tempest.Game -- --start-level 30 --lives 10
```

Focus on natural multi-species concurrency (no long serial Spiker chain),
multiple enemies coexisting, caps of four Pulsars / one Fuseball / one Spiker,
Tanker admission and normal two-Flipper cargo release, Level 15 Flipper and
presentation reuse, wave completion, and Level 31 terminal behavior. Observe
enemy climb speed only as a separate follow-up; do not accept it as part of
this correction.

Manual acceptance: **PENDING**. Candidate remains unaccepted; stop for Neal.

LEVEL 31 SELECTOR DISPATCH CORRECTED — READY FOR MANUAL RETEST

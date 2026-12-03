# Bounded Level 32 Implementation Report

Date: 2026-12-03

## Status

**IMPLEMENTATION PASS — AUTOMATED VALIDATION COMPLETE; MANUAL ACCEPTANCE PENDING.**

## Starting checkpoint and repository state

- Accepted production: Levels 1–31; Level 31 terminal; Level 32+ unsupported.
- Branch: `master`; HEAD and `origin/master`:
  `63fedfd3969499399559e84aabeba1f227c2e113`.
- Index was clean. Existing tracked modifications to
  `.github/copilot-instructions.md`, the Level 30 closeout report, and the
  Level 31 closeout report were preserved. The Level 31 report change is its
  final remote-verification synchronization.
- Numerous pre-existing untracked prompts/reports, Process Audits, Session
  Thoughts, MAME/reference files, and protected local/user material were
  preserved. No staging, commit, or push is authorized.
- Current authority read: the Level 31 final closeout, its selector-dispatch
  and speed-translation corrections, current Level 31 behavior/development
  records, Level 31 production source/tests, and local ROM parameter rows and
  consumers. The older correction reports’ pending statuses are superseded
  for Level 31 by the final closeout’s explicit manual acceptance.
- No MAME or interactive game launch; no Flipper movement research.

## Level 32 configuration sheet — established before production edits

| Field | Level 32 value | Authority/source | Existing C# representation | Evidence classification |
|---|---|---|---|---|
| Displayed / effective parameter level | 32 / 32 (`$20`) | ROM level counter and `$92c5-$92d4` parameter-row setup; current C# level numbering | `DisplayedLevel`, `EffectiveGameplayParameterLevel` | ROM-BACKED DATA |
| Progression index / board / palette | 31 / 15 / 1 | Existing campaign indexing and second-cycle palette model | `ProgressionIndex`, `BoardIndex`, `PaletteIndex` | PROJECT TRANSLATION |
| Canonical tube/presentation owner | Level 16 | Repeated 16-shape mapping; current metadata and renderer safeguards | `Level16Production.Definition`; canonical presentation mapping | ACCEPTED REPEATED BEHAVIOR |
| Ordinary original supply | 27 | `wave_enemies`, ROM parameter row `$20`, range `$1b-$27` | `Level32WaveSelection.OrdinaryEnemySupply` | ROM-BACKED DATA |
| Physical enemy-record envelope | 7 (ROM `max_enm` last index `$06`) | `max_enm` table and indexed record consumer | `Level32WaveSelection.MaximumPhysicalEnemySlots` | ROM-BACKED DATA / PROJECT TRANSLATION |
| Flipper minimum/maximum and eligibility | 0 / 5; ordinary original Flippers are ineligible | `min_flippers`, `max_flippers`; `$9a0e-$9a1f` and `$9a67-$9a79` only select types with nonzero minimum | Level 32 selector returns no ordinary Flippers; `AllowsOrdinaryFlipperSelection=false` | ROM-BACKED DATA |
| Tanker minimum/maximum | 1 / 1 | `min_tankers`, `max_tankers`, row `$20` | `Level32WaveSelection` bounds | ROM-BACKED DATA |
| Spiker minimum/maximum | 1 / 2 | `min_spikers`, `max_spikers`, row `$20` | `Level32WaveSelection` bounds | ROM-BACKED DATA |
| Pulsar minimum/maximum | 2 / 2 | `min_pulsars`, `max_pulsars`, row `$20`; selector consumer compares active counts against minima | `Level32WaveSelection` bounds | ROM-BACKED DATA |
| Fuseball minimum/maximum | 1 / 1 | `min_fuzzballs`, `max_fuzzballs`, row `$20` | `Level32WaveSelection` bounds | ROM-BACKED DATA |
| Tanker cargo codes / identities | `$01` / `$01`; two Flipper identities | `tanker_load+2/+3`, row `$20`; accepted Level 16 cargo mapping | Level 32 raw cargo constants; production ledger release uses shared Tanker lifecycle | ROM-BACKED DATA / PROJECT TRANSLATION |
| Raw Flipper/Tanker speed input | `$8B` | `spd_flipper_lsb`: row `$1a-$20`, base `$9D`, increment `$FD` per level; Level 32 is offset 6 | `Level32WaveSelection.FlipperSpeedRaw` | ROM-BACKED DATA |
| Practical Flipper/Tanker host speed | `3.09375` | Stable practical higher-level model; equals accepted Levels 30–31 and is near accepted Level 29 | `Level32WaveSelection.MediumFlipperTankerSpeed` | PROJECT TRANSLATION |
| Spiker raw / practical speed | `$D0` / `1.5` | `spd_spiker_lsb` row `$15-$20`; host translation matches accepted Level 27 model | `Level32WaveSelection.SpikerSpeedRaw` / `MediumSpikerSpeed` | ROM-BACKED DATA / PROJECT TRANSLATION |
| Starting Spike raw | `$A8` | `wave_spikeht` cycle position 16 | `StartingSpikeHeightForDisplayedLevel(32)` | ROM-BACKED DATA / PROJECT TRANSLATION |
| Pulsar threshold / pulse beat / flip rate | `$A0` / `$04` / `$28` | `$0157`, `$0147`, and `pulsar_fliprate` parameter tables at row `$20` | `Level32WaveSelection` raw constants and configured `PulsarMovement` | ROM-BACKED DATA |
| Pulsar movement | Fixed `1.375`; deep-side `5.0`, independent of Tanker/Flipper speed | Accepted shared higher-level movement model; no Level 32 behavioral research | `PulsarMovementConfiguration` | ACCEPTED REPEATED BEHAVIOR / PROJECT TRANSLATION |
| Medium Pulsar firing | Disabled | `pulsar_fire` threshold begins after Level 32 | Level 32 constant | ROM-BACKED DATA |
| Fuseball movement flag / probability | `$40` / `$C0` | `fuzz_move_flg` alternating row `$11-$20`; `fuzz_move_prb` row | Level 32 raw constants | ROM-BACKED DATA |
| Shot holdoff / active enemy-shot capacity | `$14` / 3 (last slot index `$02`) | `shot_holdoff`, `enm_shotmax`, row `$20` | Effective level holdoff and Level 32 shot-cap constant | ROM-BACKED DATA / PROJECT TRANSLATION |
| Enemy-shot raw input / host movement speed | `$C0` / 5 host units/update | `enm_shotspd_lsb`; accepted shared Levels 21–32 projectile translation | `EnemyBulletMovementSpeed` | ROM-BACKED DATA / PROJECT TRANSLATION |

ROM selector/policy semantics: maxima bound active type availability and the
physical record envelope; minima are active-count obligations, not final
whole-wave totals. The ROM consumer at `$99a5-$9a86` prioritizes available
unsatisfied minima and then uses additional selection rules. Ordinary Flippers
are excluded by the consumer's nonzero-minimum checks despite maximum 5.
Starting Spikes, ordinary original supply, seven active records, and two
Tanker cargo identities remain distinct accounting concepts.

The ROM source header comment says Pulsar minimum is 3 for Levels 17–32, but
the active `min_pulsars` payload at `$9607_1b` gives 2 for `$11-$20`, and the
ROM consumer uses the loaded minimum in its active-count comparison. Level 32
therefore uses minimum 2. This data/comment discrepancy is recorded rather
than silently copied from the comment.

## Selector/policy ownership

- Owner: **the distinct Level 32 ROM-configuration selector**.
- Reason: Level 32’s ROM-backed active bounds (notably Pulsar 2/2, Tanker
  1/1, and Spiker 1/2) are not represented by either the Level 16 or Level 31
  selector. Reusing an existing selector would apply incorrect caps or
  eligibility.
- Production route: the real `TempestGame.CreateLevel3MixedEnemy` factory.
  The Level 32 selector branch must precede the shared Level 11 parameter
  baseline and any Level 16 compatibility behavior.
- Potential overlap: Level 32 retains the accepted Level 11 parameter
  baseline for its shared consumers, but that baseline must not own Egg
  selection. Level 16 Flipper/cargo reuse is represented separately from
  Level 16 selector ownership.
- Production proof: a real Level 32 Egg passed through
  `TempestGame.CreateLevel3MixedEnemy` selected Pulsar through the Level 32
  owner, ahead of the Level 11 baseline. A bounded natural production scenario
  satisfied required species, respected per-species bounds, and stayed within
  the seven-record envelope.

## Practical speed preflight

| Displayed Level | Raw speed input | Accepted/proposed host speed | Manual status |
|---|---:|---:|---|
| 29 | `$94` | `3.375` | Accepted |
| 30 | `$9D` | `3.09375` | Accepted |
| 31 | `$60` | `3.09375` | Accepted; frozen |
| 32 | `$8B` | `3.09375` candidate | Manual acceptance pending |

Level 32’s candidate host speed is the same as accepted Levels 30–31, differs
from Level 29 by only `0.28125`, and is not a practical outlier. This is a
project translation, not a literal raw-byte conversion. With projectile speed
5, configured projectile-over-Tanker relative movement is `1.90625` per
update. Level 32 Pulsar deep-side speed is explicit `5.0`, not aliased to
the Flipper/Tanker constant.

The accepted Level 31 closeout's host speed `3.09375`, raw input `$60`, and
ordinary supply 31 remain frozen. The local ROM row at effective index `$1f`
would resolve the Flipper speed table to `$8e` and `wave_enemies` to `$1b`
(27). This Level 31 source/configuration discrepancy is not reconciled here
and does not authorize changing Level 31; Level 32 uses its independently
verified `$20` row (`$8b`, supply 27) and the accepted practical host-speed
translation.

## Enemy Composition Verification

**Classification: VARIABLE COMPOSITION.**
**Result: PARTIALLY VERIFIED - NON-BLOCKING.**

- **ROM identity and rows:** displayed/effective Level 32 consumes parameter
  index `$20`. Relevant rows are in
  [Tempest Rom Source code.md](../../Reference/arcade/Tempest%20Rom%20Source%20code.md),
  including the table dispatcher around lines 2690–2850 and the species
  consumer around lines 3290–3490.
- **Ordinary supply:** 27, HIGH confidence. `wave_enemies` row `$1b-$27`
  supplies `$1b` at index `$20`.
- **Physical record envelope:** 7, HIGH confidence. `max_enm` is index `$06`;
  the consumer treats the value as the last index and uses `max_enm + 1`.
- **Species eligibility and active bounds:** HIGH confidence for each field.
  Flipper 0/5 is not ordinary-selectable because the ROM’s single-type and
  remaining-type branches require nonzero minimum; Tanker 1/1; Spiker 1/2;
  Pulsar 2/2; Fuseball 1/1. The source header comment claiming Pulsar minimum
  3 for Levels 17–32 conflicts with the active payload value 2 and its consumer;
  the payload/consumer governs.
- **Minimum/maximum meaning:** HIGH confidence that minima are active-count
  obligations and maxima constrain availability; they are not final whole-wave
  species totals.
- **Cargo and identity sources:** MEDIUM confidence in exact semantic
  equivalence. Level 32 raw Tanker cargo codes are `$01/$01`; accepted Level 16
  mapping and a Level 32 production-ledger test materialize two Flipper cargo
  identities. Ordinary original supply, active physical records, latent/live
  cargo, cargo re-entry, generic reconstruction/conversion, and starting
  Spikes remain distinct. The Level 32 production release validates both
  identities and the shared repeating-24 cargo route.
- **Selection and randomness:** ROM-backed remaining-type order uses the
  POKEY2 random input at `$9a61`, after available unsatisfied minima and a
  special Spiker/Tanker branch. C# applies required minima first, then seeded
  random selection among remaining eligible types. Identity selection is
  variable; the fixed-seed production test is deterministic. Exact ROM random
  weighting/order is not claimed equivalent; no additional Level 32-specific
  lane/timing randomness is inferred.
- **C# equivalence:** MEDIUM confidence. The configured supply, species
  eligibility/bounds, cargo identity lifecycle, and physical envelope are
  covered by selector and production-path tests. The C# selector deliberately
  retains the project’s shared minimum-first policy and does not claim exact
  equivalence to every ROM random-ordering detail or final wave total.
- **Unresolved:** exact distribution of remaining species choices and
  exhaustive whole-wave totals. These are non-blocking because required
  species, supply, identity accounting, and physical limits are established
  and production-path admission tests pass.

## Implementation and changed files

- Added `src/Tempest.Game/Levels/Level32WaveSelection.cs` with Level 32 row
  constants, minimum-first type selection, species caps, physical admission,
  and cargo admission.
- Extended `LevelConfiguration`, `LevelProgression`, and
  `TempestGame.CreateLevel3MixedEnemy` for Level 32 configuration, production
  ownership/consumers, direct startup, and Level 31→32 natural progression.
- Added the narrow `UsesLevel16FlipperCargoReuse` policy for Level 32's accepted
  Flipper/cargo route without importing Level 16 selector, Spiker-firing, or
  other unrelated policy ownership. Extended `Tanker` cargo dispatch to use it.
- Added `Level32ProductionTests.cs` for direct/natural startup, Level 33
  rejection, config rows, selector ownership, mixed admission, species/record
  caps, Flipper/cargo reuse, production-ledger cargo release, and invincibility.
- Extended projectile-lead coverage to Level 32. Updated only campaign-boundary
  assertions and current-maximum diagnostics in affected tests; Levels 1–31
  gameplay assertions were not changed.
- Durable behavior/spec documents were not updated because manual acceptance
  is pending.

## Validation

Test platform: VSTest/xUnit v2, target `net9.0`, repository SDK `9.0.304`.
The VS Code test controller did not have these files discovered, so validation
used the repository's configured `dotnet test` command with `--no-restore`.

- **PASS** — focused Level 32/Level 31/Level 16/repeated-shape/Level 17/
  progression/projectile-lead regressions: 161 passed.
- **PASS** — protected Level 1–16 accepted campaign profile plus recording and
  headless playback tests: 87 passed.
- **PASS** — direct-start boundary and affected frozen-zone tests: 237 passed.
- **PASS** — Level 16/Level 32 cargo lifecycle tests: 21 passed.
- **PASS** — final focused Level 32 composition and cargo tests: 9 passed.
- **PASS** — final full solution suite: 2,263 passed, 0 failed, 0 skipped.
- **PASS** — fresh non-incremental Release rebuild:
  `dotnet build TempestCSharp.slnx -c Release --no-restore -t:Rebuild`;
  0 warnings, 0 errors.
- **PASS** — protected Level 17-origin recording
  `TEMP/GameplayRecordings/lvl-17-test.json` completed through the headless
  production playback runner: boundary 2,609/2,609, 0 frames remaining,
  Level 17→18 progression. Recording contents were not opened or modified.
- **PASS** — `git diff --check`.
- No interactive game or MAME was launched.

An initial focused compile identified a missing rendering namespace in the new
test file; it was added and the focused run passed. The first full run exposed
stale tests treating Level 32 as unsupported, including input-file validation.
Those boundary expectations were moved to Level 33, then affected tests and the
full suite passed.

## Manual handoff and disposition

Manual gameplay acceptance remains **PENDING Neal**. Copilot did not launch the
interactive game. After automated validation, use:

```powershell
dotnet run --project src\Tempest.Game -- --start-level 32 --lives 10
dotnet run --project src\Tempest.Game -- --start-level 31 --lives 10
dotnet run --project src\Tempest.Game -- --start-level 32 --lives 10 --invincible
```

Starting Git state and all unrelated/pre-existing work remain preserved. No
files were staged; no commit or push was made. Level 32 remains a candidate,
Level 33+ remains unsupported, and accepted Levels 1–31 remain frozen except
the authorized terminal/progression boundary. The required Process Audit is
paired at
[2026-12-03-level32-implementation-process-audit.md](../Process%20Audits/2026-12-03-level32-implementation-process-audit.md).

Completion token: `TEMPEST-END-BOUNDED-LEVEL32-IMPLEMENTATION-COMPLETE`

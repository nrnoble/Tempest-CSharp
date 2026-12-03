# Bounded Level 29 Implementation Report

Date: 2026-12-02

## Executive summary

**CANDIDATE IMPLEMENTATION COMPLETE — automated validation PASS; manual
acceptance pending.** Levels 1-28 remain frozen except the authorized Level
28→29 progression boundary; Level 30+ remains unsupported. No MAME or
interactive-game session was launched. No files have been staged, committed,
or pushed.

## Starting checkpoint and repository state

- Accepted production: Levels 1-28.
- Terminal supported level: Level 28.
- Current candidate: displayed Level 29 only.
- Starting branch: `master`.
- Starting `HEAD` and `origin/master`: `53148d12f51875aa0a3b4d091512484ae552f0a4`.
- Starting index: clean.
- Existing tracked worktree modification: `.github/copilot-instructions.md`;
  preserved and excluded.
- Existing untracked Process Audits, prompts/reports, reference, MAME, and
  local artifacts were preserved and excluded. The Level 29 prompt, report,
  and required Process Audit are task artifacts; only authorized source and
  test files were changed.
- The Level 28 accepted final closeout is current and confirms Levels 1-28
  accepted, Level 28 terminal, Level 29+ unsupported.

## Current authority and scope

Read first:

- `AI-Logs/Reports/2026-12-02-level28-final-closeout-report.md`
- `TEMPEST-BEHAVIOR-SPEC.md`, “Level 28 final closeout”
- `TEMPEST-DEVELOPMENT-NOTES.md`, “Accepted production Level 28”

The Level 28 closeout is the current accepted baseline. Its Level 12
presentation/Flipper reuse, shared Level 21-32 enemy-projectile translation,
global `--invincible`, actor fundamentals, and Level 27-32 reuse policy remain
in force. This milestone does not reopen those decisions or change Level 28
except its authorized natural progression to Level 29.

Level 29 Flippers use the accepted Level 13 semantic behavior. No Level 29
Flipper P-code, selector, or movement behavior was investigated. Level 29
presentation uses canonical owner Level 13 and adds no geometry, projection,
calibration, placement, or ExitZoom correction.

## Level 29 configuration sheet

| Field | Level 29 value | Authority/source | Existing C# representation | Evidence classification |
|---|---|---|---|---|
| Displayed/effective level | 29 | ROM effective-level setup at `$92c5-$92d4`; current Level 28 indexing convention | `DisplayedLevel`, effective-level override | ROM-BACKED DATA |
| Progression index | 28 | Production chain decision | `ProgressionIndex` | PROJECT DECISION |
| Canonical presentation | Level 13, shape row 14 | Repeating 16-shape mapping; current presentation owner | `Level13Production.Definition` | ACCEPTED REPEATED BEHAVIOR |
| Palette | Cycle 1, palette index 1 | `RomPaletteCatalog` | `PaletteIndex` | ROM-BACKED DATA |
| Ordinary original supply | 27 | `wave_enemies`, `$9607_4f`, range `$1b-$27` | `Level29WaveSelection.OrdinaryEnemySupply` | ROM-BACKED DATA |
| Enemy-record envelope | `max_enm=$06`; seven physical record indices, 0-6 | `max_enm` table and consumers at `$97cb-$97dc`, `$98a7-$98b7` | `MaximumPhysicalEnemySlots=7` | ROM-BACKED DATA / PROJECT TRANSLATION |
| Flippers | Minimum 0, maximum 5; ordinary selection remains disabled | `min_flippers` / `max_flippers` tables | Existing selector policy | ROM-BACKED DATA |
| Tankers | Minimum 1, maximum 1 | `min_tankers` / `max_tankers` tables | `Level29WaveSelection` selector | ROM-BACKED DATA |
| Spikers | Minimum 1, maximum 2 | `min_spikers` / `max_spikers` tables | `Level29WaveSelection` selector | ROM-BACKED DATA |
| Pulsars | Minimum 2, maximum 2 | Explicit `$9607_1b` / `$9607_1f` chunks at effective level `$1d` | `Level29WaveSelection` selector | ROM-BACKED DATA; MEDIUM confidence due to disassembly-comment and frozen Level 28 translation conflicts |
| Fuseballs | Minimum 1, maximum 1 | `min_fuzzballs` / `max_fuzzballs` tables | `Level29WaveSelection` selector | ROM-BACKED DATA |
| Tanker cargo | Raw types `$01`, `$01` | `tanker_load+2` / `tanker_load+3` tables | Existing cargo identity/lifecycle | ROM-BACKED DATA |
| Starting Spike | Raw along coordinate `$A0`; translated height about `142.857` | `wave_spikeht`, 16-cycle position 13; existing host conversion | `StartingSpikeHeightForDisplayedLevel(29)` | ROM-BACKED DATA / PROJECT TRANSLATION |
| Flipper behavior | Accepted Level 13 behavior | Current user task and accepted repeated-pattern policy | `BelowRimFlipperProgram.Level9SpikeSensitive` | ACCEPTED REPEATED BEHAVIOR |
| Flipper/Tanker speed | Raw `$94`; host speed `3.375` | `spd_flipper_lsb` range `$1a-$20`, base `$9D`, step `-$03`; existing host fixed-point mapping | `MediumFlipperTankerSpeed` | ROM-BACKED DATA / PROJECT TRANSLATION |
| Spiker speed | Raw `$D0`; host speed `1.5` | `spd_spiker_lsb`, range `$15-$20` | `SpikerSpeedRaw`, `MediumSpikerSpeed` | ROM-BACKED DATA / PROJECT TRANSLATION |
| Pulsar parameters | Threshold `$A0`; pulse beat `$04`; flip rate `$14`; firing disabled | `$0157`, pulse-beat, flip-rate, and `pulsar_fire` tables | Existing shared Pulsar movement configuration | ROM-BACKED DATA / PROJECT TRANSLATION |
| Fuseball movement inputs | Flag `$00`; probability `$C0` | `fuzz_move_flg` / `fuzz_move_prb` tables | Existing Fuseball configuration inputs | ROM-BACKED DATA |
| Enemy firing | Holdoff `$14` (20 C# ticks); shot last-slot index `$02` (capacity 3) | `shot_holdoff` / `enm_shotmax` tables | Existing holdoff and shot-capacity properties | ROM-BACKED DATA / PROJECT APPROXIMATION |
| Enemy projectile | Raw `$C0`; shared speed 5 host units/update | `enm_shotspd_lsb` and accepted Levels 21-32 translation | `EnemyBulletMovementSpeed` | ROM-BACKED DATA / ACCEPTED REPEATED BEHAVIOR |

The local disassembly defines the effective level as `curlevel + 1`, the
parameter-table lookup formats, the active enemy selector inputs, and the
shared table values. The explicit `min_pulsars` chunk sets effective levels
`$11-$20` to 2, and the `$1d` `max_pulsars` entry is 2. This conflicts with
the disassembly's prose summary (“17-32:3”) and the accepted Level 28 C#
translation (1-3). Level 28 remains frozen and unchanged; Level 29 uses the
explicit byte chunks and retains this evidence conflict for manual review.
No raw ROM file, MAME debugger, or online disassembly was used.

## Enemy Composition Verification

**Status: PARTIALLY VERIFIED — NON-BLOCKING.**

The Level 29 table row gives ordinary supply 27 and nonzero minima for
Tankers, Spikers, Pulsars, and Fuseballs. Flippers have minimum zero and are
not ordinarily selected; Tanker cargo identities remain separate from
ordinary supply. The per-species maxima are active-selection limits, not
guaranteed final whole-wave totals. The `$06` `max_enm` value is distinguished
from the seven physical record slots (indices 0-6). The Pulsar row is
PARTIALLY VERIFIED: explicit table bytes resolve Level 29 to 2/2, but the
source prose summary and accepted Level 28 C# translation disagree. This does
not authorize changing Level 28 or investigating deferred Pulsar fundamentals.

The implementation will reuse the existing Level 28 selector/admission
semantics with Level 29's own row values. Required minima are selected before
remaining eligible choices; random selection makes whole-wave species totals
variable, while fixed-seed simulation remains deterministic. No exhaustive
whole-wave enumeration or new selector behavior is in scope. Starting Spike
state, reserve Eggs, Tanker cargo, ordinary originals, and reconstructed
identities remain distinct through existing systems.

| Composition item | Confidence | Evidence / C# disposition |
|---|---|---|
| Ordinary original supply (27) | HIGH | ROM table row; `OrdinaryEnemySupply` |
| Physical record envelope (7) | HIGH | `max_enm=$06`, inclusive record indices 0-6; existing C# slot model |
| Flipper eligibility and min/max (ineligible ordinary selection, 0/5) | HIGH | ROM bounds; existing ordinary-selection policy remains disabled |
| Tanker eligibility and min/max (1/1) | HIGH | ROM bounds; existing selector |
| Spiker eligibility and min/max (1/2) | HIGH | ROM bounds; existing selector |
| Pulsar eligibility and min/max (2/2) | MEDIUM | Explicit Level 29 table bytes support 2/2; prose summary says 17-32:3 and accepted Level 28 C# uses 1/3. Preserve Level 28; candidate Level 29 follows the bytes pending manual acceptance. |
| Fuseball eligibility and min/max (1/1) | HIGH | ROM bounds; existing selector |
| Min/max semantics | HIGH | ROM comments/consumer: minima drive requirements; maxima cap availability |
| Tanker cargo types (1/1) | HIGH | ROM cargo tables; existing cargo lifecycle |
| Remaining selection / variability | MEDIUM | Existing random selector reused; no claim of exact ROM weighting/order or whole-wave final totals |
| Fixed/variable result | MEDIUM | VARIABLE COMPOSITION under existing randomized selector; deterministic for fixed seed |
| C# semantic equivalence | MEDIUM | Candidate implementation will protect configured bounds and identity/cargo separation; manual gameplay remains pending |

No required Level 29 configuration field is unknown. The selector and
production-path tests protect the configured requirements, caps, physical
envelope, cargo admission, and deterministic seeded variability. The unresolved
Pulsar evidence conflict is carried as medium confidence and is non-blocking
for this bounded candidate; exact arcade acceptance remains Neal's authority.

## Implementation and changed files

Level 29 production configuration, wave selection, Tanker cargo routing, and
natural progression were added by reusing existing actor, ledger, movement,
presentation, and projectile systems. Level 13's accepted Flipper semantic
policy and canonical presentation are reused. No new fundamental behavior was
introduced.

Changed source:

- `src/Tempest.Game/Levels/Level29WaveSelection.cs` (new)
- `src/Tempest.Game/Levels/LevelConfiguration.cs`
- `src/Tempest.Game/Levels/LevelProgression.cs`
- `src/Tempest.Game/TempestGame.cs`
- `src/Tempest.Game/Gameplay/Tanker.cs`

Changed tests:

- `tests/Tempest.Game.Tests/Level29ProductionTests.cs` (new)
- `tests/Tempest.Game.Tests/Level19ProductionTests.cs` (repeated-shape
  effective tube, player, Flipper, and lane-spike screen-space output)
- Necessary Level 28 terminal/unsupported-Level-29 expectations, direct-start
  boundaries, and campaign-end diagnostics in the affected production test
  files. Earlier-level gameplay assertions were not changed.

## Validation

| Gate | Result |
|---|---|
| Level 29 focused production tests | PASS — 8/8 |
| Level 13/29 Flipper reuse and repeated presentation | PASS — 30/30 with Level 19 shape-pair suite |
| Early-gate regression set (including Levels 13, 16, 18, 19, 28, 29, Tanker/projectile, progression, invincibility, and campaign profile) | PASS — 273/273 |
| Corrected Level 29 start/terminal boundary set | PASS — 54/54 |
| Levels 1-16 accepted campaign profile | PASS — profile matched and its bytes remained unchanged |
| Protected Level 17-origin recording `TEMP/GameplayRecordings/lvl-17-test.json` | PASS — headless playback completed at boundary 2609/2609; started at Level 17, reached Level 18, zero frames remaining |
| Full solution test suite, `--blame-hang-timeout 10m` | PASS — 2,235/2,235 |
| Fresh non-incremental Release build | PASS — 0 warnings, 0 errors |
| `git diff --check` | PASS |

The first full-suite attempt exposed three outdated Level 28 boundary
expectations (Level 29 recording-start rejection, Level 29 CLI-start rejection,
and Level 28 being terminal). Only these authorized boundary assertions were
updated; the affected tests then passed and the full suite passed on rerun.

The protected Level 17 recording was played through the existing headless
playback CLI; no interactive game or MAME was started. Profile/recording files
were not written or regenerated.

## Manual handoff

Automated validation has passed; manual acceptance remains pending. Neal should
run:

```powershell
dotnet run --project src\Tempest.Game -- --start-level 29 --lives 10
dotnet run --project src\Tempest.Game -- --start-level 28 --lives 10
dotnet run --project src\Tempest.Game -- --start-level 29 --lives 10 --invincible
```

Acceptance focus: canonical Level 13 presentation and Flipper behavior,
Level 28→29 transition, natural Tanker cargo, existing Spiker/Pulsar/Fuseball
fundamentals, Tanker projectile lead, wave completion, Level 29 terminal
behavior, and no regression in Levels 1-28. Do not launch the game from this
agent turn.

## Git disposition

No staging, commit, or push is authorized. The pre-existing `.github` change,
pre-existing untracked AI-Logs/reference/MAME/session material, and protected
user assets remain excluded. Manual acceptance is pending. Candidate status:
`LEVEL 29 STABLE FOR MANUAL TESTING`.

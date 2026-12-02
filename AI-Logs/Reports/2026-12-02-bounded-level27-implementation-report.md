# Bounded Level 27 Implementation Report

Date: 2026-12-02

## Status

**IMPLEMENTATION PASS — manual acceptance pending.** Level 27 is implemented as
the sole candidate production level. Levels 1-26 remain the frozen accepted
zone; Level 27 is terminal and Level 28+ remains unsupported. This is not
Neal's manual gameplay acceptance.

## Starting state and authority

- Branch: `master`
- Tracking: `origin/master`
- Starting/final HEAD: `7f93bba71eb1077e223db9ece2738688ee84aaac`
- No staged changes at start or finish; no commit or push.
- The worktree was already dirty, including edits in tests and `.github`, and
  numerous untracked AI-Logs/reference artifacts. Those were preserved. Only
  directly related boundary assertions were integrated into pre-existing test
  edits.
- Immediate authority: `AI-Logs/Reports/2026-12-02-level26-final-closeout-report.md`
  and current production source. It records Levels 1-26 accepted, Level 26
  terminal at baseline, and the shared effective-Level-21-through-32 enemy
  projectile translation of 5 host units/update.
- Durable behavior documents were not updated because manual acceptance is
  still pending.

## Scope and implementation

Added Level 27 production configuration and progression, with effective level
27, progression index 26, board index 10, canonical shape row 8, cycle-1
palette, 27 ordinary originals, and the existing Level 11 definition and
presentation. Level 27 reuses the accepted Level 11 `BelowRimFlipperProgram`
semantic; no Level-27 Flipper movement program was decoded or added. Level 26
continues naturally through ExitZoom to Level 27 Approach/Playing. Direct-start
CLI forms accept Level 27, Level 27 is terminal, and Level 28 is rejected.
Global `--invincible` remains DEVELOPMENT-ONLY and works with Level 27.

Shared Level 21-32 enemy projectile movement remains 5 host units/update. No
Level-27-specific geometry, calibration, placement, or projectile speed was
introduced.

## Level 27 configuration sheet

ROM evidence below is from the local Rev. 2 disassembly,
`Reference/arcade/Tempest Rom Source code.md`; no raw ROM files or external
disassembly were used. ROM values are distinguished from their C#
representations.

| Field | ROM evidence / semantic interpretation | C# representation |
|---|---|---|
| Displayed/effective identity | Current level index 27 (`$1B`) | Displayed/effective 27; progression index 26 |
| Board/shape/palette | Canonical shape row 8; repeated first-cycle shape owner is Level 11 | Board index 10; `Level11Production.Definition`; palette cycle index 1 |
| Ordinary original supply | `$wave_enemies` row for `$1B-$27`: raw `$1B` (`9607_4F`, lines 2841-2845) | 27 ordinary originals |
| Physical enemy-record envelope | `$max_enm` raw `$06` (`9607_4B`, line 2832); `$97CB` scans from that index down through zero (lines 3109-3119), so the envelope is 7 records | Maximum physical slots 7; admission keeps Tanker cargo separate from ordinary supply |
| Flippers | Minimum 0 for levels 5-99; maximum 5 for `$1A-$63` (`9607_13/17`, lines 2766-2776). The ROM consumer skips types with zero minimum at `$9A15-$9A20` and `$9A6A-$9A79` (lines 3402-3412, 3446-3459), so ordinary Flippers are ineligible despite the nonzero maximum. | Minimum 0, maximum 5; ordinary selection disabled. Tanker cargo Flippers are separate identities. |
| Tankers | Minimum 1 for `$11-$20`; maximum 1 for `$1B-$20` (`9607_23/27`, lines 2777-2792) | Minimum/maximum 1 |
| Spikers | Minimum 1 for `$14-$20`; maximum 2 at `$1B` (`9607_2B/2F`, lines 2740-2764) | Minimum 1, maximum 2 |
| Pulsars | Minimum 2 for `$11-$20`; maximum 2 at `$1B` (`9607_1B/1F`, lines 2794-2802) | Minimum/maximum 2 |
| Fuseballs | Minimum and maximum 1 for `$1B-$20` (`9607_33/37`, lines 2803-2814) | Minimum/maximum 1 |
| Tanker cargo | Both cargo-type table entries resolve to `$01` at `$1B` (`tanker_load+2/+3`, table lines 2733-2739; pointers lines 2892-2895). The accepted C# Tanker representation carries two Flipper identities. | Cargo type `$01`; `Tanker.CarriedFlipperCount` is 2 |
| Nominal Flipper/Tanker speed | Level `$1B` is in the `$9D` Flipper-speed range (`9607_67`, lines 2708-2715); the existing speed translation is used | 3.09375 host units/update |
| Spiker speed | Level `$1B` is in the `$D0` range (`9607_5F`, lines 2720-2725); existing speed translation is used | 1.5 host units/update |
| Starting Spike | `$wave_spikeht` row (`9607_53`, lines 2834-2840) gives raw `$B0` for Level 27 | Existing mapping `(0xF0 - raw) * Level.Depth / 224`; with depth 400, approximately 114.286 |
| Shot holdoff / shot slots | `$shot_holdoff` is `$14` and `$enm_shotmax` is `$02` at `$1B` (`9607_0B/0F`, lines 2699-2707); slot field is max-minus-one | Holdoff 20 ticks; 3 active enemy-shot slots |
| Nominal enemy-shot raw speed | `$enm_shotspd_lsb` is `$C0` (`9607_63`, lines 2718-2719) | Nominal medium conversion is 3; actual shared C# projectile movement remains the accepted 5 host units/update |
| Pulsar parameters | Threshold `$A0` in `$0157` data (`9607_3B`, lines 2725-2728); pulse beat `$04` (`9607_3F`, lines 2729-2732); flip-rate data (`9607_57`, lines 2815-2821); the firing flag table is separate (`9607_03`, line 2854) | Existing shared Pulsar movement configuration; no Level-27-specific behavior engine |
| Fuseball parameters | Movement flag `$00` for `$11-$20` and probability `$C0` for `$11-$27` (`9607_6B/6F`, lines 2822-2830) | Preserved as Level 27 ROM configuration values |

The source parameter pointer table at `$9607-$9673` maps these update tables to
the corresponding runtime fields (lines 2860-2915). The accepted Level 21-32
projectile translation, not the nominal ROM speed byte, controls runtime
projectile movement.

## Enemy Composition Verification

**Result: PARTIALLY VERIFIED — NON-BLOCKING.**

| Verification item | Finding | Confidence |
|---|---|---|
| ROM identity/index | Level 27 is effective `$1B`; its active level-range rows are the `$1B` entries/ranges listed above. | HIGH |
| Ordinary original supply | 27, from `$wave_enemies`; this is ordinary original supply, not a simultaneous actor count. | HIGH |
| Physical record envelope | `$max_enm=$06` is inclusive and permits seven records. | HIGH |
| Species eligibility | Ordinary Flipper selection is ineligible because its minimum is zero and the ROM consumer explicitly skips zero-minimum species. Tanker, Spiker, Pulsar, and Fuseball are eligible with nonzero minima. | HIGH |
| Per-species minimum/maximum | Flipper 0/5, Tanker 1/1, Spiker 1/2, Pulsar 2/2, Fuseball 1/1. The ROM consumer uses minima as active minimum constraints and maxima as per-type creation limits, not final whole-wave totals. | HIGH |
| Tanker cargo | Two cargo identities are type `$01` Flippers. Cargo release/re-entry and ordinary supply remain separate; Level 27 shares the accepted generic reconstruction policy. | HIGH for ROM type/count; MEDIUM for C# lifecycle equivalence |
| Selection and variability | ROM satisfies unmet minima, applies a Spiker/Tanker choice related to the shortest Spike, and then uses POKEY2 random state at `$9A61-$9A80` to choose a starting type for remaining selection (lines 3443-3465). Actor admission, active counts, and supply lifecycle mean the bounds do not establish final whole-wave species totals. Classification: **VARIABLE COMPOSITION**. | HIGH for ROM variability; MEDIUM for exact C# equivalence |
| C# comparison | The Level 27 selector enforces the verified species eligibility, minima/maxima, 7-slot envelope, and separate latent Tanker cargo accounting. It follows the existing project selector shape, but does not reproduce the ROM's exact priority/order and shortest-Spike choice. Seeded C# selection is deterministic for the same seed and varies across seeds. Exact whole-wave counts/order are not claimed. | MEDIUM for core constraints; LOW for exact selection-order equivalence |
| Starting Spikes/lane state | Starting Spike is a separate lane hazard, not ordinary original supply or an enemy identity in the C# admission count. | HIGH |
| Identity sources | Ordinary Egg admission, Tanker cargo, released cargo, generic reconstruction, and terminal Spiker-to-Tanker conversion remain separate C# paths. Level 27 uses the generic pending-supply/reconstruction policy; no static whole-wave species tuple is imposed. | MEDIUM |

Eligibility, required species, cargo identity, and physical accounting are
known, so this is safe as a candidate implementation. Exact ROM ordering,
weighting, and final whole-wave totals remain unresolved and are not represented
as exact ROM equivalence. No earlier-level behavior was changed to address
these Level 27 differences.

## Changed paths

Production:

- `src/Tempest.Game/Levels/Level27WaveSelection.cs` (new)
- `src/Tempest.Game/Levels/LevelConfiguration.cs`
- `src/Tempest.Game/Levels/LevelProgression.cs`
- `src/Tempest.Game/TempestGame.cs`
- `src/Tempest.Game/Gameplay/Tanker.cs`

Tests:

- `tests/Tempest.Game.Tests/Level27ProductionTests.cs` (new)
- Boundary/progression/presentation assertions in `DebugControllerTests.cs`,
  `DirectLevelStartupTests.cs`, `InputDiagnosticTests.cs`,
  `InvincibleDiagnosticsTests.cs`, `Level12ProductionTests.cs`,
  `Level13ProductionTests.cs`, `Level15TubeCandidateTests.cs`,
  `Level19ProductionTests.cs`, `Level20ProductionTests.cs`,
  `Level21ProductionTests.cs`, `Level22ProductionTests.cs`,
  `Level23ProductionTests.cs`, `Level24ProductionTests.cs`,
  `Level25ProductionTests.cs`, `Level26ProductionTests.cs`,
  `LevelConfigurationTests.cs`, `RomPresentationMetadataTests.cs`, and
  `StartLevelTests.cs`.

Continuity:

- `AI-Logs/Prompts/2026-12-02-bounded-level27-implementation-prompt.md`
- `AI-Logs/Reports/2026-12-02-bounded-level27-implementation-report.md`
- `AI-Logs/Process Audits/2026-12-02-level27-implementation-process-audit.md`

## Validation

| Gate | Result |
|---|---|
| Focused Level 27 production tests | PASS — 7/7 |
| Campaign profile regression (`CampaignProfileTests`) | PASS — 5/5; protected profile was read only |
| Level 17-origin protected playback | PASS — 2,609/2,609 frames; `RecordingCompleted`; input was not modified |
| Level 27 and affected production/presentation/progression regressions | PASS — 285/285 |
| Input diagnostic boundary regression | PASS — 9/9 |
| Full solution suite with `--blame-hang-timeout 10min` | PASS — 2,217/2,217 |
| Fresh non-incremental Release solution build | PASS — 0 warnings, 0 errors |
| `git diff --check` | PASS |

The first full-suite attempt found one stale test input that still treated
Level 27 as unsupported. The assertion was advanced to Level 28; the focused
class and final full suite then passed. No recording or profile was regenerated.
No interactive game or MAME was launched.

## Manual handoff

Neal's manual acceptance remains required for gameplay feel, presentation,
composition, and playability. The candidate must not be treated as accepted
until that review is complete. Task-appropriate commands:

```powershell
dotnet run --project src\Tempest.Game -- --start-level 27 --lives 10
dotnet run --project src\Tempest.Game -- --start-level 26 --lives 10
dotnet run --project src\Tempest.Game -- --start-level 27 --lives 10 --invincible
```

Stop here for manual acceptance. No staging, commit, push, or durable behavior
specification update was performed.

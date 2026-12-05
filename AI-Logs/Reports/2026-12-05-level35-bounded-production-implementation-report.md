# Level 35 Bounded Production Implementation Report

Date: 2026-12-05

## Executive summary

Candidate Level 35 production support is implemented. Level 34 now progresses
through ExitZoom to Level 35, Level 35 is direct-startable and terminal, and
Level 36 remains unsupported. Manual gameplay acceptance remains pending.

## Task classification and objective

- Task: NEW LEVEL IMPLEMENTATION
- Target: displayed Level 35 only
- Frozen behavior: accepted Levels 1-34
- Authorized boundary change: natural Level 34 to Level 35 progression
- Terminal: Level 35
- Unsupported: Level 36+
- No staging, commit, push, MAME launch, interactive-game launch, or protected
  screenshot/video inspection was performed.

## Starting repository and Git state

- Workspace: `C:\Users\nrnob\source\repos\Tempest`
- Branch: `master`
- Starting HEAD: `1a957c623a29afe4856418027e51862cf091f061`
- Tracking: `origin/master`
- Ahead/behind: 0/0
- Index: empty
- Pre-existing `.gitignore` modification, `.cursor/mcp.json`, and
  workspace-normalization AI logs were preserved and not absorbed or staged.

## Authorities read

- `.github/copilot-instructions.md`
- `TEMPEST-BEHAVIOR-SPEC.md`, Level 34 and campaign checkpoint sections
- `TEMPEST-DEVELOPMENT-NOTES.md`, Level 34 and campaign checkpoint sections
- `TEMPEST-LEVEL33-EXTENSION-SAFETY-GUIDE.md`
- Level 34 final closeout and bounded implementation reports
- Current Level 34 configuration, selector, presentation, progression,
  validator, Tanker cargo, and shared actor source
- The bounded local ROM/disassembly parameter and cargo rows required for
  effective Level 35 identity and configuration

Neal's private scratchpad, screenshots, videos, raw ROM copies, MAME assets,
protected recording contents, TEMP, and UserData were not used as authority.

## Settled Level 35 manual evidence

- Maximum Tankers: 2
- No starting Spikes
- No Spikers
- Maximum Fuseballs: 5
- Maximum Pulsars: 3
- Practical enemy speed remains equivalent to accepted Level 34
- Gameplay uses existing enemy fundamentals rather than a new gameplay mode

## Level 35 configuration sheet

| Field | Level 35 value | Source or authority | Existing C# representation | Evidence classification |
|---|---|---|---|---|
| Displayed level | 35 | User task / current progression | `LevelConfiguration.Level35Production.DisplayedLevel` | PROJECT DECISION |
| Progression index | 34 | Campaign identity mapping | `ProgressionIndex` | ROM-BACKED DATA |
| Effective gameplay parameter | 35 (`$23`) | Bounded ROM parameter row | `EffectiveGameplayParameterLevelOverride` | ROM-BACKED DATA |
| Ordinary original supply | 27 | ROM `$1B-$27` supply row | `Level35WaveSelection.OrdinaryEnemySupply` | ROM-BACKED DATA |
| Physical/project envelope | 7 | Existing accepted `max_enm=$06` translation | `MaximumPhysicalEnemySlots` | PROJECT TRANSLATION |
| Canonical presentation owner | Level 3 | `lev_remap` repeated-shape mapping | `Level3Mixed.Definition` | ACCEPTED REPEATED BEHAVIOR |
| Shape row | 2 | Rev. 2 shape cycle | `RomTubeMappingCatalog.ResolveShapeRow(35)` | ROM-BACKED DATA |
| Board identity | 2 | Canonical Shape 3 / Level 19 family | `BoardIndex = 2` | ACCEPTED REPEATED BEHAVIOR |
| Palette cycle | 2 | 16-level cycle | Existing cycle-2 resolver | PROJECT TRANSLATION |
| Starting Spikes | None | Neal's settled observation | `StartingSpikeHeight = null` | ARCADE-OBSERVED / SUPPLIED BY NEAL |
| Spikers | None; max 0 | Neal's settled observation | `MinimumSpikers = 0`, `MaximumSpikers = 0` | ARCADE-OBSERVED / SUPPLIED BY NEAL |
| Flippers | 0-5 | ROM/species availability | `Minimum/MaximumFlippers` | ROM-BACKED DATA |
| Tankers | 1-2 | ROM minimum and Neal maximum | `Minimum/MaximumTankers` | ROM-BACKED / ARCADE-OBSERVED |
| Pulsars | 1-3 | ROM minimum and Neal maximum | `Minimum/MaximumPulsars` | ROM-BACKED / ARCADE-OBSERVED |
| Fuseballs | 1-5 | ROM minimum and Neal maximum | `Minimum/MaximumFuseballs` | ROM-BACKED / ARCADE-OBSERVED |
| Flipper movement | `EightAdvanceTurn` / `$0B` | Repeated Level 3/19/35 family | `BelowRimFlipperProgram` | ACCEPTED REPEATED BEHAVIOR |
| Practical Flipper/Tanker speed | 3.09375 | Neal-equivalent Level 34 practical speed | `MediumFlipperTankerSpeed` | PROJECT TRANSLATION |
| Enemy projectile speed | 5 | Existing accepted translation | `EnemyBulletMovementSpeed` | PROJECT TRANSLATION |
| Positive Tanker projectile lead | Preserved | Existing Tanker actor/lifecycle | Shared Tanker projectile logic | PROJECT DECISION |
| Shot holdoff | 20 ticks / raw `$14` | ROM/Bounded parameter row | `ShotHoldoffRaw`, resolved ticks | ROM-BACKED / PROJECT TRANSLATION |
| Enemy-shot capacity | 3 | Default final slot index `$02` | `DefaultMaximumActiveEnemyShots` | ROM-BACKED / PROJECT TRANSLATION |
| Tanker cargo | exactly two homogeneous Flipper or Fuseball identities | Bounded ROM cargo row / existing typed-cargo architecture | `[01, 01, 03, 01]` | ROM-BACKED / PROJECT TRANSLATION |

## Enemy Composition Verification

- ROM indices/rows: effective parameter `$23`, `wave_enemies` 27,
  `max_enm=$06`, Flipper 0-5, Tanker 1-2, Pulsar 1-3, Fuseball minimum 1,
  and Spiker rows remain ineligible under settled Neal evidence.
- Ordinary supply: 27 medium/default originals.
- Physical envelope: seven host/project slots.
- Species eligibility: Pulsars, Tankers, Fuseballs, and cargo Flippers/Fuseballs
  are representable; ordinary Flipper selection remains disabled; Spikers and
  starting Spikes are absent.
- Semantic interpretation: minima are active/admission requirements, maxima
  are availability/physical bounds, and composition remains variable rather
  than a fixed whole-wave tuple.
- Cargo: exactly two typed identities per Tanker, homogeneous Flipper or
  homogeneous Fuseball pairs; the existing ledger and re-entry lifecycle are
  reused. Pulsar and mixed cargo are excluded.
- Identity sources: ordinary originals, Tanker cargo, released cargo,
  reconstruction, re-entry, and terminal resolution remain distinct.
- Selection algorithm: existing availability/minimum selector plus POKEY RNG
  seam; exact random weighting is not hard-coded.
- Fixed/variable result: VARIABLE COMPOSITION.
- Randomness: identity/admission and cargo selection vary through the existing
  random source; fixed-seed tests remain deterministic.
- C# comparison: explicit `Level35WaveSelection` with production Egg/Tanker
  dispatch and existing shared lifecycles.
- Confidence: HIGH for identity, supply, maxima, absence, and C# seam;
  MEDIUM for exact random weighting and final whole-wave sequence.
- Unresolved questions: no blocking field remains; exact weighting and final
  sequence are intentionally not claimed.

Enemy Composition Verification: **PARTIALLY VERIFIED - NON-BLOCKING**

## Canonical presentation and Flippers

Level 35 uses `Level3Mixed.Definition`, canonical owner 3, shape row 2,
cycle-2 palette resolution, and effective repeated-presentation dispatch.
No Level-35-specific geometry, projection, calibration, model frame, lane
geometry, entity registration, or ExitZoom correction was added.

Level 35 reuses the accepted `EightAdvanceTurn` / `$0B` repeated Flipper
semantic behavior and rim handoff; it does not copy a Level 34 gameplay policy
merely by shape or speed.

## Production implementation

Added:

- `src/Tempest.Game/Levels/Level35WaveSelection.cs`
- `tests/Tempest.Game.Tests/Level35ProductionTests.cs`

Modified:

- `src/Tempest.Game/Levels/LevelConfiguration.cs`
- `src/Tempest.Game/Levels/LevelProgression.cs`
- `src/Tempest.Game/Levels/LevelPolicyValidator.cs`
- `src/Tempest.Game/TempestGame.cs`
- Immediate boundary and parser contracts in existing Level 33/34 and
  direct-start tests

Level 35 has its own explicit selector and production Egg/Tanker dispatch. Its
typed cargo, Pulsar/Fuseball, firing, admission, reconstruction, and release
paths use the existing shared actors and ledger.

## Progression and terminal boundary

- Level 34 naturally proceeds to Level 35 through existing ExitZoom/Approach/Playing.
- Direct startup supports `--start-level 35` and `--level 35`.
- Level 35 is terminal.
- Level 36 is unsupported.

## Validator integration

`LevelPolicyValidator` derives and validates the Level 35 inventory, including
displayed/effective identity, supply, physical envelope, species bounds,
presentation owner, shape row, palette cycle, Flipper program, speed, firing,
shot capacity, cargo species, reconstruction, terminal status, and unsupported
Level 36 boundary.

## Focused tests

The fail-first contract initially failed compilation because Level 35 did not
exist. After implementation, focused Level 33-35, validator, and invincible
coverage passed 37/37. The broader Level 35 regression/profile gate passed
155/155, including campaign profile, direct startup, cargo, repeated
presentation, and selector boundaries.

Production Egg/Tanker dispatch is covered by a production-path test.

## Frozen-level regressions

Accepted Level 34 configuration and Level 34's own selector remain intact.
Levels 1-33 and presentation behavior were protected by the frozen contracts
and the broad regression gate. No accepted recording or profile was modified.

## Deterministic profile and playback results

- Protected Levels 1-16 campaign profile: PASS in the 155-test focused gate;
  all checkpoint/final telemetry assertions passed and the profile was unchanged.
- Protected Level 17-origin headless route:
  `2609/2609`, `RecordingCompleted`, zero remaining frames.
  Final telemetry: Level 18 `PlayerDying`, score 8175, lives 8.

## Full-suite result

PASS: 2329 passed, 0 failed, 0 skipped.

## Release result

PASS: clean non-incremental Release build; 0 warnings, 0 errors.

## git diff --check

PASS.

## Manual handoff

Direct Level 35:

`dotnet run --project src\Tempest.Game -- --start-level 35 --lives 10`

Natural transition:

`dotnet run --project src\Tempest.Game -- --start-level 34 --lives 10`

Observation mode:

`dotnet run --project src\Tempest.Game -- --start-level 35 --lives 10 --invincible`

Manual acceptance remains pending. Test canonical repeated Shape 3
presentation, cycle-2 colors, normal variable admission, no starting Spikes,
no Spikers, no more than two Tankers, three Pulsars, or five Fuseballs,
source-backed homogeneous Tanker cargo, existing enemy fundamentals, Level 34
practical speed, positive Tanker projectile lead, death/re-entry, Super Zapper,
wave completion, the Level 34-to-35 transition, and terminal Level 35 behavior.

## Unresolved issues

- Exact random weighting and final whole-wave sequence remain variable and are
  not hard-coded.
- Manual gameplay acceptance is still pending.
- No MAME or interactive-game launch was performed.

## Final index/worktree state

- Branch: `master`
- HEAD: unchanged at `1a957c623a29afe4856418027e51862cf091f061`
- Origin: equal to local HEAD before and after implementation
- Index: empty
- Pre-existing `.gitignore`, `.cursor/`, and workspace-normalization AI logs
  remain preserved and unstaged.
- New Level 35 production and test files remain untracked/tracked work in the
  implementation worktree.
- Commit: NOT PERFORMED
- Push: NOT PERFORMED
- Next unsupported level: Level 36

LEVEL 35 STABLE FOR MANUAL TESTING

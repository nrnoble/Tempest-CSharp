# Level 34 Bounded Production Implementation Report

Date: 2026-12-05

## Executive summary

**Candidate implementation complete; manual gameplay acceptance remains pending.**
Level 34 now has explicit production configuration and an explicit wave selector,
progresses naturally after Level 33, supports direct startup, reuses the Level 2
canonical tube/presentation and Level 18 `EightAdvanceTurn` Flipper semantics,
and advances the terminal boundary to Level 34 with Level 35 unsupported.

## Task classification and objective

- Task: NEW LEVEL IMPLEMENTATION
- Target: displayed Level 34 only
- Frozen behavior: accepted Levels 1-33
- Authorized boundary change: Level 33 progression continues to Level 34
- Terminal: Level 34
- Unsupported: Level 35+
- No staging, commit, or push was authorized or performed.

## Starting repository and Git state

- Workspace: `C:\Users\nrnob\source\repos\Tempest`
- Branch: `master`
- Starting HEAD:
  `4dd20a5aee0b6cf10cc983e6cfa05e0df6779a60`
- Tracking: `origin/master`
- Ahead/behind: 0/0
- Index: empty
- Pre-existing work: `.gitignore` modification, `.cursor/mcp.json`, and
  workspace-normalization / Level 34 investigation AI-log records.
- Those unrelated worktree changes were preserved and not absorbed or staged.

## Required authorities read

- `.github/copilot-instructions.md`
- `TEMPEST-BEHAVIOR-SPEC.md`, relevant accepted-Level-33 and checkpoint sections
- `TEMPEST-DEVELOPMENT-NOTES.md`, relevant accepted-Level-33 and checkpoint sections
- `TEMPEST-LEVEL33-EXTENSION-SAFETY-GUIDE.md`
- `TEMPEST-ARCHITECTURE-ASSESSMENT.md`, relevant architecture and future-level sections
- `AI-Logs/Reports/2026-12-05-level34-read-only-investigation-report.md`
- `AI-Logs/Reports/2026-12-05-level34-supply-investigation-report.md`
- `AI-Logs/Reports/2026-12-04-level33-final-closeout-report.md`
- Current `LevelConfiguration`, `LevelProgression`, `LevelPolicyValidator`,
  `Level33WaveSelection`, `TempestGame`, Level 2/18 behavior, and relevant tests

The private scratchpad, protected screenshots, protected recordings, and raw ROM
contents were not used as implementation authority.

## Adopted Level 34 findings

### Configuration sheet

| Property | Level 34 production value |
|---|---|
| Displayed level | 34 |
| Production progression index | 33 |
| Effective gameplay parameter | 34 / `$22` |
| Ordinary original supply | 27 |
| Physical/project envelope | 7 |
| Tube / presentation owner | canonical Level 2 |
| Shape row | 1 |
| Board identity | 1 |
| Palette cycle | 2 |
| Starting Spikes | none |
| Spikers | none |
| Flippers | minimum 0, maximum 5 |
| Tankers | minimum 1, maximum 2 |
| Pulsars | minimum 1, maximum 3 |
| Fuseballs | minimum 1, maximum 5 |
| Flipper/Tanker practical host speed | 3.09375 |
| Enemy projectile host speed | 5 |
| Enemy-shot holdoff | 20 ticks from raw `$14` cadence |
| Active enemy-shot slots | 3 |
| Tanker projectile lead | positive |
| Flipper movement | shared `EightAdvanceTurn` / `$0B` semantics |
| Terminal boundary | Level 34; Level 35+ unsupported |

### Evidence classifications

- **ROM-BACKED DATA:** Level 34 effective identity `$22`, ordinary supply 27,
  and the settled species/cargo and parameter rows where represented.
- **ARCADE-OBSERVED / supplied by Neal:** no starting Spikes, no Spikers,
  and maximum Tankers, Pulsars, and Fuseballs.
- **PROJECT TRANSLATION:** seven-unit physical/project envelope, 3.09375
  practical Flipper/Tanker speed, projectile speed 5, typed cargo lifecycle,
  canonical Level 2 presentation reuse, and cycle-2 palette reuse.
- **PROJECT DECISION:** variable admission, availability-based minima/maxima,
  homogeneous typed cargo, and existing shared actor lifecycles.

Supply 27 is Level 34 ROM-backed medium/default ordinary original pending
supply. It is not copied from Level 33 and is not the simultaneous actor maximum.
Accepted Level 33 supply 33 remains frozen project behavior.

## Production implementation

### Added production files

- `src/Tempest.Game/Levels/Level34WaveSelection.cs`
- `tests/Tempest.Game.Tests/Level34ProductionTests.cs`

### Modified production files

- `src/Tempest.Game/Levels/LevelConfiguration.cs`
- `src/Tempest.Game/Levels/LevelProgression.cs`
- `src/Tempest.Game/Levels/LevelPolicyValidator.cs`
- `src/Tempest.Game/Rendering/CyclePaletteResolver.cs`
- `src/Tempest.Game/TempestGame.cs`

Level 34 uses its own explicit selector. It does not allow Level 33 or an earlier
compatibility policy to intercept production admission. The existing typed-cargo
branches were narrowly generalized for Level 33/34 cargo species, release,
Fuseball accounting, and re-entry dispatch.

### Selector ownership

`Level34WaveSelection` owns:

- supply 27;
- physical envelope 7;
- Flipper, Tanker, Pulsar, and Fuseball bounds;
- variable `Pulsar/Fuseball/Tanker` original admission;
- Tanker cargo vector `[01, 01, 03, 01]`;
- homogeneous Flipper/Fuseball cargo selection;
- cargo-child capacity;
- Level 34 tuning constants.

The production Egg factory dispatches Level 34 originals through this selector
before earlier baselines.

### Presentation and palette

Level 34 references `Level2Square.Definition`, uses canonical owner 2 and shape
row 1, and advances only the palette-cycle boundary needed for cycle 2.
No Level-34-specific tube geometry, projection, calibration, model frame,
lane geometry, entity registration, or ExitZoom correction was added.

### Flipper movement

Level 34 reuses the existing shared `EightAdvanceTurn` / `$0B` Flipper program
and rim handoff. It does not copy Level 2's complete gameplay configuration.

### Typed Tanker cargo

Level 34 Tankers retain the accepted typed-cargo identity ledger and two-child
capacity. Cargo may be Flipper+Flipper or Fuseball+Fuseball only. Pulsar and
mixed cargo are excluded. Fuseball cargo materializes the existing Fuseball
actor and is counted in the five-unit Fuseball species availability.
Existing reconstruction, re-entry, Super Zapper, stillborn, and destruction
paths remain shared.

## Progression and validator

- Level 33 naturally progresses to Level 34 through existing ExitZoom/Approach/Playing.
- Level 34 is direct-startable through `--start-level 34` and `--level 34`.
- Level 34 is terminal.
- Level 35 is unsupported.
- `LevelPolicyValidator` derives Level 34 presentation owner, shape row, palette
  cycle, effective identity, supply, species bounds, cargo species, movement
  program, firing/shot values, reconstruction capability, and terminal boundary
  from the production configuration and selector.

## Tests and regression coverage

The following focused coverage was added or updated:

- fail-first Level 34 configuration test;
- direct startup and CLI forms;
- Level 33-to-34 natural transition;
- Level 34 terminal and Level 35 unsupported;
- identity, supply, physical envelope, species absence/bounds;
- production Egg and Tanker selector dispatch;
- homogeneous typed cargo pairs and Fuseball materialization;
- canonical Level 2 geometry/presentation reuse;
- cycle-2 palette resolution;
- practical speed and projectile lead configuration;
- firing holdoff and shot capacity;
- global invincible support;
- policy inventory and production boundary;
- stale Level 33 terminal and Level 34 unsupported assertions moved to the
  authorized Level 34/35 boundary.

## Validation

- **PASS:** fail-first baseline before implementation correctly failed on missing
  Level 34 configuration and selector.
- **PASS:** focused Level 34 suite, 7 tests.
- **PASS:** Level 34/33/policy, 21 tests.
- **PASS:** broad Level 34/frozen-presentation/33/32/progression suite,
  324 tests.
- **PASS:** complete solution suite, 2320 tests, 0 failures.
- **PASS:** protected Levels 1-16 campaign profile, 5 tests.
- **PASS:** fresh clean non-incremental Release solution build:
  0 warnings, 0 errors.
- **PASS:** `git diff --check`.
- Protected Level 17-origin recording: no repository automated playback harness
  was found for the local file, and the task prohibits launching the interactive
  game or visually/analyzing protected recordings. It was not run or modified.

## Files outside this implementation

Preserved unrelated work:

- `.gitignore`
- `.cursor/mcp.json`
- existing workspace-normalization AI logs
- existing Level 34 investigation prompt/report records

No protected TEMP/UserData recordings or private scratchpad content were
modified.

## Manual handoff

Direct Level 34:

`dotnet run --project src\Tempest.Game -- --start-level 34 --lives 10`

Natural transition:

`dotnet run --project src\Tempest.Game -- --start-level 33 --lives 10`

Observation mode:

`dotnet run --project src\Tempest.Game -- --start-level 34 --lives 10 --invincible`

Manual acceptance remains pending. Focus manual testing on canonical Level 2
shape/presentation, cycle-2 colors, mixed variable admission, no Spikers or
starting Spikes, species caps, homogeneous cargo, the Fuseball Tanker marker,
existing cargo lifecycle/re-entry, practical speed, positive Tanker projectile
lead, completion, reconstruction, and the Level 33-to-34 transition.

## Unresolved issues

- Exact random weighting and final whole-wave sequence remain variable and
  intentionally not hard-coded.
- No MAME/raw-ROM re-investigation was performed.
- Protected Level 17-origin playback was not run.
- Manual acceptance has not occurred.

## Final index/worktree state

- Branch: `master`
- HEAD: unchanged from preimplementation
- Index: empty
- Unrelated pre-existing `.gitignore`, `.cursor`, and AI-log work remains
  outside the implementation diff.
- Level 34 production and test files are present in the tracked/untracked
  worktree as candidate work.
- No files are staged.
- Commit: NOT PERFORMED
- Push: NOT PERFORMED
- Next unsupported level: Level 35

LEVEL 34 STABLE FOR MANUAL TESTING

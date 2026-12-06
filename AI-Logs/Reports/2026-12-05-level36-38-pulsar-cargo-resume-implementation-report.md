# Levels 36-38 Pulsar Cargo Resume Report

Date: 2026-12-05

## Executive summary

**Status: CANDIDATE IMPLEMENTATION COMPLETE; AUTOMATED VALIDATION PASS;
MANUAL ACCEPTANCE PENDING.** Neal explicitly authorized extending the shared
typed Tanker-cargo model for homogeneous Pulsar pairs, resolving the prior
representation blocker. This candidate implements Levels 36-38 while
preserving accepted Levels 1-35. The prior blocked report remains historical
and unchanged.

Pulsar Tanker cargo is ROM-backed, not directly arcade-observed. The proposed
rarity caused by Tanker occupancy remains an unproven hypothesis and is not a
gameplay rule.

## Supersedes / retained findings

Supersedes:

- The prior report's stop condition that C# could not represent the ROM-backed
  Pulsar cargo species. Neal explicitly authorized the typed homogeneous-pair
  extension, and this candidate implements and tests that path.

Does not supersede:

- The prior report's source evidence, accepted configuration sheets, or
  uncertainty about exact ROM selection/minimum-maximum semantics and final
  species totals.
- The distinction between ROM-backed Pulsar cargo and unobserved Pulsar-cargo
  rarity. No Tanker-occupancy rarity rule is implemented.

## Starting state and authority

- Branch: `master`; HEAD: `e41a36a808fc155f35218d4eb4d186cea3f231a5`;
  upstream: `origin/master`.
- At continuation start, the index was empty. It remains empty; no files were
  staged.
- The pre-existing unrelated `.gitignore` modification, `.cursor/`, and
  2026-12-04 workspace-normalization records remain untouched.
- The prior blocked report at
  `AI-Logs/Reports/2026-12-05-level36-38-bounded-production-implementation-report.md`
  is historical configuration/evidence and is not modified.
- Accepted frozen range: Levels 1-35. Candidate range: Levels 36-38.
  Intended terminal: Level 38; Level 39+ unsupported.
- Commit/push authorization: none.

## Explicitly authorized design decision

Neal authorizes Pulsar as a shared typed Tanker-cargo species, carried as a
homogeneous pair under the existing two-cargo identity model. Preserve each
child's owner original ID, ordinal, and species through release, delayed
activation, death/re-entry, destruction/zap, and terminal resolution. Count
unresolved Pulsar cargo, including latent cargo, toward the Pulsar maximum.
Release must materialize the existing cargo identities, not allocate ordinary
Pulsar originals.

The task does not authorize a Pulsar cargo rarity rule, a new actor lifecycle,
a Pulsar-specific Tanker marker, or new Flipper movement strategy.

## Established configuration sheets

These are carried forward from the prior blocked report; the extraction is not
repeated here. Explicit Neal-supplied values remain classified as observations,
not ROM data.

### Level 36

| Field | Established value | Authority/classification |
|---|---|---|
| Displayed / progression / effective identity | 36 / 35 / 36 (`$24`) | PROJECT DECISION / ROM-BACKED DATA |
| Ordinary original supply / physical envelope | 31 / 7 | ROM-BACKED DATA / PROJECT TRANSLATION |
| Canonical presentation owner / shape row / board | Level 4 / 3 / 3 | ACCEPTED REPEATED BEHAVIOR |
| Palette cycle | 2 | PROJECT TRANSLATION |
| Starting Spikes | One per lane, height 20 (5% of depth 400) | ARCADE-OBSERVED / SUPPLIED BY NEAL; no Spikers |
| Flippers / Tankers / Spikers | min/max 0/3; 1/2; 0/0 | ROM minima; Neal-supplied maxima and no-Spiker observation |
| Pulsars / Fuseballs | min/max 1/3; 1/5 | ROM minimum; Neal-supplied Fuseball maximum |
| Tanker cargo vector | `[0x01, 0x01, 0x02, 0x03]` = Flipper, Flipper, Pulsar, Fuseball | ROM-BACKED; Pulsar not arcade-observed |
| Practical Flipper/Tanker speed | 3.09375 | PROJECT TRANSLATION / accepted comparison |
| Repeated movement family | Level 4/20; reuse existing accepted owner | PROJECT TRANSLATION |

### Level 37

| Field | Established value | Authority/classification |
|---|---|---|
| Displayed / progression / effective identity | 37 / 36 / 37 (`$25`) | PROJECT DECISION / ROM-BACKED DATA |
| Ordinary original supply / physical envelope | 31 / 7 | ROM-BACKED DATA / PROJECT TRANSLATION |
| Canonical presentation owner / shape row / board | Level 5 / 4 / 4 | ACCEPTED REPEATED BEHAVIOR |
| Palette cycle | 2 | PROJECT TRANSLATION |
| Starting Spikes | One per lane, height 20 (5% of depth 400) | ARCADE-OBSERVED / SUPPLIED BY NEAL; no Spikers |
| Flippers / Tankers / Spikers | min/max 0/3; 1/2; 0/0 | ROM minima; Neal-supplied maxima and no-Spiker observation |
| Pulsars / Fuseballs | min/max 1/3; 1/5 | ROM minimum; Neal-supplied Fuseball maximum |
| Tanker cargo vector | `[0x01, 0x01, 0x02, 0x03]` = Flipper, Flipper, Pulsar, Fuseball | ROM-BACKED; Pulsar not arcade-observed |
| Practical Flipper/Tanker speed | 3.09375 | PROJECT TRANSLATION / accepted comparison |
| Repeated movement family | Level 5/21; reuse existing accepted owner | PROJECT TRANSLATION |

### Level 38

| Field | Established value | Authority/classification |
|---|---|---|
| Displayed / progression / effective identity | 38 / 37 / 38 (`$26`) | PROJECT DECISION / ROM-BACKED DATA |
| Ordinary original supply / physical envelope | 31 / 7 | ROM-BACKED DATA / PROJECT TRANSLATION |
| Canonical presentation owner / shape row / board | Level 6 / 5 / 5 | ACCEPTED REPEATED BEHAVIOR |
| Palette cycle | 2 | PROJECT TRANSLATION |
| Starting Spikes | One per lane, height 20 (5% of depth 400) | ARCADE-OBSERVED / SUPPLIED BY NEAL; no Spikers |
| Flippers / Tankers / Spikers | min/max 0/3; 1/2; 0/0 | ROM minima; Neal-supplied maxima and no-Spiker observation |
| Pulsars / Fuseballs | min/max 1/3; 1/5 | ROM minimum; Neal-supplied Fuseball maximum |
| Tanker cargo vector | `[0x01, 0x01, 0x02, 0x03]` = Flipper, Flipper, Pulsar, Fuseball | ROM-BACKED; Pulsar not arcade-observed |
| Practical Flipper/Tanker speed | 3.09375 | PROJECT TRANSLATION / accepted comparison |
| Repeated movement family | Level 6/22; reuse existing accepted owner | PROJECT TRANSLATION |

## Implementation

- Added `Pulsar` to the typed Tanker cargo species without changing existing
  enum values. Pulsar cargo actors retain cargo IDs and use dedicated
  Tanker-release and fresh-reentry factories.
- Extended `Level3WaveLedger` to retain homogeneous Pulsar cargo pairs and
  validate their species and lifecycle states.
- Added one shared Levels 36-38 wave selector and three production
  configurations. The campaign now progresses 35 -> 36 -> 37 -> 38, with
  Level 38 terminal and Level 39 unsupported.
- Wired Pulsar cargo through physical/species caps, materialized release,
  shot-delayed activation, death reconstruction/re-entry, shot/zap destruction,
  all-rim completion, and runtime identity validation. Unresolved Pulsar cargo
  counts toward the Pulsar maximum; releasing cargo does not allocate new
  ordinary Pulsar identities.
- Reused the established Level 4/20, Level 5/21, and Level 6/22 Flipper
  movement owners. The existing repeated-shape production test discovers
  pairs through the current terminal level and compares tube, actor, and lane
  screen-space output; it therefore covers Levels 36-38 without adding a
  second presentation seam.
- Updated campaign-boundary tests that previously treated Level 36 as
  unsupported so they now assert the Level 39 boundary. No earlier-level
  gameplay oracle or protected recording was changed.

### Enemy composition verification

**PARTIALLY VERIFIED - NON-BLOCKING for this candidate.** The implementation
uses the established 31-unit supply, seven-slot envelope, per-species bounds,
and `[0x01, 0x01, 0x02, 0x03]` cargo vector. The typed Pulsar cargo blocker is
resolved by explicit user authorization. Tests cover selector bounds,
randomly selected available species, cargo maximum accounting, identity
conservation across release/death/shot/zap transitions, and separate original
versus cargo resolution on all-rim completion.

The project selector is variable under its injected random source; a fixed seed
remains deterministic through the existing simulation model. This is the
candidate's project translation, not a claim of exact ROM selection
equivalence. Exact ROM minimum/maximum consumption and final species totals
remain unresolved; cargo rarity remains UNKNOWN and is not encoded.

## Changed files

Production:

- `src/Tempest.Game/Gameplay/Pulsar.cs`
- `src/Tempest.Game/Gameplay/Tanker.cs`
- `src/Tempest.Game/Levels/Level3WaveLedger.cs`
- `src/Tempest.Game/Levels/Level36Through38WaveSelection.cs`
- `src/Tempest.Game/Levels/LevelConfiguration.cs`
- `src/Tempest.Game/Levels/LevelProgression.cs`
- `src/Tempest.Game/Levels/LevelPolicyValidator.cs`
- `src/Tempest.Game/TempestGame.cs`

Tests:

- Added `Level36PulsarCargoLifecycleTests.cs` and
  `Level36Through38ProductionTests.cs`.
- Updated direct-start, progression-terminal, capability-inventory, and
  unsupported-level assertions in the existing production and diagnostic
  tests through Levels 1-35. Existing accepted gameplay behavior tests and
  recording data were not rewritten.

Continuity:

- This prompt/report pair records the authorized continuation. The earlier
  blocked report and its prompt remain unchanged.

## Validation

- **PASS** — `dotnet build tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --no-restore`
  completed with 0 warnings and 0 errors after correcting test-fixture compile
  issues.
- **PASS** — focused cargo and production tests:
  `dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --no-restore --filter "FullyQualifiedName~Level36PulsarCargoLifecycleTests|FullyQualifiedName~Level36Through38ProductionTests"`
  (12 passed).
- **PASS** — accepted Level 1-16 campaign recording gate:
  `dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --no-restore --filter "FullyQualifiedName~AcceptedRecordingMatchesEveryCheckpointAndFinalTelemetry"`
  (1 passed). The test read the protected recording and verified its accepted
  checkpoints; it did not modify the recording/profile.
- **PASS** — boundary, startup, policy, and repeated-presentation regressions:
  `dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --no-restore --filter "FullyQualifiedName~DirectLevelStartupTests|FullyQualifiedName~Level19ProductionTests|FullyQualifiedName~Level33ProductionTests|FullyQualifiedName~Level34ProductionTests|FullyQualifiedName~Level35ProductionTests|FullyQualifiedName~LevelPolicyValidatorTests|FullyQualifiedName~Level36"`
  (116 passed). The repeated-shape test covers effective output for the new
  repeated pairs.
- **PASS** — full solution:
  `dotnet test TempestCSharp.slnx --no-restore`
  (2,358 passed, 0 failed, 0 skipped).
- **PASS** — fresh non-incremental Release build:
  `dotnet build TempestCSharp.slnx --configuration Release --no-restore --no-incremental`
  (0 warnings, 0 errors).
- **PASS** — final `git diff --check`; no trailing whitespace was found in the
  newly created source, test, or report files.

Initial attempts exposed only test-fixture issues and stale assertions that
treated Level 36 as unsupported. These were corrected; the final focused and
full-suite runs pass. No production behavior was changed in response to those
test-only failures.

## Manual handoff and completion

Manual gameplay acceptance remains **PENDING**. VS Code Copilot did not launch
the game or MAME. Neal can run the following task-specific commands after
automated validation:

```powershell
dotnet run --project src\Tempest.Game\Tempest.Game.csproj -- --start-level 36
dotnet run --project src\Tempest.Game\Tempest.Game.csproj -- --start-level 36 --invincible
dotnet run --project src\Tempest.Game\Tempest.Game.csproj -- --start-level 37
dotnet run --project src\Tempest.Game\Tempest.Game.csproj -- --start-level 37 --invincible
dotnet run --project src\Tempest.Game\Tempest.Game.csproj -- --start-level 38
dotnet run --project src\Tempest.Game\Tempest.Game.csproj -- --start-level 38 --invincible
```

No staging, commit, or push was authorized or performed. The candidate must
remain unaccepted until Neal's manual gameplay review. The next unsupported
level remains 39.

Final Git state: branch `master` at the original HEAD, index empty, candidate
changes unstaged. The pre-existing `.gitignore` modification, `.cursor/`, and
workspace-normalization records remain untouched.

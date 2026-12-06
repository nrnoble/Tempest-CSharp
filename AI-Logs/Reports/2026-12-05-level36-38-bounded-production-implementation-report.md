# Levels 36-38 Bounded Production Implementation Report

Date: 2026-12-05

## Executive summary

**Status: BLOCKED before production implementation.** The bounded ROM data
establishes a Tanker cargo vector for each target level that includes Pulsar
cargo. Current production supports only Flipper and Fuseball cargo in the
Tanker actor, identity ledger, release/materialization path, and production
factory. The task explicitly requires stopping when a required configuration
cannot be represented through existing semantics. No production or test source
was edited, and no validation was run.

The prompt and report are preserved. No MAME or interactive game was launched;
no protected recording, screenshot, video, private scratchpad, raw ROM copy,
TEMP, or UserData content was inspected.

## Task classification and scope

- Task: bounded three-level production implementation for displayed Levels
  36-38.
- Accepted frozen behavior: Levels 1-35.
- Intended progression boundary: 35 -> 36 -> 37 -> 38.
- Intended terminal: Level 38; Level 39+ unsupported.
- Explicit stop condition reached: a required source-backed cargo species is
  not supported by the existing production semantics.
- Production implementation and all tests were stopped before edits.
- Commit/push authorization: none. Nothing was staged, committed, or pushed.

## Starting repository state

- Workspace: `C:\Users\nrnob\source\repos\Tempest`
- Branch: `master`
- Starting HEAD: `e41a36a808fc155f35218d4eb4d186cea3f231a5`
- Upstream: `origin/master`; fetch completed; ahead/behind: `0/0`.
- Index was empty.
- Pre-existing tracked change: `.gitignore` adds an ignore entry for
  `/Reference/arcade/MBUCOD.V05.txt`; left unchanged.
- Pre-existing untracked material preserved: `.cursor/mcp.json` and the
  2026-12-04 workspace-normalization prompt/reports.
- Current docs and the Level 35 final closeout confirm accepted Levels 1-35,
  Level 35 terminal, and Level 36+ unsupported at task start.
- This report and the paired prompt are the only files added for this task.

## Authorities read

- `.github/copilot-instructions.md` (current repository instructions)
- `TEMPEST-BEHAVIOR-SPEC.md`, Level 35 acceptance/boundary section
- `TEMPEST-DEVELOPMENT-NOTES.md`, current checkpoint and Level 35 section
- `TEMPEST-LEVEL33-EXTENSION-SAFETY-GUIDE.md`
- `TEMPEST-POST-LEVEL32-ARCHITECTURE-EXPERIMENT-PLAN.md` (historical
  experiment status only; not current implementation authority)
- `AI-Logs/Reports/2026-12-05-level35-final-closeout-report.md`
- `AI-Logs/Reports/2026-12-05-level35-bounded-production-implementation-report.md`
- Current `LevelConfiguration`, `LevelProgression`, `LevelPolicyValidator`,
  `Level35WaveSelection`, Tanker and cargo-ledger source, production cargo
  materialization, Spike initialization, and repeated presentation mapping
- Bounded rows and consumers in
  `Reference/arcade/Tempest Rom Source code.md`

The task prompt was copied to
`AI-Logs/Prompts/2026-12-05-level36-38-bounded-production-implementation-prompt.md`.

## Neal's settled shared observations

For each of Levels 36, 37, and 38:

- Maximum Tankers: 2.
- Maximum Fuseballs: 5.
- Maximum Flippers: 3.
- Maximum Spikers: 0; no Spikers.
- Practical Flipper/Tanker speed: accepted Level 35 value, 3.09375.
- Each applicable lane begins with a Spike at 5% of maximum Spike height.
- No Spiker-driven growth occurs because there are no Spikers.

These are recorded as `ARCADE-OBSERVED / SUPPLIED BY NEAL`; they were not
reinvestigated. The existing host depth is 400, so the supplied 5% maps to 20
host height units through the existing `Level.Depth` scale and
`StartingSpikeHeight` representation. This is a report calculation only; no
configuration was added.

## Bounded per-level configuration sheets

These sheets contain fields established before the stop. They are not complete
production configurations; fields whose implementation depended on the
unsupported cargo species remain blocked rather than guessed.

### Level 36 configuration

| Field | Established value | Authority/source | Existing C# representation | Classification/status |
|---|---|---|---|---|
| Displayed / progression / effective identity | 36 / 35 / 36 (`$24`) | Campaign sequence; Level 35 identity mapping; target ROM rows | `LevelConfiguration` identity fields and effective-level override | PROJECT DECISION / ROM-BACKED DATA |
| Ordinary original supply | 31 (medium/default row `$31-$40`, value `$1F`) | Local ROM `wave_enemies` table | Per-level selector supply constant | ROM-BACKED DATA |
| Physical/project envelope | 7 (ROM `max_enm=$06`, existing host translation) | ROM row and accepted Level 35 translation | `MaximumPhysicalEnemySlots` | PROJECT TRANSLATION |
| Presentation owner / shape row / board | Level 4 / 3 / 3 | 16-shape mapping; requested repeated family | Existing canonical presentation and `Definition` | ACCEPTED REPEATED BEHAVIOR |
| Palette cycle | 2 | Displayed-level 16-cycle resolver | `PaletteIndex` / cycle resolver | PROJECT TRANSLATION |
| Starting Spikes | One per applicable lane; 5% of 400 = 20 | Neal's supplied observation | `StartingSpikeHeight` and existing `Level.Reset` initialization | ARCADE-OBSERVED / SUPPLIED BY NEAL |
| Flippers | minimum 0; maximum 3 | ROM minimum row; Neal's settled maximum | Per-level selector bounds | ROM-BACKED DATA / ARCADE-OBSERVED |
| Tankers | minimum 1; maximum 2 | ROM minimum/maximum rows; Neal's settled maximum | Per-level selector bounds | ROM-BACKED DATA / ARCADE-OBSERVED |
| Spikers | minimum 0; maximum 0 | Neal's settled no-Spiker observation | Per-level selector bounds | ARCADE-OBSERVED / SUPPLIED BY NEAL |
| Pulsars | minimum 1; maximum 3 | Local ROM parameter rows for `$24` | Per-level selector bounds | ROM-BACKED DATA |
| Fuseballs | minimum 1; maximum 5 | ROM minimum row; Neal's settled maximum | Per-level selector bounds | ROM-BACKED DATA / ARCADE-OBSERVED |
| Tanker cargo vector | `[0x01, 0x01, 0x02, 0x03]` = Flipper, Flipper, Pulsar, Fuseball | ROM `tanker_load` defaults and `$24` parameter rows | Current typed-cargo seam has no Pulsar representation | **BLOCKING** |
| Practical Flipper/Tanker speed | 3.09375 | Neal's settled comparison with Level 35 | Existing shared host-speed translation | PROJECT TRANSLATION |
| Next step | Blocked before implementation | Existing Tanker/cargo semantics reject Pulsar cargo | `TankerCargoSpecies`, `Level3WaveLedger`, production materialization | **BLOCKING** |

### Level 37 configuration

| Field | Established value | Authority/source | Existing C# representation | Classification/status |
|---|---|---|---|---|
| Displayed / progression / effective identity | 37 / 36 / 37 (`$25`) | Campaign sequence; Level 35 identity mapping; target ROM rows | `LevelConfiguration` identity fields and effective-level override | PROJECT DECISION / ROM-BACKED DATA |
| Ordinary original supply | 31 (medium/default row `$31-$40`, value `$1F`) | Local ROM `wave_enemies` table | Per-level selector supply constant | ROM-BACKED DATA |
| Physical/project envelope | 7 (ROM `max_enm=$06`, existing host translation) | ROM row and accepted Level 35 translation | `MaximumPhysicalEnemySlots` | PROJECT TRANSLATION |
| Presentation owner / shape row / board | Level 5 / 4 / 4 | 16-shape mapping; requested repeated family | Existing canonical presentation and `Definition` | ACCEPTED REPEATED BEHAVIOR |
| Palette cycle | 2 | Displayed-level 16-cycle resolver | `PaletteIndex` / cycle resolver | PROJECT TRANSLATION |
| Starting Spikes | One per applicable lane; 5% of 400 = 20 | Neal's supplied observation | `StartingSpikeHeight` and existing `Level.Reset` initialization | ARCADE-OBSERVED / SUPPLIED BY NEAL |
| Flippers | minimum 0; maximum 3 | ROM minimum row; Neal's settled maximum | Per-level selector bounds | ROM-BACKED DATA / ARCADE-OBSERVED |
| Tankers | minimum 1; maximum 2 | ROM minimum/maximum rows; Neal's settled maximum | Per-level selector bounds | ROM-BACKED DATA / ARCADE-OBSERVED |
| Spikers | minimum 0; maximum 0 | Neal's settled no-Spiker observation | Per-level selector bounds | ARCADE-OBSERVED / SUPPLIED BY NEAL |
| Pulsars | minimum 1; maximum 3 | Local ROM parameter rows for `$25` | Per-level selector bounds | ROM-BACKED DATA |
| Fuseballs | minimum 1; maximum 5 | ROM minimum row; Neal's settled maximum | Per-level selector bounds | ROM-BACKED DATA / ARCADE-OBSERVED |
| Tanker cargo vector | `[0x01, 0x01, 0x02, 0x03]` = Flipper, Flipper, Pulsar, Fuseball | ROM `tanker_load` defaults and `$25` parameter rows | Current typed-cargo seam has no Pulsar representation | **BLOCKING** |
| Practical Flipper/Tanker speed | 3.09375 | Neal's settled comparison with Level 35 | Existing shared host-speed translation | PROJECT TRANSLATION |
| Next step | Blocked before implementation | Existing Tanker/cargo semantics reject Pulsar cargo | `TankerCargoSpecies`, `Level3WaveLedger`, production materialization | **BLOCKING** |

### Level 38 configuration

| Field | Established value | Authority/source | Existing C# representation | Classification/status |
|---|---|---|---|---|
| Displayed / progression / effective identity | 38 / 37 / 38 (`$26`) | Campaign sequence; Level 35 identity mapping; target ROM rows | `LevelConfiguration` identity fields and effective-level override | PROJECT DECISION / ROM-BACKED DATA |
| Ordinary original supply | 31 (medium/default row `$31-$40`, value `$1F`) | Local ROM `wave_enemies` table | Per-level selector supply constant | ROM-BACKED DATA |
| Physical/project envelope | 7 (ROM `max_enm=$06`, existing host translation) | ROM row and accepted Level 35 translation | `MaximumPhysicalEnemySlots` | PROJECT TRANSLATION |
| Presentation owner / shape row / board | Level 6 / 5 / 5 | 16-shape mapping; requested repeated family | Existing canonical presentation and `Definition` | ACCEPTED REPEATED BEHAVIOR |
| Palette cycle | 2 | Displayed-level 16-cycle resolver | `PaletteIndex` / cycle resolver | PROJECT TRANSLATION |
| Starting Spikes | One per applicable lane; 5% of 400 = 20 | Neal's supplied observation | `StartingSpikeHeight` and existing `Level.Reset` initialization | ARCADE-OBSERVED / SUPPLIED BY NEAL |
| Flippers | minimum 0; maximum 3 | ROM minimum row; Neal's settled maximum | Per-level selector bounds | ROM-BACKED DATA / ARCADE-OBSERVED |
| Tankers | minimum 1; maximum 2 | ROM minimum/maximum rows; Neal's settled maximum | Per-level selector bounds | ROM-BACKED DATA / ARCADE-OBSERVED |
| Spikers | minimum 0; maximum 0 | Neal's settled no-Spiker observation | Per-level selector bounds | ARCADE-OBSERVED / SUPPLIED BY NEAL |
| Pulsars | minimum 1; maximum 3 | Local ROM parameter rows for `$26` | Per-level selector bounds | ROM-BACKED DATA |
| Fuseballs | minimum 1; maximum 5 | ROM minimum row; Neal's settled maximum | Per-level selector bounds | ROM-BACKED DATA / ARCADE-OBSERVED |
| Tanker cargo vector | `[0x01, 0x01, 0x02, 0x03]` = Flipper, Flipper, Pulsar, Fuseball | ROM `tanker_load` defaults and `$26` parameter rows | Current typed-cargo seam has no Pulsar representation | **BLOCKING** |
| Practical Flipper/Tanker speed | 3.09375 | Neal's settled comparison with Level 35 | Existing shared host-speed translation | PROJECT TRANSLATION |
| Next step | Blocked before implementation | Existing Tanker/cargo semantics reject Pulsar cargo | `TankerCargoSpecies`, `Level3WaveLedger`, production materialization | **BLOCKING** |

## Enemy composition and evidence conflicts

The bounded ROM rows establish ordinary supply 31 and a seven-unit
project-translated physical envelope for all three target effective levels.
Minimum rows establish Flippers 0, Tankers 1, Pulsars 1, and Fuseballs 1. The
task's direct observations supply the maxima and Spiker absence. In particular,
the supplied Flipper maximum 3 and Fuseball maximum 5 differ from ROM maxima
for these effective rows; Neal's settled observation is the controlling
authority for this task. The ROM minimum-Spiker row also conflicts with the
supplied no-Spiker observation. This conflict is recorded without reopening the
settled observation or promoting it to ROM-backed evidence.

**Cargo is the blocking issue.** The ROM table selects `tanker_load+2 = 0x02`
for effective levels `$24-$26` and `tanker_load+3 = 0x03` for `$31-$63`.
Initialization supplies the first two vector entries as `0x01`, making each
target vector `[0x01, 0x01, 0x02, 0x03]`. The ROM consumer maps cargo value 2
to Pulsar and 3 to Fuseball. Thus the source-backed candidate cargo species
include Flipper, Pulsar, and Fuseball; the existing two-identities-per-Tanker
policy would require homogeneous Pulsar cargo as a possible selection.

Current C# cannot represent that result:

- `TankerCargoSpecies` contains only `Flipper` and `Fuseball`.
- `Tanker` rejects any other cargo species.
- `Level3WaveLedger` accepts and validates only those two species.
- The production cargo materializer has factories only for Flipper and
  Fuseball cargo.

Silently dropping Pulsar from the source vector, translating it as another
species, or adding a new actor/cargo lifecycle would violate this task's
constraints. This is a cross-level architecture conflict requiring explicit
scope authorization before implementation.

**Enemy Composition Verification: PARTIALLY VERIFIED - BLOCKING.** Supply,
physical envelope, required minima, and the cargo vector are established for
the target rows. Full selector eligibility/min-max semantics, cargo species
representation, and end-to-end equivalence cannot be safely completed with
current production semantics. No exact ROM-equivalence claim is made.

## Repeated presentation and movement

Production mapping confirms Level 36 -> canonical Level 4 / shape row 3,
Level 37 -> canonical Level 5 / shape row 4, and Level 38 -> canonical Level 6
/ shape row 5. All three resolve palette cycle 2. No presentation source was
changed.

The prompt's repeated Flipper-owner rule identifies the Level 4/20, Level
5/21, and Level 6/22 families. The established behavior was not altered or
validated for new production dispatch because implementation stopped at the
required cargo conflict.

## Production, tests, and validator status

- Production files changed: none.
- Test files changed: none.
- Selector ownership, production Egg/admission dispatch, progression, terminal
  boundary, direct startup, invincible handling, and validator integration:
  not implemented.
- Focused Level 36/37/38 tests: NOT RUN (blocked before implementation).
- Production selector/Egg dispatch: NOT RUN.
- Spike/no-Spiker contracts: NOT RUN.
- Cargo lifecycle and reconstruction: NOT RUN.
- Repeated movement/presentation and palette: NOT RUN.
- Speed/projectile, progression, direct startup, Level 38 terminal/Level 39
  rejection, and validator: NOT RUN.
- Frozen Levels 1-35 contracts: NOT RUN.
- Protected Levels 1-16 campaign profile: NOT RUN; protected asset unchanged.
- Protected Level 17-origin playback: NOT RUN; protected recording unchanged.
- Full solution suite: NOT RUN.
- Fresh non-incremental Release build: NOT RUN.
- `git diff --check`: NOT RUN.
- No required validation is claimed as PASS.

## Manual handoff and acceptance

No manual commands are issued because the target production levels do not
exist. Manual acceptance remains pending and must not be attempted against this
blocked candidate.

## Unresolved issue and next action

Neal must explicitly authorize a separate, bounded design decision for
Pulsar-type Tanker cargo (or provide stronger source evidence that removes it
from the target cargo selection) before production implementation can resume.
No automatic follow-up investigation or architecture change was started.

## Final worktree/index state

- Branch: `master`; HEAD remains `e41a36a808fc155f35218d4eb4d186cea3f231a5`.
- Upstream remains equal; index remains empty.
- The pre-existing `.gitignore`, `.cursor/mcp.json`, and workspace-normalization
  material remain untouched and unstaged.
- Task records: the paired prompt and this blocked report.
- Production/test changes: none.
- Staged: no.
- Commit: NOT PERFORMED.
- Push: NOT PERFORMED.
- Candidate levels 36-38: not implemented and not stable for manual testing.

LEVELS 36–38 IMPLEMENTATION NOT STABLE ENOUGH FOR MANUAL TESTING

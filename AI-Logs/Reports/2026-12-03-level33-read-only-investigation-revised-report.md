Supersedes:
- `AI-Logs/Reports/2026-12-03-level33-read-only-investigation-report.md`
  - supersedes its readiness disposition and the specific findings corrected
    below; the prior report is preserved unchanged.

Does not supersede:
- the accepted Level 32 closeout;
- accepted Level 1-32 behavior or project translations;
- the architecture program closeout or its production-adoption status.

# Tempest Level 33 Read-Only Investigation (Revised)

Date: 2026-12-03

## 1. Executive conclusion

**Investigation disposition: PARTIALLY VERIFIED**

**Implementation readiness: NOT READY**

Level 33's identity, 16-level shape lookup, third palette-cycle identity,
ordinary supply, most species eligibility, ordinary selection behavior, and
Tanker cargo selection vector are source-backed. Neal's caps remain controlling:
`MaximumPulsars = 3` and `MaximumFuseballs = 2` (`ARCADE-OBSERVED`).

Implementation remains blocked by the unsupported Fuseball-cargo factory and
identity/lifecycle path, unresolved Tanker Fuseball re-entry/Super-Zapper
behavior, the still-uncalibrated Level 33 host-speed translation, and the
unavailable third-cycle palette bytes. The exact mapping between the ROM's
six-actor admission threshold and the project's seven-unit physical-envelope
translation also needs to be carried explicitly into an implementation
decision.

No source or tests were changed. No MAME, interactive game, recording, image,
or video was opened. No tests were run. Nothing was staged, committed, pushed,
fetched, or switched.

## 2. Starting repository state

- Branch: `experiment/architecture-redesign`
- HEAD: `50c6e9b5772657b71b2268719dcae55500f11bb3`
- Upstream: `origin/experiment/architecture-redesign`
- Index: clean.
- Pre-existing tracked work: modifications to
  `.github/copilot-instructions.md`,
  `AI-Logs/Reports/2026-12-02-level30-final-closeout-report.md`, and
  `AI-Logs/Reports/2026-12-03-level31-final-closeout-report.md`.
- Pre-existing untracked work included extensive AI-Logs, Process Audits,
  MAME/reference material, and local user assets. The existing
  `2026-12-03-level33-read-only-investigation-prompt.md` and
  `2026-12-03-level33-read-only-investigation-report.md` were preserved.
- No branch switch, fetch, or other Git mutation was performed. The
  investigation used the current worktree/branch as requested.

The current branch is not named `master`; the architecture program closeout
describes this as an experiment branch and says production adoption still
requires a separate decision. That status is not silently treated as an
adoption decision.

## 3. Authority reviewed and freshness

Reviewed the current project instructions, Level 33 extension-safety guide,
architecture assessment excerpts, Level 32 closeout, the architecture program
final closeout, current LevelConfiguration/LevelProgression/
LevelPolicyValidator, Level 17 and Level 32 selectors, relevant renderer/
palette/tube catalogs, current Level 32 production tests, and the local Atari
disassembly `Reference/arcade/Tempest Rom Source code.md`.

The required
`AI-Logs/Reports/2026-12-03-architecture-production-adoption-report.md` was
not present. The available architecture program closeout says adoption remains
a separate decision. The optional preliminary Level 33 findings file was also
not present. The existing Level 33 report was read as preliminary historical
context, not authority.

The relevant accepted Level 32 sections of
`TEMPEST-BEHAVIOR-SPEC.md` and `TEMPEST-DEVELOPMENT-NOTES.md` were reviewed;
the complete 4,000+ line documents were not re-read line by line in this
bounded pass. This is an authority-review limitation and is included in the
partial disposition. No screenshots, videos, protected recordings,
`TEMP/myNotes.md`, or raw ROM files were accessed.

## 4. Level 33 identity matrix

| Field | Finding | Evidence class | Confidence |
|---|---|---|---|
| Displayed level | 33 | ROM-BACKED | HIGH |
| Zero-based progression index | 32 | PROJECT TRANSLATION | HIGH |
| Effective gameplay parameter level | 33 (`$21`) | ROM-BACKED | HIGH |
| Shape-cycle position | Position 1 of the third 16-level cycle | ROM-BACKED | HIGH |
| Tube row / canonical owner | Shape row 0 / Level 1 | ROM-BACKED + PROJECT TRANSLATION | HIGH |
| Topology / lane count | Reused canonical Level 1 closed, 16-lane shape | PROJECT TRANSLATION | HIGH |
| Palette identity | Cycle index 2 (third 16-level block) | ROM-BACKED | HIGH |
| Direct start / natural progression | Unsupported now; a later implementation requires direct Level 33 and 32→33 progression | PROJECT DECISION | HIGH |
| First implementation terminal | Level 33 only if explicitly authorized as the development boundary | PROJECT DECISION | HIGH |

Displayed level, effective gameplay rows, shape row, and palette cycle are
independent. Shape repetition establishes no Level 17 or Level 32 gameplay,
composition, cargo, or tuning reuse.

## 5. ROM indexing and lookup paths

The ROM stores `curlevel` zero-based and forms the effective level by adding
one in the parameter setup (`$92c5-$92d4`). Level 33 therefore reaches the
parameter consumer as `$21`. The `$9607` pointer table selects individual
parameter sources, while `$968f` dispatches direct, range, arithmetic,
alternating, and 16-level-block lookup forms. The lookup loop at `$92d6-$9328`
uses the active table consumer and writes each result to its own destination.
Level 33 is below the high-level random/clamp branch beginning at `curlevel
>= $62`; no saturation applies.

The tube path `get_tube_no` (`$c2e8-$c30c`) reduces the displayed level by
16-level cycles and indexes the ROM remap. For 33, the within-cycle entry is
the first entry, which maps to shape row 0. The Flipper movement and starting
Spike lookups use their own 16-position lookup; most species and tuning rows
use effective level/ranges instead.

## 6. Enemy Composition Verification

**Result: PARTIALLY VERIFIED**

**Composition classification: VARIABLE COMPOSITION**

| Requirement | Level 33 finding | Evidence class | Confidence |
|---|---|---|---|
| Ordinary original supply | Medium/default `wave_enemies` result is 33; hard-difficulty post-processing changes the base supply | ROM-BACKED | HIGH |
| Pending/reserve | All 33 original units are initialized in the ROM pending-entry mechanism; this is supply, not 33 simultaneously active actors | ROM-BACKED | HIGH |
| Active Eggs | The ROM source does not establish a Level 33-specific active-Egg count; current C# uses the shared accepted 4-active / 2-approaching / 50-tick reserve translation | PROJECT TRANSLATION | MEDIUM |
| Backing records | `max_enm = 6`; enemy records are addressed at indices 0 through 6 (seven addressable records) | ROM-BACKED | HIGH |
| Active admission gate | Pending activation is held when `enemies_in + enemies_top >= 6` | ROM-BACKED | HIGH |
| C# envelope equivalence | Current accepted selectors use a seven-unit physical limit, while latent cargo is tracked separately for species availability. Exact equivalence to the ROM active-count gate is not established by this pass | PROJECT TRANSLATION | LOW |
| Selector behavior | Available minima are attempted before optional/random selection; a separate Spiker/Tanker choice uses Spike height; remaining eligible types use POKEY-driven order | ROM-BACKED | HIGH |
| RNG / composition | Tanker cargo selection uses POKEY 1; optional species ordering uses POKEY 2. Identity and cargo therefore vary; this is not a fixed species tuple | ROM-BACKED | HIGH |
| C# determinism | Future implementation must retain seeded simulation RNG and deterministic playback; no exact fresh-run composition is asserted | PROJECT DECISION | HIGH |

### Per-species eligibility and bounds

| Species | Level 33 semantics | Evidence class | Confidence |
|---|---|---|---|
| Flipper | Minimum 0, maximum 5. The ordinary selector's no-minimum path skips it, so it is not directly selected as an ordinary original. Tanker-carried Flippers remain eligible and count against the Flipper availability cap | ROM-BACKED | HIGH |
| Tanker | Minimum 1, maximum 2. Directly selectable; minimum is required before optional selection, maximum caps active Tankers | ROM-BACKED | HIGH |
| Spiker | The Level 33 range is absent in both the minimum and maximum lookup tables. The parameter loop reaches the zero terminator, so both effective values are 0 and ordinary Spikers are ineligible. The later Spiker-speed row is dormant | ROM-BACKED | HIGH |
| Pulsar | Minimum 1; `MaximumPulsars = 3` is Neal-verified and settled. Direct selection is active. No Level 33 Tanker cargo code selects Pulsars | ROM-BACKED for minimum/eligibility; ARCADE-OBSERVED for maximum | HIGH |
| Fuseball | Minimum 1; `MaximumFuseballs = 2` is Neal-verified and settled. Both direct selection and Tanker cargo are available | ROM-BACKED for minimum/eligibility; ARCADE-OBSERVED for maximum | HIGH |

Minimums are required-selection thresholds only when availability is nonzero.
The ROM selector's optional-selection pass also uses nonzero minimum values as
an eligibility gate, which is why Flipper minimum 0 does not imply direct
ordinary Flipper selection. Positive maximum alone is not proof of ordinary
eligibility.

### Supply, envelope, accounting, and selection

`wave_enemies` is looked up for effective level 33, then assigned to
`enemies_pending`. The pending table is sized for 64 entries and initializes
one pending record per original. Starting Spike/lane state is held in separate
arrays and is not included in the species counters.

The ROM distinguishes seven addressable records from the six-count
`enemies_in + enemies_top` activation threshold. C# Level 32's accepted
seven-unit selector is useful as a compatibility reference, but not proof that
the Level 33 actor/latent-cargo accounting is equivalent. This distinction
requires explicit treatment in any later implementation.

The ROM computes species availability from maximum minus live species count.
For each active Tanker it subtracts two units from the relevant species
availability; cargo code `$03` is remapped to the Fuseball counter. Thus latent
Tanker cargo participates in the same species-cap availability calculation.
When released, cargo becomes separate species actors. The exact identity
accounting through Fuseball cargo re-entry and stillborn/zap transitions is
not established here.

### Neal-verified caps and source conflict

`MaximumPulsars = 3` and `MaximumFuseballs = 2` remain
`ARCADE-OBSERVED — NEAL MANUAL MAME VERIFICATION`. No follow-up comparison,
neighbor-level inference, or reinterpretation was performed.

An earlier broad table excerpt incidentally exposed a raw Fuseball maximum
entry that appears inconsistent with Neal's verified value. Per instruction,
that table was not isolated or semantically interpreted, and no further
lookup was made. The conflict is recorded; Neal's value 2 controls this
milestone.

## 7. Tanker cargo and cargo-counting semantics

The four-entry Level 33 cargo vector is `[01, 01, 03, 01]`: entries 0/1 are
initialized to Flipper code `$01`; the active level tables resolve entry 2 to
Fuseball code `$03` and entry 3 to `$01`. The Tanker picker starts at a POKEY
random index, scans the vector cyclically, and accepts a type with remaining
species availability. This is a variable, table-driven eligible set, not a
fixed Level 33 cargo tuple. Different Tankers can select different pairs when
availability permits.

The cargo type is homogeneous and represents two children: `$01` splits into
two Flippers and `$03` into two Fuseballs. Pulsar code is not selected by this
Level 33 vector. Cargo availability checks the same species cap as direct
selection and charge two latent units while the Tanker is active. The verified
Fuseball maximum of two therefore permits at most two Fuseball identities
across direct and latent cargo accounting.

ROM type/action dispatch identifies Fuseballs with `$61`; the released
species remains Fuseball, not a new enemy class. However current C# `Tanker`
has only Flipper cargo state/release, and `TempestGame` routes every cargo
identity through a Flipper factory. There is no Tanker Fuseball factory,
typed cargo identity, or Fuseball cargo re-entry path.

**Unresolved / blocking:** the exact Level 33 Fuseball cargo behavior on
natural release, player-shot destruction, Super Zapper/stillborn handling,
death reconstruction, and re-entry is not represented by the current C#
path, and the bounded source review did not establish all of those transitions.
This is a missing species-specific factory/lifecycle integration requirement,
not evidence that a new Fuseball movement engine is needed.

## 8. Ordinary Flipper movement and cargo movement

The 16-position `flipper_move` lookup resolves Level 33 to ROM program `$07`.
This is a ROM-backed movement-program selection. The project already has
`Straight07`/`Level17Straight07` semantic seams; use of a matching seam is a
bounded `PROJECT TRANSLATION`, not proof that Level 17 gameplay policy is
Level 33 policy.

Because minimum Flippers is zero and the active selector skips zero-minimum
types, ordinary Flippers are not spawned directly. The `$07` route is relevant
to Flipper cargo. No distinct Level 33 movement program is established.
Canonical geometry is Level 1, closed with 16 lanes; the canonical owner,
not displayed Level 17, should own any geometry/pivot dispatch. Lane-angle
metadata is not shown as necessary for Level 1's canonical geometry. Exact
initial handedness/direction is not established by the table lookup alone.

Tanker climb uses the ROM Flipper speed data. For cargo, Flippers use the
`$07` movement program; Fuseballs enter their `$61` type/action dispatch, and
common movement then applies the relevant level flags/parameters. No new
fundamental movement class is proven. C# currently supports Tanker Flipper
release routes only.

## 9. Speed and firing

| Parameter | Level 33 ROM/source result | Consumer / C# status | Evidence class |
|---|---|---|---|
| Flipper/Tanker raw speed | `$94` from the 33-39 arithmetic row | ROM `crack_speed` creates fixed-point movement data; there is no generic C# raw-to-host converter. No Level 33 host speed is assigned | ROM-BACKED |
| Spiker speed | `$D8` row exists but Spikers are ineligible at 33; dormant | Must not be applied | ROM-BACKED |
| Shot holdoff | `$14` = 20 ticks for the applicable level range | Matches established high-level C# holdoff pattern | ROM-BACKED / PROJECT TRANSLATION |
| Enemy-shot capacity | Raw last slot index 2; 3 active slots | Shared capacity convention | ROM-BACKED / PROJECT TRANSLATION |
| Enemy projectile speed | Raw `$C0`; ROM `crack_speed` consumer applies | Existing Levels 21-32 host translation is 5 units/update; Level 33 continuation is not independently accepted | ROM-BACKED / PROJECT TRANSLATION |
| Player-shot capacity | No per-level player-shot capacity parameter was found in the `$9607` parameter vector; player-shot storage is a separate fixed array | No Level 33-specific cap established | ROM-BACKED |
| Species firing | Pulsar firing flag is zero below the ROM firing threshold; Spikers are ineligible | Pulsars do not fire on this row; no active Spiker firing | ROM-BACKED |

The accepted Level 31/32 host speed model is not a literal equality with the
ROM raw byte. The Level 33 raw `$94` does not independently establish a visible
host speed; do not copy the Level 32 host value. No new MAME speed
investigation was run. A Level 33 host speed and projectile-lead translation
still requires Neal's approval.

## 10. Spiker and Spike

Effective minimum and maximum Spikers both resolve to zero at Level 33 because
the active range tables have a gap at `$21`; the selector cannot admit a
Spiker. The later `$D8` Spiker speed row is dormant. Consequently, Spiker
firing, projectile interactions, and terminal Spiker conversion are not
active Level 33 behavior.

The 16-cycle `wave_spikeht` row is `$00` at position 1. `set_enm_and_spikes`
copies that value to every lane; C#'s existing
`StartingSpikeHeightForDisplayedLevel(33)` returns no starting Spike. The
accepted project invariant that a Spiker projectile travels faster than its
firing Spiker remains unchanged, but has no active Level 33 Spiker to govern.

## 11. Pulsar findings (excluding maximum re-investigation)

- Direct eligibility/minimum: active, minimum 1 (`ROM-BACKED`).
- Maximum: 3 (`ARCADE-OBSERVED`, settled; not investigated).
- Tanker cargo: not selected by the Level 33 cargo vector (`ROM-BACKED`).
- Threshold: `$A0`; the movement consumer selects movement speed around this
  threshold (`ROM-BACKED`).
- Pulse beat: `$06` for the applicable level interval; the pulse accumulator
  consumes it (`ROM-BACKED`).
- Flip rate: `$14` at effective level `$21`; the range lookup selects
  the second value for this level and the movement timer consumes it
  (`ROM-BACKED`).
- Fixed movement component: ROM initializes fixed-point Pulsar speed to
  `$FEA0`; the accepted C# translation uses 1.375 on Level 32, but the Level
  33 effective host value is not accepted (`ROM-BACKED` / `PROJECT TRANSLATION`).
- Deep-side movement: the ROM selects Flipper speed on one side of the
  threshold. Level 33 host mapping from raw `$94` is unresolved.
- Firing: disabled for Level 33 (`ROM-BACKED`).
- Reconstruction: direct Pulsar is handled by the existing shared actor
  lifecycle; no Tanker Pulsar cargo reconstruction applies.

## 12. Fuseball findings (excluding maximum re-investigation)

- Direct eligibility/minimum: active, minimum 1 (`ROM-BACKED`).
- Maximum: 2 (`ARCADE-OBSERVED`, settled; not investigated).
- Tanker cargo eligibility: code `$03` is present in the Level 33 cargo vector
  (`ROM-BACKED`).
- Movement flag: `$C0` for the Level 33 range (`ROM-BACKED`).
- Movement probability threshold: `$C0`; the ROM compares POKEY 2 random data
  against this threshold before the conditional action (`ROM-BACKED`).
- Movement action uses the common Fuseball movement entry and level flags;
  no new Fuseball strategy is established (`ROM-BACKED`).
- Scoring, stillborn zap, cargo release/re-entry and death reconstruction for
  Tanker-carried Fuseballs remain unresolved for the current C# path.
- Direct Fuseball actor support exists; Tanker-carried Fuseball factory and
  identity/lifecycle support do not.

## 13. Presentation and palette

The ROM tube remap gives shape row 0, canonical Level 1 owner, closed topology,
and 16 playable lanes. Reuse the canonical Level 1 geometry/projection/
calibration/effective entity and lane presentation. Do not copy or recalibrate
Level 1 presentation, and do not infer Level 1 gameplay policy from the shape.

The ROM `setcolours` routine selects a block for each 16-level cycle. Level 33
selects the third block, so cycle identity 2 is established independently of
shape. The checked-in `RomPaletteCatalog`
contains only cycles 0 and 1; the source disassembly identifies the third block
but does not provide its byte values. `CyclePaletteResolver` rejects displayed
levels above 32. Exact Level 33 raw palette/host role mapping is therefore
unresolved and must not be guessed from Level 1 or 17.

HUD displayed-level identity should remain 33 when supported; cycle palette
and shape owner remain separate. The standard Level 32 exit/next-level
approach is a project transition seam, not a ROM-derived Level 33 terminal
policy.

## 14. Reconstruction, completion, and progression

- ROM pending supply is 33 original units; Level 33 has no special evidence
  for a different Egg/reserve mechanism.
- Current C# progression stops at Level 32. A future implementation requires
  explicit Level 32 to 33 progression and direct startup.
- Level 33 may be terminal only as the intentional first implementation
  boundary; do not copy Level 32's terminal rule as arcade behavior.
- Shared completion/identity obligations can be reused only after a typed
  Fuseball cargo identity exists. Current production ledger and re-entry paths
  model Tanker Flipper cargo.
- No active Spikers or starting Spikes means no Level 33 Spiker/Spike
  completion obligation. Full Fuseball cargo stillborn and reconstruction
  obligations remain unresolved.

## 15. C# implementation seams and explicit Level 32 boundaries

Read-only seams identified:

- `LevelConfiguration`: add no Level 33 entry today; effective tuning switches
  terminate at 32.
- `Level33WaveSelection`: independent Level 33 supply, eligibility, minima,
  observed caps, random selection and Tanker cargo availability. Do not copy
  Level 32's species tuple or selector.
- `LevelProgression`: explicit 31→32 chain currently ends at Level 32; add
  32→33 only in an authorized implementation.
- `DebugController`: direct start resolves through `LevelProgression`; null
  33 is rejected.
- `LevelPolicyValidator`: currently requires terminal 32 and unsupported 33.
- `TempestGame`: explicit Level 32 selector/admission/tuning branches; direct
  Fuseball support exists, but all Tanker cargo hatch/release/re-entry flows
  currently create Flippers.
- `Tanker`: `CarriedFlipperCount`, `ReleaseFlipperCargo`, and Flipper-specific
  movement are the only production cargo API.
- `Level3WaveLedger`: cargo identities are two units attached to a Tanker;
  currently materialized as Flipper cargo.
- `RomTubeMappingCatalog`: shape remapping already computes any 16-cycle row
  and canonical owner.
- `RomPaletteCatalog` / `CyclePaletteResolver`: only cycles 0/1 are cataloged
  and resolver-bounded; cycle 2 needs sourced data.
- Repeated-shape output tests must compare effective Level 33 output with
  canonical Level 1 output, independently of palette and gameplay.

Explicit boundaries to update only when implementation is authorized include
the Level 32 progression terminus, direct-start/support assertions, policy
validator terminal/unsupported checks, Level 32 branches in `TempestGame`,
LevelConfiguration tuning upper bounds, palette resolver/catalog, debug error
text, and test expectations asserting Level 32 is last. Current source and
tests remain unchanged.

## 16. Existing mechanisms and future tests

Potentially reusable without gameplay policy reuse: direct Fuseball actor
fundamentals; deterministic RNG/recording; generic Egg/pending-supply path;
canonical shape mapping; shared all-rim/completion infrastructure; existing
`Straight07` movement seam; shared fixed-point speed consumers; and Level 32
selector structure as a code-pattern reference only.

Focused future tests should protect:

1. Level 33 identity/indexing, direct start, 32→33 progression and terminal 33.
2. Supply, pending units, separate six-count activation/seven-record envelope,
   species eligibility and the zero-minimum Flipper exclusion.
3. Tanker cargo vector selection, homogeneous pairs, latent cap accounting,
   direct/released/re-entered Fuseball identity conservation, and each
   natural/shot/Super-Zapper release case.
4. Variable seeded composition and deterministic replay; no static wave tuple.
5. Flipper/Tanker/Fuseball movement, Pulsar threshold/beat/flip/firing,
   shot capacity/holdoff/projectile lead, and Spike absence.
6. Exact third-cycle palette and repeated-shape effective output versus Level
   1; palette must remain cycle-keyed, not shape-keyed.
7. Frozen Level 1-32 production/recording contracts and LevelPolicyValidator
   support boundaries.

## 17. Post-architecture Level-extension observation

The extension-safety guide made independence of wave policy, tuning, cargo,
movement, presentation and palette explicit. `LevelPolicyValidator` exposes
current policy, caps, cargo types, canonical owner, shape row, palette index
and terminal status, making the Level 33 seams faster to locate. The existing
explicit selectors and `LevelProgression` chain are also straightforward to
audit.

The architecture did not eliminate source archaeology: active ROM consumers
were still required to distinguish the zero-minimum Flipper from direct
eligibility, identify the Spiker range gap, and separate latent cargo from
actor records. Fuseball cargo identity remains a real unimplemented
responsibility, not a missing abstraction. The guide materially helped, but
the required production-adoption report is absent and the current branch
remains `experiment/architecture-redesign`; no adoption conclusion is made.

## 18. Unresolved questions and arcade proposal

### Blocking unresolved items

1. Fuseball Tanker cargo lifecycle: exact natural/shot/Super-Zapper release,
   stillborn behavior, death reconstruction and re-entry identity.
2. Exact C# equivalence of the ROM six-count active gate and seven addressable
   records to the accepted seven-unit Level 32 selector representation.
3. Level 33 practical Flipper/Tanker and deep-side Pulsar host speed; raw ROM
   conversion is not a C# host calibration.
4. Third-cycle palette raw bytes and corresponding host role mapping.
5. Full authority freshness review, including the missing architecture
   production-adoption report and the complete behavior/development documents.

### ARCADE INVESTIGATION PROPOSED — NEAL DECISION REQUIRED

Exact question: when a Level 33 Tanker selected with Fuseball cargo is destroyed
by the Super Zapper or by a player shot, what happens to both Fuseball
identities through stillborn handling, scoring, death reconstruction and
re-entry?

Evidence checked: Level 33 cargo vector and random selector; `$028A` split
identity comments for two Fuseballs; current C# Flipper-only release,
stillborn and ledger paths. The current local source pass did not establish
the complete Level 33 Fuseball-cargo lifecycle, and current C# has no such
factory.

Minimal observation if Neal authorizes it: on Level 33, encounter one
Fuseball-carrying Tanker; separately destroy it by shot and Super Zapper,
then observe the two children's identity, zap/scoring state, and behavior
after a player death/re-entry. Do not launch MAME without Neal's decision.
A bounded project decision could model cargo as two Fuseball identities
through shared lifecycle only if Neal explicitly accepts that translation;
it must not be presented as ROM-backed.

## 19. Commands, bounds, and validation

- Read-only `git status`, `git rev-parse`, `git branch -vv`, unstaged/cached
  diff summaries and source/test path checks; no fetch or branch mutation.
- Bounded `rg` searches scoped to current configuration, selector, palette,
  progression, tests and the local disassembly; output limits were applied to
  broad searches. No scripts, loops, MAME, runtime probes or test suite.
- Source-consistency review traced the `$9607` tables through `$92d6`,
  `$968f`, enemy-selection `$99a5-$9afc`, cargo dispatch, and color/tube
  lookup code. The revised maximum conflict was not isolated or re-queried.
- Automated validation: **NOT RUN** (read-only task; no source/tests changed).
- Manual game/MAME: **NOT RUN**, as required.

## 20. Final repository state and recommendation

Only the paired revised prompt and this distinct revised report were created.
Production code, tests, durable behavior documentation, instructions,
recordings, profiles, and protected assets were unchanged. The index remains
clean; nothing was staged, committed, or pushed. All pre-existing tracked and
untracked work, including the earlier Level 33 prompt/report, remains intact.

**Recommendation: NOT READY FOR IMPLEMENTATION PROMPT.** First obtain Neal's
decision on the narrow cargo lifecycle observation (or an explicitly accepted
bounded project translation), resolve the host movement and third-cycle palette
translations, and reconcile the active/physical envelope mapping. Then
revalidate the full current authority set and issue a separately authorized
implementation prompt. Level 33 remains unsupported.

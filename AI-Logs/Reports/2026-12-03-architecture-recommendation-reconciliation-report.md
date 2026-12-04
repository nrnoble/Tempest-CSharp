# Tempest Architecture Recommendation Reconciliation and Closeout-Readiness Report

Date: 2026-12-03

## Executive summary

**Final recommendation: A. READY FOR ARCHITECTURE CLOSEOUT.**

The post-Level-32 architecture experiments support a narrow conclusion:

- construction-time validation and a source-derived capability inventory are
  useful;
- broader policy bundles and semantic wave-policy adapters would mostly
  relocate heterogeneous compatibility branching;
- a production-level catalog would duplicate or move the existing immutable
  construction database without demonstrated ownership benefit;
- generic actor lifecycle rewrites, universal numeric compatibility replacement,
  and broad rendering/input/audio/playback redesign are not justified;
- the remaining LevelConfiguration and TempestGame responsibilities are mostly
  coherent with the actual source and accepted behavior.

No remaining concrete issue is compelling enough to justify another experiment
before Level 33. The candidate architecture is suitable for a separately
authorized Level 33+ milestone after a dedicated architecture closeout
documents these decisions.

## Starting Git state

- Starting branch: `experiment/architecture-redesign`
- Starting HEAD: `0d76e90`
- Normal `git fetch --prune --tags` completed successfully.
- HEAD remained synchronized with `origin/experiment/architecture-redesign`
  at 0 ahead / 0 behind.
- `origin/master` and the experiment branch remained at the same HEAD.
- Pre-existing tracked modifications remained in
  `.github/copilot-instructions.md` and two Level 30/31 closeout reports.
- Extensive unrelated untracked AI-Logs, process-audit, session-thought,
  reference, protected-local, scratch, screenshot, and recording material
  remained untouched.
- No merge, rebase, pull, reset, clean, stash, switch, discard, stage,
  commit, or push was performed.
- This review created only the paired prompt and this report.

The substantive prompt is preserved at
`AI-Logs/Prompts/2026-12-03-architecture-recommendation-reconciliation-prompt.md`.

The validator and capability changes from prior experiments are present:

- `src/Tempest.Game/Levels/LevelPolicyValidator.cs`
- `tests/Tempest.Game.Tests/LevelPolicyValidatorTests.cs`
- `TEMPEST-LEVEL33-EXTENSION-SAFETY-GUIDE.md`

The semantic-adapter experiment introduced no production or test changes.

## Authority and evidence reviewed

Reviewed:

- `.github/copilot-instructions.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-POST-LEVEL32-ARCHITECTURE-EXPERIMENT-PLAN.md`
- `TEMPEST-ARCHITECTURE-ASSESSMENT.md`
- `TEMPEST-LEVEL33-EXTENSION-SAFETY-GUIDE.md`
- `AI-Logs/Reports/2026-12-03-architecture-validator-experiment-report.md`
- `AI-Logs/Reports/2026-12-03-semantic-adapter-feasibility-report.md`
- `AI-Logs/Reports/2026-12-03-capability-matrix-extension-safety-report.md`
- `AI-Logs/Reports/2026-12-03-level32-final-closeout-report.md`

Also reviewed relevant current source, including `LevelConfiguration`,
`LevelProgression`, `LevelPolicyValidator`, `LevelPolicyValidatorTests`,
representative `LevelNWaveSelection` types, and policy-heavy areas of
`TempestGame`.

No screenshots, videos, frames, recordings, or protected visual assets were
inspected or modified.

## R1-R9 reconciliation

| ID | Original recommendation and intended benefit | Evidence since assessment | Current implementation/state | Final disposition | Further action |

| R1 | Create a read-only baseline manifest for Level 1-32 behavior, tests, recordings, presentation pairs, and repository identity. Benefit: objective, recoverable comparison. | Level 32 closeout and the three experiment reports establish much of the baseline; no dedicated complete manifest was required by the experiments. | Repository, closeout, authority, suite, recording, and presentation state are distributed across closeout/report/documents rather than one manifest file. | `IMPLEMENTED-NARROWER` | No architecture work. A later experiment could create a baseline package, but this is a future-experiment prerequisite, not a current design improvement. |

| R2 | Split `LevelConfiguration` into core data plus composed semantic policy records. Benefit: reduce Boolean combinations and incomplete wiring. | The semantic-adapter experiment found independent wave, cargo, baseline, reconstruction, presentation, tuning, and lifecycle decisions. A bundle would duplicate or hide many compatibility combinations. | `LevelConfiguration` remains a central immutable record and catalog. | `REJECTED-BY-EVIDENCE` | Do not split broadly or introduce policy bundles. |

| R3 | Add construction-time validation for mandatory metadata and incompatible combinations. Benefit: catch Level 31/32-style omissions. | The narrow validator successfully detects policy contradictions, lane-angle omission/count mismatch, unresolved tuning, and terminal-boundary loss. | `LevelPolicyValidator` plus focused tests is implemented on the experiment branch. | `IMPLEMENTED` | Retain; extend only for source-backed invariants established by future level evidence. |

| R4 | Introduce an `IWavePolicy`/semantic adapter over existing per-level selectors. Benefit: reduce concrete-level dispatch and preserve provenance. | A delegating facade would still require the same compatibility graph and provenance. No meaningful consumer simplification was demonstrated. | Existing concrete `LevelNWaveSelection` classes and explicit flags remain authoritative. | `REJECTED-BY-EVIDENCE` | Do not prototype or migrate a universal wave-policy abstraction. |

| R5 | Create a separate `ProductionLevelCatalog`. Benefit: separate schema from 32 static definitions and improve auditability. | Moving construction would not change simulation behavior or create a new policy source. It would duplicate/move static declarations and leave `LevelProgression` as a parallel chain. | Static definitions remain in `LevelConfiguration`; `LevelProgression` owns the explicit chain. | `DEFERRED-WITH-REASON` | Do not implement before Level 33 unless a concrete current ownership problem arises. |

| R6 | Add capability-matrix tests across accepted levels. Benefit: find missing metadata and capability combinations. | The validator inventory now reports policy, supply, envelopes, species bounds, cargo, movement, lane-angle, reconstruction, tuning, presentation, palette, and terminal state. | Reflection-backed capability inventory and focused assertions are implemented. | `IMPLEMENTED-NARROWER` | Preserve it as a review/test view; do not replace historical milestone tests or add speculative universal fields. |

| R7 | Rewrite actors around a universal actor model. Benefit: theoretical uniformity. | Actor classes already represent meaningful gameplay types and share fundamentals; one universal engine would increase indirection and lifecycle risk. | No rewrite; existing meaningful actor types and shared helpers remain. | `REJECTED-BY-EVIDENCE` | AVOID. |

| R8 | Replace compatibility seams with numeric data. Benefit: cleaner but appearance-only. | Accepted translations, ROM evidence, and deterministic behavior differ among historically reused mechanisms. Numeric-only consolidation would obscure provenance and may alter frozen behavior. | Compatibility flags and explicit per-level selectors remain intentional. | `REJECTED-BY-EVIDENCE` | AVOID. |

| R9 | Redesign rendering, input, audio, or playback while working on level policy. Benefit: no demonstrated need. | The experiments changed no presentation or loop behavior and the rendering/presentation separation already works. | Existing rendering, input, audio, and playback boundaries remain unchanged. | `KEEP-AS-IS` | Defer indefinitely unless an unrelated concrete defect or explicit milestone requires it. |

## Target-component reconciliation

| Proposed component | Does current source represent responsibility adequately? | Did experiments show separation improves ownership/safety? | Would extraction reduce accidental complexity? | Would extraction duplicate or add indirection? | Is a named component appropriate? | Final disposition |

| `LevelCoreData` | Yes. Constructor fields plus derived identity/presentation properties define the immutable level core. | No demonstrated benefit beyond moving declarations. | Low benefit. | It would split a single static construction record and create synchronization obligations. | No separate type justified yet. | KEEP-AS-IS |

| `WavePolicy` | Partially as a concept, but not as one coherent runtime interface. Existing per-level selectors own the heterogeneous semantics. | No. The adapter experiment found broad compatibility and cargo/lifecycle/presentation separation. | No; it would hide the exact source authority. | Yes. An interface plus delegation or compatibility metadata would duplicate policy knowledge. | No universal named type justified. | REJECTED-BY-EVIDENCE |

| `ActorTuning` | Yes. Tuning is exposed through explicit configuration properties and static wave-selection constants. | Not enough to justify a bundle. | Small but not demonstrated. | A bundle would duplicate effective tuning resolution already centralized in `LevelConfiguration`. | No separate bundle justified. | KEEP-AS-IS / NARROWER |

| `MovementPolicy` | Yes. `BelowRimFlipperProgram`, pivot geometry, lane angles, and cargo movement are explicit semantic fields/enums. | The validator proves lane-angle metadata safety where needed. | It already avoids broad policy packaging. | No extraction found with a cleaner ownership boundary. | Existing enum and metadata fields are appropriate. | KEEP-AS-IS |

| `LifecyclePolicy` | The responsibility is distributed among `Level`, `TempestGame`, Tanker/cargo ledger code, and configuration reconstruction flags, but this reflects distinct lifecycle state. | No safe generic bundle was demonstrated. | A new named type could centralize declarations only. | It would duplicate runtime-ledger state or introduce callbacks. | No named universal lifecycle policy justified. | DEFERRED-WITH-REASON |

| `PresentationBinding` | Yes. Tube mapping, ROM presentation metadata, adapter, calibration, and canonical owner are established in dedicated presentation components. | Not for level-policy work. | It would not improve the existing path. | It would duplicate shape-owner and palette-independent concerns. | Existing catalog/adapters are preferable. | KEEP-AS-IS |

| `ProductionLevelCatalog` | The static level properties plus progression chain are adequate as the accepted immutable construction database. | A catalog may improve registration in the abstract, but no concrete review or safety problem proved its benefit. | Low benefit. | It would duplicate or move 32 definitions and synchronize with `LevelProgression`. | No named catalog justified at this checkpoint. | DEFERRED-WITH-REASON |

| `LevelPolicyValidator` | Yes. It is the narrow result that demonstrably improves construction safety. | The validator catches real source-backed omissions and contradictions. | It separates diagnostic invariants without moving gameplay ownership. | It is intentionally not a policy source or runtime dispatcher. | Appropriate named component. | IMPLEMENTED / KEEP-AS-IS |

## LevelConfiguration responsibility review

The current `LevelConfiguration` remains responsible for several roles:

- immutable core level identity and geometry;
- 32 static production definitions;
- effective tuning resolution;
- per-level compatibility properties;
- conversion helpers and accepted project translations;
- movement and presentation metadata;
- cargo, reconstruction, and terminal relationships;
- exit and enemy-composition declarations.

### Cohesion assessment

The combination is not automatically harmful. It is a strongly cohesive
configuration-time record: values that must be constructed together for a level
are visible together, and the static declarations preserve provenance. It also
acts as the production catalog, but catalog ownership is not currently causing
an observed construction ambiguity that `LevelProgression` and the validator
cannot manage.

The worst risk is accidental omission of independent metadata, as shown by the
Level 32 lane-angle regression. The validator now protects that exact
construction invariant and provides explicit capability inventory.

### Roles that remain coherent

- production level definitions;
- core identity, geometry, supply, and start state;
- effective tuning and tuning overrides;
- movement metadata;
- presentation metadata ownership;
- compatibility flags.

These declarations have to be interpreted together even when they govern
different runtime consumers. Moving them into separate records would require
combining or synchronizing the records at construction and could make the
level definition harder to audit.

### Roles that are more questionable

- conversion helpers and effective-tuning switches;
- compound range/compatibility predicates;
- reconstruction and lifecycle-derived Boolean properties.

The experiments do not prove that these are sufficiently harmful to split.
Several helpers already encode deliberate non-generic compatibility baselines
and should not be converted into broader abstractions.

### Mitigation sufficiency

The validator/capability inventory materially mitigates the strongest concern:
correctness depends on remembering independent properties. It does not attempt
universal validation of composition or cargo semantics, because those remain
heterogeneous and source-backed. It is therefore a good balance of safety,
auditability, and bounded scope.

## TempestGame small-extraction review

Potential extractions were compared without implementation.

| Candidate responsibility | Classification | Reason |

| `Enemy admission resolver` | `WORSE / MORE INDIRECTION` | The main admission path combines Egg state, cargo identity, active units, latent cargo, species minima/maxima, and level-specific selector calls. A resolver would centralize or duplicate the existing dispatch and could change RNG or update state timing. |

| `Envelope/minimum/maximum resolver` | `NEUTRAL / CODE MOVEMENT` | Static per-level wave-selection classes already own these constants and admission operations. Returning one combined result would require a larger API and could obscure which per-level selector owns the semantics. |

| `Cargo-decision responsibility` | `NEUTRAL / CODE MOVEMENT` | Cargo admission, identity, ledger, re-entry, release, and movement are already divided by meaningful runtime owners (`Level`, `Tanker`, `Flipper`, and ledger methods). Centralizing them in `TempestGame` would not reduce its policy knowledge. |

| `Effective tuning resolver` | `NEUTRAL / CODE MOVEMENT` | `LevelConfiguration` already centralizes holdoff, shot capacity, and bullet-speed resolution. Extraction would duplicate properties or hide effective-level provenance. |

| `Terminal/completion policy helper` | `INSUFFICIENT EVIDENCE` | Completion has stateful special cases and rim/ledger checks in `TempestGame`. A helper could move pure checks, but no repeated ownership problem or demonstrated simplification was found. |

No candidate meets the full clear-improvement standard. There is no exact
single small extraction worth recommending as a separate bounded milestone.

## Configuration construction safety

The validator/capability matrix now prevents or detects:

- loss or contradiction of primary ROM wave-policy selection;
- `EndpointHinge` shared-center configurations with missing lane angles;
- lane-angle/count mismatches;
- unresolved effective tuning for holdoff or enemy-shot capacity;
- non-positive/non-finite Flipper tuning;
- loss of the Level 32 terminal boundary;
- loss of the Level 33 unsupported boundary;
- accidental omitted inventory dimensions in the 32-level chain.

Mistakes still appropriate for tests or manual evidence:

- exact variable whole-wave species sequences;
- Egg/pending-supply timing;
- cargo weighting and release ordering;
- lifecycle/reconstruction edge sequences;
- per-level RNG call/creation ordering;
- projection/calibration and perceptual presentation;
- new behavior not established for Level 33.

Structural risks that remain:

- independent static properties can still be omitted together;
- future tuning, cargo, movement, and presentation fields can be added without
  every consumer being updated;
- contradictory combinations can exist outside the validator's narrow
  source-backed invariants.

The smallest appropriate safeguards remain:

1. retain and extend the narrow validator only when a dependency is known;
2. add focused tests for independent responsibilities of a future level;
3. use the capability inventory as review evidence, not as a universal schema;
4. keep the Level 33+ extension guide as the construction checklist;
5. use deterministic and accepted recording gates for behavior-changing shared
   code.

No universal validation rule or construction DSL is justified.

## Level 33+ developer experience

The walk-through is **reasonably clear with documented exceptions**.

1. Evidence requirements: the project instructions and
   `TEMPEST-LEVEL33-EXTENSION-SAFETY-GUIDE.md`.
2. Canonical shape/presentation: ROM tube/presentation catalogs and repeated-
   shape owner lookup, with independent cycle palette.
3. Composition: independent ROM LevelN wave-selection investigation and the
   existing per-level selector pattern.
4. Flipper movement: explicit `BelowRimFlipperProgram`, pivot geometry, and
   lane-angle metadata in `LevelConfiguration`.
5. Tanker/cargo: independent level/cargo research plus the existing Tanker,
   Flipper, Egg, and cargo ledger/runtime paths.
6. Tuning/projectiles: `LevelConfiguration` effective properties, static
   `LevelNWaveSelection` constants, and existing actor tuning seams.
7. Metadata validation: `LevelPolicyValidator.ValidateLevel` and
   `ValidateProduction`, plus focused tests.
8. Progression/support: `LevelProgression` and direct-start lookup.
9. Tests: expected Level33 production/configuration tests, composition,
   cargo/lifecycle, repeated-presentation, campaign/frozen recording gates,
   capability inventory assertions, full suite, and Release build.
10. Frozen regressions: existing milestone tests, campaign profile,
    accepted recordings, and the default gate selected by the affected
    subsystem.
11. Explicit evidence: every new composition, movement, cargo, tuning,
    lifecycle, completion, and visual behavior must come from the authorized
    Level 33 investigation and Neal acceptance.

Potential wrong-location points:

- adding presentation/cycle behavior to an enemy policy selector or wave
  configuration;
- adding cargo behavior to the primary ROM-wave selector instead of an
  independent cargo policy;
- copying a neighboring level's tuning or composition before establishing
  Level 33 eligibility independently;
- moving static configuration into a catalog before proving construction
  equivalence;
- hiding a compatibility baseline inside a generic enum or adapter.

The existing guide is sufficient to name these boundaries, but future closeout
should retain the explicit `LevelConfiguration`/`LevelProgression`/
`LevelNWaveSelection`/`LevelPolicyValidator` homes.

## Over-engineering and AVOID decisions

- `AVOID`: wrapper/facade interfaces that delegate to existing per-level
  selectors without removing a level-specific decision.
- `AVOID`: policy bundles that combine wave admission, cargo, movement,
  reconstruction, tuning, and presentation merely for consistency.
- `AVOID`: a production catalog that duplicates static constructions and
  requires synchronization with `LevelProgression`.
- `AVOID`: generic universal actor/lifecycle engines.
- `AVOID`: numeric replacement of accepted compatibility and provenance seams.
- `AVOID`: factories or dependency-injection infrastructure with one practical
  implementation.
- `AVOID`: reflection for runtime gameplay dispatch; reflection is acceptable
  only for the existing review-only capability inventory.
- `AVOID`: broad configuration schemas for unknown future behavior.
- `AVOID`: parallel sources of truth for canonical shape, palette, and gameplay
  parameters.
- `AVOID`: a universal admission or terminal policy extraction that merely moves
  existing dispatch.
- `AVOID`: broad rendering/input/audio/playback redesign for level-policy debt.

## Rationale for architecture closeout

The architecture is not perfect, but it has:

- meaningful actor ownership;
- an explicit fixed-step/deterministic simulation;
- source-backed per-level wave selectors;
- an immutable level configuration;
- separate presentation/catalog/calibration components;
- explicit compatibility translations;
- a useful validator/capability inventory;
- broad test and recording protection;
- a Level 33+ extension-safety guide.

The main original concern, omitted/inconsistent construction metadata, is now
materially mitigated. The main proposed abstraction, a universal wave-policy
adapter, was rejected because it would obscure heterogeneous provenance and
compatibility. The main proposed structural move, catalog separation, has no
demonstrated ownership benefit sufficient to justify static-construction
migration risk.

## Unresolved issues

- exact variable whole-wave species sequences remain in per-level selectors;
- Egg/pending-supply and cargo identity edge semantics remain source/runtime
  concerns;
- no Level 33 behavior is defined or preconfigured;
- manual gameplay acceptance remains outside automated architecture review;
- future Level 33 composition, if introduced, will require independent evidence
  and Enemy Composition Verification;
- the baseline manifest can remain distributed until a separately authorized
  experiment explicitly requires a formal package.

These issues are documented exceptions, not architectural confusion that
requires another design phase.

## Final Git state

At the end of this review:

- branch: `experiment/architecture-redesign`;
- HEAD: `0d76e90`;
- upstream remains synchronized;
- no source, test, gameplay configuration, recording, or behavior-specification
  file was modified;
- the only task-created files are the prompt and report under `AI-Logs`;
- no staged changes, commit, push, merge, or branch switch was performed.

Before closeout, final status/diff verification remains required.

## Final next step

The exact next prompt should be a **separate, explicitly authorized architecture
closeout** that updates durable architecture documentation to record:

- the validator and capability inventory as retained architecture;
- explicit R1-R9 dispositions;
- rejection of semantic wave-policy adapters and catalog separation;
- retained `LevelConfiguration`/`LevelNWaveSelection`/`LevelProgression`
  ownership;
- the Level 33+ developer workflow;
- the over-engineering/AVOID decisions;
- any remaining accepted authority and provenance boundaries.

It should not implement source changes and should not begin Level 33.

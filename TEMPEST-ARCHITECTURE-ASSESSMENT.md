# TEMPEST Architecture & Design Assessment

**Stable Levels 1–32 Production Baseline**

> **Repository text edition**
> This Markdown file is the agent-readable repository edition of `TEMPEST Architecture Assessment.docx`. It preserves the substantive architecture assessment so that VS Code Copilot and normal repository search/diff tools can consume it as text. The Word document remains the human-readable formatted edition. If an accidental transcription difference is discovered, reconcile the two before treating the difference as an architectural decision.

Repository-ready architectural reference • Prepared for Neal • 3 December 2026

Assessment baseline: nrnoble/Tempest-CSharp, master @ 0d76e904faabd72630d50e52a42420903ca81020

> **AUTHORITY AND USE This document records an architectural assessment and experiment hypotheses. It does not supersede TEMPEST-BEHAVIOR-SPEC.md, TEMPEST-DEVELOPMENT-NOTES.md, accepted production behavior, or Neal’s manual acceptance. Proposed architecture remains experimental until separately validated and accepted. It does not authorize branch creation, code changes, commits, pushes, or Level 33 development.**

Purpose. Preserve the reasoning behind the post-Level-32 architecture experiment in a durable project reference. The existing TEMPEST-POST-LEVEL32-ARCHITECTURE-EXPERIMENT-PLAN.md remains the execution plan; this assessment explains why the experiment is worth considering, what must remain protected, and the conditions under which it should be revised or abandoned.

# Executive assessment

Conclusion: preserve the current production architecture while conducting a bounded, compatibility-first structural experiment only in the configuration and policy-selection layer. A wholesale engine rewrite is not justified by the present evidence.

The game is demonstrably stable at the accepted Level 32 boundary. The final closeout records manual acceptance, a passing 2,266-test solution suite, a clean Release rebuild, and successful deterministic recording validation. The architecture therefore has a proven behavioral asset that should be treated as a protected reference implementation, not as disposable legacy code.

The strongest design concern is not the enemy actor classes or the fixed-step simulation. It is the concentration of level identity, policy flags, selector dispatch, data conversion, compatibility decisions, and 32 production definitions in a small number of central files, especially LevelConfiguration and TempestGame. LevelConfiguration simultaneously acts as schema, catalog, conversion layer, policy registry, compatibility ledger, and production database. This increases the chance that adding a level or consolidating “equivalent” rules changes accepted behavior indirectly.

> **Recommended decision: KEEP the simulation, actors, rendering separation, deterministic playback, and accepted tests. EXPERIMENT with typed policy bundles and an explicit production level catalog. DO NOT rewrite gameplay lifecycles or broadly generalize actor routing at the outset.**

## Priority findings

| Priority | Finding | Disposition |

| --- | --- | --- |

| P0 | Protect the accepted Level 1–32 baseline and deterministic oracles. | Keep as-is; formalize a baseline manifest before any branch experiment. |

| P1 | LevelConfiguration has too many roles and many per-level Boolean selectors. | Prototype separation into immutable level data plus semantic policy bundles. |

| P1 | Level-specific wave selectors are explicit and auditable, but orchestration must know too many concrete level identities. | Introduce a common wave-policy contract incrementally; preserve selectors as adapters first. |

| P1 | Recent Level 31–32 defects demonstrate missing or wrong selector/metadata wiring, not failed actor fundamentals. | Improve construction-time validation and cross-shape/canonical inheritance checks. |

| P2 | Test coverage is broad, but test organization mirrors historical milestones and may hide capability coverage. | Add an architecture-level capability matrix without deleting milestone tests. |

| P3 | Presentation, input, audio, recording, and gameplay are already meaningfully separated. | Do not redesign without a demonstrated defect or measurable payoff. |

# Scope, evidence, and confidence

This assessment is anchored to the pushed GitHub repository at the stated baseline, the current project instructions, the post-Level-32 architecture experiment plan, the final Level 32 closeout, source inventories, LevelConfiguration, subsystem organization, and the committed test inventory. It also accounts for the project’s documented rejected generic routing experiment. It does not claim to replace a local IDE call-graph pass, runtime profiler, or a method-by-method review of every source file.

| Evidence class | Used for |

| --- | --- |

| Current production source | Present structure, level catalog, policy flags, subsystem boundaries, and source-level coupling. |

| Final closeout report | Accepted baseline, validation state, and the specific Level 32 metadata regression. |

| Project instructions | Authority, compatibility, determinism, manual acceptance, and change-safety constraints. |

| Architecture experiment plan | Previously identified hypotheses, failed/accepted experiments, and proposed controls. |

| Test inventory | Breadth of behavioral, presentation, playback, level, and regression coverage. |

| Historical AI reports | Context only. Historical reports are not treated as current authority unless confirmed by current source or durable documentation. |

## Confidence statement

High confidence: the configuration/policy-selection layer is the highest-value design-improvement target; accepted behavior can be harmed by apparently mechanical consolidation; simulation and deterministic validation are core strengths. Medium confidence: a typed policy-bundle design will materially reduce future errors, because the benefit still must be proven on representative levels. Low confidence: any prediction that a broad rewrite will save time through Level 99. That cannot be established without a bounded prototype.

# Current architecture map

| Layer | Primary responsibility | Assessment |

| --- | --- | --- |

| Application shell | Program startup, command-line options, paths, window/runtime integration. | Stable boundary; avoid speculative restructuring. |

| TempestGame orchestration | Owns the gameplay loop and coordinates level, actors, state, collisions, lifecycle, progression, presentation callbacks, and diagnostics. | Functional but high blast radius; should consume clearer policies rather than gain more level branches. |

| Levels | Geometry/definition, configuration, wave selection, admission, progression, ROM metadata, movement programs. | Best improvement target. Strong evidence is present, but responsibilities are mixed. |

| Gameplay actors | Enemy base plus Flipper, Tanker, Spiker, Pulsar, Fuseball, Egg, Spike, bullets, player, and shots. | Substantially shared actor model. Preserve unless a specific lifecycle flaw is demonstrated. |

| Systems | Audio, input, recording/replay, score, Super Zapper. | Good separation and strong testability. Preserve interfaces. |

| Rendering | Projection, Atari adapter/calibration, vector renderer/font, HUD, shot programs, palette, transitions. | Coherent specialized vector pipeline. Keep separate from simulation; avoid architecture churn. |

| Tests | Level production contracts, actor/lifecycle behavior, campaign/playback, presentation, options, diagnostics. | Excellent breadth. Add structural/capability views rather than replacing historical tests. |

## Observable control flow

Program and runtime options construct a TempestGame instance and supporting systems.

TempestGame advances a deterministic fixed-step state machine, reads an immutable LevelConfiguration, and coordinates mutable Level runtime state.

Level policy and selector decisions determine admission, enemy limits, speeds, firing, cargo, conversion, reconstruction, completion, and presentation ownership.

Actor classes execute shared behavior with configuration- and policy-selected variations.

Rendering consumes simulation state through the vector/presentation pipeline; recording and playback provide repeatable integrated execution.

Automated contracts and Neal’s manual play acceptance jointly establish production readiness.

# Design strengths to preserve

Behavioral authority is explicit. The project distinguishes arcade observation, ROM-backed mechanics, project translations, approximations, and development-only behavior.

The fixed-step deterministic simulation, recorded input, headless playback, and
visible playback provide strong regression leverage.

Actors are represented as meaningful gameplay types rather than one opaque universal actor engine.

Presentation has dedicated projection, calibration, palette, HUD, and vector-rendering components rather than being fused into level geometry.

Canonical tube-shape reuse and cycle palette separation are conceptually sound, even though construction-time invariants need strengthening.

The test suite covers production levels, core systems, presentation, progression, recordings, options, and targeted regressions.

Manual acceptance remains authoritative for perceptual fidelity, which prevents automated self-consistency from being mistaken for arcade fidelity.

# Primary design issue: policy concentration

LevelConfiguration is an immutable record, which is an appropriate foundation, but the file currently combines multiple architectural roles:

Data schema for geometry identity, player start, supply, Egg pacing, exit behavior, and composition.

Production catalog containing every accepted level definition.

ROM-to-host conversion helpers and constants.

Per-level firing and shot-capacity switches.

A growing set of UsesLevelNRomWavePolicy Boolean selectors and range-combination predicates.

Compatibility aliases and special reuse decisions.

Death/reconstruction policy inference.

Canonical shape reuse and level-specific metadata inheritance.

This design remains understandable because comments are strong, but it makes correctness depend on complete object initialization and correct combinations of flags. Level 32’s omitted RomFlipperLaneAngles is a direct example: geometry and behavior reuse looked correct, yet one required metadata field was omitted. Level 31’s selector-dispatch and speed-translation corrections similarly point toward construction and policy-selection fragility rather than defective generic actors.

> **Design smell: correctness depends on remembering a constellation of independent properties. Improvement goal: make invalid or incomplete level configurations difficult to construct.**

# Secondary issue: identity-driven orchestration

The many UsesLevelN… properties and compound range predicates cause shared orchestration to ask “which historical level is this?” rather than “which semantic capability or policy does this level require?” This is sometimes legitimate for frozen compatibility, but it means every additional level can expand central dispatch and create accidental overlap.

# Tertiary issue: duplicated level parameter surfaces

The per-level WaveSelection classes are valuable because they preserve provenance and prevent unverified extrapolation. The problem is not their existence. The problem is that consumers may need to know their concrete class names for values that share the same semantic role. A safe design should retain per-level evidence while exposing a stable semantic interface.

# Ranked recommendations

| ID | Recommendation | Benefit | Risk | Decision |

| --- | --- | --- | --- | --- |

| R1 | Create a read-only baseline manifest for Level 1–32 behavior, tests, recordings, presentation pairs, and repository identity. | Makes experiment comparison objective and recoverable. | Low | Adopt before any branch. |

| R2 | Split LevelConfiguration into core level data plus composed semantic policy records. | Reduces Boolean combinations and incomplete wiring. | Medium | Prototype on experiment branch. |

| R3 | Add construction-time validation for mandatory metadata and incompatible policy combinations. | Directly addresses Level 31–32 class of defects. | Low–Medium | Best first prototype. |

| R4 | Introduce an IWavePolicy/LevelWavePolicy semantic adapter over existing LevelNWaveSelection classes. | Reduces concrete-level dispatch while preserving provenance. | Medium | Prototype; do not delete selectors initially. |

| R5 | Create an explicit ProductionLevelCatalog separate from the configuration type. | Separates schema from 32-instance database and supports audit tooling. | Low–Medium | Prototype after R3. |

| R6 | Add capability-matrix tests across all accepted levels. | Finds missing policy/metadata combinations without replacing existing tests. | Low | Adopt incrementally. |

| R7 | Rewrite actor lifecycle around a generic universal actor model. | Potential theoretical uniformity. | Very high | Reject at this stage. |

| R8 | Replace all historical compatibility seams with numeric data. | Cleaner appearance only; high fidelity risk. | Very high | Reject. |

| R9 | Redesign rendering, input, audio, or playback while doing the level-policy work. | No demonstrated need; expands blast radius. | High | Defer. |

# Proposed target design

The recommended target is evolutionary, not a clean-room rewrite. Existing level selectors and actors remain authoritative while a semantic configuration boundary is introduced around them.

| Component | Responsibility | Initial migration rule |

| --- | --- | --- |

| LevelCoreData | Displayed/progression level, canonical shape, palette cycle, geometry definition, player start, supply, and spawn pacing. | Extract values without changing output. |

| WavePolicy | Eligibility, minima/maxima semantics, physical envelope, selector algorithm, pending supply, and terminal conversion. | Wrap existing LevelNWaveSelection behavior. |

| ActorTuning | Flipper/Tanker speed, firing cadence, shot capacity/speed, Pulsar/Fuseball/Spiker tuning. | Map existing accepted values exactly. |

| MovementPolicy | Below-rim Flipper strategy, pivot geometry, initial direction, lane-angle metadata, cargo route semantics. | Require validation for strategy-specific metadata. |

| LifecyclePolicy | Death reconstruction, cargo identity, completion obligations, terminal conversions. | Preserve current behavior; migrate last. |

| PresentationBinding | Canonical shape owner, model geometry, projection/calibration identity, palette cycle. | Keep shape and palette concerns independent. |

| ProductionLevelCatalog | Own the 32 accepted immutable definitions and retrieval by displayed/progression identity. | Move construction only after equivalence tests exist. |

| LevelPolicyValidator | Reject missing metadata, impossible combinations, accidental dual selectors, and unsupported level boundaries. | Safe first addition on experiment branch. |

## Example invariants the validator should enforce

Endpoint/shared-center movement strategies that require ROM lane angles cannot be constructed without lane-angle metadata.

Exactly one primary wave policy is assigned to each production level, unless a documented compatibility composition explicitly permits more.

Canonical shape reuse must bind the accepted geometry and presentation identity independently of cycle palette.

Ordinary Flipper selection, Tanker cargo route, and reconstruction policy remain separate semantic decisions.

Enemy projectile speed, shot capacity, and firing holdoff are explicit actor-tuning values rather than redispatched from displayed level at every consumer.

Level 32 remains terminal and Level 33 remains unsupported until separately authorized.

## Why this is safer than immediate table consolidation

The rejected generic routing experiment demonstrated that mechanically equivalent-looking data movement can alter integrated deterministic behavior. The proposed approach therefore begins with adapters and validation. It does not delete existing selectors, reorder simulation work, change random-number consumption, alter object creation timing, or replace lifecycle logic. Equivalence is proved before ownership moves.

# Test architecture assessment

The committed test catalog is a major strength. It includes production tests
through Level 32, gameplay recording/playback/headless tests, presentation
calibration and projection tests, actor-specific behavior, progression, input,
audio, diagnostics, and targeted regression contracts. The retired Level 1-16
campaign profile is historical and is not an active regression oracle.

## Improvement opportunity

Most tests are named by milestone, level, or historical defect. That is valuable evidence, but it can make it difficult to answer architectural questions such as “which accepted levels exercise cargo reconstruction plus Pulsars plus open-tube presentation?” Add a generated or maintained capability matrix that points to existing tests. Do not consolidate or rename the historical tests merely for tidiness.

| New test view | Purpose |

| --- | --- |

| Level policy completeness | Every production level has exactly one supported policy bundle and defined support boundary. |

| Movement-strategy contract matrix | Every strategy is exercised by canonical owner and repeated-shape levels where applicable. |

| Metadata dependency matrix | Required lane angles, topology, spike parameters, and presentation ownership are present. |

| Lifecycle capability matrix | Cargo, reconstruction, conversion, completion, and identity conservation coverage by level. |

| Deterministic integration matrix | Recordings/profiles mapped to the behaviors and levels they protect. |

# Recommended experiment sequence

This sequence refines the existing post-Level-32 plan with an emphasis on proving benefit early and stopping before risky migration if the design does not pay off.

| Gate | Work | Exit condition |

| --- | --- | --- |

| 0. Baseline | Record repository identity, accepted level boundary, full validation results, deterministic assets/oracles, canonical presentation pairs, and durable authority files. | Baseline is complete and reproducible; production master remains protected. |

| 1. Architecture inventory | Map every level selector, policy predicate, consumer call site, and required metadata dependency from current source. | No important policy consumer remains unclassified. |

| 2. Validator prototype | Add a branch-only validator over existing configurations without moving ownership. | All 32 accepted configurations pass; seeded negative fixtures catch Level 31/32-style omissions. |

| 3. Semantic adapter | Wrap a small representative set with policy records while delegating to current selectors. | No deterministic or effective-output difference. |

| 4. Representative restoration | Use Level 1, 7, 11/27, 16/32, a Pulsar/Fuseball level, and an open-tube level selected by actual coverage analysis. | Policy model represents diverse behavior without level-number leakage. |

| 5. Catalog separation | Move level instances out of the schema type after equivalence is established. | Construction becomes clearer without simulation-order or RNG changes. |

| 6. Full 1–32 proof | Migrate remaining levels, run focused contracts, campaign/profile gates, full suite, Release build, and manual representative play. | Accepted behavior restored; architecture demonstrably simpler. |

| 7. Decision | Compare old and candidate design using concrete maintenance tasks and preserved compatibility decisions. | Explicit merge, revise, partial-adoption, or abandon decision. |

## Representative-level selection criteria

Do not pick levels by visual variety alone. Choose the smallest set that spans: simple Flippers, Tanker cargo, Spikers/Spikes, Pulsars, Fuseballs, open and closed topology, repeated canonical shapes, shared-center angle metadata, alternate below-rim programs, reconstruction, completion, high-level speed/firing, and deterministic recording coverage.

## Stop conditions

The new model requires substantial displayed-level branching inside shared orchestration.

The adapter changes random-number consumption, actor creation order, update order, or recording telemetry.

Representative levels need opaque exceptions equivalent to the current flag combinations.

Restoring Levels 1–16 becomes an open-ended debugging project.

The candidate is merely different and not easier to validate, explain, or extend.

Production master must be changed to keep the experiment viable.

# Risk and compatibility map

| Area | Current risk | Change risk | Approach |

| --- | --- | --- | --- |

| Level construction | Medium–High | Low–Medium | Validator and catalog separation first. |

| Wave policy selection | High | Medium | Adapter over current selectors; preserve selector provenance. |

| Actor movement | Medium | High | Preserve actors and strategy behavior; change only binding after proof. |

| Cargo/reconstruction | High | Very high | Migrate late with identity/conservation contracts. |

| Simulation order/RNG | Low when untouched | Very high | Treat as frozen compatibility. |

| Presentation | Low–Medium | High | Keep outside gameplay-policy experiment except binding validation. |

| Recording/playback | Low | High | Use as oracle, not redesign scope. |

| Tests | Low | Medium | Add matrix views; do not weaken accepted contracts. |

# Decisions: keep, improve, defer, reject

## Keep

Deterministic fixed-step simulation and update ordering.

Gameplay actor types and shared actor fundamentals.

Input, audio, score, Super Zapper, recording/replay, and rendering subsystem boundaries.

Per-level evidence provenance and explicit accepted compatibility decisions.

Canonical 16-shape model with independent palette cycles.

Existing accepted-contract, recording, campaign, and manual validation authority.

## Improve

Separate configuration schema, production catalog, semantic policies, and conversion helpers.

Replace most UsesLevelN Boolean combinations with named semantic policy objects, while retaining explicit compatibility identities where justified.

Validate strategy-specific required metadata at construction/startup.

Expose per-level wave selectors through one semantic interface before considering any consolidation.

Add cross-level capability and metadata-dependency matrices.

Create concise architecture documentation that describes current runtime ownership without requiring historical report archaeology.

## Defer

Lifecycle redesign, universal actor abstraction, ECS conversion, dependency-injection framework adoption, renderer rewrite, and broad file/layout cleanup.

Any Level 33 implementation until the architecture decision is complete.

Any change whose benefit is only reduced line count or fewer files.

## Reject

Retrying the prior generic actor limits/speed/ammunition routing migration unchanged.

Automatic regeneration of deterministic oracles to make a candidate pass.

Representing all ROM behavior as numeric tables without semantic strategies.

Assuming all level-specific branches are accidental technical debt.

Merging a cleaner candidate without full automated and Neal manual acceptance.

# Final recommendation

Proceed with a bounded architecture experiment, but narrow its first objective to policy completeness and configuration safety rather than wholesale redesign.

The current architecture is successful but increasingly fragile at the seams where level identity selects policy. The project does not need a new engine. It needs a safer way to compose and validate the already accepted engine. The highest-value proof is whether a typed policy bundle and production catalog can reproduce representative accepted levels without changing deterministic output and without reintroducing displayed-level dispatch elsewhere.

> **Recommended first implementation milestone: on an experiment branch created from the clean accepted Level 32 commit, add a read-only LevelPolicyValidator and capability inventory over the current configurations. Do not move or rewrite production logic yet.**

## Decision gate after the first milestone

| If the result is… | Then… |

| --- | --- |

| Validator reveals real missing/ambiguous dependencies and protects them cleanly. | Proceed to semantic adapters for representative levels. |

| Validator requires many arbitrary per-level exceptions. | Revise the model or stop; the architecture may already reflect intrinsic complexity. |

| Adapters preserve all outputs and substantially simplify consumers. | Continue toward catalog separation. |

| Adapters move branches without reducing them, or change deterministic behavior. | Abandon or limit adoption to validation only. |

| No measurable maintenance or safety benefit appears. | Keep the accepted production architecture and resume Level 33 development from master. |

# Repository evidence reviewed

Repository: nrnoble/Tempest-CSharp. Assessment baseline: master commit 0d76e904faabd72630d50e52a42420903ca81020. The following pushed artifacts were used directly or as bounded context:

.github/copilot-instructions.md

TEMPEST-POST-LEVEL32-ARCHITECTURE-EXPERIMENT-PLAN.md

AI-Logs/Reports/2026-12-03-level32-final-closeout-report.md

src/Tempest.Game/TempestGame.cs (repository presence and orchestration role)

src/Tempest.Game/Levels/LevelConfiguration.cs

src/Tempest.Game/Levels/Level1–32 wave-selection and policy files (inventory)

src/Tempest.Game/Gameplay/* actor inventory

src/Tempest.Game/Systems/* system inventory

src/Tempest.Game/Rendering/* rendering inventory

tests/Tempest.Game.Tests/* committed test inventory

Git commit history through the Level 32 closeout and synchronization commits

## Limitations

This report is a design assessment, not proof that a proposed redesign works.

No local uncommitted files, protected recordings, private scratchpads, screenshots, videos, or runtime profiler traces were inspected.

The report does not authorize branch creation, code changes, commits, pushes, or Level 33 development.

Before implementation, a local read-only call-site inventory of TempestGame and all policy consumers should be produced and compared with this assessment.

## Recommended status

> **PROCEED TO A SEPARATELY AUTHORIZED, BOUNDED EXPERIMENT PREPARATION PHASE. Production master remains the accepted authority.**

## Repository placement and status

Recommended repository form: keep this assessment as a durable first-class architecture reference named TEMPEST-ARCHITECTURE-ASSESSMENT.md when placed in the repository. Keep the existing post-Level-32 experiment plan separately. Update this assessment only when the architecture decision materially changes; preserve historical AI reports as historical evidence.

## 2026-12-03 experiment outcome / final disposition

### Closeout status

**CLOSED ON EXPERIMENT BRANCH - AWAITING SEPARATE PRODUCTION-ADOPTION DECISION**

The post-Level-32 experiment has completed. It did not authorize or perform
production adoption, merge the experiment branch into `master`, implement
Level 33, or change gameplay behavior.

### Implemented recommendations

- **R3:** `LevelPolicyValidator` now provides construction-time invariant
  checks for source-backed policy, lane-angle, tuning, and terminal-boundary
  failures.
- **R6:** `LevelPolicyCapability` and
  `LevelPolicyValidator.InventoryProductionCapabilities()` provide a
  source-derived capability inventory and focused capability tests.
- The stale project-instruction checkpoint was corrected to Levels 1-32
  accepted, Level 32 terminal, and Level 33+ unsupported.
- `TEMPEST-LEVEL33-EXTENSION-SAFETY-GUIDE.md` records the bounded future-level
  implementation workflow.

The capability inventory is a validation/review view derived from current
`LevelConfiguration`, wave-selection constants, and presentation catalogs. It
is not an independent gameplay database and is not a runtime policy dispatcher.

### Rejected recommendations

- Universal `IWavePolicy` or semantic wave-policy facade.
- Broad semantic policy bundles combining heterogeneous responsibilities.
- Universal actor/lifecycle engine.
- Numeric replacement of accepted compatibility/provenance seams.
- The prior generic actor limits/speed/ammunition routing migration.
- Any abstraction that primarily relocates existing selector branching.

The semantic-adapter feasibility probe found that independent wave selection,
cargo, movement, reconstruction, baseline, tuning, presentation, and terminal
responsibilities remain heterogeneous. The existing per-level
`LevelNWaveSelection` classes and explicit compatibility flags remain more
auditable.

### Deferred recommendations

- Separate `ProductionLevelCatalog`.
- Broad `LevelCoreData` extraction.
- Universal `ActorTuning` bundle.
- Universal `LifecyclePolicy`.
- Major configuration ownership decomposition.
- Broad `TempestGame` extraction.
- Rendering, input, audio, or playback redesign.

These items are deferred because the completed evidence found insufficient
beneficial clarity or safety to justify implementation. They must not be
described as planned future work.

### Retained architecture

Retain deterministic fixed-step simulation and update ordering; meaningful
existing gameplay actor types; current rendering, input, audio, recording,
score, and Super Zapper boundaries; immutable `LevelConfiguration`;
explicit per-level `LevelNWaveSelection` classes; explicit compatibility and
provenance flags; `LevelProgression`; canonical tube-shape and independent
palette-cycle models; deterministic campaign/recording authority; and Neal's
manual gameplay/perceptual acceptance authority.

### R1-R9 disposition

- R1: baseline evidence is distributed across closeouts and immutable
  recordings; no separate baseline-manifest implementation is required.
- R2: rejected.
- R3: implemented.
- R4: rejected.
- R5: deferred.
- R6: implemented narrowly.
- R7: rejected.
- R8: rejected.
- R9: retained/deferred.

### Future Level 33+ workflow

Future level work must begin with independent identity, enemy composition,
ROM consumer, cargo, lifecycle, tuning, presentation, and compatibility
evidence. Use `LevelConfiguration`, explicit per-level `LevelNWaveSelection`,
`LevelProgression`, `LevelPolicyValidator`, existing actor/runtime lifecycle,
and the future-level safety guide. Level 33 remains unsupported until
separate authorization.

### Over-engineering safeguards

Future architecture work must avoid wrapper/facade interfaces that only
delegate existing selectors, duplicated metadata, parallel sources of truth,
excessively generic interfaces, dependency-injection or factory infrastructure
without a concrete need, uniformity-only base abstractions, runtime reflection
for gameplay dispatch, broad schemas for unknown future behavior, and universal
admission/terminal abstractions that merely move dispatch. Reflection remains
acceptable for the bounded source-derived review inventory currently
implemented.

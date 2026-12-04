# Tempest Post-Level-32 Architecture Experiment Plan

**FINAL STATUS: EXPERIMENT COMPLETED - ARCHITECTURE CLOSEOUT**

The authorized post-Level-32 architecture program completed on
`experiment/architecture-redesign`. The narrow `LevelPolicyValidator` and
source-derived capability inventory were retained; semantic adapter,
universal policy-bundle, catalog, universal lifecycle/actor, numeric
compatibility, and broad subsystem directions were rejected or deferred.
The experiment was not merged into `master`. Level 33 remains unimplemented
and unsupported. Separate explicit production-adoption authorization is
required before any candidate architecture change reaches production.

The sections below preserve the historical planning context and remain
provenance for the experiment, not a new implementation plan.

STATUS: FUTURE PLAN — NOT YET AUTHORIZED FOR EXECUTION
TRIGGER: Only after Level 32 is manually accepted, closed, committed, and pushed

This is a durable planning document, not current behavior authority. It
describes a possible future experiment; it does not authorize its execution,
create an experimental branch, redesign production architecture, modify
gameplay or tests, or alter the current Level 24 production boundary.

Execution requires separate, explicit user authorization. Future discoveries
from Levels 25–32 may change priorities, the representative-level set, phases,
stop criteria, or merge criteria. Updates require explicit authorization or a
dedicated planning-maintenance task; this plan must not silently evolve during
normal level implementation.

This plan is intentionally revisable. After Level 32, retain what remains
useful, change assumptions disproved by new evidence, and remove obsolete
planning assumptions. Do not rewrite historical evidence to make this plan
appear prescient. The Level 32 trigger makes the plan eligible for a dedicated
refresh and review; it does not authorize the experiment.

## 1. Purpose

The purpose of the future experiment is to determine whether Levels 1–32 provide
enough accepted behavior evidence to support a substantially cleaner internal
architecture that still reproduces the existing arcade-fidelity product.
Architectural quality is not itself an adoption criterion. The experiment earns
adoption only if accepted behavior remains intact and future Level 33+
development plausibly becomes safer or easier.

The experiment is proposed for the point at which Levels 1–32 have been
accepted and closed. It must not begin while Level 32 or any earlier future
production level remains unaccepted, or from an uncommitted production
candidate.

## 2. Current established state

As of 2026-11-30:

- **Accepted production:** Levels 1-25.
- **Manually accepted terminal level:** Level 25.
- **Unsupported:** Levels 26 and later.
- **Level 25 closeout:** implemented and manually accepted; `$53` is translated
  to `Level9SpikeSensitive`, and cargo remains the separate straight `$07`
  route.
- **Level 26–27 implementation:** unsupported; their movement and remaining
  behavior translations have not been authorized for closeout as production.
- **Generic actor routing experiment:** rejected.
- **Canonical repeated-presentation owner consolidation:** successful
  implementation candidate, but it remains uncommitted in the current
  worktree.
- **Repository baseline:** `master` tracks `origin/master`; the worktree has
  pre-existing tracked presentation changes and untracked AI/reference files.
  These exact pre-existing changes must not be absorbed or removed without
  explicit authorization.

The canonical presentation work is presentation-only and must not be described
as gameplay implementation or accepted production. Its current status comes
from the repository worktree and the dated closeout report.

## 3. Established current architecture facts

The shared gameplay architecture is configurable, but `TempestGame` contains
growing level-policy dispatch for:

- wave selection;
- species limits and physical-enemy slots;
- actor speeds;
- firing/ammunition and shot capacity;
- cargo capacity;
- pending Spiker supply;
- terminal Spiker conversion;
- reconstruction compatibility;
- campaign/direct-start support;
- presentation and repeated-shape support boundaries.

The actor classes themselves remain substantially generic/configured. Flipper,
Tanker, Spiker, Pulsar, Fuseball, Egg, and lifecycle code generally share
fundamental behavior while level configuration supplies eligibility, timing,
speed, cargo, firing, and movement policy. The concentration of risk is in
policy orchestration, selector choice, compatibility seams, and lifecycle
aggregation rather than an absence of shared actor behavior.

This current architecture is assessable as `ARCHITECTURE SCALES WITH
MANAGEABLE TECHNICAL DEBT`. It is workable through short-term campaign
development, but continued unbounded level-number dispatch could become
increasingly fragile toward 99 levels.

## 4. Lessons from architectural experiments

### Rejected low-risk generic data-routing experiment

The attempted generic actor limits/speed/ammunition routing consolidation
appeared mechanically safe and passed extensive focused testing. It was
rejected because integrated deterministic accepted behavior changed:

- the Levels 1–16 campaign lost the accepted Level 3 ExitZoom checkpoint;
- the Level 17-origin recording produced changed final score/lives telemetry.

The full configuration suite and focused actor tests did not reveal the
integrated incompatibility until the accepted recording/profile gates ran.
This is evidence that mechanical correctness and passing focused tests do not
establish behavioral invariance.

The rejected routing work must not be used as future authority or silently
replayed. Its named report is historical/rejected evidence only.

### Accepted canonical-presentation consolidation

The canonical repeated-presentation owner lookup was intentionally limited to
presentation routing. It preserved:

- first-cycle canonical model geometry;
- calibration and projection dispatch;
- exact production endpoints for currently supported repeated pairs;
- the accepted campaign and Level 24 terminal boundary.

The consolidation showed that a narrow seam can be improved safely when it
does not change gameplay, actor behavior, metadata values, calibration, or
fixed presentation output. It is not evidence that broad actor/lifecycle
consolidation is safe.

## 5. Why production architecture remains stable through Level 32

From the current accepted production state through Level 32, gameplay stability
must take priority over architectural cleanliness.

Unless a future level genuinely requires a narrow reusable extension:

- do not broadly refactor `TempestGame`;
- do not generalize frozen compatibility seams merely for cleaner naming;
- do not redesign actor lifecycles;
- do not retry the rejected generic actor limits/speed/ammunition
  consolidation;
- prefer stable, bounded implementation using the accepted architecture.

This stability rule is based on the lost Level 3 ExitZoom and changed Level
17 telemetry from the rejected routing experiment. It prevents incremental
architectural cleanup from reopening hidden coupling while a campaign milestone
is still being developed.

## 6. Why Level 32 is the proposed experiment boundary

By accepted Level 32:

- Levels 1–32 contain two complete 16-level tube-shape cycles;
- all 16 canonical tube presentations can have repeated in supported
  production;
- the project has broader examples of composition, speeds, firing, movement
  programs, Spiker parameters, Pulsar parameters, Fuseball configuration,
  Tanker cargo, reconstruction, and completion;
- enough accepted evidence may exist to distinguish fundamental architecture
  from historical implementation debt;
- Level 33 is expected to introduce significant game changes and should not
  automatically be entered under assumptions derived only from Levels 1–32.

Level 32 is a natural point for an experimental review, not a presumption that
a redesign is required or that Level 33 behavior is known.

## 7. Core experimental principle

The experiment separates:

```text
production master:
  stability and accepted behavior are protected

experimental architecture branch:
  internal breakage is temporarily permitted
```

The proposed question is:

> Can a substantially cleaner internal architecture reproduce the already
> accepted Levels 1–32 well enough to justify replacing the current production
> architecture before development continues into Level 33+?

Failure is an acceptable outcome. An experiment that proves the redesign is
unsafe or unnecessary does not require a merge.

Once the experiment begins, normal Level 33 production development is paused
until the experiment reaches its merge-or-abandon decision. The intended
sequence is:

```text
Accepted master at Level 32
        ↓
architecture experiment
        ↓
MERGE or ABANDON decision
        ↓
only then Level 33 production development begins
```

This sequencing does not authorize the experiment. Separately authorized
critical fixes to already accepted production may still be necessary; normal
feature work and Level 33 development must not proceed concurrently.

## 8. Production master protection

Before the future experiment begins, all of the following must be true:

1. Level 32 is manually accepted.
2. Levels 1–32 durable documentation is current.
3. All closeout validation passes.
4. Level 32 closeout is committed and pushed.
5. GitHub independently verifies the accepted Level 32 checkpoint.
6. Production `master` remains available and protected as the recovery
   baseline.

The experiment must not begin from an uncommitted candidate or an unverified
remote state. The future redesign must not alter, replace, or destabilize the
accepted production branch.

While the experiment is active:

- experimental code must not modify production `master`;
- accepted production remains available as recovery authority;
- normal Level 33 development and ordinary architecture cleanup on `master`
  are paused;
- only separately authorized critical fixes to accepted Levels 1–32 may be
  applied to `master`.

If such a production fix is made, record it explicitly, determine whether the
experimental branch needs the equivalent behavioral correction, and reconcile
deliberately at the next experiment phase boundary. Do not merge the branches
casually.

## 9. Experimental branch concept

A possible future branch name is:

```text
experiment/config-driven-engine
```

The name may change when the experiment is authorized. The branch must be
created from the clean accepted Level 32 production commit. It may diverge
substantially from production internally.

Do not create this branch now.

## 10. Temporary breakage permitted only on the experimental branch

Unlike normal production development, the explicitly authorized experimental
branch may temporarily permit:

- compilation breakage during bounded intermediate edits;
- automated test breakage;
- deterministic-recording differences;
- temporary unplayability of Levels 1–32;
- replacement of the current policy-dispatch implementation;
- redesign of configuration layout;
- replacement of compatibility seams;
- temporary identity or configuration plumbing changes.

This permission is branch-scoped. It does not relax requirements for production
`master`. It also does not permit final success with an incomplete behavioral
candidate.

Maintain a lightweight, durable experiment evidence/decision ledger throughout
the phases, using existing AI-Log and project-documentation practices where
appropriate. Record major proposed decisions and later-rejected decisions,
retained compatibility seams, changed assumptions, known behavioral
divergences, deterministic differences and dispositions, and phase-level
stop/go decisions. Do not log every implementation detail or create
unnecessary process.

## 11. Final behavioral requirements

Architectural freedom does not change arcade-fidelity authority or final
acceptance. The redesign candidate must eventually attempt to reproduce:

- accepted Levels 1–32 gameplay;
- enemy eligibility and composition;
- canonical tube presentation;
- wave composition;
- speeds and timing;
- firing;
- Tanker cargo;
- Spiker and Spike behavior;
- Pulsars;
- Fuseballs;
- collision;
- scoring and lives;
- death and reconstruction;
- Super Zapper behavior;
- progression and completion;
- deterministic behavior where required;
- Neal's manual arcade-fidelity acceptance.

Temporary divergence is permitted. Final success may not be declared while
these behaviors remain broken.

## 12. Architecture hypothesis to test

The future work may test this hypothesis:

> Much current level-policy branching represents historical incremental-
> development debt rather than intrinsic game complexity, and a design built
> with knowledge of accepted Levels 1–32 may express more behavior through
> reusable semantic strategies and configuration.

Candidate concepts to evaluate later may include:

- generic wave-policy objects;
- explicit per-level configuration records;
- generic actor-limit records;
- actor tuning/speed/firing records;
- semantic Flipper movement strategies;
- semantic lifecycle policies;
- canonical Tanker cargo types;
- generic presentation ownership;
- reduced displayed-level dispatch in `TempestGame`.

These are design candidates, not requirements or decisions. The future design
phase may reject or refine every candidate.

## 13. Decisions that must not be assumed

The redesign must not assume:

- all level-specific branches are bad;
- all compatibility seams can be removed;
- all ROM behavior can be represented by numeric data alone;
- every accepted project translation should become a generic rule;
- a cleaner architecture is automatically arcade-faithful;
- deterministic equality will survive redesign automatically;
- Level 33+ requirements are known.

Some compatibility seams may encode legitimate accepted translations and may
require semantic equivalents in the new design. Frozen behavior remains
authoritative until a future, separately authorized task identifies and
accepts a change.

## 14. Proposed experiment phases

### Phase 0 — authorization and baseline

- after Level 32 final closeout, complete a dedicated plan-refresh milestone
  before creating an experimental branch or authorizing execution;
- reconcile this plan with Levels 25–32 findings, the current-state section,
  architecture inventory, new technical debt, cargo/movement/lifecycle
  evidence, deterministic assets, representative-level considerations, and
  budget/stop conditions; decide whether the experiment still makes sense;
- retain, revise, or remove plan elements according to new evidence without
  rewriting historical evidence;
- obtain explicit Neal authorization after the refresh; Level 32 completion
  alone is not authorization;
- verify the accepted Level 32 Git/GitHub baseline;
- create a durable baseline manifest/package before creating the
  experimental branch; its exact format may be selected at execution time;
- create the experimental branch from the clean accepted Level 32 production
  commit only after the baseline package is complete;
- prepare the accepted compatibility-decision inventory with Phase 0/Phase 1
  design work;
- do not redesign yet.

The Level 32 trigger remains unchanged: Level 32 must be manually accepted,
closed, committed, and pushed. The required plan refresh happens after that
closeout and before the branch is created. The trigger makes the plan eligible
for review, not automatically approved for execution.

The baseline package must capture at least:

- **Repository identity:** branch, production commit SHA, upstream commit,
  clean tracked-worktree state, and Level 32 closeout commit/message.
- **Campaign support:** accepted Levels 1–32, Level 32 terminal, and Level
  33+ unsupported.
- **Validation baseline:** full-suite result/count, focused accepted-contract
  suites, Release-build result, and `git diff --check`.
- **Deterministic assets/oracles:** for every accepted deterministic recording
  or profile used by the project, its path, file hash where appropriate,
  expected frame count, expected final telemetry, checkpoint/profile identity,
  and profile hash where appropriate. Do not create new deterministic assets
  solely for this manifest unless explicitly justified at experiment time.
- **Presentation baseline:** all 16 canonical shapes, accepted production
  repeated-shape equivalence pairs, and relevant presentation-calibration
  authority.
- **Durable authority state:** project instructions, development notes,
  behavior specification, Level 32 closeout report, and other designated
  accepted architecture/evidence documents.

This package is an experiment reference point, not a replacement for Git
history or manual acceptance.

### Phase 1 — architecture design

This phase is read-only/design-first:

- current architecture map;
- proposed architecture;
- migration strategy;
- compatibility model;
- configuration model;
- strategy/lifecycle model;
- accepted compatibility-decision inventory;
- test restoration plan;
- risk assessment.

Neal and M365 Copilot must review the proposal before implementation. If the
proposal does not convincingly address dispatch debt, stop before coding.

The compatibility-decision inventory must cover risk-sensitive accepted
decisions involving actor fundamentals, Flipper movement strategies, Tanker
cargo, Spiker lifecycle, Pulsar behavior, Fuseball behavior, firing,
death/reconstruction, completion, Super Zapper, deterministic behavior,
canonical presentation, and manually calibrated project translations. For
each decision, record:

- accepted observable behavior;
- applicable evidence classification: `ROM-BACKED`,
  `ARCADE-OBSERVED`, `PROJECT TRANSLATION`, `PROJECT DECISION`,
  `REFERENCE-DERIVED`, `APPROXIMATION`, or `UNKNOWN / unresolved`;
- whether the experiment must reproduce it;
- whether it may be reevaluated;
- what authority would be required to change it.

Do not create the full inventory now. Prepare it after Level 32 when the
experiment is authorized. It must distinguish accepted project translations
from literal ROM behavior so the redesign cannot silently replace an accepted
translation.

### Phase 2 — structural prototype

Implement the architectural skeleton with the explicitly branch-scoped
breakage permission. Focus on whether the design can represent accepted
behavior cleanly. Do not attempt all 32 levels immediately.

### Phase 3 — representative-level restoration

Choose a small, diverse subset from accepted Levels 1–32. Candidate categories
may span:

- early/simple behavior;
- mixed enemy composition;
- Spikers and Spikes;
- Pulsars;
- Fuseballs;
- open and closed tubes;
- second-cycle repeated shapes;
- Tanker cargo;
- later speed/difficulty configuration.

The exact representative set must be chosen at experiment time, not now. If
the architecture cannot cleanly reproduce that subset, reconsider or stop the
experiment.

Choose the smallest set that provides strong architectural coverage. Maximize
diversity across enemy composition, Flipper movement strategies, Tanker cargo
types, Spiker conditions, Pulsar behavior, Fuseball behavior, open/closed tube
topology, canonical presentation paths, first- versus second-cycle behavior,
speed/difficulty configurations, and reconstruction/completion stress. Do not
select every fourth level or choose levels solely because they are visually
interesting. Document the representative-set rationale before Phase 3 begins.

### Phase 4 — restore Levels 1–16

Reproduce the complete first-cycle campaign using the new architecture. Use:

- focused behavior contracts;
- canonical presentation tests;
- Levels 1–16 campaign recording/profile;
- accepted automated suites;
- manual representative testing.

If restoration requires recreating the same level-specific hack structure,
reassess whether the redesign hypothesis has failed.

### Phase 5 — restore Levels 17–32

This is the key proof of whether the second cycle becomes configuration-driven
once first-cycle mechanisms and canonical shapes are represented cleanly.
Measure whether Levels 17–32 require:

- mostly configuration;
- reusable strategy selection;
- renewed per-level behavioral branching.

Extensive displayed-level-specific orchestration would weaken the case for the
redesign.

### Phase 6 — deterministic reconciliation

Compare:

- accepted recordings;
- campaign checkpoints;
- score/lives progression;
- state transitions;
- deterministic playback.

Classify differences as:

- real behavioral regression;
- implementation divergence with no accepted behavioral effect;
- stale oracle tied to obsolete implementation;
- unresolved.

Do not regenerate accepted recordings or profiles automatically. An oracle
update requires explicit review.

### Phase 7 — manual arcade-fidelity validation

Neal manually evaluates representative and risk-sensitive levels. Automated
tests do not replace this acceptance.

### Phase 8 — merge or abandon decision

Before deciding, produce a documented comparison of the accepted Level 32
production architecture and the experimental architecture. Compare at least:

- level-number dependencies in shared gameplay orchestration;
- policy-dispatch groups;
- wave-selection representation;
- actor-limit representation;
- speed/tuning representation;
- firing representation;
- Tanker cargo representation;
- movement-strategy representation;
- lifecycle-strategy representation;
- compatibility seams;
- canonical-presentation ownership;
- level-configuration structure;
- the process for adding a new level.

Do not rely solely on raw line counts. The comparison must explain what became
materially simpler, safer, or easier to understand; what complexity remains
because it reflects actual game behavior; which compatibility seams were
intentionally retained; and what new complexity the redesign introduced. A
redesign that is merely different rather than materially better must not pass
the architectural-benefit gate.

Only after technical and manual validation decide:

```text
MERGE REDESIGN
```

or:

```text
ABANDON REDESIGN AND CONTINUE MASTER
```

The experiment earns adoption; adoption is not presumed.

At the end of every phase, explicitly record one exit decision:

```text
PROCEED
REVISE PHASE
ABANDON EXPERIMENT
```

Record the reason; a technically complete phase does not automatically justify
continuing. This gate applies to every phase, including Phase 8. For Phase 8,
`PROCEED` means proceed to the separate explicit merge-authorization gate; it
never authorizes or performs a merge by itself.

## 15. Success criteria

The future redesign should be considered successful only if it demonstrates
meaningful practical improvement. Potential indicators include:

- substantially fewer displayed-level policy branches in shared gameplay
  orchestration;
- levels represented primarily through configuration and reusable semantic
  strategies;
- accepted compatibility behavior represented intentionally rather than
  unexplained level-number exceptions;
- Levels 17–32 materially simpler to add or reconstruct;
- architecture understandable from names/types rather than historical reports;
- accepted gameplay restored;
- canonical presentation restored;
- deterministic regressions reconciled;
- manual arcade fidelity maintained;
- future Level 33+ implementation plausibly safer or easier.

Arbitrary code-size metrics must not dominate behavioral and architectural
assessment.

## 16. Stop and failure criteria

The future experiment should stop if any of the following occurs:

- the proposed design does not materially reduce dispatch complexity;
- representative levels require extensive one-off exceptions;
- restoring Levels 1–16 becomes an open-ended debugging effort;
- Levels 17–32 recreate the same level-specific structure;
- deterministic/playback regressions become too numerous to classify;
- arcade-fidelity regression is substantial;
- the architecture becomes harder to understand despite being different;
- the experiment consumes disproportionate time without converging;
- production `master` would need to be altered or compromised to keep the
  experiment alive.

Abandoning the experiment is a valid successful decision. It must not continue
because of sunk cost.

A failed or abandoned experiment must not leak partial architectural changes
back into production merely because an isolated subsystem appears cleaner.
Production `master` remains authoritative; experimental architectural changes
remain experimental. Do not automatically cherry-pick configuration models,
lifecycle rewrites, selector changes, or orchestration changes into `master`.

Any partial adoption must be a separate, explicitly authorized production
migration with a scoped objective, frozen-level compatibility,
characterization, deterministic recording/profile gates, full validation, and
manual acceptance wherever behavioral risk exists. It must not replay the
broad generic actor limits/speed/ammunition routing migration without meeting
those requirements.

## 17. Experiment budget

Before execution, Neal and M365 Copilot should establish bounded phase-level
budgets and stop conditions. This plan does not invent exact hour, token, or
day budgets now. The future work must use milestones and evidence-based stop
decisions rather than unlimited effort.

## 18. Merge gate

A cleaner architecture is not sufficient. Before any merge to production is
considered, require:

- accepted Levels 1–32 behavioral coverage restored;
- canonical presentation verified;
- major deterministic regressions reconciled;
- full automated validation;
- clean Release build;
- manual arcade-fidelity validation;
- documented architecture rationale;
- evidence that future level implementation is safer or simpler;
- explicit Neal authorization to merge.

A successful compile or a cleaner source layout must never trigger a merge
without behavioral and manual validation.

## 19. Relationship to Level 33

Once the experiment begins, normal Level 33 production development remains
paused until the merge-or-abandon decision. The redesign is intended to happen
before normal Level 33 development begins, after Level 32 closes. This is a
sequencing rule, not authorization to start the experiment.

The redesign must not implement Level 33 as part of the proof of Levels 1–32
compatibility.

After the experimental decision:

### If redesign is accepted

Level 33 development begins from the accepted redesigned architecture.

### If redesign is rejected

Return to the untouched accepted production architecture and begin Level 33
there.

No Level 33 implementation is necessary to evaluate reproduction of Levels
1–32.

## 20. Relationship to Levels 25–32

Until Level 32 is accepted:

- continue production development conservatively;
- keep stability ahead of architectural cleanliness;
- do not retry the rejected generic actor limits/speed/ammunition refactor;
- use narrow reusable extensions only when a supported level requires them;
- retain accepted deterministic recordings as hard regression gates;
- preserve the current architecture even where it contains known technical
  debt.

This plan must not distract current campaign development.

## 21. Documentation references

The plan relies on these project artifacts, but does not copy their full
historical text:

- [Tempest project instructions](.github/copilot-instructions.md);
- [development notes](TEMPEST-DEVELOPMENT-NOTES.md);
- [behavior specification](TEMPEST-BEHAVIOR-SPEC.md);
- [shared-gameplay architecture inventory](AI-Logs/Reports/2026-11-30-shared-gameplay-level-branch-architecture-inventory-report.md);
- [generic actor limits/speed/ammunition routing report](AI-Logs/Reports/2026-11-30-generic-actor-limits-speed-ammunition-routing-report.md);
- [canonical repeated-presentation owner consolidation report](AI-Logs/Reports/2026-11-30-canonical-repeated-presentation-owner-lookup-consolidation-report.md);
- [Levels 25–27 ROM/configuration batch assessment](AI-Logs/Reports/2026-11-30-levels25-27-rom-configuration-batch-assessment-report.md);
- [accepted Level 24 closeout](AI-Logs/Reports/2026-11-30-level24-final-closeout-report.md).

These references matter because they separate:

- established current behavior;
- rejected or accepted experiment evidence;
- unresolved future-level evidence;
- project decisions and manual acceptance;
- current Git/worktree authority.

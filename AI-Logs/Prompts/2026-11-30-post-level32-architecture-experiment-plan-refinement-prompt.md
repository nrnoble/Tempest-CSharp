# Refine Post-Level-32 Architecture Experiment Plan

## Scope

Perform a documentation-only refinement of
`TEMPEST-POST-LEVEL32-ARCHITECTURE-EXPERIMENT-PLAN.md`. Keep its status as
`FUTURE PLAN — NOT YET AUTHORIZED FOR EXECUTION` and leave the Level 32 trigger
unchanged. Do not redesign production architecture, create an experimental
branch, modify production code or tests, modify recordings/profiles, implement
Levels 25+, or stage, commit, or push.

Preserve the plan's branch isolation, temporary breakage permission,
design-first approach, representative-level phase, Levels 1–16 restoration,
Levels 17–32 proof, deterministic reconciliation, manual validation, strict
merge gate, valid abandonment outcome, Level 33 separation, and
stability-first Levels 25–32 development. Keep the plan revisable and do not
change the current production path: accepted Levels 1–24, Levels 25+ not yet
supported, stability-first development toward Level 32.

## Required refinements

1. Pause normal Level 33 production development from experiment start through
   the merge-or-abandon decision. Separately authorized critical production
   fixes remain possible.
2. Do not automatically cherry-pick partial architecture from a failed or
   abandoned experiment. Any partial adoption requires a separate authorized
   production migration with scoped objective, frozen-level compatibility,
   characterization, deterministic gates, full validation, and risk-appropriate
   manual acceptance.
3. Before the experiment branch is created, require a formal Level 32 baseline
   package covering repository identity; Levels 1–32 support and Level 32
   terminal status; validation results; accepted deterministic recording/profile
   oracles; all canonical shapes and repeated-presentation pairs; and durable
   authority documents. The format is selected later; do not make new
   deterministic assets solely for the manifest.
4. Require a before/after architecture comparison before a merge decision,
   covering shared orchestration dependencies, dispatch, wave selection,
   actor limits, tuning/speeds, firing, Tanker cargo, movement/lifecycle
   strategies, compatibility seams, canonical presentation, configuration,
   and adding a level. Explain material improvement, remaining behavior-driven
   complexity, retained seams, and new complexity; do not rely on line counts.
5. Require a future accepted compatibility-decision inventory across
   risk-sensitive gameplay and presentation behaviors. Classify evidence,
   record accepted observable behavior, whether it must be reproduced or may
   be reevaluated, and what authority is required for change. Do not create the
   full inventory in this planning task.
6. Define production-master policy during the experiment. Experimental code
   must not modify master; ordinary architecture cleanup and Level 33 work pause;
   only separately authorized critical Levels 1–32 fixes may be applied, with
   explicit recording and deliberate next-phase reconciliation.
7. Require a lightweight durable experiment evidence/decision ledger for major
   decisions, rejected decisions, retained seams, changed assumptions,
   divergences, deterministic-difference dispositions, and phase decisions.
8. Guide future representative-set choice by behavioral and architecture
   diversity, using the smallest strong set, with rationale recorded before
   that phase; do not hard-code levels now.
9. Require a recorded `PROCEED`, `REVISE PHASE`, or `ABANDON EXPERIMENT`
   decision and rationale at every phase exit; completion does not
   automatically advance the experiment.
10. After Level 32 closeout and before branch creation, require a dedicated
    plan-refresh milestone. Reconcile new Levels 25–32 evidence, architecture,
    technical debt, cargo/movement/lifecycle findings, deterministic assets,
    representative-set considerations, budget, and stop conditions. Level 32
    makes review eligible but does not authorize execution; explicit Neal
    authorization remains required after refresh.

## Required records and validation

Create this paired prompt and a report under `AI-Logs/Prompts/` and
`AI-Logs/Reports/` using the date-prefixed slug
`post-level32-architecture-experiment-plan-refinement`. The report must list
sections updated, all refinements, validation and results, unresolved issues,
and confirmation that execution remains unauthorized.

Run `git diff --check`; review the entire updated plan; check for internal
contradictions; verify the Level 32 trigger and future explicit authorization;
verify Level 33 remains outside experiment scope; and verify no production or
test files changed. Do not run gameplay tests or builds. Stop without staging,
committing, or pushing.

TEMPEST-END-POST-LEVEL32-ARCHITECTURE-EXPERIMENT-PLAN-REFINEMENT-COMPLETE

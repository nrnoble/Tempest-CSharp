# Post-Level-32 Architecture Experiment Plan Prompt

Date: 2026-11-30

Create a durable project planning document for a future experimental architecture
redesign that may be considered only after Level 32 is manually accepted,
closed, committed, and pushed.

## Scope

- documentation-only task;
- create
  `TEMPEST-POST-LEVEL32-ARCHITECTURE-EXPERIMENT-PLAN.md` at the repository root;
- save this prompt and a paired report under `AI-Logs/`;
- do not redesign production architecture;
- do not modify gameplay or tests;
- do not create an experimental branch;
- do not alter the Level 24 production boundary;
- do not implement Levels 25–32;
- do not stage, commit, or push.

## Required evidence

Read and use:

- `.github/copilot-instructions.md`;
- `TEMPEST-DEVELOPMENT-NOTES.md`;
- `TEMPEST-BEHAVIOR-SPEC.md`;
- `AI-Logs/Reports/2026-11-30-shared-gameplay-level-branch-architecture-inventory-report.md`;
- `AI-Logs/Reports/2026-11-30-generic-actor-limits-speed-ammunition-routing-report.md`;
- `AI-Logs/Reports/2026-11-30-canonical-repeated-presentation-owner-lookup-consolidation-report.md`.

Additional current evidence used: the Level 24 closeout and the Levels 25–27
batch assessment.

## Plan requirements

The plan must distinguish established current facts, lessons from accepted or
failed experiments, proposed future experiments, and decisions not yet made.

It must require production master protection, a clean accepted Level 32
baseline, branch-scoped temporary breakage, strict final behavior preservation,
representative-level restoration, separate Levels 1–16 and 17–32 phases,
deterministic reconciliation, manual acceptance, stop criteria, merge gates,
the Level 33 relationship, and stability-first Levels 25–32 development.

The document must clearly state that execution is not authorized now and that
future execution requires separate explicit authorization.

## Current-state constraints

- Accepted production: Levels 1–24.
- Terminal supported level: Level 24.
- Levels 25+ unsupported.
- The pre-existing worktree changes and untracked files must remain untouched.
- The canonical repeated-presentation consolidation is a successful
  uncommitted candidate.
- The generic actor limits/speed/ammunition routing candidate is rejected.

## Validation

- `git diff --check`;
- review the complete planning document;
- verify referenced paths and names;
- verify current production state;
- verify no document instruction can cause automatic redesign execution;
- confirm no production, test, gameplay, staging, commit, push, or branch action
  occurred.

Do not run gameplay tests or builds for this documentation-only task.

TEMPEST-END-POST-LEVEL32-ARCHITECTURE-EXPERIMENT-PLAN-COMPLETE

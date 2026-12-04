# Tempest Semantic-Adapter Feasibility Experiment Prompt

Date: 2026-12-03

Scope:
- Perform a bounded, read-only source-level feasibility analysis of a semantic wave-policy adapter on the existing `experiment/architecture-redesign` branch.
- Determine whether the proposed abstraction reduces concrete level-number policy dispatch and improves reasoning while preserving existing per-level selectors and deterministic behavior.
- Implement only a minimal branch-only prototype if the feasibility gate clearly passes.
- Preserve the successful `LevelPolicyValidator` experiment and all frozen compatibility surfaces.

Constraints:
- Do not begin implementation until the source-level feasibility gate is answered.
- Remain on `experiment/architecture-redesign`; do not merge to master.
- Do not commit or push.
- Do not launch the interactive game.
- Do not inspect repository screenshots, videos, frames, visual assets, protected scratchpads, or other excluded visual material.
- Do not modify historical reports or the architecture assessment unless the task separately authorizes a substantive closeout change.
- Preserve the existing user worktree and unrelated untracked files.

Starting authority:
- Read project instructions and the required behavior, development, architecture, experiment-plan, validator-report, and Level 32 closeout documents.
- Inspect the current implementations of `LevelConfiguration`, `LevelPolicyValidator`, `TempestGame`, per-level wave selectors, existing policy predicates, and policy-selection tests.

Feasibility gate:
- A: can consumers ask for behavior/capability without redispatching by displayed level?
- B: can existing per-level selector identity and provenance remain explicit?
- C: can compatibility combinations such as Level 27/28, Level 31, and Level 32 remain explicit?
- D: does consumer complexity decrease compared with existing dispatch sites?
- E: can RNG, update order, construction order, identities, supply, recording, and deterministic behavior remain untouched?

If any gate answer is NO or materially uncertain, stop before implementation and recommend STOP AT VALIDATOR or ABANDON.

Representative source set:
- A simple early policy case.
- Level 7 or another level where ROM-wave policy becomes important.
- Level 11/27 repeated-shape or compatibility behavior.
- Level 28 pairing.
- Level 31.
- Level 32.

Validation, if implementation occurs:
1. focused adapter tests;
2. `LevelPolicyValidatorTests`;
3. relevant wave-policy/configuration tests;
4. relevant Level 28, 31, and 32 representative contracts;
5. accepted deterministic campaign/profile regression;
6. full solution suite if earlier gates pass;
7. fresh Release build;
8. `git diff --check`;
9. final Git state/staging review.

Required report:
- starting Git state and synchronization findings;
- source-level consumer inventory;
- required semantic information;
- compatibility/provenance findings;
- representative-level rationale;
- feasibility-gate answers A-E;
- implementation authorization and prototype details if implemented;
- exact files changed;
- dispatch/complexity comparison;
- tests and validation;
- deterministic-equivalence result;
- unresolved issues;
- final Git state;
- recommended final decision.

Required final recommendation:
Choose exactly one of PROCEED, REVISE, STOP AT VALIDATOR, or ABANDON ARCHITECTURE EXPERIMENT.

Completion token:
TEMPEST-END-SEMANTIC-ADAPTER-FEASIBILITY-20261203

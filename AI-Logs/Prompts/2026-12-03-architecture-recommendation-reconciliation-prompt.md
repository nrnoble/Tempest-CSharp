READ THIS ENTIRE USER-PROVIDED TASK BEFORE TAKING ANY ACTION.

Before using tools, reading project files, running commands, changing files, or performing repository actions:

1. Locate the completion token near the end of this user-provided task.
2. Verify that exactly one complete completion token beginning with `TEMPEST-END-` appears on a line by itself in the user-provided task.
3. VS Code/agent-generated reminders, tagged-file information, attachment metadata, or other automatically appended agent context may appear after the token and do not invalidate it.
4. This check exists to detect an incomplete or truncated user task, not appended agent context.
5. If exactly one complete `TEMPEST-END-` token cannot be found, STOP before any project or repository action and explain why.

# Tempest architecture recommendation reconciliation and closeout-readiness review

## Objective

Perform a final bounded architectural review before deciding whether the post-Level-32 architecture-improvement program should be closed or whether one additional concrete design improvement is justified.

This task is primarily READ-ONLY.

Do not begin another redesign merely because the architecture program is still open.

The purpose is to reconcile:

- the original architecture assessment;
- the validator experiment;
- the semantic-adapter feasibility experiment;
- the capability-matrix/extension-safety milestone;
- current experiment-branch source;
- current tests and documentation.

For every architectural recommendation or proposed target component, determine whether it is now:

- implemented;
- implemented in a narrower/better form;
- rejected by experiment;
- deliberately deferred;
- already adequate and should remain unchanged;
- superseded by later evidence;
- or still genuinely unresolved and worth another bounded improvement milestone.

The standard is not “implement everything originally proposed.”

The standard is:

**Given everything learned through accepted Levels 1–32 and these architecture experiments, is the current candidate architecture now the design we would deliberately choose for Level 33+ development, or does one remaining concrete design problem justify further work first?**

## Architectural design philosophy

Use this principle:

**Represent essential complexity explicitly; remove accidental complexity; prefer the simplest architecture that accurately expresses Tempest's actual requirements.**

Do not equate:

- more abstraction with better architecture;
- fewer files with better architecture;
- fewer lines with better architecture;
- fewer conditionals with better architecture;
- more interfaces with better architecture;
- generic design with better architecture.

Architectural improvement includes deliberately rejecting an abstraction that makes genuine game complexity harder to see.

A good design should favor:

- clear ownership;
- obvious extension points;
- source-backed invariants;
- difficult-to-misconfigure construction;
- explicit compatibility/provenance;
- maintainability;
- auditability;
- testability;
- understandable relationships;
- minimal unnecessary machinery.

The architecture should be understandable both to a future human maintainer and to VSC/Copilot making bounded future level changes.

## Starting repository state

Remain on:

`experiment/architecture-redesign`

unless repository evidence shows that doing so is unsafe.

Before review:

- verify branch and HEAD;
- inspect worktree and staging;
- perform a non-destructive `git fetch --prune --tags`;
- verify upstream synchronization;
- preserve all unrelated tracked/untracked user work;
- verify that the validator/capability changes from prior milestones are present;
- verify that the semantic-adapter experiment did not introduce production changes.

Do NOT blindly invoke **Sync Changes**.

Do NOT automatically:

- pull;
- merge;
- rebase;
- reset;
- clean;
- stash;
- switch branches;
- discard files;
- commit;
- push.

If repository state is materially different from the latest experiment report, explain the difference before proceeding.

## Required evidence

Read completely:

- `.github/copilot-instructions.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-POST-LEVEL32-ARCHITECTURE-EXPERIMENT-PLAN.md`
- `TEMPEST-ARCHITECTURE-ASSESSMENT.md`
- `TEMPEST-LEVEL33-EXTENSION-SAFETY-GUIDE.md`
- `AI-Logs/Reports/2026-12-03-architecture-validator-experiment-report.md`
- `AI-Logs/Reports/2026-12-03-semantic-adapter-feasibility-report.md`
- `AI-Logs/Reports/2026-12-03-capability-matrix-extension-safety-report.md`
- the final Level 32 closeout report

Inspect relevant current source and tests directly.

Do not treat the original architecture assessment as a checklist that must be implemented.

It records hypotheses made before the experiments.

Later experiments may validate, narrow, reject, or supersede those hypotheses.

## Part 1: reconcile the original ranked recommendations

Audit every ranked recommendation from `TEMPEST-ARCHITECTURE-ASSESSMENT.md`.

At minimum account explicitly for R1 through R9.

For each recommendation report:

- original recommendation;
- original intended benefit;
- evidence learned since the assessment;
- current implementation/state;
- final disposition;
- whether any further action is justified.

Use these disposition labels:

- `IMPLEMENTED`
- `IMPLEMENTED-NARROWER`
- `KEEP-AS-IS`
- `REJECTED-BY-EVIDENCE`
- `DEFERRED-WITH-REASON`
- `SUPERSEDED`
- `UNRESOLVED`

Do not leave any recommendation unclassified.

## Part 2: reconcile the proposed target components

Audit each proposed target component from the assessment:

- `LevelCoreData`
- `WavePolicy`
- `ActorTuning`
- `MovementPolicy`
- `LifecyclePolicy`
- `PresentationBinding`
- `ProductionLevelCatalog`
- `LevelPolicyValidator`

For each answer:

1. Does current source already represent the responsibility adequately?
2. Did experiments show separation would genuinely improve ownership or safety?
3. Would extracting the component reduce accidental complexity?
4. Would extraction instead duplicate data or create indirection?
5. Is a named type/component actually appropriate, or is the existing representation clearer?
6. What is the final recommended disposition?

Do NOT implement these components in this task.

This is an evidence reconciliation.

## Part 3: review remaining mixed responsibilities in LevelConfiguration

The original assessment identified `LevelConfiguration` as simultaneously serving several roles.

Using CURRENT candidate source, determine which roles remain combined after the experiments.

For each remaining role determine:

- whether the combination is genuinely harmful;
- whether the validator/capability matrix now mitigates the risk sufficiently;
- whether the combined responsibility is coherent in the actual Tempest domain;
- whether separation would produce clearer ownership;
- whether separation would merely move static declarations and compatibility logic.

Pay particular attention to:

- production level definitions;
- conversion helpers;
- compatibility flags;
- effective tuning;
- presentation identity;
- movement metadata;
- lifecycle/reconstruction indicators.

Do not assume “more than one responsibility” automatically violates good design.

Assess cohesion rather than counting responsibilities.

## Part 4: review remaining TempestGame policy concentration

The semantic-adapter experiment found substantial policy-related references in `TempestGame`, but concluded that a universal adapter would mostly relocate the same complexity.

Now ask a different question:

**Are there any SMALL, cohesive responsibility extractions from TempestGame that are independently justified even though a universal wave-policy abstraction was rejected?**

Examples to investigate, not assume:

- one tightly cohesive admission calculation;
- one envelope/minimum/maximum resolver;
- one cargo-decision responsibility;
- one effective tuning resolver;
- one terminal/completion policy helper.

A candidate extraction is justified only if it:

- has a coherent responsibility;
- reduces TempestGame's knowledge of low-level details;
- does not create a generic framework;
- does not hide level provenance;
- does not duplicate selector dispatch;
- does not change simulation/RNG/update ordering;
- can be explained more simply than the current implementation.

For each plausible extraction, classify:

- `CLEAR IMPROVEMENT`
- `NEUTRAL / CODE MOVEMENT`
- `WORSE / MORE INDIRECTION`
- `INSUFFICIENT EVIDENCE`

Do not implement an extraction during this task.

If exactly one particularly compelling small extraction is found, recommend it as a separate bounded milestone.

If none is compelling, say so.

## Part 5: configuration construction safety

Review whether the current validator/capability matrix now adequately addresses the architecture assessment's concern that correctness depends on remembering a constellation of independent properties.

Identify:

- configuration mistakes the validator now prevents;
- configuration mistakes still possible but appropriate for tests/manual evidence;
- configuration mistakes that remain structurally easy to introduce and are not sufficiently protected.

Do not invent universal validation rules for heterogeneous behavior.

If a remaining structural risk is significant, propose the smallest appropriate safeguard.

Possible outcomes include:

- another validator invariant;
- focused construction helper;
- focused test;
- documentation/extension-guide requirement;
- no action because the behavior is inherently level-specific.

## Part 6: future Level 33+ developer experience

Pretend you are VSC starting a separately authorized Level 33 milestone using the candidate architecture.

Do NOT implement Level 33.

Perform a bounded walk-through of the information path:

1. Where would VSC learn which evidence is required?
2. Where would VSC determine canonical shape/presentation reuse?
3. Where would VSC define composition?
4. Where would VSC define Flipper movement?
5. Where would VSC define Tanker/cargo behavior?
6. Where would VSC define tuning/firing/projectile parameters?
7. Where would required metadata be validated?
8. Where would VSC add progression/support?
9. Which tests would VSC be expected to add/run?
10. Which accepted earlier-level regressions would be protected automatically?
11. Which decisions still require explicit Neal/manual evidence?

Judge the resulting workflow:

- clear;
- reasonably clear with documented exceptions;
- confusing;
- unnecessarily repetitive;
- structurally dangerous.

Identify any point where two plausible implementation locations could cause VSC to choose the wrong one.

That is architecture evidence.

## Part 7: explicit over-engineering review

Look for architectural changes that might initially appear cleaner but would actually increase complexity.

Specifically review whether any remaining recommendation would introduce:

- wrapper layers that only forward calls;
- duplicated policy metadata;
- parallel sources of truth;
- excessively generic interfaces;
- factories with one practical implementation;
- dependency-injection infrastructure without a demonstrated need;
- abstract base classes whose primary purpose is uniformity;
- reflection where explicit code is easier to audit;
- configuration schemas broader than Tempest needs;
- synchronization obligations between equivalent representations.

Record these as `AVOID` decisions where appropriate.

The purpose is to leave future development with an explicit record of architectural paths already considered and rejected.

## Part 8: determine whether architecture work is complete

After reconciliation, choose ONE result:

### A. READY FOR ARCHITECTURE CLOSEOUT

Choose this if:

- useful recommendations have been implemented;
- rejected recommendations have evidence-backed reasons;
- deferred items have no current concrete benefit sufficient to justify risk;
- Level 33+ extension path is reasonably clear;
- validator/capability/test safeguards materially improve construction safety;
- no remaining design smell justifies another experiment before Level 33.

### B. ONE FINAL BOUNDED IMPROVEMENT

Choose this only if exactly one concrete remaining issue has:

- clear ownership;
- clear design benefit;
- low/bounded compatibility risk;
- no need for broad abstractions;
- a straightforward validation strategy.

State the exact improvement and why it should occur before closeout.

### C. ARCHITECTURE NEEDS FURTHER DESIGN WORK

Choose this only if current source still contains substantial unresolved architectural confusion that cannot be addressed safely by one bounded improvement.

Identify the unresolved problem precisely.

Do not choose this merely because the design is imperfect.

Perfection is not required.

## Documentation

This is substantial Tempest architecture work.

Preserve the prompt under `AI-Logs/Prompts`.

Create a corresponding report under `AI-Logs/Reports`, suggested descriptive name:

`2026-12-03-architecture-recommendation-reconciliation-report.md`

The report must contain:

- starting Git state;
- R1-R9 disposition matrix;
- target-component disposition matrix;
- LevelConfiguration responsibility review;
- TempestGame small-extraction review;
- construction-safety gap review;
- Level 33+ developer-experience walkthrough;
- over-engineering/AVOID decisions;
- unresolved issues;
- final A/B/C recommendation;
- exact next step.

Do not modify historical reports.

Do not update the architecture assessment during this review.

If the recommendation is READY FOR ARCHITECTURE CLOSEOUT, a later dedicated closeout prompt can update durable architecture documentation to record final accepted decisions.

## Source/test modifications

This task is READ-ONLY with respect to production source and tests.

Do not modify:

- production code;
- tests;
- gameplay configuration;
- recording assets;
- behavior specifications;
- deterministic oracles.

Only the required AI prompt/report artifacts may be created by this task.

If a production improvement is recommended, leave implementation for a separately authorized prompt.

## Validation

Because this task should not change production source or tests:

- verify final Git diff/status;
- verify that only the expected prompt/report artifacts were created by this task;
- do not run the full solution suite merely to validate a read-only review;
- do not launch the game.

If unexpected source/test changes occur, STOP and report them.

## Image/frame scope

No visual evidence is supplied.

Do not inspect screenshots, videos, frames, contact sheets, or unknown visual assets.

## Git closeout

Do not stage.

Do not commit.

Do not push.

Do not merge.

Do not switch to master.

This task determines closeout readiness only.

## Final response

Report:

1. final recommendation: A, B, or C;
2. concise explanation;
3. remaining worthwhile architecture work, if any;
4. architecture ideas explicitly rejected/avoided;
5. whether the candidate architecture is suitable for Level 33+ development after closeout;
6. exact recommended next prompt:
- architecture closeout;
- one bounded implementation;
- or further design analysis.

TEMPEST-END-ARCHITECTURE-RECONCILIATION-20261203
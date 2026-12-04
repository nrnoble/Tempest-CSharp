READ THIS ENTIRE USER-PROVIDED TASK BEFORE TAKING ANY ACTION.

Before using tools, reading project files, running commands, changing files, performing Git operations, or taking any repository action:

1. Locate the completion token near the end of this user-provided task.
2. Verify that exactly one complete token beginning with `TEMPEST_` appears on a line by itself in the user-provided task.
3. VS Code/agent-generated reminders, tagged-file information, attachment metadata, or other automatically appended agent context may appear after the token and do not invalidate it.
4. This check exists to detect an incomplete or truncated user task, not appended agent context.
5. If exactly one complete token cannot be found, STOP before any project or repository action and explain why.

# Tempest post-Level-32 architecture experiment: synchronization, preparation, and first bounded milestone

## Objective

The accepted Levels 1–32 implementation is the production reference and must be protected.

An architecture experiment branch has already been created. Do NOT assume that it is synchronized with the current local or remote repository state.

Since that branch was created, `TEMPEST-ARCHITECTURE-ASSESSMENT.md` has been added to the project root.

This task begins with a synchronization/state-verification gate before any architecture work.

After that gate passes, the task begins the separately authorized, bounded first architecture-experiment milestone.

This is NOT authorization for a wholesale redesign.

The architecture milestone has four purposes:

1. Establish and verify the accepted Level 1–32 baseline.
2. Inventory the current configuration and policy-selection architecture from actual current source.
3. Determine which configuration dependencies and invariants can be validated safely without changing accepted gameplay.
4. If and only if the investigation supports it, implement the smallest practical `LevelPolicyValidator` and capability-inventory prototype over the existing architecture.

The principal architecture question is:

**Can configuration completeness and policy-selection errors like those encountered during Levels 31 and 32 be detected earlier without changing the accepted simulation, gameplay architecture, deterministic behavior, or actor lifecycles?**

Do not proceed from that question to a broader architecture migration during this task.

## Gate 0: Git state and synchronization before architecture work

Before architecture investigation, source changes, tests, branch manipulation, or other project work, determine the exact local and remote Git state.

Inspect:

- current branch;
- current HEAD;
- `git status`;
- staging state;
- configured remotes;
- whether the current experiment branch has an upstream/tracking branch;
- local experiment-branch HEAD;
- local `master` HEAD;
- remote experiment-branch HEAD if that branch exists remotely;
- `origin/master`;
- ahead/behind/divergence relationships among the relevant branches.

Perform a normal non-destructive fetch of remote refs so these comparisons use current remote information.

A fetch is authorized for this synchronization gate.

Do NOT blindly invoke VS Code **Sync Changes**.

Do NOT automatically:

- pull;
- merge;
- rebase;
- reset;
- force-reset;
- clean;
- stash;
- force-push;
- overwrite local files;
- discard local changes.

First understand the branch relationships.

### Protect the new architecture assessment

Confirm that the project-root file exists under this exact name:

`TEMPEST-ARCHITECTURE-ASSESSMENT.md`

Determine its Git state:

- tracked or untracked;
- modified or unmodified;
- committed or uncommitted;
- and, if committed, which relevant branch/commit currently contains it.

Do not delete, overwrite, reset, clean, or lose this document.

Do not look for or depend on a DOCX version. The Markdown file is the architecture assessment used by this task.

### Synchronization decision

After fetch and inspection:

- If the experiment branch is already correctly based and current for this task, continue without unnecessary Git integration.
- If the only required local update is an untracked or otherwise preserved `TEMPEST-ARCHITECTURE-ASSESSMENT.md`, preserve it and do not invent a pull merely to make the repository appear synchronized.
- If the architecture assessment or another required authorized documentation change exists as a later commit that the experiment branch legitimately requires, integrate only the required change using the narrowest safe method supported by actual Git history.
- If the experiment branch is local-only and has no upstream, do not publish/push it merely to make VS Code's Sync indicator disappear.
- If local and remote history has diverged, or reconciliation would require choosing between nontrivial merge/rebase/reset strategies, STOP before changing history and report the exact branch/commit relationships to Neal.
- If unrelated local changes are present, preserve them. Do not absorb them into architecture work and do not remove them.

The objective is a known safe starting state, not a cosmetically clean Sync indicator.

Record the synchronization findings in the eventual experiment report.

Do not proceed with architecture implementation unless the starting state is understood and safe.

## Required project context

After the Git synchronization/state gate passes, read the current versions of:

- `.github/copilot-instructions.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-POST-LEVEL32-ARCHITECTURE-EXPERIMENT-PLAN.md`
- `TEMPEST-ARCHITECTURE-ASSESSMENT.md`
- the final Level 32 closeout report under `AI-Logs/Reports`

Read `TEMPEST-ARCHITECTURE-ASSESSMENT.md` completely, not merely headings or search snippets.

`TEMPEST-ARCHITECTURE-ASSESSMENT.md` is the repository architecture assessment for this experiment.

The architecture assessment explains the reasoning and hypotheses behind the experiment. `TEMPEST-POST-LEVEL32-ARCHITECTURE-EXPERIMENT-PLAN.md` remains the experiment plan.

Compare both documents with current source rather than assuming either document perfectly describes every current implementation detail.

## Authority hierarchy

The architecture assessment is architectural guidance and a set of experiment hypotheses.

It is NOT accepted gameplay authority, and its proposed target architecture has not yet been proven.

Preserve the project's established authority model.

In particular:

- accepted gameplay behavior must remain accepted gameplay behavior;
- ROM-backed and arcade-verified behavior must not be changed merely to simplify architecture;
- `TEMPEST-BEHAVIOR-SPEC.md` and `TEMPEST-DEVELOPMENT-NOTES.md` remain durable project authorities according to the project instructions;
- the accepted production implementation of Levels 1–32 is the compatibility baseline;
- Neal's manual gameplay acceptance remains the final authority where manual fidelity acceptance is required;
- architecture recommendations are hypotheses until validated against current source and accepted behavior.

If the architecture assessment conflicts with current source, durable accepted documentation, or newer validated evidence, identify the conflict explicitly.

Do not silently modify production behavior to make it agree with the assessment.

Do not treat historical AI reports as current authority unless current source or durable documentation confirms their relevant claims.

## Accepted production baseline

The architecture assessment was prepared against master commit:

`0d76e904faabd72630d50e52a42420903ca81020`

Determine the relationship between the actual current repository state and this assessment baseline.

Do not assume later commits are wrong merely because they differ.

Determine what changed and whether the change is:

- accepted production work;
- documentation;
- experiment preparation;
- unrelated local work;
- or something uncertain that requires Neal's attention.

Production master is the recovery authority and must remain protected.

Do not modify production master to make the experiment convenient.

Do not merge the experiment into master during this task.

## Phase 1: baseline manifest

Before changing production source, establish a concise baseline manifest sufficient to compare the experiment with the accepted Level 1–32 implementation.

Inventory, using actual repository evidence:

- current repository identity;
- accepted production level boundary;
- relevant Level 1–32 configuration definitions;
- relevant accepted regression tests;
- deterministic gameplay recording/playback assets available for validation;
- campaign/profile regression coverage;
- canonical tube-shape reuse relevant to configuration policy;
- durable authority documents;
- relevant Level 31 and Level 32 regression contracts.

Do not manufacture a new expected-good baseline from experiment output.

Existing accepted deterministic assets are comparison oracles, not data to regenerate automatically when the experiment disagrees with them.

## Phase 2: read-only architecture inventory

Before implementing a validator, perform a bounded read-only inspection of current source.

Inventory the current implementation of:

- `LevelConfiguration`;
- production Level 1–32 definitions;
- relevant level-specific wave-selection classes;
- `UsesLevelN...` selectors;
- compound policy predicates;
- important consumers of those selectors and predicates;
- ROM-to-host conversion helpers affecting level behavior;
- Flipper movement-policy selection;
- Tanker and Tanker-cargo policy;
- required lane-angle and topology metadata;
- enemy speed selection;
- firing cadence;
- shot-speed selection;
- shot capacity/ammunition policy;
- Pulsar policy;
- Fuseball policy;
- Spiker/Spike policy;
- death/reconstruction policy;
- completion and terminal behavior;
- canonical tube-shape reuse;
- palette/presentation binding where configuration dependencies exist.

The purpose is not to generate an enormous call-graph report.

The purpose is to identify where correctness depends upon independently supplied configuration properties, level identities, selectors, metadata, aliases, conversions, or combinations of policy flags.

Classify important findings by semantic responsibility rather than merely listing filenames.

Possible useful classifications include:

- core level identity/data;
- wave selection;
- actor tuning;
- movement;
- cargo;
- reconstruction/lifecycle;
- completion;
- presentation binding;
- compatibility behavior.

Do not force these classifications if current source demonstrates that another description is more accurate.

## Recent regression context

Use the recent Level 31 and Level 32 problems as concrete examples of the class of risk being investigated, not as permission to redesign gameplay.

Review current source, relevant tests, durable documentation, and closeout evidence to establish the exact conditions involved.

The architecture assessment identifies recent concerns involving:

- Level 31 selector/configuration dispatch and host-speed translation;
- Level 32 missing required `RomFlipperLaneAngles` metadata.

Verify those conditions from current project evidence before encoding an invariant.

The objective is not to create rules describing two historical bugs.

The objective is to determine whether those failures expose general configuration-validity conditions that can be checked safely.

## Phase 3: derive validator invariants

After the inventory, identify invariants that are actually justified by the current implementation.

Candidate areas include:

- a selected movement strategy requiring lane-angle metadata must have the metadata it needs;
- production configurations must resolve to supported wave-policy selection;
- mutually exclusive primary selectors must not accidentally coexist where current architecture establishes exclusivity;
- canonical-shape reuse must preserve metadata required by selected movement/presentation behavior;
- ordinary Flipper routing, Tanker-cargo routing, and reconstruction policies must remain distinct when accepted behavior distinguishes them;
- actor tuning required by a selected policy must be present and internally valid;
- configuration must not silently omit mandatory data merely because repeated tube geometry is otherwise valid;
- Level 32 remains the current supported terminal production boundary until Level 33 is separately authorized.

These are candidate hypotheses.

Do not implement an invariant merely because it appears in this prompt or the architecture assessment.

For every implemented invariant, identify source evidence establishing that the condition is genuinely required.

If a proposed invariant requires large numbers of arbitrary per-level exceptions, treat that as evidence against the proposed abstraction and report it.

## Decision gate before implementation

At the end of inventory/invariant analysis, decide whether a validator prototype can be implemented:

- narrowly;
- without gameplay changes;
- without simulation changes;
- without substantial architectural migration;
- without arbitrary exception tables that merely reproduce existing branching.

If YES, proceed to the bounded validator implementation.

If NO, STOP.

Do not implement a different architecture merely to produce a successful result.

Report why the validator model did not survive investigation and recommend whether it should be revised or abandoned.

A useful negative result is a successful architecture-experiment outcome.

## Phase 4: bounded validator implementation

If the decision gate passes, implement the smallest practical validator/capability-inventory prototype over the EXISTING configuration architecture.

The prototype validates existing accepted configuration rather than replacing it.

Prefer validation during a construction/startup/test boundary that does not alter normal gameplay semantics.

Validation failures must identify enough information to diagnose:

- affected level;
- violated invariant;
- missing or contradictory policy/metadata.

Do NOT during this task:

- migrate `LevelConfiguration` into a complete new policy-bundle architecture;
- replace existing wave selection;
- remove existing level selectors;
- consolidate all level-specific data;
- create a universal actor model;
- redesign actor lifecycles;
- redesign Tanker cargo/reconstruction;
- reorganize unrelated files;
- redesign rendering;
- redesign input;
- redesign audio;
- redesign recording/playback;
- implement Level 33.

## Frozen compatibility surfaces

The experiment must not intentionally change:

- simulation update ordering;
- RNG calls or RNG consumption;
- actor creation ordering;
- accepted enemy behavior;
- accepted movement behavior;
- accepted enemy counts;
- enemy speed;
- projectile speed;
- firing cadence;
- cargo behavior;
- lifecycle/reconstruction behavior;
- scoring;
- Super Zapper behavior;
- level progression through Level 32;
- presentation output;
- input behavior;
- audio behavior;
- gameplay recording format;
- deterministic playback behavior.

If implementing the proposed validator unexpectedly requires altering one of these surfaces, STOP and report why.

Do not rationalize the change as architectural cleanup.

## Tests for the validator

Add focused tests proportional to the new validation.

Where supported by the architecture actually found, prove:

1. Every accepted production configuration for Levels 1–32 passes the validator.
2. A deliberately invalid configuration missing genuinely required movement metadata is rejected.
3. An unsupported or contradictory policy combination is rejected when current source establishes that the combination is invalid.
4. Relevant Level 31/32 regression classes are detectable by validation without changing their accepted corrected production configurations.
5. Validation produces useful diagnostic information.
6. Existing accepted configurations are not rewritten merely to satisfy new tests.

Use deliberately constructed negative fixtures rather than corrupting production definitions.

Do not weaken, delete, or rewrite accepted tests to make the experiment pass.

Do not regenerate deterministic oracles to accept candidate behavior.

## Deterministic compatibility

Where the project has accepted deterministic recordings, playback profiles, campaign regression, or equivalent integration oracles relevant to this change, use them to establish that adding validation did not change effective behavior.

A deterministic mismatch is a failure to investigate.

It is not authorization to update the expected recording.

If a particular old recording is documented as containing a known bug rather than expected-good behavior, do not incorrectly use that recording as an acceptance oracle. Follow current project documentation.

## Automated validation

Use a staged, bounded validation sequence:

1. focused validator tests;
2. relevant configuration/policy tests;
3. applicable Level 31 and Level 32 regression tests;
4. appropriate deterministic/headless regression;
5. full solution tests if preceding gates pass;
6. Release build;
7. `git diff --check`;
8. final Git status/staging review.

Follow current project instructions for command bounds and VSTest hang protection.

Every potentially long test, analysis, or command loop must have a time, process, iteration, tick, or hang-time limit appropriate to the operation.

If an operation makes no meaningful progress beyond its expected duration:

- stop it;
- preserve the worktree;
- isolate the problem with smaller bounded runs if appropriate.

Do not wait indefinitely.

Canceled, timed-out, hung, stalled, or security-blocked commands are NOT passed validation.

If Windows Application Control, Smart App Control, or similar security blocks a generated executable, DLL, or command:

- do not weaken security;
- do not bypass security;
- do not enter a same-artifact retry loop;
- do not substitute stale binaries;
- do not claim validation passed.

Retry only through a materially different safe route when appropriate.

Otherwise stop and produce a BLOCKED or PARTIAL result with the exact blocked artifact, command, error, completed validation, and remaining validation.

## Manual testing

Do not launch the interactive Tempest game.

Neal may not be present while this prompt runs.

Automated validation must stop before manual acceptance.

If the prototype reaches a condition where manual gameplay testing is appropriate, provide Neal with the exact launch command and a concise description of what the manual test should verify.

Do not claim manual acceptance until Neal explicitly reports the result.

## Image/frame scope

This task provides no gameplay screenshots, captured frames, or video evidence for analysis.

Do not search for, enumerate, open, inspect, batch-process, or analyze repository images, screenshots, video frames, contact sheets, or unknown visual assets.

This architecture task does not require image/frame analysis.

## Documentation and AI logs

This is substantial Tempest work.

Follow current project instructions for prompt/report preservation.

Save the substantive task under `AI-Logs/Prompts` and the corresponding investigation/implementation report under `AI-Logs/Reports` using the project's established descriptive date-prefixed paired naming convention.

Do not rewrite historical reports.

The final report must record:

- starting branch/HEAD/worktree;
- fetch/synchronization findings;
- upstream/tracking state;
- relevant local/remote ahead/behind relationships;
- state/location of `TEMPEST-ARCHITECTURE-ASSESSMENT.md`;
- any synchronization action actually taken and why;
- baseline findings;
- architecture inventory;
- confirmed invariants;
- rejected candidate invariants and why;
- validator decision gate;
- implementation performed, if any;
- files changed;
- focused validation;
- deterministic validation;
- full-suite/build status;
- blocked or unresolved work;
- manual-validation status;
- final worktree/staging state;
- recommended architecture decision.

`TEMPEST-ARCHITECTURE-ASSESSMENT.md` is a durable architecture reference.

Do not modify it merely because implementation findings differ from a hypothesis. Report the discrepancy first.

Only update durable architecture documentation when a conclusion has actually been established by the experiment and current project documentation policy authorizes that update.

## Commit/push

Do NOT merge this architecture experiment into master.

Do not treat passing automated tests as authorization to adopt the architecture.

Do not push merely to satisfy a VS Code Sync indicator.

Follow current project instructions regarding experiment commits and pushes.

If those instructions require explicit Neal authorization for commit/push, stop before commit/push.

If a later closeout is authorized, ensure relevant AI prompt/report continuity artifacts are included according to current project policy.

## Final response

Report:

1. Starting branch and HEAD.
2. Relationship between current HEAD and assessment baseline `0d76e904faabd72630d50e52a42420903ca81020`.
3. Starting worktree/staging state.
4. Fetch/synchronization findings.
5. Upstream/tracking state and relevant ahead/behind relationships.
6. State/location of `TEMPEST-ARCHITECTURE-ASSESSMENT.md`.
7. Any repository reconciliation performed and why.
8. Experiment branch used.
9. Baseline manifest result.
10. Major architecture inventory findings.
11. Confirmed configuration invariants.
12. Candidate invariants rejected or left uncertain.
13. Validator decision-gate result.
14. Exact implementation performed, if applicable.
15. Exact automated validation and results.
16. Deterministic compatibility result.
17. Files changed.
18. Final Git/worktree/staging state.
19. Anything blocked or unresolved.
20. Whether manual testing is required.
21. Recommended next architecture decision, choosing one:
- proceed to a separately authorized semantic-adapter experiment;
- revise the validator/model before proceeding;
- retain only the validator/capability inventory;
- abandon this architecture direction and preserve the accepted production architecture.

A PARTIAL, BLOCKED, or negative experimental result is acceptable.

Do not create additional work merely to force a positive architecture result.

Do not implement Level 33.

Do not merge to master.

Do not claim architecture acceptance.

TEMPEST*ARCHITECTURE*VALIDATOR*EXPERIMENT*20261203
TEMPEST-END-ARCHITECTURE-VALIDATOR-EXPERIMENT-20261203

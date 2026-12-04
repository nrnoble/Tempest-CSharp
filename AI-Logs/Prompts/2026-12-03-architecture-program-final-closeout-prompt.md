READ THIS ENTIRE USER-PROVIDED TASK BEFORE TAKING ANY ACTION.

Before using tools, reading project files, running commands, changing files, or performing repository actions:

1. Locate the completion token near the end of this user-provided task.
2. Verify that exactly one complete completion token beginning with `TEMPEST-END-` appears on a line by itself in the user-provided task.
3. VS Code/agent-generated reminders, tagged-file information, attachment metadata, or other automatically appended agent context may appear after the token and do not invalidate it.
4. This check exists to detect an incomplete or truncated user task, not appended agent context.
5. If exactly one complete `TEMPEST-END-` token cannot be found, STOP before any project or repository action and explain why.

# Tempest post-Level-32 architecture program final closeout

## Objective

Close the separately authorized post-Level-32 architecture-improvement program on `experiment/architecture-redesign`.

The architecture recommendation reconciliation has concluded:

**A. READY FOR ARCHITECTURE CLOSEOUT**

No additional architecture experiment is authorized by this prompt.

Do NOT:

- begin another refactor;
- implement another abstraction;
- implement Level 33;
- merge the experiment into `master`.

This task must:

1. verify the complete accumulated experiment candidate;
2. update durable architecture documentation to record the final decisions;
3. preserve the successful validator/capability architecture;
4. preserve evidence-backed rejected/deferred decisions;
5. run fresh final validation appropriate to the complete candidate;
6. commit the intended architecture closeout artifacts on the experiment branch;
7. push the experiment branch;
8. leave production `master` unchanged.

## Starting repository safety

Remain on:

`experiment/architecture-redesign`

Before modifying documentation or staging anything:

- verify current branch and HEAD;
- inspect complete `git status`;
- inspect staging state;
- perform a non-destructive `git fetch --prune --tags`;
- verify the relationship among:
- local experiment branch;
- `origin/experiment/architecture-redesign`;
- local `master`;
- `origin/master`;
- identify every tracked modification and untracked file;
- distinguish architecture-program artifacts from unrelated pre-existing work.

Do NOT blindly invoke **Sync Changes**.

Do NOT:

- pull;
- merge;
- rebase;
- reset;
- clean;
- stash;
- force-push;
- discard unrelated work;
- modify production master.

If branch history has unexpectedly diverged, STOP before reconciliation and report exact branch relationships.

## Required evidence

Read current versions completely:

- `.github/copilot-instructions.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-POST-LEVEL32-ARCHITECTURE-EXPERIMENT-PLAN.md`
- `TEMPEST-ARCHITECTURE-ASSESSMENT.md`
- `TEMPEST-LEVEL33-EXTENSION-SAFETY-GUIDE.md`
- `AI-Logs/Reports/2026-12-03-architecture-validator-experiment-report.md`
- `AI-Logs/Reports/2026-12-03-semantic-adapter-feasibility-report.md`
- `AI-Logs/Reports/2026-12-03-capability-matrix-extension-safety-report.md`
- `AI-Logs/Reports/2026-12-03-architecture-recommendation-reconciliation-report.md`
- `AI-Logs/Reports/2026-12-03-level32-final-closeout-report.md`

Inspect the actual accumulated source/test diff for the architecture candidate.

Historical reports remain evidence, not current authority.

## Final architecture decisions to record

Durable architecture documentation must record the following conclusions accurately.

### Retained architecture

Retain:

- deterministic fixed-step simulation and update ordering;
- meaningful existing gameplay actor types;
- current rendering, input, audio, recording/replay, score, and Super Zapper subsystem boundaries;
- `LevelConfiguration` as the current immutable level construction/configuration record;
- explicit per-level `LevelNWaveSelection` classes;
- explicit compatibility/provenance flags where accepted behavior requires them;
- `LevelProgression` as the explicit supported production chain;
- canonical shape and independent palette-cycle model;
- deterministic/campaign/recording regression authority;
- manual acceptance authority for gameplay and perceptual fidelity.

### Adopted architecture improvements

Retain and adopt:

- `LevelPolicyValidator`;
- source-derived `LevelPolicyCapability` inventory;
- mandatory metadata/configuration invariant checks established by experiment;
- focused capability/invariant tests;
- `TEMPEST-LEVEL33-EXTENSION-SAFETY-GUIDE.md`;
- corrected Levels 1–32 / Level 33+ project-instruction checkpoint.

Make clear that the capability inventory is:

- derived from current source/configuration;
- a validation/review view;
- not an independent gameplay database;
- not a runtime policy dispatcher.

### Rejected architecture directions

Record as rejected by evidence:

- universal `IWavePolicy` / semantic wave-policy façade;
- broad semantic policy bundles combining heterogeneous responsibilities;
- universal actor/lifecycle engine;
- numeric replacement of accepted compatibility/provenance seams;
- generic actor limits/speed/ammunition routing experiment previously rejected;
- any abstraction that merely relocates concrete selector branching.

### Deferred architecture directions

Record as deferred unless a future concrete problem demonstrates sufficient benefit:

- separate `ProductionLevelCatalog`;
- broad `LevelCoreData` extraction;
- universal `ActorTuning` bundle;
- universal `LifecyclePolicy`;
- major configuration ownership decomposition;
- broad `TempestGame` extraction;
- rendering/input/audio/playback redesign.

Do not describe a deferred item as planned future work.

Deferred means there is currently insufficient benefit to justify implementation.

### Over-engineering safeguards

Record that future architecture work should avoid:

- wrapper/facade interfaces that only forward existing selector calls;
- duplicated policy metadata;
- parallel sources of truth;
- excessively generic interfaces;
- factories or dependency-injection infrastructure without a concrete need;
- abstract base layers added mainly for uniformity;
- runtime reflection for gameplay dispatch;
- broad schemas for unknown future-level behavior;
- universal admission/terminal abstractions that merely move dispatch.

Reflection remains acceptable for the existing bounded review/validation capability inventory where currently implemented.

## Durable documentation updates

Update durable project architecture documentation in the smallest appropriate way.

Do not turn `TEMPEST-BEHAVIOR-SPEC.md` into an architecture document.

Preserve its behavior-authority role.

Update `TEMPEST-DEVELOPMENT-NOTES.md` only with concise durable architecture status necessary for project continuity.

Update `TEMPEST-ARCHITECTURE-ASSESSMENT.md` to add a clearly dated **experiment outcome / final disposition** section rather than rewriting the historical assessment as though its original hypotheses were always final conclusions.

Preserve the original recommendations as historical assessment.

The new final-disposition section should point future readers to the completed experiment evidence and summarize:

- implemented recommendations;
- rejected recommendations;
- deferred recommendations;
- retained architecture;
- Level 33+ extension workflow;
- architecture-program closeout status.

Update `TEMPEST-POST-LEVEL32-ARCHITECTURE-EXPERIMENT-PLAN.md` with a concise final status that the experiment has completed and has reached architecture closeout.

Do not erase its historical planning context.

Keep `TEMPEST-LEVEL33-EXTENSION-SAFETY-GUIDE.md` focused on future level implementation safety.

Do not duplicate the full reconciliation report into every durable document.

## Reconcile intended experiment files

The architecture experiments have accumulated intended source/test/documentation artifacts while preserving unrelated existing work.

Identify the complete intended architecture change set.

Expected architecture-program candidates include, subject to actual Git evidence:

- `src/Tempest.Game/Levels/LevelPolicyValidator.cs`
- `tests/Tempest.Game.Tests/LevelPolicyValidatorTests.cs`
- `.github/copilot-instructions.md` only for verified architecture/checkpoint changes made by these milestones;
- `TEMPEST-ARCHITECTURE-ASSESSMENT.md`
- `TEMPEST-LEVEL33-EXTENSION-SAFETY-GUIDE.md`
- appropriately updated durable architecture/development documentation;
- relevant architecture AI prompts;
- relevant architecture AI reports;
- this closeout prompt and final closeout report.

Do not stage unrelated pre-existing edits merely because they are in a file touched by this architecture program.

If a file contains both intended architecture changes and unrelated pre-existing edits, isolate only the intended hunks where safely possible.

If clean isolation cannot be established, STOP and report the conflict rather than committing unrelated work.

Preserve all unrelated untracked/reference/protected-user files.

## Fresh final validation

After documentation reconciliation and before commit, run a fresh final validation of the complete architecture candidate.

Run bounded:

1. `LevelPolicyValidatorTests`;
2. relevant `LevelConfigurationTests`;
3. representative Level 28, 31, and 32 production/regression contracts;
4. relevant canonical presentation/repeated-shape contracts;
5. accepted deterministic campaign/profile regression;
6. full solution suite;
7. fresh non-incremental Release build;
8. `git diff --check`;
9. staged and unstaged diff review;
10. final pre-commit status review.

Use current project command-bound and VSTest hang-timeout policy.

Canceled, timed-out, hung, stalled, or security-blocked validation is NOT a pass.

Do not regenerate expected recordings or profiles.

Do not modify deterministic oracles to make the candidate pass.

Follow Windows Application Control / Smart App Control policy.

Do not weaken security or substitute stale binaries.

## Manual testing

Do not launch the interactive game.

The candidate architecture changes are intended to be invariant/validation/documentation changes, not gameplay changes.

If final diff review reveals an actual gameplay behavior modification, STOP.

Do not claim manual gameplay acceptance for the architecture candidate.

No new manual acceptance is required solely because documentation/validator/capability inspection changed, unless current evidence demonstrates otherwise.

## Architecture closeout report

Create:

`AI-Logs/Reports/2026-12-03-architecture-program-final-closeout-report.md`

Include:

- starting branch/HEAD/upstream;
- synchronization result;
- complete architecture change set;
- R1–R9 final dispositions;
- retained architecture;
- implemented improvements;
- rejected directions;
- deferred directions;
- over-engineering safeguards;
- durable documentation changes;
- fresh validation results;
- deterministic compatibility;
- manual-validation status;
- intended committed files;
- excluded unrelated files;
- commit SHA after commit;
- push result;
- final branch/upstream status;
- explicit statement that `master` was not modified or merged;
- explicit statement that Level 33 remains unimplemented;
- exact next project decision required from Neal.

Preserve this substantive prompt under:

`AI-Logs/Prompts/2026-12-03-architecture-program-final-closeout-prompt.md`

according to project continuity policy.

## Commit

If and only if:

- the intended architecture change set is cleanly isolated;
- fresh validation passes;
- documentation accurately records final decisions;
- no unrelated work would be absorbed;

stage only the intended architecture-program artifacts.

Review the staged diff.

Commit on:

`experiment/architecture-redesign`

Use a concise architecture closeout commit message consistent with repository history.

Do not amend unrelated historical commits.

## Push

After successful commit:

- push `experiment/architecture-redesign` to its configured upstream;
- verify local branch and upstream are synchronized;
- do not push changes to `master`;
- do not create or merge a pull request unless separately authorized.

If push fails, report the exact failure.

Do not claim successful closeout until the push is verified.

## Final response

Report:

1. final architecture-program status;
2. branch and starting HEAD;
3. files included;
4. files explicitly excluded;
5. durable-document changes;
6. fresh automated validation;
7. deterministic compatibility;
8. manual-validation status;
9. commit SHA/message;
10. push result;
11. final branch/upstream status;
12. confirmation that master was not merged or modified;
13. confirmation that Level 33 was not implemented;
14. recommended next decision for Neal.

The architecture program should finish as:

**CLOSED ON EXPERIMENT BRANCH — AWAITING SEPARATE PRODUCTION-ADOPTION DECISION**

Do not begin that production-adoption decision in this task.

TEMPEST-END-ARCHITECTURE-PROGRAM-CLOSEOUT-20261203
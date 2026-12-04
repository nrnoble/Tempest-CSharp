READ THIS ENTIRE USER-PROVIDED TASK BEFORE TAKING ANY ACTION.

Before using tools, reading project files, running commands, changing files, switching branches, or performing repository actions:

1. Locate the completion token near the end of this user-provided task.
2. Verify that exactly one complete completion token beginning with `TEMPEST-END-` appears on a line by itself in the user-provided task.
3. VS Code/agent-generated reminders, tagged-file information, attachment metadata, or other automatically appended agent context may appear after the token and do not invalidate it.
4. This check exists to detect an incomplete or truncated user task, not appended agent context.
5. If exactly one complete `TEMPEST-END-` token cannot be found, STOP before any project or repository action and explain why.

# Tempest architecture candidate production adoption

## Authorization and objective

The post-Level-32 architecture program is complete on:

`experiment/architecture-redesign`

The final architecture closeout status is:

**CLOSED ON EXPERIMENT BRANCH - AWAITING SEPARATE PRODUCTION-ADOPTION DECISION**

This task provides that separate authorization.

The retained architecture candidate is APPROVED FOR PRODUCTION ADOPTION, subject to the safety, isolation, and fresh-validation gates in this prompt.

The objective is to:

1. verify the exact experiment candidate against current local and remote Git state;
2. correct the known stale deterministic-compatibility sentence in the architecture closeout report if it remains present;
3. identify the exact production-adoption change set;
4. adopt the retained architecture candidate into `master` without absorbing unrelated work;
5. run fresh automated validation from the resulting production candidate;
6. update only the durable records needed to document production adoption;
7. commit and push the adopted architecture to `master` if and only if all gates pass;
8. leave Level 33 completely unimplemented.

This task is NOT Level 33 investigation or implementation.

## Known experiment closeout state

The final architecture closeout report records:

Primary architecture closeout commit:

`c171a832408048a439fd021c839a80125e9cff93`

Report synchronization commit:

`b59945b08e873a713aa7be5e744a50eb17898739`

Experiment branch:

`experiment/architecture-redesign`

Accepted production baseline before adoption:

`master @ 0d76e904faabd72630d50e52a42420903ca81020`

Do not assume these values are still current merely because they appear here.

Verify them against actual local and remote Git state before adoption.

## Gate 0: synchronization and worktree safety

Before switching branches, merging, cherry-picking, staging, or modifying files:

- verify current branch;
- verify current HEAD;
- inspect complete `git status`;
- inspect staging state;
- inspect configured upstream;
- run a non-destructive `git fetch --prune --tags`;
- determine current:
- local `experiment/architecture-redesign`;
- `origin/experiment/architecture-redesign`;
- local `master`;
- `origin/master`;
- verify ahead/behind/divergence relationships;
- verify that experiment commits `c171a832...` and `b59945b...` exist and belong to the expected experiment history;
- determine the exact experiment diff relative to production master.

Do NOT blindly use VS Code **Sync Changes**.

Do NOT automatically:

- pull;
- merge;
- rebase;
- reset;
- clean;
- stash;
- force-push;
- discard files;
- overwrite unrelated changes.

The starting worktree has historically contained unrelated pre-existing tracked and untracked work.

Protect it.

If adopting the experiment requires overwriting, staging, committing, or losing unrelated user work, STOP and report the conflict rather than improvising.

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
- `AI-Logs/Reports/2026-12-03-architecture-recommendation-reconciliation-report.md`
- `AI-Logs/Reports/2026-12-03-architecture-program-final-closeout-report.md`
- `AI-Logs/Reports/2026-12-03-level32-final-closeout-report.md`

Inspect the actual experiment diff and relevant source/tests directly.

Do not adopt files merely because they are named in an AI report.

The actual Git diff determines the adoption set.

## Retained production architecture

The following final architectural conclusions are approved for adoption:

### Retain existing design

Retain:

- deterministic fixed-step simulation and update ordering;
- meaningful gameplay actor types;
- existing rendering/input/audio/recording/score/Super-Zapper subsystem boundaries;
- immutable `LevelConfiguration`;
- explicit per-level `LevelNWaveSelection` classes;
- explicit compatibility and provenance flags;
- `LevelProgression`;
- canonical shape and independent palette-cycle ownership;
- existing accepted tests, deterministic recordings/profiles, and manual fidelity authority.

### Adopt successful improvements

Adopt:

- `LevelPolicyValidator`;
- source-derived `LevelPolicyCapability` inventory;
- focused construction/configuration invariants;
- focused validator/capability tests;
- `TEMPEST-LEVEL33-EXTENSION-SAFETY-GUIDE.md`;
- corrected project-instruction checkpoint establishing Levels 1-32 accepted, Level 32 terminal, and Level 33+ unsupported;
- durable architecture disposition documentation.

### Preserve rejected decisions

Do NOT introduce during adoption:

- universal `IWavePolicy` or equivalent wave-policy facade;
- broad semantic policy bundles;
- universal actor/lifecycle architecture;
- separate ProductionLevelCatalog;
- numeric replacement of compatibility/provenance seams;
- generic routing consolidation;
- broad TempestGame extraction;
- rendering/input/audio/playback redesign;
- dependency-injection/factory infrastructure merely for architectural uniformity.

Production adoption means adopting the candidate that survived the experiments.

It does not reopen rejected designs.

## Correct known final-report inconsistency

Inspect:

`AI-Logs/Reports/2026-12-03-architecture-program-final-closeout-report.md`

The final closeout report was observed to contain a stale sentence in the Deterministic compatibility section stating:

“Final compatibility remains pending fresh full validation.”

The same final closeout report records that fresh validation had, in fact, completed successfully, including:

- focused architecture/regression validation;
- accepted deterministic campaign/profile validation;
- full solution suite;
- fresh non-incremental Release build;
- `git diff --check`;
- staged/unstaged review.

If the stale sentence remains present in the actual current report, correct only that inconsistency so the report accurately states that final automated deterministic compatibility validation passed while manual gameplay acceptance was not required or claimed for the invariant/documentation architecture closeout.

Do not otherwise rewrite the historical report.

Include the corrected report in continuity records as appropriate under current project policy.

## Determine adoption mechanism from actual Git topology

Do not assume in advance that a merge, fast-forward, cherry-pick, or another Git operation is best.

Determine the safest mechanism from actual verified Git history.

Requirements:

- production `master` must receive exactly the intended retained architecture candidate;
- unrelated pre-existing local edits must not be absorbed;
- rejected experiment-only implementation must not be adopted;
- AI continuity artifacts required by current project policy must be preserved;
- experiment history should remain understandable;
- do not rewrite shared history;
- do not force-push.

If experiment history consists only of the approved closeout commits directly based on the accepted master baseline and can be adopted cleanly, use the simplest history-preserving safe method.

If actual history or worktree conditions make the choice non-obvious, STOP and report the alternatives rather than guessing.

## Production-adoption verification before modifying master

Before modifying `master`, verify the experiment candidate contains no accidental gameplay changes.

Review the diff for changes to:

- simulation;
- actors;
- level configuration values;
- wave selectors;
- RNG;
- update ordering;
- progression behavior;
- rendering;
- input;
- audio;
- recording format;
- deterministic assets.

The expected retained candidate is validation/inventory/tests/documentation architecture work.

If review reveals an unexplained gameplay behavior change, STOP.

Do not adopt it merely because the experiment tests passed.

## Production adoption

Only after all preceding gates pass:

1. safely establish a clean production-adoption context on `master`;
2. apply the verified retained architecture candidate;
3. preserve the experiment branch;
4. do not delete `experiment/architecture-redesign`;
5. do not begin Level 33 work.

After applying the candidate, inspect:

- complete diff relative to pre-adoption master;
- staging state;
- intended source/test/documentation changes;
- exclusion of unrelated work.

## Fresh production validation

Run fresh automated validation from the production-adoption candidate on `master`.

Use bounded commands and existing VSTest hang protection.

Run:

1. `LevelPolicyValidatorTests`;
2. relevant `LevelConfigurationTests`;
3. representative Level 28, 31, and 32 production/regression tests;
4. relevant canonical/repeated-shape presentation contracts;
5. accepted deterministic campaign/profile regression;
6. full solution suite;
7. fresh non-incremental Release build;
8. `git diff --check`;
9. complete adoption diff review;
10. staged/unstaged status review.

Do not depend solely on validation results recorded on the experiment branch.

This production adoption requires fresh validation from the actual candidate that will be committed to `master`.

Canceled, timed-out, hung, stalled, or security-blocked validation is NOT a pass.

Do not regenerate or modify expected recordings/profiles.

Do not modify deterministic oracles to make the candidate pass.

Follow Windows Application Control / Smart App Control and bounded-command policies.

If required validation cannot complete, STOP before production commit/push.

## Manual testing

Do not launch the interactive game.

The adopted architecture candidate should contain no gameplay-behavior change.

Do not claim manual gameplay acceptance.

If diff review unexpectedly reveals behavior-changing code or fresh automated validation indicates behavior changed, STOP.

Do not substitute manual play for unresolved automated compatibility.

## Production-adoption documentation

Update durable documentation only as necessary to record that the retained architecture candidate was adopted into production.

Do not rewrite the experiment history.

Record clearly:

- architecture program completed on experiment branch;
- retained architecture candidate subsequently adopted into production;
- validator/capability inventory are now production architecture;
- universal adapters/bundles/catalog separation remain rejected or deferred;
- `TEMPEST-LEVEL33-EXTENSION-SAFETY-GUIDE.md` governs the architectural preparation path for future Level 33+ work;
- Level 33 remains unsupported and unimplemented at the end of this task.

Create a new closeout report:

`AI-Logs/Reports/2026-12-03-architecture-production-adoption-report.md`

Preserve this substantive prompt as:

`AI-Logs/Prompts/2026-12-03-architecture-production-adoption-prompt.md`

The report must include:

- starting local/remote Git topology;
- experiment commits verified;
- exact adoption mechanism chosen and why;
- exact adopted files;
- explicitly excluded unrelated files;
- confirmation that no unintended gameplay changes were found;
- stale final-report sentence correction, if performed;
- fresh production validation;
- deterministic compatibility;
- manual-validation status;
- production commit SHA/message;
- push result;
- resulting `master` / `origin/master` relationship;
- resulting experiment branch status;
- confirmation Level 33 remains unsupported/unimplemented;
- exact next recommended project milestone.

## Commit and push

If and only if:

- the adoption set is clean;
- unrelated work is excluded;
- no unexplained behavior changes exist;
- all required fresh production validation passes;
- documentation accurately records adoption;

commit the production adoption on `master`.

Include the relevant prompt/report continuity artifacts according to current project policy.

Use a concise production-adoption commit message consistent with repository history.

Push `master` to `origin/master`.

After push:

- fetch again if needed for verification;
- confirm local `master` and `origin/master` are synchronized;
- confirm the experiment branch remains available;
- do not delete or rewrite experiment history.

If push fails, report the exact failure and do not claim production adoption completed.

## Level 33 boundary

This task does NOT authorize:

- Level 33 research;
- Level 33 ROM investigation;
- Level 33 implementation;
- Level 33 configuration;
- Level 33 progression;
- Level 33 tests representing new behavior;
- preconfiguration of Level 33.

At task completion:

- Levels 1-32 remain accepted production;
- Level 32 remains terminal;
- Level 33+ remains unsupported.

The next milestone after successful production adoption must be separately authorized.

## Final response

Report:

1. production-adoption result;
2. starting branch/HEAD and remote topology;
3. experiment commits verified;
4. adoption mechanism;
5. exact files adopted;
6. files explicitly excluded;
7. confirmation of no unintended gameplay changes;
8. stale closeout-report correction status;
9. fresh focused test result;
10. fresh deterministic campaign/profile result;
11. fresh full-suite result;
12. fresh Release-build result;
13. `git diff --check` result;
14. manual-validation status;
15. production commit SHA/message;
16. push result;
17. final `master` / `origin/master` status;
18. experiment-branch preservation status;
19. confirmation Level 33 remains unsupported/unimplemented;
20. recommended next milestone.

Successful completion status:

**ARCHITECTURE ADOPTED TO PRODUCTION — LEVEL 33 REMAINS SEPARATELY AUTHORIZED**

TEMPEST-END-ARCHITECTURE-PRODUCTION-ADOPTION-20261203
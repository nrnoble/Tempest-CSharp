READ THIS ENTIRE USER-PROVIDED TASK BEFORE TAKING ANY ACTION.

Before using tools, reading project files, running commands, changing files, or performing repository actions:

1. Locate the completion token near the end of this user-provided task.
2. Verify that exactly one complete completion token beginning with `TEMPEST-END-` appears on a line by itself in the user-provided task.
3. VS Code/agent-generated reminders, tagged-file information, attachment metadata, or other automatically appended agent context may appear after the token and do not invalidate it.
4. This check exists to detect an incomplete or truncated user task, not appended agent context.
5. If exactly one complete `TEMPEST-END-` token cannot be found, STOP before any project or repository action and explain why.

# Tempest architecture improvement: capability matrix and Level 33+ extension-safety milestone

## Purpose

Continue the post-Level-32 architecture-improvement program using the evidence from the first two bounded experiments.

The first experiment established that `LevelPolicyValidator` and its capability inventory are useful.

The second experiment rejected a universal semantic wave-policy adapter because it would largely relocate existing compatibility branching and obscure legitimate heterogeneous policy combinations.

This milestone must preserve both conclusions.

The purpose of this task is to determine whether the existing explicit architecture can be made substantially easier to understand, validate, and extend through:

1. a complete and source-backed Level 1–32 capability matrix;
2. explicit metadata-dependency and compatibility relationships;
3. automated matrix/validator contracts that detect omissions and inappropriate inheritance;
4. a practical Level 33+ extension checklist or template derived from accepted source behavior;
5. correction of verified stale project guidance that could mislead future VSC work.

This is an architectural design-improvement milestone.

Its value does not depend on proving that a specific past bug would have been prevented. However, every change must make the system clearer, safer, more internally consistent, or more difficult to misuse without introducing disproportionate complexity.

## Architectural quality standard

Evaluate the design according to this principle:

**Represent essential complexity explicitly; remove accidental complexity; do not hide genuine compatibility differences behind abstractions that are harder to audit than the current code.**

A worthwhile improvement may provide:

- clearer responsibility and ownership;
- fewer opportunities to omit required configuration;
- more obvious extension points;
- stronger construction or test invariants;
- clearer compatibility/provenance information;
- easier review of a new level;
- easier comprehension by VSC and a human maintainer;
- better regression coverage;
- less need to reconstruct historical decisions from old reports.

Do not reject an improvement merely because its bug-reduction benefit cannot be numerically proven in advance.

Do reject an improvement when it:

- duplicates existing information without a controlled source of truth;
- requires broad manual synchronization;
- hides behavior behind opaque indirection;
- introduces a large framework for a narrow problem;
- moves branching rather than clarifying or reducing it;
- makes accepted behavior harder to audit;
- adds more extension steps than it removes.

## Starting branch and repository state

The current architecture work should remain on:

`experiment/architecture-redesign`

Before substantive work:

- verify current branch and HEAD;
- inspect the complete worktree and staging state;
- perform a non-destructive `git fetch --prune --tags`;
- verify upstream/tracking state;
- compare the local experiment branch with `origin/experiment/architecture-redesign` and `origin/master`;
- confirm that the first experiment's validator source and tests still exist;
- confirm that the second experiment produced no production implementation changes;
- preserve every unrelated tracked and untracked file.

Do NOT blindly use VS Code **Sync Changes**.

Do NOT automatically pull, merge, rebase, reset, clean, stash, force-push, discard changes, or overwrite files.

If branch history has diverged, expected experiment files are missing, or unrelated work cannot be safely distinguished, STOP and report the exact condition.

Do not switch to or modify production master.

## Required context

Read completely:

- `.github/copilot-instructions.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-POST-LEVEL32-ARCHITECTURE-EXPERIMENT-PLAN.md`
- `TEMPEST-ARCHITECTURE-ASSESSMENT.md`
- `AI-Logs/Reports/2026-12-03-architecture-validator-experiment-report.md`
- `AI-Logs/Reports/2026-12-03-semantic-adapter-feasibility-report.md`
- `AI-Logs/Reports/2026-12-03-level32-final-closeout-report.md`

Inspect actual current source and tests rather than treating planning documents as proof of implementation.

The architecture assessment is guidance and hypotheses.

The experiment reports are evidence of what the bounded experiments found.

Current source, durable accepted documentation, tests, and Neal's manual acceptance remain authoritative according to project policy.

## Preserve established experiment conclusions

Retain the successful first experiment unless current evidence demonstrates a defect:

- `LevelPolicyValidator`;
- its capability inventory;
- its focused tests;
- its confirmed invariants.

Do not weaken the validator to make this task simpler.

Preserve the second experiment's negative conclusion:

- do not implement a universal semantic wave-policy adapter;
- do not introduce a large `IWavePolicy` façade;
- do not hide existing selectors behind an equivalent dispatcher;
- do not force separate capabilities into one universal policy object;
- do not migrate existing per-level `LevelNWaveSelection` classes merely for uniformity.

The existing selectors and compatibility flags remain explicit provenance and implementation authority unless a separately proven narrow improvement replaces a particular responsibility safely.

## Phase 1: audit the available capability inventory

Inspect the capability information already exposed by `LevelPolicyValidator` and determine:

- which capabilities are currently recorded;
- which accepted Level 1–32 behaviors are not represented;
- whether the inventory is generated from current configuration or manually duplicated;
- whether it can identify configuration differences that matter when adding a new level;
- whether it distinguishes effective behavior from raw configuration flags;
- whether it preserves provenance and intentional compatibility pairings;
- whether it can be consumed by tests without affecting runtime behavior.

Do not assume the first inventory is complete because its tests pass.

Identify missing dimensions using actual source consumers and accepted tests.

## Phase 2: define the Level 1–32 capability model

Develop the smallest practical capability model that accurately describes the architectural extension surface for accepted Levels 1–32.

Candidate dimensions to investigate include:

### Identity and progression

- displayed level;
- production identity;
- canonical tube-shape owner;
- palette/cycle identity;
- direct-start support;
- terminal/progression status.

### Wave and species behavior

- primary ROM wave-policy identity or documented compatibility pairing;
- ordinary species admitted;
- cargo species admitted;
- species minima and maxima;
- physical-enemy envelope;
- active-enemy envelope;
- pending supply;
- terminal conversion behavior.

### Movement

- ordinary Flipper below-rim program;
- Flipper pivot geometry;
- lane-angle metadata dependency;
- Tanker movement;
- Tanker-cargo movement family;
- player-relative or height-dependent movement where applicable.

### Tuning and firing

- effective parameter baseline;
- Flipper/Tanker/Spiker/Pulsar/Fuseball tuning families where meaningfully represented;
- firing holdoff;
- shot capacity;
- projectile-speed policy;
- relevant ROM-to-host conversion ownership.

### Cargo and lifecycle

- Tanker cargo identity;
- cargo capacity/admission;
- cargo reuse;
- death reconstruction;
- identity conservation;
- completion obligations.

### Presentation binding

- canonical presentation owner;
- model geometry owner;
- calibration/projection owner;
- required presentation metadata.

These are candidate dimensions, not mandatory fields.

Include a dimension only when it is:

- supported by current source;
- relevant to configuration correctness, extension safety, or review;
- representable without creating a second hand-maintained production database.

## Source-of-truth rule

The capability matrix must not become an independently maintained duplicate of all level configuration.

Prefer deriving capability information from:

- existing production `LevelConfiguration` objects;
- existing selector identities;
- existing effective-tuning resolution;
- existing canonical-owner logic;
- existing validator inspection;
- other current authoritative source.

When a capability cannot be derived safely, determine whether:

1. the source architecture genuinely needs one explicit semantic property;
2. the capability belongs only in documentation/tests;
3. the capability is too ambiguous and should remain unmodeled.

Do not add dozens of manually synchronized fields just to make a complete-looking matrix.

## Compatibility and provenance requirements

The matrix must preserve known intentional distinctions, including:

- Level 28's Level 27/28 policy pairing;
- Level 31's development baseline plus distinct Level 31 policy/tuning relationships;
- Level 32's development baseline, Level 32 policy, Level 16 cargo reuse, repeated shape, terminal status, and lane-angle requirement;
- Level 15's use of the Level 11 parameter baseline without implying the Level 11 ROM wave policy;
- other legitimate shared behaviors that do not imply universal policy identity.

Do not flatten these relationships into a single inferred “source level.”

Where one level reuses different responsibilities from different accepted levels, represent those relationships separately.

## Phase 3: architecture capability matrix

If the investigation shows that a useful matrix can be derived without unsafe duplication, implement the smallest practical matrix or inventory expansion.

Acceptable implementation forms may include:

- immutable diagnostic records produced by `LevelPolicyValidator`;
- test-only enumerations generated from production configuration;
- a report generator over current configuration;
- focused source-backed capability descriptors;
- a combination of runtime-independent inventory and tests.

The implementation should make it straightforward to answer:

- What does Level N use?
- Which other accepted levels share each relevant responsibility?
- Which metadata is required by the selected combination?
- Which compatibility decisions are intentional?
- What must be established when adding Level 33 or another future level?
- Which existing tests protect each important capability?

Do not create a UI.

Do not create a generalized framework.

Do not change gameplay behavior.

## Phase 4: capability and dependency tests

Add tests that use the capability model to improve architectural safety.

Candidate test categories include:

### Completeness

- every accepted Level 1–32 configuration appears exactly once;
- required capability dimensions resolve where current source requires them;
- unresolved effective properties fail clearly.

### Metadata dependencies

- movement strategies have the metadata they require;
- lane-angle counts match playable lanes where applicable;
- canonical reuse preserves required behavior metadata;
- tuning/conversion ownership resolves explicitly.

### Compatibility relationships

- known combined policies remain combined intentionally;
- repeated-shape reuse does not silently imply unrelated gameplay reuse;
- cargo, movement, tuning, and presentation reuse remain independent where current source treats them independently.

### Progression

- Levels 1–32 are contiguous production levels;
- Level 32 is terminal;
- Level 33 remains unsupported during this task.

### Test-coverage mapping

Where practical without building fragile reflection magic, establish which representative regression tests protect important capability families.

Do not replace or rename historical tests merely to create a cleaner matrix.

Do not fail the build because a documentation-only mapping lacks a test name unless such a requirement is justified and maintainable.

## Phase 5: Level 33+ extension-safety guide

Create a concise, durable, source-backed guide for implementing a future production level.

The guide must not claim to know Level 33 behavior.

It must not preconfigure Level 33.

It should identify the decisions and evidence that must be established before and during implementation, such as:

- displayed/progression identity;
- canonical shape and presentation ownership;
- palette cycle;
- enemy species and counts;
- wave policy/provenance;
- ordinary Flipper movement;
- Tanker cargo identity and movement;
- speed and firing conversion;
- lifecycle/reconstruction;
- completion and terminal/progression behavior;
- metadata dependencies;
- focused and cross-level regression controls;
- manual acceptance requirements.

The guide should tell VSC where each kind of decision belongs in the current accepted architecture.

It should distinguish:

- behavior that may be reused because evidence establishes reuse;
- behavior that requires new level-specific evidence;
- behavior that must not be inferred from a neighboring level;
- existing architectural compatibility seams that must remain explicit.

Choose a clear project-root filename consistent with existing durable documentation, unless the current project instructions identify a better durable location.

Do not make the guide excessively long.

The guide should make the next level easier to implement correctly, not become another large document VSC must interpret ambiguously.

## Stale project-instruction correction

The semantic-adapter feasibility report identified a stale checkpoint in `.github/copilot-instructions.md` stating that Levels 1–23 are accepted and Level 24+ is unsupported.

Verify this exact discrepancy against:

- current `.github/copilot-instructions.md`;
- current durable development notes;
- final Level 32 closeout;
- current production source/progression;
- accepted experiment reports.

If verified, update only that stale checkpoint and any directly dependent wording necessary to state the current accepted Level 1–32 boundary accurately.

Do not broadly rewrite project instructions during this task.

Do not change unrelated instruction policy.

Document the exact correction.

## Decision gate for production-catalog separation

The architecture assessment recommended separating the production level catalog from the `LevelConfiguration` schema.

Do not implement that separation during this milestone.

Instead, use the completed capability-model investigation to answer:

1. Would catalog separation clarify ownership without duplicating data?
2. Can level construction move without changing static initialization order, behavior, RNG, or test discovery?
3. Would future Level 33+ implementation have a more obvious single registration point?
4. Would splitting the file improve comprehension enough to justify migration risk?
5. Would the move leave conversion helpers and compatibility logic in clearer homes?
6. Can it be done mechanically after equivalence tests exist, or does configuration construction contain hidden coupling?

Include a recommendation for the next milestone:

- proceed with a bounded production-catalog separation prototype;
- revise the proposed boundary;
- or reject/defer catalog separation.

Do not perform the catalog move in this prompt.

## Frozen behavior

Do not intentionally change:

- simulation ordering;
- RNG calls or consumption;
- actor construction order;
- wave selection;
- enemy composition or counts;
- movement;
- speed;
- firing;
- projectile behavior;
- Tanker cargo;
- reconstruction/lifecycle;
- completion;
- scoring;
- Super Zapper;
- progression;
- presentation;
- audio;
- input;
- recording format;
- deterministic playback output.

If the capability work requires changing accepted behavior, STOP and report why.

Do not implement Level 33.

## Validation

If source or test implementation occurs, run bounded validation in stages:

1. focused capability-matrix/validator tests;
2. existing `LevelPolicyValidatorTests`;
3. relevant configuration and production-level tests;
4. representative Level 28, 31, and 32 regression contracts;
5. accepted deterministic campaign/profile regression;
6. full solution suite if earlier gates pass;
7. fresh Release build;
8. `git diff --check`;
9. final Git status and staging review.

If only documentation changes occur, run proportionate validation plus documentation/diff checks.

Every potentially long operation must have explicit bounds or hang protection according to project instructions.

Canceled, timed-out, hung, stalled, or blocked commands are not passes.

Follow the Windows Application Control / Smart App Control stop policy.

Do not weaken security or substitute stale binaries.

## Manual testing

Do not launch the interactive game.

This milestone is architecture, validation, and documentation work.

If source changes unexpectedly require manual gameplay validation, stop after automated validation and provide Neal with:

- the reason manual testing is needed;
- the exact launch command;
- the exact representative behavior to assess.

Do not claim manual acceptance.

## Image/frame scope

No visual evidence is supplied.

Do not inspect repository screenshots, videos, gameplay frames, contact sheets, or unknown visual assets.

## AI logs and documentation

This is substantial Tempest work.

Preserve the prompt under `AI-Logs/Prompts` and create the paired report under `AI-Logs/Reports` using established date-prefixed naming.

Do not rewrite historical reports.

The report must include:

- starting Git state and synchronization;
- first and second experiment conclusions preserved;
- existing capability-inventory findings;
- capability dimensions accepted, rejected, or left unresolved;
- source-of-truth design;
- implementation performed;
- compatibility/provenance handling;
- tests added or changed;
- Level 33+ extension-guide path and summary;
- stale project-instruction correction, if verified;
- production-catalog separation decision-gate findings;
- exact validation;
- deterministic compatibility result;
- files changed;
- final Git state;
- unresolved issues;
- recommended next architecture milestone.

Do not update `TEMPEST-ARCHITECTURE-ASSESSMENT.md` merely to make it agree with the experiment. Record findings first.

## Commit and push

Do not merge to master.

Do not commit or push unless Neal separately authorizes closeout.

Do not publish merely to satisfy a Sync indicator.

Leave intended experiment files clearly identifiable and separate from pre-existing unrelated changes.

## Required final recommendation

Choose one next architectural direction:

1. **CATALOG PROTOTYPE**

The capability model and tests establish enough equivalence protection to attempt a bounded separation of production level instances from the configuration schema.
2. **CAPABILITY SAFETY ONLY**

The matrix, validator, tests, and Level 33+ guide are useful, but catalog separation offers insufficient benefit or excessive risk.
3. **REVISE CAPABILITY MODEL**

The model is useful but incomplete or too duplicative; perform one more bounded refinement before other architecture work.
4. **CLOSE ARCHITECTURE PROGRAM**

Further design changes are unlikely to improve clarity or safety enough to justify risk. Retain the successful safeguards and prepare for Level 33 planning after closeout.

Do not choose a more ambitious result merely because automated tests pass.

The final decision should reflect whether the project is now clearer, safer, easier to extend, and no more complicated than necessary.

TEMPEST-END-CAPABILITY-MATRIX-EXTENSION-SAFETY-20261203
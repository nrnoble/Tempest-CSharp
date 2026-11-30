# Tempest Standard Milestone Workflow Consolidation

## FAIL-CLOSED COMPLETION-TOKEN CHECK

Read the entire user-provided task before taking any action.

Before tools, files, commands, modifications, tests, builds, or repository actions:

1. Locate the completion token near the end of this user-provided task.
2. Verify that exactly one complete token beginning with `TEMPEST-END-` appears on a line by itself in the user-provided task.
3. The token may contain only uppercase ASCII letters, digits, and hyphens after the `TEMPEST-END-` prefix.
4. VS Code/agent-generated reminders, tagged-file information, attachment metadata, and other system-generated context after the user's completion token do not invalidate it.
5. This check exists only to detect an incomplete or truncated user task.
6. If exactly one complete standalone `TEMPEST-END-` token cannot be found, STOP before any project or repository action and explain why.

The unique completion token is the final standalone line below.

---

# SUBSTANTIAL-PROMPT PREFLIGHT

Apply current durable authority/freshness rules.

Before project action verify:

- this is documentation/process consolidation only;
- accepted Levels 1–19 remain unchanged;
- Level 19 remains terminal;
- Level 20 remains unsupported/unimplemented;
- Level 21+ remains unsupported;
- no production behavior change is authorized;
- no test behavior change is authorized except instruction/document validation if already available;
- no recording/profile modification is authorized;
- no commit/push is authorized;
- this task should reduce future prompt boilerplate, not create more duplicated process text;
- current durable rules must be reconciled rather than duplicated or contradicted.

If current durable instructions conflict with these assumptions, STOP before editing.

---

# Task

Consolidate stable recurring Tempest milestone workflow requirements into:

`.github/copilot-instructions.md`

so future M365 Copilot prompts can focus primarily on:

- the specific development question;
- task-specific evidence;
- task-specific scope;
- exceptional validation;
- exceptional report requirements.

Do not move level-specific behavior or constants into the project instructions.

Do not turn `.github/copilot-instructions.md` into historical narrative.

Do not duplicate rules already expressed clearly.

Prefer a concise, cohesive **Standard Milestone Workflow** section that references existing durable rules where possible.

The goal is:

> Stable project process belongs in durable project instructions. Individual prompts should primarily describe what is unique about the current milestone.

This reduces:

- repetitive prompt size;
- stale boilerplate risk;
- conflicting historical conventions;
- accidental revival of obsolete rules;
- unnecessary prompt complexity.

---

# Required current authorities

Read completely:

`.github/copilot-instructions.md`

`TEMPEST-DEVELOPMENT-NOTES.md`

`TEMPEST-BEHAVIOR-SPEC.md`

Read:

`AI-Logs/Reports/2026-11-29-authority-freshness-regression-hardening-report.md`

`AI-Logs/Reports/2026-11-29-new-level-enemy-composition-verification-policy-report.md`

`AI-Logs/Reports/2026-11-29-lvl1-16-campaign-profile-regression-infrastructure-report.md`

`AI-Logs/Reports/2026-11-29-level20-candidate-removal-restore-level19-boundary-report.md`

Use these as process authorities.

Do not import rejected Level 20 production semantics into permanent instructions.

---

# Current production checkpoint

Verify current checkpoint before editing:

```
Accepted production: Levels 1–19
Terminal supported level: Level 19
Current production candidate: none
Level 20: unsupported/unimplemented pending fresh reconstruction
Level 21+: unsupported
```

Project-wide infrastructure retained:

- authority/freshness hardening;
- frozen-level firewall;
- campaign checkpoint profile;
- enemy-composition verification policy;
- generic repeated-shape dispatch;
- deterministic recording/playback;
- AI-Log provenance.

Do not change this production state.

---

# Consolidation goal

Create one clearly named section such as:

`## Standard milestone workflow`

or another logical organization fitting the existing file.

The section should provide defaults for:

1. substantial prompt preflight;
2. milestone classification;
3. new-level investigation;
4. new-level implementation;
5. frozen compatibility zone;
6. canonical repeated-shape presentation;
7. candidate/manual acceptance lifecycle;
8. validation ladder;
9. deterministic recordings/profile;
10. good regression oracles versus negative bug fixtures;
11. standard investigation reports;
12. standard implementation reports;
13. AI prompt/report naming;
14. image/video analysis default;
15. Git/worktree safety reuse;
16. explicit-new-behavior rule;
17. SDK/tooling version behavior where appropriate.

Do not repeat every existing policy verbatim.

Reference existing sections conceptually.

---

# 1. Standard substantial-prompt preflight

Ensure durable instructions establish that every substantial Tempest task verifies before action:

- valid canonical completion token;
- current milestone/task type;
- read-only versus implementation versus closeout;
- accepted frozen-level range;
- next unsupported level boundary;
- manual-acceptance status;
- commit/push authorization;
- AI-Log prompt/report names or naming convention;
- current checkpoint;
- conflicting appended/editor context;
- scratchpad exclusion;
- relevant authority/freshness classification.

Do not require future prompts to restate this complete checklist unless an exception exists.

Canonical token remains:

`TEMPEST-END-`

Do not create a competing token convention.

---

# 2. Milestone classification

Define recurring task classes:

## Read-only investigation

Default:

- no production edits;
- no test changes unless explicitly authorized;
- no gameplay launch;
- no commit/push;
- produce evidence/findings/readiness;
- create paired prompt/report for substantial work.

## Candidate implementation

Default:

- implement only authorized scope;
- preserve frozen levels;
- automated validation;
- do not launch interactive game;
- provide appropriate manual command;
- manual acceptance remains pending;
- no commit/push unless explicitly authorized.

## Correction/bugfix

Default:

- identify first incorrect assumption/mechanism;
- fix smallest safe authorized layer;
- preserve frozen behavior;
- validate mechanism and integrated behavior;
- candidate remains pending manual acceptance.

## Rollback/recovery

Default:

- establish exact desired rollback boundary;
- distinguish retained versus rejected work;
- avoid broad destructive Git operations unless specifically authorized;
- validate restored accepted state.

## Final closeout

Default:

- only after Neal's manual acceptance;
- update durable documentation;
- fresh validation;
- selective staging;
- commit/push only when explicitly authorized;
- include authorized AI records according to current policy.

Future prompts should need to state exceptions, not rewrite these defaults.

---

# 3. Standard new-level ROM/configuration investigation

Add a concise standard checklist for every new production level.

At minimum determine:

- displayed/internal/effective level mapping;
- difficulty context;
- canonical shape and topology;
- production presentation reuse;
- palette cycle;
- Enemy Composition Verification under the existing permanent composition policy;
- starting hazards/Spike state;
- enemy movement programs;
- speeds;
- firing;
- Tanker cargo;
- species-specific active parameters;
- identity/ledger compatibility;
- death/reconstruction;
- completion;
- natural progression from prior level;
- direct startup;
- future terminal boundary;
- next level remains unsupported;
- recording implications;
- implementation complexity/classification;
- confidence and unresolved questions.

Do not duplicate the full Enemy Composition Verification list already present in permanent instructions.

Reference it.

Neighboring levels remain comparison evidence only.

ROM semantics must be independently established for the new level.

---

# 4. Standard new-level implementation boundary

Unless a current task explicitly says otherwise, implementing Level N means:

- add one production configuration for Level N;
- natural Level N-1 → N progression;
- direct Level N startup through accepted CLI forms;
- Level N becomes terminal for the milestone;
- Level N+1 remains unsupported;
- Levels 1 through N-1 remain frozen;
- reusable/shared code is allowed only if frozen-level effective behavior remains compatible.

Do not require future prompts to repeat this entire boundary.

---

# 5. Canonical repeated-shape presentation

Add durable default:

When a newly supported displayed level repeats one of the 16 canonical tube shapes:

- reuse canonical first-cycle geometry;
- do not copy coordinates;
- reuse established model-frame semantics;
- reuse accepted production projection/calibration unless explicit evidence requires otherwise;
- shape-specific presentation dispatch uses canonical shape identity/ROM shape row, not first-owner displayed level;
- palette/HUD remain independently level/cycle specific;
- add the newly supported repeated pair to effective-output equivalence coverage;
- equivalent canonical model-space tube/entity inputs must produce equivalent effective production screen-space results except explicitly allowed level/cycle differences.

The existing supported pairs currently stop at:

- 1 ↔ 17;
- 2 ↔ 18;
- 3 ↔ 19.

Do not add unsupported Level 20 assertions.

---

# 6. Explicit-new-behavior rule

Add prominently:

> Neal will explicitly identify genuinely new behavior.

Therefore:

- descriptive observations do not create new behavior;
- comparisons do not create new behavior;
- spatial descriptions such as “near the rim” do not create new behavior;
- saying one level resembles another does not authorize copying the other level's configuration;
- differences in amount, speed, timing, position, frequency, envelope, or appearance should initially be treated as parameter/configuration/evidence questions, not new behavioral classes;
- a distinct lifecycle mode or strategy requires independent ROM/arcade evidence unless Neal explicitly states that new behavior exists.

Do not infer a new lifecycle, strategy, behavioral class, or mode solely from Neal's descriptive wording.

This rule should apply to M365-generated prompts and VS Code Copilot execution.

---

# 7. Candidate/manual-acceptance lifecycle

Add a standard lifecycle:

```
investigation
→ candidate implementation
→ automated validation
→ manual handoff
→ Neal manual acceptance
→ separately authorized final closeout
```

Clarify:

- investigation readiness is not acceptance;
- implementation PASS is not arcade acceptance;
- full-suite PASS does not replace manual gameplay;
- manual acceptance is not inferred;
- do not update durable docs to claim acceptance before Neal accepts;
- VS Code Copilot never launches interactive gameplay for acceptance;
- provide the task-appropriate command and stop.

Future prompts should not need to restate this.

---

# 8. Standard validation ladder

Define default candidate implementation validation:

1. task-specific focused tests;
2. fundamental/semantic behavior contracts when applicable;
3. frozen accepted-contract tests;
4. early deterministic recording/profile gate when shared Levels 1–16 behavior could be affected;
5. other accepted recordings affected by scope;
6. broader focused regressions;
7. full solution suite when appropriate for substantial production changes;
8. fresh non-incremental Release build;
9. `git diff --check`;
10. manual handoff.

Correction tasks should run the smallest high-value gates early.

Do not wait until the full suite to discover an accepted deterministic recording divergence.

---

# 9. Campaign profile standard

Add concise permanent guidance for:

`TEMP/GameplayRecordings/lvl1-16.json`

and:

`tests/Tempest.Game.Tests/TestData/lvl1-16-profile.json`

For changes that can affect Levels 1–16 gameplay:

- campaign profile is an early hard gate;
- all expected checkpoints remain immutable unless explicit accepted-behavior update is authorized;
- profile must not regenerate automatically;
- mismatch means STOP;
- report first failed checkpoint and last passing checkpoint;
- final telemetry remains authoritative in addition to intermediate checkpoints.

Do not require prompts to repeat profile internals or hashes.

---

# 10. Good oracle versus negative bug fixture

Add permanent distinction:

## Accepted-good recording/profile

Represents accepted behavior.

- input immutable;
- expected checkpoints/final behavior immutable unless explicitly updated after legitimate acceptance;
- divergence is a regression.

## Negative bug-reproduction fixture

Represents inputs that reproduce a defect.

- input immutable;
- defective resulting state is **not** an accepted oracle;
- a successful correction is expected to change resulting simulation;
- tests should assert absence of the bug invariant and presence of required positive behavior;
- do not create playback-compatibility code preserving defective output.

This should apply to future bug recordings generally.

Do not put Level 20-specific filenames into the generic rule.

---

# 11. Fundamental behavioral contracts

Add a standard rule:

For complex actors/subsystems, implementation-detail tests are insufficient.

When a bug or new-level strategy touches fundamental enemy behavior, maintain or add end-to-end behavioral-contract coverage for established species fundamentals.

These contracts should validate meaningful gameplay state through production paths, not merely helper methods.

Examples of categories:

- movement;
- lifecycle completion;
- functional hazards/projectiles;
- collision;
- destruction;
- fundamental visual/game-state relationship where simulation-backed;
- identity/completion integration.

Do not invent universal species contracts without evidence.

Do not infer new behavior.

A candidate must not declare success merely because detailed helper tests pass while fundamental behavior fails.

---

# 12. Standard investigation report minimum

Define a default investigation-report minimum:

- executive summary;
- starting state;
- current checkpoint;
- authority/freshness classification;
- exact question/scope;
- evidence inspected;
- findings;
- ROM/arcade/project classifications;
- conflicts;
- confidence;
- unresolved issues;
- implementation readiness/disposition;
- production/tests/docs changed yes/no;
- Git actions;
- recommended next step.

Task prompts should specify only additional specialized sections.

---

# 13. Standard implementation/correction report minimum

Define default sections:

- executive summary;
- starting state;
- authority/freshness;
- scope;
- design/change;
- files changed;
- tests added/changed;
- focused validation;
- accepted-contract/regression validation;
- recordings/profile where applicable;
- full suite/build/diff checks when applicable;
- unresolved issues;
- manual command;
- manual acceptance status;
- final Git state;
- stage/commit/push;
- next unsupported level;
- recommended next step.

Future prompts should add only task-specific required sections.

---

# 14. AI artifact naming

Strengthen current AI-Log rule:

For substantial tasks, unless explicitly overridden:

- use the current date;
- use one descriptive kebab-case task slug;
- prompt path:
`AI-Logs/Prompts/YYYY-MM-DD-<slug>-prompt.md`
- report path:
`AI-Logs/Reports/YYYY-MM-DD-<slug>-report.md`

Prompt and report slugs should match.

Do not require individual prompts to repeat this unless a specific filename matters.

Preserve historical/non-authority policy for AI-Logs.

---

# 15. Visual-analysis default

Consolidate:

> Repository image/video/frame analysis is opt-in.

Unless the current task explicitly identifies visual assets:

- do not search screenshots;
- do not enumerate video;
- do not inspect recordings visually;
- do not analyze contact sheets;
- do not infer implementation constants from images.

When authorized, use only the identified visual evidence within scope.

Do not require prompts to repeat this generic prohibition.

---

# 16. Git/worktree safety reuse

Current Git safety rules already establish:

- starting state inspection;
- no destructive reset;
- preserve unrelated work;
- selective staging;
- explicit commit/push authorization.

Do not duplicate these at length in future prompts.

Add a short instruction that prompts may state:

`Normal Tempest Git/worktree safety rules apply.`

and this invokes the durable rules.

Closeout prompts may still give task-specific staging/commit/push details.

---

# 17. SDK/tooling version default

Add one short rule only if it fits cleanly without creating unnecessary policy:

> Use the repository-selected and actually installed .NET SDK/toolchain. Do not probe, retarget, or migrate to a newer .NET major version merely because it exists or is current. SDK/framework migration requires explicit task authorization or a demonstrated project requirement.

Do not hard-code .NET 9 permanently unless current repository authority explicitly requires it.

The purpose is to stop wasteful speculative .NET 10 probes while supporting future intentional upgrades.

If existing tooling configuration already fully determines this, prefer that over redundant wording.

---

# 18. Prompt-size discipline

Add:

Future substantial prompts should rely on durable project instructions for stable workflow.

Prompts should focus on:

- task-specific objective;
- unique evidence;
- exceptional scope;
- level-specific values;
- unusual stop conditions;
- validation exceptions;
- task-specific report additions.

Do not restate large durable policies merely for completeness.

Repeat a durable rule only when:

- the task requires an exception;
- the rule is unusually important to the immediate risk;
- explicit emphasis materially reduces ambiguity.

This is itself a regression-prevention policy.

---

# Preserve existing permanent composition policy

Do not duplicate the recently added Enemy Composition Verification policy.

Reference it from the standard new-level workflow.

Ensure the consolidation does not weaken:

- eligibility-before-parameters;
- active bounds versus final totals;
- ordinary/cargo/converted identity distinctions;
- fixed/variable composition classification;
- field-level confidence;
- blocking versus non-blocking uncertainty.

---

# Preserve authority/freshness hardening

Do not weaken or duplicate:

- current-authority hierarchy;
- rejected candidate handling;
- historical AI-Log provenance;
- Supersedes metadata;
- frozen-level compatibility;
- accepted-contract test protection;
- contradiction-is-signal;
- freshness preflight;
- shared-code blast-radius preflight;
- modern C# versus literal 6502 structure.

Integrate the new workflow with those rules.

---

# Documentation ownership

Primary change target:

`.github/copilot-instructions.md`

Make only minimal supporting edits to:

`TEMPEST-DEVELOPMENT-NOTES.md`

if necessary to state that standard milestone workflow is now centralized in project instructions.

Do not expand:

`TEMPEST-BEHAVIOR-SPEC.md`

with process workflow unless a behavioral principle genuinely belongs there.

Current checkpoint must remain:

```
Accepted Levels 1–19
Level 19 terminal
Level 20 unsupported/unimplemented
Level 21+ unsupported
```

---

# Review for duplication and size

After editing:

1. reread `.github/copilot-instructions.md` completely;
2. identify duplicated rules;
3. merge or cross-reference instead of repeating;
4. ensure the new workflow is concise;
5. ensure completion-token policy is singular;
6. ensure composition policy remains singular;
7. ensure frozen-level policy remains singular;
8. ensure manual-acceptance policy remains singular;
9. ensure Git safety remains singular;
10. ensure report requirements don't become enormous duplicated checklists.

The file should become more useful, not merely longer.

If consolidation would cause unreasonable instruction growth, refactor existing sections rather than append another giant section.

---

# Validation

Documentation/process task only.

Run:

- `git diff --check`;
- targeted textual searches for duplicate/conflicting terms;
- any existing instruction/document validation if available.

Do not run full gameplay tests/build merely for ceremony.

Verify:

- production unchanged;
- tests unchanged;
- recordings/profile unchanged;
- current Level 19 boundary unchanged.

---

# No stage/commit/push

Do not stage.

Do not commit.

Do not push.

This remains uncommitted documentation/process work until a later authorized closeout.

---

# Required AI artifacts

Use standard AI artifact naming.

Task slug:

`standard-milestone-workflow-consolidation`

Expected:

`AI-Logs/Prompts/2026-11-29-standard-milestone-workflow-consolidation-prompt.md`

`AI-Logs/Reports/2026-11-29-standard-milestone-workflow-consolidation-report.md`

Do not stage, commit, or push.

---

# Required task-specific report additions

Use the standard documentation/process report structure, plus:

- workflow consolidation summary;
- rules moved from prompt boilerplate into durable instructions;
- existing sections refactored;
- duplicate rules removed/merged;
- new-level investigation default;
- new-level implementation default;
- repeated-shape default;
- explicit-new-behavior rule;
- validation ladder;
- campaign-profile default;
- good-oracle/negative-fixture distinction;
- fundamental behavioral-contract rule;
- report minimums;
- AI artifact naming;
- visual-analysis default;
- Git-rule reuse;
- SDK/tooling rule disposition;
- prompt-size discipline;
- final instruction size/duplication assessment.

Do not recreate a 40-item standard report list if the newly consolidated standard report format makes that unnecessary.

---

# Stop conditions

STOP rather than guess if:

- existing permanent rules conflict materially;
- consolidation would weaken authority/freshness protections;
- completion-token conventions become duplicated;
- composition policy becomes duplicated or contradictory;
- new workflow accidentally authorizes Level 20;
- accepted Levels 1–19 status becomes ambiguous;
- production/tests/recordings change;
- `.github/copilot-instructions.md` becomes materially more repetitive rather than consolidated.

Do not solve duplication by deleting a stronger existing safety rule.

---

# Completion criteria

Complete only when:

- stable milestone workflow is centralized;
- future prompts can rely on it rather than restating workflow boilerplate;
- standard new-level investigation is durable;
- standard new-level implementation boundary is durable;
- repeated-shape reuse is durable;
- explicit-new-behavior rule is durable;
- candidate/manual-acceptance lifecycle is durable;
- validation ladder is durable;
- campaign-profile early gate is durable;
- accepted-good versus negative-fixture semantics are durable;
- fundamental behavioral-contract principle is durable;
- standard report minimums are durable;
- AI artifact naming is durable;
- visual analysis remains opt-in;
- Git safety is referenced rather than duplicated;
- SDK/tooling probing is addressed appropriately;
- prompt-size discipline is explicit;
- composition and authority/freshness policies remain intact;
- current production boundary remains Levels 1–19;
- production/tests/recordings remain unchanged;
- documentation passes whitespace/consistency checks;
- nothing is staged/committed/pushed.

Then STOP.

TEMPEST-END-STANDARD-MILESTONE-WORKFLOW-CONSOLIDATION-COMPLETE
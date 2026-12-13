# Investigate Recurring Git Closeout Verification Failure, Repair Current Closeout Record, and Harden Durable Instructions

## FAIL-CLOSED PRECHECK

Read this entire substantive task before taking any project or repository action.

Locate the unique completion token near the end of this user-provided task.

Verify exactly one complete standalone completion token beginning with `TEMPEST-END-` appears on a line by itself and satisfies the current `.github/copilot-instructions.md`.

The purpose of this check is to detect an incomplete or truncated user task, not appended agent/system context.

If exactly one valid complete token cannot be established:

STOP before any project or repository action and explain why.

Read and follow all current repository/project instructions before proceeding.

# Task class

**BOUNDED PROCESS-FAILURE INVESTIGATION + CURRENT CLOSEOUT REPAIR + DURABLE INSTRUCTION HARDENING.**

This is NOT another Pulsar gameplay implementation milestone.

Do not change Pulsar gameplay.

Do not retune Pulsars.

Do not change Levels 17-99 configuration.

Do not perform ROM/MAME research.

Do not rerun the complete gameplay-validation milestone unless evidence shows the committed source differs from the already validated candidate.

The immediate problem is a recurring Git closeout-process failure.

# Problem statement from Neal

For the third closeout in a row, a closeout task explicitly required concrete post-push Git verification, but the final report did not record all required facts.

The current closeout report is:

`AI-Logs/Reports/2026-12-13-production-pulsar-level17plus-final-closeout-report.md`

The report records:

- starting branch `master`;
- starting HEAD `153f362fc46d66b072dd5ee564416c482fd39eb9`;
- upstream `origin/master`;
- successful automated validation;
- commit subject `Promote Pulsar behavior and diagnostics to production`;
- commit scope of 24 milestone files;
- a statement that a normal push was made to `origin/master`.

But the report does NOT record:

1. final commit hash;
2. concrete push success/result;
3. post-push HEAD/upstream relationship;
4. final `git status --short --branch`;
5. final index/worktree state;
6. identification of intentionally remaining unrelated dirty/untracked content.

The closeout prompt explicitly required these facts.

The report also gives no explanation for their absence.

Neal reports this is the third consecutive closeout where this type of required final Git verification has been omitted.

Treat that recurrence as a process defect that requires investigation.

# Fundamental question

Before changing any file, determine:

**Were the required post-push verification commands actually executed and their results merely omitted from the report, or were the required commands never executed?**

Do not guess.

Use available repository evidence, terminal/tool/history artifacts that actually exist, Git reflog/log/reference state, AI reports/prompts, and current local/remote-tracking Git state.

Clearly distinguish:

- directly proven facts;
- strong evidence;
- facts that cannot now be reconstructed;
- hypotheses.

Do not present a hypothesis as the cause.

# Phase 1 - Current state snapshot

Before modifying anything, record:

1. current branch;
2. current HEAD;
3. configured upstream;
4. `git status --short --branch`;
5. staged changes;
6. unstaged tracked changes;
7. untracked files;
8. current `origin/master` remote-tracking ref;
9. local HEAD vs `origin/master`;
10. latest relevant commits with full hashes and subjects.

Use bounded commands.

Do not fetch yet unless required to answer a specific unresolved question.

Do not reset, clean, stash, checkout, restore, amend, rebase, or otherwise alter repository state.

# Phase 2 - Inspect the previous closeout instructions

Read the exact prompt that produced the current final closeout.

Do not rely on memory or a summary.

Identify every instruction requiring post-push verification.

At minimum compare against requirements equivalent to:

- record final commit hash;
- record branch/upstream;
- verify local HEAD/upstream relationship;
- run `git status --short --branch`;
- confirm tracked worktree/index state;
- record intentionally preserved unrelated local files;
- record actual commit/push outcome;
- do not claim remote success beyond actual Git evidence.

Also inspect the explicit stop conditions.

Build a small compliance matrix:

| Requirement | Required by prompt? | Proven executed? | Recorded in report? | Result |

Populate it from evidence.

Do not mark "Proven executed" merely because the report claims a push occurred.

# Phase 3 - Determine whether commands were omitted or never run

Inspect whatever reliable execution evidence remains from the prior closeout.

Possible relevant sources, only if actually available:

- terminal command history associated with the agent task;
- VS Code agent/tool execution trace;
- saved AI report;
- repository reflog;
- Git log;
- local branch reflog;
- remote-tracking reflog if available;
- shell history if attributable to the closeout;
- current Git state.

Answer independently for each missing requirement when possible:

1. Was the final commit hash command/result obtained?
2. Was post-push branch/upstream status checked?
3. Was final `git status --short --branch` run?
4. Was final worktree/index cleanliness checked?
5. Were intentionally remaining unrelated files enumerated?
6. Was actual push success verified after the push rather than inferred from issuing the command?

If historical execution evidence is unavailable:

say so explicitly.

Do NOT infer that a command was run merely because its result could have been obtained easily.

# Phase 4 - Root-cause analysis

Determine the most specific evidence-supported cause of the failure.

Possible categories include, but are not limited to:

A. commands were executed but report-generation omitted their results;

B. agent stopped prematurely after successful push and never executed the post-push verification block;

C. instructions were lost/overlooked because the closeout workflow lacked a durable completion gate;

D. command/tool failure prevented verification but was not reported;

E. another evidence-supported cause.

Do not pick a category without evidence.

If exact historical cause is not recoverable, say:

**Historical root cause cannot be proven from available evidence.**

Then identify what IS provable:

- the prompt required the evidence;
- the final report omitted it;
- no block/failure explanation was recorded;
- current repository evidence can or cannot reconstruct the missing facts.

# Phase 5 - Investigate the recurrence

Neal reports this is the third consecutive occurrence.

Inspect the immediately preceding relevant closeout prompts/reports available in `AI-Logs`.

Do not conduct open-ended historical archaeology.

Bound this to the two preceding closeouts plus the current one.

For each:

- identify the required post-push verification;
- identify what the final report actually recorded;
- identify the same missing categories;
- state whether the failure pattern is genuinely the same.

If the prior files do not establish the pattern Neal remembers:

do not contradict Neal's manual report.

Instead state what repository evidence does and does not contain.

# Phase 6 - Repair the CURRENT Git closeout evidence

Without changing production/test source, establish the current Git facts.

Verify:

1. full current HEAD hash;
2. HEAD subject;
3. branch;
4. configured upstream;
5. local HEAD compared with `origin/master`;
6. whether the expected Pulsar closeout commit is current HEAD or otherwise identify it precisely;
7. whether the expected milestone files belong to that commit;
8. current staged state;
9. current tracked-worktree state;
10. current untracked files;
11. whether unrelated pre-existing content remains;
12. whether local Git evidence supports that the closeout commit was pushed to the configured upstream.

If remote state cannot be demonstrated from existing local tracking information and a bounded normal `git fetch origin` is safe under current project instructions:

perform one bounded normal fetch and verify the exact remote branch state.

Do not force anything.

Do not push during this verification phase.

Do not change remotes.

Do not reset.

# Important distinction about retrospective evidence

Do not rewrite history.

If the original closeout failed to capture a fact at the time, distinguish:

**verified retrospectively now**

from:

**recorded contemporaneously during the original closeout**.

For example, current `HEAD == origin/master` can establish present synchronization after a current fetch, but do not claim that this proves a particular post-push verification command was executed during the original closeout.

# Phase 7 - Repair the current closeout report

Update:

`AI-Logs/Reports/2026-12-13-production-pulsar-level17plus-final-closeout-report.md`

Add a clearly labeled section such as:

`### Retrospective Git closeout verification`

Record the missing facts now established:

- final/closeout commit full hash;
- subject;
- pushed branch/upstream;
- present verified remote relationship;
- current final Git status;
- staged/index state;
- tracked-worktree state;
- intentionally remaining unrelated/untracked content;
- whether these facts are retrospective verification.

Do not falsify the original report chronology.

Do not modify the already recorded:

- manual acceptance;
- 249/249 focused validation;
- 2711/2711 full validation;
- Release build result;
- `git diff --check` result;

unless evidence proves one of those entries inaccurate.

# Phase 8 - Harden `.github/copilot-instructions.md`

Because Neal reports this is the third consecutive omission, add a concise durable Git closeout gate to:

`.github/copilot-instructions.md`

Do not add a huge copy of this prompt.

Add a maintainable general rule applying to every future requested commit/push closeout.

The durable rule must establish:

## Commit/push closeout cannot end at `git push`

After any requested commit and push, the agent MUST execute a post-push verification block before declaring success.

At minimum it MUST obtain and record:

1. final full commit hash;
2. final commit subject;
3. current branch;
4. configured upstream;
5. concrete push result;
6. local HEAD vs upstream/remote-tracking relationship;
7. `git status --short --branch`;
8. staged/index state;
9. tracked-worktree state;
10. intentionally remaining untracked/unrelated files.

## Fail closed

A closeout report MUST NOT state or imply COMPLETE if any required post-push fact is missing.

If any fact cannot be obtained:

- classify closeout as PARTIAL or BLOCKED;
- state exactly which fact is missing;
- state why;
- preserve the repository;
- do not fabricate or infer success.

## Report-before-completion gate

Before its final user response, the agent must compare the generated closeout report against the required Git-closeout checklist.

If any required field is absent:

update the report before responding.

## Do not infer push success

Issuing `git push` is not itself sufficient evidence.

Record the actual command result and perform the required post-push relationship/status checks.

## Keep evidence classifications honest

Distinguish:

- push command succeeded;
- local remote-tracking ref matches HEAD;
- fresh fetch confirms remote state;
- externally verified GitHub state.

Do not treat these as interchangeable evidence unless the available command/tool evidence genuinely supports them.

# Scope of instruction maintenance

Make this durable rule concise.

Do not rewrite unrelated Copilot instructions.

Do not disturb existing:

- Windows security policy;
- bounded command/test policy;
- image-analysis policy;
- manual-acceptance authority;
- AI-Logs requirements;
- Git staging protection;
- commit/push authorization requirements.

Integrate the new gate into the existing Git/closeout section if one exists rather than creating duplicative competing rules.

# Phase 9 - Tests and validation

This task changes process documentation/reporting, not gameplay.

Do NOT rerun the 2711-test suite simply because the report is being repaired.

Do NOT rebuild the game unless production/test source unexpectedly changes.

Required validation is:

1. `git diff --check`;
2. inspect the exact diff of `.github/copilot-instructions.md`;
3. inspect the exact diff of the repaired closeout report;
4. verify no production source changed;
5. verify no test source changed;
6. verify no unrelated files were modified;
7. verify current Git state again after edits.

If production/test source changes for any reason:

STOP.

This task is no longer within scope.

# AI records for this process correction

Save this prompt according to current project AI-Logs conventions.

Create a paired investigation/process-correction report with an appropriate descriptive filename, for example:

`AI-Logs/Reports/2026-12-13-git-closeout-verification-process-correction-report.md`

Use the actual current date/naming convention if project instructions require otherwise.

The process-correction report must contain:

- problem statement;
- evidence inspected;
- three-closeout bounded recurrence comparison;
- compliance matrix;
- whether missing commands were executed or not, where provable;
- root cause or explicit statement that historical root cause cannot be proven;
- current retrospective Git verification;
- current closeout report repair;
- exact durable instruction change;
- validation performed;
- remaining uncertainty;
- Git status before any new commit;
- explicit manual acceptance status remains unchanged.

# Commit authorization for THIS process correction

Neal is authorizing the bounded process/documentation correction to be committed and pushed **only after**:

- investigation is complete;
- current closeout report is repaired;
- durable Copilot instructions are hardened;
- diff inspection passes;
- no production/test source changed;
- `git diff --check` passes.

Stage only:

- `.github/copilot-instructions.md`;
- the repaired production-Pulsar final closeout report, if tracked/current conventions permit;
- this investigation prompt;
- its paired process-correction report;
- any directly required documentation file created solely for this process correction.

Do not stage unrelated dirty/untracked files.

# Commit

Use an appropriately concise subject such as:

`Harden Git closeout verification`

Before commit:

- inspect staged file list;
- inspect staged diff;
- verify no production/test source is staged.

Then commit normally.

# Push

Push normally to the configured upstream.

Do not force-push.

Do not change remotes.

If push fails:

STOP.

Preserve the local commit and report the exact failure.

# CRITICAL: prove the new rule works in this very task

This process-correction closeout itself MUST obey the new Git closeout gate.

After pushing the process-correction commit, execute and record:

1. final full commit hash;
2. final commit subject;
3. current branch;
4. configured upstream;
5. exact push result;
6. local HEAD vs upstream/remote-tracking state;
7. `git status --short --branch`;
8. index/staged state;
9. tracked-worktree state;
10. intentionally remaining untracked/unrelated files.

If permitted and useful, perform a bounded fetch to verify the remote-tracking relationship.

Then update the process-correction report with those concrete values.

# Important report/commit sequencing issue

The final report cannot truthfully contain the hash of a commit that includes that exact final report content without creating a self-referential commit problem.

Therefore:

1. do NOT attempt an endless amend loop merely to embed a commit's own hash in the exact commit that contains the report;
2. record the process-correction commit hash and post-push verification in the appropriate final AI report using the repository's established non-self-referential reporting convention;
3. if that convention requires a follow-up documentation-only commit, perform at most one bounded follow-up commit and push;
4. record both hashes clearly;
5. do not keep amending commits to chase a self-referential hash.

If no established convention exists:

use a single bounded follow-up documentation-only commit for the final report update, push it normally, and then report the final HEAD/push/status directly in the terminal/final response without creating another report edit.

The workflow must terminate.

# Final response requirements

Do not merely say "fixed."

Report:

## Investigation

- whether missing commands were previously run or not, where provable;
- evidence-supported root cause;
- whether the preceding two closeouts show the same pattern.

## Current Pulsar closeout repair

- closeout commit hash;
- subject;
- verified branch/upstream relationship;
- current Git status;
- preserved unrelated/untracked content.

## Durable prevention

- exact nature of the new `.github/copilot-instructions.md` closeout gate.

## Process-correction commit/push

Provide:

- full commit hash;
- subject;
- exact push result;
- branch/upstream;
- post-push HEAD relationship;
- final `git status --short --branch`;
- index status;
- tracked-worktree status;
- remaining unrelated/untracked files.

Do not declare COMPLETE if one of those fields is missing.

# Stop conditions

This task is complete only when:

1. the current repository state is captured before modification;
2. the previous closeout prompt and report are compared directly;
3. available execution evidence is inspected;
4. executed-vs-omitted versus never-executed is determined where evidence permits;
5. uncertainty is explicitly preserved where it cannot be resolved;
6. the preceding two relevant closeouts are examined boundedly;
7. the current Pulsar Git closeout facts are retrospectively verified;
8. the current closeout report is repaired without falsifying chronology;
9. `.github/copilot-instructions.md` contains a durable fail-closed post-push verification gate;
10. the new rule requires report completeness before final completion;
11. no production/test source changes;
12. documentation diffs are inspected;
13. `git diff --check` passes;
14. process-correction AI prompt/report records are preserved;
15. only authorized process-correction files are staged;
16. process-correction commit succeeds;
17. normal push succeeds;
18. THIS task itself performs the required post-push verification;
19. THIS task's report/final response contains every required final Git field;
20. any deliberately remaining unrelated local content is explicitly identified.

If any required Git fact remains unavailable:

STOP as PARTIAL/BLOCKED.

Do not call the task complete.

TEMPEST-END-GIT-CLOSEOUT-VERIFICATION-PROCESS-CORRECTION-COMPLETE
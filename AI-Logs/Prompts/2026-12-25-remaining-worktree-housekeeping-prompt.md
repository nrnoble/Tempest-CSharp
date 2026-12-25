# Tempest C#: Remaining Worktree Cleanup and Repository Maintenance

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete user-provided token beginning with `TEMPEST-END-` appears on a line by itself and contains only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not appended agent context.

If the token is missing, incomplete, duplicated, or malformed, stop before any project or repository action and explain why.

## 1. Objective

Continue cleaning up the Tempest C# repository following successful closeout of:

1. Adaptive Test Player survival refinements.
2. Enemy-firing timing and diagnostics.

Both milestones are complete and committed.

This task concerns **remaining repository housekeeping**, not gameplay development.

Perform one bounded pass to:

- Resolve straightforward documentation changes.
- Reconcile the remaining `.gitignore` modification.
- Identify clearly disposable generated artifacts.
- Preserve historical and protected work.
- Commit and push independently accepted housekeeping changes when safe.
- Report any remaining work requiring Neal's decision.

Do not launch another broad investigation.

Do not reopen completed controller or enemy-firing work.

Do not attempt to make the worktree clean at the expense of preserving valuable files.

## 2. Starting repository state

The latest verified commit is:

`b3f8b6a10a5aad739dda4b88bc4a6fbb12a2ec8a`

Commit message:

`Finalize accepted enemy-firing timing and diagnostics`

The previous closeout confirmed:

- Branch: `master`.
- Upstream: `origin/master`.
- Local and remote synchronized.
- Git index empty.
- Remaining unrelated changes preserved.

Verify the current state before acting.

Read:

`AI-Logs/Reports/2026-12-25-post-closeout-worktree-reconciliation-report.md`

And:

`AI-Logs/Reports/2026-12-25-comprehensive-enemy-firing-timing-closeout-report.md`

Use these reports as the existing inventory.

Do not repeat their investigations.

## 3. Primary housekeeping candidates

### A. README Pulsar diagnostics

Review the remaining `README.md` changes concerning:

- `--modulation`
- `--sound-duration`

The earlier reconciliation classified these as documentation for previously accepted Pulsar diagnostic functionality.

Determine whether the changes accurately describe the existing implementation.

If they are correct and belong entirely to accepted functionality:

- Preserve their wording where appropriate.
- Correct only clear documentation inaccuracies.
- Include the relevant README hunks in the housekeeping commit.

Do not modify Pulsar audio implementation.

Do not reopen Pulsar timing or sound calibration.

Do not add new diagnostic options.

### B. Arcade-reference ignore rule

Review the remaining `.gitignore` change concerning:

`Reference/arcade/MBUCOD.V05.txt`

This is a protected local reference file.

Verify that the ignore rule:

- Correctly protects the intended local reference.
- Does not unintentionally ignore unrelated project files.
- Does not remove an already tracked file from Git.
- Does not expose local reference assets.

If the rule is correct, include only the relevant `.gitignore` hunk.

Do not modify, move, inspect for unrelated purposes, or delete the reference file itself.

### C. Headless Test Player design plan

Review the remaining changes in:

`Tempest Headless Test Player Design Plan.md`

Determine whether they are:

1. Accurate documentation of completed, accepted functionality.
2. Historical planning notes that should remain unchanged.
3. Unfinished proposals requiring separate decisions.

Commit only clearly accepted documentation.

Do not silently promote unfinished design ideas into implemented behavior.

Do not rewrite the entire plan.

If the file contains mixed changes that cannot be isolated safely, preserve it and report the remaining decision.

## 4. Remaining tracked source and test changes

Review the current tracked changes only enough to determine whether they belong to:

- Already committed accepted milestones.
- Historical experiments.
- Unfinished development.
- Unrelated work.

The previous reconciliation identified mixed changes in:

- `Program.cs`
- `DebugController.cs`
- `TempestGame.cs`
- Headless Player milestone tests.
- Related parser and diagnostic tests.

Do not assume these files should now be committed.

Compare relevant changed hunks with the recently completed commits.

If a change is clearly an already accepted omission, identify it.

Do not automatically commit source or test changes under this housekeeping authorization.

Do not introduce new gameplay changes.

Preserve uncertain source changes.

## 5. Historical and protected artifacts

Preserve:

- `CorrectedLevel7FiringTimingPilotTests.cs`
- Its two associated temporary-artifact test edits.
- Historical firing CSVs.
- Historical AI prompts and reports.
- MAME MCP configuration and plans.
- ROM and disassembly references.
- Recorded gameplay files.
- User data.
- Local audio assets.
- Historical headless diagnostic harnesses.

Do not reopen the completed enemy-firing pilot.

Do not stage or commit its protected temporary artifacts.

Do not delete historical files merely because they are untracked.

Do not indiscriminately stage the AI-Logs directory.

## 6. Generated test artifacts

Review:

`tests/Tempest.Game.Tests/TestResults/`

The previous reconciliation identified generated XML and dump files.

Determine whether these are reproducible test-host outputs.

However, **do not delete them automatically**.

Instead:

1. Identify their purpose.
2. Confirm whether they are ignored.
3. Determine whether they are referenced by any current investigation.
4. Recommend safe deletion or retention.

Neal has not authorized destructive cleanup of historical diagnostic evidence.

Preserve anything uncertain.

Do not perform broad filesystem cleanup.

## 7. Repository maintenance boundaries

This task authorizes:

- Narrow documentation corrections.
- Narrow `.gitignore` maintenance.
- Selective staging of clearly accepted housekeeping changes.
- One housekeeping commit and push when safe.

It does not authorize:

- Gameplay changes.
- Controller changes.
- Enemy-firing changes.
- Broad test refactoring.
- Deleting historical artifacts.
- Removing untracked source files.
- Reorganizing project directories.
- Rewriting Git history.
- Committing unfinished development.

Do not modify unrelated files merely to achieve a clean Git status.

## 8. Validation

For documentation and ignore-rule changes:

1. Inspect the exact diff.
2. Verify documentation against existing source where necessary.
3. Verify ignore-rule behavior.
4. Run `git diff --cached --check`.
5. Inspect the staged file list.

A Release build is not required for a documentation-only commit unless a concrete reason arises.

Do not run broad test suites.

Do not launch interactive gameplay.

Do not run headless campaign stress tests.

All potentially long operations must be bounded.

Follow existing Windows-security and stall self-stop instructions.

## 9. Selective staging

Stage only approved housekeeping changes.

Expected candidates:

- Relevant `README.md` hunks.
- Relevant `.gitignore` hunk.
- Accepted portions of the Headless Test Player design plan, if clearly established.
- Relevant concise maintenance documentation.
- The paired AI prompt/report for this task.

Use explicit file paths.

For mixed files, use selective patch staging.

Before committing:

- Inspect the exact staged diff.
- Confirm no source or gameplay changes are included.
- Confirm no unrelated historical artifacts are included.
- Run `git diff --cached --check`.

If staging cannot safely isolate the intended changes, preserve the work and report the limitation.

## 10. Commit and push

Neal authorizes one narrow repository-maintenance commit if the selected changes are verified as accepted housekeeping.

Suggested commit message:

`Reconcile accepted documentation and repository ignore rules`

After successful staging verification:

1. Commit the selected changes.
2. Push to the established upstream.
3. Verify the remote branch includes the commit.
4. Confirm the final index state.

Do not force-push.

Do not rebase or rewrite unrelated history.

If the push is rejected, stop and report the condition.

## 11. Final report

Save this prompt under:

`AI-Logs/Prompts`

Create one concise paired maintenance report under:

`AI-Logs/Reports`

Use matching descriptive date-prefixed filenames.

Report:

1. Starting HEAD and branch.
2. Documentation reviewed.
3. Ignore-rule verification.
4. Exact files or hunks changed.
5. Generated artifacts classified.
6. Files deliberately preserved.
7. Validation performed.
8. Commit hash, if created.
9. Push result, if performed.
10. Remote verification.
11. Remaining tracked and untracked work.
12. Decisions still requiring Neal's authorization.

Do not rewrite historical reports.

Keep reporting proportional.

## 12. Completion criteria

The task is complete when:

1. Remaining documentation candidates are reviewed.
2. Clearly accepted documentation changes are committed where safe.
3. The arcade-reference ignore rule is reconciled.
4. Historical and protected files remain preserved.
5. Generated test artifacts are classified without unauthorized deletion.
6. No gameplay or controller changes occur.
7. Any authorized housekeeping commit is selectively staged.
8. Staged whitespace verification passes.
9. Any commit is pushed and verified.
10. Remaining worktree changes are accurately reported.
11. No unrelated changes are discarded.
12. The maintenance report is complete.

Do not claim the worktree is clean unless Git confirms it.

Do not initiate another development milestone.

Stop after bounded housekeeping and reporting.

TEMPEST-END-REMAINING-WORKTREE-HOUSEKEEPING
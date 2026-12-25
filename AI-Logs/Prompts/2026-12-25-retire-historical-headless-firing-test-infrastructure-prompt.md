# Tempest C#: Retire Obsolete Historical Headless Firing-Test Infrastructure

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete user-provided token beginning with `TEMPEST-END-` appears on a line by itself and contains only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not appended agent context.

If the token is missing, incomplete, duplicated, or malformed, stop before any project or repository action and explain why.

## 1. Objective

Remove obsolete historical Headless firing-test infrastructure that is no longer required for current Tempest C# development or regression protection.

Neal has explicitly authorized this cleanup.

This authorization includes the previously protected firing-pilot test file and its two associated temporary-artifact edits.

The previous preservation decision for those specific items is superseded.

**This is a cleanup and repository-maintenance task, not gameplay development.**

Required workflow:

1. Identify the obsolete historical test dependency set.
2. Verify that current production and regression tests do not depend on it.
3. Remove obsolete test-only files and helpers.
4. Preserve current meaningful regression coverage.
5. Perform focused automated validation.
6. Selectively stage the cleanup.
7. Commit and push the verified cleanup.
8. Report the final repository state.

Complete these steps in one task when safe.

Do not stop after investigation merely to request another cleanup prompt.

## 2. Starting repository state

The latest verified commit is:

`83a260cc7ed9fbbecbfe56bc2ed417fc754d675a`

Commit message:

`Reconcile accepted documentation and repository ignore rules`

Branch:

`master`

Upstream:

`origin/master`

The previous reconciliation confirmed:

- Local and remote synchronized.
- Git index empty.
- Seven modified tracked source/test files.
- 211 intentionally preserved untracked entries.

Verify the actual current state before acting.

Read:

`AI-Logs/Reports/2026-12-25-final-source-test-worktree-reconciliation-report.md`

Use its seven-file classification as the starting inventory.

Do not repeat the entire historical investigation.

## 3. Explicit deletion authorization

Neal authorizes removal of obsolete historical Headless firing-test infrastructure.

This includes:

### A. Historical firing-pilot test

`CorrectedLevel7FiringTimingPilotTests.cs`

Delete this untracked historical test file after verifying its identity and location.

### B. Associated temporary-artifact edits

Remove the two previously protected temporary-artifact test edits associated with the completed firing pilot.

Identify the exact files and hunks before editing.

Do not assume that entire files should be deleted merely because they contain these edits.

Preserve unrelated test functionality in those files.

### C. Historical Headless firing-test infrastructure

Review the obsolete test-only dependency chain involving:

- `HeadlessLevel1PlayerTests.cs`
- `HeadlessPlayerMilestone3Tests.cs`
- `HeadlessPlayerMilestone4Tests.cs`
- `HeadlessPlayerMilestone5Tests.cs`
- `CrossLevelFiringTimingValidationTests.cs`

Remove historical firing-specific additions that are no longer required.

Where a file contains both current tests and obsolete historical helpers, remove only the obsolete portions.

Do not delete an entire tracked file unless its complete contents are obsolete and no current regression coverage depends on it.

### D. Exclusive helpers

Remove test-only helpers used exclusively by the retired historical infrastructure.

Do not remove shared helpers still used by current tests.

## 4. Preserve current regression protection

The following accepted behavior must remain protected:

- Shared 20 Hz enemy-firing cadence.
- Enemy firing governor.
- Enemy projectile behavior.
- Recording cadence metadata.
- Legacy playback fallback.
- Explicit CLI override precedence.
- Passive production firing telemetry.
- Adaptive Test Player survival behavior.
- Existing Pulsar cargo safety envelope.
- Existing movement and maneuver invariants.

Current focused tests already cover these systems.

Do not delete current regression tests merely because they involve enemy firing.

### Important distinction

Historical statistical experiments and CSV-generation tests may be retired.

Current behavioral correctness tests must remain.

If a historical test contains unique protection for an essential current invariant, preserve that coverage or migrate the smallest necessary assertion into an existing focused test.

Do not recreate a large historical harness.

## 5. Protect accepted production code

Do not modify:

- `EnemyFiringGovernor`
- Production enemy firing.
- Enemy projectile mechanics.
- Production RNG.
- Collision behavior.
- Recording/playback implementation.
- Adaptive controller strategy.
- Super Zapper.
- Pulsar behavior.
- Production telemetry.

No gameplay changes are authorized.

Do not recalibrate 20 Hz.

Do not reopen MAME comparisons.

Do not change accepted presentation behavior.

## 6. Preserve unrelated worktree changes

The previous reconciliation identified remaining changes involving:

- `DebugController.cs`
- `Program.cs`
- `DebugControllerTests.cs`
- Historical Headless milestone tests.

Some contain unrelated changes such as:

- `--ScoreSize` gameplay-file composition.
- Redundant `--lives` parsing cleanup.
- Explicit `boundedCampaign: false`.
- Comments and formatting.

Neal has decided not to pursue `--ScoreSize` recording/playback composition.

Do not implement or investigate that feature.

Do not remove unrelated modifications merely to make the worktree clean.

Preserve all unrelated tracked and untracked changes.

Do not reset, clean, or stash.

## 7. Historical artifacts

The cleanup authorization applies to obsolete test infrastructure.

It does not automatically authorize deletion of:

- Historical AI prompts and reports.
- Firing CSV datasets.
- Gameplay recordings.
- MAME MCP configuration.
- ROM or disassembly references.
- User data.
- Local audio assets.
- Generated TestResults dumps.
- TEMP/ diagnostic material.

Preserve these unless a file is specifically identified as an obsolete test-only helper within the authorized scope.

Do not perform broad directory cleanup.

Do not analyze unrelated images or frames.

## 8. Dependency verification

Before deleting anything:

1. Identify the exact historical test files and helpers.
2. Search for direct references within current source and tests.
3. Determine which references belong only to the retired test chain.
4. Identify any current tests that depend on shared helpers.
5. Confirm that removing the obsolete code will not break current test compilation.
6. Record the deletion boundary.

Keep this verification bounded.

Do not perform broad architecture research.

Do not inspect unrelated project assets.

### If a dependency is ambiguous

Preserve the ambiguous item.

Do not delete it merely because its name resembles historical infrastructure.

Continue with independently safe cleanup items.

## 9. Perform the cleanup

After dependency verification:

- Delete the explicitly authorized untracked firing-pilot test file.
- Remove its two associated temporary-artifact edits.
- Remove obsolete historical firing-test additions.
- Remove exclusively obsolete test-only helpers.
- Preserve shared test utilities.
- Preserve current regression coverage.

Use maintainable, minimal edits.

Do not replace obsolete tests with new experimental frameworks.

Do not modify production gameplay.

## 10. Focused validation

Run:

### A. Fresh Release build

Verify that the project builds successfully.

### B. Focused regression tests

Run relevant current tests covering:

- Enemy firing governor.
- Enemy firing cadence.
- Recording and playback.
- CLI firing-rate handling.
- Current adaptive controller behavior.
- Relevant cargo and projectile lifecycle behavior.

### C. Dependency verification

Confirm that no remaining current source or test references deleted helpers.

### D. Git whitespace verification

Run:

`git diff --check`

And after staging:

`git diff --cached --check`

Do not run broad solution suites.

Do not run another 50-death stress test.

Do not launch interactive gameplay.

Use explicit timeouts for long operations.

Follow existing Windows-security and stall self-stop instructions.

## 11. Selective staging

Stage only:

1. Authorized historical test deletions.
2. Authorized removal of obsolete test-only hunks.
3. Narrowly necessary focused test maintenance.
4. Relevant documentation identifying the retired historical infrastructure.
5. The paired AI prompt/report for this cleanup.

Do not stage unrelated parser, Program, or production changes.

Do not stage unrelated historical datasets.

Inspect the exact staged diff.

Confirm that no accepted current regression test was unintentionally removed.

Confirm that unrelated worktree contents remain preserved.

## 12. Commit and push

Neal explicitly authorizes one cleanup commit for this retired historical test infrastructure.

Suggested commit message:

`Retire obsolete headless enemy-firing test infrastructure`

After validation:

1. Inspect the staged file list.
2. Inspect the staged diff.
3. Confirm no unrelated changes are included.
4. Run staged whitespace verification.
5. Create the commit.
6. Push to the established upstream.
7. Verify the remote result.

Do not force-push.

Do not rebase or rewrite history.

If staging or validation is unsafe, stop and report the blocker.

Do not commit a partially broken test project.

## 13. Reporting

Save this prompt under:

`AI-Logs/Prompts`

Create one concise paired cleanup report under:

`AI-Logs/Reports`

Use matching descriptive date-prefixed filenames.

Do not rewrite historical reports.

Report:

1. Starting HEAD and branch.
2. Exact historical files deleted.
3. Exact test-only hunks removed.
4. Shared helpers preserved.
5. Current regression tests retained.
6. Release build result.
7. Focused test results.
8. Git whitespace checks.
9. Exact committed file list.
10. Commit hash.
11. Push result.
12. Remote verification.
13. Remaining tracked modifications.
14. Remaining untracked files.
15. Any preserved ambiguous historical items.

Do not create separate reports for each removed file.

## 14. Completion criteria

The cleanup is complete when:

1. The authorized firing-pilot test file is removed.
2. Its two associated temporary-artifact edits are removed.
3. Obsolete historical Headless firing-test infrastructure is retired.
4. Current regression protection remains intact.
5. Production gameplay remains unchanged.
6. The Release build succeeds.
7. Relevant focused tests pass.
8. No current references to deleted helpers remain.
9. Unrelated worktree changes remain preserved.
10. The exact staged cleanup is verified.
11. One cleanup commit is created.
12. The commit is pushed successfully.
13. Remote state is verified.
14. The cleanup report is complete.

If a genuine dependency prevents safe deletion, preserve that item and report the exact limitation.

Do not broaden the task into gameplay development.

Stop after the authorized cleanup and GitHub closeout.

TEMPEST-END-RETIRE-HISTORICAL-HEADLESS-FIRING-TESTS
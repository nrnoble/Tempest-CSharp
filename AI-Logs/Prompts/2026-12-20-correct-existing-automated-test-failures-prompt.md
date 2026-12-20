# Tempest C#: Correct 23 Existing Automated Test Failures

**Task type:** Focused test-maintenance implementation and automated validation.

**Objective:** Correct the 23 existing automated test failures identified by the completed investigation, restoring a green Release test suite without modifying accepted production behavior or weakening meaningful regression coverage.

**Scope:** Test fixtures, test harnesses, test expectations, and necessary test-only utilities.

Do not perform Git closeout.

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete token beginning with `TEMPEST-` appears on a line by itself.

The token must begin with `TEMPEST-END-` and contain only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not appended agent context.

If the check fails, stop before any project or repository action and explain why.

## 1. Investigation authority

Use the completed report:

`AI-Logs/Reports/2026-12-20-current-automated-test-failure-investigation-report.md`

Read the report before making changes.

It establishes the current failure baseline:

- 3,027 passed.
- 23 failed.
- 0 skipped.
- 3,050 total tests.

The full Release suite completed in approximately 24 seconds.

No build, security, timeout, or test-host failure occurred.

The investigation identified four failure categories:

Category | Failures

Cadence-sensitive deterministic fixtures | 16

Invalid A/B configuration | 1

Obsolete Level 200 HUD expectation | 1

Protected output-file collisions | 5

**Total** | **23**

The investigation found no established production defect.

Do not repeat the broad investigation.

Use the report's detailed failure inventory and recommendations as the starting point.

## 2. Accepted production baseline

The production enemy-firing cadence is **20 Hz**.

This is Neal's manually accepted project translation.

The former 27.34375 Hz cadence may be used explicitly by historical deterministic test fixtures, but it must not replace the accepted production default.

Preserve:

- Production Levels 1–99.
- Accepted enemy behavior.
- Enemy identity and lifecycle rules.
- Tanker cargo behavior.
- Death and reconstruction.
- Production firing cadence.
- Headless Test Player behavior.
- Recorded gameplay and playback.
- Starting-level selection.
- Starting-level completion bonuses.
- Score behavior.
- Leaderboard.
- Attract mode.
- Global F9/F10.
- Diagnostic Level 200 behavior.

Do not modify production gameplay to satisfy obsolete tests.

## 3. Starting repository safety

Before changing anything:

1. Record current branch and HEAD.
2. Inspect upstream tracking.
3. Inspect tracked and untracked worktree changes.
4. Inspect the Git index.
5. Identify files already modified before this task.

The repository may contain substantial unrelated work.

Preserve all existing modifications.

Do not:

- Reset or clean the repository.
- Change branches.
- Create additional worktrees.
- Delete existing test artifacts.
- Overwrite user recordings.
- Stage files.
- Commit.
- Push.

Do not treat unrelated open VS Code files as task instructions.

## 4. Correction A: Five protected output-file collisions

The investigation identified five tests that attempt to create artifacts at fixed paths where files already exist.

Affected groups:

- CorrectedLevel7FiringTimingPilotTests: 2 failures.
- HeadlessPlayerMilestone5Tests: 3 failures.

The existing refusal to overwrite protected artifacts is correct.

**Preserve that protection.**

### Required correction

Make these tests repeatable without overwriting historical artifacts.

Prefer:

- Per-test temporary output directories.
- Unique test-owned filenames.
- Test-owned cleanup limited to those temporary directories.
- Explicit read-only access to accepted historical artifacts when required.

Where a test's purpose is specifically to generate permanent historical artifacts, separate that generation workflow from ordinary regression testing and retain equivalent repeatable validation.

### Restrictions

Do not:

- Delete existing AI-Log CSV files.
- Delete existing UserData recordings.
- Overwrite accepted recordings.
- Regenerate historical artifacts.
- Change recorded gameplay content.
- Disable collision protection.
- Skip the tests merely because files exist.

### Validation

Verify:

1. All five affected tests can run repeatedly.
2. Generated scratch files are isolated.
3. Existing protected artifacts remain unchanged.
4. Replay and recording assertions remain meaningful.
5. Test cleanup cannot delete unrelated user material.

Do not weaken the tests to achieve repeatability.

## 5. Correction B: Sixteen cadence-sensitive fixtures

The investigation identified 16 deterministic tests whose historical checkpoints were established using the former 27.34375 Hz firing cadence.

The accepted production default is now 20 Hz.

Changing firing opportunities can alter the random-number stream and subsequent deterministic game states.

This can invalidate fixture setup without establishing a production defect.

### Required approach

For each of the 16 tests listed in the investigation:

1. Identify the behavior the test is intended to validate.
2. Determine whether its assertion depends on historical deterministic setup.
3. Identify where the fixture implicitly inherits the production firing default.
4. Correct the fixture without weakening its intended invariant.
5. Preserve the original assertion whenever it remains valid under the corrected setup.

### Historical fixture cadence

When the test validates mechanics independent of the production firing cadence, explicitly configure:

`enemyFiringOpportunityHz: 27.34375`

Use the actual existing configuration API and naming conventions.

This should restore the historical deterministic setup without changing production behavior.

### Important distinction

Do not blindly apply 27.34375 Hz to every failing test.

If a test is intended to verify current production behavior, it must continue using 20 Hz.

For such tests, establish correct current expectations from the accepted behavior rather than forcing historical timing.

### Preserve regression coverage

The following mechanics must remain meaningfully tested:

- Original enemy identity.
- Tanker cargo ownership.
- Enemy conversion.
- Death and reconstruction.
- Completion obligations.
- Flipper movement.
- Projectile attribution.
- Enemy firing.
- Life reset.
- Headless telemetry.
- Level 200 diagnostic behavior.

Do not remove assertions, replace them with trivial checks, or broaden tolerances merely to make tests pass.

### Level 200 qualification

The investigation identified one remaining uncertainty involving the repeated death/reconstruction fixture.

First try the justified fixture correction.

If the test still fails:

1. Run only that test.
2. Identify the first relevant divergence.
3. Determine whether the failure is fixture-related or suggests a production defect.
4. Report the evidence.

Do not launch a broad Level 200 investigation.

Do not modify production code without separate authorization.

## 6. Correction C: Invalid A/B comparison

The failing test is:

`HeadlessPlayerMilestone4Tests.GeneratedSeedSetCanBePairedAcrossABVariants`

The investigation found that both A/B variants currently resolve to 20 Hz.

This makes the comparison invalid.

### Required correction

Configure both variants explicitly:

- Variant A: 27.34375 Hz.
- Variant B: 20 Hz.

Preserve:

- Existing seed pairing.
- Scenario construction.
- Comparison semantics.
- Assertions that the configurations differ.

Do not change the production default.

Do not alter the A/B runner to accept identical configurations.

### Validation

Verify:

1. Both variants use their intended cadence.
2. The generated seeds remain paired.
3. The configurations are genuinely different.
4. Existing comparison safeguards remain active.

## 7. Correction D: Level 200 HUD expectation

The failing test is:

`Level200PulsarDiagnosticTests.ConfigurationReusesLevel17ArenaAndPulsarBaseline`

The test expects:

`"00"`

The accepted production formatter returns:

`"0"`

The investigation established that the current formatter intentionally uses ordinary decimal formatting after applying the two-position level mapping.

### Required correction

Update the obsolete test expectation to:

`"0"`

Do not modify production HUD formatting.

Preserve the remaining Level 200 assertions.

Run the relevant HUD formatting tests to verify consistency.

## 8. Focused validation

After implementing the corrections, run the affected tests in focused groups.

### Group A

Five artifact-collision tests.

Verify repeatability and preservation of existing artifacts.

### Group B

Sixteen cadence-sensitive fixtures.

Verify the intended lifecycle, identity, movement, reconstruction, and telemetry assertions.

### Group C

A/B comparison tests.

Verify explicitly distinct configurations.

### Group D

Level 200 HUD tests.

Verify accepted formatting.

Use bounded test commands with explicit VSTest hang timeouts.

Avoid unnecessary repeated test runs.

Do not run the full solution suite between individual corrections.

## 9. Final full Release validation

Because the explicit objective is to restore a green full-suite baseline, **one final full Release test run is authorized and required**.

Run it after focused corrections have passed.

Use:

`TempestCSharp.slnx`

Configuration:

`Release`

Use:

- Explicit VSTest hang timeout.
- Explicit overall process-duration bound.
- Failure-focused output.
- A test-results location that does not overwrite protected artifacts.

The previous complete suite took approximately 24 seconds.

Allow a reasonable safety margin, but do not wait indefinitely if execution stalls.

### Expected result

The previous baseline contained 3,050 tests.

The objective is:

**All applicable tests passing, with no unresolved failures.**

The final count may differ if test maintenance legitimately restructures test cases.

Do not claim success based only on the previous count.

### If failures remain

Do not automatically launch another broad investigation.

For any remaining failure:

1. Identify the exact test.
2. Determine whether it belongs to one of the four established groups.
3. Perform at most one additional narrowly targeted diagnostic run if necessary.
4. Report the remaining issue.
5. Stop if resolution requires production changes or a new investigation.

Do not enter repeated correction/test loops.

A failed, blocked, canceled, or timed-out test run must never be reported as passed.

## 10. Windows security and execution safeguards

Follow the project's existing Windows-security and stall self-stop instructions.

If Windows Application Control, Smart App Control, or similar security blocks a generated executable or DLL:

- Do not weaken security.
- Do not attempt bypasses.
- Do not retry the same blocked artifact repeatedly.
- Do not substitute stale binaries.
- Do not claim blocked validation passed.

A materially different safe validation route may be attempted when justified.

If required validation remains blocked, stop and report:

- Exact command.
- Blocked artifact.
- Error.
- Completed work.
- Remaining validation.
- Required Neal handoff.

All potentially long-running operations must be bounded.

## 11. Production-code restrictions

**This is a test-maintenance milestone.**

Do not modify:

- Production enemy-firing defaults.
- Production gameplay mechanics.
- Enemy movement.
- Enemy lifecycle.
- Death/reconstruction.
- Level configurations.
- Test Player strategy.
- Production telemetry behavior.
- ScoreSystem.
- Leaderboard.
- Starting-level selection.
- Attract mode.
- Rendering.
- MAME MCP.

Do not add gameplay functionality.

If a test exposes a genuine production defect, report it rather than fixing it during this task.

## 12. Documentation and reporting

Save the substantive prompt under:

`AI-Logs/Prompts`

Create one concise, date-prefixed implementation report under:

`AI-Logs/Reports`

Do not modify historical reports.

The report should include:

### A. Corrections

- Files changed.
- Artifact-isolation changes.
- Cadence-fixture corrections.
- A/B configuration correction.
- Level 200 HUD expectation correction.

### B. Regression safeguards

Explain how the corrections preserve meaningful assertions.

Identify any test whose purpose or setup required adjustment.

### C. Validation

Report:

- Focused test results.
- Final full Release suite results.
- Total passed, failed, and skipped.
- Any remaining failures.
- Build or environmental limitations.
- `git diff --check` result.

### D. Repository state

Report:

- Starting and ending HEAD.
- Changed files.
- Confirmation that unrelated work was preserved.
- Confirmation that no staging, commit, or push occurred.

### E. Remaining issues

List only unresolved issues that materially affect the objective.

Do not create a broad future-work backlog.

## 13. Completion criteria

The milestone is complete when:

1. The five artifact-collision tests are repeatable.
2. Protected historical artifacts remain unchanged.
3. The 16 cadence-sensitive fixtures preserve their intended assertions.
4. The A/B comparison uses genuinely different configurations.
5. The Level 200 HUD expectation matches accepted formatting.
6. Focused tests pass.
7. The full Release test suite passes.
8. No accepted production behavior changes.
9. No unrelated worktree changes are introduced.
10. A concise implementation report is saved.

If all tests cannot be restored without changing production behavior, report the remaining failures and stop.

Do not weaken regression coverage to force a green result.

Do not launch the interactive game.

Do not stage, commit, or push.

Stop after implementation, validation, and reporting.

TEMPEST-END-AUTOMATED-TEST-SUITE-MAINTENANCE
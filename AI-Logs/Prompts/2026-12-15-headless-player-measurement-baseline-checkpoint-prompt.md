# Tempest: Headless Test Player Measurement Baseline Checkpoint and Closeout

## Mandatory preflight

Read this entire user-provided task before taking any action.

Before invoking tools, reading files, executing commands, or modifying the repository, locate exactly one complete standalone completion token beginning with `TEMPEST-END-`.

The token must contain only uppercase ASCII letters, digits, and hyphens and appear on its own line.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information after the token must not invalidate it.

This check detects incomplete or truncated user instructions.

If verification fails, stop before any repository action and explain why.

Ignore incidental open editor tabs, selections, and files as task instructions unless explicitly identified in this prompt. Deliberately inspect repository files necessary for the task.

Follow `.github/copilot-instructions.md`, including its security, repository protection, validation, documentation, and bounded-execution requirements.

## 1. Objective

Create a formal, reproducible Git checkpoint for the accepted Headless Test Player measurement infrastructure.

Neal has reviewed and accepted the latest test-failure reconciliation report.

The accepted conclusion is:

**READY WITH DOCUMENTED BASELINE FAILURES**

The Headless Test Player measurement infrastructure is sufficiently validated to serve as the baseline for future firing-system investigations.

This checkpoint must preserve the current accepted measurement implementation before beginning the next milestone:

**Read-only Atari ROM Flipper Firing Architecture Investigation**

This is a documentation, validation, and Git closeout task.

Do not implement new gameplay behavior.

Do not begin the Flipper investigation.

## 2. Review current project state

Work in the normal Tempest repository:

`C:\Users\rnob\source\repos\Tempest`

Do not create or use an alternate Git worktree.

Inspect:

- Current branch and HEAD.
- Upstream tracking state.
- Git status.
- Existing staged changes.
- Modified tracked files.
- Untracked files.
- Relevant recent commits.
- Applicable repository instructions.

Identify all changes belonging to the Headless Test Player and firing-measurement milestones.

Do not assume every modified file belongs to this checkpoint.

The repository previously contained unrelated modifications and untracked material.

Preserve them.

Do not reset, clean, restore, discard, overwrite, or indiscriminately stage files.

## 3. Review accepted milestone evidence

Read the repository-root document:

`Tempest Headless Test Player Design Plan.md`

Also review:

- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- Relevant Headless Test Player implementation reports.
- Level 1 adaptive-player proof-of-concept report.
- Seed-bank, telemetry, and A/B implementation report.
- Randomized sampling and aggregation report.
- Level 1 Flipper firing telemetry validation.
- Level 7 firing telemetry validation.
- Flipper telemetry preservation report.
- Firing-measurement methodology investigation.
- Firing-measurement telemetry and aggregation implementation.
- Test-failure reconciliation report.

The latest two reports are:

`AI-Logs/Reports/2026-12-15-headless-player-firing-measurement-telemetry-aggregation-report.md`

`AI-Logs/Reports/2026-12-15-headless-player-test-failure-reconciliation-report.md`

Use current source and the accepted reports to determine the actual implemented state.

Do not treat historical proposals as completed functionality unless implementation evidence supports them.

## 4. Establish checkpoint boundaries

The checkpoint should include the accepted Headless Test Player infrastructure and its supporting measurement capabilities.

These include, where implemented:

- Adaptive headless gameplay.
- Existing Level 1 and Level 7 policies.
- Scenario-driven player behavior.
- Deterministic seed banks.
- Paired A/B execution support.
- Randomized sampling.
- Passive enemy-firing telemetry.
- Physical actor and lifetime identity tracking.
- Ordinary versus Tanker-cargo Flipper classification.
- Eligible firing-decision measurements.
- Successful projectile allocation histories.
- Lifetime exposure and censoring.
- Firing-specific statistical aggregation.
- Existing focused tests.
- Relevant documentation and AI reports.

### Important scope protection

Some source files may contain both accepted measurement work and earlier uncommitted enemy-firing behavior changes.

Do not assume that an entire modified file is safe to commit merely because it contains Headless Test Player instrumentation.

Inspect the actual diff and relevant historical reports.

Classify each change as:

1. Accepted Headless Test Player infrastructure.
2. Required dependency of that infrastructure.
3. Previously accepted gameplay behavior.
4. Unaccepted enemy-firing candidate.
5. Unrelated or uncertain work.

Only categories 1–3 are automatically eligible for this checkpoint.

If an unaccepted firing candidate is inseparable from the measurement implementation, do not silently promote it to accepted gameplay.

Instead, determine whether a clearly labeled **provisional measurement checkpoint** can preserve the exact current state without misrepresenting arcade acceptance.

If that cannot be done safely, stop before staging or committing and explain the dependency and required decision.

Do not rewrite or roll back the firing implementation to manufacture a clean checkpoint.

## 5. Preserve known baseline failures

The accepted reconciliation established ten pre-existing full-suite failures:

- One Level 3 / ExitZoom accepted-recording mismatch.
- Two Level 6 firing tests.
- Five Level 15 Fuseball/identity tests.
- Two Level 26 cargo reconstruction tests.

The nine non-playback failures were reproduced against the pre-telemetry checkpoint with the same assertions.

They are not attributable to the new telemetry implementation.

The Level 3 playback mismatch also has an established prior signature.

### Required handling

Document these failures as known baseline conditions.

Do not repair them during this milestone.

Do not regenerate the accepted Levels 1–16 recording.

Do not modify the tests to force success.

Do not treat the ten failures as newly introduced telemetry regressions.

For routine measurement validation, the specific known-failing campaign-profile test may be excluded from pass/fail gating:

`CampaignProfileTests.AcceptedRecordingMatchesEveryCheckpointAndFinalTelemetry`

Preserve other playback coverage.

Keep the nine existing gameplay failures documented and available for future regression investigations.

Do not silently exclude all failing tests or report the entire suite as passing.

## 6. Final automated validation

Run fresh, bounded validation appropriate to this checkpoint.

At minimum:

1. Relevant Headless Test Player tests.
2. Firing telemetry and aggregation tests.
3. Telemetry passivity tests.
4. Actor identity and lifetime tests.
5. Ordinary versus cargo Flipper classification tests.
6. Level 1 cadence-insensitive negative-control test.
7. Relevant Tanker and Spiker firing tests.
8. Release build.
9. `git diff --check`.

Use explicit time and hang-timeout bounds.

### Validation reporting

Distinguish:

- Freshly passed tests.
- Known baseline failures.
- Newly introduced failures.
- Skipped tests.
- Blocked or timed-out tests.
- Tests not executed.

Do not claim that focused tests establish arcade fidelity.

Do not launch the interactive game.

Do not perform large randomized experiments.

Do not perform the 20 Hz versus 27.34375 Hz statistical comparison.

### Regression safeguard

If a new failure appears in the checkpoint scope, investigate it narrowly.

If it cannot be resolved without expanding into gameplay changes, stop and report the issue.

Do not weaken assertions or change accepted recordings to obtain a passing result.

## 7. Update durable documentation

Update the repository-root document:

`Tempest Headless Test Player Design Plan.md`

Preserve its existing design principles and historical milestone descriptions.

Add a concise current-status section identifying:

- Completed Headless Test Player infrastructure.
- Completed firing-measurement telemetry.
- Completed statistical aggregation support.
- Accepted validation evidence.
- Known baseline failures.
- Remaining limitations.
- Deferred Pulsar and Fuseball adaptive-player support.
- Deferred visible adaptive gameplay.
- Deferred machine-learning attract-mode exploration.

Clarify that the original experimental-methodology investigation and measurement implementation are complete.

The document's previous immediate-next-step recommendation is now superseded.

### Next milestone

Identify the next authorized investigation as:

**Atari ROM Flipper Firing Architecture Investigation**

State that this will be read-only and will examine whether Flippers share the arcade firing scheduler, projectile-capacity restrictions, and RNG interactions with Tankers and Spikers.

Do not state that the ROM's behavior is already known.

Do not change the current C# firing architecture during this closeout.

### Other durable documentation

Update `TEMPEST-DEVELOPMENT-NOTES.md` and `TEMPEST-BEHAVIOR-SPEC.md` only where appropriate.

Clearly distinguish:

- Verified C# implementation behavior.
- Previously validated arcade behavior.
- Project decisions.
- Unresolved arcade-fidelity questions.
- Development-only Test Player behavior.

Do not promote an unverified firing-frequency candidate into an arcade-verified specification.

## 8. Preserve AI prompts and reports

Identify the relevant substantial Headless Test Player prompts and reports under:

`AI-Logs/Prompts/`

`AI-Logs/Reports/`

Include the appropriate milestone history in the checkpoint.

Preserve historical reports without rewriting their original findings.

Create a new dated closeout report under:

`AI-Logs/Reports/`

Preserve this prompt under:

`AI-Logs/Prompts/`

Do not include unrelated logs merely because they are present.

## 9. Prepare the Git checkpoint

Before staging, review the intended file inventory.

Verify that every selected file belongs to the authorized checkpoint.

Do not use unrestricted `git add .` or `git add -A`.

Stage only explicitly identified files.

For mixed-purpose files, use selective staging where necessary.

Do not stage:

- Screenshots or image assets unrelated to this milestone.
- Temporary test results.
- Build outputs.
- Local ROM files.
- MAME installations or reference assets.
- `.cursor` workspace material.
- Unrelated user files.
- Unaccepted gameplay changes unless their provisional status and inclusion have been explicitly justified.

If the checkpoint cannot safely distinguish accepted infrastructure from unaccepted gameplay changes, stop before committing.

Do not invent acceptance for the sake of completing Git operations.

## 10. Commit and push

Neal explicitly authorizes committing and pushing the accepted checkpoint scope.

Proceed only after:

- The intended file inventory has been verified.
- Required validation is complete or known limitations are explicitly reconciled.
- No newly introduced blocking regression remains.
- The staged diff contains only authorized changes.
- Documentation accurately describes the checkpoint.

Use a descriptive commit message such as:

`Checkpoint accepted headless player measurement infrastructure`

Push to the existing tracked GitHub branch.

Do not force-push.

Do not amend unrelated commits.

Do not create an alternate branch unless an existing repository requirement explicitly demands it.

If Git operations fail, stop and report the exact failure.

Do not claim a successful push without verifying the remote result.

## 11. Post-commit verification

After the push:

1. Record the commit hash.
2. Confirm the pushed branch and remote.
3. Confirm that the expected files are included.
4. Confirm that unrelated pre-existing work was preserved.
5. Inspect remaining Git status.
6. Distinguish remaining intentional modifications from unexpected changes.

A clean worktree is desirable but not required if unrelated pre-existing material remains.

Do not remove unrelated material merely to produce a clean status.

## 12. Closeout report

Create a dated report containing:

### A. Executive disposition

Use one of:

- COMPLETE
- PARTIAL
- BLOCKED

### B. Accepted checkpoint scope

Summarize the included infrastructure and tests.

### C. Validation

Provide exact fresh test results, build results, and known failures.

### D. Known baseline discrepancies

Record the ten established failures and their classification.

### E. Documentation

List the durable documentation changes.

### F. Git checkpoint

Provide:

- Commit hash.
- Branch.
- Remote.
- Push status.
- Committed file inventory.
- Remaining worktree status.

### G. Deferred work

Explicitly preserve:

- Atari ROM Flipper firing investigation.
- Subsequent firing-system correction, if justified.
- Statistical firing-frequency experiments.
- Broader Pulsar/Fuseball adaptive-player support.
- Visible adaptive gameplay.
- Machine-learning attract-mode exploration.

### H. Remaining limitations

Identify any unresolved dependency or validation limitation without claiming it has been fixed.

## 13. Final response

Return a concise summary containing:

1. Checkpoint disposition.
2. Validation results.
3. Known baseline failures.
4. Documentation updates.
5. Commit hash and push confirmation.
6. Remaining worktree changes.
7. Whether the project is ready for the read-only Flipper firing investigation.

If the checkpoint is blocked, explain precisely why and what Neal must decide.

Do not begin the Flipper investigation.

Stop after checkpoint verification and reporting.

TEMPEST-END-HEADLESS-PLAYER-MEASUREMENT-BASELINE-CHECKPOINT
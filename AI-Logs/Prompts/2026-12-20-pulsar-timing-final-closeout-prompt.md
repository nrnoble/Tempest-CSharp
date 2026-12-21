# Tempest C#: Pulsar Timing Correction Final Closeout

**Task:** Streamlined documentation, selective Git staging, commit, push, and final verification.

**Objective:** Formally close out the completed and manually accepted Pulsar timing correction for production Levels 33–99.

This is an administrative closeout.

Do not implement additional functionality or reopen the timing investigation.

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete token beginning with `TEMPEST-` appears on a line by itself.

The token must begin with `TEMPEST-END-` and contain only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not appended agent context.

If the check fails, stop before any project action and explain why.

## 1. Accepted milestone

Read the existing implementation report:

`AI-Logs/Reports/2026-12-20-pulsar-timing-correction-implementation-report.md`

Also use the completed investigation report as necessary:

`AI-Logs/Reports/2026-12-20-pulsar-timing-root-cause-investigation-report.md`

The Pulsar timing correction is implemented and automated validation passed.

### Completed validation

- New Pulsar timing tests: 27 passed.
- Existing Pulsar/lifecycle tests: 446 passed.
- Affected production-level tests: 64 passed.
- Total focused tests: **537 passed, 0 failed**.
- Fresh non-incremental Release build: PASS.
- Build warnings: 0.
- Build errors: 0.
- Git diff integrity: PASS.

Do not repeat the full solution suite without a concrete technical reason.

### Neal's manual acceptance

Neal subsequently tested the corrected gameplay.

His findings:

- Pulsar timing has significantly improved.
- Higher levels are now playable.
- Previously, Levels 65 and above were effectively impossible without invincibility.
- The correction removes that excessive difficulty.
- The original arcade's higher levels remain extremely difficult, making precise subjective timing comparisons unreliable.
- Exact elapsed-time equivalence with MAME has not been established.

**MANUAL ACCEPTANCE: PASS.**

This supersedes the implementation report's earlier PENDING status.

No additional gameplay testing is required for closeout.

## 2. Accepted technical implementation

The correction replaces the legacy production Pulsar phase/countdown mechanism on Levels 33–99 with a centralized ROM-informed oscillator.

Preserve:

- Signed accumulator initialized to $FF/-1.
- Direction reversal at the ROM-derived positive and negative boundaries.
- Level-dependent pulse beats.
- Fractional/fixed-point ROM-pass translation.
- Deterministic 60 Hz simulation.
- Destructive state derived from oscillator state.
- Existing collision and damage behavior.

### Production timing ranges

Levels | Pulse beat

33–48 | $04

49–64 | $06

65–99 | $08

The legacy independent 39-tick destructive countdown must remain non-authoritative for these corrected production levels.

### Nominal timing

For Levels 65–99:

- Complete cycle: approximately 731.429 ms.
- Destructive phase: approximately 109.714 ms.
- Safe interval: approximately 621.714 ms.
- Destructive duty: approximately 15%.

These values are a ROM-derived project translation using the nominal 27.34375 Hz state-update cadence.

They are not direct MAME measurements.

Do not claim exact measured arcade equivalence.

## 3. Preserve accepted unaffected behavior

The following remain unchanged:

### Levels 17–32

- Configured 120-update cycle.
- 16-update destructive phase.
- Existing accepted production timing.

### Diagnostic Level 200

- Configured 120/16 timing.
- Existing audio preparation.
- Existing diagnostic overrides.
- Existing synchronized Pulsar behavior.
- Existing death/reconstruction behavior.

### Other gameplay

Preserve:

- Pulsar counts and enemy supply.
- Pulsar collision and damage.
- Blaster movement.
- Enemy admission.
- Super Zapper.
- Tanker cargo.
- Enemy reconstruction.
- Other enemy timing.
- Recorded gameplay.
- Attract mode.
- Leaderboard.
- Bonus-life configuration.

Do not introduce new gameplay behavior during closeout.

## 4. Separate newly discovered bonus-life bug

Neal discovered an unrelated bug after accepting the Pulsar correction.

### Bug

Starting-level completion bonus points incorrectly contribute to bonus-life threshold calculations.

Example:

- Starting lives: 3.
- Starting-level completion bonus: 600,000 points.
- Bonus-life interval: 20,000 points.
- Incorrect result: 30 additional lives.

### Correct expected behavior

- Ordinary gameplay points award bonus lives immediately when reaching or exceeding configured thresholds.
- Ordinary gameplay scoring during the selected starting level remains eligible.
- Starting-level completion bonus points increase the score but award no bonus lives.
- Existing earned lives remain unchanged.
- After the completion bonus, ordinary gameplay resumes awarding lives at the next threshold strictly above the resulting score.
- Thresholds skipped by the completion bonus must never be awarded retroactively.

For example, if the completion bonus raises the score to exactly 620,000 with a 20,000-point interval, the next eligible threshold is 640,000.

**This bug is explicitly outside the Pulsar closeout scope.**

Do not:

- Investigate it.
- Modify ScoreSystem.
- Modify bonus-life tests.
- Change bonus-life behavior.
- Attempt to fix it during this closeout.
- Treat it as a Pulsar regression.

Record it briefly as a known, separately deferred issue in the development notes.

Do not alter the existing accepted bonus-life specification during this Pulsar closeout. Its correction will be handled in the separate bug-fix milestone.

The known bug is not a blocker for committing the accepted Pulsar correction.

## 5. Starting repository safety

Before making changes:

1. Record current branch and HEAD.
2. Identify configured upstream.
3. Inspect tracked modifications.
4. Inspect untracked files.
5. Inspect the Git index.
6. Identify Pulsar-specific changes.
7. Identify unrelated pre-existing changes.

The repository contains unrelated work.

Preserve it.

Do not reset, clean, stash, delete, or overwrite unrelated files.

Do not create another worktree.

Do not treat unrelated files merely open in VS Code as task input.

### Completed enemy-firing pilot

The untracked `CorrectedLevel7FiringTimingPilotTests.cs` belongs to completed enemy-firing timing work.

Neal has explicitly decided that this file and its two uncommitted temporary-artifact test edits are not a concern.

Do not reopen that issue.

Do not stage or modify the file.

Do not make it a closeout dependency.

## 6. Durable documentation

Update:

`TEMPEST-DEVELOPMENT-NOTES.md`

`TEMPEST-BEHAVIOR-SPEC.md`

Document:

1. The original excessive Pulsar destructive-phase defect.
2. The corrected centralized oscillator.
3. The affected production level ranges.
4. ROM-derived pulse-beat relationships.
5. Nominal elapsed-time conversion.
6. Preserved Levels 17–32 behavior.
7. Preserved Level 200 behavior.
8. Completed automated validation.
9. Neal's manual acceptance.
10. Remaining uncertainty about exact MAME timing.

Use clear evidence classifications:

- ROM-BACKED.
- PROJECT TRANSLATION.
- MANUALLY ACCEPTED.
- UNMEASURED.

Do not describe nominal timing as directly measured arcade timing.

Record the unrelated starting-level bonus-life bug as a deferred issue in development notes only.

Do not implement its correction or revise its detailed behavior specification during this closeout.

Keep documentation concise.

Do not rewrite unrelated historical material.

## 7. Final validation

Reuse the completed implementation validation.

No new production code changes are authorized.

Perform only necessary low-cost final checks:

1. Review the Pulsar implementation diff.
2. Confirm Levels 17–32 remain unchanged.
3. Confirm Level 200 remains unchanged.
4. Confirm the corrected Levels 33–99 oscillator is present.
5. Run narrowly focused tests only if needed to establish the final committed state.
6. Run `git diff --check`.
7. Inspect the staged diff.

Do not repeat the full solution suite merely for reassurance.

A fresh Release build is not automatically required because the implementation already passed a non-incremental Release build.

Use explicit timeouts for any tests or long-running commands.

Do not launch the interactive game.

Do not launch MAME.

Do not perform additional MCP investigations.

Do not inspect unrelated screenshots or video frames.

Follow existing Windows-security and stall self-stop instructions.

Never report blocked, canceled, timed-out, or stalled commands as passed.

## 8. Authorized Git scope

Neal explicitly authorizes committing and pushing the accepted Pulsar timing correction.

Expected implementation files:

- `src/Tempest.Game/Gameplay/PulsarTimingOscillator.cs`
- `src/Tempest.Game/Levels/LevelConfiguration.cs`
- `src/Tempest.Game/TempestGame.cs`
- `tests/Tempest.Game.Tests/PulsarTimingProductionCorrectionTests.cs`

Also include:

- Relevant Pulsar investigation prompt/report.
- Relevant Pulsar implementation prompt/report.
- This closeout prompt.
- The new closeout report.
- Updated durable documentation.

Do not stage unrelated AI logs or historical artifacts.

### Mixed-file protection

`TempestGame.cs` contained unrelated modifications before the Pulsar implementation.

For every mixed file:

1. Inspect the complete diff.
2. Identify authorized Pulsar changes.
3. Stage only those changes.
4. Preserve unrelated modifications.
5. Verify the staged result.

Do not use indiscriminate staging such as `git add .`.

Do not stage unrelated changes merely because they share a file with the Pulsar correction.

If authorized and unrelated changes cannot safely be separated, stop and report the conflict rather than risking an incorrect commit.

Do not modify production code merely to simplify staging.

## 9. Commit and push

After documentation and validation:

1. Review the complete staged file list.
2. Review the staged diff.
3. Confirm only authorized changes are staged.
4. Confirm unrelated changes remain preserved.
5. Commit the accepted Pulsar correction.
6. Push to the configured GitHub upstream.
7. Verify the push succeeded.
8. Verify local HEAD matches the remote-tracking branch.
9. Record the commit hash.
10. Report remaining unrelated worktree changes.

Suggested commit message:

`Correct production Pulsar timing for Levels 33-99`

Do not claim success unless commit and push verification complete.

## 10. AI prompt and report preservation

Preserve the existing Pulsar investigation and implementation prompts and reports under:

`AI-Logs/Prompts`

`AI-Logs/Reports`

Save this closeout prompt under `AI-Logs/Prompts`.

Create one concise, date-prefixed closeout report under `AI-Logs/Reports`.

Do not modify historical reports.

The closeout report should record:

- Accepted Pulsar functionality.
- Manual acceptance.
- Documentation changes.
- Validation actually performed.
- Selective staging confirmation.
- Commit hash.
- Push verification.
- Remaining unrelated worktree state.
- Deferred bonus-life bug.
- Any unresolved limitations.

If the closeout report is created after the main commit, include it in a small documentation-only follow-up commit and push.

Verify synchronization again afterward.

Avoid unnecessary additional reports.

## 11. Completion criteria

The Pulsar timing milestone is closed when:

1. Accepted functionality remains unchanged.
2. Levels 33–99 retain the corrected oscillator.
3. Levels 17–32 remain unchanged.
4. Level 200 remains unchanged.
5. Nominal timing is accurately documented.
6. Neal's manual acceptance is recorded.
7. The unrelated bonus-life bug remains untouched.
8. Durable documentation is updated.
9. Relevant AI prompts and reports are preserved.
10. Necessary final validation passes.
11. Only authorized changes are committed.
12. GitHub push succeeds.
13. Remote synchronization is verified.
14. Unrelated worktree changes remain preserved.

If a required operation is blocked, preserve the worktree and report the exact limitation.

Do not initiate further implementation, investigation, or unrelated repairs.

Stop after final closeout reporting.

TEMPEST-END-PULSAR-TIMING-FINAL-CLOSEOUT
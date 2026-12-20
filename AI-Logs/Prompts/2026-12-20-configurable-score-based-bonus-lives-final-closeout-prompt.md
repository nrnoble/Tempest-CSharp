# Tempest C#: Configurable Score-Based Bonus Lives Final Closeout

**Task:** Streamlined documentation, final verification, selective Git staging, commit, and push.

**Objective:** Formally close out the completed and manually accepted configurable score-based bonus-life milestone.

This is an administrative closeout, not another implementation milestone.

Do not introduce new functionality, investigate unrelated systems, or modify accepted gameplay behavior.

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete token beginning with `TEMPEST-` appears on a line by itself.

The token must begin with `TEMPEST-END-` and contain only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not appended agent context.

If the check fails, stop before any project or repository action and explain why.

## 1. Accepted milestone

Read the completed implementation report:

`AI-Logs/Reports/2026-12-20-configurable-score-based-bonus-lives-report.md`

The configurable bonus-life implementation is complete.

Its automated validation established:

- 784 focused Release tests passed.
- 0 failed.
- 0 skipped.
- Fresh non-incremental Release build passed.
- 0 build warnings.
- 0 build errors.
- Git diff integrity passed.

Neal subsequently completed manual gameplay testing.

**Manual acceptance: PASS.**

Neal confirmed:

- The default bonus-life interval is 20,000 points.
- The `--BonusLives` option correctly changes the threshold for earning additional lives.
- Gameplay operates as expected.
- No new bugs were observed.
- No regressions were observed.

This manual acceptance supersedes the implementation report's earlier PENDING status.

Do not request additional manual gameplay testing.

## 2. Accepted bonus-life configuration

Retain the command-line option:

`--BonusLives`

Supported values:

Value | Behavior

0 | No score-based bonus lives

5000 | One additional life every 5,000 points

10000 | One additional life every 10,000 points

15000 | One additional life every 15,000 points

20000 | One additional life every 20,000 points

**Production default: 20000.**

This is normal gameplay configuration, not a diagnostic cheat.

All five configurations remain eligible for leaderboard qualification.

Preserve existing command-line validation and compatibility with other supported gameplay options.

## 3. Accepted life-award behavior

Preserve the completed implementation exactly.

### Immediate awards

A bonus life is awarded synchronously when the score reaches or crosses a configured threshold.

The awarded life is available before the next simulation tick.

This supports Neal's arcade observation that a player can earn a bonus life and lose the Blaster on the following tick without reaching Game Over.

### Multiple thresholds

A single score addition may cross several thresholds.

All corresponding lives are awarded immediately.

### Starting-level completion bonuses

Successful starting-level completion bonuses participate in the same score-addition and bonus-life calculation.

Preserve:

- Conditional starting-level completion awards.
- Additive scoring.
- Immediate threshold processing.
- One-time bonus awards.
- No duplicate lives.

### StartingScore

The existing `--StartingScore` diagnostic initializes the score without retroactively awarding lives for historical thresholds.

Subsequent normal scoring awards lives at newly crossed thresholds.

Preserve this behavior.

### Life display

The existing HUD displays up to 25 reserve-life symbols.

The underlying life count retains all earned lives.

This is an accepted current presentation limitation.

Do not modify it during closeout.

## 4. Leaderboard presentation

The leaderboard's bottom message reflects the active bonus-life configuration.

Configuration | Message

0 | NO BONUS LIVES

5000 | BONUS EVERY 5000

10000 | BONUS EVERY 10000

15000 | BONUS EVERY 15000

20000 | BONUS EVERY 20000

Preserve:

- Existing cyan Tempest vector lettering.
- Text size.
- Horizontal centering.
- Vertical placement.
- Leaderboard rows.
- Score alignment.
- Ranking and persistence.

The message must continue using the effective gameplay configuration rather than a separate hardcoded value.

Do not modify leaderboard score limits or qualification behavior.

## 5. Recorded gameplay compatibility

The implementation deliberately preserves compatibility with recordings created before configurable bonus lives existed.

Older recordings without bonus-life metadata load with bonus lives disabled.

New recordings preserve their effective configuration.

Accepted attract demonstrations remain isolated from the new production default so their deterministic playback behavior is preserved.

Do not:

- Regenerate recordings.
- Rewrite recording metadata.
- Change recorded input.
- Change attract demonstration behavior.
- Change recording compatibility rules.

Preserve the accepted implementation.

## 6. Starting repository safety

Before staging:

1. Record current branch and HEAD.
2. Identify configured upstream.
3. Inspect the complete worktree.
4. Inspect the Git index.
5. Identify files belonging to the bonus-life milestone.
6. Identify unrelated pre-existing modifications.

The repository may contain substantial unrelated work.

Preserve it.

Do not reset, clean, stash, delete, or overwrite unrelated files.

Do not create another worktree.

Do not treat unrelated files merely open in VS Code as task input.

### Completed firing-pilot work

The untracked `CorrectedLevel7FiringTimingPilotTests.cs` belongs to previously completed enemy-firing timing work.

Neal has explicitly decided that this file and its two uncommitted temporary-artifact test edits are not a concern.

Do not reopen that issue, attempt to commit the file, or make it a closeout dependency.

Leave it untouched.

## 7. Durable documentation

Update:

`TEMPEST-DEVELOPMENT-NOTES.md`

`TEMPEST-BEHAVIOR-SPEC.md`

Document the accepted bonus-life implementation.

Include:

- Supported BonusLives configurations.
- Production default of 20,000.
- Immediate threshold awards.
- Multiple-threshold processing.
- Starting-level completion-bonus interaction.
- StartingScore initialization behavior.
- Leaderboard bonus-life wording.
- Leaderboard eligibility under every configuration.
- Legacy recording compatibility.
- Existing 25-symbol reserve-life display limitation.
- Neal's completed manual acceptance.

Clearly distinguish:

- Arcade-observed behavior.
- ROM-backed behavior, where already established.
- Project-selected configuration and implementation decisions.
- Development-only diagnostic behavior.

Do not present project-selected details as literal ROM behavior.

Do not reopen ROM investigations.

Keep documentation concise and focused.

Preserve unrelated historical documentation.

## 8. Final validation

Reuse the completed implementation report's successful validation.

Do not repeat the full solution suite merely for reassurance.

No functional implementation changes are authorized during closeout.

Perform only necessary final checks:

1. Review the bonus-life implementation diff.
2. Verify the supported configuration and default remain correct.
3. Run narrowly focused validation only if needed to establish the final committed state.
4. Run `git diff --check`.
5. Inspect the staged diff before committing.

A fresh Release build is not automatically required because the implementation already passed a non-incremental Release build.

Run one only if subsequent changes or an identified validation gap justify it.

Use explicit timeouts for all tests and potentially long operations.

Do not launch the interactive game.

Do not launch MAME.

Do not analyze unrelated screenshots or video frames.

### Windows security

Follow the project's existing Windows-security and stall self-stop instructions.

Do not weaken security, bypass blocked artifacts, repeatedly retry the same blocked command, or substitute stale binaries.

If required validation is blocked, stop and report the exact limitation.

Do not claim canceled, blocked, hung, or timed-out commands passed.

## 9. Authorized commit scope

Neal explicitly authorizes commit and push for this accepted bonus-life milestone.

Use the implementation report to identify the relevant files.

Expected production areas include:

- BonusLifeConfiguration.
- ScoreSystem.
- TempestGame.
- Command-line parsing and startup configuration.
- Recording configuration compatibility.
- Attract demonstration compatibility.
- Leaderboard screen model and presentation.
- Program composition.

Expected test areas include:

- BonusLifeTests.
- GameplayRecordingTests.
- Other directly related bonus-life test changes, if present.

Also include:

- Updated durable documentation.
- Relevant bonus-life implementation prompt and report.
- This closeout prompt.
- The new closeout report.

Do not stage unrelated AI logs or historical artifacts.

### Mixed-file protection

Some authorized production files may contain unrelated changes.

For each mixed file:

1. Inspect its diff.
2. Identify the bonus-life changes.
3. Stage only the authorized changes.
4. Preserve unrelated modifications.
5. Verify the staged result.

Use explicit file paths and reviewed selective staging.

Do not use indiscriminate staging such as `git add .`.

If authorized and unrelated changes cannot safely be separated, stop and report the conflict rather than committing unrelated work.

Do not alter production code merely to simplify staging.

## 10. Git commit and push

After documentation and validation:

1. Review the complete staged file list.
2. Review the staged diff.
3. Confirm all staged changes belong to this milestone.
4. Confirm unrelated changes remain unstaged.
5. Commit the accepted milestone.
6. Push to the configured GitHub upstream.
7. Verify the push succeeded.
8. Verify local HEAD and the remote-tracking branch are synchronized.
9. Report the commit hash.
10. Report remaining unrelated worktree changes.

Suggested commit message:

`Complete configurable score-based bonus lives`

Do not claim successful closeout if commit or push fails.

## 11. AI prompt and report preservation

Preserve the substantive implementation prompt:

`AI-Logs/Prompts/2026-12-20-configurable-score-based-bonus-lives-prompt.md`

Preserve the implementation report:

`AI-Logs/Reports/2026-12-20-configurable-score-based-bonus-lives-report.md`

Save this closeout prompt under `AI-Logs/Prompts`.

Create one concise, date-prefixed closeout report under `AI-Logs/Reports`.

Do not modify historical reports.

The closeout report should record:

- Accepted functionality.
- Manual acceptance.
- Documentation changes.
- Validation performed and actual results.
- Selective staging confirmation.
- Commit hash.
- Push verification.
- Remaining unrelated worktree state.
- Any unresolved limitations.

Keep the report concise.

If the report is created after the main commit, include it in a small documentation-only follow-up commit and push, then verify synchronization again.

Do not create unnecessary additional reports.

## 12. Completion criteria

The milestone is closed when:

1. The accepted bonus-life functionality remains unchanged.
2. The default interval remains 20,000.
3. All five configurations remain supported.
4. Immediate and multiple-threshold awards remain correct.
5. Starting-level bonuses and StartingScore retain their accepted behavior.
6. Leaderboard wording matches the active configuration.
7. Recorded playback compatibility is preserved.
8. Durable documentation records the accepted behavior.
9. Relevant AI prompts and reports are preserved.
10. Necessary final validation passes.
11. Only authorized changes are committed.
12. Push to GitHub succeeds.
13. Remote synchronization is verified.
14. Unrelated worktree changes remain preserved.

If a required operation is blocked, preserve the worktree and report the exact limitation.

Do not initiate additional implementation, testing investigations, or unrelated repairs.

Stop after final closeout reporting.

TEMPEST-END-CONFIGURABLE-BONUS-LIVES-FINAL-CLOSEOUT

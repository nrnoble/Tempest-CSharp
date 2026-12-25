# Tempest C#: Comprehensive Enemy-Firing Timing and Supporting Infrastructure Closeout

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete user-provided token beginning with `TEMPEST-END-` appears on a line by itself and contains only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not appended agent context.

If the token is missing, incomplete, duplicated, or malformed, stop before any project or repository action and explain why.

## 1. Objective

Complete the GitHub closeout of the previously implemented and manually accepted enemy-firing timing improvements and their necessary supporting infrastructure.

This is a consolidated closeout task.

**Do not reopen enemy-firing development or recalibration.**

The primary objectives are:

1. Identify the complete accepted enemy-firing dependency set.
2. Resolve the historical campaign-profile validation blocker.
3. Preserve meaningful regression protection.
4. Separate accepted work from unrelated or unfinished changes.
5. Finalize durable documentation.
6. Verify the exact staged candidate.
7. Create one coherent commit.
8. Push to GitHub.
9. Verify the remote result.
10. Produce one concise closeout report.

Neal authorizes the commit and push of the independently established, accepted enemy-firing milestone.

This is not blanket authorization to commit every remaining worktree change.

**Complete the entire closeout in this task if validation and staging are safe.**

Do not stop after investigating the historical profile mismatch and request another prompt merely to finish routine Git operations.

## 2. Current repository baseline

The most recent verified commit is:

`a1c2fd7666c541f731383801aa93df8f2c7b02f9`

Commit message:

`Complete accepted Test Player starting-lives wiring`

The previous reconciliation confirmed:

- Branch: `master`.
- Upstream: `origin/master`.
- Local and remote synchronized.
- Git index empty.
- Remaining tracked and untracked changes intentionally preserved.

Verify the current repository state rather than assuming it remains identical.

Read:

`AI-Logs/Reports/2026-12-25-post-closeout-worktree-reconciliation-report.md`

Use that report as the starting inventory.

Do not repeat the entire worktree investigation.

## 3. Accepted enemy-firing behavior

Neal previously manually tested and accepted the enemy-firing timing improvements.

The accepted work materially improved gameplay fidelity compared with MAME.

Neal reported:

- Enemy firing felt much closer to the arcade.
- Multiple levels were manually tested.
- No new bugs or regressions were observed.
- The corrected behavior was accepted.

### Important timing distinction

The shared 20 Hz enemy-firing cadence is a manually selected project calibration.

It is not a directly measured original arcade firing frequency.

Preserve that evidence classification.

Do not claim that 20 Hz is ROM-verified or MAME-measured.

Do not recalibrate the firing frequency.

Do not reopen comparisons between 20 Hz, 24 Hz, and 27.34375 Hz.

Do not restart enemy-firing timing experiments.

## 4. Relevant source and test changes

The previous worktree reconciliation identified remaining changes involving:

- `src/Tempest.Game/Debug/DebugController.cs`
- `src/Tempest.Game/Debug/EnemyActorTelemetry.cs`
- `src/Tempest.Game/Debug/GameplayRecordingFile.cs`
- `src/Tempest.Game/Gameplay/EnemyFiringGovernor.cs`
- `src/Tempest.Game/Program.cs`
- `src/Tempest.Game/TempestGame.cs`
- `tests/Tempest.Game.Tests/DebugControllerTests.cs`
- `tests/Tempest.Game.Tests/EnemyFiringGovernorTests.cs`
- `tests/Tempest.Game.Tests/GameplayRecordingTests.cs`
- `tests/Tempest.Game.Tests/HeadlessLevel1PlayerTests.cs`
- `tests/Tempest.Game.Tests/HeadlessPlayerMilestone3Tests.cs`
- `tests/Tempest.Game.Tests/HeadlessPlayerMilestone4Tests.cs`
- `tests/Tempest.Game.Tests/HeadlessPlayerMilestone5Tests.cs`

Relevant documentation may include:

- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- `Tempest Headless Test Player Design Plan.md`

These files are investigation candidates, not an automatically authorized staging list.

Some contain unrelated or mixed changes.

Classify their changed hunks carefully.

## 5. Establish the accepted dependency boundary

Review the relevant historical enemy-firing implementation and closeout reports.

Identify:

### A. Accepted production timing changes

Changes required to preserve the manually accepted enemy-firing behavior.

### B. Required supporting infrastructure

Telemetry, recording, CLI, or other support necessary for the accepted milestone.

### C. Focused regression tests

Tests that establish the accepted behavior and its essential invariants.

### D. Historical diagnostic artifacts

Completed analysis records, temporary harnesses, and experimental outputs.

### E. Unrelated or unfinished work

Changes that must remain outside this commit.

Do not assume that all changes in a file belong to the enemy-firing milestone.

Do not stage an entire mixed file unless every changed hunk is authorized.

If the accepted implementation requires a dependency already committed during the Test Player closeout, reference the existing committed dependency rather than staging it again.

## 6. Historical campaign-profile blocker

The previous enemy-firing closeout stopped because a historical campaign regression profile no longer matched current gameplay.

This is the central validation issue to resolve.

### Required determination

Identify:

1. The exact failing profile or assertion.
2. The gameplay behavior it was originally intended to protect.
3. Whether its expected values were recorded before the accepted timing changes.
4. Whether those values represent essential behavioral requirements or incidental historical trajectories.
5. Whether the current implementation violates any genuine gameplay invariant.

Do not assume every deterministic mismatch is a regression.

Intentional timing changes can legitimately alter:

- Enemy firing events.
- Enemy positions at particular ticks.
- Player decisions.
- Collision timing.
- Campaign progression.
- Scores.
- Lives.
- Exact simulation trajectories.

### Historical recording protection

The historical recording:

`TEMP/GameplayRecordings/lvl1-16.json`

was previously retired as an active regression oracle because gameplay timing intentionally changed.

Preserve it as historical evidence.

Do not regenerate it merely to make a test pass.

Do not restore obsolete timing behavior to reproduce its historical checkpoints.

Do not reactivate its dependent historical checkpoint profile as a routine validation requirement.

### Required resolution

If the failing profile is confirmed obsolete:

- Preserve its historical evidence.
- Remove it from routine validation or clearly classify it as historical.
- Replace its blocking role with existing current behavioral tests where adequate.
- Add a narrowly focused invariant test only if an essential safeguard would otherwise be missing.

Do not weaken meaningful regression protection.

Do not simply suppress a genuine failure.

If the mismatch demonstrates an actual production defect rather than an obsolete historical expectation, stop and report the specific defect.

Do not begin another gameplay-development milestone inside this closeout.

## 7. Avoid repeated closeout investigations

Neal explicitly wants to avoid recurring closeout cycles involving:

- Repeated broad investigations.
- Historical deterministic assertion failures.
- Artificially separated interdependent commits.
- Excessive validation.
- Repeated setup.
- Unnecessary reports.
- Additional implementation work during closeout.

Use the established project testing principle:

**Protect behavioral invariants rather than incidental historical trajectories.**

Do not redesign the regression infrastructure.

Do not build another general-purpose diagnostic harness.

Do not run another large campaign stress test.

Do not conduct new MAME timing measurements.

Resolve only the known closeout blocker and any directly necessary dependency issue.

## 8. Preserve completed firing-pilot work

Neal previously decided that:

`CorrectedLevel7FiringTimingPilotTests.cs`

and its two associated temporary-artifact test edits belong to completed enemy-firing timing work.

Their current uncommitted status is not a concern.

**Do not reopen this bookkeeping issue.**

Do not:

- Reinvestigate the firing pilot.
- Revalidate those temporary artifacts.
- Delete them.
- Automatically stage them.
- Require their inclusion for closeout.
- Treat them as a blocker.

Preserve their existing contents.

The same principle applies to unrelated historical firing CSVs and diagnostic records.

Include historical evidence in the commit only when it is clearly relevant and authorized.

## 9. Preserve accepted Test Player behavior

The comprehensive adaptive Test Player milestone is already committed and closed.

Do not modify:

- Aggressive offensive targeting.
- Predictive last-resort Super Zapper.
- Validated ordinary survival actions.
- Proactive escape-window enforcement.
- Open-rim maneuver ownership.
- Potential Pulsar cargo safety envelope.
- Three-life default.
- `--lives N`.
- Visible or headless Test Player strategy.

Do not reopen the historical seed 93 lane assertion.

Do not run another 50-death stress experiment.

Any tests performed here should verify the enemy-firing milestone, not repeat the completed Test Player closeout.

## 10. Preserve production behavior

Do not modify accepted enemy-firing mechanics merely to satisfy historical tests.

Preserve:

- The accepted shared firing cadence.
- Enemy projectile behavior.
- Enemy identity and lifecycle.
- Tanker cargo behavior.
- Existing collision mechanics.
- Production RNG behavior.
- Existing level configurations.
- Accepted gameplay timing outside the enemy-firing milestone.

Do not introduce new gameplay functionality.

Do not change the accepted 20 Hz calibration.

If a genuinely new defect is found, report it rather than implementing an unrelated correction.

## 11. Documentation closeout

Update the durable documentation only where necessary:

`TEMPEST-DEVELOPMENT-NOTES.md`

`TEMPEST-BEHAVIOR-SPEC.md`

Record:

1. The accepted enemy-firing timing correction.
2. The manually selected 20 Hz calibration.
3. The distinction between measured arcade behavior and project calibration.
4. Relevant telemetry and recording support.
5. Focused automated validation.
6. Neal's historical manual acceptance.
7. The disposition of the obsolete campaign profile.
8. Any remaining genuine limitation.

Keep documentation concise.

Do not rewrite unrelated development history.

Do not modify the headless Test Player design plan unless a specific accepted enemy-firing dependency requires it.

Preserve evidence classifications.

## 12. Relevant AI records

Save this prompt under:

`AI-Logs/Prompts`

Create one concise paired closeout report under:

`AI-Logs/Reports`

Use matching descriptive date-prefixed filenames.

Identify relevant historical enemy-firing implementation and investigation prompt/report pairs.

Include those records in the authorized commit where appropriate.

Do not indiscriminately stage the entire AI-Logs directory.

Do not include:

- Large per-tick diagnostic logs.
- Temporary harness binaries.
- Unrelated stress-test datasets.
- Historical experimental files unrelated to the accepted milestone.

Do not rewrite historical reports.

## 13. Repository protection

The worktree contains unrelated changes.

Preserve them.

Do not:

- Reset.
- Clean.
- Stash.
- Delete unrelated files.
- Create another worktree.
- Overwrite local assets.
- Stage unrelated changes.
- Commit unrelated changes.
- Force-push.
- Rebase or rewrite history.

Preserve:

- MAME MCP configuration and plans.
- ROM and disassembly references.
- Historical recordings.
- User data.
- Local audio assets.
- Unrelated README changes.
- Unrelated `.gitignore` changes.
- Historical test artifacts.
- Previously protected firing-pilot files.

Do not treat unrelated files merely open in VS Code as task input.

No image or frame analysis is authorized.

Follow existing Windows-security and stall self-stop instructions.

## 14. Focused validation

Use existing tests and build infrastructure.

Required verification:

### A. Accepted firing behavior

Run relevant focused tests for:

- Enemy firing cadence.
- Enemy firing governor.
- Enemy projectile behavior.
- Relevant enemy lifecycle interactions.
- Timing-sensitive telemetry.
- Recording behavior directly affected by the milestone.

### B. Historical profile disposition

Verify that the obsolete campaign profile no longer blocks routine validation.

Do not require exact historical trajectory reproduction.

### C. Production build

Perform a fresh Release build.

### D. Staged candidate

Verify that the exact staged source contains the complete accepted dependency set.

Do not rely solely on a successful build of the dirty active worktree.

### E. Whitespace and staging

Run:

`git diff --cached --check`

Inspect the exact staged diff.

### Validation limits

Do not run:

- Broad solution suites.
- Full campaign stress tests.
- Repeated seed sweeps.
- New MAME investigations.
- Interactive gameplay.

Use explicit timeouts for long commands.

If Windows security blocks validation, follow the established safe-stop policy.

Do not substitute stale binaries.

## 15. Selective staging

Stage only:

1. Accepted enemy-firing implementation changes.
2. Required supporting telemetry or recording changes.
3. Relevant focused tests.
4. Narrowly justified historical-profile maintenance.
5. Relevant durable documentation.
6. Relevant AI prompt/report records.

For mixed files, use selective patch staging.

Inspect the staged diff before committing.

Do not include unrelated production changes merely because they alter deterministic trajectories.

Do not include unrelated unfinished headless-player experiments.

If a required dependency cannot be isolated safely, report the exact conflict.

Do not guess or silently broaden the commit.

## 16. Complete the closeout in this task

Neal authorizes one consolidated commit and push for the accepted enemy-firing milestone.

Once the staged candidate passes validation:

1. Confirm the complete accepted dependency set.
2. Inspect the staged file list.
3. Inspect the staged diff.
4. Run staged whitespace verification.
5. Confirm the Release build and focused tests passed.
6. Create one descriptive commit.
7. Push to the established upstream.
8. Verify the remote result.
9. Record the final repository state.

Suggested commit message:

`Finalize accepted enemy-firing timing and diagnostics`

Do not stop after resolving the historical profile mismatch if the remaining closeout can safely proceed.

Do not request another prompt merely to perform routine Git operations.

If the remote has diverged, stop rather than automatically merging, rebasing, or force-pushing.

## 17. Final verification

After pushing, verify:

- Commit hash.
- Commit message.
- Branch.
- Upstream.
- Push success.
- Remote branch includes the commit.
- Exact committed file list.
- Remaining tracked modifications.
- Remaining untracked files.
- Git index state.

Do not claim success merely because the local commit succeeded.

Preserve unrelated worktree contents.

Do not attempt to make the entire worktree clean.

## 18. Final report

Create one concise closeout report.

Include:

### A. Accepted milestone

Summarize the enemy-firing timing correction and supporting infrastructure.

### B. Historical validation blocker

Explain:

- The original profile mismatch.
- Whether it was obsolete.
- How its blocking role was resolved.
- Which meaningful safeguards remain.

### C. Dependency boundary

List the accepted implementation and test files included.

Identify unrelated changes excluded.

### D. Validation

Report:

- Release build.
- Focused tests.
- Staged-candidate verification.
- Whitespace check.
- Any known non-blocking limitation.

### E. Documentation

List durable documentation updated.

### F. Git result

Record:

- Commit hash.
- Commit message.
- Push destination.
- Push result.
- Remote verification.

### G. Remaining worktree

Identify preserved unrelated changes without reopening their investigations.

### H. Final status

Use:

- COMPLETE
- PARTIAL
- BLOCKED

Do not report COMPLETE unless the commit and push succeeded and the committed contents were verified.

## 19. Completion criteria

The enemy-firing closeout is complete when:

1. The accepted timing implementation is identified.
2. Required supporting dependencies are included.
3. The historical campaign-profile mismatch is resolved without weakening genuine safeguards.
4. The accepted 20 Hz calibration remains unchanged.
5. No new gameplay functionality is introduced.
6. Focused firing and telemetry tests pass.
7. The exact staged candidate builds successfully.
8. Staged whitespace verification passes.
9. Durable documentation accurately records the accepted work.
10. Relevant AI records are preserved.
11. Unrelated worktree changes remain excluded.
12. Protected firing-pilot files remain untouched.
13. One consolidated commit is created.
14. The commit is pushed successfully.
15. Remote state is verified.
16. The final report is complete.

If a genuine implementation defect or unavoidable staging conflict remains, stop with a precise BLOCKED report.

Otherwise, complete the entire closeout without another prompt.

Do not reopen enemy-firing development.

Do not begin another Test Player milestone.

TEMPEST-END-COMPREHENSIVE-ENEMY-FIRING-TIMING-CLOSEOUT
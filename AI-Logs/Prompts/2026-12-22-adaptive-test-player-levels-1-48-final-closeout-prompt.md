# Tempest C#: Adaptive Test Player Levels 1–48 Final Closeout

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete user-provided completion token beginning with `TEMPEST-END-` appears on a line by itself.

The token may contain only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not appended agent context.

If exactly one valid complete token cannot be identified, stop before any project or repository action and explain why.

## Objective

Perform the final documentation and GitHub closeout of the manually accepted adaptive Test Player through Level 48.

**Neal explicitly authorizes selective staging, commit, and push for this accepted milestone.**

This is a closeout task, not an implementation task.

Do not introduce new gameplay functionality, controller changes, investigations, or strategy refinements.

The next Levels 49–64 expansion is a separate future milestone and must not begin during this task.

## 1. Manual acceptance

Neal has completed manual gameplay testing of the adaptive Test Player through Level 48.

Following the Tanker-released Pulsar safety correction, he completed:

- Levels 33–48 without losing a life.
- Levels 1–48 without losing a life.

Both campaigns were considered nearly perfect.

After the open-tube rim-Flipper defense correction, Neal again tested Levels 1–48 and reported:

- Nearly perfect gameplay.
- Excellent timing and targeting.
- No new problems or regressions.
- No noticeable difference in rim combat, largely because enemies rarely reach the rim.

Neal explicitly accepts the current implementation.

**FINAL MANUAL ACCEPTANCE: PASSED.**

The accepted implementation includes:

- Visible adaptive Test Player.
- Deterministic seed selection.
- Direct starting-level selection.
- Adjustable visible gameplay speed.
- Twenty starting lives and normal damage.
- Natural progression through Level 48.
- Terminal stopping before Level 49.
- Full-route offensive maneuver planning.
- Predictive Flipper targeting.
- Tanker targeting.
- Precise Fuseball targeting.
- Fuseball rim-occupancy safety.
- Global Spiker firing correction.
- Ascending-only Spiker targeting.
- Pulsar timing and avoidance.
- Tanker-released Pulsar anticipation.
- Open-tube rim-Flipper tactical defense.
- Emergency Super Zapper behavior.

### Deferred refinement

Neal does not want further rim-defense investigation or tuning now.

The recent correction did not produce an obvious visible difference during manual testing, but the implementation passed automated validation and introduced no observed regressions.

Only revisit rim-defense strategy if Levels 49–99 reveal a meaningful problem.

Do not reopen the issue during closeout.

## 2. Review existing milestone evidence

Review the current relevant implementation and the recent reports:

- `AI-Logs/Reports/2026-12-22-visible-test-player-levels-1-16-report.md`
- `AI-Logs/Reports/2026-12-22-visible-test-player-levels-17-32-report.md`
- `AI-Logs/Reports/2026-12-22-visible-test-player-levels-33-48-report.md`
- `AI-Logs/Reports/2026-12-22-tanker-released-pulsar-safety-report.md`
- `AI-Logs/Reports/2026-12-22-open-tube-rim-combat-investigation-report.md`
- `AI-Logs/Reports/2026-12-22-open-tube-rim-flipper-defense-correction-report.md`

Consult earlier Test Player reports only when necessary to establish the accepted implementation scope.

Do not repeat completed investigations.

Do not rewrite historical reports.

Do not manufacture additional validation evidence.

## 3. Durable documentation

Update the relevant existing sections of:

- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-BEHAVIOR-SPEC.md`

Record:

1. Final manual acceptance of Levels 1–48.
2. Accepted visible adaptive Test Player capabilities.
3. Direct-level, speed, and seed options.
4. Twenty starting lives and normal damage.
5. Level 48 terminal boundary.
6. Accepted offensive targeting and movement behavior.
7. Fuseball, Spiker, and Pulsar strategies.
8. Tanker-released Pulsar safety.
9. Open-tube rim-defense correction.
10. Deferred further rim-defense refinement.
11. The next planned Levels 49–64 expansion.

### Evidence classification

Clearly distinguish:

- Neal's manual gameplay acceptance.
- Automated validation.
- Production-derived behavior.
- Development-only Test Player decisions.
- Deferred strategy questions.

Do not claim arcade timing equivalence or mathematically optimal play.

Do not describe the open-tube observation as an unresolved blocking defect.

Keep documentation concise and durable.

Avoid duplicating extensive historical reports.

## 4. Git and worktree protection

Inspect:

- Current branch.
- HEAD.
- Upstream.
- Tracked modifications.
- Untracked files.
- Existing staged changes.
- Relevant ignored AI-Logs files.

The worktree has historically contained substantial unrelated work.

Preserve all unrelated tracked and untracked contents.

Do not reset, clean, stash, delete, or overwrite unrelated files.

Do not create another worktree.

### Selective staging

Stage only files belonging to the accepted Test Player milestone and its documentation.

Include the relevant:

- Test Player controller changes.
- Required production-facing read-only helpers.
- Focused tests.
- Direct-level and speed integration.
- README updates.
- Durable documentation.
- AI prompt files.
- AI implementation and investigation reports.
- This closeout prompt and its final report.

**Neal explicitly requests that the relevant AI prompt and report files be included in the commit and push.**

AI-Logs files may be ignored by Git.

Use explicit path-based staging, including force-add for specifically authorized ignored AI-Logs files when necessary.

Do not broadly force-add the AI-Logs directory.

Do not stage unrelated historical AI logs.

Do not stage unrelated diagnostics, temporary files, ROM assets, recordings, or user materials.

Do not stage the historical enemy-firing pilot CSV artifacts or their unrelated test edits.

The known untracked `CorrectedLevel7FiringTimingPilotTests.cs` and related historical artifact edits belong to completed enemy-firing work and are not a closeout dependency.

Preserve them without reopening that issue.

### Mixed files

If a file contains both accepted Test Player changes and unrelated work, stage only the relevant hunks.

Do not stage an entire mixed file merely because its path is relevant.

If safe selective staging cannot be established, stop and report the exact conflict rather than including unrelated changes.

### Staging verification

Before committing:

1. Inspect the staged file list.
2. Inspect the staged diff.
3. Confirm every staged change belongs to this milestone.
4. Confirm relevant AI prompts and reports are included.
5. Confirm unrelated changes remain unstaged.
6. Run `git diff --cached --check`.

Do not commit an unreviewed staging set.

## 5. Final verification

Prior milestone reports already document substantial focused automated validation and successful Release builds.

Do not repeat full solution suites or broad gameplay campaigns merely for reassurance.

Perform only verification appropriate to the final staged changes.

At minimum:

- Check Git diff integrity.
- Verify staged file scope.
- Verify documentation consistency.
- Verify the final staged diff.
- Confirm no unintended gameplay changes were introduced during closeout.

If a fresh build or focused test is materially necessary because of the final staged state, run the smallest relevant bounded command.

Do not launch the interactive game.

Neal has already completed manual acceptance.

Do not request another manual gameplay run merely to close the milestone.

### Windows security and stalls

Follow the project's existing Windows-security and stall self-stop instructions.

Do not weaken security or bypass blocked executables.

Use explicit timeouts for potentially long commands.

Do not report blocked, canceled, or timed-out commands as passed.

If validation is blocked, report the exact artifact, command, error, and remaining work.

## 6. Commit and push

After documentation, selective staging, and necessary verification succeed:

1. Create one descriptive commit for the accepted Levels 1–48 adaptive Test Player milestone.
2. Include the relevant AI prompts and reports.
3. Push to the configured upstream branch.
4. Verify the push result.
5. Report the commit hash.
6. Report the pushed branch and remote.
7. Confirm whether the local branch matches the upstream.
8. Report any remaining unrelated worktree changes without modifying them.

Do not create multiple commits unless an actual repository constraint requires it.

Do not amend unrelated historical commits.

Do not force-push.

Do not perform unrelated Git cleanup.

If the push fails, preserve the local commit and report the precise failure.

Do not claim GitHub closeout succeeded unless the push actually succeeds.

## 7. Closeout report

Save this prompt under:

`AI-Logs/Prompts`

Create one concise paired closeout report under:

`AI-Logs/Reports`

Use matching descriptive date-prefixed filenames.

Include:

1. Final manual acceptance.
2. Durable documentation updates.
3. Accepted implementation scope.
4. Deferred rim-defense refinement.
5. Final validation performed.
6. Tests/builds not repeated and why.
7. Exact staged file scope.
8. Commit hash.
9. Push result.
10. Final branch/upstream status.
11. Remaining unrelated worktree changes.
12. Any unresolved closeout limitations.

Ensure the final report included in the commit accurately reflects the completed closeout.

Avoid a post-commit report edit that would leave the committed report stale.

Do not generate multiple rounds of reports.

## 8. Completion criteria

The milestone is closed when:

1. Levels 1–48 manual acceptance is documented.
2. The accepted Test Player implementation remains unchanged.
3. Durable documentation is current.
4. Deferred rim-defense refinement is recorded.
5. Relevant accepted source and tests are selectively staged.
6. Relevant AI prompts and reports are included.
7. Unrelated worktree contents are preserved.
8. Final staged diff is verified.
9. Necessary validation succeeds.
10. One descriptive commit is created.
11. The commit is pushed successfully.
12. Commit hash and remote status are reported.
13. No Levels 49–64 implementation begins.

If a required closeout step cannot be completed safely, stop and report PARTIAL or BLOCKED rather than claiming success.

Do not add functionality during closeout.

Do not reopen accepted gameplay investigations.

Stop after documentation, selective Git closeout, and final reporting.

TEMPEST-END-TEST-PLAYER-LEVELS-1-48-CLOSEOUT
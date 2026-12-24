# Tempest C#: Final Adaptive Test Player Closeout

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete token beginning with `TEMPEST-END-` appears on a line by itself and contains only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects truncated user instructions, not appended agent context.

If the token is missing, incomplete, duplicated, or malformed, stop before any repository action and explain why.

## 1. Objective

Perform the final documentation, selective Git commit, and GitHub push for the completed adaptive Test Player.

**Neal has manually accepted the entire adaptive Test Player.**

No further gameplay implementation or refinement is authorized.

This is a closeout-only milestone.

## 2. Final manual acceptance

Record the following authoritative manual acceptance results.

Neal has completed multiple full 99-level adaptive Test Player campaigns using different deterministic seeds without losing a life.

Following the final starting-lives integration, Neal additionally verified:

1. The Test Player starts with 3 lives by default.
2. The `--lives N` command-line override works correctly.
3. The Test Player completed Levels 1–99.
4. It continued playing approximately 20 additional levels beyond Level 99.
5. No deaths occurred throughout that extended campaign.
6. Continuous gameplay beyond Level 99 works as intended.
7. The accepted adaptive targeting, movement, and defensive strategies remain satisfactory.

Neal acknowledges that minor refinements might be possible but has explicitly decided that they are too trivial to justify further development.

**FINAL MANUAL ACCEPTANCE: PASS.**

**ADAPTIVE TEST PLAYER DEVELOPMENT: COMPLETE.**

Do not reinterpret this acceptance as a request for further optimization.

## 3. Accepted functionality

The completed adaptive Test Player includes:

- Predictive Tanker attack planning.
- Offensive Flipper and rim-Flipper targeting.
- Rim-Flipper final-step safety.
- Predictive Fuseball targeting and avoidance.
- Predictive Spiker interception.
- Pulsar timing and hazard avoidance.
- Tanker-released Pulsar anticipation.
- Complete-route movement planning.
- Enemy-projectile defense.
- Safe level-exit routing.
- Emergency and end-of-wave Super Zapper.
- Deterministic seed support.
- Direct-level selection.
- Adjustable visible gameplay speed.
- Continuous gameplay beyond Level 99.
- Adaptive gameplay recording and deterministic playback.
- Three starting lives by default.
- Configurable starting lives through `--lives N`.
- Bounded headless testing.

Preserve these accepted capabilities.

Do not modify controller strategy or production gameplay.

## 4. Establish repository state

Before making changes, inspect:

- Current branch and upstream.
- HEAD commit.
- Working-tree status.
- Existing staged changes.
- Relevant uncommitted tracked changes.
- Relevant untracked files.
- Relationship between local HEAD and origin/master.

The repository may contain substantial unrelated work.

Preserve all unrelated tracked and untracked content.

Do not reset, clean, stash, delete, or overwrite files.

Do not create another worktree.

Do not amend or rewrite existing commits.

If repository state is ambiguous, identify the specific issue rather than guessing.

## 5. Determine closeout scope

Identify the completed, manually accepted adaptive Test Player changes that have not yet been committed.

Use current Git history, the working-tree diff, durable documentation, and relevant recent implementation reports.

Include the completed milestones as appropriate:

- Adaptive controller development and refinements.
- Predictive Tanker targeting.
- Rim-Flipper safety.
- Continuous visible gameplay.
- Gameplay recording integration.
- Three-life default.
- `--lives N` support.
- Focused regression tests.
- Relevant user documentation.

Do not assume every modified file belongs to this closeout.

Do not include unrelated development experiments or historical artifacts.

In particular, preserve the previously accepted enemy-firing pilot files and temporary edits without reopening or staging them merely because they remain in the worktree.

If any change cannot be confidently attributed to the accepted Test Player work, exclude it and report the uncertainty.

## 6. Durable documentation

Update only the relevant sections of:

- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- `README.md`, only if necessary.

Record:

1. The completed adaptive Test Player architecture and capabilities.
2. The distinction between adaptive controller behavior and production gameplay.
3. Three starting lives by default.
4. The `--lives N` override.
5. Continuous gameplay beyond Level 99.
6. Gameplay recording and playback support.
7. Bounded headless testing.
8. Neal's final manual acceptance.
9. The successful 99-level and extended post-Level-99 campaigns.
10. The decision to defer trivial refinements indefinitely.

Clearly classify development-only behavior separately from arcade-verified behavior, reference-derived behavior, and project decisions.

Do not claim that the Test Player's strategies reproduce original arcade AI.

Do not claim that automated tests independently verified Neal's manual gameplay observations.

Avoid duplicating extensive historical implementation reports.

Keep the durable documentation concise and maintainable.

## 7. AI prompt and report preservation

Identify the relevant substantial adaptive Test Player prompts and reports under:

- `AI-Logs/Prompts`
- `AI-Logs/Reports`

Neal explicitly wants the relevant AI prompts and reports included in this final GitHub commit/push.

Include the relevant files through careful selective staging, even if the AI-Logs directories are normally ignored.

Do not indiscriminately stage the entire AI-Logs tree.

Do not rewrite historical reports.

Save this closeout prompt under `AI-Logs/Prompts`.

Create one concise paired closeout report under `AI-Logs/Reports`.

Use descriptive date-prefixed matching filenames.

## 8. Validation

This is a documentation and Git closeout.

The implementation has already passed focused automated validation and Neal's final manual acceptance.

Do not rerun complete 99-level campaigns.

Do not run broad solution test suites merely to repeat previous validation.

Perform:

1. `git diff --check`.
2. Focused documentation consistency checks.
3. Selective staged-diff inspection.
4. Necessary lightweight verification if the final staging reveals a concrete issue.

Do not modify production code during closeout.

Do not reopen historical enemy-firing pilot failures.

Do not analyze repository images, screenshots, or video frames.

All potentially long operations must have explicit time or iteration bounds.

Follow existing Windows-security and stall self-stop instructions.

If validation becomes blocked, stop safely and report the limitation.

## 9. Selective Git staging

Stage only:

- Accepted adaptive Test Player implementation.
- Relevant focused tests.
- Necessary documentation updates.
- Relevant AI prompts.
- Relevant AI reports.

Use explicit file paths or carefully reviewed selective staging.

Do not use indiscriminate `git add .` or `git add -A`.

Inspect the staged diff before committing.

Confirm that no unrelated files, temporary artifacts, ROM assets, recordings, or historical firing-pilot changes were accidentally staged.

Preserve any pre-existing staged changes that are unrelated to this milestone.

If unrelated pre-staged content cannot be safely separated, stop and report the issue rather than including it in the commit.

## 10. Commit and push

After validating the staged scope, create a descriptive commit for the completed adaptive Test Player.

Suggested commit message:

`Finalize manually accepted adaptive Test Player`

Push the commit to the existing GitHub upstream.

Do not force-push.

Do not rewrite history.

If the remote has advanced, stop and report the divergence rather than automatically rebasing or merging unrelated changes.

Do not claim the push succeeded unless Git confirms success.

## 11. Final verification

After pushing, verify:

1. Current branch.
2. Local HEAD commit hash.
3. Local HEAD commit subject.
4. Upstream branch.
5. Remote commit hash.
6. Local and remote commit agreement.
7. Files included in the final commit.
8. Remaining modified or untracked files.
9. Whether remaining worktree changes are unrelated and intentionally preserved.

Do not require a completely clean worktree if unrelated work was already present.

Do not delete unrelated files to achieve a clean status.

## 12. Final report

Produce a concise closeout report containing:

- Final manual acceptance: PASS.
- Completed adaptive Test Player functionality.
- Documentation updated.
- Relevant implementation and test files committed.
- Relevant AI prompts and reports committed.
- Validation performed.
- Commit hash and subject.
- Push destination.
- Verified remote commit hash.
- Remaining unrelated worktree contents.
- Any unresolved Git or validation limitations.

Distinguish completed actions from blocked or unverified actions.

If the commit or push cannot be completed safely, report PARTIAL or BLOCKED with the exact reason and required handoff.

Do not claim closeout success prematurely.

## 13. Completion criteria

The adaptive Test Player is formally closed when:

1. Neal's final manual acceptance is documented.
2. Accepted functionality remains unchanged.
3. Durable documentation is updated.
4. Relevant implementation and tests are selectively committed.
5. Relevant AI prompts and reports are included.
6. Unrelated worktree contents remain preserved.
7. The commit is successfully pushed.
8. Local and remote commit identity is verified.
9. The final closeout report accurately records the result.

No further adaptive Test Player development is authorized.

Stop after successful documentation, commit, push, and verification.

TEMPEST-END-FINAL-ADAPTIVE-TEST-PLAYER-CLOSEOUT
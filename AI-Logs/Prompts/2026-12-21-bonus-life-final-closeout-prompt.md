# Tempest C#: Bonus-Life Correction, Sound, and Animation Final Closeout

**Task:** Streamlined documentation, final verification, selective Git staging, commit, and push.

**Objective:** Formally close out the completed and manually accepted bonus-life correction and audiovisual presentation milestone.

This is an administrative closeout.

Do not introduce new functionality, investigate POKEY audio, or modify accepted gameplay.

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete token beginning with `TEMPEST-` appears on a line by itself.

The token must begin with `TEMPEST-END-` and contain only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not appended agent context.

If the check fails, stop before any project action and explain why.

## 1. Accepted milestone

Read:

`AI-Logs/Reports/2026-12-21-bonus-life-correction-sound-animation-report.md`

The implementation is complete.

### Automated validation

The implementation report established:

- Focused bonus-life tests: 66 passed.
- Broader affected regression tests: 362 passed.
- Fresh Release build: PASS.
- Build warnings: 0.
- Build errors: 0.
- Git diff integrity: PASS.

The 362-test regression run includes the focused tests.

Do not add these counts together.

### Neal's manual acceptance

Neal subsequently completed manual testing.

He confirmed:

- The bonus-life scoring correction works.
- The special starting-level completion life works.
- The bonus-life tube-color animation looks good.
- Gameplay operates as expected.
- No new bugs or regressions were observed.
- The synthesized bonus sound is acceptable.

**MANUAL ACCEPTANCE: PASS.**

This supersedes the implementation report's earlier PENDING status.

No additional gameplay testing is required for closeout.

## 2. Accepted scoring behavior

Preserve the completed correction.

### Ordinary gameplay scoring

Bonus lives are awarded immediately when ordinary scoring reaches or exceeds configured thresholds.

Exact threshold equality qualifies.

Multiple thresholds crossed by one scoring event award all earned lives immediately.

### Starting-level completion bonus points

Starting-level completion bonus points:

- Increase the score normally.
- Do not award score-threshold lives.
- Do not retroactively award skipped thresholds.
- Preserve previously earned lives.
- Advance the threshold baseline appropriately.

After the completion bonus, ordinary scoring resumes awarding lives at the next threshold strictly above the resulting score.

### Example

Configuration:

`--BonusLives 20000`

If completion bonus points raise the score to exactly 620,000, the next eligible ordinary threshold is 640,000.

Do not modify this accepted behavior.

## 3. Special starting-level completion life

Preserve the separate one-time completion-life reward.

Requirements:

- Selected starting level 1: no special completion life.
- Selected starting level above Level 1: one additional life after successful exit.
- Award immediately after the Blaster exits the starting tube.
- Award exactly once.
- Independent of score thresholds.
- Available even with `--BonusLives 0`.
- Plays the bonus sound once.
- Does not trigger the tube-color animation.

Do not change the existing transition lifecycle.

## 4. Accepted synthesized bonus sound

The current bonus-life sound is generated programmatically.

Preserve:

- Existing BonusLifeAudioSynthesis implementation.
- Existing AudioSystem integration.
- One sound event per qualifying award event.
- One sound for multiple lives awarded by one scoring event.
- One sound for the special starting-level completion life.
- No runtime dependency on `sfx/bonus.wav`.

### Manual acceptance qualification

Neal considers the current synthesized sound acceptable.

However, it is not an accurate reproduction of the original arcade bonus sound.

This is a **deferred audio-fidelity improvement**, not a functional defect or closeout blocker.

Do not:

- Modify sound synthesis.
- Change sound duration.
- Change pitch.
- Change volume.
- Investigate POKEY registers.
- Introduce new audio infrastructure.
- Replace the sound with the reference WAV.

A future separate milestone will investigate Atari POKEY sound generation for:

1. Bonus-life sound.
2. Pulsar sound.

The existing Pulsar gameplay-timing correction must remain unchanged.

## 5. Accepted tube-color animation

Preserve:

- Deterministic 68-tick visual program.
- Approximately two-tick color-state holds.
- Seven-color arcade-inspired sequence.
- Per-lane color variation.
- Existing tube geometry.
- Existing player-lane highlighting.
- Super Zapper presentation precedence.
- Normal palette restoration.
- Uninterrupted gameplay.

Neal manually accepted the presentation.

Do not reopen visual calibration.

The MAME screenshots remain historical reference material.

Do not inspect or modify them during closeout.

## 6. Starting repository safety

Before making changes:

1. Record current branch and HEAD.
2. Identify configured upstream.
3. Inspect tracked modifications.
4. Inspect untracked files.
5. Inspect the Git index.
6. Identify bonus-life milestone changes.
7. Identify unrelated pre-existing changes.

The repository may contain substantial unrelated work.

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

## 7. Durable documentation

Update:

`TEMPEST-DEVELOPMENT-NOTES.md`

`TEMPEST-BEHAVIOR-SPEC.md`

Document the accepted behavior.

Include:

1. Ordinary score-threshold life awards.
2. Exact threshold equality.
3. Multiple-threshold awards.
4. Exclusion of starting-level completion bonus points.
5. Prevention of retroactive awards.
6. Separate starting-level completion life.
7. Special-life behavior with `--BonusLives 0`.
8. Synthesized bonus-life sound.
9. Arcade-style tube-color animation.
10. Gameplay continuity during animation.
11. Neal's manual acceptance.
12. Deferred POKEY audio-fidelity investigation.

Correct any superseded documentation stating that starting-level completion bonus points generate score-threshold lives.

Clearly distinguish:

- Accepted production behavior.
- Arcade-observed presentation.
- Project-selected implementation details.
- Deferred audio-fidelity work.

Do not rewrite unrelated historical material.

Keep documentation concise.

## 8. Final validation

Reuse the completed implementation validation.

No new production code changes are authorized.

Perform only necessary low-cost final checks:

1. Review the bonus-life implementation diff.
2. Confirm accepted scoring and special-life behavior.
3. Confirm synthesized sound remains independent of the reference WAV.
4. Confirm the animation remains presentation-only.
5. Run narrowly focused tests only if necessary to establish the final committed state.
6. Run `git diff --check`.
7. Inspect the staged diff.

Do not repeat the full solution suite merely for reassurance.

A fresh Release build is not automatically required because the implementation already passed a clean Release build.

Use explicit timeouts for any potentially long-running commands.

Do not launch the interactive game.

Do not launch MAME.

Do not perform POKEY investigations.

Do not inspect unrelated screenshots or video frames.

Follow existing Windows-security and stall self-stop instructions.

Never report blocked, canceled, timed-out, or stalled commands as passed.

## 9. Authorized Git scope

Neal explicitly authorizes committing and pushing this accepted bonus-life milestone.

Expected production files:

- `src/Tempest.Game/Systems/ScoreSystem.cs`
- `src/Tempest.Game/Systems/StartingLevelCompletionBonus.cs`
- `src/Tempest.Game/Systems/BonusLifeTubeColorAnimation.cs`
- `src/Tempest.Game/Systems/BonusLifeAudioSynthesis.cs`
- `src/Tempest.Game/Systems/AudioSystem.cs`
- `src/Tempest.Game/Tempest.Game.csproj`
- `src/Tempest.Game/TempestGame.cs`
- `src/Tempest.Game/Rendering/VectorRenderer.cs`

Expected tests:

- `tests/Tempest.Game.Tests/BonusLifeTests.cs`
- `tests/Tempest.Game.Tests/StartingLevelSelectionTests.cs`
- `tests/Tempest.Game.Tests/AudioEventTests.cs`

Also include:

- Relevant implementation prompt and report.
- This closeout prompt.
- The new closeout report.
- Updated durable documentation.

Do not stage unrelated AI logs or historical artifacts.

### Mixed-file protection

Some authorized files may contain unrelated pre-existing changes.

For each mixed file:

1. Inspect the complete diff.
2. Identify authorized bonus-life changes.
3. Stage only those changes.
4. Preserve unrelated modifications.
5. Verify the staged result.

Do not use indiscriminate staging such as `git add .`.

Do not stage unrelated changes merely because they share a file with the bonus-life implementation.

If authorized and unrelated changes cannot safely be separated, stop and report the conflict rather than risking an incorrect commit.

Do not modify production code merely to simplify staging.

## 10. Commit and push

After documentation and validation:

1. Review the complete staged file list.
2. Review the staged diff.
3. Confirm only authorized changes are staged.
4. Confirm unrelated changes remain preserved.
5. Commit the accepted bonus-life milestone.
6. Push to the configured GitHub upstream.
7. Verify the push succeeded.
8. Verify local HEAD matches the remote-tracking branch.
9. Record the commit hash.
10. Report remaining unrelated worktree changes.

Suggested commit message:

`Complete bonus-life scoring and arcade presentation`

Do not claim success unless commit and push verification complete.

## 11. AI prompt and report preservation

Preserve the existing bonus-life implementation prompt and report under:

`AI-Logs/Prompts`

`AI-Logs/Reports`

Save this closeout prompt under `AI-Logs/Prompts`.

Create one concise, date-prefixed closeout report under `AI-Logs/Reports`.

Do not modify historical reports.

The closeout report should record:

- Accepted functionality.
- Manual acceptance.
- Documentation changes.
- Validation actually performed.
- Selective staging confirmation.
- Commit hash.
- Push verification.
- Remaining unrelated worktree state.
- Deferred POKEY audio investigation.
- Any unresolved limitations.

If the closeout report is created after the main commit, include it in a small documentation-only follow-up commit and push.

Verify synchronization again afterward.

Avoid unnecessary additional reports.

## 12. Completion criteria

The milestone is closed when:

1. Accepted bonus-life functionality remains unchanged.
2. Completion bonus points do not award threshold lives.
3. Ordinary scoring retains correct threshold behavior.
4. Special completion life remains correct.
5. Synthesized bonus sound remains accepted.
6. Tube-color animation remains accepted.
7. Durable documentation records the completed behavior.
8. Deferred POKEY audio work is documented separately.
9. Relevant AI prompts and reports are preserved.
10. Necessary final validation passes.
11. Only authorized changes are committed.
12. GitHub push succeeds.
13. Remote synchronization is verified.
14. Unrelated worktree changes remain preserved.

If a required operation is blocked, preserve the worktree and report the exact limitation.

Do not initiate further implementation, investigation, or unrelated repairs.

Stop after final closeout reporting.

TEMPEST-END-BONUS-LIFE-FINAL-CLOSEOUT
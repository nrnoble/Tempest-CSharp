# Tempest C#: MAME Pulsar Sound and Blaster Lane Tick Final Closeout

**Task:** Streamlined documentation, final verification, selective Git staging, commit, and push.

**Objective:** Formally close out the completed and manually accepted MAME Pulsar WAV playback and Blaster lane-change tick milestone.

This is an administrative closeout.

Do not implement new functionality, investigate POKEY audio, or modify accepted gameplay.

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

`AI-Logs/Reports/2026-12-21-mame-pulsar-wav-and-blaster-tick-report.md`

The implementation is complete.

### Automated validation

The implementation report established:

- Focused audio/movement tests: 66 passed.
- Broader affected regression tests: 322 passed.
- Failed: 0.
- Skipped: 0.
- Fresh non-incremental Release build: PASS.
- Build warnings: 0.
- Build errors: 0.
- Git diff integrity: PASS.

The 322-test run includes the 66 focused tests.

Do not add these counts together.

### Neal's manual acceptance

Neal subsequently completed manual testing.

He confirmed:

- The MAME Pulsar recording plays correctly.
- The Blaster lane-change tick works.
- Gameplay operates as expected.
- No new bugs were observed.
- No regressions were observed.

**MANUAL ACCEPTANCE: PASS.**

This supersedes the implementation report's earlier PENDING status.

No additional gameplay or audio testing is required for closeout.

## 2. Accepted Pulsar sound

Normal Pulsar audio now uses:

`sfx/MAME-Pulse.wav`

Preserve:

- One playback per legitimate audio-start event.
- No automatic looping.
- No time stretching.
- No synthesis during normal playback.
- No playback-rate modification.
- One global sound for multiple Pulsars.
- Existing cancellation behavior.
- Existing audio resource ownership.

The recording plays through the existing Raylib audio infrastructure.

### Audio format

The source file contains MP3-compressed audio inside a RIFF/WAVE container.

The accepted implementation uses AudioAssetLoader to decode this format correctly without modifying the source asset.

Preserve this behavior.

Do not:

- Convert the source file.
- Trim it.
- Normalize it.
- Remove recording artifacts.
- Change playback duration.
- Change playback rate.
- Replace the recording with synthesized audio.

Neal manually accepted the playback.

The previously noted possible ending artifact is not a closeout blocker.

Do not reopen it without a concrete new failure.

## 3. Accepted Blaster lane-change tick

Use:

`sfx/tick.wav`

Preserve one logical tick event per actual player-controlled lane transition.

This includes:

- Keyboard movement.
- Spinner movement.
- Controller movement.
- Continuous movement.
- Closed-tube wrapping.
- Normal gameplay.
- Between-level exit.
- Between-level approach.
- Visible recorded-input playback.

Do not play ticks for:

- Input without lane movement.
- Blocked movement at open-tube endpoints.
- Initial placement.
- Automatic positioning.
- Reconstruction positioning.
- Internal lane normalization.

Preserve the existing geometry-aware lane-transition counting.

Preserve the bounded four-voice tick playback pool.

Do not change Blaster movement mechanics.

## 4. Preserve accepted bonus-life sound

The ROM-informed synthesized bonus-life sound is manually accepted.

Neal reports that it sounds nearly identical to the arcade reference.

Preserve:

- Existing POKEY bonus-life register program.
- Existing synthesized PCM output.
- Existing bonus-life sound events.
- Existing sound duration and gain.
- Existing deterministic regression protection.

Do not modify the bonus-life sound during closeout.

## 5. Preserve experimental POKEY work

Earlier development introduced:

- Managed C# POKEY-inspired synthesis.
- ROM-derived Pulsar register programs.
- `--modulation` diagnostic.
- `--sound-duration` diagnostic.
- Existing experimental fallback paths.

Neal has decided to use the MAME WAV for normal Pulsar playback.

The experimental synthesis work may be revisited later.

Do not:

- Reopen the POKEY investigation.
- Retune modulation.
- Retune duration.
- Change synthesis algorithms.
- Remove experimental functionality.
- Introduce new diagnostic options.

Preserve the existing implementation and documentation.

The diagnostics must not interfere with normal MAME WAV playback.

## 6. Starting repository safety

Before making changes:

1. Record current branch and HEAD.
2. Identify configured upstream.
3. Inspect tracked modifications.
4. Inspect untracked files.
5. Inspect the Git index.
6. Identify accepted audio milestone changes.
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

## 7. Identify necessary audio dependencies

The accepted MAME Pulsar/tick implementation was developed after several earlier POKEY audio implementation milestones.

Some required audio infrastructure may still be uncommitted.

Before staging, determine which files are necessary for the accepted current audio implementation to build and function from the committed baseline.

Inspect the actual Git history and current worktree.

Do not assume that every audio-related file is already committed.

### Authorized dependency handling

Include the necessary previously implemented audio infrastructure when required for:

- Accepted synthesized bonus-life playback.
- Normal MAME Pulsar WAV playback.
- Lane-change tick playback.
- Existing audio-event lifecycle.
- Retained diagnostic compatibility.
- Relevant regression tests.

Do not indiscriminately stage all earlier POKEY experiments.

Preserve unrelated development changes.

If a required dependency cannot be safely separated from unrelated work, stop and report the specific conflict.

Do not create additional implementation work merely to simplify staging.

## 8. Durable documentation

Update:

`TEMPEST-DEVELOPMENT-NOTES.md`

`TEMPEST-BEHAVIOR-SPEC.md`

Document the accepted production behavior.

Include:

1. MAME Pulsar WAV as the normal playback source.
2. One-shot Pulsar audio behavior.
3. Shared global Pulsar sound.
4. Existing cancellation behavior.
5. MP3-in-WAV loading compatibility.
6. Blaster lane-transition tick behavior.
7. Exit and approach tick behavior.
8. Automatic-positioning exclusions.
9. Preserved synthesized bonus-life sound.
10. Retained experimental POKEY diagnostics.
11. Neal's manual acceptance.
12. Completed automated validation.

Clearly distinguish:

- Accepted production audio behavior.
- ROM-informed synthesis.
- Project-selected WAV playback.
- Development-only diagnostics.
- Deferred audio-fidelity experimentation.

Do not describe the MAME WAV as a programmatically generated POKEY sound.

Correct any superseded documentation suggesting that synthesized Pulsar audio remains the normal production sound.

Keep documentation concise.

Do not rewrite unrelated historical material.

## 9. Final validation

Reuse the completed implementation validation.

No production code changes are authorized.

Perform only necessary low-cost final checks:

1. Review the accepted audio implementation diff.
2. Confirm normal Pulsar playback selects MAME-Pulse.wav.
3. Confirm tick events follow actual lane transitions.
4. Confirm bonus-life synthesis remains unchanged.
5. Confirm runtime assets are included.
6. Confirm necessary audio dependencies are present.
7. Run narrowly focused tests only if needed to establish the final committed state.
8. Run `git diff --check`.
9. Inspect the staged diff.

Do not repeat the full solution suite merely for reassurance.

A fresh Release build is not automatically required because the implementation already passed a non-incremental Release build.

However, if selective staging introduces uncertainty about the committed build, perform one appropriately bounded verification of the staged candidate.

Do not claim that worktree validation proves a selectively staged commit is independently buildable if relevant dependencies remain unstaged.

Use explicit timeouts for potentially long commands.

Do not launch the interactive game.

Do not launch MAME.

Do not perform POKEY investigations.

Do not inspect unrelated screenshots or video frames.

Follow existing Windows-security and stall self-stop instructions.

Never report blocked, canceled, timed-out, or stalled commands as passed.

## 10. Authorized Git scope

Neal explicitly authorizes committing and pushing this accepted audio milestone.

Expected implementation areas include:

- AudioAssetLoader.
- AudioSystem.
- AudioEvents.
- TempestAudioPrograms.
- TempestGame audio integration.
- Player lane-transition counting.
- Program startup/audio configuration.
- Relevant project asset configuration.
- Relevant focused tests.

Include the necessary accepted audio infrastructure identified in Section 7.

### Required audio assets

Include:

`sfx/MAME-Pulse.wav`

`sfx/tick.wav`

These are intentional production assets.

Preserve their exact contents.

Do not substitute the earlier `pulse.wav` for the accepted MAME recording.

Also include:

- Updated durable documentation.
- Relevant implementation prompts and reports.
- This closeout prompt.
- The new closeout report.

Do not stage unrelated AI logs or historical artifacts.

### Mixed-file protection

Some authorized files may contain unrelated pre-existing changes.

For each mixed file:

1. Inspect the complete diff.
2. Identify authorized audio changes.
3. Stage only those changes.
4. Preserve unrelated modifications.
5. Verify the staged result.

Do not use indiscriminate staging such as `git add .`.

Do not stage unrelated changes merely because they share a file with the audio implementation.

If authorized and unrelated changes cannot safely be separated, stop and report the conflict rather than risking an incorrect commit.

Do not modify production code merely to simplify staging.

## 11. Commit and push

After documentation and validation:

1. Review the complete staged file list.
2. Review the staged diff.
3. Confirm only authorized changes are staged.
4. Confirm required production audio assets are included.
5. Confirm unrelated changes remain preserved.
6. Commit the accepted audio milestone.
7. Push to the configured GitHub upstream.
8. Verify the push succeeded.
9. Verify local HEAD matches the remote-tracking branch.
10. Record the commit hash.
11. Report remaining unrelated worktree changes.

Suggested commit message:

`Complete MAME Pulsar audio and Blaster lane ticks`

Do not claim success unless commit and push verification complete.

## 12. AI prompt and report preservation

Preserve the relevant audio implementation prompts and reports under:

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
- Required audio dependencies included.
- Runtime audio assets included.
- Selective staging confirmation.
- Commit hash.
- Push verification.
- Remaining unrelated worktree state.
- Deferred POKEY experimentation.
- Any unresolved limitations.

If the closeout report is created after the main commit, include it in a small documentation-only follow-up commit and push.

Verify synchronization again afterward.

Avoid unnecessary additional reports.

## 13. Completion criteria

The milestone is closed when:

1. Normal Pulsar audio uses MAME-Pulse.wav.
2. One-shot playback and cancellation remain correct.
3. Blaster lane-transition ticks remain correct.
4. Exit and approach ticks remain correct.
5. Rapid movement remains safe.
6. Bonus-life synthesis remains unchanged.
7. Experimental POKEY functionality remains preserved.
8. Runtime assets are committed.
9. Necessary audio dependencies are committed.
10. Durable documentation is updated.
11. Neal's manual acceptance is recorded.
12. Relevant AI prompts and reports are preserved.
13. Necessary final validation passes.
14. Only authorized changes are committed.
15. GitHub push succeeds.
16. Remote synchronization is verified.
17. Unrelated worktree changes remain preserved.

If a required operation is blocked, preserve the worktree and report the exact limitation.

Do not initiate further implementation, investigation, or unrelated repairs.

Stop after final closeout reporting.

TEMPEST-END-MAME-PULSAR-TICK-AUDIO-FINAL-CLOSEOUT
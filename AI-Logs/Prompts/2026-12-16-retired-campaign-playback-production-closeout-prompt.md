# Tempest: Retire Obsolete Campaign Playback Tests and Complete Production Closeout

## Mandatory Initial Check

Read this entire user-provided task before taking any tools, files, commands, or repository actions.

Locate exactly one complete completion token beginning with `TEMPEST-END-` near the end of the user-provided task.

The token must appear on a line by itself and contain only uppercase ASCII letters, digits, and hyphens.

VS Code or agent-generated context appearing after the user's completion token does not invalidate the check.

If exactly one complete token cannot be identified, stop before any project or repository action and explain the problem.

## 1. Objective

Complete the outstanding shared enemy-firing/gameplay-timing production milestone closeout.

Neal has explicitly authorized retirement of the obsolete Level 1–16 gameplay recording from automated regression testing.

The recording is:

`TEMP/GameplayRecordings/lvl1-16.json`

Its historical checkpoint profile is:

`tests/Tempest.Game.Tests/TestData/lvl1-16-profile.json`

**These files must no longer be used as authoritative automated regression baselines.**

The recording was created before numerous intentional gameplay-timing changes. Neal has confirmed that its expected outcomes are no longer valid for the current implementation.

The resulting Level 1 ExitZoom checkpoint mismatch is therefore not a valid reason to block the present milestone's closeout.

This decision supersedes the earlier recommendation to continue investigating that historical mismatch.

Do not reopen that investigation.

## 2. Starting Repository Protection

Before modifying anything:

1. Confirm the current repository root, branch, HEAD, upstream, and Git status.
2. Identify existing tracked modifications, staged changes, and untracked artifacts.
3. Review the current project instructions.
4. Review the relevant recent enemy-firing acceptance, testing, and closeout reports.
5. Preserve all unrelated work.

The previous investigations reported substantial existing worktree changes.

Do not reset, clean, discard, overwrite, or indiscriminately stage files.

Do not create additional Git worktrees.

Work in the normal Tempest project directory.

## 3. Permanently Retire the Obsolete Recording From Automated Tests

Identify all automated tests and regression profiles that directly or indirectly depend on:

`TEMP/GameplayRecordings/lvl1-16.json`

This includes tests that consume its historical checkpoint profile or otherwise require its obsolete deterministic outcomes.

Remove those obsolete dependencies from the active automated validation suite.

### Requirements

- Do not run the obsolete playback recording.
- Do not run the historical campaign-profile comparison.
- Do not regenerate the old checkpoint profile.
- Do not update its expected scores or frame boundaries.
- Do not replace the historical recording with another recording.
- Do not weaken unrelated regression assertions.
- Do not disable unrelated tests.
- Do not exclude entire test categories merely because they contain one obsolete test.
- Do not introduce broad test filters that conceal future failures.

Where appropriate, remove obsolete test registrations or retire narrowly identified tests.

Tests that verify general recording/playback functionality without depending on this obsolete recording should remain active.

Preserve useful generic test infrastructure.

The retirement must be durable, not merely an additional command-line exclusion used during this closeout.

**Future normal test runs must not automatically execute tests that depend on the retired recording or its obsolete checkpoint expectations.**

## 4. Preserve Historical Artifacts

Preserve the original recording and checkpoint profile unchanged.

They remain historical development artifacts, not active regression authorities.

Do not delete:

- The original recording.
- Its historical checkpoint profile.
- Historical investigation reports.
- Historical implementation reports.

Do not relocate or rename the files unless absolutely necessary.

Do not modify the recording's contents.

Ensure the retirement mechanism prevents accidental execution without requiring the historical files to be destroyed.

## 5. Update Durable Project Documentation

Update the appropriate existing project documentation, including:

- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-BEHAVIOR-SPEC.md`, only if genuinely applicable.
- Relevant current testing guidance or project instructions.

Document the following decision explicitly:

**The Level 1–16 gameplay recording and its historical checkpoint profile are retired from active automated regression testing because intentional gameplay-timing changes invalidated their original deterministic expectations.**

Also document:

1. The original files remain preserved.
2. They are no longer authoritative regression oracles.
3. Their historical checkpoint mismatch must not block future milestones.
4. Current gameplay should be validated with tests appropriate to the current implementation.
5. New accepted recordings may eventually establish replacement regression baselines, but creating one is outside this milestone.
6. Other valid recording tests and independent gameplay tests remain active.

Remove or revise any standing project instruction that still mandates execution of this specific retired recording.

Do not weaken the general requirement to investigate genuine new gameplay regressions.

Do not rewrite historical reports to make earlier findings disappear.

## 6. Validate the Current Production Milestone

After retiring the obsolete test dependencies, perform fresh validation of the current shared enemy-firing implementation.

Use existing appropriate tests covering:

- Shared Flipper firing.
- Tanker firing.
- Spiker firing.
- Enemy-shot timing and cadence.
- Gameplay state and enemy lifecycle.
- Applicable headless gameplay behavior.
- Relevant Test Player and telemetry functionality.
- General recording/playback functionality that does not depend on the retired recording.

Run the relevant build and regression tests using bounded execution.

If a full current test suite can run safely without invoking the retired recording, run it with appropriate timeouts.

### Critical restriction

**Under no circumstances run `lvl1-16.json` as part of validation.**

Do not run tests that consume its historical profile.

The final test results must clearly distinguish:

- Passed tests.
- Failed tests.
- Tests intentionally retired because of obsolete recording dependencies.
- Tests not run.
- Previously known unrelated failures.

Do not describe excluded, blocked, or skipped tests as passed.

If other tests fail, determine whether they represent genuine new regressions or documented pre-existing problems.

Do not automatically initiate another broad investigation.

Document unresolved failures accurately and apply the existing project closeout requirements to genuine blockers.

## 7. Preserve Accepted Gameplay

Neal has already manually tested and accepted the shared enemy-firing changes.

His acceptance established:

- Gameplay is substantially closer to MAME.
- No new bugs were observed.
- No regressions were observed during manual testing.
- The comparison remains subjective rather than a measured arcade-timing equivalence.

Preserve that accepted implementation.

Do not:

- Retune firing frequency.
- Change enemy-shot timing.
- Modify enemy movement.
- Introduce new firing behavior.
- Redesign the Test Player.
- Modify Pulsar or Fuseball behavior.
- Reopen accepted Level 7 exit strategy.
- Change campaign level configurations.
- Alter unrelated gameplay or presentation.

This is a regression-infrastructure retirement and closeout milestone, not another gameplay implementation milestone.

## 8. Closeout Report

Create a new dated closeout report under:

`AI-Logs/Reports/`

Use a descriptive filename referring to:

`retired-campaign-playback-production-closeout`

The report must contain:

1. Starting Git state.
2. Obsolete tests and dependencies identified.
3. Exact tests retired or removed from active execution.
4. Confirmation that the original recording and profile remain unchanged.
5. Project instruction and documentation updates.
6. Fresh build results.
7. Fresh regression-test results.
8. Remaining known failures, if any.
9. Manual acceptance status.
10. Final milestone disposition.
11. Files changed.
12. Commit and push results.

Explain clearly that the historical Level 1 ExitZoom mismatch was removed as a closeout blocker because the underlying recording was retired by Neal's explicit decision.

Do not claim that retirement proves the current gameplay matches historical checkpoints.

## 9. Commit and Push

If validation satisfies the applicable closeout requirements:

1. Update the durable project documentation.
2. Save the substantial user prompt under `AI-Logs/Prompts/`.
3. Save the corresponding closeout report under `AI-Logs/Reports/`.
4. Review the final changes.
5. Verify `git diff --check`.
6. Stage only the authorized milestone files and relevant prompt/report artifacts.
7. Commit the completed milestone.
8. Push to the existing upstream.
9. Verify the final repository state.

Use a descriptive commit message such as:

`Retire obsolete campaign playback regression and close enemy-firing milestone`

Do not accidentally commit unrelated scratch files, test outputs, screenshots, CSVs, or private assets.

If validation identifies a genuine unresolved blocker, stop before commit/push and report PARTIAL or BLOCKED with the precise evidence.

Do not conceal failures to force a successful closeout.

## 10. Completion Requirements

The intended successful result is:

- The obsolete recording is permanently removed from active automated test execution.
- Its historical checkpoint profile is no longer an active regression oracle.
- Both historical files remain intact.
- Other valid automated tests continue functioning.
- Current enemy-firing implementation remains unchanged.
- Durable documentation reflects Neal's decision.
- Relevant automated validation passes.
- The accepted production milestone is committed and pushed.
- No additional historical playback investigation is initiated.

Do not launch interactive gameplay.

Do not require Neal to repeat previously completed manual acceptance.

At the end, provide a concise summary of:

- What was retired.
- What tests passed.
- What remains unresolved, if anything.
- Commit hash and push status.
- Whether the production milestone is fully closed.

**The overriding objective is to complete the accepted milestone responsibly without allowing an obsolete gameplay recording to block current or future development.**

TEMPEST-END-RETIRE-CAMPAIGN-PLAYBACK-CLOSEOUT
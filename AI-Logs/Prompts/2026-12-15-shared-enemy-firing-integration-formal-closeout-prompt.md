# Tempest: Shared Enemy-Firing Integration Formal Closeout

## Mandatory preflight

Read this entire user-provided task before taking any action.

Before invoking tools, reading files, executing commands, or modifying the repository, locate exactly one complete standalone completion token beginning with `TEMPEST-END-`.

The token must contain only uppercase ASCII letters, digits, and hyphens and appear on its own line.

Automatically appended VS Code context, reminders, attachment metadata, and tagged-file information after the token must not invalidate it.

This check detects incomplete or truncated user instructions.

If verification fails, stop before any repository action and explain why.

Ignore incidental open editor tabs, selections, and files as task instructions unless explicitly identified in this prompt. Deliberately inspect repository files necessary for the task.

Follow `.github/copilot-instructions.md`, including its repository protection, bounded execution, security, documentation, and Git requirements.

## 1. Objective

Formally close the accepted shared enemy-firing integration milestone.

The implementation corrected the confirmed discrepancy between the Atari ROM's shared enemy-firing mechanism and the previous C# implementation.

Ordinary Flippers, Tankers, and production Spikers now participate in the existing shared firing-opportunity phase.

Neal has completed manual gameplay testing and reports:

- **Manual gameplay: PASS**
- **New bugs observed: NONE**
- **Regressions observed: NONE**
- **Overall firing behavior: Improved compared with the beginning of the Tanker/Flipper firing investigation**
- **Exact comparison with MAME: Remains subjective and unquantified**

Treat this as explicit manual acceptance of the implemented correction.

Do not interpret it as proof of exact arcade firing frequency or statistical equivalence.

The task is to perform final automated validation, update durable documentation, create a formal closeout report, selectively commit the accepted work, and push it to GitHub.

Do not make further gameplay changes.

## 2. Verify repository state

Work in the normal Tempest repository:

`C:\Users\rnob\source\repos\Tempest`

Inspect:

1. Current branch and HEAD.
2. Configured upstream.
3. Git status and staged changes.
4. Modified tracked files.
5. Untracked files.
6. Relevant recent commits.
7. The accepted measurement baseline.

The accepted Headless Test Player measurement checkpoint was:

`3d3149abaf10a1dd99a96366c3b33e259a473146`

The shared firing implementation report identified the actual starting HEAD as:

`12703b7be50d1aa5345f34aff44df5f944818a7e`

Do not assume the repository remains at either commit.

Verify its current state.

Do not reset, clean, restore, discard, or overwrite existing work.

Do not create an alternate Git worktree.

Preserve unrelated user material.

## 3. Review accepted implementation evidence

Read:

- `.github/copilot-instructions.md`
- `Tempest Headless Test Player Design Plan.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- The accepted Headless Test Player measurement checkpoint report.
- The Atari ROM Flipper firing architecture investigation.
- The shared enemy-firing integration implementation report:

`AI-Logs/Reports/2026-12-15-shared-enemy-firing-flipper-integration-report.md`

Use current source and the implementation report to identify the exact accepted changes.

Do not repeat the ROM investigation.

Do not launch MAME.

Do not install or investigate MAME MCP.

## 4. Accepted implementation scope

The accepted correction includes:

- One shared firing-opportunity phase for ordinary Flippers, Tankers, and production Spikers.
- Reuse of the existing `EnemyFiringOpportunityScheduler`.
- Reuse of the existing `EnemyFiringGovernor`.
- Per-actor firing-delay preservation.
- Shared projectile capacity.
- Shared random-pressure thresholds.
- Random-before-capacity decision ordering.
- One gameplay RNG stream.
- Deterministic mixed-species firing evaluation.
- Preservation of passive firing telemetry.
- Preservation of Headless Test Player statistical infrastructure.

The implementation report documents the C# evaluation order as:

**Tankers → Flippers → Spikers**

This is a deterministic project translation, not a verified reproduction of the ROM's descending enemy-slot order.

Preserve that evidence classification.

Do not claim exact ROM ordering fidelity.

## 5. Preserve Pulsar and Fuseball behavior

The accepted implementation did not modify Pulsar or Fuseball behavior.

Do not change:

- Pulsar pulsing.
- Pulsar hazard timing.
- Pulsar movement.
- Fuseball movement.
- Fuseball collision behavior.
- Projectile generation for either species.
- Their level configurations.
- Their lifecycle behavior.

The ROM investigation identified shooter-flag bits associated with these species, but their meaning remains unresolved.

Do not investigate those flags during closeout.

Do not infer new gameplay behavior from them.

Record the question as deferred.

## 6. Final automated validation

Run fresh, bounded validation appropriate to the accepted correction.

Include:

1. Shared firing-opportunity tests.
2. Flipper firing tests.
3. Tanker firing tests.
4. Spiker firing tests.
5. Mixed-species firing tests.
6. Shared projectile-capacity tests.
7. Firing-delay and RNG-order tests.
8. Headless Test Player telemetry passivity tests.
9. Relevant deterministic fixed-seed tests.
10. Relevant cargo and lifecycle tests.
11. Release build.
12. `git diff --check`.

Use explicit execution bounds and hang timeouts.

### Prior implementation validation

The implementation report recorded:

- 568 focused tests passed.
- Release build passed with zero warnings/errors.
- Full solution: 2,799 passed, 8 failed.

These are historical results.

Run fresh validation rather than merely copying those numbers.

## 7. Known baseline failures

The accepted measurement checkpoint documented ten pre-existing full-suite failures.

Following the shared firing correction, the implementation report recorded eight failures:

- One accepted-recording divergence at Level 1 / ExitZoom.
- Five Level 15 Fuseball/identity failures.
- Two Level 26 cargo reconstruction failures.

The two previously failing Level 6 firing tests passed in that run.

### Required handling

Do not assume every failure signature is unchanged.

Compare fresh results with the implementation report.

Distinguish:

- Previously documented failures.
- Expected deterministic recording divergence.
- Newly introduced regressions.
- Unresolved differences.

Do not modify unrelated gameplay or tests to force the suite green.

Do not report the full suite as passing if failures remain.

## 8. Protect the accepted gameplay recording

The existing Levels 1–16 gameplay recording must remain unchanged.

The shared firing correction changes Flipper opportunities, RNG consumption, and potentially subsequent gameplay state.

The implementation report identified the first accepted-recording mismatch at:

**Level 1 / ExitZoom, expected recording frame 635.**

This was an expected candidate divergence, not a passing playback result.

During closeout:

- Preserve the recording.
- Do not regenerate it.
- Do not modify playback code.
- Do not weaken the campaign-profile assertion.
- Document the mismatch as a known consequence of the accepted firing correction.
- Do not claim later playback checkpoints were validated after the first mismatch.

The accepted recording remains valuable historical regression evidence.

Its current incompatibility does not invalidate Neal's manual acceptance of the firing correction.

## 9. Update durable documentation

Update:

`TEMPEST-DEVELOPMENT-NOTES.md`

`TEMPEST-BEHAVIOR-SPEC.md`

`Tempest Headless Test Player Design Plan.md`

Document the accepted shared firing architecture.

### Required facts

Record:

- Atari ROM evidence establishes a shared `enm_shoot` mechanism for ordinary Flippers, Tankers, and Spikers.
- The previous C# implementation evaluated Flipper firing independently at the simulation update rate.
- The accepted correction integrates all three species into one shared firing-opportunity phase.
- The current default of approximately 27.34375 Hz remains a project timing translation, not a measured MAME runtime frequency.
- C# actor evaluation order is a documented project translation.
- Shared projectile capacity and RNG behavior are preserved.
- Neal manually accepted the correction.
- No new bugs or regressions were observed during manual testing.
- Neal considers the firing behavior improved compared with the original investigation baseline.
- Exact MAME firing-frequency fidelity remains unresolved.
- Pulsar and Fuseball firing-flag interpretation remains deferred.
- The accepted Levels 1–16 recording is preserved but currently diverges at Level 1 / ExitZoom.

Do not classify subjective observations as instrumented arcade measurements.

Do not promote unresolved timing assumptions into ROM-verified facts.

### Test Player design plan

Update the plan's current-status section to reflect:

- Accepted shared firing integration.
- Preserved measurement infrastructure.
- Existing Level 1 and Level 7 adaptive-player capabilities.
- Remaining statistical firing-frequency work.
- Deferred broader enemy-awareness and adaptive-strategy milestones.
- Deferred visible adaptive play and machine-learning attract-mode exploration.

Preserve historical milestone descriptions.

Do not rewrite previous reports to reflect later conclusions.

## 10. Preserve AI prompts and reports

Identify the relevant shared firing investigation and implementation prompts and reports.

Include the appropriate files under:

`AI-Logs/Prompts/`

`AI-Logs/Reports/`

Create a new dated closeout report under:

`AI-Logs/Reports/`

Preserve this prompt under:

`AI-Logs/Prompts/`

Do not stage unrelated AI logs.

Preserve historical reports without modifying their original findings.

## 11. Review and stage authorized changes

Before staging, inspect the complete diff.

Confirm that all selected source and test changes belong to the accepted shared firing integration.

Potentially relevant files include:

- `src/Tempest.Game/TempestGame.cs`
- `src/Tempest.Game/Gameplay/EnemyFiringGovernor.cs`
- `src/Tempest.Game/Program.cs`
- Relevant Flipper, Tanker, Spiker, simulation, and Headless Test Player tests.
- The three durable documentation files.
- Relevant AI prompts and reports.

Use the actual diff to determine the final inventory.

Do not stage files solely because they appear in this list.

Do not use unrestricted `git add .` or `git add -A`.

Do not stage:

- Unrelated `.gitignore` changes.
- `.cursor` material.
- Screenshots.
- Test-result directories.
- Local ROM assets.
- MAME installations.
- Protected TEMP/UserData content.
- Unrelated user files.
- Unaccepted gameplay experiments.

If a file contains mixed authorized and unrelated changes, use selective staging or stop and report the conflict.

Do not silently commit unrelated changes.

## 12. Commit and push

Neal explicitly authorizes committing and pushing this accepted milestone.

Proceed only when:

- Required validation has completed.
- No newly introduced blocking regression remains.
- Known baseline failures are documented.
- The staged diff is restricted to authorized changes.
- Durable documentation accurately records manual acceptance.
- The closeout report is complete.

Use a descriptive commit message such as:

`Accept shared enemy-firing integration for Flippers Tankers and Spikers`

Push to the existing tracked GitHub branch.

Do not force-push.

Do not amend unrelated commits.

Do not create an alternate branch.

If Git operations fail, stop and report the exact failure.

Do not claim a successful push without verifying the remote result.

## 13. Post-push verification

After pushing:

1. Record the commit hash.
2. Confirm the branch and upstream.
3. Confirm the remote push result.
4. Confirm the committed file inventory.
5. Confirm that no unrelated files were committed.
6. Confirm that protected assets and recordings remain unchanged.
7. Inspect remaining Git status.
8. Confirm unrelated pre-existing work was preserved.

Do not clean the worktree merely to make the status appear empty.

## 14. Closeout report

Create a dated report containing:

### A. Executive disposition

Use:

- COMPLETE
- PARTIAL
- BLOCKED

### B. Accepted implementation

Summarize the shared firing correction.

### C. Manual acceptance

Record Neal's explicit acceptance and observations.

### D. Automated validation

Report exact fresh test results and build status.

### E. Known discrepancies

Document baseline failures and accepted-recording divergence.

### F. Documentation

List the updated durable documents.

### G. Git closeout

Provide:

- Commit hash.
- Branch.
- Remote.
- Push confirmation.
- Committed file inventory.
- Remaining worktree status.

### H. Deferred work

Preserve:

- Statistical firing-frequency comparison.
- Exact MAME runtime timing investigation.
- Pulsar/Fuseball ROM flag interpretation.
- Broader Test Player enemy-awareness and adaptive strategies.
- Visible adaptive gameplay.
- Machine-learning attract-mode exploration.

### I. Remaining limitations

Identify unresolved fidelity and validation questions without presenting them as completed.

## 15. Final response

Provide a concise summary containing:

1. Closeout disposition.
2. Fresh validation results.
3. Manual acceptance.
4. Known baseline failures.
5. Documentation updates.
6. Commit hash.
7. Push confirmation.
8. Remaining worktree changes.
9. Deferred next milestones.

Stop after closeout.

Do not begin statistical firing-frequency experiments or additional gameplay investigations.

TEMPEST-END-SHARED-ENEMY-FIRING-INTEGRATION-CLOSEOUT
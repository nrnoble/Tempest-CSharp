# Tempest: Shared Enemy-Firing Integration Correction

## Mandatory preflight

Read this entire user-provided task before taking any action.

Before invoking tools, reading files, executing commands, or modifying the repository, locate exactly one complete standalone completion token beginning with `TEMPEST-END-`.

The token must contain only uppercase ASCII letters, digits, and hyphens and appear on its own line.

Automatically appended VS Code context, reminders, attachment metadata, and tagged-file information after the token must not invalidate it.

This check detects incomplete or truncated user instructions.

If verification fails, stop before any repository action and explain why.

Ignore incidental open editor tabs, selections, and files as task instructions unless explicitly identified here. Deliberately inspect repository files necessary for the task.

Follow `.github/copilot-instructions.md`, including its repository protection, bounded execution, security, documentation, and failure-reporting requirements.

## 1. Objective

Implement one bounded correction to the existing C# enemy-firing architecture.

The accepted Atari ROM investigation established that ordinary Flippers, Tankers, and Spikers participate in the same shared `enm_shoot` firing mechanism.

Current C# behavior differs:

- Flippers evaluate firing independently during active 60 Hz simulation updates.
- Tankers and production Spikers use the existing shared `EnemyFiringOpportunityScheduler`.
- C# evaluates firing through species-oriented update paths rather than the ROM's shared enemy-slot iteration.

Correct the confirmed shared firing-opportunity discrepancy while preserving existing firing mechanics and measurement infrastructure.

Use the existing scheduler, governor, actor state, projectile collection, and telemetry.

Do not redesign the firing system.

Do not expand this milestone into Pulsar or Fuseball behavior.

This is an implementation and automated-validation milestone.

Manual arcade-fidelity acceptance remains Neal's responsibility.

## 2. Starting checkpoint and repository verification

The accepted Headless Test Player measurement checkpoint is:

`3d3149abaf10a1dd99a96366c3b33e259a473146`

The subsequent ROM investigation reported starting HEAD:

`12703b7be50d1aa5345f44aff44df5f944818a7e`

Before editing:

1. Inspect the current branch, HEAD, upstream, and Git status.
2. Determine the relationship between these commits.
3. Confirm that the accepted measurement infrastructure remains present.
4. Identify existing tracked modifications and untracked files.
5. Preserve all unrelated material.

Do not assume the current HEAD must equal the earlier checkpoint.

Do not reset, clean, restore, discard, or overwrite existing work.

Do not create an alternate worktree.

Do not stage, commit, or push.

If the accepted measurement infrastructure is missing or the current baseline cannot be established safely, stop before modifying gameplay.

## 3. Review authoritative evidence

Read:

- `.github/copilot-instructions.md`
- `Tempest Headless Test Player Design Plan.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- The accepted Headless Test Player measurement checkpoint report.
- The firing-measurement telemetry implementation report.
- The accepted Atari ROM Flipper firing architecture investigation:

`AI-Logs/Reports/2026-12-15-atari-rom-flipper-firing-architecture-investigation-report.md`

Use current C# source and targeted project-local ROM disassembly references to verify implementation details.

Do not repeat the completed ROM investigation.

Do not search the internet for another disassembly.

## 4. Confirmed ROM firing architecture

The Atari ROM uses one shared enemy-firing phase:

`state_04 → enm_shoot`

For ordinary Flippers, Tankers, and Spikers, this mechanism includes:

- Shared firing-phase scheduling.
- Individual actor eligibility.
- Per-actor firing delays.
- Shared random-pressure thresholds.
- Shared projectile capacity.
- Shared RNG consumption.
- Successful-shot delay reload.

The ROM evaluates enemy slots in descending slot order.

It does not establish a global one-shot-per-phase restriction.

The C# implementation should reproduce the relevant behavior using maintainable architecture.

It does not need to duplicate the original 6502 data structures.

## 5. Integrate Flippers into the shared firing-opportunity scheduler

Modify the existing firing update so ordinary Flippers use the same opportunity-ready signal as Tankers and production Spikers.

Requirements:

1. Flippers must not advance firing delays on non-opportunity simulation updates.
2. Flippers must not perform firing probability checks on non-opportunity updates.
3. Flippers must not allocate projectiles outside the shared firing-opportunity mechanism.
4. Eligible Flippers must receive the appropriate evaluation when a shared opportunity occurs.
5. Preserve existing Flipper depth, state, eligibility, and lifecycle rules unless the accepted ROM evidence explicitly requires otherwise.
6. Preserve per-Flipper firing-delay state.
7. Preserve existing shared pressure thresholds.
8. Preserve shared projectile capacity.
9. Preserve random-before-capacity decision ordering.
10. Preserve the existing gameplay RNG instance.

Do not add another scheduler.

Do not introduce a Flipper-specific firing-frequency override.

Do not change the nominal default of approximately 27.34375 Hz.

Do not change the meaning of `--enemy-firing-hz`.

## 6. Shared firing-phase ordering

The ROM evaluates enemy slots rather than separate species groups.

The current C# implementation uses species-oriented update paths.

Determine the smallest maintainable way to place Flipper, Tanker, and Spiker firing evaluations under one shared opportunity phase.

### Requirements

- Use one opportunity-ready phase.
- Evaluate each eligible actor at most once per opportunity.
- Preserve deterministic evaluation.
- Preserve existing actor identities and lifecycle ownership.
- Preserve independent firing delays.
- Preserve shared active-shot pressure.
- Preserve one gameplay RNG stream.
- Do not introduce a global one-shot restriction.
- Do not introduce arbitrary species-priority rules.

### Ordering safeguard

Do not invent a mapping between C# actors and Atari ROM enemy slots.

If an existing stable actor ordering can be justified from current implementation and ROM evidence, reuse it.

If exact ROM-equivalent ordering cannot be established, use the smallest documented deterministic C# translation consistent with the shared firing phase.

Clearly classify that ordering as a project translation rather than ROM-verified behavior.

Do not undertake a broader enemy-slot architecture redesign.

If a safe shared firing phase cannot be implemented without substantial redesign, stop and report the limitation.

## 7. Preserve firing decision semantics

Retain existing governor behavior.

For each eligible actor:

1. Apply the existing firing-delay rules.
2. Determine readiness.
3. Apply the existing random-pressure check.
4. Apply shared projectile-capacity restrictions.
5. Allocate a projectile only on successful firing.
6. Reload the actor's delay according to the existing mechanism.

Preserve the established ordering of random checks and capacity checks.

Do not change:

- Pressure thresholds.
- Holdoff constants.
- Projectile speeds.
- Projectile rendering.
- Enemy movement.
- Enemy admission.
- Enemy lifecycle behavior.
- RNG algorithm.
- RNG seed handling.
- Cargo behavior.
- Player controls.

Do not add per-level exceptions.

## 8. Pulsar and Fuseball safeguard

The ROM investigation identified `$40` shooter-flag bits associated with Pulsars and Fuseballs.

**Those flags do not establish that either enemy produces conventional projectiles or that Pulsar pulsing is controlled by `enm_shoot`.**

Neal's arcade observations do not establish conventional projectile firing by these enemies.

This milestone does not authorize resolving that question.

### Explicit prohibitions

Do not:

- Investigate Pulsar or Fuseball firing flags further.
- Modify Pulsar or Fuseball firing behavior.
- Modify Pulsar pulse timing or hazardous-lane behavior.
- Modify Fuseball movement or collision behavior.
- Change their firing eligibility.
- Introduce projectile generation for either species.
- Add Pulsars or Fuseballs to the corrected shared firing phase merely because their ROM flags include `$40`.
- Reinterpret Pulsar pulsing as projectile firing.
- Change their lifecycle, presentation, audio, or level configuration.
- Implement adaptive Test Player strategies for either species.

Preserve their existing manually accepted behavior.

If targeted source inspection reveals that excluding either species prevents a correct Flipper/Tanker/Spiker integration, stop and report the dependency.

Do not expand scope without Neal's authorization.

Record the ROM flag interpretation as deferred and unresolved.

## 9. Preserve Headless Test Player telemetry

The accepted measurement infrastructure must remain functional.

Preserve:

- Physical actor identity.
- Lifetime identity.
- Ordinary versus cargo Flipper classification.
- Eligible firing-decision counts.
- Rejected firing decisions.
- Successful projectile allocations.
- Shot histories.
- Exposure and censoring.
- Per-run and per-seed summaries.
- Paired A/B support.
- Randomized sampling.
- Telemetry passivity.

Flipper opportunity counts and successful-shot histories may legitimately change after correcting their schedule.

Do not modify telemetry definitions merely to preserve previous numerical results.

Telemetry must continue to observe actual gameplay decisions without influencing them.

## 10. Focused automated validation

Implement or update narrowly scoped tests.

### A. Shared opportunity gate

Verify:

- No Flipper firing evaluation on non-opportunity ticks.
- No Flipper firing-delay advancement on non-opportunity ticks.
- Flippers, Tankers, and Spikers participate in shared opportunities.
- Each eligible actor is evaluated at most once per opportunity.

### B. Firing delays and probability

Verify:

- Per-actor firing delays remain independent.
- Successful shots reload the correct delay.
- Random rejection preserves established delay behavior.
- Capacity rejection preserves established delay behavior.
- Existing governor pressure thresholds remain unchanged.

### C. Shared projectile capacity

Use a bounded mixed-species scenario.

Verify:

- All three species share projectile capacity.
- Capacity restrictions apply consistently.
- Full capacity prevents further projectile allocation.
- No separate species-specific projectile pool is introduced.

### D. Evaluation order and RNG

Verify:

- Deterministic actor evaluation order.
- Deterministic RNG consumption for a fixed seed.
- No duplicated firing evaluation.
- Random-before-capacity behavior.
- Correct mixed-species opportunity handling.

### E. Telemetry passivity

Run bounded telemetry-enabled and telemetry-disabled comparisons.

Include Level 1 and Level 7.

Verify identical:

- Gameplay RNG calls and results.
- Player inputs.
- Per-tick gameplay state.
- Enemy behavior.
- Successful projectile allocations.

Telemetry must not affect gameplay.

### F. Cadence diagnostic

Verify that `--enemy-firing-hz` now governs Flipper opportunities as well as Tanker and Spiker opportunities.

The previous Level 1 cadence-insensitive negative-control expectation is obsolete after this correction.

Replace it with tests for:

- Deterministic repeatability at a fixed cadence.
- Correct shared scheduling.
- Appropriate firing-opportunity changes when cadence changes.
- No telemetry-induced gameplay changes.

Do not retain an obsolete test solely because it previously passed.

### G. Existing regressions

Run relevant tests covering:

- Flipper firing.
- Tanker firing.
- Spiker firing.
- Cargo identity.
- Enemy lifecycle.
- Headless gameplay.
- Firing governor behavior.
- Deterministic playback.

Run the appropriate Release build.

Run `git diff --check`.

All potentially long-running operations must have explicit time and hang-timeout bounds.

## 11. Existing baseline failures and recordings

The accepted checkpoint documents ten pre-existing full-suite failures:

- One Level 3 / ExitZoom accepted-recording mismatch.
- Two Level 6 firing tests.
- Five Level 15 Fuseball/identity tests.
- Two Level 26 cargo reconstruction tests.

Do not reopen unrelated issues merely because they remain failing.

However, this milestone changes firing behavior, so failure signatures may change.

Document any changes rather than automatically classifying them as inherited.

### Accepted gameplay recording

Preserve the existing Levels 1–16 recording.

Do not regenerate it.

A shared firing-schedule correction may legitimately cause deterministic playback divergence.

Distinguish:

- Expected divergence caused by the authorized correction.
- Existing baseline mismatch.
- Unrelated gameplay regression.
- New runtime failure.

Do not report failed playback validation as passed.

## 12. Scope exclusions

Do not:

- Modify Pulsar or Fuseball behavior.
- Change Flipper movement or lane-change behavior.
- Change Tanker cargo composition or release.
- Change Spiker movement or Spike construction.
- Tune enemy-firing frequency.
- Change projectile speed or rendering.
- Introduce new player strategies.
- Expand the Test Player to additional levels.
- Run statistical firing-frequency experiments.
- Launch MAME.
- Install or investigate MAME MCP.
- Launch the interactive game.
- Regenerate recordings.
- Commit or push.

## 13. Documentation and reporting

Preserve this prompt under:

`AI-Logs/Prompts/`

Create a dated implementation report under:

`AI-Logs/Reports/`

The report must include:

### A. Executive disposition

Use:

- COMPLETE
- PARTIAL
- BLOCKED

### B. Implementation

Identify changed files and explain the shared firing-phase integration.

### C. Actor ordering

Document the evaluation order and its evidence.

Distinguish ROM-backed behavior from C# translation decisions.

### D. Gameplay effects

Explain expected changes to Flipper firing opportunities, RNG consumption, and shared projectile pressure.

Do not invent statistical conclusions.

### E. Telemetry

Explain how the accepted measurement infrastructure was preserved.

### F. Validation

Provide exact commands, pass/fail counts, skipped tests, and blocked checks.

### G. Existing discrepancies

Separate inherited failures, new regressions, and expected playback divergence.

### H. Deferred questions

Preserve unresolved arcade timing and Pulsar/Fuseball flag interpretation without investigating them.

### I. Manual validation

Provide an appropriate command for Neal to launch and manually compare the affected gameplay.

Do not launch the interactive game yourself.

### J. Repository status

List changed files and confirm no commit or push occurred.

## 14. Completion requirements

Before reporting COMPLETE:

1. Confirm Flippers use the shared opportunity scheduler.
2. Confirm Tanker and Spiker firing remains functional.
3. Confirm deterministic mixed-species evaluation.
4. Confirm shared projectile capacity.
5. Confirm correct RNG ordering.
6. Confirm telemetry passivity.
7. Run focused automated validation.
8. Run relevant regression tests.
9. Complete a Release build.
10. Run `git diff --check`.
11. Review the final diff for scope compliance.
12. Confirm Pulsar and Fuseball behavior remains unchanged.

If required validation is blocked, timed out, or inconclusive, report PARTIAL or BLOCKED.

Do not weaken tests or alter unrelated gameplay to obtain a passing result.

## 15. Final response

Provide a concise summary containing:

1. Implementation disposition.
2. Shared firing architecture changes.
3. Actor ordering decision.
4. Expected gameplay consequences.
5. Exact validation results.
6. Remaining discrepancies.
7. Manual launch command.
8. Report location.
9. Confirmation that Pulsar/Fuseball behavior was preserved.
10. Confirmation that no commit or push occurred.

Stop after automated validation.

Await Neal's manual acceptance before any closeout.

TEMPEST-END-SHARED-ENEMY-FIRING-FLIPPER-INTEGRATION
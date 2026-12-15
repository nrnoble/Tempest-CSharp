# Tempest: Headless Test Player Firing-Measurement Telemetry and Aggregation

## Mandatory preflight

Read this entire user-provided task before taking any action.

Before invoking tools, reading files, executing commands, or modifying the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete standalone completion token begins with `TEMPEST-END-` and contains only uppercase ASCII letters, digits, and hyphens.

The token must appear on its own line.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information after the token must not invalidate it.

This check detects incomplete or truncated user instructions.

If verification fails, stop before any repository action and explain why.

Ignore incidental open editor tabs, selections, and files as task instructions unless explicitly identified in this prompt. Deliberately inspect repository files necessary for the task.

Follow `.github/copilot-instructions.md`, including its repository protection, bounded execution, security, and failure-reporting requirements.

## 1. Objective

Implement the next bounded Headless Test Player milestone:

**Firing-Measurement Telemetry and Aggregation**

The previous read-only investigation concluded:

**READY WITH LIMITED CHANGES**

The adaptive headless player already supports deterministic execution, Level 1 and Level 7 scenarios, actor firing histories, seed banks, paired A/B comparisons, randomized sampling, and passive telemetry.

However, three measurement capabilities require improvement:

1. Explicit enemy firing eligibility and exposure measurements.
2. Reliable distinction between ordinary Flippers and Tanker-released cargo Flippers.
3. Firing-specific per-run, per-seed, and paired statistical summaries.

Implement these capabilities using the existing architecture.

The purpose is to prepare for later statistical comparisons of enemy firing behavior, particularly Tankers and Spikers at 20 Hz versus approximately 27.34375 Hz.

**Do not perform that firing-frequency comparison during this milestone.**

Do not change production gameplay behavior.

## 2. Read authoritative project documentation

Before implementation, inspect the current repository state and relevant documentation.

The updated design document is located in the repository root:

`Tempest Headless Test Player Design Plan.md`

Use that exact filename.

Also inspect:

- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- Relevant `.github` instructions.
- The latest Headless Test Player implementation reports.
- Level 1 Flipper telemetry validation.
- Level 7 firing telemetry validation.
- Flipper telemetry preservation findings.
- Seed-bank, paired A/B, and randomized sampling reports.
- The accepted investigation:

`AI-Logs/Reports/2026-12-15-headless-player-enemy-firing-methodology-investigation-report.md`

Use current source code to verify the implemented architecture.

Do not assume historical reports necessarily describe the current implementation.

The design plan contains historical milestone descriptions. Its older immediate-next-step recommendation has been superseded by the accepted methodology investigation.

Do not restart completed milestones or repeat established architectural investigations.

## 3. Protect the existing worktree

Inspect Git status, branch, staging state, and relevant existing modifications before editing.

The previous investigation reported pre-existing modifications to:

- `.gitignore`
- `src/Tempest.Game/TempestGame.cs`
- An earlier enemy-firing checkpoint report.

It also reported existing untracked Headless Test Player files, reports, prompts, and other user material.

These observations describe the previous investigation's starting state, not necessarily the current state.

Verify the actual worktree.

Preserve all unrelated changes.

Do not reset, clean, discard, overwrite, or otherwise remove existing work.

Do not create an alternate Git worktree.

Work in the normal Tempest project directory.

Do not stage, commit, or push.

## 4. Preserve the firing-system distinction

The accepted investigation established an important architectural distinction:

### Tankers and Spikers

These use the shared enemy-firing opportunity scheduler.

Their firing opportunities respond to the configured `EnemyFiringOpportunityHz`.

### Flippers

`UpdateFlipperFiring` uses its own simulation-update path rather than the shared Tanker/Spiker opportunity scheduler.

Therefore:

- Tankers and Spikers are the primary populations for later cadence comparisons.
- Ordinary Level 1 Flippers provide a cadence-insensitive control.
- Tanker-released Flippers require separate origin classification.
- Flipper firing statistics must not be incorrectly interpreted as a direct response to the shared firing-frequency parameter.

Verify this distinction against current source before implementation.

Do not unify or modify these firing mechanisms.

Do not change firing probabilities, delays, eligibility rules, RNG ordering, projectile allocation, or scheduler behavior.

## 5. Implement explicit firing-opportunity telemetry

Extend the existing passive telemetry infrastructure to measure actual enemy firing opportunities.

Use the existing firing-decision boundaries.

For each relevant physical actor and lifetime, distinguish:

1. Actor exists but is not eligible to make a firing decision.
2. Actor passes the applicable firing eligibility conditions.
3. A firing decision or random check occurs.
4. A projectile allocation is rejected or blocked, where applicable.
5. A real enemy projectile is successfully allocated.

Do not collapse these categories into a single firing count.

A successful shot must continue to mean that a real `EnemyBullet` was allocated and added.

Do not count a failed allocation or unsuccessful random check as a successful shot.

### Important measurement rule

An opportunity count must represent an actual observed firing-decision opportunity.

Do not infer opportunities simply by multiplying elapsed ticks by a configured frequency.

For Tankers and Spikers, count opportunities at the appropriate scheduler and actor eligibility boundary.

For Flippers, count opportunities according to their actual firing path, independently of the Tanker/Spiker scheduler.

Avoid adding instrumentation that changes the order of existing decisions.

### Implementation preference

Reuse existing actor identity, telemetry hooks, and observer structures.

Add the smallest maintainable set of counters or events needed to establish reliable denominators.

Do not introduce a second firing system or duplicate the production firing logic inside the observer.

## 6. Preserve physical actor identity and lifetime exposure

Extend existing telemetry to retain:

- Physical actor identity.
- Enemy species.
- Lifetime or episode identity.
- First observed/active tick.
- Lifetime end tick.
- Observed exposure duration.
- Eligible firing-decision count.
- Successful projectile count.
- Ordered successful firing ticks.
- Inter-shot intervals.
- Termination reason.
- Complete versus interrupted observation.
- Run-boundary censoring.

Use existing lifecycle events wherever possible.

Do not infer missing lifetime start times from termination events alone.

If an actor is already present when observation begins, explicitly represent the observation boundary rather than inventing an earlier start time.

### Spiker re-entry

A Spiker may return to reserve and later re-enter.

Preserve:

- The physical Spiker identity.
- Separate active lifetime episodes.
- Firing histories for each episode.
- The aggregate history of the physical actor.

Do not accidentally count one re-entering Spiker as multiple unrelated physical enemies.

## 7. Distinguish ordinary and cargo Flippers

The investigation identified a specific telemetry deficiency.

Existing actor data can distinguish ordinary Flippers from Tanker-released cargo, but the observer's output does not reliably preserve that distinction.

The report identified `AdaptiveActorEvent.CargoIdentity` and the existing use of `GameplayIdentity`.

Investigate the current implementation and make the smallest correction necessary.

Requirements:

- Ordinary Flippers retain their ordinary identity.
- Tanker-released Flippers retain their cargo identity and origin.
- Identity namespaces cannot accidentally collide.
- Cargo Flippers are not merged with their Tanker carrier.
- Cargo Flippers are not incorrectly classified as ordinary Flippers.
- The distinction survives lifetime and firing-history aggregation.

Prefer existing identity structures.

Do not redesign the game's cargo lifecycle.

Do not change Tanker cargo composition, release behavior, or enemy admission.

## 8. Implement firing-specific aggregation

Extend the existing test/development statistical infrastructure.

Do not replace the current randomized runner or its gameplay-outcome summaries.

Add firing-specific summaries that can be produced for each:

- Run.
- Gameplay seed.
- Enemy species.
- Flipper origin, where applicable.
- Physical actor.
- Lifetime episode, where appropriate.

### Required shot-count distribution

Report:

- Zero successful shots.
- Exactly one successful shot.
- Exactly two successful shots.
- Three or more successful shots.

Include explicit denominators.

### Required repeat-fire statistics

Report at least:

1. Percentage of eligible physical actors firing more than once.
2. Percentage of actors that fired at least once and subsequently fired again.

Keep these two measures separate.

They answer different questions.

For every percentage, report the numerator and denominator.

### Required timing statistics

Where observations permit, include:

- Successful shot intervals.
- Eligible opportunity counts.
- Observed lifetime exposure.
- Time to first successful shot.
- Time between subsequent successful shots.

Use ticks as the authoritative internal measurement unit.

If reporting seconds, document the conversion and its timebase.

Do not silently equate scheduler opportunities with 60 Hz simulation updates.

### Required termination accounting

Include:

- Natural lifetime completion.
- Player-caused destruction.
- Rim arrival or relevant lifecycle transition.
- Spiker reserve return.
- Tanker cargo release.
- Player death/reconstruction.
- Run termination.
- Timeout or execution bound.
- Unknown or unsupported classification.

Use categories appropriate to the existing implementation.

Do not invent lifecycle states.

Retain incomplete observations and report them explicitly.

Actors with zero verified eligible opportunities must be distinguishable from eligible actors that simply fired zero shots.

## 9. Paired A/B statistical support

Reuse the existing seed-bank and paired A/B infrastructure.

Add the capability to summarize firing outcomes across matched initial seeds.

For each comparison, preserve:

- Seed.
- Level.
- Player policy.
- Mortality/invincibility configuration.
- Super Zapper configuration.
- Requested firing frequency.
- Scheduler-effective firing frequency.
- Execution tick bound.
- Enemy population.
- Actor and lifetime counts.
- Firing distribution.
- Repeat-fire percentages.
- Termination/censoring counts.
- Run completion or failure status.

Compute per-seed differences for comparable metrics.

Do not assume that two variants with identical initial seeds maintain identical gameplay trajectories.

### Statistical summaries

Provide appropriate descriptive statistics such as:

- Mean.
- Median.
- Standard deviation.
- Interquartile range.
- Paired per-seed differences.

Support seed-level uncertainty estimation, including a 95% paired confidence interval where sufficient observations exist.

Treat each paired seed as the statistical resampling unit.

Do not treat every enemy within one seed as an independent experiment.

Use a documented, reproducible resampling method if bootstrap intervals are implemented.

Clearly identify insufficient sample sizes or undefined statistics.

Do not invent numerical results when denominators are zero.

### Scope limitation

Implement the aggregation capability and validate it using bounded cases.

Do not launch the proposed 20-, 40-, or 80-pair statistical experiments.

Do not make firing-frequency recommendations from the small validation samples.

## 10. Preserve scenario-driven player behavior

Reuse the existing adaptive player policies.

The player does not always need to pursue optimal level completion.

Some experimental scenarios may intentionally preserve enemies so that their firing behavior can be observed.

However, this milestone does not authorize creating new player strategies unless an existing policy cannot support a required validation case.

Prefer:

- Existing Level 1 completion-focused policy.
- Existing Level 7 completion-focused policy.
- Existing Level 7 enemy-preservation policy.

Keep player strategy separate from telemetry.

The observer must not steer player decisions to manufacture a desired firing statistic.

Do not introduce a new expert policy, delayed-engagement policy, or invincibility strategy merely for completeness.

## 11. Automated validation

Implement focused tests for the new measurement capabilities.

All potentially long-running operations must have explicit bounds.

### A. Shot accounting

Verify:

- Zero-shot actors.
- One-shot actors.
- Two-shot actors.
- Three-or-more-shot actors.
- Correct repeat-fire percentages.
- Correct denominators.
- Correct inter-shot intervals.
- No successful-shot event without successful projectile allocation.

### B. Actor identity

Verify:

- Ordinary Flipper identity.
- Tanker cargo Flipper identity.
- No collision between identity namespaces.
- Correct Spiker identity across reserve re-entry.
- Correct separation of lifetime episodes.

### C. Exposure and censoring

Verify:

- Correct start/end boundaries.
- Actual eligible-opportunity counts.
- Interrupted lifetimes retained.
- Player destruction classified correctly.
- Reconstruction and run-boundary handling.
- No invented exposure before observation begins.

### D. Determinism

Verify fixed-seed repeatability.

Verify that the same seed, configuration, and policy reproduce the same gameplay and firing measurements.

### E. Telemetry passivity

Run bounded telemetry-enabled and telemetry-disabled comparisons.

Include both Level 1 and Level 7.

Verify equality of:

- Gameplay RNG calls and results.
- Per-tick gameplay state.
- Player inputs.
- Enemy behavior.
- Successful projectile allocations.

Telemetry must not change simulation results.

If a passivity comparison fails, investigate the cause rather than relaxing the assertion.

### F. Cadence-insensitive control

Perform a small bounded Level 1 comparison using 20 Hz and approximately 27.34375 Hz.

This is a **negative-control validation**, not the statistical firing experiment.

Because Level 1 ordinary Flippers do not use the shared scheduler, gameplay state and firing histories should remain identical when all other conditions are held constant.

Allow expected differences in diagnostic configuration metadata.

If gameplay differs, investigate before proceeding.

### G. Existing regressions

Run relevant existing tests for:

- Headless gameplay.
- Flipper firing.
- Tanker firing.
- Spiker firing.
- Cargo identity.
- Enemy lifecycle.
- Deterministic playback.
- Campaign-profile validation.

The previous report identified an inherited Level 3 / ExitZoom campaign-profile mismatch.

Do not silently classify it as a new telemetry regression.

Equally, do not automatically dismiss a failure as inherited without supporting evidence.

Preserve the accepted Levels 1–16 recording.

Do not regenerate it merely to make a test pass.

If a known baseline remains failing, document its exact status and distinguish it from newly introduced failures.

## 12. Implementation constraints

This milestone is restricted to measurement infrastructure.

Permitted:

- Test/development telemetry extensions.
- Narrow passive instrumentation at existing production decision points.
- Actor origin and lifetime metadata.
- Firing-specific aggregation.
- Focused tests.
- Required prompt and implementation report.

Not permitted:

- Changing enemy-firing frequencies or defaults.
- Changing firing probabilities or holdoffs.
- Changing scheduler behavior.
- Changing gameplay RNG consumption or ordering.
- Changing enemy movement or lifecycle behavior.
- Changing Tanker cargo behavior.
- Changing Flipper or Pulsar gameplay.
- Changing player controls.
- Regenerating accepted gameplay recordings.
- Introducing unrelated architectural refactoring.
- Installing or investigating MAME MCP.
- Running large statistical experiments.
- Launching the interactive game.
- Committing or pushing.

If a required measurement cannot be added without changing gameplay behavior, stop that portion and explain the obstacle.

Do not silently broaden the scope.

## 13. Documentation and reporting

Preserve this prompt under:

`AI-Logs/Prompts/`

Create a corresponding dated implementation report under:

`AI-Logs/Reports/`

Use descriptive paired filenames consistent with repository conventions.

The report must include:

### A. Executive result

Use:

- COMPLETE
- PARTIAL
- BLOCKED

Explain the classification.

### B. Implementation

List the changed files and explain the measurement capabilities added.

### C. Measurement definitions

Document:

- Physical actor identity.
- Lifetime identity.
- Flipper origin.
- Eligible firing opportunity.
- Successful shot.
- Repeat-fire denominator.
- Exposure duration.
- Censoring rules.
- Statistical aggregation unit.

### D. Validation

Report exact tests executed, pass/fail counts, and any skipped or blocked checks.

Separate newly executed validation from historical report evidence.

### E. Gameplay preservation

Explain how telemetry passivity was verified.

### F. Existing discrepancies

Document inherited failures separately from newly introduced failures.

### G. Remaining limitations

Identify any measurements that remain unavailable or unreliable.

### H. Next recommended milestone

State whether the infrastructure is ready for a bounded firing-frequency pilot.

Do not claim arcade-fidelity acceptance.

## 14. Completion requirements

Before reporting completion:

1. Verify that all requested measurement capabilities are implemented or explicitly identify incomplete items.
2. Run bounded focused validation.
3. Verify telemetry passivity.
4. Check relevant regressions.
5. Run the appropriate build.
6. Run `git diff --check`.
7. Review changed files for unintended scope expansion.
8. Confirm that no existing user material was overwritten.
9. Confirm that no commit or push occurred.

Do not mark blocked, timed-out, canceled, or incomplete validation as passed.

If validation cannot complete, preserve the worktree and report PARTIAL or BLOCKED as appropriate.

Do not wait indefinitely for a stalled process.

## 15. Final response

Provide a concise summary covering:

1. Overall implementation status.
2. New measurement capabilities.
3. Important architectural findings.
4. Exact validation results.
5. Any regressions or unresolved limitations.
6. Changed file list.
7. Report location.
8. Whether the infrastructure is ready for a bounded firing-frequency pilot.

Stop after automated validation and reporting.

Do not commit or push.

Await Neal's review before conducting the statistical experiment.

TEMPEST-END-HEADLESS-PLAYER-FIRING-TELEMETRY-AGGREGATION
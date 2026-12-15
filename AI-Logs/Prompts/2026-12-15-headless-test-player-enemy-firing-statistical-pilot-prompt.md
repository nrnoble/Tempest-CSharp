# Tempest: Headless Test Player Enemy-Firing Statistical Pilot

## Mandatory preflight

Read this entire user-provided task before taking any action.

Before invoking tools, reading files, executing commands, or modifying the repository, locate exactly one complete standalone completion token beginning with `TEMPEST-END-`.

The token must contain only uppercase ASCII letters, digits, and hyphens and appear on its own line.

Automatically appended VS Code context, reminders, attachment metadata, and tagged-file information after the token must not invalidate it.

This check detects incomplete or truncated user instructions.

If verification fails, stop before any repository action and explain why.

Ignore incidental open editor tabs, selections, and files as task instructions unless explicitly identified here.

Deliberately inspect repository files necessary for the task.

Follow `.github/copilot-instructions.md`, including its security, repository protection, bounded execution, documentation, and failure-reporting requirements.

## 1. Objective

Conduct the first bounded statistical enemy-firing experiment using the accepted adaptive Headless Test Player and firing-measurement infrastructure.

Compare two existing enemy-firing opportunity frequencies:

- **20 Hz**
- **27.34375 Hz**

Measure their effects on:

- Ordinary Flippers.
- Tankers.
- Spikers.

The purpose is to obtain reproducible C# firing statistics and determine whether the existing measurement methodology is sufficiently reliable for larger comparisons.

This is an experimental measurement milestone.

It is not authorization to change gameplay, calibrate the default frequency, or claim exact arcade fidelity.

## 2. Starting checkpoint

The accepted shared enemy-firing integration was committed and pushed as:

`f92714e153ec325d0fe03655554cff52148a84b5`

Commit subject:

`Accept shared enemy-firing integration for Flippers Tankers and Spikers`

Verify the current repository state before proceeding.

Inspect:

- Branch and HEAD.
- Upstream.
- Git status.
- Existing modifications.
- Untracked material.

Preserve all unrelated changes.

Do not reset, clean, restore, discard, stage, commit, or push.

Do not create an alternate Git worktree.

The only authorized repository additions are the paired experimental prompt and report. Any generated experimental data must be stored in the project's appropriate ignored temporary location.

## 3. Review existing evidence

Read:

- `.github/copilot-instructions.md`
- `Tempest Headless Test Player Design Plan.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- The accepted Headless Test Player measurement checkpoint report.
- The firing-measurement methodology investigation.
- The firing-measurement telemetry and aggregation implementation report.
- The test-failure reconciliation report.
- The shared enemy-firing integration report.
- The shared enemy-firing formal closeout report.

Use current source to verify the implemented experimental infrastructure.

Do not repeat completed architectural investigations.

## 4. Preserve the accepted firing architecture

The accepted C# implementation now uses one shared firing-opportunity phase for:

- Flippers.
- Tankers.
- Production Spikers.

The implementation preserves:

- Per-actor firing delays.
- Shared projectile capacity.
- Shared pressure thresholds.
- Random-before-capacity ordering.
- One gameplay RNG stream.
- Passive firing telemetry.

The current C# evaluation order is:

**Tankers → Flippers → Spikers**

This remains a project translation rather than a verified reproduction of Atari's enemy-slot order.

Do not modify this architecture.

The existing default of approximately 27.34375 Hz remains a project timing translation, not a measured MAME runtime frequency.

## 5. Experimental populations

Measure each enemy species separately.

### A. Level 1: Ordinary Flippers

Use production Level 1.

Collect:

- Number of physical Flippers.
- Eligible firing opportunities.
- Successful shots.
- Zero-shot actors.
- One-shot actors.
- Two-shot actors.
- Three-or-more-shot actors.
- Repeat-fire percentages.
- Firing intervals.
- Observed lifetime exposure.
- Termination and censoring information.

Flippers now participate in the shared firing scheduler.

Therefore, Level 1 is no longer a cadence-insensitive negative control.

It is a legitimate response population.

### B. Level 7: Tankers

Use production Level 7.

Collect the same firing statistics.

Pay particular attention to:

- Tanker repeat-fire frequency.
- Number of Tankers firing more than once.
- Number firing three or more times.
- Inter-shot intervals.
- Lifetime exposure.
- Projectile-capacity restrictions where available.

### C. Level 7: Spikers

Measure Spikers separately from Tankers.

Preserve physical identity across reserve re-entry.

Report both:

- Physical-actor firing histories.
- Individual active lifetime episodes.

Do not count one returning Spiker as multiple unrelated physical enemies.

### D. Tanker-released Flippers

Preserve cargo-origin information.

Report Tanker-released Flippers separately from ordinary Flippers.

Do not combine these populations.

Cargo-specific statistical conclusions require validated real Tanker-cargo telemetry. If that validation remains incomplete, report cargo measurements as diagnostic only and do not use them to select a firing frequency.

## 6. Experimental player policies

Use existing adaptive-player policies.

### Primary scenario

Use the existing completion-focused policies with:

- Normal mortality.
- Super Zapper disabled.
- Fixed scenario configuration.
- Identical player policy for both firing frequencies.
- Identical execution bounds.

### Optional diagnostic scenario

The existing Level 7 enemy-preservation policy may be used if the primary pilot demonstrates that player destruction prevents sufficient firing observations.

This must be separately labeled.

Do not pool preservation-policy measurements with normal completion-oriented measurements.

Do not introduce new player strategies.

Do not enable invincibility unless a separately justified diagnostic need is established.

Do not modify player decision logic merely to improve experimental results.

## 7. Seed selection

Use the existing deterministic seed-generation infrastructure.

### Pilot size

Begin with:

**20 paired gameplay seeds per scenario.**

Each seed must be tested once at 20 Hz and once at 27.34375 Hz.

Use the same:

- Initial gameplay seed.
- Level.
- Player policy.
- Starting conditions.
- Mortality settings.
- Super Zapper configuration.
- Tick limit.
- Telemetry configuration.

Change only the firing-opportunity frequency.

### Seed selection rules

Generate the seed list once using a documented sampling seed.

Preserve the exact ordered seed list.

Do not search for favorable seeds.

Do not discard difficult seeds.

Do not replace unsuccessful runs.

The previously established seeds 4225 and 1981 may be retained as separate deterministic smoke fixtures, but must not be presented as representative statistical samples.

Identical initial seeds do not guarantee identical later gameplay trajectories after firing frequencies diverge.

Treat the comparison as paired by initial seed and scenario, not by identical subsequent RNG calls or enemy histories.

## 8. Execution bounds

Use explicit bounds for:

- Individual simulation runs.
- Total simulation ticks.
- Number of seed pairs.
- Statistical resampling.
- Test execution.
- Process execution.
- Overall experimental duration.

Reuse the existing bounded runner.

Do not permit unbounded retries.

Do not silently replace failed or timed-out runs.

If the pilot exceeds its expected execution duration without meaningful progress, stop and report the completed observations.

Do not increase the sample size automatically.

Do not proceed to 40 or 80 seed pairs during this milestone.

## 9. Measurement definitions

Use the accepted telemetry definitions.

### Successful shot

A successful shot means a real enemy projectile was allocated and inserted into the game.

Do not count:

- Eligibility checks.
- Failed random checks.
- Capacity-rejected attempts.
- Inferred firing opportunities.

as successful shots.

### Eligible firing opportunity

Use actual observed eligible firing decisions.

Do not infer opportunity counts by multiplying elapsed time by the configured frequency.

### Repeat-fire measurements

Report both:

1. Percentage of eligible physical actors firing more than once.
2. Percentage of actors that fired at least once and subsequently fired again.

For each percentage, include its numerator and denominator.

These are different measurements and must not be confused.

### Shot-count distribution

Report:

- Zero shots.
- Exactly one shot.
- Exactly two shots.
- Three or more shots.

### Lifetime exposure

Retain:

- First observed tick.
- Lifetime end tick.
- Eligible firing decisions.
- Successful shots.
- Complete versus interrupted lifetime.
- Termination reason.

Do not silently exclude zero-shot enemies or incomplete lifetimes.

Actors with no verified eligible opportunities must be reported separately.

## 10. Statistical analysis

Use the existing firing-specific aggregation infrastructure.

For each species and frequency, report:

- Number of runs.
- Number of physical actors.
- Number of eligible actors.
- Successful-shot distribution.
- Repeat-fire percentages.
- Inter-shot interval statistics.
- Lifetime exposure statistics.
- Censoring and termination counts.
- Player deaths.
- Level completion outcomes.
- Timeouts and infrastructure failures.

### Paired comparison

Calculate per-seed differences between 20 Hz and 27.34375 Hz.

Report:

- Mean paired difference.
- Median paired difference.
- Standard deviation where appropriate.
- Interquartile range.
- A reproducible seed-level bootstrap confidence interval where supported.

Use the gameplay seed pair as the resampling unit.

Do not treat individual enemies within one seed as independent statistical replicates.

### Important statistical limitation

Twenty seed pairs constitute a pilot.

They do not guarantee sufficient precision to select the correct arcade firing frequency.

Do not claim statistical significance or arcade equivalence merely because a confidence interval excludes zero.

Report uncertainty honestly.

## 11. MAME comparison

Neal's manual observations remain the external arcade-fidelity reference.

Previously reported observations include:

- Tankers in C# originally fired repeatedly much more often than in MAME.
- Some C# Tankers fired three shots.
- Neal's subjective MAME estimate was that individual enemies fired more than once roughly 10–15% of the time.
- The accepted shared firing correction improved gameplay compared with the original implementation.
- Exact MAME firing cadence and repeat-fire statistics remain unmeasured.

Do not use the subjective 10–15% estimate as an automated acceptance threshold.

Do not tune the player or gameplay to manufacture that percentage.

Distinguish:

- Measured C# results.
- Neal's manual arcade observations.
- ROM-derived nominal timing.
- Unresolved MAME runtime behavior.

Do not launch MAME.

Do not install or investigate MAME MCP.

## 12. Validate measurement reliability

Before interpreting the pilot results, verify:

1. Both frequency settings are applied correctly.
2. Requested and scheduler-effective frequencies are recorded.
3. Seed pairing is correct.
4. The player policy is unchanged between variants.
5. Actor identity attribution is reliable.
6. Firing-opportunity denominators are populated.
7. Successful-shot histories agree with allocated projectiles.
8. Censoring and run termination are represented.
9. No seed or unsuccessful run is silently omitted.
10. Statistical aggregation uses the correct denominators.

### Telemetry passivity

Use the existing passivity tests or a small bounded validation where necessary.

Confirm that enabling telemetry does not alter gameplay for a fixed seed and firing frequency.

Do not require gameplay equality between different firing frequencies.

Those variants are expected to diverge.

If telemetry integrity or passivity fails, stop the experiment and report the problem.

Do not produce statistical conclusions from unreliable measurements.

## 13. Preserve existing gameplay and recordings

Do not modify:

- Production gameplay.
- Firing scheduler.
- Firing probabilities.
- Firing delays.
- Projectile capacity.
- RNG ordering.
- Enemy movement.
- Enemy lifecycle.
- Player policies.
- Pulsar behavior.
- Fuseball behavior.
- Accepted gameplay recordings.
- Durable gameplay specifications.

The accepted Levels 1–16 recording currently diverges after the shared firing correction.

This is a documented condition.

Do not regenerate the recording.

Do not rerun the known-failing campaign-profile test merely to reproduce its established mismatch.

Do not expand this experiment into unrelated regression repair.

## 14. Experimental output

Create a dated report under:

`AI-Logs/Reports/`

Preserve the prompt under:

`AI-Logs/Prompts/`

Store detailed machine-readable results, if generated, in the appropriate ignored experimental-output location.

The report must contain enough information to reproduce the experiment without depending solely on temporary files.

Include the seed-generation configuration and exact ordered seed list, or a durable reference to an explicitly preserved seed manifest.

Do not stage, commit, or push.

### A. Executive conclusion

Use one of:

- PILOT COMPLETE
- PILOT INCONCLUSIVE
- PARTIAL
- BLOCKED

Explain the disposition.

### B. Experimental configuration

Document:

- Current Git commit.
- Levels.
- Player policies.
- Seed-generation method.
- Seed list.
- Frequency settings.
- Requested and effective cadence.
- Tick limits.
- Run limits.
- Statistical method.

### C. Level 1 Flipper results

Report separate statistics for 20 Hz and 27.34375 Hz.

### D. Level 7 Tanker results

Report separate statistics for both frequencies.

### E. Level 7 Spiker results

Report separate statistics for both frequencies.

### F. Cargo Flipper observations

Report separately and identify any validation limitations.

### G. Paired comparison

Provide per-seed and aggregate differences.

### H. Statistical uncertainty

Explain sample size, variability, confidence intervals, and limitations.

### I. Gameplay outcomes

Include completion, death, timeout, and incomplete-run accounting.

### J. Measurement validation

Document telemetry integrity, passivity, and reproducibility checks.

### K. Interpretation

Explain what the results establish about C# firing behavior.

Do not claim exact MAME fidelity.

### L. Recommended next step

Recommend one bounded follow-up based on the actual results.

Possible outcomes include:

- Existing data is sufficient for a provisional comparison.
- A larger sample is justified.
- A measurement deficiency must be corrected.
- Player policy or enemy exposure requires a separately scoped diagnostic.
- Results remain inconclusive.

Do not automatically recommend more sampling.

### M. Repository status

Confirm that gameplay, tests, recordings, and durable specifications remain unchanged.

## 15. Final response

Provide a concise summary containing:

1. Pilot disposition.
2. Number of completed seed pairs.
3. Flipper results.
4. Tanker results.
5. Spiker results.
6. Most important differences between frequencies.
7. Statistical limitations.
8. Measurement validation status.
9. Recommended next milestone.
10. Report location.
11. Confirmation that no gameplay changes, commit, or push occurred.

Stop after reporting.

Await Neal's review before conducting additional experiments or changing the firing frequency.

TEMPEST-END-HEADLESS-PLAYER-ENEMY-FIRING-STATISTICAL-PILOT
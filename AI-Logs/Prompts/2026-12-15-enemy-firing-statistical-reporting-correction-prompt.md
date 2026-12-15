# Tempest: Enemy-Firing Statistical Reporting Correction

## Mandatory preflight

Read this entire user-provided task before taking any action.

Before invoking tools, reading files, executing commands, or modifying the repository, locate exactly one complete standalone completion token beginning with `TEMPEST-END-`.

The token must contain only uppercase ASCII letters, digits, and hyphens and appear on its own line.

Automatically appended VS Code context, reminders, attachment metadata, and tagged-file information after the token must not invalidate it.

This check detects incomplete or truncated user instructions.

If verification fails, stop before any repository action and explain why.

Ignore incidental open editor tabs, selections, and files as task instructions unless explicitly identified here.

Deliberately inspect repository files necessary for the task.

Follow `.github/copilot-instructions.md`, including its repository protection, bounded execution, security, documentation, and failure-reporting requirements.

## 1. Objective

Implement one narrowly scoped correction to the Headless Test Player's statistical reporting and aggregation.

The completed 20-pair enemy-firing pilot was audited.

The audit concluded:

**PILOT RESULTS VERIFIED WITH REPORTING CORRECTIONS**

The underlying gameplay measurements were internally consistent, but the paired statistical reporting contained defects.

Correct those defects without modifying gameplay, firing telemetry, or the original experimental observations.

This is a statistical reporting and validation milestone.

It is not a gameplay implementation or firing-frequency calibration milestone.

## 2. Starting state and repository protection

The accepted shared firing integration was committed as:

`f92714e153ec325d0fe03655554cff52148a84b5`

The statistical pilot and audit reported starting HEAD:

`f4dd07dd33c25ab7dff388e3f096753389a9b709`

Verify the current branch, HEAD, upstream, and worktree state.

Preserve all existing modifications and untracked material.

Do not reset, clean, restore, discard, overwrite, stage, commit, or push.

Do not create an alternate Git worktree.

The only authorized changes are:

- Narrowly scoped statistical aggregation/reporting code.
- Focused statistical tests.
- A new dated implementation report.
- The paired saved prompt.

Do not modify production gameplay.

## 3. Review authoritative evidence

Read:

- `.github/copilot-instructions.md`
- `Tempest Headless Test Player Design Plan.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- The firing-measurement telemetry and aggregation implementation report.
- The original statistical pilot report.
- The statistical pilot consistency audit:

`AI-Logs/Reports/2026-12-15-headless-test-player-enemy-firing-statistical-pilot-consistency-audit-report.md`

Use current source to identify the actual statistical aggregation implementation.

Do not repeat completed firing architecture investigations.

## 4. Preserve original experimental evidence

The audit verified the original machine-readable pilot result at:

`C:\Users\nrnob\.copilot\session-state\8b7fc702-0248-4edc-9e51-4b005e60d216\files\headless-enemy-firing-pilot.json`

This file contains:

- 20 paired gameplay seeds.
- Level 1 and Level 7 results.
- 80 completed simulation runs.
- Original actor and lifetime histories.
- Successful-shot records.
- Eligible firing-decision counts.
- Per-seed measurements.
- Original paired statistical summaries.

Treat this file as immutable historical evidence.

Do not overwrite, delete, or regenerate it.

If corrected derived results are needed, create a separately named output.

Do not rerun the 80 gameplay simulations.

Do not generate replacement gameplay observations.

If the original JSON is unavailable, report the limitation rather than fabricating replacement data.

## 5. Identify the bootstrap defect

The audit found that the original Tanker and Spiker confidence intervals did not match the documented percentile bootstrap of the 20 paired seed differences.

Investigate the existing aggregation implementation.

Determine precisely:

1. What statistic the bootstrap currently resamples.
2. Whether it resamples complete seed pairs.
3. Whether it calculates differences in the correct direction.
4. Whether it computes the intended mean paired difference.
5. Whether it sorts bootstrap estimates correctly.
6. Whether percentile indices are calculated correctly.
7. Whether lower and upper bounds are assigned correctly.
8. Whether the implementation mixes weighted aggregate rates with unweighted per-seed rates.
9. Whether the bootstrap seed and resample count are honored.
10. Whether the output metadata accurately describes the calculation.

Identify the actual defect before modifying code.

Do not simply hardcode the corrected interval values.

## 6. Standardize paired comparison direction

Use the following convention throughout the statistical reporting:

**Variant B minus Variant A**

For the existing pilot:

- Variant A: 20 Hz.
- Variant B: 27.34375 Hz.

Therefore:

**Paired difference = 27.34375 Hz minus 20 Hz.**

Preserve this orientation in:

- Per-seed differences.
- Aggregate mean difference.
- Median difference.
- Standard deviation.
- Interquartile range.
- Bootstrap confidence intervals.
- JSON field names or metadata.
- Human-readable reports.

Do not rely on implicit argument ordering.

Make the variant direction explicit in the relevant API or result metadata.

If the existing aggregation API supports arbitrary variant order, preserve that capability while ensuring every output identifies its actual orientation.

Do not silently reverse user-supplied variants.

## 7. Correct the bootstrap calculation

Use the gameplay seed pair as the statistical resampling unit.

For each bootstrap replicate:

1. Sample the original paired seeds with replacement.
2. Retain the paired difference for each selected seed.
3. Calculate the mean of those sampled paired differences.
4. Record that bootstrap mean.

After the configured number of replicates:

1. Sort the bootstrap means.
2. Calculate the lower and upper percentile bounds.
3. Report them in ascending order.
4. Preserve the correct paired-difference direction.

For the audited pilot:

- Seed pairs: 20.
- Bootstrap resamples: 10,000.
- Bootstrap sampling seed: `0x5EED`.
- Confidence level: 95%.

Use a documented percentile convention.

Do not mix the distribution of individual seed differences with the distribution of bootstrapped mean differences.

Do not treat individual enemy actors within a seed as independent resampling units.

Do not present bootstrap confidence intervals as proof of arcade fidelity.

## 8. Validate against audited results

The audit independently recalculated the original pilot's paired statistics.

### Tankers

27.34375 Hz minus 20 Hz:

- Mean: approximately +13.6226 percentage points.
- Median: approximately +13.3929 percentage points.
- Standard deviation: approximately 10.2784 percentage points.
- IQR: approximately 13.1818 percentage points.
- Audited 95% bootstrap interval: approximately **+9.2424 to +18.0066 percentage points**.

### Spikers

27.34375 Hz minus 20 Hz:

- Mean: approximately +14.2584 percentage points.
- Median: approximately +17.6471 percentage points.
- Standard deviation: approximately 24.6838 percentage points.
- IQR: approximately 23.7897 percentage points.
- Audited 95% bootstrap interval: approximately **+3.4233 to +24.5121 percentage points**.

Use these values as regression references, not hardcoded production outputs.

If the implementation's documented percentile convention produces slightly different endpoints, explain and validate the difference.

Do not force an implementation to match a number without understanding the method.

## 9. Correct Flipper reporting

The original pilot incorrectly suggested that ordinary Level 1 Flippers remained insensitive to the shared firing scheduler.

The audit confirmed that Flippers use the accepted shared scheduler.

The original pilot recorded:

Measurement | 20 Hz | 27.34375 Hz

Successful Flipper shots | 247 | 247

Recorded eligible firing decisions | 2,284 | 2,729

The identical successful-shot totals do not establish scheduler independence.

Correct the reporting interpretation.

Future reports must distinguish:

- Scheduler opportunities.
- Eligible firing decisions.
- Random checks.
- Successful projectile allocations.
- Shot-count distributions.
- Gameplay trajectories.

Do not modify Flipper firing behavior or telemetry.

Do not change the underlying pilot measurements.

## 10. Focused statistical tests

Add or update narrowly scoped tests covering:

### A. Paired orientation

Verify:

- Variant B minus Variant A.
- Correct behavior when variant order is reversed.
- Explicit direction metadata.
- No silent sign inversion.

### B. Bootstrap calculation

Verify:

- Seed-pair resampling.
- Mean paired-difference statistic.
- Correct bootstrap sampling seed.
- Correct resample count.
- Correct percentile ordering.
- Lower bound is not greater than upper bound.
- Reproducible output for identical inputs.
- Appropriate behavior for zero variance.

### C. Statistical edge cases

Verify:

- Zero paired seeds.
- One paired seed.
- Missing or invalid denominators.
- Undefined repeat percentages.
- All-zero differences.
- Positive and negative paired differences.
- Unequal actor populations between variants.

Use explicit result semantics for insufficient data.

Do not fabricate confidence intervals.

### D. Original pilot regression

Using the preserved original pilot data, verify:

- Tanker paired statistics.
- Spiker paired statistics.
- Corrected bootstrap intervals.
- Correct comparison direction.
- No change to original successful-shot counts.
- No change to actor or lifetime histories.

If the original JSON cannot be used directly in a stable automated test, create a small fixed statistical fixture derived from the audited paired differences.

Do not make routine tests depend on a transient Copilot session-state path.

## 11. Corrected derived output

If the original JSON is available, produce a separately named corrected statistical summary.

The corrected output must:

- Identify the original pilot source.
- Preserve the original seed manifest.
- State the variant direction.
- Report corrected Tanker and Spiker paired statistics.
- Include the Level 1 Flipper eligible-decision comparison.
- Clearly identify that no gameplay simulations were rerun.
- Preserve original observations unchanged.

Store machine-readable derived output in the appropriate ignored experimental-output location.

Summarize the corrected results in the implementation report.

Do not overwrite the historical pilot report or audit report.

## 12. Automated validation

Run fresh, bounded validation appropriate to this correction.

At minimum:

1. Focused statistical aggregation tests.
2. Existing Headless Test Player aggregation tests.
3. Relevant deterministic reporting tests.
4. Appropriate Release build.
5. `git diff --check`.

All potentially long-running commands must have explicit time or hang-timeout bounds.

Do not run the full 80-simulation experiment.

Do not launch the interactive game.

Do not launch MAME.

Do not modify accepted gameplay recordings.

If a required test is blocked or fails, report the exact condition.

Do not claim success for incomplete validation.

## 13. Scope exclusions

Do not modify:

- Production gameplay.
- Shared firing scheduler.
- Enemy firing probabilities.
- Firing holdoffs.
- Projectile capacity.
- RNG ordering.
- Enemy movement.
- Enemy lifecycle.
- Flipper behavior.
- Tanker behavior.
- Spiker behavior.
- Pulsar behavior.
- Fuseball behavior.
- Adaptive player policies.
- Firing telemetry collection.
- Accepted recordings.
- Durable gameplay specifications.

Do not:

- Run new gameplay experiments.
- Increase the statistical sample.
- Tune the firing frequency.
- Investigate MAME runtime timing.
- Install or investigate MAME MCP.
- Commit or push.

This milestone corrects statistical reporting only.

## 14. Documentation and report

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

### B. Root cause

Explain the actual bootstrap/reporting defect and why the previous implementation produced incorrect intervals.

### C. Implementation

List the changed statistical code and tests.

### D. Corrected results

Provide corrected Tanker and Spiker statistics.

Include the Flipper eligible-decision clarification.

### E. Original data preservation

Confirm that the original pilot JSON and gameplay observations remain unchanged.

### F. Validation

Report exact commands, pass/fail counts, and any skipped or blocked checks.

### G. Remaining limitations

Distinguish statistical uncertainty from arcade-fidelity uncertainty.

### H. Next recommendation

Recommend one bounded next step based on the corrected results.

Do not automatically recommend larger sampling.

### I. Repository status

Confirm no gameplay changes, commit, or push occurred.

## 15. Completion requirements

Before reporting COMPLETE:

1. Identify and correct the underlying statistical defect.
2. Verify explicit paired-difference direction.
3. Verify correct bootstrap resampling.
4. Verify corrected confidence intervals.
5. Verify Flipper reporting semantics.
6. Preserve original experimental data.
7. Pass focused statistical tests.
8. Complete the Release build.
9. Pass `git diff --check`.
10. Review the final diff for scope compliance.

If any required validation cannot complete, report PARTIAL or BLOCKED.

Do not broaden the task into unrelated gameplay or telemetry work.

## 16. Final response

Provide a concise summary containing:

1. Implementation disposition.
2. Root cause.
3. Corrected Tanker interval.
4. Corrected Spiker interval.
5. Flipper reporting clarification.
6. Exact validation results.
7. Original data preservation status.
8. Remaining limitations.
9. Recommended next milestone.
10. Report location.
11. Confirmation that no gameplay changes, commit, or push occurred.

Stop after reporting.

Await Neal's review before further experiments.

TEMPEST-END-ENEMY-FIRING-STATISTICAL-REPORTING-CORRECTION
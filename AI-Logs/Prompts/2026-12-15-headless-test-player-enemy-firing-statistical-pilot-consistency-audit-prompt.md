# Tempest: Enemy-Firing Statistical Pilot Consistency Audit

## Mandatory preflight

Read this entire user-provided task before taking any action.

Before invoking tools, reading files, executing commands, or modifying the repository, locate exactly one complete standalone completion token beginning with `TEMPEST-END-`.

The token must contain only uppercase ASCII letters, digits, and hyphens and appear on its own line.

Automatically appended VS Code context, reminders, attachment metadata, and tagged-file information after the token must not invalidate it.

This check detects incomplete or truncated user instructions.

If verification fails, stop before any repository action and explain why.

Ignore incidental open editor tabs, selections, and files as task instructions unless explicitly identified here.

Deliberately inspect repository files necessary for the task.

Follow `.github/copilot-instructions.md`, including its repository protection, evidence classification, bounded execution, and failure-reporting requirements.

## 1. Objective

Conduct one short, read-only consistency audit of the completed Headless Test Player enemy-firing statistical pilot.

The pilot successfully executed 20 paired seeds for Level 1 and Level 7, producing 80 simulation runs.

However, its report contains several findings requiring verification before further experiments.

Investigate:

1. Flipper firing-scheduler participation.
2. Identical Level 1 Flipper successful-shot totals.
3. Paired bootstrap confidence intervals.
4. Spiker physical-actor versus lifetime-episode accounting.
5. Experimental data provenance and reproducibility.

Determine whether the discrepancies are:

- Reporting or interpretation errors.
- Statistical aggregation errors.
- Telemetry measurement errors.
- Genuine but initially surprising gameplay results.
- Unresolved because the necessary evidence is unavailable.

Do not implement corrections during this investigation.

## 2. Preserve repository state

Begin by inspecting:

- Current branch and HEAD.
- Upstream.
- Git status.
- Existing tracked modifications.
- Untracked material.

Preserve all existing user work.

Do not reset, clean, restore, discard, stage, commit, or push.

Do not create an alternate Git worktree.

The only authorized new repository files are the paired prompt and investigation report under `AI-Logs`.

Do not modify production code, tests, recordings, statistical output, or durable specifications.

## 3. Review authoritative evidence

Read:

- `.github/copilot-instructions.md`
- `Tempest Headless Test Player Design Plan.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- The accepted shared enemy-firing integration report.
- The shared enemy-firing formal closeout report.
- The firing-measurement telemetry and aggregation implementation report.
- The firing-measurement methodology investigation.
- The statistical pilot report:

`AI-Logs/Reports/2026-12-15-headless-test-player-enemy-firing-statistical-pilot-report.md`

Inspect current source only where necessary to verify the relevant measurement and aggregation behavior.

Do not repeat completed architectural investigations.

## 4. Locate the original experimental data

The pilot report identifies a machine-readable result at:

`C:\Users\nrnob\.copilot\session-state\8b7fc702-0248-4edc-9e51-4b005e60d216\files\headless-enemy-firing-pilot.json`

Attempt to locate this exact file.

Verify:

- The file exists.
- It contains the expected 20 paired seeds.
- Both Level 1 and Level 7 scenarios are represented.
- Both frequencies are represented.
- Run counts match the report.
- Seed pairing is complete.
- Per-seed measurements are available.
- No results were omitted.

The report's documented sampling seed is:

`20261215`

The expected frequencies are:

- 20 Hz.
- 27.34375 Hz.

Do not silently substitute newly generated experimental data.

If the original JSON is unavailable, use any other explicitly preserved original experimental evidence.

Do not reconstruct missing observations from aggregate statistics.

If the required data is unavailable, report the limitation and stop the affected calculations.

Do not rerun the full gameplay experiment merely to replace missing data.

## 5. Verify Flipper scheduler participation

The accepted shared firing integration established that ordinary Flippers, Tankers, and production Spikers now participate in one shared firing-opportunity phase.

The pilot report nevertheless states that ordinary Level 1 Flippers are insensitive to the scheduler setting, describing this as expected from the existing firing path.

That explanation conflicts with the accepted architecture.

### Required investigation

Inspect the current implementation and relevant test coverage.

Determine:

1. Whether Level 1 Flippers use the shared scheduler.
2. Whether `--enemy-firing-hz` changes their actual firing opportunities.
3. Whether Flipper delays advance only on shared opportunity ticks.
4. Whether the pilot used the accepted shared-firing implementation.
5. Whether the report's interpretation was based on obsolete architectural assumptions.

Do not assume identical successful-shot totals prove identical firing behavior.

Distinguish:

- Scheduler opportunities.
- Eligible firing decisions.
- Random checks.
- Successful projectile allocations.
- Shot-count distributions.
- Gameplay trajectories.

### Expected result

Provide a direct explanation of why the pilot reported identical Level 1 Flipper totals:

- 247 successful shots at 20 Hz.
- 247 successful shots at 27.34375 Hz.

Determine whether the underlying firing-opportunity counts differ.

If the totals are genuine but timing differs, document that.

If the pilot used an obsolete or incorrect firing path, identify the exact cause.

Do not change gameplay.

## 6. Recalculate paired statistical summaries

The pilot reported the following results.

### Tankers

- Mean paired difference: +13.62 percentage points.
- Reported 95% bootstrap interval: +13.95 to +18.45 percentage points.

### Spikers

- Mean paired difference: +14.26 percentage points.
- Reported 95% bootstrap interval: approximately +15.37 to +18.07 percentage points.
- Reported standard deviation: 24.68 percentage points.

These intervals require verification.

Using the original per-seed results:

1. Recalculate the per-seed repeat-fire percentages.
2. Recalculate paired differences.
3. Recalculate mean and median differences.
4. Recalculate standard deviation and interquartile range.
5. Recalculate the reported bootstrap intervals.
6. Verify the resampling unit is the paired gameplay seed.
7. Verify the bootstrap uses the intended statistic.
8. Verify the configured resampling seed and iteration count.
9. Determine whether the report mixed weighted aggregate rates with unweighted per-seed differences.

The pilot specified:

- 10,000 bootstrap resamples.
- Resampling seed `0x5EED`.

Do not treat individual enemy actors within a seed as independent statistical samples.

Do not automatically classify an interval as incorrect merely because it excludes the observed sample mean.

Determine whether the calculation is valid for the implemented method.

### Required conclusion

For each reported statistic, classify it as:

- VERIFIED
- INCORRECT
- MISLABELED
- INCONCLUSIVE

Explain the evidence.

If an aggregation defect is confirmed, identify the smallest correction needed.

Do not implement it.

## 7. Reconcile Spiker firing histories

The pilot reported:

### At 20 Hz

- 402 physical Spikers.
- 103 repeat-firing physical actors.
- 480 successful shots.
- 45 inter-shot intervals.

### At 27.34375 Hz

- 367 physical Spikers.
- 139 repeat-firing physical actors.
- 772 successful shots.
- 256 inter-shot intervals.

The physical-actor repeat counts and lifetime-level interval counts appear inconsistent without further explanation.

Investigate how the existing telemetry defines:

- Physical actor.
- Active lifetime episode.
- Reserve return.
- Re-entry.
- Successful shot history.
- Inter-shot interval.
- Repeat-fire classification.

Determine whether:

1. Physical-actor shot totals accumulate across multiple lifetime episodes.
2. Inter-shot intervals are calculated only within individual episodes.
3. A Spiker can be classified as a repeat shooter without producing a within-episode interval.
4. Any events are missing or incorrectly attributed.
5. The report combines measurements with different denominators.

Reconcile the reported counts mathematically using the original event or lifetime records.

Do not assume the statistics are defective merely because their aggregation units differ.

If the results are valid, explain the distinction clearly.

If the results are inconsistent, identify the exact measurement or aggregation defect.

## 8. Verify experimental provenance

Confirm that the pilot used the intended accepted implementation.

The shared firing implementation was committed as:

`f92714e153ec325d0fe03655554cff52148a84b5`

The pilot reported starting HEAD:

`f4dd07dd33c25ab7dff388e3f096753389a9b709`

Verify their relationship.

Determine whether:

- The accepted shared firing implementation was present.
- The experiment used the current intended source.
- The frequencies were applied correctly.
- The requested and effective cadence values were recorded accurately.
- The Level 1 and Level 7 policies were unchanged between variants.
- The reported seed manifest matches the original results.
- The experimental configuration was consistent across each paired comparison.

Do not infer that a commit was used merely because it is an ancestor of HEAD.

Use available execution records and source evidence.

If exact binary provenance cannot be established, state that limitation.

## 9. Bound the investigation

This is a read-only audit.

Do not:

- Change production gameplay.
- Change firing frequency.
- Modify the scheduler.
- Modify telemetry.
- Modify statistical aggregation.
- Modify tests.
- Regenerate recordings.
- Run the 80-simulation pilot again.
- Generate replacement seed data.
- Run larger statistical experiments.
- Launch MAME.
- Investigate MAME MCP.
- Launch the interactive game.
- Commit or push.

Use bounded file inspection and calculations only.

A short deterministic calculation over existing JSON records is permitted.

Do not perform new gameplay simulations.

If necessary evidence is missing, report the limitation rather than expanding scope.

## 10. Deliverable

Create a dated investigation report under:

`AI-Logs/Reports/`

Preserve the prompt under:

`AI-Logs/Prompts/`

The report must contain:

### A. Executive conclusion

Use one of:

- PILOT RESULTS VERIFIED
- PILOT RESULTS VERIFIED WITH REPORTING CORRECTIONS
- PILOT RESULTS REQUIRE IMPLEMENTATION CORRECTION
- INCONCLUSIVE

### B. Data provenance

Identify the source data, commit, seed manifest, and experimental configuration.

### C. Flipper scheduling

Explain whether Flippers used the accepted shared scheduler and why the successful-shot totals matched.

### D. Statistical verification

Provide recalculated paired statistics and confidence intervals.

### E. Spiker accounting

Reconcile physical-actor repeat counts with lifetime-level intervals.

### F. Confirmed discrepancies

List reporting, statistical, or telemetry defects separately.

### G. Impact on pilot conclusions

State which conclusions remain reliable and which must be withdrawn or qualified.

### H. Recommended next step

Recommend one bounded follow-up.

Do not automatically recommend more sampling.

### I. Repository status

Confirm that gameplay, tests, recordings, and durable specifications remain unchanged.

## 11. Final response

Provide a concise summary containing:

1. Overall audit disposition.
2. Whether Flippers used the shared scheduler.
3. Explanation of identical Flipper shot totals.
4. Whether the bootstrap statistics were correct.
5. Whether Spiker counts reconcile.
6. Any confirmed defects.
7. Which pilot conclusions remain valid.
8. Recommended next milestone.
9. Report location.
10. Confirmation that no gameplay changes, commit, or push occurred.

Stop after reporting.

Await Neal's review before implementing corrections or running additional experiments.

TEMPEST-END-ENEMY-FIRING-STATISTICAL-PILOT-CONSISTENCY-AUDIT
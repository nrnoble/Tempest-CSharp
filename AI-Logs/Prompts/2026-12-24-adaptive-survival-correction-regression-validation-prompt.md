# Tempest C#: Adaptive Survival Correction Regression Validation

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete user-provided token beginning with `TEMPEST-END-` appears on a line by itself and contains only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not appended agent context.

If the token is missing, incomplete, duplicated, or malformed, stop before any project or repository action and explain why.

## 1. Objective

Perform a bounded, read-only regression validation of the current adaptive Test Player candidate.

The candidate includes:

1. Predictive last-resort Super Zapper evaluation.
2. Execution of validated ordinary survival actions when the controller's proposed action is unsafe.

Evaluate whether these corrections:

- Eliminate previously recorded deaths.
- Avoid introducing new deaths.
- Preserve aggressive offensive targeting.
- Preserve decisive movement.
- Avoid unnecessary Super Zapper consumption.
- Preserve normal campaign completion.

**Do not implement additional controller changes.**

Do not modify production gameplay.

Do not perform Git closeout, commit, or push.

## 2. Neal's manual acceptance observations

Neal has manually tested the corrected controller using the previously recommended seeds.

His observations:

- The previously reproduced deaths were eliminated.
- Offensive gameplay remained extremely effective.
- No noticeable reduction in offensive behavior occurred.
- Any offensive differences were trivial.

Record these observations as manual validation evidence.

Do not replace them with automated claims.

The broader regression sample remains to be evaluated.

## 3. Fundamental gameplay requirement

**Preserve aggressive offensive gameplay.**

The accepted Test Player routinely completes Levels 1–99 without losing a life because it actively destroys threats before they become dangerous.

The controller must not become excessively defensive.

Do not introduce:

- Passive lane camping.
- Persistent defensive retreat.
- Unnecessary stationary behavior.
- Reduced targeting aggression.
- Avoidance of safe offensive opportunities.
- Excessive Super Zapper activation.
- Seed-specific gameplay rules.

The objective is to correct avoidable fatal decisions without changing the controller's overall play style.

A small reduction in deaths is not worthwhile if it substantially weakens offensive effectiveness.

## 4. Source baseline

Use the current active working source, including existing uncommitted changes.

This is the candidate Neal manually tested.

Do not substitute:

- An archived commit.
- A clean Git export.
- A separate worktree.
- A historical executable.
- Stale compiled artifacts.

Do not investigate unrelated uncommitted changes.

Do not reset, clean, stash, or reconcile the worktree.

Perform a fresh Release build.

Verify that the headless validation uses the freshly built active source.

Record a concise source/build fingerprint for reproducibility.

## 5. Historical death evidence

Read the two active-source diagnostic reports and their associated JSON results:

`AI-Logs/Reports/2026-12-23-active-source-adaptive-death-discovery-report.md`

`AI-Logs/Reports/2026-12-23-active-source-adaptive-death-discovery-results.json`

`AI-Logs/Reports/2026-12-23-active-source-25-death-zapper-analysis-report.md`

`AI-Logs/Reports/2026-12-23-active-source-25-death-zapper-analysis-results.json`

The experiments recorded:

- 10 deaths across 9 distinct seeds in the first experiment.
- 25 deaths across 24 distinct seeds in the second experiment.
- 35 total deaths across 33 distinct seeds.

Use the actual recorded seed values and death records as the historical baseline.

Do not invent or infer missing seed values.

Do not modify historical reports or JSON artifacts.

Do not use the earlier archived-commit death experiment as part of this active-source comparison.

## 6. Group A: All previously fatal seeds

Run one complete bounded headless campaign for each of the 33 distinct seeds associated with the 35 historical active-source deaths.

### Configuration

- Starting level: 1.
- Final level: 96.
- Starting lives: 3.
- Normal damage.
- Normal bonus-life behavior.
- Invincibility disabled.
- Current adaptive controller candidate.
- Original decimal seed for each campaign.

Preserve normal RNG continuity.

Do not start directly at the previously fatal level.

### Required measurements

For each seed, record:

1. Historical death count.
2. Candidate death count.
3. Highest level reached.
4. Campaign completion outcome.
5. Simulation updates.
6. Wall-clock execution time.
7. Offensive Super Zapper activations.
8. Emergency Super Zapper activations.
9. Total Super Zapper charge consumption, if available.
10. New death locations and actual collision causes.

### Historical death comparison

Determine:

- Whether the original fatal situation was avoided.
- Whether the candidate encountered the same situation.
- Whether the validated ordinary-action correction intervened.
- Whether a new death occurred elsewhere.
- Whether the campaign completed successfully.

Do not assume that a historical death was directly prevented merely because the candidate's trajectory diverged before the original fatal tick.

Distinguish:

- Directly demonstrated avoidance.
- Changed trajectory with no corresponding death.
- Death still occurring.
- New death.
- Unresolved comparison.

## 7. Group B: Previously successful seeds

Select a small, representative group of seeds from the previous active-source experiments that completed Levels 1–96 without deaths.

Prefer approximately 10 distinct seeds.

Use the actual historical campaign records to select them.

Include a reasonable distribution across the tested seed ranges.

Do not select seeds already included in Group A.

### Purpose

Group B is intended to detect regressions in previously successful gameplay.

Record:

- Campaign completion.
- Death count.
- Simulation updates.
- Super Zapper usage.
- Offensive targeting activity.
- Movement activity.
- Stationary time, if already available.
- Enemy destruction or other existing offensive telemetry, if available.

Do not introduce a large new telemetry system solely for this validation.

If a requested offensive metric is unavailable, state that limitation.

## 8. Offensive effectiveness assessment

This is a critical acceptance dimension.

Evaluate whether the candidate continues to:

- Pursue enemies decisively.
- Destroy threats before they reach the rim.
- Move efficiently between targets.
- Use ordinary firing aggressively.
- Avoid unnecessary waiting.
- Resume offense promptly after defensive intervention.

### Quantitative evidence

Use existing telemetry where available.

Potential measures include:

- Simulation updates per completed campaign.
- Offensive target engagements.
- Enemy destruction counts.
- Movement versus stationary updates.
- Super Zapper activations.
- Time spent in defensive overrides.

Do not invent unsupported measurements.

Do not require exact score or tick matching after gameplay trajectories diverge.

### Important

A longer campaign does not automatically prove reduced offensive effectiveness.

Likewise, fewer deaths do not automatically prove better gameplay.

Interpret changes in context.

**Do not optimize survival by sacrificing the accepted offensive strategy.**

## 9. Super Zapper conservation

Verify that:

1. Super Zapper remains a last-resort defensive mechanism.
2. Ordinary movement and firing take precedence when survivable.
3. Existing offensive Zapper behavior remains unchanged.
4. No unnecessary repeated activation occurs.
5. Charges are not consumed merely because several enemies are nearby.
6. Existing production destruction delays remain respected.
7. Pending Zapper effects remain respected.

Distinguish offensive and emergency activation counters.

Do not confuse cumulative campaign activation counts with simultaneously available charges.

## 10. Generalization safeguards

The correction must be general-purpose.

Verify that production controller logic does not depend on:

- Specific seed values.
- Specific fatal levels.
- Hardcoded global ticks.
- Historical death identities.
- Special-case responses for recorded scenarios.

Historical seeds are regression inputs only.

The controller must make decisions from current observable game state and established production mechanics.

Do not modify code during this validation.

If a potential seed-specific exception is discovered, report it rather than correcting it automatically.

## 11. Execution bounds

Use existing bounded headless infrastructure.

### Limits

- Maximum level: 96.
- Existing per-level simulation limits.
- Existing campaign timeout controls.
- Explicit process-duration bounds.
- Maximum total task wall-clock time: 30 minutes.

The 30-minute limit includes:

- Setup.
- Build.
- Validation execution.
- Result processing.
- Report generation.

Use an absolute monotonic deadline.

Reserve approximately one minute for final reporting.

Do not reset the deadline for individual seeds.

If the deadline is reached before all campaigns finish:

- Stop safely.
- Preserve completed results.
- Identify untested seeds.
- Mark the validation PARTIAL.
- Do not claim full regression coverage.

Do not launch the interactive game.

Do not require Neal to provide interactive input.

## 12. Focused validation

Before running the campaigns:

1. Confirm the active-source Release build succeeds.
2. Confirm the runner uses the current build.
3. Confirm three starting lives.
4. Confirm normal damage.
5. Confirm deterministic seed handling.
6. Confirm Level 96 completion boundaries.
7. Confirm existing per-level and process timeouts.
8. Confirm that telemetry does not alter controller decisions.

Use existing focused tests where appropriate.

Do not run broad solution test suites.

Do not perform unrelated investigations.

## 13. Reporting

Save this prompt under:

`AI-Logs/Prompts`

Create one concise paired validation report under:

`AI-Logs/Reports`

Use matching descriptive date-prefixed filenames.

Create a compact machine-readable results artifact if useful.

Do not overwrite historical reports.

### Required report sections

**A. Validation summary**

- Active source identity.
- Campaigns attempted.
- Campaigns completed.
- Total deaths.
- Total execution time.
- Validation status.

**B. Previously fatal seeds**

Provide a concise comparison table:

- Seed.
- Historical deaths.
- Candidate deaths.
- Completion.
- New death locations.
- Outcome classification.

**C. Previously successful seeds**

Summarize whether successful campaigns remain successful.

**D. Offensive effectiveness**

Report available quantitative evidence and any observed concerns.

Distinguish measured changes from interpretations.

**E. Super Zapper usage**

Summarize offensive and emergency activations.

Identify unnecessary charge consumption if demonstrated.

**F. Generalization assessment**

Evaluate whether the correction appears to improve survival across multiple seeds without weakening offense.

Do not claim universal correctness.

**G. Recommendations**

Recommend one of:

- Ready for Neal's final manual acceptance.
- Focused investigation of a specific regression.
- Additional evidence required.

Do not implement further corrections.

**H. Repository disposition**

Confirm:

- Active source used.
- Existing worktree preserved.
- No gameplay or strategy changes.
- No staging, commit, or push.

## 14. Repository protection

Preserve unrelated tracked and untracked files.

Do not:

- Reset.
- Clean.
- Stash.
- Delete unrelated files.
- Create another worktree.
- Stage.
- Commit.
- Push.

Do not investigate unrelated uncommitted changes.

Do not reopen historical enemy-firing pilot work.

Do not modify production gameplay or adaptive strategy.

Do not treat unrelated files merely open in VS Code as task input.

No image or frame analysis is authorized.

Follow existing Windows-security and stall self-stop instructions.

All potentially long operations must have explicit time, tick, iteration, or process bounds.

If validation becomes blocked, stop safely and report the exact limitation.

Do not substitute stale binaries.

## 15. Completion criteria

The validation is complete when:

1. The active candidate source was used.
2. All 33 previously fatal seeds were tested, unless the global deadline prevented completion.
3. A representative set of previously successful seeds was tested.
4. All campaigns used three starting lives and normal damage.
5. Campaigns were bounded through Level 96.
6. Historical and candidate death counts were compared.
7. New deaths were identified.
8. Offensive effectiveness was assessed using available evidence.
9. Super Zapper usage was evaluated.
10. No seed-specific gameplay logic was introduced.
11. No controller or production gameplay changes occurred.
12. Existing worktree contents were preserved.
13. Results were reported accurately.
14. No commit or push occurred.

Stop after bounded validation and reporting.

Do not implement additional improvements.

Neal will determine final manual acceptance.

TEMPEST-END-ADAPTIVE-SURVIVAL-REGRESSION-VALIDATION
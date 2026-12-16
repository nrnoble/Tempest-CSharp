# Tempest: Level 7 Enemy-Preservation Firing Diagnostic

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

Conduct a small, bounded Level 7 enemy-firing diagnostic using the existing enemy-preservation Test Player policy.

The central question is:

**Does enemy-preservation gameplay produce more useful Tanker and Spiker firing-timing observations than the existing completion-focused gameplay policy?**

Neal's priority is reliable firing-timing evidence.

Improving the Test Player's ability to win levels is not an objective of this milestone.

The Test Player may intentionally preserve enemies, avoid firing, or allow Blaster death when appropriate to the experimental purpose.

Do not evaluate the experiment by level-completion percentage alone.

## 2. Starting state and repository protection

Inspect:

- Current branch and HEAD.
- Upstream.
- Git status.
- Existing tracked modifications.
- Untracked material.

Preserve all existing user work.

Do not reset, clean, restore, discard, stage, commit, or push.

Do not create an alternate Git worktree.

The only authorized new repository files are the paired prompt and diagnostic report under `AI-Logs`.

Store detailed machine-readable experimental output in an appropriate ignored location.

Do not modify production gameplay, tests, player policies, telemetry, recordings, or durable specifications.

## 3. Review existing evidence

Read:

- `.github/copilot-instructions.md`
- `Tempest Headless Test Player Design Plan.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- The original enemy-firing statistical pilot report.
- The statistical pilot consistency audit.
- The statistical reporting correction report.
- The statistical reporting closeout, if available.
- The Level 7 Test Player strategy and behavior investigation report.

Use current source to verify the existing policy and measurement infrastructure.

Do not repeat completed architecture investigations.

Do not implement new player strategies.

## 4. Experimental policies

### Primary diagnostic policy

Use the existing Level 7 enemy-preservation policy.

The policy should intentionally avoid unnecessary destruction of below-rim enemies while responding to immediate threats according to its existing design.

Do not modify that policy.

### Comparison policy

Use the existing Level 7 completion-focused policy.

The purpose is to compare measurement quality, not to establish which policy is a better Tempest player.

Keep the policy results separately labeled.

Do not pool their enemy-firing statistics.

## 5. Firing-frequency configurations

Evaluate both existing frequency settings:

- **20 Hz**
- **27.34375 Hz**

Use the accepted shared enemy-firing implementation.

Do not change the default firing frequency.

Do not change the scheduler, holdoffs, probabilities, RNG behavior, or projectile capacity.

Record requested and scheduler-effective frequencies.

## 6. Seed selection

Use five seeds from the original 20-seed pilot manifest.

Select them using a predeclared, reproducible rule that does not depend on obtaining favorable firing outcomes.

Prefer the first five seeds in the preserved manifest unless existing evidence establishes a specific reason to use another deterministic selection.

For each seed, run:

1. Completion-focused policy at 20 Hz.
2. Completion-focused policy at 27.34375 Hz.
3. Enemy-preservation policy at 20 Hz.
4. Enemy-preservation policy at 27.34375 Hz.

This produces a maximum of:

**5 seeds × 2 policies × 2 frequencies = 20 runs.**

Reuse original completion-focused pilot results for matching seed/frequency pairs when the source data is available and the configuration is identical.

If valid original completion-focused results can be reused, do not rerun them.

Do not replace failed or unfavorable seeds.

Do not expand the sample beyond five seeds.

## 7. Scenario configuration

Use production Level 7 with:

- Normal mortality.
- Super Zapper disabled.
- Invincibility disabled.
- Identical starting conditions.
- Identical tick limit of 12,000.
- Identical telemetry configuration.
- Identical seed and firing frequency for each policy comparison.

Change only the player policy when comparing preservation with completion-focused gameplay.

Do not introduce new gameplay controls or diagnostic behavior.

## 8. Measurement objectives

For each run, species, and policy, collect:

### Enemy population

- Physical Tankers observed.
- Physical Spikers observed.
- Eligible actors.
- Lifetime episodes.
- Actors with zero eligible firing decisions.

### Firing activity

- Successful enemy shots.
- Zero/one/two/three-or-more shot distributions.
- Repeat-firing physical actors.
- Repeat-fire percentages.
- Eligible firing-decision counts.
- Inter-shot intervals.

### Exposure

- Observed lifetime duration.
- Eligible firing opportunities per actor.
- Complete versus interrupted lifetimes.
- Player-caused enemy destruction.
- Rim arrival or relevant lifecycle transition.
- Player death/reconstruction interruption.
- Run-boundary censoring.

### Gameplay outcomes

- Player deaths.
- GameOver.
- Timeout.
- Level completion.
- Total simulation ticks.

Do not infer firing opportunities from elapsed ticks alone.

Use actual telemetry measurements.

## 9. Evaluate measurement quality

The central comparison is whether preservation produces more useful firing evidence.

For each species and frequency, compare the two policies using:

1. Total eligible firing decisions.
2. Eligible decisions per physical actor.
3. Observed enemy lifetime exposure.
4. Number of successful shots.
5. Number of repeat-firing actors.
6. Number of valid inter-shot intervals.
7. Fraction of lifetimes interrupted by player-caused destruction.
8. Fraction interrupted by player death or run termination.
9. Number of runs ending before useful observations accumulate.

Distinguish total observation volume from per-actor exposure.

More enemies or more shots do not automatically mean better timing evidence.

A preservation policy that causes rapid GameOver may produce fewer useful observations despite leaving enemies alive.

Do not assume preservation is superior.

## 10. Statistical interpretation

This is a five-seed diagnostic, not a definitive statistical comparison.

Use descriptive statistics.

Report:

- Per-seed results.
- Totals.
- Means or medians where appropriate.
- Policy differences for matched seed/frequency pairs.
- Important variation between seeds.

Do not use the five-seed sample to select the arcade-correct firing frequency.

Do not claim statistical significance.

Do not pool completion-focused and preservation-policy populations.

Do not treat individual enemy actors within a seed as independent statistical replicates.

The corrected statistical aggregation implementation should be used where applicable.

Do not recreate the previous bootstrap reporting defect.

## 11. Measurement integrity

Before interpreting results, verify:

1. Correct policy selected for each run.
2. Correct firing frequency applied.
3. Seed pairing is complete.
4. Original completion-focused results are reused only when configuration matches.
5. Enemy identities are correctly attributed.
6. Eligible firing-decision counts are present.
7. Successful-shot histories agree with allocated projectiles.
8. Censoring and termination are represented.
9. No unsuccessful run is silently omitted.
10. No policy result is mislabeled or pooled.

Use existing telemetry passivity evidence and focused checks where needed.

Do not add new decision-trace telemetry.

If existing measurements cannot answer the diagnostic question reliably, report the limitation rather than expanding the implementation.

## 12. Stop conditions

Stop without expanding the experiment if:

- The existing preservation policy cannot execute reliably.
- Measurement attribution is inconsistent.
- Required telemetry is missing.
- Runs repeatedly terminate before useful observations accumulate.
- Execution exceeds the established time or tick bounds.
- The five-seed results already establish that preservation provides no meaningful measurement advantage.

Do not automatically proceed to a larger sample.

Do not introduce invincibility as an unapproved fallback.

If normal mortality prevents useful observation, report that as a possible separately scoped diagnostic option.

## 13. Preserve accepted gameplay and data

Do not modify:

- Production gameplay.
- Shared firing architecture.
- Firing scheduler.
- Enemy firing probabilities or delays.
- Projectile capacity.
- RNG ordering.
- Player policies.
- Enemy movement or lifecycle.
- Pulsar or Fuseball behavior.
- Accepted gameplay recordings.
- Durable gameplay specifications.
- Original pilot JSON.
- Corrected statistical summary.

Do not rerun the original 80-run pilot.

Do not regenerate accepted recordings.

Do not launch MAME.

Do not investigate MAME MCP.

Do not launch the interactive game.

Do not commit or push.

## 14. Deliverable

Create a dated report under:

`AI-Logs/Reports/`

Preserve the prompt under:

`AI-Logs/Prompts/`

The report must include:

### A. Executive conclusion

Use one of:

- PRESERVATION IMPROVES MEASUREMENT
- PRESERVATION DOES NOT IMPROVE MEASUREMENT
- MIXED RESULTS
- INCONCLUSIVE
- BLOCKED

### B. Experimental configuration

Document:

- Current Git commit.
- Selected seeds.
- Policies.
- Frequencies.
- Tick bounds.
- Mortality and Zapper settings.
- Reused versus newly executed runs.

### C. Tanker results

Compare completion-focused and preservation policies.

### D. Spiker results

Compare completion-focused and preservation policies.

### E. Exposure and censoring

Explain whether preservation increases useful enemy observation time.

### F. Gameplay outcomes

Report GameOver, timeout, completion, and deaths.

### G. Measurement integrity

Document validation and any missing information.

### H. Interpretation

Answer whether the preservation policy produces more useful timing evidence.

### I. Recommended next step

Recommend one bounded next milestone.

Do not automatically recommend more sampling.

### J. Repository status

Confirm no gameplay, policy, telemetry, recording, or durable specification changes.

## 15. Final response

Provide a concise summary containing:

1. Diagnostic disposition.
2. Number of completed runs.
3. Tanker measurement-quality comparison.
4. Spiker measurement-quality comparison.
5. Enemy exposure differences.
6. Player survival and run termination.
7. Whether preservation is preferable for timing measurements.
8. Recommended next step.
9. Report location.
10. Confirmation that no gameplay changes, commit, or push occurred.

Stop after reporting.

Await Neal's review before conducting additional experiments.

TEMPEST-END-LEVEL7-ENEMY-PRESERVATION-FIRING-DIAGNOSTIC
# Tempest: Headless Test Player Additional-Lives Firing Observation Pilot

## Mandatory preflight

Read this entire user-provided task before taking any action.

Before invoking tools, reading files, executing commands, or modifying the repository, locate exactly one complete standalone completion token beginning with `TEMPEST-END-`.

The token must contain only uppercase ASCII letters, digits, and hyphens and appear on its own line.

Automatically appended VS Code context, reminders, attachment metadata, and tagged-file information after the token must not invalidate it.

This check detects incomplete or truncated user instructions.

If verification fails, stop before any repository action and explain why.

Ignore incidental open editor tabs, selections, and files as task instructions unless explicitly identified here.

Deliberately inspect repository files necessary for the task.

Follow `.github/copilot-instructions.md`, including its repository protection, evidence classification, bounded execution, security, and failure-reporting requirements.

## 1. Objective

Conduct one small, bounded Headless Test Player experiment comparing normal three-life gameplay with extended 20-life gameplay.

The central question is:

**Does increasing the Blaster's starting lives produce more useful Tanker and Spiker firing-timing observations while preserving normal death and enemy reconstruction?**

Neal's primary objective is obtaining valid firing-timing evidence.

Level completion is not the primary success criterion.

The Test Player may die repeatedly, reconstruct the enemy population, and continue collecting observations.

Twenty lives is an initial experimental candidate, not a required maximum or permanent configuration.

Do not assume that more lives automatically produce better measurements.

## 2. Repository protection

Inspect:

- Current branch and HEAD.
- Upstream.
- Git status.
- Existing tracked modifications.
- Untracked material.

Preserve all existing user work.

Do not reset, clean, restore, discard, stage, commit, or push.

Do not create an alternate Git worktree.

The only authorized repository additions are the paired experimental prompt and report under `AI-Logs`.

Store detailed machine-readable experimental results in an appropriate ignored location.

Do not modify production gameplay, tests, Test Player policies, telemetry, recordings, or durable specifications.

## 3. Review existing evidence

Read:

- `.github/copilot-instructions.md`
- `Tempest Headless Test Player Design Plan.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- The accepted Headless Test Player measurement checkpoint.
- The shared enemy-firing integration closeout.
- The original enemy-firing statistical pilot.
- The statistical reporting correction and closeout.
- The Level 7 strategy and behavior investigation.
- The Level 7 enemy-preservation diagnostic.
- The observation strategy investigation:

`AI-Logs/Reports/2026-12-15-headless-player-observation-strategy-investigation-report.md`

Use current source to verify the existing headless scenario configuration and telemetry capabilities.

Do not repeat completed architectural investigations.

## 4. Experimental configuration

Use production Level 7.

### Player policy

Use:

`CompletionFocusedLevel7Policy`

Do not modify the policy.

### Firing frequency

Use:

**27.34375 Hz**

Record the requested and scheduler-effective frequencies.

Do not change the default firing frequency.

Do not compare 20 Hz against 27.34375 Hz during this milestone.

The only intended experimental variable is starting lives.

### Mortality

Use normal mortality.

Invincibility must remain disabled.

### Super Zapper

Disabled.

### Starting lives

Compare:

- **Configuration A: 3 lives**
- **Configuration B: 20 lives**

Do not introduce additional life counts.

### Execution limit

Use:

**12,000 simulation ticks per run**

This is a maximum, not a required duration.

A run may terminate earlier through GameOver or level completion.

Do not extend the tick limit merely because the 20-life run remains active.

## 5. Seed selection

Use the first five seeds from the original statistical pilot:

1. 1558015003
2. 1950150346
3. 1382399979
4. 1491869523
5. 961028781

For each seed, compare three-life and 20-life gameplay at the same frequency.

The maximum experiment is:

**5 seeds × 2 life configurations = 10 runs.**

### Reuse existing results

The original pilot already contains three-life Level 7 results at 27.34375 Hz.

Reuse those results if the current source, policy, configuration, and telemetry definitions are compatible.

Verify compatibility before reuse.

Do not silently combine results from different gameplay implementations.

If compatible:

- Reuse five original three-life runs.
- Execute five new 20-life runs.

If compatibility cannot be established, either perform the minimum bounded matching baseline runs permitted by this ten-run design or report the limitation.

Do not replace unfavorable seeds.

Do not expand the sample.

## 6. Preserve normal death and reconstruction

The investigation established that normal Blaster death:

- Decrements lives through the ordinary death lifecycle.
- Clears active enemy projectiles.
- Reconstructs unresolved enemy identities.
- Preserves resolved identities.
- Retains the current level and score.
- Allows enemies to enter and climb again.
- Creates additional observable enemy lifetime episodes.

The experiment must preserve these mechanics.

Do not introduce artificial reconstruction.

Do not reset the level manually.

Do not modify enemy supply.

Do not change firing delays or RNG behavior.

Do not interpret reconstruction as a new independent gameplay seed.

## 7. Measurement requirements

Use existing passive firing telemetry.

Measure Tankers and Spikers separately.

### A. Enemy population

For each run, record:

- Physical actors observed.
- Lifetime episodes.
- Eligible actors.
- Actors with zero verified firing opportunities.
- Enemy reconstruction episodes.

### B. Firing activity

Record:

- Eligible firing decisions.
- Successful projectile allocations.
- Zero/one/two/three-or-more shot distributions.
- Repeat-firing physical actors.
- Repeat-fire percentages.
- Valid inter-shot intervals.

Use explicit numerators and denominators.

Do not infer firing opportunities from elapsed time.

### C. Enemy exposure

Record:

- Observed lifetime duration.
- Eligible decisions per actor.
- Complete lifetimes.
- Player-destroyed lifetimes.
- Player-death/reconstruction interruptions.
- Run-boundary censoring.
- Rim-related termination.
- Reserve return and re-entry where applicable.

Use existing directly supported telemetry fields.

If a required field is unavailable, identify the limitation rather than inventing a value.

### D. Gameplay outcomes

Record:

- Starting lives.
- Remaining lives.
- Player deaths.
- Reconstruction cycles.
- GameOver.
- Level completion.
- Timeout.
- Total simulation ticks.

## 8. Reconstruction and identity accounting

This is especially important for the 20-life configuration.

Distinguish:

1. Gameplay seed.
2. Physical enemy identity.
3. Active lifetime episode.
4. Reconstruction cycle.
5. Successful shots within an episode.
6. Repeat shots across episodes.

Do not count reconstructed appearances as independent gameplay seeds.

If production reconstruction creates new physical actor objects, preserve the distinction between those objects and their underlying unresolved gameplay obligations where the existing telemetry supports it.

Do not fabricate persistent physical identity across newly created objects.

Report physical-actor and lifetime-episode statistics separately.

For statistical uncertainty, the gameplay seed remains the independent resampling unit.

## 9. Evaluate measurement quality

The central comparison is whether 20 lives produces more useful firing evidence.

For each species, compare:

1. Total eligible firing decisions.
2. Eligible decisions per observed actor.
3. Successful shots.
4. Repeat-firing actors.
5. Valid inter-shot intervals.
6. Total observed enemy exposure.
7. Exposure per lifetime episode.
8. Reconstruction cycles.
9. Player-death interruption.
10. Run-boundary censoring.

Also calculate:

**Useful observations per 1,000 simulation ticks.**

At minimum, report:

- Eligible firing decisions per 1,000 ticks.
- Successful shots per 1,000 ticks.
- Valid inter-shot intervals per 1,000 ticks.

These are descriptive efficiency measures.

Do not treat them as arcade firing-rate estimates.

A 20-life run that produces more total observations but fewer useful observations per tick may still be worthwhile, but that tradeoff must be explicit.

## 10. Rim saturation and admission

The previous investigation established that enemy population limits can temporarily restrict admission.

For each 20-life run, determine from available telemetry or game-state evidence whether:

- New enemies continue entering.
- Enemy admission stops for an extended period.
- Rim enemies accumulate.
- The Test Player continues destroying enemies.
- The level reaches normal completion.
- The run reaches its tick limit with little new firing activity.

Do not add rim-management behavior.

Do not modify the player policy.

If exact rim occupancy or admission-stall duration is unavailable, report that limitation.

Do not equate a long run with productive observation.

## 11. Statistical interpretation

This is a five-seed diagnostic.

Do not claim statistical significance.

Do not calculate confidence intervals unless existing validated aggregation can do so without misleading interpretation.

Use descriptive paired comparisons.

Report:

- Per-seed results.
- Aggregate totals.
- Per-seed differences.
- Mean or median differences where appropriate.
- Variation between seeds.

Do not treat enemy actors or reconstruction episodes as independent seed-level samples.

Do not use the experiment to select a firing frequency.

## 12. Measurement integrity

Before interpreting results, verify:

1. Correct starting-life configuration.
2. Correct Level 7 policy.
3. Correct firing frequency.
4. Normal mortality enabled.
5. Invincibility disabled.
6. Super Zapper disabled.
7. Seed pairing complete.
8. Identical tick bounds.
9. Successful-shot attribution intact.
10. Reconstruction episodes correctly represented.
11. No omitted unsuccessful runs.
12. No telemetry-induced gameplay changes.

Reuse existing telemetry passivity validation where applicable.

If the life-count override unexpectedly changes firing mechanics or unrelated gameplay configuration, stop and report the problem.

Do not modify gameplay to accommodate the experiment.

## 13. Stop conditions

Stop without expanding the experiment if:

- The life-count configuration is not applied correctly.
- Reconstruction or telemetry accounting becomes unreliable.
- Required measurements are unavailable.
- Runs exceed their execution bounds.
- The 20-life configuration repeatedly reaches the tick limit without useful additional observations.
- The five-seed comparison provides sufficient evidence that additional lives offer no practical measurement advantage.

Do not automatically test 50 or 100 lives.

Do not enable invincibility as a fallback.

Do not introduce a new player strategy.

## 14. Preserve accepted project state

Do not modify:

- Production gameplay.
- Shared firing scheduler.
- Enemy firing probabilities.
- Enemy firing delays.
- Projectile capacity.
- RNG ordering.
- Enemy movement.
- Enemy lifecycle.
- Player policies.
- Pulsar or Fuseball behavior.
- Firing telemetry.
- Statistical aggregation.
- Accepted gameplay recordings.
- Durable project specifications.

Do not rerun the original 80-run statistical pilot.

Do not launch MAME.

Do not investigate MAME MCP.

Do not launch the interactive game.

Do not commit or push.

## 15. Deliverable

Create a dated report under:

`AI-Logs/Reports/`

Preserve the prompt under:

`AI-Logs/Prompts/`

The report must include:

### A. Executive conclusion

Use one of:

- ADDITIONAL LIVES IMPROVE MEASUREMENT
- ADDITIONAL LIVES DO NOT IMPROVE MEASUREMENT
- MIXED RESULTS
- INCONCLUSIVE
- BLOCKED

### B. Experimental configuration

Document:

- Current Git commit.
- Selected seeds.
- Life counts.
- Player policy.
- Frequency.
- Tick limit.
- Reused versus newly executed runs.

### C. Tanker results

Compare three-life and 20-life observations.

### D. Spiker results

Compare three-life and 20-life observations.

### E. Death and reconstruction

Explain how additional lives affected enemy reconstruction and firing observations.

### F. Exposure and censoring

Report complete and interrupted enemy lifetimes.

### G. Observation efficiency

Compare useful firing measurements per simulation tick.

### H. Rim and admission behavior

Identify any supported evidence of saturation or stalled admission.

### I. Measurement integrity

Document validation and unresolved limitations.

### J. Interpretation

Answer whether 20 lives provides better timing evidence than three lives.

### K. Recommended next step

Recommend one bounded follow-up.

Possible outcomes include:

- Use 20 lives for future timing experiments.
- Consider a larger configurable life count.
- Retain three-life testing.
- Use a separately scoped invincibility diagnostic.
- Address a specific measurement limitation.

Do not automatically recommend more sampling.

### L. Repository status

Confirm no gameplay, policy, telemetry, recording, or durable specification changes.

## 16. Final response

Provide a concise summary containing:

1. Experiment disposition.
2. Number of completed runs.
3. Tanker observation comparison.
4. Spiker observation comparison.
5. Reconstruction effects.
6. Observation efficiency.
7. Whether 20 lives is preferable.
8. Remaining limitations.
9. Recommended next milestone.
10. Report location.
11. Confirmation that no gameplay changes, commit, or push occurred.

Stop after reporting.

Await Neal's review before additional experiments.

TEMPEST-END-HEADLESS-PLAYER-ADDITIONAL-LIVES-FIRING-PILOT
# Tempest: Headless Test Player Observation Strategy Investigation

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

Conduct a bounded, read-only investigation into the most useful Headless Test Player observation strategy for enemy-firing timing experiments.

The central question is:

**Which existing or minimally configurable player-survival method can produce the most useful enemy-firing observations without distorting the enemy behavior being measured?**

Evaluate:

1. Normal mortality with additional starting lives.
2. Existing invincibility.
3. Normal death and enemy reconstruction as a source of repeated firing observations.

Do not assume that surviving longer or completing the level necessarily produces better timing evidence.

The priority is obtaining valid, attributable enemy-firing measurements.

## 2. User-provided testing observations

Neal has extensive manual Tempest testing experience.

He has intentionally:

- Allowed the Blaster to die.
- Avoided completing levels.
- Used additional lives to extend testing.
- Used invincibility for controlled enemy observation.
- Allowed enemies to accumulate on the rim.
- Destroyed one or two rim Flippers to permit a small number of replacement enemies to enter.
- Observed those replacement enemies climbing and firing.

Neal commonly uses approximately 20 lives during manual testing.

**Twenty lives is not a required or maximum value for the automated Test Player.**

The Test Player may use more lives if justified by the experiment.

Neal's rim-clearing technique helps a human visually isolate enemy behavior.

The automated Test Player can track multiple enemies through exact state and telemetry, so it should not reproduce that manual technique unless a specific experimental benefit is established.

Treat these observations as user-provided evidence, not as authorization to introduce new gameplay behavior.

## 3. Starting state and repository protection

Inspect:

- Current branch and HEAD.
- Upstream.
- Git status.
- Existing tracked modifications.
- Untracked material.

Preserve all existing user work.

Do not reset, clean, restore, discard, stage, commit, or push.

Do not create an alternate Git worktree.

The only authorized new repository files are the paired investigation prompt and report under `AI-Logs`.

Do not modify production gameplay, tests, player policies, telemetry, recordings, or durable specifications.

## 4. Review existing project evidence

Read:

- `.github/copilot-instructions.md`
- `Tempest Headless Test Player Design Plan.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- The accepted Headless Test Player measurement checkpoint.
- The shared enemy-firing integration closeout.
- The statistical pilot and consistency audit.
- The statistical reporting correction.
- The Level 7 strategy and behavior investigation.
- The Level 7 enemy-preservation firing diagnostic.

Use current source as the authority for implemented behavior.

Do not repeat completed firing architecture investigations.

## 5. Additional-lives feasibility

Determine how the game initializes and manages Blaster lives.

Inspect:

- Starting-life configuration.
- Direct-level startup.
- Headless scenario configuration.
- Death and life decrement.
- Reconstruction.
- GameOver conditions.
- Any existing development-only life-count overrides.

Answer:

1. Can the Headless Test Player currently start with more than three lives?
2. Can it use 20 lives?
3. Can it use substantially more than 20 lives?
4. Are there existing numerical or implementation limits?
5. Would additional lives require production gameplay changes?
6. Can a development-only configuration provide additional lives while preserving ordinary death and reconstruction?
7. Would the change affect score, level progression, or other unrelated gameplay?

Do not assume the arcade's original life-count limits must constrain a development-only C# testing configuration.

Recommend a practical configurable approach rather than hardcoding 20 lives.

Do not implement it.

## 6. Death and reconstruction

Investigate the existing production death/reconstruction behavior.

Determine:

- What happens to active enemies when the Blaster dies.
- Which enemy identities are preserved.
- Which enemies return to reserve or Eggs.
- Whether enemy firing delays are reset or preserved.
- Whether existing enemy projectiles are removed.
- Whether the shared firing scheduler continues or resets.
- Whether enemies can climb and fire again after reconstruction.
- How physical identities and lifetime episodes are represented in telemetry.

Distinguish:

- Directly established source behavior.
- Existing validated behavior.
- Unresolved details.

Determine whether repeated death/reconstruction cycles provide additional useful firing observations.

Do not assume repeated observations of one physical enemy are statistically independent.

## 7. Invincibility feasibility

Inspect the existing `--invincibility` diagnostic and its headless configuration path.

Determine exactly what it changes.

Answer:

1. Does it prevent Blaster death entirely?
2. Does it suppress collision consequences?
3. Does it change enemy movement?
4. Does it change enemy firing eligibility?
5. Does it change RNG consumption?
6. Does it prevent death-triggered reconstruction?
7. Does it alter enemy admission or population limits?
8. Does it affect level completion?
9. Can the Headless Test Player use it without changing production gameplay?

Do not assume invincibility is behaviorally neutral.

Identify any direct or indirect effects that matter for firing measurements.

Do not implement changes.

## 8. Rim saturation and enemy admission

Investigate how the existing game handles:

- Enemies reaching the rim.
- Rim population.
- Enemy admission from the bottom.
- Enemy population limits.
- Enemy destruction on the rim.
- Wave completion.
- Enemy reserve/re-entry behavior.

Determine whether an invincible player that fails to destroy rim enemies can reach a state where new enemies stop entering.

Distinguish a true population-capacity stall from ordinary slow admission or wave completion.

Determine whether the existing completion-focused and preservation policies can clear rim enemies when necessary.

Do not implement a new rim-clearing strategy.

Do not introduce special-case gameplay behavior.

## 9. Compare observation strategies

Evaluate these conceptual configurations:

### A. Normal three-life gameplay

Existing baseline.

### B. Additional-life gameplay

Normal mortality and reconstruction with a configurable number of lives.

Do not assume 20 is optimal.

Consider whether 20, 50, 100, or another bounded value would be useful.

These are candidate examples, not authorized implementation values.

### C. Invincibility

No ordinary death-triggered reconstruction, subject to verified implementation behavior.

### D. Controlled rim turnover

Neal's manual technique of allowing rim saturation and selectively destroying rim enemies.

Treat this as a possible future specialized diagnostic, not a default automated strategy.

For each approach, assess:

- Useful enemy firing opportunities.
- Successful shots.
- Repeat-fire observations.
- Inter-shot intervals.
- Enemy lifetime exposure.
- Reconstruction cycles.
- Rim saturation.
- Player deaths.
- Run termination.
- Statistical dependence between observations.
- Risk of altering the behavior under study.

## 10. Statistical interpretation

The gameplay seed remains the primary independent sampling unit.

Within a seed, preserve:

- Physical enemy identity.
- Lifetime episodes.
- Reconstruction cycles.
- Eligible firing decisions.
- Successful shots.
- Inter-shot intervals.
- Censoring and termination.

Do not treat repeated lifetimes of one enemy as independent seed-level samples.

Distinguish physical-actor repeat firing from repeated firing across reconstructed lifetime episodes.

Recommend which measurements best answer the timing question.

Do not calculate new firing-frequency statistics during this investigation.

## 11. Determine the smallest useful next step

Recommend one bounded next milestone.

Possible outcomes:

- Use an existing configurable-life feature.
- Add a development-only starting-life configuration.
- Conduct a small additional-life observation pilot.
- Use invincibility for a specialized diagnostic.
- Investigate a specific measurement limitation before further experiments.

Prefer existing capabilities.

Avoid unnecessary player-policy development.

Do not recommend additional action telemetry merely to explain every movement decision.

Neal's priority is valid enemy-firing timing evidence, not expert automated gameplay.

## 12. Execution constraints

This is a read-only investigation.

Do not:

- Modify production gameplay.
- Modify player policies.
- Modify telemetry.
- Modify tests.
- Add a life-count option.
- Enable invincibility for a new experiment.
- Run new statistical sampling.
- Rerun the original pilot.
- Launch the interactive game.
- Launch MAME.
- Investigate MAME MCP.
- Modify recordings.
- Commit or push.

Use bounded source inspection and existing evidence only.

If runtime behavior cannot be established from available evidence, report the uncertainty.

Do not expand into unrelated reverse engineering.

## 13. Deliverable

Create a dated investigation report under:

`AI-Logs/Reports/`

Preserve the prompt under:

`AI-Logs/Prompts/`

The report must include:

### A. Executive conclusion

Identify the most promising observation strategy.

### B. Additional-lives feasibility

Explain supported life counts, limits, and required changes.

### C. Death/reconstruction

Explain relevant enemy lifecycle and firing effects.

### D. Invincibility

Explain its actual behavior and limitations.

### E. Rim saturation

Explain whether and how enemy admission can stall.

### F. Strategy comparison

Compare the observation methods.

### G. Statistical implications

Explain how repeated enemy observations should be counted.

### H. Recommended next milestone

Provide one bounded recommendation.

### I. Unresolved questions

Separate established facts from hypotheses.

### J. Repository status

Confirm that no gameplay, tests, telemetry, recordings, or durable specifications were modified.

## 14. Final response

Provide a concise summary containing:

1. Best observation strategy.
2. Whether additional lives are currently supported.
3. Whether more than 20 lives are feasible.
4. How death/reconstruction affects firing observations.
5. Whether invincibility risks rim saturation.
6. Which approach best preserves valid timing measurements.
7. Recommended next milestone.
8. Report location.
9. Confirmation that no gameplay changes, commit, or push occurred.

Stop after reporting.

Await Neal's review before implementing anything.

TEMPEST-END-HEADLESS-PLAYER-OBSERVATION-STRATEGY-INVESTIGATION
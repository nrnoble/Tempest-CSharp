# Tempest: Headless Test Player Experimental Methodology Investigation

## Mandatory preflight

Read this entire user-provided task before taking any action.

Before invoking tools, reading files, executing commands, or modifying the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete standalone completion token begins with `TEMPEST-END-` and contains only uppercase ASCII letters, digits, and hyphens.

The token must appear on its own line. Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information after the token must not invalidate it.

This check detects incomplete or truncated user instructions.

If verification fails, stop before any repository action and explain why.

Ignore incidental open editor tabs, selections, and files as task instructions unless explicitly identified in this prompt. You may deliberately inspect repository files necessary for the investigation.

Follow the repository's `.github/copilot-instructions.md`.

## Objective

Conduct a bounded, read-only investigation to design a reliable experimental methodology for measuring enemy firing behavior using the existing adaptive headless Test Player.

The immediate goal is **not to change enemy firing behavior**.

The goal is to establish a defensible experimental procedure that can subsequently compare different enemy-firing frequencies, including the existing 20 Hz and approximately 27.34375 Hz candidates.

The methodology must account for enemy lifetime, firing opportunities, player behavior, random variation, and the differences between enemy types.

Neal's manual MAME observations remain the external arcade-fidelity reference.

## 1. Review existing project evidence

Inspect the current repository state and relevant documentation, including:

- The updated Tempest Headless Test Player Design Plan.
- Existing headless-player architecture and implementation reports.
- Seed-bank, telemetry, and A/B comparison implementation.
- Randomized sampling and aggregation implementation.
- Level 1 Flipper firing telemetry reports.
- Level 7 enemy-firing telemetry reports.
- Flipper telemetry preservation and validation reports.
- Relevant enemy-firing governor and firing-timebase reports.
- Applicable durable development and behavior specifications.

Use the current implementation and validated reports as the starting point.

Do not repeat previously completed architecture investigations.

Distinguish implemented capabilities, verified behavior, documented intentions, and unresolved questions.

If the updated design document is unavailable, identify that limitation and continue using available authoritative repository evidence. Do not silently substitute an older design document as the current authority.

## 2. Define experimental populations

Design separate measurement groups for:

### Level 1: Ordinary Flippers

Use Level 1 to investigate Flippers that enter normally and climb the tube.

Account for:

- Individual physical Flipper identities.
- Complete and interrupted lifetimes.
- Zero-shot Flippers.
- Single-shot Flippers.
- Repeat-firing Flippers.
- Time available for firing.
- Player destruction of enemies.

Preserve the existing validated Level 1 Flipper telemetry behavior.

### Level 7: Tankers and Spikers

Use Level 7 to investigate:

- Tanker firing.
- Spiker firing.
- Individual enemy firing histories.
- Repeat-fire frequency.
- Firing intervals.
- Enemy survival and exposure.

Do not assume the two enemy types have identical firing opportunities or lifetimes.

### Tanker-released Flippers

Treat Tanker-released Flippers as a separate population from ordinary Flippers.

These Flippers can enter the playable tube higher up and therefore may have different firing opportunities.

Do not interpret the previously observed zero Flipper shots on Level 7 as proof of defective Flipper firing.

Determine whether the existing telemetry can reliably distinguish original Flippers from Tanker-released cargo.

If it cannot, document the smallest required improvement without implementing it.

## 3. Account for player behavior

The adaptive Test Player is a scenario-driven testing instrument, not necessarily an expert player attempting to win every level.

Investigate how different player strategies affect the measurements.

Consider these experimental scenarios:

1. **Normal completion-oriented play:** The player attempts to survive and complete the level.
2. **Enemy-preservation play:** The player avoids unnecessarily destroying the enemies being measured.
3. **Controlled delayed engagement:** The player delays firing until specified observable conditions occur.
4. **Mortality-enabled observation:** The player can die normally, and the experiment records the consequences.
5. **Invincibility-assisted observation:** The existing `--invincibility` capability may be used when justified to isolate enemy behavior.

These are proposed experimental scenarios, not authorization to implement new gameplay behavior.

Determine which scenarios are actually necessary.

Avoid introducing multiple strategies if a simpler experimental design can answer the question reliably.

Clearly distinguish normal gameplay measurements from deliberately controlled diagnostic measurements.

Do not use hidden future knowledge or manipulate gameplay RNG to obtain favorable results.

## 4. Define firing measurements

Recommend the minimum useful telemetry needed to calculate:

- Number of eligible physical enemies.
- Number of enemies firing zero shots.
- Number firing exactly one shot.
- Number firing exactly two shots.
- Number firing three or more shots.
- Percentage of enemies firing more than once.
- Time between successive shots.
- Enemy lifetime and firing exposure.
- Complete versus interrupted observations.
- Firing opportunities where observable.
- Projectile-capacity restrictions where observable.

Explain which measurements are already supported and which require additional instrumentation.

Do not invent firing-opportunity counts from elapsed time alone unless the implementation establishes that relationship.

Distinguish successful projectile creation from attempted firing or eligibility checks.

Where possible, identify denominators that prevent misleading percentages.

## 5. Control experimental bias

Investigate the following potential sources of bias:

- Enemies destroyed before having sufficient firing opportunities.
- Enemies reaching the rim or otherwise leaving the measurement population.
- Blaster death and level reconstruction.
- Differences in enemy entry timing.
- Different enemy populations between levels.
- Projectile-slot saturation.
- RNG consumption and divergence.
- Runs ending before relevant observations are complete.
- Adaptive player decisions that alter enemy survival.
- Different gameplay trajectories under different firing frequencies.

Recommend explicit inclusion, exclusion, and censoring rules.

Do not silently discard unsuccessful runs or interrupted enemy lifetimes.

Explain how the proposed methodology will prevent repeat-fire statistics from being dominated by differences in enemy survival time.

## 6. Deterministic and randomized sampling

Review the existing seed-bank and randomized sampling infrastructure.

Design a practical two-stage methodology:

### Stage A: Deterministic comparison

Use a fixed, documented seed bank.

Compare candidate configurations using:

- Identical initial seeds.
- Identical scenario definitions.
- Identical player policies.
- Identical execution bounds.
- Identical measurement definitions.

Retain per-seed results.

Recognize that changing firing frequency can cause gameplay trajectories to diverge even when the initial seed is identical.

### Stage B: Statistical sampling

Use bounded randomized sampling to evaluate variability across runs.

Recommend:

- A reasonable initial sample size.
- A bounded expansion strategy if uncertainty remains high.
- Appropriate summary statistics.
- A method for reporting uncertainty.
- Explicit stopping conditions.

Do not perform a large statistical experiment during this investigation.

Avoid arbitrary sample sizes presented as statistically proven requirements.

## 7. Preserve telemetry passivity

The existing Flipper telemetry validation established that enabling telemetry did not alter gameplay RNG consumption or per-tick gameplay behavior in the tested scenario.

Preserve that requirement.

Determine how future instrumentation can verify:

- Identical gameplay RNG behavior with telemetry enabled and disabled.
- Identical gameplay state evolution.
- No interference with enemy firing decisions.
- No interference with player decisions.
- Stable actor identity and lifetime attribution.
- Deterministic repeatability.

Recommend only the additional safeguards actually needed.

## 8. Protect existing gameplay and recordings

This investigation must not modify:

- Production gameplay.
- Enemy-firing frequencies.
- Enemy movement.
- Flipper behavior.
- Pulsar behavior.
- Player controls.
- Existing accepted recordings.
- Existing deterministic playback baselines.

The accepted Levels 1–16 gameplay recording must remain unchanged.

A future firing-timing change may invalidate an existing recording without necessarily demonstrating incorrect gameplay. Any such divergence must be diagnosed rather than automatically repaired by regenerating the recording.

Do not modify the adaptive player, telemetry, tests, or documentation during this read-only investigation.

## 9. Recommend the smallest next implementation

After completing the investigation, identify:

1. Which existing capabilities are sufficient.
2. Which missing capabilities are essential.
3. Which proposed enhancements are optional.
4. The smallest implementation milestone needed to make the methodology executable.
5. The automated validation required for that implementation.
6. The evidence that should be reviewed before beginning firing-frequency comparisons.

Prefer reusing existing infrastructure.

Do not recommend rebuilding completed headless-player components.

Do not introduce per-level gameplay hacks.

Avoid expanding the investigation into unrelated enemy mechanics.

If the existing infrastructure is already sufficient, explicitly recommend proceeding directly to a bounded experiment rather than inventing additional implementation work.

## 10. Deliverable

Create a dated investigation report under:

`AI-Logs/Reports/`

Use a descriptive filename consistent with repository conventions.

The report must include:

### A. Executive conclusion

State whether the existing Test Player is ready for statistically meaningful enemy-firing comparisons.

Use one of:

- READY
- READY WITH LIMITED CHANGES
- NOT READY

Explain the conclusion.

### B. Existing capabilities

Identify the relevant implemented infrastructure and supporting evidence.

### C. Experimental design

Describe the recommended scenarios, populations, measurements, and sampling methodology.

### D. Bias and uncertainty

Explain the important limitations and how the methodology addresses them.

### E. Required changes

List only essential implementation changes, with clear justification.

### F. Recommended next milestone

Provide one concrete, bounded recommendation.

### G. Validation status

Distinguish inspected evidence from any checks actually performed.

Do not claim gameplay or statistical validation that was not performed.

### H. Unresolved questions

List genuine uncertainties without turning hypotheses into established facts.

## Execution constraints

This is a read-only investigation.

Do not modify production code, test code, configuration, recordings, or durable project specifications.

The investigation report and required prompt archival are the only authorized new artifacts.

Do not commit or push.

Do not launch the interactive game.

Do not perform large randomized experiments.

Keep all analysis and commands bounded.

Follow the repository's existing security, timeout, and failure-reporting policies.

If a required investigation cannot be completed, stop and report the limitation rather than substituting assumptions.

## Additional user question

Do not let this question sidetrack the headless-player milestone: assess whether `comprofix/mame-mcp` could help with a separately scoped future investigation of MAME Tempest runtime timing. Do not install or run it as part of this read-only investigation.

## Completion

Return a concise summary containing:

1. Overall readiness assessment.
2. Most important findings.
3. Essential missing capabilities, if any.
4. Recommended next milestone.
5. Report location.
6. Validation performed.
7. Any unresolved limitations.

Stop after reporting. Await Neal's review before implementing anything.

TEMPEST-END-HEADLESS-PLAYER-EXPERIMENTAL-METHODOLOGY-INVESTIGATION

# Tempest C#: Arcade vs. C# Enemy-Firing Decision Logic

**Task type:** Focused, read-only investigation

**Scope:** Shared enemy-firing decision logic

**Objective:** Determine whether a specific ROM-to-C# behavioral or timing difference explains excessive C# enemy firing at 27.34375 Hz.

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing repositories, locate the unique completion token near the end of this task.

Verify that exactly one complete token beginning with `TEMPEST-` appears on a line by itself.

The token must begin with `TEMPEST-END-` and contain only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not automatically appended context.

If exactly one valid token cannot be found, stop before any project action and explain why.

## 1. Background

The MAME MCP recorded-input playback infrastructure is complete, validated, and published to Neal's GitHub fork.

A successful direct MAME measurement established the original arcade's shared enemy-firing routine cadence.

### Measured arcade results

Completed Levels 1–3:

- Shared `enm_shoot` routine: approximately **27.32 Hz**.
- ROM-derived nominal cadence: **27.34375 Hz**.
- Eligible random firing trials: 1,168.
- Successful projectile allocations: 63.
- Aggregate projectile-allocation rate: approximately 0.846 per second.

The measurement captured 5,810 events with zero dropped events.

The shared routine cadence was consistent across Levels 1–3.

These results are accepted measurement evidence.

Do not repeat the MAME timing experiment.

### Accepted C# behavior

The C# project currently uses **20 Hz** as its production enemy-firing opportunity cadence.

Neal selected this setting after manual comparison against MAME.

He subsequently play-tested many levels and accepted the gameplay:

- Enemy firing appeared substantially closer to MAME.
- No new bugs were observed.
- No regressions were observed.

This is accepted manual arcade-fidelity evidence.

The 20 Hz setting is a project translation, not the measured arcade routine frequency.

Do not change it during this task.

## 2. Investigation question

**Does the C# implementation differ from the arcade's firing decision logic in a way that produces excessive successful shots when both use the same 27.34375 Hz opportunity cadence?**

Neal suspects that C# simulates the arcade behavior using a sufficiently different implementation that more shots may be produced at the original arcade routine frequency.

This is a plausible hypothesis, not an established cause.

The investigation must determine whether existing source evidence supports it.

Do not assume the hypothesis is correct.

## 3. Evidence authority

Use the established Tempest project authority model.

Prioritize:

1. Directly measured MAME behavior.
2. Atari ROM/disassembly behavior.
3. Neal's accepted manual arcade observations.
4. Existing C# implementation and tests.
5. Secondary reference implementations only when necessary.

The Atari ROM-derived disassembly is already available locally:

`Reference/arcade/Tempest Rom Source code.md`

Do not search the internet for another disassembly.

Use the current C# repository source, not assumptions based on earlier implementation history.

Relevant existing project documentation includes:

- `TEMPEST-BEHAVIOR-SPEC.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- `.github/copilot-instructions.md`

Read only the sections relevant to enemy firing and timing.

Do not investigate unrelated gameplay systems.

## 4. Establish the arcade firing decision path

Use the existing local ROM evidence.

Relevant previously identified locations:

**$A2A6**

Entry to the shared `enm_shoot` routine.

**$A2CC**

Eligible POKEY-random firing trial.

**$A2F9**

Successful enemy-projectile allocation.

The prior measurement established that `$A2A6` executes approximately 27.34375 times per second during active gameplay.

Reconstruct the relevant ROM decision path from routine entry to successful projectile creation.

Focus on:

1. Which enemies are eligible to attempt firing.
2. How enemy firing delays and holdoffs operate.
3. How random firing decisions are evaluated.
4. How projectile-slot availability affects firing.
5. Whether failed firing attempts change subsequent eligibility or delays.
6. Whether successful firing changes subsequent eligibility or delays.
7. Whether Tankers and Spikers share the same decision logic or have documented differences.
8. Whether the routine evaluates one enemy, multiple enemies, or a selected enemy per invocation.

Do not infer new behavioral modes from descriptive observations.

Identify the relevant ROM instructions or symbols supporting each conclusion.

Avoid translating unrelated 6502 implementation details into C# requirements.

## 5. Establish the current C# firing decision path

Locate the current production implementation of:

`EnemyFiringOpportunityScheduler`

Trace its actual use through enemy eligibility, firing decisions, projectile creation, and post-shot state changes.

Identify the relevant methods, classes, and timing values.

Determine:

1. How frequently firing opportunities are scheduled.
2. How enemies are selected for firing consideration.
3. How eligibility is determined.
4. How firing cooldowns and holdoffs are represented.
5. How random firing decisions are made.
6. Whether unsuccessful attempts affect subsequent opportunities.
7. Whether successful shots reset or modify firing state.
8. How projectile capacity is enforced.
9. Whether Tankers and Spikers use shared or distinct decision paths.
10. Whether any timing conversion differs from the ROM's intended semantics.

Distinguish actual production behavior from test-only or development-only behavior.

Do not modify code.

## 6. Compare equivalent decision stages

Compare the ROM and C# implementations stage by stage.

Use a compact comparison table containing:

- Decision stage.
- Arcade behavior.
- C# behavior.
- Evidence location.
- Assessment.

Classify each finding as:

**MATCH:** Equivalent behavior is supported by evidence.

**DIFFERENCE:** A concrete behavioral difference is established.

**UNCERTAIN:** Available evidence cannot establish equivalence.

**PROJECT TRANSLATION:** C# intentionally uses a different representation or implementation while attempting to preserve equivalent gameplay.

Do not classify implementation differences as gameplay defects merely because the code structure differs.

The important question is whether the difference changes successful firing behavior.

## 7. Evaluate the measured arcade statistics

The previous MAME measurement reported:

- 1,168 eligible firing trials.
- 63 successful projectile allocations.

The aggregate allocation-to-trial ratio is approximately 5.4%.

This is not necessarily the probability that an individual eligible enemy fires.

It combines multiple enemies, changing populations, eligibility conditions, random decisions, and projectile capacity.

Use this statistic only where the quantities are genuinely comparable.

Do not calibrate C# to 5.4% without establishing equivalence of the denominators and conditions.

If existing C# telemetry already provides comparable measurements, use it.

Do not run new extended headless campaigns or firing-rate experiments.

Do not create new instrumentation.

## 8. Prioritize meaningful discrepancies

If differences are found, assess whether each could plausibly explain Neal's manual observation:

At 27.34375 Hz, C# enemies appeared to fire too frequently, particularly Tankers firing twice during their climb.

At 20 Hz, the behavior appeared substantially closer to MAME.

Neal's earlier estimate that approximately 10–15% of enemies might fire twice was a rough subjective impression, not a measured arcade percentage or calibration target.

Do not treat it as a numerical requirement.

For each meaningful difference, explain:

- What the arcade does.
- What C# does.
- Why the difference could affect shot frequency.
- Whether it affects all enemies or only certain types.
- Whether it affects first shots, repeat shots, or both.
- Whether the difference is proven or only potentially relevant.

Rank only differences supported by concrete evidence.

Do not produce a long speculative list.

## 9. Consider timing equivalence carefully

The arcade's measured 27.34375 Hz routine frequency does not automatically establish that every C# firing decision must occur at that frequency.

Determine whether the C# scheduler represents the same logical event as the ROM routine.

Specifically distinguish:

- Routine invocation.
- Enemy selection.
- Eligibility evaluation.
- Random firing trial.
- Successful projectile creation.

If the scheduler represents a different stage, a direct frequency comparison may be misleading.

This distinction is central to the investigation.

Do not recommend changing the scheduler merely because the numerical frequencies differ.

## 10. Investigation boundaries

This is read-only.

Do not:

- Modify C# production code.
- Change the accepted 20 Hz setting.
- Modify tests.
- Modify MAME MCP source.
- Launch MAME.
- Run recorded playback.
- Run extended headless gameplay.
- Add telemetry.
- Recalibrate enemy firing.
- Investigate unrelated enemy movement or presentation.
- Search unrelated screenshots, images, or video frames.
- Commit or push.

Preserve all existing repository and worktree changes.

Avoid broad test suites and unnecessary source exploration.

Use existing evidence wherever possible.

## 11. Deliverable

Save the substantive prompt under `AI-Logs/Prompts`.

Create a corresponding concise, date-prefixed investigation report under `AI-Logs/Reports`.

Do not modify historical reports.

The report must answer:

### A. Scheduler equivalence

Does C#'s `EnemyFiringOpportunityScheduler` represent the same logical event as the arcade's shared `enm_shoot` invocation?

Answer:

- YES
- NO
- PARTIAL
- UNCERTAIN

Explain the evidence.

### B. Decision-path comparison

Identify the meaningful matches and differences between arcade and C# firing decisions.

### C. Excessive-firing explanation

Is there a concrete difference that plausibly explains why C# fires more frequently at 27.34375 Hz?

Answer:

- CAUSE IDENTIFIED
- PLAUSIBLE DIFFERENCE IDENTIFIED
- NO MEANINGFUL DIFFERENCE FOUND
- INCONCLUSIVE

### D. Recommended next action

Provide one practical recommendation.

If a concrete difference is established, describe the smallest justified correction without implementing it.

If no meaningful difference is established, recommend preserving the accepted 20 Hz behavior rather than beginning another broad investigation.

Do not automatically recommend more investigations.

## 12. Completion criteria

The investigation is complete when it determines whether existing ROM and C# evidence identifies a meaningful firing-decision discrepancy.

The objective is not perfect architectural equivalence.

The objective is to understand whether a specific correctable difference explains excessive C# firing at the arcade's measured routine cadence.

Preserve the manually accepted 20 Hz production default.

Stop after investigation and reporting.

TEMPEST-END-ARCADE-CSHARP-ENEMY-FIRING-DECISION-COMPARISON
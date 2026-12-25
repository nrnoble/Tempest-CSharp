# Tempest C#: Investigate Avoidable Death, Seed 224, Level 88

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete user-provided token beginning with `TEMPEST-END-` appears on a line by itself and contains only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not appended agent context.

If the token is missing, incomplete, duplicated, or malformed, stop before any project or repository action and explain why.

## 1. Objective

Conduct a focused, read-only investigation of the adaptive Test Player's death on decimal seed 224, Level 88.

Neal has manually reviewed the death and believes it could have been avoided.

The investigation must answer:

**What could the Test Player reasonably have done differently to prevent this death, and what is the smallest general-purpose controller improvement that would enable that behavior?**

Do not stop at identifying the fatal collision.

Investigate the controller's preceding decisions, available alternatives, and the timing of the developing threat.

Provide actionable recommendations supported by evidence.

**Do not implement any correction during this task.**

## 2. Established incident

The completed survival stress test recorded:

- Decimal seed: 224.
- Starting level: 1.
- Fatal level: 88.
- Global simulation tick: 130364.
- Level-relative tick: 801.
- Fatal actor: `cargo-pulsar:37`.
- Fatal lane: 4.
- Pulsar depth: 139.125.
- Blaster lane: 4.
- Controller target: Spiker.
- Controller maneuver: Offensive firing.
- Remaining Super Zapper charges: 2.
- Super Zapper activation: No.

The fatal Pulsar was not present in the immediately preceding threat snapshot.

A same-update Tanker cargo-release interaction is possible, but its exact timing and avoidability have not been established.

Do not treat that explanation as proven.

## 3. Required references

Read the relevant sections of:

`AI-Logs/Reports/2026-12-24-repair-persistence-complete-fifty-death-stress-test-report.md`

And the associated machine-readable results artifact.

Locate the detailed seed 224 death record and preceding decision history.

Use the current active source to understand controller decisions and production collision behavior.

Do not inspect unrelated historical reports or conduct broad repository investigations.

Do not treat unrelated files merely open in VS Code as task input.

## 4. Reproduce the incident

Reproduce seed 224 using:

- Starting level: 1.
- Decimal seed: 224.
- Three starting lives.
- Normal damage.
- Normal bonus-life behavior.
- Invincibility disabled.
- Current accepted adaptive controller.
- Natural level progression.
- Unmodified RNG behavior.

Do not start directly at Level 88.

Use the existing deterministic headless infrastructure.

Prefer the existing death diagnostic rather than rebuilding the stress-test harness.

Stop at the relevant death.

If the current source no longer reproduces the recorded event, report the divergence and investigate its immediate cause within the bounded scope.

Do not silently substitute historical source or binaries.

Do not launch the interactive game.

## 5. Reconstruct the fatal encounter

Examine approximately 160 simulation updates preceding the death.

Extend the window backward only if necessary to identify a meaningful earlier decision.

Establish:

1. When the relevant Tanker appeared.
2. Which lane it occupied.
3. Whether the Tanker was destroyed or otherwise released cargo.
4. When the fatal Pulsar materialized.
5. When the Pulsar became dangerous.
6. Whether its destructive state was predictable before materialization.
7. When the Blaster entered Lane 4.
8. Why the controller remained in Lane 4.
9. Whether the Spiker-targeting maneuver constrained movement.
10. What other threats limited available escape routes.

Distinguish actual observed state from inferred or hypothetical state.

## 6. Investigate earlier avoidance opportunities

This is the central requirement.

Do not examine only the fatal simulation update.

Determine whether the controller had an earlier opportunity to avoid entering or remaining in the fatal situation.

Examine:

### A. Ordinary movement

- Could the Blaster have moved to an adjacent safe lane?
- Was an escape route available before the Pulsar materialized?
- Was the route still available when the danger became imminent?
- Did the controller evaluate that movement?
- If evaluated, why was it rejected?
- Did an offensive maneuver prevent its execution?

### B. Offensive decisions

- Was continuing the Spiker attack appropriate?
- Could the controller have safely interrupted or repositioned during that attack?
- Did an earlier Tanker engagement create or expose the danger?
- Could different offensive targeting have prevented the encounter?
- Was there a safe offensive action that preserved pressure on enemies?

Do not assume the controller should stop attacking.

Prefer solutions that retain aggressive offense while avoiding predictable hazards.

### C. Cargo anticipation

Determine whether existing information about the Tanker and its cargo could have supported an earlier defensive decision.

Investigate whether the controller:

- Knew the Tanker's cargo species.
- Could predict the cargo-release lane.
- Could identify a potentially destructive Pulsar before materialization.
- Already had relevant threat-prediction mechanisms.
- Failed to incorporate cargo-release consequences into movement safety.

Do not assume hidden future RNG outcomes are legitimately available to the controller.

Distinguish information available at decision time from information visible only through diagnostic hindsight.

### D. Super Zapper

Determine whether Super Zapper could have prevented the death under actual production rules.

However:

**Super Zapper remains a last-resort defensive mechanism.**

Do not recommend earlier or more frequent activation when a practical ordinary movement or offensive action would have prevented the death.

## 7. Analyze controller decision ownership

Inspect the relevant existing mechanisms:

- Offensive target selection.
- Offensive maneuver continuation.
- Ordinary survivability evaluation.
- Validated ordinary-action execution.
- Proactive escape-window enforcement.
- Open-rim defensive movement.
- Maneuver ownership and cancellation.
- Predictive last-resort Super Zapper.

Determine whether the death resulted from:

1. A threat not represented in survivability evaluation.
2. A represented threat evaluated too late.
3. A safe action recognized but not executed.
4. Offensive maneuver ownership preventing necessary movement.
5. An earlier avoidable offensive positioning decision.
6. A genuinely unpredictable same-update event.
7. Another demonstrated mechanism.

These are investigation categories, not assumed causes.

Do not reopen accepted controller functionality without concrete evidence.

## 8. Test proposed avoidance actions

Where practical, use bounded diagnostic counterfactuals.

For example:

- One adjacent-lane movement at an earlier decision point.
- A different safe offensive firing decision.
- An earlier repositioning decision.
- Avoiding a lane that becomes dangerous after cargo release.

Use temporary diagnostic instrumentation only.

Do not change production gameplay or permanently modify controller strategy.

For each candidate:

1. Identify the exact decision tick.
2. Identify the information available at that tick.
3. Specify the alternative action.
4. Determine whether it was legal.
5. Determine whether it avoided the fatal collision.
6. Check whether it created another immediate danger.
7. Explain whether the controller could reasonably have selected it without hindsight.

If an alternative changes subsequent RNG consumption or gameplay progression, explain that limitation.

A counterfactual that merely survives one additional update is not sufficient proof of a generally effective correction.

Do not perform a broad seed sweep.

## 9. Required recommendations

**VS Code Copilot must provide its own engineering recommendation for how this death could have been avoided.**

Do not return only a list of possible causes.

Rank up to three candidate solutions.

For each candidate, provide:

### Proposed behavior

Explain precisely what the controller would do differently.

### Trigger

Identify the observable game state that should activate the behavior.

### Earliest useful intervention

Identify the earliest decision point at which the proposed behavior could prevent the death.

### Implementation approach

Describe the smallest likely change to existing controller logic.

Identify relevant methods or components.

Do not write implementation code.

### Evidence

Explain which observations or bounded counterfactual tests support the recommendation.

### General applicability

Explain how the correction would help with similar situations beyond seed 224.

Avoid seed-specific rules.

### Regression risks

Evaluate potential effects on:

- Aggressive targeting.
- Offensive maneuver continuation.
- Defensive movement.
- Super Zapper frequency.
- Movement-route ownership.
- Existing accepted gameplay behavior.

### Validation plan

Recommend focused automated tests and a bounded deterministic reproduction.

Do not propose another large stress test as the initial validation.

## 10. Select a preferred solution

After comparing the candidates, identify:

**RECOMMENDED CORRECTION**

Explain:

1. The confirmed failure mechanism.
2. Why the death was avoidable, if established.
3. The preferred controller behavior.
4. Why this is preferable to the alternatives.
5. The smallest expected implementation scope.
6. The principal regression risk.
7. The focused acceptance test.

If the evidence does not establish avoidability, say so explicitly.

Do not invent a correction merely to satisfy the request.

If several solutions remain plausible, identify the decisive missing evidence rather than recommending speculative changes.

## 11. Preserve accepted behavior

The Test Player has demonstrated excellent survival and aggressive offensive performance.

The recent 65 completed Level 1–96 campaigns produced:

- 64 zero-death campaigns.
- One campaign with a death.
- A 98.46% observed zero-death completion rate.

Preserve:

- Aggressive Tanker targeting.
- Aggressive Flipper and rim-Flipper targeting.
- Spiker interception.
- Fuseball targeting.
- Pulsar targeting and avoidance.
- Ordinary survival-action execution.
- Proactive escape-window enforcement.
- Predictive last-resort Super Zapper.
- Open-rim maneuver-ownership correction.
- Existing movement adjacency validation.
- Deterministic gameplay behavior.

The guiding principle remains:

**Defensive systems protect aggressive offense; they must not replace it.**

Do not recommend passive lane camping, broad offensive suppression, or excessive Super Zapper use.

## 12. Scope and execution limits

This is one focused investigation.

Do not:

- Modify production gameplay.
- Implement controller changes.
- Redesign maneuver planning.
- Recalibrate enemy behavior.
- Investigate unrelated deaths.
- Repeat the 50-death stress test.
- Run broad solution test suites.
- Investigate MAME or arcade ROM behavior.
- Analyze unrelated images or recordings.
- Perform Git closeout.

Use explicit bounds for all long-running operations.

Reuse existing diagnostic infrastructure.

Avoid rebuilding an elaborate temporary harness.

If reproduction or analysis becomes blocked, stop and report the limitation rather than entering repeated retry loops.

Follow existing Windows-security and stall self-stop instructions.

## 13. Repository protection

Preserve the current active worktree.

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

Do not reopen completed enemy-firing pilot work.

Do not substitute stale binaries or historical source.

Any temporary diagnostic instrumentation must be isolated and must not change controller decisions or production gameplay.

## 14. Reporting

Save this prompt under:

`AI-Logs/Prompts`

Create one concise paired investigation report under:

`AI-Logs/Reports`

Use matching descriptive date-prefixed filenames.

Do not rewrite historical reports.

### Required report structure

**A. Reproduction**

- Source identity.
- Seed and configuration.
- Reproduction result.
- Fatal tick and collision.

**B. Timeline**

- Relevant Tanker activity.
- Cargo release.
- Pulsar materialization.
- Pulsar hazard timing.
- Blaster positioning.
- Offensive decisions.
- Available escape opportunities.

**C. Root cause**

Separate:

- Fatal collision mechanism.
- Controller decision mechanism.
- Confirmed facts.
- Remaining uncertainties.

**D. Avoidability**

Explain the earliest practical action that could have prevented the death.

Include bounded counterfactual evidence where available.

**E. Candidate corrections**

Rank up to three general-purpose approaches.

**F. Recommended correction**

Provide one preferred solution, its justification, implementation scope, and regression risks.

**G. Focused validation plan**

Identify the tests needed for a future implementation milestone.

**H. Repository disposition**

Confirm:

- Investigation only.
- No controller implementation changes.
- No production gameplay changes.
- No staging, commit, or push.
- Unrelated worktree contents preserved.

## 15. Completion criteria

The investigation is complete when:

1. Seed 224 is reproduced or a concrete reproduction limitation is documented.
2. The Level 88 death timeline is reconstructed.
3. The fatal cargo-Pulsar mechanism is established.
4. Earlier avoidance opportunities are evaluated.
5. Offensive maneuver decisions are examined.
6. Cargo anticipation is assessed using legitimately available information.
7. Ordinary movement and firing alternatives are considered.
8. Super Zapper is evaluated as a last resort.
9. Bounded counterfactuals are performed where practical.
10. Up to three general-purpose solutions are compared.
11. One preferred correction is recommended if supported.
12. Regression risks and focused validation are identified.
13. No controller or production gameplay changes are implemented.
14. The investigation report is saved.
15. No Git commit or push occurs.

**Stop after the investigation and recommendation.**

Neal will review the findings and authorize any subsequent implementation.

TEMPEST-END-SEED-TWO-TWENTY-FOUR-LEVEL-EIGHTY-EIGHT-DEATH-INVESTIGATION
# Tempest C#: Freeze Accepted Levels 1–48 and Investigate Open-Tube Rim-Combat Decisions

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete user-provided completion token beginning with `TEMPEST-END-` appears on a line by itself.

The token may contain only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not appended agent context.

If exactly one valid complete token cannot be identified, stop before any project or repository action and explain why.

## 1. Objective and strict scope

This milestone has two separate objectives:

1. Record and preserve Neal's manual acceptance of the existing Levels 1–48 adaptive Test Player.
2. Conduct a bounded, read-only investigation of apparently excessive defensive retreat during rim combat on **open, non-enclosed tubes only**.

### Critical scope restriction

**Neal has observed the excessive-retreat behavior only on open, non-enclosed tubes.**

He has not observed a corresponding problem on enclosed tubes.

Do not interpret this task as a general rim-combat investigation across all tube shapes.

The investigation must focus exclusively on the reported open-tube situations.

Shared controller methods may be inspected when necessary to understand the behavior.

However:

- Do not investigate enclosed-tube retreat as a suspected problem.
- Do not create enclosed-tube diagnostic scenarios merely to broaden coverage.
- Do not recommend enclosed-tube behavior changes without independently demonstrated evidence.
- Preserve all accepted enclosed-tube behavior.
- Do not generalize open-tube findings to enclosed tubes without evidence.

### Implementation restrictions

This is an investigation and documentation milestone.

Do not:

- Change Test Player strategy.
- Modify production gameplay.
- Retune constants.
- Implement a proposed correction.
- Extend the visible campaign.
- Stage, commit, or push.

The expected result is an evidence-based explanation of the existing decisions and, if justified, a recommendation for a separate future correction.

## 2. Accepted Levels 1–48 baseline

Review the current relevant implementation and these reports:

- `AI-Logs/Reports/2026-12-22-visible-test-player-levels-33-48-report.md`
- `AI-Logs/Reports/2026-12-22-tanker-released-pulsar-safety-report.md`

Consult earlier reports only when necessary.

### Manual acceptance

Neal has completed extensive manual testing through Level 48.

Following the Tanker-released Pulsar safety correction, he completed:

1. Levels 33–48 without losing a life.
2. Levels 1–48 without losing a life.

Both campaigns were considered nearly perfect.

Accepted behavior includes:

- Predictive Flipper targeting.
- Tanker targeting.
- Precise Fuseball targeting.
- Fuseball rim-occupancy safety.
- Global Spiker firing correction.
- Ascending-only Spiker targeting.
- Pulsar timing and avoidance.
- Anticipation of Tanker-released Pulsars.
- Full-route maneuver planning.
- Decisive Blaster movement.
- Projectile-aware firing.
- Existing rim defense.
- Emergency Super Zapper behavior.

**MANUAL ACCEPTANCE: PASSED for the existing Levels 1–48 Test Player.**

The current controller is the accepted baseline.

### Meaning of freeze

Freeze means:

- Record the accepted behavior.
- Preserve the current implementation.
- Avoid unrelated changes.
- Establish the accepted controller as the regression reference for future milestones.

It does not authorize a Git tag, branch, commit, or separate worktree.

Do not stage, commit, or push.

## 3. Neal's specific open-tube observation

On a small number of open, non-enclosed tube levels, estimated at no more than approximately five, Neal observed the following sequence:

1. One or more enemies reached the rim.
2. The Test Player began defensive retreat.
3. It continued retreating toward an endpoint of the open tube.
4. It appeared increasingly constrained by rim enemies.
5. Additional enemies reached the rim.
6. The controller eventually activated Super Zapper.
7. Super Zapper cleared enough enemies for the controller to resume offense and complete the level.

The observed strategy succeeded.

No deaths occurred during the two accepted campaigns.

However, Neal questions whether the controller recognized available offensive or evasive alternatives before retreating.

### Important evidence classification

This is a manual observation of behavior, not a confirmed defect.

Do not assume:

- The controller is malfunctioning.
- Retreat is always incorrect.
- Super Zapper was unnecessary.
- An offensive maneuver was definitely available.
- The same behavior occurs on enclosed tubes.

The investigation must determine what the existing controller actually evaluates.

## 4. Investigate open-tube rim-Flipper shooting

Examine how the current controller handles rim Flippers on open tubes.

### Shooting during a Flipper transition

A Blaster can destroy a rim Flipper with a correctly timed shot while the Flipper is moving toward the Blaster.

Determine whether the controller:

1. Predicts the Flipper's rim movement.
2. Recognizes a valid firing opportunity during a flip.
3. Accounts for shot availability and reload timing.
4. Accounts for player-shot travel time.
5. Evaluates the expected collision.
6. Can fire while moving.
7. Rejects otherwise valid firing opportunities because of conservative safety rules.

Distinguish three separate capabilities:

- The controller can execute the action.
- The controller recognizes when the action is available.
- The controller selects the action when appropriate.

Do not assume that implementation of a capability means it is effectively used.

## 5. Investigate moving beneath a flipping Flipper

Neal confirms that a Blaster can sometimes move beneath a rim Flipper while it is flipping.

Investigate whether the existing controller recognizes this maneuver on open tubes.

Determine:

1. Whether it predicts the Flipper's movement timing.
2. Whether it evaluates safe passage during a lane transition.
3. Whether it uses actual production collision rules.
4. Whether it incorporates the maneuver into complete-route planning.
5. Whether conservative safety logic rejects legal passage.
6. Whether it considers moving beneath a Flipper instead of retreating toward an endpoint.

Do not invent new collision exceptions.

Do not change production movement or collision behavior.

The investigation concerns the controller's understanding and selection of existing legal actions.

## 6. Investigate open-tube endpoint decisions

Open tubes have movement endpoints.

Unlike enclosed tubes, the Blaster cannot continue moving around the rim indefinitely.

However, an endpoint may also be a useful defensive position because rim enemies can approach from only one direction.

Investigate whether the controller recognizes this distinction.

### Questions

When the Blaster approaches an open-tube endpoint, does the controller consider:

- Holding position.
- Shooting an approaching rim Flipper.
- Shooting during a Flipper transition.
- Moving beneath a flipping enemy.
- Waiting for a valid firing opportunity.
- Returning to offensive targeting after immediate threats are controlled.
- Alternative complete-route maneuvers?

Determine whether the controller treats an endpoint as:

1. A useful defensive position.
2. A temporary movement constraint.
3. An unavoidable trap.

Do not assume that reaching an endpoint means the Blaster has no remaining viable action.

## 7. Investigate retreat selection

Trace the current decision process when one or more rim enemies threaten the Blaster on an open tube.

Determine how the controller chooses among:

1. Shooting an immediate threat.
2. Moving beneath a flipping enemy.
3. Holding position.
4. Moving toward another safe lane.
5. Retreating toward an endpoint.
6. Returning to offensive targeting.
7. Activating Super Zapper.

### Specific questions

Determine whether:

- Complete-route planning is used during rim defense.
- Only immediate adjacent-lane safety is considered.
- Retreat receives excessive preference over valid offensive actions.
- Target changes interrupt useful defensive attacks.
- The controller repeatedly retreats despite an available firing solution.
- Endpoint proximity changes the controller's decision.
- Defensive retreat continues after the immediate threat has passed.
- Additional enemies reach the rim because the controller remains unnecessarily defensive.

These are diagnostic questions, not established defects.

Do not change the implementation.

## 8. One- and two-enemy rim situations

Neal believes that one or two rim enemies should often be manageable without prolonged retreat or Super Zapper.

This is not an absolute rule.

Investigate representative open-tube situations involving:

- One rim Flipper.
- Two rim Flippers.
- A Flipper approaching the Blaster.
- A Flipper beginning a lane transition.
- A Blaster positioned at an endpoint.
- A Blaster with a shot available.
- A Blaster temporarily unable to fire.
- Additional enemies approaching the rim from inside the tube.

Determine whether valid ordinary defensive or offensive actions exist.

Do not use enemy count alone to determine danger.

Actual timing, position, shot availability, collision rules, and escape routes must govern the assessment.

## 9. Super Zapper decision analysis

The accepted Test Player policy reserves Super Zapper for situations where ordinary movement and firing cannot provide a viable survival solution.

Neal recognizes that an earlier Super Zapper activation may sometimes be strategically reasonable.

The objective is not to prohibit Super Zapper use.

### Investigate

1. What conditions trigger Super Zapper?
2. Which ordinary defensive alternatives are evaluated first?
3. Does the controller recognize shots during rim-Flipper transitions?
4. Does it recognize moving beneath a flipping Flipper?
5. Does it consider holding an open-tube endpoint?
6. Does prolonged retreat contribute to enemy accumulation?
7. Can Super Zapper be selected while a viable ordinary maneuver exists?
8. Does the controller evaluate whether delaying Super Zapper would increase danger?

### Tactical distinction

Super Zapper may be the best available action even when immediate death is not mathematically certain.

However, a sequence of unnecessarily conservative retreats could create a situation that later requires Super Zapper.

Determine whether the existing controller distinguishes these situations.

Do not assume that a successful Super Zapper activation was incorrect.

## 10. Open-tube geometry restriction

Use existing production tube geometry and movement rules.

Focus on:

- Open-tube endpoints.
- Legal movement directions.
- Rim-Flipper pursuit.
- Endpoint defensive positioning.
- Complete-route safety.
- Escape-route availability.
- Access to offensive targets inside the tube.

Do not modify geometry.

Do not introduce wrapping across open endpoints.

Do not investigate enclosed-tube strategy as a separate topic.

Shared controller methods may be examined only as needed to understand the open-tube observations.

## 11. Bounded investigation method

Start with code-path analysis.

Identify:

1. Relevant controller methods.
2. Existing rim-combat decision rules.
3. Existing defensive movement rules.
4. Existing Super Zapper conditions.
5. Existing focused test coverage.

Do not begin with broad automated campaigns.

### Diagnostic validation

If code inspection alone cannot resolve a material question, use a small number of bounded diagnostic scenarios.

Prefer existing tests and deterministic simulation-state inspection.

Focus on open tubes.

Potential scenarios:

- One rim Flipper with a valid defensive shot.
- Two rim Flippers with a safe offensive maneuver.
- A legal movement-under-Flipper opportunity.
- An endpoint position with an available shot.
- A genuine emergency requiring Super Zapper.

For each scenario, determine:

- Current tactical state.
- Available legal actions.
- Controller-selected action.
- Why that action was selected.
- Whether a better supported alternative existed.

Do not claim that an alternative was better without evaluating its timing and safety.

### Stop conditions

Keep the investigation tightly bounded.

Do not create a new testing framework.

Do not add production instrumentation.

Do not modify controller code.

If a scenario cannot be reproduced using existing infrastructure without implementation changes, report that limitation.

Do not repeatedly expand the investigation.

### Image and recording restriction

No images or video frames are supplied.

Do not search for, enumerate, inspect, or analyze repository screenshots, images, recordings, videos, or unknown visual assets.

Use existing code, tests, and bounded simulation-state evidence.

## 12. Preserve accepted implementation

Do not modify:

- Adaptive targeting.
- Movement planning.
- Rim-Flipper behavior.
- Tanker targeting.
- Fuseball targeting.
- Spiker firing.
- Pulsar targeting.
- Tanker-released Pulsar safety.
- Super Zapper logic.
- Production gameplay.
- Level progression.
- Seed handling.
- Speed control.
- Recorded-input behavior.
- MAME MCP.
- ROM/reference assets.

Do not extend the visible Test Player beyond Level 48.

Do not implement a new expert-player strategy.

Do not introduce speculative risk-scoring systems.

Do not tune constants.

The investigation should determine whether a future correction is justified.

## 13. Repository protection

Inspect starting Git status.

Preserve existing tracked and untracked work.

Do not reset, clean, stash, delete, or overwrite unrelated files.

Do not stage, commit, or push.

Do not create another worktree.

Do not reopen completed enemy-firing pilot work.

Do not treat unrelated files merely open in VS Code as task input.

Follow existing Windows-security and stall self-stop instructions.

All potentially long tests, simulations, and commands must have explicit time, tick, iteration, or process bounds.

Stop stalled operations rather than waiting indefinitely.

Do not report canceled, blocked, or timed-out commands as passed.

Do not launch the interactive game.

Neal will perform any necessary manual gameplay testing.

## 14. Documentation and reporting

Save this prompt under:

`AI-Logs/Prompts`

Create one corresponding investigation report under:

`AI-Logs/Reports`

Use matching descriptive date-prefixed filenames.

Do not rewrite historical reports.

### Accepted baseline documentation

Update the relevant existing sections of:

- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-BEHAVIOR-SPEC.md`

Record Neal's manual acceptance of the Levels 1–48 Test Player.

Clearly distinguish:

- Manually accepted gameplay.
- Existing implementation behavior.
- Automated validation.
- Development-only Test Player behavior.
- Unresolved tactical observations.

Do not describe the open-tube retreat observation as a confirmed defect.

Do not claim that Super Zapper use was incorrect.

Do not imply that enclosed tubes exhibit the same behavior.

Keep documentation concise.

### Investigation report

Include:

1. Accepted Levels 1–48 baseline.
2. Explicit open-tube-only scope.
3. Relevant controller methods examined.
4. Existing rim-Flipper shooting capability.
5. Existing movement-under-Flipper capability.
6. Open-tube endpoint decision behavior.
7. Retreat-selection logic.
8. Super Zapper decision logic.
9. Focused tests or diagnostic scenarios examined.
10. Confirmed findings.
11. Unresolved questions.
12. Whether a correction is justified.
13. The smallest recommended future correction, if any.

Clearly distinguish:

- Confirmed implementation facts.
- Automated observations.
- Neal's manual observations.
- Hypotheses.
- Recommendations.

Do not create extensive reports.

## 15. Completion criteria

This milestone is complete when:

1. Levels 1–48 manual acceptance is documented.
2. The accepted controller remains unchanged.
3. The investigation is explicitly limited to open, non-enclosed tubes.
4. No enclosed-tube problem is assumed.
5. Rim-Flipper shooting capability is understood.
6. Movement-under-Flipper capability is understood.
7. Open-tube endpoint decisions are understood.
8. Retreat-selection logic is identified.
9. Super Zapper selection logic is identified.
10. Available tactical alternatives are evaluated.
11. Confirmed defects are distinguished from reasonable strategic decisions.
12. Any recommended correction is narrowly scoped to supported findings.
13. Durable documentation is updated appropriately.
14. A concise investigation report is saved.
15. Unrelated worktree contents remain preserved.
16. No Git commit or push occurs.

Do not perform gameplay or controller implementation changes.

Do not broaden the investigation into enclosed-tube strategy.

Stop after the bounded investigation and documentation.

Neal will review the findings before authorizing any tactical refinement.

TEMPEST-END-OPEN-TUBE-RIM-COMBAT-INVESTIGATION
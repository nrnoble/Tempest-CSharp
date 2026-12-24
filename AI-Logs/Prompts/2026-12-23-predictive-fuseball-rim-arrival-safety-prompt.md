# Tempest C#: Predictive Fuseball Rim-Arrival Safety Correction

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete user-provided completion token beginning with `TEMPEST-END-` appears on a line by itself.

The token may contain only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not appended agent context.

If exactly one valid complete token cannot be identified, stop before any project or repository action and explain why.

## 1. Objective

Investigate and correct avoidable adaptive Test Player deaths caused by Fuseballs reaching the rim.

The existing headless telemetry has identified three deterministic Fuseball deaths during a complete Level 1–99 campaign.

The requested correction is **time-aware Fuseball rim-arrival safety**.

The Test Player should use available production state to determine:

1. Whether a Fuseball's current movement is committed to reaching the rim.
2. When it could reach the rim if its future destination remains uncertain.
3. Whether the Blaster can safely remain in, enter, or cross the relevant lane.
4. Whether an alternative maneuver is necessary before a collision becomes possible.

Preserve the accepted Test Player's offensive targeting and movement capabilities.

Do not modify production gameplay.

Do not perform Git closeout, commit, or push.

## 2. Accepted baseline

Read:

`AI-Logs/Reports/2026-12-23-headless-full-campaign-death-telemetry-report.md`

Review the relevant current adaptive controller and Fuseball production implementation.

Consult earlier reports only when necessary.

### Manual acceptance

Neal has manually accepted the adaptive Test Player's overall gameplay through Levels 1–99.

Accepted capabilities include:

- Predictive Flipper targeting.
- Global offensive rim-Flipper targeting.
- Tanker targeting.
- Precise Fuseball targeting.
- Predictive Spiker interception.
- Pulsar timing and avoidance.
- Tanker-released Pulsar anticipation.
- Complete-route maneuver planning.
- Safe exit routing.
- Spike clearing during exit.
- Emergency and end-of-wave Super Zapper.

Do not reopen these strategies.

The current controller remains the regression baseline.

## 3. Confirmed death evidence

The headless campaign used:

- Starting level: 1.
- Terminal level: 99.
- Seed: 4225.
- Starting lives: 20.
- Normal damage.
- Invincibility disabled.

The campaign completed successfully.

Results:

- 150,407 simulation updates.
- Approximately 7.611 seconds measured wall-clock execution.
- Final score: 1,300,262.
- Final lives: 82.
- Three confirmed Fuseball deaths.

### Death A: Level 79

- Global tick: 113401.
- Blaster lane: 4.
- Confirmed cause: Fuseball.
- Blaster remained stationary during the final 12 recorded decisions.
- Two Super Zapper charges were available.

### Death B: Level 95

- Global tick: 141971.
- Blaster moved from Lane 3 into Lane 4.
- Confirmed cause: Fuseball occupying Lane 4 at the rim.
- The controller was pursuing a Pulsar.
- Two Super Zapper charges were available.

### Death C: Level 99

- Global tick: 149790.
- Blaster lane: 8.
- Confirmed cause: Fuseball.
- Blaster remained stationary during the final 12 recorded decisions.
- Two Super Zapper charges were available.

All three deaths reproduced deterministically.

### Important

The telemetry confirms the collision causes.

It does not yet establish that a safe alternative existed in each case.

Do not assume all three deaths were avoidable.

## 4. Neal's Fuseball movement observations

Fuseballs:

- Travel upward and downward through the tube.
- Move to different depths.
- May pause or reverse.
- Drift laterally between lanes.
- May reach the rim.
- May reverse before reaching the rim.
- May never reach the rim before being destroyed.

A Fuseball moving upward is not necessarily committed to reaching the rim.

### Critical safety rule

**A Fuseball below the rim does not automatically block Blaster movement.**

The Blaster may cross lanes containing below-rim Fuseballs.

**A Fuseball occupying the rim makes its lane impassable.**

The Blaster must not enter or cross that occupied lane.

The requested refinement concerns predicting when a currently passable lane may become dangerous.

Do not replace the established rules with blanket avoidance of ascending Fuseballs.

## 5. Investigate production Fuseball movement

Inspect the existing Fuseball movement state machine.

Determine whether production state exposes:

1. Current depth.
2. Vertical movement direction.
3. Vertical movement speed.
4. Current destination or stopping depth.
5. Remaining movement duration.
6. Lateral drift state.
7. Current lane and movement toward neighboring lanes.
8. Pending random movement decisions.
9. Exact rim-arrival conditions.
10. Exact collision timing and update ordering.

### Distinguish known and unknown movement

If production state establishes that the Fuseball's current movement will stop before reaching the rim, use that information.

If production state establishes that it will reach the rim, predict the arrival tick.

If reaching the rim depends on a future unresolved random decision, do not invent the result.

Instead, calculate the earliest physically possible arrival consistent with current state and production movement rules.

Do not inspect or manipulate future RNG outcomes.

Do not assume that an upward-moving Fuseball will necessarily reach the rim.

## 6. Earliest possible rim-arrival calculation

For a Fuseball whose eventual destination is uncertain, determine the earliest simulation tick at which it could occupy the rim.

Use actual production movement and update ordering.

Account for:

- Current Fuseball depth.
- Current movement direction.
- Production movement speed.
- Known stopping or reversal conditions.
- Any deterministic delay before movement can resume.
- Current or predictably changing lateral position.
- Actual rim collision eligibility.

### Important distinction

**Earliest possible arrival is a safety bound, not a prediction that arrival will occur.**

Do not treat every Fuseball as permanently committed to reaching the rim.

If production state proves that arrival cannot occur during the relevant maneuver, the controller should preserve normal movement freedom.

If uncertainty remains, use the earliest possible arrival to evaluate whether a planned maneuver has sufficient safety margin.

Do not add arbitrary delays or safety constants without evidence.

## 7. Blaster lane-occupancy timing

The controller must evaluate Fuseball danger at the simulation tick when the Blaster would occupy the relevant lane.

For each candidate maneuver, determine:

1. Current Blaster lane.
2. Intended destination.
3. Complete movement route.
4. Time required to reach each lane.
5. Time spent occupying each lane.
6. Time required to leave a potentially dangerous lane.
7. Earliest possible Fuseball rim arrival.
8. Other threats affecting the route.

### Required behavior

A lane may remain traversable when the Blaster can safely cross and leave before the Fuseball could reach the rim.

Reject a maneuver when the Blaster would occupy the Fuseball's possible arrival lane at a collision-eligible tick, unless production state establishes that arrival cannot occur.

Do not reject a route merely because a Fuseball exists below the rim.

### Already occupying the lane

If the Blaster is stationary in a lane containing an approaching Fuseball:

- Determine whether rim arrival is possible during the planned hold.
- Determine whether the Blaster can leave before the earliest collision.
- Select a safe alternative when necessary.
- Do not wait until the Fuseball is already occupying the rim before reacting.

### Entering the lane

Before moving into a Fuseball lane:

- Evaluate the destination at the actual arrival tick.
- Account for production update ordering.
- Do not enter if the Fuseball could become collision-eligible during that movement update.

## 8. Lateral Fuseball movement

Fuseballs may drift between lanes.

The controller must not assume the Fuseball will remain in its current lane indefinitely.

Use deterministic lateral movement information when available.

If future lateral movement requires an unresolved random decision:

- Do not predict the random outcome.
- Consider only plausible near-term collision lanes supported by production behavior.
- Reevaluate as new state becomes available.

Avoid excessive conservatism that blocks large portions of the rim merely because a Fuseball might eventually move there.

Keep prediction bounded to the relevant maneuver horizon.

## 9. Production collision timing

Verify the exact order of:

1. Controller input generation.
2. Player movement.
3. Fuseball movement.
4. Rim collision evaluation.
5. Player death handling.

Do not assume the Blaster can escape on the same tick that a collision is evaluated.

If production collision occurs before movement can take effect, the controller must plan accordingly.

Use actual production semantics rather than a visual approximation.

Do not modify collision or update ordering.

## 10. Investigate the three deterministic deaths

Use the existing headless telemetry and seed 4225.

Focus on:

- Level 79, tick 113401.
- Level 95, tick 141971.
- Level 99, tick 149790.

For each death, determine:

1. Fuseball movement state before collision.
2. Whether rim arrival was already determined.
3. Earliest possible rim-arrival tick.
4. Relevant lateral movement.
5. Blaster lane and intended maneuver.
6. Existing controller safety prediction.
7. Actual production collision timing.
8. Available safe movement alternatives.
9. Whether the controller could have acted early enough.

### Classification

Classify each case as:

- Confirmed preventable controller decision.
- Confirmed unavoidable collision under available actions.
- Insufficient evidence.

Do not claim preventability without evaluating a production-legal alternative.

## 11. Narrow implementation correction

Implement only the correction justified by the investigation.

Prefer extending existing Fuseball route-safety prediction.

Do not create a separate general defensive controller.

### Required integration

Apply the improved safety evaluation to:

- Ordinary offensive movement.
- Defensive movement.
- Stationary holding decisions.
- Rim-Flipper pursuit.
- Other complete-route maneuvers that may cross Fuseball lanes.

The correction must apply globally across Levels 1–99.

### Preserve tactical freedom

The Test Player should continue crossing lanes containing Fuseballs when timing makes that safe.

Do not introduce blanket Fuseball avoidance.

Do not increase Fuseball targeting priority.

Do not change the accepted precise Fuseball interception strategy.

### Super Zapper

Preserve existing emergency and end-of-wave Super Zapper behavior.

Do not use Super Zapper automatically merely because a Fuseball might reach the rim.

Consider it only under the existing accepted tactical rules.

## 12. Focused automated validation

### Fuseball prediction

Verify:

1. A Fuseball deep inside the tube does not block safe passage.
2. An ascending Fuseball that will reverse before the rim does not unnecessarily block passage.
3. A committed rim arrival is predicted correctly.
4. An uncertain destination produces a valid earliest-arrival bound.
5. Future random outcomes are not inspected.
6. Lateral drift is handled using available production state.
7. Actual rim occupancy remains impassable.
8. Safe retreat restores lane access.

### Blaster movement

Verify:

1. Safe crossing before possible arrival.
2. Rejection of crossing that overlaps possible arrival.
3. Stationary Blaster leaves when necessary and feasible.
4. Movement into a newly occupied rim lane is rejected.
5. Production update ordering is respected.
6. Open-tube endpoints remain correct.
7. Enclosed-tube wrapping remains correct.
8. Other hazards remain part of complete-route safety.

### Regression protection

Run focused tests covering:

- Existing Fuseball targeting.
- Full-route planning.
- Global rim-Flipper offense.
- Tanker targeting.
- Spiker interception.
- Pulsar timing.
- Tanker-released Pulsar safety.
- Safe exit routing.
- Super Zapper.
- Level progression.
- Level 99 terminal behavior.

Avoid unrelated full solution suites.

## 13. Deterministic full-campaign validation

Use the existing headless adaptive campaign runner.

Primary configuration:

- Start Level 1.
- End Level 99.
- Seed 4225.
- Twenty starting lives.
- Normal damage.
- No invincibility.

Preserve the existing 12,000-update-per-level bound.

Use an explicit process-duration timeout.

### Compare baseline and candidate

The baseline recorded:

- Three Fuseball deaths.
- Level 79, tick 113401.
- Level 95, tick 141971.
- Level 99, tick 149790.

Run the corrected controller and compare:

- Total deaths.
- Death causes.
- Death levels and ticks.
- Fuseball avoidance decisions.
- Final level.
- Final score.
- Final lives.
- Total simulation updates.
- Actual wall-clock execution time.

### Important

The corrected controller may change subsequent deterministic gameplay.

Therefore, the original death ticks may no longer correspond to the same game states.

Do not require exact tick-for-tick matching after a strategy correction.

Do not claim success solely because the original three death ticks disappear.

Evaluate the complete campaign outcome and relevant safety invariants.

### Additional validation

If useful, run one additional deterministic seed.

Do not launch a broad statistical study.

Do not repeatedly run campaigns merely to optimize death counts.

## 14. Repository and scope protection

Inspect starting Git status.

Preserve unrelated tracked and untracked work.

Do not reset, clean, stash, delete, or overwrite unrelated files.

Do not stage, commit, or push.

Do not create another worktree.

Do not modify:

- Production Fuseball movement.
- Production collision.
- Production RNG.
- Enemy firing.
- Other enemy targeting strategies.
- Safe exit mechanics.
- Super Zapper mechanics.
- Level progression.
- Recorded-input formats.
- MAME MCP.
- ROM/reference assets.

Do not reopen historical enemy-firing pilot work.

Do not treat unrelated files merely open in VS Code as task input.

No image or frame analysis is authorized.

Follow existing Windows-security and stall self-stop instructions.

All potentially long operations must have explicit time, tick, iteration, or process bounds.

Stop stalled operations rather than waiting indefinitely.

Do not report canceled, blocked, or timed-out commands as passed.

## 15. Build and verification

Run a fresh Release build.

Run:

`git diff --check`

Verify that changes are limited to:

- Fuseball rim-arrival prediction.
- Time-aware lane-occupancy safety.
- Necessary read-only state exposure.
- Focused tests.
- Relevant development documentation.

Do not change production gameplay to make the Test Player survive longer.

## 16. Documentation and reporting

Save this prompt under:

`AI-Logs/Prompts`

Create one concise paired implementation/investigation report under:

`AI-Logs/Reports`

Use matching descriptive date-prefixed filenames.

Do not rewrite historical reports.

Document:

1. Files changed.
2. Verified Fuseball movement behavior.
3. Known versus uncertain future movement.
4. Earliest possible rim-arrival calculation.
5. Production collision/update ordering.
6. Findings for the three baseline deaths.
7. Confirmed root cause, if established.
8. Implemented safety correction.
9. Preservation of below-rim lane passage.
10. Focused test results.
11. Full-campaign comparison.
12. Death count and causes.
13. Actual execution time.
14. Release build result.
15. Remaining limitations.

Clearly distinguish production facts, recorded observations, hypotheses, and conclusions.

Mark:

**MANUAL ACCEPTANCE: PENDING for Fuseball rim-arrival safety.**

The existing Levels 1–99 controller remains the accepted baseline outside this focused correction.

## 17. Completion criteria

The candidate is ready for manual acceptance when:

1. Production Fuseball movement and collision timing are understood.
2. Known rim arrivals are predicted correctly.
3. Unknown destinations are handled using a justified earliest-arrival bound.
4. Below-rim Fuseballs remain passable when timing permits.
5. Unsafe future lane occupancy is rejected.
6. Stationary Blaster safety is evaluated.
7. Movement into a newly dangerous lane is prevented.
8. Lateral movement uncertainty is handled without future-RNG inspection.
9. Existing targeting strategies remain unchanged.
10. Emergency and offensive Super Zapper remain intact.
11. The three baseline deaths are investigated.
12. Focused automated tests pass.
13. A bounded full-campaign comparison is completed.
14. Death results are reported honestly.
15. Release build succeeds.
16. Unrelated worktree contents remain preserved.
17. The report is complete.

Do not perform Git closeout.

Do not introduce unrelated strategy improvements.

Stop after the focused correction, bounded validation, and reporting.

Neal will determine whether the Fuseball rim-arrival safety correction is acceptable through manual gameplay testing.

TEMPEST-END-PREDICTIVE-FUSEBALL-RIM-ARRIVAL-SAFETY
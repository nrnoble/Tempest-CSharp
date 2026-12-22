# Tempest C#: Adaptive Test Player Tactical Planning and Visible Levels 1–5

**Task:** Improve the existing adaptive Test Player's offensive maneuver planning, movement execution, projectile-aware firing, and emergency defense. Extend visible adaptive gameplay through Level 5 and add configurable deterministic seeds.

**Scope:** Test Player behavior and its opt-in visible integration.

Do not change ordinary production gameplay mechanics.

Do not perform Git closeout, commit, or push.

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete token beginning with `TEMPEST-` appears on a line by itself.

The token must begin with `TEMPEST-END-` and contain only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not appended agent context.

If the check fails, stop before any project action and explain why.

## 1. Required implementation reference

Read:

`AI-Logs/Reports/2026-12-21-visible-test-player-offensive-levels-1-3-report.md`

This is the completed implementation baseline.

The existing candidate provides:

- Live adaptive Blaster control.
- Visible gameplay.
- Predictive Flipper targeting.
- Tanker, Fuseball, and Spiker targeting.
- Enemy-projectile defense.
- Projectile obstruction handling.
- Read-only gameplay snapshots.
- Twenty starting lives.
- Normal damage.
- Natural Level 1–3 progression.
- Controlled terminal-level stopping.

The previous automated run completed Levels 1–3 using seed 4225.

Neal has now manually observed the implementation.

### Accepted behavior

**Flipper future-position prediction works extremely well.**

Neal reports that the Test Player calculates the Flipper's interception lane accurately.

Preserve the existing Flipper trajectory prediction and production movement-state reuse.

Do not replace it with a less accurate approximation.

### Problems identified during manual testing

1. Blaster movement between lanes is much too slow.
2. The controller repeatedly retargets before reaching useful firing positions.
3. Too many Flippers reach the rim.
4. Rim-Flipper defense can monopolize the controller's attention.
5. The Blaster died on Level 1 despite apparently having a possible firing defense.
6. Offensive shot planning does not adequately anticipate obstructing enemy projectiles.
7. The visible controller always uses the same deterministic starting seed.
8. Visible play currently stops after Level 3.

Correct these problems without broadening into higher-level strategy development.

## 2. Primary objective: complete offensive maneuvers

The Test Player should plan an entire offensive maneuver before committing to movement.

Do not choose a target solely because its next adjacent lane is safe.

For each candidate maneuver, evaluate:

1. Target identity and urgency.
2. Predicted target position.
3. Required firing lane.
4. Complete route to that lane.
5. Expected movement duration.
6. Threats along the route.
7. Expected target position when firing becomes possible.
8. Player-shot travel time.
9. Required shot sequence.
10. Enemy projectiles obstructing the attack.
11. Blaster safety during firing.
12. Safe continuation or escape after the attack.

Select a useful maneuver based on the complete anticipated action, not a sequence of unrelated one-lane decisions.

### Route safety

Evaluate the planned route over time.

A route is viable when the Blaster can traverse it without a predicted unavoidable collision under the current known state.

Account for:

- Rim Flippers.
- Enemy projectiles.
- Existing lane hazards.
- Blaster movement timing.
- Enemy movement.
- Threat arrival times.

The controller may use internal game state for prediction.

It must not modify that state.

Do not assume that a lane is unsafe merely because an enemy currently occupies it if the timing of movement makes traversal safe.

Conversely, do not assume that a currently empty lane will remain safe when the Blaster reaches it.

## 3. Decisive movement execution

Neal observed that the Blaster sometimes requires several simulation ticks to cross one lane.

This is unacceptable for the Test Player.

### Required behavior

Once a maneuver is selected:

**Move one legal lane per simulation tick whenever movement is required and the normal game action mechanism permits it.**

Example:

- Target firing lane is seven lane transitions away.
- The selected route is legal and safe.
- The Test Player should reach that lane in no more than seven movement ticks.

Do not introduce artificial movement delays.

Do not repeatedly reset movement input.

Do not repeatedly abandon a valid route merely because another target receives a slightly different priority score.

### Important restriction

Do not increase ordinary human Blaster movement speed.

Do not bypass production movement rules.

Use the existing player-action mechanism.

First identify why the visible Test Player currently moves slowly.

Possible causes include:

- Input scheduling.
- Movement throttling.
- Repeated route replacement.
- Controller integration.
- Movement-command cadence.

These are hypotheses, not established causes.

Correct the demonstrated Test Player limitation.

If one-lane-per-tick movement cannot be expressed through the existing legal player-action interface, report the precise constraint rather than changing production gameplay mechanics.

## 4. Maneuver persistence and replanning

Maintain a selected maneuver while it remains valid.

A maneuver should contain enough information to continue execution, including:

- Target identity.
- Destination firing lane.
- Planned route.
- Expected interception.
- Required firing actions.
- Current execution stage.

Do not introduce an unnecessarily elaborate planning framework.

### Replan when necessary

Replanning is appropriate when:

- The target is destroyed.
- The target becomes unreachable.
- The predicted interception becomes invalid.
- A new immediate threat makes the route unsafe.
- The Blaster dies or reconstructs.
- A materially better urgent opportunity appears.
- The selected firing lane becomes obstructed in a way the plan cannot resolve.

Do not replan solely because an insignificant priority difference appears on the next tick.

Preserve deterministic behavior.

## 5. Predictive Flipper interception

The existing Flipper prediction is accepted.

Preserve its use of the production Flipper movement state machine.

### Required planning

Before beginning a maneuver:

1. Calculate time to reach the firing lane.
2. Calculate player-shot travel time.
3. Predict the Flipper's lane and depth at interception.
4. Select the firing lane.
5. Plan the required shots.
6. Evaluate route and firing safety.
7. Execute the maneuver.

The Test Player should already know the expected Flipper lane before committing to the attack.

### During execution

Monitor whether the maneuver remains valid.

Do not repeatedly replace a correct prediction merely because the Flipper continues moving according to its known program.

Recalculate when a material change affects interception timing or feasibility.

Immediately before firing, verify that the planned interception remains valid.

This is a validation of the existing plan, not an instruction to abandon it and start target selection again.

## 6. Projectile-aware offensive shot planning

### Tanker clarification

Neal confirms:

**A Tanker requires one successful Blaster hit to be destroyed.**

His earlier three-shot example described practical firing through enemy projectiles, not Tanker health.

Do not change Tanker health.

### Enemy-projectile obstruction

The Test Player can read enemy projectiles already present in the tube.

It can also determine whether an enemy is currently eligible to fire.

However, it cannot necessarily predict the exact future firing decision.

Do not inspect or manipulate future random-number outcomes to obtain that knowledge.

### Practical firing examples

When attacking a vulnerable Tanker or Flipper:

Enemy shots ahead of target | Practical planned Blaster shots

0 | 2

1 | 2

2 | 3

These examples account for:

- Clearing existing obstructing projectiles.
- Destroying the enemy.
- Allowing for one possible additional enemy shot.

They are practical planning guidance, not universal hardcoded shot counts.

### Required implementation

Determine the expected shot requirement using:

1. Actual target health.
2. Enemy projectiles that can intercept player shots.
3. Existing player shots already in flight.
4. Target movement.
5. Target firing eligibility.
6. Time remaining before interception becomes impossible.
7. Available player-shot capacity and reload timing.

Avoid excessive duplicate firing.

Do not count every distant projectile as an obstruction.

Only projectiles expected to interfere with the planned attack should influence its shot budget.

### Flipper-specific requirement

When planning Flipper interception, estimate which enemy projectiles will be ahead of the Flipper at the predicted interception time.

Use their trajectories, not merely their current lane positions.

The Test Player should account for those projectiles when planning its firing sequence.

Preserve the correct predicted Flipper lane.

## 7. Tankers and Spikes

Preserve the existing Tanker/Spike vulnerability logic.

A Tanker traveling within a protecting Spike may not be vulnerable.

The Test Player should:

- Recognize Spike protection.
- Predict when the Tanker becomes vulnerable.
- Consider shortening the Spike when tactically useful.
- Avoid wasting shots on protected Tankers.
- Prefer a better available target when appropriate.

Do not make Spike clearing mandatory.

Do not change Spike collision or Tanker cargo behavior.

## 8. Rim-Flipper defense

Neal observed a preventable Level 1 death.

The Blaster appeared capable of firing but did not destroy the approaching rim Flipper.

The controller must evaluate all available defensive actions.

### Shooting

A rim Flipper can be destroyed while flipping toward the Blaster when a valid shot is available.

Do not require the Flipper to finish its movement before considering a shot.

Use existing rim collision and firing rules.

### Movement

The Blaster may:

- Move away from a threatening Flipper.
- Move beneath a flipping Flipper when timing permits.
- Move to another safe lane.
- Continue firing while moving.

Evaluate the safety of the complete escape route.

Do not assume movement and firing are mutually exclusive.

### Shot availability

Account for:

- Existing shots in flight.
- Available shot slots.
- Firing cooldown.
- Expected shot interception timing.

Do not attempt an impossible shot.

However, if a valid defensive shot can destroy the Flipper before collision, use it.

### Offensive recovery

Once immediate rim threats are controlled, return to offensive targeting.

Do not remain indefinitely in rim-defense mode while additional enemies climb the tube.

Avoid prolonged avoidance loops.

## 9. Emergency-only Super Zapper

Neal's current decision:

**Use Super Zapper only when no viable combination of shooting and movement can prevent death.**

Do not use it proactively for crowd clearing.

Do not use it merely because several enemies are present.

Before activating Super Zapper, evaluate:

1. Can a valid shot destroy the immediate threat?
2. Can the Blaster move to safety?
3. Can simultaneous movement and firing prevent collision?
4. Is there another viable escape route?

If no viable ordinary defense exists and Super Zapper is available, activate it through the normal player-action mechanism.

Do not require mathematically perfect proof of unavoidable death.

Use a bounded, conservative threat evaluation.

Do not delay until after the collision has already become unavoidable.

Preserve normal Super Zapper charges, recharge, and gameplay rules.

## 10. Preserve existing targeting priorities

Continue supporting:

- Tankers.
- Flippers.
- Fuseballs.
- Spikers.

Spikers retain the lowest baseline offensive priority.

Use urgency and interception feasibility rather than rigid species ordering.

Preserve existing Fuseball prediction limitations.

Do not introduce Pulsar-specific strategy.

Pulsar targeting and avoidance remain deferred.

## 11. Configurable deterministic seed

Add a development-only command-line option:

`--test-player-seed`

Example:

`--test-player-seed 12345`

### Requirements

1. Inspect the existing game RNG seed type.
2. Use the existing deterministic initialization mechanism.
3. Accept integer values within the actual supported range.
4. Document the precise format and minimum/maximum values.
5. Reject invalid, negative, non-integer, missing, duplicate, or out-of-range values as appropriate for the existing RNG contract.
6. Preserve the existing default seed behavior when omitted.
7. Display or report the effective seed used.
8. Ensure identical seeds and initial conditions reproduce the same gameplay sequence.

Do not invent a new RNG system.

Do not modify gameplay randomness to improve the Test Player.

### Compatibility

The option applies to the opt-in visible Test Player mode.

Preserve existing normal gameplay and headless-player seed behavior.

Do not change recorded-input formats.

## 12. Expand visible gameplay through Level 5

Extend:

`--visible-test-player`

The controller must:

1. Start at Level 1.
2. Start with 20 lives.
3. Use normal damage.
4. Keep invincibility disabled.
5. Progress naturally through Levels 2, 3, 4, and 5.
6. Stop after completing Level 5.
7. Never initialize Level 6.

Preserve the existing visible terminal-boundary mechanism.

Do not change ordinary human campaign progression.

### Failure behavior

If the Test Player loses all lives:

- Preserve normal Game Over.
- Do not silently restart.
- Do not grant additional lives.
- Report the outcome accurately.

### Execution bounds

Extend the existing bounded-run limits appropriately for five levels.

Every automated run must have explicit maximum:

- Simulation ticks.
- Per-level ticks.
- Total process duration.

Do not permit endless rim-Flipper pursuit.

If the run times out, report TIMEOUT rather than success.

## 13. Read-only gameplay-state access

The Test Player may read internal game state for planning.

It must not directly modify:

- Enemy positions.
- Enemy health.
- Enemy movement.
- Projectiles.
- Spike lengths.
- Random-number state.
- Gameplay timers.
- Collision state.
- Level progression.
- Blaster position.

The controller must act through normal player input.

Preserve the immutable snapshot architecture.

Do not create a second gameplay simulation that changes production state.

## 14. Focused automated validation

### Movement and maneuver planning

Verify:

1. Complete-route safety evaluation.
2. One legal lane transition per tick.
3. Five-lane route completes in five movement ticks when unobstructed.
4. Seven-lane route completes in seven movement ticks when unobstructed.
5. Target persistence.
6. No unnecessary route resetting.
7. Replanning on material threats.
8. Open-tube boundaries.
9. Closed-tube wrapping.
10. No production movement-speed changes.

### Offensive targeting

Verify:

1. Existing Flipper prediction remains correct.
2. Predicted interception accounts for movement time.
3. Shot planning accounts for enemy projectiles.
4. Existing player shots reduce duplicate firing.
5. Tankers retain one-hit health.
6. Tanker Spike protection remains correct.
7. Flipper obstruction prediction uses future projectile positions.
8. Spikers retain lowest baseline priority.
9. Offensive targeting resumes after immediate rim defense.

### Defensive behavior

Verify:

1. Rim Flipper can be shot during an approaching flip.
2. Simultaneous movement and firing.
3. Safe escape-route evaluation.
4. Immediate projectile defense.
5. Emergency-only Super Zapper.
6. No unnecessary Super Zapper use when shooting or movement can prevent death.

### Seed and visible integration

Verify:

1. Default seed remains deterministic.
2. Explicit seed is honored.
3. Same seed produces repeatable outcomes.
4. Different seeds can produce different scenarios.
5. Invalid seeds are rejected.
6. Twenty starting lives.
7. Invincibility disabled.
8. Natural Level 1–5 progression.
9. Level 6 never starts.
10. Ordinary human gameplay remains unchanged.

### Regression protection

Run relevant tests covering:

- Existing Test Player strategies.
- Level 7 accepted behavior.
- Flipper prediction.
- Tanker/Spike interactions.
- Rim-Flipper combat.
- Enemy-projectile defense.
- Super Zapper.
- Visible playback.
- Recorded-input compatibility.
- Level progression.
- Player movement and firing.

Do not run unrelated full solution suites merely for reassurance.

## 15. Bounded automated gameplay

Run a small deterministic sample of Level 1–5 visible-controller logic without launching the interactive window.

Include:

- Existing default seed.
- At least two additional valid seeds.

Report:

- Seed.
- Highest level reached.
- Completion/Game Over/timeout.
- Lives remaining.
- Score.
- Total ticks.
- Any repeated target switching.
- Any prolonged rim-defense loops.
- Any unexpected Super Zapper use.

Do not require zero deaths.

Do not require every seed to complete all five levels.

However, identify concrete strategy failures rather than reporting unsuccessful runs as passed.

Do not launch the interactive game.

Neal will perform visible manual acceptance.

## 16. Build and repository protection

Run a fresh Release build.

Run:

`git diff --check`

Use explicit timeouts for all potentially long commands.

Follow existing Windows-security and stall self-stop instructions.

Never report blocked, canceled, timed-out, or stalled commands as passed.

Inspect starting Git status.

Preserve unrelated tracked and untracked changes.

Do not reset, clean, stash, delete, or overwrite unrelated files.

Do not stage, commit, or push.

Do not create another worktree.

Do not treat unrelated files merely open in VS Code as task input.

Do not reopen completed enemy-firing pilot work.

Do not modify MAME MCP.

Do not modify ROM/reference assets.

No image/frame analysis is authorized.

## 17. Documentation and reporting

Save this substantive prompt under:

`AI-Logs/Prompts`

Create one corresponding concise implementation report under:

`AI-Logs/Reports`

Use descriptive date-prefixed paired filenames.

Do not modify historical reports.

The report should include:

### A. Implementation

- Files changed.
- Root cause of slow movement.
- Full-route maneuver planning.
- Movement execution.
- Target persistence and replanning.
- Projectile-aware shot planning.
- Rim-Flipper defense.
- Emergency Super Zapper behavior.
- Seed option and accepted range.
- Level 1–5 visible integration.

### B. Validation

- Exact focused test results.
- Release build result.
- Bounded gameplay results for each seed.
- Remaining strategy limitations.
- Any blocked validation.

### C. Manual acceptance

Mark:

**MANUAL ACCEPTANCE: PENDING**

Provide a working command using the repository's actual project path and command-line conventions.

Include examples for:

- Default seed.
- Explicit seed 4225.
- Explicit seed 12345.
- Another valid seed.

Neal will watch the Test Player:

1. Move rapidly and decisively.
2. Execute complete offensive maneuvers.
3. Preserve accurate Flipper interception.
4. Clear obstructing enemy shots.
5. Defend against rim Flippers.
6. Use Super Zapper only when necessary.
7. Progress through Levels 1–5.
8. Stop after Level 5.
9. Preserve normal gameplay.

Do not claim manual acceptance before Neal confirms it.

## 18. Completion criteria

The candidate is ready for manual acceptance when:

1. Slow movement is corrected.
2. Complete offensive maneuvers are planned.
3. Legal movement executes at one lane per tick.
4. Valid plans persist without unnecessary retargeting.
5. Flipper interception remains accurate.
6. Projectile-aware shot planning is implemented.
7. Tanker health and Spike protection remain correct.
8. Rim-Flipper defense uses shooting and movement effectively.
9. Super Zapper is reserved for unavoidable threats.
10. Configurable deterministic seeds work.
11. Visible adaptive play supports Levels 1–5.
12. Twenty lives and normal damage are preserved.
13. Level 6 does not start.
14. Existing gameplay and Test Player regression tests pass.
15. Bounded gameplay results are reported honestly.
16. Release build succeeds.
17. Unrelated worktree contents remain preserved.
18. The implementation report is complete.

Do not perform Git closeout.

Do not begin unrelated investigations or correction cycles automatically.

Stop after implementation, focused validation, and reporting.

Neal will evaluate the live visible Test Player before authorizing further work.

TEMPEST-END-TEST-PLAYER-TACTICAL-PLANNING-LEVELS-1-5
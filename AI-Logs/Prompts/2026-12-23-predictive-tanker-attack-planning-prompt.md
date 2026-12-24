# Tempest C#: Adaptive Test Player Predictive Tanker Attack Planning

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete user-provided completion token beginning with `TEMPEST-END-` appears on a line by itself.

The token may contain only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not appended agent context.

If exactly one valid complete token cannot be identified, stop before any project or repository action and explain why.

## 1. Objective

Improve the adaptive Test Player's ability to destroy Tankers efficiently, particularly when they are deep inside the tube.

The previous investigation confirmed that Tanker projectiles can intercept Blaster shots, causing repeated unsuccessful attacks.

The controller currently considers existing projectile obstructions and current Tanker firing eligibility, but does not adequately evaluate possible Tanker fire throughout the complete attack interval.

**The objective is to calculate a more effective Tanker firing plan before committing to the attack.**

Apply the correction globally across Levels 1–99.

Do not change Tanker targeting priority.

Do not change production enemy firing.

Do not modify production gameplay.

Do not perform Git closeout, commit, or push.

## 2. Accepted baseline

Read:

`AI-Logs/Reports/2026-12-23-level-92-death-and-tanker-attack-investigation-report.md`

Consult the current controller implementation and relevant focused tests.

### Manual acceptance

Neal has manually accepted the adaptive Test Player's overall gameplay through Level 99.

The recent rim-Flipper final-step safety correction has also passed manual acceptance.

Neal repeated the Level 65 start using seed 4225 and confirmed that the previously observed Level 92 death no longer occurs.

**The rim-Flipper safety correction is accepted and frozen.**

Preserve:

- Global offensive rim-Flipper targeting.
- Rim-Flipper final-step safety.
- Predictive Fuseball rim-arrival safety.
- Precise Fuseball targeting.
- Predictive Spiker interception.
- Pulsar timing and avoidance.
- Tanker-released Pulsar anticipation.
- Complete-route maneuver planning.
- Safe exit routing.
- Emergency and end-of-wave Super Zapper.

Do not reopen these accepted systems.

## 3. Confirmed Tanker attack problem

Neal has repeatedly observed the Test Player targeting the same Tanker three or four times before destroying it.

The problem is especially noticeable when Tankers are deep inside the tube.

The previous investigation confirmed actual projectile interceptions.

### Representative evidence

**Tanker 10005**

- Required five targeting attempts.
- Tanker projectiles intercepted Blaster shots.
- The Tanker was eventually destroyed after climbing substantially farther up the tube.

**Tanker 10008**

- Fired a projectile during an attack.
- That projectile intercepted a Blaster shot.
- Fired another projectile while the attack was still resolving.
- Another interception occurred.

**Tanker 10012**

- Required four attacks.
- Three attempts encountered projectile interceptions.
- The final attempt succeeded when no projectile obstructed the interception.

These are confirmed deterministic observations, not hypothetical failures.

### Important production fact

A Tanker requires **one successful Blaster hit** to be destroyed.

Do not change Tanker health.

The additional shots are needed to overcome projectile obstructions and possible new enemy fire.

## 4. Confirmed firing behavior

The previous investigation established:

- Enemy firing uses the accepted 20-Hz firing-opportunity cadence.
- Entity updates use the separate 60-Hz simulation loop.
- Tanker firing depends on movement state, height, holdoff, random pressure, and projectile capacity.
- Tanker holdoff decreases on firing opportunities, not every entity update.
- A Tanker projectile remains active independently after creation.
- Enemy projectiles can intercept and consume Blaster shots.
- Tanker destruction does not remove projectiles already fired.

At Level 65, the investigation reported:

- Tanker firing holdoff value: 10.
- Maximum active enemy shots: 4.

Use the actual production configuration for each level.

Do not hardcode Level 65 values globally.

Do not change the accepted 20-Hz firing cadence.

Do not reopen historical enemy-firing pilot work.

## 5. Investigate the complete Tanker attack interval

Before changing the controller, inspect its existing Tanker shot-planning and execution logic.

Determine how it currently handles:

1. Tanker depth and movement.
2. Time required to reach the firing lane.
3. Player-shot availability.
4. Player-shot reload timing.
5. Player-shot travel time.
6. Existing enemy projectiles.
7. Tanker firing eligibility.
8. Tanker firing holdoff.
9. Future firing opportunities.
10. Enemy-projectile capacity.
11. Existing Blaster shots in flight.
12. Target commitment and release.

Identify the smallest justified correction.

Do not redesign the general offensive planner.

## 6. Predict future firing opportunities

The controller must evaluate Tanker firing eligibility over the relevant future attack interval.

### Required calculation

Determine:

1. Current Tanker firing state.
2. Current firing holdoff.
3. Scheduled firing opportunities during the attack.
4. Earliest possible future firing opportunity.
5. Whether the Tanker will remain in a firing-eligible movement and height state.
6. Whether enemy-projectile capacity permits another shot.
7. Whether a possible new projectile could intercept a planned Blaster shot.

Use actual production timing and state.

### Critical distinction

**A Tanker being unable to fire at the targeting decision does not necessarily mean it cannot fire before the Blaster's shots arrive.**

However, current ineligibility may conclusively prevent another shot during a sufficiently short attack.

Use the complete relevant interval.

Do not inspect future RNG outcomes.

Do not assume that a random firing opportunity necessarily produces a shot.

The objective is a justified safety allowance, not certainty about future randomness.

## 7. Existing projectile obstructions

Before planning additional shots, identify existing enemy projectiles that could intercept the attack.

Use actual projectile positions, lanes, speeds, and collision behavior.

Account for:

- Projectile travel direction.
- Expected player-shot trajectory.
- Expected interception timing.
- Tanker movement.
- Existing player shots in flight.
- Other relevant projectile obstructions.

### Required behavior

Count only projectiles that could actually interfere with the planned attack.

Do not count every enemy projectile in the tube.

Do not count the same obstruction more than once.

Do not assume that a projectile disappears merely because its firing Tanker is destroyed.

Preserve existing projectile-defense behavior.

## 8. Calculate the complete firing plan

Before committing to a Tanker attack, calculate a practical firing sequence that accounts for:

1. One successful Tanker hit.
2. Existing relevant projectile obstructions.
3. Possible additional Tanker fire during the attack interval.
4. Existing useful Blaster shots already in flight.
5. Shot capacity and reload timing.
6. Tanker movement and predicted interception.
7. Available time before the Tanker reaches the rim or becomes unavailable.

### Future-fire allowance

When production state permits another Tanker projectile to be fired during the relevant attack interval, include a justified allowance for that possibility.

Do not omit the allowance merely because the Tanker is currently ineligible.

If production state conclusively establishes that another Tanker shot cannot occur before the attack resolves, do not add an unnecessary speculative shot.

Avoid arbitrary universal shot-count increases.

### Multiple future firing opportunities

A deep Tanker attack may span more than one future firing opportunity.

Evaluate the actual opportunity window rather than assuming exactly one possible firing event in every situation.

However, do not assume every opportunity produces a projectile.

Use a bounded, practical shot-planning policy consistent with existing Test Player behavior.

If the number of possible future projectiles makes the attack impractical, the controller may select another useful target or firing opportunity.

Do not create an unbounded firing sequence.

## 9. Shot planning versus shot execution

The controller must distinguish:

- Shots calculated as necessary.
- Shots already in flight.
- Shots actually issued.
- Shots intercepted.
- Shots still required to complete the planned attack.

### Required behavior

Once a Tanker attack is selected:

1. Calculate the firing sequence.
2. Move to the required firing lane.
3. Execute the planned shots while the attack remains safe and feasible.
4. Preserve the committed plan against insignificant target-priority changes.
5. Respect normal reload and shot-capacity constraints.
6. Release the active attack commitment after the planned sequence has been issued.
7. Resume normal target selection.

Do not remain focused on the Tanker merely to wait for projectile impact.

Do not automatically initiate repeated pursuit when the first attack's outcome is unresolved.

If the Tanker survives, it may become a normal target again.

### Important

Do not abandon a valid firing sequence prematurely.

Do not continue firing indefinitely.

Do not fire extra shots without a calculated purpose.

## 10. Preserve Tanker targeting priority

**Do not increase Tanker targeting priority.**

The controller already targets Tankers effectively.

This milestone concerns attack effectiveness, not target ranking.

Preserve the existing balance among:

- Tankers.
- Flippers.
- Fuseballs.
- Pulsars.
- Spikers.
- Rim threats.

Do not introduce a new Tanker-specific pursuit mode.

Do not alter Tanker cargo release, enemy identities, or enemy lifecycle.

## 11. Preserve safety and defensive behavior

An offensive Tanker attack must remain subordinate to immediate survival.

Interrupt or replan when:

- A rim threat requires immediate defense.
- A Fuseball lane becomes dangerous.
- A Pulsar destructive interval makes the maneuver unsafe.
- An enemy projectile threatens the Blaster.
- The planned firing lane becomes inaccessible.
- The Tanker is destroyed or no longer interceptable.

Preserve the existing complete-route planning and defensive safeguards.

Do not make the controller less safe merely to finish a Tanker attack.

## 12. Focused automated validation

### Future firing eligibility

Verify:

1. Tanker currently eligible to fire.
2. Tanker currently ineligible with short holdoff.
3. Tanker currently ineligible with long holdoff.
4. Holdoff expires during player-shot travel.
5. Holdoff cannot expire before interception.
6. Tanker leaves the firing-eligible region.
7. Enemy-projectile capacity prevents firing.
8. Capacity becomes available during the attack.
9. Future random firing outcomes remain unknown.
10. No future RNG inspection occurs.

### Shot-budget calculation

Verify:

1. No existing projectile obstruction.
2. One existing obstruction.
3. Multiple existing obstructions.
4. Existing player shots already in flight.
5. One possible future Tanker projectile.
6. Multiple possible firing opportunities.
7. Conclusive inability to fire another projectile.
8. No double-counting of obstructions.
9. Shot-capacity and reload constraints.
10. No arbitrary excessive firing.

### Attack execution

Verify:

1. Planned shots are actually issued.
2. Committed shot counts do not shrink prematurely.
3. Valid attacks persist.
4. Urgent threats can interrupt attacks.
5. Tanker destruction ends the attack.
6. Completed firing sequences release target commitment.
7. Existing in-flight shots prevent unnecessary duplicate attacks.
8. Surviving Tankers can be reconsidered normally.
9. Tanker targeting priority remains unchanged.
10. Tankers retain one-hit health.

### Regression protection

Run focused tests covering:

- Existing Levels 1–99 adaptive controller.
- Global rim-Flipper offense.
- Rim-Flipper final-step safety.
- Fuseball rim-arrival safety.
- Spiker interception.
- Pulsar timing and avoidance.
- Tanker cargo release.
- Safe exit routing.
- Super Zapper.
- Level 99 terminal behavior.

Avoid unrelated full solution suites.

## 13. Bounded deterministic gameplay

Use existing headless adaptive gameplay and telemetry.

### Primary campaign

Run:

- Starting level: 65.
- Terminal level: 99.
- Seed: 4225.
- Starting lives: 20.
- Normal damage.
- Invincibility disabled.

Preserve the existing 12,000-update-per-level bound.

Use an explicit process-duration timeout.

### Accepted baseline

The most recent rim-Flipper safety candidate completed this campaign with:

- Zero deaths.
- Final score: 545165.
- Final lives: 47.
- Total updates: 62604.

The Tanker correction may change subsequent deterministic gameplay.

Do not require exact score or tick matching.

### Tanker effectiveness

Use representative deterministic Tanker encounters, including the previously investigated Level 65 examples when reproducible.

Record:

- Tanker identity.
- Initial depth.
- Firing holdoff.
- Existing projectile obstructions.
- Possible future firing opportunities.
- Planned shot count.
- Actual shots issued.
- Confirmed projectile interceptions.
- Number of targeting attempts.
- Tanker destruction outcome.

Where practical, compare baseline and candidate behavior under identical initial conditions.

### Outcome reporting

Record:

- Highest level reached.
- Completion, Game Over, or timeout.
- Death count and causes.
- Final score and lives.
- Simulation updates.
- Actual wall-clock duration.
- Representative Tanker attack effectiveness.

Do not require zero deaths in every scenario.

Do not claim improved attack effectiveness solely because the final score changes.

Do not repeatedly run campaigns merely to optimize statistics.

Do not launch the interactive game.

Neal will perform manual acceptance.

## 14. Repository and scope protection

Inspect starting Git status.

Preserve unrelated tracked and untracked work.

Do not reset, clean, stash, delete, or overwrite unrelated files.

Do not stage, commit, or push.

Do not create another worktree.

Do not modify:

- Production Tanker firing.
- Production firing cadence.
- Tanker health.
- Enemy-projectile collision.
- Enemy supply.
- Tanker cargo lifecycle.
- Other enemy targeting strategies.
- Fuseball movement or safety.
- Pulsar behavior.
- Spiker behavior.
- Rim-Flipper behavior.
- Safe exit mechanics.
- Super Zapper mechanics.
- RNG.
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

- Predictive Tanker firing-opportunity evaluation.
- Tanker projectile-aware shot planning.
- Necessary attack execution adjustments.
- Narrowly justified read-only state exposure.
- Focused tests.
- Relevant development documentation.

Do not change production gameplay to make Tanker attacks more successful.

## 16. Documentation and reporting

Save this prompt under:

`AI-Logs/Prompts`

Create one concise paired implementation report under:

`AI-Logs/Reports`

Use matching descriptive date-prefixed filenames.

Do not rewrite historical reports.

Document:

1. Files changed.
2. Confirmed Tanker attack-planning limitation.
3. Production firing-opportunity timing used.
4. Existing projectile obstruction handling.
5. Future-fire allowance.
6. Complete firing-plan calculation.
7. Shot execution and commitment release.
8. Confirmation that Tanker priority remains unchanged.
9. Representative before-and-after Tanker attacks.
10. Focused test results.
11. Bounded campaign results.
12. Death count and causes.
13. Release build result.
14. Remaining limitations.

Clearly distinguish production facts, deterministic observations, hypotheses, and recommendations.

Mark:

**MANUAL ACCEPTANCE: PENDING for predictive Tanker attack planning.**

The accepted Levels 1–99 controller remains the regression baseline outside this focused correction.

## 17. Manual launch commands

Provide verified PowerShell commands using the actual project path.

Include:

### Level 65, seed 4225

`dotnet run --project src\Tempest.Game -- --visible-test-player --level 65 --test-player-seed 4225`

### Level 65, half speed

`dotnet run --project src\Tempest.Game -- --visible-test-player --level 65 --speed 0.5 --test-player-seed 4225`

### Lower-level Tanker observation

Select an appropriate production level containing Tankers and provide its verified launch command.

Do not launch the interactive game.

Neal will evaluate the correction visually.

## 18. Completion criteria

The candidate is ready for manual acceptance when:

1. Tanker firing eligibility is evaluated over the complete relevant attack interval.
2. Existing projectile obstructions are accounted for.
3. Possible future Tanker fire receives a justified allowance.
4. Conclusively impossible future fire does not cause unnecessary extra shots.
5. Existing player shots are correctly accounted for.
6. Planned firing sequences are executed without premature reduction.
7. Target commitment ends after the planned sequence.
8. Unnecessary automatic repeated pursuit is avoided.
9. Tanker targeting priority remains unchanged.
10. Tankers retain one-hit health.
11. Production firing behavior remains unchanged.
12. Accepted rim-Flipper and Fuseball safety corrections remain intact.
13. Focused automated tests pass.
14. Bounded gameplay results are reported accurately.
15. Release build succeeds.
16. Unrelated worktree contents remain preserved.
17. The implementation report is complete.

Do not perform Git closeout.

Do not introduce unrelated strategy improvements.

Stop after the focused implementation, bounded validation, and reporting.

Neal will determine whether Tanker targeting has improved through visible manual testing.

TEMPEST-END-PREDICTIVE-TANKER-ATTACK-PLANNING
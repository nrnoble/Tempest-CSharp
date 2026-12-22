# Tempest C#: Visible Adaptive Test Player and Predictive Offensive Targeting

**Task:** Implement improved offensive targeting and enable the adaptive Test Player to control the Blaster live in the normal visible game window.

**Initial scope:** Levels 1–3.

**Objective:** Develop a Test Player that actively destroys enemies before they reach the rim, anticipates enemy movement, and can be observed playing the normal game.

This is an implementation and automated-validation milestone.

Do not perform Git closeout, commit, or push.

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete token beginning with `TEMPEST-` appears on a line by itself.

The token must begin with `TEMPEST-END-` and contain only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not appended agent context.

If the check fails, stop before any project action and explain why.

## 1. Accepted project baseline

The Tempest C# project implements Levels 1–99.

All required gameplay functionality is complete.

The adaptive headless Test Player already includes accepted strategies for:

- Blaster movement.
- Enemy-projectile defense.
- Rim-Flipper combat.
- Prospective-lane safety.
- Level-exit lane selection.
- Deterministic gameplay.
- Recorded-input playback.

The integrated Level 7 Test Player strategies previously passed Neal's manual acceptance.

Preserve these accepted capabilities.

### Existing limitations

The Test Player does not adequately prioritize attacking:

- Tankers.
- Below-rim Flippers.
- Fuseballs.

It can spend excessive time avoiding rim Flippers rather than eliminating them.

Its existing offensive behavior emphasizes Spikers.

This milestone corrects those limitations for the first three levels.

## 2. Primary gameplay objective

**Destroy enemies before they reach the rim.**

The Test Player should actively pursue offensive opportunities rather than waiting for enemies to become immediate threats.

Avoid unnecessary defensive movement that prevents useful attacks.

However, preserving the Blaster remains important.

The controller should balance:

1. Avoiding immediate death.
2. Destroying enemies before they reach the rim.
3. Preventing dangerous enemies from reaching the rim.
4. Maintaining useful firing opportunities.
5. Completing the level.

Perfect gameplay and zero deaths are not required for this initial milestone.

The objective is competent, observable adaptive play.

## 3. Enemy targeting scope

Implement offensive targeting for:

- Tankers.
- Flippers.
- Fuseballs.
- Spikers.

Do not implement Pulsar-specific targeting or avoidance.

Pulsar strategy is deferred to a later milestone.

### Priority principles

Spikers have the lowest baseline offensive priority.

However, do not use a rigid enemy-type ordering that ignores immediate opportunities.

Evaluate:

- Time until the enemy reaches the rim.
- Current threat.
- Expected interception time.
- Shots required to destroy the enemy.
- Whether the target is currently vulnerable.
- Whether another enemy blocks the firing lane.
- Whether movement to the target is safe.
- Whether the target will change lanes.
- Whether existing player shots are already sufficient.

A Flipper close to the rim may deserve priority over a Tanker farther down the tube.

A Spiker may still be targeted when no better offensive opportunity exists.

## 4. Predictive targeting

The Test Player can read internal game-state information.

Use this advantage.

The controller may inspect:

- Enemy position.
- Enemy lane.
- Enemy movement speed.
- Enemy type.
- Enemy health or remaining hits.
- Enemy movement program.
- Player-shot speed.
- Existing player shots.
- Enemy projectiles.
- Spike geometry and remaining segments.
- Current Blaster position.
- Existing firing cooldown and shot availability.
- Relevant simulation timing.

### Important restriction

The Test Player may read internal state but must not modify it.

Do not change:

- Enemy positions.
- Enemy movement.
- Enemy health.
- Projectile positions.
- Gameplay timers.
- Random-number state.
- Enemy supply.
- Collision state.
- Level configuration.

The Test Player must control the game through normal Blaster movement, firing, and existing player-action mechanisms.

Do not give the Test Player special gameplay privileges.

## 5. Predictive Flipper interception

Flippers can change lanes while climbing the tube.

Their movement follows tube-specific patterns.

The project already implements these movement programs.

Do not invent a generic Flipper movement pattern.

Use the existing production movement rules.

### Required behavior

Predict where a Flipper will be when a Blaster shot reaches its depth.

Account for:

1. Current Flipper position.
2. Current lane.
3. Climb speed.
4. Scheduled lane changes.
5. Tube-specific flipping pattern.
6. Player-shot travel time.
7. Blaster movement time.
8. Firing availability.

The Test Player should fire into the lane the Flipper is expected to occupy at interception time.

Do not simply aim at the Flipper's current lane when a lane change will occur before impact.

### Maintainability

Prefer a small, reusable prediction mechanism based on existing game movement rules.

Avoid duplicating large portions of the Flipper movement implementation.

Do not change production Flipper behavior to simplify prediction.

## 6. Tanker targeting

Tankers should be actively targeted before reaching the rim.

A Tanker normally requires multiple Blaster hits.

Neal observes that approximately three successful shots can destroy a Tanker before it reaches the rim.

Use the actual production Tanker health and collision rules rather than hardcoding an assumption.

### Required behavior

- Identify vulnerable Tankers.
- Determine how many additional hits are needed.
- Account for existing player shots.
- Move to a useful firing lane.
- Fire early enough to destroy the Tanker before it reaches the rim.
- Avoid wasting shots after sufficient projectiles are already committed.

### Tankers traveling on spikes

A Tanker may be protected while traveling within the length of a Spike.

Neal observes that the Tanker generally cannot be destroyed until it advances beyond the Spike tip.

Use the existing production collision and Spike rules to establish actual vulnerability.

The Test Player should:

1. Recognize when a Tanker is protected.
2. Avoid repeatedly wasting shots against an invulnerable target.
3. Predict when the Tanker will become vulnerable.
4. Consider destroying Spike segments when useful.
5. Prefer another vulnerable enemy when appropriate.

Each successful Blaster shot against a Spike segment can shorten the Spike according to existing production rules.

Do not automatically clear an entire Spike before attacking every Tanker.

This is a tactical decision, not an absolute rule.

## 7. Tanker cargo Flippers

Destroying a Tanker may release one or two Flippers.

Preserve the existing cargo lifecycle.

After Tanker destruction:

- Detect newly released Flippers through normal game state.
- Evaluate their positions and movement patterns.
- Target them as ordinary Flipper threats.
- Predict their future lanes.
- Avoid treating released cargo as already destroyed.

Do not modify Tanker cargo allocation, identity, or reconstruction behavior.

## 8. Fuseball targeting

Add active offensive targeting of Fuseballs.

Use the existing Fuseball movement and collision rules.

Evaluate:

- Current position.
- Current lane or movement path.
- Expected future position.
- Shot travel time.
- Rim threat.
- Available firing opportunity.

Do not assume Fuseballs behave like Flippers.

Implement only the prediction necessary for useful Level 1–3 gameplay.

Avoid broad Fuseball strategy development for later levels.

## 9. Spiker targeting

Retain existing Spiker targeting.

However:

**Spikers are the lowest baseline offensive priority.**

The Test Player should not ignore a vulnerable Tanker, Flipper, or Fuseball merely to pursue a less urgent Spiker.

Spikers remain valid targets when:

- No more urgent target exists.
- They present an immediate threat.
- Their Spike creates a meaningful tactical obstruction.
- Attacking them is the best available offensive action.

Preserve existing Spiker behavior and Spike mechanics.

## 10. Enemy-projectile handling

Enemy projectiles should not automatically dominate targeting.

Target enemy shots primarily when:

1. They present an immediate threat to the Blaster.
2. They obstruct an important offensive attack.

### Example: Tanker behind enemy projectiles

A Tanker is climbing toward the rim.

Enemy shots occupy the same lane between the Blaster and the Tanker.

The Test Player should recognize that those projectiles may intercept Blaster shots before the Tanker can be hit.

It should:

1. Determine whether the enemy projectiles obstruct the intended attack.
2. Clear the obstructing projectiles when necessary.
3. Continue attacking the Tanker afterward.

Do not abandon a valuable Tanker attack merely because non-threatening projectiles exist elsewhere.

### Defensive priority

Immediate survival remains important.

If an enemy projectile is about to hit the Blaster, the Test Player may prioritize defense.

Avoid unnecessary defensive targeting of distant, harmless projectiles.

Use actual projectile trajectories and collision rules.

## 11. Offensive decision-making

Avoid a rigid target-priority list.

Use a maintainable target evaluation approach.

Relevant factors include:

- Threat urgency.
- Rim arrival time.
- Interception feasibility.
- Required shot count.
- Target vulnerability.
- Existing shots in flight.
- Lane movement cost.
- Immediate Blaster safety.
- Potential tactical benefit.

Prefer a bounded, deterministic decision process.

Do not introduce machine learning during this milestone.

Do not create a large general-purpose planning framework.

Keep the strategy understandable and maintainable.

### Target stability

Avoid excessive switching between targets.

A target should remain selected when continuing the attack is still useful.

However, immediate threats or significantly better opportunities may justify switching.

Do not let target persistence create an endless chase or prevent level completion.

## 12. Live visible Test Player

**The Test Player must control the Blaster live in the normal visible game window.**

This is not prerecorded playback.

The controller must make decisions from the current live game state.

Use the existing adaptive Test Player controller wherever practical.

Do not create an unrelated second AI controller.

### Presentation

Preserve normal:

- Tube rendering.
- Blaster rendering.
- Enemy rendering.
- Audio.
- HUD.
- Scoring.
- Lives.
- Level transitions.
- Gameplay timing.

The visible game should behave as ordinary Tempest gameplay, except that the adaptive Test Player supplies Blaster input.

### Control integration

Use the existing player-input/action mechanisms.

Do not bypass:

- Movement timing.
- Firing cooldown.
- Shot limits.
- Collision.
- Death.
- Reconstruction.
- Level completion.

The controller may read internal state but cannot mutate gameplay state directly.

## 13. Level progression

The visible Test Player must:

1. Start at Level 1.
2. Play Level 1.
3. Advance naturally to Level 2.
4. Play Level 2.
5. Advance naturally to Level 3.
6. Play Level 3.
7. Stop after Level 3.

Do not advance into Level 4.

### Stop behavior

Use a clear, controlled terminal boundary after Level 3 completion.

Do not abruptly terminate the application in the middle of gameplay.

Prefer a visible stopped/completed state or another existing appropriate terminal mechanism.

Do not modify ordinary campaign progression for human-controlled gameplay.

### Failure handling

If the Test Player loses all lives before completing Level 3, preserve normal Game Over behavior.

Do not silently restart or grant additional lives.

Report the outcome accurately.

## 14. Starting lives and invincibility

For the visible Test Player:

**Starting lives: 20.**

**Invincibility: disabled.**

Damage and death must work normally.

The purpose of 20 lives is to provide more observation time.

Do not introduce special damage protection for the Test Player.

Do not make zero deaths a completion requirement.

## 15. Command-line interface

Provide a clear development-only way to launch visible adaptive Test Player gameplay.

Prefer extending existing Test Player command-line infrastructure.

Avoid introducing several overlapping options.

The launch configuration must establish:

- Visible adaptive control.
- Starting Level 1.
- Terminal Level 3.
- Twenty starting lives.
- Normal damage.
- No invincibility.

Preserve existing:

- Normal human gameplay.
- Headless Test Player.
- Recorded-input playback.
- Attract mode.
- Direct-level startup.

Do not change default game startup behavior.

## 16. Determinism and testing

Preserve deterministic Test Player behavior where supported.

Use fixed seeds for reproducible automated tests.

Retain existing recorded-input capabilities.

Visible adaptive gameplay and recorded playback are complementary.

Do not replace the adaptive controller with prerecorded input.

Do not modify historical gameplay recordings.

### Bounded execution

All automated gameplay runs must have explicit:

- Maximum simulation ticks.
- Maximum level duration.
- Maximum process duration.
- Appropriate hang timeouts.

Do not permit indefinite rim-Flipper avoidance loops.

A bounded failure is preferable to an endless run.

## 17. Focused automated validation

Add tests for the new behavior.

### Offensive targeting

Verify:

1. Tankers are actively targeted.
2. Protected Tankers are recognized.
3. Tankers become attackable beyond Spike protection.
4. Spike shortening is considered when useful.
5. Flipper future lanes are predicted.
6. Player-shot travel time is considered.
7. Tanker-released Flippers become valid targets.
8. Fuseballs are actively targeted.
9. Spikers receive lower baseline priority.
10. Existing shots in flight influence targeting.
11. Immediate projectile threats receive defensive priority.
12. Obstructing enemy shots are cleared when necessary.
13. Non-threatening enemy shots do not unnecessarily dominate targeting.

### Visible integration

Verify:

1. Adaptive controller supplies live player actions.
2. Gameplay state is not directly modified by the controller.
3. Normal movement and firing constraints remain active.
4. Level 1 starts correctly.
5. Natural progression to Levels 2 and 3 works.
6. The run stops after Level 3.
7. Level 4 does not start.
8. Twenty starting lives are configured.
9. Invincibility remains disabled.
10. Normal death/reconstruction remains active.
11. Normal human gameplay remains unchanged.

### Regression protection

Run relevant tests covering:

- Existing headless Test Player.
- Level 7 accepted strategies.
- Rim-Flipper defense.
- Enemy-projectile defense.
- Level-exit strategy.
- Tanker cargo.
- Flipper movement.
- Fuseball movement.
- Spike collision.
- Recorded gameplay.
- Visible playback.
- Level progression.
- Player movement and firing.

Do not run unrelated full solution suites merely for reassurance.

Run a fresh Release build.

Run `git diff --check`.

## 18. Repository protection

Inspect starting Git status.

Preserve unrelated tracked and untracked changes.

Do not reset, clean, stash, delete, or overwrite unrelated files.

Do not stage, commit, or push.

Do not create another worktree.

Do not treat unrelated files merely open in VS Code as task input.

Do not reopen completed enemy-firing pilot work.

Do not modify MAME MCP.

Do not modify ROM/reference assets.

Do not inspect unrelated screenshots or video frames.

No image/frame analysis is authorized.

Follow existing Windows-security and stall self-stop instructions.

## 19. Documentation and reporting

Save the substantive prompt under:

`AI-Logs/Prompts`

Create one corresponding concise implementation report under:

`AI-Logs/Reports`

Use descriptive date-prefixed paired filenames.

Do not modify historical reports.

The report should include:

### A. Implementation

- Files changed.
- Offensive targeting architecture.
- Predictive interception.
- Tanker/Spike handling.
- Fuseball and Spiker priorities.
- Projectile obstruction handling.
- Visible adaptive integration.

### B. Behavior

- Expected targeting improvements.
- Level 1–3 progression.
- Twenty-life configuration.
- Stop-after-Level-3 behavior.
- Known strategy limitations.

### C. Validation

- Exact test groups.
- Passed/failed/skipped counts.
- Bounded automated gameplay results.
- Release build result.
- Any blocked validation.

### D. Manual acceptance

Mark:

**MANUAL ACCEPTANCE: PENDING**

Do not launch the interactive game.

Provide a working command using the repository's actual project path and command-line conventions.

Neal will manually watch the Test Player:

1. Start at Level 1.
2. Attack Tankers, Flippers, Fuseballs, and Spikers.
3. Avoid immediate threats.
4. Predict Flipper movement.
5. Destroy enemies before they reach the rim.
6. Progress naturally through Levels 2 and 3.
7. Stop after Level 3.
8. Preserve normal gameplay and presentation.

Do not claim manual acceptance before Neal confirms it.

## 20. Completion criteria

The candidate is ready for manual acceptance when:

1. Offensive targeting includes Tankers, Flippers, Fuseballs, and Spikers.
2. Spikers have the lowest baseline priority.
3. Flipper interception considers future position.
4. Tanker/Spike protection is handled.
5. Obstructing projectiles are considered.
6. Immediate threats receive appropriate defense.
7. The Test Player reads but does not directly modify gameplay state.
8. Visible adaptive gameplay operates in the normal window.
9. The controller starts at Level 1.
10. The controller progresses naturally through Levels 2 and 3.
11. The run stops after Level 3.
12. Twenty starting lives are used.
13. Invincibility is disabled.
14. Existing headless strategies remain functional.
15. Focused automated validation passes.
16. Release build succeeds.
17. Unrelated worktree contents remain preserved.
18. The implementation report is complete.

Do not perform Git closeout.

Stop after implementation, focused validation, and reporting.

Neal will watch the visible Test Player and determine whether the offensive strategy is acceptable.

TEMPEST-END-VISIBLE-TEST-PLAYER-OFFENSIVE-LEVELS-1-3
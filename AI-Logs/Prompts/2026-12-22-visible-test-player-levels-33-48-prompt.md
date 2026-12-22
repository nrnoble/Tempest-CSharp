# Tempest C#: Adaptive Test Player, Levels 33–48

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete user-provided completion token appears on a line by itself.

The token must begin with `TEMPEST-END-` and contain only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not appended agent context.

If exactly one valid complete token cannot be identified, stop before any project or repository action and explain why.

## Objective

Extend the existing visible adaptive Test Player through Level 48.

This milestone has three specific objectives:

1. Correct Spiker offensive firing effectiveness globally across all levels.
2. Preserve and validate Fuseball targeting and rim-occupancy safety under the higher Fuseball populations encountered on Levels 33–48.
3. Extend visible Test Player direct-start and natural progression support through Level 48.

Preserve the accepted Levels 1–32 controller strategy.

Do not redesign targeting priorities, movement planning, Pulsar behavior, or production gameplay mechanics.

Do not perform Git closeout, commit, or push.

## 1. Accepted baseline

Read the relevant implementation and:

`AI-Logs/Reports/2026-12-22-visible-test-player-levels-17-32-report.md`

Consult earlier Test Player reports only when necessary.

### Manual acceptance

Neal has manually tested and accepted the visible Test Player through Level 32.

The controller completed Levels 17–32 exceptionally well.

Neal observed:

- Excellent Flipper and Tanker targeting.
- Excellent predictive offensive movement.
- Correct Pulsar timing and avoidance.
- Successful completion without deaths in the reported runs.
- Some Flippers reaching the rim beginning around Level 25.
- One slightly premature but reasonable Super Zapper activation.
- No Fuseballs reaching the rim during those particular runs.
- Insufficient Blaster shots during some ascending-Spiker attacks.

The existing controller is considered highly successful.

**Do not retune accepted behavior without a demonstrated requirement from this task.**

Preserve:

- Full-route maneuver planning.
- One-lane-per-tick movement.
- Predictive Flipper targeting.
- Tanker targeting.
- Existing Fuseball interception.
- Pulsar targeting and pulse avoidance.
- Projectile-aware shot planning.
- Rim-Flipper defense.
- Emergency-only Super Zapper.
- Existing targeting priorities.
- Deterministic seed behavior.

## 2. Critical Fuseball movement-safety rule

This section is mandatory and must not be misinterpreted.

### Fuseballs inside the tube

**A Fuseball inside the tube does not impose an immediate movement threat to the Blaster.**

The Blaster moves along the tube rim.

It may freely cross lanes containing Fuseballs that are below the rim.

This remains true when a Fuseball:

- Is deep inside the tube.
- Is moving upward.
- Is approaching the rim.
- Is moving downward.
- Is drifting between lanes.
- Is temporarily stationary at a depth below the rim.

**Do not block Blaster movement merely because a Fuseball exists in the lane.**

Do not impose a speculative safety buffer extending down the tube.

A below-rim Fuseball must not be treated as an occupied rim lane.

### Fuseballs occupying the rim

A Fuseball becomes an immediate movement threat when it occupies the rim under the actual production collision conditions.

While the Fuseball occupies the rim:

- The Blaster must not enter its lane.
- The Blaster must not cross its lane.
- The complete-route planner must treat that lane as temporarily impassable.
- The controller must not exploit narrow between-tick collision opportunities.

For planned future movement, evaluate whether the Fuseball will occupy the rim when the Blaster reaches the lane.

Use established production state and predictable movement information.

Do not invent future random decisions.

### Fuseball retreat

Once the Fuseball retreats sufficiently that the actual rim collision restriction no longer applies:

- Its lane becomes passable again.
- The Blaster may cross that lane normally.
- The Fuseball may still be targeted inside the tube.

### Essential distinction

**Fuseball in tube: lane passable.**

**Fuseball occupying rim: lane impassable.**

**Fuseball retreats below rim: lane passable again.**

This distinction must be preserved throughout offensive and defensive route planning.

Do not replace it with a general rule that Fuseball lanes are dangerous.

## 3. Preserve existing Fuseball targeting

Neal has repeatedly observed excellent Fuseball interception by the existing Test Player.

In several instances:

1. The Blaster moved into a firing lane.
2. It waited for the correct opportunity.
3. It fired a single precisely timed shot.
4. The Fuseball was destroyed deep inside the tube.

This behavior is accepted.

**Do not redesign or retune the existing successful Fuseball targeting algorithm.**

### Fuseball movement

Fuseballs exhibit:

- Upward and downward movement.
- Temporary pauses at different depths.
- Lateral drift between lanes.
- Movement decisions that appear partly random.

Use existing internal gameplay state and production movement rules.

Do not predict unknown future random outcomes.

### Vulnerability

Neal observes that Fuseballs appear vulnerable when centered in a lane.

However, this is an observation, not a confirmed collision rule.

Inspect existing production collision and vulnerability logic.

Preserve the actual implemented rules.

Do not introduce a new center-of-lane restriction merely to match the visual observation.

Do not change Fuseball collision or damage behavior.

### Higher-level behavior

Levels 33–48 contain significantly more Fuseballs.

The existing controller should continue:

- Targeting Fuseballs when useful.
- Waiting for valid firing opportunities.
- Avoiding rim-occupied lanes.
- Crossing lanes freely when Fuseballs are below the rim.
- Considering safe alternatives when rim barriers temporarily obstruct movement.

Do not automatically increase Fuseball targeting priority.

If no safe offensive route exists, the controller may wait briefly in a safe lane while continuing to monitor threats and opportunities.

Waiting must not unnecessarily prevent attacks against accessible enemies.

Do not introduce a separate passive Fuseball strategy.

## 4. Global Spiker firing correction

This is the primary behavioral correction requested.

Neal observes that the Test Player sometimes fires too few shots when attacking ascending Spikers.

The existing implementation reportedly accounts for enemy-projectile obstruction and possible additional Spiker fire.

However, manual gameplay indicates that the actual attack sequence is not consistently effective.

### Required investigation

Inspect the existing Spiker attack-planning and firing execution path.

Determine why insufficient shots are sometimes fired.

Potential causes include:

- Incorrect projectile obstruction counts.
- Incorrect shot-budget calculation.
- Existing player shots being counted incorrectly.
- Reload or shot-capacity constraints.
- Premature target abandonment.
- Target persistence problems.
- Incorrect timing relative to Spiker movement.
- A mismatch between planned and executed shots.

These are hypotheses, not established causes.

Use the current code and focused tests to identify the actual issue.

Do not simply increase a universal shot-count constant without understanding the cause.

### Required behavior

When the controller selects an ascending Spiker:

1. Determine a valid firing solution.
2. Account for existing enemy projectiles that can obstruct the attack.
3. Account for existing player shots already in flight.
4. Consider the possibility of one additional enemy shot.
5. Respect normal player-shot capacity and reload timing.
6. Determine the required firing sequence.
7. Execute that sequence while the attack remains safe and valid.

### Target commitment

**Once the controller commits to an ascending Spiker attack, maintain that commitment while the Spiker continues ascending and the attack remains safe and feasible.**

Do not abandon the attack merely because another ordinary target becomes available.

Interrupt the attack when:

- The Spiker is destroyed.
- The Spiker begins retreating.
- The planned attack becomes impossible.
- A more urgent threat requires immediate attention.
- The Blaster must perform an emergency defensive maneuver.

Do not continue firing after the planned attack is no longer useful.

### Ascending-only rule

Preserve the accepted rule:

**Offensively target Spikers only while ascending.**

Do not chase retreating Spikers.

If a Spiker begins retreating, stop investing additional offensive shots.

Allow shots already in flight to resolve normally.

### Targeting priority

**Do not increase Spiker targeting priority.**

Spikers retain their existing lowest baseline offensive priority.

The objective is to make an attack effective when the controller chooses to undertake it.

It is not to make Spikers more important than Tankers, Flippers, Pulsars, or other immediate threats.

### Global application

This correction must apply across all production levels.

Do not create a Level 33-specific Spiker strategy.

Use the existing shared Test Player behavior.

Preserve Levels 1–32 behavior except for the intended improvement in Spiker attack execution.

## 5. Spiker enemy-lifecycle uncertainty

Neal suspects that destroying a Spiker may prevent enemies associated with it from being released into the tube.

This is not yet an established fact.

If relevant to the implementation, inspect existing production Spiker and enemy-lifecycle behavior.

Do not assume the hypothesis is correct.

Do not modify:

- Enemy supply.
- Enemy release behavior.
- Enemy identities.
- Enemy destruction rules.
- Spiker lifecycle.
- Level completion obligations.

Do not increase Spiker priority based on the unverified hypothesis.

Keep any investigation narrowly bounded.

The required correction concerns firing effectiveness, not enemy-lifecycle redesign.

## 6. Preserve Pulsar behavior

The Levels 17–32 Pulsar strategy passed Neal's manual testing.

Preserve:

- Actual production pulse-state awareness.
- Destructive-interval prediction.
- Safe-lane movement.
- Predictive Pulsar interception.
- Attack-and-retreat maneuvers.
- Projectile-aware Pulsar targeting.
- Existing rim-Pulsar behavior.

Do not change Pulsar timing, movement, damage, audio, or production behavior.

Do not reopen the broader arcade-fidelity timing investigation.

## 7. Preserve Super Zapper strategy

Neal observed one slightly premature Super Zapper activation during higher-level gameplay.

He considers that activation reasonable.

It cleared the screen and allowed the Test Player to resume offensive gameplay.

**Do not retune Super Zapper behavior in this milestone.**

Preserve the existing emergency-only policy.

Only investigate a Super Zapper problem if focused validation identifies a concrete regression caused by the new changes.

## 8. Extend visible gameplay through Level 48

Preserve:

`--visible-test-player`

Extend direct starting-level support:

`--level N`

Valid visible Test Player starting levels become 1–48 inclusive.

Preserve:

`--speed X`

and:

`--test-player-seed N`

Use existing option parsing and validation.

### Progression

The visible Test Player must:

1. Start at the requested level.
2. Start with 20 lives.
3. Use normal damage.
4. Keep invincibility disabled.
5. Progress naturally through subsequent levels.
6. Stop after completing Level 48.
7. Never initialize Level 49.

Examples:

- Start Level 1: progress through Level 48.
- Start Level 17: progress through Level 48.
- Start Level 33: progress through Level 48.
- Start Level 40: progress through Level 48.
- Start Level 48: play Level 48 only.

Preserve normal human gameplay progression beyond Level 48.

Do not introduce automatic restarts or additional lives.

### Execution bounds

Extend the existing per-level and total tick limits appropriately.

Keep all automated runs bounded.

A stalled or timed-out run must not be reported as completed.

## 9. Focused automated validation

### Fuseball safety

Verify:

1. A Fuseball deep inside the tube does not block Blaster movement.
2. A Fuseball approaching the rim does not automatically block movement.
3. The Blaster may cross a lane containing a below-rim Fuseball.
4. Actual rim occupancy blocks passage.
5. Complete-route planning respects rim barriers.
6. Closed-tube alternative routing works.
7. Open-tube boundaries remain correct.
8. The lane becomes passable after sufficient retreat.
9. Future route evaluation considers predicted rim occupancy.
10. Existing precise Fuseball targeting remains unchanged.

Include regression tests demonstrating that a below-rim Fuseball does not create an artificial movement barrier.

### Spiker firing

Verify:

1. Ascending Spikers remain valid offensive targets.
2. Retreating Spikers are not pursued.
3. Valid attack commitments persist.
4. Ordinary target-priority fluctuations do not prematurely interrupt attacks.
5. Urgent threats can interrupt attacks.
6. Existing enemy projectiles affect the firing plan.
7. Possible additional Spiker fire is considered.
8. Existing player shots are accounted for.
9. Reload and shot-capacity limits are respected.
10. The planned shot sequence is actually executed.
11. Attacks stop when the Spiker retreats or is destroyed.
12. Spiker baseline targeting priority remains unchanged.

Use representative scenarios with zero, one, and multiple obstructing enemy projectiles.

Verify the correction across shared controller behavior rather than only Level 33.

### Integration

Verify:

- Accepted Flipper targeting.
- Tanker targeting.
- Pulsar safety.
- Fuseball interception.
- Rim-Flipper defense.
- Emergency Super Zapper.
- Direct starting levels.
- Seed selection.
- Speed control.
- Twenty starting lives.
- Normal damage.
- Level 48 terminal boundary.
- No Level 49 initialization.
- Ordinary human campaign progression.

Avoid unnecessary full solution suites.

## 10. Bounded automated gameplay

Run a small representative deterministic sample.

Include:

1. An accepted lower-level baseline.
2. Level 33.
3. A representative middle level within Levels 33–48.
4. A direct Level 48 start.

Use different valid seeds where useful.

Record:

- Starting level.
- Seed.
- Highest level reached.
- Completion, Game Over, or timeout.
- Lives remaining.
- Score.
- Total simulation ticks.
- Fuseball rim-blocking events.
- Fuseball targeting outcomes.
- Spiker attack effectiveness.
- Spiker attack abandonment.
- Unexpected Super Zapper use.
- Significant strategy failures.

Do not require every seed to complete every level.

Do not require zero deaths.

Do not attempt broad strategy optimization merely because a higher-level run is imperfect.

Identify concrete implementation defects and distinguish them from existing strategy limitations.

Do not launch the interactive game.

Neal will perform manual gameplay testing.

## 11. Scope and repository protection

Inspect starting Git status.

Preserve unrelated tracked and untracked changes.

Do not reset, clean, stash, delete, or overwrite unrelated work.

Do not stage, commit, or push.

Do not create another worktree.

Do not modify:

- Production enemy movement.
- Production enemy timing.
- Production collision or damage.
- Enemy supply.
- Spiker lifecycle.
- Fuseball movement or vulnerability.
- Pulsar timing or behavior.
- Tube geometry.
- Recorded-input formats.
- MAME MCP.
- ROM/reference assets.
- Accepted controller strategies outside the requested Spiker correction and Fuseball safety verification.

Do not reopen historical enemy-firing pilot work.

Do not treat unrelated files merely open in VS Code as task input.

No image or frame analysis is authorized.

Follow existing Windows-security and stall self-stop instructions.

Use explicit bounds for potentially long operations.

If required validation is blocked, stop and report the exact limitation.

Run a fresh Release build and `git diff --check`.

## 12. Documentation and reporting

Save this prompt under:

`AI-Logs/Prompts`

Create one corresponding concise implementation report under:

`AI-Logs/Reports`

Use matching descriptive date-prefixed filenames.

Do not rewrite historical reports.

Document:

1. Files changed.
2. Root cause of insufficient Spiker firing.
3. Spiker firing correction.
4. Spiker attack-commitment behavior.
5. Confirmation that Spiker priority is unchanged.
6. Fuseball below-rim versus rim-occupancy behavior.
7. Confirmation that existing Fuseball targeting is preserved.
8. Level 48 integration.
9. Focused test results.
10. Bounded gameplay results.
11. Release build result.
12. Remaining limitations.

Clearly distinguish automated validation from manual gameplay acceptance.

Mark:

**MANUAL ACCEPTANCE: PENDING for Levels 33–48.**

The previously accepted Levels 1–32 strategy remains accepted.

## 13. Manual launch commands

Provide verified PowerShell commands using the actual project path.

Include:

### Start at Level 33

`dotnet run --project src\Tempest.Game -- --visible-test-player --level 33`

### Level 33 at half speed

`dotnet run --project src\Tempest.Game -- --visible-test-player --level 33 --speed 0.5`

### Level 40 with another seed

`dotnet run --project src\Tempest.Game -- --visible-test-player --level 40 --test-player-seed 12345`

### Start at Level 48

`dotnet run --project src\Tempest.Game -- --visible-test-player --level 48`

Correct these examples if actual project conventions require different syntax.

Do not launch the interactive game.

Neal will evaluate the visible Test Player.

## 14. Completion criteria

The candidate is ready for manual acceptance when:

1. Spiker firing effectiveness is corrected globally.
2. Valid ascending-Spiker attack commitments persist.
3. Retreating Spikers are not pursued.
4. Spiker targeting priority remains unchanged.
5. Existing projectile-aware firing is preserved.
6. Fuseballs below the rim do not block Blaster movement.
7. Rim Fuseballs remain impassable.
8. Fuseball retreat restores lane access.
9. Existing precise Fuseball targeting is preserved.
10. Pulsar strategy remains unchanged.
11. Accepted Flipper and Tanker targeting remains unchanged.
12. Super Zapper strategy remains unchanged.
13. Visible direct starts support Levels 1–48.
14. Natural progression stops after Level 48.
15. Level 49 is not initialized.
16. Existing seed and speed options work.
17. Twenty lives and normal damage are preserved.
18. Focused regression tests pass.
19. Release build succeeds.
20. Unrelated worktree contents remain preserved.
21. The implementation report is complete.

Do not perform Git closeout.

Do not introduce unrelated strategy improvements.

Stop after implementation, focused validation, and reporting.

Neal will determine whether the Levels 33–48 Test Player behavior is acceptable through visible manual testing.

TEMPEST-END-TEST-PLAYER-LEVELS-33-48
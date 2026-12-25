# Tempest C#: Predictive Last-Resort Super Zapper Defense

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete user-provided token beginning with `TEMPEST-END-` appears on a line by itself and contains only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not appended agent context.

If the token is missing, incomplete, duplicated, or malformed, stop before any project or repository action and explain why.

## 1. Objective

Implement one narrowly scoped improvement to the accepted adaptive Test Player:

**Predictive last-resort Super Zapper defense.**

The controller should activate Super Zapper only when:

1. A credible lethal situation is predicted within a short, production-derived future interval.
2. No legal ordinary movement, firing, or combined movement/firing sequence can prevent the death.
3. Super Zapper can neutralize the relevant threat before collision.
4. At least one Super Zapper charge is available.

The objective is to recognize genuinely unavoidable ordinary-defense situations early enough for Super Zapper to work.

**Do not make Super Zapper a general offensive weapon.**

Do not activate it merely because enemies are nearby or the situation appears dangerous.

Do not modify production gameplay.

Do not perform Git closeout, commit, or push.

## 2. Accepted baseline

The adaptive Test Player has completed final manual acceptance.

It has repeatedly completed all 99 production levels without losing a life.

Neal considers the controller complete and does not want unrelated strategy refinements.

The current improvement is optional and narrowly justified by subsequent deterministic death-discovery evidence.

Preserve:

- Predictive Tanker attack planning.
- Offensive Flipper and rim-Flipper targeting.
- Rim-Flipper final-step safety.
- Fuseball targeting and rim safety.
- Spiker interception.
- Pulsar timing and avoidance.
- Tanker-released Pulsar anticipation.
- Complete-route movement planning.
- Enemy-projectile defense.
- Safe level exits.
- Existing Super Zapper functionality outside the focused defensive correction.
- Deterministic seed behavior.
- Continuous visible gameplay.
- Three starting lives by default.
- `--lives N`.
- Gameplay recording and playback.
- Bounded headless execution.

Do not reopen accepted targeting, movement, or production gameplay milestones.

## 3. Use the current active source

Use the current repository working source, including existing uncommitted changes.

Do not substitute:

- An archived Git commit.
- A clean Git export.
- A separate worktree.
- A historical executable.
- Stale build artifacts.

Do not investigate unrelated uncommitted files.

Do not reset, clean, stash, or reconcile the worktree.

Inspect only the relevant controller, production timing interfaces, and focused tests needed for this implementation.

Preserve unrelated tracked and untracked contents.

## 4. Diagnostic evidence

Review the relevant findings in:

`AI-Logs/Reports/2026-12-23-active-source-25-death-zapper-analysis-report.md`

Use the associated JSON diagnostic results where necessary.

The experiment tested seeds 73–216 and recorded 25 deaths.

Reported findings:

- 24 deaths had Super Zapper charges available.
- 20 deaths activated Super Zapper on the fatal update.
- 16 deaths were classified as likely preventable.
- 7 were classified as possibly preventable.
- 1 was unlikely preventable.
- 1 was unknown.

These are preliminary diagnostic classifications, not demonstrated counterfactual outcomes.

The raw histories establish frequent fatal-update Zapper activation but do not prove that every earlier activation would prevent death.

Do not hardcode individual seed outcomes or tactical responses.

Use the evidence to identify the general defensive timing limitation.

## 5. Neal's intended Super Zapper strategy

Super Zapper is a last-resort survival mechanism.

Neal does not want it used broadly.

### Example A: Multiple simultaneous lethal threats

Two or more enemies or projectiles threaten the Blaster in the same lane during the same simulation update.

Ordinary firing can eliminate only one threat.

The remaining threat would still kill the Blaster.

Adjacent lanes are also unsafe or cannot be reached in time.

If Super Zapper can neutralize the relevant threats before collision, this is an appropriate last-resort activation.

Do not activate if ordinary firing and movement can resolve the situation.

### Example B: Enemy fires near the rim

A Flipper or Tanker fires a projectile shortly before reaching the rim.

The Blaster cannot intercept the projectile, destroy the enemy, or escape to a safe lane before collision.

If the dangerous situation was observable early enough, and Super Zapper could prevent it, activate before the final fatal update.

Do not assume that Super Zapper removes projectiles already fired.

Use actual production behavior.

### Important

These are examples of existing gameplay situations, not instructions to create new enemy behaviors or controller modes.

Do not add seed-specific exceptions.

## 6. Inspect actual Super Zapper mechanics

Before implementation, establish the existing production rules for:

1. Activation timing.
2. Charge consumption.
3. Target selection.
4. Target eligibility.
5. Destruction delay.
6. Multiple targets.
7. Existing projectiles.
8. Tanker cargo.
9. Newly materialized enemies.
10. Interaction with Pulsar hazards and rim enemies.

The previous diagnostic report identified a minimum four-update destruction delay.

Verify the actual implementation and its applicable timing conditions.

Do not assume all enemies are destroyed immediately.

Do not assume Super Zapper provides invulnerability.

Do not assume destroying an enemy removes its existing projectiles.

Do not change production Super Zapper behavior.

If the existing production rules make a proposed defensive use ineffective, the controller must not rely on it.

## 7. Predict survivability rather than general danger

The controller must evaluate whether a survivable ordinary action sequence exists.

Do not implement a generic danger score that activates Super Zapper when enough enemies are nearby.

### Required decision sequence

1. Identify credible imminent lethal threats.
2. Evaluate remaining safely in the current lane.
3. Evaluate ordinary firing and projectile interception.
4. Evaluate legal movement to safe lanes.
5. Evaluate combined movement and firing.
6. Account for reload and shot-capacity constraints.
7. Determine whether any ordinary sequence survives the relevant prediction interval.
8. Only if no ordinary sequence survives, evaluate Super Zapper.
9. Activate only if Super Zapper creates a credible survivable outcome.

Use existing movement, collision, and defensive planning infrastructure.

Do not redesign the complete adaptive controller.

## 8. Prediction horizon

Use a short, bounded future interval derived from production mechanics.

The interval must cover:

- Super Zapper activation and destruction timing.
- Relevant projectile arrival times.
- Imminent rim collisions.
- Active or imminent Pulsar hazards.
- Legal movement timing.
- Available firing and reload opportunities.

Do not use an arbitrary long prediction horizon.

Do not attempt to simulate entire future levels.

Do not inspect future RNG outcomes.

Use observable production state and deterministic mechanics.

A possible future Tanker shot is not equivalent to a guaranteed shot.

If uncertainty prevents a reliable conclusion that ordinary defense will fail, do not automatically spend Super Zapper.

## 9. Ordinary defensive alternatives

### Movement

Evaluate legal movement sequences, not merely whether adjacent lanes are currently occupied.

Consider:

- Time required to reach another lane.
- Intermediate lane safety.
- Rim Fuseball restrictions.
- Rim-Flipper movement.
- Pulsar destructive phases.
- Incoming projectiles.
- Open-tube boundaries.
- Existing route commitments.

A destination that is safe now may become unsafe before arrival.

### Firing

Account for:

- Shot availability.
- Reload timing.
- Player-shot capacity.
- Projectile travel time.
- Enemy-projectile interception.
- Multiple simultaneous threats.
- Existing useful player shots.

Do not assume one available shot can neutralize multiple independent lethal threats.

### Combined movement and firing

Preserve the accepted ability to move and fire simultaneously.

If a safe combined sequence exists, use it instead of Super Zapper.

## 10. Super Zapper eligibility

Super Zapper should be considered only when all required conditions are satisfied.

### Required conditions

- At least one charge remains.
- An imminent lethal situation is supported by observable state.
- No survivable ordinary defensive sequence is available.
- Super Zapper can affect the relevant threat under production rules.
- The effect can occur before the predicted fatal collision.
- Activating it does not introduce a known immediate fatal outcome.

Do not activate solely because:

- A Pulsar is visible.
- A Tanker is firing-eligible.
- Multiple enemies occupy nearby lanes.
- Player-shot capacity is full.
- The Blaster is pursuing a difficult target.
- Two Zapper charges remain.
- A future random enemy shot is possible.

Preserve charges whenever ordinary defense is sufficient.

## 11. Early activation when necessary

If all ordinary action sequences are predicted to fail within the relevant horizon, and Super Zapper requires immediate activation to prevent death, activate now.

Do not wait until the fatal update.

However, earlier activation must be justified by the absence of a survivable ordinary alternative.

This is the central behavioral correction.

Do not simply lower an existing Super Zapper danger threshold.

## 12. Multiple simultaneous threats

Evaluate all relevant threats that could cause death during the prediction interval.

Examples:

- Two projectiles arriving on the same update.
- A projectile combined with a Pulsar hazard.
- A rim Flipper combined with unsafe adjacent lanes.
- Multiple Pulsars threatening possible escape routes.
- Rim Fuseballs restricting movement while another hazard approaches.

A defensive plan is not survivable if it neutralizes one threat but leaves another fatal threat unresolved.

Likewise, Super Zapper is not a valid solution if it removes one enemy but leaves an existing projectile that will still kill the Blaster.

Use actual production collision and target behavior.

## 13. Newly materialized Tanker cargo

The previous experiments identified deaths involving Tanker-released Pulsars that appeared during the fatal update.

Do not assume the controller can observe future cargo before it materializes.

Do not inspect future RNG outcomes.

Do not introduce speculative Tanker-cargo destruction rules.

If an observable Tanker creates a credible unavoidable future threat under existing mechanics, evaluate it using normal predictive safety rules.

Otherwise, classify newly materialized hazards as uncertain.

Do not spend Super Zapper merely because a Tanker might release dangerous cargo.

## 14. Preserve existing controller priorities

This improvement must remain subordinate to the accepted controller architecture.

Do not change:

- Target rankings.
- Tanker attack planning.
- Offensive Flipper pursuit.
- Fuseball targeting.
- Spiker interception.
- Pulsar movement behavior.
- Exit strategy.
- Ordinary projectile defense.
- Production Super Zapper rules.

Integrate the new last-resort evaluation into the existing defensive decision process.

Avoid introducing a separate competing strategy.

Use maintainable comments explaining:

- Why ordinary alternatives are evaluated first.
- How the prediction interval is derived.
- Why Super Zapper is justified.
- Why speculative threats do not automatically trigger activation.

Do not add excessive explanatory comments to routine code.

## 15. Focused automated tests

### Ordinary defense must win

Verify that Super Zapper is not activated when:

1. The Blaster can safely remain in its lane.
2. A normal shot can destroy the threat.
3. A normal shot can intercept an incoming projectile.
4. Movement can avoid the threat.
5. Combined movement and firing can avoid the threat.
6. Multiple threats can be handled sequentially.
7. A safe route exists through intermediate lanes.
8. A Pulsar is visible but not imminently dangerous.
9. A Tanker might fire but no unavoidable threat exists.
10. Shot capacity is full but movement remains safe.

### Last-resort activation

Verify:

1. Two simultaneous lethal threats exceed ordinary firing capacity.
2. Adjacent lanes are unsafe.
3. No legal movement sequence survives.
4. A near-rim enemy creates an unavoidable lethal situation.
5. Super Zapper can neutralize the relevant threat in time.
6. Activation occurs before the fatal update.
7. The controller does not wait until the last ineffective moment.
8. Multiple simultaneous threats are evaluated together.
9. Existing projectiles are not incorrectly assumed destroyed.
10. The correct charge count is consumed.

### Super Zapper must not be wasted

Verify:

1. No activation when the effect would occur too late.
2. No activation against ineligible targets.
3. No activation when no charge remains.
4. No activation solely because enemies are numerous.
5. No activation solely because a Tanker may fire.
6. No repeated activation without a justified new threat.
7. Existing emergency and end-of-wave Zapper behavior remains valid.
8. Ordinary offensive behavior resumes after danger clears.

### Regression protection

Run focused tests covering:

- Rim-Flipper final-step safety.
- Fuseball rim safety.
- Pulsar avoidance.
- Enemy-projectile defense.
- Complete-route planning.
- Tanker targeting.
- Super Zapper timing.
- Headless deterministic execution.

Avoid unrelated full solution suites.

## 16. Deterministic regression comparison

Use the previously recorded death-discovery seeds as a focused regression sample.

The recent experiment covered seeds 73–216.

Do not automatically replay all 144 campaigns unless needed.

Select a bounded representative set covering:

- Observable Pulsar deaths.
- Rim Fuseball collisions.
- Rim-Flipper collisions.
- Multiple simultaneous threats.
- Newly materialized cargo hazards.

Include representative seeds such as:

- 85: Rim Fuseball.
- 93: Observable Pulsar.
- 117: Observable Pulsar.
- 138: Cargo Pulsar.
- 216: Rim Flipper.

Use the actual current active source as the baseline.

Compare baseline and candidate behavior under identical initial conditions.

### Measurements

Record:

- Deaths.
- Highest level reached.
- Campaign completion.
- Super Zapper activations.
- Charges consumed.
- Activation timing.
- Whether original fatal situations recur.
- New deaths introduced.
- Simulation updates.
- Execution duration.

Do not require exact later gameplay trajectories to match after controller decisions diverge.

Do not claim an improvement solely because the score changes.

Do not claim a death was prevented merely because the controller reached a different game state before the original fatal tick.

Look for evidence that the new last-resort decision actually produced a survivable outcome.

## 17. Bounded validation

Use existing headless execution limits.

Preserve:

- Per-level simulation bounds.
- Campaign bounds.
- Explicit process-duration timeouts.
- Normal damage.
- Three starting lives.
- Deterministic seeds.

Do not run another broad 25-death discovery sweep.

Do not run a complete multi-seed stress test unless focused results establish a specific need.

Do not launch the interactive game.

Neal will perform manual acceptance.

## 18. Repository protection

Inspect starting Git status only to protect existing work.

Do not investigate unrelated uncommitted changes.

Preserve all unrelated tracked and untracked files.

Do not:

- Reset.
- Clean.
- Stash.
- Delete unrelated files.
- Create another worktree.
- Stage.
- Commit.
- Push.

Do not modify:

- Production Super Zapper mechanics.
- Production enemy behavior.
- Production collision.
- Enemy firing cadence.
- RNG algorithms.
- Recorded-input formats.
- MAME MCP.
- ROM/reference assets.

Do not reopen historical enemy-firing pilot work.

Do not treat unrelated files merely open in VS Code as task input.

No image or frame analysis is authorized.

Follow existing Windows-security and stall self-stop instructions.

All potentially long operations must have explicit time, tick, iteration, or process bounds.

If validation becomes blocked, stop safely and report the exact limitation.

Do not substitute stale binaries.

## 19. Build and verification

Run a fresh Release build.

Run:

`git diff --check`

Verify that implementation changes are limited to:

- Predictive last-resort Super Zapper decision logic.
- Narrowly necessary read-only state access.
- Focused regression tests.
- Relevant development documentation.

Do not modify production gameplay.

Do not change the accepted controller's general offensive strategy.

## 20. Documentation and reporting

Save this prompt under:

`AI-Logs/Prompts`

Create one concise paired implementation report under:

`AI-Logs/Reports`

Use matching descriptive date-prefixed filenames.

Do not rewrite historical reports.

Document:

1. Files changed.
2. Existing Super Zapper timing and eligibility rules.
3. Prediction horizon and its production basis.
4. Ordinary defensive alternatives evaluated.
5. Last-resort activation criteria.
6. How multiple simultaneous threats are handled.
7. How newly materialized hazards are treated.
8. How unnecessary activation is prevented.
9. Focused test results.
10. Deterministic baseline/candidate comparison.
11. Super Zapper activations and charge usage.
12. Deaths prevented or introduced, with evidence.
13. Release build result.
14. Remaining limitations.

Clearly distinguish actual deterministic observations from hypothetical preventability.

Mark:

**MANUAL ACCEPTANCE: PENDING for predictive last-resort Super Zapper defense.**

The previously accepted adaptive controller remains the baseline outside this focused improvement.

## 21. Manual launch commands

Provide verified PowerShell commands using the actual project path.

Include:

### Default three-life Test Player

`dotnet run --project src\Tempest.Game -- --visible-test-player`

### Seed 85

`dotnet run --project src\Tempest.Game -- --visible-test-player --test-player-seed 85`

### Seed 93

`dotnet run --project src\Tempest.Game -- --visible-test-player --test-player-seed 93`

### Seed 216

`dotnet run --project src\Tempest.Game -- --visible-test-player --test-player-seed 216`

Include a half-speed observation example using the existing `--speed` option.

Do not launch the interactive game.

Neal will perform any desired manual verification.

## 22. Completion criteria

The candidate is ready for manual acceptance when:

1. Super Zapper remains a last-resort defensive mechanism.
2. Ordinary survivable actions take precedence.
3. Multiple simultaneous threats are evaluated together.
4. The prediction interval accounts for actual production timing.
5. Super Zapper activates early enough when justified.
6. Ineffective or unnecessary activations are avoided.
7. Existing projectiles are not incorrectly assumed destroyed.
8. Future RNG outcomes are not inspected.
9. Accepted targeting and movement strategies remain unchanged.
10. Production gameplay remains unchanged.
11. Focused automated tests pass.
12. Deterministic comparison results are reported accurately.
13. Release build succeeds.
14. Unrelated worktree contents remain preserved.
15. The implementation report is complete.

Do not perform Git closeout.

Do not introduce additional controller improvements.

Stop after focused implementation, bounded validation, and reporting.

Neal will determine final manual acceptance.

TEMPEST-END-PREDICTIVE-LAST-RESORT-SUPER-ZAPPER-DEFENSE
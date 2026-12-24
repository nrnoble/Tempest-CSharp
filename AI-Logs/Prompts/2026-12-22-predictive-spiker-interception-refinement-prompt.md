# Tempest C#: Predictive Spiker Interception and Firing-Plan Refinement

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete user-provided completion token appears on a line by itself near the end of the task.

The token must begin with `TEMPEST-END-` and contain only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the user's token without invalidating it.

This check detects incomplete or truncated user instructions, not appended agent context.

If exactly one valid complete token cannot be identified, stop before any project or repository action and explain why.

## 1. Objective

Refine the existing adaptive Test Player's offensive attacks against ascending Spikers.

Neal has observed that some Spiker attacks fail despite the Blaster firing at the predicted target.

One possible explanation is that the Spike grows while the Blaster's shots travel toward the Spiker, changing what those shots can hit.

The controller may then need to target the same Spiker again.

**This is a hypothesis requiring verification against production collision and Spike-growth behavior.**

The desired improvement is to calculate a sufficiently effective firing sequence before committing to the attack.

Once the planned sequence has been issued, the controller should release its active Spiker commitment and resume normal target selection without waiting for the shots to arrive.

This correction must apply globally across all production Levels 1–99.

Do not change Spiker targeting priority.

Do not redesign the Test Player.

Do not modify production gameplay mechanics.

Do not perform Git closeout, commit, or push.

## 2. Accepted baseline

Review the current relevant implementation and:

`AI-Logs/Reports/2026-12-22-visible-test-player-levels-65-99-report.md`

Consult the earlier global Spiker firing correction report only when necessary:

`AI-Logs/Reports/2026-12-22-visible-test-player-levels-33-48-report.md`

### Manual acceptance

Neal has manually tested the Test Player through all 99 levels.

He reports:

- Levels 65–99 played extremely well.
- Levels 1–99 also played extremely well.
- Each observed campaign had only two deaths.
- Several difficult situations were handled successfully.
- No general targeting or defensive regression was reported.

The same deterministic seed may have produced the same deaths, but this has not been verified.

**The complete Levels 1–99 Test Player is manually accepted overall, with this specific Spiker targeting refinement requested.**

Preserve the accepted controller behavior outside the requested correction.

## 3. Existing Spiker strategy

The Test Player already:

- Targets Spikers offensively only while ascending.
- Assigns Spikers the lowest baseline offensive priority.
- Accounts for existing enemy-projectile obstructions.
- Allows for possible additional Spiker fire.
- Preserves committed firing plans.
- Respects player-shot capacity and reload timing.
- Abandons offensive pursuit when a Spiker begins retreating.

An earlier correction fixed premature reduction of committed Spiker shot budgets.

Do not reintroduce that defect.

Do not increase Spiker priority.

Do not pursue retreating Spikers.

## 4. Investigate production Spike growth and collision

Before implementing a correction, inspect the existing production code for:

1. Spiker movement and ascent.
2. Spike growth.
3. Spike length and height.
4. Spike collision with player shots.
5. Spiker collision with player shots.
6. Player-shot travel timing.
7. Spiker firing eligibility.
8. Existing enemy-projectile interception.
9. Spiker destruction and retreat transitions.

Use the project-local production code and relevant existing tests.

Do not perform broad ROM or MAME investigations.

### Establish the actual behavior

Determine whether a player shot can:

- Strike and shorten a Spike.
- Destroy the Spiker.
- Be intercepted by an enemy projectile.
- Miss because the target moved.
- Fail because the target became unavailable or invulnerable.

Determine whether Spike growth during player-shot travel can change the expected interception result.

Do not assume Neal's proposed explanation is the root cause without verifying it.

If the actual cause differs, report the evidence and implement only the justified correction within this milestone's scope.

## 5. Predict the target state at shot arrival

The controller should evaluate the expected Spiker and Spike state when each planned player shot reaches the relevant depth.

Account for:

- Current Spiker position.
- Spiker movement direction.
- Current Spike length.
- Deterministic Spike growth.
- Blaster movement time.
- Player-shot travel time.
- Existing shots already in flight.
- Expected collision ordering.
- Available firing opportunities.

Reuse existing production-state prediction and controller planning mechanisms where practical.

Do not create a separate approximate Spike simulation when existing production behavior can be reused.

Do not inspect future random-number outcomes.

### Required distinction

The controller must distinguish a shot expected to destroy the Spiker from a shot expected to interact with its Spike or another obstruction.

The shot budget should reflect the expected result of each shot.

Do not assume every shot aimed down the Spiker's lane will damage the Spiker directly.

## 6. Calculate the complete firing sequence

Before committing to an ascending-Spiker attack, calculate the required firing sequence.

The calculation must include:

1. Shots required to reach and destroy the Spiker under predicted production collision rules.
2. Shots required to clear existing enemy projectiles expected to obstruct the attack.
3. Any necessary Spike interaction established by production behavior.
4. Player shots already in flight that are expected to contribute.
5. One additional shot for possible new Spiker fire, unless another shot is conclusively impossible during the relevant attack interval.

### Mandatory additional-shot rule

**After determining the ordinary required shot count, add one additional Blaster shot to account for the possibility that the Spiker fires another enemy projectile after the Blaster begins its attack.**

Omit this additional allowance only when actual production state conclusively establishes that another Spiker shot cannot occur during the relevant firing and projectile-travel interval.

Current firing ineligibility alone is not sufficient if the Spiker could become eligible before the attack resolves.

Do not assume a future random firing decision will occur.

Do not inspect or manipulate future RNG outcomes.

Do not add multiple speculative future shots without evidence.

### Example

Suppose the calculated attack requires:

- One shot to destroy the Spiker.
- Two shots to clear existing enemy projectiles.
- One additional shot for possible future Spiker fire.

The planned budget is four shots before accounting for useful player shots already in flight.

If production collision behavior establishes that additional Spike-clearing shots are required, include those in the calculated budget.

Avoid double-counting existing player shots or obstructions.

## 7. Execute the plan without waiting for confirmation

This is a central requirement.

Neal does not want the Blaster to remain focused on a Spiker merely to wait and determine whether another attack is necessary.

### Required behavior

1. Select a worthwhile ascending Spiker.
2. Calculate the complete firing plan.
3. Move to the required firing lane.
4. Execute the planned shots while safe and feasible.
5. Release the active Spiker commitment once the planned firing sequence has been issued.
6. Resume normal tactical target selection immediately.

**Do not wait for the shots to reach the Spiker before considering other targets.**

### Important distinction

The controller must finish issuing the calculated firing sequence when it remains valid.

It must not abandon the sequence prematurely.

However, issuing the sequence and waiting for confirmation are separate activities.

Once the necessary shots have been issued, the controller is free to pursue another useful target.

### Existing shots in flight

Continue tracking relevant player shots already in flight.

Do not repeatedly attack a Spiker merely because its destruction has not yet been observed.

Use the existing predictive shot-accounting mechanism to avoid unnecessary duplicate attacks.

If the predicted outcome later proves incorrect, the surviving ascending Spiker may reenter ordinary target selection.

Do not automatically initiate a special pursuit or retry loop.

## 8. Interruption and replanning

A committed Spiker attack may be interrupted when:

- The Spiker begins retreating.
- The Spiker is destroyed.
- The attack becomes unsafe.
- The planned interception becomes invalid.
- A more urgent threat requires immediate attention.
- Normal player-shot constraints make the attack infeasible.

Do not interrupt a valid attack merely because another ordinary target receives a slightly higher score.

Preserve the existing maneuver-persistence safeguards.

Do not chase retreating Spikers.

## 9. Preserve targeting priorities

**Spikers must retain their existing lowest baseline offensive priority.**

The objective is to make selected attacks effective, not to make Spikers more important.

Do not change:

- Flipper priority.
- Tanker priority.
- Fuseball priority.
- Pulsar priority.
- Rim-threat urgency.
- Emergency defense.
- Super Zapper policy.

Do not introduce a new Spiker-specific pursuit mode.

Do not change production Spiker behavior or enemy lifecycle.

## 10. Global application

The correction must apply to the shared adaptive controller across Levels 1–99.

Do not create:

- Level-specific Spiker shot counts.
- Special Level 65–99 Spiker behavior.
- Separate higher-level targeting rules.
- Duplicate firing planners.

Use the existing shared implementation.

Preserve the accepted behavior of levels without Spikers.

## 11. Focused automated validation

### Production collision and growth

Verify:

1. Actual Spike-growth behavior.
2. Player-shot collision with a Spike.
3. Player-shot collision with a Spiker.
4. Relevant update ordering.
5. Spike growth during player-shot travel.
6. Correct prediction of the expected shot result.

### Shot-budget calculation

Verify:

1. No existing enemy-projectile obstruction.
2. One existing obstruction.
3. Multiple existing obstructions.
4. Existing useful player shots in flight.
5. Predicted Spike interaction.
6. Possible additional Spiker fire.
7. Conclusive inability to fire another shot.
8. Reload and shot-capacity constraints.
9. No double-counting of shots.
10. No premature reduction of a committed firing plan.

### Target commitment

Verify:

1. A valid ascending-Spiker attack is completed.
2. Ordinary target-score changes do not interrupt the planned sequence.
3. Urgent threats can interrupt the attack.
4. Retreating Spikers are not pursued.
5. The active commitment is released after the planned shots are issued.
6. The controller does not wait for projectile impact before considering another target.
7. Existing in-flight shots prevent unnecessary duplicate attacks.
8. A surviving Spiker can be reconsidered through ordinary target selection.
9. No automatic retry or pursuit loop is introduced.
10. Spiker baseline priority remains unchanged.

### Regression protection

Run focused tests covering:

- Existing Levels 1–99 controller behavior.
- Flipper prediction.
- Tanker targeting.
- Fuseball targeting and rim barriers.
- Pulsar timing and avoidance.
- Tanker-released Pulsar safety.
- Open-tube rim defense.
- Projectile-aware firing.
- Super Zapper.
- Seed and speed options.
- Level 99 terminal behavior.

Avoid unnecessary full solution suites.

## 12. Bounded automated gameplay

Run a small representative deterministic sample.

Include:

1. A lower-level Spiker scenario.
2. A higher-level Spiker scenario.
3. A scenario involving Spike growth during shot travel.
4. A scenario involving an existing enemy projectile.
5. A representative higher-level campaign sample.

Use existing infrastructure where practical.

Record:

- Starting level.
- Seed.
- Spiker state.
- Initial Spike length.
- Predicted Spike length at interception.
- Planned shot count.
- Shots actually issued.
- Existing enemy-projectile obstructions.
- Additional-shot allowance.
- Whether the Spiker was destroyed.
- Whether the controller released its commitment.
- Whether an unnecessary second attack occurred.

Use explicit tick and process-duration bounds.

Do not require every campaign to complete without deaths.

Do not claim improved Spiker destruction effectiveness without supporting evidence.

Do not launch the interactive game.

Neal will perform manual acceptance.

## 13. Repository and scope protection

Inspect starting Git status.

Preserve unrelated tracked and untracked work.

Do not reset, clean, stash, delete, or overwrite unrelated files.

Do not stage, commit, or push.

Do not create another worktree.

Do not modify:

- Production Spike growth.
- Production Spiker movement.
- Production collision.
- Production enemy firing.
- Enemy supply.
- Enemy lifecycle.
- Tube geometry.
- Other enemy targeting strategies.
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

## 14. Build and verification

Run a fresh Release build.

Run:

`git diff --check`

Verify that changes are limited to:

- Adaptive Spiker shot prediction.
- Spiker firing-plan execution.
- Post-attack commitment release.
- Necessary read-only state exposure, if justified.
- Focused tests.
- Relevant development documentation.

Do not change production gameplay to make the Test Player more successful.

## 15. Documentation and reporting

Save this prompt under:

`AI-Logs/Prompts`

Create one concise paired implementation report under:

`AI-Logs/Reports`

Use matching descriptive date-prefixed filenames.

Do not rewrite historical reports.

Document:

1. Files changed.
2. Verified Spike-growth and collision behavior.
3. Confirmed cause of failed Spiker attacks, if established.
4. Predictive shot-budget calculation.
5. Additional-shot allowance.
6. Existing player-shot accounting.
7. Attack execution.
8. Post-attack target release.
9. Confirmation that targeting priorities remain unchanged.
10. Focused test results.
11. Bounded gameplay results.
12. Release build result.
13. Remaining limitations.

Clearly distinguish production-code facts from Neal's manual observations and hypotheses.

Mark:

**MANUAL ACCEPTANCE: PENDING for the Spiker interception refinement.**

The existing Levels 1–99 controller remains the accepted baseline outside this focused change.

## 16. Manual launch commands

Provide verified PowerShell commands using the repository's actual project path.

Include representative lower and higher levels with Spikers.

Examples:

### Level 7

`dotnet run --project src\Tempest.Game -- --visible-test-player --level 7`

### Level 33

`dotnet run --project src\Tempest.Game -- --visible-test-player --level 33`

### Level 65

`dotnet run --project src\Tempest.Game -- --visible-test-player --level 65`

### Level 90

`dotnet run --project src\Tempest.Game -- --visible-test-player --level 90`

Correct these examples if actual level composition or project conventions require different choices.

Do not launch the interactive game.

Neal will evaluate the refinement visually.

## 17. Completion criteria

The candidate is ready for manual acceptance when:

1. Production Spike growth and collision behavior are understood.
2. Spiker attacks account for predicted state at shot arrival.
3. Existing projectile obstructions are included.
4. Existing player shots are correctly accounted for.
5. One additional shot is included unless future Spiker fire is conclusively impossible.
6. Valid firing sequences are completed.
7. Premature shot-plan reduction does not recur.
8. The controller releases the active Spiker commitment after issuing the plan.
9. The controller does not wait for projectile impact.
10. Unnecessary automatic retries are avoided.
11. Retreating Spikers are not pursued.
12. Spiker targeting priority remains unchanged.
13. The correction applies globally across Levels 1–99.
14. Other accepted targeting strategies remain unchanged.
15. Production gameplay remains unchanged.
16. Focused automated tests pass.
17. Bounded gameplay results are reported accurately.
18. Release build succeeds.
19. Unrelated worktree contents remain preserved.
20. The implementation report is complete.

Do not perform Git closeout.

Do not introduce unrelated strategy improvements.

Stop after implementation, focused validation, and reporting.

Neal will determine whether the Spiker interception refinement is acceptable through visible manual testing.

TEMPEST-END-PREDICTIVE-SPIKER-INTERCEPTION-REFINEMENT
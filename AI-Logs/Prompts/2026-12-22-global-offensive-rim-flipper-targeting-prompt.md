# Tempest C#: Global Offensive Rim-Flipper Targeting for All Tube Shapes

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete user-provided completion token beginning with `TEMPEST-END-` appears on a line by itself.

The token may contain only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not appended agent context.

If exactly one valid complete token cannot be identified, stop before any project or repository action and explain why.

## 1. Objective

Implement **active offensive rim-Flipper targeting across all production tube shapes and Levels 1–99**.

This includes:

- Open, non-enclosed tubes.
- Enclosed, continuous-rim tubes.

### Primary requirement

**Treat rim Flippers as offensive targets rather than primarily as hazards to avoid.**

The Test Player may deliberately move toward a suitable firing position to destroy a rim Flipper, even when that Flipper is not immediately threatening the Blaster.

The maneuver must be safe and tactically worthwhile.

The controller should actively seek opportunities to clear rim Flippers instead of repeatedly retreating until ordinary combat becomes unavoidable.

### Critical scope clarification

Neal observes that the Test Player currently uses the same general avoidance-first strategy on all tube types.

The behavior is more obvious on open tubes because retreat can push the Blaster into an endpoint.

**Do not interpret this as an open-tube-only problem.**

The new offensive rim-Flipper strategy must apply globally.

Do not create separate offensive policies for enclosed and open tubes unless existing geometry requires a narrowly justified distinction.

Preserve the correct movement topology for each tube.

Do not modify production gameplay.

Do not perform Git closeout, commit, or push.

## 2. Accepted baseline

Review the current implementation and:

`AI-Logs/Reports/2026-12-22-open-tube-rim-flipper-defense-correction-report.md`

`AI-Logs/Reports/2026-12-22-safe-exit-and-end-wave-super-zapper-report.md`

Consult other reports only when necessary.

### Manual acceptance

Neal has manually tested the adaptive Test Player through all 99 production levels.

Overall gameplay is excellent.

Recently accepted improvements include:

- Predictive Spiker interception.
- Complete-route safe exit planning.
- Spike clearing during exit.
- End-of-wave offensive Super Zapper.
- Existing Pulsar, Fuseball, Tanker, and Flipper targeting.

Neal completed Levels 1–99 and confirmed that safe exit routing and end-of-wave Super Zapper behavior worked correctly.

These accepted features are frozen.

Do not reopen them.

## 3. Neal's rim-Flipper observations

Neal has observed that the controller generally responds to rim Flippers with avoidance-first behavior on both enclosed and non-enclosed tubes.

### When Super Zapper is available

The Test Player tends to:

1. Detect rim Flippers.
2. Retreat or evade.
3. Continue avoiding rim enemies.
4. Become increasingly defensive.
5. Eventually use Super Zapper to clear them.

### When Super Zapper is unavailable

The controller has demonstrated that it can:

1. Shoot rim Flippers during lane transitions.
2. Move beneath flipping Flippers.
3. Survive close encounters.
4. Destroy multiple rim Flippers.
5. Completely clear the rim through ordinary combat.

Neal has directly observed successful ordinary rim combat.

The required capabilities therefore already exist.

### Required change

**Super Zapper availability must not determine whether the controller is willing to engage rim Flippers offensively.**

The controller should evaluate ordinary rim combat based on:

- Predicted interception.
- Movement safety.
- Shot availability.
- Threat urgency.
- Expected tactical benefit.

Do not assume that a charged Super Zapper makes avoidance preferable.

## 4. Investigate the shared decision path

Before implementation, inspect:

1. How rim Flippers are represented in target selection.
2. Whether they can become ordinary offensive targets.
3. When defensive behavior overrides offense.
4. Why retreat may be preferred over attacking.
5. How Super Zapper availability influences decisions.
6. How end-of-wave offensive Super Zapper interacts with rim enemies.
7. Whether offensive maneuvers are unnecessarily abandoned when a Flipper reaches the rim.

Identify the smallest justified correction.

Reuse the existing predictive targeting and complete-route planning architecture.

Do not create a second independent rim-combat controller.

Do not redesign production collision or movement.

## 5. Global offensive rim-Flipper targeting

When a rim Flipper exists, the controller should evaluate it as a potential offensive target.

The Flipper does not need to be immediately threatening the Blaster.

### Candidate evaluation

For each potential rim-Flipper attack, consider:

1. Current Blaster position.
2. Flipper position.
3. Predicted rim movement.
4. Source and destination lanes during a flip.
5. Time required to reach a firing position.
6. Player-shot availability.
7. Player-shot travel and collision timing.
8. Other rim enemies.
9. Enemy projectiles.
10. Fuseball rim barriers.
11. Pulsar destructive intervals.
12. Safe continuation after the attack.

Select a viable maneuver using the established tactical planning principles.

Do not require the Flipper to approach the Blaster before considering an attack.

## 6. Offensive firing maneuvers

The controller should evaluate:

### A. Hold and fire

If the Blaster is already positioned for a valid interception, consider holding position and firing.

Do not retreat merely because another lane is available.

### B. Move and fire

Preserve simultaneous movement and firing.

Use the existing production rule that creates the player shot from the pre-movement lane.

### C. Move toward an interception position

The controller may deliberately move toward a rim Flipper to establish a firing opportunity.

This is the central new offensive behavior.

Calculate whether the Blaster can reach the firing position safely and intercept the Flipper.

### D. Move beneath a flipping Flipper

Preserve the accepted timed-passage capability where supported by existing controller and production rules.

Use it when appropriate to:

- Escape danger.
- Reach a firing position.
- Continue an offensive maneuver.

Do not assume every movement beneath a flipping Flipper is safe.

### E. Brief reload waiting

Preserve bounded waiting for a shot when the predicted interception remains viable.

Do not wait indefinitely.

## 7. Complete-route rim-offense planning

Reuse the existing complete-route planning architecture.

A rim-Flipper maneuver should include:

- Target identity.
- Predicted interception.
- Destination firing lane.
- Planned movement route.
- Firing opportunity.
- Expected shot availability.
- Route safety.
- Safe continuation.

### Maneuver persistence

Once a valid offensive rim maneuver is selected:

- Continue executing it while safe.
- Avoid unnecessary target switching.
- Reevaluate when material threats appear.
- Abandon the maneuver if it becomes unsafe.
- Resume ordinary target selection after completion.

Do not introduce unbounded pursuit or repeated retargeting loops.

## 8. Respect tube topology

The strategy applies globally, but movement must follow each tube's actual geometry.

### Enclosed tubes

- Preserve continuous-rim movement.
- Preserve legal wrapping between adjacent end indices.
- Evaluate both movement directions.
- Do not introduce artificial endpoints.

### Open tubes

- Preserve distinct rim endpoints.
- Do not wrap across endpoints.
- Evaluate safe offensive routes within the playable lane range.
- Preserve legal timed movement beneath flipping Flippers.

### Shared requirement

Use existing production topology and collision rules.

Do not create separate enemy behavior models for each tube.

The offensive targeting objective is shared.

Route selection must respect actual geometry.

## 9. Offensive rim combat versus retreat

Retreat remains valid when necessary.

However, it should not automatically be the preferred response to every rim Flipper.

### Tactical evaluation

When rim Flippers are present:

1. Evaluate immediate survival requirements.
2. Identify viable offensive rim attacks.
3. Consider holding and firing.
4. Consider moving and firing.
5. Consider a safe interception route.
6. Consider timed passage beneath a flipping Flipper.
7. Retreat when offense is unsafe or tactically inferior.
8. Use Super Zapper when justified.

This is not a rigid action sequence.

Immediate collision avoidance must still override an unsafe attack.

The objective is to make ordinary offensive rim combat a normal tactical option.

## 10. Balance rim offense with below-rim offense

The controller is already extremely effective at destroying enemies before they reach the rim.

Preserve that strength.

Do not introduce endless rim-Flipper pursuit while other enemies accumulate inside the tube.

Evaluate rim-Flipper opportunities alongside existing targets.

Consider:

- Threat urgency.
- Interception feasibility.
- Movement safety.
- Expected tactical benefit.
- Existing target priorities.

A rim Flipper may deserve immediate attention because it threatens future movement or survival.

However, do not universally rank every rim Flipper above every below-rim enemy.

Do not retune unrelated enemy priorities.

## 11. Super Zapper interaction

Preserve both accepted Super Zapper uses.

### Emergency survival

Super Zapper remains available when ordinary movement and firing cannot provide a viable survival solution.

Do not delay a necessary emergency activation.

### End-of-wave offensive clearing

Preserve the accepted end-of-wave Super Zapper eligibility and tactical-value checks.

Do not disable or weaken this feature.

### New rim-offense requirement

**A charged Super Zapper must not automatically take precedence over a viable ordinary rim-Flipper attack.**

Before activating Super Zapper primarily to clear rim Flippers, evaluate whether ordinary rim combat provides a safe and effective alternative.

However, do not prohibit Super Zapper when:

- An immediate emergency exists.
- Ordinary combat is not viable.
- Rim congestion creates a serious threat.
- The accepted end-of-wave offensive criteria justify activation.

The objective is intelligent tactical selection, not unconditional charge conservation.

## 12. Preserve other accepted strategies

Do not modify:

- Predictive Spiker interception.
- Spiker shot budgets.
- Spiker targeting priority.
- Tanker targeting.
- Fuseball targeting.
- Fuseball rim safety.
- Pulsar targeting and timing.
- Tanker-released Pulsar anticipation.
- Safe exit-route planning.
- Spike clearing during exit.
- Enemy-entry completion detection.
- Production Super Zapper mechanics.
- Production enemy movement.
- Production collision.
- Level progression.

The new behavior should be limited to global rim-Flipper offensive target selection and its interaction with existing defensive decisions.

## 13. Focused automated validation

### Global rim targeting

Verify:

1. A non-threatening rim Flipper can become an offensive target.
2. The controller can move toward a valid interception position.
3. Holding and firing remains functional.
4. Movement-plus-Fire remains functional.
5. Legal timed passage beneath Flippers remains available.
6. Unsafe routes are rejected.
7. Shot capacity and reload rules are respected.
8. Valid attacks persist without unnecessary replanning.
9. Completed attacks release their targets.
10. Ordinary below-rim targeting resumes appropriately.

### Super Zapper availability

Test equivalent tactical states with Super Zapper available and unavailable.

Verify that a viable ordinary rim attack remains eligible in both.

Also verify:

1. Genuine emergencies still activate Super Zapper.
2. End-of-wave offensive Super Zapper remains functional.
3. No useful rim target causes unnecessary pursuit.
4. Dangerous rim congestion can justify Super Zapper.
5. The controller does not automatically retreat merely because Super Zapper is charged.

### Tube topology

Verify:

1. Open-tube endpoints.
2. Enclosed-tube wrapping.
3. Safe route selection in both directions.
4. Fuseball rim barriers.
5. Below-rim Fuseball passage.
6. Pulsar destructive intervals.
7. Enemy-projectile hazards.
8. Multiple rim Flippers.
9. Safe timed movement beneath Flippers.

### Regression protection

Run focused tests covering:

- Existing Levels 1–99 controller behavior.
- Flipper prediction.
- Tanker targeting.
- Fuseball targeting.
- Spiker interception.
- Pulsar timing and avoidance.
- Tanker-released Pulsar safety.
- Safe exit routing.
- End-of-wave Super Zapper.
- Emergency Super Zapper.
- Seed and speed options.
- Level 99 terminal behavior.

Avoid unrelated full solution suites.

## 14. Bounded automated gameplay

Run a small representative deterministic sample.

Include:

1. One enclosed-tube rim Flipper not immediately threatening the Blaster.
2. One open-tube rim Flipper not immediately threatening the Blaster.
3. A rim Flipper approaching the Blaster.
4. Two rim Flippers with a viable ordinary offensive solution.
5. A scenario where Super Zapper is available but ordinary combat is viable.
6. A genuine emergency requiring Super Zapper.
7. Representative open- and enclosed-tube campaign samples.

Use existing test infrastructure.

Where practical, compare equivalent scenarios with Super Zapper available and unavailable.

Record:

- Starting level or scenario.
- Seed.
- Tube topology.
- Rim-Flipper population.
- Super Zapper charges.
- Selected offensive or defensive action.
- Movement route.
- Shots fired.
- Rim Flippers destroyed.
- Super Zapper usage.
- Lives lost.
- Completion or timeout.

Use explicit tick and process-duration bounds.

Do not require zero deaths.

Do not require every campaign to complete all 99 levels.

Do not claim improved tactical effectiveness without supporting evidence.

Do not launch the interactive game.

Neal will perform manual acceptance.

## 15. Repository and scope protection

Inspect starting Git status.

Preserve unrelated tracked and untracked work.

Do not reset, clean, stash, delete, or overwrite unrelated files.

Do not stage, commit, or push.

Do not create another worktree.

Do not modify production gameplay.

Do not reopen completed Spiker, Pulsar, Fuseball, exit, or enemy-firing investigations.

Do not modify:

- Production Flipper movement.
- Production collision.
- Production firing.
- Enemy supply.
- Tube geometry.
- Recorded-input formats.
- MAME MCP.
- ROM/reference assets.

Do not treat unrelated files merely open in VS Code as task input.

No image or frame analysis is authorized.

Follow existing Windows-security and stall self-stop instructions.

All potentially long operations must have explicit time, tick, iteration, or process bounds.

Stop stalled operations rather than waiting indefinitely.

Do not report canceled, blocked, or timed-out commands as passed.

## 16. Build and verification

Run a fresh Release build.

Run:

`git diff --check`

Verify that changes are limited to:

- Global offensive rim-Flipper target selection.
- Reuse of existing predictive movement and firing.
- Necessary interaction with existing defensive decisions.
- Focused tests.
- Relevant development documentation.

Do not change production gameplay to make the Test Player more successful.

## 17. Documentation and reporting

Save this prompt under:

`AI-Logs/Prompts`

Create one concise paired implementation report under:

`AI-Logs/Reports`

Use matching descriptive date-prefixed filenames.

Do not rewrite historical reports.

Document:

1. Files changed.
2. Existing rim-Flipper decision behavior.
3. Root cause of avoidance-first selection, if established.
4. Global offensive rim-target selection.
5. Predictive interception and route planning.
6. Open- and enclosed-tube handling.
7. Interaction with immediate defense.
8. Super Zapper availability behavior.
9. Preservation of end-of-wave Super Zapper.
10. Focused test results.
11. Bounded gameplay results.
12. Release build result.
13. Remaining limitations.

Clearly distinguish implementation facts from Neal's manual observations and hypotheses.

Mark:

**MANUAL ACCEPTANCE: PENDING for global offensive rim-Flipper targeting.**

The existing Levels 1–99 controller remains the accepted regression baseline outside this focused change.

## 18. Manual launch commands

Provide verified PowerShell commands using the repository's actual project path.

Include representative enclosed and open tubes.

Examples:

### Enclosed tube, Level 1

`dotnet run --project src\Tempest.Game -- --visible-test-player --level 1`

### Open tube, Level 40

`dotnet run --project src\Tempest.Game -- --visible-test-player --level 40`

### Open tube, Level 41 at half speed

`dotnet run --project src\Tempest.Game -- --visible-test-player --level 41 --speed 0.5`

### Higher-level enclosed tube

Select an appropriate production level based on actual tube topology and provide the correct command.

Do not launch the interactive game.

Neal will evaluate the correction visually.

## 19. Completion criteria

The candidate is ready for manual acceptance when:

1. Rim Flippers can become deliberate offensive targets on all tube shapes.
2. A rim Flipper need not be an immediate collision threat to be targeted.
3. The controller can move toward a safe interception position.
4. Hold-and-fire remains functional.
5. Movement-plus-Fire remains functional.
6. Timed passage beneath Flippers remains safe.
7. Open-tube endpoints are respected.
8. Enclosed-tube wrapping remains correct.
9. Unsafe routes are rejected.
10. Viable ordinary rim attacks remain available when Super Zapper is charged.
11. Repeated unnecessary retreat is reduced in focused scenarios.
12. Emergency Super Zapper remains functional.
13. End-of-wave offensive Super Zapper remains functional.
14. Below-rim offensive targeting remains effective.
15. Production gameplay remains unchanged.
16. Accepted Spiker, Fuseball, Pulsar, Tanker, and exit strategies remain intact.
17. Focused automated tests pass.
18. Bounded gameplay results are reported accurately.
19. Release build succeeds.
20. Unrelated worktree contents remain preserved.
21. The implementation report is complete.

Do not perform Git closeout.

Do not introduce unrelated strategy improvements.

Stop after implementation, focused validation, and reporting.

Neal will determine whether global offensive rim-Flipper targeting is acceptable through visible manual testing.

TEMPEST-END-GLOBAL-OFFENSIVE-RIM-FLIPPER-TARGETING
# Tempest C#: Execute Validated Ordinary Survival Actions

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete user-provided token beginning with `TEMPEST-END-` appears on a line by itself and contains only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not appended agent context.

If the token is missing, incomplete, duplicated, or malformed, stop before any project or repository action and explain why.

## 1. Objective

Implement one narrowly scoped integration correction to the predictive last-resort Super Zapper candidate.

**When the predictive evaluator identifies a concrete survivable ordinary action, and the ordinary controller's proposed action is unsafe, execute the validated survival action instead.**

The existing evaluator currently uses ordinary survivability primarily as a reason to withhold Super Zapper.

The subsequent ordinary controller may select a different action, including one that leads to death.

Correct that disconnect.

Do not change production gameplay.

Do not broaden Super Zapper activation.

Do not redesign the adaptive controller.

Do not perform Git closeout, commit, or push.

## 2. Investigation authority

Read:

`AI-Logs/Reports/2026-12-24-last-resort-zapper-decision-investigation-report.md`

Consult the preceding predictive last-resort Super Zapper implementation report only where necessary.

The read-only investigation reproduced two deterministic deaths and established the relevant decision mismatch.

### Seed 85

- Fatal level: 66.
- Fatal global tick: 91701.
- Fatal actor: original rim Fuseball in Lane 12.
- Two Super Zapper charges available.
- Evaluator identified a survivable ordinary firing action.
- Ordinary controller issued no Fire.
- An earlier safe movement route also differed from the executed movement.

### Seed 93

- Fatal level: 73.
- Fatal global tick: 102886.
- Fatal actor: original Pulsar in Lane 8.
- Two Super Zapper charges available.
- At tick 102881, the evaluator identified a safe route beginning Lane 8 → Lane 7 → Lane 6.
- The ordinary controller instead held Lane 8.
- By tick 102882, the ordinary route had become unavailable.
- Super Zapper could no longer destroy the fatal Pulsar before collision.

**The correction is ordinary-action integration, not earlier or more aggressive Zapper activation.**

## 3. Accepted behavior

The adaptive Test Player has already passed final manual acceptance.

Preserve:

- Predictive Tanker targeting.
- Offensive Flipper and rim-Flipper targeting.
- Rim-Flipper final-step safety.
- Fuseball targeting and safety.
- Spiker interception.
- Pulsar avoidance.
- Tanker-released Pulsar anticipation.
- Complete-route movement planning.
- Enemy-projectile defense.
- Safe exits.
- Existing offensive Super Zapper policy.
- Existing emergency Super Zapper policy.
- Predictive last-resort Super Zapper eligibility.
- Deterministic seeds.
- Three starting lives by default.
- `--lives N`.
- Continuous visible gameplay.
- Recording and playback.
- Bounded headless execution.

Do not introduce new targeting priorities or enemy-specific behavior.

## 4. Use current active source

Use the current working source, including existing uncommitted changes.

Do not substitute an archived commit or clean Git export.

Do not create another worktree.

Do not investigate unrelated modified files.

Do not reset, clean, stash, or reconcile the worktree.

Preserve unrelated tracked and untracked contents.

Inspect only the relevant controller decision flow, survivability evaluator, and focused tests.

## 5. Identify the integration boundary

Locate the exact point where:

1. The predictive evaluator identifies an ordinary survivable sequence.
2. That result suppresses Super Zapper.
3. The ordinary controller independently selects movement and firing.
4. The selected action may differ from the evaluator's survivable first action.

Implement the smallest justified correction.

Avoid creating a second movement planner.

Reuse the existing survivability evaluation and controller action representation.

## 6. Preserve the validated first action

When the evaluator identifies a survivable ordinary sequence, retain the action required for the next simulation update.

Include:

- Current evaluation snapshot or equivalent validity information.
- Starting lane.
- Intended next lane.
- Required movement input.
- Required Fire input.
- Relevant timing.
- Threats that justify the override.

Do not retain an entire predicted route as a persistent commitment.

Only the next validated action should be authoritative.

Reevaluate on subsequent updates using current observable state.

Do not use future RNG outcomes.

## 7. Override only unsafe ordinary decisions

The new integration must not replace routine controller behavior merely because the evaluator found another safe route.

### Required behavior

1. Let the existing ordinary controller propose its normal action.
2. Evaluate whether that proposed action is survivable under the relevant imminent threats.
3. If the proposed action is safe, preserve it.
4. If the proposed action is unsafe and a validated ordinary survival action exists, execute the survival action.
5. If no ordinary action survives, retain the existing last-resort Super Zapper evaluation.
6. If Super Zapper cannot prevent death, do not waste a charge.

### Critical restriction

**Do not replace safe offensive movement with unnecessary defensive movement.**

A safe ordinary target pursuit remains valid.

The override should occur only when a credible imminent lethal threat makes the proposed action unsafe.

## 8. Movement execution

Ensure that the validated next movement is:

- Legal for the current tube.
- Reachable during the next update.
- Consistent with actual Blaster movement timing.
- Safe through any intermediate lane transition.
- Valid for open and enclosed tubes.
- Compatible with existing movement controls.

Do not assume that a safe destination makes the entire route safe.

If the evaluator's proposed movement cannot be expressed through the actual input system, do not fabricate an equivalent action.

Report the limitation if it cannot be resolved within this narrow scope.

## 9. Firing execution

If the survivable ordinary action requires Fire, ensure Fire is actually issued when:

- Reload permits it.
- Shot capacity permits it.
- The predicted shot can intercept the relevant threat.
- Existing shots do not already provide the necessary protection.
- The firing action is valid for the current lane and update.

Do not treat a hypothetical shot as protection unless it can actually be issued.

Preserve simultaneous movement and firing when required.

Do not change production firing mechanics.

## 10. Avoid stale evaluation results

The survival action must correspond to the current decision state.

If the game state changes before execution:

- Reevaluate the relevant threats.
- Reject stale movement or firing assumptions.
- Preserve existing immediate defensive priorities.
- Do not blindly execute an outdated route.

Use existing state/version/tick information where practical.

Avoid introducing a new persistent controller mode.

## 11. Preserve last-resort Super Zapper behavior

Super Zapper must remain a last-resort defensive mechanism.

Do not change:

- Activation thresholds.
- Charge consumption.
- Target eligibility.
- Destruction delays.
- Production source order.
- Offensive Zapper policy.
- Emergency Zapper policy.

The new integration should make ordinary survival actions reliable.

It must not make Super Zapper more aggressive.

If no survivable ordinary action exists, the existing last-resort evaluation remains responsible for determining whether Zapper can help.

## 12. Focused automated tests

### Ordinary action integration

Verify:

1. A safe ordinary proposed action remains unchanged.
2. An unsafe proposed movement is replaced by a validated safe movement.
3. An unsafe no-Fire decision is replaced by required Fire.
4. Combined movement and Fire are preserved when necessary.
5. A validated safe route is not discarded.
6. Only the next action is retained.
7. Subsequent updates reevaluate safety.
8. Stale action results are rejected.
9. Open-tube boundaries remain correct.
10. Existing defensive priorities remain intact.

### Super Zapper safeguards

Verify:

1. Super Zapper remains suppressed when an executable ordinary survival action exists.
2. No unnecessary Zapper activation is introduced.
3. Existing offensive Zapper behavior remains unchanged.
4. Existing emergency Zapper behavior remains unchanged.
5. Pending Zapper timers remain respected.
6. Existing projectiles are not assumed destroyed.
7. No charge is consumed merely because several enemies are nearby.
8. Super Zapper remains available when no ordinary survival action exists.

### Regression protection

Run focused tests covering:

- Rim-Flipper final-step safety.
- Fuseball rim safety.
- Pulsar avoidance.
- Enemy-projectile defense.
- Complete-route movement.
- Tanker targeting.
- Super Zapper timing.
- Headless deterministic execution.

Avoid unrelated full solution suites.

## 13. Deterministic acceptance tests

### Seed 85

Start from Level 1 with:

- Decimal seed 85.
- Three starting lives.
- Normal damage.
- Invincibility disabled.

Inspect the Level 66 encounter around tick 91700.

Verify:

1. The evaluator identifies the relevant ordinary survival action.
2. The controller executes the validated movement or firing action.
3. The previous evaluator/controller mismatch is eliminated.
4. Super Zapper is not consumed unnecessarily.
5. The actual death outcome is recorded.

### Seed 93

Start from Level 1 with the same configuration, using seed 93.

Inspect the Level 73 encounter around tick 102881.

Verify:

1. The evaluator identifies the survivable movement sequence.
2. The controller executes the first validated movement.
3. The action is reevaluated on subsequent updates.
4. The controller does not remain stationary when that action is predicted fatal.
5. Super Zapper remains a last resort.
6. The actual death outcome is recorded.

### Important

Do not require the corrected controller to reproduce identical later gameplay trajectories.

Changing an earlier movement or firing decision can alter subsequent gameplay.

Do not claim that a death was prevented merely because the original fatal encounter no longer occurs at the same tick.

Report actual survival, new deaths, and campaign progression.

## 14. Bounded campaign comparison

Use the accepted active-source controller as the baseline.

Compare baseline and candidate behavior under identical initial conditions.

At minimum, run seeds 85 and 93.

Record:

- Whether the original fatal situation occurred.
- Actual executed survival action.
- Death count.
- Highest level reached.
- Campaign completion.
- Super Zapper activations.
- Charges consumed.
- Simulation updates.
- Execution duration.

If these focused cases pass, a small additional representative regression sample may be used.

Do not run another broad seed sweep.

Do not rerun the entire 25-death discovery experiment.

Preserve existing per-level and process-duration bounds.

## 15. Repository protection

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

## 16. Build and verification

Run a fresh Release build.

Run:

`git diff --check`

Verify that implementation changes are limited to:

- Ordinary-action integration with the existing survivability evaluator.
- Narrowly necessary controller state or read-only interfaces.
- Focused regression tests.
- Relevant development documentation.

Do not modify production gameplay.

Do not change the accepted controller's general offensive strategy.

## 17. Documentation and reporting

Save this prompt under:

`AI-Logs/Prompts`

Create one concise paired implementation report under:

`AI-Logs/Reports`

Use matching descriptive date-prefixed filenames.

Do not rewrite historical reports.

Document:

1. Files changed.
2. Exact evaluator/controller integration boundary.
3. How validated ordinary actions are preserved.
4. How unsafe proposed actions are detected.
5. How movement and firing are executed.
6. How stale evaluations are prevented.
7. How Super Zapper remains last resort.
8. Focused test results.
9. Seed 85 comparison.
10. Seed 93 comparison.
11. Deaths prevented or introduced, with evidence.
12. Super Zapper usage changes.
13. Release build result.
14. Remaining limitations.

Clearly distinguish actual deterministic observations from inferred improvements.

Mark:

**MANUAL ACCEPTANCE: PENDING for ordinary survival-action integration.**

The previously accepted adaptive controller remains the baseline outside this correction.

## 18. Manual launch commands

Provide verified PowerShell commands using the actual project path.

Include:

### Seed 85

`dotnet run --project src\Tempest.Game -- --visible-test-player --test-player-seed 85`

### Seed 93

`dotnet run --project src\Tempest.Game -- --visible-test-player --test-player-seed 93`

### Half-speed observation

`dotnet run --project src\Tempest.Game -- --visible-test-player --test-player-seed 93 --speed 0.5`

Do not launch the interactive game.

Neal will perform manual acceptance.

## 19. Completion criteria

The candidate is ready for manual acceptance when:

1. The evaluator's validated ordinary action can be executed.
2. Safe ordinary controller decisions remain unchanged.
3. Unsafe ordinary decisions are replaced by validated survival actions.
4. Movement and firing timing remain correct.
5. Only the current next action is authoritative.
6. Stale evaluations are not executed.
7. Super Zapper remains last resort.
8. Existing offensive and emergency Zapper policies remain unchanged.
9. Seeds 85 and 93 receive focused deterministic validation.
10. No production gameplay changes occur.
11. Focused automated tests pass.
12. Release build succeeds.
13. Unrelated worktree contents remain preserved.
14. The implementation report is complete.

Do not perform Git closeout.

Do not introduce additional controller improvements.

Stop after focused implementation, bounded validation, and reporting.

Neal will determine final manual acceptance.

TEMPEST-END-VALIDATED-ORDINARY-SURVIVAL-ACTION-INTEGRATION
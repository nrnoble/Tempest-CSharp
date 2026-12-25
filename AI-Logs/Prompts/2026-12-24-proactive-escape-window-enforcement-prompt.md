# Tempest C#: Proactive Escape-Window Enforcement

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete user-provided token beginning with `TEMPEST-END-` appears on a line by itself and contains only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not appended agent context.

If the token is missing, incomplete, duplicated, or malformed, stop before any project or repository action and explain why.

## 1. Objective

Implement one narrowly scoped improvement to the adaptive Test Player:

**Proactive escape-window enforcement.**

When the controller's proposed ordinary action would allow an existing safe escape route to become unavailable, execute the first validated movement step before the escape opportunity closes.

The correction must:

1. Use existing production-derived threat information.
2. Reuse the existing 60-update survivability evaluator.
3. Preserve ordinary offensive decisions whenever they remain safe.
4. Override only when delaying movement would eliminate the last survivable ordinary route.
5. Execute only the next validated movement action.
6. Reevaluate on the following simulation update.
7. Resume normal offensive gameplay immediately when safe.

Do not introduce passive defensive behavior.

Do not change Super Zapper activation criteria.

Do not modify production gameplay.

Do not perform Git closeout, commit, or push.

## 2. Investigation authority

Read:

`AI-Logs/Reports/2026-12-24-seed-1-level-72-tactical-death-investigation-report.md`

Consult the preceding ordinary survival-action implementation report only where necessary.

The investigation reproduced the following:

- Decimal seed: 1.
- Level: 72.
- Fatal global tick: 102089.
- Fatal actor: Tanker-released Pulsar in Lane 0.
- Two Super Zapper charges available.
- Super Zapper activated too late to prevent the fatal collision.

### Confirmed tactical sequence

A Pulsar-carrying Tanker entered Lane 0 of an open tube.

The controller pursued a Spike in that lane and fired several shots.

As the Tanker climbed above the Spike, existing Blaster shots became capable of destroying it.

A rim Fuseball approaching Lane 2 progressively restricted the available escape route.

The Tanker was eventually destroyed by an existing Blaster shot, releasing Pulsars into Lanes 0 and 1 during an active destructive pulse.

The Blaster remained in Lane 0 and died.

### Critical finding

At global tick 102062:

- Remaining in Lane 0 was predicted unsafe.
- The existing 60-update evaluator identified Lane 1 as the required first escape step.
- Moving from Lane 0 to Lane 1 was still survivable.
- The ordinary controller did not execute that movement.
- The existing 14-update imminent-threat gate had not activated.

At tick 102063, the existing evaluator no longer found a survivable ordinary route.

A bounded experimental branch changed only the movement input at tick 102062.

The controller moved from Lane 0 to Lane 1, subsequently continued through Lanes 2 and 3, and survived beyond the original fatal event without using Super Zapper.

This establishes a concrete missed escape opportunity.

Do not hardcode the seed, level, lanes, or ticks.

## 3. Accepted baseline

The current adaptive Test Player is highly effective and has passed extensive manual testing.

Recent regression validation established:

- All 33 previously fatal seeds completed Levels 1–96 without deaths.
- All 35 historical deaths disappeared.
- Offensive gameplay remained active and effective.
- One additional death occurred on seed 1, Level 72.
- Neal manually confirmed that the earlier ordinary survival-action correction did not meaningfully weaken offensive behavior.

Preserve:

- Aggressive Tanker targeting.
- Aggressive Flipper and rim-Flipper targeting.
- Fuseball targeting.
- Spiker interception.
- Pulsar targeting and avoidance.
- Complete-route movement planning.
- Existing validated ordinary survival actions.
- Enemy-projectile defense.
- Safe exits.
- Offensive and emergency Super Zapper policies.
- Predictive last-resort Super Zapper evaluation.
- Deterministic seeds.
- Three starting lives by default.
- `--lives N`.
- Continuous visible gameplay.
- Recording and playback.
- Bounded headless execution.

Do not reopen accepted targeting or gameplay milestones.

## 4. Fundamental design requirement

**Aggressive offense remains the default.**

The controller should not retreat merely because a future hazard is possible.

It should intervene only when the available evidence establishes that delaying a necessary ordinary movement will eliminate a survivable escape opportunity.

Distinguish:

### Ordinary distant danger

A hazard may develop later, but the controller can safely continue attacking and still escape afterward.

Preserve the offensive action.

### Closing escape opportunity

The controller's current proposed action would cause an existing survivable route to become unavailable before the threat can be resolved.

Execute the required escape step.

### Already unavoidable situation

No ordinary movement or firing sequence survives.

Preserve the existing last-resort Super Zapper evaluation.

Do not invent a new defensive mode.

## 5. Use current active source

Use the current working source, including existing uncommitted changes.

Do not substitute:

- An archived commit.
- A clean Git export.
- A separate worktree.
- A historical executable.
- Stale compiled artifacts.

Do not investigate unrelated uncommitted changes.

Do not reset, clean, stash, or reconcile the worktree.

Inspect only the relevant adaptive controller, survivability evaluator, and focused tests.

Preserve unrelated tracked and untracked contents.

## 6. Identify the existing decision boundary

Inspect the interaction between:

- The 14-update credible imminent-threat gate.
- The 60-update ordinary survivability evaluator.
- The existing validated ordinary-action integration.
- The ordinary offensive action proposal.
- The final player input.

Determine the smallest correction that allows an already validated escape route to become actionable before the short-range imminent-threat gate activates.

Do not simply remove the 14-update gate.

Do not expand all defensive decisions to a 60-update emergency horizon.

Do not create a second route planner.

Reuse existing evaluation results and movement conversion.

## 7. Detect a closing escape window

The controller should consider proactive movement only when:

1. A credible future lethal situation is represented by observable production state.
2. The current proposed action is predicted to lead to an unavoidable collision within the existing bounded evaluation.
3. A concrete ordinary survival route currently exists.
4. The first step of that route is legal and executable now.
5. Delaying the first step would cause the route to become unavailable before the threat can be resolved.
6. The evidence is sufficiently deterministic to justify intervention.

### Required distinction

A proposed action being less safe than another action is not sufficient.

A distant hazard being visible is not sufficient.

A safe alternative route merely existing is not sufficient.

**The controller must establish that the escape opportunity is closing and that movement is required now.**

Use existing movement, collision, firing, and threat-prediction mechanics.

Do not inspect future RNG outcomes.

Do not introduce arbitrary danger scores.

## 8. Determine whether waiting remains safe

Evaluate whether the ordinary controller can safely continue its proposed action for the next update without losing the ability to escape.

Where practical, compare:

- The survivable route available now.
- The route remaining after the proposed next action.
- The timing of the predicted lethal boundary.
- The legal movement time required to escape.
- Existing ordinary firing opportunities.
- Other simultaneous threats.

Do not assume that waiting is unsafe merely because the predicted route changes.

If the current action remains survivable and an escape opportunity will still exist, preserve offense.

If the proposed action closes the last viable escape opportunity, execute the validated movement step.

If the evaluator cannot establish the distinction reliably, preserve existing behavior and report the limitation rather than adding a broad defensive override.

## 9. Execute only the required first movement

When proactive escape is justified:

1. Use the first movement step from the validated ordinary survival route.
2. Verify that the step is legal for the current tube.
3. Verify that the step is executable during the current update.
4. Preserve any compatible ordinary Fire action when safe.
5. Execute the movement through the existing player-input mechanism.
6. Discard the predicted route after the current decision.
7. Reevaluate using fresh production state on the next update.

Do not create a persistent retreat strategy.

Do not commit to the entire predicted route.

Do not suppress safe offensive firing unnecessarily.

Do not alter existing movement timing.

## 10. Preserve offensive targeting

The controller should continue targeting:

- Tankers.
- Flippers.
- Fuseballs.
- Pulsars.
- Spikers.
- Spikes and other established targets.

Do not lower Tanker priority.

Do not lower Spike priority.

Do not introduce special treatment for boundary Tankers.

Do not introduce a rule that avoids destroying Pulsar-carrying Tankers.

Do not delay attacks merely because cargo might become dangerous.

The correction concerns **when an existing safe escape movement must occur**, not which enemies should be attacked.

A temporary movement interruption is acceptable when required for survival.

Once the threat clears, ordinary aggressive targeting should resume immediately.

## 11. Preserve Super Zapper behavior

Super Zapper must remain a last-resort survival mechanism.

Do not change:

- Activation timing.
- Charge consumption.
- Target eligibility.
- Destruction delays.
- Production source order.
- Offensive Zapper policy.
- Emergency Zapper policy.
- Predictive last-resort eligibility.

The seed 1 experimental escape succeeded without Super Zapper.

The new correction should therefore prefer the validated ordinary movement when it remains available.

Do not activate Super Zapper merely because a Tanker might reach the rim or release Pulsars.

## 12. Generalization requirements

The implementation must not depend on:

- Seed 1.
- Level 72.
- Lane 0.
- A particular Tanker identity.
- A particular Fuseball identity.
- Global tick 102062.
- Specific historical death records.

The same decision rule must apply wherever the existing production-derived survivability evaluation establishes a closing escape opportunity.

Use scenario-based tests rather than seed-specific controller conditions.

Do not introduce a new enemy behavior class or lifecycle mode.

## 13. Focused automated tests

### Closing escape opportunity

Verify:

1. A safe route exists now.
2. Waiting would close that route.
3. The controller executes the required first movement.
4. The movement occurs before the escape boundary closes.
5. Subsequent updates reevaluate safety.
6. Normal offensive behavior resumes afterward.

### Preserve offense

Verify:

1. A distant hazard does not automatically trigger retreat.
2. A safe offensive action remains unchanged.
3. A route that remains available after waiting does not trigger proactive movement.
4. A visible Tanker does not automatically trigger retreat.
5. A possible future cargo release does not automatically trigger retreat.
6. Ordinary firing continues when compatible with safe movement.
7. No persistent defensive camping is introduced.

### Safety

Verify:

1. Open-tube endpoint movement.
2. Enclosed-tube movement.
3. Intermediate lane safety.
4. Rim Fuseball restrictions.
5. Pulsar destructive-phase timing.
6. Rim-Flipper threats.
7. Enemy-projectile pressure.
8. Multiple simultaneous threats.
9. No ordinary route available.
10. Existing Super Zapper fallback remains intact.

### Regression protection

Run focused tests covering:

- Existing validated ordinary-action integration.
- Rim-Flipper final-step safety.
- Fuseball rim safety.
- Pulsar avoidance.
- Complete-route movement.
- Enemy-projectile defense.
- Tanker targeting.
- Super Zapper behavior.
- Bounded headless execution.

Avoid unrelated full solution suites.

## 14. Seed 1 deterministic validation

Reproduce the campaign using:

- Starting level: 1.
- Decimal seed: 1.
- Starting lives: 3.
- Normal damage.
- Invincibility disabled.

Preserve natural level progression and RNG continuity.

Do not start directly at Level 72.

### Required decision validation

Inspect the relevant decision around global tick 102062.

Verify:

1. The existing evaluator identifies a survivable route.
2. The proposed ordinary action would close the escape opportunity.
3. The proactive correction selects the validated first movement.
4. The actual input executes that movement.
5. Subsequent updates reevaluate the situation.
6. Super Zapper is not consumed unnecessarily.
7. Normal offensive gameplay resumes.

### Campaign outcome

Run a bounded campaign through Level 96.

Record:

- Whether the original fatal event is avoided.
- Any new deaths.
- Campaign completion.
- Simulation updates.
- Offensive Fire decisions.
- Target switches.
- Lane transitions.
- Defensive movement decisions.
- Offensive and emergency Zapper activations.

Do not require exact later gameplay trajectories to match the baseline.

Do not claim success solely because the original fatal tick no longer contains a death.

## 15. Historical regression validation

The previous validation established 33 historically fatal seeds that completed Levels 1–96 without deaths under the current candidate.

Preserve that result.

After focused seed 1 validation, run a bounded regression using those 33 seeds.

Each campaign must:

- Start at Level 1.
- Use its original decimal seed.
- Use three starting lives.
- Preserve normal damage.
- Continue naturally through Level 96.
- Maintain RNG continuity.

Do not start directly at historical fatal levels.

### Required comparison

Record:

- Death count.
- Campaign completion.
- Simulation updates.
- Offensive Fire decisions.
- Target switches.
- Lane transitions.
- Emergency and offensive Zapper activations.

The objective is to verify that the new correction does not reintroduce historical deaths or materially weaken offense.

Do not require exact score or tick matching.

## 16. Previously successful seed protection

Include the ten previously successful regression seeds from the last validation.

Pay particular attention to seed 1, which is now the focused correction target.

The remaining successful seeds should continue completing Level 96 without deaths where practical.

Do not automatically classify every changed trajectory as a regression.

Report actual new deaths and meaningful offensive changes.

## 17. Execution bounds

Use existing bounded headless infrastructure.

Preserve:

- Per-level simulation limits.
- Campaign limits.
- Explicit process-duration timeouts.
- Normal damage.
- Three starting lives.

Set a maximum total task wall-clock budget of 30 minutes.

This includes:

- Implementation.
- Focused validation.
- Deterministic campaigns.
- Reporting.

Use an absolute monotonic deadline.

Reserve time for final reporting.

If the deadline prevents completion of the full regression sample:

- Preserve completed results.
- Identify untested seeds.
- Mark validation PARTIAL.
- Do not claim full coverage.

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

- Proactive escape-window integration.
- Narrowly necessary controller state or read-only interfaces.
- Focused regression tests.
- Relevant development documentation.

Do not modify production gameplay.

Do not change general offensive target priorities.

## 20. Documentation and reporting

Save this prompt under:

`AI-Logs/Prompts`

Create one concise paired implementation report under:

`AI-Logs/Reports`

Use matching descriptive date-prefixed filenames.

Do not rewrite historical reports.

Document:

1. Files changed.
2. Exact escape-window decision condition.
3. Relationship between the 14-update and 60-update evaluations.
4. How waiting is determined to close the escape route.
5. How the first validated movement is executed.
6. How offensive behavior is preserved.
7. How Super Zapper remains last resort.
8. Focused test results.
9. Seed 1 decision and campaign results.
10. Historical regression results.
11. Previously successful seed results.
12. Offensive activity comparisons.
13. Super Zapper usage comparisons.
14. Release build result.
15. Remaining limitations.

Clearly distinguish actual deterministic observations from inferred improvements.

Mark:

**MANUAL ACCEPTANCE: PENDING for proactive escape-window enforcement.**

The previously accepted adaptive controller remains the baseline outside this correction.

## 21. Manual launch commands

Provide verified PowerShell commands using the actual project path.

Include:

### Seed 1

`dotnet run --project src\Tempest.Game -- --visible-test-player --test-player-seed 1`

### Seed 1 at half speed

`dotnet run --project src\Tempest.Game -- --visible-test-player --test-player-seed 1 --speed 0.5`

Do not launch the interactive game.

Neal will perform manual acceptance.

## 22. Completion criteria

The candidate is ready for manual acceptance when:

1. The controller recognizes a closing escape opportunity.
2. It executes the required first movement before the route closes.
3. Distant hazards do not cause unnecessary retreat.
4. Safe offensive decisions remain unchanged.
5. Normal offensive behavior resumes immediately after the defensive action.
6. Super Zapper remains last resort.
7. No seed-specific or level-specific rules are introduced.
8. Seed 1 receives focused deterministic validation.
9. Historical death-seed regressions remain protected.
10. Previously successful seeds remain protected.
11. Production gameplay remains unchanged.
12. Focused automated tests pass.
13. Release build succeeds.
14. Unrelated worktree contents remain preserved.
15. The implementation report is complete.

Do not perform Git closeout.

Do not introduce additional controller improvements.

Stop after focused implementation, bounded validation, and reporting.

Neal will determine final manual acceptance.

TEMPEST-END-PROACTIVE-ESCAPE-WINDOW-ENFORCEMENT
# Tempest C#: Adaptive Test Player Safe Exit Routes and End-of-Wave Super Zapper

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete user-provided completion token beginning with `TEMPEST-END-` appears on a line by itself.

The token may contain only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not appended agent context.

If exactly one valid complete token cannot be identified, stop before any project or repository action and explain why.

## 1. Objective

Implement two narrowly scoped improvements to the development-only adaptive Test Player:

1. Prevent avoidable Spike collisions while moving toward a selected exit lane.
2. Permit useful offensive Super Zapper activation after all enemy-entry obligations have been resolved.

Both improvements must apply globally across production Levels 1–99.

Preserve the accepted targeting, movement, and defensive strategies outside these requirements.

Do not modify production gameplay mechanics.

Do not perform Git closeout, commit, or push.

## 2. Accepted baseline

Review the current implementation and:

`AI-Logs/Reports/2026-12-22-predictive-spiker-interception-refinement-report.md`

Consult earlier Test Player reports only when necessary.

### Manual acceptance

Neal has manually tested the complete Levels 1–99 Test Player.

He reports:

- Levels 65–99 played extremely well.
- Levels 1–99 played extremely well.
- Each observed campaign had only two deaths.
- The controller recovered from several extremely difficult situations.
- Overall targeting and movement remain excellent.

The predictive Spiker interception refinement has also passed Neal's manual testing.

It noticeably improved Spiker destruction.

**No further Spiker targeting work is authorized.**

Preserve:

- Predictive Flipper targeting.
- Tanker targeting.
- Precise Fuseball targeting.
- Fuseball rim-occupancy safety.
- Predictive Spiker interception.
- Global Spiker firing-plan execution.
- Ascending-only Spiker targeting.
- Pulsar timing and avoidance.
- Tanker-released Pulsar anticipation.
- Complete-route offensive planning.
- Decisive movement.
- Projectile-aware firing.
- Open-tube rim-Flipper defense.
- Existing emergency Super Zapper behavior.

The accepted Levels 1–99 controller is the regression baseline.

## 3. Problem A: Unsafe Spike crossing during tube exit

Neal has observed two deaths during tube exit.

In these situations:

1. The Test Player selected an otherwise desirable exit lane.
2. A taller Spike occupied a lane between the Blaster and that destination.
3. The Blaster attempted to cross the Spike lane.
4. The Blaster collided with the Spike and died.

The existing exit-lane selection is generally effective.

The requested correction concerns **the safety of the complete route to the exit lane**, not a redesign of exit-lane preferences.

### Primary requirement

**The Test Player must select an exit lane that it can reach safely.**

The exit lane does not need to be mathematically optimal.

A reachable, safe exit lane is preferable to a theoretically better lane requiring a lethal Spike crossing.

## 4. Verify production exit and Spike behavior

Before implementing the correction, inspect the existing production code for:

- ExitDelay and ExitZoom behavior.
- Blaster movement during exit.
- Spike collision during exit.
- Spike height and shortening.
- Player-shot interaction with Spikes.
- Shot travel time.
- Blaster depth during exit.
- Existing Test Player exit-lane selection.
- Existing exit-phase firing behavior.

Determine exactly when Spike crossing becomes dangerous.

Use actual production collision and movement rules.

Do not introduce arbitrary Spike-height thresholds.

Do not modify production exit mechanics.

### Evidence requirement

Distinguish:

- Confirmed production behavior.
- Existing controller behavior.
- Neal's manual observations.
- Any remaining uncertainty.

Do not assume that every Spike lane is dangerous throughout the entire exit.

Evaluate collision at the relevant future simulation tick.

## 5. Complete-route exit planning

Extend the existing exit planner to evaluate the full movement route.

For each candidate exit lane, consider:

1. Current Blaster lane.
2. Candidate destination.
3. Every intermediate lane.
4. Legal movement direction.
5. Open-tube endpoints or closed-tube wrapping.
6. Time required to cross each lane.
7. Blaster depth at each crossing.
8. Spike height at the relevant time.
9. Existing player shots that may shorten Spikes.
10. Additional shots needed for safe passage.
11. Time available before the exit maneuver completes.

### Required behavior

Reject an exit route if the Blaster would collide with a Spike and cannot establish safe clearance before crossing.

Do not evaluate only the destination lane.

Do not assume that the shortest route is safest.

Do not choose a dangerous route merely because it leads to a preferred exit lane.

### Preserve existing exit behavior

When the existing preferred exit lane is reachable safely, continue using it.

Only select an alternative when route safety requires it.

Do not unnecessarily change accepted exit positioning or timing.

## 6. Spike clearing during exit

The Test Player may need to shorten a Spike before crossing its lane.

Use the existing ordinary Blaster firing mechanism.

### Required calculation

When a candidate route contains a dangerous Spike:

1. Determine the Spike's current height.
2. Determine the expected Blaster depth when crossing.
3. Calculate the clearance required under production collision rules.
4. Account for existing player shots in flight.
5. Calculate any additional shots needed.
6. Account for shot travel time and reload availability.
7. Determine whether sufficient clearance can be achieved before crossing.

### Execution

If the route can be made safe:

- Fire the necessary shots.
- Preserve a safe position while clearance is being established.
- Cross only when the predicted state satisfies the actual collision rules.
- Continue toward the selected exit lane.

If sufficient clearance cannot be established:

- Do not cross.
- Choose another viable exit route when available.

### Important restriction

Do not assume that firing automatically makes a Spike safe.

Do not repeatedly fire without a calculated purpose.

Do not modify Spike growth, shortening, collision, or production firing behavior.

## 7. Exit-route persistence and replanning

Preserve the existing complete-route planning principles.

Once a viable exit route is selected:

- Continue executing it while safe.
- Avoid unnecessary target-lane changes.
- Reevaluate when a material hazard changes.
- Replan when the route becomes unsafe.
- Preserve legal one-lane-per-tick movement when available.

Do not introduce a broad new planning framework.

If no currently viable exit route exists, choose a safe holding or Spike-clearing action rather than knowingly crossing a lethal lane.

Do not permit indefinite waiting.

Use bounded decisions and report any scenario where safe completion cannot be established.

## 8. Problem B: End-of-wave Super Zapper opportunity

Neal authorizes an additional offensive use of Super Zapper.

### New permission

**Once all enemies have entered the tube and no Eggs remain, the Test Player may use an available Super Zapper to clear remaining enemies.**

This is an optional tactical opportunity.

It is not a requirement to activate Super Zapper immediately when the final Egg disappears.

The existing emergency Super Zapper behavior must remain intact.

## 9. Verify enemy-entry completion

Use the existing production wave ledger and enemy-admission state.

Do not infer that all enemies have entered merely because no Egg is currently visible.

Determine whether any unresolved enemy identities remain in:

- Entry reserves.
- Eggs.
- Pending admission.
- Other production states capable of introducing additional enemies.

Account for existing Tanker cargo and other relevant enemy-lifecycle obligations according to production rules.

### Required condition

The new offensive Super Zapper option becomes eligible only when production state establishes that no further enemies remain to enter through the applicable wave-entry mechanisms.

Do not invent a new wave-completion definition.

Do not modify production enemy supply or lifecycle.

Do not confuse this condition with ordinary level completion.

Enemies may still be active inside the tube or on the rim.

## 10. Offensive Super Zapper decision

When the end-of-wave condition is satisfied and Super Zapper is available, evaluate whether activation provides a meaningful tactical advantage.

Examples include:

- Several remaining enemies can be cleared.
- Rim congestion is restricting movement.
- Clearing enemies would substantially reduce remaining danger.
- Super Zapper would allow the Blaster to resume effective offensive movement.
- A difficult end-of-wave situation can be resolved efficiently.

### Required behavior

Do not activate Super Zapper merely because eligibility becomes true.

Do not waste a charge when no useful targets remain.

Do not activate it automatically when one easily destroyed enemy remains unless a concrete tactical reason justifies it.

Preserve existing charge availability and recharge behavior.

Use the normal Super Zapper player action.

### Emergency behavior

The existing emergency-only activation path remains available regardless of the new offensive eligibility condition.

Do not weaken immediate survival behavior.

Do not delay an emergency activation while checking end-of-wave offensive eligibility.

### Scope

This is a small addition to Super Zapper selection.

Do not introduce a broad resource-management or future-level optimization system.

## 11. Preserve all other accepted strategies

Do not modify:

- Spiker interception or shot budgets.
- Spiker targeting priority.
- Flipper targeting.
- Tanker targeting.
- Fuseball targeting.
- Pulsar targeting.
- Tanker-released Pulsar prediction.
- Rim-Flipper combat.
- Normal offensive route planning.
- Production level progression.
- Existing seed and speed behavior.

The exit correction and new Super Zapper permission must not introduce unrelated tactical changes.

## 12. Focused automated validation

### Exit-route safety

Verify:

1. A safe preferred exit lane remains selected.
2. An unsafe intermediate Spike lane invalidates an otherwise desirable route.
3. A safe alternative exit lane is selected.
4. Open-tube endpoints are respected.
5. Closed-tube wrapping remains correct.
6. Blaster depth at crossing is considered.
7. Spike height at crossing is considered.
8. Existing player shots are accounted for.
9. Necessary Spike-clearing shots are calculated.
10. The Blaster waits for sufficient clearance when required.
11. The Blaster does not cross before clearance is established.
12. Material hazard changes trigger replanning.
13. The controller does not wait indefinitely.
14. Existing successful exit behavior remains unchanged where safe.

### End-of-wave Super Zapper

Verify:

1. Remaining Eggs block the new offensive permission.
2. Remaining enemy-entry reserves block the permission.
3. Pending enemy admissions block the permission.
4. Relevant unresolved entry obligations are handled correctly.
5. All-entry-complete state permits offensive evaluation.
6. No useful targets means no unnecessary activation.
7. A meaningful remaining enemy population can justify activation.
8. Existing charge availability is respected.
9. Existing emergency Super Zapper behavior remains intact.
10. Ordinary gameplay completion rules remain unchanged.

### Regression protection

Run focused tests covering:

- Existing Levels 1–99 controller behavior.
- ExitDelay and ExitZoom.
- Spike collision and shortening.
- Player movement and firing.
- Flipper targeting.
- Tanker targeting.
- Fuseball targeting.
- Spiker interception.
- Pulsar timing and avoidance.
- Tanker-released Pulsar safety.
- Rim defense.
- Super Zapper.
- Wave ledger and enemy admission.
- Level 99 terminal behavior.

Avoid unrelated full solution suites.

## 13. Bounded automated gameplay

Run a small representative deterministic sample.

Include:

1. An exit scenario with a safe preferred lane.
2. An exit scenario with a dangerous intermediate Spike.
3. An exit requiring Spike clearing.
4. An end-of-wave scenario with remaining enemy-entry obligations.
5. An end-of-wave scenario where offensive Super Zapper use is beneficial.
6. A representative higher-level campaign sample.

Use existing infrastructure where practical.

Record:

- Starting level.
- Seed.
- Exit starting lane.
- Selected exit lane.
- Planned route.
- Relevant Spike heights.
- Spike-clearing shots.
- Exit outcome.
- Super Zapper eligibility.
- Super Zapper activation.
- Lives lost.
- Completion or timeout.

Use explicit tick and process-duration bounds.

Do not require zero deaths in every campaign.

Do not claim that all exit deaths are eliminated without supporting evidence.

Do not launch the interactive game.

Neal will perform manual acceptance.

## 14. Repository and scope protection

Inspect starting Git status.

Preserve unrelated tracked and untracked work.

Do not reset, clean, stash, delete, or overwrite unrelated files.

Do not stage, commit, or push.

Do not create another worktree.

Do not modify:

- Production Spike behavior.
- Production exit mechanics.
- Production Super Zapper mechanics.
- Production enemy supply.
- Production wave ledger.
- Enemy lifecycle.
- Tube geometry.
- Other targeting strategies.
- Recorded-input formats.
- MAME MCP.
- ROM/reference assets.

Do not reopen completed enemy-firing pilot work.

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

- Exit-route safety planning.
- Necessary Spike-clearing decisions.
- End-of-wave Super Zapper eligibility and selection.
- Necessary read-only state exposure, if justified.
- Focused tests.
- Relevant development documentation.

Do not change production gameplay to make the Test Player more successful.

## 16. Documentation and reporting

Save this prompt under:

`AI-Logs/Prompts`

Create one concise paired implementation report under:

`AI-Logs/Reports`

Use matching descriptive date-prefixed filenames.

Do not rewrite historical reports.

Document:

1. Files changed.
2. Verified production exit and Spike collision behavior.
3. Root cause of unsafe exit routing, if established.
4. Complete-route exit safety correction.
5. Spike-clearing shot planning.
6. Exit-route persistence and replanning.
7. Verified enemy-entry completion conditions.
8. Offensive Super Zapper eligibility.
9. Super Zapper selection behavior.
10. Confirmation that existing emergency behavior remains intact.
11. Focused test results.
12. Bounded gameplay results.
13. Release build result.
14. Remaining limitations.

Clearly distinguish production-code facts from Neal's manual observations and hypotheses.

Mark:

**MANUAL ACCEPTANCE: PENDING for the safe-exit and end-of-wave Super Zapper improvements.**

The existing Levels 1–99 controller remains the accepted baseline outside these changes.

## 17. Manual launch commands

Provide verified PowerShell commands using the repository's actual project path.

Include representative levels where Spikes and difficult end-of-wave conditions can be observed.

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

Neal will evaluate the changes visually.

## 18. Completion criteria

The candidate is ready for manual acceptance when:

1. Exit planning evaluates the entire route.
2. Unsafe intermediate Spike lanes are recognized.
3. Viable alternative exit lanes are selected.
4. Necessary Spike-clearing shots are planned.
5. The Blaster does not knowingly cross a lethal Spike lane.
6. Existing successful exit behavior remains preserved.
7. End-of-wave eligibility uses actual production admission state.
8. Offensive Super Zapper use is permitted when useful.
9. Super Zapper is not automatically wasted.
10. Existing emergency Super Zapper behavior remains intact.
11. Other accepted targeting strategies remain unchanged.
12. The correction applies globally across Levels 1–99.
13. Production gameplay remains unchanged.
14. Focused automated tests pass.
15. Bounded gameplay results are reported accurately.
16. Release build succeeds.
17. Unrelated worktree contents remain preserved.
18. The implementation report is complete.

Do not perform Git closeout.

Do not introduce unrelated strategy improvements.

Stop after implementation, focused validation, and reporting.

Neal will determine whether the safe-exit and end-of-wave Super Zapper improvements are acceptable through visible manual testing.

TEMPEST-END-SAFE-EXIT-AND-END-WAVE-SUPER-ZAPPER
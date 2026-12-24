# Tempest C#: Adaptive Test Player Rim-Flipper Final-Step Safety Correction

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete user-provided completion token beginning with `TEMPEST-END-` appears on a line by itself.

The token may contain only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not appended agent context.

If exactly one valid complete token cannot be identified, stop before any project or repository action and explain why.

## 1. Objective

Correct a confirmed avoidable Blaster death during an offensive rim-Flipper maneuver.

The controller currently can continue moving into a planned rim-Flipper interception lane even when the shot required to make that movement safe cannot be issued.

The required correction is to revalidate the safety of the next movement action using actual shot availability, predicted Flipper movement, and production collision timing.

**Do not abandon or weaken the accepted global offensive rim-Flipper strategy.**

The controller should continue actively pursuing and destroying rim Flippers when a safe, effective maneuver exists.

This correction must apply globally across Levels 1–99 and all tube shapes.

Do not modify production gameplay.

Do not modify Tanker shot planning.

Do not perform Git closeout, commit, or push.

## 2. Accepted baseline

Read:

`AI-Logs/Reports/2026-12-23-level-92-death-and-tanker-attack-investigation-report.md`

Consult the global offensive rim-Flipper implementation report only when necessary:

`AI-Logs/Reports/2026-12-22-global-offensive-rim-flipper-targeting-report.md`

### Manual acceptance

Neal has manually accepted the adaptive Test Player's overall Levels 1–99 gameplay.

Accepted capabilities include:

- Global offensive rim-Flipper targeting.
- Predictive Flipper interception.
- Complete-route maneuver planning.
- Decisive movement.
- Timed passage beneath flipping Flippers.
- Precise Fuseball targeting.
- Predictive Fuseball rim-arrival safety.
- Predictive Spiker interception.
- Pulsar timing and avoidance.
- Tanker-released Pulsar anticipation.
- Safe exit routing.
- Emergency and end-of-wave Super Zapper.

Preserve these accepted capabilities.

Do not reopen unrelated strategy investigations.

## 3. Confirmed Level 92 failure

The investigation reproduced the following campaign:

- Starting level: 65.
- Terminal level: 99.
- Seed: 4225.
- Starting lives: 20.
- Normal damage.
- Invincibility disabled.

The campaign completed with one death.

### Death details

- Level: 92.
- Global simulation tick: 48480.
- Level-relative tick: 892.
- Production cause: RimFlipper.
- Responsible enemy: cargo-flipper:36.
- Blaster entered Lane 9.
- The Flipper completed its flip into Lane 9.
- The Blaster died.

The controller was executing an offensive rim-Flipper maneuver.

### Planned route

The Blaster moved:

0 → 15 → 14 → 13 → 12 → 11 → 10 → 9

The controller had selected Lane 9 as its destination.

### Critical final update

Immediately before the lethal movement:

- Blaster lane: 10.
- Flipper lane: 10.
- Flipper was completing a flip into Lane 9.
- Player-shot reload had one update remaining.
- No valid shot could be issued.
- The controller nevertheless moved into Lane 9.

Production moved the Blaster before advancing the Flipper and evaluating collision.

The Flipper completed its transition into Lane 9 and killed the Blaster.

### Confirmed safe alternative

The investigation replayed the exact pre-death production state.

Results:

- Move into Lane 9: Blaster death.
- Move into Lane 11: Blaster survived.

**This establishes a confirmed preventable controller decision for the exact Level 92 state.**

Do not generalize that every similar maneuver is unsafe.

## 4. Root cause to correct

The investigation identified that the moving offensive maneuver retained a planned-interception safety exemption.

That exemption allowed the controller to continue into the destination lane even though the shot required for the interception was unavailable.

The controller must not treat a planned shot as protection unless that shot can actually be issued and is expected to intercept before collision.

### Required principle

**A planned offensive interception does not make a movement safe unless the required firing action is actually available and its predicted effect occurs before the relevant collision.**

The controller must validate the movement against actual production timing.

Do not assume that an earlier firing decision guarantees destruction of the current target.

## 5. Final-step safety validation

Before executing each movement step of a rim-Flipper offensive maneuver, especially the final step into the firing lane, evaluate:

1. Current Blaster lane.
2. Intended next lane.
3. Current Flipper position.
4. Predicted Flipper position on the next update.
5. Remaining flip duration.
6. Actual player-shot availability.
7. Player-shot reload state.
8. Existing player shots in flight.
9. Whether a new shot can be issued.
10. Whether a shot will intercept before collision.
11. Actual production movement and collision ordering.
12. Other immediate hazards.

### Required behavior

If entering the intended lane is safe without firing, allow the movement.

If safety depends on firing:

- Verify that the shot can actually be issued.
- Verify that it originates from the correct lane.
- Verify that it can destroy the Flipper before collision.
- Allow the movement only when the predicted result is safe.

If the shot is unavailable or cannot intercept in time:

**Do not enter the lethal lane.**

Choose a safe alternative, hold when safe, or replan.

Do not blindly continue the existing route.

## 6. Preserve offensive pursuit

The controller must continue treating rim Flippers as offensive targets.

Do not replace offensive pursuit with general avoidance.

When the next planned movement becomes unsafe:

1. Reevaluate the immediate threat.
2. Consider a safe adjacent movement.
3. Consider holding position if safe.
4. Consider waiting briefly for reload when safe.
5. Consider a different interception route.
6. Resume offensive pursuit when a viable maneuver exists.

Do not automatically abandon the rim Flipper permanently.

Do not repeatedly retreat when a safe offensive alternative exists.

Preserve maneuver persistence while the plan remains valid.

## 7. Firing and movement ordering

Use actual production update ordering.

The investigation established that:

1. Player movement and firing actions are applied according to production update rules.
2. Enemy movement advances.
3. Collision is evaluated.

A shot cannot be assumed to protect the Blaster merely because Fire is requested during the same update.

The shot must be available, originate from the appropriate lane, and have a production-valid interception.

### Important

Do not modify production update ordering.

Do not modify player-shot speed.

Do not modify Flipper movement.

Do not modify collision rules.

Correct only the Test Player's safety prediction and action selection.

## 8. Existing shots in flight

The controller may already have player shots traveling toward a rim Flipper.

Account for those shots when determining whether the next movement is safe.

However:

- Do not assume every existing shot will hit.
- Do not assume a shot will destroy the Flipper before collision without evaluating timing.
- Do not double-count shots.
- Do not issue unnecessary duplicate shots.

A valid existing interception may justify continuing the maneuver.

An uncertain or late interception must not create an unsafe movement exemption.

## 9. Other hazards

The final-step safety check must continue respecting:

- Fuseball rim occupancy.
- Predictive Fuseball rim-arrival safety.
- Pulsar destructive intervals.
- Enemy projectiles.
- Other rim Flippers.
- Spike hazards where applicable.
- Open-tube endpoints.
- Enclosed-tube wrapping.

Do not weaken existing safety checks to make rim-Flipper pursuit more aggressive.

The correction should strengthen the existing complete-route safety model.

## 10. Super Zapper behavior

Preserve the accepted emergency and end-of-wave Super Zapper strategies.

The Level 92 death occurred with two Super Zapper charges available.

However, a production-legal ordinary movement alternative was demonstrated.

Therefore, the controller should prefer the safe ordinary maneuver when appropriate.

Do not introduce automatic Super Zapper activation for every invalidated rim-Flipper maneuver.

Super Zapper remains available when ordinary movement and firing cannot provide a viable survival solution.

Do not retune Super Zapper thresholds or priorities.

## 11. Focused automated validation

### Exact Level 92 regression

Construct or reuse the deterministic pre-death state.

Verify:

1. The original movement into Lane 9 is recognized as unsafe.
2. The controller does not execute the lethal movement.
3. The unavailable shot does not create a safety exemption.
4. A production-legal safe alternative is selected.
5. The Blaster survives the relevant update.
6. The controller remains capable of resuming offensive rim-Flipper targeting.

Do not require the controller to select Lane 11 specifically if another production-legal safe action is available.

### Shot availability

Verify:

1. Reload prevents firing when unavailable.
2. Available shots are evaluated correctly.
3. Existing in-flight shots are considered.
4. Invalid or late shots do not justify unsafe movement.
5. Valid interceptions can still justify movement.
6. Movement-plus-Fire remains functional.
7. Shots originate from the correct production lane.

### Maneuver safety

Verify:

1. Each movement step is revalidated.
2. Material changes invalidate unsafe route steps.
3. Safe route steps continue without unnecessary replanning.
4. Open-tube endpoints remain correct.
5. Enclosed-tube wrapping remains correct.
6. Timed movement beneath Flippers remains available when safe.
7. Multiple rim Flippers are considered.
8. Offensive pursuit remains functional.

### Regression protection

Run focused tests covering:

- Global offensive rim-Flipper targeting.
- Immediate rim defense.
- Predictive Flipper interception.
- Complete-route planning.
- Fuseball rim-arrival safety.
- Pulsar timing and avoidance.
- Tanker-released Pulsar safety.
- Safe exit routing.
- Spiker interception.
- Emergency Super Zapper.
- End-of-wave Super Zapper.
- Level 99 terminal behavior.

Avoid unrelated full solution suites.

## 12. Deterministic campaign validation

Use the existing headless adaptive campaign runner.

### Primary reproduction

- Start Level 65.
- End Level 99.
- Seed 4225.
- Twenty starting lives.
- Normal damage.
- Invincibility disabled.

Use the existing 12,000-update-per-level bound.

Apply an explicit process-duration timeout.

### Baseline

The previous controller recorded:

- One death.
- Level 92.
- Global tick 48480.
- Cause: RimFlipper.
- Final level: 99.
- Final score: 560685.
- Final lives: 47.
- Total updates: 62068.

### Candidate comparison

Record:

- Death count.
- Death causes.
- Death levels and ticks.
- Level 92 maneuver behavior.
- Final level.
- Final score.
- Final lives.
- Total updates.
- Wall-clock execution time.

The corrected controller may change later deterministic gameplay.

Do not require exact tick-for-tick matching after the correction.

Do not claim success merely because the original death tick disappears.

Evaluate the complete campaign outcome and the focused safety invariant.

### Additional validation

If useful, run one additional deterministic seed or a short representative open-tube scenario.

Do not launch a broad statistical study.

Do not repeatedly run campaigns merely to optimize death counts.

Do not launch the interactive game.

Neal will perform manual acceptance.

## 13. Tanker investigation exclusion

The same investigation report identified a separate Tanker attack-planning limitation.

**Do not address Tanker firing or targeting in this milestone.**

Do not modify:

- Tanker shot budgets.
- Tanker firing eligibility.
- Tanker holdoff.
- Enemy firing cadence.
- Projectile interception rules.
- Tanker targeting priority.

The Tanker issue remains a separate future milestone.

Do not combine the two corrections.

## 14. Repository and scope protection

Inspect starting Git status.

Preserve unrelated tracked and untracked work.

Do not reset, clean, stash, delete, or overwrite unrelated files.

Do not stage, commit, or push.

Do not create another worktree.

Do not modify production gameplay.

Do not reopen completed Fuseball, Spiker, Pulsar, exit, or enemy-firing investigations.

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

## 15. Build and verification

Run a fresh Release build.

Run:

`git diff --check`

Verify that changes are limited to:

- Rim-Flipper offensive maneuver safety.
- Final-step shot-availability validation.
- Necessary controller prediction adjustments.
- Focused tests.
- Relevant development documentation.

Do not modify production gameplay to make the Test Player survive longer.

## 16. Documentation and reporting

Save this prompt under:

`AI-Logs/Prompts`

Create one concise paired implementation report under:

`AI-Logs/Reports`

Use matching descriptive date-prefixed filenames.

Do not rewrite historical reports.

Document:

1. Files changed.
2. Confirmed Level 92 root cause.
3. Final-step safety correction.
4. Shot-availability validation.
5. Existing in-flight shot handling.
6. Preservation of offensive rim-Flipper targeting.
7. Focused test results.
8. Deterministic campaign comparison.
9. Death count and causes.
10. Release build result.
11. Remaining limitations.

Clearly distinguish implementation facts from Neal's manual observations and hypotheses.

Mark:

**MANUAL ACCEPTANCE: PENDING for the rim-Flipper final-step safety correction.**

The existing Levels 1–99 controller remains the accepted baseline outside this focused change.

## 17. Manual launch command

Provide a verified PowerShell command using the actual project path.

The primary manual acceptance run should reproduce the original campaign configuration:

`dotnet run --project src\Tempest.Game -- --visible-test-player --level 65 --test-player-seed 4225`

Do not substitute a direct Level 92 start for this reproduction.

Do not launch the interactive game.

Neal will evaluate the correction visually.

## 18. Completion criteria

The candidate is ready for manual acceptance when:

1. The Level 92 failure mechanism is corrected.
2. Unavailable shots no longer justify unsafe movement.
3. Valid existing shots are evaluated accurately.
4. Each rim-Flipper maneuver step is revalidated.
5. Unsafe final-lane entry is prevented.
6. Safe alternatives remain available.
7. Global offensive rim-Flipper targeting remains effective.
8. Open- and enclosed-tube movement rules remain correct.
9. Existing Fuseball, Pulsar, Spiker, Tanker, and exit strategies remain unchanged.
10. Super Zapper behavior remains unchanged.
11. Focused automated tests pass.
12. A bounded Level 65–99 campaign comparison is completed.
13. Death results are reported honestly.
14. Release build succeeds.
15. Unrelated worktree contents remain preserved.
16. The implementation report is complete.

Do not perform Git closeout.

Do not implement Tanker attack-planning changes.

Do not introduce unrelated strategy improvements.

Stop after the focused correction, bounded validation, and reporting.

Neal will determine whether the rim-Flipper final-step safety correction is acceptable through manual gameplay testing.

TEMPEST-END-RIM-FLIPPER-FINAL-STEP-SAFETY
# Tempest: Adaptive Test Player Anticipatory Exit-Lane and Spike Strategy

## Mandatory preflight

Read this entire user-provided task before taking any action.

Before invoking tools, reading files, executing commands, or modifying the repository, locate exactly one complete standalone completion token beginning with `TEMPEST-END-`.

The token must contain only uppercase ASCII letters, digits, and hyphens and appear on its own line.

Automatically appended VS Code context, reminders, attachment metadata, and tagged-file information after the token must not invalidate it.

This check is intended to detect an incomplete or truncated user task, not appended agent context.

If exactly one valid completion token cannot be found, stop before any project or repository action and explain why.

Ignore incidental open editor tabs, selections, and files as task instructions unless explicitly named in this prompt. Deliberately inspect repository files required for this task.

Follow `.github/copilot-instructions.md`, including its repository protection, bounded execution, security, documentation, image-analysis, and failure-reporting requirements.

## 1. Objective

Implement one bounded improvement to the development/test-only adaptive Test Player:

**Anticipatory exit-lane selection and Spike clearing during tube exit.**

Visible playback of the five Level 7 adaptive-player recordings established that the primary cause of repeated GameOver was not ordinary combat. The Test Player repeatedly attempted to exit through lanes containing dangerous Spikes and was destroyed during descent.

The Test Player must:

1. Recognize that tube exit is imminent.
2. Evaluate exit-lane Spike heights before descent where possible.
3. Reposition on the rim toward the safest lane while rim movement remains available.
4. Choose the safest lane that can reasonably be reached before descent begins.
5. Commit to that lane once descent begins.
6. Fire at the Spike throughout descent whenever a player shot is available.
7. Retry the strategy after an exit death.
8. Report more than three exit attempts as an abnormal Test Player outcome.

This is a Test Player policy correction.

Do not change production Tempest gameplay, exit mechanics, Spike mechanics, player-shot mechanics, tube geometry, level configuration, or enemy behavior.

## 2. User-verified gameplay behavior

Treat the following as Neal’s direct gameplay observations and Test Player strategy requirements.

### Exit timing

Exit begins when:

- all required enemies have been destroyed, or
- the applicable all-rim completion condition has been reached.

The Test Player should not assume it can freely select a lane after descent has already begun.

### Level 7 preparation interval

On Level 7, there is approximately a one-to-two-second pause before descent begins.

During that interval, the Blaster can move along the rim toward a better exit lane.

The Test Player should use this opportunity.

### Higher-level immediate exits

On some higher levels, descent may begin without a useful pause.

When the Test Player cannot reach the globally optimal lane before descent begins, it must choose the safest reasonably reachable lane based on:

- current Blaster position,
- remaining rim-movement opportunity,
- lane distance, and
- Spike height.

Do not assume the globally shortest Spike lane is always reachable.

### Exit-lane preference

Rank lanes by Spike height:

1. A lane with no Spike is ideal.
2. Otherwise, choose the lane with the shortest Spike.
3. A Spike no taller than 50% of maximum height is preferred.
4. If every reachable lane has a Spike taller than 50%, choose the reachable lane with the shortest Spike.

The 50% threshold is a safety reference, not a rule that prevents exit selection.

The Test Player must always choose an exit lane.

### Exit descent

Once descent begins:

- Do not switch lanes.
- Request Fire whenever a player shot is available.
- Always attempt to destroy or reduce the Spike in the exit lane, regardless of its height.
- Continue descending in the committed lane until exit succeeds or the Blaster is destroyed.

### Exit retry

If the Blaster dies during exit:

1. Allow ordinary production death and reconstruction.
2. Reevaluate the current Spike configuration.
3. Choose the safest reachable lane again.
4. Use the same anticipatory positioning and committed-descent strategy.
5. Continue firing at the selected exit-lane Spike.

The Test Player should ordinarily exit within one to three attempts.

More than three exit attempts indicates a likely policy, observation, reachability, input-execution, or shot-management problem.

Do not silently allow repeated exit deaths indefinitely.

## 3. Starting state and repository protection

Before editing, inspect:

- current branch and HEAD,
- upstream,
- Git status,
- staged changes,
- modified tracked files,
- untracked material, and
- relevant recent commits and reports.

Preserve all existing user work.

Do not:

- reset,
- clean,
- restore,
- discard,
- overwrite unrelated files,
- create an alternate worktree,
- stage,
- commit, or
- push.

The only authorized changes are:

- development/test-only adaptive Test Player policy and observation structures required for this exit strategy,
- focused tests,
- the paired saved prompt, and
- a dated implementation report.

Do not modify existing gameplay recordings.

## 4. Review relevant evidence

Read:

- `.github/copilot-instructions.md`
- `Tempest Headless Test Player Design Plan.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- the Level 7 strategy and behavior investigation report,
- the additional-lives observation pilot report,
- the five adaptive-session recording report,
- current adaptive-player policy source,
- current snapshot/observation source,
- current tube-exit and Spike source, and
- relevant existing exit, player-shot, death/reconstruction, and deterministic-playback tests.

Use the current source as the authority for implemented behavior.

Do not repeat unrelated firing investigations.

Do not inspect repository images or recorded frames unless specifically identified by this prompt. No image or frame analysis is authorized.

## 5. Establish the existing exit state machine

Before implementation, trace the current production and Test Player flow for:

1. ordinary level play,
2. completion detection,
3. any exit-delay or pre-exit interval,
4. rim-position movement during that interval,
5. commitment to the exit lane,
6. descent,
7. player firing during descent,
8. Spike collision during descent,
9. death and reconstruction during exit, and
10. resumed exit attempts.

Determine which existing production state or transition authoritatively identifies:

- exit is imminent but rim movement remains possible,
- descent has begun,
- lane switching is no longer appropriate,
- exit has succeeded, and
- the Blaster died during an exit attempt.

Reuse production state.

Do not duplicate the full completion calculation inside the policy.

If production state does not expose enough information to the development-only policy, add the smallest read-only snapshot field necessary.

Do not modify production state transitions.

## 6. Required policy phases

Implement the strategy as explicit policy phases or equivalent maintainable state.

### Phase A: Ordinary gameplay

Preserve the current completion-focused Level 7 strategy.

Do not change ordinary enemy targeting, movement, or threat response during this milestone except where transition into exit preparation requires it.

### Phase B: Exit preparation

When the production game indicates that exit is imminent and rim movement remains available:

1. Inspect Spike presence and height by lane.
2. Rank candidate lanes.
3. Determine which lanes remain reasonably reachable before descent.
4. Select the safest reachable lane.
5. Move toward that lane.
6. Stop ordinary nearest-enemy pursuit from overriding the exit-lane choice.
7. Retain the selected lane unless a material state change makes another lane clearly safer and still reachable.

Avoid rapid target switching or lane oscillation.

### Phase C: Exit commitment

When descent begins:

1. Lock the selected exit lane.
2. Do not send lane-switch movement input.
3. Request Fire whenever a player shot is available.
4. Continue requesting Fire as the Blaster descends.
5. Do not return to ordinary combat targeting.

### Phase D: Retry after exit death

After ordinary death and reconstruction:

1. Clear stale policy-only exit state.
2. Count the new exit attempt correctly.
3. Reevaluate Spike lanes.
4. Repeat exit preparation and commitment.
5. Do not blindly reuse a lane whose Spike conditions have changed.

### Phase E: Exit completion

On successful exit:

1. Clear policy-only exit state.
2. Reset the attempt counter for the next level.
3. Do not carry the previous lane choice into the next tube.

## 7. Lane ranking

Use actual production Spike geometry or normalized Spike progress.

Do not rely on arbitrary screen pixels or visual estimation.

For each lane, determine:

- whether a Spike exists,
- current Spike height,
- maximum Spike height or normalized fraction,
- lane distance from the Blaster,
- whether the lane remains reachable before descent, and
- whether the lane is open or wrapped according to the current tube geometry.

Apply this ranking:

1. Reachable Spike-free lane.
2. Reachable lane with the shortest Spike at or below 50% maximum height.
3. Reachable lane with the shortest Spike above 50%.
4. If exact reachability cannot be known, select the best lane under a bounded documented estimate using current lane distance and remaining preparation opportunity.

Tie-breaking must be deterministic.

Prefer:

1. lower Spike height,
2. shorter lane distance,
3. stable lane identity or another documented deterministic rule.

Do not invent ROM slot behavior.

This is a development-only Test Player strategy.

## 8. Reachability and pre-positioning

Do not require the Blaster to reach the globally safest lane when the available pre-exit interval makes that impossible.

Implement or reuse a bounded reachability rule based on actual movement behavior.

For Level 7, the existing pause should normally allow movement toward the selected lane.

For later immediate-exit levels, the policy should select the best lane it can realistically reach.

Do not circle the rim indefinitely.

Do not continue changing the selected lane each tick merely because another lane becomes marginally more attractive.

If the policy cannot establish exact reachability without substantial architecture changes, use the smallest deterministic approximation and classify it honestly in the report.

## 9. Spike firing during descent

During committed exit descent:

- Always request Fire when `PlayerShotAvailable` is true.
- Preserve normal player-shot capacity and cooldown rules.
- Do not create additional shot slots.
- Do not bypass normal input handling.
- Do not guarantee Spike destruction artificially.
- Let ordinary production collision and shot resolution determine the result.

The strategy should fire at the Spike regardless of whether it began below or above the 50% reference.

Record or test:

- Fire requests,
- successful player-shot creation,
- Spike-height reduction,
- Spike destruction,
- exit success, and
- exit death.

Do not change production Spike durability or shot damage.

## 10. Exit-attempt accounting

Define an exit attempt using production state transitions, not an arbitrary time window.

Track at least:

- level,
- attempt number,
- selected lane,
- Spike height/fraction at selection,
- whether a Spike-free lane was available,
- lane distance,
- whether the selected lane was globally optimal or best reachable,
- time/ticks spent repositioning,
- descent start,
- Fire requests,
- shots created,
- Spike destruction or reduction,
- death or success, and
- reason unavailable when production telemetry cannot establish it.

### More-than-three-attempt diagnostic

If a level requires more than three exit attempts:

- Do not alter production gameplay.
- Do not fabricate success.
- Mark the run with an explicit abnormal Test Player diagnostic.
- Preserve the run for investigation.
- Report whether failures arose from lane selection, reachability, unavailable shots, ineffective firing, or unknown causes where determinable.

Do not automatically abort ordinary gameplay unless the existing bounded scenario requires it.

The condition is a Test Player validation failure or diagnostic signal, not a new game rule.

## 11. Scope boundaries

Do not implement the other two observed policy improvements in this milestone.

Specifically, do not add:

- enemy-projectile interception,
- enemy-projectile lane avoidance beyond existing behavior,
- timed shooting of Flippers while they flip onto the Blaster,
- new rim-Flipper combat logic,
- new Tanker or Spiker threat rules,
- invincibility,
- additional-life tuning,
- Super Zapper behavior,
- Pulsar or Fuseball strategy,
- firing-frequency changes, or
- new production gameplay behavior.

Those are separate potential milestones.

## 12. Focused automated validation

Add narrowly scoped deterministic tests.

### A. Lane ranking

Verify:

- Spike-free lane is preferred.
- Shortest Spike is selected when every lane has a Spike.
- A reachable Spike below 50% is preferred over a taller reachable Spike.
- If all reachable Spikes exceed 50%, the shortest is selected.
- Deterministic tie-breaking.
- Open and closed tube lane-distance handling where relevant.

### B. Reachability

Verify:

- Globally safest reachable lane is selected when time allows.
- Best reachable lane is selected when the global optimum cannot be reached.
- The policy does not oscillate between lanes during preparation.
- Level 7 preparation pause is used for rim repositioning.
- Immediate-exit conditions use the bounded fallback.

### C. Descent commitment

Verify:

- No lane-switch input after descent begins.
- Fire is requested whenever a shot is available.
- Normal shot limits are respected.
- Exit-lane Spike is targeted regardless of height.
- Ordinary shot resolution determines Spike reduction and destruction.

### D. Retry behavior

Verify:

- Death during exit triggers ordinary reconstruction.
- Stale exit state is cleared.
- Spike lanes are reevaluated.
- A new attempt is counted.
- Successful exit resets the counter.
- More than three attempts raises the explicit diagnostic.

### E. Regression protection

Verify:

- Ordinary pre-exit Level 7 behavior remains unchanged until exit preparation.
- Production exit mechanics remain unchanged.
- Production Spike mechanics remain unchanged.
- Death/reconstruction behavior remains unchanged.
- Existing adaptive-player determinism remains intact.

### F. Five recorded Level 7 scenarios

Use the same five Level 7 seeds and 20-life configuration used for visible playback:

1. 1558015003
2. 1950150346
3. 1382399979
4. 1491869523
5. 961028781

Configuration:

- Level 7
- `CompletionFocusedLevel7Policy`
- 20 starting lives
- 27.34375 Hz
- normal mortality
- invincibility disabled
- Super Zapper disabled
- 12,000-tick bound

Run bounded automated comparisons against the pre-correction outcomes.

Determine:

- exit attempts,
- deaths during exit,
- successful exits,
- GameOver,
- timeout,
- level completion or transition, and
- whether any run exceeds three exit attempts.

Do not require every run to complete if another unrelated tactical limitation prevents completion.

Do require the exit strategy itself to behave as specified.

Do not overwrite the five prior recordings.

If new post-correction recordings are useful, create separately named files only when authorized by existing recording infrastructure and keep them separate from the original evidence.

## 13. Manual validation handoff

Do not launch the interactive game.

Provide Neal with exact commands for visible playback or direct testing of the corrected five scenarios, using only supported current command-line options.

If newly generated recordings are required to view the corrected behavior, create them only if this can be done through existing accepted recording infrastructure without redesign.

Clearly distinguish:

- automated policy validation,
- deterministic playback verification, and
- Neal’s manual visual acceptance.

## 14. Validation and execution bounds

All tests and scenario runs must have explicit bounds.

Run:

1. focused exit-policy tests,
2. relevant adaptive-player tests,
3. relevant exit/Spike/death-reconstruction regression tests,
4. the bounded five-seed scenario comparison,
5. appropriate Release build, and
6. `git diff --check`.

Use explicit VSTest hang timeouts.

Do not wait indefinitely for a stalled run.

Do not report canceled, timed-out, blocked, or incomplete validation as passed.

Do not run the full statistical firing pilot.

Do not launch MAME.

## 15. Documentation and reporting

Preserve this prompt under:

`AI-Logs/Prompts/`

Create a dated implementation report under:

`AI-Logs/Reports/`

Do not update durable project specifications until Neal manually accepts the policy correction, unless an existing repository instruction requires a narrowly classified development note.

The report must include:

### A. Executive disposition

Use:

- COMPLETE
- PARTIAL
- BLOCKED

### B. Root cause addressed

Explain the observed repeated Spike deaths during exit.

### C. Implementation

Describe:

- imminent-exit detection,
- lane observations,
- ranking,
- reachability,
- pre-positioning,
- descent commitment,
- firing,
- retries, and
- attempt diagnostics.

### D. Evidence classification

Distinguish:

- Neal’s manual observations,
- production source behavior,
- automated validation,
- Test Player project decisions, and
- unresolved behavior.

### E. Five-seed comparison

Report pre-correction and post-correction outcomes without overwriting historical evidence.

### F. Validation

Provide exact commands and pass/fail/skip counts.

### G. Manual validation

Provide commands and recordings, if applicable.

### H. Scope compliance

Confirm enemy-shot defense and rim-Flipper shooting were not implemented.

### I. Repository state

List changed files and confirm no stage, commit, or push occurred.

## 16. Completion requirements

Before reporting COMPLETE:

1. The Test Player anticipates exit where production state permits.
2. It ranks Spike lanes correctly.
3. It moves toward the safest reachable lane before descent.
4. It does not switch lanes after descent begins.
5. It fires at the exit-lane Spike whenever shots are available.
6. It reevaluates after an exit death.
7. It diagnoses more than three attempts.
8. Focused automated validation passes.
9. Production gameplay remains unchanged.
10. The five bounded Level 7 scenarios are analyzed.
11. Release build passes.
12. `git diff --check` passes.
13. No commit or push occurs.

If reachability or imminent-exit detection cannot be implemented safely without changing production gameplay, stop and report PARTIAL or BLOCKED.

Do not substitute a simplified behavior that omits the anticipatory requirement.

## 17. Final response

Provide a concise summary containing:

1. Implementation disposition.
2. Exit strategy implemented.
3. Reachability method.
4. Spike-firing behavior.
5. Retry and attempt diagnostics.
6. Five-seed outcomes.
7. Exact validation results.
8. Remaining limitations.
9. Manual playback or launch commands.
10. Report location.
11. Confirmation that no production gameplay change, commit, or push occurred.

Stop after automated validation.

Await Neal’s manual visual acceptance before formal closeout or implementation of enemy-projectile defense and rim-Flipper shooting.

TEMPEST-END-HEADLESS-PLAYER-ANTICIPATORY-SPIKE-EXIT-STRATEGY
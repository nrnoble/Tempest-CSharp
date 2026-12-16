# Tempest: Adaptive Test Player Enemy-Projectile Defense

## Mandatory preflight

Read this entire user-provided task before taking any action.

Before invoking tools, reading files, executing commands, or modifying the repository, locate exactly one complete standalone completion token beginning with `TEMPEST-END-`.

The token must contain only uppercase ASCII letters, digits, and hyphens and appear on its own line.

Automatically appended VS Code context, reminders, attachment metadata, and tagged-file information after the token must not invalidate it.

This check detects an incomplete or truncated user task, not appended agent context.

If exactly one valid completion token cannot be found, stop before any project or repository action and explain why.

Ignore incidental open editor tabs, selections, and files as task instructions unless explicitly named in this prompt.

Deliberately inspect repository files required for this task.

Follow `.github/copilot-instructions.md`, including its repository protection, bounded execution, security, documentation, image-analysis, and failure-reporting requirements.

## 1. Objective

Implement one bounded improvement to the development/test-only adaptive Test Player:

**Enemy-projectile defense during ordinary Level 7 gameplay.**

The Test Player currently observes enemy projectiles but does not defend competently against them.

Neal's visible playback review established that incoming enemy shots cause avoidable Blaster deaths.

The adaptive player must:

1. Recognize an enemy projectile that presents a credible threat to the Blaster.
2. If a player shot is available and the threat can be intercepted from the current lane, request Fire.
3. Otherwise move to a safer adjacent lane.
4. Return to the ordinary completion-focused strategy once the immediate threat has cleared.

Destroying an enemy projectile is only a defensive action to prevent Blaster death.

The player must not chase enemy projectiles or target the enemy that fired them merely because a shot exists.

This is a Test Player policy correction.

Do not modify production projectile behavior, collisions, shot capacity, enemy firing, or game mechanics.

## 2. Accepted Level 7 exit strategy is frozen

Neal manually reviewed the five post-correction recordings and accepts the Level 7 anticipatory exit strategy as good enough.

The player correctly chooses a suitable exit lane.

No further Level 7 exit-strategy work is authorized in this milestone.

Preserve:

- imminent-exit detection,
- Spike-height lane ranking,
- reachable-lane selection,
- pre-exit rim positioning,
- committed descent lane,
- Spike firing during descent,
- retry behavior, and
- more-than-three-attempt diagnostics.

Do not refactor, retune, generalize, or expand the exit strategy.

It may require later refinement for higher levels, but that is deferred.

## 3. User-verified defensive strategy

Treat the following as Neal's Test Player strategy requirement.

When an enemy projectile threatens the Blaster:

### Preferred response

If a normal Blaster shot is available and can intercept the incoming projectile:

- remain in the current lane,
- request Fire at the projectile, and
- allow ordinary production projectile collision to determine whether it is destroyed.

### Fallback response

If no normal Blaster shot is available, or interception is not practical:

- move to a safer adjacent lane,
- avoid moving into another immediate projectile or rim threat, and
- return to ordinary targeting after clearing the danger.

### Purpose

Projectile destruction is a survival action only.

Do not:

- pursue projectiles around the rim,
- maximize projectile-destruction counts,
- attack the firing enemy as a special retaliation,
- reserve every player shot exclusively for projectile defense, or
- alter enemy-firing observations to manufacture a desired statistic.

The policy should preserve meaningful enemy-firing timing measurements while avoiding clearly preventable deaths.

## 4. Starting state and repository protection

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

- development/test-only adaptive snapshot or policy seams required for projectile defense,
- focused tests,
- a paired saved prompt,
- a dated implementation report, and
- optionally new post-correction recordings after automated behavior is validated.

Do not overwrite existing recordings.

## 5. Review relevant evidence

Read:

- `.github/copilot-instructions.md`
- `Tempest Headless Test Player Design Plan.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- the Level 7 strategy and behavior investigation report,
- the additional-lives observation pilot report,
- the anticipatory exit strategy implementation report,
- the five post-exit-strategy playback report,
- current adaptive-player policy source,
- current adaptive snapshot source,
- current player-shot and enemy-projectile source, and
- relevant collision, lane, movement, playback, and deterministic tests.

Use current production source as the authority for projectile movement and collision.

Do not repeat unrelated firing-frequency or ROM investigations.

No image or video-frame analysis is authorized.

## 6. Establish production projectile behavior

Before implementation, determine from current source:

1. How enemy-projectile lane and tube position are represented.
2. Which direction enemy projectiles travel.
3. How a projectile can threaten the Blaster.
4. How player shots collide with enemy projectiles.
5. Whether interception requires the same lane.
6. How player-shot availability and capacity work.
7. How quickly player shots travel relative to enemy projectiles.
8. When lane movement becomes effective.
9. Whether projectiles can move or switch lanes.
10. Which existing collision event destroys the Blaster.

Do not recreate projectile simulation inside the policy.

Use the smallest read-only observation needed to make a bounded defensive decision.

If the current snapshot lacks an essential field, add only that field.

Do not expose hidden future state or gameplay RNG.

## 7. Define a credible projectile threat

Do not treat every enemy projectile anywhere in the tube as an immediate threat.

A credible threat must be based on current observable state, such as:

- same lane as the Blaster,
- projectile traveling toward the rim/Blaster,
- projectile position or depth within a defensible threat range,
- time or distance remaining before collision,
- whether the Blaster can still fire or move in time, and
- relevant rim geometry.

Use production units and state.

Do not use screen pixels or visual estimation.

Prefer an evidence-based threat rule derived from projectile speeds and current Test Player decision cadence.

If an exact time-to-impact calculation would require unnecessary simulation duplication, use the smallest documented conservative threshold.

Classify any threshold that is not directly production-derived as a Test Player project decision.

The policy must not react to:

- projectiles already moving away,
- projectiles in unrelated lanes,
- projectiles too far away to require immediate defense, or
- projectile histories that are no longer active.

## 8. Defensive priority

During ordinary Level 7 play, apply this decision priority:

1. Production-authoritative exit preparation or committed exit behavior.
2. Immediate lethal projectile defense.
3. Existing immediate non-projectile threat handling.
4. Existing completion-focused enemy/Egg targeting.
5. Existing fallback behavior.

Do not let projectile defense override the accepted descent strategy.

If a projectile threat occurs while the Blaster is committed to exit descent, preserve the accepted no-lane-switch exit behavior and existing exit firing.

This milestone concerns ordinary rim gameplay before committed descent.

## 9. Projectile interception

When a credible enemy projectile is in the Blaster's lane:

1. Check `PlayerShotAvailable`.
2. Determine whether an ordinary player shot can reasonably intercept it before impact.
3. If interception is practical, request Fire.
4. Preserve current lane position.
5. Continue to request Fire only as required by ordinary input/shot availability.
6. Stop projectile-defense firing when the immediate threat is gone.

Use production shot creation and collision.

Do not:

- create a guaranteed hit,
- reserve a special projectile slot,
- bypass cooldown,
- increase shot capacity,
- alter player-shot speed,
- alter enemy-shot speed,
- delete the enemy shot directly, or
- change collision dimensions.

If a Fire request fails to create a shot due to evolving capacity/cooldown state, the next policy decision may select movement if danger remains.

## 10. Projectile evasion

If interception is unavailable or not practical:

1. Evaluate immediately adjacent lanes.
2. Exclude lanes with an equal or more immediate enemy-projectile threat.
3. Preserve existing checks for rim Flippers and dangerous Spikes.
4. Select the safest adjacent lane deterministically.
5. Move toward that lane.
6. Do not oscillate between lanes while responding to the same projectile.
7. Return to ordinary strategy after the threatening projectile no longer endangers the Blaster.

Do not search the entire rim for a perfect lane.

The response should be immediate and local.

Use current tube adjacency and open/closed geometry.

Tie-breaking must be deterministic and documented.

If neither adjacent lane is safer:

- use the best available current behavior,
- do not invent invulnerability,
- record the unresolved threat where test telemetry supports it.

## 11. Player-shot availability and competing uses

The Blaster has limited simultaneous player shots.

Shots become available only through ordinary production resolution.

The policy must respect this.

Projectile defense may compete with enemy targeting.

Use this rule:

- An immediate projectile threat has priority over ordinary enemy targeting.
- Do not expend a defensive shot on a distant or non-credible projectile.
- Do not reserve player-shot slots indefinitely for hypothetical future threats.
- Once the immediate danger clears, resume ordinary target engagement.

Preserve the validity of enemy-firing timing measurements by reacting only to the projectile, not changing enemy firing behavior.

## 12. Scope exclusions

Do not implement:

- timed rim-Flipper shooting,
- new rim-Flipper combat behavior,
- further exit-strategy work,
- additional-life tuning,
- invincibility,
- Super Zapper behavior,
- Tanker or Spiker strategy changes unrelated to incoming projectiles,
- Pulsar or Fuseball strategy,
- enemy-firing-frequency changes,
- production projectile changes,
- player-shot capacity changes,
- new statistical firing experiments, or
- broader Test Player redesign.

Rim-Flipper shooting remains a separate future milestone.

## 13. Focused automated validation

Add narrowly scoped deterministic tests.

### A. Threat classification

Verify:

- same-lane approaching projectile in credible range is a threat,
- distant same-lane projectile is not prematurely treated as immediate,
- adjacent-lane projectile is not treated as a direct current-lane threat,
- inactive or resolved projectile is ignored,
- projectiles outside the threat threshold do not suppress ordinary targeting.

### B. Interception

Verify:

- Fire is requested when a credible same-lane projectile threatens and a shot is available,
- no movement is selected when interception is the chosen response,
- ordinary production shot creation is used,
- player-shot limits remain authoritative,
- the policy stops defensive firing after the projectile is gone,
- the firing enemy is not specially targeted as retaliation.

### C. Evasion

Verify:

- when no player shot is available, the policy moves to a safer adjacent lane,
- it avoids an adjacent lane with another immediate projectile,
- it preserves existing checks for rim Flippers and dangerous Spikes,
- open and closed tube adjacency are correct,
- deterministic tie-breaking,
- no repeated left/right oscillation for the same threat.

### D. Priority and regression

Verify:

- accepted exit preparation remains unchanged,
- committed descent never switches lanes,
- exit Spike firing remains unchanged,
- ordinary target selection resumes after the threat,
- no projectile defense is active when no credible threat exists,
- existing adaptive-player deterministic behavior remains reproducible for unaffected fixtures.

### E. Five Level 7 scenarios

Use the same five 20-life Level 7 seeds:

1. 1558015003
2. 1950150346
3. 1382399979
4. 1491869523
5. 961028781

Configuration:

- Level 7
- `CompletionFocusedLevel7Policy`
- 20 lives
- 27.34375 Hz
- normal mortality
- invincibility disabled
- Super Zapper disabled
- 12,000-tick bound

Compare against the accepted post-exit-strategy baseline.

Record:

- player deaths,
- projectile-defense Fire decisions,
- successful projectile interceptions where observable,
- projectile-evasion decisions,
- GameOver,
- timeout,
- Level 7 exit,
- final level/state,
- firing-observation volume, and
- exit-attempt diagnostics.

Do not require every run to complete.

Do determine whether projectile-defense behavior materially reduces avoidable projectile deaths where attribution is available.

Do not weaken enemy-firing measurement telemetry.

## 14. Recording and manual-validation handoff

After automated validation passes, create five new post-projectile-defense playback recordings using the existing accepted recording path.

Do not overwrite:

- pre-exit-strategy recordings, or
- post-exit-strategy/pre-projectile-defense recordings.

Use clearly distinct filenames, for example:

`level7-seed-{SEED}-20-lives-completion-focused-27.34375hz-post-projectile-defense.json`

The recordings must capture the adaptive player's actual `PlayerInput`.

Verify:

- recording passivity,
- parser compatibility,
- deterministic replay,
- correct scenario metadata,
- death/reconstruction,
- exit behavior,
- projectile-defense inputs, and
- bounded final outcome.

Provide Neal with five exact playback commands.

Do not declare COMPLETE unless all five new playback files physically exist and are verified.

## 15. Execution bounds and validation

All tests and scenario runs must have explicit bounds.

Run:

1. focused projectile-defense tests,
2. relevant adaptive-player tests,
3. exit-policy regression tests,
4. projectile/player-shot collision regressions,
5. the bounded five-seed comparison,
6. five-recording generation and playback verification,
7. appropriate Release build, and
8. `git diff --check`.

Use explicit VSTest hang timeouts.

Do not run the full statistical firing pilot.

Do not launch the interactive game.

Do not launch MAME.

Do not report canceled, timed-out, blocked, or incomplete validation as passed.

## 16. Documentation and reporting

Preserve this prompt under:

`AI-Logs/Prompts/`

Create a dated implementation report under:

`AI-Logs/Reports/`

Do not update durable specifications until Neal manually accepts the policy correction, unless repository instructions require a narrowly classified development note.

The report must include:

### A. Executive disposition

Use:

- COMPLETE
- PARTIAL
- BLOCKED

### B. Manually observed problem

Record Neal's visible-playback finding that the Test Player did not adequately defend against enemy projectiles.

### C. Threat model

Document the observable rule used to identify a credible projectile threat.

### D. Implementation

Explain interception, evasion, priority, and recovery.

### E. Evidence classification

Distinguish:

- production mechanics,
- Neal's observations,
- Test Player project decisions,
- automated validations, and
- unresolved cases.

### F. Five-seed comparison

Compare the post-exit baseline with post-projectile-defense results.

### G. Recordings

List all five new filenames, paths, sizes, and commands.

### H. Validation

Provide exact commands and pass/fail/skip counts.

### I. Scope compliance

Confirm exit strategy and rim-Flipper combat were not changed.

### J. Repository state

List changed files and confirm no stage, commit, or push occurred.

## 17. Completion requirements

Before reporting COMPLETE:

1. Credible projectile threats are detected from current observable state.
2. Available player shots are used for practical interception.
3. Evasion occurs when interception is unavailable.
4. Adjacent-lane safety is respected.
5. Defensive behavior stops when the threat clears.
6. Ordinary targeting resumes.
7. The accepted exit strategy remains unchanged.
8. Focused validation passes.
9. Five bounded Level 7 scenarios are compared.
10. Five new post-projectile-defense recordings exist.
11. Recording passivity and playback compatibility pass.
12. Release build passes.
13. `git diff --check` passes.
14. No production gameplay change, stage, commit, or push occurs.

If the snapshot cannot support reliable projectile defense without exposing hidden future state or duplicating production simulation, report PARTIAL or BLOCKED.

Do not substitute a speculative threat model.

## 18. Final response

Provide a concise summary containing:

1. Implementation disposition.
2. Threat rule.
3. Interception behavior.
4. Evasion behavior.
5. Five-seed outcomes.
6. Death comparison.
7. Enemy-firing measurement impact.
8. Five recording paths and playback commands.
9. Exact validation results.
10. Remaining limitations.
11. Report location.
12. Confirmation that exit strategy remained unchanged.
13. Confirmation that no production gameplay change, stage, commit, or push occurred.

Stop after automated validation.

Await Neal's manual visual acceptance before formal closeout or implementation of timed rim-Flipper shooting.

TEMPEST-END-HEADLESS-PLAYER-ENEMY-PROJECTILE-DEFENSE
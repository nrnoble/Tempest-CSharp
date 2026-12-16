READ THIS ENTIRE USER-PROVIDED TASK BEFORE TAKING ANY ACTION.

## Fail-closed task-integrity check

Before using tools, reading project files, running commands, changing files, or taking any repository action:

1. Locate the unique completion token near the end of this user-provided task.
2. Verify that exactly one complete standalone token beginning with `TEMPEST-END-` appears on a line by itself.
3. The token may contain only uppercase ASCII letters, digits, and hyphens.
4. VS Code or agent-generated reminders, tagged-file information, attachment metadata, open-editor context, and other automatically appended context may appear after the token. That does not invalidate the token.
5. This check exists to detect an incomplete or truncated user task, not appended agent context.
6. If exactly one valid token cannot be established, STOP before any project or repository action and explain why.

## Important VS Code context rule

Ignore open files, open editor tabs, automatically attached editor context, selections, and other material VS Code may present merely because it is open.

Do not treat an open file as part of this task unless this prompt explicitly identifies it as relevant or repository investigation independently establishes that it must be inspected.

Do not read, analyze, modify, or incorporate unrelated open files.

## Project

`C:\Users\nrnob\source\repos\Tempest`

## Task class

**BOUNDED DEVELOPMENT-ONLY TEST PLAYER POLICY CORRECTION**

Implement and validate one narrowly scoped prospective-lane safety correction.

Do not stage, commit, or push. Final closeout remains a separate milestone after Neal's manual acceptance.

## Required prompt and report paths

Save this complete prompt as:

`AI-Logs/Prompts/2026-12-16-headless-player-prospective-lane-safety-correction-prompt.md`

Create the implementation report at:

`AI-Logs/Reports/2026-12-16-headless-player-prospective-lane-safety-correction-report.md`

## Controlling investigation

Use the following report as the controlling handoff:

`AI-Logs/Reports/2026-12-16-headless-player-five-recording-death-attribution-investigation-report.md`

That investigation deterministically analyzed 18 death-lifecycle starts across the five accepted post-rim-Flipper-strategy recordings:

- 11 initiated by Flipper collision;
- 7 initiated by enemy-projectile collision;
- 0 inconclusive.

It established several distinct policy limitations. This milestone authorizes correction of only one:

> Before the Test Player moves into a prospective lane, it must reject or avoid that lane when current observable state already shows either a dangerous incoming enemy projectile in that lane or a high-rim Flipper actively pivoting into that lane.

This is a Test Player policy correction, not a production gameplay correction.

## Accepted status and objective

Neal has manually accepted the integrated Test Player strategies as extremely effective for the timing-data objective:

- anticipatory exit strategy;
- exit firing and lane handling;
- enemy-projectile interception and evasion;
- rim-Flipper combat;
- simultaneous movement and firing;
- return to ordinary targeting after immediate danger clears.

All visibly reviewed level exits worked correctly.

The Test Player begins these measurement runs with 20 lives. A few deaths are acceptable. This correction should improve survival and decision quality, but it does not need to eliminate every death.

The correction is not expected to alter timing-data collection significantly. It must not steer enemy firing, manipulate enemy lifetimes to obtain preferred results, or change production timing or firing behavior.

## Exact authorized correction

Add a general development-only Test Player policy guard for the lane the Blaster is considering entering.

Before ordinary targeting or defensive lane selection requests movement into a prospective lane, evaluate that lane using current legitimate snapshot state.

Treat the prospective lane as unsafe when either condition is present:

1. **Observed incoming enemy projectile**

- An active enemy projectile is already in the prospective lane.
- It is moving toward the rim.
- Its current position makes it a relevant immediate or near-immediate entry hazard under the established policy's production-derived movement and threat information.
2. **High-rim Flipper destination**

- A high-rim Flipper is actively pivoting into the prospective lane.
- The prospective lane is the Flipper's current observable destination lane.
- Entering that lane would put the Blaster into the Flipper's known attack destination.

When a proposed lane is unsafe:

- do not knowingly move into it merely to pursue an ordinary target;
- do not knowingly select it as an adjacent “safe” evasion lane;
- select another genuinely safer legal lane when one exists;
- if no safe movement lane exists, preserve the accepted immediate-threat behavior rather than manufacturing movement, teleportation, destruction, invincibility, or hidden state changes;
- continue to allow Fire and movement together when the accepted strategy calls for both.

## Controlling examples from the investigation

The implementation and tests must address the general decision patterns represented by these exact investigated events:

### Flipper destination-lane entry

- Seed 1558015003, tick 4349:
ordinary targeting moved the Blaster into lane 11 while two Flippers were converging into lane 11.
- Seed 1950150346, tick 2484:
after initially evading, ordinary targeting moved the Blaster back into lane 8 while the remaining Flipper continued toward lane 8.
- Seed 1382399979, tick 2565:
ordinary targeting moved the Blaster into lane 3 while a Flipper was already pivoting into lane 3.
- Seed 1382399979, tick 6597:
ordinary targeting moved the Blaster into lane 6 while the Flipper's destination was already lane 6.
- Seed 961028781, before tick 9491:
`GetAdjacentSafeLane` treated lane 11 as safe because it checked the Flipper's current lane rather than its destination lane. The Blaster moved into lane 11, where the Flipper completed its pivot.

### Projectile-lane entry or re-entry

- Seed 1491869523, tick 1163:
ordinary targeting moved the Blaster from lane 1 into lane 0 while a lethal enemy projectile was already near the rim in lane 0.
- Seed 1382399979, tick 3875:
after previously attempting interception and evasion, ordinary targeting returned the Blaster to lane 6 while the known enemy projectile remained in lane 6.

Use these events to establish the required general policy behavior. Do not write seed-specific or tick-specific production conditions.

## Important distinction: prospective movement, not general adjacent-lane omniscience

This milestone does not authorize a broad predictive projectile-avoidance redesign.

The Test Player may inspect current legitimate snapshot state for the lane it is about to enter. It must not read future RNG, future movement, hidden spawn information, or telemetry unavailable to normal policy decisions.

Do not introduce a full trajectory planner.

Do not make the Test Player avoid every lane containing any distant projectile regardless of relevance. Preserve reasonable movement and avoid policy paralysis.

The correction should prevent movement into an already-observable immediate or near-immediate hazard, not prohibit normal movement whenever any projectile exists somewhere in the tube.

If the current snapshot lacks an authoritative field needed to evaluate direction or relevance, add only the smallest read-only development snapshot field required from existing production state. Do not alter production gameplay behavior.

## Explicitly excluded corrections

Do not implement any of the following in this milestone:

### One-Fire continuous-threat latch redesign

Do not change the accepted one-Fire-per-continuous-rim-Flipper-threat behavior.

The death investigation established that the latch suppressed a second Fire request during some multiple-Flipper attacks. Whether a second shot would have arrived in time remains unproven.

Leave this as a separately documented future question.

### Multiple same-lane projectile redesign

Do not introduce a new policy for firing multiple rapid shots at multiple same-lane projectiles.

### Spike-obstructed interception redesign

Do not redesign projectile interception because a Spike may consume a player shot.

Do not change Spike targeting, Spike collision, shot trajectory, or projectile-defense timing.

### Projectile threshold or timing retuning

Do not change:

- the accepted 48-depth-unit projectile threat threshold;
- the accepted interception calculation;
- enemy-projectile speed;
- player-shot speed;
- shot cooldown;
- shot capacity;
- collision thresholds;
- enemy firing cadence.

### Offensive target-selection expansion

Neal observed that the Test Player offensively favors Spikers and does not appear to actively pursue Tankers or below-rim Flippers. When no Spiker is available, it may wait until a Flipper becomes a rim threat.

This remains a known non-blocking limitation.

Do not expand this task into Tanker or below-rim-Flipper offensive targeting.

### Exit strategy changes

Do not change any accepted exit strategy, exit firing, lane selection, preparation, descent, retry, or reconstruction behavior.

### Production changes

Do not change production:

- Flipper behavior;
- Tanker behavior;
- Spiker behavior;
- enemy-projectile behavior;
- player shots;
- collision mechanics;
- enemy admission;
- level configuration;
- RNG;
- timing;
- firing;
- completion;
- scoring;
- life handling.

## Required initial inspection

Before editing:

1. Inspect Git branch, HEAD, upstream, index, tracked worktree, and relevant untracked state.
2. Confirm and preserve the existing dirty worktree from the accepted Test Player milestones.
3. Read the current project instructions.
4. Read the controlling death-attribution report.
5. Read the accepted rim-Flipper correction report.
6. Inspect:
- current adaptive snapshot;
- `CompletionFocusedLevel7Policy`;
- ordinary target movement;
- `GetAdjacentSafeLane`;
- projectile threat evaluation;
- Flipper current and destination lane snapshot fields;
- accepted exit-state branch;
- accepted projectile-defense branch;
- current five-seed and recording-generation tests.
7. Identify the smallest shared prospective-lane safety predicate or helper that prevents inconsistent safety checks between ordinary targeting and defensive lane selection.

Do not perform unrelated ROM, MAME, arcade, image, screenshot, video, or Internet research. Neal has directly specified this development-only Test Player behavior, and the deterministic death-attribution report supplies the implementation evidence.

## Design expectations

Prefer one clear, maintainable prospective-lane safety decision rather than duplicating slightly different conditions across multiple policy branches.

The implementation should distinguish:

- current Blaster lane;
- proposed destination lane;
- enemy projectile lanes and relevant movement state;
- Flipper current lane;
- Flipper destination lane;
- whether the Flipper is actively pivoting;
- Flipper rim height;
- tube topology and legal adjacency.

Preserve deterministic tie-breaking.

Preserve normal movement when the prospective lane is not an established hazard.

Avoid oscillation caused by repeatedly choosing between equally unsafe lanes.

Do not label a lane safe if an observable high-rim Flipper is actively completing a pivot into it.

Do not allow ordinary targeting to immediately undo a valid defensive move by re-entering a still-known hazardous lane.

## Required focused tests

Add or update focused tests proving at least the following:

1. **Ordinary targeting rejects a high-rim Flipper destination lane**

- A target would normally pull the Blaster into the lane.
- A Flipper is visibly pivoting into that prospective lane.
- The policy does not move into it.
2. **Adjacent-safe-lane evaluation rejects a high-rim Flipper destination lane**

- The Flipper's current lane differs from its destination.
- The proposed lane is the Flipper's destination.
- The policy does not classify it as safe.
3. **Ordinary targeting rejects a hazardous projectile lane**

- An incoming projectile is already present in the proposed lane at a relevant threat position.
- The policy does not enter that lane merely to pursue a target.
4. **No immediate re-entry into a known projectile lane**

- The player has just responded defensively.
- The projectile remains a relevant threat in the prior lane.
- Ordinary targeting does not immediately send the player back into it.
5. **Normal lane movement remains available**

- A prospective lane with no qualifying projectile and no high-rim Flipper destination threat remains selectable.
6. **Distant/non-relevant projectile does not paralyze movement**

- A projectile that does not meet the authorized prospective-entry hazard criteria does not make every ordinary movement unsafe.
7. **Movement and Fire remain combinable**

- The new lane guard does not remove accepted simultaneous movement-and-Fire behavior.
8. **Current-lane rim-Flipper combat remains accepted**

- When an attacking rim Flipper should be shot and a shot is available, the policy still requests Fire.
9. **Projectile interception and evasion remain accepted**

- Existing focused projectile-defense tests continue to pass without expectation weakening.
10. **Exit behavior remains accepted**

- Existing exit strategy tests pass unchanged.
11. **No safe alternative**

- If every legal adjacent option is currently unsafe, behavior is deterministic and does not invent an unsafe lane as “safe.”
- The test should assert the intended fallback based on the existing accepted policy rather than introducing a new strategy without justification.

## Five-seed deterministic comparison

After focused tests pass, rerun the same five deterministic Level 7 seeds:

- 1558015003
- 1950150346
- 1382399979
- 1491869523
- 961028781

Retain the same scenario configuration:

- Level 7 start;
- 20 starting lives;
- normal mortality;
- Super Zapper disabled;
- requested 27.34375 Hz enemy-firing opportunities;
- 12,000-tick maximum.

Compare the results with the accepted post-rim-Flipper-strategy recordings.

For each seed report:

- final displayed level;
- final state;
- remaining lives;
- completed deaths;
- pending death lifecycle at the boundary, if any;
- total ticks;
- projectile Fire/evasion policy counts if already available;
- whether a prospective hazardous lane was rejected, if measured;
- whether any death still follows the specific destination-lane or hazardous-projectile-lane entry pattern;
- whether seed 961028781 continues to progress beyond Level 7;
- whether all observed exit transitions remain normal in the deterministic state evidence.

Do not invent counters or broaden instrumentation merely for a fuller table. If exact prospective-lane rejection counts are unavailable without unnecessary instrumentation, state that clearly.

## Death comparison

Use the existing death-attribution findings as the baseline.

Determine, using bounded deterministic analysis, whether the correction naturally removes or changes the previously confirmed deaths represented by:

- Flipper destination-lane entry;
- adjacent-lane projectile entry;
- known projectile-lane re-entry;
- unsafe adjacent-lane selection involving a Flipper destination.

Do not require all deaths to disappear.

Deaths caused by the excluded latch, multiple-projectile, Spike-obstruction, or too-late-interception cases may remain.

If new deaths occur, classify their immediate production causes only as far as existing passive evidence permits. Do not expand automatically into another full death-attribution milestone.

## Fresh recordings required

If the five candidate runs complete normally, create five fresh deterministic recordings for Neal's manual visual acceptance.

Do not overwrite or modify any prior recording.

Use descriptive filenames ending in:

`post-prospective-lane-safety.json`

Validate every new recording through `GameplayPlaybackSession` or the established production playback path, matching at least:

- final displayed level;
- final state;
- remaining lives;
- score;
- complete frame boundary.

Also validate each file through the production headless playback CLI if that remains the established recording-validation method.

## Complete playback commands required

At the end of the report and in the final response, provide five complete one-line PowerShell commands, one per seed, using the actual generated filenames and full paths.

Each line must be ready to copy and paste from:

`C:\Users\nrnob\source\repos\Tempest`

Label each command by seed:

- Seed 1558015003
- Seed 1950150346
- Seed 1382399979
- Seed 1491869523
- Seed 961028781

Use this form with the actual filename:

`dotnet run --project src\Tempest.Game -- --playback-file "C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\ACTUAL-FILENAME.json"`

Do not output placeholders, command fragments, wrapped commands, or instructions requiring Neal to substitute anything.

## Manual acceptance checklist

Do not launch the interactive game.

Neal will visually review the five recordings.

The report should ask Neal to verify:

- the Blaster no longer knowingly moves into a high-rim Flipper's visible destination lane;
- the Blaster no longer knowingly moves or immediately returns into a lane containing an already-observed dangerous projectile;
- ordinary targeting continues when prospective lanes are safe;
- the player does not freeze or oscillate because of over-conservative lane rejection;
- rim-Flipper shooting remains effective;
- projectile interception and evasion remain effective;
- movement and Fire still occur together appropriately;
- all level exits remain correct;
- seed 961028781 continues progressing normally;
- the strategy remains useful for timing-data collection.

## Validation sequence

Use bounded commands and explicit VSTest hang timeouts.

Run, in this order:

1. focused prospective-lane safety tests;
2. existing rim-Flipper combat tests;
3. existing projectile-defense tests;
4. existing accepted exit-strategy tests;
5. the five deterministic Level 7 seed comparison;
6. five recording generation and replay validation;
7. relevant neighboring headless/player/projectile regression selection;
8. production headless playback CLI validation for all five new recordings;
9. Release solution build with an explicit process bound;
10. `git diff --check`.

A full solution test-suite run is not automatically required because this is a bounded development-only policy correction. Run it only if:

- project instructions require it;
- the change unexpectedly crosses a broader surface;
- focused or neighboring validation indicates a need.

If the full suite is not run, state that explicitly.

No canceled, stalled, hung, timed-out, blocked, terminated, or incomplete command may be reported as a pass.

Do not weaken tests merely to preserve the candidate.

## Security and stall handling

Do not weaken or bypass Windows Application Control, Smart App Control, Code Integrity, or related security.

If a generated executable, DLL, testhost, or command is blocked:

- do not enter a retry loop using the same artifact;
- do not substitute stale binaries;
- try only a materially different safe route when justified;
- otherwise stop and report the exact artifact, command, error, completed work, remaining validation, and required handoff.

All long tests, replay loops, simulations, and processes must have explicit bounds.

## Stop conditions

Stop and report **PARTIAL** or **BLOCKED** if:

- implementation requires changing production gameplay;
- the current recordings cannot be replayed against the current source;
- the prospective-lane rule requires hidden or future information;
- accepted rim-Flipper, projectile-defense, or exit behavior regresses;
- deterministic movement becomes paralyzed or oscillatory;
- seed-specific logic appears necessary;
- unrelated dirty work makes safe implementation impossible;
- required validation fails, stalls, times out, is canceled, or is blocked;
- the candidate materially changes enemy-firing timing or production behavior.

Do not broaden scope to repair excluded strategy limitations.

## Required implementation report

The report must include:

1. Executive disposition:

- implementation candidate status;
- automated validation status;
- manual acceptance pending.
2. Starting repository state:

- branch;
- HEAD;
- upstream;
- pre-existing tracked and untracked work;
- confirmation that prior accepted candidate work was preserved.
3. Controlling evidence:

- death-attribution report;
- exact confirmed policy limitation addressed;
- accepted strategies that remain frozen.
4. Root cause:

- why ordinary targeting or adjacent-safe-lane selection could enter a known hazardous lane;
- whether inconsistent lane checks were duplicated across branches.
5. Implementation:

- prospective-lane safety predicate/helper;
- projectile hazard rule;
- high-rim Flipper destination rule;
- fallback and deterministic tie-breaking;
- snapshot additions, if any;
- confirmation that no production gameplay changed.
6. Evidence classification:

- Neal-specified Test Player behavior;
- development-only policy;
- production-derived read-only state;
- automated evidence;
- unresolved limitations.
7. Focused validation:

- exact tests and results;
- no weakened expectations.
8. Five-seed comparison:

- before/after outcomes;
- relevant deaths;
- progression;
- remaining lives;
- boundary states.
9. Recording/replay validation:

- actual filenames;
- sizes;
- frame counts;
- final-state equality;
- CLI results.
10. Complete playback commands:

- five ready-to-paste one-line commands.
11. Scope compliance:

- no latch redesign;
- no projectile retuning;
- no Spike-interception redesign;
- no offensive-target expansion;
- no exit changes;
- no production changes.
12. Remaining manual acceptance:

- concise checklist from this prompt.
13. Repository disposition:

- complete changed-path list;
- no unrelated changes;
- no stage, commit, or push.
14. Closeout readiness:

- whether the candidate is ready for Neal's manual visual testing;
- do not claim final acceptance before Neal reports it.

## Repository safety

Preserve all pre-existing work.

Do not use destructive reset, checkout, clean, broad restore, silent stash, or equivalent cleanup.

Do not modify, delete, rename, normalize, relocate, or overwrite:

- prior recordings;
- screenshots;
- videos;
- ROM/reference assets;
- `TEMP/` or `Temp/`;
- personal scratchpads;
- unrelated AI logs;
- unrelated tracked or untracked files.

The only authorized new recordings are the five fresh post-prospective-lane-safety files.

Do not stage, commit, or push.

## Final response

Give Neal:

- concise description of the implemented prospective-lane correction;
- focused and neighboring validation results;
- five-seed before/after summary;
- whether the specifically addressed death patterns remained;
- remaining known excluded limitations;
- manual acceptance status;
- report path;
- five complete copy/paste playback commands.

TEMPEST-END-HEADLESS-PLAYER-PROSPECTIVE-LANE-SAFETY-CORRECTION
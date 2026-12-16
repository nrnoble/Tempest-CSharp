READ THIS ENTIRE USER-PROVIDED TASK BEFORE TAKING ANY ACTION.

FAIL-CLOSED TASK-INTEGRITY CHECK

Before using tools, reading project files, running commands, changing files, or taking any repository action:

1. Locate the unique completion token near the end of this user-provided task.
2. Verify that exactly one complete token beginning with "TEMPEST-" appears on a line by itself in the user-provided task.
3. VS Code/agent-generated reminders, tagged-file information, attachment metadata, open-editor context, or other automatically appended context may appear after the token. That does not invalidate the token.
4. This check exists to detect an incomplete or truncated USER TASK, not appended agent context.
5. If exactly one complete TEMPEST- token cannot be found, STOP before any project or repository action and explain why.

IMPORTANT VS CODE CONTEXT RULE

Ignore open files, open editor tabs, automatically attached editor context, and other material VS Code may present merely because it is currently open.

Do not treat an open file as part of this task unless this prompt explicitly identifies it as relevant or you independently determine that it must be inspected as part of the repository investigation.

Do not modify, analyze, or incorporate unrelated open files into the work.

PROJECT

C:\Users\nrnob\source\repos\Tempest

MILESTONE

Headless Test Player Level 7 rim-Flipper combat strategy correction.

PURPOSE

Correct the development-only adaptive Test Player's handling of Flippers that have reached the rim.

The current behavior has already demonstrated a failure mode in seed 961028781: rim Flippers can remain alive while the Test Player repeatedly evades them. Those surviving rim Flippers can prevent further useful wave progression, while the Blaster successfully continues evading them until the bounded run times out.

Do NOT implement a special "stalled level" detector or seed-specific workaround.

The actual problem is the Test Player's general tactical priority toward an attacking rim Flipper.

NEAL'S REQUIRED RIM-FLIPPER STRATEGY

Treat the following as the controlling Test Player behavior for this milestone.

When a Flipper on the rim is in the process of flipping onto the Blaster's lane:

1. The Blaster's FIRST OPTION is to shoot and destroy the Flipper.

2. If a normal Blaster shot is available, the Test Player should request Fire at the practical time when the Flipper is flipping onto the Blaster's lane.

3. One successful Blaster shot is sufficient to destroy the Flipper. Do not add unnecessary repeated-fire behavior merely because the Flipper is on the rim.

4. Do NOT automatically evade a rim Flipper merely because it is a threat.

5. If no player shot is available, then the Blaster should evade the attacking Flipper.

6. Evasion can occur by:
   - moving underneath/past the flipping Flipper when that is a safe viable escape, or
   - moving away from the Flipper.

7. MOVEMENT AND FIRING ARE NOT MUTUALLY EXCLUSIVE.
   The Blaster can fire while moving.

   In particular, it is valid for the Blaster to move underneath a flipping Flipper while simultaneously firing the shot intended to destroy it.

8. Survival has priority over ordinary offensive targeting.

   The Test Player may:
   - destroy rim Flippers;
   - shoot incoming enemy projectiles;
   - evade incoming enemy projectiles;
   - evade a rim Flipper when no shot is available;
   - continue targeting enemies coming up the tube when circumstances permit.

   But ordinary targeting of enemies coming up the tube must not take priority over avoiding an immediate Blaster death.

9. After the immediate rim-Flipper/projectile danger is resolved, resume the normal completion-focused targeting strategy.

10. Do not make the Test Player unrealistically omniscient. Decisions must continue to use legitimate read-only game-state information available to the development Test Player.

TACTICAL PRIORITY

Implement the strategy according to this conceptual priority:

1. Immediate survival threats.
2. Practical destruction of an attacking rim Flipper when a player shot is available.
3. Incoming enemy-projectile defense, using the already accepted projectile-defense strategy.
4. Evasion when an immediate threat cannot safely be destroyed.
5. Ordinary targeting of enemies coming up the tube.
6. Normal level-completion behavior.

This list is a behavioral priority guide, not a requirement to force the implementation into six hard-coded mutually exclusive branches.

In particular, firing and movement can occur simultaneously.

IMPORTANT: PROJECTILE DEFENSE IS ACCEPTED

Neal has manually accepted the current enemy-projectile defense strategy as good enough for the testing objective.

Do NOT redesign, retune, or optimize the accepted projectile-defense strategy.

Preserve its existing ability to:
- recognize credible incoming enemy projectiles;
- intercept them using ordinary Blaster fire when practical;
- evade when interception is unavailable;
- retain an evasion direction instead of oscillating;
- return to ordinary targeting after the projectile threat clears.

Integration with rim-Flipper combat is required only where necessary so both capabilities can operate coherently.

IMPORTANT: EXIT STRATEGY IS ACCEPTED

The existing Level 7 exit strategy has already passed Neal's manual acceptance and is good enough.

Do not redesign or retune exit behavior.

Preserve exit handling as the appropriate higher-level state behavior when the level has actually entered its exit sequence.

SEED 961028781

Use seed 961028781 as an important deterministic regression scenario because its previous 12,000-tick run exposed the rim-Flipper avoidance loop.

However:

- do not special-case this seed;
- do not implement logic keyed to this seed;
- do not implement a timeout/stall detector simply to make this seed finish;
- do not manufacture completion.

The general rim-Flipper combat correction should naturally address the underlying behavior.

If this seed still times out for a DIFFERENT reason after the correction, report the observed reason rather than expanding scope automatically.

PRESERVE TESTING OBJECTIVE

This Test Player is development/test infrastructure.

It does not need to become a perfect or expert Tempest player.

The goal is competent, scenario-appropriate play that survives and progresses well enough to collect useful gameplay and enemy-firing evidence.

Do not optimize unrelated strategy merely to improve completion percentages.

Scenario-driven intentionally non-optimal play remains valid for future tests.

PRODUCTION GAMEPLAY BOUNDARY

Prefer to keep this correction entirely in development/test-player policy and supporting development-only snapshot/test infrastructure.

Do NOT alter production gameplay merely to make the Test Player successful.

Do not change:

- production Flipper behavior;
- rim-Flipper movement;
- rim-Flipper speed;
- player-shot mechanics;
- player-shot capacity;
- shot cooldown;
- collision rules;
- enemy projectile behavior;
- enemy firing frequency;
- enemy firing governor;
- RNG behavior;
- Tanker/Spiker/Flipper firing rules;
- level configuration;
- enemy admission/concurrency;
- Super Zapper behavior;
- production level-completion rules.

If the requested Test Player strategy cannot be implemented without a production gameplay change, STOP and report the conflict rather than silently changing production behavior.

FIRST: INSPECT CURRENT IMPLEMENTATION

Before editing, inspect the current adaptive Level 7 policy and relevant accepted reports/tests so you understand:

- existing rim-Flipper threat detection;
- existing same-lane firing;
- the accepted projectile-defense branch;
- movement/evasion state;
- simultaneous movement + Fire representation in PlayerInput;
- existing exit-state priority;
- the five deterministic Level 7 seed scenarios;
- recording generation and replay infrastructure.

Confirm the actual reason the current policy suppresses firing when a rim Flipper is treated as an immediate threat.

Do not perform unrelated arcade/ROM research. This is a Test Player policy correction based on Neal's explicitly specified desired behavior.

IMPLEMENTATION EXPECTATION

Make the smallest maintainable general correction that implements Neal's strategy.

Avoid:
- seed-specific conditions;
- Level-7-specific hacks where the same development Test Player behavior can remain general;
- arbitrary stall timers;
- hidden teleportation or state manipulation;
- synthetic destruction of Flippers;
- bypassing normal production shot/collision mechanics;
- changes made solely to force tests to pass.

The Test Player must destroy a rim Flipper through ordinary PlayerInput and normal production Blaster-shot/collision behavior.

TESTING

Add or update focused automated tests that demonstrate, at minimum:

1. Rim Flipper flipping into the Blaster lane + player shot available:
   - Test Player requests Fire rather than merely suppressing fire and fleeing.

2. Rim Flipper flipping into the Blaster lane + shot unavailable:
   - Test Player selects a viable evasive response.

3. Rim Flipper threat + movement appropriate + shot available:
   - Test Player can request movement AND Fire together.

4. The resulting shot uses ordinary production gameplay and can destroy the Flipper normally.

5. Incoming enemy-projectile defense remains operational.

6. Projectile defense and rim-Flipper defense do not create obvious mutually exclusive behavior that leaves the Blaster unnecessarily defenseless.

7. Once the immediate threat clears, ordinary tube-enemy targeting resumes.

8. Accepted exit behavior remains unchanged.

9. Seed 961028781 no longer enters the previously observed endless rim-Flipper evasion behavior, if the general correction naturally resolves it.

Do not assert more than the telemetry/tests can actually prove.

FIVE-SEED BOUNDED RUN

After focused validation passes, rerun the SAME five deterministic Level 7 seeds used by the accepted projectile-defense milestone:

1558015003
1950150346
1382399979
1491869523
961028781

Use the same relevant scenario configuration and bounded-run methodology unless a current authoritative test/report establishes that a mechanical update is required.

Compare results with the immediately preceding post-projectile-defense runs.

Report for each seed, where existing instrumentation allows:

- final level/state;
- ticks;
- lives/deaths;
- rim-Flipper offensive Fire decisions;
- rim-Flipper evasions caused by unavailable shots;
- simultaneous move+Fire decisions if measurable;
- projectile defensive Fire decisions;
- projectile evasions;
- timeout/GameOver/completion result.

Do not invent counters merely to make the comparison look complete. If exact attribution is unavailable, state that clearly.

VISIBLE PLAYBACK RECORDINGS REQUIRED

Generate fresh deterministic playback recordings for ALL FIVE post-rim-Flipper-strategy runs if the current recording machinery supports doing so consistently with the previous milestone.

These recordings are specifically for Neal's manual visual acceptance.

Validate that each generated recording can be replayed through the normal production playback path.

CRITICAL USER HANDOFF REQUIREMENT

At the end of the report AND in your final response, provide Neal with FIVE COMPLETE COPY/PASTE COMMAND LINES, one for each recording.

Neal must NOT have to:
- substitute a filename;
- substitute a seed;
- fill in a path;
- combine command fragments;
- infer quotation marks;
- edit a placeholder.

Each command must be fully complete and ready to paste directly into a PowerShell terminal opened at:

C:\Users\nrnob\source\repos\Tempest

Use the actual generated filename and actual full recording path.

Provide the commands separately and clearly label them by seed:

Seed 1558015003
Seed 1950150346
Seed 1382399979
Seed 1491869523
Seed 961028781

The intended command form is the project's normal visible playback route, for example:

dotnet run --project src\Tempest.Game -- --playback-file "C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\ACTUAL-FILENAME.json"

That line is an EXAMPLE OF THE REQUIRED COMMAND FORM ONLY.

Do not literally use ACTUAL-FILENAME.json.

Use the real filename generated for each seed.

Each of the five final commands must be on one complete line so Neal can copy/paste it without modification.

MANUAL ACCEPTANCE

Do not launch the interactive game for Neal.

Stop after automated validation and recording/replay validation.

Manual visual acceptance remains Neal's responsibility.

The report should identify the most useful things for Neal to watch:

- Does the Blaster shoot a Flipper as it flips onto the Blaster's lane?
- Does it ordinarily prefer that shot over simply running away?
- When no shot is available, does it successfully evade?
- Can it visibly move and shoot when appropriate?
- Does the Blaster continue defending itself against incoming enemy projectiles?
- Does it resume ordinary enemy targeting once immediate danger clears?
- Does seed 961028781 now avoid the previous endless rim-Flipper chase?
- Does accepted exit behavior remain correct?

VALIDATION DISCIPLINE

Run focused policy/unit tests first.

Then run the bounded five-seed scenario and recording/replay validation.

Run the relevant neighboring headless/player/projectile regression selection.

Run a Release build.

Run git diff --check.

All potentially long-running operations must have explicit time, iteration, process, simulation-tick, or VSTest hang-timeout bounds.

If a test, build, replay, or command stalls, times out, is canceled, or is blocked, do not report it as passed.

Do not weaken Windows security controls or bypass Application Control.

If validation becomes blocked, preserve the worktree and report exactly:
- what completed;
- what is blocked;
- the command;
- the artifact/error;
- remaining validation;
- what Neal would need to do next.

Do not enter indefinite retry loops.

FULL TEST SUITE

A full solution test-suite run is not automatically required for this focused candidate unless:
- repository instructions require it;
- the change unexpectedly affects a broader surface;
- focused/neighboring validation exposes a reason it is necessary.

If it is not run, state that explicitly.

REPORTING

Create a substantial implementation report under the normal AI-Logs/Reports convention.

Save this complete prompt under the corresponding AI-Logs/Prompts convention.

The report must clearly separate:

- Neal-specified Test Player behavior;
- existing production mechanics;
- development-only policy changes;
- automated evidence;
- observations/hypotheses;
- unresolved issues;
- manual acceptance status.

Explicitly state that the projectile-defense strategy was already manually accepted before this milestone and was not reopened for redesign.

Explicitly state that the exit strategy was already manually accepted and was not reopened for redesign.

State whether seed 961028781's former endless rim-Flipper evasion loop was resolved by the general strategy correction.

Do not claim arcade fidelity from these tests.

REPOSITORY SAFETY

Inspect git status and current HEAD before edits.

Preserve pre-existing tracked and untracked work.

Do not delete, overwrite, revert, stage, commit, or push unrelated work.

Do not commit or push during this milestone unless Neal separately authorizes closeout after manual acceptance.

Do not modify protected recordings, ROM/reference material, screenshots, videos, or unrelated user assets except for creation of the explicitly required new five playback recordings in the established UserData/GameplayRecordings location.

COMPLETION STATUS

This milestone is NOT fully accepted merely because automated tests pass.

Report it as an implementation candidate pending Neal's manual visual acceptance.

If the implementation and automated validation succeed, finish by giving Neal the five complete copy/paste playback command lines.

TEMPEST-RIM-FLIPPER-COMBAT-STRATEGY-CORRECTION
TEMPEST-END-RIM-FLIPPER-COMBAT-STRATEGY-CORRECTION

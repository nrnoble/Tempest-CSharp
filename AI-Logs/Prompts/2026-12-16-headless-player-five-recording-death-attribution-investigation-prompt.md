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

**READ-ONLY INVESTIGATION**

Do not implement a correction in this milestone.

Do not modify production source, Test Player policy, tests, recordings, configuration, durable specifications, or existing historical reports.

The only authorized repository additions are:

- the saved copy of this prompt under `AI-Logs/Prompts`;
- one new investigation report under `AI-Logs/Reports`.

Do not stage, commit, or push.

## Investigation title

Headless Test Player five-recording death-attribution investigation.

## Context and accepted status

Neal has manually reviewed the five post-rim-Flipper-strategy visible playbacks and accepted the integrated Test Player strategies as extremely effective for the timing-data objective.

The following behavior is manually accepted and must not be reopened or redesigned in this investigation:

- anticipatory exit strategy;
- exit firing and lane handling;
- enemy-projectile interception and evasion;
- rim-Flipper combat;
- simultaneous movement and firing;
- return to ordinary targeting after immediate danger clears.

Neal observed no exit problems. All visibly reviewed levels exited correctly.

The five candidate runs progressed substantially and lost only a few lives:

- seed 1558015003: 4 deaths;
- seed 1950150346: 3 deaths;
- seed 1382399979: 4 deaths;
- seed 1491869523: 3 deaths;
- seed 961028781: 3 deaths.

A few deaths are acceptable for the current timing-data objective because these scenarios begin with 20 lives. This investigation is not required to justify the accepted strategy or block closeout.

The purpose is to determine, while the evidence is current, whether the existing five runs establish why those deaths occurred so that a future correction can be properly scoped if Neal later chooses to address them.

## Recordings to analyze

Analyze these five existing recordings without modifying or overwriting them:

1. `UserData\GameplayRecordings\level7-seed-1558015003-20-lives-completion-focused-27.34375hz-post-rim-flipper-strategy.json`
2. `UserData\GameplayRecordings\level7-seed-1950150346-20-lives-completion-focused-27.34375hz-post-rim-flipper-strategy.json`
3. `UserData\GameplayRecordings\level7-seed-1382399979-20-lives-completion-focused-27.34375hz-post-rim-flipper-strategy.json`
4. `UserData\GameplayRecordings\level7-seed-1491869523-20-lives-completion-focused-27.34375hz-post-rim-flipper-strategy.json`
5. `UserData\GameplayRecordings\level7-seed-961028781-20-lives-completion-focused-27.34375hz-post-rim-flipper-strategy.json`

These are protected user recordings. Read and replay them only as necessary for this investigation. Do not edit, normalize, regenerate, rename, relocate, or overwrite them.

## Neal's observations and hypotheses

Neal does not yet know why the deaths occurred.

One possible explanation is:

- two Flippers may occupy or flip toward the same Blaster lane together;
- the Test Player requests one shot for the continuous rim-Flipper threat;
- that shot destroys the first Flipper;
- the second Flipper remains and destroys the Blaster.

This is a **hypothesis**, not an accepted cause.

Another possible explanation is:

- the Test Player sometimes does not evade or intercept an enemy projectile coming up the tube.

This is also a **hypothesis**, not an accepted cause.

Do not assume either explanation is correct. Investigate every death independently.

## Objective

Determine the cause of every recorded Blaster death across all five runs as precisely as the existing production state, recording data, deterministic replay, collision paths, and development-only observation seams allow.

For each death, attempt to identify:

1. exact seed;
2. displayed level;
3. simulation tick or recording frame;
4. Blaster lane and relevant movement state;
5. exact production collision path that initiated death;
6. responsible object type, if established:
- Flipper;
- Tanker;
- Spiker;
- enemy projectile;
- Spike;
- Pulsar;
- Fuseball;
- another established production cause;
7. responsible object identity or collection index if available and reliable;
8. the object's lane, height/depth, destination lane, movement state, and other relevant state immediately before collision;
9. Test Player input and policy decision immediately before collision:
- Fire;
- movement direction;
- simultaneous movement and Fire;
- no input;
- defensive branch;
- ordinary targeting branch;
- exit branch;
10. whether a normal player shot was available;
11. whether a shot was requested;
12. whether the requested shot was actually created;
13. whether an existing shot was already in flight;
14. whether multiple simultaneous or near-simultaneous threats were present;
15. whether the death was avoidable under the accepted policy;
16. if avoidable, the first incorrect or insufficient policy decision;
17. if not avoidable from the available snapshot and normal mechanics, why not;
18. confidence and evidence classification.

## Required causal discipline

Do not classify a nearby object as the killer merely because it was present before death.

Trace the actual production death transition and collision call path wherever possible.

A cause is **CONFIRMED** only if the evidence establishes that a specific production collision or state transition invoked the Blaster death lifecycle.

Use these result categories:

- **CONFIRMED**: the exact production cause and relevant object are established;
- **STRONGLY SUPPORTED**: evidence identifies the likely cause but lacks one exact identity or call-site fact;
- **INCONCLUSIVE**: available recording/snapshot/replay evidence cannot establish the cause;
- **NOT A DEATH**: an apparent life/state change was caused by another established lifecycle event rather than a new collision death.

Do not convert correlation, temporal proximity, or Neal's hypotheses into confirmed causes.

## Investigation approach

Use the smallest safe read-only method.

First inspect:

- the current project instructions;
- the accepted rim-Flipper strategy report;
- relevant current Test Player policy and snapshot code;
- player death lifecycle;
- all production collision paths capable of initiating player death;
- recording/replay input semantics;
- existing passive telemetry and diagnostic seams;
- tests that already observe player deaths or collision causes.

Then perform bounded deterministic replays of the five exact recordings.

You may create temporary diagnostic code or scripts **outside the repository** if needed, provided they:

- do not alter production behavior;
- do not alter policy decisions;
- do not alter timing, RNG, ordering, or recording input;
- do not become repository files;
- are removed or left only in an agent/session temporary location;
- are described in the report.

If the current executable or test architecture already has a passive observation seam that can establish the collision caller without repository modification, use it.

If exact attribution would require a repository code change, do not make that change in this read-only milestone. Instead:

1. identify the missing information;
2. identify the smallest future passive instrumentation seam that would provide it;
3. explain why that instrumentation would not alter gameplay or policy decisions;
4. leave implementation for a separately authorized milestone.

## Required per-death timeline

For every death, capture a bounded timeline around the event.

Use a sufficiently small window to show the causal sequence without generating an unbounded trace. A reasonable starting point is approximately 10–30 simulation ticks before death through the start of the death lifecycle, but adjust narrowly if the mechanics require a slightly different bound.

The timeline should show only relevant changes, such as:

- Blaster lane and movement;
- policy branch and requested input;
- shot availability;
- player-shot creation and relevant shot lane/height;
- rim-Flipper lane and destination-lane changes;
- multiple Flippers converging on one lane;
- relevant enemy-projectile lane/height/movement;
- relevant Spike or other enemy collision state;
- exact death-trigger transition.

Do not dump thousands of unchanged per-tick records into the report.

## Specific hypotheses to test

### Hypothesis A: two rim Flippers in one attacking lane

For each death involving a rim Flipper, determine whether:

- more than one Flipper occupied or targeted the Blaster lane;
- two Flippers were pivoting together or closely enough to form one continuous observed threat;
- the one-Fire-per-continuous-threat latch suppressed a necessary second shot;
- the first shot destroyed one Flipper;
- a second Flipper then caused the death;
- a second shot was available before collision;
- the accepted policy could have observed and distinguished the second Flipper.

Do not assume that two nearby Flippers mean this hypothesis is proven.

### Hypothesis B: incoming enemy projectile not handled

For each death involving or near an enemy projectile, determine whether:

- the projectile met the policy's credible-threat criteria;
- it was represented correctly in the snapshot;
- the policy selected interception or evasion;
- the action was requested;
- the requested shot or movement was executed;
- another threat overrode or conflicted with the projectile response;
- the projectile caused the actual production collision;
- the existing 48-depth-unit threshold or interception estimate was relevant.

The accepted projectile-defense strategy must not be retuned during this investigation.

### Hypothesis C: another production threat

Do not limit the investigation to Neal's two hypotheses.

Check every established player-death source and report any different confirmed cause, including collisions involving Spikes, Spikers, Tankers, Pulsars, Fuseballs, exit descent, reconstruction state, or another production mechanic.

## Strategy limitations outside immediate scope

Neal also observed a separate non-blocking offensive-strategy limitation:

- the Test Player visibly targets Spikers coming up the tube;
- it handles Flippers primarily when they become defensive rim threats;
- it does not appear to actively target Tankers or below-rim Flippers;
- when no Spiker is available, it may wait until a Flipper becomes a rim threat.

Record this as a manually observed, non-blocking strategy limitation for future work.

Do not investigate or fix that offensive-target-selection limitation in this death-attribution task unless it directly explains a specific death. Do not expand this task into a general strategy redesign.

## Required report structure

Create:

`AI-Logs/Reports/2026-12-16-headless-player-five-recording-death-attribution-investigation-report.md`

Save this complete prompt as:

`AI-Logs/Prompts/2026-12-16-headless-player-five-recording-death-attribution-investigation-prompt.md`

The report must include:

1. **Executive conclusion**

- number of deaths analyzed;
- number CONFIRMED;
- number STRONGLY SUPPORTED;
- number INCONCLUSIVE;
- whether one common cause explains all deaths;
- whether Neal's two-Flipper hypothesis is confirmed, rejected, supported, or unresolved;
- whether missed enemy projectiles are confirmed, rejected, supported, or unresolved.
2. **Authority and scope**

- read-only investigation;
- accepted strategies remain frozen;
- no implementation authorization;
- no production or Test Player behavior changed.
3. **Death-source architecture**

- concise list of production mechanisms capable of initiating player death;
- exact relevant call paths;
- which information is available during deterministic replay.
4. **Per-seed summary**

- every death listed in chronological order;
- tick/frame, displayed level, cause category, responsible object if known, confidence, and short explanation.
5. **Per-death causal timelines**

- concise bounded timelines for each death.
6. **Hypothesis evaluation**

- two-Flipper/single-shot hypothesis;
- unhandled-projectile hypothesis;
- any additional cause discovered.
7. **Policy-versus-execution distinction**
For every avoidable or suspicious death, distinguish:

- policy selected the wrong action;
- policy lacked necessary observable state;
- correct action was requested but production input/shot allocation could not execute it;
- action executed but timing was insufficient;
- collision was unavoidable under the available state and normal mechanics;
- evidence insufficient.
8. **Impact on accepted testing objective**

- whether the few deaths materially affect timing-data collection;
- preserve Neal's decision that a few deaths with 20 starting lives are acceptable unless direct evidence establishes otherwise.
9. **Future correction readiness**
Choose exactly one:

- **NO CORRECTION WARRANTED**
- **CAUSE ESTABLISHED — READY FOR SEPARATE BOUNDED CORRECTION**
- **PARTIAL CAUSE ESTABLISHED — PASSIVE INSTRUMENTATION NEEDED**
- **INCONCLUSIVE — EXISTING RECORDINGS CANNOT ATTRIBUTE DEATHS**
10. **Smallest future action**

- if correction-ready, describe the smallest future behavior correction without implementing it;
- if instrumentation is needed, describe the smallest passive instrumentation addition without implementing it;
- if no correction is warranted, explain why.
11. **Validation and execution bounds**

- exact commands;
- replay count;
- tick/frame bounds;
- process timeouts;
- whether every recording reproduced its accepted final state;
- any failure, timeout, cancellation, or blocker.
12. **Repository disposition**

- changed paths;
- confirmation that only the prompt and report were added;
- no stage, commit, or push.

## Stop conditions

Stop and report **PARTIAL** or **BLOCKED** if:

- deterministic replay no longer reproduces the accepted final state;
- required recordings are missing or invalid;
- exact analysis would require altering production behavior;
- a required command is blocked by Windows security;
- analysis makes no meaningful progress within a bounded run;
- repository state makes read-only investigation unsafe;
- the investigation discovers that current uncommitted source no longer corresponds to the recordings and cannot safely reconstruct the correct replay state.

Do not weaken security, use stale binaries as evidence, silently repair recordings, or enter repeated retry loops.

Canceled, stalled, hung, timed-out, blocked, or incomplete work is not a pass.

## Manual visual boundary

Do not launch the interactive game.

Do not inspect screenshots, videos, contact sheets, or unrelated visual assets.

The five JSON recordings are explicitly authorized for deterministic read-only replay and state analysis, not visual frame extraction.

Neal has already completed visual manual acceptance of the integrated strategy.

## Final response

Give Neal a concise summary containing:

- deaths analyzed;
- confirmed cause counts;
- whether the two-Flipper hypothesis occurred;
- whether enemy-projectile deaths occurred;
- whether any other cause occurred;
- whether a future correction is ready to scope;
- the report path;
- confirmation that no gameplay or Test Player behavior changed.

Do not provide a closeout/commit recommendation that conceals unresolved attribution. The accepted strategy can still be closed out with deaths documented as known non-blocking limitations if exact causes remain unresolved.

TEMPEST-END-HEADLESS-PLAYER-FIVE-RECORDING-DEATH-ATTRIBUTION-INVESTIGATION
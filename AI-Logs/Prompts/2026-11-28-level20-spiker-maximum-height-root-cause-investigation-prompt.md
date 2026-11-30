# Tempest Level 20 Spiker Maximum-Height, Growth, and Retreat-Boundary Investigation

## FAIL-CLOSED COMPLETION-TOKEN CHECK

Read the entire user-provided task before taking any action.

Before tools, files, commands, modifications, tests, builds, temporary variants, implementation, or repository actions:

1. Locate the completion token near the end of this user-provided task.
2. Verify exactly one complete token beginning with `TEMPEST-END-` appears on a line by itself.
3. The token may contain only uppercase ASCII letters, digits, and hyphens after `TEMPEST-END-`.
4. VS Code or agent-generated reminders, tagged-file information, attachment metadata, and other system-generated context after the user's completion token do not invalidate it.
5. This check exists only to detect an incomplete or truncated user task.
6. If exactly one valid standalone token cannot be found, STOP before any project or repository action and explain why.

The unique completion token is the final standalone line below.

---

# Task

Perform a **bounded read-only root-cause investigation of Level 20 Spiker maximum-height and retreat behavior**.

Do not implement a correction.

The preceding generic Spiker correction fixed the Level 20 stationary/deep-end defect:

- Level 20 now uses the correct ROM `$D0` speed row;
- Level 20 Spikers move at the bounded `1.5f` host translation;
- Spikers can advance into normal combat space;
- ordinary Blaster shots can destroy active Spikers;
- the former stationary-Spiker completion deadlock is resolved by normal gameplay;
- automated validation passed.

Neal's continuing manual test now establishes a distinct remaining defect or fidelity discrepancy:

- Level 20 Spikers move away from the tube bottom.
- Level 20 Spikers can now be destroyed normally.
- During repeated manual testing, no Level 20 Spiker has reached farther than approximately halfway up the tube, and the observed maximum may be below halfway.
- Arcade/MAME Spikers should be capable of reaching their maximum height just below the rim.
- In accepted earlier C# levels with Spikers, including Level 15, Spikers can reach just below the rim and behave as expected.
- Therefore, restoring positive movement did not fully restore the expected Level 20 growth/climb envelope.

The central question is:

> Why does the shared Level 20 Spiker lifecycle reverse, retreat, convert, return, or otherwise stop climbing substantially before the near-rim maximum reached by accepted Spikers on earlier eligible levels?

Determine the exact cause and produce an implementation-ready generic correction plan.

Do not tune a height visually.

Do not assume movement speed itself is the remaining defect.

Do not create a Level 20-only Spiker actor or height override.

---

# Manual evidence to record

Record:

**MANUAL LEVEL 20 SPIKER FOLLOW-UP RESULT**

After the bounded generic speed correction:

- Level 20 Spikers now advance from the deep end.
- Level 20 Spikers are now normally destroyable by Blaster shots.
- The previous stationary-Spiker deadlock is fixed.
- Level 20 is not yet accepted because Spiker climb/growth extent remains incorrect or unproven.
- No observed Level 20 Spiker has climbed farther than approximately 50 percent of the tube.
- The observed maximum may be below 50 percent.
- Expected arcade/MAME behavior permits Spikers to reach their maximum height just below the rim.
- Accepted earlier C# Spiker levels, including Level 15, demonstrate near-rim maximum-height behavior.

Do not convert the approximate 50 percent observation into an exact measured threshold.

Use it only as evidence that the current effective maximum is substantially too deep.

---

# Strict read-only scope

Do not:

- modify production source;
- modify tests;
- modify durable documentation;
- change Level 20 configuration;
- change Spiker speed;
- change Spike height;
- change collision;
- change Super Zapper;
- change completion;
- change Tanker conversion;
- alter Level 15;
- implement Level 21+;
- create temporary production variants;
- visually tune using screenshots;
- inspect images;
- inspect videos;
- launch the game;
- modify recordings;
- stage;
- commit;
- push.

Only the paired prompt/report artifacts may be created.

---

# Required authorities

Read completely:

`AI-Logs/Reports/2026-11-28-level20-spiker-speed-destroyability-root-cause-investigation-report.md`

`AI-Logs/Reports/2026-11-28-level20-generic-spiker-correction-report.md`

`AI-Logs/Reports/2026-11-26-level20-rom-configuration-readonly-investigation-report.md`

`AI-Logs/Reports/2026-11-26-level20-bounded-production-implementation-report.md`

Read relevant accepted reports for:

- Level 4 Spikers;
- Level 5 Spikers;
- Level 6 Spikers;
- Level 7 Spiker lifecycle/speed;
- Level 9 Spiker behavior;
- Level 11 Spiker lifecycle;
- Level 13–16 Spikers;
- Level 15 terminal Spiker behavior and manual acceptance;
- Level 16 Spiker behavior.

Read current durable authorities:

`TEMPEST-BEHAVIOR-SPEC.md`

`TEMPEST-DEVELOPMENT-NOTES.md`

`.github/copilot-instructions.md`

Inspect current production:

- `Spiker.cs`;
- `TempestGame.cs`;
- `LevelConfiguration.cs`;
- `Level20WaveSelection.cs`;
- applicable Level 4–16 configurations;
- Spike lane-state implementation;
- shared pending-supply policy;
- Tanker conversion;
- identity/ledger/reconstruction/completion;
- focused tests.

Use:

`Reference/arcade/Tempest Rom Source code.md`

as primary ROM authority.

Do not search the Internet for replacement ROM material.

Mark Incitti may be used only as secondary REFERENCE-DERIVED engineering evidence after ROM analysis if a specific translation question remains.

---

# Starting repository state

Record:

- branch;
- HEAD;
- upstream;
- ahead/behind;
- staged state;
- tracked modifications;
- untracked relevant files;
- ownership of the Level 20 candidate;
- existing Level 20 prompt/report artifacts;
- unrelated protected material.

The Level 20 candidate is intentionally uncommitted.

Preserve it exactly.

Do not clean, reset, restore, stash, delete, move, or overwrite unrelated content.

---

# Investigation 1: define the expected ROM lifecycle

Trace the complete ROM Spiker lifecycle for an eligible active Spiker:

1. initialization;
2. initial position;
3. lane selection;
4. Building/climbing;
5. Spike-lane comparison;
6. Spike creation/growth;
7. maximum-height or reversal test;
8. retreat;
9. return to reserve;
10. restart;
11. firing;
12. pending-supply terminal behavior;
13. Tanker conversion;
14. destruction;
15. completion implications.

Produce faithful pseudocode.

Do not infer the maximum-height rule from labels or comments alone.

---

# Investigation 2: identify every ROM height/depth input

Inventory every value that can influence how far a Spiker climbs, including:

- starting Spike height;
- current lane Spike height;
- maximum Spike height;
- Spiker along coordinate;
- growth threshold;
- retreat threshold;
- avoid-Spike threshold;
- tube/rim coordinate;
- terminal conversion boundary;
- level/difficulty parameter;
- counter/timer;
- movement speed;
- comparison orientation;
- signed/fixed-point conversion.

For each state:

- raw source;
- active level range;
- Level 15 value;
- Level 20 value;
- meaning;
- whether it controls Spiker position, Spike geometry, or both.

Do not conflate Spike height with Spiker height.

---

# Investigation 3: trace the ROM maximum-height decision

Find the exact ROM branch that determines when a Building Spiker stops climbing and begins retreating or changes state.

Determine:

- coordinate being compared;
- comparison operand;
- comparison direction;
- equality behavior;
- whether the comparison uses Spike lane height;
- whether it uses a fixed near-rim boundary;
- whether it depends on level;
- whether it depends on difficulty;
- whether speed/cadence can alter the effective result;
- whether pending supply changes the decision.

Calculate the expected Level 20 maximum position.

Classify it as:

- exact ROM coordinate;
- normalized depth;
- conditional range;
- state-dependent result;
- unresolved.

---

# Investigation 4: distinguish Spiker position from Spike-tip position

Explicitly establish:

- what coordinate represents the Spiker actor;
- what coordinate represents the Spike tip;
- whether the Spiker remains at, above, below, or separate from the Spike tip;
- what is visually expected to approach the rim;
- which coordinate Neal is observing in gameplay;
- whether the current C# renderer could visually place the actor differently from its simulation height.

Do not assume the visible Spiker center equals stored Spike height.

Determine whether the defect is:

- simulation maximum too low;
- Spike-tip maximum too low;
- render mapping wrong;
- state transition too early;
- another proven cause.

---

# Investigation 5: trace current C# Spiker lifecycle

Trace `Spiker` end-to-end:

- constructor fields;
- initial height;
- state transitions;
- Building update;
- Speed use;
- Spike lane lookup;
- Spike growth;
- maximum/growth comparison;
- retreat trigger;
- retreat speed;
- ReturnedToReserve;
- restart logic;
- pending-supply terminal behavior;
- Tanker conversion;
- rendering-state exposure.

Record every constant and configuration value involved.

Identify exactly why the current Level 20 actor stops where it does.

---

# Investigation 6: first divergent decision

Compare one deterministic accepted Level 15 Spiker with one deterministic Level 20 Spiker from identical conceptual lifecycle points.

Use source calculations or focused read-only reasoning. Do not edit or instrument production.

Compare at each step:

- initial state;
- initial height;
- Speed;
- lane Spike height;
- growth limit;
- comparison result;
- movement;
- state transition;
- retreat boundary;
- terminal condition.

Find the **first decision at which Level 20 is forced onto a lower maximum-height path than Level 15**.

Do not jump directly to the final visual difference.

---

# Investigation 7: accepted Levels 4–16 matrix

Create a matrix for all eligible supported Spiker levels 4–16.

For each include:

- starting Spike eligibility/height;
- Spiker min/max;
- effective C# Spiker speed;
- relevant growth/max-height parameter;
- expected maximum Spiker position;
- expected maximum Spike-tip position;
- retreat trigger;
- documented manual evidence;
- whether near-rim reach is proven, expected, or unverified.

Do not treat Level 15 as the only control.

Use it as the strongest known accepted near-rim example while checking the broader active family.

---

# Investigation 8: Level 20 versus Level 15

Explain precisely why Level 15 reaches near the rim while Level 20 currently does not.

Possible categories to evaluate, without assuming any is correct:

- different initial Spike height;
- current Spike already nonzero on every Level 20 lane;
- reversed comparison;
- host height conversion mismatch;
- starting Spike height incorrectly reused as maximum;
- growth threshold interpreted in the wrong coordinate domain;
- retreat boundary keyed to Spike state rather than Spiker state;
- movement cadence interacting with comparison;
- wrong level table row;
- stale Level 17–19 logic;
- terminal/pending-supply state;
- other proven cause.

Report the exact cause from code/ROM evidence.

---

# Investigation 9: starting-Spike interaction

Level 20 begins with shallow Spikes on every lane using raw `$E0`.

Determine whether the shared C# Spiker logic behaves differently when:

- lane Spike height starts at zero;
- lane Spike height starts nonzero;
- lane Spike height is already above/below the Spiker;
- all lanes have starting Spikes.

Specifically test through reasoning whether Level 20's pre-existing Spike height causes:

- immediate growth-threshold satisfaction;
- early retreat;
- inability to attach/grow;
- shortest-Spike selection behavior;
- selection of a different movement branch.

This is a high-priority hypothesis because Level 15 and Level 20 may start with different Spike lane conditions.

Do not alter starting Spikes.

---

# Investigation 10: coordinate-domain translation audit

Audit every ROM-to-C# height conversion relevant to the defect.

Include:

- ROM rim coordinate;
- ROM deep coordinate;
- ROM starting Spike raw value;
- host `Level.Depth`;
- host `Spiker.Height`;
- host Spike lane height;
- normalized conversions;
- sign/orientation;
- clamping;
- equality.

Determine whether values from different coordinate domains are currently compared directly.

Identify any conversion that is valid for drawing but invalid for simulation, or vice versa.

Do not fit a new value visually.

---

# Investigation 11: speed versus maximum-height independence

Prove whether the corrected `1.5f` speed changes only traversal time or also changes the maximum height due to:

- discrete-step overshoot;
- cadence;
- comparison-before-move versus comparison-after-move;
- timer expiration;
- state transition ordering.

Determine whether a Spiker using the correct maximum-height policy would eventually reach near the rim at `1.5f`.

If yes, classify speed as fixed and unrelated to the remaining defect.

If no, explain the exact discrete interaction.

Do not recalibrate speed unless ROM/state evidence requires it.

---

# Investigation 12: pending-supply and terminal behavior

Determine whether Level 20 Spikers retreat early because:

- pending generic supply remains positive;
- pending supply reaches zero;
- terminal conversion is armed;
- a converted-Tanker path triggers;
- reserve/restart logic changes the climb boundary.

Compare Level 15's accepted terminal behavior.

Separate:

- ordinary growth/retreat maximum;
- terminal conversion boundary.

Do not change terminal rules.

---

# Investigation 13: shortest-Spike lane policy

Trace the Level 20 selector's shortest-Spike behavior.

Determine:

- whether all lanes initially tie;
- tie-breaking;
- whether active Spikers repeatedly select shallow lanes;
- whether lane reassignment occurs;
- whether the selected lane's Spike state limits Spiker height;
- whether multiple Spikers interfere through shared lane state.

Evaluate one-Spiker and two-Spiker cases separately.

---

# Investigation 14: rendering audit

Confirm whether the Spiker's simulation height is rendered directly and consistently with:

- Flippers;
- Tankers;
- Pulsars;
- Spike tips;
- Shape 4 projection.

Determine whether the manually observed 50 percent ceiling could be a presentation-only compression or registration error.

The Level 4↔20 effective tube equivalence is already protected, but entity-depth mapping must be checked separately.

Do not inspect images.

Use projection math and representative points.

---

# Investigation 15: destroyability and normal combat

Confirm the speed correction remains valid:

- ordinary shots destroy positive-height Spikers;
- no new collision defect exists;
- higher maximum height does not require collision change;
- projectile remains faster;
- Super Zapper remains shared;
- completion remains generic.

Do not reopen the fixed zero-speed defect unless evidence requires it.

---

# Investigation 16: automated-test gap

Inspect the new correction tests.

The correction report says tests verify:

- positive climb;
- positive persistent Spike growth;
- eventual retreat to zero.

Determine exactly what they do **not** verify.

Likely missing oracle to assess:

> An eligible Level 20 Spiker can reach the ROM-derived maximum/near-rim height before retreat.

Identify whether the current retreat test passes after only a low intermediate height and therefore protects an incomplete lifecycle.

Design the stronger required oracle.

---

# Investigation 17: generic architectural correction requirement

Determine the smallest future shared correction.

Requirements:

- no `if level == 20` inside `Spiker.Update`;
- Level 20 configuration supplies data or semantic policy;
- accepted Levels 4–16 remain unchanged unless the same proven generic defect applies;
- starting/nonstarting Spike lanes work through shared logic;
- one/two Spikers work;
- maximum-height and retreat concerns remain separate from speed;
- terminal conversion remains shared;
- no visual tuning.

Possible correction classes include:

- semantic maximum-height policy;
- corrected coordinate conversion;
- corrected Spike/Spiker comparison;
- corrected transition ordering;
- corrected initial lane-state handling;
- another evidence-backed shared fix.

Do not choose until root cause is proven.

---

# Investigation 18: invariant and test design

Design permanent future tests.

At minimum:

## Maximum-height reach

- Level 20 Spiker reaches the ROM-derived host maximum before retreat.
- Maximum is substantially above the manually rejected approximately-half-depth ceiling.
- Exact expected host threshold comes from ROM/project translation, not a visual percentage.

## Level 15 control

- Accepted Level 15 Spiker maximum behavior remains unchanged.
- Near-rim reach remains protected.

## Starting Spike interaction

- zero initial lane Spike case;
- nonzero initial lane Spike case;
- all-lanes-initialized Level 20 case.

## One/two Spikers

- independent lane-state behavior;
- no premature mutual retreat;
- deterministic tie handling.

## Lifecycle

- climb;
- growth;
- max;
- retreat;
- return;
- restart;
- terminal conversion.

## Combat/completion

- ordinary shot destruction;
- projectile lead;
- no deadlock;
- no completion waiver.

## Rendering

- simulation height maps correctly to Shape 4 entity depth.

---

# Investigation 19: manual acceptance design

Specify a future manual Level 20 acceptance handoff using observable statements:

- Spikers can climb from the bottom to just below the rim.
- Spiker maximum height resembles MAME behavior.
- Spikers remain normally destroyable throughout the climb.
- Spiker projectiles visibly pull ahead.
- Spikers retreat/repeat naturally.
- Starting Spikes and dynamic growth behave normally.
- One- and two-Spiker situations remain completable.
- Presentation and other Level 20 gameplay remain unchanged.

Do not require timing measurements or frame counting.

---

# Investigation 20: bounded implementation recommendation

Produce a narrowly scoped implementation plan containing:

1. proven root cause;
2. exact ROM behavior;
3. exact current C# divergence;
4. generic correction seam;
5. Level 20 configuration/translation;
6. Level 15 and Levels 4–16 protection;
7. test additions;
8. automated validation;
9. manual acceptance target.

Do not implement it.

---

# Evidence classifications

Use:

- ROM-BACKED
- MAME-OBSERVED
- EXISTING ACCEPTED PROJECT BEHAVIOR
- PROJECT CALIBRATION
- PROJECT TRANSLATION
- DEVELOPMENT-ONLY
- REFERENCE-DERIVED
- UNRESOLVED

Do not describe the approximate manual 50 percent observation as an exact measured value.

Do not label Level 15 visual acceptance as ROM arithmetic.

---

# Readiness result

End with exactly one:

## READY FOR BOUNDED GENERIC SPIKER MAXIMUM-HEIGHT CORRECTION

Use only if:

- exact ROM maximum-height/retreat semantics are known;
- current Level 20 divergence is proven;
- Level 15 contrast is explained;
- starting-Spike interaction is understood;
- coordinate conversions are defensible;
- speed is either cleared or proven involved;
- rendering versus simulation is separated;
- one generic correction is possible;
- tests can protect accepted prior levels.

or:

## NOT READY

List exact blockers only.

Do not implement from this task.

---

# Required AI artifacts

Save this prompt as:

`AI-Logs/Prompts/2026-11-28-level20-spiker-maximum-height-root-cause-investigation-prompt.md`

Create:

`AI-Logs/Reports/2026-11-28-level20-spiker-maximum-height-root-cause-investigation-report.md`

Do not stage, commit, or push.

---

# Required report contents

1. Executive summary
2. Starting Git/worktree state
3. Manual follow-up evidence
4. Fixed zero-speed defect boundary
5. ROM Spiker lifecycle
6. ROM maximum-height decision
7. ROM coordinate domain
8. Spike-tip versus Spiker-position distinction
9. all height/depth inputs
10. current C# Spiker lifecycle
11. current C# maximum/retreat decision
12. first divergent decision
13. Levels 4–16 matrix
14. Level 15 control behavior
15. Level 20 comparison
16. starting-Spike interaction
17. all-lanes-initialized effect
18. one/two-Spiker behavior
19. shortest-Spike policy
20. coordinate-conversion audit
21. speed-independence result
22. pending-supply/terminal result
23. rendering audit
24. ordinary-combat preservation
25. current test gap
26. stronger test oracle
27. generic correction recommendation
28. invariant/test plan
29. manual acceptance plan
30. bounded implementation recommendation
31. evidence classifications
32. remaining uncertainties
33. READY/NOT READY
34. exact blockers
35. files/resources inspected
36. commands/calculations run
37. production changed: no
38. tests changed: no
39. durable docs changed: no
40. stage/commit/push: none
41. Level 21+ untouched
42. recommended next step

Do not abbreviate because the result is READY.

---

# Stop conditions

STOP rather than guessing if:

- ROM maximum-height semantics cannot be traced;
- Spike-tip and Spiker-position coordinates cannot be separated;
- the Level 15/20 difference remains unexplained;
- starting-Spike interaction is ambiguous;
- correction requires a Level 20 actor branch;
- a proposed threshold requires visual fitting;
- accepted Levels 4–16 would change without evidence;
- presentation cannot be separated from simulation;
- commands stall or security blocks investigation.

Do not fix a maximum-height defect by increasing movement speed blindly.

---

# Completion criteria

Complete only when:

- the ROM maximum-height/retreat rule is understood;
- current Level 20 early retreat is explained;
- Level 15 near-rim behavior is reconciled;
- starting Spike lane state is accounted for;
- coordinate mapping is defensible;
- speed is correctly classified;
- rendering and simulation are separated;
- one generic correction and strong regression oracle are ready;
- no production behavior changed.

Then STOP.

TEMPEST-END-LEVEL20-SPIKER-MAXIMUM-HEIGHT-ROOT-CAUSE-INVESTIGATION-COMPLETE
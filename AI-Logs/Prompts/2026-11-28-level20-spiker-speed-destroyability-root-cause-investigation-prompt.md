# Tempest Level 20 Spiker Eligibility, Effective Movement, and Destroyability — Bounded Read-Only Root-Cause Investigation

## FAIL-CLOSED COMPLETION-TOKEN CHECK

Read the entire user-provided task before taking any action.

Before tools, files, commands, modifications, tests, builds, temporary variants, implementation, or repository actions:

1. Locate the completion token near the end of this user-provided task.
2. Verify exactly one complete token beginning with `TEMPEST-END-` appears on a line by itself.
3. The token may contain only uppercase ASCII letters, digits, and hyphens after `TEMPEST-END-`.
4. VS Code/agent-generated reminders, tagged-file information, attachment metadata, or other system-generated context after the user's completion token do not invalidate it.
5. This check exists only to detect an incomplete/truncated task.
6. If exactly one valid standalone token cannot be found, STOP before any project or repository action and explain why.

The unique completion token is the final standalone line below.

---

# Task

Perform a **bounded read-only root-cause investigation of the Level 20 Spiker gameplay defect**.

Do not implement a correction.

The Level 20 candidate currently makes eligible Spikers stationary at the deep end because raw Spiker speed `$00` was translated to zero host movement.

Neal's manual gameplay test demonstrates that this produces blocking behavior:

- Level 20 Spikers remain permanently at the bottom/deep end.
- Spikers never climb up the tube.
- Ordinary Blaster shots fired down the Spiker's lane do not destroy the Spiker in this state.
- Super Zapper does destroy the Spikers.
- A wave can become unwinnable when the remaining enemies are the stationary Spikers and the player cannot resolve them through normal shooting.
- Therefore the current Level 20 zero-effective-speed implementation is manually rejected.

The investigation must establish:

1. exact ROM Spiker eligibility semantics;
2. exact effective movement computation for eligible Spikers;
3. the role of the raw `$00` Spiker-speed value;
4. whether `$00` is dormant, sentinel, input, offset, selector, signed arithmetic component, or something else;
5. why eligible arcade Spikers always obtain positive effective movement;
6. how accepted C# Spiker levels currently derive movement;
7. the smallest generic future correction;
8. whether ordinary destroyability becomes correct automatically once Spikers move through normal combat space.

Do not select or calibrate an arbitrary positive Level 20 speed.

---

# Manual MAME evidence from Neal

Record the following as:

**MAME-OBSERVED SPIKER ELIGIBILITY AND BEHAVIOR**

Neal reports the following MAME behavior:

```
Levels 1–3:   no Spikers
Levels 4–16:  Spikers present/eligible

Levels 17–19: no Spikers
Levels 20–32: Spikers present/eligible

Levels 33–42: no Spikers
Level 43:     Spikers return
```

Do not extrapolate the exact post-Level-43 range beyond what ROM evidence establishes.

Neal further reports:

> Whenever Spikers are actually present/eligible in the arcade game, Spiker movement speed is greater than zero.

And:

> On Level 20, Spikers should move/grow up the tube and become normally shootable rather than remaining permanently at the bottom.

These are direct MAME observations.

The Atari ROM remains implementation authority for:

- exact eligibility boundaries;
- difficulty effects;
- movement algorithm;
- effective speed arithmetic;
- cycle/reset behavior.

## Conflict rule

If ROM evidence materially conflicts with any stated MAME eligibility boundary or behavior:

STOP before recommending a correction and report:

1. exact ROM evidence;
2. exact MAME-observed claim;
3. where they conflict;
4. whether indexing/difficulty/state could reconcile them;
5. what additional evidence is needed.

Do not silently override MAME evidence.

Do not silently override ROM evidence.

---

# Strict read-only scope

Do not:

- modify production source;
- modify tests;
- modify documentation;
- change Level 20;
- calibrate Spiker speed;
- alter collision;
- alter player-shot geometry;
- change Super Zapper;
- remove Level 20 Spikers;
- alter Spiker eligibility;
- modify Spike behavior;
- implement Levels 21+;
- create temporary production variants;
- visually tune using screenshots;
- inspect videos;
- launch the game;
- change recordings;
- stage;
- commit;
- push.

Only the paired AI prompt/report may be created.

---

# Required authorities

Read completely:

`AI-Logs/Reports/2026-11-26-level20-rom-configuration-readonly-investigation-report.md`

`AI-Logs/Reports/2026-11-26-level20-bounded-production-implementation-report.md`

Read as needed:

`AI-Logs/Reports/2026-11-25-level17-spike-eligibility-root-cause-correction-report.md`

Accepted Level 4–16 Spiker-related reports and tests.

Relevant reports concerning:

- Level 7 Spiker movement;
- Level 7 Spiker projectile relative speed;
- Level 9 Spiker movement;
- Level 9 projectile relative speed;
- Level 11 Spiker lifecycle;
- Level 15 terminal Spiker behavior;
- Level 16 Spiker behavior.

Read current:

`TEMPEST-BEHAVIOR-SPEC.md`

`TEMPEST-DEVELOPMENT-NOTES.md`

Current production:

- `Spiker.cs`;
- `TempestGame.cs`;
- `LevelConfiguration.cs`;
- Level 4–20 applicable wave-selection/configuration sources;
- enemy shot implementation;
- Spike state implementation;
- relevant tests.

Use project-local:

`Reference/arcade/Tempest Rom Source code.md`

as primary ROM/disassembly authority.

Do not search the Internet for replacement ROM data.

Mark Incitti may be used only as secondary REFERENCE-DERIVED evidence after ROM analysis if a specific translation gap remains.

---

# Starting repository state

Record:

- branch;
- HEAD;
- upstream;
- ahead/behind;
- index;
- tracked modifications;
- untracked relevant files.

The Level 20 candidate is intentionally uncommitted.

Preserve all current Level 20 candidate changes.

Do not clean/reset/stash/restore them.

Preserve protected reference/TEMP/user assets.

---

# Investigation 1: reconstruct Spiker eligibility from ROM

Trace the ROM logic that determines whether Spikers can be selected.

Do not inspect only displayed Levels 17–20.

Determine the relevant eligibility behavior across at least:

```
Levels 1–3
Levels 4–16
Levels 17–19
Levels 20–32
Levels 33–42
Level 43
```

Continue higher only as required to explain the actual rule.

For each relevant region determine:

- displayed level;
- internal ROM index;
- cycle/local index if applicable;
- min Spikers;
- max Spikers;
- difficulty effects;
- table/branch source;
- whether Spiker is genuinely eligible.

Produce a ROM-derived eligibility table.

---

# Investigation 2: reconcile ROM eligibility with MAME evidence

Compare the ROM-derived table with Neal's MAME observations.

Explicitly classify each boundary:

```
1→4
16→17
19→20
32→33
42→43
```

as:

- ROM MATCHES MAME;
- ROM/MAME CONFLICT;
- INDEXING RECONCILIATION;
- DIFFICULTY-DEPENDENT;
- UNRESOLVED.

Do not continue to speed translation if a material conflict remains unresolved.

---

# Investigation 3: inventory Spiker-speed raw data across levels

Recover the complete applicable Spiker-speed table/routine data.

At minimum list raw values for:

- Levels 1–3;
- every eligible Level 4–16;
- dormant/ineligible Levels 17–19;
- Level 20;
- enough Levels 21–32 to detect pattern;
- 33–42 dormant region if meaningful;
- Level 43 boundary.

Do not interpret yet.

Classify each raw value as:

- active because Spiker eligible;
- dormant because Spiker ineligible;
- difficulty-specific;
- table default;
- unresolved.

The key rule:

> A raw byte from an ineligible level must not be used as evidence for active Spiker behavior.

---

# Investigation 4: trace exact ROM consumer of Spiker speed

Starting from an eligible Spiker's movement update:

Trace all code/data involved from:

```
level configuration
```

through:

```
Spiker speed source
```

through:

```
movement arithmetic
```

to:

```
updated along/depth coordinate
```

Include:

- loads;
- sign extension;
- fixed-point fields;
- additions/subtractions;
- lookup indirection;
- defaults;
- inherited/global speed variables;
- cracking/conversion calls;
- per-state cadence;
- update frequency;
- counters/timers;
- direction.

Do not conclude `$00 == 0 movement` simply because the immediate byte is zero.

Show the complete dataflow.

---

# Investigation 5: determine the meaning of raw `$00`

For an **eligible** Spiker level using raw `$00`, determine exactly what the ROM does.

Classify `$00` as one or more of:

- literal fixed-point zero;
- sentinel;
- table selector;
- offset;
- default/inherit marker;
- encoded high/low byte;
- crack-speed input;
- signed value transformed by another operand;
- state-dependent value;
- other proven mechanism.

Support the interpretation with actual instruction/data flow.

If `$00` genuinely becomes zero in one intermediate value, trace why effective Spiker displacement remains positive in arcade behavior.

---

# Investigation 6: active Levels 4–16 matrix

Create a complete accepted/ROM comparison for every eligible Level 4–16.

For each level include:

- min/max eligibility;
- raw Spiker speed byte;
- effective ROM movement calculation;
- relevant update cadence;
- current C# effective production speed;
- evidence classification;
- manual acceptance history where documented.

Do not begin the table at Level 7.

Levels 4, 5, and 6 are required.

The purpose is to identify the true active behavior family before interpreting Level 20.

---

# Investigation 7: dormant Levels 17–19

Explicitly examine Levels 17, 18, and 19.

For each:

- Spiker eligible? expected no;
- raw Spiker-speed value;
- whether that raw value is ever consumed in normal ROM gameplay;
- whether C# retains a dormant constant;
- whether previous Level 17 implementation incorrectly promoted dormant data.

Establish whether Level 17's old `SpikerSpeedRaw = $00` played any role in the later Level 20 misinterpretation.

Do not treat dormant data as active evidence.

---

# Investigation 8: Level 20 active path

Trace Level 20 specifically:

- Spiker min/max 1–2;
- raw speed source;
- movement setup;
- movement state;
- first active update;
- successive movement;
- Spike growth interaction;
- retreat;
- firing;
- terminal conversion.

Calculate the ROM's **effective positive Spiker displacement** using the proven algorithm.

If the exact numeric displacement depends on cadence/state, report:

- per-active-update displacement;
- effective displacement over a common simulation interval.

Do not reduce it to a raw byte without cadence.

---

# Investigation 9: compare Level 20 with active earlier levels

Identify which active Level 4–16 Spiker policy Level 20 most closely matches.

Determine whether Level 20 uses:

- same movement algorithm with a different parameter;
- repeated 16-level behavior;
- inherited/default active speed;
- new cycle-specific speed;
- another ROM mechanism.

Do not assume cycle repetition merely because geometry repeats.

---

# Investigation 10: current C# Spiker movement architecture

Trace current `Spiker` movement end-to-end.

Determine:

- constructor speed input;
- state machine;
- per-update movement;
- active cadence;
- direction;
- growth state;
- retreat state;
- terminal conversion;
- bottom/deep behavior;
- zero-speed handling introduced by the Level 20 candidate.

Identify exactly what was changed to "accept zero speed safely."

Determine whether that change:

- is architecturally valid for any active Spiker;
- should remain only as validation tolerance for dormant/unreachable configuration;
- should be removed;
- masks a missing semantic resolver.

Do not modify it yet.

---

# Investigation 11: current C# speed-selection paths

Trace every production way Spiker speed is chosen.

Include:

- generic formula;
- Level 7 configuration/diagnostic override;
- Level 9 accepted project calibration;
- Level 11–16 policies;
- Level 17 dormant policy/constants;
- Level 20 candidate.

Produce a matrix:

Level/range | Eligible? | C# selection seam | Effective speed | Evidence

Identify:

- duplicated special cases;
- project calibrations;
- ROM translations;
- dormant constants;
- generic fallback.

Determine whether the architecture needs one semantic active-Spiker speed resolver rather than another Level 20 branch.

---

# Investigation 12: accepted Levels 4–16 behavioral evidence

Review accepted manual/project evidence concerning active Spikers.

For each relevant prior milestone determine whether manual testing established:

- climbs up tube;
- grows Spike;
- retreats;
- fires;
- can be destroyed by player shot;
- projectile outruns Spiker;
- terminal conversion.

Do not invent acceptance evidence where none exists.

The purpose is to constrain a generic correction without reopening all prior levels.

---

# Investigation 13: projectile relationship

Trace Level 20 and earlier accepted:

- Spiker movement;
- projectile movement;
- update cadence;
- firing cadence.

Require future semantic invariant:

```
effective projectile progress toward rim
>
effective Spiker progress toward rim
```

for all eligible firing Spiker levels unless authoritative evidence explicitly resolves a conflict.

Do not compare numeric constants alone if update cadence differs.

---

# Investigation 14: destroyability root cause

Trace why an ordinary player shot cannot destroy the current stationary Level 20 Spiker.

Determine whether:

- bottom/deep-end coordinates prevent shot intersection;
- Spike geometry blocks the shot;
- collision tests exclude Spikers at that depth;
- stationary state is not represented by a shootable hitbox;
- movement into normal combat space is the only missing condition;
- another independent defect exists.

Use source/math/state reasoning.

Do not alter collision.

End with one of:

## DESTROYABILITY IS CONSEQUENCE OF ZERO-MOVEMENT BUG

or:

## SECOND INDEPENDENT DESTROYABILITY BUG EXISTS

with evidence.

---

# Investigation 15: wave-completion deadlock

Trace the current deadlock:

```
only Spiker originals remain
Spiker movement = 0
ordinary shots cannot destroy
Super Zapper unavailable/already consumed
```

Determine:

- identities remain unresolved;
- completion correctly remains blocked;
- whether terminal conversion can ever trigger;
- whether any timer/hurry-up mechanism could resolve it;
- whether stationary Spikers create an infinite state.

Do not "fix" completion by ignoring unresolved Spikers.

The correct solution must make the enemy behave correctly, not waive the obligation.

---

# Investigation 16: Super Zapper

Confirm Super Zapper destroys current Spikers through the expected shared zap path.

Do not use that as evidence that normal collision is correct.

Do not change Super Zapper.

It is evidence only for actor/identity integration.

---

# Investigation 17: derive future generic speed semantic

Based on ROM + accepted project behavior, define the smallest future semantic model.

Possible outcomes include:

- generic ROM-active Spiker speed resolver;
- inherited/default active speed;
- reusable translation table;
- project-calibrated mapping with ROM eligibility gate;
- another evidence-backed shared approach.

Requirements:

- no `if level == 20` in `Spiker.Update`;
- inactive levels do not need effective speed;
- eligible levels always resolve finite positive effective movement;
- accepted Level 4–16 output remains frozen unless evidence proves a shared bug;
- projectile remains faster;
- diagnostic overrides remain development-only;
- no arbitrary Level 20 tuning.

---

# Investigation 18: invariant design

Design permanent future tests.

At minimum:

## Eligibility

- Levels 1–3 ineligible;
- 4–16 match ROM;
- 17–19 ineligible;
- 20 eligible;
- later boundaries as ROM establishes.

Do not encode MAME boundaries instead of ROM if the ROM gives a richer rule.

## Active movement

For every supported eligible Spiker level:

```
effective movement > 0
```

## Dormant speed

For ineligible levels:

- raw speed may exist;
- effective actor speed is irrelevant;
- no actor is instantiated.

## Projectile relation

For all supported firing Spiker levels:

```
effective projectile movement > effective Spiker movement
```

## Destroyability

At least one deterministic normal player-shot scenario destroys an active Spiker without Super Zapper.

## Completion

Remaining Spikers must be resolvable through normal gameplay; no stationary-unreachable deadlock.

---

# Investigation 19: Level 17 historical correction audit

Review the Level 17 eligibility correction specifically.

Determine:

- what was correctly fixed;
- what dormant Spiker-speed data remained;
- whether code/comments/tests continued to imply `$00` meant active zero movement;
- whether later Level 20 investigation reused that implication incorrectly.

Classify:

- eligibility fix correctness;
- dormant-data cleanup/documentation gap;
- active-speed semantic gap.

Do not rewrite history.

---

# Investigation 20: implementation recommendation

Produce the smallest future correction plan.

It must specify:

1. generic active-Spiker speed semantics;
2. Level 20 effective speed;
3. Level 4–16 regression protection;
4. dormant 17–19 behavior;
5. player-shot destroyability test;
6. projectile relative-speed test;
7. completion-deadlock test;
8. removal or reinterpretation of zero-active-speed handling;
9. documentation/evidence update;
10. manual Level 20 acceptance target.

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

Never label a manually calibrated Spiker speed as ROM-derived.

Never use an ineligible level's dormant raw value to establish active behavior.

---

# Readiness result

End with exactly one:

## READY FOR BOUNDED GENERIC SPIKER CORRECTION

Use only if:

- ROM eligibility is reconciled with MAME;
- active speed consumption is understood;
- `$00` meaning is established;
- Level 20 effective movement can be specified without arbitrary tuning;
- prior active levels can remain protected;
- destroyability root cause is classified;
- deadlock mechanism is understood;
- one generic correction is possible.

or:

## NOT READY

List exact blockers only.

Do not implement from this task.

---

# Required AI artifacts

Save this prompt as:

`AI-Logs/Prompts/2026-11-28-level20-spiker-speed-destroyability-root-cause-investigation-prompt.md`

Create:

`AI-Logs/Reports/2026-11-28-level20-spiker-speed-destroyability-root-cause-investigation-report.md`

Do not stage, commit, or push.

---

# Required report contents

1. Executive summary
2. Starting Git/worktree state
3. Manual Level 20 defect evidence
4. MAME eligibility evidence
5. ROM eligibility table
6. ROM/MAME boundary reconciliation
7. complete Spiker raw-speed inventory
8. active versus dormant classification
9. exact ROM speed-consumer trace
10. `$00` semantic meaning
11. effective ROM movement arithmetic
12. Levels 4–16 active matrix
13. Levels 17–19 dormant matrix
14. Level 20 active trace
15. Level 20 effective movement
16. comparison to earlier active levels
17. current C# `Spiker` state machine
18. zero-speed candidate change
19. current C# speed-selection matrix
20. accepted prior Spiker evidence
21. projectile relative-speed analysis
22. ordinary player-shot destroyability trace
23. destroyability root-cause classification
24. completion deadlock trace
25. Super Zapper result
26. Level 17 historical-fix audit
27. generic speed-semantic recommendation
28. invariant/test design
29. bounded implementation recommendation
30. evidence classifications
31. remaining uncertainties
32. READY/NOT READY
33. exact blockers
34. files/resources inspected
35. commands/calculations run
36. production changed: no
37. tests changed: no
38. docs changed: no
39. stage/commit/push: none
40. Level 21+ implementation: none
41. recommended next step

Do not abbreviate because the result is READY.

---

# Stop conditions

STOP rather than guess if:

- ROM eligibility materially conflicts with stated MAME behavior;
- active Spiker movement arithmetic cannot be traced;
- `$00` cannot be semantically resolved;
- Level 20 speed requires arbitrary visual calibration;
- accepted Levels 4–16 would need broad behavior changes without evidence;
- destroyability cannot be separated from movement;
- shared correction would require Level 20-specific actor behavior;
- commands stall or security blocks evidence gathering.

Do not solve an eligibility/speed problem by altering completion or Super Zapper.

---

# Completion criteria

Complete only when:

- Spiker eligibility is established from ROM;
- MAME boundaries are explicitly reconciled;
- all relevant raw speed data is classified active/dormant;
- the complete ROM active-speed path is understood;
- eligible Spikers resolve to positive effective movement;
- Level 20 effective behavior is specifiable;
- ordinary destroyability failure is classified;
- wave deadlock is explained;
- generic correction and regression-plan are ready;
- no production behavior changed.

Then STOP.

TEMPEST-END-LEVEL20-SPIKER-SPEED-DESTROYABILITY-ROOT-CAUSE-INVESTIGATION-COMPLETE
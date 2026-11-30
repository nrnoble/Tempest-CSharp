# Tempest Level 20 ROM/Configuration Read-Only Investigation

## FAIL-CLOSED COMPLETION-TOKEN CHECK

Read the entire user-provided task before taking any action.

Before tools, files, commands, modifications, tests, builds, repository actions, or implementation:

1. Locate the completion token near the end of this user-provided task.
2. Verify exactly one complete token beginning with `TEMPEST-END-` appears on a line by itself in the user-provided task.
3. The token may contain only uppercase ASCII letters, digits, and hyphens after `TEMPEST-END-`.
4. VS Code/agent-generated reminders, tagged-file information, attachment metadata, or other system-generated context after the user's completion token do not invalidate it.
5. This check exists only to detect an incomplete or truncated user task.
6. If exactly one valid standalone token cannot be found, STOP before any project or repository action and explain why.

The unique completion token is the final standalone line below.

---

# Task

Perform a **read-only Atari ROM/configuration investigation for displayed Level 20**.

Do not implement Level 20.

The objective is to produce a complete implementation-ready Level 20 specification using the accepted architecture through Level 19.

Level 20 is particularly important because it is the first displayed level after the second-cycle reset where the already established repeating Spike-height table becomes nonzero.

The investigation must therefore prove, independently:

1. whether starting Spikes are eligible;
2. their ROM starting-height parameter;
3. whether Spikers are independently eligible;
4. whether dynamic Spike growth is possible;
5. how any eligible Spiker/Spike behavior integrates with the existing shared architecture.

Do not assume that a nonzero Spike-height value automatically makes Spikers eligible.

Do not assume Spiker eligibility merely because Spikes are present.

Eligibility and parameters remain separate.

Also determine the complete Level 20:

- displayed/internal/cycle-local mapping;
- canonical shape and production presentation reuse;
- palette cycle;
- total original supply;
- physical enemy envelope;
- species eligibility and min/max ranges;
- Tanker cargo;
- ordinary and cargo Flipper movement;
- Flipper/Tanker speed;
- Spiker parameters if eligible;
- Pulsar parameters if eligible;
- Fuseball parameters if eligible;
- firing;
- shot pressure;
- Egg/admission policy;
- identity/ledger compatibility;
- reconstruction;
- completion;
- natural Level 19→20 progression;
- direct Level 20 startup;
- terminal Level 20 boundary for the future milestone.

---

# Strict read-only scope

Do not:

- modify production source;
- modify tests;
- modify durable documentation;
- implement Level 20;
- implement Level 21+;
- create Level 20 actors;
- create a Level 20 ledger;
- create Level 20 reconstruction/completion;
- modify movement strategies;
- visually tune presentation;
- inspect screenshots;
- inspect videos;
- launch the game;
- modify recordings;
- install extensions/tools;
- revisit DebugMCP;
- stage;
- commit;
- push.

Only the paired AI prompt/report artifacts may be created.

---

# Required authorities

Read current durable authorities:

`TEMPEST-BEHAVIOR-SPEC.md`

`TEMPEST-DEVELOPMENT-NOTES.md`

`.github/copilot-instructions.md`

Read completely:

`AI-Logs/Reports/2026-11-26-level19-final-closeout-report.md`

Also read as needed:

`AI-Logs/Reports/2026-11-26-level19-rom-configuration-readonly-investigation-report.md`

`AI-Logs/Reports/2026-11-26-level18-final-closeout-report.md`

`AI-Logs/Reports/2026-11-25-level17-spike-eligibility-root-cause-correction-report.md`

Relevant accepted Spiker/Spike reports from Levels 4–16.

Use current production source to identify reusable strategies/configuration seams.

Use project-local:

`Reference/arcade/Tempest Rom Source code.md`

as the primary ROM/disassembly authority.

Do not search the Internet for ROM gameplay data.

Mark Incitti may be used only as a secondary engineering/reference source when ROM evidence is genuinely incomplete and must be classified REFERENCE-DERIVED.

---

# Accepted architectural baseline

## Eligibility before parameters

No enemy, Spike, firing mode, cargo type, projectile, or feature exists merely because a parameter value exists.

First establish:

```
Eligible?
```

Then:

```
Parameters if eligible
```

This rule originated from the Level 17 Spike error and must be enforced explicitly for Level 20.

## Shared actors/lifecycles

Use existing shared:

- Flipper;
- Tanker;
- Spiker;
- Pulsar;
- Fuseball;
- Egg;
- Spike;
- bullets;
- identity ledger;
- reconstruction;
- completion.

A genuinely distinct ROM movement program may require a reusable strategy.

It must not require a `Level20...` actor lifecycle.

## Semantic policy

Shared lifecycle behavior must be selected through semantic policy/configuration, not a growing list of displayed-level checks.

## Shared rim lifecycle

Any below-rim Flipper route must converge on the common rim lifecycle unless ROM evidence proves otherwise.

## Canonical tube cycle

Level 20 should map to canonical Shape 4 if ROM remapping confirms it.

Do not copy Level 4 geometry.

## Effective repeated-shape presentation

The accepted Level 19 closeout established:

> Canonical-shape reuse means effective production screen-space equivalence, not merely reuse of geometry/metadata/calibration objects.

For supported second-cycle levels:

- 17 ↔ 1;
- 18 ↔ 2;
- 19 ↔ 3;

are now permanently protected.

Level 20 investigation must establish the expected:

```
Level 20 ↔ Level 4
```

presentation ownership for later implementation.

Do not implement the equivalence test yet.

## Palette cycle

Levels 17–32 use cycle-1 palette unless ROM evidence establishes otherwise.

Do not create Level 20 color overrides.

---

# Starting repository state

Record:

- branch;
- HEAD;
- upstream;
- ahead/behind;
- staged state;
- tracked modifications;
- untracked paths.

Expected accepted Level 19 checkpoint includes:

```
78be0c5a1ab0daa6e0d10299e92bae9274b4c717
Complete accepted Level 19 production
```

but the Level 19 finalization report may have produced one later report-only commit.

Verify actual current HEAD/upstream and confirm the accepted production commit is in ancestry.

If unexpected tracked production modifications exist, STOP.

Preserve:

- `Reference/arcade/MBUCOD.V05.txt`;
- ROM/reference assets;
- TEMP;
- recordings;
- screenshots;
- videos;
- user content.

---

# Investigation 1: displayed/internal/cycle mapping

Determine exactly:

- displayed level 20;
- progression index;
- ROM `curlevel`;
- effective one-based `lev`;
- cycle number;
- cycle-local position;
- zero-based cycle index;
- remap index;
- ROM shape row;
- board index;
- palette index.

Show exact arithmetic/table lookup.

Do not derive solely by incrementing Level 19.

---

# Investigation 2: canonical Shape 4 reuse

Determine whether Level 20 maps to canonical first-cycle Level 4 / Shape 4.

Establish:

- ROM row;
- current C# canonical configuration/definition;
- LevelLoader path;
- topology;
- lane count;
- geometry;
- model-frame mapping;
- accepted production projection;
- accepted calibration;
- any shape-specific composition.

Identify the accepted first-cycle owner.

Required future architecture should be:

```
Displayed Level 20
    -> canonical Shape 4
    -> existing Level 4 geometry
    -> existing Shape 4 model frame
    -> existing Shape 4 production projection/calibration
```

No copied geometry.

---

# Investigation 3: Shape 4 effective-output risk audit

Because Level 19 exposed a displayed-level-keyed Shape 3 projection branch, inspect Shape 4 presentation code now.

Determine whether any Shape 4-specific behavior is still keyed using:

```
displayedLevel == 4
```

or equivalent.

Check:

- model frame;
- projection branch;
- calibration;
- vertical composition;
- horizontal composition;
- viewport transform;
- entity projection.

Classify each relevant check.

If a Shape 4-specific branch is still displayed-level-keyed, identify it now as an implementation requirement rather than waiting for manual Level 20 testing to expose it.

Do not modify it.

---

# Investigation 4: palette cycle

Confirm Level 20 uses cycle palette index 1 and the established raw block:

```
00 07 0B 08 44 03 0C 0C
```

Determine whether every species eligible on Level 20 already has an accepted semantic cycle-1 host color.

Pay particular attention to eligible Spiker/Spike roles if either returns.

If a relevant role is unresolved, identify it explicitly as a future bounded palette question.

Do not infer colors from screenshots.

---

# Investigation 5: starting-Spike eligibility

Use and independently verify the repeating Spike cycle:

```
00 00 00 E0 D8 D4 D0 C8 C0 B8 B0 A8 A0 A0 A0 A8
```

Determine Level 20's cycle-local entry.

Expected hypothesis from established prior work:

```
Level 20 → cycle-local position 4 → $E0
```

Confirm from ROM.

Then determine exactly what `$E0` means:

- starting Spike eligibility;
- raw initial height/domain;
- host translation;
- number/location/lane-selection behavior;
- whether every lane starts with a Spike or another selection mechanism applies;
- difficulty effects.

Do not assume prior-level starting-Spike behavior if Level 20 ROM logic differs.

---

# Investigation 6: Spiker eligibility independently

Recover Level 20:

- minimum Spikers;
- maximum Spikers;
- selection conditions;
- difficulty dependencies.

Do not infer Spiker eligibility from `$E0`.

Answer explicitly:

```
Can Level 20 have starting Spikes but no Spikers?
```

or:

```
Are Spikers also eligible?
```

Support the answer from ROM tables/control flow.

---

# Investigation 7: dynamic Spike-growth policy

If Spikers are eligible:

Determine:

- when they grow Spikes;
- where;
- starting/growth height semantics;
- maximum Spike height;
- retreat;
- destruction;
- interaction with pre-existing starting Spikes;
- terminal Tanker conversion;
- difficulty effects.

If Spikers are not eligible:

Document that starting Spikes exist independently and dynamic growth is unreachable.

Do not conflate these systems.

---

# Investigation 8: Spike geometry/gameplay state

Determine whether existing shared `Spike` representation supports Level 20 unchanged.

Trace:

- lane identity;
- starting height;
- growth direction;
- collision;
- player shot interaction;
- Blaster exit interaction;
- completion implications;
- reconstruction/death;
- rendering color/presentation.

Identify whether any Level 20-specific Spike behavior would be required.

The expected architecture is shared Spike mechanics plus data.

---

# Investigation 9: original wave supply

Recover Level 20 medium/default original supply.

Trace:

- ROM supply table/range;
- base;
- increment;
- internal/effective level arithmetic;
- difficulty modifiers.

Report easy/hard only as recovered dormant data.

Medium/default is the future production scope.

---

# Investigation 10: physical envelope

Determine:

- maximum active physical enemy records;
- interaction with starting Spikes if any;
- interaction with latent Tanker cargo;
- whether Spikes consume enemy slots;
- Egg admission/capacity effects.

Do not assume Spike objects consume the same envelope as enemy records.

---

# Investigation 11: species min/max

Recover Level 20:

- Flipper min/max;
- Tanker min/max;
- Spiker min/max;
- Pulsar min/max;
- Fuseball min/max.

Explain selection ordering and remaining random availability.

Do not rely on manual arcade enemy counting.

---

# Investigation 12: Tanker cargo

Determine:

- Tanker eligibility;
- cargo type;
- cargo count;
- difficulty variants;
- cargo route;
- release conditions;
- ownership/reconstruction.

Determine whether the cargo uses ordinary Level 20 Flipper program or a distinct cargo route.

Do not assume equivalence.

---

# Investigation 13: ordinary Flipper movement program

Recover Level 20's 16-position movement byte.

Trace full P-code semantics:

- advance cadence;
- flips;
- reversals;
- direction;
- depth hold;
- Spike predicate;
- route termination;
- rim handoff.

Compare against existing shared C# movement strategies.

Classify:

- existing reusable strategy;
- existing strategy needing semantic exposure;
- new reusable ROM strategy required;
- unresolved.

No Level20Flipper.

---

# Investigation 14: cargo Flipper movement

Recover the actual cargo route for released Tanker Flippers.

Determine whether:

- ordinary route applies;
- a cargo-specific route applies;
- initial direction differs;
- Spike interaction differs.

Map to existing shared strategy if possible.

---

# Investigation 15: Flipper/Tanker movement speed

Recover medium/default:

- raw byte;
- cracked ROM fixed-point value;
- absolute magnitude;
- Tanker copy relationship;
- difficulty variants.

Determine appropriate host translation consistent with accepted cross-level policy.

Do not visually tune.

---

# Investigation 16: Spiker speed/projectile if eligible

If Spikers are eligible, recover:

- Spiker speed;
- projectile speed;
- projectile cadence;
- retreat/terminal relationships;
- conversion into Tanker;
- Spike interaction.

Compare with shared actor.

Preserve accepted project invariant:

> Spiker projectiles must travel faster up the tube than the firing Spiker unless authoritative ROM/arcade evidence establishes a conflict that must be explicitly resolved.

Do not silently reproduce any slower-projectile interpretation.

---

# Investigation 17: Pulsar policy

Determine:

- eligibility;
- min/max;
- raw threshold;
- fixed speed;
- alternate/Flipper speed;
- mapped host threshold;
- host ratio;
- pulse beat;
- firing eligibility;
- difficulty changes.

Determine whether Level 20 remains configuration-only under the accepted shared parameterized Pulsar.

If not, identify exact generic missing capability.

Do not change the actor.

---

# Investigation 18: Fuseball policy

Determine:

- eligibility;
- min/max;
- movement;
- pending-supply/terminal policy;
- firing;
- speed.

If ineligible, keep all values dormant.

If eligible, map through the existing shared semantic policy architecture rather than adding Level 20 to ad-hoc flag lists.

---

# Investigation 19: firing policy

Recover Level 20:

- shot holdoff;
- final slot/index value;
- actual capacity;
- enemy shot speed;
- firing species;
- depth/state gates;
- random gates;
- difficulty modifiers;
- Pulsar firing;
- Spiker firing if applicable.

Compare with existing generic firing seam.

---

# Investigation 20: Egg/admission pipeline

Determine whether Level 20 uses the same:

- initial Eggs;
- reserve;
- active Egg maximum;
- approach maximum;
- hatch interval;
- lane sequence;
- direction sequence;
- generic species selector.

If not, identify established ROM/project difference.

No Level20Egg.

---

# Investigation 21: identity/ledger support

For every Level 20 eligible gameplay object determine whether current generic identity/lifecycle states are sufficient.

Specifically inspect:

- original identities;
- Tanker cargo;
- Spiker/Spike relationship;
- Pulsar;
- reserve;
- Egg;
- active;
- rim;
- terminal;
- destroyed;
- escaped;
- missing representation.

Starting Spikes may be gameplay objects without ordinary enemy identity obligations.

Establish that distinction explicitly.

---

# Investigation 22: death/reconstruction

Determine:

- what happens to unresolved originals after player death;
- Tanker cargo;
- Spikers;
- Spike objects;
- starting/grown Spike heights;
- Pulsars;
- actor runtime timers;
- movement-policy reapplication.

Determine whether Spike state is reconstructed, persisted, reset, or separately regenerated.

Use existing architecture where applicable.

---

# Investigation 23: completion

Determine whether starting/grown Spikes are completion obligations.

Trace ROM and current project behavior.

Answer explicitly:

- Does remaining Spike geometry block wave completion?
- Does a surviving Spiker block completion?
- Does its Spike persist through completion?
- How are final Spike/Spiker states treated during ExitZoom?

Do not infer from visual appearance.

---

# Investigation 24: semantic policy map

Produce a Level 20 semantic-policy table including:

- wave selection;
- pending-supply;
- Tanker cargo;
- Flipper program;
- Spike eligibility;
- Spike initialization;
- Spiker growth;
- Spiker terminal/conversion;
- Pulsar movement;
- firing;
- reconstruction;
- completion;
- rim lifecycle.

For each specify:

- current semantic seam;
- Level 20 configuration;
- new code needed yes/no.

Any need for direct `level == 20` checks in shared actors is a warning requiring explanation.

---

# Investigation 25: natural Level 19→20 progression

Determine the future transition requirements:

```
Level 19
   -> ExitZoom
   -> Level 20 Approach
   -> Level 20 Playing
```

Preserve:

- score/lives;
- Super Zapper recharge;
- cycle-1 palette;
- Shape 4 presentation;
- normal starfield/Approach;
- one canonical Level 20 configuration.

Do not implement.

---

# Investigation 26: direct Level 20 startup

Determine future:

```
--start-level 20
```

and:

```
--level 20
```

behavior.

Both should use one production configuration.

Do not implement.

---

# Investigation 27: terminal boundary

For the bounded future implementation:

- Level 20 terminal after completion;
- Level 21 unsupported.

Do not investigate Level 21 configuration.

---

# Investigation 28: recording implications

Determine effects on:

## `lvl1-16.json`

Expected to remain foundation oracle.

## `lvl-17-test.json`

Currently exhausts input in Level 18 and should not be affected by Level 20 support.

Do not modify recordings.

Recommend a Level 20 recording only after future manual acceptance if useful.

---

# Investigation 29: implementation-readiness matrix

Produce a complete Level 20 matrix with at least:

- mapping;
- shape;
- palette;
- presentation owner;
- supply;
- physical envelope;
- Egg policy;
- all species min/max;
- starting Spike eligibility;
- starting Spike height;
- dynamic Spike growth;
- Spiker eligibility;
- Flipper movement;
- cargo route;
- Flipper/Tanker speed;
- Spiker speed;
- Spiker projectile speed;
- Pulsar policy;
- Fuseball policy;
- firing;
- shot capacity/speed;
- identity;
- Spike state representation;
- reconstruction;
- completion;
- progression;
- direct startup;
- terminal boundary.

For every field give:

- value;
- evidence;
- classification;
- C# seam;
- new code yes/no;
- manual acceptance need.

---

# Investigation 30: complexity classification

Classify work as:

## Configuration only

## Existing shared strategy

## New reusable ROM strategy

## Generic architecture extension

## Project translation

## Manual acceptance only

No target-level actor/lifecycle bypass should be recommended.

---

# Investigation 31: regression plan

Design future permanent coverage for:

- Level 20 mapping;
- Shape 4 reuse;
- Level 4/20 effective-output equivalence;
- cycle-1 palette;
- Spike eligibility;
- starting Spike height;
- Spiker eligibility;
- dynamic Spike policy;
- wave supply/ranges;
- Tanker cargo;
- Flipper route;
- speeds;
- Pulsars;
- Spikers/projectiles if eligible;
- firing;
- ledger;
- reconstruction;
- completion;
- natural Level 19→20;
- direct Level 20;
- terminal Level 20;
- Level 21 unsupported;
- Levels 1–19 regressions;
- repeated Shape 1–4 equivalence;
- recordings.

Do not run the future implementation gate now.

---

# Evidence classifications

Use:

- ROM-BACKED
- ARCADE/MAME-OBSERVED
- EXISTING ACCEPTED PROJECT BEHAVIOR
- PROJECT TRANSLATION
- PROJECT DECISION
- REFERENCE-DERIVED
- UNRESOLVED

Neal's prior manual observation that Spikes resume at Level 20 is supporting arcade evidence, but ROM logic remains implementation authority.

---

# Readiness result

End with exactly one:

## READY FOR BOUNDED LEVEL 20 IMPLEMENTATION

Use only if:

- mapping is known;
- Shape 4 reuse is known;
- effective presentation risk is known;
- all eligibility is known;
- Spike and Spiker policies are independently established;
- supply/ranges/cargo are known;
- movement routes are known;
- required movement/projectile translations are known;
- shared actors/lifecycles represent everything safely;
- no Level 20-specific behavioral hack is required;
- progression/startup are bounded.

or:

## NOT READY

List exact blockers only.

Do not implement from this task.

---

# Required AI artifacts

Save this prompt as:

`AI-Logs/Prompts/2026-11-26-level20-rom-configuration-readonly-investigation-prompt.md`

Create:

`AI-Logs/Reports/2026-11-26-level20-rom-configuration-readonly-investigation-report.md`

Do not stage, commit, or push.

---

# Required report contents

1. Executive summary
2. Starting Git/worktree state
3. Evidence authorities
4. mapping/cycle position
5. Shape 4 reuse
6. Shape 4 effective-presentation risk audit
7. palette reuse
8. starting-Spike eligibility
9. starting-Spike height
10. Spiker eligibility
11. dynamic Spike policy
12. Spike shared-mechanics compatibility
13. supply
14. physical envelope
15. species ranges
16. Tanker cargo
17. ordinary Flipper movement byte
18. Flipper P-code semantics
19. cargo route
20. Flipper/Tanker speed
21. Spiker speed/projectile
22. Pulsar policy
23. Fuseball policy
24. firing
25. Egg/admission
26. identity/ledger compatibility
27. Spike identity/state distinction
28. death/reconstruction
29. completion
30. semantic policy map
31. natural Level 19→20
32. direct startup
33. terminal boundary
34. recordings
35. implementation-readiness matrix
36. configuration-only work
37. existing shared strategies
38. new reusable strategies
39. architecture extensions
40. project translations
41. manual-acceptance requirements
42. regression plan
43. READY/NOT READY
44. exact blockers
45. files/resources inspected
46. commands/calculations
47. production changed: no
48. tests changed: no
49. docs changed: no
50. stage/commit/push: none
51. Level 21+ work: none
52. recommended next step

Do not abbreviate because the result is READY.

---

# Stop conditions

STOP rather than guess if:

- Level 20 mapping is ambiguous;
- Shape 4 presentation ownership is ambiguous;
- starting-Spike eligibility/height cannot be established;
- Spiker eligibility cannot be independently established;
- starting/dynamic Spike relationship remains unclear;
- species ranges are ambiguous;
- cargo is ambiguous;
- movement program is unresolved;
- Spiker/projectile relationship conflicts with accepted arcade behavior;
- a required host translation has no evidence-backed basis;
- implementation would require Level 20-specific actor/lifecycle workarounds;
- ROM evidence materially conflicts with established arcade observation;
- commands stall or security blocks evidence gathering.

---

# Completion criteria

Complete only when:

- Level 20 configuration is fully specified or exact blockers are known;
- starting Spikes and Spikers are independently understood;
- parameters are applied only after eligibility;
- Shape 4/palette reuse is established;
- effective-output presentation risks are identified before implementation;
- wave composition comes from ROM evidence;
- movements/cargo/firing are known;
- shared lifecycle compatibility is verified;
- no Level 20 actor hack is proposed;
- progression/startup/terminal boundaries are bounded;
- detailed implementation/regression plan exists;
- no project behavior changed.

Then STOP.

TEMPEST-END-LEVEL20-ROM-CONFIGURATION-READONLY-INVESTIGATION-COMPLETE
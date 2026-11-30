# Tempest Level 20 Ordinary-Flipper Creation-Path Read-Only Investigation

## FAIL-CLOSED COMPLETION-TOKEN CHECK

Read the entire user-provided task before taking any action.

Before tools, files, commands, modifications, tests, builds, temporary experiments, or repository actions:

1. Locate the completion token near the end of this user-provided task.
2. Verify that exactly one complete token beginning with `TEMPEST-END-` appears on a line by itself in the user-provided task.
3. The token may contain only uppercase ASCII letters, digits, and hyphens after the `TEMPEST-END-` prefix.
4. VS Code/agent-generated reminders, tagged-file information, attachment metadata, or other system-generated context after the user's completion token do not invalidate it.
5. This check exists only to detect an incomplete or truncated user task.
6. If exactly one complete standalone `TEMPEST-END-` token cannot be found, STOP before any project or repository action and explain why.

The unique completion token is the final standalone line below.

---

# SUBSTANTIAL-PROMPT PREFLIGHT

Before project action verify:

- canonical completion token;
- this is READ-ONLY;
- Level 20 is the only audit scope;
- Levels 1–19 remain frozen;
- Level 21+ remains unsupported;
- no source/test/docs/recording modification is authorized;
- no commit/push is authorized;
- current Level 20 enemy-composition audit is classified before reuse;
- rejected/stale findings are not implementation authority;
- Neal's subjective composition perception is not a target;
- personal scratchpad/editor selection is excluded.

If anything conflicts with durable current instructions/checkpoint, STOP.

---

# Task

Perform one small bounded read-only investigation answering:

> **Can the Atari ROM create an ordinary original Flipper on medium/default Level 20 through any normal gameplay path despite Level 20 having `min_flippers = 0`, or does the current C# selector incorrectly permit ordinary Flippers in its remaining random-selection pool?**

Do not investigate the entire Level 20 wave again.

Do not implement a correction.

Do not tune enemy composition.

Do not infer the answer from how Level 20 looks during play.

Trace every normal ROM path that can result in a Flipper actor and classify the resulting Flipper as:

- ordinary original Flipper;
- Tanker cargo Flipper;
- reconstructed/re-entered original Flipper;
- reconstructed/re-entered cargo Flipper;
- converted/repackaged state;
- other proven source.

The key distinction is:

> Does the ROM ever initially assign a Level 20 **ordinary original identity** to Flipper when `min_flippers = 0`?

---

# Required authority

Read completely:

`AI-Logs/Reports/2026-11-29-level20-enemy-composition-rom-audit-report.md`

Also read current:

`.github/copilot-instructions.md`

`TEMPEST-DEVELOPMENT-NOTES.md`

`TEMPEST-BEHAVIOR-SPEC.md`

Inspect current implementation only as comparison:

- `Level20WaveSelection.cs`;
- Level 20 ledger/wave initialization;
- generic Egg/admission;
- Tanker cargo;
- death/re-entry;
- relevant Level 20 tests.

Use:

`Reference/arcade/Tempest Rom Source code.md`

as primary authority.

Do not search the Internet for replacement ROM data.

---

# Freshness classification

Treat the composition audit as:

**CURRENT READ-ONLY AUTHORITY** for:

- Level 20 supply 23;
- Tanker 1–1;
- Spiker 1–2;
- Pulsar 2–2;
- Flipper 0–4;
- Fuseball 0–0;
- cargo two Flippers;
- suspected ROM/C# remaining-selection mismatch.

Treat its statement that ordinary Flippers may be incorrectly selectable as:

**UNRESOLVED HYPOTHESIS**

not established defect.

This task resolves only that hypothesis.

---

# Frozen scope

```
Levels 1–19 = frozen
Level 20 = audit only
Level 21+ = unsupported
```

Do not recommend changing earlier selectors even if they use different semantics.

If a generic selector difference is discovered, report it but keep this task Level-20-scoped.

---

# Investigation 1: define "ordinary Flipper"

Define precisely in ROM/project terms:

## Ordinary original Flipper

A Flipper chosen directly as the species/type of an original enemy identity from the ordinary Level 20 supply.

Exclude from this category:

- Tanker cargo;
- latent cargo;
- released cargo;
- cargo re-entry;
- an actor becoming a Flipper through another lifecycle transition unless ROM explicitly retypes an original identity to Flipper;
- rendering-only representations.

Use this definition consistently.

---

# Investigation 2: reverify Level 20 Flipper parameters

Verify:

- `min_flippers = 0`;
- `max_flippers = 4`;
- effective Level 20 table row/index;
- difficulty medium/default;
- any `avl_flippers` calculation.

Explain what each value does.

Do not infer that maximum 4 means ordinary Flippers must be spawned.

---

# Investigation 3: trace initial type-selection entry

Start at the ROM routine that needs to create/admit another ordinary original enemy.

Trace completely through:

- active counts;
- availability calculations;
- minimum satisfaction;
- physical capacity;
- species dispatch;
- random selection;
- returned species/type.

Identify every branch that can return/create Flipper.

Do not stop after the random remaining loop.

---

# Investigation 4: minimum-satisfaction path

Determine whether the minimum-satisfaction path can choose Flipper when:

`min_flippers = 0`.

Trace exact comparisons.

Expected possibilities:

- impossible by definition;
- possible due to unsigned/zero semantics;
- possible through another branch.

Prove the result.

---

# Investigation 5: random remaining-selection path

Recheck the suspected path around the previously identified remaining-selection routine.

Determine exactly:

- how species list is scanned;
- whether `min_* == 0` causes a species to be skipped;
- whether `avl_* > 0` is independently sufficient;
- what happens after a skipped type;
- whether scan can wrap and later create a zero-min type;
- whether Flipper has another dispatch case outside the minimum table.

Provide faithful pseudocode.

---

# Investigation 6: single-available-species path

The prior audit notes special behavior when only one type is available.

Trace this separately.

If Flipper is the only species with availability:

- can it be created despite min=0?
- does the routine require an unsatisfied minimum?
- does it return no enemy instead?

This is important because a species excluded from the general random loop might still be created through a one-available-type branch.

---

# Investigation 7: explicit Flipper creation calls

Search the ROM/disassembly for all call sites/pathways that create a normal Flipper actor/type.

For each determine:

- caller;
- lifecycle context;
- whether it consumes an ordinary original identity;
- whether applicable to Level 20;
- required conditions.

Do not count drawing/rendering calls.

---

# Investigation 8: Egg hatching

Trace whether an Egg already has its final species assigned before hatching or may choose/convert species at hatch time.

Determine whether an ordinary Level 20 Egg can hatch to Flipper through a path not covered by initial species selection.

If so, trace the actual selector and applicability.

---

# Investigation 9: Tanker cargo

Trace Tanker cargo separately.

Confirm:

- Level 20 Tanker cargo contains two Flippers;
- cargo Flippers are not ordinary Level 20 original identities;
- released cargo can visibly look like ordinary Flippers;
- cargo lifecycle can therefore make manual gameplay appear to contain Flippers even if ordinary original Flippers are never selected.

Quantify only what is proven.

---

# Investigation 10: death/re-entry

Trace ordinary death/re-entry/reconstruction.

Determine whether:

- an original identity preserves its species;
- an original non-Flipper may return as Flipper;
- a cargo Flipper remains cargo;
- any random species reroll occurs on reconstruction.

This determines whether Flippers can appear later even if none were selected initially.

---

# Investigation 11: Spiker terminal conversion / Tanker relationships

Trace whether terminal Spiker conversion can indirectly create Flippers.

Determine:

- converted Spiker becomes Tanker;
- Tanker carries two Flipper cargo identities where applicable;
- whether those cargo identities are newly allocated, existing, or lifecycle-owned;
- whether they count as ordinary original Flippers.

Keep identity namespaces explicit.

---

# Investigation 12: other conversion paths

Search for any other runtime transition into Flipper type.

Examples to inspect if present:

- Tanker destruction;
- Egg retyping;
- reserve reconstruction;
- Zapper reconstruction;
- pending shot cargo;
- stillborn cargo;
- another species conversion.

For each classify ordinary versus cargo.

---

# Investigation 13: ROM conclusion

End the ROM trace with exactly one:

## ROM LEVEL 20 ORDINARY FLIPPERS ARE DIRECTLY SELECTABLE

Identify every legitimate selector path.

or:

## ROM LEVEL 20 ORDINARY FLIPPERS ARE NOT DIRECTLY SELECTABLE

State which visible Flippers can still appear and from what source.

or:

## ROM EVIDENCE REMAINS AMBIGUOUS

List exact ambiguity.

Do not use C# behavior to decide the ROM conclusion.

---

# Investigation 14: compare current C

Only after establishing ROM behavior, inspect current:

`Level20WaveSelection.SelectOriginalType`

Determine:

- whether ordinary Flipper can be returned;
- under exactly what active/count conditions;
- whether the path consumes an original identity;
- whether it is semantically equivalent to ROM conclusion.

State:

## MATCH

or:

## MISMATCH

or:

## PARTIAL / UNRESOLVED

---

# Investigation 15: bounded selector demonstration

If possible without modifying production/tests, use existing selector API/tests to demonstrate one explicit C# input state where:

- all Level 20 minimums are satisfied;
- Flipper availability remains below max;
- C# can select ordinary Flipper.

Use an explicit deterministic choice/seed if existing seams permit.

This is demonstration evidence, not implementation.

If no safe read-only seam exists, skip it and use source reasoning.

---

# Investigation 16: explain Neal's subjective observation neutrally

If ROM ordinary Flippers are not selectable:

- explain that visible Flippers may still come from Tanker cargo/conversion;
- do not state that Neal saw too many Flippers.

If ROM ordinary Flippers are selectable:

- explain why composition may legitimately vary.

If ambiguous:

- say so.

Do not retroactively reinterpret Neal's manual observations.

---

# Investigation 17: confidence

Give confidence separately for:

- `min_flippers = 0`;
- `max_flippers = 4`;
- ordinary direct selection conclusion;
- cargo Flipper source;
- re-entry species preservation;
- terminal conversion cargo source;
- C# match/mismatch.

Use HIGH / MEDIUM / LOW with supporting evidence.

---

# Investigation 18: future correction seam if mismatch

If a mismatch is proven, recommend only the smallest future semantic correction.

Requirements:

- Level 20 only unless shared evidence independently authorizes more;
- no arbitrary count tuning;
- preserve supply 23;
- preserve cargo;
- preserve Tanker/Spiker/Pulsar ranges;
- preserve frozen Levels 1–19;
- candidate tests;
- early 32-checkpoint campaign profile gate.

Do not implement it here.

---

# No production/test modification

Do not modify:

- production;
- tests;
- docs;
- campaign profile;
- gameplay recordings.

Only create the requested prompt/report artifacts.

---

# Required AI artifacts

Save this prompt as:

`AI-Logs/Prompts/2026-11-29-level20-ordinary-flipper-creation-path-investigation-prompt.md`

Create:

`AI-Logs/Reports/2026-11-29-level20-ordinary-flipper-creation-path-investigation-report.md`

Do not stage, commit, or push.

---

# Required report contents

1. Executive summary
2. Prompt preflight
3. Starting Git/worktree state
4. Current authority/freshness classification
5. Definition of ordinary Flipper
6. Level 20 Flipper parameters
7. ordinary type-selection entry
8. minimum-satisfaction path
9. random remaining-selection path
10. single-available-species path
11. explicit Flipper creation call sites
12. Egg hatch behavior
13. Tanker cargo
14. death/re-entry
15. Spiker terminal conversion relationship
16. other Flipper conversion paths
17. complete ROM Flipper source inventory
18. ROM selectable/not-selectable/ambiguous conclusion
19. current C# selection path
20. ROM/C# MATCH/MISMATCH
21. bounded C# demonstration if performed
22. manual-observation interpretation
23. confidence table
24. exact unresolved issues
25. smallest future correction seam if needed
26. frozen-level implications
27. files/resources inspected
28. commands/calculations
29. production changed: no
30. tests changed: no
31. docs changed: no
32. recordings/profile changed: no
33. stage/commit/push: none
34. Level 20 acceptance status
35. Level 21+ untouched
36. recommended next step

---

# Stop conditions

STOP rather than guess if:

- ordinary versus cargo identity cannot be separated;
- species selection control flow remains ambiguous;
- zero-min semantics cannot be proven;
- Egg hatching introduces an unresolved alternate selector;
- reconstruction species behavior is unclear;
- C# comparison would require modification;
- a correction would affect frozen Levels 1–19;
- commands stall or security blocks analysis.

---

# Completion criteria

Complete only when:

- every normal ROM path capable of creating visible Level 20 Flippers is classified;
- ordinary versus cargo Flippers are separated;
- zero-min behavior is proven;
- random and single-available paths are traced;
- Egg/re-entry/conversion paths are accounted for;
- ROM conclusion is explicit;
- C# match/mismatch is explicit;
- confidence is field-specific;
- no production/tests/docs/recordings changed;
- Levels 1–19 remain frozen;
- Level 20 remains pending;
- Level 21+ remains untouched.

Then STOP.

TEMPEST-END-LEVEL20-ORDINARY-FLIPPER-CREATION-PATH-INVESTIGATION-COMPLETE
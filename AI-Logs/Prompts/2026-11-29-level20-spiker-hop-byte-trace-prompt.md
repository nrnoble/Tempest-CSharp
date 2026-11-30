# Tempest Level 20 Spiker-Hop Persistent-State Byte-Level ROM Trace

## FAIL-CLOSED COMPLETION-TOKEN CHECK

Read the entire user-provided task before taking any action.

Before tools, files, commands, modifications, tests, builds, temporary experiments, or repository actions:

1. Locate the completion token near the end of this user-provided task.
2. Verify that exactly one complete token beginning with `TEMPEST-END-` appears on a line by itself in the user-provided task.
3. The token may contain only uppercase ASCII letters, digits, and hyphens after the `TEMPEST-END-` prefix.
4. VS Code/agent-generated context after the completion token does not invalidate it.
5. This check exists only to detect an incomplete or truncated task.
6. If exactly one valid standalone token cannot be found, STOP before project action.

The unique completion token is the final standalone line below.

---

# Task

Perform one extremely narrow byte/instruction-level ROM trace resolving the remaining ambiguity in the Level 20 Spiker near-rim lane-hop transition.

Do not investigate Spiker behavior broadly.

Do not revisit:

- eligibility;
- species count;
- speed;
- projectile speed;
- firing;
- ordinary destroyability;
- player-shot collision;
- starting-Spike eligibility;
- identity;
- completion;
- presentation;
- Level 20 enemy composition;
- earlier accepted Spiker levels.

Those are outside scope and remain established/current.

Resolve only these five questions:

1. At `$F2` near-rim transition, exactly what persistent Spike-tip value is written or retained for the **source lane**?
2. After `spiker_hop` selects the **destination lane**, exactly what happens to an already nonzero destination Spike tip?
3. If the destination lane's Spike tip is zero, exactly when and how is `$F1` applied?
4. After the actor coordinate is set to `$F0`, exactly how does actor movement interact with the destination persistent Spike tip on subsequent updates?
5. Does ROM semantics naturally permit the actor to re-enter `spiker_hop` almost immediately, or does the resulting persistent state prevent the rapid repeated-hop behavior seen in C#?

Do not implement a correction.

---

# Current defect authority

Read completely:

`AI-Logs/Reports/2026-11-29-level20-instant-spiker-lane-fill-investigation-report.md`

`AI-Logs/Reports/2026-11-29-level20-instant-spiker-correction-report.md`

Treat the latter as:

`BLOCKED — NO IMPLEMENTATION`

Its unresolved five transition questions define this task.

Do not reopen conclusions already classified HIGH confidence in the investigation report.

---

# Known current facts — freeze

Treat these as established for this task:

- bug recording is deterministic;
- first bad transition occurs at tick 356;
- actor speed remains `1.5f`;
- actor normal displacement is not the defect;
- simulation state, not rendering, causes the defect;
- repeated near-rim lane transitions leave successive lane Spike tips around 396;
- `$F2` is the near-rim trigger;
- `$F0` is the actor hop-return coordinate;
- `$F1` participates in zero-lane Spike initialization;
- lane selection uses persistent Spike state;
- Levels 1–19 are frozen;
- Level 20 is the only `RomNearRim` user.

Do not spend investigation time reproving these facts.

---

# Source authority

Use only the local Atari Rev. 2 disassembly:

`Reference/arcade/Tempest Rom Source code.md`

Inspect only the bounded routines/instructions needed to trace:

- Spiker normal update immediately before near-rim condition;
- `$F2` comparison;
- source-lane Spike write/compare;
- `spiker_hop`;
- destination-lane index assignment;
- zero-lane `$F1` handling;
- `$F0` actor assignment;
- first subsequent update after hop.

Follow called helper routines only where necessary to resolve these values.

Do not search the Internet.

Do not inspect screenshots/videos.

---

# Trace method

Do not begin with semantic pseudocode.

First produce an instruction/data-flow trace.

For every relevant instruction record:

- ROM address;
- opcode/instruction;
- accumulator/register input;
- carry/zero/negative state where relevant;
- memory operand;
- value before;
- value after;
- branch taken/not taken;
- semantic role only after the arithmetic is proven.

Pay particular attention to unsigned comparisons and carry/borrow behavior.

Do not infer greater-than/less-than direction from label names.

---

# Identify persistent state memory

Identify exact memory locations/arrays representing:

- current Spiker along coordinate;
- current lane;
- persistent Spike-tip value for current lane;
- candidate destination lane;
- destination persistent Spike-tip value;
- any temporary comparison value.

State whether values are:

- actor state;
- lane state;
- temporary state;
- index;
- packed representation.

Do not translate into C# until ROM meaning is proven.

---

# Concrete Trace A — nonzero source, nonzero destination

Use a concrete symbolic/byte example consistent with the ROM branch.

Starting condition:

- Spiker reaches near-rim `$F2`;
- source lane Spike tip is nonzero;
- selected destination lane Spike tip is also nonzero.

Trace exact instructions through:

```
source update
→ near-rim test
→ hop selection
→ destination selection
→ actor $F0 assignment
→ first destination update
```

Record exact source/destination lane values before and after.

Do not choose host C# floats for this trace.

Use ROM-domain bytes.

---

# Concrete Trace B — nonzero source, zero destination

Repeat with:

- source lane nonzero;
- destination lane zero.

Trace:

- when zero is detected;
- exact instruction assigning `$F1`;
- which lane receives `$F1`;
- whether `$F1` persists;
- whether actor movement occurs before/after seeding;
- first subsequent comparison between actor coordinate and lane tip.

This must resolve seed timing.

---

# Concrete Trace C — post-hop immediate next updates

Starting immediately after:

```
actor along = $F0
```

Trace enough subsequent normal updates to determine:

- next actor coordinate;
- persistent tip comparison;
- whether tip grows;
- whether actor can satisfy `$F2` hop condition again immediately;
- what state prevents or permits repeated hopping.

Do not rely on C# timing.

Use ROM instruction/state order.

---

# Source-lane conclusion

End with exactly one proven rule for the source lane:

## SOURCE TIP PRESERVED

## SOURCE TIP UPDATED TO ACTOR-RELATED VALUE

## SOURCE TIP CLAMPED TO SPECIFIC ROM VALUE

## OTHER — specify

or:

## SOURCE TIP SEMANTICS UNRESOLVED

Support with instruction addresses.

---

# Nonzero-destination conclusion

End with exactly one:

## EXISTING DESTINATION TIP PRESERVED

## EXISTING DESTINATION TIP UPDATED

## EXISTING DESTINATION TIP MAY CONDITIONALLY CHANGE

## OTHER — specify

or:

## NONZERO DESTINATION SEMANTICS UNRESOLVED

Support with byte trace.

---

# Zero-destination conclusion

End with exactly one:

## ZERO DESTINATION IMMEDIATELY SEEDED $F1

## ZERO DESTINATION SEEDED $F1 ON NEXT UPDATE

## ZERO DESTINATION RECEIVES ANOTHER VALUE

## OTHER — specify

or:

## ZERO DESTINATION SEMANTICS UNRESOLVED

State whether the seed persists.

---

# `$F0` conclusion

Prove whether `$F0` is:

- actor-only position;
- actor and lane-tip value;
- actor position that indirectly causes later lane growth;
- another mechanism.

Do not reuse `$F0` as lane state without direct evidence.

---

# Re-hop conclusion

End with exactly one:

## IMMEDIATE/NEAR-IMMEDIATE RE-HOP IS ROM-VALID

or:

## PERSISTENT STATE PREVENTS RAPID RE-HOP

or:

## ANOTHER ROM STATE/COUNTER PREVENTS RAPID RE-HOP

or:

## RAPID RE-HOP SEMANTICS UNRESOLVED

Show the exact state/branch causing the result.

---

# Compare with current C# only after ROM trace

After all five ROM conclusions are established, compare current `RomNearRim` implementation.

For each conclusion state:

- MATCH;
- MISMATCH;
- PARTIAL.

Identify the first C# semantic mismatch producing the bug.

Do not inspect unrelated code.

---

# Maintainable correction specification

If ROM semantics are now resolved, specify the smallest future C# correction in semantic terms.

Do not require copying assembly structure.

Possible semantic operations:

- finalize source tip;
- preserve destination tip;
- seed empty destination;
- set actor return position;
- resume growth;
- gate next hop through correct state.

Use only proven operations.

Do not implement.

---

# Negative fixture relation

Explain how the proven correction should change:

`TEMP\GameplayRecordings\Tests\lvl-20-instantSpikers.json`

Do not require old state continuity.

Identify the semantic invariant future regression should test.

Do not modify the recording.

---

# Readiness

End with exactly one:

## READY FOR BOUNDED LEVEL 20 INSTANT-SPIKER CORRECTION

Only if all five questions are resolved sufficiently to implement without guessing.

or:

## NOT READY

List whichever of the five questions remain unresolved.

Do not broaden investigation.

---

# Required AI artifacts

Save this prompt as:

`AI-Logs/Prompts/2026-11-29-level20-spiker-hop-byte-trace-prompt.md`

Create:

`AI-Logs/Reports/2026-11-29-level20-spiker-hop-byte-trace-report.md`

Do not stage, commit, or push.

---

# Required report contents

1. Executive summary
2. Prompt preflight
3. Frozen known facts
4. bounded ROM routines inspected
5. state-memory map
6. instruction trace
7. Trace A
8. Trace B
9. Trace C
10. source-lane conclusion
11. nonzero-destination conclusion
12. zero-destination conclusion
13. `$F0` conclusion
14. re-hop conclusion
15. current C# comparison
16. first semantic mismatch
17. future correction specification
18. negative-fixture regression invariant
19. evidence classifications
20. remaining uncertainties
21. READY/NOT READY
22. files/resources inspected
23. commands/calculations
24. production changed: no
25. tests changed: no
26. recordings changed: no
27. stage/commit/push: none
28. recommended next step

---

# Stop conditions

STOP rather than guess if:

- any of the five required transition semantics cannot be resolved;
- carry/branch direction remains ambiguous;
- memory ownership cannot distinguish actor versus lane state;
- the trace requires production modification;
- evidence starts pulling the investigation into broader Spiker behavior;
- commands stall or security blocks analysis.

Do not solve ambiguity with project intuition.

---

# Completion criteria

Complete only when:

- source-lane behavior is proven;
- nonzero-destination behavior is proven;
- zero-destination `$F1` timing is proven;
- `$F0` ownership/effect is proven;
- rapid re-hop behavior is proven or explicitly unresolved;
- current C# is compared against each;
- no broad Spiker behavior is reopened;
- no production/tests/recordings changed.

Then STOP.

TEMPEST-END-LEVEL20-SPIKER-HOP-BYTE-TRACE-COMPLETE
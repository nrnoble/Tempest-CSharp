# Tempest Level 20 Instant-Spiker-Lane-Fill Read-Only Root-Cause Investigation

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

Apply all current durable authority, freshness, frozen-level, recording, and repository-safety instructions.

Before project action verify and record:

- this is a READ-ONLY investigation;
- Level 20 is the only candidate scope;
- Levels 1–19 remain frozen;
- Level 21+ remains unsupported;
- only the explicitly named recording may be inspected;
- only the explicitly authorized tick window and small bounded context may be analyzed;
- no screenshot, video, unrelated recording, or repository image analysis is authorized;
- no production, test, documentation, profile, or recording modification is authorized;
- no commit or push is authorized;
- rejected historical lifecycle work is not implementation authority;
- the current narrow Level 20 envelope candidate is the implementation under investigation.

If current durable instructions or checkpoint conflict with this scope, STOP before investigation.

---

# Task

Perform a bounded read-only root-cause investigation of a short-lived Level 20 Spiker defect reproduced by:

`.\TEMP\GameplayRecordings\Tests\llvl-20-instantSpikers.json`

Preserve the filename exactly as written, including the double `l` at the beginning of `llvl`.

Neal reports:

- the recording is a Level 20 playback;
- before tick 356, Spiker and Spike behavior appears normal;
- from ticks 356 through 384, Spikers appear to fill their entire lanes to the rim almost instantly;
- after tick 384, Spiker behavior appears normal again;
- the abnormal behavior is therefore temporary and bounded;
- Neal has not asserted whether the actor, Spike lane geometry, or rendering is responsible.

Determine the first incorrect state transition or data assignment responsible for the temporary instant lane fill.

Do not implement a correction.

Do not tune any Spiker parameter.

Do not alter the recording.

Do not inspect unrelated recordings.

---

# Immediate authorities

Read current durable instructions and checkpoint first.

Read completely:

`AI-Logs/Reports/2026-11-29-level20-narrow-spiker-envelope-implementation-report.md`

`AI-Logs/Reports/2026-11-29-level20-ordinary-flipper-selection-correction-report.md`

`AI-Logs/Reports/2026-11-29-level20-spiker-envelope-frozen-controls-investigation-report.md`

`AI-Logs/Reports/2026-11-29-level20-rejected-spiker-lifecycle-rollback-report.md`

Read the rejected global implementation report only if needed to distinguish rejected behavior from the current opt-in implementation:

`AI-Logs/Reports/2026-11-28-level20-generic-spiker-maximum-height-correction-report.md`

Classify it as REJECTED.

Inspect current relevant source:

- `Spiker.cs`;
- `Spike.cs`;
- `Level20RomEnvelopeMapper.cs`;
- `LevelConfiguration.cs`;
- `TempestGame.cs`;
- player-shot and enemy-shot handling only where relevant;
- Spike rendering and entity-depth projection only where source/state evidence indicates a possible presentation issue;
- recording/playback state access;
- relevant Level 20 tests.

Use the current source, not historical summaries, as implementation reality.

---

# Recording scope

Authorized recording:

`.\TEMP\GameplayRecordings\Tests\llvl-20-instantSpikers.json`

Primary defect window:

```
ticks 356–384 inclusive
```

Authorized bounded context:

```
ticks 340–400
```

Use the wider context only to establish:

- stable behavior before the defect;
- first divergent transition;
- defect duration;
- stable behavior after the defect.

Do not inspect the entire recording unless the recording header/startup configuration must be read to reproduce the authorized window.

Do not inspect unrelated recordings.

Do not modify, normalize, regenerate, relocate, or overwrite the named recording.

---

# Manual evidence classification

Record:

## MANUAL LEVEL 20 INSTANT-LANE-FILL DEFECT

- MAME/arcade equivalence has not yet been claimed for this event.
- The observed C# defect is deterministic in the named recording.
- Spiker behavior appears normal before tick 356.
- Spikers appear to fill their lanes to the rim during ticks 356–384.
- Behavior appears normal again after tick 384.
- The visible effect may originate from actor simulation, persistent Spike lane state, lifecycle transition, coordinate conversion, or rendering.
- Root cause is unresolved before this investigation.

Do not state that Spiker speed is wrong merely because the visible change is fast.

---

# Investigation 1: recording startup and deterministic reproduction

Read only the recording metadata required to establish:

- starting displayed level;
- seed;
- relevant startup configuration;
- frame/tick count;
- whether playback is strict and deterministic;
- whether the recording selects direct Level 20 production;
- whether any diagnostic override is active.

Run bounded headless playback sufficient to prove:

- the recording loads;
- ticks 340–400 are reachable;
- the same defect-relevant state is reproducible;
- no recording parse or startup mismatch explains the observation.

Do not launch the interactive game.

---

# Investigation 2: define actor state versus lane state

At ticks 340–400, distinguish:

## Spiker actor state

- identity;
- lane;
- actor height;
- movement direction;
- lifecycle policy;
- lifecycle state;
- effective speed;
- pending-supply state;
- conversion state.

## Persistent Spike lane state

- lane index;
- Spike-tip height before update;
- Spike-tip height after update;
- whether the lane is newly selected;
- whether the lane had zero/nonzero state;
- whether `$F1` seed semantics applied;
- whether the lane height was assigned, grown, clamped, or replaced.

## Rendering state

- actor depth submitted to rendering;
- Spike tip/line endpoint submitted to rendering;
- shape/lane projection;
- whether simulation values are transformed correctly.

Do not conflate Spiker actor height with Spike lane-tip height.

---

# Investigation 3: identify all relevant transitions

For each Spiker active in the authorized window, record meaningful transitions only.

At minimum inspect:

- Building/climbing;
- near-rim boundary crossing;
- lane-hop/return;
- shortest-lane selection;
- zero-lane seed;
- pending-positive continuation;
- pending-zero conversion;
- retreat/reversal;
- destruction;
- reconstruction/re-entry.

Identify whether tick 356 or the first nearby incorrect tick coincides with any transition.

---

# Investigation 4: locate the first incorrect tick

Do not assume tick 356 is the exact first state divergence merely because that is the first visually observed defective tick.

Within ticks 340–400:

1. identify the last correct state;
2. identify the first incorrect state;
3. identify the state assignment or transition between them;
4. report expected semantic behavior;
5. report actual state;
6. identify the responsible source path.

Use the smallest available deterministic state summary.

Do not build an every-tick general-purpose profiler.

Temporary bounded diagnostic output is allowed only if produced through existing development/test seams and removed before completion.

Do not modify production to add instrumentation.

If current seams cannot reveal the state safely, STOP and identify the missing observable rather than adding code in a read-only task.

---

# Investigation 5: actor-height audit

Determine whether any Spiker actor itself jumps unexpectedly.

For each relevant actor compare:

- height at tick N;
- height at tick N+1;
- configured movement speed `1.5f`;
- expected maximum per active update;
- lifecycle transition;
- clamp or return coordinate.

If actor movement remains bounded while the Spike lane fills instantly, classify the actor speed/movement as not responsible.

If the actor jumps, identify the exact assignment and source.

---

# Investigation 6: persistent Spike-tip audit

Determine whether persistent lane state receives a large assignment.

Trace every write to the affected lane state during the window.

Pay special attention to:

- current Spiker height copied to lane tip;
- `$F0` hop-return mapping;
- `$F1` zero-lane seed mapping;
- `$F2` near-rim clamp;
- selected lane state;
- old lane versus new lane;
- units/orientation;
- zero/nonzero lane handling;
- maximum/clamp functions.

Determine whether a value intended for:

- actor position;
- hop position;
- near-rim threshold;
- seed;

is incorrectly being used as the persistent Spike-tip height.

---

# Investigation 7: lane-selection audit

At every near-rim lane transition in the window, determine:

- source lane;
- selected destination lane;
- destination lane's prior Spike height;
- tie-breaking result;
- whether the selected lane was zero;
- seed behavior;
- actor return height;
- lane-state result.

Check one-Spiker and two-Spiker interaction if both are active.

Determine whether two actors can write the same lane state during one update and whether update order matters.

---

# Investigation 8: coordinate-domain audit

Trace every relevant value through:

```
ROM semantic coordinate
→ Level20RomEnvelopeMapper
→ C# simulation height
→ persistent Spike lane state
→ render projection
```

Verify:

- `$20` deep boundary;
- `$F0` hop return;
- `$F1` zero-lane seed;
- `$F2` near-rim boundary;
- Level depth;
- orientation;
- clamp direction;
- equality/crossing behavior.

Identify whether a near-rim host value is valid for actor position but invalid as a Spike seed/tip state.

Do not derive replacement constants visually.

---

# Investigation 9: simulation versus rendering classification

End this section with exactly one:

## SIMULATION-STATE DEFECT

The stored actor or Spike state becomes incorrect.

## RENDERING/PRESENTATION DEFECT

Simulation state remains correct, but submitted/projected geometry becomes incorrect.

## MIXED DEFECT

Both state and rendering contribute.

## UNRESOLVED

Evidence insufficient.

Do not infer from the screen alone.

---

# Investigation 10: explain temporary duration

Explain why the defect occurs only during ticks 356–384.

Determine what ends it:

- actor destruction;
- lane hop;
- return to Building;
- lane state overwritten;
- lane state reset;
- conversion;
- rendering-state transition;
- another proven event.

A credible root cause must explain:

```
normal before
abnormal for bounded interval
normal afterward
```

---

# Investigation 11: previous fixes and frozen scope

Verify that:

- Level 20 remains the only user of `RomNearRim`;
- Levels 1–19 use `ExistingAccepted`;
- the campaign profile and earlier accepted behavior are not implicated;
- ordinary-Flipper selection correction is unrelated unless evidence proves otherwise;
- Spiker speed remains `1.5f`;
- projectile speed remains `3.0f`.

Do not reopen previously fixed behavior without direct evidence.

---

# Investigation 12: test gap

Identify why current Level 20 tests did not detect the defect.

Check whether tests verify only:

- eventual near-rim reach;
- deterministic lane selection;
- pending continuation;
- ordinary destroyability;

without verifying bounded per-tick lane-tip growth or correct lane state after hop.

Design the smallest future regression oracle.

Examples to evaluate:

- maximum actor displacement per active update;
- maximum Spike-tip increase per update;
- hop does not set destination Spike tip to near-rim;
- zero-lane seed uses correct semantic value;
- two-Spiker same-window interaction;
- exact recording ticks 340–400.

Do not add tests in this task.

---

# Investigation 13: correction classification

Determine the smallest future correction seam.

Classify it as one of:

## LEVEL 20 ENVELOPE MAPPER DEFECT

## LEVEL 20 LANE-SELECTION/SEED DEFECT

## SHARED SPIKE-STATE ASSIGNMENT DEFECT

## LEVEL 20 LIFECYCLE-TRANSITION DEFECT

## RENDERING DEFECT

## OTHER PROVEN DEFECT

The future correction must remain Level-20-scoped unless evidence proves a shared defect without altering frozen Levels 1–19.

Do not implement it.

---

# Confidence assessment

Report HIGH/MEDIUM/LOW confidence for:

- deterministic reproduction;
- first incorrect tick;
- actor-height result;
- Spike-tip result;
- lane-selection result;
- coordinate mapping;
- simulation/rendering classification;
- temporary-duration explanation;
- correction seam.

State what evidence supports each rating.

---

# Readiness result

End with exactly one:

## READY FOR BOUNDED LEVEL 20 INSTANT-SPIKER CORRECTION

Use only if:

- deterministic reproduction is established;
- first incorrect transition is identified;
- simulation versus rendering is classified;
- temporary duration is explained;
- smallest correction seam is known;
- frozen Levels 1–19 can remain unchanged;
- a permanent regression test can be specified.

or:

## NOT READY

List exact blockers only.

Do not implement from this task.

---

# Required AI artifacts

Save this prompt as:

`AI-Logs/Prompts/2026-11-29-level20-instant-spiker-lane-fill-investigation-prompt.md`

Create:

`AI-Logs/Reports/2026-11-29-level20-instant-spiker-lane-fill-investigation-report.md`

Do not stage, commit, or push.

---

# Required report contents

1. Executive summary
2. Prompt preflight
3. Starting Git/worktree state
4. Current checkpoint
5. Manual defect evidence
6. Recording metadata/startup
7. Deterministic reproduction
8. Authorized tick window
9. active Spiker inventory
10. actor versus lane-state distinction
11. last correct state
12. first incorrect tick
13. first incorrect transition
14. actor-height analysis
15. persistent Spike-tip analysis
16. lane-selection analysis
17. one/two-Spiker interaction
18. coordinate-domain audit
19. simulation/rendering classification
20. defect-duration explanation
21. frozen-level assessment
22. previous-fix preservation
23. current test gap
24. proposed regression oracle
25. smallest correction seam
26. confidence table
27. READY/NOT READY
28. exact blockers
29. files/resources inspected
30. commands/calculations
31. temporary diagnostics created/removed
32. production changed: no
33. tests changed: no
34. docs changed: no
35. recording/profile changed: no
36. stage/commit/push: none
37. Level 20 acceptance status
38. Level 21+ untouched
39. recommended next step

Do not abbreviate because the result is READY.

---

# Stop conditions

STOP rather than guess if:

- the recording cannot be loaded exactly as named;
- ticks 340–400 cannot be reproduced deterministically;
- state cannot be observed without production modification;
- actor and Spike-tip state cannot be separated;
- the first incorrect transition cannot be identified;
- a future correction would alter Levels 1–19;
- the recording must be modified;
- analysis requires unrelated images/videos/recordings;
- commands stall or security blocks investigation.

---

# Completion criteria

Complete only when:

- the named recording reproduces the defect;
- the first incorrect tick/transition is identified;
- actor versus lane-state behavior is separated;
- coordinate mapping is traced;
- temporary duration is explained;
- simulation/rendering cause is classified;
- correction seam is bounded;
- permanent regression test is designed;
- no production/tests/docs/recordings changed;
- Levels 1–19 remain frozen;
- Level 20 remains pending;
- Level 21+ remains untouched.

Then STOP.

TEMPEST-END-LEVEL20-INSTANT-SPIKER-LANE-FILL-INVESTIGATION-COMPLETE
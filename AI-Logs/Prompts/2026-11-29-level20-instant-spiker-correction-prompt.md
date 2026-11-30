# Tempest Level 20 Instant-Spiker Lane-Fill Bounded Correction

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

Apply all current durable authority, freshness, regression, frozen-level, recording, and repository-safety instructions.

Before project action verify and record:

- this is a bounded Level 20 correction;
- Levels 1–19 are frozen;
- Level 21+ remains unsupported;
- the named bug recording is a **negative regression fixture**, not an accepted-good behavioral oracle;
- the bug recording itself must remain byte-for-byte unchanged;
- the old defective simulation result from that recording is expected to change;
- `lvl1-16.json` and its profile remain accepted-good regression oracles;
- no commit/push is authorized;
- manual Level 20 acceptance remains pending;
- rejected historical lifecycle work is not authority.

If durable current instructions/checkpoint conflict with this scope, STOP.

---

# Task

Implement the bounded Level 20 instant-Spiker correction established by the completed read-only investigation.

Bug-reproduction recording:

`TEMP\GameplayRecordings\Tests\lvl-20-instantSpikers.json`

Preserve the filename exactly.

The investigation established:

- deterministic recording;
- Level 20 direct production;
- seed 328327373;
- 1,529 recorded frames;
- behavior normal before tick 356;
- first incorrect transition at tick 356;
- abnormal sequential lane filling through the tick-356–377 region;
- original Spiker disappears at tick 378;
- replacement Spiker begins normally at tick 384;
- actor movement remains bounded at effective `1.5f`;
- defect is persistent Spike lane-state/lifecycle behavior, not actor-speed overflow;
- renderer correctly reflects stored simulation state;
- defect classification: **SIMULATION-STATE DEFECT**;
- smallest correction seam: Level 20 `RomNearRim` near-rim lane-hop/return and persistent Spike-tip transition.

Implement the smallest candidate correction.

Do not change Levels 1–19.

Do not change Level 20 Spiker speed.

Do not change presentation.

Do not modify the recording.

Do not require the corrected playback to reproduce the old buggy state.

---

# Negative-regression-fixture authority

This section is critical.

The recording:

`TEMP\GameplayRecordings\Tests\lvl-20-instantSpikers.json`

was deliberately captured while the bug existed.

It is a **bug-reproduction input fixture**.

It is not an accepted-good simulation-state oracle.

Therefore:

## Preserve

- recording file;
- recording inputs;
- startup configuration;
- seed;
- duration;
- ability to replay deterministically.

## Expected to change

After correction:

- actor lifecycle state may diverge from the old buggy playback;
- Spike lane-tip values should diverge;
- lane sequence may diverge;
- actor identity timing may diverge;
- destruction/re-entry timing may diverge;
- score may diverge;
- final state/telemetry may diverge.

Do not classify these changes as regressions merely because they differ from the buggy baseline.

## Required success criterion

The same recorded input must no longer reproduce the **specific bug invariant**:

> A near-rim Spiker must not rapidly leave successive destination lanes filled to near-rim Spike-tip height across the reproduced tick window through the erroneous lane-hop/persistent-tip transition.

The regression oracle protects the absence of the bug, not equality with the buggy output.

---

# Good recording versus bug recording

Keep these semantics separate.

## Accepted-good recording

`TEMP/GameplayRecordings/lvl1-16.json`

Expected behavior must remain unchanged.

Its 32-checkpoint profile is immutable.

Any mismatch is a frozen-level regression.

## Bug-reproduction recording

`TEMP/GameplayRecordings\Tests\lvl-20-instantSpikers.json`

Inputs remain immutable.

Old resulting state is **not** immutable.

Corrected simulation is expected to differ.

Do not create playback-compatibility logic to preserve buggy behavior.

Do not regenerate or rewrite the input recording after correction merely because playback outcome differs.

---

# Immediate authority

Read completely:

`AI-Logs/Reports/2026-11-29-level20-instant-spiker-lane-fill-investigation-report.md`

Also read current:

`AI-Logs/Reports/2026-11-29-level20-narrow-spiker-envelope-implementation-report.md`

`AI-Logs/Reports/2026-11-29-level20-ordinary-flipper-selection-correction-report.md`

`AI-Logs/Reports/2026-11-29-level20-spiker-envelope-frozen-controls-investigation-report.md`

`AI-Logs/Reports/2026-11-29-level20-rejected-spiker-lifecycle-rollback-report.md`

Current durable authorities:

`.github/copilot-instructions.md`

`TEMPEST-DEVELOPMENT-NOTES.md`

`TEMPEST-BEHAVIOR-SPEC.md`

Inspect current relevant source/tests.

Use the instant-Spiker investigation as immediate defect authority.

---

# Supersedes metadata

The correction report must include:

## Supersedes

- current Level 20 `RomNearRim` behavior that repeatedly leaves visited destination lanes with near-rim persistent Spike tips during the bug window;
- any test assumption that this repeated near-rim lane filling is acceptable Level 20 behavior.

## Does not supersede

- Levels 1–19 accepted behavior;
- `ExistingAccepted` Spiker policy;
- Level 20 Spiker `$D0` / `1.5f`;
- projectile `3.0f`;
- Level 20 ordinary destroyability;
- `$E0` starting Spikes;
- Level 20 Spiker eligibility 1–2;
- ordinary-Flipper selection correction;
- Level 20 Shape 4 presentation;
- Level 20 enemy-composition parameters;
- `lvl1-16.json`;
- the 32-checkpoint campaign profile.

---

# Frozen compatibility firewall

```
Levels 1–19 = frozen
Level 20 = bounded correction
Level 21+ = unsupported
```

The correction must remain inside the Level 20 opt-in envelope strategy or its Level-20-selected semantic helpers.

Do not alter `ExistingAccepted` behavior.

If any accepted-contract test or campaign-profile checkpoint changes:

STOP.

Do not rewrite expected earlier behavior.

---

# Preserve corrected Spiker fundamentals

Do not change:

- active speed `1.5f`;
- projectile speed `3.0f`;
- ordinary Blaster-shot destroyability;
- eligibility 1–2;
- starting Spike `$E0`;
- actor/Spike-tip state separation;
- identity/ledger behavior;
- completion accounting;
- Super Zapper behavior.

The recorded actor itself moves normally.

The correction belongs to lifecycle/lane state.

---

# Root-cause boundary

The investigation established this sequence.

At tick 355:

```
slot 1
lane 13
Height ≈ 399
Building
lane 13 Spike tip ≈ 395
```

At tick 356:

```
near-rim transition
lane 13 → lane 3
actor Height = ReturnHeight ≈ 396.190491
old lane persistent Spike tip = 396
Growth reset
```

Then approximately every three ticks the actor repeats a near-rim cycle and visits:

```
13 → 3 → 5 → 6 → 11 → 2 → 8 → 9 → 10
```

while visited persistent Spike tips reach approximately 396.

The visible defect is the cumulative state effect of repeated near-rim lane transitions.

Do not treat the sequence itself as automatically wrong unless the correction evidence establishes the proper transition.

The proven defect is the resulting rapid persistent near-rim lane fill.

---

# Correction objective

Correct the Level 20 near-rim transition so that:

- actor hop/return state;
- destination-lane selection;
- persistent Spike-tip state;
- Spike growth;
- repeated lifecycle cadence;

remain semantically distinct.

A near-rim actor return must not cause successive destination lanes to become near-rim-filled through an incorrect position/state transfer.

Do not simply lower the near-rim boundary.

Do not reduce Spiker speed.

Do not add an arbitrary delay.

Do not cap Spike height visually.

Do not clear all Spike state after every hop unless ROM semantics establish that behavior.

---

# Reconcile with ROM semantics

Before editing the transition, re-check only the bounded ROM semantics necessary for this exact correction:

- what happens to the Spike on the **source lane** when the Spiker reaches the boundary;
- what happens to the persistent Spike on the **destination lane**;
- what `$F0` represents after lane change;
- what `$F1` represents for a zero/empty lane;
- whether destination Spike tip is seeded, preserved, grown, or otherwise changed;
- when subsequent Spike growth resumes;
- whether an actor can immediately qualify for another near-rim transition after `$F0` return.

Do not reopen the whole Level 20 envelope design.

Do not copy Atari storage structure into C#.

Translate the semantics cleanly.

If the exact required transition remains ambiguous after this bounded trace:

STOP.

Do not implement a guessed fix.

---

# Actor return versus persistent lane tip

Maintain separate concepts:

```
Spiker actor return position
```

and:

```
persistent Spike lane-tip height
```

The actor may return near the rim without automatically assigning that same region to the destination lane's persistent Spike state.

Add explicit semantic code/configuration if needed to keep those responsibilities separated.

Do not store an actor hop coordinate in persistent lane state unless ROM behavior explicitly requires it.

---

# Source-lane state

Determine and implement the correct source-lane behavior.

At near-rim transition:

- source lane may retain, clamp, finalize, or otherwise update its Spike state according to ROM semantics;
- this may legitimately leave one long Spike;
- do not globally erase valid growth;
- do not let source-lane behavior implicitly initialize the destination lane.

Keep the operation explicit.

---

# Destination-lane state

Determine and implement correct destination-lane semantics.

For an already nonzero destination lane:

- preserve/use its persistent state according to ROM behavior.

For an empty/zero destination lane:

- apply `$F1` semantics only where appropriate.

Do not initialize a destination lane to the actor's `$F0` return position unless ROM behavior explicitly says so.

Do not use the near-rim `$F2` value as destination Spike height.

---

# Immediate re-hop prevention through semantics

Do not add an arbitrary timer merely to suppress repeated hops.

Instead ensure the corrected state transition naturally places:

- actor state;
- actor position;
- lane Spike state;

such that the next lifecycle decision follows ROM semantics.

If ROM behavior legitimately allows another rapid hop, tests should protect the correct non-defective lane-state result rather than assuming a minimum time interval.

---

# Level 20-only strategy

Keep the correction inside:

`SpikerLifecyclePolicy.RomNearRim`

or semantic helpers used only by that opt-in policy.

Levels 4–16 remain on:

`ExistingAccepted`

Levels 17–19 remain Spiker-ineligible.

Do not globalize this fix.

---

# Permanent negative regression test

Use the named recording as an immutable input fixture:

`TEMP\GameplayRecordings\Tests\lvl-20-instantSpikers.json`

Create a permanent deterministic regression test reproducing the relevant window.

The test should inspect enough Level 20 simulation state to verify the bug is gone.

Prefer semantic assertions rather than exact equality with a newly generated full-state trace.

At minimum assert during the reproduced relevant window:

- actor normal climb increments remain bounded;
- named lifecycle return assignment remains allowed;
- persistent Spike-tip updates remain bounded by their semantic growth operation;
- destination lanes do not become near-rim-filled merely because the actor hops to them;
- zero-lane seed uses `$F1` semantics only where appropriate;
- the cumulative visited-lane set does not reproduce the old rapid near-rim-fill pattern.

Do not encode the old tick-356–384 state as expected-good data.

---

# Tick numbers after correction

Because this is a bug-reproduction input recording, correction may change later deterministic timing.

Therefore:

- the test may use tick 340 as a bounded starting/reference region if still valid;
- do not require slot 1 to disappear at exactly tick 378;
- do not require slot 10 to appear exactly at tick 384;
- do not require the old lane sequence;
- do not require old score/final telemetry.

If semantic correction changes those downstream events, that is expected.

Use tick/window assertions only where they remain meaningful for reproduction.

---

# Bug-fixture completion

The recording should still:

- load successfully;
- run deterministically;
- consume valid input;
- avoid crashes;
- avoid invalid representation;
- preserve deterministic replay under the corrected build.

Its final state may differ from the buggy candidate.

Do not fail merely because final telemetry changes.

---

# Level 20 selector correction freeze

Preserve the just-completed ordinary-Flipper correction.

Run:

- Level20ProductionTests;
- ordinary-Flipper selector tests;
- cargo tests.

Do not reintroduce direct ordinary Level 20 Flippers.

---

# Level 20 enemy composition freeze

Preserve verified parameters:

- original supply 23;
- physical envelope 7;
- Tanker 1–1;
- Spiker 1–2;
- Pulsar 2–2;
- Flipper min 0 / max 4 with no ordinary direct selection;
- Fuseball 0–0;
- Tanker cargo two Flippers.

Do not alter composition during this bug correction.

---

# Good campaign hard gate

After targeted Level 20 tests pass, run the accepted-good campaign regression:

`TEMP/GameplayRecordings/lvl1-16.json`

against:

`tests/Tempest.Game.Tests/TestData/lvl1-16-profile.json`

Require:

- all 32 checkpoints exact;
- 35,350 frames;
- RecordingCompleted;
- Level 17 Playing;
- score 134039;
- lives 9;
- profile unchanged;
- recording unchanged.

Any mismatch is a STOP condition.

Do not regenerate the profile.

---

# Level 17-origin recording

Run the accepted-good Level 17-origin recording under its current accepted semantics.

Require current accepted result.

Do not reinterpret it due to this Level 20-only correction.

---

# Focused validation

Run in this order:

## Gate 1

New instant-Spiker negative-regression test.

## Gate 2

Level 20 Spiker envelope tests.

## Gate 3

Level 20 composition/selector/cargo tests.

## Gate 4

Accepted-contract Spiker/shared tests.

## Gate 5

32-checkpoint accepted campaign profile.

## Gate 6

Level 17-origin recording.

Only if all pass:

## Gate 7

Broader Level 20/shared focused regressions.

## Gate 8

Full solution test suite with explicit hang timeout.

## Gate 9

Fresh non-incremental Release build.

Require zero errors; report warnings.

## Gate 10

`git diff --check`

Canceled, timed-out, stalled, hung, or blocked commands are not passes.

---

# Manual Level 20 handoff

Do not launch the game.

Provide:

```
dotnet run --project src\Tempest.Game -- --start-level 20 --lives 10
```

Also provide the corrected bug recording playback command if useful for Neal to watch:

```
dotnet run --project src\Tempest.Game -- --playback-file TEMP\GameplayRecordings\Tests\lvl-20-instantSpikers.json
```

Use actual current CLI syntax if different.

Neutral observation checklist:

- Observe that Spikers no longer rapidly leave many lanes filled to the rim.
- Observe normal persistent Spike growth before and after near-rim transitions.
- Observe near-rim Spiker behavior remaining natural.
- Observe Spikers remaining normally destroyable.
- Observe projectile lead remaining correct.
- Observe the earlier maximum-height correction remaining satisfactory.
- Observe Level 20 enemy composition remaining natural.
- Observe Tanker cargo Flippers still appearing normally.
- Observe wave completion remaining possible.
- Observe no obvious regression in unrelated Level 20 gameplay or Levels 1–19.

Do not ask questions during execution.

Stop after providing the commands/checklist.

Manual Level 20 acceptance remains pending.

---

# Documentation boundary

Do not claim Level 20 acceptance.

Code comments may document the corrected distinction between:

- actor hop-return position;
- source-lane persistent Spike state;
- destination-lane persistent Spike state.

Do not update durable acceptance documentation until Neal accepts Level 20.

---

# Required AI artifacts

Save this prompt as:

`AI-Logs/Prompts/2026-11-29-level20-instant-spiker-correction-prompt.md`

Create:

`AI-Logs/Reports/2026-11-29-level20-instant-spiker-correction-report.md`

Do not stage, commit, or push.

---

# Required report contents

1. Executive summary
2. Prompt preflight
3. Starting Git/worktree state
4. current checkpoint
5. bug recording classification
6. negative-fixture versus good-oracle distinction
7. investigation authority
8. ROM transition recheck
9. root cause
10. actor return semantics
11. source-lane state
12. destination-lane state
13. zero-lane seed semantics
14. lifecycle correction
15. Level 20 opt-in isolation
16. production files changed
17. tests added/changed
18. negative-regression fixture result
19. changed downstream timing/telemetry if any
20. Level 20 envelope regression
21. composition/selector freeze
22. cargo preservation
23. accepted-contract result
24. 32-checkpoint campaign result
25. Level 17-origin recording
26. broader focused result
27. full-suite result
28. Release-build result
29. `git diff --check`
30. bug recording unchanged
31. good recording/profile unchanged
32. evidence classifications
33. remaining uncertainties
34. manual launch command
35. bug-recording playback command
36. neutral observation checklist
37. manual acceptance status
38. final Git/worktree state
39. stage/commit/push: none
40. Level 21+ untouched
41. recommended next step

---

# Stop conditions

STOP rather than guess if:

- bounded ROM transition semantics remain ambiguous;
- correction requires speed change;
- correction requires visual tuning;
- correction requires changing Layers 1–19;
- destination/source Spike state cannot be separated;
- ordinary-Flipper correction regresses;
- composition changes;
- accepted campaign profile differs;
- Level 17-origin recording regresses;
- bug recording must be changed;
- a playback compatibility hack would be required;
- commands stall or Windows security blocks validation.

Do not preserve buggy state for playback compatibility.

---

# Completion criteria

Complete only when:

- the named immutable bug input no longer reproduces the instant lane-fill defect;
- actor speed remains `1.5f`;
- source/destination persistent Spike state follows bounded ROM semantics;
- repeated near-rim hops do not rapidly paint successive lanes near the rim;
- ordinary destroyability remains correct;
- Level 20 envelope behavior remains correct;
- ordinary-Flipper selector correction remains correct;
- enemy composition remains unchanged;
- Levels 1–19 remain frozen;
- all 32 accepted campaign checkpoints match;
- accepted-good recordings/profile remain unchanged;
- bug recording itself remains unchanged;
- changed result from the bug recording is correctly treated as expected;
- focused and full tests pass;
- Release build succeeds with zero errors;
- `git diff --check` passes;
- nothing is staged/committed/pushed;
- manual Level 20 acceptance remains pending;
- Level 21+ remains untouched.

Then STOP.

TEMPEST-END-LEVEL20-INSTANT-SPIKER-CORRECTION-COMPLETE
# Tempest Level 20 Instant-Spiker Persistent-State Correction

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

- this is a bounded Level 20 correction;
- Levels 1–19 are frozen;
- Level 21+ remains unsupported;
- the ROM byte trace is current implementation authority;
- the named Level 20 recording is a negative bug-reproduction fixture;
- the bug recording's input file is immutable;
- its old defective simulation result is expected to change;
- `lvl1-16.json` and its 32-checkpoint profile remain accepted-good immutable oracles;
- no commit or push is authorized;
- manual Level 20 acceptance remains pending;
- no interactive game launch is authorized;
- no screenshot or video analysis is authorized;
- personal scratchpads/incidental editor context are irrelevant.

If current durable instructions or checkpoint conflict with any item, STOP before editing.

---

# Task

Implement the bounded Level 20 instant-Spiker persistent-state correction established by the byte-level ROM trace.

The correction must resolve the deterministic bug reproduced by:

`TEMP\GameplayRecordings\Tests\lvl-20-instantSpikers.json`

Preserve that recording unchanged.

The old defective resulting state is not an accepted oracle and is expected to change.

The ROM trace proved:

1. `$F2` does not directly write a source-lane persistent Spike tip.
2. Source-lane Spike state is governed by normal actor-versus-tip comparison.
3. `spiker_hop` reads destination persistent tips but does not write them.
4. An existing nonzero destination tip is preserved by the hop itself.
5. A zero destination remains zero during the hop.
6. `$F1` is applied on the next normal update when the selected lane tip is zero.
7. In the concrete `$F0` actor-return state, `$F1` is transient because actor `$F0 < $F1`, so normal comparison replaces the seed with actor `$F0`.
8. `$F0` is actor-only state.
9. Near-immediate re-hop is ROM-valid.
10. No artificial cooldown should be added.

Implement those semantics cleanly in the Level 20 opt-in `RomNearRim` policy.

Do not redesign Spikers generally.

Do not change speed.

Do not change presentation.

Do not change Levels 1–19.

---

# Immediate authority

Read completely:

`AI-Logs/Reports/2026-11-29-level20-spiker-hop-byte-trace-report.md`

Also read:

`AI-Logs/Reports/2026-11-29-level20-instant-spiker-lane-fill-investigation-report.md`

`AI-Logs/Reports/2026-11-29-level20-instant-spiker-correction-report.md`

`AI-Logs/Reports/2026-11-29-level20-narrow-spiker-envelope-implementation-report.md`

`AI-Logs/Reports/2026-11-29-level20-ordinary-flipper-selection-correction-report.md`

Current durable authorities apply.

Classify the prior blocked correction report as:

`BLOCKED — NO IMPLEMENTATION`

Classify the byte-level trace as:

`CURRENT ROM-BACKED IMPLEMENTATION AUTHORITY`

Do not repeat the trace unless current source materially contradicts it.

---

# Supersedes metadata

The implementation report must include:

## Supersedes

- the Level 20 `RomNearRim` source-lane `Height - 4` write performed solely at `$F2`;
- immediate zero-destination `$F1` seeding during `spiker_hop`;
- tests treating those C# transition semantics as acceptable.

## Does not supersede

- rapid re-hop as ROM-valid;
- `$F0` actor return;
- `$F1` zero-lane seed;
- `$F2` near-rim trigger;
- Level 20 speed `$D0` / `1.5f`;
- projectile `3.0f`;
- Level 20 Spiker eligibility 1–2;
- starting Spike `$E0`;
- ordinary destroyability;
- Level 20 envelope policy isolation;
- ordinary-Flipper selection correction;
- Level 20 composition;
- Shape 4 presentation;
- Levels 1–19 accepted behavior;
- good campaign recording/profile.

---

# Frozen compatibility firewall

```
Levels 1–19 = frozen
Level 20 = bounded correction
Level 21+ = unsupported
```

Keep:

```
ExistingAccepted
```

unchanged for earlier levels.

Change only:

```
RomNearRim
```

or helpers exclusively selected by that Level 20 policy.

If any accepted earlier behavior changes:

STOP.

Do not update earlier accepted tests.

---

# Preserve established Level 20 behavior

Do not change:

- Spiker speed `1.5f`;
- projectile speed `3.0f`;
- eligibility 1–2;
- starting Spikes `$E0`;
- near-rim `$F2` trigger;
- actor `$F0` return;
- `$F1` seed value;
- deterministic lane selection;
- rapid re-hop availability;
- firing;
- ordinary player-shot destroyability;
- identity/ledger;
- reconstruction;
- pending-supply continuation;
- terminal conversion;
- completion;
- Super Zapper.

Only persistent source/destination Spike-tip transition timing/ownership is in scope.

---

# Correct source-lane semantics

Remove the special Level 20 transition behavior equivalent to:

```
sourceSpike.Height = actor.Height - 4
```

performed solely because the actor reached `$F2`.

Do not replace it with another special `$F2` clamp.

Before the near-rim test, apply the normal ROM-backed persistent-tip rule:

```
if source tip is zero:
    seed source tip with mapped $F1

if actor coordinate is below the persistent tip
in the ROM coordinate domain:
    persistent tip becomes actor coordinate
else:
    persistent tip is preserved
```

Translate coordinate orientation carefully into host semantics.

Do not blindly apply numeric `<`/`>=` in host coordinates if host orientation differs from ROM byte orientation.

Use a named semantic helper if needed.

The source-lane update should occur through the normal update path, not as a special hop-side effect.

---

# Correct nonzero-destination semantics

During `spiker_hop`/Level 20 lane transition:

- select the destination using existing persistent tip values;
- assign the actor's lane;
- update actor-associated phase/lane state as required;
- do not change a nonzero destination persistent Spike tip during the hop;
- set actor height to mapped `$F0`;
- resume normal update semantics on later ticks.

The hop itself must be read-only with respect to the destination tip.

---

# Correct zero-destination semantics

During the hop:

```
destination tip == 0
```

must remain zero.

Do not seed `$F1` during the hop.

On the first subsequent normal update in that lane:

1. detect zero destination tip;
2. seed it using mapped `$F1`;
3. load actor position;
4. run the same normal actor-versus-tip comparison;
5. in the concrete `$F0 < $F1` ROM-domain case, replace the transient seed with actor `$F0`;
6. preserve `$F1` only in states where ROM comparison establishes actor `>= $F1`.

Do not special-case the bug recording's lane numbers.

---

# Actor `$F0` semantics

Preserve mapped `$F0` as actor-only return position.

Do not copy `$F0` directly into persistent Spike state during the hop.

It may influence the selected lane's persistent tip only through the next normal comparison.

---

# Rapid re-hop

Do not add:

- cooldown;
- timer;
- artificial delay;
- forced retreat;
- lower return point;
- speed reduction;
- random suppression.

The ROM permits another hop after ordinary movement from `$F0` reaches `$F2`.

The correction concerns persistent lane state, not hop frequency.

Tests should allow rapid re-hop while proving it no longer produces the erroneous persistent lane-fill result.

---

# Semantic helper design

Prefer small named operations such as:

```
UpdatePersistentSpikeTipFromActor(...)
SelectHopLane(...)
ApplyZeroLaneSeedOnNormalUpdate(...)
```

or project-consistent equivalents.

Keep:

- actor position;
- actor lane;
- actor phase;
- source lane tip;
- destination lane tip;

explicitly separate.

Do not copy 6502 memory layout.

Do not over-generalize outside the Level 20 policy.

---

# Bug-reproduction fixture

Input fixture:

`TEMP\GameplayRecordings\Tests\lvl-20-instantSpikers.json`

The file must remain byte-identical.

Its current buggy state must not be preserved.

Create a permanent deterministic negative-regression test using the same recording.

Test the semantic correction, not old final telemetry.

At minimum prove:

- source tip does not receive a special actor-minus-4 `$F2` write;
- hop preserves an existing nonzero destination tip;
- zero destination remains zero during hop;
- `$F1` seed occurs on next normal update;
- normal comparison follows seeding;
- `$F0` remains actor-only during hop;
- rapid re-hop remains possible;
- successive visited lanes do not reproduce the prior erroneous persistent near-rim fill through the removed state transfers;
- playback remains deterministic and valid.

Do not require the old slot disappearance/re-entry ticks.

Do not require old score or final state.

---

# Recording-based test scope

Use the smallest stable bounded window that still reproduces and verifies the corrected semantics.

The old visible defect began at tick 356, but corrected downstream timing may shift.

The test may:

- reach a bounded boundary before the old defect;
- observe the first near-rim transition;
- follow enough updates to validate source/destination state;
- confirm no invalid sequential near-rim tip accumulation.

Do not hard-code obsolete downstream timing merely because it was in the bug report.

---

# Direct semantic unit tests

In addition to the recording regression, add direct focused tests where maintainable.

Cover:

## Source tip

- actor below tip updates tip;
- actor at/above tip preserves tip;
- zero source receives `$F1` and then normal comparison.

## Destination tip

- nonzero destination unchanged during hop;
- zero destination unchanged during hop;
- zero destination seeded on next update.

## `$F0`

- actor receives return position;
- destination tip does not receive `$F0` during hop.

## Re-hop

- actor can reach `$F2` again without artificial cooldown;
- persistent tip behavior remains bounded/correct.

Use semantic helpers/current public test seams where possible.

Do not expose unstable internals solely for tests unless a narrow internal seam is warranted.

---

# Negative fixture versus good oracles

Keep the distinction explicit.

## Negative fixture

`lvl-20-instantSpikers.json`

- input immutable;
- result expected to change;
- test absence of bug invariant.

## Accepted-good campaign

`lvl1-16.json` plus profile:

- input immutable;
- all 32 checkpoints immutable;
- final telemetry immutable.

Any accepted-good mismatch is a STOP condition.

---

# Level 20 ordinary-Flipper correction freeze

Preserve:

- no direct ordinary original Flipper selection;
- Tanker cargo Flippers;
- cargo re-entry;
- composition semantics;
- supply 23;
- physical envelope 7;
- Tanker 1–1;
- Spiker 1–2;
- Pulsar 2–2;
- Fuseball absent.

Run selector/cargo tests.

---

# Level 20 presentation freeze

Do not modify:

- Shape 4;
- projection;
- calibration;
- palette;
- HUD;
- rendering.

This is a simulation-state correction.

---

# FAIL-FAST VALIDATION ORDER

Follow this order.

## Gate 1: direct semantic tests

Run new source/destination/zero-seed/`$F0` tests.

## Gate 2: negative recording regression

Run the named bug fixture.

Require absence of the proven state-transfer defect.

Do not compare old final telemetry.

## Gate 3: Level 20 Spiker envelope tests

Verify:

- near-rim reach;
- rapid re-hop allowed;
- ordinary destroyability;
- projectile lead;
- pending behavior;
- terminal conversion.

## Gate 4: Level 20 selector/composition/cargo tests

Verify ordinary-Flipper correction and cargo remain intact.

## Gate 5: accepted-contract tests

Run relevant Levels 1–19 Spiker/shared tests.

Any failure is a STOP condition.

## Gate 6: accepted-good campaign profile

Run:

`TEMP/GameplayRecordings/lvl1-16.json`

against:

`tests/Tempest.Game.Tests/TestData/lvl1-16-profile.json`

Require:

- 32/32 exact;
- 35,350 frames;
- RecordingCompleted;
- Level 17 Playing;
- score 134039;
- lives 9;
- profile unchanged;
- recording unchanged.

Any mismatch:

STOP.

Do not regenerate.

## Gate 7: Level 17-origin recording

Require accepted current outcome.

## Gate 8: broader focused regressions

## Gate 9: full suite with explicit hang timeout

## Gate 10: fresh non-incremental Release build

Require zero errors; report warnings exactly.

## Gate 11: `git diff --check`

Canceled, timed-out, stalled, hung, or blocked commands are not passes.

---

# Manual handoff

Do not launch the game.

Provide:

```
dotnet run --project src\Tempest.Game -- --start-level 20 --lives 10
```

And bug-fixture playback:

```
dotnet run --project src\Tempest.Game -- --playback-file TEMP\GameplayRecordings\Tests\lvl-20-instantSpikers.json
```

Use actual supported syntax if different.

Neutral observation checklist:

- Observe that repeated near-rim hops no longer leave many lanes filled near the rim.
- Observe persistent Spike growth remaining gradual/natural.
- Observe rapid Spiker hopping only when it does not corrupt lane state.
- Observe near-rim reach remaining correct.
- Observe Spikers remaining normally destroyable.
- Observe projectile lead remaining correct.
- Observe enemy composition and Tanker cargo remaining normal.
- Observe wave completion remaining normal.
- Observe no unrelated Level 20 or earlier-level regression.

Do not ask Neal questions during execution.

State:

> Automated Level 20 instant-Spiker persistent-state correction is complete. Manual Level 20 gameplay acceptance remains pending.

Then STOP.

---

# Documentation boundary

Do not claim Level 20 acceptance.

Code comments may document:

- normal actor-versus-tip update;
- hop read-only destination behavior;
- next-update `$F1` seed;
- `$F0` actor-only ownership.

Do not update durable acceptance documentation until manual acceptance.

---

# Required AI artifacts

Save this prompt as:

`AI-Logs/Prompts/2026-11-29-level20-instant-spiker-persistent-state-correction-prompt.md`

Create:

`AI-Logs/Reports/2026-11-29-level20-instant-spiker-persistent-state-correction-report.md`

Do not stage, commit, or push.

---

# Required report contents

1. Executive summary
2. Prompt preflight
3. Starting Git/worktree state
4. authority/freshness classification
5. supersedes/does-not-supersede
6. frozen compatibility zone
7. byte-trace authority
8. previous C# mismatches
9. corrected source-tip semantics
10. corrected nonzero-destination semantics
11. corrected zero-destination semantics
12. `$F1` timing
13. `$F0` ownership
14. rapid re-hop preservation
15. semantic helper design
16. production files changed
17. tests added/changed
18. direct semantic results
19. negative fixture result
20. changed downstream state/telemetry
21. Level 20 envelope freeze
22. selector/composition/cargo freeze
23. accepted-contract result
24. campaign-profile result
25. Level 17-origin recording
26. broader focused result
27. full-suite result
28. Release-build result
29. `git diff --check`
30. bug fixture unchanged
31. accepted-good recording/profile unchanged
32. evidence classifications
33. remaining uncertainties
34. manual commands
35. neutral observation checklist
36. manual acceptance status
37. final Git/worktree state
38. stage/commit/push: none
39. Level 21+ untouched
40. recommended next step

---

# Stop conditions

STOP rather than guess if:

- current source contradicts the byte trace;
- ROM-to-host comparison orientation remains ambiguous;
- correction requires changing speed;
- correction requires artificial cooldown;
- correction requires visual tuning;
- correction affects Levels 1–19;
- ordinary-Flipper/cargo correction regresses;
- accepted campaign profile changes;
- bug fixture must be modified;
- playback compatibility logic would be required;
- commands stall or Windows security blocks validation.

---

# Completion criteria

Complete only when:

- special source `Height - 4` hop write is removed;
- source tip follows proven normal comparison;
- nonzero destination is preserved during hop;
- zero destination remains zero during hop;
- `$F1` seed occurs on next normal update;
- actor-versus-tip comparison follows seeding;
- `$F0` remains actor-only;
- rapid re-hop remains ROM-valid;
- negative fixture no longer reproduces erroneous persistent lane fill;
- input fixture remains unchanged;
- Level 20 speed/envelope/destroyability remain correct;
- composition/cargo remain correct;
- Levels 1–19 remain unchanged;
- all 32 campaign checkpoints pass;
- accepted recordings/profile remain unchanged;
- focused/full tests pass;
- Release succeeds with zero errors;
- `git diff --check` passes;
- nothing is staged/committed/pushed;
- manual Level 20 acceptance remains pending;
- Level 21+ remains untouched.

Then STOP.

TEMPEST-END-LEVEL20-INSTANT-SPIKER-PERSISTENT-STATE-CORRECTION-COMPLETE
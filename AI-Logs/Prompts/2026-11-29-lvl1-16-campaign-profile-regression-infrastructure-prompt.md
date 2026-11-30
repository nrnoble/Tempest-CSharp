# Tempest Deterministic Levels 1–16 Campaign Profile Regression Infrastructure

## FAIL-CLOSED COMPLETION-TOKEN CHECK

Read the entire user-provided task before taking any action.

Before tools, files, commands, modifications, tests, builds, profile generation, or repository actions:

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

- canonical `TEMPEST-END-` token convention;
- this is testing infrastructure, not gameplay implementation;
- Levels 1–19 remain frozen;
- Level 20 candidate behavior must not change;
- Level 21+ remains unsupported;
- source recording must remain unchanged;
- generated profile must come from the accepted baseline only;
- profile regeneration must never happen automatically during normal tests;
- commit/push is not authorized;
- personal scratchpads/editor selections are irrelevant unless explicitly authorized.

If current durable instructions/checkpoint conflict with this task, STOP and report the conflict.

---

# Task

Implement a compact deterministic campaign-profile regression system based on the accepted:

`TEMP/GameplayRecordings/lvl1-16.json`

The objective is:

> Detect an accepted-campaign regression earlier than final playback telemetry and report the first meaningful checkpoint that differs.

Do not build an every-tick state-fingerprint system.

Do not capture every actor or every internal field.

Do not modify gameplay.

Do not modify the recording.

Do not alter deterministic playback behavior.

Do not regenerate expected profile values during normal tests.

The resulting infrastructure should provide a small accepted JSON profile containing meaningful checkpoints across the Levels 1–16 campaign.

Normal regression tests should replay the accepted recording and compare actual state against those checkpoints.

If a checkpoint differs, the test should report:

- first failing checkpoint;
- expected values;
- actual values;

and STOP/fail without rewriting the profile.

---

# Required current authorities

Read:

`.github/copilot-instructions.md`

`TEMPEST-DEVELOPMENT-NOTES.md`

`TEMPEST-BEHAVIOR-SPEC.md`

Read completely:

`AI-Logs/Reports/2026-11-29-authority-freshness-regression-hardening-report.md`

`AI-Logs/Reports/2026-11-29-level20-rejected-spiker-lifecycle-rollback-report.md`

Inspect current recording/playback infrastructure and relevant tests.

Use the current accepted rollback state as baseline authority.

Do not use rejected Level 20 lifecycle output to generate the profile.

---

# Accepted source recording

Source:

`TEMP/GameplayRecordings/lvl1-16.json`

This is a protected local regression asset.

Do not modify it.

The accepted full-playback result is:

- all 35,350 frames/ticks consumed;
- `RecordingCompleted`;
- displayed Level 17 Playing;
- score 134039;
- lives 9.

The generated accepted profile must be consistent with this exact result.

If the current candidate does not reproduce this exact result before profile generation:

STOP.

Do not generate a new profile from a divergent candidate.

---

# Profile purpose

The profile answers:

```
At meaningful campaign checkpoints,
is the candidate still producing the same accepted integrated simulation state?
```

It is not intended to answer:

```
Is every object at the exact same internal state every tick?
```

Prefer a stable, high-signal profile over exhaustive snapshots.

---

# Profile location

Create a durable test-data JSON profile in an appropriate tracked testing location.

Choose a clear path consistent with repository conventions, for example:

`tests/Tempest.Game.Tests/TestData/lvl1-16-profile.json`

or a better existing test-data location if one exists.

Do not place the durable expected profile under `TEMP/`.

The source gameplay recording remains under `TEMP/` and remains untracked/protected.

Document the source recording identity/path in profile metadata.

---

# Profile schema

Design a small versioned schema.

Suggested semantic content:

```
profileVersion
recordingIdentity
recordingExpectedFrameCount
baselineFinalState
checkpoints[]
```

Each checkpoint should include a stable identifier such as:

```
level
phase
recordingFrame/tick
```

plus selected expected state.

Do not include timestamps, machine-specific paths, randomized serialization order, or transient diagnostic data.

---

# Checkpoint selection

Prefer approximately two meaningful checkpoints per played level where technically practical:

## Entry checkpoint

A stable point after transition/Approach when the level has entered normal Playing state.

## Exit checkpoint

A stable point when ordinary level obligations resolve and ExitZoom/transition begins.

Exact phases may differ if current simulation state naming requires another stable boundary.

Do not choose arbitrary wall-clock intervals if semantic phase boundaries are available.

At minimum produce enough checkpoints to identify:

```
last accepted level/phase
first failing level/phase
```

without a deeper investigation.

---

# Candidate checkpoint fields

Use a compact, stable subset.

At minimum evaluate including:

- displayed level;
- game state/phase;
- recording frame/tick;
- score;
- lives;
- remaining ordinary/original identities;
- reserve original count where stable;
- active Egg count;
- active Flipper count;
- active Tanker count;
- active Spiker count;
- active Pulsar count;
- active Fuseball count;
- unresolved Tanker cargo count where stable;
- Super Zapper charge/state where useful.

Do not include a field merely because it is accessible.

Prefer fields that:

- are deterministic;
- reflect meaningful integrated behavior;
- localize regressions;
- are stable across harmless internal refactoring.

---

# Fields to avoid initially

Do not profile every:

- actor coordinate;
- bullet coordinate;
- random-generator internal state;
- drawing primitive;
- renderer output;
- timer;
- private implementation field;
- lane object;
- Spike height;
- frame buffer;
- visual asset.

Those can be added later only if experience proves they are needed.

The objective is coarse localization first.

---

# Final-state checkpoint

Always include/verify final accepted telemetry:

- 35,350 frames/ticks consumed;
- recording completed;
- displayed Level 17;
- Playing;
- score 134039;
- lives 9.

This remains the final campaign gate even after intermediate checkpoints pass.

---

# Baseline generation authority

Generate the initial profile only after proving:

1. current playback matches the exact accepted final result;
2. current worktree is the post-rollback Level 20 candidate state;
3. Levels 1–19 remain frozen;
4. the profile does not depend on rejected lifecycle behavior.

Record that provenance in the profile or adjacent test documentation.

Do not silently regenerate a profile because a test fails.

---

# Profile regeneration protection

Normal tests must be read-only with respect to the expected profile.

There must be no behavior equivalent to:

```
if mismatch:
    update expected JSON
```

Do not add any automatic snapshot-update mode to ordinary test execution.

If an explicit regeneration mechanism is useful for future maintenance, it must be:

- development-only;
- deliberately invoked;
- clearly named;
- not called by normal tests;
- documented as requiring explicit user authorization after accepted behavior legitimately changes.

Prefer no public CLI regeneration feature unless needed.

A small test/helper or bounded developer command is sufficient.

---

# Comparison behavior

During playback:

1. load expected profile;
2. run unmodified source recording;
3. observe semantic checkpoint boundaries;
4. compare fields at each checkpoint;
5. fail at the first mismatch;
6. report checkpoint identifier;
7. report expected versus actual differences;
8. do not continue merely to collect more failures unless doing so is trivial and bounded.

The first failure is the primary diagnostic.

---

# Diagnostic quality

A failure message should resemble conceptually:

```
Campaign profile mismatch

First failing checkpoint:
Level 4 / ExitZoom

Expected:
score = ...
lives = ...
remainingOriginals = 0
activeSpikers = ...

Actual:
score = ...
lives = ...
remainingOriginals = ...
activeSpikers = ...

Last passing checkpoint:
Level 4 / Playing
```

Use actual schema/field names.

Do not emit an unreadable full-object dump when only two fields differ.

---

# Phase-boundary robustness

Ensure the same semantic checkpoint is not recorded repeatedly over multiple ticks.

Each expected checkpoint should be matched exactly once.

Prefer explicit transition detection:

```
previous state != current state
```

or another stable semantic boundary.

Do not rely on approximate wall-clock timing.

---

# Level progression changes

The source recording was created before all current later-level campaign support existed.

The profile should describe only the actual accepted behavior currently exercised by the recording.

Do not invent checkpoints for Level 18–20.

The accepted recording ends after naturally entering Level 17 Playing.

---

# Existing recording tests

Preserve existing recording regression tests.

The new profile test supplements them.

Do not replace:

- file-format validation;
- frame consumption checks;
- existing final telemetry assertions;
- other accepted playback coverage.

Avoid duplicate expensive playback runs if existing test infrastructure can cleanly expose checkpoints during one bounded playback.

Prefer reuse over multiple full campaign passes where maintainable.

---

# Performance

Keep this efficient enough for regular regression use.

Do not serialize snapshots every tick.

Do not write temporary JSON for every normal test.

Expected profile is loaded once.

Actual checkpoint comparisons may happen in memory.

Use explicit playback/test timeout bounds.

---

# Independence from Level 20 candidate

This infrastructure must not alter:

- Level 20 production;
- Spiker code;
- level configuration;
- presentation;
- gameplay;
- recording semantics.

Only testing/profile support may change.

The current unresolved Level 20 maximum-height defect remains unresolved.

---

# Tests for the profile system

Add permanent coverage proving:

## Loading

- expected profile loads;
- profile version recognized;
- malformed/unsupported profile rejected clearly.

## Checkpoint matching

- exact checkpoint passes;
- one differing field fails;
- failure identifies first mismatching checkpoint;
- last passing checkpoint is reported where available.

## No automatic rewrite

- normal comparison never modifies expected profile.

## Full accepted playback

- `lvl1-16.json` matches every generated checkpoint;
- final telemetry matches accepted result.

Use bounded execution.

---

# Profile readability

Keep JSON human-readable:

- stable field names;
- indentation;
- deterministic ordering where practical;
- no binary/base64 payloads;
- no giant nested actor collections.

The file should be understandable when opened manually.

---

# Durable process documentation

Update the minimal appropriate durable guidance to state:

> Accepted deterministic gameplay recordings may have versioned checkpoint profiles containing compact semantic state summaries. These profiles are regression oracles and must not be regenerated automatically when candidate behavior diverges. Regeneration requires explicit authorization after a legitimate accepted behavior change.

Do not expand this into a large subsystem document unless necessary.

Update the current checkpoint only if needed to mention the new infrastructure, not to alter Level 20 acceptance status.

---

# Early-gate workflow

Document future usage:

For risky shared behavior changes affecting Levels 1–16:

```
focused tests
    ↓
campaign checkpoint profile
    ↓
if mismatch:
    STOP at first failed checkpoint
    ↓
only if pass:
    broader focused/full validation
```

The profile does not replace the final full-recording result.

---

# Validation

Run:

1. accepted source recording prerequisite gate;
2. profile generation;
3. profile schema/loading tests;
4. profile comparison test against `lvl1-16.json`;
5. relevant existing recording tests;
6. focused test suite for recording/headless playback;
7. `git diff --check`.

Run a build only if required by source changes in test infrastructure.

Do not run unrelated full gameplay suite merely for ceremony unless needed by existing project policy.

Explicitly verify:

- production source unchanged;
- Level 20 candidate behavior unchanged;
- source recording unchanged.

---

# Manual validation

No gameplay launch is required.

Neal does not need to manually play anything for this infrastructure milestone.

The accepted recording itself is the authority used to create the baseline profile.

---

# No stage/commit/push

Do not stage.

Do not commit.

Do not push.

This infrastructure remains candidate work for Neal's review.

---

# Required AI artifacts

Save this prompt as:

`AI-Logs/Prompts/2026-11-29-lvl1-16-campaign-profile-regression-infrastructure-prompt.md`

Create:

`AI-Logs/Reports/2026-11-29-lvl1-16-campaign-profile-regression-infrastructure-report.md`

Do not stage, commit, or push.

---

# Required report contents

1. Executive summary
2. Prompt preflight
3. Starting Git/worktree state
4. authority/current checkpoint
5. source recording identity
6. prerequisite accepted playback result
7. profile purpose
8. profile schema
9. profile path
10. checkpoint selection method
11. entry checkpoint semantics
12. exit checkpoint semantics
13. checkpoint fields
14. intentionally omitted fields
15. generated checkpoint count
16. generated level/phase list
17. final telemetry
18. generation provenance
19. regeneration safeguards
20. comparison algorithm
21. first-mismatch behavior
22. diagnostic message format
23. phase-boundary deduplication
24. performance
25. existing recording-test integration
26. tests added/changed
27. accepted full profile comparison result
28. existing recording regressions
29. profile file changed automatically during tests: no
30. source recording changed: no
31. production source changed: no
32. Level 20 behavior changed: no
33. durable guidance update
34. `git diff --check`
35. final Git/worktree state
36. stage/commit/push: none
37. Level 20 acceptance status unchanged
38. Level 21+ untouched
39. recommended next step

---

# Stop conditions

STOP rather than guess if:

- source recording no longer reaches exact accepted final result;
- semantic entry/exit boundaries cannot be identified reliably;
- profile requires internal every-tick actor snapshots to be useful;
- candidate profile generation changes gameplay;
- normal tests would need to regenerate expected JSON;
- profile values are nondeterministic across repeated accepted runs;
- production source would need modification solely to expose unstable/private state;
- Level 20 candidate behavior changes;
- commands stall or Windows security blocks validation.

Do not create a brittle profile merely to complete the task.

---

# Completion criteria

Complete only when:

- accepted recording exact prerequisite passes;
- a compact versioned JSON profile exists;
- checkpoints cover meaningful campaign boundaries;
- fields are stable and diagnostic;
- normal tests compare rather than regenerate;
- first mismatch reports useful localization;
- complete accepted playback matches every checkpoint;
- final accepted telemetry remains authoritative;
- profile/test infrastructure does not change production behavior;
- recording remains unchanged;
- durable regeneration policy is documented;
- `git diff --check` passes;
- nothing is staged/committed/pushed;
- Level 20 status remains unchanged;
- Level 21+ remains untouched.

Then STOP.

TEMPEST-END-LVL1-16-CAMPAIGN-PROFILE-REGRESSION-INFRASTRUCTURE-COMPLETE
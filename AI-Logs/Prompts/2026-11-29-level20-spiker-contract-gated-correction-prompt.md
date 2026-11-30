# Tempest Level 20 Spiker Instant-Fill Correction Under Fundamental Behavioral Contracts

## FAIL-CLOSED COMPLETION-TOKEN CHECK

Read the entire user-provided task before taking any action.

Before tools, files, commands, modifications, tests, builds, temporary experiments, or repository actions:

1. Locate the completion token near the end of this user-provided task.
2. Verify that exactly one complete token beginning with `TEMPEST-END-` appears on a line by itself in the user-provided task.
3. The token may contain only uppercase ASCII letters, digits, and hyphens after the `TEMPEST-END-` prefix.
4. VS Code/agent-generated reminders, tagged-file information, attachment metadata, and other system-generated context after the user's completion token do not invalidate it.
5. This check exists only to detect an incomplete or truncated user task.
6. If exactly one complete standalone `TEMPEST-END-` token cannot be found, STOP before any project or repository action and explain why.

The unique completion token is the final standalone line below.

---

# SUBSTANTIAL-PROMPT PREFLIGHT

Apply all current durable authority, freshness, frozen-level, recording, testing, and repository-safety instructions.

Before project action, verify and record:

- this is a bounded Level 20 Spiker correction;
- Levels 1–19 remain frozen;
- Level 21+ remains unsupported;
- no new Spiker behavior has been requested;
- “near the rim” is a descriptive spatial observation, not a new behavior class;
- the current Level 20 policy seam is not by itself evidence of a distinct arcade behavior;
- the existing fundamental Spiker contracts are the primary implementation gate;
- the current baseline has exactly one expected failing fundamental contract: Contract 8;
- both Level 20 recordings are immutable negative fixtures;
- the accepted Levels 1–16 recording/profile remain immutable good oracles;
- accepted-contract tests may not be rewritten;
- no commit or push is authorized;
- manual Level 20 acceptance remains pending;
- no interactive game launch is authorized;
- no screenshot or video analysis is authorized;
- private scratchpads and incidental editor context are irrelevant.

If current durable instructions, project checkpoint, source, or test state materially contradict these assumptions, STOP before editing.

---

# Task

Correct the remaining Level 20 Spiker instant sequential lane-fill defect.

Do not introduce a new Spiker behavior, lifecycle mode, or behavioral class.

Neal has clarified:

> Any genuinely new behavior will be explicitly identified as new behavior. Descriptive observations must not be interpreted as introducing new behavior unless Neal specifically states that they do.

For this task, Level 20 Spikers must exhibit the same fundamental Spiker behavior established for the game:

- Spikers move along tube lanes;
- Spikers create and progressively grow functional Spikes;
- Spikes participate in gameplay collision;
- Spikers and Spikes may approach the rim;
- Spiker heads do not contact, enter, or remain on the rim during normal below-rim behavior;
- Spikes never connect to the rim;
- Spikers remain normally destroyable;
- Spiker projectiles retain the accepted lead relationship;
- unresolved Spiker obligations remain normally completable.

Level-specific parameters may differ, including:

- eligibility;
- number;
- speed;
- starting Spike state;
- timing;
- movement envelope;
- firing;
- selection;
- other ROM-controlled values.

Implement the smallest correction that eliminates the Level 20 instant-fill defect while satisfying every fundamental contract.

Do not repeat the rejected no-Spike integration.

Do not change Levels 1–19.

Do not implement Level 21+.

Stop after automated validation and provide a neutral manual handoff.

Do not stage, commit, or push.

---

# Immediate authorities

Read completely:

`AI-Logs/Reports/2026-11-29-level20-spiker-fundamental-contract-tests-report.md`

`AI-Logs/Reports/2026-11-29-level20-spiker-hop-byte-trace-report.md`

`AI-Logs/Reports/2026-11-29-level20-invisible-spike-candidate-rollback-report.md`

`AI-Logs/Reports/2026-11-29-level20-instant-spiker-lane-fill-investigation-report.md`

`AI-Logs/Reports/2026-11-29-level20-instant-spiker-persistent-state-correction-report.md`

Also read current durable authorities:

`.github/copilot-instructions.md`

`TEMPEST-DEVELOPMENT-NOTES.md`

`TEMPEST-BEHAVIOR-SPEC.md`

Inspect current source and tests as implementation reality.

Use these classifications:

## CURRENT AUTHORITY

- fundamental contract suite and its current baseline results;
- byte-level ROM instruction trace;
- invisible-Spike rollback report;
- current rolled-back production source;
- manual clarification that no new behavior was introduced.

## REJECTED

- no-Spike/rim-stranded persistent-state integration;
- its automated PASS as evidence of acceptable gameplay.

## CURRENT OPEN DEFECT

- instant sequential near-rim lane fill detected by Contract 8.

Do not repeat broad Spiker investigations unless current source contradicts these authorities.

---

# Current baseline

Expected current contract state:

```
Contract 1  PASS   functional persistent Spike creation
Contract 2  PASS   progressive Spike growth
Contract 3  PASS   functional Spike collision
Contract 4  PASS   Spike remains strictly below rim
Contract 5  PASS   actor remains strictly below rim
Contract 6  PASS   ordinary destroyability
Contract 7  PASS   projectile lead
Contract 8  FAIL   known instant multi-lane-fill defect
Contract 9  PASS   identity/completion resolvable
Contract 10 PASS   dynamic growth distinguished from starting Spikes
```

The implementation task must make Contract 8 pass without causing any other contract to fail.

If the actual starting contract state differs, STOP and report it.

---

# Manual behavior clarification

Record:

## EXISTING FUNDAMENTAL SPIKER BEHAVIOR, NOT NEW BEHAVIOR

- “Spikers reach near the rim” means they travel far up the tube while remaining below the rim.
- It does not mean they touch or land on the rim.
- It does not define a new lifecycle mode.
- It does not authorize creation of a new behavior class.
- Spikes can extend far up a lane but never connect to the rim.
- Level 15 was cited only as evidence that Spikers can visibly travel far up the tube.
- Level 15 is not a numeric or architectural template for Level 20.
- Level-specific quantities and parameters remain independently ROM-derived.

Do not use Neal's descriptive wording as architectural evidence.

---

# Architecture boundary

The current Level 20 opt-in policy may be retained temporarily as a safe isolation seam because Levels 1–19 are frozen.

However:

- do not claim the policy represents a uniquely new Level 20 behavior;
- do not expand it into another behavioral class;
- do not rename or redesign broad architecture unless required for the narrow correction;
- do not generalize Level 20 mechanics across Levels 4–16;
- do not infer that existing Levels 4–16 are wrong.

The implementation should reuse fundamental behavior and translate only proven Level 20 parameters/state semantics.

If the current policy abstraction prevents implementing the ordinary Spiker contract without inventing behavior, STOP and report an architectural conflict rather than broadening scope.

---

# Proven ROM transition facts

The byte-level trace established:

1. `$F2` is the high-tube hop threshold in the traced ROM routine.
2. `$F2` itself does not directly write the source-lane persistent Spike tip.
3. Source-lane state is governed by the normal actor-versus-tip comparison.
4. `spiker_hop` reads candidate lane tips but does not write destination tips.
5. An existing nonzero destination tip is unchanged by the hop itself.
6. A zero destination remains zero during the hop.
7. `$F1` is applied on the first subsequent ordinary update when the selected lane tip is zero.
8. `$F0` is assigned to actor position only.
9. In the traced `$F0/$F1` case, the transient `$F1` seed may be replaced by actor `$F0` through the same ordinary comparison.
10. Rapid successive hops are permitted by the ROM routine.
11. No artificial cooldown is proven or authorized.

Use these as implementation evidence.

Do not copy 6502 storage structure unnecessarily.

---

# Proven failed integration lesson

The rejected integration attempted to apply the byte-trace semantics but produced:

- no functional dynamically created Spike state;
- no Spike collision obstacle;
- Spiker head reaching and remaining on the rim.

Therefore:

> Locally correct helper semantics are insufficient unless integrated into the production lifecycle phase that preserves the fundamental Spiker contract.

Do not reintroduce the rejected integration unchanged.

Do not treat passing helper tests as sufficient.

Every production edit must be validated first against the end-to-end fundamental contracts.

---

# Correction objective

The corrected Level 20 production lifecycle must occupy the valid corridor:

```
Rejected extreme A:
instant sequential multi-lane near-rim fill

Valid:
functional progressive Spike growth
Spike collision
Spike below rim
actor below rim
normal destroyability and completion

Rejected extreme B:
no functional Spike state
actor rim-stranded
```

Contract 8 must change from FAIL to PASS.

Contracts 1–7 and 9–10 must remain PASS.

Do not choose a point in this corridor through visual tuning.

Use ROM-backed transition semantics and existing project coordinate translations.

---

# Required implementation approach

Before editing, trace the current production update order for:

- Spiker ordinary climb;
- dynamic Spike growth;
- high-tube threshold transition;
- source-lane state;
- lane selection;
- destination-lane state;
- actor return;
- subsequent ordinary update.

Then identify the exact integration point where ROM-backed state semantics can be applied without bypassing dynamic Spike creation.

Implement the smallest change.

Do not add:

- artificial hop cooldown;
- arbitrary timer;
- arbitrary growth limit;
- visual-only clamp;
- speed reduction;
- forced retreat;
- playback-specific behavior;
- recording-specific lane checks;
- hard-coded tick checks.

---

# Functional Spike creation must remain continuous

Any implementation must preserve Contract 1.

A production Level 20 Spiker must:

- change functional persistent lane state through real `Spiker.Update`;
- associate the state with the correct lane;
- leave state that participates in `Spike.IsHitBy`;
- not rely merely on the pre-existing `$E0` starting Spike state.

If dynamic functional Spike creation disappears at any stage:

STOP.

Do not continue to broad validation.

---

# Progressive growth must remain continuous

Any implementation must preserve Contract 2.

Before and after relevant transitions:

- a Spiker must produce ordinary progressive state changes;
- growth must occur through multiple valid updates;
- a destination lane must not jump immediately from its prior state to erroneous near-rim state;
- the correction must not suppress all dynamic growth.

Do not enforce a guessed visual curve.

Use existing contract semantics and proven production operations.

---

# Collision must remain functional

Any implementation must preserve Contract 3.

The production player-shot path must still:

- encounter a functional Spike;
- shorten it according to current production behavior;
- remove the player shot through the existing collision path.

Do not satisfy the contract with synthetic direct state mutation.

---

# Rim invariants

Preserve Contracts 4 and 5.

## Spike

- persistent Spike tip remains strictly below the gameplay rim boundary;
- no Spike connects to the rim;
- no ordinary update exceeds or equals the actual rim-contact boundary.

## Actor

- Spiker actor remains strictly below the actual rim-contact boundary;
- ordinary behavior does not leave the actor parked on the rim;
- Blaster passage underneath a rim-stranded actor must not become normal behavior.

Do not treat the descriptive term “near-rim” as rim contact authorization.

---

# No instant multi-lane fill

Correct Contract 8.

A single Spiker may move between lanes according to proven ROM behavior, including rapid hopping where valid.

But a transition must not transfer or initialize persistent Spike state in a way that causes successive lanes to become near-rim-filled without progressive lane growth.

The contract currently detects:

- 16 lanes reaching at or above `rim - 4` in the bounded scenario.

The corrected result must satisfy the semantic contract without weakening its assertion merely to pass.

Do not prohibit rapid hopping if persistent state remains correct.

---

# Starting-Spike distinction

Level 20 begins with `$E0` starting Spike state on all lanes.

Do not mistake starting state for dynamic Spiker growth.

Contract 10 must continue to:

- snapshot lane state before Spiker interaction;
- prove later production updates change the appropriate persistent state;
- distinguish starting lane geometry from Spiker-created growth.

Do not weaken this contract.

---

# Two negative fixtures

Preserve unchanged:

`TEMP\GameplayRecordings\Tests\lvl-20-instantSpikers.json`

`TEMP\GameplayRecordings\Tests\lvl-20-InvisibleSpikes.json`

Both are immutable negative input fixtures.

## Instant-fill fixture

The corrected result must not reproduce instant sequential lane fill.

## No-Spike fixture

The corrected result must retain:

- functional Spike state;
- actor below rim;
- valid Spike collision behavior where exercised.

Neither fixture's old buggy final telemetry is authoritative.

Do not modify or regenerate either recording.

---

# Preserve Level 20 parameters

Do not change:

- Spiker eligibility 1–2;
- raw speed `$D0`;
- host speed `1.5f`;
- projectile `3.0f`;
- starting Spike `$E0`;
- ordinary destroyability;
- original supply 23;
- physical envelope 7;
- Tanker 1–1;
- Pulsar 2–2;
- no direct ordinary Flipper selection;
- Fuseball absence;
- Tanker cargo;
- Level 20 presentation.

The defect is not an invitation to retune Level 20.

---

# Preserve earlier levels

Levels 1–19 are frozen.

Do not modify `ExistingAccepted` Spiker behavior.

Do not apply Level 20 contract-driven changes globally.

If the correction cannot be implemented without changing existing earlier behavior:

STOP with:

`FROZEN-LEVEL COMPATIBILITY CONFLICT`

Do not update accepted tests.

---

# Contract-first fail-fast validation

Run this sequence after every meaningful production candidate, not only at the end.

## Gate 1: Fundamental Level 20 Spiker contracts

Require:

```
Contracts 1–10: PASS
```

No expected failure remains after correction.

If Contract 1, 2, 3, 4, 5, or 10 fails:

STOP immediately.

Do not continue implementation in the same approach unless the exact integration mistake is clear and correction remains within scope.

If Contract 8 fails:

the instant-fill defect remains and the task is incomplete.

Do not weaken the contract.

## Gate 2: both negative fixtures

Require:

- deterministic valid playback;
- no instant-fill failure;
- no absent functional Spike state;
- no rim-stranded actor.

Do not compare old buggy final telemetry.

## Gate 3: Level 20 candidate tests

Run Level20ProductionTests and relevant candidate coverage.

## Gate 4: Level 20 selector/composition/cargo tests

Preserve ordinary-Flipper correction and composition.

## Gate 5: accepted-contract tests

Run relevant Levels 1–19 Spiker/shared coverage.

Any mismatch is a STOP condition.

## Gate 6: accepted-good campaign profile

Run:

`TEMP\GameplayRecordings\lvl1-16.json`

against:

`tests/Tempest.Game.Tests/TestData/lvl1-16-profile.json`

Require:

- all 32 checkpoints exact;
- accepted final telemetry exact;
- profile unchanged;
- recording unchanged.

Do not regenerate.

## Gate 7: Level 17-origin recording

Require the current accepted result.

## Gate 8: broader focused regressions

## Gate 9: full solution suite with bounded hang timeout

## Gate 10: fresh non-incremental Release build

Require zero errors and report warnings exactly.

## Gate 11: `git diff --check`

Canceled, timed-out, stalled, hung, or blocked commands are not passes.

---

# Test modification protection

The fundamental contract tests were created specifically to prevent opposite broken implementations from passing.

Do not:

- delete them;
- weaken them;
- change their behavioral meaning;
- replace end-to-end assertions with helper-only assertions;
- classify a new failure as expected merely because implementation changed.

Test modifications are allowed only to correct a proven test bug without reducing the invariant.

Any such test modification must be explained separately in the report.

---

# Manual handoff

Do not launch the game.

After all automated gates pass, provide:

```
dotnet run --project src\Tempest.Game -- --start-level 20 --lives 10
```

Bug fixtures:

```
dotnet run --project src\Tempest.Game -- --playback-file TEMP\GameplayRecordings\Tests\lvl-20-instantSpikers.json
```

```
dotnet run --project src\Tempest.Game -- --playback-file TEMP\GameplayRecordings\Tests\lvl-20-InvisibleSpikes.json
```

Use actual supported syntax if different.

Neutral observation checklist:

- Observe Spikers creating visible and functional Spikes.
- Observe Spikes growing progressively rather than appearing instantly at long length.
- Observe no sequence of lanes becoming filled near the rim instantaneously.
- Observe Spikes remaining below and disconnected from the rim.
- Observe Spiker heads remaining below and not parking on the rim.
- Observe Blaster shots colliding with functional Spikes.
- Observe Spikers remaining normally destroyable.
- Observe projectile lead remaining correct.
- Observe Level 20 composition and Tanker cargo remaining normal.
- Observe wave completion remaining normal.
- Observe no unrelated Level 20 or earlier-level regression.

Do not ask Neal questions during execution.

State:

> Automated Level 20 Spiker correction passed all fundamental behavioral contracts. Manual Level 20 gameplay acceptance remains pending.

Then STOP.

---

# Documentation boundary

Do not claim Level 20 acceptance.

Code comments may document:

- fundamental Spiker behavior;
- persistent state ownership;
- transition integration;
- why helper semantics alone are insufficient;
- distinction between descriptive high-tube movement and new behavior.

Do not update durable acceptance documentation before manual acceptance.

---

# Required AI artifacts

Save this prompt as:

`AI-Logs/Prompts/2026-11-29-level20-spiker-contract-gated-correction-prompt.md`

Create:

`AI-Logs/Reports/2026-11-29-level20-spiker-contract-gated-correction-report.md`

Do not stage, commit, or push.

---

# Supersedes metadata

The report must include:

## Supersedes

- the current instant-fill production behavior;
- any implementation assumption that helper-level ROM semantics alone establish complete Spiker correctness;
- any interpretation of “near the rim” as newly introduced Level 20 behavior.

## Does not supersede

- fundamental Spiker behavior;
- byte-level ROM evidence;
- Level 20 speed and composition;
- ordinary-Flipper correction;
- Shape 4 presentation;
- Levels 1–19 accepted behavior;
- both negative fixtures;
- campaign-profile infrastructure;
- durable authority/freshness policies.

---

# Required report contents

1. Executive summary
2. Prompt preflight
3. Starting Git/worktree state
4. authority/freshness classification
5. supersedes/does-not-supersede
6. manual new-behavior clarification
7. frozen compatibility zone
8. current baseline contract matrix
9. production lifecycle/update-order analysis
10. exact integration defect
11. correction design
12. source-lane state
13. destination-lane state
14. dynamic functional Spike creation
15. progressive growth
16. functional collision
17. Spike rim invariant
18. actor rim invariant
19. instant-fill correction
20. rapid-hop handling
21. starting-Spike distinction
22. production files changed
23. test files changed
24. contract tests before/after
25. both negative fixture results
26. Level 20 candidate result
27. selector/composition/cargo freeze
28. accepted-contract result
29. 32-checkpoint campaign result
30. Level 17-origin recording
31. broader focused result
32. full-suite result
33. Release-build result
34. `git diff --check`
35. fixture/recording/profile hashes
36. evidence classifications
37. remaining uncertainties
38. manual commands
39. neutral observation checklist
40. manual acceptance status
41. final Git/worktree state
42. stage/commit/push: none
43. Level 21+ untouched
44. recommended next step

Do not abbreviate because validation passes.

---

# Stop conditions

STOP rather than guess if:

- the current production lifecycle cannot be reconciled with the fundamental contracts;
- implementing byte-trace semantics again removes functional Spike creation;
- actor/tip comparison orientation remains ambiguous;
- Contract 1, 2, 3, 4, 5, or 10 regresses;
- Contract 8 cannot pass without arbitrary tuning;
- correction requires a new behavior not explicitly requested;
- correction requires speed adjustment;
- correction requires presentation changes;
- correction affects Levels 1–19;
- accepted campaign profile changes;
- either fixture must be modified;
- test expectations would need weakening;
- commands stall or Windows security blocks validation.

Do not alternate between opposite invalid extremes.

---

# Completion criteria

Complete only when:

- no new behavior is inferred;
- Level 20 uses ordinary fundamental Spiker behavior with its proven parameters;
- all 10 fundamental contracts pass;
- functional Spike state exists;
- dynamic Spike growth is progressive;
- Spike collision is functional;
- Spike remains below and disconnected from rim;
- actor remains below and does not park on rim;
- instant multi-lane fill is eliminated;
- ordinary destroyability/projectile lead/completion remain correct;
- both negative fixtures verify the valid corridor;
- composition/cargo remain correct;
- Levels 1–19 remain unchanged;
- all 32 campaign checkpoints pass;
- recordings/profile remain unchanged;
- focused/full tests pass;
- Release succeeds with zero errors;
- `git diff --check` passes;
- no files are staged, committed, or pushed;
- manual Level 20 acceptance remains pending;
- Level 21+ remains untouched.

Then STOP.

TEMPEST-END-LEVEL20-SPIKER-CONTRACT-GATED-CORRECTION-COMPLETE
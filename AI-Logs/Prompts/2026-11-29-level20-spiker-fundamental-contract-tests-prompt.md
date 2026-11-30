# Tempest Level 20 Fundamental Spiker Integration-Contract Test Milestone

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

Apply all current durable project instructions.

Before project action verify:

- this is a TEST-INFRASTRUCTURE milestone;
- no production gameplay correction is authorized;
- Level 20 is candidate scope;
- Levels 1–19 remain frozen;
- Level 21+ remains unsupported;
- current rolled-back Level 20 instant-fill candidate is the test subject;
- failing newly added contract tests are allowed and must not trigger production edits;
- accepted-contract tests may not be rewritten;
- both Level 20 bug recordings are immutable negative fixtures;
- accepted campaign recording/profile remain immutable good oracles;
- no interactive game launch;
- no commit/push.

If durable current instructions conflict with this scope, STOP.

---

# Task

Add permanent Level 20 end-to-end Spiker integration-contract tests defining the fundamental behavioral corridor that any future Level 20 Spiker lifecycle correction must satisfy.

Do not modify production code.

Do not correct the instant-fill defect.

Do not attempt another ROM lifecycle translation.

The current rolled-back candidate intentionally contains the known instant sequential lane-fill defect.

The immediate objective is to answer:

> Which fundamental Level 20 Spiker/Spike behavioral contracts already hold in the current baseline, and which are currently violated?

Tests may fail.

If a new contract test fails against current production:

- record the failure;
- preserve the failing test if it accurately expresses an established required behavior and project conventions permit;
- otherwise document it in the report if a deliberately failing committed test is not appropriate;
- do not modify production to make it pass during this task.

This milestone establishes the positive behavioral target before another correction is attempted.

---

# Required current authority

Read completely:

`AI-Logs/Reports/2026-11-29-level20-invisible-spike-candidate-rollback-report.md`

`AI-Logs/Reports/2026-11-29-level20-spiker-hop-byte-trace-report.md`

`AI-Logs/Reports/2026-11-29-level20-instant-spiker-lane-fill-investigation-report.md`

Read current durable instructions and checkpoint.

Current expected baseline:

- Level 20 Spikers move at `1.5f`;
- ordinary Blaster fire can destroy Spikers;
- projectile speed is `3.0f`;
- functional Spike state exists again;
- earlier instant sequential lane-fill defect is open;
- no-Spike/rim-stranded candidate was rejected and rolled back;
- Levels 1–19 remain unchanged;
- Level 20 remains manually unaccepted.

Do not reopen unrelated findings.

---

# Fundamental behavior clarification

Neal has explicitly clarified:

> New enemy behavior will always be explicitly called out as new behavior.

Therefore do not infer a new behavior mode from descriptive wording.

For this milestone:

- Spikers fundamentally move along the tube;
- Spikers create/grow functional Spikes;
- Spikes participate in gameplay collision;
- Spikers and Spikes may approach the rim;
- Spiker heads do not contact, enter, or remain on the rim as normal below-rim behavior;
- Spikes do not connect to the rim;
- Spikers can be destroyed by normal Blaster fire;
- Spiker projectiles move ahead of firing Spikers under the accepted project invariant.

Level-specific ROM parameters may alter speed, amount, timing, envelope, and related configuration.

Do not interpret “near the rim” as a new behavior.

---

# Two negative fixtures

Preserve and classify:

## Excessive-state fixture

`TEMP\GameplayRecordings\Tests\lvl-20-instantSpikers.json`

Demonstrates:

- functional Spike state exists;
- repeated Level 20 near-rim lifecycle can fill successive lanes to near-rim height too quickly.

This is a negative fixture.

Its buggy state is not an accepted oracle.

## Missing-state fixture

`TEMP\GameplayRecordings\Tests\lvl-20-InvisibleSpikes.json`

Demonstrates the rejected candidate where:

- Spiker head climbs;
- Spiker can remain on the rim;
- Blaster can move underneath and shoot it;
- no functional Spike state is created behind it;
- a Blaster shot fired down that lane does not collide with an invisible Spike.

This is a negative fixture.

Its buggy state is not an accepted oracle.

Do not modify either file.

---

# Valid behavioral corridor

Define testable behavior between the two rejected extremes:

```
Too much Spike state:
instant sequential near-rim lane fill
                X

                |
                | valid corridor
                |

no functional Spike state
                X
```

The valid corridor must include:

1. active Spiker begins/continues climbing;
2. its lane has functional persistent Spike state;
3. Spike state grows progressively rather than appearing at near-rim extent instantaneously;
4. Spike participates in normal Blaster-shot collision;
5. Spike remains below the rim;
6. Spiker actor remains below the rim;
7. Spiker remains normally destroyable;
8. projectile lead remains correct;
9. lifecycle remains completable;
10. neither negative fixture's defining failure is present.

Do not invent an exact visual growth curve without ROM evidence.

---

# Contract 1: Spiker creates functional Spike state

Create an end-to-end production-path test proving:

- use real Level 20 production configuration;
- create/admit an eligible Spiker through a normal or faithful production seam;
- allow the Spiker to begin climbing/building;
- its active lane acquires nonzero persistent Spike state;
- that state is associated with the Spiker's lane;
- the state is not merely renderer-only information.

This is the most basic missing integration contract.

---

# Contract 2: Spike growth is progressive

Prove across multiple ordinary updates:

- Spike tip changes through ordinary growth;
- growth occurs over multiple updates;
- Spike does not jump from shallow/zero state directly to a near-rim value without a proven lifecycle operation;
- per-update growth remains bounded by the applicable semantic operation.

Do not impose a single numeric maximum delta unless ROM/project translation supports it.

Use sequence/monotonic/bounded semantics where more appropriate.

---

# Contract 3: Spike is functional collision state

Use the actual production player-shot/Spike collision path.

Prove:

1. nonzero Spike exists in a lane;
2. Blaster/player shot travels down the same lane;
3. shot encounters the Spike according to normal production collision rules;
4. shot does not continue through the functional Spike as if the lane were empty.

Do not fake the result by directly deleting the shot.

Do not test rendering.

This contract specifically distinguishes:

```
invisible-but-functional Spike
```

from:

```
no Spike exists
```

---

# Contract 4: Spike never connects to rim

Define the appropriate simulation invariant from existing project geometry/ROM translation:

- persistent Spike tip remains strictly below the gameplay rim boundary;
- no ordinary growth update makes Spike geometry equal to or exceed the rim;
- any lifecycle clamp/transition preserves a non-contact gap.

Do not choose a visual gap manually.

Use established simulation coordinates.

This is a fundamental behavior constraint, not a Level 20-specific new behavior.

---

# Contract 5: Spiker actor does not park on rim

Prove:

- during below-rim Spiker lifecycle, actor position remains below the actual rim-contact boundary;
- reaching a near-rim lifecycle threshold does not leave the Spiker actor parked on the rim;
- if a transition occurs, subsequent actor state remains valid;
- Blaster movement should never be required to pass “under” an actor permanently parked at rim as normal Spiker behavior.

Use simulation state, not screenshots.

---

# Contract 6: normal Spiker destroyability

Preserve existing demonstrated behavior:

- Spiker may be destroyed through ordinary Blaster fire;
- no Super Zapper requirement;
- lower and higher legitimate climb positions remain destroyable where current production collision supports them.

Do not modify collision.

---

# Contract 7: projectile lead

Preserve:

```
effective enemy projectile progress
>
effective Spiker progress
```

For current Level 20 project translation:

```
projectile = 3.0f
Spiker = 1.5f
```

Use production cadence where practical.

---

# Contract 8: no instant multi-lane fill

Create a semantic contract addressing the current open baseline defect.

The test should prove an acceptable invariant such as:

- one Spiker cannot cause successive destination lanes to become near-rim-filled through a state transfer that bypasses progressive Spike growth.

Do not encode a guessed final lane sequence.

Do not require a cooldown.

Do not prohibit ROM-valid rapid hopping.

Focus on persistent Spike-state growth semantics.

Because current baseline contains this defect, this contract is expected to expose a failure.

Do not modify production.

---

# Contract 9: remaining-Spiker completion remains possible

Using a bounded deterministic scenario:

- unresolved Spiker identity blocks completion while active;
- ordinary gameplay can resolve it;
- no stationary, rim-stranded, or infinite-recycling state permanently blocks completion;
- no completion waiver or timeout kill is used.

Do not require Super Zapper.

---

# Contract 10: starting Spike versus dynamic Spike distinction

Level 20 begins with `$E0` starting Spike state.

Prove:

- starting Spike state exists independently of Spiker identity;
- later dynamic Spiker interaction updates functional lane state;
- dynamic state does not replace the identity system;
- the test can distinguish “starting Spike existed” from “Spiker successfully created/grew dynamic functional Spike state.”

This is important because Level 20 starts all lanes nonzero.

A test that merely checks `Spike.Height > 0` at startup does **not** prove a Spiker created or grew a Spike.

---

# Starting-Spike trap

Explicitly avoid this false-positive test:

```
Level 20 starts
Spike.Height > 0
PASS: Spiker creates Spike
```

That is invalid because `$E0` starting Spikes already exist.

A valid dynamic-growth test must record the lane state before Spiker interaction and prove the Spiker changed it through production behavior.

---

# Production integration over helper tests

Pure helper tests are allowed but insufficient.

At least the following must exercise actual production integration:

- dynamic Spike growth;
- Spike collision;
- actor rim constraint;
- no-instant-fill negative fixture.

Do not establish fundamental contracts solely by calling a mapper/helper directly.

---

# Negative-fixture test design

## `lvl-20-instantSpikers.json`

Use as a negative reproduction input.

The desired future contract is:

- fixture loads;
- playback remains deterministic;
- old instant-fill failure is absent.

Current baseline may fail this new contract.

## `lvl-20-InvisibleSpikes.json`

Use as a second negative reproduction input where maintainable.

The desired future contract is:

- fixture inputs replay;
- functional Spike state appears during real Spiker ascent;
- actor does not remain rim-stranded;
- shot/Spike collision is functional.

Current rolled-back baseline may differ from the original rejected output.

Do not expect old buggy telemetry from either fixture.

---

# Current-baseline evaluation

Run all newly defined contracts against the current rolled-back candidate.

Classify each:

```
PASS
FAIL — KNOWN INSTANT-FILL DEFECT
FAIL — NEWLY DISCOVERED DEFECT
INCONCLUSIVE
```

Do not automatically classify every failure as a new problem.

The expected known failure is the instant-fill corridor violation.

If another fundamental contract fails unexpectedly, report it clearly.

---

# No production correction

This task must not modify:

- `Spiker.cs`;
- Spike production behavior;
- Level20RomEnvelopeMapper;
- collision;
- level configuration;
- presentation;
- composition;
- progression.

Test-only/internal test-fixture helpers are allowed where consistent with project conventions.

Do not alter production to expose state unless an existing safe test seam exists.

If required production observability is missing:

STOP and report the missing seam instead of adding it in this task.

---

# Earlier-level freeze

Do not add new Level 20 contract expectations to Levels 4–16.

Their accepted behavior remains frozen.

Do not use this milestone to audit them.

The fundamental wording may inform future durable policy after Level 20, but do not change their tests now.

---

# Existing good campaign regression

Run:

`TEMP\GameplayRecordings\lvl1-16.json`

against:

`tests/Tempest.Game.Tests/TestData/lvl1-16-profile.json`

Require:

- all 32 checkpoints exact;
- accepted final telemetry exact;
- profile unchanged;
- recording unchanged.

This proves test-infrastructure changes did not alter production behavior.

---

# Report how a future correction will be gated

The report must recommend this sequence for the next production correction:

```
Level 20 fundamental Spiker contracts
↓
both negative fixtures
↓
Level 20 candidate tests
↓
accepted-contract tests
↓
32-checkpoint campaign profile
↓
only then broader/full validation
```

A production correction is not ready for manual testing unless all non-conditional fundamental contracts pass.

---

# Durable contract recommendation

Do not update durable instructions during this test milestone.

In the report, recommend which fundamental Spiker contracts should later become durable species-semantic requirements after Neal manually accepts Level 20.

Do not make them globally authoritative yet.

---

# Validation

Because this is test infrastructure only:

1. compile test project as necessary;
2. run new Level 20 contract tests;
3. run relevant existing Level20ProductionTests;
4. run both negative fixtures where implemented;
5. run accepted campaign profile;
6. run relevant recording tests;
7. run `git diff --check`.

Run the full suite only if test-project changes or current policy makes it useful; it is not required merely for ceremony.

Production source must remain byte-identical through this task.

---

# No manual gameplay required

Do not launch the game.

Neal does not need to manually validate this test milestone.

The report should identify which contracts fail and why.

---

# Required AI artifacts

Save this prompt as:

`AI-Logs/Prompts/2026-11-29-level20-spiker-fundamental-contract-tests-prompt.md`

Create:

`AI-Logs/Reports/2026-11-29-level20-spiker-fundamental-contract-tests-report.md`

Do not stage, commit, or push.

---

# Required report contents

1. Executive summary
2. Prompt preflight
3. Starting Git/worktree state
4. current Level 20 baseline
5. authority/freshness classification
6. fundamental behavior clarification
7. valid-corridor definition
8. starting-Spike false-positive risk
9. Contract 1 result
10. Contract 2 result
11. Contract 3 result
12. Contract 4 result
13. Contract 5 result
14. Contract 6 result
15. Contract 7 result
16. Contract 8 result
17. Contract 9 result
18. Contract 10 result
19. negative instant-fill fixture result
20. negative no-Spike fixture result
21. current-baseline classification
22. expected known failures
23. newly discovered failures
24. production integration versus helper coverage
25. tests added/changed
26. production source unchanged
27. accepted campaign profile result
28. recordings/profile unchanged
29. `git diff --check`
30. future correction gate
31. durable-contract recommendations
32. unresolved test-observability issues
33. stage/commit/push: none
34. Level 20 acceptance status
35. Level 21+ untouched
36. recommended next step

---

# Stop conditions

STOP rather than guess if:

- test cannot distinguish starting `$E0` state from dynamic Spiker growth;
- functional collision cannot be exercised through production paths;
- actor rim position cannot be observed safely;
- instant-fill invariant requires inventing an unsupported numeric threshold;
- production files would need modification solely for test observability;
- tests would need to redefine accepted Levels 1–19;
- bug recordings would need modification;
- commands stall or Windows security blocks validation.

---

# Completion criteria

Complete only when:

- fundamental Level 20 Spiker contracts are explicitly represented or exact observability blockers are documented;
- starting-Spike false positives are prevented;
- functional Spike collision is tested through production behavior;
- actor/Spike rim constraints are represented;
- current instant-fill defect is detectable;
- no-Spike opposite failure is represented;
- current baseline is classified contract-by-contract;
- no production behavior changes;
- accepted campaign profile remains exact;
- recordings remain unchanged;
- future implementation has a clear pass/fail gate.

Then STOP.

TEMPEST-END-LEVEL20-SPIKER-FUNDAMENTAL-CONTRACT-TESTS-COMPLETE
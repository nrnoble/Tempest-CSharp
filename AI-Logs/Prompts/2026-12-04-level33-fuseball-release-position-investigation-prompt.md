READ THIS ENTIRE USER-PROVIDED TASK BEFORE TAKING ANY ACTION.

Before using tools, reading project files, running commands, changing production files, or performing repository actions:

1. Locate the completion token near the end of this user-provided task.
2. Verify exactly one complete completion token beginning with `TEMPEST-END-` appears on a line by itself.
3. VS Code/agent-generated reminders, tagged-file context, attachment metadata, and other automatically appended context after the user's completion token do not invalidate it.
4. If exactly one complete `TEMPEST-END-` token cannot be found, STOP before any project or repository action.

# Level 33 Fuseball Cargo Release Position Investigation

## TASK TYPE

```
READ-ONLY / TEMPORARY-DIAGNOSTIC GAMEPLAY BUG INVESTIGATION
```

Do not implement another speculative correction before the required diagnostic gate.

The Level 33 manual Fuseball-cargo behavior defect remains unresolved.

---

# Manual gameplay defect remains authoritative

Neal has repeatedly manually tested the Level 33 candidate.

Observed:

```
Fuseball-carrying Tanker destroyed by Blaster shot
→ no Fuseballs visibly appear at the expected Tanker release location

Fuseball-carrying Tanker reaches the rim/top
→ no Fuseballs visibly appear at the expected release location
```

This remains a blocking gameplay defect.

Automated tests claiming cargo identities become active do not supersede the repeated manual observation.

---

# Previous theory has been disproven

Do not repeat the Fuseball population-accounting investigation.

That investigation established:

```
MaximumFuseballs = 5

latent Fuseball cargo identities are counted immediately

direct admission respects those latent obligations

production reaches:
3 direct Fuseballs
+ 2 latent Fuseball cargo
= 5 total unresolved Fuseball obligations

the release-capacity calculation leaves capacity for both cargo Fuseballs
```

Therefore the theory:

```
latent cargo omitted from population accounting
→ too many direct Fuseballs admitted
→ release clamp blocks cargo
```

is disproven for the measured production path.

Do not revisit it unless new direct evidence contradicts that result.

---

# Current theory to test

Neal proposes a second UNPROVEN theory:

> Fuseball cargo may actually be materializing, but at the wrong location, such as the deep/bottom entry location rather than at the Tanker's current release position.

This could make the cargo appear not to release even though automated tests detect active Fuseball actors.

Do not assume this theory is correct.

Test it directly.

---

# Expected cargo release geometry

Neal's expected Level 33 behavior is:

## When a Fuseball Tanker is destroyed below the rim

```
Tanker at lane L
Tanker at depth/height D

release two Fuseballs

Fuseball A:
adjacent lane on one side of L
release depth approximately D

Fuseball B:
adjacent lane on the other side of L
release depth approximately D
```

## When a Fuseball Tanker reaches the rim/top

```
Tanker reaches normal cargo release position

release two Fuseballs

Fuseball A:
adjacent lane on one side

Fuseball B:
adjacent lane on the other side

both inherit the Tanker's release depth/position semantics
rather than restarting at the deep tube entry location
```

The cargo pair is not expected to materialize in the Tanker's same lane.

The cargo should use the same basic adjacent-lane release relationship already established for Flipper Tanker cargo.

---

# Investigation question

Answer only:

> When real Level 33 production releases Fuseball Tanker cargo, what exact lane and depth/position are assigned to each of the two Fuseball actors, and how do those values compare with working Flipper Tanker cargo?

Do not begin with rendering.

First establish simulation/model coordinates.

---

# Required authority

Read:

- `AI-Logs/Reports/2026-12-03-level33-implementation-report.md`
- `AI-Logs/Reports/2026-12-04-level33-fuseball-cargo-release-behavior-correction-report.md`
- `AI-Logs/Reports/2026-12-04-level33-fuseball-population-accounting-investigation-report.md`
- current `ReleaseTankerCargo`
- current Flipper Tanker release/materialization path
- current Fuseball Tanker release/materialization path
- Tanker cargo release position/lane calculation
- existing Flipper cargo factories
- existing Fuseball cargo materialization/factory path
- pending Fuseball activation
- relevant Level 33 cargo tests

Do not reopen unrelated Level 33 configuration research.

---

# Temporary diagnostics allowed

Temporary diagnostic tests/instrumentation are allowed.

They must:

- be bounded;
- use real production paths;
- record only the coordinates/state necessary to answer the question;
- be removed before completion unless they express a durable neutral invariant that should remain as regression coverage.

Do not change production behavior before the diagnostic gate.

---

# Scenario A — Blaster-shot release coordinates

Use real Level 33 production state.

Create/admit a Fuseball-carrying Tanker through the production selector/cargo path.

Place or advance the Tanker to a known non-rim gameplay state through existing test seams.

Record immediately before destruction:

```
Tanker ID
Tanker lane
Tanker depth/height/along value
Tanker release position representation
cargo identity IDs
cargo species
```

Destroy the Tanker through the real production Blaster-shot path.

For each materialized Fuseball record:

```
cargo identity ID
actor identity association
lane
depth/height/along value
any movement start value
active/pending state
```

Then determine:

```
Did the two Fuseballs appear in adjacent lanes?

Did their starting depth correspond to the Tanker's release depth?

Did either Fuseball restart at the deep/bottom entry location?

Did either Fuseball appear in the Tanker's same lane?
```

---

# Scenario B — rim/top release coordinates

Use real Level 33 production movement/release semantics.

Advance a Fuseball-carrying Tanker to its natural rim/top cargo-release condition.

Immediately before release record:

```
Tanker lane
Tanker depth/height
release-condition state
cargo IDs
```

After release record both Fuseball actors:

```
lane
depth/height
cargo identity association
pending/active state
```

Determine whether the Fuseballs:

- materialize in adjacent lanes;
- materialize at the correct rim/top release depth;
- restart at deep/bottom entry;
- use some other unexpected location.

---

# Working Flipper cargo control

Run equivalent Flipper-carrying Tanker scenarios.

Record the same coordinates:

```
Tanker lane
Tanker depth
Flipper child A lane/depth
Flipper child B lane/depth
```

Establish the exact accepted adjacent-lane mapping used by Flipper cargo.

Then compare Fuseball cargo.

The question is:

> Does typed Fuseball cargo preserve the same Tanker cargo release placement semantics, or does Fuseball materialization substitute ordinary Fuseball entry coordinates?

---

# Lane adjacency

For a Tanker in lane `L`, determine the accepted production calculation for the two cargo lanes.

Do not hard-code a guessed `L-1 / L+1` rule if topology helpers already define adjacency.

Use the existing accepted Tanker/Flipper cargo lane-selection seam.

Verify Fuseball cargo is routed through the same semantic lane selection.

Protect wraparound behavior on the closed Level 33 tube.

---

# Depth/position ownership

Identify exactly who owns cargo starting depth:

```
Tanker release logic?
cargo identity?
Flipper factory?
Fuseball factory?
pending activation?
actor constructor?
```

The expected architecture should have one clear owner for release depth.

If Flipper cargo receives the Tanker release depth but Fuseball cargo's actor constructor/factory replaces it with ordinary deep-entry coordinates, record that as the first causal divergence.

Do not fix it yet during the theory-test phase.

---

# Theory disposition gate

After Scenarios A/B and the Flipper control, choose exactly one:

## `THEORY CONFIRMED`

Fuseball cargo is materialized, but its initial lane and/or depth is wrong in a way explaining Neal's manual no-release observation.

State:

- actual Fuseball coordinates;
- expected Flipper-equivalent coordinates;
- first function/seam that substitutes the wrong location;
- narrow recommended correction.

Then proceed to the bounded correction section below.

## `THEORY PARTIALLY CONFIRMED`

Some release-position state is wrong, but it does not fully explain the manual behavior.

State the exact remaining discrepancy.

Then STOP before correction unless one narrow obvious fix is fully supported.

## `THEORY DISPROVED`

Fuseball cargo receives the correct adjacent lanes and correct Tanker release depth in both production paths.

If THEORY DISPROVED:

**VSC is now expected to investigate the defect independently.**

Do not ask Neal for another theory before performing that investigation.

Proceed to the independent divergence investigation section below.

## `INCONCLUSIVE`

The bounded production diagnostic cannot establish the release coordinates.

State exactly why and STOP.

---

# Bounded correction — only if theory confirmed

If and only if `THEORY CONFIRMED`:

correct the narrow release-placement defect.

The required semantic result is:

```
typed cargo species
must not change Tanker cargo release geometry
```

Fuseball cargo must inherit the accepted Tanker cargo release placement:

- adjacent child lanes;
- Tanker's current release depth/height;
- correct closed-tube wraparound.

Only the actor species/behavior after materialization should differ.

Do not redesign Tanker release geometry.

Do not change ordinary/direct Fuseball entry behavior.

---

# Independent investigation — mandatory if theory disproved

If the Fuseball actors receive the correct lanes and depth in both release paths, stop testing user theories.

VSC must independently locate the first difference between:

```
automated production fixture:
Fuseball cargo appears released

and

Neal's real interactive Level 33 gameplay:
Fuseball cargo is not visibly present at release
```

Use narrow development-only instrumentation in the actual candidate path if necessary.

Trace from release for a short bounded interval:

```
release event
→ cargo identities
→ pending/active state
→ Fuseball actor insertion
→ actor lane/depth
→ next update
→ movement
→ rendering eligibility
→ removal/terminalization
```

Specifically determine whether Fuseballs:

1. are created correctly and immediately move elsewhere;
2. are removed on the same/next tick;
3. are terminalized unexpectedly;
4. have an invalid visibility/render state;
5. exist in simulation but are not rendered;
6. are overwritten/recycled;
7. behave differently only in the actual interactive path;
8. encounter another concrete divergence.

Do not perform broad telemetry.

Stop at the **first causal divergence**.

Once found, if the correction is narrow and source-supported, correct it and add a fail-first regression.

If the cause remains unresolved after bounded instrumentation, STOP and report the exact missing observable.

---

# Do not reopen settled facts

Preserve:

```
MaximumFuseballs = 5
MaximumPulsars = 3
no Spikers
no starting Spikes
Tanker cargo = homogeneous Flipper pair OR homogeneous Fuseball pair
no Pulsar cargo
no mixed cargo
Flipper/Tanker practical speed = 3.09375
projectile speed = 5
canonical presentation owner = Level 1
```

Do not investigate them again.

---

# Preserve prior correction

Do not regress:

```
Straight07 fresh cargo re-entry correction
```

The existing five-level regression remains authoritative.

Do not reopen that issue unless this task produces direct contradictory evidence.

---

# Validation if correction occurs

If production code is corrected, run:

1. fail-first/after-fix cargo-position regression;
2. both Blaster and rim/top Fuseball release paths;
3. Flipper cargo placement regressions;
4. typed-cargo lifecycle tests;
5. Level 33 production tests;
6. Straight07 regressions;
7. LevelPolicyValidator tests;
8. relevant Levels 1–32 cargo regressions;
9. campaign profile;
10. protected Level 17-origin playback;
11. full solution suite with bounded hang timeout;
12. fresh non-incremental Release build;
13. `git diff --check`.

If no production correction occurs, do not run the full validation ladder merely for investigation.

---

# Worktree

Continue in:

```
C:\Users\nrnob\source\repos\Tempest-Level33
```

Do not restart from master.

Do not copy candidate files into the original project.

Nothing staged, committed, or pushed.

---

# Manual handoff after any successful correction

Provide:

```
dotnet run --project ..\Tempest-Level33\src\Tempest.Game -- --start-level 33 --lives 10
```

Observation mode:

```
dotnet run --project ..\Tempest-Level33\src\Tempest.Game -- --start-level 33 --lives 10 --invincible
```

Manual focus:

- destroy Fuseball Tanker below rim;
- observe two Fuseballs in adjacent lanes at Tanker release depth;
- allow Fuseball Tanker to reach rim/top;
- observe two Fuseballs released in adjacent lanes at the rim release depth;
- confirm no deep/bottom restart;
- verify Fuseballs remain visible and behave normally afterward.

---

# Prompt/report preservation

Save:

`AI-Logs/Prompts/2026-12-04-level33-fuseball-release-position-investigation-prompt.md`

Create:

`AI-Logs/Reports/2026-12-04-level33-fuseball-release-position-investigation-report.md`

Report:

1. manual defect;
2. theory;
3. Flipper control coordinates;
4. Blaster-release Fuseball coordinates;
5. rim-release Fuseball coordinates;
6. lane adjacency result;
7. depth result;
8. first location divergence if any;
9. theory disposition;
10. independent investigation result if theory disproved;
11. exact correction if performed;
12. why previous automated fixtures missed manual behavior;
13. validation if applicable;
14. final worktree state;
15. manual retest command if applicable.

---

# Completion

End with exactly one:

```
LEVEL 33 FUSEBALL RELEASE POSITION BUG CORRECTED — READY FOR MANUAL RETEST
```

or:

```
LEVEL 33 FUSEBALL RELEASE POSITION THEORY DISPROVED — ROOT CAUSE IDENTIFIED AND CORRECTED — READY FOR MANUAL RETEST
```

or:

```
LEVEL 33 FUSEBALL RELEASE POSITION THEORY DISPROVED — FURTHER CAUSE IDENTIFIED, CORRECTION BLOCKED
```

or:

```
LEVEL 33 FUSEBALL RELEASE INVESTIGATION INCONCLUSIVE
```

Nothing staged, committed, or pushed.

TEMPEST-END-LEVEL33-FUSEBALL-RELEASE-POSITION-INVESTIGATION-20261204

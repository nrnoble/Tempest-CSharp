READ THIS ENTIRE USER-PROVIDED TASK BEFORE TAKING ANY ACTION.

Before using tools, reading project files, running commands, changing production files, or performing repository actions:

1. Locate the completion token near the end of this user-provided task.
2. Verify exactly one complete completion token beginning with `TEMPEST-END-` appears on a line by itself.
3. VS Code/agent-generated reminders, tagged-file context, attachment metadata, and other automatically appended context after the user's completion token do not invalidate it.
4. If exactly one complete `TEMPEST-END-` token cannot be found, STOP before any project or repository action.

# Level 33 Fuseball Population-Accounting Fail-First Investigation

## TASK TYPE

```
READ-ONLY / TEMPORARY-DIAGNOSTIC GAMEPLAY BUG INVESTIGATION
```

Do not implement another correction during this task.

The previous Level 33 Fuseball-cargo release correction still fails Neal's manual gameplay test.

The goal is to test one specific theory and identify the earliest causal state.

---

# Manual gameplay failure remains authoritative

Neal's current manual result:

```
Fuseball-carrying Tanker destroyed by Blaster shot
→ no Fuseballs released

Fuseball-carrying Tanker reaches rim/top
→ no Fuseballs released
```

This remains a blocking Level 33 gameplay defect.

The prior correction did NOT resolve the manually observed behavior.

Do not describe Fuseball cargo release as corrected merely because automated production fixtures pass.

---

# Correct Level 33 maximum

Preserve:

```
MaximumFuseballs = 5
```

Neal manually verified this value.

The earlier value 2 is superseded.

Do not investigate the maximum again.

Do not change it during this investigation.

---

# Theory to test

Neal proposes this UNPROVEN theory:

> Fuseball identities inside a Fuseball-carrying Tanker may not be counted as part of the Level 33 Fuseball population while latent.

If true, production may permit a state such as:

```
MaximumFuseballs = 5

5 direct/active Fuseballs
+
2 latent Fuseball cargo identities inside a Tanker
```

Then, when the Tanker releases:

```
remaining materialization capacity = 0
```

and the already-existing cargo identities fail to become active Fuseballs.

Do not assume this theory is correct.

Prove or disprove it through current production state.

---

# Important conceptual distinction

The two Fuseballs inside an admitted Tanker are already allocated cargo identities.

Release should be investigated as:

```
existing latent cargo identity
→ released/pending identity
→ active Fuseball representation
```

not automatically assumed to be:

```
allocate two new Fuseball identities
```

Determine what the current code actually does.

Do not impose this interpretation before tracing the production accounting.

---

# Required authority

Read:

- `AI-Logs/Reports/2026-12-03-level33-implementation-report.md`
- `AI-Logs/Reports/2026-12-04-level33-fuseball-cargo-release-behavior-correction-report.md`
- current `Level33WaveSelection`
- current Level 33 cargo ledger/identity code
- current Tanker admission/cargo selection
- current direct Fuseball admission/counting
- current `ReleaseTankerCargo`
- current pending Fuseball activation
- relevant Level 33 cargo tests

Do not reopen palette, speed, Flipper movement, presentation, or ROM investigation.

---

# Scope

Investigate only these questions:

```
1. What exactly counts toward the Level 33 Fuseball population before a Fuseball Tanker is admitted?

2. When a Fuseball Tanker is admitted and receives two latent Fuseball cargo identities, does the effective Fuseball obligation count increase by two immediately?

3. Can direct Fuseballs continue to be admitted after those two latent Fuseball identities exist?

4. At release, are the latent cargo identities treated as existing obligations changing representation, or as new capacity consumers?

5. Does the previous release-time clamp reject materialization because capacity that should have been reserved earlier was consumed by later direct Fuseballs?
```

Nothing else.

---

# Temporary diagnostic model

Temporary diagnostic tests/instrumentation are permitted.

Remove temporary-only diagnostics before completion unless a test expresses a durable neutral invariant already justified by accepted architecture.

Do not modify production behavior.

---

# Fail-first Scenario A — admission reservation

Construct or reach a real Level 33 production state using the normal selector/admission/ledger path.

Set up a state where there is enough Fuseball capacity to admit a Fuseball-carrying Tanker.

Example target relationship:

```
MaximumFuseballs = 5

direct/unresolved Fuseball obligations before Tanker = 3 or fewer

Fuseball Tanker admitted
→ creates two latent Fuseball cargo identities
```

Immediately after Tanker admission capture:

```
direct active Fuseballs
pending direct Fuseballs
latent Fuseball cargo identities
released/pending cargo Fuseballs
total unresolved Fuseball identities according to ledger
selector's effective Fuseball availability count
```

Question:

```
Does production now treat Fuseball capacity as full at 5?
```

If YES, Neal's theory is weakened.

If NO and the selector still believes more direct Fuseballs can enter, proceed to Scenario B.

---

# Fail-first Scenario B — over-admission after latent cargo exists

With:

```
Fuseball Tanker carrying two latent Fuseballs
```

allow normal Level 33 admission/selector logic to continue.

Determine whether production can reach:

```
5 direct/active/pending Fuseballs
+
2 latent Fuseball cargo identities
```

or any equivalent state where total unresolved Fuseball identities exceed 5.

Do not manually insert extra actors.

Use the real production selection/admission path.

If production can exceed the maximum only because latent cargo is excluded from species accounting, record the exact function/predicate where that exclusion occurs.

---

# Fail-first Scenario C — release after capacity was consumed

If Scenario B reproduces over-admission:

trigger a normal Fuseball Tanker release through one bounded production path.

Prefer Blaster-shot destruction first.

Capture:

```
Fuseball obligations before release
active Fuseballs
pending Fuseballs
latent cargo Fuseballs
remaining species capacity calculation
cargo identities selected for release
cargo identities rejected by capacity clamp
```

Determine whether the previous correction's release-time clamp suppresses materialization because the direct population consumed capacity after latent cargo was admitted.

If YES:

the theory is supported.

If NO:

record the actual first divergence and stop.

Do not broaden into another release-system investigation.

---

# Comparison control

Run an equivalent accepted Flipper-cargo accounting scenario only if it materially helps explain the Fuseball-specific difference.

Do not turn this into another full Flipper cargo investigation.

The key comparison is whether cargo identities are included in the relevant species obligation/availability calculation before release.

---

# Counts to distinguish

Do not conflate:

```
active actor count
physical actor slots
species identity obligations
latent cargo identities
pending activation
terminal identities
```

For every diagnostic count, state exactly which category it represents.

This task is specifically about Fuseball species-cap accounting, not the global seven-unit physical envelope.

Do not modify the seven-unit project translation.

---

# No correction yet

Even if Neal's theory is proven:

do not change production code during this task.

The report should identify the narrow correction surface, such as:

```
Fuseball availability/admission must include unresolved latent Fuseball cargo identities
```

only if source evidence actually proves that statement.

Do not remove the existing release-time clamp yet.

Do not add another capacity workaround.

First establish which stage owns the invariant.

---

# Theory disposition

End with exactly one:

## `THEORY CONFIRMED`

Production excludes latent Fuseball cargo from earlier species accounting, later over-admits direct Fuseballs, and the release-time capacity check prevents the already-existing cargo identities from materializing.

State the earliest incorrect accounting seam and recommended correction surface.

## `THEORY PARTIALLY CONFIRMED`

A portion of the accounting theory is correct, but one exact remaining mechanism is unresolved.

State that one mechanism.

## `THEORY DISPROVED`

Latent Fuseball cargo already reserves species capacity correctly.

State the actual first contradictory fact and do not continue investigating other hypotheses.

## `INCONCLUSIVE`

The bounded production diagnostic cannot establish the accounting relationship.

Do not start another investigation automatically.

---

# Validation bounds

This is a very small investigation.

Run only:

- the focused diagnostic scenarios required above;
- narrowly necessary existing Level 33 cargo tests;
- `git diff --check` if temporary files are created;
- final worktree/staging verification.

Do not run:

- full solution suite;
- Release build;
- campaign profile;
- protected playback;

unless production source is accidentally changed, in which case STOP rather than treating this as an implementation task.

---

# No unrelated investigation

Do not investigate:

- Level 33 palette;
- Tanker speed;
- projectile speed;
- Pulsars;
- Spikers;
- Flipper program;
- Straight07 behavior except to preserve its existing correction;
- rendering;
- Level 32→33 progression;
- Super Zapper behavior except if directly necessary to count unresolved Fuseball cargo identities.

Do not launch MAME.

Do not inspect screenshots/video.

Do not perform ROM analysis.

---

# Worktree

Continue in:

```
C:\Users\nrnob\source\repos\Tempest-Level33
```

Use the current candidate containing:

- Level 33 implementation;
- Straight07 correction;
- Fuseball maximum 5 correction;
- prior release-capacity correction.

Do not restart from `master`.

Do not copy files into the original Tempest worktree.

Nothing staged, committed, or pushed.

---

# Prompt/report preservation

Save this prompt as:

`AI-Logs/Prompts/2026-12-04-level33-fuseball-population-accounting-investigation-prompt.md`

Create:

`AI-Logs/Reports/2026-12-04-level33-fuseball-population-accounting-investigation-report.md`

The report must contain:

1. Manual behavior defect.
2. Neal's unproven theory.
3. Exact population categories used.
4. Scenario A result.
5. Scenario B result.
6. Scenario C result if reached.
7. Effective Fuseball availability calculation.
8. Whether latent cargo reserves capacity.
9. Whether direct admission can consume latent cargo capacity.
10. Whether the release-time clamp suppresses existing cargo identities.
11. Earliest causal divergence.
12. Theory disposition.
13. Narrow recommended correction surface if theory is confirmed.
14. Confirmation no production behavior changed.
15. Final worktree/staging state.

---

# Completion criteria

Complete only when:

- latent Fuseball cargo accounting is explicitly measured;
- post-Tanker direct Fuseball admission behavior is established;
- total unresolved Fuseball identity count is compared with MaximumFuseballs = 5;
- release-time capacity behavior is established if relevant;
- theory is classified;
- no production source change remains;
- no permanent behavioral fix is implemented;
- nothing is staged, committed, or pushed.

Then STOP.

TEMPEST-END-LEVEL33-FUSEBALL-POPULATION-ACCOUNTING-INVESTIGATION-20261204
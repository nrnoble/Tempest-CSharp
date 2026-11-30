# Combined Levels 25–27 ROM/Configuration Investigation and Batch-Viability Assessment

## FAIL-CLOSED COMPLETION-TOKEN CHECK

Read the entire task before project action.

Verify exactly one complete standalone `TEMPEST-END-` token exists.

If the check fails, STOP before project action.

---

# Task

Perform one combined read-only ROM/configuration investigation for displayed Levels 25, 26, and 27.

Do not implement any of these levels.

The primary objective is twofold:

1. independently establish the complete implementation-ready configuration for each of Levels 25, 26, and 27;
2. determine whether implementing all three levels in one bounded milestone would be safer and more efficient than implementing them individually.

**Stability is the highest priority.**

A combined investigation does not imply combined implementation.

If implementing one level at a time is safer, recommend that.

Current production authority:

```
Levels 1–24: accepted production
Level 24: terminal
Levels 25+: unsupported
```

Levels 1–24 are frozen.

---

# Experiment boundary

This experiment covers only:

```
Level 25
Level 26
Level 27
```

Do not investigate Level 28 or later.

Do not extrapolate the three-level result into authorization to batch Levels 28–32.

Even if this experiment succeeds, future batching decisions remain separate decisions.

Do not investigate Level 33.

Neal expects significant game changes beginning at Level 33, so no batching assumption from Levels 25–27 may be carried across that boundary.

---

# Standard new-level workflow still applies

Use the permanent standard milestone workflow and Enemy Composition Verification policy.

The fact that three levels are being investigated together does not weaken the evidence requirements for any individual level.

Produce three independently understandable configuration results:

```
Level 25
Level 26
Level 27
```

Each must be capable of standing alone as implementation authority.

Do not derive Level 26 from Level 25 or Level 27 from Level 26 merely because their ROM values appear similar.

Use the active ROM rows for each effective level independently.

Adjacent-level comparison may be used to verify table-range interpretation.

---

# Fundamental behavior boundary

Do not re-investigate accepted game fundamentals.

Treat accepted architecture as authority for:

- Flippers;
- Tankers;
- Tanker cargo lifecycle;
- Spikers and persistent Spikes;
- Pulsars;
- Fuseballs;
- Eggs/admission;
- firing;
- player/enemy shots;
- collision;
- identity/ledger;
- death/reconstruction;
- completion;
- Super Zapper;
- rim lifecycle;
- rendering/presentation;
- Approach/transition;
- deterministic recording/playback.

Neal will explicitly identify genuinely new behavior.

Do not infer new behavior from:

- different parameter values;
- different speeds;
- different species counts;
- different cargo;
- different movement programs;
- descriptive language.

If ROM evidence independently establishes a genuinely unrepresented mechanism, identify it explicitly.

Do not automatically investigate it further within this combined task unless necessary to determine batch viability.

---

# Per-level required result

For **each** of Levels 25, 26, and 27 independently establish:

## Identity

- displayed level;
- progression index;
- ROM curlevel/effective parameter level;
- cycle-local position.

## Presentation

- canonical shape;
- first-cycle owner;
- ROM shape row;
- board;
- palette/cycle;
- confirmation that accepted canonical presentation can be reused without per-displayed-level calibration.

## Wave/accounting

- ordinary original supply;
- physical enemy envelope;
- Egg/admission configuration;
- starting Spike/hazard state.

## Enemy Composition Verification

For every species:

- eligibility;
- minimum;
- maximum;
- selector semantics;
- ordinary versus cargo identity source;
- fixed/variable composition classification.

## Tanker cargo

Use established cargo semantics:

```
$01 → homogeneous pair of Flippers
$02 → homogeneous pair of Pulsars
$03 → homogeneous pair of Fuseballs
```

For each level identify the actual ROM-selected cargo vector/group.

If a level selects `$02` or `$03`, determine only whether the accepted C# Tanker cargo architecture can instantiate the already accepted Pulsar or Fuseball actor as cargo.

Do not re-investigate cargo fundamentals.

## Movement/configuration

For each eligible species identify:

- existing movement-program selection;
- raw speed input;
- accepted host translation seam;
- level-specific thresholds;
- pulse/flip values;
- Fuseball flags/probability where applicable.

If an existing semantic strategy applies, identify it and stop.

## Firing

For each level determine:

- holdoff;
- active shot capacity;
- enemy-shot speed;
- species firing enablement/disablement.

Use accepted firing architecture.

## Campaign boundary

For each level determine the required configuration for:

- direct startup;
- natural progression from the prior level;
- future terminal boundary if implemented individually.

Do not implement progression.

---

# Three-level table-range cross-check

One benefit of investigating three adjacent levels together is verifying ROM range/step interpretation.

For every stepped or inclusive ROM table used by these levels:

- calculate the active row/value separately for 25, 26, and 27;
- compare adjacent values;
- identify range transitions;
- verify that no value was accidentally carried from the preceding level.

Use this specifically to reduce mistakes like earlier table-range interpretation errors.

Do not reopen frozen Levels 1–24 merely because the new three-level trace provides adjacent range context.

If it exposes a possible earlier discrepancy:

- record it;
- classify it as frozen earlier-level evidence;
- do not change the earlier level;
- do not let it block Levels 25–27 unless the new implementation actually depends on resolving it.

---

# Canonical presentation cross-check

Determine the three canonical repeated shapes independently.

For each:

```
Level 25 → canonical owner ?
Level 26 → canonical owner ?
Level 27 → canonical owner ?
```

Confirm that the existing production-output repeated-shape safeguard will automatically enroll each pair once supported.

No independent X/Y/scale/projection/calibration work is authorized.

Any level that appears to require such tuning is a batch-viability warning and must be investigated as an architectural conflict rather than accepted as normal.

---

# Batch-implementation viability assessment

After completing all three configuration sheets, assess whether implementing Levels 25–27 together is advisable.

Evaluate these criteria.

## Criterion 1 — blockers

For each level:

```
READY
PARTIAL — NON-BLOCKING
BLOCKED
```

Any BLOCKED level prevents a three-level implementation.

## Criterion 2 — accepted architecture reuse

Determine whether all three can be expressed using existing accepted actors/configuration seams.

A new fundamental actor behavior or lifecycle requirement is a strong reason to implement sequentially.

## Criterion 3 — shared-code changes

List every generic/shared production change that would be required beyond adding:

- level configuration;
- wave selection;
- progression metadata;
- presentation metadata;
- tests.

Classify each change by which levels need it.

If one level requires a nontrivial shared architectural change, recommend sequential implementation.

## Criterion 4 — Tanker cargo representability

Determine whether any of Levels 25–27 introduces the first required `$02` Pulsar or `$03` Fuseball cargo into supported production.

If so:

- determine whether this is a narrow generic cargo-type extension;
- assess its regression risk;
- do not implement it.

A new generic cargo representation may justify implementing that level separately.

## Criterion 5 — movement strategy support

Identify whether each selected movement program is already represented.

Any new movement strategy is a reason against combined implementation unless it is trivial configuration of existing semantics.

## Criterion 6 — presentation

All three must resolve automatically through existing canonical presentation.

Any presentation exception makes combined implementation inadvisable.

## Criterion 7 — validation separability

Determine whether implementation can be gated:

```
Level 25 candidate
→ validate

Level 26 candidate
→ validate 25–26

Level 27 candidate
→ validate 25–27
```

without requiring all three levels to exist before any one can be validated.

If not separable, recommend sequential implementation.

## Criterion 8 — rollback separability

A Level 27 failure must be removable without destabilizing an otherwise valid Level 25 or 26.

If the proposed architecture would tightly couple all three, recommend sequential implementation.

---

# Batch-risk classification

Rate:

- Level 25 implementation risk;
- Level 26 implementation risk;
- Level 27 implementation risk;
- combined implementation risk.

Use:

```
LOW
MEDIUM
HIGH
```

Explain each briefly.

Do not average the risks together.

---

# Implementation model if batching is viable

If all three levels are independently ready and combined risk is LOW, recommend a staged single-milestone implementation:

```
Phase A
Implement Level 25
→ Level 25 focused gate
→ STOP on failure

Phase B
Implement Level 26
→ Level 25–26 focused gate
→ STOP on failure

Phase C
Implement Level 27
→ Level 25–27 focused gate
→ STOP on failure

Then:
frozen Levels 1–24
campaign profile
recordings
repeated-shape production safeguards
full suite
Release
manual handoff
```

Level 26 implementation must not begin if Level 25's implementation gate fails.

Level 27 must not begin if Level 26's gate fails.

Do not use one large code change followed by validation at the end.

---

# Manual acceptance model

Even if implemented in one milestone, manual acceptance remains **per level**.

Future manual handoff should support:

```
direct Level 25
Level 24→25

direct Level 26
Level 25→26

direct Level 27
Level 26→27
```

Neal may:

- accept all three;
- accept only a prefix;
- reject one level independently.

Do not treat combined implementation as combined manual acceptance.

---

# Closeout model

If all three later pass manual acceptance, a combined closeout may be recommended.

If only a prefix passes, the implementation must be separable enough to close the accepted prefix without preserving an unstable later candidate.

Assess whether that is practical before recommending batching.

---

# Stability-over-speed rule

This experiment is intended to improve efficiency **without sacrificing the stability achieved through Level 24**.

If there is meaningful doubt between:

```
implement three together
```

and:

```
implement individually
```

recommend individual implementation.

Time/credit savings are secondary to:

- regression avoidance;
- readable source;
- diagnostic clarity;
- manual acceptance;
- clean rollback boundaries.

---

# Final recommendation

End with exactly one:

## `IMPLEMENT LEVELS 25–27 TOGETHER`

Use only if:

- all three are implementation-ready;
- combined risk is LOW;
- no meaningful new shared architecture is required;
- validation and rollback are separable.

## `IMPLEMENT SEQUENTIALLY`

Use if all three are ready but combined implementation materially increases risk.

## `IMPLEMENT READY SUBSET ONLY`

Identify exact ready prefix/subset.

## `BOUNDED FOLLOW-UP INVESTIGATION REQUIRED`

Identify only the specific blocker and affected level.

Do not automatically schedule implementation.

---

# Process experiment assessment

Explicitly answer:

1. Did combined investigation improve consistency of ROM table interpretation?
2. Did investigating three levels cause scope drift?
3. Did VSC re-investigate accepted fundamentals?
4. Were the three level configurations still independently understandable?
5. Did combined investigation expose cross-level patterns useful for implementation?
6. Did it create coupling that would make debugging harder?
7. Should this three-level investigation model be considered again for Levels 28–30 if the eventual implementation succeeds?

Do **not** recommend batching Levels 31–32 or crossing Level 32 as part of this report.

Any later batch remains a separate decision.

---

# Required AI artifacts

Use standard naming with slug:

`levels25-27-rom-configuration-batch-assessment`

Do not modify production, tests, recordings, profile, or durable documentation.

Do not stage, commit, or push.

TEMPEST-END-LEVELS25-27-ROM-CONFIGURATION-BATCH-ASSESSMENT-COMPLETE
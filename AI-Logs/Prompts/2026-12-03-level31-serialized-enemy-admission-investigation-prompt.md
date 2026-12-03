# Level 31 Serialized Enemy-Admission Defect Investigation

## FAIL-CLOSED COMPLETION-TOKEN CHECK

Read the entire user-provided task before taking any action.

Before tools, files, commands, tests, instrumentation, or repository actions:

1. Locate the completion token near the end of this task.
2. Verify exactly one complete standalone token beginning with `TEMPEST-END-`.
3. VS Code/agent-generated context after the token does not invalidate it.
4. If exactly one complete token cannot be verified, STOP before project action.

---

# Task

Perform one bounded **read-only production-path investigation** of the severe Level 31 enemy admission/selection defect observed during Neal's manual testing.

Do not modify production.

Do not implement a correction.

Do not modify permanent tests.

Temporary diagnostic instrumentation/tests are permitted only when necessary to reproduce and trace the defect; remove them before completion.

Do not run MAME.

Do not investigate Flipper movement.

Do not investigate Pulsar or Fuseball fundamentals.

Do not investigate Tanker/projectile speed.

Do not change the manually verified Level 31 species caps.

The objective is:

> Explain why Level 31 production admits almost the entire playable wave as one Spiker at a time, while other configured enemy species remain absent until very late, and identify the first production selector/admission/ledger divergence responsible for that behavior.

---

# Manual failure — primary authority

Neal's Level 31 manual play test failed severely.

Observed behavior:

```
Level 31 starts.

Only one Spiker appears at a time.

Neal destroys that Spiker.

Another single Spiker appears.

This continues repeatedly.

The level can continue for a very long time while Spikers are destroyed one by one.

Near the end of this sequence, the final visible Spiker is followed by a Tanker.

Neal destroys the Tanker.

The Tanker releases two Flippers normally.
```

The overall Level 31 admission/selection behavior is highly abnormal.

This is the failure to reproduce through production state.

---

# Important observational distinction

Do not assume the final visible Spiker literally transformed into a Tanker.

Determine which occurred:

## Possibility A

```
Spiker identity
→ conversion/spawn
→ Tanker
```

or:

## Possibility B

```
final Spiker resolves
→ admission system selects next unresolved obligation
→ Tanker enters normally afterward
```

These are visually similar but semantically different.

Use production state to establish the actual transition.

Do not infer conversion from visual sequence.

---

# Accepted Level 31 configuration constraints

Preserve these current inputs during investigation:

```
MaximumPulsars   = 4
MaximumFuseballs = 1
```

Neal manually verified both with MAME.

Do not reopen them.

The current candidate also contains Level 31 species limits/configuration that must be inspected as implemented, but this task must not change them.

---

# Current Level 31 candidate status

Manual acceptance:

`FAIL`

Blocking issue:

`SERIALIZED / INCORRECT ENEMY ADMISSION`

Do not commit or push Level 31.

Level 32 remains unsupported.

Levels 1–30 remain frozen.

---

# Separate speed observation

Neal also reports from MAME:

> Enemy climb speed appears effectively consistent across Levels 17–32 from level to level.

The current Level 31 candidate's Flipper/Tanker host-speed translation may therefore be suspect.

However:

**Speed is out of scope for this investigation.**

Do not:

- change Level 31 speed;
- investigate ROM speed conversion;
- run MAME speed measurements;
- mix speed correction with admission diagnosis.

Record the speed translation as a separate follow-up concern only.

First explain the admission defect.

---

# Immediate authority

Read completely:

`AI-Logs/Reports/2026-12-02-bounded-level31-implementation-report.md`

Read current relevant sections of:

`TEMPEST-BEHAVIOR-SPEC.md`

`TEMPEST-DEVELOPMENT-NOTES.md`

Compare current production source for:

```
Level 30
versus
Level 31
```

Use Level 30 as the immediate accepted A/B control.

Do not use stale Level 31 assumptions merely because the implementation report described them as configuration evidence.

Manual gameplay has proven the candidate behavior is wrong.

---

# Why Level 30 is the control

Level 30 is:

- immediately preceding;
- manually accepted;
- current production;
- built on the same established enemy fundamentals;
- using the same general selector/admission/ledger architecture.

Therefore compare Level 30 and Level 31 at the production lifecycle level.

Do not compare every prior level.

Use an earlier level only if Level 30 alone cannot expose the divergence.

---

# First objective — reproduce the defect headlessly

Build or use a bounded diagnostic that runs real Level 31 production state without manual gameplay.

Reproduce:

```
admit enemy
→ observe species/identity
→ destroy/resolve enemy through production-compatible test seam
→ allow next admission
→ repeat
```

The diagnostic must establish whether Level 31 really produces:

```
Spiker
Spiker
Spiker
Spiker
...
```

serially through production.

Do not simulate the result by directly constructing Spikers.

Use the real Level 31 selector/admission path.

---

# Bounded reproduction rule

Do not automatically destroy all 31 obligations.

Stop the reproduction as soon as either:

1. the repeated single-Spiker pattern is clearly established and the causal state can be traced; or
2. enough state has been captured to explain why non-Spiker species are blocked.

A short sequence is preferable.

Only continue through the full late Tanker event if needed to distinguish:

```
Spiker→Tanker conversion
```

from:

```
next normal Tanker admission.
```

---

# A/B production lifecycle comparison

Run equivalent Level 30 and Level 31 scenarios.

For each relevant admission cycle capture:

```
displayed/effective level

ordinary supply remaining

unresolved obligations by identity/type

active actor count

physical enemy slots free/occupied

reserve/admission state

current Egg/admission candidate

selector candidate set

species minima

species maxima

current active/per-species counts

eligibility result for:
- Flipper
- Tanker
- Spiker
- Pulsar
- Fuseball

selected species

selected identity

reason rejected species were rejected

post-admission ledger state
```

Do not collect fields unrelated to the admission decision.

---

# Startup comparison

Compare Level 30 and Level 31 beginning from equivalent direct-start production initialization.

Answer:

1. What unresolved enemy obligations exist at startup?
2. Are minimum obligations preallocated by species?
3. Which species are immediately eligible?
4. How many physical actor slots are free?
5. Why is the first Level 31 admitted species a Spiker?
6. Does Level 31 intentionally begin with only one active actor?
7. If yes, which policy dictates that?
8. If no, what blocks additional admission?

Identify the first state where Level 31 diverges from normal Level 30 concurrency.

---

# Concurrency question

The manual symptom strongly suggests serialization.

Explicitly determine:

> Does Level 31 production incorrectly behave as though only one enemy actor may be active/admitted at a time?

Inspect:

- physical-slot capacity;
- active-count gates;
- admission timer/gate;
- pending identity state;
- species-specific maxima;
- global admission throttles.

Do not assume the answer is yes.

Report the actual gate.

---

# Selector question

Determine whether the Level 31 selector repeatedly chooses Spiker because:

- only Spiker is considered eligible;
- other species are incorrectly excluded;
- candidate ordering always resolves to Spiker;
- a species minimum remains incorrectly unsatisfied;
- a selector index/configuration field is wrong;
- the selected obligation is being recycled;
- another concrete mechanism exists.

Do not diagnose from the visible species sequence alone.

Capture the selector inputs and output.

---

# Spiker minimum/maximum semantics

Current Level 31 configuration includes a Spiker bound of 1–1.

Determine exactly how production interprets:

```
minimum = 1
maximum = 1
```

Check whether some Level 31 code incorrectly treats this as:

```
keep admitting Spikers sequentially forever
```

rather than:

```
allow at most one unresolved/active Spiker under the intended semantics
```

Do not change the semantics.

Determine what production actually does.

---

# Species obligation accounting

Track identity/obligation state across several repeated Spiker destructions.

For each destroyed Spiker determine:

```
was its identity terminal?

was a new identity allocated?

was the same unresolved identity reused?

did ordinary supply decrease?

did another species obligation become eligible?

did the Spiker minimum reset?

did a species count incorrectly return to zero and trigger another required Spiker?
```

This may be the key distinction.

---

# Physical-slot question

Current Level 31 physical enemy envelope is 7.

Prove whether production:

- can allocate multiple Level 31 actors;
- believes only one slot is available;
- has six slots reserved/blocked;
- or simply chooses not to fill available slots.

If the physical-slot system is healthy:

state that explicitly and continue to the selector/admission gate.

---

# Egg/admission question

Determine whether Level 31:

- maintains multiple waiting Eggs;
- creates only one Egg at a time;
- blocks Egg hatching until the active Spiker dies;
- repeatedly gives the next Egg a Spiker identity;
- has another admission serialization condition.

Do not infer Egg species from visual appearance.

Track internal identity/type.

---

# Tanker appearance near the end

If needed, continue the bounded diagnostic until the first Tanker associated with the manual late-wave observation appears.

Determine:

```
Did the last Spiker:
convert into Tanker?

OR

Did the last Spiker resolve,
then a separate Tanker obligation become eligible/admitted?
```

Capture:

- Spiker identity before destruction;
- terminal/resolved state;
- Tanker identity after appearance;
- allocator/admission path;
- any conversion flag/path;
- Tanker cargo identities.

---

# Tanker cargo

The Tanker releasing two Flippers during manual play indicates the cargo path still works.

Confirm only enough to state:

```
Tanker owns two Flipper cargo identities
→ normal Tanker destruction/release
→ two Flippers
```

Do not investigate Flipper movement.

Do not change cargo.

This evidence is useful only for separating:

```
admission problem
```

from:

```
cargo problem.
```

---

# First-divergence rule

The investigation must identify:

> The earliest production state or branch where Level 31 differs from accepted Level 30 in a way that explains the serialized Spiker behavior.

Prefer the first causal divergence over documenting every downstream symptom.

Examples of acceptable conclusions:

```
Level 31 reads wrong selector candidate data

Level 31 repeatedly resets Spiker-minimum satisfaction

Level 31 uses wrong global active-enemy limit

Level 31 admission timer never opens while actor active

Level 31 ordinary obligation state is initialized incorrectly

Level 31 species counts exclude active identities incorrectly
```

These are examples only.

Do not assume any of them.

---

# Configuration indexing audit

Because Level 31 introduced a substantially different candidate configuration, verify narrowly:

```
DisplayedLevel
EffectiveGameplayParameterLevel
ProgressionIndex
BoardIndex
```

at the selector/admission consumer.

Determine whether any selector uses the wrong index/domain.

Do not audit unrelated indexing throughout the game.

---

# No fundamental behavior research

Do not investigate:

- how Spikers fundamentally behave;
- Spiker retreat;
- Spiker projectile behavior;
- Tanker fundamentals;
- Flipper fundamentals;
- Pulsar fundamentals;
- Fuseball fundamentals.

Those are accepted.

This task is about **which identities/species enter the tube and why**.

---

# No speed research

Do not inspect:

- `crack_speed`;
- MAME speed;
- ROM movement speed tables beyond reading a currently selected configuration value if needed to understand the selector;
- Level 17–32 speed translation.

Record:

`LEVEL 31 SPEED TRANSLATION — SEPARATE FOLLOW-UP CONCERN`

if still relevant after admission diagnosis.

Do not fix it.

---

# No MAME runtime debugging

Do not launch MAME.

Neal's manual observation is sufficient to establish the production discrepancy.

Use C# headless/production state for diagnosis.

---

# Read-only correction readiness

Do not implement the fix.

End with one:

## `LEVEL 31 ADMISSION DEFECT CAUSE IDENTIFIED — READY FOR BOUNDED CORRECTION`

State:

- first divergence;
- affected seam;
- expected correction surface;
- regression risk.

## `LEVEL 31 ADMISSION DEFECT NARROWED`

State one exact remaining question.

## `LEVEL 31 MANUAL DEFECT NOT REPRODUCED HEADLESSLY`

Explain the automation/manual discrepancy.

## `LEVEL 31 ADMISSION DEFECT INCONCLUSIVE`

Do not start another investigation automatically.

---

# Required A/B table

Include a concise comparison:

```
Stage
Level 30 accepted
Level 31 candidate
First meaningful difference?
```

At minimum:

- startup ledger;
- species eligibility;
- first selector result;
- active-count/concurrency state;
- first destruction;
- next admission;
- repeated Spiker state;
- Tanker transition if required.

---

# Temporary diagnostics

Temporary diagnostic code/tests are allowed only if necessary.

Requirements:

- clearly diagnostic;
- bounded;
- use production paths;
- removed before completion;
- no permanent behavioral expectation added from an unaccepted Level 31 defect.

A test may remain only if it expresses a neutral diagnostic invariant already accepted by architecture and does not encode the broken behavior as correct.

---

# Validation

Because this is read-only investigation:

Run only what is necessary to prove the diagnostic.

At minimum:

- focused diagnostic reproduction;
- equivalent Level 30 control;
- `git diff --check`;
- verify no production/test changes remain at completion.

Do not run the entire full suite unless required by unavoidable diagnostic edits.

Do not build Release merely for an investigation unless source diagnostics require compilation.

Do not waste credits validating unchanged production broadly.

---

# PROCESS AUDIT

Create:

`AI-Logs/Process Audits/2026-12-02-level31-admission-defect-process-audit.md`

or actual execution date.

Keep it factual and concise.

Audit:

```
Level 30 used as bounded comparator?
YES / NO

Manual one-Spiker symptom reproduced?
YES / NO

First production divergence identified?
YES / NO

Full 31-enemy wave unnecessarily simulated?
YES / NO

Flipper behavior re-investigated?
YES / NO

Pulsar/Fuseball fundamentals re-investigated?
YES / NO

Speed issue mixed into admission diagnosis?
YES / NO

MAME debugging performed?
YES / NO

Stale Level 31 assumptions defended despite manual failure?
YES / NO

Scope drift?
YES / NO
```

Any attempt to defend candidate behavior solely because it matches an earlier configuration interpretation:

`STALE AUTHORITY REINTRODUCED`

Any behavior re-investigation outside admission:

`SCOPE DRIFT`

---

# Process Audit summary

End with:

```
Knowledge reuse effectiveness:
GOOD / MIXED / POOR

Manual failure treated as authoritative discrepancy:
YES / NO

First divergence found:
YES / NO

Redundant rediscovery:
YES / NO

Stale authority reintroduced:
YES / NO

Admission/speed scopes kept separate:
YES / NO

MAME debugging performed:
YES / NO

Scope drift:
YES / NO

Primary objective maintained:
YES / NO
```

Do not create Session Thoughts.

---

# Required artifacts

Use slug:

`level31-serialized-enemy-admission-investigation`

Create:

- investigation prompt artifact;
- investigation report;
- Process Audit.

Report must include:

- manual symptom;
- Level 30 comparator rationale;
- reproduction sequence;
- Level 30/31 A/B table;
- startup state;
- selector inputs/outputs;
- concurrency state;
- identity/obligation changes across destruction;
- exact reason repeated Spikers occur;
- exact final-Spiker→Tanker relationship;
- cargo-path disposition;
- first causal divergence;
- correction-readiness result;
- separate Level 31 speed concern;
- confirmation no implementation occurred.

---

# Stop conditions

STOP rather than broaden if:

- manual behavior cannot be reproduced through production paths;
- identifying first divergence requires redesigning diagnostics broadly;
- task starts changing configuration;
- speed investigation begins;
- actor fundamentals are reopened;
- Level 30 accepted behavior would need modification.

Do not compensate with speculation.

---

# Completion criteria

Complete only when:

- Level 31 serialized-Spiker behavior is reproduced or explicitly not reproduced;
- equivalent Level 30 control is established;
- selector/admission/ledger state is compared;
- concurrency state is understood;
- repeated Spiker identities/obligations are traced;
- late Tanker transition is classified if necessary;
- first causal divergence is identified or one exact blocker remains;
- Level 31 speed issue remains separate;
- MaximumPulsars = 4 remains untouched;
- MaximumFuseballs = 1 remains untouched;
- no MAME runtime debugging occurs;
- no production/test changes remain;
- `git diff --check` passes;
- Process Audit exists;
- nothing is staged/committed/pushed.

Then STOP.

TEMPEST-END-LEVEL31-SERIALIZED-ENEMY-ADMISSION-INVESTIGATION-COMPLETE
READ THIS ENTIRE USER-PROVIDED TASK BEFORE TAKING ANY ACTION.

Before using tools, reading project files, running commands, changing files, or performing repository actions:

1. Locate the completion token near the end of this user-provided task.
2. Verify exactly one complete completion token beginning with `TEMPEST-END-` appears on a line by itself.
3. VS Code/agent-generated reminders, tagged-file information, attachment metadata, and other automatically appended context after the user's completion token do not invalidate it.
4. This check exists to detect an incomplete or truncated user task, not appended agent context.
5. If exactly one complete `TEMPEST-END-` token cannot be found, STOP before any project or repository action and explain why.

# Tempest Level 33 final bounded pre-implementation investigation

## TASK CONTEXT

```
TASK TYPE:
READ-ONLY LEVEL INVESTIGATION

ACCEPTED PRODUCTION:
Levels 1–32

CURRENT TERMINAL:
Level 32

TARGET:
Level 33

IMPLEMENTATION AUTHORIZED:
NO

OBJECTIVE:
Resolve only the remaining Level 33 implementation blockers efficiently enough to decide whether Level 33 is ready for a separate implementation milestone.

IMPORTANT:
Several Level 33 facts are already settled by Neal.
Do not spend investigation effort rediscovering them.
```

---

# Settled Level 33 facts

Treat these as controlling Level 33 evidence:

```
MaximumPulsars   = 3
MaximumFuseballs = 2

Spikers:
none

Starting Spikes:
none
```

Evidence classification:

```
ARCADE-OBSERVED / NEAL MANUAL MAME VERIFICATION
```

for Neal's manually verified observations.

The previous read-only VSC investigation independently found the ROM Spiker minima/maxima and starting-Spike row resolving to zero, which is consistent with Neal's direct Level 33 observation.

Do not investigate these facts further.

Do not:

- search the ROM to reconfirm them;
- search MAME to reconfirm them;
- compare neighboring levels to derive them again;
- use Incitti to challenge them;
- expend bounded trace attempts reconciling contradictory historical values.

If incidental source evidence conflicts:

record the conflict briefly and preserve Neal's settled observation.

---

# Required authority

Read completely:

- `.github/copilot-instructions.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-LEVEL33-EXTENSION-SAFETY-GUIDE.md`
- `TEMPEST-ARCHITECTURE-ASSESSMENT.md`
- current Level 33 preliminary investigation findings if present
- `AI-Logs/Reports/2026-12-03-level33-read-only-investigation-revised-report.md`
- current Level 32 final closeout
- current architecture production-adoption report if available in the current production checkout
- current production source relevant to Level 33 seams
- project-local Atari ROM source/disassembly under `Reference/arcade`

Use the latest accepted production `master` state where safely available.

If the current worktree is not on current production `master` and switching would risk unrelated local work:

do not switch destructively.

Use safe read-only Git/source inspection and report the provenance.

Do not let a stale experimental-branch document override subsequently adopted production evidence.

---

# What the previous investigation already established

Do not redo the entire Level 33 investigation.

Treat the following as the starting investigation state unless current authoritative source directly disproves it:

```
Displayed Level:
33

Zero-based progression index:
32

Effective gameplay parameter level:
$21 / displayed 33

Tube:
third 16-level cycle
shape row 0
canonical Level 1 geometry/presentation

Ordinary supply:
33

Flippers:
minimum 0
maximum 5
no ordinary direct Flipper admission

Tankers:
minimum 1
maximum 2

Spikers:
0 / 0
none

Pulsars:
minimum 1
maximum 3

Fuseballs:
minimum 1
maximum 2

Starting Spikes:
none

Shot holdoff:
20

Enemy-shot capacity:
3

Pulsar firing:
disabled

Tanker cargo vector candidate:
[01, 01, 03, 01]

Flipper cargo code:
$01

Fuseball cargo code:
$03

Flipper movement lookup:
$07 / existing Straight07-style semantic seam
```

Do not repeat these traces merely to increase confidence.

Re-open a finding only if current production/source evidence yields a concrete contradiction.

---

# Remaining investigation scope

This task has only FOUR substantive investigation areas:

```
1. Fuseball Tanker cargo integration/lifecycle
2. Third-cycle Level 33 palette data
3. Practical Level 33 Flipper/Tanker host-speed translation
4. Six-active / seven-record C# translation
```

Do not broaden beyond these unless a newly discovered direct dependency makes Level 33 implementation impossible.

---

# AREA 1 — Fuseball Tanker cargo integration

## Objective

Determine whether Level 33 Fuseball cargo requires:

```
A. only a generalized species-typed Tanker cargo/factory integration
   using existing accepted Fuseball and generic identity/lifecycle behavior

OR

B. genuinely new lifecycle behavior that current accepted project semantics
   cannot represent safely without additional arcade evidence.
```

Do not assume B merely because current production cargo code is Flipper-specific.

---

# Existing evidence to preserve

The previous investigation found:

```
Level 33 Tanker cargo vector:
[01, 01, 03, 01]

$01:
two homogeneous Flippers

$03:
two homogeneous Fuseballs
```

The cargo selector:

- uses a randomized starting position;
- scans eligible entries;
- respects species availability;
- can therefore allow different Level 33 Tankers to select different homogeneous cargo pairs.

Latent cargo participates in relevant species availability accounting.

Do not redo this unless current evidence directly contradicts it.

---

# C# cargo architecture comparison

Inspect the accepted production implementation of:

- Tanker-owned cargo state;
- Tanker cargo identity allocation;
- Tanker destruction/release;
- shot destruction;
- Super Zapper handling;
- stillborn cargo;
- player death/reconstruction;
- unresolved cargo re-entry;
- cargo ledger ownership;
- direct Fuseball construction/lifecycle;
- direct Flipper construction/lifecycle.

Answer:

1. Which pieces are truly Flipper-specific?
2. Which pieces are already generic identity/lifecycle mechanisms?
3. Does cargo identity currently encode species?
4. If not, what is the smallest representation change required?
5. Can existing direct Fuseball lifecycle semantics handle a released Fuseball once the correct species actor is materialized?
6. Can generic cargo reconstruction preserve an unresolved Fuseball identity without inventing new Fuseball behavior?
7. Does Super Zapper/stillborn cargo machinery already operate on unresolved identities generically, or is it Flipper-specific?
8. Does scoring depend on the cargo species before materialization?
9. Are any accepted identity-conservation invariants inherently tied to Flippers?

---

# Cargo design principle

Prefer:

```
Tanker cargo owns two typed enemy identities
→ release/materialization chooses the existing actor factory for that species
→ existing species behavior takes over
```

if current accepted architecture naturally supports that model.

Do NOT introduce:

- a new Fuseball behavior engine;
- a Level33FuseballCargo special actor;
- duplicated Fuseball lifecycle;
- Level-33-specific reconstruction branches

unless evidence proves the existing generic lifecycle cannot represent the behavior.

---

# Cargo investigation stopping rule

Perform at most three materially different source traces on any unresolved Fuseball-cargo lifecycle question.

Examples:

1. Tanker cargo allocation/release path.
2. Ledger/death reconstruction/Super-Zapper path.
3. Existing direct Fuseball lifecycle/factory integration.

If these establish a coherent generic translation:

classify it as:

`PROJECT TRANSLATION READY FOR NEAL APPROVAL`

Do not launch MAME.

If they expose a specific semantic behavior that cannot be determined from current accepted C# or ROM evidence:

STOP that sub-path.

Report:

```
ARCADE INVESTIGATION PROPOSED — NEAL DECISION REQUIRED
```

State one exact observation needed.

Do not request broad Level 33 gameplay investigation.

Neal has explicitly stated that manual investigation can be supplied if genuinely needed.

---

# AREA 2 — Third-cycle palette

## Objective

Find the actual Level 33 third-cycle palette data using existing project/reference evidence.

The previous investigation established:

```
Palette cycle:
2 / third 16-level block
```

but did not recover the actual palette bytes/host mapping.

Do not re-investigate the cycle index.

Find only the missing palette data.

---

# Palette search order

Use bounded searches in this order:

1. Current project palette/catalog code.
2. Project-local Atari disassembly and referenced data tables.
3. Checked-in reference documentation/reports.
4. Mark Incitti only as a source-faithful engineering comparison if the Atari data location remains unclear.

Do not search the web.

Do not launch MAME.

Do not inspect screenshots/videos.

---

# Palette result

Use one:

```
LEVEL 33 PALETTE SOURCE VERIFIED
```

with exact source bytes/roles and expected C# mapping;

or:

```
LEVEL 33 PALETTE DATA UNRESOLVED — NEAL INPUT REQUESTED
```

If unresolved after three materially different traces:

STOP palette investigation.

Do not keep searching.

Neal has explicitly stated that palette information can be supplied manually if needed.

---

# AREA 3 — Level 33 practical Flipper/Tanker speed

## Objective

Resolve a practical C# host translation without another expensive speed investigation.

Current source evidence:

```
Raw Level 33 Flipper/Tanker speed:
$94
```

Neal's standing observation:

> No meaningful enemy/Tanker climb-speed change is apparent through the higher levels. If Level 33 changes at all, any increase is likely too slight to determine reliably by manual testing.

This is the practical fidelity target.

---

# Speed investigation boundary

Do NOT:

- launch MAME;
- perform frame/runtime measurement;
- reproduce the Level 20/21 debugger investigation;
- chase perfect fractional arcade speed;
- infer a dramatic host-speed change solely from raw $94.

Perform one bounded comparison of:

```
accepted higher-level host translations
current raw-level relationships
existing project translation conventions
projectile speed = 5
```

Determine whether an existing accepted practical host speed can reasonably be reused.

---

# Speed decision

Use exactly one:

## `EXISTING PRACTICAL HIGH-LEVEL TRANSLATION REUSE JUSTIFIED`

State the value and why it is appropriate.

## `SMALL DIFFERENCE POSSIBLE BUT NOT MANUALLY MATERIAL`

Choose the simplest accepted practical translation consistent with current project policy and identify it as a PROJECT TRANSLATION.

## `MATERIAL SPEED DIFFERENCE ESTABLISHED`

Only use if current source establishes a meaningful difference that should be reflected in C#.

Do not then continue calibrating it.

Report the source result and stop for Neal's decision.

## `SPEED TRANSLATION UNRESOLVED`

If bounded source analysis cannot justify a host value:

STOP speed investigation.

Do not dig deeper.

Report the narrow decision Neal needs to make.

---

# Projectile-lead requirement

Whatever practical translation is recommended must maintain:

```
Enemy projectile speed > Tanker speed
```

with the accepted higher-level projectile translation currently:

```
5 host units/update
```

Do not increase projectile speed merely to preserve lead.

Do not accept a Tanker speed at or above 5 without explicitly stopping for Neal.

---

# AREA 4 — six-active / seven-record translation

## Objective

Resolve the project interpretation needed for implementation without over-investigating arcade internals.

Previous ROM finding:

```
seven addressable enemy records:
indices 0..6

activation gate:
enemies_in + enemies_top >= 6
```

Current accepted C# higher-level selectors commonly use:

```
physical envelope = 7
```

Determine from current accepted architecture/tests whether this is already an intentional project translation separating:

```
addressable physical representation
from
active admission gate
```

or whether Level 33 requires a new explicit admission-envelope value.

---

# Envelope decision

Prefer reusing an existing accepted project translation if Level 33 does not introduce new semantics.

Do not redesign enemy admission architecture.

Do not attempt to reconstruct the entire original arcade memory scheduler.

End with one:

```
EXISTING SEVEN-UNIT PROJECT TRANSLATION REUSED
```

or:

```
LEVEL 33 REQUIRES EXPLICIT ACTIVE-ADMISSION LIMIT
```

or:

```
ENVELOPE TRANSLATION UNRESOLVED — NEAL DECISION REQUIRED
```

If unresolved after bounded comparison with the accepted C# architecture:

STOP.

---

# Settled Level 33 values — do not reopen

Again, do not investigate:

```
MaximumPulsars = 3
MaximumFuseballs = 2
Spikers = none
Starting Spikes = none
```

Do not investigate Level 33 ordinary Spiker behavior.

Do not investigate Spiker speed.

Do not investigate starting Spike height.

Those are no longer open questions.

---

# Do not reopen completed Level 33 investigation areas

Unless a direct contradiction appears, do not repeat:

- displayed/effective level mapping;
- canonical Level 1 tube mapping;
- ordinary supply 33;
- Flipper 0–5 with no ordinary direct admission;
- Tanker 1–2;
- Pulsar minimum 1;
- Fuseball minimum 1;
- shot holdoff 20;
- shot capacity 3;
- Pulsar firing disabled;
- Level 33 Flipper lookup $07;
- no Pulsar Tanker cargo;
- Fuseball cargo code $03;
- basic Level 33 progression seams.

This task is deliberately narrower than the previous investigation.

---

# No implementation

Do not modify:

- `src/`;
- `tests/`;
- production configuration;
- progression;
- palette catalogs;
- Tanker;
- cargo factories;
- ledgers;
- validator rules;
- durable docs.

Do not implement the solution while investigating it.

This task determines implementation readiness only.

---

# No MAME unless Neal separately authorizes it

Do not launch MAME.

Do not inspect recordings.

Do not analyze screenshots/video.

If a remaining cargo question genuinely needs arcade observation:

report the exact narrow question and STOP that sub-path.

Neal will decide whether to supply the observation manually.

---

# Architecture observation

Because Level 33 is the first future level under the adopted post-Level-32 architecture, include a short observational section:

```
POST-ARCHITECTURE EXTENSION EFFECTIVENESS
```

Evaluate:

- Did the capability inventory make relevant dependencies easier to locate?
- Did the extension-safety guide prevent assumptions from neighboring levels?
- Did the validator/capability architecture identify likely missing integration seams?
- Which Level 33 responsibilities remain difficult to reason about?
- Is current architecture noticeably clearer for Level 33 than the pre-architecture Levels 27–32 workflow?

Do not force a favorable conclusion.

---

# Required report

Create:

`AI-Logs/Reports/2026-12-03-level33-final-preimplementation-investigation-report.md`

Save this prompt as:

`AI-Logs/Prompts/2026-12-03-level33-final-preimplementation-investigation-prompt.md`

The report must include:

1. Executive disposition.
2. Settled Neal-verified facts.
3. Fuseball cargo integration findings.
4. Whether a generic typed-cargo PROJECT TRANSLATION is implementation-ready.
5. Exact unresolved cargo behavior, if any.
6. Palette source/result.
7. Practical speed decision.
8. Envelope translation decision.
9. Any arcade observation proposed for Neal.
10. Exact C# seams a later implementation would need.
11. Required focused tests.
12. Post-architecture extension-effectiveness observation.
13. Commands/searches and explicit bounds.
14. Final repository state.
15. Final implementation-readiness decision.

---

# Implementation readiness

Use:

## `LEVEL 33 READY FOR IMPLEMENTATION PROMPT`

only if:

- Fuseball cargo integration has either source-backed behavior or an explicit bounded PROJECT TRANSLATION ready for Neal approval;
- palette is resolved or Neal input is clearly the only remaining presentation datum;
- practical speed translation is resolved without deeper investigation;
- envelope semantics have a bounded project interpretation;
- no other critical Level 33 behavior remains unresolved.

Palette alone may be treated as a narrow Neal-input item rather than reopening the entire investigation.

Do not block readiness merely because exact speed differences below manual perceptibility remain unknown.

## `LEVEL 33 NOT READY`

only if a gameplay/lifecycle decision remains unresolved enough that implementation would require guessing.

---

# Final response

Report:

- disposition;
- cargo result;
- palette result;
- speed result;
- envelope result;
- exact remaining Neal input if needed;
- whether implementation can proceed after that input;
- architecture-effectiveness observation;
- confirmation no production code/tests changed;
- confirmation nothing was staged/committed/pushed.

Do not provide the implementation prompt yet.

TEMPEST-END-LEVEL33-FINAL-PREIMPLEMENTATION-INVESTIGATION-20261203
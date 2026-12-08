# Tempest Levels 97–99 Narrow ROM Identity and Endgame-Selection Reconciliation

## FAIL-CLOSED COMPLETION-TOKEN CHECK

Read this entire substantive task before any project or repository action.

Verify exactly one valid standalone `TEMPEST-END-...` completion token appears on a line by itself, consistent with the current `.github/copilot-instructions.md`.

If the check fails, STOP before any repository/project action.

Read and follow the current local `.github/copilot-instructions.md` before beginning.

# Task class

**BOUNDED READ-ONLY RECONCILIATION INVESTIGATION.**

Do not implement Levels 81–99.

Do not modify production source, tests, configuration, rendering, or durable accepted documentation.

Only the required paired AI-Logs prompt/report may be created.

Do not stage, commit, or push.

Do not launch Tempest or MAME.

# Objective

Resolve, as far as existing local ROM/disassembly evidence permits, the two remaining blockers identified by:

`AI-Logs/Reports/2026-12-07-level81-99-final-rom-configuration-speed-endgame-investigation-report.md`

This task has only two primary objectives:

1. Reconcile Levels 97–98 displayed identity, tube reuse, and effective gameplay/configuration identity.
2. Reconcile Level 99's underlying random selection pool and repeat semantics.

Do not repeat the established Levels 81–96 supply/configuration/speed investigation.

Do not investigate new speed/timing translations.

Do not fix the deferred Levels 65–80 Flipper/Pulsar timing issues.

# Freshness and authority

Before relying on prior AI-Logs, apply the current project freshness/supersedence rules.

Treat the preceding Levels 81–99 investigation as current evidence unless later local evidence supersedes a specific finding.

Primary arcade-behavior authority order remains the one established by current project instructions.

# Neal's supplied observations

Treat these as **ARCADE-OBSERVED / SUPPLIED BY NEAL**, at the stated level of specificity:

- Level 97 appears to repeat Level 81.
- Level 98 appears to repeat Level 82.
- Level 99 keeps the displayed level counter at 99.
- Level 99 repeatedly selects underlying playable content.
- Neal's current understanding is that Level 99 selects from the Level 81–96 family.
- Completing a Level 99 wave results in another displayed Level 99 wave until no Blasters/lives remain.

The previous static ROM investigation found an apparent conflict: the interpreted random effective-level formula appeared capable of selecting a wider 65–96 effective range.

This task exists to resolve or tightly isolate that contradiction, not to silently choose one side.

# Important MAME/save-state context

Neal has previously observed later levels using MAME save states.

Neal recognizes that repeatedly loading the same saved state may also restore relevant random/game state and therefore may repeatedly reproduce the same selection pattern.

For future manual verification, Neal intends to avoid loading those saved states and instead play naturally from the arcade game's highest preset starting level, Level 81, through Levels 97–99.

Because reaching Levels 97–99 this way requires substantial manual play, **do not make new manual MAME observation a prerequisite for completing this bounded ROM reconciliation**.

First exhaust the specific local ROM/control-flow evidence authorized below.

If ambiguity remains, provide Neal with the smallest useful set of observations to collect during a fresh no-save-state 81→99 run.

Do not infer that save states definitely explain any existing discrepancy. Treat their potential RNG/state preservation effect as a reason to prefer fresh-run evidence, not as established root cause.

# Scope A: displayed versus internal/effective level semantics

Trace the narrow late-game level-state path sufficiently to distinguish:

- displayed player level;
- `curlevel`;
- effective parameter-table level;
- canonical tube/shape index;
- palette cycle/index where relevant;
- any separately remapped/randomized underlying level identity.

Identify which quantity each relevant boundary compares.

In particular, reconcile the meaning of constants and boundaries around:

- decimal/displayed 97;
- decimal/displayed 98;
- decimal/displayed 99;
- hexadecimal `$61`;
- hexadecimal `$62`;
- hexadecimal `$63`.

Do not assume that an internal/effective `$62` means displayed Level 98 without tracing the increment/mapping order.

Produce a compact identity table for displayed Levels 96, 97, 98, and 99 containing every relevant internal/effective identity established by the ROM path.

# Scope B: recover `lev_remap` sufficiently for 97–98

The previous report identified `get_tube_no` and `lev_remap` but did not recover the actual remap table from the inspected decoded text.

Locate and recover the relevant `lev_remap` values from the existing authorized project-local evidence if possible.

Use bounded methods only.

Allowed evidence:

- project-local disassembly;
- existing checked-in reference source;
- protected raw ROM only if current project instructions permit a **bounded raw-ROM verification genuinely required to resolve this blocker**.

If bounded raw-ROM verification becomes necessary:

- read only the exact bytes/range required for this question;
- do not modify, copy, normalize, hash broadly, enumerate unrelated ROM contents, or perform open-ended ROM exploration;
- document exactly why decoded disassembly was insufficient and exactly what was inspected.

Determine whether the ROM-backed tube mapping supports:

- displayed 97 → canonical Level 81 tube/shape;
- displayed 98 → canonical Level 82 tube/shape.

If the mapping differs, state the exact recovered mapping.

# Scope C: 97–98 complete gameplay/configuration identity

Tube/shape reuse alone is not enough.

Determine which parameter/configuration identity displayed 97 and 98 actually use for:

- supply;
- composition/eligibility/min/max;
- Tanker cargo/selection family where established;
- Tanker/Flipper raw speed family;
- Fuseball speed relationship;
- Pulsar movement/timing raw parameters;
- Spiker speed;
- enemy/Tanker projectile raw speed;
- shot holdoff/capacity;
- palette/presentation cycle where the mechanism is directly relevant.

Goal: answer one precise question for each:

### Displayed Level 97

Does Level 97 completely reuse effective Level 81 gameplay/configuration semantics, or only its tube/shape?

### Displayed Level 98

Does Level 98 completely reuse effective Level 82 gameplay/configuration semantics, or only its tube/shape?

Use:

- `VERIFIED COMPLETE REUSE`
- `PARTIAL REUSE`
- `CONFLICT`
- `UNKNOWN`

for each result.

If PARTIAL, list exactly which fields reuse and which differ.

# Scope D: Level 99 displayed-level freeze

Trace the terminal progression branch around the wave-completion path sufficiently to establish:

- when normal displayed-level increment stops;
- whether displayed level remains 99 after each completed Level 99 wave;
- whether `curlevel` remains 99 or is temporarily/boundedly repurposed;
- which state triggers setup for the next Level 99 wave.

Explicitly distinguish display identity from underlying randomized configuration identity.

# Scope E: Level 99 effective parameter-selection pool

This is the highest-priority blocker.

Re-evaluate the previous interpretation of:

`(POKEY2_random & $1F) | $40`

plus the subsequent increment/setup behavior.

Do not repeat the prior interpretation mechanically.

Trace:

1. value before mask/OR;
2. value immediately after mask/OR;
3. increment timing;
4. whether the result is later remapped/clamped/transformed;
5. which table consumers receive the result;
6. whether arithmetic wraps or aliases in any relevant consumer;
7. whether the full numerical 65–96 range is actually eligible;
8. whether another control path reduces the effective playable/configuration pool to 81–96.

Produce an explicit set/range of possible effective parameter identities.

Then classify the Level 99 parameter-selection pool as one of:

- `VERIFIED 81–96`
- `VERIFIED 65–96`
- `VERIFIED OTHER` with exact range/set
- `UNRESOLVED`

Do not choose 81–96 merely to match Neal's observation.

Do not choose 65–96 merely because the prior static interpretation produced that arithmetic range.

# Scope F: Level 99 tube/shape selection versus parameter selection

The previous investigation also identified POKEY1-driven `get_tube_no` behavior.

Determine whether Level 99 has **two distinct random selections**:

1. underlying gameplay/parameter effective identity;
2. canonical tube/shape selection;

or whether these are coupled through another mapping.

Trace enough to determine:

- canonical tube selection pool;
- parameter/configuration selection pool;
- whether those selections correspond to the same underlying notional level;
- whether they may vary independently.

This distinction is important because Neal's visible observation of a tube matching Levels 81–96 may not, by itself, prove that the hidden parameter identity also comes from 81–96.

# Scope G: Level 99 randomness and repeat semantics

Determine at implementation-useful fidelity:

- RNG source(s);
- selection points;
- whether a new selection occurs after every completed Level 99 wave;
- whether immediate repeats are allowed;
- whether any history/rejection mechanism prevents repeats;
- whether selection is uniform over the identified masked/remapped range when current evidence establishes that;
- whether save-state restoration would plausibly restore the relevant RNG/game state.

For the last item, do not speculate.

Only state save-state/RNG restoration behavior if current code/MAME-state evidence available in authorized local material establishes it.

Otherwise report:

`SAVE-STATE EFFECT ON RNG: NOT ESTABLISHED; FRESH-RUN MANUAL OBSERVATION PREFERRED.`

Do not investigate MAME internals generally.

# Scope H: Level 99 composition implications

Once the Level 99 parameter pool is identified, determine whether each Level 99 wave:

- delegates to an already-verified Levels 81–96 composition/configuration;
- delegates to a wider already-investigated 65–96 family;
- or introduces separate Level 99 composition semantics.

Apply the current Enemy Composition Verification policy only to any genuinely distinct Level 99 composition mechanism.

Do not redo full composition verification for already-verified delegated configurations.

# Scope I: state carry across repeated Level 99 waves

Trace only enough to determine the implementation-critical semantics for:

- score;
- remaining Blasters/lives;
- displayed Level 99;
- Super Zapper recharge if directly established by the normal transition path.

Classify each as:

- `VERIFIED NORMAL CARRY`
- `VERIFIED RESET/RECHARGE`
- `DISTINCT LEVEL-99 RULE`
- `UNKNOWN`

Do not broaden this into unrelated score or Super Zapper research.

# Handling contradiction and inconclusive evidence

If ROM evidence remains inconclusive:

- preserve Neal's arcade observation separately;
- classify the ROM result as UNKNOWN/UNRESOLVED;
- identify the exact missing byte/table/control-flow fact;
- provide a PATTERN-BASED CANDIDATE only if defensible;
- do not promote the candidate into ROM fact.

If the contradiction can only be settled manually, provide the minimum fresh-run observation plan below.

# Required fresh-run manual observation plan

Only if evidence remains unresolved, provide a compact manual plan for Neal's no-save-state run beginning from preset Level 81.

Because reaching Level 97+ is expensive, maximize the value of one run.

Specify exactly what Neal should record at:

## Level 97

- visible tube/shape identity;
- any readily observable configuration distinction needed to discriminate complete 81 reuse from shape-only reuse.

## Level 98

- equivalent observations needed to distinguish complete 82 reuse from shape-only reuse.

## Each completed Level 99 wave

Record a compact sequence such as:

- displayed level remains 99: yes/no;
- visible canonical tube/shape identity;
- if feasible, recognizable configuration markers that distinguish the candidate underlying parameter pool;
- next Level 99 tube after completion;
- whether any immediate tube repeat occurs.

Do not ask Neal to count or measure things that cannot actually discriminate the remaining hypotheses.

If the ROM pool remains 65–96 versus 81–96, identify which visible/configuration characteristics of Levels 65–80 versus 81–96 would provide the cleanest distinguishing evidence.

# Required report tables

## 97–98 reconciliation

Displayed level | Tube/shape identity | Effective parameter identity | Complete gameplay/config reuse | Evidence | Confidence

## Level 99 identity layers

Layer | Possible values/pool | Selection mechanism | Reselected when | Evidence | Confidence

Include separate rows for:

- displayed level;
- `curlevel`;
- effective parameter identity;
- canonical tube/shape;
- palette/presentation identity if distinct.

## Level 99 state carry

State | Result | Evidence/confidence

# Readiness disposition

At the end answer exactly:

### Levels 97–98

- READY
- READY AFTER NEAL DECISION
- BLOCKED

### Level 99

- READY
- READY AFTER NEAL DECISION
- BLOCKED

### Overall Levels 81–99 final implementation

- READY
- READY AFTER NEAL DECISION
- BLOCKED

Remember: exact host timing translations for Levels 81–96 are intentionally allowed to remain deferred in parallel with the already documented Levels 65–80 timing-fidelity work unless a new ROM distinction makes implementation unsafe.

Do **not** let the known shared Flipper/Pulsar timing-fidelity work become a blocker to finishing all 99 levels.

# Required AI records

Save:

`AI-Logs/Prompts/2026-12-07-level97-99-rom-identity-selection-reconciliation-prompt.md`

Create:

`AI-Logs/Reports/2026-12-07-level97-99-rom-identity-selection-reconciliation-report.md`

Include:

- executive result;
- supersedence relationship to the previous Levels 81–99 report for the specific 97–99 findings only;
- starting repository state/freshness;
- exact evidence inspected;
- 97–98 mapping;
- Level 99 identity layers;
- Level 99 parameter pool;
- Level 99 tube pool;
- randomness/repeat semantics;
- state carry;
- composition implications;
- unresolved contradiction if any;
- pattern-based candidates if applicable;
- optimized fresh-run manual observation plan if still needed;
- readiness disposition;
- confirmation no implementation occurred;
- final Git/worktree state.

# Stop conditions

Stop when:

1. the 97/98 mapping has been resolved as far as bounded local evidence permits;
2. the Level 99 parameter-selection pool has been resolved or the precise blocker isolated;
3. parameter identity versus tube identity has been distinguished;
4. terminal displayed-99 behavior/reselection has been characterized;
5. implementation-critical state carry is established or explicitly unknown;
6. any remaining manual observation request is optimized for Neal's expensive fresh 81→99 run;
7. no Levels 65–80 deferred timing correction was attempted;
8. no production implementation occurred;
9. paired AI records are complete.

Do not start implementation.

Return the reconciliation findings to Neal.

TEMPEST-END-LEVEL97-99-ROM-IDENTITY-SELECTION-RECONCILIATION-COMPLETE
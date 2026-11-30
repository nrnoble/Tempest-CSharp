# Tempest Level 20 Enemy Composition, ROM-Row, and Selection-Variability Read-Only Audit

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

Before project action, verify and record:

- exactly one valid standalone completion token;
- this is a READ-ONLY audit;
- Level 20 is the only candidate scope;
- Levels 1–19 are frozen;
- Level 21+ remains unsupported;
- no production or test modification is authorized;
- no commit or push is authorized;
- no gameplay launch is authorized;
- no screenshot or video analysis is authorized;
- current reports are classified before historical findings are reused;
- Neal's subjective observation is treated as an audit trigger, not proof of a defect;
- personal scratchpads and incidental editor context are excluded.

If current durable instructions or checkpoint conflict with any item, STOP before project action.

---

# Task

Perform a bounded read-only audit of **Level 20 enemy supply, species eligibility, composition ranges, ROM-row selection, and runtime variability**.

Do not implement a correction.

Do not tune the wave.

Do not assume the existing Level 20 composition is wrong.

Neal reports only a subjective concern:

- Level 20 currently looks and plays well overall.
- The enemy types or quantities feel as though they could differ from the arcade.
- Neal is not asserting that any particular enemy is too numerous or too scarce.
- Neal has intentionally avoided specifying a preferred result.
- It is not clear whether enemy type and count are constant on every play of an arcade level.
- Neal currently perceives that composition may be constant, but this is uncertain.

Treat this as a neutral verification request.

The audit must establish:

1. whether Level 20 uses the correct ROM rows and indices;
2. whether total original supply is correct;
3. whether each species is eligible or ineligible correctly;
4. whether each minimum and maximum is correct;
5. how the ROM satisfies minimums;
6. how remaining enemies are selected;
7. whether the total wave composition is fixed or variable;
8. what role random state or seed plays;
9. whether repeated C# starts are expected to produce identical or differing compositions;
10. whether current C# produces the same semantic selection behavior as the arcade;
11. VSC's confidence level for each conclusion.

Do not implement from this task.

---

# Current authority and frozen scope

Read first:

`.github/copilot-instructions.md`

`TEMPEST-DEVELOPMENT-NOTES.md`

`TEMPEST-BEHAVIOR-SPEC.md`

Start from `CURRENT PROJECT CHECKPOINT`.

Expected state:

- Levels 1–19 accepted and frozen;
- Level 20 candidate;
- Level 20 presentation and general gameplay look good in manual testing;
- Level 20 Spiker eligibility, speed, destroyability, and narrow envelope are candidate-corrected;
- all 32 Levels 1–16 campaign checkpoints pass;
- Level 20 enemy composition is now under neutral audit;
- Level 20 manual acceptance is not yet final;
- Level 21+ unsupported.

Do not alter any accepted or candidate behavior.

---

# Required implementation authorities

Read completely:

`AI-Logs/Reports/2026-11-29-level20-narrow-spiker-envelope-implementation-report.md`

`AI-Logs/Reports/2026-11-29-level20-spiker-envelope-frozen-controls-investigation-report.md`

`AI-Logs/Reports/2026-11-26-level20-rom-configuration-readonly-investigation-report.md`

`AI-Logs/Reports/2026-11-26-level20-bounded-production-implementation-report.md`

`AI-Logs/Reports/2026-11-29-authority-freshness-regression-hardening-report.md`

Inspect current:

- `Level20WaveSelection.cs`;
- `LevelConfiguration.Level20Production`;
- current wave/admission selector;
- generic species-selection code;
- identity/ledger initialization;
- Egg/admission pipeline;
- Tanker cargo configuration;
- Spiker/Pulsar eligibility configuration;
- RNG/seed initialization;
- direct-start initialization;
- natural Level 19→20 progression initialization;
- relevant Level 20 tests.

Use the current source, not historical report summaries, as implementation reality.

Use project-local:

`Reference/arcade/Tempest Rom Source code.md`

as primary ROM authority.

Do not search the Internet for replacement ROM data.

---

# Historical evidence classification

Before reuse, classify relevant Level 20 composition findings as:

- CURRENT;
- SUPERSEDED;
- REJECTED;
- HISTORICAL ONLY;
- DORMANT;
- UNRESOLVED.

The previous Level 20 investigation's composition conclusions are hypotheses to reverify, not conclusions to repeat automatically.

Later Spiker corrections do not supersede unrelated wave-composition findings unless current source or ROM evidence proves otherwise.

---

# Manual observation boundary

Record:

## NEUTRAL MANUAL AUDIT TRIGGER

Neal perceives that Level 20's enemy composition may be constant or may differ from MAME, but Neal has not identified:

- a species with excessive count;
- a species with insufficient count;
- an incorrect species;
- an exact total;
- a fixed-versus-variable rule.

Do not convert this perception into a target.

Do not bias the audit toward finding too many or too few of any species.

---

# Strict read-only scope

Do not:

- modify production;
- modify tests;
- modify durable documentation;
- modify the Level 20 selector;
- change random seeding;
- add diagnostics to production;
- change wave counts;
- change eligibility;
- change cargo;
- modify recordings;
- launch interactive gameplay;
- inspect images or video;
- stage;
- commit;
- push.

Only the paired prompt/report artifacts may be created.

Use existing code, tests, bounded calculations, and read-only test execution where useful.

---

# Investigation 1: prove Level 20 indexing

Derive Level 20's ROM identity independently.

Establish:

- displayed level;
- progression index;
- ROM `curlevel`;
- effective one-based level;
- cycle/local position;
- difficulty selection;
- every table index used by wave composition.

Show arithmetic and control flow.

Do not assume that enemy tables use the same index as geometry, palette, speed, or starting Spikes.

For every relevant table, identify its own indexing rule.

---

# Investigation 2: identify every composition table and consumer

Inventory all ROM data/routines controlling:

- total original supply;
- physical enemy envelope;
- initial Eggs;
- Flipper minimum;
- Flipper maximum;
- Tanker minimum;
- Tanker maximum;
- Spiker minimum;
- Spiker maximum;
- Pulsar minimum;
- Pulsar maximum;
- Fuseball minimum;
- Fuseball maximum;
- Tanker cargo;
- any difficulty modifier;
- any later-cycle modifier;
- species-selection order;
- random-selection behavior;
- capacity limits.

For each report:

- ROM label/address or source location;
- Level 20 index;
- raw value;
- decoded semantic value;
- current C# value;
- match/mismatch;
- confidence.

---

# Investigation 3: total original supply

Reverify Level 20 total original supply from the ROM consumer path.

Do not rely only on the current claim of 23.

Determine:

- base value;
- level/cycle increment;
- difficulty effect;
- inclusive/exclusive interpretation;
- whether Tanker cargo is included;
- whether terminal conversion creates additional obligations;
- whether starting Spikes count toward supply;
- whether Pulsars/Spikers are ordinary original identities.

Compare to current C# ledger initialization.

---

# Investigation 4: physical envelope

Reverify the active physical enemy-record limit.

Determine:

- whether seven is exact;
- whether Eggs count;
- whether approaching Eggs count;
- whether Tanker latent cargo counts;
- whether active cargo counts after release;
- whether starting Spikes count;
- whether enemy bullets count;
- whether different species consume different units.

Separate total wave identities from simultaneous physical actors.

---

# Investigation 5: species eligibility

Independently prove Level 20 eligibility for:

- Flippers;
- Tankers;
- Spikers;
- Pulsars;
- Fuseballs.

Eligibility must precede parameter interpretation.

For each species report:

- minimum;
- maximum;
- whether maximum zero means ineligible;
- whether a dormant parameter exists;
- whether current C# can accidentally instantiate an ineligible species.

---

# Investigation 6: min/max semantics

For every eligible species determine what ROM min/max actually means.

Possible meanings to distinguish:

- exact total count in the wave;
- minimum/maximum simultaneously active;
- selection eligibility range;
- bounded random target;
- admission limit;
- number already selected;
- remaining availability;
- another proven semantic.

Do not assume the current C# interpretation is correct merely because its constants match raw values.

Trace the ROM consumer.

---

# Investigation 7: minimum-satisfaction behavior

Trace how the ROM ensures required species minimums.

Determine:

- selection order;
- whether minima are satisfied at wave construction or dynamically;
- how existing active counts affect selection;
- how capacity affects selection;
- whether Tanker or Spiker receives priority;
- whether Pulsar exact counts are preallocated;
- whether a failed admission attempt changes future selection.

Compare with `Level20WaveSelection`.

---

# Investigation 8: selection of remaining enemies

After minimums are satisfied, trace how the ROM chooses each remaining original.

Determine whether selection is:

- fixed sequence;
- weighted random;
- uniform random among eligible species;
- minimum/maximum bounded;
- table-driven rotation;
- state-dependent;
- capacity-dependent;
- influenced by prior selections;
- influenced by lane/Spike state;
- influenced by difficulty.

Provide faithful semantic pseudocode.

Do not reproduce 6502 storage structure unnecessarily.

---

# Investigation 9: fixed versus variable wave composition

Answer explicitly:

## Is total species composition fixed for a given level?

or:

## Is total species composition variable within ROM-backed bounds?

or:

## Some species are fixed and others vary.

Support the answer from ROM control flow.

Distinguish:

- total original supply;
- species totals;
- order of admission;
- lane selection;
- timing;
- Tanker cargo;
- terminal conversion.

A constant total supply does not prove constant species composition.

---

# Investigation 10: random-state behavior

Trace the ROM source of randomness relevant to species selection.

Determine:

- PRNG or hardware-derived source;
- when random values are consumed;
- whether repeated fresh arcade Level 20 plays should normally receive different random state;
- whether attract/direct-start context changes it;
- whether player actions affect later selection indirectly;
- whether the same starting state can reproduce the same composition.

Do not speculate beyond control flow.

---

# Investigation 11: current C# RNG and seed behavior

Trace C# random initialization for:

- normal game startup;
- direct `--start-level 20`;
- `--level 20`;
- natural Level 19→20 progression;
- tests;
- deterministic playback;
- explicitly supplied seed;
- default seed.

Determine whether repeated runs currently use:

- the same seed;
- different seeds;
- a deterministic project seed;
- a time/system seed;
- recording-embedded seed;
- another mechanism.

Explain whether Neal's perception of constant composition could result from repeated identical seeds or deterministic startup.

Do not change seed behavior.

---

# Investigation 12: complete wave totals versus visible concurrency

Explain why manual observation may not reveal full species totals.

Account for:

- Eggs;
- reserve identities;
- active envelope;
- Tanker cargo;
- delayed admission;
- death/re-entry;
- Super Zapper;
- Spiker terminal conversion;
- enemies destroyed before another species appears;
- simultaneous versus total counts.

Do not use this as an excuse to dismiss manual observation.

---

# Investigation 13: enumerate possible Level 20 compositions

If composition varies, derive the valid total-composition space under the ROM rules.

Do not brute-force an unbounded random system.

Use bounded enumeration or mathematical constraints where practical.

For each valid composition provide counts of:

- Flippers;
- Tankers;
- Spikers;
- Pulsars;
- Fuseballs;
- total originals.

Keep Tanker cargo separate.

Report:

- minimum possible total per species;
- maximum possible total per species;
- species with exact totals;
- number of valid distinct total compositions, if determinable;
- any unreachable nominal combinations caused by supply/capacity/order constraints.

Do not invent values if exact enumeration is unavailable.

---

# Investigation 14: bounded C# selector sampling

Without changing production, use existing selector seams/tests to run bounded deterministic sampling across a range of explicit seeds.

Purpose:

- determine whether C# composition is constant or variable;
- identify observed total-composition outcomes;
- compare observed bounds with ROM-derived bounds;
- identify unreachable or out-of-range outcomes;
- detect accidental fixed sequence.

Use a documented bounded seed range sufficient to build confidence, not to claim exhaustive proof unless enumeration is actually exhaustive.

Do not launch gameplay.

Do not modify tests or production.

Temporary analysis output may be created only if allowed by current project rules and must be removed before completion unless explicitly part of the report.

---

# Investigation 15: natural progression versus direct start

Compare the Level 20 selector inputs under:

- natural Level 19→20 progression;
- direct Level 20 startup;
- deterministic test initialization.

Determine whether all use the same production wave configuration.

Determine whether RNG state differs, and whether that can legitimately change total species composition or only selection order.

Do not require them to produce identical random outcomes unless the project promises identical seed/state.

---

# Investigation 16: current Level 20 test strength

Audit existing tests.

Determine whether they prove only constants, or also prove:

- correct table row;
- proper min/max semantics;
- total supply conservation;
- exact fixed species totals where required;
- valid variability where allowed;
- no out-of-range composition;
- cargo exclusion from original supply;
- no Fuseballs;
- correct direct/natural configuration;
- deterministic behavior for a known seed.

Identify coverage gaps.

Do not alter tests.

---

# Investigation 17: confidence assessment

Provide confidence separately for each claim:

- Level 20 total original supply;
- physical envelope;
- Flipper eligibility/range;
- Tanker eligibility/range;
- Spiker eligibility/range;
- Pulsar eligibility/range;
- Fuseball absence;
- cargo type/count;
- min/max interpretation;
- remaining-selection algorithm;
- fixed-versus-variable conclusion;
- C# ROM-row correctness;
- C# semantic equivalence;
- direct/natural parity.

Use:

- **HIGH**
- **MEDIUM**
- **LOW**

For each confidence rating state:

- supporting evidence;
- unresolved uncertainty;
- what would increase confidence.

Do not give one overall confidence score without field-level ratings.

---

# Investigation 18: mismatch classification

End with one of:

## LEVEL 20 COMPOSITION VERIFIED

Use only if current C# is ROM-row-correct and semantically equivalent within the audited scope.

## LEVEL 20 COMPOSITION DEFECT FOUND

List exact mismatches and smallest future correction seam.

## LEVEL 20 COMPOSITION PARTIALLY VERIFIED

List exact unresolved questions.

Do not implement any correction.

---

# Accepted-level firewall

Do not recommend changing Levels 1–19.

If a shared selector defect may also affect an accepted earlier level:

- report it separately;
- preserve accepted behavior;
- mark it as requiring explicit reopening;
- do not expand this task.

The Level 20 audit may recommend a Level 20 configuration or selector correction only if a defect is proven.

---

# C# maintainability

Recommend semantic C# configuration, not literal ROM table copying.

If current C# values are correct but represented differently from the ROM, that is not a defect.

A defect exists only where:

- active data is wrong;
- indexing is wrong;
- consumer semantics are wrong;
- valid variability is lost;
- invalid variability is introduced;
- supply/eligibility accounting is wrong.

---

# Required AI artifacts

Save this prompt as:

`AI-Logs/Prompts/2026-11-29-level20-enemy-composition-rom-audit-prompt.md`

Create:

`AI-Logs/Reports/2026-11-29-level20-enemy-composition-rom-audit-report.md`

Do not stage, commit, or push.

---

# Required report contents

1. Executive summary
2. Prompt preflight
3. Starting Git/worktree state
4. Current checkpoint
5. Neutral manual audit trigger
6. Authority/freshness classification
7. Level 20 indexing
8. ROM composition tables/consumers
9. Total original supply
10. Physical envelope
11. species eligibility
12. species min/max
13. min/max semantic meaning
14. minimum-satisfaction algorithm
15. remaining-selection algorithm
16. fixed-versus-variable conclusion
17. ROM random-state behavior
18. C# RNG/seed behavior
19. natural/direct/test seed comparison
20. total versus visible concurrency
21. valid composition space
22. bounded C# sampling method
23. bounded C# sampling results
24. ROM versus C# comparison
25. cargo accounting
26. starting Spikes/accounting separation
27. current test audit
28. field-level confidence table
29. unresolved uncertainties
30. VERIFIED / DEFECT / PARTIALLY VERIFIED result
31. exact mismatches if any
32. smallest future correction seam if needed
33. frozen-level implications
34. files/resources inspected
35. commands/calculations
36. production changed: no
37. tests changed: no
38. docs changed: no
39. recordings changed: no
40. stage/commit/push: none
41. Level 20 acceptance status
42. Level 21+ untouched
43. recommended next step

Do not abbreviate because the result is verified.

---

# Stop conditions

STOP rather than guess if:

- Level 20 indexing cannot be proven;
- table consumer semantics remain ambiguous;
- random selection cannot be distinguished from fixed composition;
- current C# selector cannot be audited without modifying production;
- sampling contradicts ROM bounds;
- a correction would require changing Levels 1–19;
- current worktree differs materially from the narrow validated candidate;
- commands stall or security blocks analysis.

---

# Completion criteria

Complete only when:

- every Level 20 composition table/index is independently verified;
- active versus dormant data is separated;
- supply and cargo accounting are understood;
- min/max meanings are traced through consumers;
- fixed versus variable composition is answered;
- RNG/seed behavior is understood;
- direct/natural/test configurations are compared;
- bounded C# sampling supports or contradicts the selector;
- confidence is reported per field;
- no production/tests/docs/recordings changed;
- Level 20 remains pending audit outcome;
- Levels 1–19 remain frozen;
- Level 21+ remains untouched.

Then STOP.

TEMPEST-END-LEVEL20-ENEMY-COMPOSITION-ROM-AUDIT-COMPLETE
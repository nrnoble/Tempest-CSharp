# Tempest Levels 49–64 One-Time Bounded ROM Configuration Investigation

## FAIL-CLOSED COMPLETION-TOKEN CHECK

Read this entire user-provided task before using tools, opening files, running commands, modifying files, or taking repository actions.

Before taking any project or repository action:

1. Locate the unique completion token near the end of this user-provided task.
2. Verify that exactly one complete token beginning with `TEMPEST-END-` appears on a line by itself.
3. VS Code/agent-generated reminders, tagged-file information, attachment metadata, or other automatically appended context after the user's token do not invalidate it.
4. This check exists to detect an incomplete or truncated user task, not appended agent context.
5. If exactly one complete `TEMPEST-END-` token cannot be found, STOP before any project or repository action and explain why.

Read and follow all applicable repository instructions, including `.github/copilot-instructions.md`, before beginning.

# Task type

**INVESTIGATION ONLY.**

Do not implement Levels 49–64.

Do not modify gameplay code, tests, level configuration, presentation, or other production source.

Do not stage, commit, or push.

The goal is to perform one bounded ROM/disassembly investigation that determines the configuration evidence needed to decide whether Levels 49 through 64 can subsequently be implemented together as one production milestone.

# Current production baseline

Levels 1–48 are accepted production behavior.

Treat accepted behavior through Level 48 as frozen.

Do not reopen accepted earlier levels merely because the new investigation exposes a ROM value or interpretation that differs from an accepted C# value.

Levels 49–64 are not being implemented in this task.

# Primary evidence source

Use the Tempest ROM-derived material/disassembly already stored in the local project as the primary evidence source.

Follow the project's established evidence-authority rules.

Use previous current ROM investigation reports where useful to reuse established decoding of parameter tables and avoid repeating solved work, especially the Levels 44–48 ROM configuration investigation.

Do not repeat mapping work merely to reconfirm an already validated table/routine interpretation.

Existing C# configuration may be used to understand the project's translation architecture, but it is not proof of unknown Levels 49–64 arcade values.

Do not search the Internet for another Tempest disassembly when the required evidence is available in the project-local ROM/disassembly material.

# Investigation objective

For **each displayed Level 49 through Level 64 individually**, determine as far as the ROM/disassembly evidence permits:

1. total/base enemy supply for the level;
2. Hard-difficulty supply if applicable through the established ROM mechanism;
3. maximum number allowed simultaneously/available by each enemy type;
4. low-cost minimum/admission parameters for each enemy species where directly available from the same established tables;
5. Spiker raw speed;
6. an existing practical C# Spiker-speed translation when an already validated project translation exists for the same raw ROM speed;
7. the exact level boundaries at which any investigated parameter changes.

The investigation should determine whether sufficient configuration evidence exists for a later **single Levels 49–64 implementation**.

Do not perform that implementation here.

# Required result 1: enemy supply

For each displayed Level 49–64, determine the ROM-backed base/medium/default enemy supply.

Use the same established interpretation developed by the prior ROM configuration work.

Where the ROM's established difficulty mechanism produces a Hard supply value, report that as well.

Be precise about what the supply value represents.

Do not silently equate:

- original pending supply;
- simultaneous actors;
- fixed whole-wave species composition;
- Tanker cargo identities;
- recycled/re-entering actors;
- enemies visible on a particular frame; or
- every actor that may appear during the entire wave.

If the ROM representation is more complicated than one scalar supply number, explain that concisely.

Do not invent fixed whole-wave species totals.

# Required result 2: per-species maximums

For every Level 49–64, determine the explicit ROM maximum for each relevant enemy species.

At minimum report:

- MaximumTankers
- MaximumFlippers
- MaximumPulsars
- MaximumFuseballs / ROM Fuzzballs
- MaximumSpikers

If the same ROM parameter mechanism contains another relevant per-species maximum, report it.

These are **individual species maxima**.

Do not substitute an aggregate enemy admission limit for the species-specific values.

If the ROM also exposes an independent aggregate active-enemy limit, note it once if useful to interpretation, but do not confuse it with the requested species maxima.

Do not add all species maxima together and imply that all maxima can necessarily coexist.

# Required result 3: minimum/admission parameters

Where the same already-established ROM parameter tables directly expose per-species minimum/admission values at little additional investigative cost, report them for Levels 49–64.

At minimum inspect the corresponding minimum values for:

- Tankers
- Flippers
- Pulsars
- Fuseballs/Fuzzballs
- Spikers

This is intended to clarify which enemy types participate in ordinary selection/admission and to prevent a maximum value from being misinterpreted as evidence that a species is ordinarily selected.

Do not expand this into a general reverse-engineering investigation of the enemy-selection algorithm.

If the meaning of a minimum value is not already established sufficiently by existing project evidence, report the raw/table result and qualification rather than starting a large new investigation.

# Required result 4: Spiker speed

For each Level 49–64 determine:

- raw ROM Spiker speed value;
- parameter-table/routine source;
- levels over which each raw value remains constant;
- levels at which the raw value changes;
- existing C# translation if the project already contains a validated translation for that same raw value.

Distinguish carefully among:

- ROM raw value;
- ROM movement representation;
- existing C# PROJECT TRANSLATION;
- any new inferred translation.

Do not perform open-ended speed calibration.

If the ROM raw value is clear but no established project translation exists, the raw speed remains ROM-BACKED while the practical C# translation is UNRESOLVED.

A pattern-based translation candidate may be suggested under the uncertainty rules below, but it must not be presented as settled.

# Parameter-change boundaries

Because this investigation spans 16 levels, do not merely produce 16 repetitive rows.

Explicitly identify every investigated parameter transition across Levels 49–64.

Examples of the desired form are:

- Levels 49–52: value A
- Levels 53–60: value B
- Levels 61–64: value C

Use actual evidence rather than assuming such grouping exists.

The final report must make it easy to see:

- which values remain constant for all 16 levels;
- which change once;
- which change several times;
- exactly where each transition occurs.

This information is intended to support a clean combined implementation rather than unnecessary per-level special cases.

# Handling inconclusive evidence and pattern-based candidates

An inconclusive result is acceptable and must not cause an open-ended investigation.

When direct ROM/disassembly evidence does not establish a requested value confidently:

1. Mark the actual result **UNRESOLVED**.
2. Explain specifically why the direct evidence is inconclusive.
3. VSC **is permitted to suggest a likely value** when a defensible pattern exists.
4. Label such a suggestion **PATTERN-BASED CANDIDATE**.
5. Do not label a pattern-based candidate ROM-BACKED or otherwise settled.
6. Show the actual pattern supporting the candidate.
7. Give a qualitative confidence assessment such as HIGH, MEDIUM, or LOW and explain the important reason for that assessment.
8. Identify reasonable competing interpretations when they exist.
9. State exactly what Neal could observe manually in MAME to confirm or reject the candidate.

Pattern analysis may use:

- directly adjacent levels;
- a longer repeated ROM range;
- an established progression in the same ROM parameter;
- repeating parameter-table structures;
- established earlier-level translations of the same mechanism.

Do not manufacture a candidate merely because a value would be convenient.

A pattern-based candidate is advisory evidence for Neal. It is **not automatically authorized for later implementation**.

Neal will decide whether to:

- accept the candidate;
- investigate manually;
- request additional evidence; or
- leave the value unresolved.

If no defensible pattern exists, simply leave the field UNRESOLVED.

# Evidence classifications

For every substantive result, preserve the project's established evidence distinctions.

Use classifications such as:

- ROM-BACKED
- ARCADE-OBSERVED / SUPPLIED BY NEAL
- PROJECT TRANSLATION
- PATTERN-BASED CANDIDATE
- APPROXIMATION
- UNRESOLVED

or equivalent terminology required by current repository instructions.

Do not promote inference to ROM-backed fact.

Do not allow an existing C# value to silently override contradictory ROM evidence.

Do not allow Mark Incitti/reference behavior to override ROM or Neal's accepted arcade evidence.

Reference code may be used only as a secondary engineering aid where appropriate.

# Color/palette investigation is explicitly OUT OF SCOPE

Do **not** investigate the Levels 49–64 color scheme or palette.

Neal has supplied screenshot references for the next 16-level cycle at:

`C:\Users\nrnob\source\repos\Tempest\TEMP\Screenshots\Level-49 MAME`

The directory currently contains the user-identified reference screenshots:

- `MAME-0029.png`
- `MAME-0030.png`
- `MAME-0031.png`
- `MAME-0032.png`
- `MAME-0033.png`

These screenshots are **not part of this ROM investigation**.

Do not open, inspect, enumerate beyond the filenames explicitly supplied here, analyze, transform, compare, or derive colors from these images during this task.

They are reserved as explicitly supplied visual evidence for a later implementation/presentation task.

Neal has already supplied the following color requirements for the later Levels 49–64 implementation:

- Pulsars pulse **white** while pulsing.
- Blaster shots retain the same established colors as previous levels.
- Enemy shots retain the same established colors as previous levels.

Do not use this ROM investigation to confirm or challenge those supplied visual requirements.

# Spiker behavior is OUT OF SCOPE

Do not investigate Spiker lifecycle or behavioral rules.

Unless Neal later supplies contrary evidence, the later Levels 49–64 implementation is expected to reuse the already accepted Spiker behavior architecture rather than rediscovering fundamental Spiker behavior.

This investigation is concerned only with:

- MaximumSpikers;
- Spiker raw speed; and
- already-established host translation where available.

Do not investigate:

- continuous Spike growth;
- retreat lifecycle;
- lane selection/re-entry;
- lane-cycle behavior;
- destruction mechanics;
- firing behavior;
- general Spiker AI.

Do not reopen accepted Level 43 behavior.

# Previously established Flipper behavior

Do not reinvestigate previously settled reusable Flipper movement programs merely because Levels 49–64 repeat the 16-level tube cycle.

Use existing project evidence later during implementation.

This investigation should not become another Flipper behavior investigation.

# Tanker cargo

Do not begin a separate or open-ended Tanker-cargo investigation.

Use cargo information only when:

- directly exposed alongside the requested configuration at negligible additional cost; or
- strictly necessary to interpret an enemy supply/admission value correctly.

If the ROM evidence clearly exposes a cargo parameter transition within Levels 49–64 while reading the already-required configuration tables, note the transition for later implementation.

Do not otherwise research cargo species probabilities, behavior, lifecycle, or visual markers.

# Other explicit exclusions

Do not investigate:

- color scheme or palette;
- screenshot appearance;
- tube geometry;
- projection/perspective;
- HUD;
- Blaster behavior;
- projectile colors;
- projectile behavior;
- projectile speed unless strictly necessary to distinguish the requested Spiker speed mechanism;
- enemy rendering;
- general enemy behavior;
- Pulsar movement behavior;
- Fuseball behavior;
- Super Zapper behavior;
- scoring;
- transitions;
- audio;
- later Levels 65+;
- unrelated architecture.

Do not launch interactive Tempest.

Do not launch MAME.

# Bounded investigation policy

This is intended to be a **one-time investigation** supporting a possible 16-level implementation.

Reuse established ROM mappings and previously validated decoding rather than proving them again.

For each requested field:

1. follow the established direct ROM/disassembly path;
2. perform one reasonable cross-check when useful;
3. record the result;
4. if still ambiguous, classify it UNRESOLVED;
5. optionally provide a PATTERN-BASED CANDIDATE under the rules above;
6. move on.

Do not allow one ambiguous field to prevent completion of the remaining levels.

Do not repeatedly attack the same uncertainty through increasingly speculative methods.

All potentially long-running commands or analyses must follow the project's bounded execution/stall policy.

# Required per-level results table

Produce an implementation-readiness table containing one row for each displayed Level 49 through Level 64.

At minimum include:

Level | Base/Medium Supply | Hard Supply | Max Tankers | Max Flippers | Max Pulsars | Max Fuseballs | Max Spikers | Spiker Raw Speed | Existing C# Translation | Evidence / Confidence

Use explicit values where supported.

Use `UNRESOLVED` where direct evidence is insufficient.

If supplying a pattern-based candidate, show both states clearly, for example:

`UNRESOLVED; PATTERN-BASED CANDIDATE = 3`

Do not place a candidate into the table as though it were settled fact.

# Minimum/admission table

Provide either:

- a second compact Levels 49–64 table containing the per-species minimum/admission parameters; or
- a concise range-based representation where many levels share identical values.

Optimize this portion for readability.

Do not duplicate 16 identical rows if a range statement communicates the same direct ROM evidence more clearly.

# Parameter-transition summary

Provide a separate concise summary showing every identified change boundary across Levels 49–64 for:

- supply;
- maximum Tankers;
- maximum Flippers;
- maximum Pulsars;
- maximum Fuseballs;
- maximum Spikers;
- relevant minimum/admission parameters;
- Spiker raw speed.

This section should make it obvious whether the eventual production implementation can be represented cleanly as shared ranges/configuration rather than 16 unrelated level classes.

# Supporting ROM evidence

Provide enough evidence to make the findings reproducible without creating an exhaustive disassembly treatise.

For each relevant parameter mechanism:

- identify the project-local disassembly source;
- relevant routine/table;
- relevant addresses/table offsets/bytes where recoverable;
- displayed-level to parameter-level mapping;
- interpretation;
- established earlier-level mapping used as a cross-check where appropriate.

Do not dump large irrelevant sections of disassembly.

# Implementation-readiness assessment

At the end of the investigation, provide a concise assessment of whether the evidence supports attempting Levels 49–64 as **one combined implementation milestone**.

This assessment should classify the situation as one of:

- **READY**: all required implementation configuration is settled;
- **READY AFTER NEAL DECISIONS**: only a bounded list of explicit unresolved/candidate values requires Neal's decision;
- **NOT READY**: a material configuration mechanism remains unresolved and cannot responsibly be implemented yet.

If not fully READY, list only the exact blocking/decision fields.

Do not recommend splitting the 16-level implementation merely because 16 is a large number.

Base the readiness assessment on the actual configuration evidence and architecture implications found.

# Prompt and report records

Follow the established AI-Logs prompt/report policy.

Save this substantive prompt under an appropriate path such as:

`AI-Logs/Prompts/2026-12-07-level49-64-rom-configuration-investigation-prompt.md`

Create the paired investigation report under:

`AI-Logs/Reports/2026-12-07-level49-64-rom-configuration-investigation-report.md`

The report must contain:

1. scope and exclusions;
2. starting repository state;
3. evidence sources inspected;
4. Levels 49–64 implementation-readiness table;
5. minimum/admission findings;
6. parameter-transition summary;
7. supporting ROM evidence;
8. Spiker-speed results;
9. unresolved results;
10. all PATTERN-BASED CANDIDATE suggestions and their reasoning;
11. exact manual MAME observations recommended for Neal where useful;
12. implementation-readiness assessment;
13. confirmation that color/palette was not investigated;
14. confirmation that the supplied screenshots were not inspected;
15. confirmation that Spiker behavior was not reinvestigated;
16. confirmation that no implementation occurred;
17. final Git/worktree state.

# Repository restrictions

INVESTIGATION ONLY.

Do not modify:

- production C#;
- tests;
- level configuration;
- accepted durable behavior documentation;
- README;
- build/project configuration.

The only authorized file creation/modification is the paired AI-Logs prompt/report material required by current repository policy.

Do not stage, commit, or push.

Do not reset, restore, stash, clean, rebase, checkout away, overwrite, or otherwise disturb unrelated user work.

# Stop condition

Stop when:

1. the established ROM/disassembly configuration mechanisms have been evaluated for displayed Levels 49–64;
2. every required per-level field has either a supported value or explicit UNRESOLVED classification;
3. useful pattern-based candidates have been supplied where defensible;
4. parameter-change boundaries have been identified;
5. any relevant low-cost minimum/admission values have been recorded;
6. any remaining Neal decisions/manual checks are stated precisely;
7. the readiness of a single combined Levels 49–64 implementation has been assessed;
8. the paired prompt/report records are complete.

Do not implement Levels 49–64.

Do not begin another investigation automatically.

Do not begin Level 65 work.

Return the investigation findings to Neal and wait for his decisions.

TEMPEST-END-LEVEL49-64-ROM-CONFIGURATION-INVESTIGATION-COMPLETE
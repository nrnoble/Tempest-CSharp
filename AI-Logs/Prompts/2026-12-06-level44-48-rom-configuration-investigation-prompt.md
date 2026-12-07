# Tempest Levels 44–48 One-Time Bounded ROM Investigation

## FAIL-CLOSED COMPLETION-TOKEN CHECK

Read this entire user-provided task before using tools, opening project/reference files, running commands, or taking any repository action.

Before taking any project or repository action:

1. Locate the unique completion token near the end of this user-provided task.
2. Verify that exactly one complete token beginning with `TEMPEST-END-` appears on a line by itself.
3. VS Code/agent-generated reminders, tagged-file information, attachment metadata, or other automatically appended context after the user's token do not invalidate it.
4. This check exists to detect an incomplete or truncated user task, not appended agent context.
5. If exactly one complete `TEMPEST-END-` token cannot be found, STOP before any project or repository action and explain why.

Read and follow all applicable repository instructions, including `.github/copilot-instructions.md`, before beginning.

# Task type

**INVESTIGATION ONLY.**

Do not implement Levels 44–48.

Do not modify gameplay code, tests, level configuration, presentation, or other production source.

Do not stage, commit, or push.

The purpose of this task is to perform one bounded ROM/disassembly investigation that provides the configuration evidence Neal needs before implementing Levels 44, 45, 46, 47, and 48 together.

# Current production baseline

Levels 1–43 are accepted production behavior.

Level 43 has passed final manual gameplay testing and final production closeout.

Treat accepted behavior through Level 43 as protected.

Levels 44–48 are not being implemented in this task.

# Primary evidence source

Use the Tempest ROM-derived material/disassembly already stored in the local project as the primary evidence source.

Follow the project's established evidence-authority rules.

Do not search the Internet for a different Tempest disassembly when the project-local ROM/disassembly material provides the required evidence.

Existing current project code, durable documentation, and prior investigation reports may be used to:

- locate already-understood ROM tables and selectors;
- understand mappings that have already been validated;
- avoid repeating solved ROM-mapping work; and
- compare Levels 44–48 data with known earlier levels.

Do not treat current C# configuration as proof of unknown Levels 44–48 arcade values.

# Investigation objective

For **each level individually: 44, 45, 46, 47, and 48**, determine from ROM/disassembly evidence, as far as the evidence permits:

1. the level's total enemy supply/count;
2. the maximum number of **each enemy type** permitted simultaneously in the tube;
3. the Spiker speed applicable to that level.

This is intended to be a **one-time bounded investigation**. Once these values are established or classified as unresolved, Neal intends to resolve genuinely inconclusive items through manual MAME observation and then implement Levels 44–48 together.

# Required result 1: total enemy supply/count

For each of Levels 44–48, determine the ROM-backed value or structure governing the total enemy supply/count for the level.

Be precise about what the ROM value means.

Do not silently equate:

- original enemy identities;
- reserve/admission count;
- Tanker cargo identities;
- spawned actors;
- simultaneous actors;
- recycled/re-entering actors; or
- total visible enemies over the course of a wave.

If the ROM representation makes "total number of enemies" more complicated than one scalar value, explain the relevant representation concisely and report the most implementation-useful ROM-backed facts.

Do not invent a fixed whole-wave species total when ROM selection or cargo behavior makes that total variable.

# Required result 2: maximum simultaneous population by enemy type

This requirement is especially important.

For **every one of Levels 44–48**, determine the maximum number simultaneously permitted in the tube for each relevant enemy species.

At minimum investigate and report:

- MaximumTankers
- MaximumFlippers
- MaximumPulsars
- MaximumFuseballs
- MaximumSpikers

Also report any other enemy-type maximum represented by the relevant per-level ROM mechanism if applicable.

The requested values are **per-enemy-type concurrency maxima**.

For example, Neal needs to know independently:

- how many Tankers may be in the tube at once;
- how many Pulsars may be in the tube at once;
- how many Fuseballs may be in the tube at once;
- how many Spikers may be in the tube at once;
- and whether an equivalent explicit maximum applies to Flippers.

Do not substitute a general maximum-enemies-on-screen value for these individual species maxima.

Do not infer a species maximum merely from how many enemies might commonly be visible during gameplay.

If the ROM does not encode an independent maximum for a species, state that explicitly rather than manufacturing a value.

# Required result 3: Spiker speed

Determine the ROM-backed Spiker speed/configuration applicable to each of Levels 44–48.

Report:

- the relevant raw ROM value or selector when recoverable;
- what existing ROM routine/table consumes it;
- its meaning as supported by the disassembly/current established mapping;
- whether Levels 44–48 use the same Spiker-speed value or whether it changes between these levels; and
- the practical C# translation only if the project already has a validated translation from the same ROM mechanism.

Do not perform open-ended speed calibration.

Do not attempt to calibrate Spiker speed visually from screenshots or unrelated video.

If the raw ROM speed evidence is clear but its exact C# translation is not proven, report the ROM result as established and the translation separately as unresolved or project translation as appropriate.

# Spiker behavior is explicitly OUT OF SCOPE

Do **not** investigate Spiker lifecycle or behavioral rules.

For Levels 44–48, Neal's project requirement is to reuse the **accepted Level 43 Spiker behavior**.

Do not use this investigation to challenge, rediscover, reinterpret, or redesign that decision.

In particular, do not investigate:

- continuous Spike-growth behavior;
- interim retreat behavior;
- return-to-bottom lifecycle;
- lane selection after return to the bottom;
- the accepted Level 43 lane-cycle project translation;
- destruction by Blaster shots;
- Spiker firing behavior unless strictly required to distinguish the requested speed value;
- general Spiker AI or lifecycle behavior.

Only **Spiker speed** and **MaximumSpikers** are part of this investigation.

# Other out-of-scope areas

Unless strictly necessary to decode one of the requested facts, do not investigate:

- presentation;
- palette;
- tube geometry;
- HUD behavior;
- Blaster behavior;
- spinner/input behavior;
- enemy rendering;
- projectile-speed calibration;
- general enemy behavior;
- Flipper movement patterns;
- Pulsar movement behavior;
- Fuseball behavior;
- Super Zapper behavior;
- scoring;
- transitions;
- audio;
- unrelated later levels;
- broader architectural redesign.

Cargo should not become a separate investigation.

Only inspect cargo data when necessary to explain the requested total enemy supply/count or to avoid misinterpreting that count.

# Evidence discipline

For every reported value, identify the evidence basis using the project's established classifications.

Distinguish clearly among:

- ROM-BACKED;
- ARCADE-OBSERVED / SUPPLIED BY NEAL;
- PROJECT TRANSLATION;
- APPROXIMATION;
- UNRESOLVED;

or the equivalent terminology required by current project instructions.

Do not upgrade an inference into ROM-backed fact.

Do not use Mark Incitti's implementation as arcade authority when ROM evidence is available.

Incitti/reference code may be used as a secondary engineering aid to understand an already-located mechanism, but disagreements must be reported rather than silently resolved in Incitti's favor.

# Handling inconclusive results

**An inconclusive result is an acceptable result of this investigation.**

If a requested value cannot be established confidently from the available ROM/disassembly evidence:

1. classify it **UNRESOLVED**;
2. explain briefly what was found;
3. explain specifically why the evidence does not uniquely determine the value;
4. state exactly what Neal would need to observe manually in MAME to settle it.

Do not:

- guess;
- extrapolate merely from adjacent levels;
- convert a likely value into a settled fact;
- enter an open-ended disassembly investigation;
- repeatedly attack the same uncertainty through increasingly speculative methods.

Neal will manually investigate genuinely inconclusive items.

# Bounded investigation policy

Reuse established mappings and prior validated ROM knowledge wherever possible.

Do not repeat previous failed ROM-recovery methods when current project history already establishes that they are ineffective.

If the relevant table, selector, or routine can be identified and decoded with good evidence, do so.

If a value remains ambiguous after the relevant direct ROM/disassembly path and one reasonable cross-check, classify it UNRESOLVED and move on.

Do not allow one difficult field to prevent useful findings for the other levels or enemy types.

All commands and analyses must follow the project's bounded execution/stall policy.

# Required final results table

The final report must contain a concise implementation-readiness table with one row for each Level 44–48 and columns for at least:

Level | Total enemy supply/count | Max Tankers | Max Flippers | Max Pulsars | Max Fuseballs | Max Spikers | Spiker speed | Evidence/confidence

If an explicit MaximumFlippers value does not exist in the ROM mechanism, say so appropriately rather than forcing a numeric value into that column.

Use `UNRESOLVED` for any field that cannot be established.

Do not fill unresolved cells with guesses.

# Supporting evidence

After the table, provide concise supporting evidence sufficient for later implementation work.

For each relevant ROM table/routine/selector:

- identify the project-local source/disassembly location;
- identify relevant addresses/table offsets/bytes where recoverable;
- explain the mapping to Levels 44–48;
- explain how the resulting value was interpreted;
- identify any validated earlier-level mapping used as a cross-check.

The purpose is to make the findings reproducible without turning the report into an exhaustive ROM treatise.

# Cross-level findings

Explicitly state:

- which requested values are identical across Levels 44–48;
- which values change and at what level;
- whether the Spiker speed remains constant or changes;
- which fields, if any, require Neal's manual MAME investigation before implementation.

Do not infer that unchanged adjacent ROM values imply unchanged behavior beyond what the investigated mechanism actually controls.

# Report requirements

Save the substantive task prompt under the appropriate `AI-Logs/Prompts` path according to current project policy.

Create the paired investigation report under `AI-Logs/Reports`, using an appropriate descriptive filename such as:

`2026-12-06-level44-48-rom-configuration-investigation-report.md`

The report must include:

1. scope;
2. sources inspected;
3. ROM/disassembly evidence;
4. the required per-level results table;
5. interpretation of total enemy supply/count;
6. individual per-species concurrency maxima;
7. Spiker-speed findings;
8. unresolved fields;
9. specific recommended manual MAME observations for unresolved fields only;
10. confirmation that Spiker behavior was not reinvestigated;
11. confirmation that no implementation occurred;
12. final Git/worktree state.

# Repository restrictions

INVESTIGATION ONLY.

Do not modify:

- C# production code;
- tests;
- level configuration;
- durable accepted behavior documentation;
- README;
- project/build configuration.

The only file creation/modification authorized by this task is the required investigation prompt/report material under the established AI-Logs policy.

Do not stage, commit, or push.

Do not reset, restore, stash, clean, rebase, checkout away unrelated changes, or otherwise alter existing user work.

Do not launch the interactive game or MAME.

# Stop condition

Stop when:

1. the relevant direct ROM/disassembly evidence has been investigated for Levels 44–48;
2. every requested field has either a supported result or an explicit UNRESOLVED classification;
3. the required implementation-readiness table is complete;
4. any genuinely unresolved values have precise manual-MAME follow-up guidance for Neal;
5. the paired prompt/report records are complete.

Do not implement Levels 44–48.

Do not begin another investigation automatically.

Return the report findings to Neal and wait for his decision.

TEMPEST-END-LEVEL44-48-ROM-CONFIGURATION-INVESTIGATION-COMPLETE

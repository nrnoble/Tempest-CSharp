# Tempest Levels 65–80 One-Time ROM Configuration, Difficulty-Speed, and Invisible-Tube Investigation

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

Do not implement Levels 65–80.

Do not modify gameplay code, tests, level configuration, rendering, presentation, durable accepted-behavior documentation, or other production source.

Do not stage, commit, or push.

The purpose of this task is to perform one bounded investigation sufficient to determine whether Levels 65 through 80 can subsequently be implemented together as one production milestone.

# Current production baseline

Levels 1–64 are accepted production behavior.

Treat accepted Levels 1–64 as frozen.

Do not reopen accepted earlier levels merely because this investigation exposes new ROM data, a new interpretation, or values that differ from accepted C# translations.

Levels 65–80 are not being implemented in this task.

Do not begin Level 81 work.

# Core observations supplied by Neal

Neal's current arcade/MAME observations for the next 16-level cycle are:

1. The ordinary tube itself is invisible to the player.
2. Gameplay geometry clearly still exists: the Blaster must continue moving around the tube as though the tube were visible.
3. Tube invisibility must not change gameplay.
4. Overall gameplay speed appears to increase significantly beginning with this cycle.
5. Other than tube invisibility, Neal's current visual assessment is that the color scheme appears to return to the Levels 1–16 scheme.
6. Tanker projectiles must always travel up the tube faster than the Tanker that fired them.

Treat these observations as **ARCADE-OBSERVED / SUPPLIED BY NEAL**, not ROM-backed facts unless independently established by ROM evidence.

Do not use this investigation to challenge the requirement that invisible tube presentation must preserve gameplay/model geometry.

# Primary evidence

Use the Tempest ROM-derived material/disassembly already stored in the local project as the primary source for ROM configuration and speed parameters.

Reuse the established decoding from the Levels 49–64 and earlier ROM investigations rather than rediscovering known table formats or displayed-level-to-parameter-level mappings.

Use current accepted C# implementation only to identify existing PROJECT TRANSLATIONS and architecture.

Existing C# values are not proof of unknown Levels 65–80 ROM values.

Do not search the Internet for another Tempest disassembly when the project-local material answers the question.

Mark any remaining ambiguity honestly.

# Investigation objective

For **each displayed Level 65 through Level 80**, determine as far as direct evidence permits:

## Configuration

1. base/medium/default enemy supply;
2. Hard-difficulty supply where applicable;
3. MaximumTankers;
4. MaximumFlippers;
5. MaximumPulsars;
6. MaximumFuseballs/Fuzzballs;
7. MaximumSpikers;
8. corresponding low-cost minimum/admission parameters where they remain directly available;
9. any relevant aggregate admission limit needed to interpret those maxima.

## Enemy movement/timing

Determine all practical ROM-backed speed/timing parameters needed to explain the apparent difficulty increase:

1. Tanker movement/climb speed;
2. Flipper movement/climb speed;
3. Flipper flip/lane-change rate or cadence;
4. Pulsar movement speed;
5. Pulsar pulse rate/cadence;
6. Fuseball movement speed;
7. Spiker movement speed up/down the tube;
8. enemy projectile speed where applicable;
9. Tanker projectile speed specifically, or the applicable shared projectile-speed mechanism;
10. any directly exposed enemy firing-rate/firing-frequency parameter that clearly changes across this range and can be decoded at low cost.

Separate raw ROM values from practical existing C# translations.

# Important distinction: movement speed versus behavior

This is a speed/timing investigation, not a general enemy-behavior investigation.

For example:

- determine **how quickly** Flippers move/flip, but do not reinvestigate which already-established tube-dependent Flipper directional program they follow;
- determine **how quickly** Spikers move, but do not reinvestigate continuous-growth, retreat, lane selection, lane cycling, firing strategy, or destruction behavior;
- determine **how quickly** Pulsars move/pulse, but do not redesign Pulsar lifecycle behavior;
- determine Tanker movement and projectile speed, but do not redesign Tanker cargo behavior.

Do not infer new fundamental behavioral modes merely because the speeds change.

# Supply and per-species configuration

Use the same evidence discipline as the successful Levels 49–64 investigation.

For each level, report base/medium supply and resulting Hard supply.

For every relevant enemy type, report its independent maximum.

At minimum:

- MaximumTankers
- MaximumFlippers
- MaximumPulsars
- MaximumFuseballs
- MaximumSpikers

Where directly available from the same tables, also report:

- min/admission Tankers
- min/admission Flippers
- min/admission Pulsars
- min/admission Fuseballs
- min/admission Spikers

Do not substitute an aggregate active-enemy gate for species maxima.

Do not add species maxima together and imply that all maximums can coexist.

Do not infer fixed whole-wave species totals from the supply value.

# Complete speed matrix required

Create a dedicated practical speed/timing matrix for Levels 65–80.

At minimum include:

Level | Tanker move | Flipper move | Flipper flip rate | Pulsar move | Pulsar pulse rate | Fuseball move | Spiker move | Enemy/Tanker shot speed | Evidence/confidence

For each field distinguish, where applicable:

- raw ROM byte/value;
- cracked/fixed-point ROM representation;
- existing C# PROJECT TRANSLATION;
- UNRESOLVED host translation;
- PATTERN-BASED CANDIDATE.

Do not collapse different speed mechanisms together simply because the resulting visible speed may appear similar.

# Speed-transition summary

Because Neal perceives a significant gameplay-speed increase, explicitly determine:

1. which speed/timing parameters change at the Level 64 → 65 boundary;
2. which remain unchanged;
3. whether any further speed changes occur inside Levels 65–80;
4. exactly where each internal change occurs;
5. whether each raw ROM value already has an established C# translation;
6. which changes are likely to be materially visible in ordinary gameplay.

Do not merely output 16 repetitive rows.

Summarize stable ranges cleanly.

# Flipper investigation boundaries

Determine:

- raw movement/climb-speed parameter;
- practical existing C# translation if already established;
- raw timing/rate parameter controlling lane flips where directly identifiable;
- whether that flip cadence changes at Level 65 or within Levels 65–80.

Do **not** reinvestigate the established directional/sequential Flipper movement programs for the reusable tube shapes.

Speed/rate is in scope.

Movement-program behavior is out of scope.

# Pulsar investigation

Determine separately:

1. Pulsar movement speed;
2. Pulsar pulse cadence/rate.

Do not assume one parameter controls both.

Identify:

- relevant ROM value/table/routine;
- level ranges;
- existing C# translation when established;
- whether pulse cadence changes at Level 65 or anywhere through Level 80.

Do not perform visual stopwatch calibration if the ROM already establishes the timing.

If ROM timing cannot be translated unambiguously into the C# model, mark the practical translation UNRESOLVED and provide a pattern-based candidate when defensible.

# Tanker movement and projectile-speed requirement

Determine Tanker climb/movement speed across Levels 65–80.

Separately determine the applicable Tanker projectile/enemy-shot speed mechanism.

The later implementation must preserve this gameplay requirement supplied by Neal:

**A Tanker projectile must always travel up the tube faster than the Tanker that fired it.**

If raw ROM interpretation appears to produce an equal or slower projectile relative to the firing Tanker:

- do not silently adopt that relationship;
- flag the discrepancy explicitly;
- identify the raw evidence;
- identify existing C# translations;
- provide a PATTERN-BASED CANDIDATE or practical recommendation when defensible;
- leave the final implementation decision to Neal if evidence remains contradictory.

Do not modify code during this investigation.

# Spiker speed

Determine Spiker movement speed across Levels 65–80.

Identify:

- raw ROM speed;
- cracked/fixed-point representation where established;
- existing C# translation if available;
- speed boundaries;
- whether the Level 64 → 65 transition changes Spiker speed.

Do not reinvestigate accepted Spiker behavior.

The later implementation should reuse accepted behavior unless Neal separately identifies a behavioral change.

# Fuseball speed

Explicitly determine Fuseball/Fuzzball movement speed.

Do not carry forward Levels 49–64 values merely because Fuseball behavior appears unchanged.

Identify any raw ROM change at Level 65 or inside the new range and any existing validated C# translation.

# Enemy firing cadence: low-cost only

If the established ROM parameter tables/routines directly expose enemy firing-rate or firing-frequency values for Levels 65–80 at low investigative cost, report them and identify transitions.

This is particularly useful if a firing-rate change contributes to the increased difficulty.

However:

- do not begin a general firing-AI investigation;
- do not reverse-engineer firing strategy;
- do not turn unclear firing cadence into an open-ended debugging task.

If no clear direct low-cost parameter can be established, classify firing cadence as outside the bounded result and move on.

# Handling inconclusive evidence

An inconclusive result is acceptable.

When direct evidence does not uniquely settle a requested field:

1. label the actual field **UNRESOLVED**;
2. explain why;
3. VSC may suggest a likely value or translation when a defensible pattern exists;
4. label that suggestion **PATTERN-BASED CANDIDATE**;
5. show the actual pattern supporting it;
6. provide HIGH/MEDIUM/LOW confidence with a concise reason;
7. identify reasonable alternatives where applicable;
8. specify exactly what Neal could observe manually in MAME to confirm or reject the candidate.

Pattern analysis may use:

- adjacent levels;
- established parameter ranges;
- earlier/later transitions visible in the same ROM table;
- existing validated translations of identical raw values;
- repeated speed progressions.

Do not invent a candidate merely to fill a table cell.

A PATTERN-BASED CANDIDATE is advisory only and is not authorized automatically for implementation.

# Evidence classifications

Use the project's established evidence classifications carefully:

- ROM-BACKED
- ARCADE-OBSERVED / SUPPLIED BY NEAL
- PROJECT TRANSLATION
- PATTERN-BASED CANDIDATE
- APPROXIMATION
- UNRESOLVED

Do not promote inference into ROM-backed fact.

Do not silently favor current C# values over contradictory direct ROM evidence.

Do not allow reference implementations to override ROM or Neal's arcade evidence.

# Invisible tubes: investigation objective

The ordinary tube is visually invisible to the player in the supplied Levels 65–80 evidence.

The investigation must determine the **least invasive implementation strategy** for reproducing this presentation while preserving gameplay geometry.

The later implementation must preserve:

- full tube/lane topology;
- Blaster movement around the rim;
- spinner control;
- collision geometry;
- spawn lanes;
- enemy movement paths;
- Flipper lane changes;
- player projectile paths;
- enemy projectile paths;
- Spike placement/growth;
- transitions/progression;
- reusable tube-shape behavior.

Tube invisibility is therefore a **rendering/presentation concern**, not removal of gameplay/model geometry.

# Invisible-tube recommendation

Evaluate the existing renderer/architecture and recommend the safest implementation strategy.

Explicitly compare at least these possibilities where they make architectural sense:

1. retain tube geometry but suppress ordinary tube-vector drawing for Levels 65–80;
2. draw ordinary tube vectors in black against the black background;
3. another narrow rendering-only mechanism supported by the existing architecture.

The report should recommend one approach and explain why in terms of:

- gameplay isolation;
- maintainability;
- risk of affecting lane/player highlights or other vectors;
- transitions;
- Super Zapper/presentation interactions where relevant;
- regression risk to Levels 1–64.

Do not implement the recommendation.

Do not remove model geometry.

Do not change projection.

# Important invisible-tube distinction

Investigate whether **all ordinary tube vectors** are absent from player-visible presentation or whether specific gameplay-related lane/highlight vectors remain visible.

Do not assume that “tube invisible” means every vector associated with tube topology must disappear.

Use only the explicitly supplied screenshots and Neal's observation as visual evidence.

If the screenshots do not uniquely establish a particular transient lane/highlight case, call that out rather than inventing a rule.

# Supplied screenshot evidence

Neal has explicitly supplied four MAME screenshots for Level 65:

`C:\Users\nrnob\source\repos\Tempest\TEMP\Screenshots\Level-65 MAME`

Files:

- `MAME-lvl-65-0034.png`
- `MAME-lvl-65-0035.png`
- `MAME-lvl-65-0036.png`
- `MAME-lvl-65-0037.png`

These four screenshots are explicitly authorized visual evidence for this investigation.

Image analysis is permitted **only for these specifically identified screenshots**.

Do not search for, enumerate, inspect, batch-process, or analyze other repository screenshots, images, videos, frames, contact sheets, or visual assets.

Use these screenshots only for:

- invisible-tube presentation;
- determining whether Levels 65–80 visually resemble the established Levels 1–16 color scheme;
- identifying what tube/lane/player-related vectors remain visible when ordinary tube vectors are invisible.

Do not use screenshot appearance to estimate movement speed or timing.

# Color scheme

Do not perform a ROM palette investigation.

Neal's current observation is:

**Other than the invisible tube, Levels 65–80 appear to reuse the Levels 1–16 color scheme.**

Treat this as supplied visual evidence to be checked only against the four authorized screenshots and existing project palette architecture.

The report may state whether the screenshots are visually consistent with that observation.

Do not claim full 16-level color equivalence from four Level 65 screenshots.

Do not derive enemy speed from color evidence.

The later implementation may use the established Levels 1–16 palette infrastructure if supported by this investigation and current architecture.

# Projectile colors

Do not investigate projectile colors unless the supplied screenshots directly contradict accepted previous behavior.

Speed is in scope.

Color changes are not.

# Composition and cargo

As with Levels 49–64, do not start a broad composition or Tanker-cargo investigation.

Use relevant configuration evidence only.

Do not determine fixed whole-wave species totals.

Do not investigate cargo probabilities, new cargo species, or lifecycle unless a direct configuration field makes such information unavoidable for interpreting the requested values.

If broader composition remains only partially verified, say so without turning it into a blocking investigation.

# Other exclusions

Do not investigate:

- new Spiker lifecycle behavior;
- Flipper directional/sequential movement programs;
- new Tanker cargo behavior;
- scoring;
- Super Zapper mechanics;
- audio;
- tube geometry changes;
- projection/perspective recalibration;
- HUD placement;
- Levels 81+;
- unrelated architecture.

Do not launch interactive Tempest.

Do not launch MAME.

# Parameter-transition analysis

Produce a concise transition summary for all investigated configuration and speed parameters.

Identify:

- what changes exactly at Level 65;
- what remains constant from Level 64;
- what changes again inside Levels 65–80;
- exact level boundaries;
- which changes have existing C# translations;
- which require Neal's decision.

The objective is to make one combined Levels 65–80 implementation practical if the evidence supports it.

# Required configuration table

Produce one row for each Level 65–80 containing at least:

Level | Base/Medium Supply | Hard Supply | Max Tankers | Max Flippers | Max Pulsars | Max Fuseballs | Max Spikers | Evidence/confidence

Also report minimum/admission values either per level or as compact ranges.

# Required speed/timing table

Produce one row for each Level 65–80 or compact stable ranges containing at least:

Level/range | Tanker move | Flipper move | Flipper flip rate | Pulsar move | Pulsar pulse rate | Fuseball move | Spiker move | Enemy/Tanker shot speed | Existing C# translations | Evidence/confidence

Do not hide unresolved translations behind raw ROM bytes.

Show both when necessary.

# Supporting evidence

For each requested configuration/speed mechanism, provide enough evidence for reproducibility:

- project-local disassembly source;
- relevant table/routine;
- address/table offset where recoverable;
- applicable parameter range;
- raw values;
- interpretation;
- earlier validated project translation used as a cross-check.

Keep this bounded.

Do not dump large irrelevant disassembly sections.

# Manual follow-up section

If any field remains unresolved, provide a compact Neal follow-up section.

For each unresolved field give:

- level/range;
- unknown fact;
- PATTERN-BASED CANDIDATE if available;
- confidence;
- exact MAME observation that would settle it.

For speed-related manual follow-up, prefer fixed-frame/update comparisons where practical rather than vague “looks faster/slower” instructions.

Do not request manual observations for already direct ROM-backed values unless a genuine ROM-versus-arcade conflict exists.

# Implementation-readiness assessment

At the end, classify the proposed combined Levels 65–80 milestone as:

- **READY**
- **READY AFTER NEAL DECISIONS**
- **NOT READY**

Base this on whether the required configuration, speed/timing translations, and invisible-tube presentation strategy are sufficiently established.

Do not recommend splitting the 16 levels solely because 16 is a large bundle.

If only a small number of translation decisions remain, prefer **READY AFTER NEAL DECISIONS** and list them explicitly.

# Prompt/report records

Follow the established AI-Logs policy.

Save this substantive prompt under an appropriate path such as:

`AI-Logs/Prompts/2026-12-07-level65-80-rom-configuration-speed-investigation-prompt.md`

Create the paired report at:

`AI-Logs/Reports/2026-12-07-level65-80-rom-configuration-speed-investigation-report.md`

The report must include:

1. scope/exclusions;
2. starting repository state;
3. evidence sources;
4. per-level configuration table;
5. minimum/admission findings;
6. speed/timing table;
7. parameter-transition summary;
8. supporting ROM evidence;
9. Tanker-shot/Tanker-speed relationship;
10. unresolved values;
11. PATTERN-BASED CANDIDATES;
12. manual MAME follow-up recommendations;
13. invisible-tube visual findings;
14. invisible-tube implementation recommendation;
15. color-scheme assessment from the explicitly authorized screenshots only;
16. implementation-readiness assessment;
17. confirmation no implementation occurred;
18. final Git/worktree state.

# Repository restrictions

INVESTIGATION ONLY.

Do not modify:

- production C#;
- tests;
- level configuration;
- renderer;
- accepted durable behavior documentation;
- README;
- project/build configuration.

Only the paired AI-Logs prompt/report files required by current project policy may be created/modified.

Do not stage, commit, or push.

Do not reset, restore, stash, clean, rebase, checkout away, overwrite, or otherwise disturb unrelated work.

# Stop condition

Stop when:

1. all required Levels 65–80 configuration fields have supported results or explicit UNRESOLVED status;
2. all required movement/timing fields have supported results or explicit UNRESOLVED status;
3. defensible pattern-based candidates have been supplied where useful;
4. every significant speed transition has been identified;
5. the Tanker/Tanker-shot relationship has been evaluated;
6. the four authorized screenshots have been used only for the permitted visual questions;
7. an invisible-tube implementation strategy has been recommended without changing gameplay geometry;
8. the combined Levels 65–80 implementation readiness has been classified;
9. the paired prompt/report records are complete.

Do not implement Levels 65–80.

Do not begin another investigation automatically.

Do not begin Level 81 work.

Return the results to Neal and wait for Neal's decisions.

TEMPEST-END-LEVEL65-80-ROM-CONFIGURATION-SPEED-INVESTIGATION-COMPLETE
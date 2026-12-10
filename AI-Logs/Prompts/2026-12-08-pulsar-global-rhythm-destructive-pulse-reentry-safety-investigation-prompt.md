# Pulsar Global Rhythm, Destructive-Pulse Synchronization, and Post-Death Re-Entry Safety Investigation

## FAIL-CLOSED PRECHECK

Read this entire substantive task before any project or repository action.

Verify exactly one valid standalone `TEMPEST-END-...` completion token appears on a line by itself and satisfies the current `.github/copilot-instructions.md`.

If the precheck fails, STOP before any repository/project action.

Read and follow the current local `.github/copilot-instructions.md`, especially the authority/freshness, contradiction, bounded-investigation, frozen-compatibility, protected-reference, deterministic-validation, and AI-Log requirements.

# Task class

**READ-ONLY PULSAR BEHAVIOR INVESTIGATION.**

Do not modify production source, tests, Level 200 behavior, Pulsar behavior, rendering, player death/re-entry, or durable accepted documentation.

Only the required paired AI-Logs prompt/report may be created.

Do not stage, commit, or push.

Do not launch Tempest or MAME.

# Current checkpoint

Production Levels 1–99 are accepted/frozen gameplay-level behavior subject to already documented deferred fidelity issues.

Level 200 is DEVELOPMENT-ONLY and now manually verified to remain Pulsar-only, including after Blaster death/re-entry.

Level 200 exists specifically as the controlled environment for observing current Pulsar behavior:

- 25 total Pulsar identities;
- MaximumPulsars = 3;
- no Tankers;
- no Tanker cargo;
- no other enemy species;
- Level 17-compatible Pulsar baseline;
- Level 17 arena/presentation environment;
- normal player death/re-entry;
- normal completion and exit.

Do not alter the diagnostic during this investigation.

# Objective

Investigate the Pulsar pulse mechanism deeply enough to support a later bounded correction.

The investigation has two primary goals:

## A. Global pulse/destructive synchronization

Determine why current C# produces visible Pulsar pulses for which only every other pulse is destructive.

Determine the arcade/ROM behavior needed to ensure that every applicable visible pulse in the Level 17–32 timing family is destructive.

## B. Post-death Blaster re-entry safety

Determine how the arcade prevents Pulsars from creating an unavoidable immediate Blaster death after player death/re-entry while preserving the shared Pulsar rhythm.

If direct ROM evidence does not establish the exact safety mechanism, provide the smallest reasonable PROJECT TRANSLATION candidates that reproduce Neal's arcade-observed safety requirement without disrupting the global pulse rhythm.

Do not implement anything.

# Neal's ARCADE-OBSERVED requirements

Treat the following as direct Neal-supplied MAME/arcade observations at exactly the stated specificity.

## Global synchronization

**All active Pulsars pulse at the same time.**

Pulsars share one common rhythm.

Current C# global synchronization is already correct and must be preserved.

The player's Pulsar strategy depends on learning this rhythm and moving between destructive pulses.

Do not recommend:

- per-Pulsar pulse clocks;
- randomized pulse phases;
- staggered pulses;
- individual phase offsets;
- independent pulse resets on hatch/re-entry.

Any future correction must retain one globally synchronized Pulsar rhythm.

# Level-family timing distinction

Do not assume one flip/pulse relationship applies to all 99 production levels.

Pulsar timing varies by 16-level block.

Different blocks may:

- flip lanes at different rates;
- pulse at different rates;
- use different relationships between lane flips and pulses.

Later blocks therefore must not automatically inherit the Level 17–32 cadence.

# Level 17–32 / Level 200 cadence requirement

Level 200 intentionally uses the Level 17-compatible Pulsar timing family.

For the Level 17–32 MAME family, Neal observes:

**Every Pulsar lane flip is followed by one shared synchronized pulse.**

Therefore the Level 200 target relationship is:

**flip → shared pulse → flip → shared pulse → flip → shared pulse**

There must not be an extra harmless visual pulse inserted between destructive pulses.

There must not be additional pulses between the expected flip-associated pulses.

All active Pulsars participate in the same shared pulse event.

# Destructive-pulse requirement

For Level 200 / the Level 17–32 timing family:

**Every visible shared Pulsar pulse must be destructive.**

Current C# defect:

**Only every other visible pulse is destructive.**

Investigate why.

Required semantic coherence:

- visible pulse active → destructive lane pulse active;
- destructive lane pulse active → corresponding visible pulse presentation active.

There must not be:

- visible-but-harmless pulse events;
- invisible destructive pulse events.

Do not assume the visual renderer is wrong or collision is wrong until current source and ROM behavior establish the first mismatch.

# Post-death safety observation

Neal observes that MAME does **not** put the returning Blaster into a no-win Pulsar scenario.

Current C# can occasionally destroy the Blaster almost immediately after re-entry.

Potential contributing mechanisms include, but are not limited to:

1. a Pulsar pulses immediately when gameplay resumes;
2. a Pulsar enters/re-enters in the Blaster's lane;
3. a Pulsar enters/re-enters in an adjacent lane that immediately threatens the Blaster;
4. Pulsar admission resumes too soon;
5. the shared pulse rhythm resumes at a hazardous phase;
6. player collision becomes active before the player has a meaningful opportunity to regain control;
7. several individually valid timing/order decisions combine into an unavoidable state.

These are investigation hypotheses, not established causes.

Do not select one prematurely.

# Re-entry safety invariant

The target arcade-observed semantic requirement is:

> After Blaster death and re-entry, the player must receive a meaningful opportunity to regain control. Pulsars must not create an unavoidable destructive condition at or immediately adjacent to the returning Blaster before that opportunity exists.

Preserve:

- one shared global Pulsar rhythm;
- existing player controls;
- ordinary Pulsar identity conservation;
- Pulsar population;
- score/lives;
- normal player death/re-entry lifecycle unless evidence establishes a narrow safety mechanism.

Do not solve re-entry safety by permanently weakening Pulsars.

# Evidence sources and freshness

Use the current local repository first.

Primary sources:

- current Pulsar C# implementation;
- current TempestGame update ordering;
- current player death/re-entry lifecycle;
- current collision code;
- current Pulsar rendering/pulsing-lane presentation;
- current Level 200 diagnostic configuration;
- project-local Atari ROM-derived disassembly;
- current durable project documentation;
- latest corrective reports.

Historical Pulsar reports may be consulted only after applying current AI-Log freshness rules.

The historical:

`AI-Logs/Reports/2026-10-30-pulsar-implementation-report.md`

contains useful implementation provenance but is not automatically current arcade authority.

Specifically re-evaluate its claims about:

- global oscillator;
- pulse phase;
- pulse reset;
- visual pulse window;
- destructive pulse window;
- `% 90` pulse amplitude;
- 181-call global phase cycle;
- pulse-clock freezing during `PlayerDying`;
- collision ordering;
- Pulsar re-entry.

Do not copy these assumptions forward without checking current code and stronger evidence.

# ROM investigation: global Pulsar clock

Trace the ROM/disassembly to determine:

1. whether Pulsar pulsing is controlled by one global timer/phase or per-Pulsar state;
2. which state/variable advances the shared pulse rhythm;
3. update frequency;
4. wrap/reset semantics;
5. pulse-active interval/window;
6. visible pulse derivation;
7. destructive/hazard derivation;
8. whether visual and destructive states consume the same underlying pulse state;
9. whether Pulsar lane flipping is synchronized to the pulse clock or uses a separate counter;
10. how `pulse_beat`, `pulsar_fliprate`, or current equivalent fields influence these mechanisms;
11. whether the Level 17–32 family produces a one-flip-to-one-pulse relationship;
12. what changes in later 16-level timing blocks.

Do not turn this into a full-game timing renovation.

Investigate later blocks only enough to distinguish family-specific timing semantics from the Level 17–32 baseline.

# ROM investigation: flip-to-pulse relationship

For Level 17–32 specifically establish, as far as ROM evidence permits:

- lane-flip interval;
- pulse interval;
- phase relationship between a completed flip and the next pulse;
- whether the pulse occurs during, immediately after, or a fixed number of updates after lane transfer;
- whether every completed lane flip produces exactly one pulse;
- whether all active Pulsars flip in synchronization or merely pulse in synchronization;
- whether new Pulsars join the existing shared global phase or alter it.

Distinguish:

- global pulse rhythm;
- each Pulsar's movement/lane state;
- each Pulsar's flip progress;
- visual pulse presentation;
- destructive hazard state.

# Investigate the C# every-other-pulse defect

Trace current source from shared pulse clock through:

- timer update;
- phase normalization/reset;
- visual pulse detection;
- pulse amplitude/glyph deformation;
- pulsing lane rendering;
- lane-boundary rendering;
- destructive collision predicate;
- Pulsar lane/movement state gating;
- any modulo operations;
- any phase windows;
- collision/update ordering.

Explicitly investigate the historical combination:

- 181-call oscillator/reset;
- phase conditions around 70–110;
- amplitude using `phase % 90`.

Determine whether this relationship causes the observed alternate destructive/harmless visible pulse pattern.

Do not assume that it does.

Produce an exact timeline over enough fixed updates to cover at least several consecutive C# visual pulses and identify for each:

- global phase;
- visual pulse state;
- visual amplitude state;
- destructive state;
- Pulsar movement/flip state;
- lane-danger state.

The report should identify the first update/phase at which visual and destructive semantics diverge.

# ROM investigation: Blaster death/re-entry

Trace the ROM path for player death when Pulsars exist.

Determine, where evidence permits:

1. what happens to the global Pulsar pulse clock during Blaster death;
2. whether the global clock advances, freezes, resets, or is masked;
3. what happens to active Pulsars;
4. what happens to Pulsars returned to reserve/incoming state;
5. when Pulsar admission may resume;
6. whether Pulsars can hatch while the Blaster is re-entering;
7. whether Pulsar lane choice excludes the Blaster lane;
8. whether it excludes adjacent lanes;
9. whether the Blaster has a temporary collision/invulnerability gate;
10. when normal player collision is re-enabled;
11. whether pulse damage is temporarily suppressed independently of pulse visualization;
12. update order among:
- Blaster re-entry;
- player-control restoration;
- enemy admission;
- Pulsar movement;
- Pulsar lane flip;
- global pulse update;
- destructive pulse collision;
- ordinary collision.

# Current C# death/re-entry comparison

Document the corresponding current C# ordering:

- pulse-clock behavior during `PlayerDying`;
- enemy freeze/advance policy;
- Level 200 reconstruction behavior;
- Pulsar re-admission timing;
- Pulsar lane selection;
- player re-entry lane;
- player control restoration;
- player vulnerability restoration;
- pulse collision ordering.

Specifically determine whether the historical 60-update global pulse-clock freeze during PlayerDying remains current behavior.

If so, determine whether gameplay can resume inside or immediately adjacent to a destructive shared pulse window.

Do not change anything.

# Preserve Level 200 death/reconstruction correction

The recent Level 200 death/reconstruction correction is accepted for diagnostic isolation:

- all 25 identities remain Pulsars;
- no Tankers appear;
- MaximumPulsars = 3;
- committed diagnostic species survive death/reconstruction.

Do not reopen that correction unless direct evidence shows it causes Pulsar pulse/re-entry safety behavior.

The current report:

`AI-Logs/Reports/2026-12-08-level200-pulsar-only-death-reconstruction-correction-report.md`

is current for diagnostic identity isolation. 2026-12-08-level200-pulsar-only-death-reconstruction-correction-report.md>

# Required no-win scenario analysis

Define a bounded deterministic analysis of dangerous post-death states.

For representative Pulsar placements, evaluate:

- same Blaster lane;
- immediate left adjacent lane;
- immediate right adjacent lane;
- farther lanes;
- one Pulsar;
- two Pulsars;
- three Pulsars;
- several global pulse phases at the instant of death;
- several pulse phases at the instant vulnerability/control returns.

Determine which combinations can produce death before meaningful player action.

Do not simulate hypothetical arcade rules.

Use this analysis first to characterize current C# risk and then compare it to established ROM semantics.

# If ROM evidence establishes the safety mechanism

Report it precisely and recommend implementing that semantic mechanism later.

Examples of result categories are:

- pulse clock continues during death so re-entry occurs at a different phase;
- admission delay;
- post-death enemy-entry gate;
- Blaster vulnerability delay;
- lane exclusion;
- pulse collision suppression;
- update-order difference;
- combination of mechanisms.

These are categories only.

Do not claim any category without evidence.

# If ROM evidence does not establish the safety mechanism

Do not leave the report with only “unknown.”

Provide one or more bounded project-translation candidates ranked by:

1. preservation of global Pulsar rhythm;
2. preservation of Pulsar threat/difficulty;
3. minimal effect on normal active gameplay;
4. narrowness to Blaster re-entry;
5. maintainability;
6. deterministic testability.

Preferred solution characteristics:

- do not reset or stagger individual Pulsars;
- do not randomize pulse phases;
- do not destroy all Pulsars at player death;
- do not permanently weaken the pulse hazard;
- do not globally slow Pulsars merely for re-entry safety.

Possible candidate mechanisms may include a bounded re-entry vulnerability/collision gate, bounded Pulsar admission gate, lane-safety constraint, or another narrow translation.

Recommend only mechanisms justified by the observed requirement and current architecture.

# Required evidence classifications

For every substantive conclusion use current project classifications:

- ARCADE-OBSERVED
- ROM-BACKED
- PROJECT DECISION
- PROJECT TRANSLATION
- REFERENCE-DERIVED
- INFERENCE
- UNKNOWN

Do not promote the historical Incitti-derived implementation into ROM-backed behavior.

# Required report tables

## Pulse semantics table

Include:

Mechanism | ROM Level 17–32 | Current C# Level 200 | Match/conflict | Evidence/confidence

At minimum rows for:

- global/shared clock;
- pulse wrap/reset;
- visual pulse start/end;
- destructive pulse start/end;
- pulse amplitude;
- lane flip cadence;
- flip→pulse relationship;
- synchronization across Pulsars;
- behavior of newly admitted Pulsars.

## Consecutive C# pulse timeline

Include several consecutive observed/simulated C# pulses:

Pulse # | Global phase/range | Visual pulse | Destructive | Flip relationship | Notes

This should make the every-other-pulse bug mechanically obvious.

## Post-death ordering

Include:

Stage | ROM behavior | Current C# behavior | Match/conflict | Confidence

At minimum:

- death begins;
- pulse clock during death;
- Pulsar state during death;
- reconstruction;
- admission resumes;
- Blaster becomes visible;
- player control returns;
- vulnerability returns;
- pulse collision resumes.

# Required findings

The report must answer:

1. Are all Pulsars ROM-backed as globally synchronized?
2. Is current C# global synchronization correct?
3. For Levels 17–32, is one shared pulse expected per lane flip?
4. Why does current C# produce every-other destructive pulse?
5. What is the correct relationship between visual pulse and destructive pulse?
6. How do later 16-level timing families differ conceptually?
7. What happens to the arcade global pulse rhythm during Blaster death?
8. What prevents unavoidable post-reentry Pulsar death in the arcade?
9. Does current C# violate that mechanism?
10. Can the ROM mechanism be translated directly?
11. If not, what project translation best reproduces the observed safety without breaking global rhythm?

# Implementation recommendation

Do not implement.

Provide a bounded next-step recommendation divided into:

## Pulse-synchronization correction

Identify the smallest likely C# layer that should later change.

## Re-entry-safety correction

Identify the smallest likely C# layer that should later change.

State whether both should be implemented together or as two separately manually validated corrections.

# Validation recommendation

Recommend future deterministic tests that prove:

- all active Pulsars remain globally synchronized;
- Level 17–32 Level 200 produces one pulse per lane flip;
- every visible pulse is destructive;
- no invisible destructive pulse exists;
- behavior remains synchronized over many cycles;
- player death at representative pulse phases does not create unavoidable re-entry death;
- Pulsar population/identity remains unchanged;
- repeated Blaster deaths remain safe without permanently weakening Pulsars;
- later timing families remain separately configurable.

Do not create those tests in this investigation.

# Required AI records

Save:

`AI-Logs/Prompts/2026-12-08-pulsar-global-rhythm-destructive-pulse-reentry-safety-investigation-prompt.md`

Create:

`AI-Logs/Reports/2026-12-08-pulsar-global-rhythm-destructive-pulse-reentry-safety-investigation-report.md`

The report must include:

- executive result;
- starting repository state;
- evidence/freshness;
- Neal's exact arcade observations;
- current Level 200 baseline;
- ROM global pulse findings;
- C# global pulse findings;
- Level 17–32 flip/pulse relationship;
- later-block distinction;
- every-other destructive-pulse root cause or precise unresolved point;
- post-death ROM findings;
- current C# post-death ordering;
- no-win-state analysis;
- ROM-backed safety mechanism or ranked project candidates;
- evidence classifications/confidence;
- implementation recommendation;
- future test recommendation;
- confirmation no source/tests/production behavior changed;
- final Git/worktree state.

# Repository restrictions

READ-ONLY investigation.

Do not modify:

- production source;
- tests;
- Level 200;
- Pulsar behavior;
- player death behavior;
- rendering;
- accepted durable documentation;
- production Levels 1–99.

Only the paired AI-Logs records may be created.

Do not stage, commit, or push.

Do not inspect unrelated protected screenshots/videos/recordings or private scratchpads.

# Stop conditions

Stop when:

1. ROM Level 17–32 global Pulsar timing is characterized as far as bounded evidence permits;
2. current C# visible/destructive timing is traced over multiple pulses;
3. the every-other destructive-pulse cause is established or reduced to a precise unknown;
4. flip/pulse relationship is established or clearly classified;
5. global synchronization requirements are preserved;
6. ROM player-death/re-entry behavior has been traced sufficiently;
7. current C# re-entry ordering has been compared;
8. the no-win condition is mechanically characterized;
9. an ROM-backed safety mechanism or bounded project-translation recommendation exists;
10. later 16-level timing families have not been flattened into the Level 17–32 model;
11. no implementation occurred;
12. paired AI records are complete.

Return the findings to Neal and wait for a separate correction authorization.

TEMPEST-END-PULSAR-GLOBAL-RHYTHM-DESTRUCTIVE-PULSE-REENTRY-SAFETY-INVESTIGATION-COMPLETE
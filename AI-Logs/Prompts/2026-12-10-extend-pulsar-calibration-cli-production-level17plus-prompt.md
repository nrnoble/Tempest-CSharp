# Extend Pulsar Calibration CLI Overrides to All Production Levels 17+ and Level 200

## FAIL-CLOSED PRECHECK

Read this entire substantive task before taking any project or repository action.

Locate the unique completion token near the end of this user-provided task.

Verify exactly one complete standalone token beginning with `TEMPEST-END-` appears on a line by itself and satisfies the current `.github/copilot-instructions.md`.

If the precheck fails, STOP before any project or repository action.

Read and follow all current repository/project instructions.

# Task class

**SMALL DEVELOPMENT-DIAGNOSTIC CLI SCOPE CORRECTION.**

The accepted Pulsar implementation is not being redesigned.

Extend these existing diagnostic options:

- `--pulsar-cycle-ms`
- `--pulsar-hazard-ms`
- `--pulsar-audio-rate`

so Neal can use them with **any production direct start at Level 17 or higher**, plus development Level 200.

The purpose is manual diagnosis and MAME calibration.

Do not change the normal omitted-option production defaults.

Do not change enemy counts, composition, gameplay geometry, or progression.

Do not stage, commit, or push.

# Why this correction is needed

The previous Levels 17-32 Pulsar promotion prompt incorrectly instructed VSC to keep these runtime calibration options Level-200-specific.

That restriction was not Neal's intent.

Neal's intent is:

> These are development diagnostics for investigating suspected Pulsar behavior problems. They should be usable on any production Level 17+ so individual Pulsar timing/audio variables can be changed independently while comparing the game against MAME.

This does NOT mean production gameplay depends on command-line options.

Normal production behavior still comes from typed production configuration.

The CLI options are optional DEVELOPMENT-ONLY overrides.

# Supported scope

Accept all three Pulsar calibration options on:

- production Levels 17-99;
- development Level 200.

Reject them on:

- production Levels 1-16;
- unrelated standalone diagnostics/scenarios where no supported production/start-level semantics exist;
- playback when the recording owns the effective startup values, according to the existing recording/playback architecture.

Do not require that a particular selected Level 17-99 wave actually contains a Pulsar before accepting the options.

These are calibration diagnostics.

If a supported Level 17+ wave produces no Pulsar during that run, the Pulsar-specific override may simply have no visible/audible effect.

Do not mutate the wave merely to force a Pulsar to appear.

# Supported startup selectors

Inspect current CLI conventions and support the options with the ordinary production direct-start forms that currently represent Levels 17+.

At minimum support:

`--start-level N`

for N = 17 through 99.

If current `--level N` remains a parallel supported production direct-start selector for those levels, support the same Pulsar diagnostic overrides there too.

Do not create inconsistent behavior where one ordinary direct production selector accepts the options and the other rejects them without a documented architectural reason.

Preserve existing mutual-exclusion rules between `--level` and `--start-level`.

# Option 1: --pulsar-cycle-ms

Semantic meaning:

**override the effective total global Pulsar cycle duration for this run.**

This controls:

- overall Pulsar pulse frequency;
- safe interval length after subtracting the effective hazard interval;
- shared Pulsar rendering/deformation-cycle duration where the promoted Pulsar behavior uses that global cycle.

It does NOT directly control individual sound duration.

Example diagnostic intent:

`--pulsar-cycle-ms 1500 --pulsar-hazard-ms 266.667`

means:

- same approximate individual unsafe pulse;
- same individual reference sound;
- shorter safe interval;
- pulses occur more frequently.

# Option 2: --pulsar-hazard-ms

Semantic meaning:

**override the effective duration of one destructive/unsafe Pulsar pulse for this run.**

After deterministic fixed-step quantization, this controls:

- destructive simulation interval;
- visual unsafe interval;
- full-peak deformation hold;
- unsafe lane presentation duration;
- semantic pitch-preserved Pulsar audio preparation target.

It does NOT automatically change the total cycle unless structural validation requires:

`hazard < cycle`.

# Option 3: --pulsar-audio-rate

Semantic meaning remains:

**low-level DEVELOPMENT-ONLY post-preparation Raylib pitch/playback-rate A/B diagnostic.**

Default:

`1`

At 1:

- prepared/baseline Pulsar sound plays normally.

At a non-1 value:

- simulation timing is unchanged;
- the prepared sound receives the existing deliberate coupled Raylib pitch/rate override;
- startup should retain the existing warning/diagnostic semantics if currently implemented.

Do not turn this into the semantic duration control.

# Normal production defaults remain authoritative

If none of these options is supplied:

- Levels 17-32 use the newly promoted accepted Pulsar production behavior/configuration;
- Levels 33-99 retain whatever current typed Pulsar behavior/timing configuration they already possess.

Do not silently promote the Level 17-32 120/16/104 timing to Levels 33-99 merely because the options become available there.

**CLI availability is not production-default promotion.**

This distinction is critical.

# Levels 33-99

The options must be usable there for diagnosis even though their production Pulsar defaults may differ or may still require future fidelity work.

For every Level 33-99 direct production start:

- omitted option -> current production behavior;
- supplied cycle override -> override only cycle timing for that run;
- supplied hazard override -> override only hazard timing for that run;
- supplied audio-rate override -> override only audio playback rate for that run.

Do not replace:

- enemy supply;
- type composition;
- Pulsar maximum;
- movement parameters;
- palette;
- wave-selection policy;
- cargo;
- any non-Pulsar level data.

# Structural validation

Preserve or generalize the established validation:

- values must be finite where applicable;
- cycle duration > 0;
- hazard duration > 0;
- audio rate > 0;
- effective hazard updates < effective cycle updates;
- safe interval must remain positive.

Do not silently clamp invalid configurations.

Reject them with a clear error before interactive startup.

# Fixed-step semantics

Continue converting requested milliseconds to deterministic fixed simulation updates.

Startup diagnostics should report:

- requested cycle ms;
- effective cycle updates;
- effective nominal cycle ms;
- requested hazard ms;
- effective hazard updates;
- effective nominal hazard ms;
- safe updates;
- effective nominal safe ms;
- audio rate;
- audio preparation mode where available.

Do not imply sub-update simulation precision.

# Runtime override ownership

Prefer one resolved runtime Pulsar configuration created from:

**production level defaults + optional diagnostic overrides**

Do not mutate immutable production LevelConfiguration objects globally.

Do not rewrite the level table.

Do not allow an override on Level 17 to leak into Level 18 after progression unless that is explicitly how current runtime diagnostics are designed.

Inspect and choose the safer semantic behavior.

Preferred rule:

A command-line Pulsar override supplied for a production direct-start session remains an explicit runtime diagnostic for the resulting campaign session only if current architecture already treats comparable diagnostics that way.

Otherwise scope it to the explicitly started level and document that behavior.

Do not guess.

Identify current diagnostic-override lifetime conventions first.

# Natural progression

This needs an explicit decision based on the current runtime architecture.

If Neal starts:

`--start-level 17 --pulsar-cycle-ms 1500`

determine whether the established diagnostic philosophy implies:

A. the override remains active as play naturally advances through later production levels;

or:

B. the override applies only to the explicitly requested starting level and later levels return to their production defaults.

Inspect comparable runtime calibration diagnostics and existing project conventions.

Prefer consistency.

Document the chosen behavior clearly.

Do not silently produce an accidental hybrid.

# Recommended override lifetime if no stronger convention exists

If current architecture does not establish a clear precedent:

**retain the explicitly requested Pulsar overrides for the entire live production session from Level 17 onward.**

Reason:

The purpose is diagnostic comparison.

Neal may deliberately want to play several later levels with one controlled Pulsar variable held constant.

This is a PROJECT DIAGNOSTIC behavior, not a production default.

Recording must preserve enough startup metadata to reproduce it.

# Recording

Extend the existing Level 200 effective Pulsar recording metadata semantics to supported production Level 17+ recordings.

When recording a production session launched with Pulsar overrides:

persist the effective:

- cycle updates;
- hazard updates;
- audio-rate diagnostic.

Do not persist raw decimal strings if current recording architecture already stores effective fixed-step values.

Do not store PCM.

Do not change enemy/wave metadata merely because an override exists.

# Recording without overrides

Normal production recordings without Pulsar CLI overrides should preserve their current behavior and schema semantics.

If optional Pulsar timing fields are not currently appropriate for ordinary production recordings, extend validation carefully and backward-compatibly.

Do not force old recordings to acquire new fields.

# Visible playback

Playback owns its recorded startup/runtime diagnostic configuration.

A recording created with Level 17+ Pulsar overrides must reproduce the same effective Pulsar timing/audio diagnostic behavior automatically.

Do not require the user to repeat:

- `--pulsar-cycle-ms`
- `--pulsar-hazard-ms`
- `--pulsar-audio-rate`

during playback.

Reject conflicting playback overrides consistently with current recording ownership rules.

# Headless playback

Restore the same effective simulation timing.

Remain silent through the existing silent-audio architecture.

Do not initialize Raylib audio merely because the recording contains an audio-rate diagnostic value.

# Existing Level 200 behavior

Preserve all existing Level 200 support.

These commands must continue working:

`--start-level 200 --pulsar-cycle-ms ...`

`--start-level 200 --pulsar-hazard-ms ...`

`--start-level 200 --pulsar-audio-rate ...`

Do not regress:

- recording;
- visible playback;
- headless playback;
- mixed stress wave;
- admission behavior;
- white/green rendering;
- SoundTouch preparation.

# Production Levels 17-32

Preserve the manually accepted promoted Pulsar behavior.

CLI overrides affect only the selected diagnostic parameter values.

Do not change their normal defaults.

Do not change their per-level enemy supply/composition/maxima/cargo.

# Production Levels 33-99

Do not alter their normal Pulsar timing defaults in this milestone.

Only make the existing runtime Pulsar subsystem override-capable.

If a later level currently uses a materially different internal Pulsar mechanism that cannot safely consume the shared runtime override:

STOP and identify the exact incompatibility.

Do not force the override through an incompatible path.

This is the main investigation guardrail.

# Required read-only compatibility audit

Before editing:

For representative levels across the supported range inspect current Pulsar timing ownership:

- Level 17;
- Level 32;
- Level 33;
- Level 48;
- Level 49;
- Level 64;
- Level 65;
- Level 80;
- Level 81;
- Level 96;
- Level 99;
- Level 200.

Determine:

- current production cycle owner;
- current hazard owner;
- current audio preparation path;
- whether the shared runtime configuration can override them safely.

Do not research arcade timing.

This is code-architecture compatibility only.

If all supported levels already consume the same runtime pulse subsystem, say so and proceed.

# Parser tests

Add tests showing acceptance on representative levels:

- 17;
- 32;
- 33;
- 64;
- 65;
- 81;
- 99;
- 200.

Test all three options independently and together.

Verify rejection on:

- Level 1;
- Level 16;
- unsupported/invalid level;
- malformed values;
- duplicate conflicting arguments according to existing parser conventions.

# Timing-independence tests

On a representative Level 17-32 production level:

## Cycle-only override

Change `--pulsar-cycle-ms`.

Verify:

- cycle changes;
- safe interval changes;
- hazard unchanged;
- prepared audio unchanged;
- enemy wave unchanged.

## Hazard-only override

Change `--pulsar-hazard-ms`.

Verify:

- hazard changes;
- safe interval changes correspondingly;
- total cycle unchanged;
- SoundTouch semantic target changes;
- enemy wave unchanged.

## Audio-rate-only override

Verify:

- simulation cycle unchanged;
- hazard unchanged;
- wave unchanged;
- only post-preparation audio playback rate changes.

# Levels 33+ representative tests

For at least one representative production level from each existing timing/configuration family:

- run with no override and capture existing effective values;
- run with cycle override;
- run with hazard override;
- prove original production defaults are restored when the override is absent.

Do not assert their defaults from memory.

Read actual configuration.

# Wave preservation

For representative and boundary production levels, prove overrides do not change:

- supply;
- species eligibility;
- type maxima;
- Tanker cargo;
- Spikes;
- movement speeds/programs;
- geometry;
- palette;
- progression identity.

# Runtime smoke

Run bounded headless/runtime smoke for:

- Level 17 with overrides;
- Level 32 with overrides;
- Level 33 with overrides;
- one 65-80 level;
- one 81-99 level;
- Level 99;
- Level 200.

Exercise enough updates to reach Pulsar behavior where practical.

If a selected deterministic wave does not produce a Pulsar within the bound, still verify startup/configuration resolution and choose one additional deterministic representative that does.

Do not alter the wave merely to force a Pulsar.

# SoundTouch validation

For a production Level 17+ diagnostic hazard override that differs from 266.667 ms:

verify startup selects pitch-preserved preparation where supported by the existing audio architecture.

Do not activate a new production default.

For baseline hazard duration:

verify original source bypass remains selected.

# Live UI

A broad live-UI investigation is not required.

Neal has already manually accepted the promoted Levels 17-32 behavior.

If the option extension can be validated through parser/runtime/configuration seams, do so.

A single bounded live check on one production Level 17+ with an exaggerated cycle override is optional if current tools can do it safely.

Do not let Computer Use/UI automation become a blocker for this small CLI milestone.

# Help text / README

Update command-line help and relevant development documentation.

Make clear:

- options are DEVELOPMENT-ONLY;
- supported on production Level 17+ and Level 200;
- omitted options preserve normal production defaults;
- cycle and hazard control different concepts;
- audio rate is a low-level A/B override.

Include concise examples.

# Suggested manual commands

Provide Neal examples after implementation.

## Level 17 baseline production

`dotnet run --project src/Tempest.Game -- --start-level 17 --lives 20`

## Level 17 cycle-only diagnostic

`dotnet run --project src/Tempest.Game -- --start-level 17 --lives 20 --pulsar-cycle-ms 1500`

## Level 17 hazard-only diagnostic

`dotnet run --project src/Tempest.Game -- --start-level 17 --lives 20 --pulsar-hazard-ms 400`

## Level 17 all diagnostics

`dotnet run --project src/Tempest.Game -- --start-level 17 --lives 20 --pulsar-cycle-ms 2000 --pulsar-hazard-ms 266.667 --pulsar-audio-rate 1`

## Later-level diagnostic

Provide examples for:

- one 33-64 level;
- one 65-80 level;
- one 81-99 level.

Do not imply supplied values are correct arcade tuning.

They are diagnostic examples only.

# Manual acceptance objective

Neal should be able to use the options to isolate suspected Pulsar behavior differences on any production Level 17+.

Examples:

- hold hazard duration constant while varying cycle frequency;
- hold total cycle constant while varying destructive duration;
- deliberately alter audio playback rate without altering simulation;
- record a calibration run and play it back exactly.

# Required records

Save:

`AI-Logs/Prompts/2026-12-10-extend-pulsar-calibration-cli-production-level17plus-prompt.md`

Create:

`AI-Logs/Reports/2026-12-10-extend-pulsar-calibration-cli-production-level17plus-report.md`

Report must include:

- Neal's clarified intent;
- explanation that previous Level-200-only restriction came from the prior prompt;
- architecture compatibility audit across Level 17+ families;
- override lifetime decision;
- parser changes;
- runtime resolution changes;
- recording schema/metadata behavior;
- playback behavior;
- Level 200 regression;
- production default preservation;
- Levels 17-32 accepted behavior preservation;
- Levels 33-99 default preservation;
- wave-preservation evidence;
- SoundTouch interaction;
- source/tests/docs changed;
- focused test results;
- full suite;
- Release build;
- manual commands;
- manual acceptance PENDING;
- no staging, commit, or push.

# Validation

Run bounded:

1. compatibility audit;
2. parser acceptance Level 17+ / 200;
3. parser rejection Level 1-16;
4. cycle-only override tests;
5. hazard-only override tests;
6. audio-rate-only tests;
7. combined-option tests;
8. invalid structural combination tests;
9. production-default restoration tests;
10. representative Levels 33+ family tests;
11. Levels 17-32 promoted-behavior regression;
12. Level 200 regression;
13. wave-preservation tests;
14. recording serialization/deserialization;
15. visible playback startup;
16. headless playback;
17. SoundTouch baseline/prepared path tests;
18. bounded representative runtime smoke;
19. full solution test suite;
20. fresh non-incremental Release build;
21. `git diff --check`.

# Git scope

Implementation and validation only.

Do not stage, commit, or push.

# Stop conditions

Stop when:

1. all three options are accepted for production direct starts Level 17-99 and Level 200;
2. Levels 1-16 reject them;
3. omitted options preserve current production defaults;
4. cycle override affects cycle/frequency only;
5. hazard override affects unsafe duration/audio preparation target only;
6. audio-rate override remains simulation-independent;
7. enemy supply/composition/maxima remain unchanged;
8. Levels 17-32 accepted Pulsar behavior remains intact;
9. Levels 33-99 normal defaults remain intact;
10. SoundTouch integration remains correct;
11. recordings persist effective diagnostic configuration where required;
12. visible/headless playback restores it;
13. Level 200 remains intact;
14. tests/build/check pass;
15. documentation and paired AI records are complete;
16. Neal receives useful Level 17+ diagnostic examples.

Do not retune production levels.

Do not propagate Level 17-32 defaults to Levels 33+.

Do not alter enemy waves.

Do not commit or push.

TEMPEST-END-EXTEND-PULSAR-CALIBRATION-CLI-PRODUCTION-LEVEL17PLUS-COMPLETE
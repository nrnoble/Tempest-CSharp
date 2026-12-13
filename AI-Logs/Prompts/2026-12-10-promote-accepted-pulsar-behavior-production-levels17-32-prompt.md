# Promote Accepted Level 200 Pulsar Behavior to Production Levels 17-32

## FAIL-CLOSED PRECHECK

Read this entire substantive task before taking any project or repository action.

Locate the unique completion token near the end of this user-provided task.

Verify exactly one complete standalone token beginning with `TEMPEST-END-` appears on a line by itself and satisfies the current `.github/copilot-instructions.md`.

The purpose of this check is to detect an incomplete/truncated user task, not appended agent/system context.

If exactly one valid complete token cannot be established:

STOP before any project or repository action and explain why.

Read and follow all current repository/project instructions before proceeding.

# Task class

**BOUNDED PRODUCTION PULSAR-BEHAVIOR PROMOTION: LEVELS 17-32 ONLY.**

Promote the manually accepted fundamental Pulsar behavior and parameters from development Level 200 into production Levels 17 through 32 inclusive.

Do not change the wave configuration of Levels 17-32.

Each production level retains its own existing:

- enemy supply;
- enemy-type composition;
- enemy maxima/limits;
- Tanker policy;
- Tanker cargo policy;
- Flipper policy;
- Spiker policy;
- Fuseball policy;
- Spike policy;
- enemy movement programs;
- projectile policy;
- tube geometry;
- palette identity;
- progression identity;
- presentation calibration;
- existing level-specific behavior.

Only the accepted shared Pulsar subsystem behavior/parameters are promoted.

Do not stage, commit, or push in this implementation milestone.

Manual acceptance is required before a separate closeout authorization.

# Baseline authority

Start from the current local pushed `master`.

Before editing:

1. record branch;
2. record HEAD;
3. record upstream;
4. verify local HEAD/upstream relationship;
5. inspect `git status --short --branch`;
6. confirm the accepted Pulsar closeout commit is present in local history.

Expected accepted closeout commit from the prior milestone:

`10a220519361921a2326276a04324bdd2770c4a3`

Commit message:

`Finalize Level 200 Pulsar fidelity and audio preparation`

If the current local history does not contain that accepted closeout commit:

STOP and report the discrepancy.

Do not reset, clean, stash, or rewrite local history.

# Neal's explicit production requirement

For production Levels 17 through 32:

> Use the same accepted Pulsar behavior parameters that are currently used by Level 200.

Each production level still retains its own unique enemy counts and type composition.

This is an explicit project decision from Neal.

Do not reopen whether Level 18, Level 19, etc. should have different Pulsar parameters within this range.

For this milestone:

**Levels 17-32 share the accepted Level 200 Pulsar subsystem parameters.**

# Critical separation: behavior versus wave configuration

The Level 200 mixed stress diagnostic deliberately reused Level-17-style enemy composition for testing.

Do NOT copy Level 200's mixed wave configuration into production Levels 18-32.

Do NOT globally set production Levels 17-32 to:

- supply 20;
- MaximumPulsars 5;
- MaximumTankers 1;
- MaximumFlippers 3;
- Level 17 composition.

Those values remain whatever each production level already defines.

If a production level has a different Pulsar maximum, preserve that level's existing maximum unless the accepted Pulsar subsystem specifically owns that value.

Neal's instruction is:

**shared Pulsar behavior parameters, unique per-level wave configuration.**

No production enemy count/composition should change merely because Pulsar behavior becomes shared.

# First phase: read-only ownership audit

Before editing production source, inspect current local code and classify every Level-200-specific Pulsar behavior into one of:

## A. Promote to Levels 17-32

Fundamental accepted Pulsar behavior/parameter.

## B. Remain Level-200-only

Diagnostic infrastructure, CLI calibration, exact-tick capture, development-only startup, mixed stress-wave scaffolding, etc.

## C. Already shared

No production change required.

## D. Per-level wave data

Must remain unique to each Level 17-32 configuration.

Create a concise ownership table in the report before/after implementation.

Do not perform another ROM/MAME investigation.

The accepted behavior is already established.

# Shared production Pulsar timing for Levels 17-32

Promote the accepted Level 200 working Pulsar timing to production Levels 17-32:

- total cycle = 120 fixed updates;
- nominal cycle duration = 2000 ms;
- destructive/unsafe interval = 16 fixed updates;
- nominal unsafe duration = approximately 266.667 ms;
- safe interval = 104 fixed updates;
- nominal safe duration = approximately 1733.333 ms.

Classification:

**MANUALLY ACCEPTED PROJECT CALIBRATION / PROJECT TRANSLATION.**

Do not call these arcade-exact timing values.

Neal may fine-tune them later.

Do not alter production Levels 33+.

# Shared global cycle behavior

Promote the accepted model:

- one shared global Pulsar rhythm;
- one rendering/deformation cycle per global cycle;
- one destructive pulse per cycle;
- all active Pulsars share the same cycle phase;
- no per-Pulsar pulse oscillator;
- pulse frequency is independent from individual pulse sound character.

The 120-update cycle governs the shared Level 17-32 production Pulsar rhythm.

# Rendering/deformation behavior

Promote the accepted Pulsar deformation behavior to Levels 17-32:

- exactly one full deformation peak per complete global cycle;
- Pulsar reaches full peak at destructive-pulse start;
- full peak remains for the complete 16-update destructive interval;
- Pulsar spatial movement continues during peak hold;
- safe portion contains the accepted decline / flat-minimum / rebuild progression;
- no free-running secondary oscillator;
- rendering phase derives from the shared global Pulsar cycle.

Do not redesign glyph geometry.

Do not change tube geometry.

# Pulsar glyph colors

Apply the accepted Level-17-family behavior to production Levels 17-32:

- safe Pulsar glyph = the accepted yellow presentation;
- destructive Pulsar glyph = white.

Do not implement the previously deferred subtle yellow-to-white transitional fade in this milestone.

Do not infer color behavior for Levels 33+.

# Unsafe lane behavior

Promote the accepted unsafe-lane presentation to Levels 17-32.

For an eligible Pulsar lane during the destructive interval:

- both longitudinal boundaries use the shared pulse-warning color phase;
- both borders of one lane always share the same color;
- all unsafe Pulsar lanes use the same global phase;
- near/top rim connector spanning each unsafe lane is suppressed throughout the destructive pulse;
- ordinary lane/rim presentation returns immediately at safe phase.

# White/green warning phase

For Levels 17-32, use the accepted Level 200 / Level-17-family candidate:

- destructive indexes 0-1: white;
- 2-3: green;
- 4-5: white;
- 6-7: green;
- 8-9: white;
- 10-11: green;
- 12-13: white;
- 14-15: green.

All unsafe lanes switch together.

Do not:

- phase individual Pulsars differently;
- make opposite borders different colors;
- apply a gradient;
- alter the Pulsar glyph between white/green.

The Pulsar glyph remains white throughout the destructive interval.

# Destructive eligibility

Promote the corrected accepted eligibility semantics.

The shared Level-17-style foundation is:

`height > 16 && destructive/global pulse active`

Outer-rim arrival is NOT required.

Do not reintroduce:

`Height >= Level.Depth`

as a destructive eligibility condition.

Preserve the accepted actual-lateral-transition exclusions.

A Pulsar that is genuinely transitioning laterally between lanes is:

- not destructive during the active transition;
- does not receive an unsafe lane presentation during the ambiguous transition.

Once the Pulsar fully occupies one lane again, ordinary pulse eligibility resumes.

Do not reinterpret "fully landed in the lane" as "at the outer rim."

# Lane flipping during destructive pulse

Preserve the accepted behavior:

- a Pulsar already settled/associated with one lane when the pulse begins does not initiate a new lane flip during the destructive interval;
- a Pulsar already in a lateral transition remains non-destructive until the transition completes according to current state semantics;
- existing movement not related to starting a new lane flip continues normally.

Do not alter player-relative lane-selection strategy unless mechanically required to enforce the accepted pulse gate.

# Pulsar materialization/admission

Promote the accepted safe-cycle-boundary Pulsar admission rule to production Levels 17-32.

A newly materializing Pulsar may newly enter the tube only at:

**destructive pulse -> safe-cycle transition**

Do not allow a new Pulsar to enter:

- during the destructive interval;
- halfway through the safe interval;
- on the final safe update immediately before the next destructive interval.

If a Pulsar becomes ready at any other time:

- retain its unresolved identity;
- wait until the next safe-cycle start.

If Pulsar capacity is full at safe-cycle start:

- no Pulsar admission occurs;
- obligation stays unresolved;
- if capacity opens later during the same safe cycle, still wait until the next safe-cycle start.

Do not apply this Pulsar-specific admission gate to Tankers, Flippers, Fuseballs, or Spikers merely because they coexist on a production level.

# First Pulsar startup

When the first Pulsar becomes eligible/materializes in a production Level 17-32 wave:

- establish/join the accepted initial complete safe-cycle behavior;
- do not immediately begin a destructive pulse;
- player gets the full safe portion before the first destructive event involving the newly established Pulsar rhythm.

If current production architecture already has an active shared rhythm before first Pulsar admission, inspect the accepted Level 200 implementation and promote the semantic behavior cleanly rather than resetting unrelated global state arbitrarily.

Do not invent per-level startup behavior.

# Death/reconstruction

Promote the accepted Pulsar admission safety across normal production death/re-entry for Levels 17-32.

After death/reconstruction:

- unresolved Pulsar identity remains conserved according to each level's established ledger/reconstruction policy;
- any newly materializing Pulsar still waits for safe-cycle start;
- existing level-specific non-Pulsar reconstruction remains unchanged;
- do not convert Tankers/Flippers/etc. into Pulsars;
- do not apply Pulsar timing gates to other species;
- do not add player invulnerability or a new grace period.

The accepted Pulsar safe-boundary admission is the safety mechanism being promoted.

# Each level keeps its own Pulsar maximum

This is important.

Level 200's mixed stress diagnostic was used to exercise up to 5 Pulsars.

Do NOT blindly set MaximumPulsars = 5 for all Levels 17-32 unless the existing production level already specifies 5.

For every Level 17-32 production configuration:

- preserve its current Pulsar maximum/limit;
- preserve current selector/composition limits;
- preserve current enemy supply.

The shared promotion controls **when and how Pulsars behave**, not how many each level contains.

If current source lacks a clear per-level Pulsar limit for some level:

STOP and report the exact gap rather than substituting Level 200's value.

# Preserve all per-level wave identity

Before editing, snapshot/document for each Level 17-32:

- displayed level;
- enemy supply;
- allowed enemy species;
- Pulsar limit;
- Tanker limit;
- Flipper limit;
- Fuseball limit;
- Spiker limit;
- Tanker cargo policy;
- Spike state/presence;
- active-enemy gate;
- relevant level movement policy identifiers.

After implementation, assert these remain identical.

Do not manually transcribe numbers into duplicated test data if existing configuration objects can be compared structurally.

# Audio behavior

Promote the accepted semantic Pulsar audio behavior for Levels 17-32.

The individual Pulsar sound must retain the same recognizable pitch/character.

For the promoted 16-update unsafe duration:

- effective target is approximately 266.666667 ms;
- this matches the authoritative source `sfx/pulse.wav`;
- use the accepted original-audio baseline bypass;
- no SoundTouch processing is necessary for Levels 17-32 under this accepted duration;
- Raylib playback rate remains 1.0.

Unsafe starts:

- exactly one shared Pulsar sound event begins.

Safe phase:

- no Pulsar pulse sound event.

Multiple Pulsars do not trigger multiple sound events.

Do not use audio completion to control collision or simulation.

# Reusable SoundTouch infrastructure

Preserve the production SoundTouch pitch-preserving preparation architecture for future timing families.

Do not remove it merely because Levels 17-32 currently use the baseline source duration.

Do not activate non-baseline SoundTouch stretching on Levels 17-32 unless their effective unsafe duration differs from the baseline after implementation.

Do not set Levels 33+ timing.

# Production audio has no CLI dependency

The production Levels 17-32 behavior must not depend on the Level-200-only calibration CLI being present.

The production level family should receive its accepted timing through typed production configuration/policy.

Do not make production gameplay parse or read Level-200 command-line values.

# Level 200 remains available

Do not remove or weaken Level 200.

It remains the development calibration/stress diagnostic.

Its CLI controls remain:

- `--pulsar-cycle-ms`
- `--pulsar-hazard-ms`
- `--pulsar-audio-rate`

Level 200 may continue to override its development calibration independently.

Production Levels 17-32 should use typed accepted defaults and should not inherit arbitrary Level 200 runtime overrides.

# Architecture: shared Pulsar timing policy preferred

Avoid copying 120/16/104 constants into sixteen separate level definitions if a clearer shared family policy can own them.

Prefer a typed production Pulsar behavior/timing policy representing the Levels 17-32 family.

Possible conceptual ownership:

`PulsarBehaviorConfiguration`

or the narrowest existing equivalent.

It should make clear:

- CycleUpdates
- HazardUpdates
- safe derived from cycle-hazard
- lane warning phase policy
- materialization boundary policy
- audio target duration semantics.

Do not over-architect the entire enemy system.

Keep the change focused on Pulsar behavior ownership.

# Remove Level-200-only gating from promoted fundamentals

Audit current accepted Pulsar code for checks equivalent to:

- `DisplayedLevel == 200`
- `IsDevelopmentOnly`
- Level-200-specific presentation policies
- Level-200-specific audio configuration gates
- Level-200-specific admission gates
- Level-200-specific deformation logic.

For every such gate:

1. determine whether it owns a promoted fundamental behavior;
2. if yes, replace with a typed policy applying to production Levels 17-32 plus Level 200;
3. if it is diagnostic-only, leave it Level-200-only.

Do not simply remove every Level-200 condition globally.

# Production palette/color ownership

Levels 17-32 are explicitly authorized to use the accepted Level-200 Pulsar behavior parameters for this family.

Use the current accepted yellow/white glyph and white/green lane pulse presentation across Levels 17-32.

Do not extrapolate that palette pair to Levels 33+.

Do not rebuild palettes.

Reuse existing color constants/palette roles where available.

# Rendering-path authority

Use the current known-good production/shared renderer path established during the Level 200 work.

Do not reintroduce alternative Level-200 primitive resolvers or speculative overlays.

The promoted production levels and Level 200 should share the authoritative Pulsar lane/rim rendering mechanism where behavior is identical.

Do not change unrelated rendering order.

# Required pre-change inventory test

Before implementation, capture structural snapshots of Levels 17-32 wave configuration.

After implementation, assert equality for all non-Pulsar-behavior properties.

The test should fail if this milestone accidentally changes:

- supply;
- composition;
- maxima;
- cargo;
- geometry;
- Spike configuration;
- non-Pulsar behavior ownership.

# Required timing tests

For every production Level 17-32:

- CycleUpdates = 120;
- HazardUpdates = 16;
- SafeUpdates = 104;
- one global shared cycle;
- hazard repeats at correct cycle boundary.

Do not test literal wall-clock audio-device duration as simulation truth.

# Required rendering tests

For representative and boundary levels:

- Level 17;
- Level 18;
- at least one mid-family level;
- Level 31;
- Level 32.

Verify:

- yellow safe Pulsar;
- white destructive Pulsar;
- full peak held for all 16 hazard updates;
- white/green 2-update phase alternation;
- all unsafe lanes share phase;
- near/top rim suppression throughout hazard;
- safe restoration;
- below-rim eligibility;
- lateral transition exclusion.

Then add shared-policy tests establishing all Levels 17-32 select the same behavior configuration.

# Required admission tests

For representative production Levels 17, 18, a middle level, and 32:

- ready Pulsar during hazard waits;
- ready Pulsar mid-safe waits;
- ready Pulsar at safe-cycle start may materialize subject to that level's existing capacity;
- capacity opening mid-safe does not cause immediate Pulsar admission;
- waiting identity is conserved;
- other species retain their ordinary admission behavior.

# Required per-level composition regression

For all 16 levels, prove pre/post equality of:

- total supply;
- allowed species;
- type maxima;
- Tanker cargo behavior;
- active enemy gate.

Use actual current Level 17-32 values.

Do not write expected values from memory.

# Death/re-entry tests

Exercise Pulsar-containing production configurations across several family members, including Level 17 and Level 32.

Verify:

- unresolved identity conservation;
- Pulsar materialization boundary after reconstruction;
- non-Pulsar reconstruction unchanged;
- no unavoidable immediate Pulsar admission immediately before hazard;
- shared pulse rhythm remains coherent after re-entry.

Do not claim complete playability from tests alone.

# Audio tests

For every Level 17-32 production level with Pulsars possible:

- unsafe start dispatches one PulsarPulse event;
- unsafe interval causes no retrigger;
- safe interval causes no PulsarPulse event;
- multiple Pulsars still produce only one global event;
- baseline audio preparation/original-source path selected for effective 16-update hazard;
- playback rate = 1.0.

Do not initialize physical Raylib audio in headless unit tests.

# SoundTouch regression

Keep focused tests proving future non-baseline preparation still works.

The production family using baseline bypass must not break reusable SoundTouch infrastructure.

# Level 200 regression

Run the accepted Level 200 suite.

Protect:

- 2000/266.667 calibration;
- mixed stress wave;
- MaximumPulsars 5 development configuration;
- white/green rendering;
- safe-boundary admission;
- recording/playback;
- CLI controls;
- pitch-preserved preparation diagnostics.

# Recording/playback

Do not change existing recording schemas merely because production Levels 17-32 now share promoted behavior.

Existing production recordings should continue using their recorded startup/input semantics.

Level 200 recording/playback must remain intact.

If accepted existing production playback recordings traverse Levels 17-32, run them as regression evidence.

Do not regenerate user recordings.

# Live-UI validation

The repository now has bounded live-UI observability capability that materially improved correctness during the Level 200 work.

Use it selectively.

For at least production Level 17 and one later representative Pulsar-capable level within 18-32:

1. run a bounded real UI session;
2. capture a destructive below-rim Pulsar state;
3. inspect the final framebuffer;
4. verify promoted presentation actually appears.

Do not require exhaustive screenshots for all sixteen levels.

If a selected level's current unique wave composition makes Pulsar occurrence too rare for a bounded capture:

- choose another representative Pulsar-containing level;
- report the reason;
- do not modify its wave to force the screenshot.

# Runtime smoke

Run bounded production-path simulations for Levels 17-32 sufficient to exercise:

- wave startup;
- Pulsar admission where applicable;
- multiple cycles;
- mixed enemies;
- at least one death/re-entry on representative levels;
- no exception;
- continued obligations/accounting.

Do not launch the interactive game for manual acceptance.

# Manual handoff

After automated validation provide Neal commands for:

- Level 17;
- at least one representative middle level with Pulsars;
- Level 32;
- Level 200 calibration reference.

Use ordinary production starts for Levels 17-32.

Do not add production calibration CLI arguments.

Suggested forms:

`dotnet run --project src/Tempest.Game -- --start-level 17 --lives 20`

`dotnet run --project src/Tempest.Game -- --start-level <representative> --lives 20`

`dotnet run --project src/Tempest.Game -- --start-level 32 --lives 20`

Level 200 reference:

`dotnet run --project src/Tempest.Game -- --start-level 200 --lives 20 --pulsar-cycle-ms 2000 --pulsar-hazard-ms 266.667 --pulsar-audio-rate 1`

Ask Neal to judge:

1. Pulsar rhythm matches accepted Level 200 behavior;
2. unsafe pulse duration appears unchanged;
3. safe interval/frequency matches accepted working calibration;
4. rendering/white-green/rim suppression matches;
5. new Pulsars enter at safe-cycle start;
6. mixed level-specific enemies remain correct for each production level;
7. no population/count regressions are visible;
8. death/re-entry remains playable;
9. pulse sound remains same recognizable character;
10. transitions/progression remain normal.

Manual acceptance remains pending.

# Durable documentation

Update:

- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-BEHAVIOR-SPEC.md`

Record:

- production Levels 17-32 now share the accepted Pulsar behavior family;
- timing 120/16/104 is a project/manual calibration promoted from Level 200, not arcade-exact;
- each level retains its existing wave composition/counts;
- Levels 33+ are explicitly unaffected;
- future higher-family timing remains deferred;
- SoundTouch infrastructure remains available for later accepted destructive-duration differences.

Preserve evidence classifications carefully.

# Required AI records

Save:

`AI-Logs/Prompts/2026-12-10-promote-accepted-pulsar-behavior-production-levels17-32-prompt.md`

Create:

`AI-Logs/Reports/2026-12-10-promote-accepted-pulsar-behavior-production-levels17-32-report.md`

Report must include:

- starting Git state and accepted closeout commit verification;
- pre-change ownership audit;
- per-level wave configuration preservation evidence;
- shared Pulsar behavior configuration;
- all removed/replaced Level-200-only gates;
- gates intentionally left diagnostic-only;
- exact production timing;
- rendering/presentation promotion;
- unsafe eligibility promotion;
- materialization/admission promotion;
- death/re-entry integration;
- audio integration/baseline bypass;
- Levels 17-32 composition preservation;
- Level 200 regression;
- source/test/doc files changed;
- focused test results;
- full-suite result;
- Release-build result;
- live-UI evidence;
- runtime smoke;
- manual commands;
- manual acceptance PENDING;
- no staging, commit, or push.

# Validation

Run bounded:

1. accepted baseline/HEAD verification;
2. pre-change Levels 17-32 configuration snapshots;
3. shared Pulsar policy tests;
4. all Levels 17-32 120/16/104 timing tests;
5. per-level supply/composition/maxima equality tests;
6. representative rendering/deformation tests;
7. unsafe eligibility tests;
8. lane-transition exclusion tests;
9. per-level safe-boundary Pulsar admission tests;
10. death/re-entry tests;
11. audio event/baseline-bypass tests;
12. SoundTouch future-path regression;
13. Level 200 full focused regression;
14. production progression/profile regression covering Levels 17-32;
15. bounded Levels 17-32 runtime smoke;
16. selected live-UI captures and PNG inspection;
17. full solution test suite;
18. fresh non-incremental Release build;
19. `git diff --check`.

# Git scope

Implementation and automated validation only.

Do not stage, commit, or push.

Preserve unrelated local changes.

# Stop conditions

Stop when:

1. current accepted closeout baseline is verified;
2. production Levels 17-32 all select the accepted shared Pulsar behavior parameters;
3. total cycle is 120 updates;
4. hazard is 16 updates;
5. safe interval is 104 updates;
6. rendering/deformation/presentation matches accepted Level 200 behavior;
7. below-rim eligibility and lateral-transition exclusions are promoted;
8. safe-cycle-boundary materialization is promoted;
9. baseline reference Pulsar audio is used at normal pitch/rate;
10. each level's original wave supply/composition/maxima/cargo remain unchanged;
11. other species retain their established behavior/admission;
12. Level 200 remains intact;
13. Levels 33+ remain unchanged;
14. recording/playback remains intact;
15. selected real UI evidence confirms the promoted rendering in production;
16. runtime smoke passes;
17. full tests/build/check pass;
18. durable documentation and paired AI records are complete;
19. Neal has clear manual test commands.

Do not change enemy counts.

Do not change enemy-type composition.

Do not copy Level 200 stress-wave values into Levels 18-32.

Do not change Levels 33+.

Do not commit or push.

TEMPEST-END-PROMOTE-ACCEPTED-PULSAR-BEHAVIOR-PRODUCTION-LEVELS17-32-COMPLETE
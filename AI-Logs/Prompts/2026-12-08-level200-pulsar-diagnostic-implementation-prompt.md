# Tempest Development-Only Level 200 Pulsar Diagnostic Implementation

## FAIL-CLOSED PRECHECK

Read this entire substantive task before taking any project or repository action.

Verify that exactly one valid standalone completion token beginning with `TEMPEST-END-` appears on a line by itself and satisfies the current `.github/copilot-instructions.md`.

If the token check fails, STOP before any project or repository action.

Read and follow the current local `.github/copilot-instructions.md`, including the current repository-safety, frozen-behavior, deterministic-validation, protected-asset, AI-Log, and manual-acceptance requirements.

# Task class

**DEVELOPMENT-ONLY DIAGNOSTIC IMPLEMENTATION.**

Create an isolated Level 200 Pulsar diagnostic environment.

This is not a new production campaign level.

Do not change Pulsar behavior, pulse timing, movement logic, rendering behavior, firing behavior, or production-level configuration in this task.

The initial Level 200 implementation must expose the current Pulsar implementation unchanged so Neal can identify the actual behavioral defects under controlled conditions.

Do not stage, commit, or push.

Do not launch interactive Tempest.

# Current project checkpoint

Levels 1–99 are the current accepted gameplay-level production range.

Level 99 remains the terminal repeating production level.

There is no production Level 100.

Level 200 must not change that production boundary.

Level 200 is a DEVELOPMENT-ONLY diagnostic reachable only through explicit direct startup.

# Objective

Implement displayed diagnostic Level 200 with these exact high-level properties:

- Level 17 arena, geometry, presentation, player setup, and ordinary gameplay environment;
- exactly 25 total enemy identities in the diagnostic wave;
- all 25 enemies are Pulsars;
- maximum of 3 Pulsars active/in the tube simultaneously;
- no other enemy species;
- current production Pulsar behavior unchanged;
- ordinary diagnostic gameplay continues until all 25 Pulsar obligations are resolved;
- the Blaster then performs the normal tube exit;
- the diagnostic terminates after exit;
- no progression to Level 201;
- no connection to the production campaign.

# Evidence classification

Classify Level 200 and all Level-200-specific behavior as:

**DEVELOPMENT-ONLY**

Do not represent Level 200 as:

- an arcade level;
- ROM-backed gameplay;
- Level 100 progression;
- part of the production campaign;
- evidence that production Pulsar behavior is correct;
- a replacement for Levels 1–99 acceptance tests.

Level 200 is a controlled observation environment for the current Pulsar implementation.

# Level 17 environment reuse

“Level 17 in all aspects” means Level 200 should reuse Level 17’s established production environment wherever applicable, including:

- canonical tube geometry;
- shape identity;
- projection and presentation calibration;
- palette and HUD color roles;
- tube visibility;
- player/Blaster lane setup;
- player rendering;
- spinner controls;
- player shots;
- scoring behavior;
- Super Zapper behavior;
- player death and re-entry behavior;
- collision behavior;
- tube-exit behavior;
- relevant starting lane and presentation state.

Reuse Level 17’s established effective production presentation rather than copying geometry or creating a second shape definition.

Do not alter Level 17 itself.

Do not infer that Level 200 should reuse Level 17’s ordinary enemy composition, supply, eligibility, or progression. Those are intentionally overridden by the diagnostic configuration below.

# Exact diagnostic enemy configuration

Level 200 must contain:

- total wave supply = **25**
- all 25 identities = **Pulsars**
- MaximumPulsars = **3**

There may be no more than three active/in-tube Pulsars simultaneously under the existing Pulsar admission/lifecycle semantics.

The 25 value is the total diagnostic-wave enemy obligation, not the simultaneous active count.

Do not configure 25 simultaneous Pulsars.

# Pulsar-only eligibility

For Level 200:

- Pulsars are eligible.
- Tankers are ineligible.
- Flippers are ineligible.
- Fuseballs are ineligible.
- Spikers are ineligible.

No ordinary admission, minimum-satisfaction, random selection, reconstruction, re-entry, cargo, conversion, or fallback path may introduce a non-Pulsar enemy.

Do not use a random species selector that merely happens to be weighted toward Pulsars.

The diagnostic must semantically declare a Pulsar-only identity set.

# No Tanker cargo

Level 200 must not create Tankers.

Level 200 must not create Tanker cargo.

Level 200 must not rely on Tanker release to produce Pulsars.

All 25 Pulsars must be Pulsar identities belonging directly to the diagnostic wave’s controlled identity/accounting model.

# Existing physical/admission architecture

Use the existing normal production admission and actor-slot architecture as far as safely applicable.

`MaximumPulsars = 3` must be the Pulsar concurrency constraint.

Do not invent a second independent “three Pulsars on screen” counter if the existing species-cap/admission architecture already represents this correctly.

Preserve applicable aggregate physical-slot safety.

If existing generic admission logic cannot safely represent a Pulsar-only Level 200 diagnostic without treating 200 as an ordinary production level, introduce the smallest explicit diagnostic configuration seam.

Do not broadly extend production-level range predicates from 99 to 200 merely to make the diagnostic run.

# Explicit diagnostic architecture

Represent Level 200 explicitly as a diagnostic configuration or diagnostic level mode.

The architecture should be able to answer semantically:

- this is Level 200;
- this is DEVELOPMENT-ONLY;
- this uses Level 17’s arena/presentation owner;
- this has 25 Pulsar identities;
- this permits at most 3 active Pulsars;
- this terminates after normal wave completion and tube exit;
- this is outside production progression.

Avoid pretending that 200 is an ordinary campaign level and widening every production `1–99` range check.

Any shared helper used by Level 200 must preserve its production contract for Levels 1–99.

# Startup and reachability

Support explicit direct startup using the established CLI style:

`dotnet run --project src\Tempest.Game -- --start-level 200`

Level 200 must not be reachable through:

- normal Level 1–99 progression;
- completion of Level 99;
- Level 99’s random parameter pool;
- Level 99’s random tube pool;
- restart/next-level logic for the production campaign;
- recordings or campaign profiles unless explicitly started at Level 200.

If the current startup parser intentionally rejects levels above 99, add the narrowest explicit exception for diagnostic Level 200.

Do not generally permit arbitrary unsupported levels above 99.

Values such as 100, 101, 199, 201, or other unsupported levels must remain rejected unless already supported for a separate explicit diagnostic purpose.

# Current Pulsar behavior must remain unchanged

The first Level 200 version is a diagnostic baseline.

Do not modify:

- Pulsar pulse cadence;
- pulse accumulator interpretation;
- pulse phase;
- visual pulse timing;
- lane-flip cadence;
- movement speed;
- movement threshold;
- movement mode;
- firing behavior;
- collision behavior;
- destruction behavior;
- rendering geometry;
- color behavior;
- audio;
- identity lifecycle;
- re-entry behavior.

Do not tune Pulsars to look better during this task.

If existing Pulsar behavior prevents the diagnostic level from functioning at all, STOP and report the exact blocker rather than repairing behavior inside this implementation task.

# Timing/configuration selection

Use the current production Pulsar configuration that is most semantically appropriate to the Level 17 diagnostic environment unless current source architecture already distinguishes arena/presentation identity from gameplay/Pulsar configuration.

Do not silently invent new pulse or movement values.

The report must state exactly which existing Pulsar movement, pulse, lane-flip, speed, firing, and threshold configuration Level 200 uses and why.

If choosing Level 17’s entire Pulsar configuration would conflict with the specific purpose of observing the known late-game pulse defect, STOP and report the conflict rather than making an undocumented choice.

The diagnostic architecture should make later Pulsar parameter substitution possible without changing Level 17 or production Levels 1–99.

# Identity and lifecycle requirements

The Level 200 diagnostic must begin with exactly 25 unresolved Pulsar identities.

The existing identity/ledger architecture should track:

- reserve/not-yet-admitted Pulsars;
- incoming Egg or precursor representation if the normal Pulsar path uses one;
- active Pulsars;
- temporarily unresolved/re-entry Pulsars where applicable;
- destroyed Pulsars;
- any deferred activation representation used by the current production system.

At every point, the diagnostic must conserve the 25 Pulsar obligations.

No duplicate identity allocation.

No identity disappearance.

No non-Pulsar substitution.

# Player death and reconstruction

Use ordinary Level 17-compatible player death and re-entry behavior.

After a Blaster death:

- unresolved Pulsar identities must remain conserved;
- active/re-entry/reserve representation must remain valid;
- no non-Pulsar identity may appear;
- the diagnostic must remain completable.

Do not create a Level-200-specific enemy reconstruction engine if the existing shared lifecycle can safely support the diagnostic.

# Super Zapper

Use ordinary applicable Super Zapper behavior.

The Super Zapper may destroy or affect Pulsars according to current production behavior, but it must not:

- create non-Pulsar identities;
- lose unresolved obligations;
- allow premature completion;
- leave stale active/ledger state.

Do not modify Super Zapper mechanics.

# Completion

Level 200 completes only when all 25 Pulsar obligations are resolved under the existing completion/identity rules.

Completion must not occur merely because:

- no Pulsar is momentarily visible;
- active count reaches zero while reserve identities remain;
- Eggs or pending activation remain;
- re-entry obligations remain;
- a death/reconstruction transition temporarily removes active actors.

Once all 25 Pulsar obligations are genuinely resolved:

1. begin the ordinary applicable completion/exit sequence;
2. allow the Blaster to exit the tube normally;
3. terminate the diagnostic after exit;
4. do not enter an approach to another tube;
5. do not advance to Level 201;
6. do not return to Level 1;
7. do not enter the Level 99 repeat loop.

Use a clear terminal diagnostic state/message consistent with existing development diagnostics where practical.

# Restart behavior

If the existing diagnostic/direct-level architecture has a standard restart control, restarting Level 200 should start a fresh Level 200 diagnostic:

- supply resets to 25;
- all identities are Pulsars;
- maximum active Pulsars remains 3;
- score/lives reset according to the existing direct-level diagnostic policy;
- no previous diagnostic identity state remains.

Do not invent a new restart binding if the existing development controls already provide one.

# Production isolation

Level 200 must not alter effective behavior for Levels 1–99.

Protect at minimum:

- Level 17 production configuration and presentation;
- Level 99 terminal/repeating behavior;
- Level 99 81–96 gameplay pool;
- production direct-start validation;
- unsupported Level 100+ handling, except the explicit Level 200 diagnostic;
- campaign progression;
- campaign profiles and recordings;
- current species eligibility/configuration;
- current Pulsar behavior.

Do not update durable documentation to say that Level 200 is part of the production gameplay range.

# Rendering/presentation isolation

Level 200 should reuse Level 17’s effective presentation owner.

Do not key canonical geometry or projection directly from displayed value 200.

Ensure player, tube, entity, lane, calibration, topology, and Blaster presentation resolve through Level 17’s canonical presentation identity.

Do not repeat the prior late-level mistake of mixing displayed diagnostic identity with unrelated presentation geometry.

# Required automated tests: accessibility and isolation

Add tests proving:

- explicit `--start-level 200` is accepted;
- Level 200 can be constructed through the real direct-start production path;
- Level 200 is marked DEVELOPMENT-ONLY;
- production progression cannot reach 200;
- completing Level 99 cannot reach 200;
- Level 99 selection cannot choose 200;
- Level 100, 199, 201, and other unsupported values remain rejected unless separately supported;
- production Levels 1–99 remain the only normal campaign range.

# Required automated tests: arena/presentation reuse

Verify Level 200 reuses Level 17’s effective:

- canonical shape;
- geometry;
- projection/calibration;
- tube presentation;
- lane/player setup;
- palette/HUD roles;
- Blaster rendering and orientation;
- entity/lane screen-space dispatch where applicable.

Use effective-output equivalence tests where practical, not only object-reference or metadata equality.

# Required automated tests: Pulsar-only wave

Verify:

- initial unresolved supply is exactly 25;
- every identity is Pulsar;
- only Pulsars are eligible;
- MaximumPulsars = 3;
- no fourth active/in-tube Pulsar is admitted;
- Tankers never appear;
- Flippers never appear;
- Fuseballs never appear;
- Spikers never appear;
- Tanker cargo cannot appear;
- ordinary admission produces real Pulsars through the current production lifecycle;
- the test does not use a synthetic actor-only shortcut.

# Required automated tests: identity conservation

Exercise bounded production simulation proving:

- all 25 Pulsar identities are conserved;
- reserve, Egg/pending, active, re-entry, destroyed, and other applicable representations do not duplicate or lose identities;
- player death/reconstruction preserves the Pulsar-only identity set;
- Super Zapper resolution preserves accurate completion accounting;
- no non-Pulsar identity appears after reconstruction or re-entry.

# Required automated tests: completion and exit

Verify:

- the level cannot complete while any of the 25 obligations remain;
- the level cannot complete with reserve Pulsars;
- the level cannot complete with pending/incoming Pulsars;
- the level cannot complete with active Pulsars;
- the level cannot complete with re-entry obligations;
- resolving all 25 begins normal exit;
- the Blaster performs the normal tube exit;
- the diagnostic terminates after exit;
- no Level 201 is created;
- no normal next-level approach begins;
- no Level 99 loop behavior is invoked.

# Required runtime smoke coverage

Add a bounded, deterministic simulation-plus-presentation smoke test that:

- starts Level 200 through the real startup path;
- advances ordinary admission;
- confirms actual Pulsar hatching/activation;
- reaches up to three concurrent Pulsars where deterministic conditions permit;
- renders tube, player, Pulsars, and applicable pulse presentation without exception;
- exercises player death/re-entry if safely practical;
- exercises completion and exit through a bounded deterministic fixture;
- fails on any unhandled exception.

Do not claim this establishes Pulsar fidelity.

It establishes that the diagnostic environment works.

# Existing Pulsar behavior baseline

The report must record the baseline values and mechanisms actually used by Level 200, including:

- movement configuration;
- threshold;
- pulse configuration;
- lane-flip timing;
- firing configuration;
- rendering/palette configuration;
- maximum concurrency;
- total supply.

Do not classify the observed behavior as accepted.

Manual observation is the next task.

# Validation

Follow the current candidate-validation policy.

At minimum run:

1. Level 200 focused tests;
2. CLI/direct-start isolation tests;
3. Level 17 effective presentation equivalence;
4. Pulsar-only production admission/lifecycle tests;
5. identity conservation and completion tests;
6. Level 200 simulation-plus-presentation smoke;
7. Level 99 isolation/progression regression;
8. current Pulsar production regressions;
9. frozen accepted Levels 1–99 tests affected by shared code;
10. accepted campaign profile/recording gates;
11. full solution suite;
12. fresh non-incremental Release build;
13. `git diff --check`.

Use bounded commands.

Do not weaken accepted tests.

Canceled, blocked, timed-out, stalled, or incomplete validation is not a pass.

# Manual handoff

Do not launch interactive Tempest.

After successful automated validation, provide Neal:

`dotnet run --project src\Tempest.Game -- --start-level 200`

Also provide an invincible diagnostic command if the established CLI supports it:

`dotnet run --project src\Tempest.Game -- --start-level 200 --invincible`

Ask Neal to verify only the Level 200 diagnostic environment at this stage:

- Level 17 tube/presentation appears correctly;
- every enemy encountered is a Pulsar;
- total wave contains 25 Pulsar obligations;
- no more than three Pulsars are active/in the tube at once;
- no Tankers, Flippers, Fuseballs, or Spikers appear;
- current Pulsar pulse behavior is visible for observation;
- Blaster movement, firing, death/re-entry, and Super Zapper function normally;
- after all Pulsars are destroyed, the Blaster exits normally;
- the diagnostic terminates after exit;
- no Level 201 or campaign progression occurs.

Do not ask Neal to accept Pulsar behavior yet.

The purpose of this manual run is to identify and describe Pulsar defects.

# Required records

Save this prompt as:

`AI-Logs/Prompts/2026-12-08-level200-pulsar-diagnostic-implementation-prompt.md`

Create:

`AI-Logs/Reports/2026-12-08-level200-pulsar-diagnostic-implementation-report.md`

The implementation report must include:

- task classification as DEVELOPMENT-ONLY;
- starting repository state and current authority;
- architecture used to isolate Level 200;
- exact Level 17 reuse;
- exact 25-Pulsar configuration;
- MaximumPulsars = 3;
- confirmation all other species are ineligible;
- identity/accounting architecture;
- completion and terminal behavior;
- production-isolation design;
- changed files;
- focused tests;
- runtime smoke results;
- accepted recording/profile results;
- full-suite/build/diff results;
- baseline Pulsar configuration currently exposed;
- unresolved Pulsar fidelity;
- manual commands;
- manual observation status PENDING;
- final Git/worktree state;
- no staging, commit, or push.

# Git scope

Implementation and automated validation only.

Do not stage, commit, or push.

Preserve unrelated worktree material and protected assets.

# Stop conditions

Stop when:

1. explicit Level 200 direct startup works;
2. Level 200 reuses Level 17’s effective arena/presentation;
3. total supply is exactly 25;
4. every identity is a Pulsar;
5. no more than three Pulsars can be active/in the tube simultaneously;
6. all other species and Tanker cargo are impossible;
7. current Pulsar behavior remains unchanged;
8. identity conservation and completion accounting are protected;
9. normal Blaster exit occurs after all obligations resolve;
10. the diagnostic terminates after exit;
11. no Level 201 or production progression exists;
12. Levels 1–99 remain unchanged;
13. required automated validation completes;
14. paired AI records are complete;
15. the diagnostic is ready for Neal’s manual Pulsar observation.

Do not begin correcting Pulsar behavior.

Do not commit or push.

TEMPEST-END-LEVEL200-PULSAR-DIAGNOSTIC-IMPLEMENTATION-COMPLETE
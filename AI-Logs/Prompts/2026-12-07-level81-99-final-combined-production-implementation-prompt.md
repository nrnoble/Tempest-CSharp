# Tempest Levels 81–99 Final Combined Production Implementation

## FAIL-CLOSED PRECHECK

Read this entire substantive task before any project or repository action.

Verify exactly one valid standalone `TEMPEST-END-...` completion token appears on a line by itself and satisfies the current `.github/copilot-instructions.md`.

If the preflight fails, STOP before any project/repository action.

Read and follow the current local `.github/copilot-instructions.md`, especially the current authority/freshness, Enemy Composition Verification, frozen compatibility, validation/recording, visual-asset, and AI-Log requirements.

# Task class

**CANDIDATE IMPLEMENTATION.**

Implement Levels 81–99 as one final combined production-level candidate.

Do not stage, commit, or push.

Do not launch interactive Tempest.

Manual acceptance remains Neal's responsibility after automated validation.

# Current checkpoint and frozen compatibility zone

Levels 1–80 are the current production checkpoint and are frozen compatibility behavior.

The Levels 65–80 milestone has qualified manual acceptance with two deferred timing-fidelity issues:

- Flippers flip too slowly.
- Pulsars pulse significantly too quickly.

Those timing-translation issues remain intentionally deferred until after all 99 levels have been implemented.

Do not fix them in this task.

Do not alter effective Levels 1–80 behavior merely to make Levels 81–99 cleaner.

# Current investigation authority and supersedence

Use the current local source/durable documents and apply the freshness rules before relying on AI-Logs.

The two primary current investigation reports are:

`AI-Logs/Reports/2026-12-07-level81-99-final-rom-configuration-speed-endgame-investigation-report.md`

and the later corrective reconciliation:

`AI-Logs/Reports/2026-12-07-level97-99-rom-identity-selection-reconciliation-report.md`

The reconciliation supersedes only the earlier unresolved 97–99 ROM-analysis findings.

It does not supersede:

- established Levels 81–96 supply/composition evidence;
- the deferred Levels 65–80 timing decision.

This task adds a new explicit Neal-supplied arcade observation concerning the Level 99 effective gameplay pool. Record this new evidence without rewriting the historical investigation reports.

# Level 99 ROM-versus-arcade evidence conflict

The reconciliation report established a static ROM interpretation in which the effective parameter calculation appears to yield a pool corresponding to Levels 65–96.

That ROM interpretation remains valid historical **ROM-BACKED** evidence and must not be rewritten or falsely relabeled.

However, Neal now supplies stronger direct MAME gameplay evidence:

**ARCADE-OBSERVED / SUPPLIED BY NEAL:**

- Neal has played more than 16 Level 99 waves in MAME.
- Neal has not observed Level 99 selecting gameplay corresponding to Levels 65–80.
- Neal's repeated direct observation supports Level 99 selecting from the Levels 81–96 gameplay/configuration family.

Under the project's established evidence-authority rules, use Neal's direct arcade/MAME evidence for the implementation behavior where it conflicts with the current static ROM interpretation.

# Explicit Level 99 project decision

For this implementation:

**Level 99 effective gameplay/configuration pool = Levels 81–96 only.**

Classify this honestly as an accepted implementation decision based on Neal's repeated arcade observation in the face of conflicting static ROM interpretation.

Do not claim that the ROM investigation itself proved the 81–96 pool.

Do not silently erase the 65–96 ROM interpretation.

Do not implement Levels 65–80 parameter identities in the Level 99 random gameplay pool.

# Level 99 tube selection

Preserve the separate verified concept that Level 99's canonical tube selection is independently randomized across the 16 canonical tube shapes.

The implementation must therefore maintain separate concepts for:

1. displayed campaign level = 99;
2. randomized gameplay/configuration identity = one of Levels 81–96;
3. independently randomized canonical tube identity = one of the 16 canonical shapes.

Do not force parameter selection and tube selection to correspond to the same notional numbered level.

Immediate parameter or tube repeats are allowed unless later manual acceptance proves otherwise.

# Levels 81–96 configuration

For every Level 81–96:

- Medium/default ordinary supply = **43**
- Hard supply = **48** under the currently established project/ROM interpretation
- MaximumTankers = **3**
- MaximumFlippers = **5**
- MaximumPulsars = **3**
- MaximumFuseballs = **3**
- MaximumSpikers = **1**

Minimum/admission values:

- Tankers = **1**
- Flippers = **0**
- Pulsars = **1**
- Fuseballs = **1**
- Spikers = **1**

Aggregate `max_enm` = **6** under the established physical/admission architecture.

Do not interpret the species maxima as fixed whole-wave species totals.

# Enemy Composition Verification

Carry forward the established Levels 81–96 composition finding:

**MIXED FIXED/VARIABLE COMPOSITION**

Established:

- fixed ordinary supply;
- fixed minima/maxima;
- fixed aggregate/physical envelope;
- randomized ordinary type selection;
- variable Tanker-cargo/identity selection under the applicable ROM paths.

Preserve distinctions among:

- ordinary original identities;
- Tanker cargo;
- released cargo;
- cargo re-entry;
- reconstruction;
- conversions/exceptional identity sources where applicable;
- Spike/lane state separate from ordinary enemy supply.

Do not create static whole-wave species tuples.

If exact late Tanker cargo weighting/species details remain partially verified but the existing typed cargo/identity architecture can safely represent the established semantics, carry them as:

`Enemy Composition Verification: PARTIALLY VERIFIED - NON-BLOCKING`

If a genuine implementation-blocking identity/accounting gap appears, STOP rather than invent behavior.

# Levels 81–96 raw speed/timing families

Use the investigated late-game ROM structure.

Odd Levels 81, 83, 85, 87, 89, 91, 93, 95 use the raw `$60` Flipper/Tanker family.

Even Levels 82, 84, 86, 88, 90, 92, 94, 96 use the raw `$41` Flipper/Tanker family.

Preserve the established relationships:

- Fuseball movement = twice applicable Flipper-derived family;
- Spiker raw speed = `$D0`;
- Pulsar fixed movement leg = `FE/A0`;
- Pulsar threshold = `$C0`;
- Pulsar other movement leg follows applicable Flipper speed;
- pulse beat = `$08`;
- Pulsar lane-flip family alternates 10/20 according to established effective parity;
- shot holdoff = 10;
- Medium/default projectile last-slot index = 3/four-slot family.

# Temporary host translation for 81–98

Exact late-game C# timing fidelity remains deliberately deferred until after Level 99 is complete.

Reuse the current host PROJECT TRANSLATIONS already used by the qualified Levels 65–80 late-game implementation where the raw ROM family/mechanism is the same.

This includes the current translations for:

- odd/even Flipper/Tanker movement;
- Fuseball movement;
- enemy/Tanker projectile movement;
- Pulsar split movement;
- `$C0` threshold;
- `$08` pulse handling;
- 10/20 Pulsar lane-flip handling;
- `$D0 -> 1.5f` Spiker movement;
- 10-tick shot holdoff;
- four-slot Medium projectile capacity.

This is an explicitly temporary project translation to finish all 99 levels before shared timing calibration.

Do not describe current Flipper flip cadence or Pulsar visual pulse cadence as arcade-fidelity accepted.

# Level 99 selected configuration semantics

For each Level 99 wave, select one effective gameplay/configuration identity from the **16-member Level 81–96 pool**.

The selected identity supplies the corresponding already-implemented Level 81–96 semantics, including where applicable:

- parity/raw speed family;
- composition/configuration;
- Pulsar late-game configuration;
- Spiker configuration;
- enemy projectile/firing configuration;
- other level-configuration semantics belonging to that selected 81–96 identity.

Do not create a second duplicate Level 99 configuration table if Level 99 can safely delegate to a selected Level 81–96 configuration.

# Deterministic Level 99 random selection

Implement Level 99 randomness through the project's existing deterministic controlled-randomness architecture.

Requirements:

- deterministic tests/playback can reproduce selections;
- fresh production runs can vary;
- gameplay/configuration candidate pool is exactly Levels 81–96;
- immediate repeats are permitted;
- no history/repeat-rejection rule is added;
- tube selection remains independently randomized;
- no nondeterministic host RNG may break deterministic recording/playback.

The C# implementation does not need to reproduce POKEY hardware internals.

# Tanker projectile invariant

Preserve the established gameplay requirement:

**Tanker projectiles must travel up the tube faster than the Tanker that fired them.**

The temporary late-game translation must preserve this positive relationship.

Do not alter accepted Levels 1–80.

# Flipper behavior and deferred timing

Reuse canonical first-cycle tube-dependent below-rim Flipper programs.

Do not introduce new Flipper strategies.

Do not fix the deferred shared Flipper flip-cadence problem during this milestone.

If Neal later observes the same too-slow flip cadence on Levels 81–99, record it as part of the deferred shared timing work unless evidence demonstrates a distinct new defect.

# Pulsar behavior and deferred timing

Reuse existing Pulsar lifecycle/strategy.

Apply the investigated late-range configuration through existing shared mechanisms.

Do not fix the deferred shared Pulsar visual pulse-cadence problem during this milestone.

Do not introduce a new Pulsar behavioral mode.

# Spiker behavior

Reuse the accepted higher-level Spiker behavior:

- maximum-one-Spiker policy under the configured cap;
- continuous growth;
- normal destruction interruption;
- surviving return-to-bottom/new-lane behavior;
- existing lane-cycle policy.

Use the applicable `$D0 -> 1.5f` translation.

Do not redesign Spiker behavior.

# Levels 81–96 canonical shapes

Levels 81–96 reuse the complete canonical 16-shape cycle.

Reuse canonical Levels 1–16:

- model geometry;
- shape identity;
- projection/calibration ownership;
- lane/player setup;
- spawn lanes;
- tube-dependent Flipper programs.

Keep shape identity independent from palette and displayed-level configuration.

Do not recalibrate projection or geometry.

Add the effective-output equivalence coverage required by current project instructions.

# Visible tube restoration

Levels 65–80 retain their accepted rendering-only ordinary-wireframe suppression.

Beginning at Level 81, ordinary tube rails/rims are visible again.

Implement this by ending the Levels 65–80 suppression policy after Level 80.

Do not alter:

- model geometry;
- projection;
- lane topology;
- player movement;
- enemy paths;
- shots;
- Spike geometry.

# Levels 81–99 palette

Use the established palette architecture and the supplied Level 81 visual evidence already reviewed by the investigation.

Implement a coherent Levels 81–99 palette block using the investigation's PROJECT TRANSLATION recommendations.

Do not claim exact ROM palette recovery where evidence came from screenshots/project translation.

Maintain separation among:

- canonical tube shape;
- palette cycle;
- HUD role;
- gameplay semantic color roles.

Do not inspect new visual assets in this implementation unless separately authorized.

# Level 97

Implement displayed Level 97 as verified complete raw-semantic reuse of Level 81:

- canonical tube/shape position equivalent to 81;
- Medium supply 43;
- Hard 48;
- same late composition semantics;
- `$60` Flipper/Tanker family;
- Fuseball twice Flipper family;
- Pulsar late-range configuration with 10 interval;
- `$D0` Spiker;
- late enemy-shot configuration;
- 10 holdoff/four-slot Medium family;
- appropriate Level 81 palette-cycle position.

Prefer explicit alias/reuse architecture over duplicated constants.

# Level 98

Implement displayed Level 98 as verified complete raw-semantic reuse of Level 82:

- canonical tube/shape position equivalent to 82;
- Medium supply 43;
- Hard 48;
- same late composition semantics;
- `$41` Flipper/Tanker family;
- Fuseball twice Flipper family;
- Pulsar late-range configuration with 20 interval;
- `$D0` Spiker;
- late enemy-shot configuration;
- 10 holdoff/four-slot Medium family;
- appropriate Level 82 palette-cycle position.

Prefer reuse over duplicated constants.

# Level 99 terminal lifecycle

Level 99 is an explicit terminal/endgame displayed state.

After entering Level 99:

- HUD/displayed level remains 99;
- do not advance to displayed Level 100;
- score carries normally;
- remaining Blasters/lives carry normally;
- Super Zapper resets/recharges through normal next-wave setup;
- after each completed wave, choose a new Level 99 gameplay/configuration identity from Levels 81–96;
- independently choose a canonical tube;
- run another displayed Level 99 wave;
- continue until normal life exhaustion/Game Over.

Do not invent a Level 99-specific Game Over mechanism.

# Progression

Implement natural progression:

- 80 → 81;
- 81 through 96;
- 96 → 97;
- 97 → 98;
- 98 → displayed 99;
- displayed 99 → displayed 99 repeatedly after wave completion.

Support direct startup for Levels 81–99.

Direct Level 99 startup must initialize a valid randomized Level 99 terminal wave and display 99.

Do not implement Level 100.

# Architecture expectations

Prefer:

- one shared Levels 81–96 late-range configuration family;
- parity/range-based speed/timing selection;
- explicit verified aliasing for 97/98;
- explicit terminal Level 99 orchestration;
- reuse of selected Level 81–96 configurations for Level 99;
- independent deterministic parameter/tube selectors;
- centralized canonical shape reuse.

Avoid:

- 19 duplicated level classes;
- duplicated Level 99 configuration tables;
- global nondeterministic RNG;
- coupling Level 99 tube selection to parameter identity;
- unrelated broad refactoring.

# Testing: Levels 81–96

Add permanent coverage required by project policy for:

- supply 43;
- Hard 48 under current translation;
- eligibility;
- minima;
- maxima/availability semantics;
- aggregate/physical envelope;
- mixed fixed/variable composition behavior;
- cargo/identity conservation under existing architecture;
- alternating raw/configuration families;
- temporary host translation dispatch;
- Pulsar late-range configuration;
- Spiker configuration;
- firing holdoff/capacity;
- visible tube restoration;
- palette;
- natural progression/direct startup;
- canonical-shape effective-output equivalence.

Do not hard-code fixed whole-wave species tuples.

# Testing: Levels 97–98

Verify semantic equivalence:

**97 ↔ 81**

and

**98 ↔ 82**

for:

- gameplay/configuration;
- raw family/parity;
- composition semantics;
- canonical shape;
- appropriate presentation/palette mapping.

# Testing: Level 99

Add deterministic production-path coverage proving:

- displayed level stays 99;
- no Level 100 exists;
- selected gameplay/configuration identity is always within **81–96**;
- all 16 Level 81–96 candidates are representable/reachable through deterministic test seams;
- selected canonical tube is valid;
- parameter and tube selectors are independent;
- immediate repeats are permitted;
- completion triggers another displayed Level 99 setup;
- score persists;
- lives persist;
- Super Zapper recharges/resets;
- selected Level 81–96 configuration drives gameplay semantics;
- selected tube independently drives geometry;
- Game Over uses existing life exhaustion behavior;
- deterministic input/random state reproduces selections;
- controlled different random states can produce different selections.

Do not write statistical-uniformity tests unless the implementation explicitly promises uniformity.

# Frozen Levels 1–80

Levels 1–80 remain frozen.

Protect especially:

- Levels 65–80 invisible-tube presentation;
- current qualified Levels 65–80 timing translations;
- earlier palettes;
- canonical shapes;
- accepted composition/accounting;
- accepted deterministic recordings/profile behavior.

Advancing the campaign boundary from 80 to 99 does not authorize changing Level 80 gameplay itself.

If an accepted earlier-level recording changes unexpectedly, STOP under project policy.

# Deferred shared timing work remains deferred

Do not repair Flipper flip cadence or Pulsar visual pulse cadence.

The implementation report must record:

- Levels 65–80 known timing fidelity remains deferred;
- Levels 81–99 temporarily reuse corresponding late-game host translations where applicable;
- exact shared timing fidelity will be revisited only after final-level implementation/manual acceptance;
- this implementation does not claim those timing dimensions are arcade-accepted.

# Validation

Follow the current candidate-validation requirements.

Ensure focused validation includes:

- Enemy Composition Verification contracts for 81–96;
- 97/98 alias equivalence;
- Level 99 81–96 pool;
- independent Level 99 tube/configuration selection;
- repeated Level 99 lifecycle;
- no Level 100;
- visible-tube restoration at 81;
- palette;
- late-game projectile/Tanker relationship;
- frozen Levels 1–80;
- accepted recordings/profile.

Do not weaken existing accepted-contract tests.

Use bounded commands.

Do not launch interactive Tempest.

# Manual handoff

After automated validation completes successfully, stop for Neal.

Provide direct-start commands for at least:

- Level 81;
- Level 82;
- Level 97;
- Level 98;
- Level 99.

Manual acceptance should cover:

- Levels 81–96 overall playability;
- visible tube/color presentation;
- no regressions;
- 97 behaving like 81;
- 98 behaving like 82;
- displayed 99 remaining 99 through repeated waves;
- varied Level 99 gameplay/configurations restricted to the observed 81–96 family;
- independently changing/repeating canonical tubes;
- normal score/life persistence;
- Super Zapper recharge;
- qualified/deferred late-game timing behavior.

Do not require Neal to play from Level 81 just to reach Level 99 if direct Level 99 startup sufficiently exercises the candidate terminal loop.

# Required AI records

Save:

`AI-Logs/Prompts/2026-12-07-level81-99-final-combined-production-implementation-prompt.md`

Create:

`AI-Logs/Reports/2026-12-07-level81-99-final-combined-production-implementation-report.md`

The report must follow current project requirements and additionally document:

- authority/freshness/supersedence;
- the Level 99 ROM-versus-arcade pool conflict;
- Neal's new MAME observation;
- the explicit 81–96 Level 99 PROJECT DECISION;
- Enemy Composition Verification disposition;
- Levels 81–96 configuration;
- temporary timing translation;
- 97/98 alias reuse;
- Level 99 displayed/configuration/tube identity separation;
- deterministic randomness architecture;
- repeated Level 99 lifecycle;
- state carry/recharge;
- no Level 100;
- visual/palette implementation;
- exact validation and recordings;
- deferred timing fidelity;
- manual commands;
- manual acceptance PENDING;
- final Git/worktree state;
- no commit/push.

# Git scope

Implementation and automated validation only.

Do not stage, commit, or push.

Leave the candidate in the worktree for Neal's manual acceptance.

# Stop conditions

Stop when:

1. Levels 81–96 are implemented under established configuration/composition evidence;
2. Level 97 reuses Level 81 semantics;
3. Level 98 reuses Level 82 semantics;
4. Level 99 remains displayed 99;
5. Level 99 gameplay/configuration selection is restricted to Levels 81–96;
6. Level 99 tube selection is independent across the canonical 16-shape pool;
7. repeated Level 99 completion remains at 99 with correct state carry/recharge;
8. no Level 100 is implemented;
9. Levels 1–80 remain frozen-compatible;
10. timing fidelity remains explicitly deferred;
11. required automated/recording validation completes;
12. paired AI records are complete;
13. candidate is ready for Neal's manual testing.

Do not begin the deferred timing correction.

Do not commit or push.

TEMPEST-END-LEVEL81-99-FINAL-COMBINED-PRODUCTION-IMPLEMENTATION-COMPLETE
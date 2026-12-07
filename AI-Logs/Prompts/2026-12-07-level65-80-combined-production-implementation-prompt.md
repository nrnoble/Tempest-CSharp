# Tempest Levels 65–80 Combined Bounded Production Implementation

## FAIL-CLOSED COMPLETION-TOKEN CHECK

Read this entire user-provided task before using tools, opening files, running commands, modifying files, or taking repository actions.

Before taking any project or repository action:

1. Locate the unique completion token near the end of this user-provided task.
2. Verify that exactly one complete token beginning with `TEMPEST-END-` appears on a line by itself.
3. VS Code/agent-generated reminders, tagged-file information, attachment metadata, or other automatically appended context after the user's token do not invalidate it.
4. This check exists to detect an incomplete or truncated user task, not appended agent context.
5. If exactly one complete `TEMPEST-END-` token cannot be found, STOP before any project or repository action and explain why.

Read and follow all applicable repository instructions, including `.github/copilot-instructions.md`, before beginning.

# Objective

Implement **Levels 65 through 80 together as one bounded production candidate**.

The required ROM configuration/speed investigation is complete.

Neal has explicitly accepted the bounded recommendations required before implementation.

Do not repeat the investigation.

Do not split Levels 65–80 into smaller milestones merely because the bundle contains 16 levels.

Levels 1–64 are frozen accepted production behavior.

Do not implement Level 81.

# Required authority

Before implementation, read:

`AI-Logs/Reports/2026-12-07-level65-80-rom-configuration-speed-investigation-report.md`

and its paired investigation prompt.

Also inspect:

- the current accepted Levels 49–64 implementation/closeout;
- applicable production configuration architecture;
- speed-resolution architecture;
- Pulsar movement/timing architecture;
- enemy projectile architecture;
- reusable 16-shape cycle;
- cycle palette architecture;
- renderer paths involved in ordinary tube strokes and special lane/player/Zapper overlays.

Use the completed investigation as the ROM/configuration/timing authority for Levels 65–80.

Do not redo the ROM analysis.

# Neal's implementation decisions

Neal accepts the investigation recommendations for this candidate implementation.

Implement the following PROJECT TRANSLATIONS / candidate host mappings:

## Flipper/Tanker movement

Odd displayed Levels 65, 67, 69, 71, 73, 75, 77, 79:

- raw ROM speed `$60`
- ROM cracked magnitude 5.0
- candidate C# host speed = **5.0f**

Even displayed Levels 66, 68, 70, 72, 74, 76, 78, 80:

- raw ROM speed `$41`
- ROM cracked magnitude 5.96875
- candidate C# host speed = **5.96875f**

Use the same applicable movement speed for Tankers and the corresponding Flipper movement-speed mechanism, consistent with the ROM relationship and existing architecture.

Do not alter accepted Levels 1–64 speed translations.

## Fuseball movement

Fuseball/Fuzzball movement uses twice the selected Flipper speed:

Odd Levels 65, 67, 69, 71, 73, 75, 77, 79:

- **10.0f**

Even Levels 66, 68, 70, 72, 74, 76, 78, 80:

- **11.9375f**

Implement this through shared/range-based speed configuration rather than copy/pasted per-level behavior.

## Enemy/Tanker projectile speed

Neal's standing requirement is:

**Tanker projectiles must always travel up the tube faster than the Tanker that fired them.**

Use the investigation's ROM relationship for the Levels 65–80 candidate:

Odd levels:

- Tanker = 5.0f
- projectile = **7.0f**

Even levels:

- Tanker = 5.96875f
- projectile = **7.96875f**

Preserve the positive relative speed lead.

Do not reuse the previous fixed 5f enemy-shot speed for Levels 65–80.

Do not globally change projectile speed for accepted Levels 1–64.

Automated coverage must assert the positive Tanker-shot lead for every Levels 65–80 speed family and applicable difficulty configuration.

## Spiker movement

Spiker raw speed remains `$D0`.

Continue using the existing accepted C# PROJECT TRANSLATION:

- **1.5f**

Do not increase Spiker speed merely because other enemies become substantially faster.

Reuse accepted Spiker lifecycle behavior.

# Configuration

Implement base/medium supplies:

Level | Base/Medium | Hard

65 | 35 | 39

66 | 36 | 41

67 | 37 | 42

68 | 38 | 43

69 | 39 | 44

70 | 40 | 45

71 | 41 | 46

72 | 42 | 47

73 | 43 | 48

74 | 44 | 50

75 | 45 | 51

76 | 46 | 52

77 | 47 | 53

78 | 48 | 54

79 | 49 | 55

80 | 50 | 56

If Hard supply is already generated through the established ROM-equivalent difficulty formula, preserve that shared mechanism and test the expected results rather than duplicating stored values unnecessarily.

# Per-species maxima

For every Level 65–80:

- MaximumTankers = 3
- MaximumFlippers = 5
- MaximumPulsars = 3
- MaximumFuseballs = 3
- MaximumSpikers = 1

These are independent species creation/availability caps.

Do not replace them with the aggregate enemy gate.

# Minimum/admission configuration

For every Level 65–80:

- Tankers = 1
- Flippers = 0
- Pulsars = 1
- Fuseballs = 1
- Spikers = 1

Aggregate `max_enm` remains 6 under the established architecture.

Preserve the distinction between per-species configuration and aggregate admission capacity.

Do not infer fixed whole-wave species composition.

# Pulsar movement

Use the existing split-speed Pulsar architecture rather than introducing a new Pulsar behavioral mode.

For Levels 65–80:

- fixed movement leg = existing **1.375f** PROJECT TRANSLATION;
- other movement leg = selected level's Flipper movement speed;
- ROM threshold changes to `$C0`.

Use the established project raw-coordinate/threshold translation mechanism to represent `$C0`.

Do not alter accepted earlier-level Pulsar thresholds or movement configuration.

# Pulsar timing

Neal explicitly accepts translating the ROM Levels 65–80 Pulsar cadence into C# timing.

Implement the established ROM timing data without creating a new behavioral strategy:

## Pulse cadence

For every Level 65–80:

- pulse accumulator step = `$08`.

Translate this through the narrowest maintainable C# timing/configuration mechanism.

Do not globally replace the accepted generic timing for earlier levels.

## Pulsar lane-flip cadence

Odd Levels 65, 67, 69, 71, 73, 75, 77, 79:

- lane-flip interval = **10 ticks**

Even Levels 66, 68, 70, 72, 74, 76, 78, 80:

- lane-flip interval = **20 ticks**

Do not reinterpret this timing change as a new Pulsar behavioral mode.

Preserve existing Pulsar lifecycle and movement semantics except for the explicitly accepted speed/threshold/cadence configuration.

# Flipper flip timing

The investigation established:

- top-of-tube flip multiplier = 3;
- no separate absolute general in-tube interval was established by the bounded ROM investigation.

Preserve the existing accepted tube-dependent Flipper movement programs and in-tube behavioral architecture.

Apply the established top multiplier only where the current architecture can represent the ROM-backed rule without inventing a new unverified general interval.

Do not fabricate an in-tube flip cadence.

Do not reinvestigate Flipper directional/sequential movement programs.

# Enemy firing cadence and projectile capacity

At Level 65 the ROM establishes:

- enemy shot holdoff = **10 ticks**;
- Medium/default enemy-shot last-slot index = **3**, corresponding to the ROM's four normal simultaneous shot slots.

Implement these through level/range configuration.

Do not globally change accepted Levels 1–64 firing cadence or projectile capacity.

Preserve difficulty-specific behavior already represented by the architecture.

Add tests for the Levels 65–80 firing configuration and boundary from Level 64 to 65.

# Spiker behavior

Do not investigate or create new Spiker behavior.

Reuse accepted higher-level behavior:

- configured maximum one Spiker;
- continuous Spike growth toward maximum height;
- Blaster-shot destruction interruption;
- surviving return-to-bottom/new-lane behavior;
- existing lane-cycle project policy.

Only the already-settled speed/configuration values should differ where specified.

# Other enemy behavior

Do not infer new fundamental behavioral modes merely because Levels 65–80 become significantly faster.

Preserve established behavior for:

- Tanker movement semantics and cargo lifecycle;
- Flipper directional programs;
- Pulsar lifecycle;
- Fuseball lifecycle;
- Spiker lifecycle;
- enemy admission/re-entry;
- scoring;
- Super Zapper mechanics.

The intended new difficulty comes from ROM-backed configuration, speed, cadence, and shot-capacity changes, not invented AI.

# Composition and Tanker cargo

Do not automatically start the broader composition investigation suggested by the investigation report.

Use the existing accepted:

- typed Tanker-cargo architecture;
- identity accounting;
- species caps;
- aggregate admission behavior;
- homogeneous cargo handling;
- lifecycle safeguards.

Do not invent fixed whole-wave species totals.

Do not invent new cargo probabilities or species.

Run applicable composition/accounting regression coverage.

If the implementation exposes a **concrete production blocker** requiring information absent from current architecture/evidence, STOP and report the exact missing fact rather than guessing or launching an open-ended investigation.

The report's PARTIALLY VERIFIED composition caveat alone is not a blocker.

# Invisible tube: accepted implementation strategy

Neal accepts the investigation recommendation:

**Preserve all gameplay/model tube geometry and suppress only ordinary player-visible tube-wireframe strokes through a rendering-only policy.**

Levels 65–80 must retain:

- complete tube geometry;
- lane topology;
- Blaster movement around the rim;
- spinner control;
- collision geometry;
- spawn lanes;
- enemy movement paths;
- Flipper lane changes;
- player-shot paths;
- enemy-shot paths;
- Spike placement/growth;
- reusable tube-shape behavior;
- transitions/progression.

The tube must be invisible **visually**, not nonexistent mechanically.

# Rendering implementation requirements

Introduce the narrowest maintainable rendering/presentation policy that makes the ordinary tube rails/rims invisible only for Levels 65–80.

Prefer:

- preserving geometry;
- separating ordinary base tube strokes from special lane/player/Pulsar/Zapper-related strokes;
- suppressing only the normal rails/rims;
- defaulting existing Levels 1–64 to their current visible behavior.

Do not:

- remove tube geometry;
- draw normal rails/rims as indiscriminate black vectors over other gameplay vectors;
- blanket-skip an entire draw path if that incorrectly removes special gameplay/transient strokes;
- alter projection;
- alter lane geometry;
- alter input/spinner mechanics.

# Remaining radial/special vectors

The static screenshots did not uniquely identify every remaining radial stroke.

For this candidate:

- preserve existing special player/lane/Pulsar/Super-Zapper-related rendering rather than deleting uncertain strokes;
- suppress only ordinary tube rails/rims;
- do not invent new special-vector behavior.

Neal will manually judge the resulting presentation.

If an existing special stroke becomes obviously dependent on ordinary tube drawing and cannot be separated safely, implement the smallest rendering-role separation necessary and cover it with regression tests.

Do not redesign the renderer broadly.

# Color scheme

Neal accepts using the established Levels 1–16 color scheme as the Levels 65–80 cycle-five **PROJECT TRANSLATION**, except that the ordinary tube itself is invisible.

Use the current first-cycle palette infrastructure as the basis for Levels 65–80.

The supplied Level 65 screenshots are consistent visual evidence but do not need additional investigation.

Do not perform ROM palette recovery.

Do not claim the cycle-five palette is ROM-backed.

Preserve existing projectile colors unless the accepted first-cycle palette architecture already controls them as part of established behavior.

# Reusable 16-shape cycle

Levels 65–80 reuse the corresponding established first-cycle tube shapes and tube-dependent Flipper programs.

Reuse centralized geometry/presentation ownership.

Do not duplicate geometry.

Do not reinvestigate tube-specific Flipper directional movement programs.

Invisible tube presentation must not affect shape/model behavior.

# Level progression

Extend production progression:

- Level 64 → 65;
- naturally through every Level 65–80;
- Level 80 becomes the candidate terminal production boundary;
- Level 81 remains unsupported.

Direct startup must support every Level 65–80.

Preserve score/lives/state through natural progression.

Do not implement Level 81.

# Architecture

This should remain a range-based 16-level implementation.

Prefer:

- one Levels 65–80 configuration/wave-selection family;
- parity/range-based speed configuration;
- shared Pulsar timing configuration;
- shared invisible-tube rendering policy;
- reusable first-cycle palette and geometry;
- existing common enemy behavior.

Avoid:

- 16 copy/pasted implementations;
- unnecessary individual-level behavioral classes;
- broad shared-code refactoring;
- per-level switches where parity/range configuration expresses the actual ROM rule.

# Accepted Levels 1–64 are frozen

Any shared change must preserve accepted production Levels 1–64.

Explicitly protect:

- Levels 44–48 `$D8 -> 1.5625f` Spiker speed;
- Levels 49–64 `$D0 -> 1.5f` Spiker speed;
- existing enemy projectile speed/capacity below Level 65;
- previous Pulsar timing below Level 65;
- ordinary visible tubes for Levels 1–64;
- reusable tube shapes and Flipper programs;
- existing palette cycles;
- accepted geometry/projection;
- Tanker cargo/identity behavior.

Do not retroactively apply Levels 65–80 speed or presentation policies to previous levels.

# Focused tests: configuration

For every Level 65–80 verify:

- base/medium supply;
- resulting Hard supply;
- MaximumTankers = 3;
- MaximumFlippers = 5;
- MaximumPulsars = 3;
- MaximumFuseballs = 3;
- MaximumSpikers = 1;
- relevant minimum/admission parameters;
- aggregate admission configuration as represented by existing architecture.

Failures should identify the affected level.

# Focused tests: alternating speed family

Verify all odd Levels 65–79 use:

- Flipper = 5.0f
- Tanker = 5.0f
- Fuseball = 10.0f
- enemy/Tanker shot = 7.0f

Verify all even Levels 66–80 use:

- Flipper = 5.96875f
- Tanker = 5.96875f
- Fuseball = 11.9375f
- enemy/Tanker shot = 7.96875f

Verify:

- shot speed > Tanker speed for every new level;
- applicable difficulty translation continues to preserve a positive Tanker-shot lead;
- accepted Levels 1–64 remain unchanged.

Do not test only the raw configuration constants. Exercise the runtime speed-selection path sufficiently to prove the configured values reach the intended actors/projectiles.

# Focused tests: Spiker

Verify:

- Levels 65–80 use 1.5f;
- maximum-one-Spiker policy;
- continuous-growth behavior;
- Blaster destruction interruption;
- return/new-lane policy;
- no regression to accepted previous-level Spiker behavior.

# Focused tests: Pulsar

Verify Levels 65–80:

- fixed leg 1.375f;
- other leg follows selected level's Flipper speed;
- threshold translates from raw `$C0` through the existing threshold architecture;
- pulse cadence uses the accepted `$08` translation;
- odd levels use 10-tick lane-flip cadence;
- even levels use 20-tick lane-flip cadence.

Protect Levels 1–64 from unintended timing changes.

Prefer deterministic state/timing assertions rather than visual-only tests.

# Focused tests: firing

Verify Levels 65–80:

- shot holdoff = 10 ticks;
- Medium/default normal projectile capacity corresponds to the configured four-slot ROM family;
- runtime projectile selection uses the new level-dependent speeds;
- Tanker projectiles cannot be overtaken by the Tanker under the supported configurations.

Protect prior-level firing configuration.

# Focused tests: invisible tube

Automated coverage must show that on Levels 65–80:

- gameplay/model tube geometry still exists;
- lane topology is unchanged;
- Blaster can occupy/move through the same lanes;
- ordinary base tube-wireframe rendering is suppressed;
- applicable special lane/Pulsar/player/Zapper rendering paths remain independently available;
- Levels 1–64 continue rendering their ordinary tubes normally;
- projection/geometry values remain unchanged.

Do not claim these tests establish final visual fidelity.

Neal's manual testing remains the authority.

# Focused tests: palette

Verify cycle-five Levels 65–80 resolve through the intended first-cycle color-role translation.

Protect previous palette cycles.

Do not encode the invisible tube by globally changing the base tube color to black if that risks suppressing or overpainting special vectors.

# Focused tests: progression

Verify:

- natural Level 64 → 65;
- every subsequent Level 65–80 transition;
- direct startup for every Level 65–80;
- Level 80 candidate terminal boundary;
- Level 81 unsupported.

# Composition/accounting validation

Exercise existing applicable:

- identity accounting;
- species caps;
- aggregate admission;
- typed cargo;
- completion blockers;
- re-entry/lifecycle safeguards.

Do not assert invented fixed whole-wave species totals.

Do not use implementation testing as an excuse for a new broad composition investigation.

# Automated validation

Run a bounded production-candidate validation ladder including:

1. new focused Levels 65–80 configuration tests;
2. alternating-speed-family runtime tests;
3. Tanker-shot lead tests;
4. Pulsar movement/timing tests;
5. firing cadence/projectile-capacity tests;
6. invisible-tube renderer/model-separation tests;
7. cycle-five palette tests;
8. repeated-shape/Flipper regressions;
9. Spiker regressions;
10. progression/direct-start/boundary tests;
11. relevant identity/cargo/admission regressions;
12. frozen Levels 1–64 regressions appropriate to shared-code changes;
13. complete automated solution suite;
14. required protected campaign/profile/playback/headless gates under current project policy;
15. fresh clean/non-incremental Release build where supported;
16. `git diff --check`.

All potentially long-running operations must follow the project's bounded execution/stall policy.

Canceled, timed-out, hung, stalled, blocked, or incomplete validation is not a pass.

If Windows Application Control, Smart App Control, or similar security blocks an artifact or required command, follow established project policy.

Do not weaken security.

Do not bypass security.

Do not repeatedly retry the same blocked artifact.

Do not substitute stale binaries.

Do not claim success for incomplete validation.

# Manual acceptance

Do **not** launch interactive Tempest.

After successful automated validation, stop and provide Neal appropriate direct-start commands for manual Levels 65–80 testing.

Manual gameplay and presentation acceptance remain pending.

Neal will specifically judge:

- overall increased difficulty/speed;
- odd/even speed alternation in practical gameplay;
- Tankers versus Tanker-shot relative speed;
- Pulsar movement/pulse/flip behavior;
- Fuseball speed;
- Spiker behavior;
- invisible-tube presentation;
- Blaster movement on invisible geometry;
- remaining radial/special strokes;
- first-cycle palette reuse;
- regression absence.

Do not call Levels 65–80 accepted merely because automated validation passes.

# Documentation

This is an implementation candidate, not final closeout.

Do not mark Levels 65–80 finally accepted before Neal's manual testing.

Preserve evidence classifications:

- ROM-BACKED raw/configuration evidence;
- ARCADE-OBSERVED / SUPPLIED BY NEAL;
- PROJECT TRANSLATION for accepted candidate host speeds/palette/rendering policy;
- candidate implementation;
- manual acceptance pending.

Do not rewrite historical reports.

# AI prompt/report records

Follow the established AI-Logs policy.

Preserve this substantive prompt under an appropriate path such as:

`AI-Logs/Prompts/2026-12-07-level65-80-combined-production-implementation-prompt.md`

Create the paired report at:

`AI-Logs/Reports/2026-12-07-level65-80-combined-production-implementation-report.md`

The report must include:

- starting repository state;
- authority inspected;
- implementation architecture;
- exact supplies/configuration;
- odd/even speed mappings;
- Tanker-shot lead implementation;
- Pulsar movement/timing implementation;
- Spiker speed/behavior reuse;
- firing holdoff/projectile-capacity implementation;
- invisible-tube rendering policy;
- confirmation model geometry remains unchanged;
- palette implementation/evidence classification;
- progression/boundary implementation;
- composition/accounting validation performed;
- tests added/updated;
- exact validation results;
- anything failed, blocked, timed out, skipped, or unresolved;
- changed files;
- final Git/index/worktree state;
- Level 81 unsupported;
- manual-acceptance status;
- direct-start commands.

# Git boundaries

This prompt authorizes **implementation and automated validation only**.

Do not stage, commit, or push.

Do not reset, restore, stash, clean, rebase, force-update, or discard unrelated user work.

Leave the successful candidate in the worktree for Neal's manual testing.

# Stop conditions

Stop when:

1. Levels 65–80 are implemented as one combined production candidate;
2. supply/maxima/minima are represented correctly;
3. odd/even Flipper/Tanker/Fuseball speed families are implemented;
4. Tanker/enemy-shot speeds preserve the accepted positive lead;
5. Spiker remains on `$D0 -> 1.5f` and accepted behavior;
6. Pulsar threshold, movement split, pulse timing, and lane-flip cadence are represented;
7. Level 65 firing holdoff/projectile-capacity transition is represented;
8. ordinary tube rails/rims are invisible through rendering-only suppression while model geometry remains intact;
9. cycle-five uses the accepted first-cycle palette project translation;
10. repeating tube/Flipper behavior remains intact;
11. progression/direct startup through Level 80 works;
12. Level 81 remains unsupported;
13. applicable composition/accounting validation passes without invented fixed totals;
14. required automated validation completes;
15. paired prompt/report records are complete;
16. the candidate is ready for Neal's manual gameplay testing.

Do not begin another investigation automatically.

Do not commit or push.

Do not implement Level 81.

TEMPEST-END-LEVEL65-80-COMBINED-PRODUCTION-IMPLEMENTATION-COMPLETE
# Tempest Level 20 Bounded Medium/Default Production Implementation and Automated Validation

## FAIL-CLOSED COMPLETION-TOKEN CHECK

Read the entire user-provided task before taking any action.

Before tools, files, commands, modifications, tests, builds, or repository actions:

1. Locate the completion token near the end of this user-provided task.
2. Verify exactly one complete token beginning with `TEMPEST-END-` appears on a line by itself.
3. The token may contain only uppercase ASCII letters, digits, and hyphens after `TEMPEST-END-`.
4. VS Code/agent-generated reminders, tagged-file information, attachments, metadata, or other system-generated context after the user's completion token do not invalidate it.
5. This check exists only to detect an incomplete/truncated task.
6. If exactly one valid standalone token cannot be found, STOP before project/repository action and explain why.

The unique completion token is the final standalone line below.

---

# Task

Implement displayed Level 20 as a bounded medium/default production milestone using:

- the completed Level 20 ROM/configuration investigation;
- the accepted shared architecture through Level 19;
- canonical Shape 4 / Level 4 reuse;
- cycle-1 palette reuse;
- independent starting-Spike and Spiker eligibility;
- shared Spike/Spiker mechanics;
- one reusable ROM `$24` FlipTwoThree Flipper movement strategy if the exact strategy is not already exposed;
- shared Tanker cargo/ledger/reconstruction systems;
- shared parameterized Pulsar movement;
- generic firing, admission, completion, and progression systems.

After implementation:

- run automated validation;
- do not launch the interactive game;
- provide exact manual launch commands;
- provide a neutral manual observation checklist;
- STOP.

Do not ask Neal to answer manual-testing questions.

Do not stage, commit, or push.

---

# Required authority

Read completely:

`AI-Logs/Reports/2026-11-26-level20-rom-configuration-readonly-investigation-report.md`

Also read as needed:

`AI-Logs/Reports/2026-11-26-level19-final-closeout-report.md`

`AI-Logs/Reports/2026-11-26-level19-shape3-effective-presentation-correction-report.md`

`AI-Logs/Reports/2026-11-26-level18-final-closeout-report.md`

`AI-Logs/Reports/2026-11-25-level17-spike-eligibility-root-cause-correction-report.md`

Relevant accepted Level 7/Spiker/Spike reports and tests.

Durable authorities:

`TEMPEST-BEHAVIOR-SPEC.md`

`TEMPEST-DEVELOPMENT-NOTES.md`

`.github/copilot-instructions.md`

Use the completed Level 20 investigation as the immediate specification.

Do not repeat the ROM investigation unless current source materially contradicts it.

---

# Strict milestone boundary

Authorized:

- medium/default Level 20;
- canonical Level 20 configuration;
- Level 19→20 progression;
- direct Level 20 startup;
- terminal Level 20 boundary;
- Level 21 rejection;
- canonical Shape 4 reuse;
- generic Shape 4 presentation dispatch correction;
- Level 4↔20 effective-output equivalence coverage;
- cycle-1 palette reuse;
- starting Spikes;
- Spiker eligibility/dynamic Spike behavior;
- reusable `$24` movement strategy;
- Level 20 speeds/firing;
- shared Pulsar configuration;
- focused permanent tests;
- automated validation;
- prompt/report artifacts.

Not authorized:

- Level 21+;
- easy/hard Level 20 variants;
- Level 20 actor subclasses;
- visual tuning from screenshots;
- changing accepted Levels 1–19 behavior;
- unrelated refactoring;
- interactive launch;
- stage/commit/push.

---

# Starting repository protection

Record:

- branch;
- HEAD;
- upstream;
- ahead/behind;
- staged state;
- tracked modifications;
- untracked paths.

The accepted Level 19 production checkpoint must be present in ancestry.

If unexpected tracked production changes exist, STOP.

Preserve:

- `Reference/arcade/MBUCOD.V05.txt`;
- TEMP;
- recordings;
- screenshots;
- videos;
- ROM/reference assets;
- user content;
- AI-Logs.

Do not clean/reset/stash/restore/delete unrelated material.

---

# Architectural rules

## Eligibility before parameters

Starting Spike eligibility, Spiker eligibility, dynamic Spike growth, firing eligibility, and all other features are independent decisions.

Do not infer:

```
Starting Spikes ⇒ Spikers
```

or:

```
Spikers ⇒ starting Spikes
```

Both happen to be true on Level 20 because independent ROM evidence says so.

## Shared actors

Do not create:

- `Level20Flipper`;
- `Level20Tanker`;
- `Level20Spiker`;
- `Level20Pulsar`;
- `Level20Spike`;
- Level 20 ledger;
- Level 20 reconstruction;
- Level 20 completion.

## Semantic strategy

A genuinely distinct ROM `$24` Flipper program may receive one reusable semantic strategy.

It must not be named or keyed solely by Level 20.

## Repeated-shape presentation

Shape-specific presentation dispatch must use canonical shape identity, not first-owner displayed level.

## Cycle palette

Palette remains independent of geometry and displayed level.

---

# Canonical Level 20 identity

Implement one Level 20 production configuration:

- displayed level: 20;
- progression index: 19;
- ROM `curlevel`: `$13`;
- effective one-based `lev`: `$14`;
- cycle: 2;
- cycle-local position: 4;
- zero-based remap index: 3;
- ROM shape row: 3;
- board index: 3;
- palette index: 1;
- medium/default production policy;
- terminal supported level.

Natural campaign and direct startup must use exactly this configuration.

---

# Canonical Shape 4 reuse

Reuse:

- first-cycle Level 4 / Shape 4;
- `LevelConfiguration.Level4Candidate`, or current canonical equivalent;
- `LevelLoader.LoadLevel4Binoculars()`;
- board index 3;
- closed topology;
- 16 lanes;
- existing vertices;
- existing model-frame data;
- accepted Shape 4 calibration/projection.

Do not copy coordinates.

Do not create Level 20 calibration.

---

# Proactive Shape 4 dispatch correction

The investigation already identified three displayed-Level-4-keyed production presentation paths that would prevent true Level 20 reuse.

Correct them generically as part of this milestone.

At minimum inspect/correct where applicable:

1. Shape 4 independent-axis model-frame mapping;
2. Shape 4 camera/vertical composition;
3. affine model-frame mapping;
4. bounded `RomTubeMappingCatalog` supported range.

Replace Shape 4 presentation semantics equivalent to:

```
displayedLevel == 4
```

with canonical Shape 4 identity:

```
ResolveShapeRow(displayedLevel) == 3
```

or a clearer existing shape-owner abstraction.

Do not alter displayed-level checks that legitimately control:

- HUD number;
- gameplay level;
- palette cycle;
- progression.

No Level 20-specific presentation branch.

---

# Shape 4 effective-output equivalence

Extend the accepted repeated-shape effective-output regression seam:

```
Level 1  ↔ Level 17 — Shape 1
Level 2  ↔ Level 18 — Shape 2
Level 3  ↔ Level 19 — Shape 3
Level 4  ↔ Level 20 — Shape 4
```

For representative:

- near tube points;
- middle tube points;
- far tube points;
- lane/entity registration points;

verify equivalence through:

- shape metadata;
- model frame;
- calibration;
- projection family;
- logical screen coordinates;
- portrait/host coordinates.

Exclude intentional differences:

- HUD level;
- palette;
- wave/gameplay configuration.

Preserve Level 4 numerical output.

---

# Cycle-1 palette

Use the existing cycle-1 block:

```
00 07 0B 08 44 03 0C 0C
```

Preserve established semantic role colors for:

- tube/web;
- HUD;
- player;
- Flipper;
- Tanker;
- Egg;
- Pulsar;
- Spiker;
- Spike;
- transient pulse/rail states.

Do not add Level 20 colors.

---

# Level 20 wave

Implement medium/default:

- original supply: 23;
- physical enemy envelope: 7;
- initial active Eggs: 4;
- max active Eggs: 4;
- max approaching Eggs: 2;
- hatch interval: 50 ticks.

Species:

- Flippers: 0–4;
- Tankers: exactly 1;
- Spikers: 1–2;
- Pulsars: exactly 2;
- Fuseballs: 0.

Use the generic ROM-style selector:

- satisfy minima;
- use Spiker/Tanker shortest-Spike policy where applicable;
- select remaining eligible species through existing bounded random availability;
- respect envelope/cargo constraints.

Do not hand-author a fixed enemy sequence.

---

# Starting Spikes

Level 20 has starting Spikes independently of Spiker eligibility.

ROM raw value:

```
$E0
```

Apply to all 16 playable lanes.

Use the established generic conversion:

```
(0xF0 - raw) * Level.Depth / 224
```

For `$E0` and depth 400:

```
~28.571428f
```

Prefer a named conversion helper or existing shared resolver.

Do not scatter the decimal.

Requirements:

- all 16 lanes initialized;
- Spike lane state independent of original supply;
- Spike lane state does not consume enemy-record slots;
- no arbitrary visual height tuning.

Classification:

- `$E0`: ROM-BACKED;
- host conversion: PROJECT TRANSLATION.

---

# Spiker eligibility independently

Implement medium/default:

```
minimum Spikers = 1
maximum Spikers = 2
```

This comes from Spiker min/max tables, not Spike height.

Ensure:

- selector must satisfy Spiker minimum;
- Spiker identities are ordinary original identities;
- Spikers use shared Egg/admission;
- Spikers use shared identity/ledger/reconstruction;
- Spikers can interact with existing starting Spike lane state.

No Level20Spiker.

---

# Dynamic Spike growth

Use existing shared Spiker/Spike mechanics.

Preserve ROM-backed/shared semantics:

- lane-indexed Spike state;
- if lane Spike is zero, seed through existing shared behavior;
- compare Spiker along/depth with lane Spike;
- dynamically modify the same Spike lane state used by starting Spikes;
- mark growth state;
- use shortest-Spike lane selection where applicable;
- retreat at established boundary;
- terminal conversion when pending supply is exhausted.

Starting Spikes and dynamically grown Spikes must use one shared lane-state representation.

Do not create separate "starting Spike" and "Spiker Spike" classes.

---

# Spike identity/state boundary

Starting Spikes are gameplay/lane state, not ordinary original enemy identities.

Tests must prove:

- 23 original identities remain 23 regardless of 16 starting Spikes;
- starting Spikes do not consume seven enemy slots;
- Spike lane state changes do not allocate original identities;
- Spiker remains an ordinary identity;
- Tanker cargo remains separate cargo identity.

Do not put Spike lanes into the ordinary identity ledger.

---

# `$24` FlipTwoThree strategy

Level 20 ordinary and Tanker-cargo Flippers use ROM P-code `$24`.

Implement/expose one reusable semantic route if the exact program does not already exist.

Valid semantic name should describe behavior, e.g.:

```
FlipTwoThreePattern
```

or a project-consistent equivalent.

Do not name it `Level20...`.

Required behavior:

```
2 flips one direction
reverse
3 flips other direction
reverse
2
reverse
3
...
```

Preserve the ROM Spike predicate governing whether the flip path is taken.

Trace existing shared movement code and avoid duplicating a previously implemented equivalent.

Use same route for:

- ordinary Flippers;
- Tanker cargo Flippers;
- reconstructed/re-entered actors.

Below-rim route must terminate at rim and enter shared rim lifecycle.

---

# `$24` exact tests

Add deterministic tests for:

- initial direction;
- first two-flip sequence;
- reverse;
- three-flip sequence;
- repeated 2/3 pattern;
- held/moving depth timing;
- Spike predicate;
- ordinary path;
- cargo path;
- reconstruction;
- rim handoff;
- rim pursuit.

Protect existing levels using similar/historical `$24` behavior.

Do not accept an approximate visually similar route if state/cadence differs from established P-code semantics.

---

# Flipper/Tanker speed

Use:

- raw ROM `$A6`;
- host project translation `2.8125f`.

Apply to:

- ordinary Flipper climb;
- Tanker climb.

Tanker copies the Flipper speed.

Do not visually tune.

Do not change accepted rim speed.

---

# Spiker movement

Use raw Level 20 Spiker speed:

```
$00
```

Under existing fixed-point translation:

```
host movement = 0
```

Do not arbitrarily raise it because zero appears unusual.

Implement the ROM-backed/configured zero movement behavior through shared Spiker mechanics.

Manual acceptance will determine whether the resulting observable behavior matches arcade play.

Do not create a special Level 20 "stationary Spiker" actor.

---

# Spiker projectile

Enemy-shot raw speed:

```
$C0
```

Existing host translation:

```
3
```

Spiker projectile must therefore remain visibly faster than the firing Spiker:

```
3 > 0
```

Preserve the accepted project-wide invariant.

Add a deterministic relation test.

Do not reuse a slower projectile interpretation.

---

# Spiker terminal behavior

Use existing shared terminal behavior:

- when generic pending supply is exhausted;
- applicable Spiker reaches its existing conversion boundary/state;
- convert through shared Tanker integration;
- identity continuity preserved;
- generated Tanker/cargo ownership handled generically.

Do not add Level 20 conversion logic.

Use semantic pending-supply policy.

---

# Tanker cargo

Level 20:

- one Tanker;
- shared two-Flipper cargo;
- cargo type `$01`;
- two distinct identities;
- outside original supply;
- ordinary `$24` route after release;
- shared release/reconstruction/completion.

Preserve:

- natural release;
- shot release;
- Super Zapper release.

No Level20 cargo actor.

---

# Level 20 Pulsar policy

Use shared parameterized `Pulsar`.

Configuration:

- exactly 2 Pulsars;
- raw threshold `$28`;
- mapped threshold approximately:

```
357.52212f
```

using existing endpoint conversion;

- fixed host speed `1.0f`;
- deep-side toward-rim host speed:

```
45f / 16f
```

- away/deep movement `1.0f`;
- pulse beat `$04`;
- medium Pulsar firing disabled.

Use existing named threshold helper.

Do not create a Level 20 Pulsar branch.

Preserve Level 17–19 configurations.

---

# Pulsar movement/collision

Reuse the accepted threshold-aware shared model:

- pre-move threshold selection;
- deep-side faster climb;
- near-rim fixed climb;
- post-move descending reversal;
- pause-state no movement;
- pulse-region gating;
- existing near-rim collision priority;
- identity/reconstruction/completion.

Do not redesign collision.

Manual acceptance remains the final observable fidelity authority.

---

# Fuseball absence

Fuseballs are ineligible:

```
minimum 0
maximum 0
```

Do not instantiate or activate:

- Fuseball actor;
- Fuseball firing;
- pending-supply terminal behavior;
- movement probabilities.

Dormant Fuseball parameters must remain dormant.

---

# Firing policy

Medium/default Level 20:

- shot holdoff: 23 ticks;
- final slot/index: 2;
- actual capacity: 3 active enemy shots;
- raw shot speed: `$C0`;
- host shot speed: 3.

Eligible firing species:

- Flipper;
- Tanker;
- Spiker.

Not medium-firing:

- Pulsar.

Absent:

- Fuseball.

Use generic firing gates:

- capacity;
- depth;
- state;
- random;
- holdoff.

No Level 20 firing loop.

---

# Egg/admission

Reuse shared:

- four initial Eggs;
- max active four;
- max approaching two;
- 50-tick hatch interval;
- lane/direction sequence;
- generic species selector;
- capacity blocking;
- death/re-entry.

Do not add Level 20 admission code beyond configuration/selector data.

---

# Death and reconstruction

Use generic architecture.

Verify:

- unresolved original identities re-enter through reserve/Egg;
- Spiker remains an original identity;
- unresolved Tanker cargo remains cargo-owned;
- starting Spike lane state is not an enemy identity;
- dynamic Spike state remains lane state;
- fresh actors receive current Level 20 movement/configuration;
- Pulsars rebuild shared runtime policy;
- destroyed identities remain destroyed.

No Level 20 reconstruction branch.

---

# Completion and Spike state

Preserve ROM/project behavior:

- Spike geometry itself does not substitute for resolving ordinary enemy supply;
- a surviving Spiker remains an active identity obligation;
- remaining Spike geometry does not by itself create an ordinary identity obligation;
- completion remains driven by generic unresolved identities/runtime state;
- ExitZoom Spike handling uses shared lifecycle;
- do not introduce a "all Spikes must be destroyed" Level 20 rule without ROM evidence.

Add focused tests.

Manual observation should include completion with remaining Spike geometry where reachable.

---

# Natural Level 19→20 progression

Implement:

```
Level 19
    -> ExitZoom
    -> Level 20 Approach
    -> Level 20 Playing
```

Preserve:

- score;
- lives;
- Super Zapper recharge;
- cycle-1 palette;
- Shape 4 approach;
- HUD 20;
- one canonical production configuration.

No temporary test configuration.

---

# Direct startup

Support:

```
--start-level 20
```

and:

```
--level 20
```

Both must resolve to the same production configuration as natural progression.

Preserve normal restart/direct-start conventions.

---

# Terminal boundary

Level 20 is terminal for this milestone.

Level 21 remains:

- unsupported;
- unimplemented;
- unreachable through natural progression;
- rejected through direct startup/recording validation.

Do not implement Level 21.

---

# Permanent automated tests

Add focused coverage.

## Mapping/presentation

- displayed/internal mapping;
- row 3/Shape 4;
- canonical geometry reuse;
- board index 3;
- cycle palette 1;
- Level 4↔20 effective-output equivalence;
- Level 1/17, 2/18, 3/19 equivalence remains passing;
- HUD remains displayed 20;
- entity/tube registration.

## Wave/eligibility

- 23 original supply;
- seven enemy-record envelope;
- Flippers 0–4;
- Tanker exactly 1;
- Spikers 1–2;
- Pulsars exactly 2;
- Fuseballs 0;
- starting Spikes independent from Spikers;
- Spiker eligibility independent from starting Spikes.

## Starting Spikes

- `$E0`;
- all 16 lanes;
- host height conversion;
- no original identities;
- no enemy slots consumed.

## Dynamic Spikes

- existing Spike lane state reused;
- growth;
- shortest-lane behavior;
- interaction with initial Spike state.

## `$24`

- exact 2/3 pattern;
- reversals;
- Spike predicate;
- ordinary/cargo;
- reconstruction;
- rim handoff.

## Spiker

- 1–2 selector;
- raw zero movement;
- shot speed 3;
- projectile faster-than-Spiker invariant;
- terminal conversion;
- identity continuity.

## Pulsar

- `$28` threshold mapping;
- 45/16 deep-side ratio;
- fixed speed;
- reversal;
- pauses;
- pulse/collision;
- firing off;
- reconstruction.

## Firing

- holdoff 23;
- capacity 3;
- Flipper/Tanker/Spiker eligible;
- Pulsar not medium-firing.

## Progression

- natural Level 19→20;
- direct Level 20;
- terminal Level 20;
- Level 21 unsupported;
- restart.

---

# Levels 1–19 regression gate

Run focused coverage for:

- Shape 1/17;
- Shape 2/18;
- Shape 3/19;
- Shape 4 Level 4 baseline and future Level 20 equivalence;
- Level 6 EightAdvanceTurn;
- prior `$24`/Spiker/Spike behavior;
- Level 15 semantic policy;
- Level 15 seed-1982;
- Level 17 compatibility Pulsar;
- Level 18/19 threshold Pulsars;
- Level 19 gameplay;
- Tanker cargo;
- rim lifecycle;
- identity/ledger/reconstruction/completion;
- firing;
- cycle palettes.

Use explicit VSTest hang timeout.

---

# Recording regression

Run unmodified:

`TEMP/GameplayRecordings/lvl1-16.json`

Require accepted complete result.

Run unmodified:

`TEMP/GameplayRecordings/lvl-17-test.json`

Require accepted complete Level 18 outcome.

Neither recording should naturally reach Level 20 under currently recorded input.

Do not modify recordings.

If a recording changes, isolate the first divergence.

Do not add playback compatibility hacks.

---

# Full validation

After focused gates:

1. full solution test suite with explicit hang timeout;
2. fresh non-incremental Release build;
3. `git diff --check`.

Require:

- zero failed tests;
- zero build errors;
- warnings accurately reported;
- no whitespace errors.

Canceled/timed-out/stalled/blocked commands are not passes.

---

# Manual gameplay/presentation handoff

Do not launch the game.

Provide:

## Direct Level 20

```
dotnet run --project src\Tempest.Game -- --start-level 20 --lives 10
```

## Optional overlay

```
dotnet run --project src\Tempest.Game -- --start-level 20 --lives 10 --background-opacity .5
```

## Natural transition

```
dotnet run --project src\Tempest.Game -- --start-level 19 --lives 10
```

## Neutral observation checklist

- Observe canonical Shape 4 / Level 4 effective presentation.
- Observe cycle-1 palette and Level 20 HUD.
- Observe all 16 lanes beginning with the translated `$E0` Spike height.
- Observe Spikers independently present at the expected wave behavior.
- Observe Spiker interaction with existing starting Spike lanes.
- Observe dynamic Spike growth where encountered.
- Observe `$24` Flipper 2/3 directional pattern.
- Observe Tanker cargo using the same `$24` route.
- Observe Flipper/Tanker climb speed.
- Observe stationary/zero-translated Spiker movement behavior without assuming it is wrong.
- Observe Spiker projectiles moving faster than Spikers.
- Observe Pulsar deep/near-rim transition with `$28`.
- Observe Pulsar pulse/lane/rim behavior.
- Observe absence of Fuseballs.
- Observe Flipper/Tanker/Spiker firing pressure.
- Observe death/re-entry and reconstruction.
- Observe natural Level 19→20 progression.
- Observe direct Level 20 startup/restart.
- Observe Level 20 completion, including remaining Spike geometry where encountered.
- Observe terminal Level 20 with no Level 21.
- Observe no obvious Levels 1–19 regression.

Do not phrase these as questions.

Do not ask Neal to reply to individual items.

After handoff state:

> Automated Level 20 implementation and validation are complete. Manual gameplay and presentation acceptance remain pending.

Then STOP.

---

# Documentation boundary

Level 20 remains a candidate.

Do not update durable documentation to claim it is manually accepted.

Do not close Level 20.

Do not stage, commit, or push.

---

# Required AI artifacts

Save this prompt as:

`AI-Logs/Prompts/2026-11-26-level20-bounded-production-implementation-prompt.md`

Create:

`AI-Logs/Reports/2026-11-26-level20-bounded-production-implementation-report.md`

Do not stage, commit, or push.

---

# Required report contents

1. Executive summary
2. Starting Git/worktree state
3. Authorities
4. Level 20 mapping
5. Shape 4 reuse
6. Shape 4 dispatch correction
7. repeated-shape 1–4 equivalence
8. cycle-1 palette
9. Level 20 production configuration
10. eligibility-before-parameters
11. supply/envelope
12. species ranges
13. starting Spike eligibility
14. `$E0` host translation
15. all-lane initialization
16. Spiker independent eligibility
17. dynamic Spike behavior
18. Spike identity/state distinction
19. Tanker cargo
20. `$24` reusable strategy
21. ordinary Flipper route
22. cargo route
23. shared rim handoff
24. Flipper/Tanker speed
25. Spiker movement
26. Spiker projectile relation
27. Spiker terminal conversion
28. Pulsar configuration
29. Pulsar threshold/movement
30. Fuseball absence
31. firing
32. Egg/admission
33. identity/ledger
34. reconstruction
35. completion/Spike behavior
36. natural progression
37. direct startup
38. terminal boundary
39. files changed
40. tests added/changed
41. Shape 4 presentation regression
42. prior repeated-shape regressions
43. prior gameplay regressions
44. Level 15 seed-1982
45. Levels 1–16 recording
46. Level 17-origin recording
47. focused tests
48. full suite
49. Release build
50. `git diff --check`
51. unresolved issues
52. evidence classifications
53. manual commands
54. neutral observation checklist
55. manual acceptance status: pending
56. final Git/worktree state
57. stage/commit/push: none
58. Level 21+ untouched
59. recommended next step

Do not abbreviate because implementation passes.

---

# Stop conditions

STOP rather than guess if:

- Shape 4 cannot be corrected generically;
- Level 4 output changes unexpectedly;
- starting Spike and Spiker eligibility become coupled incorrectly;
- Spike lanes enter ordinary identity accounting;
- `$24` requires a target-level actor;
- zero Spiker speed causes a runtime/lifecycle state that current shared mechanics cannot represent safely;
- Spiker projectile becomes slower than Spiker;
- shared Pulsar behavior regresses;
- completion incorrectly requires all Spike geometry to vanish;
- Levels 1–19 regress;
- recordings diverge unexpectedly;
- Level 21 becomes reachable;
- commands stall or Windows security blocks validation.

Do not weaken security.

---

# Completion criteria

Complete only when:

- Level 20 medium/default is implemented;
- mapping/shape/palette match investigation;
- Shape 4 dispatch is generic;
- Level 4↔20 output equivalence passes;
- 23 original supply is correct;
- starting Spikes initialize all lanes from `$E0`;
- Spiker 1–2 eligibility is independently configured;
- dynamic Spike behavior uses shared lane state;
- `$24` is implemented as reusable strategy;
- ordinary/cargo Flippers use it;
- Flipper/Tanker speed is correct;
- Spiker zero movement is represented without arbitrary tuning;
- Spiker projectile remains faster;
- Pulsars use shared `$28` policy;
- Fuseballs remain absent;
- firing matches medium ROM data;
- identities/reconstruction/completion remain generic;
- natural Level 19→20 and direct Level 20 work;
- Level 20 is terminal;
- Level 21 unsupported;
- recordings pass;
- focused tests pass;
- full suite passes;
- Release build succeeds with zero errors;
- `git diff --check` passes;
- nothing staged/committed/pushed;
- manual commands/checklist provided;
- manual acceptance pending.

Then STOP.

TEMPEST-END-LEVEL20-BOUNDED-PRODUCTION-IMPLEMENTATION-COMPLETE
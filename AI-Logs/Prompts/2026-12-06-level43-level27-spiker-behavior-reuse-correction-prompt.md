READ THIS ENTIRE USER-PROVIDED TASK BEFORE TAKING ANY ACTION.

Before using tools, opening files, running commands, changing files, or taking repository action:

1. Locate the completion token near the end of this user-provided task.
2. Verify exactly one complete standalone completion token beginning with `TEMPEST-END-`.
3. Automatically appended VS Code/agent context after the token does not invalidate it.
4. This check detects an incomplete or truncated user task, not appended agent context.
5. If exactly one valid token cannot be found, STOP before any project or repository action.

# Level 43 Reuse Accepted Level 27 Spiker Production Behavior

## Manual-test result

The previous Level 43 missing-Spiker correction fixed complete non-reachability.

Neal manually retested Level 43 and reports:

- a Spiker can now appear;
- the earlier Tanker cargo runtime crash remains fixed;
- the rest of Levels 39–43 gameplay passes;
- however, the Spiker appears only occasionally;
- this occasional occurrence is not the intended Level 43 behavior.

Neal has made the following project decision:

`Level 43 must reuse the accepted Level 27 Spiker behavior/model.`

Neal judges accepted Level 27 Spiker behavior to be similar to or the same as the observed MAME behavior on Level 43.

The maximum remains:

`MaximumSpikers = 1`

Do not treat the current occasional occurrence as accepted.

Levels 39–43 remain unaccepted candidates.

Accepted production remains Levels 1–38.

Do not stage, commit, or push.

## Required authority

Before doing anything else, physically open and read:

- `.github/copilot-instructions.md`
- `AI-Logs/Reports/2026-12-06-level39-43-bounded-production-implementation-report.md`
- `AI-Logs/Reports/2026-12-06-level39-43-tanker-cargo-identity-crash-correction-report.md`
- `AI-Logs/Reports/2026-12-06-level43-missing-spiker-production-correction-report.md`
- the corresponding prompts
- current Level 27 production configuration and selector
- current Level 27 Spiker admission/selection implementation
- current Level 43 production configuration and selector
- current shared Spiker actor and lifecycle
- relevant Level 27 Spiker tests
- current Level 43 Spiker tests
- current Tanker cargo crash regressions.

Read current durable authority before historical reports.

Do not reopen accepted Level 27 arcade investigation.

Do not launch MAME.

## Objective

Replace Level 43’s current occasional generic-choice Spiker occurrence with reuse of the accepted Level 27 Spiker production behavior/model.

This is not a request to:

- invent a new Level 43 Spiker mode;
- tune an arbitrary probability;
- force a permanent Spiker;
- guarantee that a Spiker is present every frame;
- copy Level 27’s complete level configuration;
- change Level 43’s other enemy configuration.

Determine how accepted Level 27 production governs Spiker creation, replacement, recurrence, simultaneous maximum, and physical-capacity interaction.

Reuse that accepted semantic behavior for Level 43 through the narrowest maintainable shared seam.

Preserve Level 43 identity, supply, species limits, presentation, cargo, speed, progression, and terminal boundary.

## Meaning of “reuse Level 27 Spiker behavior”

Reuse the accepted Level 27 Spiker production semantics needed to obtain the same practical Spiker presence pattern, including as applicable:

- how a Spiker identity is represented in the wave supply or ledger;
- how Spiker eligibility is established;
- how normal production admits or materializes the Spiker;
- how maximum-one simultaneous accounting is enforced;
- what happens after the active Spiker is destroyed or otherwise resolved;
- whether an unresolved Spiker returns through existing reserve, Egg, or re-entry mechanics;
- how physical capacity affects admission;
- how the Spiker interacts with existing starting Spikes;
- existing movement, firing, projectile, collision, destruction, scoring, Super Zapper, death/re-entry, and completion behavior.

Do not assume which of those mechanisms causes the observed Level 27 presence pattern.

Inspect the accepted Level 27 implementation and establish the actual reusable semantics.

Do not copy unrelated Level 27 species bounds, supply, cargo, presentation, or level identity into Level 43.

## Evidence classification

Record these separately:

### ARCADE-OBSERVED / SUPPLIED BY NEAL

- Level 43 must support at most one simultaneous Spiker.
- The corrected generic Level 43 selector now produces a Spiker only occasionally.
- That occasional behavior is manually rejected.
- Neal judges accepted Level 27 Spiker behavior similar to or the same as MAME Level 43 behavior.

### ACCEPTED REPEATED BEHAVIOR / PROJECT DECISION

- Reuse accepted Level 27 Spiker production behavior for Level 43.
- Preserve the existing shared Spiker actor and established fundamental behavior.

Do not claim that a newly inferred numeric frequency is ROM-backed.

Do not perform new MAME or ROM research.

## Fail-first behavioral reproduction

Add deterministic fail-first coverage that demonstrates the difference between:

- current Level 43 occasional generic-choice behavior; and
- accepted Level 27 Spiker production behavior.

The test must use real production selectors, ledger/admission, Eggs, capacity accounting, and lifecycle paths.

Do not directly instantiate Spikers merely to satisfy the test.

The fail-first evidence should establish which accepted Level 27 semantic is absent from Level 43.

Do not define success as “a Spiker can appear at least once.” The previous correction already proved reachability and manual testing found that insufficient.

The corrected test should prove that Level 43 follows the accepted Level 27 production model under equivalent relevant gameplay state while still enforcing Level 43’s maximum of one.

Avoid brittle random-frequency assertions.

Prefer deterministic state-transition and lifecycle assertions that explain the practical occurrence behavior.

## Narrow comparison

Compare Level 27 and current Level 43 only across Spiker-relevant production semantics:

- selector ownership;
- wave-ledger identity;
- minimum and maximum handling;
- reserve/Egg/admission;
- physical-capacity reservation;
- active-Spiker accounting;
- eligibility after destruction or resolution;
- death reconstruction/re-entry;
- Spike interaction;
- completion obligations;
- actor materialization.

Do not compare or copy unrelated level configuration.

Identify the exact semantic difference responsible for Level 43’s rejected occasional behavior.

Report the established cause.

## Level 43 configuration remains frozen

Preserve:

- displayed level 43;
- progression index 42;
- effective parameter `$2B`;
- ordinary supply 35;
- seven-unit physical envelope;
- canonical Level 11 presentation;
- shape row 10;
- cycle-2 palette;
- default starting Spikes at current accepted host representation;
- Flippers 0–5;
- Tankers 1–2;
- Spikers maximum 1;
- Pulsars 1–5;
- Fuseballs 1–3;
- cargo vector `[0x01, 0x01, 0x02, 0x03]`;
- homogeneous Flipper/Pulsar/Fuseball cargo;
- repeated Level 11/27 Flipper semantics;
- practical Flipper/Tanker speed 3.09375;
- enemy projectile speed 5;
- existing firing holdoff and shot capacity;
- Level 43 terminal;
- Level 44 unsupported.

Do not change these values to make Spiker occurrence easier.

If accepted Level 27 uses a configuration concept not currently represented for Level 43, extend the narrow shared Spiker-production seam rather than copying all Level 27 configuration.

## Existing shared Spiker actor

Reuse the existing accepted shared Spiker actor.

Preserve established:

- climb/movement behavior;
- Spike growth and interaction;
- firing behavior;
- enemy-shot relationship;
- projectile traveling faster up the tube than the firing Spiker;
- collision;
- destruction;
- scoring;
- Super Zapper;
- player death/reconstruction;
- re-entry;
- completion behavior.

Do not create:

- `Level43Spiker`;
- a Level-43-specific movement class;
- Level-43-specific projectile speed;
- Level-43-specific firing cadence;
- a special visual implementation.

The requested change concerns production behavior/model, not a new actor.

## Maximum one simultaneous Spiker

Continue to enforce:

`MaximumSpikers = 1`

A second simultaneous active Spiker must not be admitted.

Reusing Level 27 behavior must not increase the maximum above one.

At the same time, do not implement a one-time event that becomes permanently unavailable after the first Spiker resolves if accepted Level 27 behavior provides continuing Spiker participation through the remaining wave obligations.

Use the actual accepted Level 27 lifecycle semantics.

## Levels 39–42 remain no-Spiker

Preserve:

- Level 39 MaximumSpikers = 0
- Level 40 MaximumSpikers = 0
- Level 41 MaximumSpikers = 0
- Level 42 MaximumSpikers = 0

Real production controls must prove Levels 39–42 still cannot select, allocate, hatch, materialize, reconstruct, or re-enter Spikers.

Do not move the Spiker boundary earlier than Level 43.

## Tanker cargo crash correction remains frozen

Preserve the accepted candidate correction that added Levels 39–43 to capacity-aware Tanker cargo materialization.

Do not modify:

- capacity-aware dispatch;
- cargo vectors;
- typed cargo identity validation;
- physical-capacity disposition;
- `NotAllocatedForPhysicalCapacity`;
- Flipper/Pulsar/Fuseball cargo lifecycle;
- Tanker release geometry.

Run the full focused cargo-crash regression.

## Required tests

Add or update tests proving:

1. the rejected current Level 43 occasional-choice model fails to match Level 27 production semantics before correction;
2. Level 43 uses real Level 27 Spiker production semantics after correction;
3. real Level 43 production admits the existing shared Spiker;
4. maximum one simultaneous Spiker remains enforced;
5. accepted Level 27 and Level 43 produce equivalent Spiker-relevant transitions under equivalent relevant state;
6. Spiker resolution permits the next behavior required by the accepted Level 27 model;
7. player death reconstruction/re-entry remains correct;
8. Super Zapper remains correct;
9. completion obligations remain correct;
10. starting Spikes and Spiker growth use existing behavior;
11. Spiker projectile remains faster than Spiker movement;
12. Levels 39–42 remain no-Spiker;
13. Level 27 behavior remains unchanged;
14. Tanker cargo crash remains corrected;
15. Level 43’s other enemy configuration remains unchanged.

Do not rely only on a statistical random-run test.

Do not hard-code an invented frequency.

## Validation ladder

Run:

1. fail-first Level 27-versus-Level 43 production-semantic test;
2. Level 43 Spiker production tests;
3. Level 27 accepted Spiker tests;
4. maximum-one and recurrence/lifecycle tests;
5. Levels 39–42 no-Spiker controls;
6. shared Spiker movement/firing/projectile suites;
7. starting-Spike interaction tests;
8. death reconstruction/re-entry;
9. Super Zapper and completion;
10. Tanker cargo identity crash suite;
11. typed cargo lifecycle regressions;
12. Levels 39–43 focused configuration/selector tests;
13. progression through Level 43;
14. Level 43 terminal / Level 44 unsupported;
15. validator;
16. accepted Levels 1–38 relevant regressions;
17. protected Levels 1–16 campaign/profile;
18. protected Level 17-origin playback through the established bounded route;
19. complete solution suite with bounded hang timeout;
20. fresh clean non-incremental Release build;
21. `git diff --check`.

Do not launch the game.

Do not launch MAME.

Do not regenerate protected assets.

Canceled, timed-out, stalled, hung, security-blocked, invalid, or incomplete work is not a pass.

## Manual handoff

If automated validation passes, provide:

`dotnet run --project src\Tempest.Game\Tempest.Game.csproj -- --start-level 43 --lives 10`

Observation mode:

`dotnet run --project src\Tempest.Game\Tempest.Game.csproj -- --start-level 43 --lives 10 --invincible`

Manual retest focus:

- Level 43 practical Spiker presence now resembles accepted Level 27 behavior;
- Spiker is not merely an occasional incidental selector result;
- never more than one Spiker is simultaneous;
- Spiker movement and Spike growth look normal;
- Spiker projectile is faster than the Spiker;
- destruction and subsequent wave behavior remain normal;
- death/re-entry and Super Zapper remain normal;
- Tanker cargo crash remains fixed;
- Levels 39–42 remain no-Spiker;
- Level 43 wave completes and remains terminal.

Do not claim manual acceptance until Neal retests.

## Existing manual status

Record accurately:

- Tanker cargo runtime bug: manually confirmed fixed.
- Levels 39–42: pass manual gameplay testing.
- Level 43: all tested behavior passes except Spiker occurrence model.
- Previous Level 43 complete non-reachability bug: fixed.
- Previous corrected occasional Spiker behavior: manually rejected.
- Final Levels 39–43 acceptance remains pending.

## Prompt/report preservation

Save this prompt as:

`AI-Logs/Prompts/2026-12-06-level43-level27-spiker-behavior-reuse-correction-prompt.md`

Create:

`AI-Logs/Reports/2026-12-06-level43-level27-spiker-behavior-reuse-correction-report.md`

The report must include:

- manual evidence;
- distinction between reachability and accepted production behavior;
- fail-first comparison;
- exact Level 27 semantic owner reused;
- root cause of occasional Level 43 behavior;
- source and test files changed;
- maximum-one enforcement;
- lifecycle/recurrence behavior;
- shared actor preservation;
- Levels 39–42 controls;
- Tanker cargo crash regression;
- protected deterministic validation;
- full-suite result;
- Release result;
- `git diff --check`;
- manual retest commands;
- manual acceptance pending;
- worktree/index state;
- explicit NOT COMMITTED / NOT PUSHED status.

End with exactly one:

`LEVEL 43 LEVEL 27 SPIKER BEHAVIOR REUSE READY FOR MANUAL RETEST`

or:

`LEVEL 43 LEVEL 27 SPIKER BEHAVIOR REUSE NOT READY`

## Repository boundary

Do not stage, commit, or push.

Preserve the complete unaccepted Levels 39–43 candidate and all unrelated local material.

Do not absorb private, editor, workspace-normalization, ROM/MAME, screenshot/video, TEMP/UserData, protected-recording, build-output, cache, or unrelated AI files.

## Completion criteria

Complete only when:

- rejected occasional Level 43 behavior is reproduced or characterized through deterministic production semantics;
- accepted Level 27 Spiker production behavior is identified;
- Level 43 reuses that accepted semantic behavior;
- no arbitrary probability was invented;
- maximum simultaneous Spikers remains one;
- Levels 39–42 remain no-Spiker;
- shared Spiker actor behavior remains unchanged;
- Level 43 other configuration remains unchanged;
- Tanker cargo crash correction remains intact;
- accepted Level 27 remains unchanged;
- protected assets remain exact;
- full suite passes;
- Release succeeds with zero errors;
- `git diff --check` passes;
- manual acceptance remains pending;
- nothing is staged, committed, or pushed.

Then STOP.

TEMPEST-END-LEVEL43-LEVEL27-SPIKER-BEHAVIOR-REUSE-20261206
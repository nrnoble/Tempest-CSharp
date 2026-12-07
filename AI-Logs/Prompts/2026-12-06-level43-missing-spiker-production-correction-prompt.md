READ THIS ENTIRE USER-PROVIDED TASK BEFORE TAKING ANY ACTION.

Before using tools, opening files, running commands, changing files, or taking repository action:

1. Locate the completion token near the end of this user-provided task.
2. Verify exactly one complete standalone completion token beginning with `TEMPEST-END-`.
3. Automatically appended VS Code/agent context after the token does not invalidate it.
4. This check detects an incomplete/truncated user task, not appended agent context.
5. If exactly one valid token cannot be found, STOP before any project or repository action.

# Level 43 Missing Spiker Production Correction

## Manual-test disposition

The Levels 39–43 candidate has been manually retested after the Tanker cargo identity crash correction.

Neal reports:

- the Tanker cargo runtime crash is fixed;
- Levels 39, 40, 41, and 42 otherwise pass manual gameplay testing;
- Level 43 otherwise plays correctly;
- however, no Spiker appears on Level 43.

Therefore Levels 39–43 remain unaccepted only because the required Level 43 Spiker is not appearing.

Accepted production remains Levels 1–38 until Neal manually accepts this corrected candidate.

Do not stage, commit, or push.

## Required Level 43 behavior

Neal's manually established requirement is:

`MaximumSpikers = 1`

Level 43 is the return of normal Spiker gameplay after Levels 33–42 have no Spikers.

This means:

- a Spiker must actually be reachable through normal Level 43 production admission;
- no more than one Spiker may be active/represented simultaneously as governed by the existing maxima/accounting architecture;
- Level 43 uses the already-established accepted Spiker actor and behavior;
- no new Level-43-specific Spiker behavior mode is authorized.

Do not interpret `MaximumSpikers = 1` as merely a theoretical eligibility flag that never actually enters through production gameplay.

## Required authority

Before doing anything else physically open and read:

- `.github/copilot-instructions.md`
- `AI-Logs/Reports/2026-12-06-level39-43-bounded-production-implementation-report.md`
- `AI-Logs/Reports/2026-12-06-level39-43-tanker-cargo-identity-crash-correction-report.md`
- the corresponding prompts
- current Level 43 configuration and selector
- current production Egg/admission path
- current shared Spiker actor/configuration/firing/growth path
- current accepted Spiker-producing levels and tests
- current LevelPolicyValidator Spiker reporting.

Do not repeat Level 43 ROM configuration extraction.

Do not investigate presentation, cargo, speeds, Pulsars, Fuseballs, Tankers, Flipper movement, or starting Spike height.

## Objective

Reproduce fail-first why Level 43's configured Spiker never appears through real production gameplay.

Establish the exact selector/admission/configuration cause.

Implement the smallest maintainable correction so Level 43 production can actually admit a normal Spiker while respecting `MaximumSpikers = 1`.

Reuse existing accepted Spiker behavior unchanged.

## Fail-first production-path requirement

Add a deterministic test that exercises actual Level 43 production rather than directly constructing a Spiker.

The test must establish before correction that:

- Level 43 configuration reports Spiker eligibility/maximum 1;
- real Level 43 Eggs/admission run through the intended Level 43 selector;
- despite that configuration, the current production path cannot produce a Spiker.

Then after correction prove:

- normal Level 43 production can select/admit a Spiker;
- the admitted actor is the existing shared Spiker actor;
- the production accounting never permits more than the accepted maximum of one simultaneous Spiker;
- Spiker lifecycle interacts normally with existing starting Spikes;
- the Level 43 wave can continue normally after Spiker creation/destruction.

Do not satisfy this test by directly instantiating a Spiker outside real production selection/admission.

## Narrow root-cause investigation

Compare Level 43 production against accepted earlier levels where Spikers are known to be active.

Inspect only:

- Level 43 selector eligibility;
- species minima/maxima;
- available-species calculation;
- random/cyclic selection;
- Egg admission dispatch;
- physical-capacity accounting;
- Spiker-specific minimum/maximum checks;
- conversion/materialization of selected Spiker identity;
- any compatibility policy that may intercept Level 43;
- any supported-level boundary that still assumes Spikers remain absent after Level 42.

Determine the actual cause from source and fail-first evidence.

Do not assume the cause from configuration constants alone.

## Frozen Level 43 configuration

Preserve all already-established Level 43 configuration unless the investigation establishes that the missing Spiker is caused by an incorrect representation of the already-approved Spiker eligibility.

Preserve:

- ordinary supply 35;
- seven-unit physical envelope;
- canonical Level 11 presentation;
- cycle-2 palette;
- default starting Spikes at existing host representation 20;
- Flippers 0–5;
- Tankers 1–2;
- Pulsars 1–5;
- Fuseballs 1–3;
- MaximumSpikers = 1;
- existing Level 43 cargo vector `[01,01,02,03]`;
- repeated Level 11/27 Flipper semantics;
- practical Flipper/Tanker speed 3.09375;
- enemy projectile translation 5;
- holdoff 20;
- three active enemy-shot slots;
- Level 43 terminal;
- Level 44 unsupported.

Do not change the Level 43 cargo configuration.

Do not change Levels 39–42.

## Existing Spiker behavior only

Once admitted, Level 43 Spiker must use the existing accepted shared Spiker behavior.

Preserve existing mechanics including:

- movement/climb behavior;
- Spike interaction/growth;
- firing;
- projectile behavior;
- projectile traveling up the tube faster than the firing Spiker;
- collision/destruction;
- score;
- player-death/re-entry handling where applicable;
- Super Zapper interaction;
- completion semantics.

Do not:

- create `Level43Spiker`;
- create Level-43-specific movement;
- create Level-43-specific projectile speed;
- create Level-43-specific firing cadence;
- recalibrate Spiker speed;
- launch MAME.

If current shared Spiker configuration already exposes the needed reusable values, use them.

If Level 43 requires a genuinely new behavior semantic rather than admission/configuration reuse, STOP and report the conflict before inventing it.

## Starting Spikes

Level 43 already starts with the accepted default Spikes.

Unlike Levels 39–42, Level 43 can have one Spiker.

Once the existing shared Spiker is admitted, existing Spiker-driven Spike behavior should therefore operate normally.

Do not create new Spike growth rules.

Do not alter starting Spike height.

## Maximum versus occurrence

Protect both concepts:

- `MaximumSpikers = 1` means no more than one simultaneous Spiker;
- production selection/admission must nevertheless make Spiker occurrence actually reachable.

Do not solve the manual failure by forcing a permanent Spiker or bypassing normal selection.

Do not guarantee a Spiker is present every frame or immediately at level start unless existing accepted selector semantics explicitly require that.

The candidate must allow normal production gameplay to produce the configured Spiker through the established selector/admission model.

Use deterministic test control to establish reachability.

## Levels 39–42 controls

Preserve:

- Level 39 MaximumSpikers = 0;
- Level 40 MaximumSpikers = 0;
- Level 41 MaximumSpikers = 0;
- Level 42 MaximumSpikers = 0.

Add/retain production-path regressions proving none of those levels can admit a Spiker.

The correction must begin at Level 43 only because Level 43 configuration authorizes the Spiker.

Do not move the boundary earlier.

## Relevant accepted controls

Regression-check representative accepted Spiker levels that exercise the same shared actor/admission semantics.

Use current durable authority and tests to choose the appropriate controls.

Do not reinvestigate their arcade configuration.

Their purpose is to prove the shared Spiker behavior remains unchanged while Level 43 becomes reachable through production.

## Tanker cargo crash correction is frozen

The immediately preceding correction fixed:

`Tanker cargo identities do not match released cargo`

for the Levels 39–43 candidate.

Preserve that correction exactly.

Run its focused regressions.

Do not alter capacity-aware cargo dispatch, cargo vectors, identity validation, or typed-cargo lifecycle unless a test demonstrates an actual regression caused independently by this Spiker correction.

## Validation ladder

After fail-first reproduction and the narrow correction run:

1. new Level 43 real-production Spiker reachability test;
2. Level 43 maximum-one simultaneous Spiker test;
3. Level 43 existing shared Spiker behavior/firing/projectile tests;
4. Level 43 Spike-growth interaction through existing mechanics;
5. Levels 39–42 no-Spiker production controls;
6. representative accepted earlier Spiker controls;
7. Levels 39–43 focused configuration and selector suite;
8. Tanker cargo identity crash regression suite;
9. typed Flipper/Pulsar/Fuseball cargo regressions;
10. progression through Level 43;
11. Level 43 terminal / Level 44 unsupported;
12. validator coverage;
13. accepted Levels 1–38 relevant regressions;
14. protected Levels 1–16 campaign/profile;
15. protected Level 17-origin playback through the established bounded route;
16. complete solution suite with bounded hang timeout;
17. fresh clean non-incremental Release build;
18. `git diff --check`.

Do not launch the game.

Do not launch MAME.

Do not regenerate protected assets.

Canceled, timed-out, stalled, hung, security-blocked, invalid, or incomplete work is not a pass.

## Manual handoff

If automated validation passes, provide:

`dotnet run --project src\Tempest.Game\Tempest.Game.csproj -- --start-level 43 --lives 10`

and observation mode:

`dotnet run --project src\Tempest.Game\Tempest.Game.csproj -- --start-level 43 --lives 10 --invincible`

Manual retest focus:

- a Spiker actually appears during normal Level 43 gameplay;
- never more than one simultaneous Spiker;
- existing Spiker movement looks normal;
- Spiker interacts with starting Spikes normally;
- Spiker projectile travels faster up the tube than the Spiker;
- Spiker can be destroyed normally;
- the previous Tanker cargo crash remains fixed;
- ordinary cargo and enemy behavior remain normal;
- death/re-entry and Super Zapper remain normal;
- wave completes;
- Level 43 remains terminal;
- no regression in Levels 39–42.

Do not claim acceptance until Neal retests.

## Existing manual disposition

Record accurately:

- Tanker cargo runtime bug: manually confirmed fixed.
- Levels 39–42: otherwise pass manual gameplay testing.
- Level 43: otherwise passes, but manual acceptance is blocked by missing Spiker occurrence.
- Final Levels 39–43 acceptance remains pending until Level 43 Spiker correction passes Neal's retest.

## Prompt/report preservation

Save this prompt as:

`AI-Logs/Prompts/2026-12-06-level43-missing-spiker-production-correction-prompt.md`

Create:

`AI-Logs/Reports/2026-12-06-level43-missing-spiker-production-correction-report.md`

The report must contain:

- manual evidence and acceptance status;
- fail-first production reproduction;
- exact root cause;
- correction;
- source/test files changed;
- proof that real Level 43 production can admit a Spiker;
- proof of maximum-one accounting;
- proof Levels 39–42 remain no-Spiker;
- shared Spiker behavior reuse;
- Tanker cargo crash regression;
- protected profile/playback;
- full-suite results;
- Release result;
- `git diff --check`;
- manual retest command;
- pending manual acceptance;
- worktree/index state;
- explicit NOT COMMITTED / NOT PUSHED status.

End with exactly one:

`LEVEL 43 SPIKER PRODUCTION CORRECTED — READY FOR MANUAL RETEST`

or:

`LEVEL 43 SPIKER PRODUCTION NOT CORRECTED`

## Repository boundary

Do not stage, commit, or push.

Preserve the unaccepted Levels 39–43 candidate and all unrelated local material.

Do not absorb private, editor, workspace-normalization, ROM/MAME, screenshot/video, TEMP/UserData, protected-recording, build-output, cache, or unrelated AI files.

## Completion criteria

Complete only when:

- missing Level 43 Spiker is reproduced fail-first through real production;
- root cause is established;
- Level 43 production can admit the existing shared Spiker;
- maximum simultaneous Spikers remains 1;
- Levels 39–42 remain unable to admit Spikers;
- shared Spiker behavior is unchanged;
- Spiker projectile lead remains correct;
- existing Spike interaction is reused;
- Tanker cargo crash correction remains intact;
- Level 43 configuration otherwise remains unchanged;
- accepted Levels 1–38 remain unchanged;
- protected assets remain exact;
- full suite passes;
- Release succeeds with zero errors;
- `git diff --check` passes;
- manual acceptance remains pending;
- nothing is staged, committed, or pushed.

Then STOP.

TEMPEST-END-LEVEL43-MISSING-SPIKER-CORRECTION-20261206
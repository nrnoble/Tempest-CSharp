# Tempest Generic Spiker Maximum-Height, Near-Rim Hop, and Lifecycle Correction

## FAIL-CLOSED COMPLETION-TOKEN CHECK

Read the entire user-provided task before taking any action.

Before tools, files, commands, modifications, tests, builds, temporary experiments, or repository actions:

1. Locate the completion token near the end of this user-provided task.
2. Verify that exactly one complete token beginning with `TEMPEST-END-` appears on a line by itself in the user-provided task.
3. The token may contain only uppercase ASCII letters, digits, and hyphens after the `TEMPEST-END-` prefix.
4. VS Code/agent-generated reminders, tagged-file information, attachment metadata, or other system-generated context appearing after the user's completion token do not invalidate it.
5. This check exists only to detect an incomplete or truncated user task.
6. If exactly one complete standalone `TEMPEST-END-` token cannot be found, STOP before any project or repository action and explain why.

The unique completion token is the final standalone line below.

---

# Retry context

A previous copy of this implementation task was rejected by the fail-closed completion-token check because that prompt incorrectly used an obsolete completion-token format.

The rejected attempt was stopped before project/repository action.

Do not treat the prior rejection as an implementation attempt, partial implementation, failure of the technical plan, or reason to alter scope.

This corrected prompt is the authoritative implementation task.

---

# Task

Implement the bounded generic Spiker maximum-height and lifecycle correction established by the completed read-only investigation.

The Level 20 Spiker-speed correction is already implemented and must remain intact:

- Level 20 selects ROM speed row `$D0`.
- ROM `crack_speed($D0)` gives signed fixed-point `$FE80`.
- The bounded C# host translation remains `1.5f`.
- Active production Spikers require finite positive movement.
- Level 20 Spikers now advance from the deep end.
- Ordinary Blaster shots can destroy moving Level 20 Spikers.
- Spiker projectiles retain greater effective progress than the Spiker.
- The stationary-Spiker completion deadlock is fixed.

Do not recalibrate Spiker speed.

A separate manual defect remains:

- Level 20 Spikers retreat substantially too early.
- In repeated manual play, no observed Spiker climbed farther than approximately halfway up the tube, and the practical maximum may be lower.
- MAME Spikers can reach their maximum just below the rim.
- Earlier accepted C# Spiker levels, particularly Level 15, can show the expected near-rim behavior.

The completed root-cause investigation established:

- The ROM does not use C#'s synthetic `Growth > 100` random-retreat rule.
- The synthetic rule can trigger retreat far below the rim.
- The ROM uses a shared deterministic lifecycle based on:
- deep/reverse coordinate `$20`;
- near-rim/hop threshold `$F2`;
- hop/return coordinate `$F0`;
- persistent lane-Spike state;
- shortest-Spike lane selection;
- generic pending-enemy supply;
- continued Spiker lifecycle while supply remains;
- in-place Tanker conversion when supply is exhausted.
- Spiker actor position and persistent Spike-tip position are separate state.
- Starting Spike height does not define the Spiker actor's maximum height.
- Current C# lacks the ROM near-rim lane-hop behavior.
- Current C# omits Level 20 from the applicable pending-supply continuation policy.
- Level 20 speed `1.5f` affects traversal time, not the correct maximum-height decision.

Implement the smallest generic shared correction.

Do not create a Level 20-specific Spiker class, branch, maximum value, or lifecycle.

Stop after automated validation and provide a neutral manual Level 20 handoff.

Do not stage, commit, or push.

---

# Required authorities

Read completely:

`AI-Logs/Reports/2026-11-28-level20-spiker-maximum-height-root-cause-investigation-report.md`

`AI-Logs/Reports/2026-11-28-level20-generic-spiker-correction-report.md`

`AI-Logs/Reports/2026-11-28-level20-spiker-speed-destroyability-root-cause-investigation-report.md`

Also read as needed:

`AI-Logs/Reports/2026-11-26-level20-bounded-production-implementation-report.md`

`AI-Logs/Reports/2026-11-26-level20-rom-configuration-readonly-investigation-report.md`

Relevant accepted Spiker reports for Levels 4–16, especially:

- Level 7 lifecycle and projectile behavior;
- Level 9 Spiker speed/projectile behavior;
- Level 11 lifecycle integration;
- Level 15 terminal Spiker behavior and manual acceptance;
- Level 16 lifecycle behavior.

Read current durable authorities:

`TEMPEST-BEHAVIOR-SPEC.md`

`TEMPEST-DEVELOPMENT-NOTES.md`

`.github/copilot-instructions.md`

Inspect current production:

- `Spiker.cs`;
- `Spike.cs`;
- `TempestGame.cs`;
- `Level.cs`;
- `LevelConfiguration.cs`;
- `Level20WaveSelection.cs`;
- `ActiveSpikerSpeedResolver.cs`;
- identity/ledger/reconstruction/completion code;
- player-shot and enemy-shot code;
- relevant tests.

Use the project-local Atari Rev. 2 disassembly:

`Reference/arcade/Tempest Rom Source code.md`

Do not search the Internet for replacement ROM material.

The maximum-height investigation is the immediate implementation specification. If current source materially contradicts it, STOP and reconcile before editing.

---

# Manual status to record

Record:

**MANUAL LEVEL 20 SPIKER FOLLOW-UP — MAXIMUM HEIGHT REJECTED**

After the generic speed correction, Neal observed:

- Level 20 Spikers now move.
- Ordinary Blaster fire can destroy them.
- The former stationary-Spiker deadlock is corrected.
- Spikers retreat substantially before the expected near-rim maximum.
- No observed Level 20 Spiker reached farther than approximately halfway up the tube.
- The observed ceiling may be below halfway.
- MAME Spikers can reach just below the rim.
- Accepted prior C# levels, particularly Level 15, can exhibit the expected near-rim reach.

The approximate halfway observation is not an exact measurement or tuning target.

Level 20 remains unaccepted pending correction and manual retest.

---

# Strict scope

This task authorizes only:

- replacement of the synthetic normal-retreat decision with the shared ROM-derived maximum-height lifecycle;
- a named shared ROM-to-host Spiker boundary mapping;
- near-rim maximum reach;
- shared lane-hop and shortest-Spike selection;
- applicable pending-supply continuation;
- existing terminal Tanker conversion;
- necessary shared lifecycle states or semantic policies;
- permanent regression tests;
- automated validation;
- paired AI prompt/report artifacts.

This task does not authorize:

- Spiker speed calibration;
- Level 20-only actor behavior;
- broad rewrite of enemy movement;
- changing player-shot collision;
- changing enemy-shot speed;
- changing Super Zapper;
- weakening completion;
- changing starting Spike height;
- changing Spiker eligibility;
- changing Flipper/Tanker/Pulsar behavior;
- changing Level 20 presentation;
- implementing Level 21 or later;
- screenshot or video analysis;
- interactive game launch;
- stage, commit, or push.

---

# Starting repository protection

Before changing anything, record:

- branch;
- HEAD;
- upstream;
- ahead/behind;
- staged state;
- tracked modifications;
- untracked relevant files;
- ownership of the Level 20 candidate;
- existing Level 20 AI artifacts;
- unrelated protected files.

The Level 20 candidate is intentionally uncommitted.

Preserve all current Level 20 work.

Do not clean, reset, restore, stash, delete, move, or overwrite unrelated material.

Preserve:

- `Reference/arcade/MBUCOD.V05.txt`;
- ROM/reference material;
- TEMP;
- recordings;
- screenshots;
- videos;
- user files;
- existing AI-Logs.

If unrelated tracked changes cannot be separated safely, STOP before editing.

---

# Architectural requirements

## Shared Spiker lifecycle

Use one shared Spiker implementation.

Do not add displayed-level checks inside `Spiker.Update`.

Level configuration may select semantic policies or translated boundaries, but the actor lifecycle remains generic.

## Actor position versus Spike-tip state

Keep these concepts separate:

- Spiker actor position;
- persistent lane-Spike tip;
- current lane;
- movement direction;
- pending-supply state;
- terminal conversion state.

A nonzero starting Spike must not cap the Spiker actor's maximum height.

## Speed versus maximum height

Preserve the corrected active-speed semantics.

For Level 20:

- raw speed `$D0`;
- ROM magnitude `1.5`;
- host translation `1.5f`.

Do not change the speed to force a higher climb.

## Completion

Completion must remain blocked by unresolved Spiker identities.

Do not waive a Spiker obligation, add a timeout kill, or require Super Zapper.

## Eligibility

Levels 17–19 remain Spiker-ineligible.

Do not reintroduce the old Level 17 eligibility defect.

---

# Remove the synthetic normal-retreat authority

The current shared C# lifecycle allows normal retreat when:

`Growth > 100`

and a random `shouldRetreat()` decision succeeds.

The investigation established that this is not the ROM maximum-height rule and can cause low-to-mid-tube retreat.

Required correction:

- Remove this synthetic branch from normal maximum-height selection.
- Do not let random retreat determine the ordinary climb maximum.
- Do not simply increase the synthetic threshold.
- Do not change the random probability.
- Do not retain the branch as a hidden fallback for Level 20.
- Preserve `Growth` only if another still-supported behavior genuinely requires it.
- If `Growth` has no remaining legitimate lifecycle responsibility, remove or narrow it carefully with regression coverage.

Do not preserve obsolete behavior merely because prior tests encode it.

---

# Shared ROM-derived Spiker boundary mapping

Create or reuse a named semantic translation for the ROM Spiker boundaries.

ROM authorities:

- `$20`: deep reversal/clamp;
- `$F2`: near-rim hop threshold;
- `$F0`: hop/return coordinate;
- `$F1`: zero-lane Spike seed, where applicable.

The implementation must express these through a shared ROM-to-host simulation-depth seam.

Do not scatter decimal host constants.

Do not visually choose a near-rim value.

The mapping must:

- document the ROM source;
- document endpoint orientation;
- distinguish simulation depth from rendering;
- produce finite host boundaries;
- remain reusable for eligible Spiker levels.

If one formula cannot defensibly cover `$20`, `$F0`, `$F1`, and `$F2`, use explicit named conversions with documented semantics.

---

# Maximum-height behavior

During normal Building/climbing:

- apply configured positive Spiker speed;
- maintain persistent lane-Spike relationship;
- do not retreat because a synthetic cumulative-growth threshold was crossed;
- continue climbing until the shared near-rim policy is reached;
- apply deterministic equality/crossing behavior;
- clamp/normalize consistently at the translated boundary;
- prevent overshoot from producing invalid state;
- transition into the shared hop/continuation lifecycle.

The permanent test must prove maximum reach before retreat/hop.

Do not settle for “Height became positive.”

---

# Near-rim hop and lane selection

Implement the shared near-rim hop behavior established by ROM evidence.

At the near-rim boundary:

- inspect persistent lane-Spike states;
- select the shortest/deepest acceptable Spike lane using ROM-derived ordering;
- handle zero-height lane state according to proven ROM semantics;
- use deterministic tie-breaking;
- update the Spiker's lane generically;
- place the Spiker at the translated hop/return position;
- preserve identity;
- do not allocate another Spiker;
- do not reset or duplicate original supply;
- do not create Level 20-only lane behavior.

The algorithm must work with:

- zero initial lane Spikes;
- nonzero initial lane Spikes;
- Level 20's all-lanes-initialized state;
- one active Spiker;
- two active Spikers;
- tied lane heights;
- independently evolving lane states.

Reuse current topology helpers where practical.

---

# Persistent Spike growth

Preserve one shared lane-state representation for:

- starting Spikes;
- dynamic growth;
- lane selection;
- rendering;
- continued Spiker interaction.

Required invariants:

- starting Spike geometry is not an original enemy identity;
- Spike state does not consume enemy slots;
- actor and Spike tip remain distinct;
- moving to a new lane uses that lane's existing persistent Spike state.

Do not create separate starting/dynamic Spike object models.

---

# Deep reversal and retreat

Implement the shared deep/reversal policy consistent with ROM `$20`.

Requirements:

- translate the boundary through the named conversion seam;
- apply direction consistently;
- clamp deterministically;
- avoid floating-point oscillation;
- preserve positive speed magnitude;
- maintain Spike growth direction/state;
- do not conflate deep reversal with return-to-reserve removal.

If a distinct semantic state is necessary, add the smallest generic state.

Do not add a Level 20 state.

---

# Pending-supply continuation

The investigation found Level 20 absent from the applicable Spiker continuation gate.

Express the behavior through a semantic shared policy, not a displayed-level list.

At near-rim hop/continuation:

## Generic supply remains

- preserve the same Spiker identity;
- continue the shared Spiker lifecycle;
- use hop/return position;
- retain runtime configuration;
- do not return the original identity to reserve solely because the prior C# lifecycle ended;
- do not allocate another Egg/identity without explicit lifecycle authority.

## Generic supply exhausted

- use existing shared in-place terminal conversion;
- preserve identity continuity;
- create existing Flipper-carrying Tanker representation;
- preserve cargo ownership;
- preserve ledger/completion behavior.

Protect accepted Level 15 terminal Spiker behavior.

---

# Terminal conversion

Do not redesign accepted terminal conversion.

Verify corrected near-rim lifecycle feeds the shared conversion path.

Permanent coverage must prove:

- pending-positive continuation remains Spiker;
- pending-zero conversion uses the same original identity;
- exactly one runtime representation exists;
- Tanker cargo ownership remains correct;
- completion remains blocked until obligation resolves.

---

# Earlier accepted levels

Earlier manual acceptances remain authoritative.

Required approach:

- Apply the generic ROM-derived lifecycle only where evidence supports shared semantics.
- Do not recalibrate earlier Spiker speeds.
- Preserve Level 7 and Level 9 accepted speed/projectile behavior.
- Preserve Level 11–16 identity, firing, terminal conversion, and completion behavior.
- Add deterministic regression coverage.
- Treat Level 15 as the strongest manually accepted near-rim control.
- Do not require Neal to replay every earlier level unless automated evidence identifies a specific regression.

If an accepted earlier deterministic behavior inevitably changes, STOP and report the exact difference before broadening scope.

---

# Level 15 control

Add deterministic control coverage proving Level 15:

- remains eligible for Spikers;
- retains accepted speed/configuration;
- reaches the shared near-rim boundary;
- preserves actor/Spike-tip separation;
- continues or converts under its accepted pending-supply policy;
- preserves identity/Tanker integration;
- preserves projectile lead;
- remains normally destroyable.

Do not change Level 15 presentation, wave data, or speed.

---

# Level 20 maximum-height oracle

Replace the insufficient “positive climb and eventual retreat” oracle with an end-to-end lifecycle test.

Prove:

1. Level 20 Spiker is created through production configuration.
2. Speed remains `1.5f`.
3. all starting Spike lanes retain translated `$E0` state.
4. Spiker climbs through shared lifecycle.
5. actor reaches the named translated near-rim boundary.
6. actor does not retreat/hop before that boundary.
7. reached height is decisively above the manually rejected lower/middle region.
8. expected boundary derives from ROM/project translation, not visual percentage.
9. Spike tip and actor remain separate state.
10. following lifecycle transition is deterministic.

Do not inject `shouldRetreat = false` as a workaround.

Production lifecycle must enforce the invariant.

---

# One- and two-Spiker coverage

Add deterministic coverage for:

## One Spiker

- climb;
- Spike growth;
- maximum reach;
- hop;
- continuation;
- terminal conversion.

## Two Spikers on different lanes

- independent actor positions;
- independent state;
- shared lane collection without accidental coupling;
- deterministic lane selection.

## Tied lane heights

- deterministic tie-breaking;
- no identity duplication/loss;
- no premature mutual retreat.

Use production topology and lane helpers where practical.

---

# Starting-Spike cases

Cover:

- zero lane Spike;
- one nonzero lane Spike;
- all Level 20 lanes initialized `$E0`;
- tied heights;
- mixed heights;
- shortest/deepest acceptable lane selection.

Initial persistent Spike height must not become the actor maximum.

---

# Speed-independence protection

Preserve:

- Spiker `1.5f`;
- enemy shot `3.0f`;
- projectile lead.

Prove maximum-height correction does not require changing speed.

If maximum-height tests fail, fix lifecycle/boundary semantics rather than movement speed.

---

# Ordinary-shot destroyability

Preserve:

- normal same-lane Blaster-shot destruction;
- no deep-end special hitbox;
- no expanded collision geometry;
- no Super Zapper requirement.

Add coverage at:

- lower climb;
- near-rim climb;
- after lane hop where applicable.

Do not alter collision unless another independent defect is proven.

---

# Projectile relationship

Preserve:

`effective projectile progress > effective Spiker progress`

Use production movement methods/cadence where practical.

Protect Level 7 and Level 9 accepted relationships.

---

# Completion and deadlock

Keep normal completion accounting.

Prove:

- unresolved Spiker blocks completion;
- corrected lifecycle is normally resolvable;
- no synthetic shallow-retreat loop causes infinite recycling;
- ordinary shots resolve active Spikers;
- pending-zero conversion remains resolvable;
- remaining Spike geometry is not an ordinary identity obligation;
- no timeout kill/waiver/purge exists.

---

# Super Zapper preservation

Do not modify Super Zapper.

Retain coverage proving shared Spiker resolution remains functional.

---

# Rendering separation

Verify:

- Spiker simulation height uses shared entity-depth projection;
- Spike geometry uses persistent lane state;
- near-rim actor/Spike tip remain correctly registered;
- simulation changes do not alter Shape 4 projection;
- Level 4↔20 effective-output equivalence remains intact.

Do not alter presentation unless this correction concretely regresses it.

---

# Level 20 non-Spiker freeze

Preserve:

- canonical Shape 4 presentation;
- repeated-shape equivalence;
- cycle-1 palette;
- HUD;
- original supply 23;
- envelope 7;
- starting Spike `$E0`;
- Spiker min/max 1–2;
- `$24` Flipper route;
- Tanker cargo;
- Flipper/Tanker speed;
- Pulsars;
- firing holdoff/capacity;
- Level 19→20 progression;
- direct Level 20 startup;
- terminal Level 20;
- Level 21 unsupported.

Do not modify unrelated Level 20 behavior.

---

# Focused automated validation

Run bounded focused tests covering:

- shared Spiker lifecycle;
- Level 20 maximum;
- near-rim hop;
- lane selection;
- pending-positive continuation;
- pending-zero conversion;
- ordinary-shot destruction;
- projectile lead;
- one/two-Spiker scenarios;
- Spike lane-state cases;
- completion;
- reconstruction;
- Super Zapper;
- Level 15 control;
- relevant Levels 4–16 Spiker regressions;
- Levels 17–19 ineligibility;
- Level 20 non-Spiker freeze.

Use explicit VSTest hang timeout.

---

# Recording regression

Run unmodified:

`TEMP/GameplayRecordings/lvl1-16.json`

Require its accepted complete result.

Run unmodified:

`TEMP/GameplayRecordings/lvl-17-test.json`

Require its accepted Level 18 result.

Do not modify recordings.

If `lvl1-16.json` diverges because affected Spikers now follow corrected shared lifecycle behavior:

- isolate the first divergence;
- compare it with accepted prior-level behavior;
- STOP if the difference cannot be reconciled without overriding manual acceptance.

Do not silently accept divergence.

---

# Full automated validation

After focused gates:

1. full solution suite with bounded hang timeout;
2. fresh non-incremental Release build;
3. `git diff --check`.

Require:

- zero test failures;
- zero build errors;
- warnings reported exactly;
- no whitespace errors.

Canceled, timed-out, stalled, hung, or blocked commands are not passes.

---

# Manual Level 20 handoff

Do not launch the game.

Provide:

`dotnet run --project src\Tempest.Game -- --start-level 20 --lives 10`

Optional natural transition:

`dotnet run --project src\Tempest.Game -- --start-level 19 --lives 10`

Neutral observation checklist:

- Observe Spikers climbing from the deep end to just below the rim.
- Observe the previous lower/middle-tube maximum no longer occurring.
- Observe near-rim hop/repeated lifecycle behavior.
- Observe lane selection and persistent Spike growth.
- Observe one- and two-Spiker situations remaining coherent.
- Observe ordinary Blaster shots destroying Spikers at low and high positions.
- Observe Spiker projectiles pulling ahead.
- Observe pending-supply continuation and terminal conversion where encountered.
- Observe remaining-Spiker-only situations remaining completable without Super Zapper.
- Observe Super Zapper unchanged.
- Observe Level 20 presentation and unrelated gameplay unchanged.
- Observe no obvious regression in accepted Levels 4–16 or Spiker-free Levels 17–19.

Do not phrase these as questions.

Do not request replies to individual items.

State:

> Automated generic Spiker maximum-height correction is complete. Manual Level 20 gameplay acceptance remains pending.

Then STOP.

---

# Documentation boundary

Do not update durable documentation to claim Level 20 acceptance.

Code comments may document:

- `$20`, `$F2`, `$F0`;
- shared boundary conversion;
- actor/Spike-tip distinction;
- why synthetic random retreat is not the ROM maximum policy.

Durable acceptance/specification updates wait for Neal's manual test and final closeout.

Do not stage, commit, or push.

---

# Required AI artifacts

Save this prompt as:

`AI-Logs/Prompts/2026-11-28-level20-generic-spiker-maximum-height-correction-prompt.md`

Create:

`AI-Logs/Reports/2026-11-28-level20-generic-spiker-maximum-height-correction-report.md`

Do not stage, commit, or push.

---

# Required correction report contents

1. Executive summary
2. Starting Git/worktree state
3. Manual follow-up rejection
4. Investigation authority
5. prior speed correction boundary
6. old synthetic retreat behavior
7. ROM maximum/hop behavior
8. ROM-to-host boundary mapping
9. actor versus Spike-tip separation
10. shared lifecycle design
11. synthetic branch removal/narrowing
12. maximum-height behavior
13. deep reversal
14. near-rim hop
15. shortest-Spike lane selection
16. deterministic tie behavior
17. pending-positive continuation
18. pending-zero conversion
19. identity/ledger preservation
20. Level 15 control
21. Levels 4–16 regression
22. Levels 17–19 ineligibility
23. Level 20 maximum-height result
24. one/two-Spiker results
25. starting-Spike cases
26. speed-independence
27. ordinary-shot destroyability
28. projectile relationship
29. completion/deadlock result
30. Super Zapper preservation
31. rendering separation
32. Level 20 non-Spiker freeze
33. files changed
34. tests added/changed
35. focused validation
36. Levels 1–16 recording
37. Level 17-origin recording
38. full-suite result
39. Release-build result
40. `git diff --check`
41. evidence classifications
42. remaining uncertainties
43. manual launch commands
44. neutral observation checklist
45. manual acceptance status: pending
46. final Git/worktree state
47. stage/commit/push: none
48. Level 21+ untouched
49. recommended next step

Do not abbreviate because validation passes.

---

# Stop conditions

STOP rather than guessing if:

- defensible `$F2`/`$F0`/`$20` host mappings cannot be established;
- generic correction requires a Level 20 branch inside `Spiker`;
- Level 15 or another accepted level changes unexpectedly;
- accepted Spiker speeds change;
- `lvl1-16.json` diverges without a reconciled correction boundary;
- ordinary destroyability regresses;
- projectile no longer outruns Spiker;
- completion requires a waiver;
- pending-supply continuation cannot preserve identity;
- terminal conversion loses/duplicates representation;
- Level 20 presentation or unrelated gameplay changes;
- commands stall or Windows security blocks validation.

Do not fall back to visual tuning.

---

# Completion criteria

Complete only when:

- synthetic random retreat no longer controls normal Spiker maximum;
- shared ROM-derived boundaries are named and defensibly translated;
- Level 20 Spikers reach the near-rim maximum before hop/retreat;
- persistent Spike tips do not cap actor height;
- near-rim lane selection is generic/deterministic;
- pending-positive Spikers continue correctly;
- pending-zero Spikers use shared terminal conversion;
- Level 20 speed remains `1.5f`;
- ordinary destroyability remains correct;
- projectile lead remains correct;
- remaining-Spiker waves remain completable;
- Level 15 and accepted Levels 4–16 remain protected;
- Levels 17–19 remain Spiker-free;
- unrelated Level 20 gameplay/presentation remains unchanged;
- focused tests pass;
- recordings pass or justified divergence is explicitly reconciled;
- full suite passes;
- Release build succeeds with zero errors;
- `git diff --check` passes;
- nothing is staged, committed, or pushed;
- manual Level 20 acceptance remains pending;
- Level 21+ remains untouched.

Then STOP.

TEMPEST-END-LEVEL20-GENERIC-SPIKER-MAXIMUM-HEIGHT-CORRECTION-COMPLETE
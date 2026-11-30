# Tempest Narrow Level 20 Opt-In Spiker Envelope Implementation

## FAIL-CLOSED COMPLETION-TOKEN CHECK

Read the entire user-provided task before taking any action.

Before tools, files, commands, modifications, tests, builds, temporary experiments, or repository actions:

1. Locate the completion token near the end of this user-provided task.
2. Verify that exactly one complete token beginning with `TEMPEST-END-` appears on a line by itself in the user-provided task.
3. The token may contain only uppercase ASCII letters, digits, and hyphens after the `TEMPEST-END-` prefix.
4. VS Code/agent-generated reminders, tagged-file information, attachment metadata, or other system-generated context after the user's completion token do not invalidate it.
5. This check exists only to detect an incomplete or truncated user task.
6. If exactly one complete standalone `TEMPEST-END-` token cannot be found, STOP before any project or repository action and explain why.

The unique completion token is the final standalone line below.

---

# SUBSTANTIAL-PROMPT PREFLIGHT

Before project action, verify and record:

- exactly one valid standalone `TEMPEST-END-...` token;
- this is a bounded implementation task;
- Level 20 is the only authorized gameplay candidate;
- Levels 1–19 are the frozen compatibility zone;
- Level 21+ remains unsupported;
- accepted-contract tests for Levels 1–19 are frozen;
- `lvl1-16.json` plus its 32-checkpoint profile is an early hard gate;
- no commit or push is authorized;
- manual Level 20 acceptance remains pending;
- personal scratchpads and incidental editor selections are not project authority;
- rejected lifecycle reports are historical evidence only.

If current durable instructions or checkpoint conflict with any item, STOP before editing.

---

# Task

Implement the narrow Level 20 opt-in Spiker movement-envelope strategy established by the frozen-controls investigation.

Do not change effective behavior in Levels 1–19.

Do not revive the rejected global Spiker lifecycle candidate.

Do not implement a globally selected near-rim policy.

The implementation must use:

- one shared `Spiker` actor;
- a reusable semantic lifecycle/envelope strategy;
- Level 20 configuration as the first opt-in user;
- existing accepted behavior as the default for Levels 1–19.

The intended architecture is conceptually:

```
Shared Spiker actor
    |
    +-- ExistingAcceptedEnvelope
    |       Levels 4–16 remain unchanged
    |
    +-- RomNearRimEnvelope
            Level 20 opts in
```

Names may differ if a clearer existing project convention applies.

Do not add `if displayedLevel == 20` inside `Spiker.Update`.

Do not copy Level 15 constants into Level 20.

Do not modify Levels 1–19 to make the Level 20 strategy easier to implement.

Stop after automated validation and provide a neutral manual Level 20 handoff.

Do not stage, commit, or push.

---

# Required authorities and freshness classification

Read completely:

`.github/copilot-instructions.md`

`TEMPEST-DEVELOPMENT-NOTES.md`

`TEMPEST-BEHAVIOR-SPEC.md`

Start with the current project checkpoint.

Read completely:

`AI-Logs/Reports/2026-11-29-level20-spiker-envelope-frozen-controls-investigation-report.md`

`AI-Logs/Reports/2026-11-29-authority-freshness-regression-hardening-report.md`

`AI-Logs/Reports/2026-11-29-lvl1-16-campaign-profile-regression-infrastructure-report.md`

`AI-Logs/Reports/2026-11-29-level20-rejected-spiker-lifecycle-rollback-report.md`

`AI-Logs/Reports/2026-11-28-level20-generic-spiker-correction-report.md`

Read the following only as classified historical/rejected evidence:

`AI-Logs/Reports/2026-11-28-level20-spiker-maximum-height-root-cause-investigation-report.md`

`AI-Logs/Reports/2026-11-28-level20-generic-spiker-maximum-height-correction-report.md`

Required freshness classifications:

- frozen-controls investigation: CURRENT implementation authority;
- authority/freshness hardening: CURRENT process authority;
- campaign-profile infrastructure: CURRENT regression authority;
- rollback report: CURRENT restoration authority;
- speed correction: CURRENT for `$D0`, `1.5f`, positive movement, destroyability, and projectile lead;
- old maximum-height investigation: HISTORICAL ONLY for trace evidence;
- rejected global correction: REJECTED and not implementation authority.

Do not copy code or test expectations from the rejected candidate merely because they are available in the worktree history or AI-Logs.

---

# Current checkpoint

Expected state:

- Levels 1–19 accepted and frozen;
- Level 20 candidate;
- Shape 4 presentation candidate retained;
- Level 20 Spikers eligible 1–2;
- Level 20 raw Spiker speed `$D0`;
- ROM cracked magnitude `1.5`;
- host translation `1.5f`;
- positive movement fixed;
- ordinary Blaster-shot destroyability fixed;
- projectile lead preserved at `3.0f > 1.5f`;
- Level 20 maximum-height/retreat behavior unresolved;
- rejected broad lifecycle removed;
- `lvl1-16.json` exact accepted behavior restored;
- 32-checkpoint campaign profile active;
- Level 21+ unsupported.

If the actual worktree differs materially, STOP and report the difference.

---

# Manual defect evidence

Record:

**MANUAL LEVEL 20 SPIKER ENVELOPE DEFECT**

Neal reports:

- Level 20 Spikers now move after the speed correction.
- Ordinary Blaster fire can destroy them.
- The stationary-Spiker deadlock is fixed.
- Level 20 Spikers retreat substantially too early.
- No observed Level 20 Spiker climbed farther than approximately halfway up the tube, and the practical maximum may be lower.
- MAME Level 20 Spikers can reach just below the rim.
- Level 15 is evidence that near-rim reach is possible, but it is not the behavioral or numeric template for Level 20.
- Enemy fundamentals are shared, but counts, speeds, movement envelopes, firing, and related parameters may differ by level.

The approximate halfway observation is not an exact measurement or tuning target.

---

# Strict scope

Authorized:

- a reusable semantic Spiker envelope/lifecycle strategy;
- Level 20 opt-in selection through configuration;
- Level 20 ROM-derived deep, near-rim, return, and lane-seed semantics;
- Level 20 lane-hop/selection behavior where established;
- Level 20 pending-supply continuation and terminal behavior where established;
- Level 20 candidate tests;
- freeze tests proving Levels 1–19 unchanged;
- early campaign-profile validation;
- full automated validation only after early gates pass;
- paired prompt/report artifacts.

Not authorized:

- changing effective Levels 1–19 behavior;
- rewriting accepted-contract tests;
- recalibrating earlier Spiker speeds;
- changing Level 20 speed `1.5f`;
- changing starting Spike `$E0`;
- copying Level 15 constants;
- modifying player-shot collision;
- modifying projectile speed;
- changing Super Zapper;
- weakening completion;
- changing presentation;
- implementing Level 21+;
- launching the game;
- stage, commit, or push.

---

# Frozen compatibility firewall

For this task:

```
Levels 1–19 = frozen compatibility zone
Level 20 = authorized candidate
Level 21+ = unsupported
```

Shared source may change only if Levels 1–19 continue selecting their existing accepted behavior.

If any accepted Level 1–19 behavior or accepted-contract test must change:

STOP with:

`FROZEN-LEVEL COMPATIBILITY CONFLICT`

Report:

- affected level;
- accepted behavior;
- candidate behavior;
- source of conflict;
- whether the issue may justify a separate future milestone.

Do not update the earlier test.

---

# Shared fundamentals versus opt-in strategy

Preserve shared Spiker fundamentals:

- feature eligibility;
- positive movement;
- persistent lane-Spike interaction;
- firing where eligible;
- ordinary destruction;
- identity/ledger participation;
- reconstruction;
- completion;
- terminal conversion where configured.

Allow lifecycle policy to configure:

- maximum/movement envelope;
- deep boundary;
- near-rim boundary;
- return position;
- lane-seed semantics;
- lane-selection semantics;
- post-boundary continuation;
- pending-supply behavior.

Do not make every level use the same effective envelope.

---

# Maintainable C# representation

Prefer a typed semantic representation, such as:

- `SpikerLifecyclePolicy`;
- `SpikerEnvelopePolicy`;
- a strategy interface/object;
- another project-consistent equivalent.

The representation should distinguish at least:

## Existing accepted policy

Used unchanged by earlier supported levels.

## ROM near-rim policy

Selected by Level 20.

The C# representation does not need to copy:

- Atari table layout;
- P-code encoding;
- 6502 control flow;
- memory aliases;
- byte packing.

It must reproduce Level 20 semantics clearly and maintainably.

---

# Level 20 active configuration

Preserve:

- displayed Level 20;
- Spiker minimum 1;
- Spiker maximum 2;
- original supply 23;
- physical envelope 7;
- starting Spike raw `$E0`;
- starting host Spike approximately `28.571428f`;
- all 16 lane Spikes initialized;
- raw Spiker speed `$D0`;
- cracked pair `$FE80`;
- ROM magnitude `1.5`;
- host speed `1.5f`;
- enemy-shot host speed `3.0f`;
- medium/default firing policy;
- ordinary destroyability;
- projectile lead.

Do not change these while implementing envelope behavior.

---

# Level 20 ROM-envelope semantics

Translate the Level 20 ROM behavior into the opt-in strategy.

Relevant ROM semantic inputs:

- `$20`: deep/reversal condition;
- `$F2`: near-rim condition;
- `$F0`: return/hop position;
- `$F1`: zero-lane seed where applicable;
- persistent lane-Spike state;
- shortest/deepest acceptable lane selection;
- pending-supply continuation;
- pending-zero in-place Tanker conversion.

These are Level 20 strategy inputs/semantics for this milestone.

They must not become the default behavior for earlier levels.

---

# ROM-to-host mapping

Use one named ROM-coordinate-to-host translation seam for the Level 20 strategy.

Requirements:

- semantic names rather than scattered decimals;
- documented ROM endpoints and orientation;
- simulation coordinates distinct from rendering;
- finite validated values;
- deterministic equality/crossing behavior;
- no screenshot-derived tuning;
- no Level 15 host constants copied into Level 20.

If the exact mapping cannot be established defensibly:

STOP.

Do not approximate visually.

---

# Level 20 climb and maximum behavior

For the Level 20 opt-in strategy:

- start from the normal production Spiker state;
- apply speed `1.5f`;
- allow the actor to climb above its starting lane-Spike tip;
- grow/update persistent lane state according to the Level 20 semantic strategy;
- do not use the legacy random `Growth > 100` retreat as Level 20's maximum authority;
- continue until the named near-rim boundary;
- clamp or normalize deterministic overshoot;
- transition through the Level 20 strategy's boundary action.

The legacy retreat policy remains untouched for earlier levels.

Do not globally remove it.

---

# Starting Spike interaction

Level 20 begins with all 16 lanes initialized to `$E0`.

Required Level 20 behavior:

- starting lane tip does not cap actor height;
- actor and Spike-tip state remain distinct;
- dynamic interaction uses the persistent lane state;
- one lane's state does not become an ordinary identity;
- Spike geometry does not consume enemy slots;
- all-lanes initialization must remain deterministic.

Do not change starting Spike height to obtain the desired maximum.

---

# Near-rim lane selection

Implement reusable lane-selection logic used only by the selected strategy.

Requirements:

- operate on persistent lane-Spike state;
- implement the established shortest/deepest acceptable-lane semantics;
- deterministic tie-breaking;
- preserve actor identity;
- do not allocate another Spiker;
- no duplicate runtime representation;
- support one and two active Level 20 Spikers;
- support tied and mixed lane states.

If lane selection is an independent reusable helper, keep it separate from the actor's level identity.

---

# Pending-supply behavior

Keep maximum reach independent from pending supply.

After the Level 20 strategy reaches its boundary:

## Pending supply remains

- preserve the same Spiker identity;
- continue through the strategy's intended lifecycle;
- preserve applicable runtime configuration;
- do not return the identity to reserve merely because an earlier legacy lifecycle ended.

## Pending supply exhausted

- use existing in-place terminal conversion;
- preserve identity continuity;
- preserve Tanker representation;
- preserve two-cargo ownership;
- preserve completion obligations.

Do not alter earlier-level pending policies.

---

# Ordinary destroyability

Preserve normal player-shot collision.

Add Level 20 candidate coverage proving the actor remains destroyable:

- during lower climb;
- during higher/near-rim climb;
- after strategy lane transition where applicable.

Do not expand hitboxes.

Do not add a deep-end special collision.

Do not rely on Super Zapper.

---

# Projectile relationship

Preserve:

```
enemy projectile progress > Spiker progress
```

For Level 20:

```
3.0f > 1.5f
```

Use production movement/cadence where practical.

Do not alter speed to satisfy envelope tests.

---

# Completion and deadlock

Preserve generic completion accounting.

Tests must prove:

- unresolved Spiker identity blocks completion;
- normal gameplay can resolve Level 20 Spikers;
- no stationary or recycling deadlock;
- pending-zero conversion remains resolvable;
- remaining Spike geometry is not an ordinary identity obligation;
- no timeout kill, automatic purge, completion waiver, or Super-Zapper-only path.

---

# Accepted-contract tests

Before editing, inventory accepted-contract tests affecting:

- Levels 4–16 Spikers;
- Level 7 admission/firing/projectile behavior;
- Level 9 speed/projectile behavior;
- Level 11–16 lifecycle/terminal behavior;
- Level 15 control/soak;
- Levels 17–19 ineligibility;
- ordinary destruction;
- Super Zapper;
- identity/reconstruction/completion;
- campaign recordings.

Do not rewrite their accepted expectations.

A failure is a regression signal.

---

# Level 20 candidate tests

Add focused tests for the opt-in policy only.

At minimum:

- Level 20 selects ROM near-rim strategy;
- Levels 4–16 select existing accepted policy;
- Levels 17–19 remain ineligible;
- speed remains `1.5f`;
- `$E0` lane initialization remains;
- actor climbs above starting tip;
- actor reaches named Level 20 near-rim boundary;
- no legacy early-retreat decision applies to Level 20;
- deterministic boundary crossing;
- lane selection;
- tied-lane behavior;
- one/two-Spiker independence;
- pending-positive continuation;
- pending-zero conversion;
- ordinary-shot destruction;
- projectile lead;
- completion remains resolvable.

Do not derive expected Level 20 values from Level 15.

---

# FAIL-FAST VALIDATION ORDER

Follow this order exactly.

## Gate 1: focused candidate tests

Run Level 20 strategy tests only.

If they fail, correct within scope or STOP.

## Gate 2: immutable accepted-contract tests

Run bounded Spiker-related coverage for Levels 4–19 and shared combat/identity systems.

If an accepted-contract test fails:

STOP.

Do not edit the test.

Report `FROZEN-LEVEL COMPATIBILITY CONFLICT`.

## Gate 3: 32-checkpoint campaign profile — EARLY HARD GATE

Run the accepted campaign-profile comparison against:

`TEMP/GameplayRecordings/lvl1-16.json`

using:

`tests/Tempest.Game.Tests/TestData/lvl1-16-profile.json`

PASS requires:

- all 32 checkpoints match;
- final 35,350 frames consumed;
- `RecordingCompleted`;
- displayed Level 17 Playing;
- score 134039;
- lives 9;
- profile file remains byte-identical;
- source recording remains unchanged.

If any checkpoint differs:

STOP immediately.

Do not run the full suite.

Do not revise the profile.

Do not revise earlier-level tests.

Report:

- first failing level/phase;
- expected fields;
- actual fields;
- last passing checkpoint;
- probable affected subsystem;
- no further implementation attempt.

## Gate 4: Level 17-origin recording

Run unmodified:

`TEMP/GameplayRecordings/lvl-17-test.json`

Require:

- 2,609 frames consumed;
- `RecordingCompleted`;
- accepted Level 18 PlayerDying result;
- score 8175;
- lives 8.

## Gate 5: broader focused regressions

Only after all earlier gates pass, run relevant Level 20 and shared-system regression groups.

## Gate 6: full suite

Run complete solution tests with explicit VSTest hang timeout.

## Gate 7: Release build

Run fresh non-incremental Release build.

Require zero errors and report warnings exactly.

## Gate 8: whitespace

Run:

`git diff --check`

Canceled, timed-out, stalled, hung, or blocked commands are not passes.

---

# Campaign-profile immutability

Do not regenerate:

`tests/Tempest.Game.Tests/TestData/lvl1-16-profile.json`

Do not modify:

`TEMP/GameplayRecordings/lvl1-16.json`

A mismatch means the candidate changed frozen behavior.

It is not authorization to update expected data.

---

# Level 20 non-Spiker freeze

Preserve:

- Shape 4 presentation;
- repeated-shape equivalence;
- palette;
- HUD;
- original supply;
- physical envelope;
- Flipper route;
- Tanker cargo;
- Flipper/Tanker speed;
- Pulsar configuration;
- firing policy;
- Level 19→20 progression;
- direct Level 20 startup;
- terminal Level 20;
- Level 21 unsupported.

Do not modify unrelated systems.

---

# Manual Level 20 handoff

Do not launch the game.

After every automated gate passes, provide:

`dotnet run --project src\Tempest.Game -- --start-level 20 --lives 10`

Optional natural transition:

`dotnet run --project src\Tempest.Game -- --start-level 19 --lives 10`

Neutral observation checklist:

- Observe Level 20 Spikers climbing substantially above the former lower/middle-tube ceiling.
- Observe Spikers reaching just below the rim.
- Observe starting Spike lanes and dynamic growth behaving normally.
- Observe one- and two-Spiker cases remaining coherent.
- Observe strategy-specific lane transitions where encountered.
- Observe ordinary Blaster shots destroying Spikers at low and high positions.
- Observe Spiker projectiles pulling ahead.
- Observe pending-supply continuation and terminal conversion where encountered.
- Observe remaining-Spiker-only situations remaining completable without Super Zapper.
- Observe Super Zapper unchanged.
- Observe Level 20 presentation and unrelated gameplay unchanged.
- Observe no obvious regression in accepted Levels 1–19.

Do not ask Neal questions during execution.

Do not request responses to individual checklist items.

State:

> Automated narrow Level 20 Spiker envelope implementation and validation are complete. Manual Level 20 gameplay acceptance remains pending.

Then STOP.

---

# Documentation boundary

Do not update durable documentation to claim Level 20 acceptance.

Code comments may document:

- opt-in lifecycle strategy;
- ROM semantic inputs;
- actor/Spike-tip distinction;
- why earlier levels remain on accepted compatibility behavior.

Do not stage, commit, or push.

---

# Required AI artifacts

Save this prompt as:

`AI-Logs/Prompts/2026-11-29-level20-narrow-spiker-envelope-implementation-prompt.md`

Create:

`AI-Logs/Reports/2026-11-29-level20-narrow-spiker-envelope-implementation-report.md`

Do not stage, commit, or push.

---

# Supersedes metadata in the report

Include near the top:

## Supersedes

- The implementation-readiness conclusion that the Spiker envelope should be applied globally.
- Any assumption that accepted Levels 4–16 should adopt the Level 20 ROM-envelope policy.

## Does not supersede

- Level 20 `$D0` / `1.5f`;
- eligibility 1–2;
- `$E0` starting Spike state;
- ordinary destroyability;
- projectile lead;
- rollback restoration;
- Levels 1–19 accepted behavior;
- campaign-profile baseline.

---

# Required implementation report contents

1. Executive summary
2. Prompt preflight
3. Starting Git/worktree state
4. current checkpoint
5. authority/freshness classification
6. supersedes/does-not-supersede
7. frozen compatibility zone
8. accepted-contract inventory
9. Level 20 strategy design
10. maintainable C# representation
11. default earlier-level policy
12. Level 20 opt-in configuration
13. ROM-to-host mapping
14. speed preservation
15. starting Spike interaction
16. near-rim behavior
17. lane selection
18. one/two-Spiker behavior
19. pending-positive continuation
20. pending-zero conversion
21. identity/ledger preservation
22. ordinary destroyability
23. projectile relationship
24. completion/deadlock protection
25. Level 20 non-Spiker freeze
26. production files changed
27. tests added/changed
28. focused Level 20 candidate result
29. immutable accepted-contract result
30. campaign-profile result
31. first mismatch details if any
32. Level 17-origin recording
33. broader focused result
34. full-suite result
35. Release-build result
36. `git diff --check`
37. profile file unchanged
38. source recording unchanged
39. evidence classifications
40. manual launch commands
41. neutral observation checklist
42. manual acceptance status
43. final Git/worktree state
44. stage/commit/push: none
45. Level 21+ untouched
46. recommended next step

Do not abbreviate because validation passes.

---

# Stop conditions

STOP rather than guessing if:

- Level 20 cannot opt into a strategy without changing Levels 1–19;
- any accepted-contract test fails;
- any campaign-profile checkpoint differs;
- the profile would need regeneration;
- the source recording changes;
- speed must change;
- Level 15 constants would need to be copied;
- a displayed-level check is required inside `Spiker.Update`;
- ordinary destroyability regresses;
- projectile no longer outruns Spiker;
- completion requires a waiver;
- identity or conversion duplicates/loses representation;
- Level 20 presentation/unrelated gameplay changes;
- commands stall or Windows security blocks validation.

Do not broaden scope.

---

# Completion criteria

Complete only when:

- Level 20 selects a semantic opt-in envelope strategy;
- Levels 1–19 retain existing accepted behavior;
- accepted-contract tests remain unchanged and pass;
- all 32 campaign checkpoints match exactly;
- final accepted campaign telemetry matches exactly;
- Level 20 speed remains `1.5f`;
- Level 20 starting Spike `$E0` remains unchanged;
- Level 20 Spikers reach the named near-rim candidate boundary;
- ordinary destroyability remains correct;
- projectile lead remains correct;
- identity/completion remain valid;
- Level 20 unrelated systems remain unchanged;
- Level 17-origin recording passes;
- broader focused tests pass;
- full suite passes;
- Release build succeeds with zero errors;
- `git diff --check` passes;
- profile/recording files remain unchanged;
- nothing is staged, committed, or pushed;
- manual Level 20 acceptance remains pending;
- Level 21+ remains untouched.

Then STOP.

TEMPEST-END-LEVEL20-NARROW-SPIKER-ENVELOPE-IMPLEMENTATION-COMPLETE
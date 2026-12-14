# Level 14 Development-Only Enemy-Firing Governor and Holdoff A/B Calibration

## FAIL-CLOSED PRECHECK

Read this entire substantive task before taking any project or repository action.

Locate the unique completion token near the end of this user-provided task.

Verify exactly one complete standalone completion token beginning with `TEMPEST-END-` appears on a line by itself and satisfies the current `.github/copilot-instructions.md`.

The purpose of this check is to detect an incomplete/truncated user task, not appended agent/system context.

If exactly one valid complete token cannot be established:

STOP before any project or repository action and explain why.

Read and follow all current repository/project instructions.

# Task class

**BOUNDED LEVEL 14 DEVELOPMENT-ONLY A/B ENEMY-FIRING CALIBRATION.**

Create an opt-in diagnostic that allows Neal to compare the existing production Level 14 enemy-firing behavior against ROM-governed candidate behavior without changing Level 14's normal production defaults.

This is NOT authorization to:

- permanently change Level 14 firing;
- change Levels 1-13 or 15+;
- change the C# 60-Hz simulation rate;
- retune Tanker climb speed;
- retune Spiker movement;
- change enemy-shot travel speed;
- change enemy-shot rendering;
- change enemy supply/composition;
- impose one-shot-per-climb ammunition;
- promote the nominal 27.34375-Hz Atari gate to an exact runtime fact.

Implementation should be DEVELOPMENT ONLY and explicitly opt-in.

Do not stage, commit, or push.

Manual comparison against MAME remains Neal's acceptance/calibration authority.

# Controlling investigation results

Read these reports first:

- `2026-12-13-global-enemy-shot-firing-rom-investigation-report.md`
- `2026-12-13-atari-csharp-core-timebase-enemy-shot-holdoff-investigation-report.md`
- `2026-12-13-atari-state04-cadence-runtime-reconciliation-report.md`

Treat the cadence reconciliation report as superseding the earlier report wherever the earlier report presented 27.34375 Hz as an established effective arcade gameplay rate.

# Established ROM firing model

The project-local ROM investigation establishes the following shared firing governor:

- normal gameplay calls `enm_shoot` after enemy movement;
- firing is governed per enemy slot;
- an eligible enemy has a per-slot `shot_delay`;
- initial generic `shot_delay` is zero;
- successful firing reloads `shot_delay` from the level's `shot_holdoff`;
- failed random or full-capacity attempts do not reload the successful-shot holdoff;
- `enm_shotcnt` represents active enemy shots;
- active-shot count selects the fixed random threshold;
- global enemy-shot slots impose capacity;
- there is no ROM-backed one-shot or two-shot ammunition allowance per Tanker/Flipper climb;
- repeat shots are emergent from recharge, eligibility, active-shot pressure, capacity, enemy survival, and movement state.

Preserve these semantics in the diagnostic candidate.

# Established global active-shot probability table

Use the ROM-backed table:

| Active shots | Threshold | Successful random byte values |
|---|---|---|
| 0 | `$00` | 0-255 |
| 1 | `$E0` | 224-255 |
| 2 | `$F0` | 240-255 |
| 3 | `$FA` | 250-255 |
| 4 | `$FF` | 255 |

Preserve exact byte-domain comparison semantics.

Do not substitute a generic floating-point probability if the current architecture can cleanly express the exact integer threshold rule.

# Level 14 capacity

The ROM investigation establishes for Level 14:

- raw `enm_shotmax = $02`;
- `$02` is the highest permitted slot index, therefore medium/default uses **three enemy-shot slots**;
- Easy corresponds to two;
- Hard corresponds to four.

For this Level 14 diagnostic candidate use the normal medium/default comparison:

**Maximum simultaneous enemy shots = 3**

only when the ROM-governor diagnostic is active.

Do NOT change normal production Level 14's existing capacity.

# Level 14 raw successful-shot holdoff

ROM-backed Level 14:

`shot_holdoff = $29 = 41`

The follow-up timing reconciliation establishes:

- successful firing reloads 41;
- DEC/BPL semantics make the next random/slot attempt occur on the 42nd subsequent eligible `state_04` pass;
- the nominal nine-IRQ gate target is 27.34375 passes/sec;
- 42 nominal passes correspond to approximately 1.536 seconds;
- this is a **conditional nominal conversion**, not a runtime-measured arcade duration.

Preserve that evidence classification.

# Why this diagnostic is needed

Neal's arcade/MAME observation:

- Tankers normally fire one shot during their climb;
- a second Tanker shot is rare;
- repeat Tanker firing is mainly noticed near the end of a wave when practically no enemies remain;
- when a second shot occurs, the delay appears long.

Current C# observation:

- Tankers fire two shots more than 50% of the time in Neal's observed gameplay;
- representative behavior is a first shot almost immediately after tube entry followed by a second around halfway through;
- the apparent repeat delay is substantially shorter than MAME;
- Neal has not observed one individual enemy firing more than two shots;
- Tankers and Spikers can collectively produce several shots through the same lane.

This candidate exists to isolate why.

# Existing C# Tanker behavior must remain available as control

Do not delete or rewrite the existing behavior.

Baseline normal Level 14 must remain exactly as it is when no new diagnostic CLI is supplied.

The current behavior serves as A/B control.

# Development-only diagnostic design

Add one clearly named Level-14-only diagnostic mode.

Recommended conceptual form:

`--level14-rom-enemy-firing`

Use the repository's existing CLI naming conventions if a slightly different name integrates more cleanly.

It must:

- require direct Level 14 startup;
- be rejected with other production levels;
- be marked DEVELOPMENT ONLY;
- not alter normal Level 14 without the flag;
- be recorded/restored during gameplay recording/playback according to existing diagnostic conventions if a diagnostic recording is made.

# Diagnostic holdoff control

Add a DEVELOPMENT-ONLY holdoff override usable only with the Level 14 ROM-firing diagnostic.

Recommended:

`--level14-enemy-shot-holdoff-ms <value>`

This should define the **successful-shot recharge interval** used by the diagnostic shared governor.

It must NOT alter:

- core RunOneStep frequency;
- enemy movement;
- projectile speed;
- presentation FPS;
- renderer cadence.

Convert milliseconds deterministically into C# fixed simulation updates.

Report both:

- requested milliseconds;
- effective C# updates/milliseconds after fixed-step quantization.

Reject:

- non-finite values;
- zero;
- negative values;
- structurally unreasonable values according to existing diagnostic parser policy.

Do not impose a narrow aesthetic range.

# Required comparison presets

The diagnostic must make the following comparisons easy.

## A. Production control

Normal existing Level 14:

`--start-level 14`

No new firing behavior.

## B. ROM governor + 41 C# updates

Use the ROM governor architecture but deliberately reproduce the historical raw-41-as-C#-updates interpretation.

At 60 Hz:

41 updates ≈ 683.333 ms successful-shot reload.

The exact first-retry update should follow the diagnostic's implemented countdown semantics and be reported.

This A/B candidate answers:

> Does correcting the governor architecture alone materially improve Tanker repeat firing even with the old 41-update interpretation?

## C. ROM governor + nominal Atari elapsed-time candidate

Use ROM governor architecture plus approximately the nominal elapsed-time equivalent of the IRQ-gated Atari interpretation.

Target successful-shot retry around:

**1.536 seconds nominal**

Do not hard-code 1.536 seconds as arcade truth.

Use it only as a DEVELOPMENT-ONLY MAME comparison candidate.

The requested duration can be represented in milliseconds and quantized to C# updates.

Report the actual effective value.

This answers:

> Does the longer nominal Atari-equivalent holdoff make Tanker behavior visually match MAME more closely?

# Optional direct parameter form

If cleanest architecturally, allow:

`--level14-rom-enemy-firing --level14-enemy-shot-holdoff-ms 683.333`

and:

`--level14-rom-enemy-firing --level14-enemy-shot-holdoff-ms 1536`

rather than adding separate preset switches.

But provide Neal ready-to-copy commands for both cases.

# First-shot behavior

Do not delay the first shot merely because successful-shot recharge is long.

The ROM initializes generic `shot_delay` to zero.

The diagnostic should preserve the ROM concept:

- once firing-depth/state eligibility is established;
- no prior successful-shot recharge needs to expire;
- active-shot pressure/capacity still applies;
- the first shot may therefore occur relatively promptly.

This is important because Neal's observation does NOT establish that an early first shot is wrong.

The suspected error is repeat firing.

# No per-enemy ammunition

In ROM-governor diagnostic mode:

do not apply the current finite 1-2 Tanker ammunition policy as the determinant of repeat firing.

Repeat firing should instead emerge from:

- successful-shot recharge;
- current eligibility/state;
- active-shot threshold;
- global three-shot capacity.

Do not create a new unlimited-ammo counter.

The absence of a per-climb ammunition rule is the behavior being tested.

# Shared Tanker firing governor

For Level 14 diagnostic mode, Tankers should use the same ROM-shaped firing decision structure as ordinary shooting enemies:

1. firing-state eligibility;
2. depth eligibility;
3. successful-shot holdoff/recharge;
4. active-shot-count threshold;
5. global shot-slot availability;
6. projectile creation;
7. successful-shot recharge.

Do not rewrite Tanker:

- movement;
- cargo;
- identity;
- death/reconstruction;
- projectile origin;
- score;
- rendering.

Only firing decision/recharge ownership changes under the diagnostic.

# Flippers and Spikers in diagnostic mode

Because Neal ultimately wants to understand the shared ROM governor, route eligible Level 14 Flippers and Spikers through the same diagnostic governor **only if this can be done without rewriting their accepted movement/lifecycle behavior**.

Critical:

- firing eligibility may remain actor/state-specific;
- movement remains actor-specific;
- Spiker ascent/retreat remains unchanged;
- Flipper lane-transition state remains unchanged;
- only the decision to emit an enemy shot is centralized.

If safely routing Flippers or Spikers requires significant lifecycle redesign:

do not broaden this milestone.

Implement Tanker-only diagnostic first and explicitly report the limitation.

The primary calibration target is Tanker repeat firing.

# Do not treat every enemy as eligible every update

Preserve ROM-shaped actor eligibility.

A shared governor does not mean every enemy calls it blindly.

Keep the relevant:

- depth gate;
- lateral/state gate;
- active actor gate.

Reuse current translated eligibility where already established rather than inventing a new geometry translation.

# Randomness

The diagnostic should use deterministic project randomness consistent with recording/playback architecture while matching the ROM threshold semantics.

Do not attempt to emulate physical POKEY randomness.

The desired fidelity is:

**same firing decision structure and threshold distribution**, not identical random sequences to an arcade board.

Recording/playback must reproduce the diagnostic run deterministically.

# Global shot count

Use the actual shared active `EnemyBullet` collection as the diagnostic equivalent of `enm_shotcnt`.

For firing probability:

- 0 active -> threshold `$00`;
- 1 -> `$E0`;
- 2 -> `$F0`;
- 3 -> `$FA`.

Because medium Level 14 diagnostic capacity is three, four-active behavior normally should not be reachable in this particular diagnostic.

Do not create a separate counter that can diverge from active projectiles.

# Capacity semantics

ROM-governor diagnostic Level 14 uses three simultaneous active enemy shots.

When all three are occupied:

- no additional enemy shot is created;
- do not consume per-enemy ammunition;
- do not apply a successful-shot recharge;
- enemy remains ready to retry according to the diagnostic governor on a later eligible update.

Preserve deterministic behavior.

# Failed random check semantics

After successful-shot recharge has expired:

if the active-shot threshold random test fails:

- no shot is created;
- successful-shot holdoff is not reloaded;
- enemy remains ready to attempt again on a later eligible update.

This is important.

Do not add another full recharge after every failed random test.

# Temporary diagnostics / telemetry

Add bounded DEVELOPMENT-ONLY telemetry sufficient to explain firing behavior during automated characterization.

For each Tanker firing decision capture, at minimum:

- simulation update;
- actor identity or stable diagnostic identifier;
- actor type;
- lane;
- height/depth;
- active enemy-shot count;
- requested/effective successful-shot holdoff;
- remaining recharge;
- threshold;
- random value;
- probability pass/fail;
- capacity pass/fail;
- shot-created yes/no.

Do not spam normal production output.

Telemetry should be opt-in or test-accessible.

Do not persist it in gameplay recordings.

# Automated characterization

Use deterministic tests to characterize a representative Level 14 wave under:

## Control

Current production firing.

## Candidate 1

ROM governor with 41 C# update interpretation.

## Candidate 2

ROM governor with approximately 1536-ms nominal candidate.

For each candidate collect, over a bounded deterministic scenario:

- number of Tankers observed;
- Tankers firing zero shots;
- Tankers firing one shot;
- Tankers firing two shots;
- Tankers firing more than two shots;
- update interval between first and second Tanker shots;
- Tanker depth at first shot;
- Tanker depth at second shot;
- maximum simultaneous enemy shots;
- number of random-pressure rejections;
- number of capacity rejections.

These characterize C# candidate behavior.

They are NOT arcade statistics.

Do not claim that the candidate matching Neal's qualitative observation in deterministic testing establishes arcade fidelity.

# Invariant tests

Protect:

- normal Level 14 unchanged with diagnostic absent;
- Level 13 unchanged;
- Level 15 unchanged;
- supply unchanged;
- enemy composition unchanged;
- individual species maxima unchanged;
- Tanker cargo unchanged;
- Tanker climb speed unchanged;
- Spiker movement/growth/retreat unchanged;
- Flipper movement unchanged;
- projectile speed unchanged;
- enemy-shot rendering unchanged;
- scoring unchanged;
- death/reconstruction unchanged;
- level completion unchanged;
- recording/playback unchanged outside diagnostic metadata;
- C# global 60-Hz simulation unchanged.

# Recording/playback

If a diagnostic run is recorded:

persist enough startup metadata to restore:

- Level 14 ROM enemy-firing diagnostic enabled;
- effective holdoff duration/updates.

Visible playback must restore the same diagnostic configuration without requiring repeated CLI arguments.

Headless playback must restore simulation behavior but remain silent according to existing architecture.

Reject conflicting direct CLI timing arguments during playback according to current diagnostic conventions.

Do not change ordinary recording behavior.

# No MAME automation required

Do not launch MAME.

Neal will manually compare the diagnostic candidates against MAME.

Do not attempt to derive a final arcade value automatically.

# Manual test commands

Give Neal exact commands for at least these three runs.

## A. Existing production control

Normal Level 14.

## B. ROM governor + approximately 683.333-ms raw-41-at-60 candidate

Level 14 development diagnostic.

## C. ROM governor + approximately 1536-ms nominal Atari-gate candidate

Level 14 development diagnostic.

Use actual final CLI syntax.

Do not make Neal calculate values.

# Manual comparison checklist

Ask Neal to judge primarily:

1. How frequently Tankers fire an initial shot.
2. How frequently a Tanker fires a second shot.
3. Apparent delay between first and second Tanker shots.
4. Tanker depth at second shot.
5. Whether repeat shots become more noticeable late in the wave.
6. Whether global enemy-shot pressure resembles MAME.
7. Whether a Tanker and Spiker can still legitimately contribute multiple shared shots.
8. Whether firing now feels unnaturally sparse.
9. Whether Tanker movement/cargo behavior is unchanged.
10. Which candidate is closest to MAME:
    - control;
    - 683-ms candidate;
    - 1536-ms candidate;
    - neither.

Do not ask Neal to choose an implementation architecture yet.

First obtain the behavioral comparison.

# Implementation disposition after manual testing

Do not promote anything automatically.

The report should leave status:

**DEVELOPMENT DIAGNOSTIC READY; MANUAL MAME CALIBRATION PENDING**

unless automated validation fails.

After Neal tests:

- if 683-ms candidate matches better, we have evidence that governor architecture matters more than nominal cadence translation;
- if ~1536-ms clearly matches better, we have evidence supporting the longer elapsed-time interpretation for firing holdoff;
- if both overfire or underfire, investigate the remaining timing/eligibility/climb translation rather than forcing either;
- if control matches better, do not promote the ROM-shaped diagnostic merely because it is closer to source structure.

Manual behavior remains authoritative.

# Documentation classification

Do not update `TEMPEST-BEHAVIOR-SPEC.md` as though either diagnostic candidate is accepted gameplay.

If documentation requires an entry, classify:

- ROM governor structure as ROM-LISTING-BACKED;
- 683-ms candidate as DEVELOPMENT ONLY;
- ~1536-ms candidate as DEVELOPMENT ONLY / nominal Atari-gate translation;
- manual acceptance pending.

Do not change durable production behavior claims.

# Required AI records

Save the paired prompt.

Create:

`AI-Logs/Reports/2026-12-13-level14-enemy-firing-governor-holdoff-ab-calibration-report.md`

Use current naming convention if required.

Report:

1. starting Git state;
2. controlling evidence;
3. diagnostic architecture;
4. production/control isolation;
5. CLI syntax;
6. exact fixed-step quantization;
7. ROM threshold implementation;
8. Level 14 three-shot diagnostic capacity;
9. Tanker integration;
10. Flipper/Spiker integration or bounded deferral;
11. randomness semantics;
12. recording/playback handling;
13. characterization results;
14. invariant/regression protection;
15. focused test results;
16. Release-build result if required for the candidate;
17. `git diff --check`;
18. files changed;
19. manual commands;
20. manual acceptance/calibration PENDING;
21. final Git state;
22. no stage/commit/push.

# Validation

Run bounded:

1. parser tests;
2. diagnostic-Level-14-only validation;
3. normal Level 14 production behavior regression;
4. 41-update candidate tests;
5. ~1536-ms candidate tests;
6. exact threshold tests;
7. zero/one/two/three-active-shot pressure tests;
8. three-shot capacity tests;
9. failed-random-no-reload tests;
10. full-capacity-no-reload tests;
11. first-shot-ready semantics;
12. Tanker firing telemetry tests;
13. Tanker movement/cargo regression;
14. Flipper regression if integrated;
15. Spiker regression if integrated;
16. recording/playback diagnostic metadata tests;
17. focused Levels 13-15 progression/configuration regression;
18. bounded deterministic characterization;
19. fresh Release build;
20. `git diff --check`.

A full solution test suite is not required unless current project instructions require it for this multi-file candidate.

Use explicit bounds/timeouts.

Do not launch interactive Tempest.

# Git scope

Implementation candidate only.

Do not stage.

Do not commit.

Do not push.

Preserve unrelated local files.

# Stop conditions

Stop when:

1. normal Level 14 production remains unchanged without diagnostic CLI;
2. Level 14 ROM-governor diagnostic is opt-in;
3. the diagnostic uses ROM-shaped active-shot thresholds;
4. diagnostic medium capacity is three;
5. successful-shot recharge is configurable in milliseconds;
6. first-shot semantics remain independently ready;
7. Tanker finite-ammunition policy does not control diagnostic repeat firing;
8. failed random attempts do not trigger successful-shot recharge;
9. full-capacity failures do not trigger successful-shot recharge;
10. 683-ms and ~1536-ms candidates are both easy for Neal to run;
11. deterministic characterization is reported;
12. movement/cargo/projectile speed/rendering remain unchanged;
13. C# 60-Hz core step remains unchanged;
14. recording/playback behavior is preserved;
15. tests/build/check pass;
16. manual MAME comparison remains pending;
17. nothing is staged, committed, or pushed.

Do not promote a candidate.

Do not select the final holdoff.

Do not change production defaults.

Do not change core simulation rate.

Do not change projectile speed.

Do not change enemy-shot rendering.

TEMPEST-END-LEVEL14-ENEMY-FIRING-GOVERNOR-HOLDOFF-AB-CALIBRATION-COMPLETE
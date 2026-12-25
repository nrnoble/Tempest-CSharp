# Tempest C#: Arcade vs. C# Enemy-Firing Decision Logic Investigation

## Executive Summary

**A. Scheduler equivalence: PARTIAL.**

The C# `EnemyFiringOpportunityScheduler` represents the arcade's shared
`enm_shoot` phase at the logical decision-stage level: a scheduler pass
evaluates all represented firing-capable actors and performs the same delay,
eligibility, pressure, capacity, allocation, and reload sequence. It is not a
literal ROM-slot reproduction. The ROM sweeps seven physical enemy records in
descending slot order, while C# groups host actors as Tankers, Flippers, then
Spikers and applies typed lifecycle checks.

**C. Excessive-firing explanation: NO MEANINGFUL DIFFERENCE FOUND.**

Existing evidence does not identify a C# firing-decision discrepancy that
proves or persuasively explains an increased aggregate successful-shot rate
when the scheduler runs at 27.34375 Hz. The source-level delay and random
decision semantics match at that cadence. A concrete actor-order difference can
redistribute scarce shots among species, especially toward Tankers when
capacity is tight, but no evidence establishes that it increases aggregate
allocation or explains a Tanker repeat shot within one climb.

**Recommended action:** Preserve the manually accepted 20 Hz production
default. Do not alter the scheduler or firing governor from this investigation.

## Starting State and Scope

- Task class: focused, read-only investigation.
- Branch: `master`; HEAD:
  `f782218a14170f94109bd0953c74c1834263960c`
  (`Record MAME playback closeout verification`).
- Upstream: `origin/master`.
- The repository was already materially dirty, including
  `EnemyFiringGovernor.cs`, `TempestGame.cs`, relevant tests, and durable
  documents. No pre-existing work was changed.
- No MAME session, recorded playback, extended headless campaign, telemetry
  addition, production edit, test edit, commit, or push was performed.

## Authority and Evidence

Priority followed:

1. Neal's supplied accepted direct MAME measurement.
2. Local Atari ROM/disassembly.
3. Current production C# source and focused tests.
4. Relevant durable project documentation.

The previously accepted measurement is treated as measurement evidence:
`enm_shoot` ran at approximately 27.32 Hz, with a nominal 27.34375 Hz cadence,
and 63 successful allocations across 1,168 eligible random trials. The 5.4%
aggregate allocation-to-trial ratio is not used as an individual-fire
probability or calibration target because its denominator combines changing
enemy populations, eligibility, pressure, and capacity conditions.

## Arcade Decision Path

The normal gameplay state calls `move_enemies`, `move_shots`, and then
`enm_shoot` (`$971a-$9720`). `enm_shoot`:

1. Returns when the global gameplay-state flag at `$0201` is negative.
2. Sweeps active physical enemy records from slot 6 down through slot 0.
3. Skips inactive records and records below the `enemy_along >= $30`
   firing-depth condition.
4. Requires the `$028a` `$40` shooter flag.
5. Decrements `shot_delay`. A non-ready delay skips that invocation.
6. Restores an expired zero delay from underflow so it remains ready.
7. Skips emission while `$0283` has the `$80` between-segments flag set;
   decrementing the delay still occurred.
8. Reads `pokey1_rand` and compares it with the threshold indexed by
   `enm_shotcnt`: `00/E0/F0/FA/FF`.
9. On a passing random trial, scans projectile slots from `enm_shotmax` down
   to zero for an available slot.
10. On allocation, creates the projectile from the enemy's position/segment,
    reloads that enemy's `shot_delay` from `shot_holdoff`, increments
    `enm_shotcnt`, and continues scanning later enemy slots.

Newly materialized enemies receive `shot_delay = 0`, so their first otherwise
eligible pass is ready. A random or capacity failure does not reload the delay.
A successful projectile allocation alone reloads it.

ROM evidence:
`Reference/arcade/Tempest Rom Source code.md`
- normal call: `$9717-$9723`
- physical fields and flags: memory comments around `$0283/$028a/$02a6`
- initialization: `$9952-$998e`, especially `$9977-$9979`
- per-type shooter values: `$9b02-$9b06`
- complete routine: `$a2a6-$a308`

**ROM-BACKED classification:** one shared phase scans all seven physical
slots; Flippers, Tankers, and Spikers have `$40` shooter capability; Pulsars
may receive the shooter flag conditionally; Fuseballs do not receive it in
the shown base type table. A production interpretation of Pulsar firing
remains outside this investigation.

## Current C# Decision Path

`EnemyFiringOpportunityScheduler` uses a 2^20 fixed-point accumulator based on
60 simulation updates per second. It emits one opportunity when accumulated
cadence crosses a whole event. The default is 20 Hz; the measured 27.34375 Hz
value remains available and is scheduled at the same logical rate.

During active play, the game advances this scheduler before updating actors,
then calls one shared firing phase after player shots, enemy movement, existing
enemy-shot movement, and enemy admission/update work. The ready phase evaluates:

1. production Tankers;
2. Flippers;
3. production Spikers.

`EnemyFiringGovernor.TryFire` applies, in order:

1. host lifecycle eligibility, positive height, and `Height <= 343`;
2. per-actor delay advancement;
3. Flipper post-delay pivot-state blocking;
4. random pressure check;
5. active projectile capacity check;
6. projectile creation and success-only holdoff reload.

Tanker, Flipper, and Spiker `AdvanceShotDelay` methods leave a zero delay ready
and otherwise decrement once. The three constructors/initial state expose zero
delay for first eligibility. The shared holdoff value is the current
`FlipperShotHoldoffTicks` configuration value (80 on Level 1, 77 on Level 2,
and so on). `MaximumActiveEnemyShots` supplies the shared allocation limit.

Current production evidence:
`src/Tempest.Game/Gameplay/EnemyFiringGovernor.cs`
- pressure table and `TryFire`: `PressureThresholdFor`/`TryFire`
- scheduler/default: `EnemyFiringOpportunityScheduler`

`src/Tempest.Game/TempestGame.cs`
- per-species shared phase and order: `UpdateProductionTankerFiring`,
  `UpdateFlipperFiring`, `UpdateProductionSpikerFiring`
- 60-Hz scheduling and call order: `Update` / `UpdateSharedEnemyFiringPhase`

`src/Tempest.Game/Gameplay/Flipper.cs`,
`Tanker.cs`, and `Spiker.cs`
- zero initial delay and per-opportunity delay advancement

`src/Tempest.Game/Levels/LevelConfiguration.cs`
- ROM-derived holdoff values and active-shot capacities

The focused governor tests protect the threshold table, ready retry behavior,
capacity random-before-rejection ordering, success-only reload, host order,
and scheduler determinism.

## Decision-Stage Comparison

| Decision stage | Arcade behavior | C# behavior | Assessment |
|---|---|---|---|
| Global phase | One `enm_shoot` after movement and existing-shot movement | One scheduled shared phase after current C# movement/update work | **PROJECT TRANSLATION** |
| Actors considered | Every physical active enemy slot 6..0 | Every object in Tanker, Flipper, and Spiker collections | **PROJECT TRANSLATION** |
| Enemy selection | Fixed descending ROM physical-slot scan; no random actor selection | Fixed grouped list order: Tanker, then Flipper, then Spiker | **DIFFERENCE** |
| Shooter eligibility | `$028a & $40` required | Species/lifecycle-typed production paths | **PROJECT TRANSLATION**; effective intent is equivalent for the three in-scope species |
| Firing depth | `enemy_along >= $30` and nonzero | Host `0 < Height <= 343` | **PROJECT TRANSLATION**; accepted coordinate mapping |
| Delay before emission block | Delay decremented before between-segments test | Delay advanced before Flipper pivot-state test | **MATCH** |
| Between-segment blocking | `$0283 & $80` blocks emission, not delay progress | Flipper `Flipping` blocks emission after delay progress | **PROJECT TRANSLATION / MATCH** at the decision level |
| Failed delay state | Positive delay decrements; expired delay remains ready | Positive delay decrements; zero remains ready | **MATCH** |
| Random trial | POKEY byte; pass when `random >= threshold` | 0..255 C# value; reject when `random < threshold` | **MATCH** |
| Pressure table | `00/E0/F0/FA/FF` by active-shot count | Same table, clamped after count 4 | **MATCH** |
| Slot allocation | Random check, then scan available projectile slot | Random check, then `activeShotCount >= capacity` rejection | **PROJECT TRANSLATION / MATCH** for consistent slot accounting |
| Failed random/capacity effects | No holdoff reload; actor remains ready | No holdoff reload; actor remains ready | **MATCH** |
| Successful shot effects | Allocate, increment active count, reload this actor only | Add bullet, increment collection count, reload this actor only | **MATCH** |
| Holdoff cadence unit | Raw holdoff counts future `enm_shoot` invocations | Raw holdoff counts future scheduler opportunities | **MATCH** at 27.34375 Hz |
| First-shot state | New enemy initializes delay to zero | New Tanker, Flipper, and Spiker expose initial delay zero | **MATCH** |
| Production default | Arcade routine measured near 27.34375 Hz | Accepted host default is 20 Hz | **PROJECT TRANSLATION**, intentional and accepted |

## B. Meaningful Matches and Differences

### Strong matches

- A phase, rather than a single selected enemy, is evaluated at each
  opportunity.
- Eligible actors receive one delay advance per phase.
- Random pressure occurs only when the actor is ready.
- Random rejection leaves it ready for the next phase.
- Capacity rejection occurs after randomness and leaves it ready.
- Only successful creation reloads the per-actor delay.
- Newly created/reconstructed actors begin ready.
- The active projectile count changes immediately, so a later actor in the same
  phase sees newly allocated pressure/capacity state.
- At 27.34375 Hz, using the raw ROM holdoff as an opportunity count yields the
  same number-of-`enm_shoot`-passes semantics.

### Concrete differences

1. **Actor ordering and identity representation.** The ROM scans descending
   physical slot records. C# evaluates species groups in Tanker, Flipper,
   Spiker order. This changes which actor receives a limited slot and which
   actors encounter pressure thresholds after earlier allocations.

2. **Typed lifecycle approximations.** The ROM uses byte flags and physical
   records. C# uses Tanker/Spiker states and Flipper `Flipping`. This is a
   representation translation, not evidence of a changed per-decision firing
   rule for the in-scope species.

3. **Host opportunity gating.** The scheduler runs independently of the 60-Hz
   host actor movement. The logical `enm_shoot` event is represented, but it is
   not the same clock as every C# entity update. This does not change the
   number of delay steps or random trials at the selected scheduler frequency;
   it is a boundary between representation and arcade execution.

## Excessive-Firing Assessment

At 27.34375 Hz, C# consumes holdoff exactly as the ROM consumes it: one count
per firing phase. There is no C# "extra retry inside an opportunity," no
success-independent reload, no bypass of full capacity, and no extra random
trial for a blocked actor. A successfully firing Tanker therefore receives the
same raw holdoff period before its next otherwise-eligible trial.

The grouped host order can favor Tankers when active-shot slots are scarce.
That is a plausible distribution difference, not proof of excessive aggregate
firing. It also does not shorten a Tanker's post-shot holdoff or create a
second shot within the same opportunity. Because the accepted arcade
measurement's 5.4% ratio is aggregate and the C# figure is not paired by the
same actor-population and capacity conditions, it cannot establish the
ordering effect as a cause.

The accepted 20 Hz production setting reduces the number of opportunity/holdoff
consumptions per wall-clock second. Neal's direct manual preference is
therefore valid as **PROJECT TRANSLATION / ARCADE-MANUAL acceptance**, not as a
claim that 20 Hz equals the ROM routine frequency.

## Confidence and Unresolved Points

- **HIGH confidence:** routine entry, seven-slot scan, shooter/depth checks,
  delay progression, random pressure, random-before-capacity behavior,
  success-only reload, and initialization.
- **HIGH confidence:** current C# governor/scheduler decision behavior at a
  stated opportunity cadence.
- **MEDIUM confidence:** exact gameplay impact of grouped C# actor order under
  dynamic populations and projectile lifetimes; local source establishes the
  difference but this task did not run a matched experiment.
- **UNRESOLVED / NON-BLOCKING:** Pulsar conditional firing semantics and
  exact cross-system timing effects of 60-Hz C# movement/projectiles versus
  the ROM state routine. Those are excluded from the shared Tanker/Flipper/
  Spiker decision-path question.

## Validation

No runtime validation was required or run. This was a bounded source-evidence
investigation, and the task explicitly prohibited new campaigns, playback,
instrumentation, and MAME operation. Existing focused tests were read as
implementation contracts, not rerun as new behavioral evidence.

No files under production source, tests, configuration, or durable behavior
documentation were modified.

## Disposition

- **Scheduler equivalence:** `PARTIAL`.
- **Excessive-firing result:** `NO MEANINGFUL DIFFERENCE FOUND`.
- Manual acceptance: unchanged; the accepted 20 Hz production default remains
  the project setting.
- Next unsupported level: unchanged by this read-only investigation.
- Git action: none; no staging, commit, or push.
- **Next step:** retain 20 Hz and stop this investigation path unless direct
  per-stage arcade/C# telemetry demonstrates a concrete difference.

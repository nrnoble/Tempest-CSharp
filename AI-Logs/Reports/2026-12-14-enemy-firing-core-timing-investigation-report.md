# Enemy-Firing and Core-Timing Investigation Report

Date: 2026-12-14

## Executive conclusion

**ROOT CAUSE ESTABLISHED: NOT ONE GLOBAL C# DEFECT**

The evidence establishes two largely independent C# implementation defects or
translations, plus a broader unresolved core-cadence concern:

1. **Tanker repeat firing is too easy because Tankers use a separate
   finite-ammunition, 16-to-80-initial-timer, 16-tick-reset, 25%-success
   Incitti-derived path.** Production Tankers are initialized with one or two
   shots and an initial timer of 17-80 updates. The normal follow-up reset is
   16 updates, and a roll greater than 75 succeeds. This is not the ROM
   `enm_shoot` governor and does not use shared enemy-shot probability pressure.
2. **Spikers can be suppressed or rare outside the Level 7/9/16 shared
   ascending-firing translations.** Generic Spikers get a growth-threshold
   chance to fire (30% in the implementation) only during a particular
   retreat transition. Many later configurations suppress that interim shot
   and/or use different lifecycle policies, while no generic shared recharge
   and pressure governor supplies repeated ascent opportunities.
3. **The C# 60-Hz fixed step is not demonstrated to be an exact arcade
   `state_04` pass translation.** It is a project fixed-step convention.
   Repository and MAME-source reconciliation establishes a nominal
   246.09375-Hz IRQ and a nine-IRQ ROM gate, but the actual arcade pass cadence
   remains runtime-unverified. Raw ROM counters are therefore directly mapped
   to C# ticks in several existing configurations as explicit project
   approximations rather than cycle-verified elapsed-time conversions.

The Tanker and Spiker symptoms are **related at the architectural level**
because both are implementations of enemy firing rather than the ROM's single
shared `enm_shoot` path, but they are **not explained by one confirmed
underlying timing bug**. They have independent species-specific mechanisms.

## Manual observations supplied by Neal

The following are **ARCADE-OBSERVED** for observable behavior and are not claims
about hidden implementation:

- Tankers can fire twice far more often than MAME, reportedly more than 50%
  of observed play.
- A Tanker's apparent first-to-second interval is shorter in C#.
- MAME Tanker repeat shots are usually noticed only near wave end with few
  enemies remaining.
- Individual enemies were not observed firing more than two shots.
- A Tanker and Spiker may fire up the same lane, with four shots total; this
  is not evidence of four shots from one enemy.
- Spikers on other production levels fire extremely rarely or not at all.

## C# core tick findings

### Authoritative fixed-step implementation

**PROJECT CODE**

- [TempestGame.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/TempestGame.cs:38)
  defines `SimulationStepSeconds = 1.0 / 60.0`.
- [TempestGame.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/TempestGame.cs:620)
  increments a simulation tick and executes all gameplay state in `RunOneStep`.
- [Program.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Program.cs:543)
  requests a 60-FPS raylib loop.
- Recording/playback advances fixed tick indices rather than elapsed timestamps.
- Slow or accelerated host loops change wall-clock delivery of the fixed-step
  calls; the simulation itself does not accumulate elapsed time or derive
  counters from `TimeSpan`.

### Provenance and arcade relationship

**PROJECT DECISION / APPROXIMATION**

The repository does not document a source showing that 60 C# updates was chosen
as a direct translation of the Atari hardware cadence. It may have been
calibrated through accepted gameplay, but no repository comment or source
demonstrates exact arcade equivalence.

**ROM-LISTING-BACKED + MAME-SOURCE-BACKED**

The ROM listing gates normal gameplay with `$53 >= 9` and dispatches
`state_04`. Existing reconciliation evidence establishes:

- MAME/periodic-IRQ frequency: 246.09375 Hz.
- Nominal nine-IRQ game-pass target: 27.34375 passes/s.
- Nominal pass period: 36.571429 ms.

This is a **nominal upper/gate target**, not runtime-confirmed elapsed cadence.
The ROM state may consume batches irregularly, backlog may be dropped by
clearing `$53`, and no bounded MAME `$53`/`state_04` runtime count was
available in the local evidence.

Therefore the exact C#-to-arcade gameplay cadence is **UNKNOWN**. It is
proven that C# nominally updates at 60 Hz, and it is only nominally related to
a 27.34375-Hz `state_04` gate.

## C# firing architecture

### ROM common path

**ROM-BACKED**

The ROM's `state_04` calls `enm_shoot` after enemy movement. `enm_shoot`
iterates enemy slots, requiring:

- enemy depth/along at least `$30`;
- `$028a,x` shooter flag `$40`;
- a non-suppressed state flag;
- expired per-slot `shot_delay`;
- a random threshold indexed by shared `enm_shotcnt`;
- a free enemy-shot slot up to `enm_shotmax`.

Successful shots increment `enm_shotcnt`, reload `shot_delay` from
`shot_holdoff`, and occupy one shared projectile slot. Level setup supplies
`shot_holdoff` and `enm_shotmax`; difficulty adjusts capacity. Random rejection
and full capacity do not reload the delay.

### C# commonality

**PROJECT CODE**

There is no C# method equivalent to ROM `enm_shoot` that processes every
species uniformly. The shared pieces are:

- `EnemyBullet` is used by Flippers, Tankers, and Spikers.
- `enemyBullets.Count` is the only C# active-shot count.
- `EnemyShotPressureThresholds` implements `[0, E0, F0, FA, FF]`.
- `UpdateEnemyBullets` moves and expires shared enemy projectiles.
- Several Level 7/9/16 Spiker paths reuse the Flipper-style pressure/capacity
  machinery.

Shared species-specific behavior differs:

| Species/path | Reload/cooldown | Probability | Capacity | Status |
|---|---|---|---|---|
| Flipper | `Flipper.ShotDelayTicks`; configured holdoff | ROM-like threshold table | configured maximum | Shared C# pattern |
| Level 7/9/16 Spiker | `Spiker.ShotDelayTicks`; policy holdoff | ROM-like threshold table | configured maximum | Separate method, similar shared governor |
| Generic Spiker | no per-shot recharge | special 30% growth/retreat roll | caller checks capacity in some levels | Species-specific special transition |
| Tanker | 16-tick reset or 16-80 initial timer | `Rand(0,100) > 75` | no finite-ammo or shared threshold in normal production | Separate Incitti-derived path |
| Level 14 Tanker diagnostic | 41-update ROM-shaped recharge | exact ROM byte thresholds | 3-shot diagnostic capacity | Opt-in diagnostic only |

The exact update order is [TempestGame.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/TempestGame.cs:720):
enemy movement, Tanker/Spiker movement, then separate firing methods. Existing
enemy bullets are advanced before this tick's newly created bullets.

## Tanker analysis

**PROVEN**

[Tanker.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Gameplay/Tanker.cs:72)
defines the reference-derived 16-tick reset and the one-or-two-shot
finite-ammunition model. Production hatching initializes:

- ammunition: random 1-2;
- initial timer: `16 + random(1,64)`, so 17-80 updates;
- movement: level-specific climb.

[TempestGame.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/TempestGame.cs:3670)
passes the timer and ammunition into `UpdateForDevelopment`. On each eligible
height update:

1. the 16-tick timer decrements;
2. once negative, it resets to 16 or the level holdoff;
3. `Rand(0,100) > 75` gives a 24% success window;
4. success consumes one ammunition unit.

For a one-shot Tanker, no repeat is possible after consumption. For a
two-shot Tanker, two successful windows can occur as ammunition remains.
The follow-up reset is 16 updates after an eligible timer window, not
the ROM holdoff value at every level. The production path does not decrement
an enemy-specific recharge after an unsuccessful random roll in a ROM-like
ready state: it resets to the window length on timer expiry before the roll,
so both success and failure start another 16-tick window.

This is more likely to create visually frequent repeat behavior than the ROM
pressure governor because:

- the 16-tick reset is short compared with the Level 14 raw 41 holdoff;
- the 24% roll is independent of active shot count;
- two ammunition units provide a concrete repeat opportunity;
- multi-Tanker/ammunition state is not checked as a shared ROM pool.
- later levels may mark Tankers unlimited and retain the level holdoff window,
  further separating their behavior from finite-ammunition ROM assumptions.

The opt-in Level 14 diagnostic uses exact byte thresholds and a 41-update
ROM-shaped recharge, but it is explicitly not production gameplay.

## Spiker analysis

**PROVEN**

Generic [Spiker.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Gameplay/Spiker.cs:38)
movement can return a bullet only in a narrow intermediate-growth-to-retreat
transition:

- `Growth > 100`;
- `shouldRetreat()` succeeds;
- `allowGrowthRetreatShot` is enabled;
- `random(0,100) > 70`.

The last condition is a 29/100 success window. It is not:

- a per-Spiker holdoff countdown;
- an active-shot pressure threshold;
- a ROM-style `enemy_along >= $30` recharge gate;
- a repeated ascending-firing phase in every level.

[TempestGame.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/TempestGame.cs:3160)
passes capacity only to some level configurations and disables
`allowGrowthRetreatShot` for Level 7, Level 9, and Level 16. Later policies
also suppress interim growth-retreat or alter the Spiker lifecycle. Level 7,
9, and 16 instead use separate ascending Spiker methods with per-Spiker
`ShotDelayTicks`, active-shot pressure, and configured capacity.

This can explain extremely rare or absent firing on other levels:

- the generic shot exists only at a specific lifecycle transition;
- the transition probability is independent of the shared enemy-shot count;
- `SuppressInterimSpikerGrowthRetreat` prevents the generic shot opportunity;
- policy flags disable it in favor of separate phases;
- no generic mechanism gives a Spiker another opportunity on every ready
  cooldown cycle.

## Timing-unit comparison

### C# tick and projectile timing

**PROJECT CODE**

The C# fixed step is 60 nominal updates/s. Holdoff constants are stored as
integer C# tick counts and decremented once per `RunOneStep`. A value of 41
means 41 C# update opportunities at nominal 60 Hz, with DEC/BPL-shaped behavior
implemented in a diagnostic or specialized recharge method. There is no
universal conversion helper that proves a ROM countdown equals a C# tick.

### ROM holdoff

**ROM-BACKED**

Level 14 `shot_holdoff = $29 = 41` and `enm_shoot` decrements once per
`state_04` pass. Under DEC/BPL semantics, the first retry is after 42 subsequent
passes. Under the nominal gate result only, that is 1.536 seconds. This result
is conditional and not established as actual measured arcade wall time.

Many C# configurations use raw ROM values as C# ticks, while others explicitly
retain 62 or 16 as project approximations. This is a known broad
ROM-counter-to-C#-tick conversion issue, but it is not proof that every firing
counter or every subsystem is wrong.

### Flipper/Pulsar relationship

**PROOF**

- Flipper/Pulsar and Tanker/Spiker movement do not share one single counter
  implementation.
- Pulsar cycles use explicit project pulse counters and accepted 2000-ms
  calibration.
- Flipper movement and flip state use its own state/timer code.
- Enemy firing does not control Pulsar pulse or shared Flipper pivot counters.

**PLAUSIBILITY ONLY**

The fact that C# uses 60 fixed updates and arcade `state_04` is nominally
27.34375 Hz makes raw ROM-counter translation suspect in all countdown-based
systems. It can plausibly contribute to perceived Flipper/Pulsar timing
discrepancies, but the evidence does not establish a common root defect.
Flipper flipping and Pulsar pulsing require their own ROM/code trace before
causality is claimed.

## Existing-test coverage analysis

**PROJECT CODE / TEST FACT**

A bounded run of the relevant firing classes passed:

- 51/51 tests passed across `ArcadeFlipperFiringTests`,
  `Level7SpikerFiringTests`, and `Level14ProductionTests`.
- Separate test files cover Level 9 and Level 16 firing paths.

The tests prove:

- some holdoff and capacity constants;
- Flipper random rejection and full-slot readiness;
- Level 7 first and repeated ascent Spiker firing;
- Level 7 slot pressure and holdoff;
- Tanker finite ammunition and special repeat behavior;
- Level 14 diagnostic ROM-shaped thresholds, recharge, capacity, and recording.

Important gaps:

- no realistic sustained wave that compares Tanker repeat frequency and
  Spiker frequency with MAME over a full campaign path;
- no production test proves the generic Spiker is rare for the correct ROM
  reason;
- no test compares Tanker repeat count against enemy-shot pressure thresholds;
- no production test establishes that two Tanker shots cannot become accepted
  independently of the 16-tick reset;
- no test independently verifies ROM pass cadence versus C# tick elapsed time;
- species tests are predominantly scripted random boundaries rather than
  probabilistic wave statistics.

Passing tests are therefore compatible with the observed discrepancy because
they validate local mechanisms and constants, not arcade-frequency behavior.

## Confirmed root cause

The root cause of the Tanker symptom is confirmed at the implementation level:
Tanker repeat firing is governed by an independent timer/ammunition/25%-success
model that bypasses ROM active-shot pressure and shared holdoff. A two-shot
Tanker can fire in separate short 16-tick windows.

The root cause of the Spiker rarity is confirmed at the implementation level:
generic production Spikers outside policy-specific paths do not use the
`enm_shoot` recharge/pressure machinery; they depend on a separate
growth/retreat probability. Policy-specific Level 7/9/16 Spikers do use
Flipper-style per-Spiker firing and should not be generalized as proof of
generic Spiker behavior.

Whether these mechanisms are arcade-fidelity defects remains partly
**ARCADE-OBSERVED symptom vs. MISSING exact arcade timing**. No exact C#-to-
arcade elapsed holdoff is established by the current evidence.

## Remaining uncertainties

- Exact effective `state_04` cadence at runtime.
- Exact arcade Tanker first-shot and repeat-shot probabilities.
- Exact per-species ROM holdoff semantics for later levels.
- Whether generic C# Spiker suppression is ROM-backed or a project translation.
- Whether a Level 14 full-ROM-level correction should replace finite-ammunition
  behavior.
- Whether active-shot pressure or level-specific countdown is dominant for
  Tanker repeat frequency.
- The root cause of separate observed Flipper/Pulsar timing discrepancies.

## Recommended smallest correction

For a subsequent implementation milestone, first add a shared evidence-backed
enemy-shot governor seam and route Tankers and applicable Spikers through it,
rather than tuning individual constants.

The smallest safe design follows the established ROM structure:

1. preserve per-enemy recharge state;
2. use the shared active enemy-shot collection for threshold and capacity;
3. keep random rejection ready instead of reloading/recharging;
4. reload only after a successful projectile creation;
5. preserve enemy-specific depth/state eligibility gates;
6. keep species identity and finite-ammunition behavior separate unless ROM
   evidence proves it should be removed;
7. use one explicit, documented ROM-pass-to-C#-tick conversion policy rather
   than implicit raw-tick mappings.

Do not change the core 60-Hz loop or projectile speed in the first correction.
Do not copy the Incitti 16-tick Tanker timer into the new governor.

## Recommended regression tests

Protect both failure directions:

### Tanker repeat-shot protection
- scripted first-shot-ready Tanker with zero active shots;
- two-shot Tanker with exact 41-tick or approved holdoff semantics;
- successful first shot reload; no reload on random rejection or full capacity;
- active-shot thresholds [0,1,2,3] matching ROM pressure;
- maximum shared capacity prevents creation;
- first shot never bypasses capacity or depth eligibility;
- late-wave/few-enemies and many-enemies deterministic scenarios;
- sustained fixed-seed production-path run proving repeat frequency does not
  exceed the accepted target.

### Spiker firing protection
- ascending Spiker at and below the `$30` equivalent height gate;
- ready repeated ascent after successful shot and cooldown;
- random rejection remains ready;
- full capacity consumes no firing randomness;
- retreating Spiker eligibility follows the specific policy, not the generic
  chance;
- production Level 7/9/16 and a generic later-level distinction;
- sustained fixed-seed wave showing both possible and repeated opportunities
  under the ROM-like governor.

### Core/cadence coverage
- assert fixed-step duration and tick-index behavior;
- test raw ROM countdown conversion as an explicit named approximation;
- use diagnostic millisecond/updates quantization only in opt-in diagnostics;
- add a deterministic recording comparison rather than probabilistic pass rates
  for replay compatibility.

## Files/code inspected

- [TempestGame.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/TempestGame.cs)
- [Tanker.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Gameplay/Tanker.cs)
- [Spiker.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Gameplay/Spiker.cs)
- [EnemyBullet.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Gameplay/EnemyBullet.cs)
- [LevelConfiguration.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Levels/LevelConfiguration.cs)
- [Program.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Program.cs)
- [Tempest Rom Source code.md](/C:/Users/nrnob/source/repos/Tempest/Reference/arcade/Tempest%20Rom%20Source%20code.md)
- Relevant firing tests under [Tempest.Game.Tests/](/C:/Users/nrnob/source/repos/Tempest/tests/Tempest.Game.Tests)
- Prior project reports:
  [2026-12-13-global-enemy-shot-firing-rom-investigation-report.md](/C:/Users/nrnob/source/repos/Tempest/AI-Logs/Reports/2026-12-13-global-enemy-shot-firing-rom-investigation-report.md)
  [2026-12-13-atari-csharp-core-timebase-enemy-shot-holdoff-investigation-report.md](/C:/Users/nrnob/source/repos/Tempest/AI-Logs/Reports/2026-12-13-atari-csharp-core-timebase-enemy-shot-holdoff-investigation-report.md)
  [2026-12-13-atari-state04-cadence-runtime-reconciliation-report.md](/C:/Users/nrnob/source/repos/Tempest/AI-Logs/Reports/2026-12-13-atari-state04-cadence-runtime-reconciliation-report.md)
  [2026-12-13-level14-enemy-firing-governor-holdoff-ab-calibration-report.md](/C:/Users/nrnob/source/repos/Tempest/AI-Logs/Reports/2026-12-13-level14-enemy-firing-governor-holdoff-ab-calibration-report.md)

## Commands/tests executed

Bounded test command:

```text
dotnet test "C:\Users\nrnob\source\repos\Tempest\tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj" --filter "FullyQualifiedName~ArcadeFlipperFiringTests|FullyQualifiedName~Level7SpikerFiringTests|FullyQualifiedName~Level14ProductionTests" --blame-hang-timeout 5m
```

Result: PASS, 51/51 tests, 210 ms. No test hung or failed.

No interactive game, MAME runtime, ROM writing, full test suite, build, or
debugger execution was used.

## Git/scope disposition

- Branch: `master`
- HEAD: `b513df6eddf85a5df3085ae9fda4f03277ac5b26`
- Pre-existing tracked `.gitignore` and production/test modifications were
  preserved.
- No production code or tests were modified.
- No configuration or ROM/reference file was modified.
- No staging, commit, reset, stash, push, or clean operation was performed.
- This task added only the paired AI-Log prompt/report.

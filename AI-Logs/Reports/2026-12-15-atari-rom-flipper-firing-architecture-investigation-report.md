# Atari ROM Flipper Firing Architecture Investigation

Date: 2026-12-15

## A. Executive conclusion

**ROM conclusion: YES**

The Atari ROM uses one shared enemy-firing mechanism for ordinary Flippers,
Tankers, Spikers, and other enemies carrying the `$40` shooter flag. It is
shared mainly at the `state_04` scheduling and `enm_shoot` decision level:

- `state_04` calls `enm_shoot` once after enemy movement.
- `enm_shoot` iterates enemy slots from X = `$06` downward.
- Eligibility includes an active depth, the `$40` flag, state suppression,
  and a per-slot `shot_delay`.
- Ready checks consume POKEY RNG and use thresholds indexed by shared
  `enm_shotcnt`.
- A successful shot consumes one shared enemy-shot slot and reloads that actor's
  `shot_delay` from `shot_holdoff`.

This does not require every species to have identical effective probability or
timing. Flippers, Tankers, and Spikers differ in state/flags and level
configuration, but all use the same `$40`/`enm_shoot`/shared-pool machinery
when the ordinary ROM path reaches them.

**C# conclusion: PARTIAL / confirmed Flipper discrepancy**

Current C# correctly gives Flippers, Tankers, and Spikers the shared
`EnemyFiringGovernor` pressure thresholds, shared `EnemyBullet` collection,
per-actor delay state, and active-shot capacity machinery on production
Tanker/Spiker paths. It does not route all three species through one firing
opportunity:

- Flippers call `UpdateFlipperFiring` on every active simulation update.
- Tankers and production Spikers are gated by
  `EnemyFiringOpportunityScheduler`.
- The scheduler is independent of `UpdateFlipperFiring`.

Therefore the C# implementation does not reproduce the ROM's common opportunity
gate for Flippers, Tankers, and Spikers. This is a confirmed architecture
discrepancy, not merely a structural difference.

## B. ROM firing architecture

### Normal gameplay call path

The normal ROM state at `$970b-$9726` is `state_04`:

1. `$9749` / `move_player`
2. `$a23f` / `player_fire`
3. `$a811` / `check_zap`
4. `$98a2` / `create_enemies`
5. `$9b1e` / `move_enemies`
6. `$a18f` / `move_shots`
7. `$a2a6` / `enm_shoot`
8. player-shot and collision follow-up routines

The call at `$971d` establishes that enemy firing is an ordinary phase after
enemy movement, not a separate species-specific update loop.

The nominal normal-game-pass relationship is also established only at the
static gate level: the ROM main loop consumes `$53 >= 9`, while MAME-periodic
source arithmetic yields a nominal 246.09375-Hz IRQ divided by nine, or
27.34375 nominal passes/s. The effective runtime pass cadence remains
unmeasured and is not claimed as a static-ROM fact.

### `enm_shoot`

The shared routine begins at `$a2a6` and ends at `$a303`.

For X = `$06` down to `$00`, it establishes:

1. `enemy_along[x] != 0`
2. `enemy_along[x] >= $30`
3. `$028a,x & $40 != 0`
4. decrement `shot_delay[x]`
5. reject unless decrement wrapped negative
6. suppress firing if `$0283,x & $80 != 0`
7. read POKEY RNG `$60ca`
8. compare it with the threshold indexed by `enm_shotcnt`
9. search shared enemy-shot slots up to `enm_shotmax`
10. copy lane, along-position, and direction to the slot
11. reload `shot_delay[x]` from `shot_holdoff`
12. increment `enm_shotcnt`

The per-slot loop means one eligible enemy can fire, then later enemies can
continue evaluating while capacity remains. It does not establish a
one-shot-only enemy selection limit.

### Species eligibility

The ROM values establishing ordinary eligibility are:

| Representation | `$028a` / firing flag | ROM evidence |
|---|---:|---|
| Flipper | `$40` | `$9b02` is `$40` |
| Tanker | `$41` includes `$40` | `$9ae5-$9aea` ORs cargo/load state with `$40` |
| Spiker | `$40` | `$9b05` is `$40` |
| Pulsar | `$40` when level enables it | `$9aac` ORs `pulsar_fire` |
| Fuseball | `$61`, includes `$40` | `$9b01` is `$61` |

For ordinary Flippers, Tankers, and Spikers, the relevant common eligibility
is strongly established. State flags and level policies can still suppress or
change opportunities. The listed evidence does not make Pulsar or Fuseball
analysis a basis for an implementation change in this investigation.

### Delay, probability, and capacity

- `shot_delay` is indexed by enemy slot and initialized to zero at enemy
  creation (`$9979`).
- Ready actors are decremented once per `enm_shoot` pass. A wrapped-negative
  value is restored to zero, so failed probability or full capacity leaves the
  enemy ready for the next pass.
- A successful shot reloads `shot_delay` from `shot_holdoff`.
- `enm_shotcnt` is the active enemy-shot-slot count.
- The probability thresholds are `[00, E0, F0, FA, FF]` for zero through four
  or more active shots.
- `enm_shotmax` determines the highest searched shared enemy-shot slot index.
  Difficulty can adjust this setting.
- Randomness is consumed before the shared-slot search.

Enemy shots move and release their shared slots in `move_shots` and related
cleanup routines. The pool is shared among eligible enemy representations; it
is not a separate Flipper/Tanker/Spiker pool.

## C. C# comparison

| Item | C# implementation | Classification | ROM relationship |
|---|---|---|---|
| Firing opportunity | 60-Hz fixed simulation; separate Flipper loop and 27.34375-Hz-derived Tanker/Spiker scheduler | **CONFIRMED DISCREPANCY** | ROM has one shared `enm_shoot` phase after movement |
| Pressure thresholds | `[00, E0, F0, FA, FF]` in `EnemyFiringGovernor` | **CONSISTENT WITH ROM** | Shared active-shot thresholds |
| Flipper delay | `Flipper.ShotDelayTicks`, decremented once by `UpdateFlipperFiring` | **CONSISTENT WITH ROM** for mechanism; opportunity timing differs | ROM per-slot `shot_delay` |
| Tanker delay | `Tanker.ShotDelayTicks`, decremented only on scheduler opportunities | **INCONCLUSIVE / PARTIAL** | Same delay class, but shared gate mapping remains unresolved |
| Spiker delay | `Spiker.ShotDelayTicks`, decremented in production governor path | **CONSISTENT WITH ROM** for mechanism | ROM per-slot `shot_delay` |
| Random check | `random.Next(0, 256)` | **CONSISTENT WITH ROM** byte-range concept | C# does not prove exact POKEY RNG sequence |
| Actor evaluation order | Flippers first, Tanker/Spiker updates in later species paths | **CONFIRMED DISCREPANCY** | ROM iterates slots X = 6 down to 0 |
| Projectile allocation | `EnemyBullet` plus `enemyBullets.Count` | **CONSISTENT WITH ROM** | Shared pool/count |
| Projectile capacity | `MaximumActiveEnemyShots` | **CONSISTENT WITH ROM** at semantic level | Level/difficulty physical capacity mapping |
| Random-before-capacity | C# governor first rolls, then tests capacity; Flipper path does the same | **CONSISTENT WITH ROM** |
| Full-capacity C# RNG | C# no random draw after the first actor pass in some governor paths; Flipper path can roll first | **INCONCLUSIVE** | ROM rolls before slot search, but the C# Tanker/Spiker integration must be read with this exact method call order |

Relevant source locations:

- `state_04`-equivalent active-update ordering:
  [TempestGame.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/TempestGame.cs:800)
  and [TempestGame.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/TempestGame.cs:837).
- Opportunity scheduler:
  [TempestGame.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/TempestGame.cs:803)
  and [EnemyFiringGovernor.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Gameplay/EnemyFiringGovernor.cs).
- Production Spiker governor:
  [TempestGame.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/TempestGame.cs:518).
- Production Tanker governor:
  [TempestGame.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/TempestGame.cs:3802)
  and [TempestGame.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/TempestGame.cs:3932).
- Separate Flipper firing loop:
  [TempestGame.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/TempestGame.cs:4319).
- Per-Flipper holdoff:
  [Flipper.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Gameplay/Flipper.cs:386).

## D. Projectile capacity and RNG

The ROM establishes shared active enemy-shot capacity and shared RNG
consumption. It also establishes that a random success can be lost to full
capacity; the slot search does not reload the actor's delay. Random draws occur
only for eligible, ready, non-state-suppressed actors.

The C# implementation also uses one `enemyBullets` collection for ordinary
Flippers, Tankers, Spikers, and their shared projectiles. It also uses one
`System.Random` instance in gameplay RNG, so Flipper firing decisions can affect
later Tanker, Spiker, hatching, and selection draws, while separate random
calls remain species-independent in result but not in sequence.

However, C# evaluation order differs:

- `UpdateFlipperFiring` iterates Flippers every active tick.
- Scheduler-gated Tanker/Spiker firing occurs through later code paths.
- ROM actor-slot order is descending enemy slot index, not species update
  order.

No evidence establishes a species-priority one-shot limit in the ROM.

## E. Impact on firing investigations

Direct effects established by source:

- Tanker and production Spiker opportunities are governed by the C# fractional
  opportunity scheduler.
- Flipper opportunities are not governed by that scheduler.
- The C# 27.34375-Hz scheduler is currently a candidate nominal ROM/MAME gate
  translation, not a runtime-measured arcade cadence.
- C# and ROM both use active enemy-shot pressure, but C# evaluation order and
  opportunity frequency remain translation questions.
- Shared projectile capacity can affect later species attempts in C#, even
  though a Flipper/Tanker/Spiker projectile is not allocated to a species pool.

Plausible consequences requiring integrated measurement:

- Moving a Flipper firing opportunity off the scheduler could consume RNG and
  shared capacity at a different time than the nominal ROM phase.
- Tanker/Spiker repeat-fire frequency can differ from an integrated ROM model
  if raw holdoff values are evaluated as host updates.
- Flipper RNG consumption can perturb later Tanker/Spiker probability rolls or
  wave RNG in C#.

Effects that require runtime measurement:

- The effective arcade `state_04` cadence.
- The exact actor evaluation order and random consumption in MAME.
- The number of repeat shots attributable to any specific actor in actual
  observed play.
- Whether a Tanker, Spiker, or Flipper repeat-shot imbalance is primarily
  opportunity cadence, holdoff mapping, or actor-state suppression.

The existing candidate and playback investigations establish that the C# shared
governor already materially changed deterministic Level 3 Tanker behavior and
therefore downstream recording state. This investigation does not reopen or
revalidate those rejected or pending candidate observations.

## F. Correction recommendation

No correction is recommended in this read-only investigation. One later
implementation milestone could be justified, but it would need to address only
the first confirmed discrepancy:

**Use the existing `EnemyFiringOpportunityScheduler` and existing
`EnemyFiringGovernor` mechanics to evaluate Flippers, Tankers, and Spikers in
the same opportunity phase.**

The smallest maintainable scope would:

1. retain one scheduler and one governor;
2. remove `UpdateFlipperFiring` as an independent opportunity source;
3. evaluate species according to a documented host actor order chosen to
   represent the ROM without copying 6502 slot structure;
4. preserve per-actor `shot_delay`, shared `enemyBullets`, active-shot pressure,
   and random-before-capacity semantics;
5. not invent a separate global shot cadence or species-specific firing hacks;
6. keep exact arcade pass cadence unresolved until runtime evidence is obtained;
7. preserve one random stream rather than introducing a duplicate RNG mechanism.

This correction is not yet authorized or implemented. The ROM timing remains
nominal and runtime-unmeasured, so the candidate scheduler rate must not be
silently promoted to exact arcade frequency.

## G. Validation implications

Any later correction should first add or extend:

- focused `EnemyFiringGovernorTests` for ready/rejected/full-capacity outcomes;
- a production integration test proving that Flippers do not evaluate on
  opportunity-ready false ticks;
- deterministic production tests proving that one opportunity evaluates
  eligible Flippers, Tankers, and Spikers;
- actor evaluation-order and RNG-consumption tests;
- shared projectile-capacity tests covering mixed species;
- holdoff-delay tests covering success, random rejection, and capacity rejection;
- scheduler effective/requested cadence tests;
- deterministic headless/production replay checks for fixed seeds;
- the accepted `lvl1-16` campaign profile gate;
- existing accepted Flipper, Tanker, and Spiker firing tests.

Useful existing telemetry can distinguish:

- scheduler opportunity;
- actor-ready/eligible check;
- random rejection;
- projectile-capacity rejection;
- successful allocation;
- source actor species and identity;
- active shot count.

It must not classify a successful shot alone as a complete firing opportunity
denominator.

## H. Unresolved evidence

The following remain unresolved:

- the exact effective arcade `state_04` cadence under runtime workload;
- whether the C# 27.34375-Hz scheduler should be a corrected governor or a
  nominal/upper-bound candidate;
- exact `enm_shoot` slot ordering in observable species mixed waves;
- whether C# should evaluate all eligible actors once per opportunity or only
  selected actors;
- exact POKEY RNG draw consumption in runtime MAME sequences;
- runtime actor evaluation order and slot identity in mixed Flipper/Tanker/
  Spiker waves;
- species-specific state suppression beyond the common `$0283/$80` and `$40`
  evidence;
- exact arcade repeat-shot cadence and repeat-fire percentage;
- the correct holdoff host-tick conversion for each displayed/ROM level.

These items require bounded runtime MAME measurement or other direct
arcade evidence; they were not investigated or guessed here.

## I. Repository status

- Starting HEAD: `12703b7be50d1aa5345f44aff44df5f944818a7e`
- Starting branch: `master`
- Starting upstream: `origin/master`
- The requested accepted measurement checkpoint `3d3149abaf10a1dd99a96366c3b33e259a473146`
  was not at current HEAD. It remains an earlier repository commit.
- The worktree contained a pre-existing tracked `.gitignore` modification and
  unrelated untracked `.cursor`, screenshots, AI-Logs, and test-result
  artifacts. These were preserved.
- Production source: unchanged.
- Tests: unchanged.
- Gameplay recordings and protected `TEMP`/`UserData` material: unchanged.
- ROM/reference material: unchanged.
- Durable specifications: unchanged.
- No staging, commit, push, reset, clean, alternate worktree, MAME launch, or
  interactive-game launch occurred.
- The only authorized repository additions are this report and its paired prompt
  under `AI-Logs/`.


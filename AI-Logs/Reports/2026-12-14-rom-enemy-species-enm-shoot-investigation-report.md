# ROM Enemy-Species enm_shoot Investigation Report

Date: 2026-12-14

## Executive conclusion

**ROM-BACKED:** Flippers, Tankers, and ordinary/ascending/retreating Spikers
participate in the same common arcade shooting governor, `enm_shoot`.

The species dispatcher gives each of these representations a `$028a` state
byte containing `$40`:

- Flipper: `$9b02 = $40`
- Tanker: the Tanker branch ORs cargo identity with `$40` at `$9ae5-$9aea`
- Spiker: `$9b05 = $40`

The common routine then checks occupied enemy depth, the `$40` bit, recharge,
the `$80` state suppression, random pressure, and a shared projectile slot.
It does not inspect a species identity or distinguish first and repeat shots.

The ROM provides no supporting evidence for the C# Tanker one-or-two-shot
finite-ammunition model. It also provides no evidence that generic Spiker
firing is restricted to a growth/retreat transition. The C# Level 7/9/16
separate ascending-Spiker firing methods are project translations, while the
ROM itself can repeatedly offer a live `$40` Spiker as it remains eligible.

Recommended boundary: implement Tankers and applicable Spikers in a shared
`enm_shoot`-like governor, with narrowly retained species/lifecycle eligibility
rules. Do not carry the finite Tanker ammunition model or a generic
growth/retreat-only Spiker policy forward as ROM-supported behavior.

## ROM call/data flow into enm_shoot

In normal gameplay, `state_04` runs in this order:

1. `move_player`
2. `player_fire`
3. `check_zap`
4. `create_enemies`
5. `move_enemies`
6. `move_shots`
7. `enm_shoot`
8. `pshot_hit`
9. other state completion

The call sequence is at
[Tempest Rom Source code.md](../../Reference/arcade/Tempest%20Rom%20Source%20code.md)
around `$9704-$9726`.

`enm_shoot` iterates enemy slots `$06` down to `$00`. Before an attempt it
requires:

- an occupied slot (`enemy_along != 0`);
- depth/along at least `$30`;
- `$028a,x & $40 != 0`;
- a reload countdown that has expired;
- `$0283,x & $80 == 0`;
- a random value meeting the threshold selected by `enm_shotcnt`;
- a free shared enemy-shot slot.

The countdown is decremented first. A nonnegative decrement rejects that pass.
A negative result is restored to zero. A successful shot reloads `shot_delay`
from global `shot_holdoff`, copies along/segment/lane state into the projectile
slot, and increments `enm_shotcnt`.

The random threshold table is:

| active enemy shots | threshold | acceptance probability |
|---:|---:|---:|
| 0 | `$00` | 100% |
| 1 | `$E0` | 12.5% |
| 2 | `$F0` | 6.25% |
| 3 | `$FA` | 2.34375% |
| 4 | `$FF` | 0.390625% |

`enm_shotcnt` counts active enemy projectile slots. It is incremented after
successful allocation and decremented when shots terminate. It is not a
lifetime shot or per-enemy shot count.

## Shooter eligibility mechanism

Enemy construction is in `$994d-$9983`. It initializes `enemy_along`,
`enemy_seg`, adjacent lane state, and `shot_delay=0`, then stores the
species/representation state byte in `$028a,x`.

Species identity dispatch occurs in `$9a87-$9af6`:

- Flipper loads `$9b02`
- Tanker computes its Tanker cargo/load entry and ORs `$40`
- Spiker loads `$9b05`
- the resultant state byte is copied to `$028a,x`

Common eligibility is therefore state/flag data, not a runtime species switch
inside `enm_shoot`.

## Species matrix

| Species | Common `enm_shoot` participation | Eligibility evidence | Lifecycle rule | Separate ROM firing routine |
|---|---|---|---|---|
| Flipper | **YES** | `$028a=$40` at `$9b02`; along >= `$30`; `$0283,$80` suppresses | Repeat opportunity after each successful reload and while eligible | **No evidence found** |
| Tanker | **YES** | Tanker branch sets `tanker_load[y] \| $40` at `$9ae5-$9aea`; common gates apply | Repeat opportunity while alive and eligible; no Tanker-specific ammunition field in traced path | **No evidence found** |
| Spiker | **YES** | `$028a=$40` at `$9b05`; common gates apply | Repeat opportunity while live and eligible, across movement/state where `$40` remains and `$80` does not suppress | **No evidence found** |

The exact meaning of every `$0283,$80` lifecycle transition is not established
for every species. It is proven only that this bit suppresses common firing
when set, and that it can change through movement/state code.

## Shared firing-governor behavior

ROM-shared behavior is:

- minimum depth/along eligibility: `$30`;
- per-enemy recharge: `shot_delay`;
- per-pass delay decrement before other state checks;
- random threshold selected by active-shot count;
- global active-shot count: `enm_shotcnt`;
- level/difficulty capacity: `enm_shotmax`;
- successful shot reload: `shot_holdoff`;
- random rejection: ready/recharge state remains capable of retrying;
- no free slot: the attempted shot is not allocated and the enemy is not
  reloaded by this routine;
- slot iteration: descending enemy-slot index.

Genuine species-specific state remains outside the routine: which representations
carry `$40`, when `$0283,$80` is set or cleared, and species movement/lifecycle.
The routine itself does not know species.

## First-shot versus repeat-shot findings

**ROM-BACKED:** `enm_shoot` has no first-shot/repeat-shot branch.

No Tanker, Spiker, or Flipper one-time ammunition field appears in the relevant
init/dispatch/common shoot path. Tanker cargo identity is held by
`tanker_load[]`; it is not a per-Tanker firing-ammunition counter in the
trace reviewed.

Repeat firing is controlled by:

- continued live state;
- `$40` eligibility;
- along >= `$30`;
- `$80` suppression;
- zero/expired `shot_delay`;
- random threshold;
- available shared slot.

## Tanker C# comparison

| C# behavior | Classification |
|---|---|
| Initial one-or-two-shot ammunition | **Unsupported by traced ROM evidence** |
| Initial 17-80 update timer | **Incitti/reference-derived** |
| Normal 16-update follow-up reset | **Incitti/reference-derived** |
| Independent 24% success roll | **Incitti/reference-derived** |
| Separate production firing path outside `enm_shoot` | **Unsupported by traced ROM evidence** |
| Lower effective repeat opportunity as active shots fill | **Not ROM-backed in C# Tanker path** |
| Tanker ORing the same `$40` eligibility concept | **ROM-BACKED concept / C# translation approximation** |

The C# production Tanker implementation is in
[Tanker.cs](../../src/Tempest.Game/Gameplay/Tanker.cs), and the caller is in
[TempestGame.cs](../../src/Tempest.Game/TempestGame.cs).

The ROM trace shows no finite Tanker ammunition corresponding to C#'s
`BulletAmmunition` or `UnlimitedBulletAmmunition`.

## Spiker C# comparison

The generic C# Spiker at
[Spiker.cs](../../src/Tempest.Game/Gameplay/Spiker.cs) fires a one-off 30%
growth/retreat transition shot when `Growth > 100` and retreat begins.

**Unsupported by traced ROM evidence** as the only or exclusive firing model:

- the ROM does not limit Spiker shooting to growth/retreat transitions;
- the ROM does not include a growth/retreat-only ammunition opportunity;
- there is no ROM minimum/maximum showing per-phase Spiker shot counts;
- later-level Spiker behavior is not proven by data to require this special
  transition policy.

The C# Level 7/9/16-style Spiker firing at
[TempestGame.cs](../../src/Tempest.Game/TempestGame.cs) uses per-Spiker delay,
shared active-shot thresholds, and capacity. This is structurally closer to
the ROM common governor, but it is a `PROJECT TRANSLATION`:

- repeated ascending firing is not encoded as a species-specific ROM separate
  phase;
- the ROM instead makes an eligible live Spiker repeatedly available while
  common state/flags, recharge, pressure, and slots permit.

## Flipper structural comparison

The C# Flipper path in [TempestGame.cs](../../src/Tempest.Game/TempestGame.cs)
is structurally closer to the ROM than the Tanker or generic Spiker paths:

- per-slot `ShotDelayTicks`;
- decrement and ready check;
- active enemy-shot count;
- ROM threshold table;
- capacity check;
- successful reload and projectile allocation.

These portions are appropriate to reuse conceptually for a shared governor.
The C# implementation must retain species/lifecycle eligibility separately:
Tanker height/lifecycle and Spiker state remain outside the common governor,
and lane/state suppression must match actual production state.

## Facts versus unknowns

**Established facts:**

- `enm_shoot` runs after enemy movement in normal `state_04`.
- it iterates live enemy slots and requires `$40`;
- Flipper, Tanker, and Spiker representations all carry or receive `$40`;
- it shares depth, recharge, pressure, and capacity state;
- it does not distinguish species or first/repeat shot;
- no finite Tanker shot-ammunition mechanism was found;
- no generic Spiker growth/retreat-only firing mechanism was found;
- no separate Tanker/Spiker/Flipper enemy-shot routine was found.

**Unknown or not established:**

- exact wall-time conversion from 6502 ROM pass/counter cadence to 60-Hz C# ticks;
- exact lifecycle of `$0283,$80` for every later-level Spiker/producer path;
- whether all accepted C# Tanker species representations map cleanly to the
  common slot through the same state byte;
- exact species-specific state that should suppress a Tanker or Spiker in C#;
- whether the ROM has additional separate firing code outside the bounded local
  listing for these species.

## Recommended implementation boundary

Use a **shared governor with narrowly defined ROM-backed eligibility/lifecycle
rules**:

1. Share per-actor recharge, active-shot pressure, random threshold selection,
   and physical slot capacity.
2. Mark only live actors at the proven depth with eligible shooter state.
3. Keep species/lifecycle state separate. Do not copy a ROM species table into
   C#; drive eligibility from the actor lifecycle and a common shooter flag.
4. Do not preserve C# Tanker random 1-2 ammunition or independent 16/17-80 timer
   as ROM behavior.
5. Do not preserve generic Spiker growth/retreat-only firing as the only
   Spiker firing route.
6. Use the existing C# Flipper state/deal with the shared pieces conceptually,
   not necessarily by copying it as a species-specific implementation.

The first implementation timing question that can safely remain unresolved is
the exact ROM-to-C# wall-time conversion. The implementation should establish
architecture and eligibility first, then permit manual MAME/C# timing
acceptance to calibrate holdoff.

## Exact remaining uncertainties

- The `$0283,$80` suppression details for later Tanker/Spiker lifecycles could
  materially affect eligibility.
- The exact mapping of accepted C# actor state to ROM's `$028a/$0283` state
  could change Tanker or Spiker suppression.
- The raw ROM pass cadence versus C# fixed steps remains unresolved and can
  change perceived repeat intervals even if shared architecture is corrected.
- A bounded listing trace did not establish additional species-special firing
  code outside `enm_shoot`; if present elsewhere, it would affect the species
  matrix.

## Files/code inspected

- [Tempest Rom Source code.md](../../Reference/arcade/Tempest%20Rom%20Source%20code.md):
  `$9704-$9726`, `$994d-$9983`, `$9a87-$9af6`, `$9b02-$9b07`,
  `$a2a6-$a303`, threshold table `$a304-$a308`
- [Tanker.cs](../../src/Tempest.Game/Gameplay/Tanker.cs)
- [Spiker.cs](../../src/Tempest.Game/Gameplay/Spiker.cs)
- [Flipper.cs](../../src/Tempest.Game/Gameplay/Flipper.cs)
- [TempestGame.cs](../../src/Tempest.Game/TempestGame.cs): firing phases and
  Tanker update integration
- Prior current-repository report:
  [2026-12-14-enemy-firing-core-timing-investigation-report.md](2026-12-14-enemy-firing-core-timing-investigation-report.md)
- Prior ROM report:
  [2026-12-13-global-enemy-shot-firing-rom-investigation-report.md](2026-12-13-global-enemy-shot-firing-rom-investigation-report.md)

## Commands executed

- `git --no-pager status --short --branch`
- `git --no-pager branch --show-current`
- `git --no-pager rev-parse --show-toplevel`
- Project-local `rg` searches for `enm_shoot`, `enm_shotcnt`,
  `shot_delay`, `shot_holdoff`, `enm_shotmax`, species dispatch flags,
  and C# firing symbols.
- Bounded disassembly and C# source range reads.

No automated test suite was run.

## Git/scope disposition

Starting branch: `master`.

Existing modified tracked files and untracked files were preserved. This
investigation did not alter production code, tests, configuration, or Git state.
The two AI-Logs files are the only task-created files.


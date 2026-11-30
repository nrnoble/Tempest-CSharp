# Level 20 Tanker-Cargo Alternate-Branch Reachability Check

Date: 2026-11-29

Status: **PARTIAL — REACHABLE; CALLER INPUT IDENTIFIED**

## Result

`REACHABLE FOR NORMAL LEVEL 20 CARGO`

A Tanker carrying its normal Flipper cargo can be hit and removed by a player
shot at an along-coordinate of `$20` or greater. The player-shot collision
path calls the cargo/removal helper, which preserves that coordinate in `$29`.
The helper's cargo path calls `$9b07`; its `CMP #$20` then takes the
at/above branch to `$9a88`.

The ordinary movement-triggered helper call is guarded by a below-`$20`
condition, but that does not make the alternate branch unreachable: the
player-shot removal path calls the helper with the Tanker's current
`enemy_along` value.

## Bounded caller and X trace

The local ROM path is:

1. The player-shot hit routine at `$a463` detects a hit and calls `$a38e`
   (`$a4e2-$a4e4`). X is the player-shot slot, not the enemy species.
2. `$a38e` derives the enemy slot from Y and calls `$a3ca`; that helper
   copies the target's `enemy_along` into `$29`. `$a38e` then calls `$a06f`
   at `$a3b6`.
3. `$a06f` saves caller X, temporarily uses X to update the removed actor's
   species count, then restores caller X before invoking `$9b07`.
4. If `$29 >= $20`, `$9b07` calls `$9a88` with this preserved player-shot
   slot as X. The type dispatcher therefore does not receive a fixed
   Flipper-type input on this path.

For the concrete X=0 case, the dispatcher selects Flipper and reads
Level 20's established `flipper_move` value `$24`. Thus a legitimate
Tanker-cargo release can reach the alternate branch and receive `$24` for
that caller input; the ordinary below-`$20` cargo-release route remains
`$07`. This bounded trace does not establish one uniform Flipper result for
all player-shot slots, because the alternate dispatch input varies with the
shot slot.

## Progress and remaining boundary

`YES — BLOCKER NARROWED`

Reachability is no longer uncertain: normal player-shot removal of a Tanker
at/above `$20` reaches the alternate branch. The prior assumption that
`$07` alone covers every normal Tanker-cargo route is not sufficient.
The branch's dispatch input is the player-shot slot, and only the
X=0-to-Flipper case was traced to its resulting `$24` P-code. Other slot
values and their effects remain outside this bounded check, so the complete
alternate-branch behavior remains an implementation blocker for that
Tanker-removal condition.

## Validation and disposition

- Evidence: static trace of the local ROM-derived disassembly, limited to
  `$9b07`, the cargo helper, and the player-shot hit/removal path.
- Automated tests: **NOT RUN / NOT APPLICABLE**; no code was changed.
- Interactive game: **NOT LAUNCHED**.
- Manual gameplay/arcade acceptance: **NOT CLAIMED**.
- Changed files: this report and its paired prompt only.
- No production, tests, recordings, profile, or durable documentation were
  modified. No staging, commit, or push.

TEMPEST-END-LEVEL20-CARGO-ALTERNATE-BRANCH-REACHABILITY-COMPLETE

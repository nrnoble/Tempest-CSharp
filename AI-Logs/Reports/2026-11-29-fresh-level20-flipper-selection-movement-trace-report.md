# Fresh Level 20 Flipper Selection and Movement ROM Trace

Date: 2026-11-29

Status: **PARTIAL - ORDINARY SELECTION RESOLVED; CARGO MOVEMENT BRANCH
REMAINS UNRESOLVED**

## Executive result

The ordinary Level 20 selector cannot directly assign an ordinary original
Flipper. The ROM has a positive maximum (`4`) and can compute positive Flipper
availability, but all normal creation choices require a nonzero minimum.
Level 20's minimum is zero, excluding Flipper from minimum satisfaction,
single-available selection, and the random remaining scan.

The effective Level 20 `flipper_move` table byte is freshly confirmed as
`$24`. That is the Flipper-specific 2-then-3 alternating flip program reached
by the ordinary-Flipper type dispatcher. The normal cargo-release branch
instead initializes cargo Flippers at `$07`. However, the common
Tanker-removal helper has a second branch for actors at/above `$20`: it calls
the type dispatcher using the caller's X value. The local trace does not
establish that X is a Flipper type index on that cargo-release path, so the
movement program for this case remains unresolved.

Ordinary selection is resolved, but the movement blocker is not fully closed
for every legitimate cargo source. No Level 20 implementation was performed.
The exact final 23-identity composition and live random/re-entry enumeration
also remain non-blocking uncertainties; this report does not claim a fixed
tuple.

## Starting state and scope

- Branch: `master`; HEAD: `35f63b70be890fbf93bb07f31a8dea2b04ab3d51`;
  tracking: `origin/master`.
- No staged changes were present.
- The starting worktree had extensive pre-existing tracked modifications and
  untracked prompts, reports, source, tests, and local reference material.
  None was reverted, staged, or included as this task's work.
- The named fresh Level 20 configuration investigation report was read first
  as current context.
- Primary trace source: `Reference/arcade/Tempest Rom Source code.md`.
- Historical Level 20 records were consulted only for reconciliation, not as
  evidence for the conclusions.
- Raw ROM copies, `TEMP/myNotes.md`, recordings, profile data, and the
  interactive game were not opened or modified.
- No production, test, campaign, protected asset, or durable documentation
  files were changed.

## 1. ROM level index and Level 20 parameters

The new-level path stores the zero-based displayed level in `curlevel`. The
parameter loader at `$92c5` increments that value to the effective table level
in `$2b`. For displayed Level 20:

```text
displayed level          = 20
curlevel                 = $13
effective parameter lev  = $14
cycle-local table index  = ((lev - 1) & $0f) + 1 = 4
```

The Level 20 entries in `9607_13` and `9607_17` establish:

```text
min_flippers = 0
max_flippers = 4
```

The earlier fresh report establishes the ordinary supply as 23 and the
physical envelope as 7; neither is changed by this trace.

## 2. Ordinary original-Flipper selection

`$9923` is the pending-identity admission path. It calls `$99a5` to choose an
enemy type, then `$994d` to materialize the selected actor. Egg admission
therefore uses the same selector; the Egg is not independently assigned a
Flipper species after hatch.

The selector computes `avl[type] = max[type] - n[type]`, flooring underflow
to zero. It subtracts two units for the cargo held by each active Tanker, then
limits each availability to remaining physical capacity. These calculations
can leave `avl_flippers` positive when Flipper minimum is zero; availability
alone is not the eligibility test.

The three relevant ordinary selection branches are:

1. **Only one available species (`$9a0e-$9a24`):** dispatch occurs only when
   both availability and `min[type]` are nonzero. A sole available Flipper
   with `min_flippers == 0` is skipped; there is no single-species fallback.
2. **Unsatisfied minimum (`$9a26-$9a3e`):** a type is dispatched only when its
   current count is below its minimum. A nonnegative Flipper count cannot be
   below zero.
3. **Remaining/random scan (`$9a61-$9a82`):** the scan tests nonzero minimum
   and nonzero availability before dispatch. It skips Flipper regardless of
   its availability.

The intervening special case at `$9a40-$9a60` chooses only between an
available Spiker and Tanker. The type jump table does contain the ordinary
Flipper dispatcher at `$9a9d`, but no Level 20 normal selector branch can
reach it with a zero minimum. The direct Flipper dispatcher reading
`flipper_move` is not proof of ordinary Level 20 eligibility.

`$994d` is the common actor materializer, not an alternate species selector.
Normal pending/Egg admission always passes through `$99a5`; it cannot bypass
the zero-minimum checks. Existing actor movement/re-entry state is separate
from assigning a new ordinary identity. No ROM-backed Level 20 path was found
that rerolls a non-Flipper or creates a new ordinary Flipper outside this
selector.

## 3. Complete visible-Flipper source inventory

| Source | Identity origin and supply | Movement-program selection |
|---|---|---|
| Ordinary original selection | Not selectable at Level 20. If selected on a level where the ordinary Flipper dispatcher is eligible, it is an ordinary identity from the 23-identity supply. | `$9a9d` reads the level-global `flipper_move` and passes it as initial movement PC before `$994d` materializes the actor. Level 20's resolved byte is `$24`, but this ordinary Level 20 source is not reached. |
| Latent Tanker cargo | A selected ordinary Tanker owns two Flipper cargo identities. The Tanker consumes an ordinary identity; its two cargo identities do not consume additional members of the 23-original supply. | Cargo is identified by the Tanker load/ownership state. The Tanker itself starts on the generic `$07` move-up P-code. Cargo has no active Flipper movement until release. |
| Released Tanker cargo below `$20` | On the movement/reach path, `$a06f-$a0f6` creates two Flipper actors from the Tanker's cargo after the actor passes the `$20` threshold. These are cargo identities, not ordinary originals, and consume no extra ordinary supply. | `$9b07` sees stored along below `$20`, routes the Flipper cargo type through `$9aee`, and supplies the fixed per-type initial PC `$07`. This branch bypasses `flipper_move`. |
| Cargo-related removal at or above `$20` | The common helper is also called from enemy-removal paths, including `$a32c` and `$a3b6`. It clears the source actor and enters cargo/type setup, but this branch's resulting type and identity are not established because the subsequent dispatcher uses caller X. | `$9b07` calls `$9a88`, whose type jump table is indexed by incoming X. The inspected path does not establish that X is Flipper type 0. Whether this creates a visible Flipper, whether it is cargo-owned, and whether it receives `$24` or another P-code remain unresolved. |
| Cargo actor continuing/re-entering the shared rim lifecycle | A released cargo actor continuing through the shared rim lifecycle is not a new ordinary identity. No separate cargo identity reroll through the pending selector was found. | The active actor continues its stored P-code until the shared rim handoff. This does not resolve the `$9a88` initialization branch for cargo-related removal at/above `$20`. |
| Ordinary actor reconstruction/re-entry | A live actor continuing through the shared rim lifecycle is not a new original identity. Any newly admitted pending identity again uses `$99a5`, so it cannot become a Level 20 ordinary Flipper. No separate reconstruction path that converts another ordinary type into a Flipper was found. | Existing actor P-code continues through its stored `enm_move_pc`. A newly selected ordinary Flipper would receive `flipper_move` at type dispatch, but the Level 20 selector cannot dispatch one. |
| Spiker terminal conversion to Tanker cargo | The already-counted ordinary Spiker actor is converted in place to a Tanker when the ROM terminal condition is met. It does not become an ordinary Flipper or consume a second original identity. Its Tanker cargo later yields two cargo Flippers. | Conversion branches the Spiker P-code to generic move-up entry `$07`; its cargo then follows the same depth-conditional release helper. |
| Other paths | No other ROM-backed Level 20 route assigning a new ordinary Flipper was found. Egg admission uses the ordinary selector; it is not an alternate route. | No separate Level 20 cargo-only `flipper_move` table or cargo route selecting `$24` was found. |

The ROM's visual presence of Flippers at Level 20 is established for the
below-`$20` Tanker-cargo release path, including cargo from a Spiker converted
to a Tanker. It is not evidence of ordinary Flipper selection. The separate
at/above-`$20` removal branch is not used as evidence for another Flipper
source until its dispatcher input is resolved.

## 4. Level 20 Flipper movement table and consumer

### Effective table lookup

The parameter table at `9607_5b` has opcode `$06`, level range `$01-$63`, and
16 cycle-local values. The `$06` reader at `$968f_06` computes the
cycle-local index as `((lev - 1) & $0f) + 1`. With effective Level 20 `$14`,
the index is 4; the fourth table byte is `$24`.

The independent consumer is the ordinary Flipper type dispatcher:

```text
$9a9d: load Flipper actor flags
$9aa2: load flipper_move
$9aa5: set type index to Flipper
$9af6-$9af8: pass the loaded byte as initial movement PC
$994d: store supplied movement PC in enm_move_pc
```

Thus `$24` is freshly proven from both the table-range/indexing logic and its
ordinary type-assignment consumer, not inherited from a historical report.

### `$24` semantics

The P-code bytes at `$a11b` onward are labeled by the ROM as the route that
flips twice in one direction, three times in the other, and repeats. The
sequence uses the shared `eact_0c` move-per-speed action, `eact_12` to start a
flip, `eact_14` to continue/end a flip, `eact_16` to reverse lane direction,
and `eact_1c`/conditional P-code to test the current lane's Spike predicate.
The ROM P-code comment states that movement occurs on every tick except the
ticks on which a flip starts.

Semantic pseudocode:

```text
repeat:
    advance by Flipper speed, except on a flip-start tick
    perform two lane flips in the current lane direction
    reverse lane direction
    perform three lane flips in the new lane direction
    reverse lane direction
```

The embedded `$010c` predicate is set by `eact_1c` from the current lane's
`spike_ht` and actor depth; the P-code's conditional/branch actions use that
state in the flip loop. This is a ROM predicate controlling the program, not
evidence for an additional Level 20-specific movement rule.

Lane-direction reversal is distinct from radial direction: `$0283` bit `$40`
controls whether lane indices increase or decrease, and `eact_16` toggles that
bit. The `eact_0c` action advances radial depth using the species speed; the
P-code does not hold radial depth throughout an entire flip. `eact_14`
continues the angular/segment flip, while radial movement occurs on the
program's move actions.

This `$24` program is what the ROM would assign to an ordinary Flipper through
the ordinary type dispatcher. Since that selector is unreachable for Level
20, `$24` is not the movement program of the legitimate Level 20 cargo
Flippers.

### Cargo `$07` route, initialization, and rim handoff

`$9aee` loads the per-type initial PC from `$9afd`. The Flipper type's entry
there is `$07`; Tanker cargo release resolves the cargo type to Flipper and
uses this fixed entry. `$a0fe-$a101` defines `$07` as move per speed, halt,
and loop back to the move action. It is straight move-up behavior, not the
`$24` alternating lane-flip program.

For cargo release with stored along value below `$20`, program selection occurs
through `$9aee` at release, not through ordinary Flipper type selection; the
Flippers receive `$07`. Spiker terminal conversion selects the Tanker/move-up
lifecycle for the converted actor, whose cargo later uses this same release
helper.

The helper is not uniform across its full range. At/above `$20`, `$9b07`
branches to `$9b18` and calls `$9a88` using X, rather than loading the cargo
type through `$9aee`. Although `$9a88` is the ordinary type-dispatch trampoline, the local code path
does not establish X as Flipper type 0 for this cargo-removal case. It is
therefore not safe to assert that this branch creates a Flipper, or to assign
it `$07` or `$24`. This is the remaining movement blocker.

Both programs use the shared `eact_0c` movement action. On reaching the
top-of-tube condition, `0c_at_top` hands the actor to the shared top lifecycle
by setting the P-code continuation at `$41`. The shared rim lifecycle is not a
Level 20-specific Flipper program.

### Speed input (bounded reconfirmation)

The only speed input needed to interpret the move action is also freshly
reconfirmed. `9607_67` supplies `$AF` at effective `$11` and step `$FD` (-3)
through `$19`; at effective Level 20 `$14`, three steps yield raw
`spd_flipper_lsb = $A6`. The common setup cracks that Flipper value and copies
the resulting speed to the Tanker speed fields. This report makes no broader
speed or host-translation claim.

## 5. Historical finding reconciliation

| Historical finding | Classification | Fresh result |
|---|---|---|
| Level 20 `min_flippers = 0`, `max_flippers = 4`; zero-minimum Flipper is excluded from all normal ordinary selector paths. | **CONFIRMED** | Freshly traced the single-available, minimum-satisfaction, and random remaining branches and the effective Level 20 parameter tables. |
| Level 20 effective `flipper_move` is `$24`. | **CONFIRMED** | Fresh table-range/index and ordinary dispatcher evidence establish `$24`. |
| `$24` represents a repeating two-flip/three-flip lane-direction pattern, with movement except on flip-start ticks. | **CONFIRMED** | ROM program comments and P-code consumers establish the program semantics. |
| Tanker cargo Flippers use the same `$24` route as ordinary Flippers. | **CORRECTED** | The below-`$20` cargo-release branch initializes `$07`, not `$24`. A separate at/above-`$20` dispatch branch remains unresolved, so the claim is not valid as a blanket rule. |
| Ordinary Flipper route and cargo route can share one `$24` implementation. | **REJECTED** | Ordinary Flippers receive `$24` from `flipper_move`; the established below-`$20` cargo path receives `$07`. Shared `eact_0c` and rim lifecycle do not make their below-rim programs equivalent. The alternate cargo branch remains unresolved. |
| Level 20 Flipper/Tanker raw speed is `$A6`. | **CONFIRMED** | Recomputed from effective level `$14`, the fresh speed table range/formula, and common speed setup. |
| Spiker terminal conversion produces Tanker-owned Flipper cargo rather than an ordinary Flipper. | **CONFIRMED** | The in-place conversion changes the existing Spiker actor to a Tanker; the later cargo release uses the cargo helper. |

## 6. Composition confidence and readiness

The ordinary-Flipper direct-selection uncertainty is closed. For ordinary
Level 20 originals, the selector never chooses Flipper; the established
visible Flipper source is below-`$20` Tanker cargo, including cargo released
from an in-place Spiker-to-Tanker conversion. That route is `$07`, but the
at/above-`$20` cargo-removal route remains unresolved and is not assumed to
produce Flippers.

The **whole composition status remains `PARTIALLY VERIFIED - NON-BLOCKING`**,
not `VERIFIED`: the prior investigation's exact final identity tuple and
full live random/re-entry enumeration remain outside this trace. Separately,
the unresolved cargo movement branch means the movement blocker itself is not
fully closed.

## 7. Validation, manual acceptance, and disposition

- Validation method: fresh static trace of the local disassembly, with
  independently checked table indexing and P-code consumer paths. The trace
  also exposed the at/above-`$20` cargo branch and records it as unresolved
  rather than inferring its type from a different branch.
- Automated tests: **NOT RUN / NOT APPLICABLE**; no code was changed.
- Interactive game: **NOT LAUNCHED**, per project instructions.
- Manual arcade/gameplay acceptance: **NOT CLAIMED**; this is ROM evidence,
  not a gameplay-fidelity acceptance.
- Changed files: only this required report and its paired prompt.
- No production, tests, durable project documentation, recording, profile,
  protected asset, or Git index change was made.
- No staging, commit, or push.

## Final readiness result

`ORDINARY LEVEL 20 FLIPPERS NOT DIRECTLY SELECTABLE`

`FLIPPER BLOCKERS REMAIN`

Unresolved items:

1. Establish the caller-X/type-index contract and resulting movement PC for
   Tanker cargo released by the `$9b07` at/above-`$20` branch, including
   relevant enemy-removal call paths.
2. Confirm whether that branch invokes Flipper type 0 and therefore `$24`, or
   a different type/P-code path. Do not infer this from the below-`$20`
   `$07` cargo-release path.

TEMPEST-END-FRESH-LEVEL20-FLIPPER-SELECTION-MOVEMENT-TRACE-COMPLETE

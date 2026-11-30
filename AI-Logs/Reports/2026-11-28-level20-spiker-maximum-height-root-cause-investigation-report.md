# Level 20 Spiker Maximum-Height and Retreat-Boundary Investigation

Date: 2026-11-28

Status: **READ-ONLY INVESTIGATION COMPLETE - NO PRODUCTION CHANGE**

## 1. Executive summary

The ROM Spiker lifecycle does not use C#'s `Growth > 100` threshold. Its shared
Building/retreat branch is driven by lane-Spike comparison, the deep/reverse
coordinate `$20`, the near-rim/hop coordinate `$F2`, return endpoint `$F0`, and
the generic `enemies_pending` terminal check.

The current C# lifecycle introduces an independent, Incitti/legacy-derived
growth counter threshold: after `Growth > 100`, each update may enter
`Retreating` based on a random `shouldRetreat()` result. The threshold is not
a ROM maximum-height rule. It can become the first retreat decision long before
`Height < Level.Depth - 4` reaches the C# upper boundary. With Level 20
`1.5f` speed and an `$E0` starting-Spike host height of about `28.57`, the
growth threshold is normally first enabled around host height `100-130`,
which agrees with substantially sub-rim retreat and the manual approximate
50-percent observation. This is not visually measured and is not a Level 20
height calibration.

The generic correction seam is to remove the synthetic growth-retreat branch
from normal maximum-height selection and replace it with an explicit shared
ROM-state policy: climb/grow until the near-rim condition, hop/reassign, and
separate that from pending-supply restart or Tanker conversion.

## 2. Starting Git/worktree state

- Branch: `master`
- HEAD: `35f63b70be890fbf93bb07f31a8dea2b04ab3d51`
- Upstream: `origin/master`
- Ahead/behind: `0/0`
- Index: no staged changes
- The existing Level 20 candidate is uncommitted across tracked and untracked
  files.
- Ownership: the corrected Level 20 candidate includes `Spiker.cs`,
  `Level20WaveSelection.cs`, `LevelConfiguration.cs`, `TempestGame.cs`, and
  `Level20ProductionTests.cs`, together with the earlier candidate campaign,
  presentation, and production changes.
- Existing Level 20 prompt/report artifacts and
  `Reference/arcade/MBUCOD.V05.txt` are preserved.
- Protected TEMP, UserData, Videos, GameplayRecordings, Screenshots,
  `TEMP/myNotes.md`, raw ROM contents, and ROM copies were not read or changed.

## 3. Manual follow-up evidence

**MANUAL LEVEL 20 SPIKER FOLLOW-UP RESULT**

The generic speed correction restored Level 20 climb and normal shot
destroyability. Manual follow-up found no climb farther than approximately
half the tube and left open whether the effective maximum is below half.
The approximate observation establishes that the effective maximum is
substantially too deep; it is not an exact threshold.

Arcade/MAME is expected to permit a Spiker to reach just below the rim.
Earlier accepted C# Levels 4-16 provide the near-rim control family, with
Level 15 the strongest cited Level 15 result.

**MAME-OBSERVED / MANUAL-OBSERVED:** not accepted as exact ROM coordinates.

## 4. Fixed zero-speed defect boundary

The prior zero-speed defect is bounded and fixed by the Level 20 `$D0` resolver:

- Raw `$D0` cracks to signed 8.8 `$FE80`, magnitude `1.5`.
- C# uses `1.5f` as a PROJECT TRANSLATION.
- `Spiker` constructor now rejects nonpositive/nonfinite active movement.

This changed the stationary deep-end defect but does not establish that C# now
implements the ROM maximum-height and hop lifecycle. The remaining root-cause
question is a separate state-transition and boundary defect.

## 5. ROM Spiker lifecycle

The shared ROM lifecycle is encoded in the Spiker P-code entry:

```text
$A0F7: 0C   move by type-specific speed
$A0F8: 0E   grow Spike, reverse, or convert
$A0F9: 1A   branch if converted
$A0FA: 06   branch to $07
$A0FB: 00   done
$A0FC: 06   branch
$A0FD: FF   loop to Spiker entry
```

Faithful P-code pseudocode:

```text
spiker_update(slot):
    move enemy_along by cracked Spiker signed-8.8 speed
    spike_height = spike_ht[current_lane]
    if spike_height == 0:
        spike_height = $F1
    if enemy_along < spike_height:
        spike_height = enemy_along
        mark lane Spike as grown

    if enemy_along < $20:
        set reverse direction
        force enemy_along = $20
        return

    if enemy_along >= $F2:
        select shortest/deepest acceptable Spike lane
        move Spiker to selected lane
        set enemy_along = $F0
        if enemies_pending != 0:
            continue as Spiker
        else:
            in-place convert same enemy slot to Flipper-carrying Tanker
```

This is ROM-BACKED.

## 6. ROM maximum-height decision

The exact near-rim/hop branch is:

```text
cmp #$F2
bcc no_hop
spiker_hop
enemy_along = $F0
```

The decision compares the Spiker slot's high-byte `enemy_along` with `$F2`.
`$F2` is therefore the ROM near-rim threshold used before hop. `$F0` is the
return/hop position. The deep reversal branch uses `$20`:

```text
cmp #$20
bcs check_near_rim
set reverse
enemy_along = $20
```

Equality behavior is determined by 6502 unsigned/branch semantics:

- `enemy_along < $20` reverses and clamps to `$20`.
- `enemy_along >= $F2` hops and returns to `$F0`.
- `$F2` itself satisfies the hop branch.

The rule is state-dependent: pending supply permits continued Spiker P-code;
zero pending instead converts the same slot.

## 7. ROM coordinate domain

The ROM uses signed/fixed-point `enemy_along` and `enemy_along_lsb` for
simulation. `spike_ht[lane]` uses the same lane-depth domain, not C# actor
height.

Relevant ROM coordinates:

- `$F0`: rim/return along value.
- `$F2`: near-rim Spiker hop threshold.
- `$20`: deep/reverse clamp.
- `$F1`: seed value for a lane Spike when `spike_ht` is zero.
- `$CC`: shortest-Spike admission heuristic in the ordinary selector.

The exact C# translation of `$F2` remains a named project mapping issue. C#
currently uses `Level.Depth - 4` as a close-up host boundary; it is a
conservative translation, not a measured ROM arithmetic claim.

## 8. Spike-tip versus Spiker-position distinction

**PROVEN ROM separation:**

- `enemy_along` represents Spiker position.
- `spike_ht[lane]` represents the persistent lane-Spike tip.
- `eact_0e` compares both and lowers the Spike tip toward `enemy_along` while
  climbing; it does not use the Spike tip as an unconditional actor maximum.
- The actor is also reversed/hopped independently of the lane-Spike value.
- The visually observed green/white Spiker represents `enemy_along` position;
  the green Spike line represents `spike_ht`.

**Current C#:**

- `Spiker.Height` is the actor/simulation height.
- `Spike.Height` is lane-tip height.
- C# growth updates only when `Spiker.Height > Spike.Height`.
- C# then sets `spike.Height = Spiker.Height - 4`.
- C# rendering uses `Spiker.Height` directly in `ProjectEnemyDepth`.
- C# rendering draws the lane Spike from the far web to
  `Position + Depth - Spike.Height`.

Therefore the observed ceiling is not currently explained by a renderer-only
Spiker-position mapping. The live code maps simulation height consistently to
same-depth entity projection. It is a simulation/state-transition defect unless
future evidence identifies a projection discrepancy.

## 9. All height/depth inputs

| State/input | ROM raw/source | Level 15 | Level 20 | Meaning |
|---|---:|---:|---:|---|
| Starting lane Spike | `wave_spikeht` | `$A0` | `$E0` | Initializes all lane tips |
| Starting Spike C# host | `(F0-raw)*Depth/224` | ~85.71 | ~28.57 | Project translation |
| Spiker actor coordinate | `enemy_along` | shared | shared | Actor position |
| Lane Spike coordinate | `spike_ht[lane]` | shared lane state | shared lane state | Tip position |
| Deep reverse | `$20` | fixed | fixed | Retreat/reverse clamp |
| Near-rim hop | `$F2` | fixed | fixed | Maximum/hop threshold |
| Return position | `$F0` | fixed | fixed | Hop/return coordinate |
| Growth seed | `$F1` | fixed | fixed | Zero-lane Spike seed |
| Spiker speed | raw speed row | D0 | D0 | 1.5 fixed-point magnitude |
| C# Spiker speed | project translation | accepted/synthetic levels vary | 1.5 | Traversal speed |
| C# synthetic retreat | `Growth > 100` | shared | shared | No ROM-backed height rule |
| Pending supply | `enemies_pending` | pending policy in C# | pending policy currently omitted | Restart vs conversion |

The `enemy_along` coordinate controls Spiker position, while `spike_ht` controls
the tip and does not itself prove the actor maximum.

## 10. Current C# Spiker lifecycle

`Spiker.Update` implements:

1. Constructor positive-speed invariant.
2. `Initializing` to `Building`.
3. Add `Speed` to actor `Height`.
4. Create or update a lane `Spike`.
5. Add `Speed` to `Growth` only after the actor exceeds the lane tip.
6. Enter `Retreating` if `Growth > 100 && shouldRetreat()` succeeds.
7. Enter `Retreating` at `Height >= Level.Depth - 4`.
8. In retreat, subtract `Speed * .90f`.
9. At zero, enter `ReturnedToReserve`.

There is no ROM lane-hop, shortest-Spike selection, `$20`/`$F2` coordinate
policy, or generic pending-supply hop branch in `Spiker.Update`.

## 11. Current C# maximum/retreat decision

The only explicit maximum branches are:

- `Growth > 100 && shouldRetreat()`
- `Height < Level.Depth - 4`

The first is synthetic, random, and can end the climb before the second.
`shouldRetreat()` is supplied by `TempestGame` as
`random.NextDouble() * 120 > 88`, approximately a 26.7 percent chance once
the Growth threshold is active.

It can therefore produce a low-to-mid tube maximum even though Level 20
`Speed = 1.5f` remains positive. The test suite does not need to increase
movement speed to expose or fix this.

## 12. First divergent decision

For a Level 15 Spiker and a Level 20 Spiker at the same conceptual lifecycle:

1. Both add positive `Speed` to `Height`.
2. Both update the lane Spike only after crossing the lane-tip height.
3. Both increment C# `Growth`.
4. Level 15 and 20 differ in starting Spike height and accepted/project speed.
5. Both reach C# `Growth > 100` and become eligible for randomized retreat.

The first Level 20-only divergence is not a special Level 20 actor. It is that
Level 20 combines the low `$E0` starting tip, `1.5f` speed, and the shared
synthetic threshold. Growth reaches 100 later in absolute actor height after
the lane tip at ~28.57, and then has a random retreat roll on each update.
The ROM has no `Growth` threshold at that point.

The Level 20 effective maximum is therefore a stochastic C# growth-threshold
result unless the random check remains false; it is not a ROM `$F2` maximum.

## 13. Accepted Levels 4-16 matrix

| Level | Starting Spike raw | C# initial host Spike | Spiker C# seam | Near-rim evidence |
|---|---:|---:|---|---|
| 4 | $E0 | 28.57 | generic formula/project | accepted ordinary early production behavior |
| 5 | $D8 | 44.44 | generic formula/project | admission/lifecycle reports |
| 6 | $D4 | 51.43 | generic formula/project | admission/lifecycle reports |
| 7 | $D0 | 57.14 | accepted 7 override/calibration | manually calibrated behavior |
| 8 | $C8 | 71.43 | generic formula/project | production coverage |
| 9 | $C0 | 85.71 | accepted 2.0 project value | projectile/Spiker report coverage |
| 10 | $B8 | 100 | generic formula/project | not as strongly documented |
| 11 | $B0 | 114.29 | Level 11 derived policy | terminal lifecycle accepted |
| 12 | $A8 | 128.57 | Level 12 ROM policy | production coverage |
| 13 | $A0 | 142.86 | Level 13 ROM policy | production coverage |
| 14 | $A0 | 142.86 | Level 14 ROM policy | production coverage |
| 15 | $A0 | 142.86 | project 15 direct baseline and accepted lifecycle | near-rim manual acceptance/control |
| 16 | $A8 | 128.57 | Level 16 ROM policy | terminal/lifecycle coverage |

The matrix is not a claim that host speeds match ROM values. Most earlier
values remain project translations/calibrations. The shared synthetic
`Growth > 100` rule is capable of affecting the whole family unless its
shouldRetreat roll remains false or the upper boundary is reached first.

## 14. Level 15 control behavior

Level 15 has starting Spike raw `$A0`, host ~85.71 (for its direct candidate).
It has the shared C# climb/growth/retreat lifecycle and a separately accepted
near-rim presentation/play result.

Level 15's current focused test uses `shouldRetreat: static () => false` and
therefore does not verify that the synthetic random retreat branch cannot fire
during a normal Level 15 climb. The soak test observes broad movement but does
not assert maximum height. Manual acceptance establishes observed near-rim
behavior; it does not turn C#'s Growth threshold into a ROM rule.

## 15. Level 20 comparison

Level 20 differs from Level 15 in:

- Starting Spike: `$E0` / ~28.57 vs `$A0` / ~85.71.
- Active Spiker speed: corrected `1.5f` vs Level 15's different project
  baseline/calibration.
- Starting lanes: all 16 Level 20 lanes are initialized by `$E0`.
- Pending-supply restart policy: Level 20 is not included in the existing
  restart gate.

The lower starting Spike does not immediately satisfy/force retreat. It
delays dynamic-growth comparison and makes the lane Growth threshold become
reachable at a lower actor height; the low actor speed changes the number of
updates rather than the synthetic threshold. The first proven root cause is
the Growth threshold/random retreat, not starting Spike height alone.

## 16. Starting-Spike interaction

All 16 Level 20 lanes start with ~28.571 host height. C# behavior:

- A lane tip exists on every lane.
- The Spiker starts at height zero.
- Its first climb can be below the lane tip and does not increment Growth.
- Once `Height > Spike.Height`, C# grows the tip to `Height - 4` and increments
  Growth.
- If every lane is at the same starting height, all 16 initially tie.

There is no immediate threshold satisfaction or random retreat caused solely
by the starting Spike. It only alters when `Height > Spike.Height` and
`Growth` begins. Starting height is neither a maximum-height nor actor-height
maximum.

## 17. All-lanes-initialized effect

Level 20 initializes the same starting tip on all lanes. C# does not perform
lane reassignment or shortest-Spike selection. The Egg hatch lane determines
the Spiker lane, and the selected lane remains fixed unless a separate shared
system changes it.

ROM initialization also gives every lane a starting tip, but `spiker_hop`
uses a shortest-Spike scan at the `$F2` boundary. C# has no equivalent
Spiker hop. This is a separate lifecycle gap, but it does not explain the
first low maximum because C# can still retreat before Growth 100 or at the
upper host boundary.

## 18. One/two-Spiker behavior

C# allows 1-2 active Level 20 Spikers and uses independent actor objects.
Each actor has independent `Height`, `Growth`, state, and lane tip. No shared
Spiker maximum or mutual retreat rule exists.

ROM `spiker_hop` selects one of 16 lanes and can change lane near rim.
C# does not reassign the lane, but independent two-Spiker cases still share
lane-tip objects and can interfere through those lane heights.

Two actors on separate lanes follow the same local threshold. Two actors on
one or tied lanes can both update that lane state, but C# applies no
shared shortest-lane policy.

## 19. Shortest-Spike lane policy

The ROM policy exists in `spiker_hop`: it scans 16 lanes, substitutes
`$FF` for zero-height lanes, and chooses the smallest/tied candidate before
moving the Spiker to that lane.

The current C# Level 20 selector:

- initializes all lanes;
- admits 1-2 Spikers;
- hatches on a selected egg lane;
- does not run `spiker_hop`;
- does not scan the shortest Spike at near-rim;
- does not change lane after return.

This is a missing ROM translation and should remain in the generic correction
plan, but it is not the cause of the first premature randomized retreat.

## 20. Coordinate-conversion audit

Valid C# host conversions found:

- Starting Spike: `(0xF0 - raw) * Level.Depth / 224`.
- Fixed-speed depth translation: named project constants.
- Actor position: direct C# height/rim projection.

Invalid/mixed comparisons:

- C# directly compares host `Spiker.Height` to host `Spike.Height`.
- C# uses host `Growth = 100` but there is no ROM coordinate or fixed growth
  unit corresponding to 100.
- C# uses `Level.Depth - 4` as a near-rim cutoff; it is a host/translation
  boundary, not the ROM `$F2` comparison.
- C# does not use an ROM high-byte fixed-point coordinate for a climb/reversal.

No conversion valid for drawing should be reused as a new simulation maximum
without a named projection/seam. The correction should keep simulation in
host depth and define the near-rim threshold explicitly.

## 21. Speed-independence result

The corrected `1.5f` speed is positive and currently changes traversal time.
It does not directly explain the synthetic first-growth retreat because
`Growth > 100` is a cumulative-height threshold independent of the ROM
step.

With `1.5f` and no other state, C# can remain in Building and reach
`Level.Depth - 4` in roughly `396 / 1.5 ~= 264` active updates. The
random Growth branch can intervene earlier. Discrete step overshoot is not
the first cause.

The 1.5 host speed is therefore **fixed and not recalibrated** for this
correction. The remaining correction is state policy and maximum boundary.

## 22. Pending-supply/terminal result

Level 20's pending-supply restart gate is absent from `UpdateSpikers`.
After a current C# Spiker reaches `ReturnedToReserve`, Level 20 falls through
to removal and `ReturnOriginalToReserve` unless a different level-specific
conversion is triggered. It does not preserve the live identity as a
continuing Spiker while generic pending supply remains.

This is consistent with a repeated return/re-hatch mismatch but is separate
from maximum-height selection. The ROM near-rim behavior first performs
lane-hop and pending-supply test; with pending supply the actor remains
live, and with zero pending it converts in place. Level 15 uses a separate
accepted terminal-correction baseline, not this Level 20 behavior.

Terminal conversion must remain shared and is not to be changed in this
read-only investigation.

## 23. Rendering audit

`VectorRenderer.DrawSpikers` reads `Spiker.Height`, projects it through
`ProjectEnemyDepth`, and projects the lane midpoint. `DrawSpikes` separately
uses `Spike.Height`.

No entity center, scale, or lane lookup adds an independent maximum-height
cap. There is no evidence that the approximate 50-percent ceiling is
projection-only.

The defect is simulation/state-transition until a future rendering-only
experiment establishes otherwise.

## 24. Ordinary-combat preservation

Positive-height Spikers remain hittable through `Spiker.IsHitBy`:

```text
shot.EdgeIndex == spiker.EdgeIndex && shot.Height < spiker.Height
```

No collision change is required for higher maximum height. The ROM/projectile
relation remains projectile `2.0` vs Spiker `1.5` ROM magnitude and C#
shot `3.0` vs Spiker `1.5f`.

Super Zapper, shot accounting, and completion remain separate from this
maximum-height correction.

## 25. Current test gap

`PositiveSpikerMovementGrowsClimbsRetreatsAndRemainsShootable` verifies:

- positive height;
- positive lane Spike growth;
- retreat to returned;
- later height zero;
- ordinary shot hit;
- not maximum reach.

It loops only until either Building is left or 400 ticks. It passes even if
random retreat occurred at a low intermediate height. It does not assert
a specific ROM-derived near-rim threshold.

It also uses no deterministic near-rim oracle and does not test the lane-hop
or shortest-Spike policy.

## 26. Stronger test oracle

Add a deterministic max-reach test where `shouldRetreat` remains false and
the actor/lane begin in a valid Level 20 state:

```text
advance Building until the maximum policy
assert Height reaches the named ROM-derived host threshold
assert threshold is substantially above 50 percent of Level20.Depth
assert Spike tip and Spiker actor remain distinct
assert next state is Retreating/Hop under the shared policy
```

The exact expected host threshold should come from the project's shared ROM
near-rim mapping, not a visual percentage.

Additional permanent coverage:

- Level 20 max;
- Level 15 control max;
- zero/nonzero starting lane;
- all-lanes initialized;
- one/two Spikers;
- independent lanes;
- deterministic tie/lane-hop policy;
- climb/growth/retreat/return/restart;
- ordinary shot hit at high and low heights;
- terminal conversion unchanged.

## 27. Generic correction recommendation

The smallest shared correction is:

1. Remove `Growth > 100` from normal maximum-height and retreat decisions.
2. Preserve `Growth` only for legacy firing or remove it if firing becomes
   independently shared; do not let it control maximum climb.
3. Define a shared Spiker maximum policy using a ROM-derived named near-rim
   boundary and the existing host-depth translation seam.
4. When the near-rim policy is reached, enter hop/retreat state rather than
   randomized retreat.
5. Implement shortest-Spike lane selection separately from actor maximum.
6. Preserve pending-supply restart and terminal Tanker conversion as separate
   state transitions.
7. Add Level 20 data only through `LevelConfiguration`/the existing Level 20
   wave policy.

No Level 20 `Spiker.Update` branch is required or recommended.

## 28. Invariant/test plan

- Maximum-height reach: every eligible active Spiker reaches the named
  ROM-derived host near-rim threshold before normal hop/retreat.
- Level 15 control: retained near-rim behavior, explicitly tied to the same
  policy.
- Starting Spike zero: existing zero-lane path remains valid.
- Starting Spike nonzero: `$E0` and Level 15 `$A0` initial tips do not cap actor
  height.
- All lanes: tie handling is deterministic.
- One/two Spikers: actor heights and lane states remain independent.
- Lane hop: shortest/lowest Spike lane policy is deterministic and generic.
- Lifecycle: climb, grow, max/hop, retreat, return, restart, convert.
- Combat: shot destruction and projectile lead remain valid at high height.
- Completion: no unresolved identity/cargo is waived.
- Rendering: Spiker and Spike-tip coordinates remain visually/host separable.

## 29. Manual acceptance plan

Future Level 20 handoff should establish:

- Spikers climb from the deep end to just below the rim.
- The maximum resembles MAME rather than a visible halfway stop.
- Starting Spikes grow and interact normally.
- Ordinary shots destroy Spikers throughout the climb.
- Spiker projectiles visibly pull ahead.
- Retiring Spikers hop/repeat/convert naturally rather than returning by a
  synthetic shallow random trigger.
- One- and two-Spiker situations remain completable.
- Level 20 presentation and unrelated species remain unchanged.

No timing measurement or frame count is required.

## 30. Bounded implementation recommendation

1. **Proven root cause:** C# `Growth > 100 && shouldRetreat()` is a random
   synthetic retreat trigger. It has no ROM maximum-height authority.
2. **ROM behavior:** fixed `$20` deep reversal, `$F2` near-rim hop, `$F0`
   return coordinate, shortest-Spike lane selection, and pending-supply
   in-place terminal conversion.
3. **C# divergence:** synthetic Growth threshold/random retreat replaces the
   ROM maximum policy; C# lacks lane hop/shortest-Spike policy and omits
   Level 20 pending-supply restart.
4. **Correction seam:** shared `Spiker` lifecycle plus a data/configured
   near-rim policy.
5. **Level 20 translation:** preserve `$D0`/1.5/1.5f, `$E0`/28.571428 host
   start tip, and 16-lane/1-2 supply.
6. **Protection:** Level 15 and Levels 4-16 preserve accepted values unless a
   testable shared defect applies.
7. **Tests:** replace low-height retreat oracle with ROM-derived maximum and
   control/lane/pending-combat invariants.
8. **Validation:** focused tests then bounded full suite/build as authorized.
9. **Manual acceptance:** direct or natural Level 20 handoff only after
   automated invariants pass.

## 31. Evidence classifications

- **ROM-BACKED:** eact_0e, `$20`, `$F2`, `$F0`, lane Spike growth,
  shortest-Spike hop, pending supply, and Tanker conversion.
- **MAME-OBSERVED:** Level 20 positive climb and near-rim arcade/MAME expectation
  for eligible Spikers.
- **EXISTING ACCEPTED PROJECT BEHAVIOR:** Level 15 near-rim result and earlier
  Level 4-16 lifecycle/calibration reports.
- **PROJECT TRANSLATION:** C# `1.5f`, host depth mapping, `Level.Depth - 4`,
  starting-Spike inversion, and terminal ledger mapping.
- **DEVELOPMENT-ONLY:** synthetic/random test scenarios and state placement.
- **REFERENCE-DERIVED:** the existing C# `Growth > 100`/random retreat logic
  and `Height - 4` Spike mapping, historically from Incitti comparison.
- **UNRESOLVED:** exact host unit mapping for ROM `$F2` until a shared
  ROM-to-C# boundary seam is approved.

## 32. Remaining uncertainties

- Exact host threshold selected for the ROM `$F2` boundary.
- Whether any accepted earlier Level 4-16 random retreat is historically
  accidental or manually tolerated.
- Whether the existing 26.7 percent retreat chance is deterministic enough to
  explain every observed Level 20 ceiling or whether multiple actors mask
  individual paths.
- Exact ROM lane-hop cadence relative to C# `RunOneStep`.
- Exact C# Lane20 pending-supply restart policy beyond the missing gate.

These uncertainties do not block the root-cause finding.

## 33. READY FOR BOUNDED GENERIC SPIKER MAXIMUM-HEIGHT CORRECTION

The exact ROM maximum/retreat semantics are sufficiently established,
the current Level 20 divergence is proven as the synthetic Growth/random
retreat branch, and a generic shared correction is possible. The remaining
named coordinate translation is bounded and does not require Level 20-only
actor code or visual fitting.

## 34. Exact blockers

None for this bounded correction investigation.

## 35. Files/resources inspected

- `AI-Logs/Reports/2026-11-28-level20-spiker-speed-destroyability-root-cause-investigation-report.md`
- `AI-Logs/Reports/2026-11-28-level20-generic-spiker-correction-report.md`
- `AI-Logs/Reports/2026-11-26-level20-rom-configuration-readonly-investigation-report.md`
- `AI-Logs/Reports/2026-11-26-level20-bounded-production-implementation-report.md`
- `AI-Logs/Reports/2026-11-24-level15-terminal-spiker-readonly-report.md`
- `AI-Logs/Reports/2026-11-10-level7-spiker-repeated-cycle-firing-investigation-report.md`
- `AI-Logs/Reports/2026-11-23-level11-terminal-spiker-test-resolution-report.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- `.github/copilot-instructions.md`
- `src/Tempest.Game/Gameplay/Spiker.cs`
- `src/Tempest.Game/Gameplay/Spike.cs`
- `src/Tempest.Game/TempestGame.cs`
- `src/Tempest.Game/Levels/Level.cs`
- `src/Tempest.Game/Levels/LevelConfiguration.cs`
- `src/Tempest.Game/Levels/Level20WaveSelection.cs`
- `src/Tempest.Game/Levels/ActiveSpikerSpeedResolver.cs`
- `src/Tempest.Game/Rendering/VectorRenderer.cs`
- `tests/Tempest.Game.Tests/Level20ProductionTests.cs`
- `tests/Tempest.Game.Tests/Level15TubeCandidateTests.cs`
- `tests/Tempest.Game.Tests/Level15TerminalSpikerTests.cs`
- `tests/Tempest.Game.Tests/Level15ProductionSoakTests.cs`
- `Reference/arcade/Tempest Rom Source code.md`

## 36. Commands/calculations run

- Captured branch, HEAD, upstream, staged/tracked/untracked worktree state.
- Reviewed candidate tracked diffs and untracked Level 20 artifacts.
- Traced the ROM `eact_0e`, `$20`, `$F2`, `$F0`, `spiker_hop`, and
  `enemies_pending` branches.
- Calculated Level 20 starting host Spike: `(240 - 224) * 400 / 224 ~= 28.571428`.
- Calculated Level 15 starting host Spike: `(240 - 160) * 400 / 224 ~= 85.714286`.
- Calculated the synthetic Growth threshold's first enabling range under
  `1.5f`: actor height roughly `100-130` with the Level 20 starting tip.
- Calculated nominal host full climb: `Level.Depth -4` about 396 / 1.5,
  roughly 264 active updates, absent an earlier branch.
- No game launch, build, test run, recording inspection, screenshot/video
  inspection, raw ROM enumeration, or private scratchpad access was performed.

## 37. Production changed

No.

## 38. Tests changed

No.

## 39. Durable docs changed

No.

## 40. Stage/commit/push

None.

## 41. Level 21+ untouched

Yes.

## 42. Recommended next step

Authorize a separate bounded generic maximum-height correction that replaces
the synthetic Growth/random retreat decision with the ROM `$F2`/`$20` policy,
wires pending-supply and shortest-lane behavior generically, and adds a strong
near-rim regression oracle.

# Seed 220 Open-Rim Defense Exception Investigation

## A. Investigation summary

- Status: **ROOT CAUSE ESTABLISHED**.
- Task class: read-only controller investigation. The interactive game was not
  launched.
- Active baseline: `master` at
  `74381e745c9011a3d39567b91a55125b62b3fa32`, with the existing tracked and
  untracked worktree contents preserved. The relevant active controller source
  was the uncommitted `AdaptiveOffensivePlayer` implementation.
- Reproduction configuration: seed 220, Level 1 start, three lives, normal
  damage, normal bonus lives, invincibility disabled, natural bounded campaign
  progression, and the current `VisibleAdaptivePlayerController`.
- A session-only diagnostic project referenced the active production project,
  ran under Release, and used a 180-second process timeout. It stopped at the
  first exception.
- Reproduction result: **REPRODUCED** once the exception-catching state capture
  was active.
- Exact exception:

```text
System.InvalidOperationException:
Adaptive Test Player attempted a non-adjacent lane transition.
```

Stack:

```text
AdaptiveOffensivePlayerPolicy.MoveOneLaneTo
AdaptiveOffensivePlayerPolicy.TryContinueOpenRimDefenseManeuver
AdaptiveOffensivePlayerPolicy.TryGetDefensiveInput
AdaptiveOffensivePlayerPolicy.GetInput
VisibleAdaptivePlayerController.Step
```

## B. Failure state

- Displayed level: **91**.
- Global simulation tick: **133529**.
- Level-relative tick: **721**.
- State: `Playing`.
- Tube: open, 15 playable lanes; the active definition comment is
  `Level 11 - Rev 2 open shape 8`.
- Actual Blaster lane: **11**.
- Actual lane position: `1.1105008E-05` (at the low-position side of lane 11).
- Requested destination: **8**.
- Legally adjacent to lane 11: **no**.
- Active controller target at the exception: **none**.
- Active defensive maneuver: route `[9, 8, 7]`, `NextRouteIndex = 1`.
- Route creation starting lane: **10**.
- Route destination: **7**.
- Expected next movement before the interruption: lane **9 -> 8**.
- `TryContinueOpenRimDefenseManeuver` advanced the index to 2 before
  `MoveOneLaneTo` rejected lane 8. That mutation is not the initiating defect;
  the route was already inconsistent with lane 11.
- Previous executed input, at tick 133528: fire, with no movement.
- No endpoint-adjacency ambiguity was involved.

## C. Decision timeline

The 30–60 update capture was bounded to the final 65 successful decisions.
The decisive sequence was:

| Tick | Blaster transition | Active open-rim route | Decision |
|---:|---|---|---|
| 133524 | 11 -> 10 | none | Prior Flipper offensive maneuver ended. |
| 133525 | 10 -> 9 | `[9,8,7]`, index 1 after movement | `TryGetOpenTubeRimDefensiveInput` created the open-rim route from lane 10 and executed its first step to 9. |
| 133526 | 9 -> 10 | still `[9,8,7]`, index 1 | `TryGetRimFlipperOffensiveInput` created a new rim-Flipper offense with route `[10,11]` and moved to 10. This is the first route-state divergence. |
| 133527 | 10 -> 11 | still `[9,8,7]`, index 1 | The offensive rim-Flipper maneuver continued to 11. |
| 133528 | 11 -> 11 | still `[9,8,7]`, index 1 | The offensive maneuver fired from lane 11. |
| 133529 | no execution | stale route still `[9,8,7]`, index 1 | The offensive maneuver cleared/ended, open-rim continuation requested route lane 8 from actual lane 11, and the guard threw. |

The first violated invariant was therefore at the end of tick 133526:
the remaining defensive route expected the Blaster to resume from lane 9,
but the Blaster actually occupied lane 10.

### Override contribution

Observed decision-state facts:

- At ticks 133526–133528, the ordinary-survival evaluator did report a
  validated action.
- Its proposed next lanes were respectively 9, 10, and 10. They were not the
  lanes that caused the stale route. The final lane-changing proposal at
  133526 came from the offensive rim-Flipper maneuver (`9 -> 10`).
- The recent `SelectExecutableOrdinaryInput` integration deliberately exempted
  active specialized rim-Flipper maneuvers and active open-rim defense
  maneuvers, so it preserved the offensive proposal rather than replacing it.

Classification:

- The validated ordinary-action and proactive escape-window mechanisms were
  **not the movement source** in this failure.
- They did not override the defense route with a different survival action.
- Their new selector therefore did not create the competing maneuver, but it
  also did not repair or invalidate the independent stale route.
- The original active-source lifecycle bug is that a newly selected
  rim-Flipper offensive maneuver can take movement ownership while
  `ActiveOpenRimDefenseManeuver` remains active.

## D. Root cause

**Confirmed category: stale route after another controller action changed the
Blaster lane.**

`TryGetDefensiveInput` checks `TryGetRimFlipperOffensiveInput` before
`TryContinueOpenRimDefenseManeuver`. At tick 133526, the offensive helper
created and executed a rim-Flipper movement plan but did not clear the active
open-rim defense route. The two movement systems then coexisted with
incompatible starting-lane assumptions:

- defensive route: at lane 9, next lane 8;
- offensive maneuver: lane 9 -> 10 -> 11.

When the offensive maneuver ended, the old defense route resumed as if no
intervening movement had happened. `MoveOneLaneTo` correctly detected the
resulting non-adjacent `11 -> 8` request.

The route index was correct at 1 until the exception. Open-tube endpoint
handling, route construction, and ordinary/proactive movement substitution
were not the cause.

This is a controller lifecycle invariant violation, not a production gameplay,
collision, level-geometry, RNG, or endpoint defect.

## E. Recommended correction

Do not remove or suppress the `MoveOneLaneTo` exception.

The smallest justified implementation is:

- when `TryGetRimFlipperOffensiveInput` commits to executing a
  rim-Flipper offensive maneuver, invalidate any active
  `ActiveOpenRimDefenseManeuver`;
- apply that cancellation to both a newly planned offensive maneuver and a
  continued offensive maneuver that owns a movement input.

This restores the invariant that only one route/movement owner is active. It
preserves the controller's chosen aggressive rim-Flipper offense, prevents a
stale defense route from resuming later, and does not change ordinary target
ranking or introduce a new movement architecture.

Option evaluation:

1. **Cancel defense route on offensive takeover (recommended):** restores the
   ownership invariant at the first conflicting transition; preserves offense;
   no expected replan loop because the obsolete route is not resumed.
2. **Cancel/reject on route adjacency revalidation before continuation:**
   safely fails closed and would stop this throw, but only detects the defect
   after three unrelated updates. It is useful hardening, not a replacement
   for correcting takeover lifecycle.
3. **Recalculate the defense route from the actual lane:** preserves defensive
   intent but can reverse or interrupt an intentionally committed offense and
   can invite repeated replanning.
4. **Change route-index advancement:** not justified; index 1 correctly
   represented the unexecuted next step.
5. **Change open-tube endpoint handling:** not justified; the requested lanes
   were not an endpoint case.

## F. Regression safeguards

The future implementation should add focused tests for:

1. Seed 220 from Level 1 reaches and passes global tick 133529 without a
   controller exception and retains natural progression/RNG continuity.
2. An active open-rim route is canceled when a rim-Flipper offensive
   maneuver takes movement ownership.
3. Route interruption cannot leave the prior route available for later
   continuation.
4. Route index advances only for an executed route step.
5. Open-tube endpoint movement remains legal and unchanged.
6. A validated ordinary-action movement override, if an active route is
   overridden, cancels the replaced route.
7. A proactive escape-window movement has the same route-cancellation
   invariant.
8. Existing valid rim-Flipper defense continues to use complete bounded
   routes.
9. No invalid non-adjacent movement reaches or is suppressed by
   `MoveOneLaneTo`.
10. After cancellation, normal offensive target selection resumes without
    persistent defensive camping.

No broad regression suite was run for this read-only investigation.

## G. Repository disposition

- No production gameplay or adaptive-controller source was changed.
- No tests were changed.
- Existing unrelated tracked and untracked work was preserved.
- No file was staged.
- No commit or push was performed.
- The only repository additions for this task are the paired prompt and this
  report under `AI-Logs`.
- The stress test was not resumed and no interactive game was launched.
- Manual gameplay acceptance is not requested because no implementation was
  authorized.

## Manual handoff

Neal should review the confirmed maneuver-ownership conflict and authorize a
separate candidate correction. No gameplay change should be made as part of
this investigation.

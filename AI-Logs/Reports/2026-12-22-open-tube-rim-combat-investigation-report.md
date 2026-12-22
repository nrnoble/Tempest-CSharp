# Open-Tube Rim-Combat Decisions Investigation

## Executive Summary

Recorded Neal's manual acceptance of the existing development-only visible
Test Player through Level 48 and investigated rim-Flipper decisions only on
open, non-enclosed tubes. The controller remains unchanged.

The controller already predicts Flipper transitions and can issue a real shot
while moving. However, its immediate rim defense is narrower than its ordinary
offense planner: it checks only an immediately adjacent lane, always prefers a
safe move over holding/firing in place, and reserves both endpoints of an
active rim flip throughout the transition. Production collision rules instead
allow a Blaster to move into a pivot lane and leave before pivot completion.

That conservative-policy gap could explain some endpoint retreat, but the
supplied observation does not establish a specific unnecessary retreat or
unnecessary Super Zapper. No enclosed-tube defect is asserted.

## Starting State

- Branch/upstream: `master` / `origin/master`.
- Starting HEAD: `04d7c2b3cd04d1a5fc4f775fc1c03288e49564c3`.
- The worktree was materially dirty before this task, including the controller,
  tests, and both durable documents. Existing tracked and untracked work was
  preserved.
- No stage, commit, push, stash, reset, worktree, interactive launch, image,
  recording, screenshot, ROM-binary, or video inspection occurred.
- Scope: read-only controller/production investigation plus required
  documentation. No production or controller implementation changed.

## Accepted Levels 1-48 Baseline

**MANUAL ACCEPTANCE: PASS — DEVELOPMENT-ONLY TEST PLAYER.**

Neal completed Levels 33-48 and then Levels 1-48 without losing a life. Both
campaigns were considered nearly perfect. The accepted baseline includes
predictive Flipper targeting, Tanker targeting, precise Fuseball targeting,
Fuseball rim-occupancy safety, global Spiker firing, ascending-only Spiker
targeting, Pulsar timing/avoidance, Tanker-released Pulsar anticipation,
complete-route planning, decisive movement, projectile-aware firing, rim
defense, and emergency Super Zapper use.

This is not production gameplay acceptance or arcade-fidelity proof. It freezes
the current controller as the Test Player regression reference.

## Open-Tube Scope and Geometry

The investigation was restricted to the canonical open shapes and their
later repetitions through Level 48: shapes used by Levels 8-11, 14-15,
24-27, 30-31, 40-43, and 46-47. Open definitions have playable indices
`0..14`; index 15 is not a playable lane and endpoints do not wrap.
Enclosed tubes were not investigated as suspected problem cases.

`Level.TryGetAdjacentLane` enforces the endpoint boundary. `BuildRouteOptions`
does not wrap an open route, so ordinary offensive plans respect that
topology.

## Relevant Controller Paths

- `AdaptiveOffensiveSnapshot.Capture`
- `AdaptiveOffensivePlayerPolicy.GetInput`
- `AdaptiveOffensivePlayerPolicy.TryGetDefensiveInput`
- `TryGetSafeAdjacentLane`
- `CanInterceptRimFlipper`
- `EstimateRimCollisionTick`
- `ShouldFireDuringMovement`
- `IsLaneSafeAtTick`
- `TryPlanManeuver`, `BuildRouteOptions`, and `IsRouteSafe`
- `Flipper.PredictTrajectory` and `Flipper.IsHitBy`
- `Flipper.CompletePivot`
- `TempestGame.UpdatePlayer`, `UpdatePlayerShots`, and
  `CheckFlippersAgainstPlayer`

## Rim-Flipper Shooting During a Transition

**CONFIRMED IMPLEMENTATION FACT:** The snapshot captures a production movement
trajectory for every Flipper without consuming gameplay RNG or mutating the
live actor. `CanInterceptRimFlipper` uses that trajectory, predicted collision
time, player-shot travel, the current player lane, the source lane, and the
destination lane while `Flipping`.

**CONFIRMED PRODUCTION FACT:** `Flipper.IsHitBy` makes an actively flipping
Flipper shootable from either source or destination lane when the shot is
inside the strict `0 < separation < 16` height window. `TempestGame` creates
the shot before moving the Blaster, then advances the shot before updating
the Flipper. Therefore a movement-plus-Fire input is a real interception
attempt from the pre-movement lane, not merely an unused capability.

The defensive policy additionally checks that the shot is available. Reload
waiting itself is not an action: if unavailable and a safe move exists, the
policy moves; if neither a shot nor safe adjacent lane exists, it may zap.
It does not hold temporarily for a soon-available reload.

## Movement Beneath a Flipping Flipper

**CONFIRMED PRODUCTION FACT:** Collision is not based on occupying either pivot
endpoint for the full animation. `CompletedIntoPlayer` is raised only on a
direct rim arrival into the occupied lane or on pivot completion into that
lane. Existing production tests prove that the Blaster can enter/leave during
a pivot and survive if it is elsewhere at completion.

**CONFIRMED CONTROLLER LIMITATION:** `IsLaneSafeAtTick` treats a rim Flipper in
`Flipping` state as occupying both source and destination at every forecast
tick. `TryGetSafeAdjacentLane` tests only the next tick and one-lane move.
Neither ordinary complete-route planning nor immediate rim defense models the
production completion-time collision rule as legal temporary passage.

The controller therefore recognizes a flip for targeting and shooting, but
does not select moving beneath that flip as a timed evasion strategy.

## Open-Tube Endpoint Decisions

When an open endpoint is the player lane, immediate defense has one possible
inward adjacent lane. The controller does not specially value the endpoint as
a one-sided defensive position. It also does not explicitly:

- hold the endpoint;
- fire in place before moving;
- wait for reload;
- rank a route through or away from a pivot;
- return to offense after a hold; or
- distinguish a temporary constraint from an unavoidable trap.

If a rim threat has a valid predicted shot and the inward lane is safe, the
controller moves inward and may fire. If shooting is unavailable and the
inward lane is safe, it retreats. If no safe adjacent lane exists, it zaps
when charged; otherwise it emits no movement.

Once no current defensive predicate matches, ordinary target ranking resumes.
An active offensive maneuver can be invalidated by the defensive movement and
then replanned.

## Retreat Selection

Immediate defensive priority is:

1. Pulsar lane hazard: shoot if immediately interceptable and/or move to one
   safe adjacent lane; otherwise zap.
2. Immediate enemy projectile: intercept and/or move to one safe adjacent
   lane; otherwise continue to rim-Flipper handling and eventually zap.
3. Earliest forecast rim-Flipper collision within 60 ticks: intercept and/or
   move to one safe adjacent lane; otherwise zap.

For rim Flippers, safe movement receives precedence whenever available. The
controller requests Fire only when the pre-move lane shot is predicted to
meet the Flipper before collision. Adjacent directions are checked in the
fixed `1, -1` order. On an open tube, that policy can repeatedly move toward
the increasing-index endpoint before reversing at the boundary.

Complete-route planning is used for ordinary target maneuvers, not for
immediate rim defense. Two or more rim enemies are not scored by count alone;
the earliest forecast collision selects the primary threat while every
Flipper contributes to adjacent-lane safety. Target ranking changes do not
interrupt an active defensive decision because target ranking is not consulted
during that branch. Afterward, the controller can replan because the Blaster
may no longer be on the prior route.

## Super Zapper Selection

For a rim Flipper, Super Zapper is selected when:

- a threat is forecast to collide within 60 ticks;
- the current lane shot is unavailable or cannot make the predicted
  interception; and
- neither adjacent direction is safe at the next tick;
- and a charge remains.

The controller does not first evaluate:

- timed movement under the active pivot;
- endpoint holding;
- waiting for a close reload; or
- a multi-step escape route.

Thus it is possible for a viable production maneuver to exist outside the
controller's evaluated alternatives. The accepted campaigns do not prove that
this happened at a particular observed Zapper use.

## Focused Validation

Existing bounded contracts were run:

- open route does not wrap past an endpoint;
- approaching rim Flipper can be shot while moving away;
- transition trajectory is used at interception;
- Zapper requires no viable modeled shot or escape;
- Flippers remain shootable from both lanes throughout a pivot;
- player passage under a pivot is legal before completion;
- collision uses the player lane at completion; and
- a final-pivot-tick shot wins before player collision.

Result: **PASS — 8 passed, 0 failed, 0 skipped**.

No new diagnostic scenario or testing framework was created.

## Confirmed Findings

1. Transition shooting is implemented, forecast-driven, reload-aware, and uses
   production shot collision semantics.
2. Firing and moving simultaneously is real because production fires from the
   pre-movement lane before moving the Blaster.
3. Timed movement under a pivot is production-legal.
4. The controller's lane-safety abstraction rejects that passage by reserving
   both pivot lanes until completion.
5. Immediate rim defense does not use complete-route planning or explicit
   open-endpoint holding.
6. A rim threat can drive repeated direction-1 retreat on an open tube because
   adjacent-direction order is fixed and topology only constrains movement at
   the endpoint.
7. Super Zapper can therefore be selected before some legal timed passage,
   holding, or reload options are modeled.

## Unresolved Questions

- Which of the few manually observed levels and exact simulation states
  exhibited the retreat; no visual, recording, seed, or state trace was
  supplied.
- Whether a production-legal under-pivot route existed in each observed case.
- Whether the retreat reduced later offensive opportunities enough to cause
  additional enemies to accumulate.
- Whether an earlier Zapper would have been tactically preferable.
- Whether endpoint holding plus delayed Fire would have been safe for an exact
  observed trajectory.

## Disposition and Recommendation

**Neal's observation is not a confirmed defect. A narrowly scoped future
correction investigation is justified.**

The smallest supported next step is to reproduce two or three exact open-tube
states using existing snapshots and production updates, then add an open-only
policy candidate that distinguishes temporary pivot occupancy from the
completion-tick collision. The first candidate should:

1. preserve production collision and geometry;
2. consider Fire-in-place when the existing interceptor proves a valid hit;
3. consider a short timed passage route that is safe at pivot completion;
4. retain the normal adjacent-escape and Zapper fallbacks; and
5. prove no enclosed-tube behavior change.

No constants, production movement, existing controller behavior, or enclosed
tube policy should change until that reproduction exists and Neal authorizes
the candidate.

## Completion and Git State

- Durable documentation updated.
- Accepted controller source and tests unchanged.
- No stage, commit, or push performed.
- Unrelated worktree contents preserved.
- No interactive manual-testing handoff is required for this read-only
  investigation.

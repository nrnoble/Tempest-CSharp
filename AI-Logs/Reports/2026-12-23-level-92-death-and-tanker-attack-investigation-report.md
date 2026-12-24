# Level 92 Death and Repeated Tanker Attack Investigation

## Executive Summary

The required headless campaign started at Level 65 with seed 4225 completed
through terminal Level 99. It reproduced one Level 92 death at global tick
48,480 / Level 92 tick 892.

The death was **not caused by a Fuseball**. Production telemetry classified it
as a rim Flipper collision with Tanker cargo Flipper `cargo-flipper:36`. The
Blaster was moving on the final update and entered the lane where that Flipper
completed its flip. A production-legal move to adjacent lane 11 survived the
same update; the controller's actual move to lane 9 died.

The Tanker observation is also real. Deep attacks on the same Tankers were
repeated because player shots were intercepted by Tanker projectiles. The
controller considers current firing eligibility and current lane obstructions,
but it does not predict future Tanker fire through the complete shot-travel
interval.

No production gameplay or controller strategy code was changed. No Git
staging, commit, or push occurred.

## Starting State and Scope

- Branch/upstream: `master` / `origin/master`.
- Starting HEAD: `0c3ae7d1d18c26d3ed1b831c0e324fbf70b92ade`.
- Current accepted baseline: Levels 1-99; Level 99 is terminal.
- The worktree was materially dirty before this investigation. Existing
  tracked controller, production, test, documentation, `.cursor`, AI-log,
  recording, and asset work was preserved.
- Baselines consulted:
  - `AI-Logs/Reports/2026-12-23-headless-full-campaign-death-telemetry-report.md`
  - `AI-Logs/Reports/2026-12-23-predictive-fuseball-rim-arrival-safety-report.md`
- This was a read-only investigation. No interactive game, MAME, ROM,
  image/frame, or broad statistical work was used.

## Exact Campaign Configuration

- Starting level: 65.
- Terminal level: 99.
- Seed: 4225.
- Starting lives: 20.
- Normal damage.
- Invincibility disabled.
- Controller: existing accepted `AdaptiveOffensivePlayerPolicy`.
- Per-level bound: 12,000 updates.
- Runner wall-clock bound: 300 seconds.
- Outer process bound: 360 seconds.

Command:

```powershell
dotnet run --project src\Tempest.Game -- `
  --headless-test-player --level 65 `
  --test-player-seed 4225 `
  --headless-timeout-seconds 300
```

Result:

- Outcome: completed through terminal Level 99.
- Global updates: 62,068.
- Simulated gameplay: 1,034.467 seconds.
- Campaign-reported wall-clock duration: 5.087 seconds.
- Full process wall-clock duration: 6.322 seconds.
- Final score: 560,685.
- Final lives: 47.
- Death count: 1.

The same 62,068-update outcome, final score/lives, Level 92 death tick, cause,
identity, and lane were obtained in the temporary telemetry extraction runs.
That establishes repeatable deterministic behavior for this bounded
investigation, not a new accepted gameplay baseline.

## A. Level 92 Death

### Confirmed reproduction and production cause

- Level: 92.
- Global tick: 48,480.
- Level-relative tick: 892.
- Production cause: `RimFlipper`.
- Responsible actor: `cargo-flipper:36`.
- Blaster lane/depth: lane 9 / depth 400 after its move.
- Threat lane/depth: lane 9 / depth 400.
- Lives: 41 to 40.
- Score at death: 437,838.
- Super Zapper charges: 2.
- Player shots: 6 / 10, with one reload tick remaining.
- Selected target: Flipper.
- Active maneuver: started tick 48,474, destination lane 9, one planned shot,
  zero committed shots.

The death was caused by a Flipper pivot completing into the player's occupied
lane. A Fuseball was present in adjacent lane 11 at depth 322.3125, but it did
not occupy the collision lane at rim depth and was not the production cause.

### Controller decisions and movement

The controller began the rim-Flipper maneuver at tick 48,474 from lane 0. It
followed the short direction around the continuous tube:

`0 -> 15 -> 14 -> 13 -> 12 -> 11 -> 10 -> 9`

At ticks 48,474-48,477, no player shot was available or the maneuver was
still moving. At tick 48,478 it fired once while moving from lane 12, but the
shot was issued in lane 12 and did not commit a shot to the target's destination
lane. At tick 48,479:

- The Blaster was in lane 11.
- The cargo Flipper was flipping in lane 10 at height 396.
- Reload had two updates remaining.

At tick 48,480:

- The Blaster was in lane 10.
- The cargo Flipper was in lane 10 at height 400 and was completing a flip
  into lane 9.
- Reload had one update remaining, so no shot could be issued.
- The maneuver advanced its final route step into lane 9.
- Production first moved the Blaster, then advanced the Flipper, then checked
  Flipper/player collision. The flip completed into lane 9 and killed the
  player.

### Earliest-collision safety and update ordering

The observed Flipper forecast was consistent with the actual next-update
collision lane. The issue was not a Fuseball prediction error or an
update-order mismatch. The moving maneuver retained an offensive planned-
interception exemption and continued into lane 9 even though the player shot
needed for that interception was not available on the lethal update.

Production ordering was respected: player movement, player shots,
enemy movement, then Flipper/player collision. The controller cannot shoot
after entering the collision lane and save itself on that same update.

### Safe alternative

A bounded deterministic branch at the exact pre-death state tested the two
adjacent destinations:

- Lane 9, matching the controller: death by the cargo Flipper.
- Lane 11: no death; state remained `Playing`.

Lane 11 is therefore a confirmed same-update production-legal safe
alternative. This result establishes avoidability for this exact state; it
does not generalize to all rim-Flipper maneuvers.

The short-lived preceding Tanker attempt ended at tick 48,446, 34 updates
before death. It had no projectile obstruction/interception and no causal
evidence connecting it to the rim-Flipper death. The two investigations are
separate.

## B. Tanker Attacks

### Confirmed production firing facts

- Tanker firing occurs in the shared production firing phase after player
  shots and enemy movement.
- The firing opportunity scheduler runs at the accepted 20-Hz fixed-step
  cadence, separate from the 60-Hz entity update loop.
- A production Tanker must be climbing and below the applicable firing
  ceiling, pass the shot-delay/holdoff, pass the random pressure check, and
  pass projectile-capacity allocation.
- At Level 65, the configured holdoff is raw/C# tick value 10 and maximum
  active enemy shots is 4.
- The delay is decremented on firing opportunities, not every entity update.
- A created Tanker projectile is independent after creation; destroying or
  releasing the Tanker does not remove it.
- Player-shot collision checks occur before later enemy updates and inspect
  projectile targets in development collision order. A shot intercepted by an
  enemy projectile is consumed and cannot continue to the Tanker.
- A successful hit consumes a Tanker in one shot. Tankers do not have
  multiple-hit health.

### Recorded controller shot planning

For a Tanker:

- Current `FiringEligible` means the snapshot's delay is zero, the state is
  climbing, and height is below the controller's firing ceiling.
- A currently eligible Tanker receives one required target hit plus one
  safety shot.
- A currently ineligible Tanker receives one required target hit.
- Existing projectiles are counted only when their projected path could meet
  the player-shot before the modeled target interception.
- The controller does not inspect a future random-number result and does not
  forecast a projectile becoming eligible after the targeting decision.

Therefore, the controller's current-snapshot obstruction count is not a
prediction of all Tanker fire that may occur before a deep player shot reaches
the Tanker.

### Representative same-Tanker sequences

The same Level 65 Tanker identities repeatedly appeared in consecutive
targeting attempts. Examples:

The represented Tankers all climbed at the actual captured speed of 1.75 depth
units per simulation update. Their 2-shot plans were limited by the normal
player-shot reload rather than player-shot capacity; the representative
attempts did not encounter a 10-shot capacity ceiling. A completed maneuver
released its target commitment at the planned/committed limit; a surviving
Tanker became eligible to be selected again on a later decision.

#### Tanker `10005` / source `tanker:5`

Five attacks were recorded from height 13.5 through destruction at about
height 202.5.

- Attack 121-130: plan 2/2, two player shots actually issued.
- Tick 123: the Tanker created a projectile during the first attack.
- Ticks 126 and 129: the controller issued its two planned shots.
- Tick 154: one player shot was intercepted by a `tanker:5` projectile.
- At ticks 169-170, the next targeting decision saw holdoff 9 and
  `FiringEligible = false`.
- The projectile created at tick 165 was already in the lane.
- Tick 173: that existing `tanker:5` projectile intercepted another player
  shot.
- A later attempt at tick 196 again planned and issued attacks, and the Tanker
  was finally destroyed during the tick-229/230 attempt.

The repeated targeting is therefore not explained by target movement or a
two-hit Tanker. It is supported by confirmed projectile interceptions.

#### Tanker `10008` / source `tanker:8`

- Attack 398-414: Tanker eligible, plan 2/2, one additional player shot issued
  while one prior committed shot was already in the lane.
- Tick 399: the Tanker created a new projectile.
- Tick 406: that projectile intercepted a player shot.
- Tick 413: the controller issued its replacement/second planned shot.
- Tick 432: the Tanker fired again while the shot was still resolving.
- Tick 440: another `tanker:8` projectile interception occurred.

This is direct evidence that new Tanker fire during an attack interval can
consume a player shot and extend the interval.

#### Tanker `10012` / source `tanker:12`

Four attacks were required before destruction:

- Attack 489-495: Tanker fired at tick 489; interception at tick 520.
- Attack 521-528: Tanker fired at tick 522; interception at tick 535.
- Attack 553-554: a later Tanker projectile created at tick 555; interception
  at tick 564.
- Final attack 586-589: no projectile in the final interception interval; the
  Tanker was destroyed.

This example matches the user's deep-tube observation: repeated attacks became
successful after the prior shot/projectile obstruction sequence had cleared.

### Working-hypothesis disposition

**Partially confirmed, with an important qualification.**

- Confirmed: a Tanker can create a projectile during a planned attack, and
  that projectile can intercept a Blaster shot.
- Confirmed: a Tanker that is ineligible at targeting can already have a live
  projectile that obstructs the planned attack.
- Confirmed: the controller's current-eligibility boolean alone does not
  conclusively characterize obstruction risk over the entire attack.
- Not established in the representative failures: that a Tanker which was
  initially ineligible necessarily became eligible, received a future random
  firing pass, and fired the intercepting projectile before the target shot
  arrived. Several confirmed interceptors were already alive when the
  attempt began.
- Confirmed rule: positive holdoff prevents firing on scheduled opportunities
  until it reaches zero. For the tick-169 Tanker 5 example, holdoff 9
  conclusively ruled out a newly created projectile during the short
  recorded maneuver; its interceptor was the older tick-165 projectile.

The supported root cause is broader than the original hypothesis: **deep
attacks take long enough that current and newly created enemy projectiles can
consume the limited planned shots; the controller does not account for the
future firing window beyond its one-shot eligibility allowance.**

## Evidence Classification

### Confirmed production facts

- The Level 92 death was a rim cargo-Flipper collision.
- The nearby Fuseballs were below-rim and non-causal.
- Lane 11 was production-legal and survived the exact lethal update.
- Tanker projectiles consumed player shots in the recorded interceptions.
- Production Tanker firing, holdoff, projectile creation, and collision-order
  behavior matched the inspected production code.

### Recorded controller decisions

- The Level 92 controller moved on seven consecutive updates into lane 9.
- The final move occurred with reload one and zero committed target shots.
- Tanker attacks planned one or two shots according to current eligibility.
- The representative Tankers were repeatedly selected after surviving
  interceptions.

### Deterministic observations

- Seed 4225, Level 65 start, completed at Level 99 in 62,068 updates.
- The same Level 92 death and Tanker interception sequences repeated in the
  bounded diagnostic runs.
- The lane-11 counterfactual survived the exact same production state.

### Hypotheses

- A future controller correction could model holdoff-to-zero and possible
  future Tanker fire over shot travel. This was not implemented or validated
  as a proposed production behavior.
- The report does not claim every repeated Tanker attack has the same cause;
  only the representative confirmed interceptions are classified.

## Validation and Disposition

- Existing headless runner and telemetry were used without source changes.
- Exact campaign execution: **PASS**.
- Reproduction: **PASS** - one Level 92 death reproduced.
- Death production classification: **PASS**.
- Exact-state safe-alternative branch: **PASS**.
- Representative Tanker interception analysis: **PASS**.
- Temporary extraction harness: outside the repository; bounded by a
  180-second process timeout.
- No fresh full solution build was run because no production/controller code
  or tests were modified.
- `git diff --check`: **PASS**. It emitted only pre-existing line-ending
  warnings for unrelated tracked documentation files.
- Gameplay and controller source remained unchanged by this investigation.
- All pre-existing tracked and untracked work was preserved.
- No staging, commit, or push occurred.
- No durable behavior specification was modified.
- Manual acceptance: not requested; no candidate behavior was implemented.

## Recommended Next Step

Keep the two issues separate.

1. Consider a bounded correction investigation for the final route step of a
   rim-Flipper attack when no player shot can yet be issued. The Level 92
   exact-state counterfactual is confirmed and production-legal.
2. Consider a separate Tanker-planning investigation that evaluates current
   holdoff, movement/shot travel, existing projectiles, and future firing
   opportunity windows without inspecting future RNG outcomes. Do not alter
   Tanker firing cadence or production health.

Neither recommendation is implemented or accepted by this investigation.

## Completion

**INVESTIGATION PASS.**

No gameplay or controller correction was made. The campaign reproduced the
Level 92 death, established a non-Fuseball rim-Flipper cause, confirmed a safe
alternative, and established confirmed Tanker projectile interceptions as the
cause of representative repeated attacks.

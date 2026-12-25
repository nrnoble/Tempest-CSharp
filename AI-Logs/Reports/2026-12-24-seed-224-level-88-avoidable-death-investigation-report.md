# Seed 224, Level 88 Avoidable-Death Investigation

## Status

**Investigation complete. Avoidability established. No implementation performed.**

- Prompt: [2026-12-24-seed-224-level-88-avoidable-death-investigation-prompt.md](../Prompts/2026-12-24-seed-224-level-88-avoidable-death-investigation-prompt.md)
- Source authority: active worktree at branch `master`, HEAD `74381e745c9011a3d39567b91a55125b62b3fa32`.
- The worktree already contained substantial tracked controller changes and unrelated untracked work. This investigation did not modify them.
- Classification: `DEVELOPMENT-ONLY` controller diagnosis against current active production behavior.

## A. Reproduction

- Configuration: natural campaign from Level 1, decimal seed 224, three starting lives, normal damage and bonus-life behavior, invincibility disabled, current adaptive controller, accepted terminal Level 99.
- The incident was reproduced from active source with the existing `VisibleAdaptivePlayerController` / `HeadlessAdaptiveCampaignRunner` simulation path and deterministic Level 1-88 progression. No interactive game was launched.
- Fatal controller tick: 130364.
- Production death-cause update: 130365.
- Displayed level / level tick: 88 / 801.
- Collision: Pulsar lane hazard, `cargo-pulsar:37`, lane 4, depth 139.125.
- Blaster: lane 4, depth 400, Spiker firing maneuver for target 40022, no movement or Zapper input.
- The active-source reproduction matched the recorded actor identity, lane, depth, tick, and collision class.

## B. Timeline

### Relevant Tanker and cargo history

- Decision tick 130292 is the first active-source observation of Tanker 18 in the bounded actor timeline. It was in lane 3 and carried Pulsar cargo.
- At fatal decision tick 130364, Tanker 18 was still lane 3 at height 137.75. Its public snapshot correctly identified `CargoSpecies.Pulsar` and the existing Pulsar movement program.
- The snapshot predicted only one releasable cargo because the physical occupancy was full:
  - Two Tankers, three Fuseballs, one Spiker, and one Pulsar occupied all seven physical enemy slots.
  - Removing Tanker 18 left one slot, so the snapshot's release lanes were `[2]`.
- An already active lane-8 player shot was about to destroy Fuseball 15. That removal was absent from the Tanker cargo-capacity prediction.
- On update 130364:
  1. The lane-8 shot destroyed Fuseball 15, freeing a second slot.
  2. A lane-3 shot destroyed Tanker 18.
  3. Production cargo admission saw both freed slots and materialized two Pulsars: cargo units 36 and 37 in lanes 2 and 4.
  4. Both cargo Pulsars entered at height 139.125 and received their same-update Pulsar update.
  5. The global destructive pulse was active.
  6. `cargo-pulsar:37` electrified the Blaster's lane 4 and caused the death.

### Blaster and maneuver history

- Tick 130308 onward: the controller was moving toward/offensively processing lane-3 and lane-8 work.
- Tick 130354: a lane-8 Fuseball attack fired the shot that later removed Fuseball 15 on tick 130364.
- Tick 130359: the controller entered lane 4 for a Fuseball maneuver and fired.
- Tick 130360: the active Spiker maneuver 40022 owned lane 4 and began its firing stage.
- Ticks 130360-130364: the maneuver kept the Blaster in lane 4. Its planned input included a Spiker shot at tick 130362 and no movement.
- Lane 5 was not a safe escape because ordinary Pulsar 100016 occupied it during the destructive pulse.
- Lane 3 was legal and safe at the rim. Its Spike was far below the Blaster, and the Tanker itself was not a rim collision.

## C. Root cause

### Fatal collision mechanism

The fatal event was a same-update cargo-Pulsar lane hazard, not a delayed or unseen post-collision effect. Production order releases shot-destroyed cargo before the Pulsar update and collision pass. A newly materialized cargo Pulsar therefore has no observation grace interval.

### Controller decision mechanism

The controller already has cargo anticipation in:

- `AdaptiveOffensiveSnapshot.Capture`
- `PredictTankerCargoReleaseLanes`
- `IsPulsarLaneUnsafeAtTick`
- `GetLastResortThreats`
- ordinary survival-route validation

The defect is narrower: the snapshot's defensive release-lane set is derived from the carrier's **current production capacity**, while the eventual release capacity can increase from another player shot resolved earlier in the same update.

At tick 130364:

- actual snapshot cargo-release lanes: `[2]`;
- fatal production cargo-release lanes: `[2, 4]`;
- controller lane-safety result: lane 4 safe;
- validated ordinary action: remain in lane 4;
- `SelectExecutableOrdinaryInput` therefore allowed the Spiker maneuver to continue.

Maneuver ownership was not an independent hard lock. Existing code would have canceled the maneuver if the survivability model had represented lane 4 as lethal.

### Confirmed facts

- The controller knew the Tanker's Pulsar cargo species.
- It knew the carrier lane and geometry of cargo release.
- The second cargo lane was omitted because current physical occupancy allowed only one child.
- The controller already had active shots and actor positions needed to infer that Fuseball 15 could die on the same update, but no existing prediction accounted for freed capacity from other shot collisions.
- The event was not dependent on hidden future RNG.
- The destructive pulse state and future trajectory were known before the update.
- Super Zapper did not save the Blaster in the counterfactual.

### Remaining uncertainty

The bounded counterfactuals do not prove the exact earliest possible avoidance tick across every equivalent state. They establish useful interventions at ticks 130362-130364. A future implementation should use a synthetic focused case plus this deterministic reproduction rather than infer a universal lead time.

## D. Avoidability

**The death was avoidable with ordinary aggressive movement.**

An exact controller-style adjacent move from lane 4 to lane 3 is legal before the shot/collision phase. Lane 3 remains safe while the two cargo Pulsars materialize in lanes 2 and 4.

Bounded counterfactual evidence:

- Tick 130364: exact lane-4 to lane-3 movement avoided the collision and remained alive through tick 130524 with no life loss.
- Tick 130363: exact move to lane 3 plus holding lane 3 through the release avoided the collision and remained alive through tick 130523.
- Tick 130362: move to lane 3 and hold through the release avoided the collision and remained alive through tick 130522.
- Tick 130362 with fire retained: the same move while preserving a firing input also avoided the collision and remained alive through tick 130522.
- An isolated earlier move without maintaining the safe lane was insufficient because the controller subsequently returned to lane 4. The correction must represent the release threat across the window, not emit one unowned movement pulse.
- A Super Zapper at tick 130364 still collided with `cargo-pulsar:37`. The Zapper did not remove cargo created by the Tanker's same-update shot destruction.

These runs intentionally changed only bounded decisions in otherwise current deterministic simulations. Avoiding the death changes subsequent execution and RNG consumption, so the 160-update follow-up is a bounded immediate-safety result, not an oracle for the remainder of the campaign.

## E. Candidate corrections

### 1. Potential-latent-cargo safety envelope

**Rank: 1, recommended.**

#### Proposed behavior

For defensive safety only, expose both possible Pulsar release lanes when an imminent Pulsar-cargo Tanker may be destroyed or naturally released. Preserve the exact current-capacity release prediction separately so the controller does not confuse a safety envelope with final production composition.

During a destructive pulse, route and maneuver safety should reject either potential cargo lane when a predicted carrier release can make cargo lethal there.

#### Trigger

- A live Tanker has Pulsar cargo.
- A natural or player-shot release is predicted within the safety horizon.
- The pulse trajectory is destructive when the released cargo would occupy the lane.
- The Tanker's latent pair can still be admitted if another current actor is removed first.

#### Earliest useful intervention

Tick 130362 is proven sufficient: cancel or override the Spiker maneuver, move to lane 3, retain fire when legal, and keep that lane survivable through tick 130364.

#### Implementation approach

Smallest likely scope:

- Add a distinct potential-release-lane/safety-envelope field to `AdaptiveOffensiveTanker`.
- Populate it from the latent pair and actual level topology in `AdaptiveOffensiveSnapshot.Capture`.
- Keep `CargoReleaseLanes` as the exact current-capacity projection for provenance and diagnostics.
- Consume the potential lanes in `IsPulsarLaneUnsafeAtTick` / `GetLastResortThreats`, only when release and destructive-pulse timing make them relevant.
- Reuse current `SelectExecutableOrdinaryInput` cancellation and fire-preservation behavior.

#### Evidence

This matches the exact discrepancy: current-capacity projection admitted lane 2 only, while the visible same-update Fuseball destruction admitted lane 4. The tick-130362 move-and-fire counterfactual avoided the collision and survived the bounded follow-up.

#### General applicability

This covers any imminent Pulsar-cargo release whose child count can expand because production occupancy changes earlier in the same update. It does not depend on seed, Level 88, Tanker identity, or a fixed lane.

#### Regression risks

- A currently impossible second cargo lane may occasionally be treated as unsafe.
- Offensive routes may be detoured or canceled slightly earlier.
- Fire should remain aggressive because existing validation preserves fire when the moved input is survivable.
- No Super Zapper-frequency or deterministic gameplay change is required.
- Scope must remain controller-only.

### 2. Exact same-update shot-capacity forecast

**Rank: 2.**

#### Proposed behavior

Forecast which existing player-shot collisions will remove active actors before Tanker cargo admission, then calculate cargo count from the projected post-shot physical occupancy.

#### Trigger

Same as candidate 1, but use collision-order-aware hit prediction for all current shots rather than a broad latent-cargo envelope.

#### Implementation approach

Extend snapshot/cargo projection with projected same-update actor removals, respecting shot movement, obstruction, insertion order, and the Tanker release event. This is more faithful and can preserve the exact `[2,4]` result for this incident.

#### Evidence and general applicability

It directly models the observed Fuseball 15 removal and applies to other same-update capacity changes. It is not seed-specific.

#### Regression risks

This is a materially larger implementation: duplicating production collision semantics in the controller can drift from production ordering. A mismatched forecast could either miss a hazard or suppress valid offense. It should be considered only if the conservative safety envelope causes measurable offensive regressions.

## F. Recommended correction

**RECOMMENDED CORRECTION: Candidate 1, a separate potential-latent-cargo safety envelope.**

1. **Confirmed failure mechanism:** production capacity expanded from one to two cargo slots after Fuseball 15 was destroyed earlier in the same update. The controller used the pre-update one-slot capacity and omitted lane 4.
2. **Avoidability:** established. Lane 3 was an ordinary adjacent safe lane. Moving there with fire at tick 130362 and holding the defensive route through release survived the 160-update bounded window.
3. **Preferred behavior:** cancel the Spiker maneuver only for survivability, move/fire into lane 3, and retain the safe route until the predicted release window passes.
4. **Why preferred:** it is controller-local, conservative, small, and reuses existing route cancellation/execution logic. It does not redesign collision production logic and does not consume a Super Zapper.
5. **Expected scope:** `AdaptiveOffensiveSnapshot`, `AdaptiveOffensiveTanker`, cargo-release lane capture, and the shared Pulsar-threat predicates.
6. **Principal regression risk:** the controller may occasionally avoid a second latent cargo lane even when actual admission later proves one child only. Guarding the envelope by imminent release and destructive-pulse timing limits that effect.
7. **Focused acceptance test:** a deterministic Level-88-shaped full-occupancy case where one unrelated active actor is shot-killed on the same update as a Pulsar Tanker, followed by the seed-224 bounded reproduction.

## G. Focused validation plan

1. Add a snapshot test proving exact current-capacity lanes remain unchanged while a separate potential safety envelope contains both latent cargo lanes.
2. Add a policy test with:
   - Pulsar-cargo Tanker in lane 3;
   - seven occupied physical slots;
   - another actor about to be removed by an existing player shot;
   - destructive pulse at release;
   - Spiker maneuver holding lane 4.
   Assert ordinary movement to lane 3, maneuver cancellation only when unsafe, and fire preservation when legal.
3. Add a synthetic production-path test proving the existing shot ordering creates two cargo units and the lane-4 cargo hazard.
4. Run the bounded seed-224 campaign from Level 1 and assert no controller death at tick 130364 and no life loss through a 160-update local follow-up.
5. Run the existing cargo-capacity, adaptive survivability, maneuver-ownership, offensive-fire, and Super-Zapper focused tests.
6. Do not use a broad stress run as the initial validation.

## H. Repository disposition

- Investigation only.
- No controller implementation changes.
- No production gameplay changes.
- The isolated diagnostic runner was created outside the repository in the current session workspace.
- No staging, commit, or push.
- No Git reset, clean, stash, worktree creation, or unrelated-source modification.
- Pre-existing tracked and untracked worktree contents were preserved.
- Manual gameplay acceptance: not requested and not performed.

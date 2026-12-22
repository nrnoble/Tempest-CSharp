# Tanker-Released Pulsar Safety Implementation

## Executive Summary

Implemented the focused adaptive Test Player correction for Pulsar cargo
released from destroyed Tankers. The controller now predicts production cargo
capacity and lanes, planned and in-flight shot destruction, natural release,
shared pulse state, and immediate active-Pulsar hazards through the existing
complete-route planner.

Production Tanker, Pulsar, movement, pulse, collision, supply, and lifecycle
behavior was not changed.

**MANUAL ACCEPTANCE: PENDING for the Tanker-released Pulsar safety correction.**

The accepted Levels 1-48 controller behavior remains the baseline outside this
focused safety issue.

## Starting State

- Branch/tracking: `master` / `origin/master`.
- Starting HEAD: `04d7c2b3cd04d1a5fc4f775fc1c03288e49564c3`.
- The worktree was materially dirty before this milestone.
- Related and unrelated tracked/untracked work was preserved.
- No reset, clean, stash, worktree, staging, commit, push, or interactive game
  launch occurred.

## Verified Production Facts

These are production-code facts; they are not merely manual observations.

1. `Tanker.CargoSpecies` exposes Flipper, Fuseball, or Pulsar before
   destruction, and `LatentCargoCount` is two.
2. Production ledger release capacity can materialize zero, one, or both cargo
   identities. The Test Player reads that existing capacity calculation rather
   than inventing a cargo pair.
3. Continuous-tube cargo source lanes are the Tanker's previous and next lanes.
   Open endpoints can place one source in the Tanker lane because the existing
   production fallback does so.
4. Player-shot destruction queues typed cargo, but Levels 33-48 have no
   safe-cycle materialization gate. `ActivateShotReleasedCargo` therefore
   activates those Pulsars in the same simulation update and `UpdatePulsars`
   moves them immediately afterward.
5. Natural release also becomes active in the same update.
6. Released cargo starts `Climbing` at the Tanker's release height in the two
   source lanes, then advances through the ordinary Pulsar state machine.
7. Levels 33+ use the signed production pulse oscillator. Its value is not a
   monotonic modulo phase, so the old configured-phase extrapolation was not
   exact for future destructive intervals.
8. Levels 33-48 establish no post-shot-release hazard grace period. A newly
   active cargo Pulsar shares the current global destructive clock immediately.
9. The Tanker's original lane is not a cargo source on a normal continuous
   tube, but it is not universally safe because projectiles, rim threats, other
   actors, and open-endpoint production placement still apply.

Manual observation of released Pulsars appearing in neighboring lanes and of
immediate pulse risk was a diagnostic hypothesis. The production behavior above
verified the release-lane and same-update hazard portions for Levels 33-48.

## Root Cause

The complete-route planner considered only Pulsars already present in the
snapshot. It could target or move past a Tanker without inspecting its typed
cargo, and it did not account for a Tanker likely to be destroyed by a player
shot already in flight. It could therefore plan a safe route with respect to
the current field that crossed a lane after the Tanker's destruction had
created a destructive Pulsar hazard.

The planner also inferred future pulse state from a monotonic modulo phase. That
approximation did not represent the signed Level 33+ production oscillator
across future updates.

## Correction

- Snapshot capture now includes:
  - Tanker cargo species;
  - production-valid materialization count and release lanes;
  - Pulsar cargo movement configuration;
  - an exact future destructive-pulse trajectory.
- Production cargo-capacity logic was extracted into a side-effect-free
  prediction helper used by production release and Test Player capture.
- `PulsarTimingOscillator` can predict a destructive trajectory by cloning its
  exact state.
- Route safety predicts:
  - natural Tanker release;
  - destruction by each relevant player shot already in flight;
  - destruction by the planned Tanker attack;
  - released Pulsar height and hazard state at each future route tick.
- Tanker route validation extends through the predicted release and defensive
  lookahead.
- Active route validation includes projected cargo hazards; newly active cargo
  Pulsars enter the existing active-Pulsar calculations on the next player
  decision tick.
- The original Tanker lane remains available when its actual future state is
  safe.
- No production actor state is mutated by snapshot or trajectory prediction.
- Existing target ranking, Pulsar offense, firing, retreat, and other accepted
  strategies remain in place.

## Changed Paths

- `src/Tempest.Game/Debug/AdaptiveOffensivePlayer.cs`
- `src/Tempest.Game/Gameplay/PulsarTimingOscillator.cs`
- `src/Tempest.Game/TempestGame.cs`
- `tests/Tempest.Game.Tests/VisibleAdaptivePlayerTests.cs`
- `AI-Logs/Prompts/2026-12-22-tanker-released-pulsar-safety-prompt.md`
- `AI-Logs/Reports/2026-12-22-tanker-released-pulsar-safety-report.md`

## Focused Validation

New and existing coverage verifies:

- pre-destruction cargo species and release lanes;
- zero-capacity cargo does not create nonexistent hazards;
- exact Level 36 pulse-trajectory prediction without gameplay mutation;
- release from an existing in-flight shot;
- safe-interval route retention;
- destructive-interval route rejection;
- immediate active-cargo route revalidation;
- original Tanker lane retention;
- existing Pulsar interception, avoidance, attack/retreat, and obstruction
  behavior;
- Flipper, Tanker, Fuseball, Spiker, route, projectile, zap, CLI, terminal, seed,
  speed, 20-life, and normal-damage contracts.

Focused adaptive and production pulse/cargo set: **PASS - 116 passed, 0 failed**.

Bounded controller and accepted behavior regression selection: **PASS - 223
passed, 0 failed, 0 skipped**.

The unrelated known protected CSV assertion
`HeadlessPlayerMilestone5Tests.CorrectedPilotCsvArtifactsPreserveSavedRowsAndStableSchemas`
was excluded and not modified.

## Bounded Automated Gameplay

Deterministic Level 36 sample:

- Seed: `24680`.
- Starting level: `36`.
- Explicit bound: `4,000` simulation ticks.
- Tanker cargo species: `Pulsar`.
- Cargo releases observed: `9`.
- Release lanes observed included:
  - `1,15`;
  - `4,6`;
  - `0,14`;
  - `6,8`;
  - `5,7`;
  - `8,10`;
  - `13,15`;
  - capacity-limited `11`;
- Destructive-phase releases were observed with `pulsePhase=11` and `pulsePhase=7`.
- Safe-phase releases were observed across multiple negative oscillator phases.
- Player lane was captured immediately before and after each release.
- The next player decision selected or changed to a safe Pulsar interception or
  continuation route as applicable; one already-safe maneuver was retained.
- Release-tick collisions: `0`.
- Release-tick lives lost: `0`.
- Super Zapper uses: `0`.
- Final observed lives: `22` (normal bonus life gains included).
- Outcome at the explicit bound: `Running` / bounded sample timeout.

This sample does not establish that all Pulsar-related deaths are eliminated.
Manual campaign evidence remains required.

## Build and Repository Checks

- Fresh non-incremental Release solution build: **PASS**
- Release warnings/errors: `0 / 0`
- `git diff --check`: **PASS**
- Interactive game launched: **NO**
- Stage/commit/push: **NOT PERFORMED**
- Unrelated starting work preserved.

## Remaining Limitations

- Automated scenarios establish implementation invariants and deterministic
  behavior, not perceptual arcade fidelity.
- The bounded sample stopped at its explicit tick limit rather than completing a
  campaign.
- Future random lane flips are not inspected or invented; route prediction keeps
  the existing no-future-RNG policy. Once a cargo Pulsar is active, ordinary
  active-Pulsar snapshot/forecast handling takes over.
- No claim is made that every Pulsar-related death is eliminated.

## Manual Acceptance

```powershell
dotnet run --project src\Tempest.Game -- --visible-test-player --level 33
dotnet run --project src\Tempest.Game -- --visible-test-player --level 33 --speed 0.5
dotnet run --project src\Tempest.Game -- --visible-test-player --level 40 --test-player-seed 12345
dotnet run --project src\Tempest.Game -- --visible-test-player --level 48
```

**MANUAL ACCEPTANCE: PENDING for the Tanker-released Pulsar safety correction.**

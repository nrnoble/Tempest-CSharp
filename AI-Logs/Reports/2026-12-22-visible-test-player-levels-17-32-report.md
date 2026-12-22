# Visible Test Player Levels 17-32 Implementation

## Executive Summary

Extended the development-only visible adaptive Test Player to direct-start and
play Levels 1-32, with the candidate stopping after Level 32. Added rim
Fuseball barriers, ascent-only Spiker offense, and Pulsar timing-aware
prediction, route safety, defense, projectile planning, and retreat.

Implementation and scoped automated verification passed.

**MANUAL ACCEPTANCE: PENDING for Levels 17-32.**

The previously accepted Levels 1-16 controller strategy remains accepted.

## Starting State and Scope

- Branch: `master`, tracking `origin/master`.
- Starting HEAD: `04d7c2b3cd04d1a5fc4f775fc1c03288e49564c3`.
- The worktree was materially dirty before this milestone. Existing tracked
  and untracked work was preserved.
- Scope: development-only visible Test Player policy/integration and tests.
- Frozen zone: ordinary production gameplay, production enemy timing/damage,
  levels 1-16 controller behavior except the new specific hazard rules,
  recordings, MAME, ROM/reference assets, and protected user material.
- No interactive launch, image analysis, worktree creation, reset, clean,
  stash, staging, commit, or push occurred.

## Implementation

### Fuseball rim occupancy

Complete route evaluation now treats the exact production rim-collision
condition (`Lateral`, rim height, vulnerable `W`) as a temporary lane barrier.
Closed tubes can choose the other legal route; open tubes do not invent a wrap.
The lane is reconsidered from current state/forecast after retreat. A
retreating vulnerable Fuseball remains an ordinary opportunity without
automatic promotion over existing targets.

### Spikers

Spikers enter offensive ranking only in `Building`. A transition to
`Retreating` removes the target and ends additional pursuit while leaving
in-flight shots unchanged. Existing projectile obstruction accounting and the
possible additional enemy-shot allowance remain active.

### Pulsar timing and movement

Snapshots now capture the real global pulse phase, cycle length, safe length,
destructive state, and active Pulsar state. A clone-only production-state
forecast reproduces established movement until an uncertain future random
state decision; it then holds the last established state instead of inventing
a branch.

Safety reproduces current `CheckPlayerCollision` semantics:

- near-rim collision, including flip-angle eligibility;
- lane-wide destructive eligibility only during the applicable shared pulse
  interval and Pulsar state;
- exact future lane occupancy and height.

Pulsar targeting uses predicted lane/height at shot interception, existing
projectile obstructions, and no extra allowance for Pulsar-fired projectiles
because Pulsars do not fire enemy bullets.

### Pulsar route and retreat planning

Candidate maneuvers project every route step, firing interval, exit lane, and
arrival tick against the pulse clock. A Pulsar attack is committed only when
the player can complete its planned shots and reach a safe adjacent lane. An
attack is abandoned and re-routed when the next tick becomes destructive.
Emergency movement/fire can occur together; Super Zapper remains the fallback
only when no shot or safe lane is viable.

### Visible campaign boundary

Visible direct starts now accept Levels 1-32. The terminal boundary passed to
`TempestGame` is Level 32, the bounded total scales from the selected start to
32, and Level 33 cannot be initialized. Human production progression remains
unbounded. Visible starts retain 20 lives, normal damage, no invincibility,
seed selection, and `--speed`.

## Changed Files

- `src/Tempest.Game/Debug/AdaptiveOffensivePlayer.cs`
- `src/Tempest.Game/Debug/VisibleAdaptivePlayerController.cs`
- `src/Tempest.Game/Debug/DebugController.cs`
- `src/Tempest.Game/Gameplay/Pulsar.cs`
- `src/Tempest.Game/Program.cs`
- `tests/Tempest.Game.Tests/VisibleAdaptivePlayerTests.cs`
- `README.md`
- `AI-Logs/Prompts/2026-12-22-visible-test-player-levels-17-32-prompt.md`
- `AI-Logs/Reports/2026-12-22-visible-test-player-levels-17-32-report.md`

## Focused Validation

The final scoped regression command covered the visible policy/CLI, accepted
Levels 1-16 controller contracts, movement, Flipper interception, Tanker
projectiles, Fuseball terminal movement, Spiker firing, Pulsar production
timing/collision, and headless milestones 1/3/4/5. The unrelated protected-CSV
assertion
`HeadlessPlayerMilestone5Tests.CorrectedPilotCsvArtifactsPreserveSavedRowsAndStableSchemas`
was excluded after confirming its known baseline failure (`11203` expected,
`11166` actual); it was not modified.

Result: **PASS — 369 passed, 0 failed, 0 skipped**.

Focused coverage includes:

- rim Fuseball blocking and alternative-route selection;
- open-tube non-wrapping;
- safe Fuseball retreat and opportunistic priority;
- ascending-only Spiker selection and retreat abandonment;
- Spiker projectile and possible-fire shot planning;
- safe and destructive Pulsar intervals;
- attack-and-retreat sequencing;
- predictive Pulsar lane changes;
- Pulsar obstruction shot planning;
- simultaneous movement/fire paths;
- emergency Super Zapper fallback;
- direct Levels 1/6/12/16/17/24/32;
- rejected Levels 0/33/100;
- seed/speed compatibility, 20 lives, and normal damage;
- Level 32 completion without Level 33 initialization.

## Bounded Automated Gameplay

All runs used `VisibleAdaptivePlayerController`, its explicit 12,000-tick
per-level bound, and its start-to-terminal total bound. They did not launch an
interactive window.

| Start | Seed | Outcome | Highest | Level | Lives | Score | Ticks | Max ticks | Zappers | Fuseball blocks | Pulsar avoid | Pulsar retreats |
|---:|---:|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 1 | 4225 | Completed Level 32 | 32 | 32 | 33 | 266,069 | 52,115 | 384,000 | 10 | 0 | 1 | 0 |
| 17 | 12345 | Completed Level 32 | 32 | 32 | 27 | 145,781 | 24,572 | 192,000 | 8 | 0 | 2 | 1 |
| 24 | 24680 | Completed Level 32 | 32 | 32 | 24 | 87,708 | 15,245 | 108,000 | 6 | 0 | 0 | 0 |
| 32 | 8675309 | Completed Level 32 | 32 | 32 | 20 | 10,595 | 1,391 | 12,000 | 0 | 0 | 0 | 0 |

The deterministic repeated 2,000-tick samples also matched outcome, ticks,
lives, score, and starting seed. No sample timed out, entered Level 33, reached
Game Over, or exposed a mechanical targeting failure. No unnecessary
Super Zapper use was indicated by focused behavior tests; campaign counts above
remain subject to manual observation.

## Build and Repository Checks

- Fresh non-incremental Release solution build: **PASS**
- Build warnings/errors: **0 / 0**
- `git diff --check`: **PASS**
- Interactive game launched: **NO**
- Stage/commit/push: **NOT PERFORMED**

## Remaining Limitations

- Pulsar future lane choices stop at the first unknown random branch; this is a
  conservative DEVELOPMENT-ONLY forecast, not a claim that future gameplay RNG
  is predicted.
- Automated campaigns establish deterministic mechanical behavior, not
  perceptual fidelity or tactical acceptance.
- The campaign's emergency Super Zapper counts require manual interpretation.
- No production gameplay or broader arcade-fidelity Pulsar timing was reopened.

## Manual Launch Commands

```powershell
dotnet run --project C:\Users\nrnob\source\repos\Tempest\src\Tempest.Game -- --visible-test-player --level 17
dotnet run --project C:\Users\nrnob\source\repos\Tempest\src\Tempest.Game -- --visible-test-player --level 17 --speed 0.5
dotnet run --project C:\Users\nrnob\source\repos\Tempest\src\Tempest.Game -- --visible-test-player --level 24 --test-player-seed 12345
dotnet run --project C:\Users\nrnob\source\repos\Tempest\src\Tempest.Game -- --visible-test-player --level 32
```

**MANUAL ACCEPTANCE: PENDING for Levels 17-32.**

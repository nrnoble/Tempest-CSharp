# Visible Adaptive Test Player: Offensive Targeting Levels 1-3

## Executive Summary

Implemented live adaptive Test Player control in the normal visible game window.
The controller reads immutable snapshots, emits ordinary `PlayerInput`, starts
Level 1 with 20 lives, uses normal damage, progresses naturally through Level 3,
and remains at the completed Level 3 state without entering Level 4.

The offensive policy now evaluates Tankers, Flippers, Fuseballs, Spikers, Spikes,
enemy-projectile threats and obstruction, in-flight player shots, movement time,
shot travel, predicted future lanes, urgency, vulnerability and target stability.
Pulsar-specific behavior remains intentionally out of scope.

## Starting State and Scope

- Branch: `master`, tracking `origin/master`.
- HEAD: `04d7c2b3cd04d1a5fc4f775fc1c03288e49564c3`.
- The repository was materially dirty before this task. Existing tracked and
  untracked work was preserved.
- Candidate implementation scope: Levels 1-3.
- Frozen zone: existing ordinary human gameplay, headless Test Player behavior,
  recording/playback, and all production gameplay outside the new opt-in
  visible mode.
- No commit or push was authorized or performed.
- No MAME MCP, ROM/reference assets, protected screenshots, or video frames were
  inspected or modified.

## Implementation

### Offensive decision model

- Added `AdaptiveOffensiveSnapshot`, containing read-only actor, projectile,
  Spike, player-shot and player-state data.
- Added `AdaptiveOffensivePlayerPolicy`, a bounded deterministic weighted target
  evaluator rather than a rigid species ordering.
- Immediate same-lane projectile threats take defensive priority.
- Projectiles obstructing a selected offensive lane are cleared before the
  attack continues.
- Distant non-threatening projectiles do not dominate targeting.
- Spikers have the lowest baseline offensive score, but urgency and tactical
  obstruction can raise them.
- Existing player shots committed to a target reduce unnecessary duplicate fire.
- A selected useful target is retained unless a significantly better target
  appears or the original target becomes invalid.

### Predictive interception

- Added `Flipper.PredictTrajectory` using a clone of the production Flipper and
  the existing movement state machine. The live actor and gameplay RNG are not
  mutated.
- Added `Fuseball.PredictTrajectory` for the limited useful Level 1-3
  prediction scope. It follows the current production state machine with a
  deterministic no-future-RNG-read approximation for unresolved random lateral
  changes.
- The policy includes both Blaster lane-movement time and player-shot closing
  time, then aims at the forecast lane at interception.
- Tanker cargo Flippers enter the normal Flipper targeting set through their
  captured live identity.

### Tankers and Spikes

- Tanker vulnerability includes same-lane Spike protection.
- Protected Tankers are deprioritized while Spike shortening is evaluated as a
  tactical opportunity, not an absolute prerequisite.
- A Tanker becomes attackable once its height advances beyond the protecting
  Spike tip.
- Current C# production collision destroys a Tanker on the first successful
  Blaster hit. The policy uses `Tanker.PlayerHitsToDestroy = 1`; the prompt's
  approximate three-shot observation is not used as hardcoded health because it
  conflicts with the implemented production collision rule.

### Visible integration and termination

- Added `VisibleAdaptivePlayerController`.
- Starts Level 1 with 20 lives and `Invincible == false`.
- Applies the existing playback input gates and calls ordinary `RunOneStep`.
- Does not directly change enemy, projectile, timer, RNG, collision or level
  configuration state.
- Added an optional null-by-default development terminal-level boundary to
  `TempestGame`. Ordinary human gameplay remains unbounded by this option.
- The visible mode sets that boundary to Level 3, so Level 4 is never initialized.
- Maximum execution is bounded to 12,000 ticks per level and 36,000 total ticks.
- Completion, Game Over and timeout leave the normal visible state on screen and
  report an outcome to the console.

### Command line and documentation

- Added `--visible-test-player`.
- Rejects invincibility, custom lives, direct-level selectors, recording/playback,
  and special gameplay scenarios.
- Updated `--help` and the README development-command documentation.

## Changed Files

- `src/Tempest.Game/Debug/AdaptiveOffensivePlayer.cs`
- `src/Tempest.Game/Debug/VisibleAdaptivePlayerController.cs`
- `src/Tempest.Game/Debug/DebugController.cs`
- `src/Tempest.Game/Gameplay/Flipper.cs`
- `src/Tempest.Game/Gameplay/Fuseball.cs`
- `src/Tempest.Game/Gameplay/Tanker.cs`
- `src/Tempest.Game/Gameplay/Shot.cs`
- `src/Tempest.Game/Gameplay/Spike.cs`
- `src/Tempest.Game/TempestGame.cs`
- `src/Tempest.Game/Program.cs`
- `tests/Tempest.Game.Tests/VisibleAdaptivePlayerTests.cs`
- `README.md`
- `AI-Logs/Prompts/2026-12-21-visible-test-player-offensive-levels-1-3-prompt.md`

## Validation

### New focused tests

`VisibleAdaptivePlayerTests`: **15 passed, 0 failed, 0 skipped**.

Coverage includes:

- Visible mode startup, 20 lives, normal damage and Level 3 boundary.
- Tanker priority, actual hit count, Spike protection and post-Spike
  vulnerability.
- Existing-shot suppression.
- Future Flipper lane and shot-travel prediction.
- Flipper/Fuseball forecast non-mutation.
- Tanker-released Flipper and Fuseball targeting.
- Immediate projectile defense and obstruction clearing.
- Distant projectile non-interference.
- Spiker lowest baseline priority.
- Snapshot/controller read-only behavior.
- Natural progression and terminal stop behavior.
- CLI conflicts and ordinary default progression.

### Bounded automated gameplay

Fixed seed: `4225`.

Result:

- Outcome: `CompletedThroughTerminalLevel`
- Ticks: `3,686`
- Highest displayed level: `3`
- Final level: `3`
- Final state: `Complete`
- Lives remaining: `19`
- Score: `6,300`
- Level 4 started: no
- Invincibility: disabled

### Focused regression set

The final Release regression command covered the existing headless player
milestones, Level 7 accepted policy, Flipper/Fuseball movement, Tanker/Spike
simulation, progression, playback, recording, visible playback and normal
player input:

**701 passed, 0 failed, 0 skipped.**

An earlier 702-test run exposed one unrelated existing failure:
`HeadlessPlayerMilestone5Tests.CorrectedPilotCsvArtifactsPreserveSavedRowsAndStableSchemas`
expected the current original and corrected AI-log CSV files to have equal row
counts (`11203` expected, `11166` actual). Those protected artifacts and the test
were not modified. The final gameplay regression command excluded only this
artifact-integrity assertion.

### Build and diff gates

- Fresh non-incremental Release solution build: **PASS**
- Release warnings/errors: **0 / 0**
- `git diff --check`: **PASS**
- Interactive game launch during this task: **not performed**

## Known Limitations

- Production Levels 1-3 contain Flippers and then Tankers; they do not normally
  provide eligible Fuseballs or Spikers. Fuseball and Spiker targeting is
  implemented and unit-covered through read-only snapshots but is not exercised
  by the natural Levels 1-3 wave composition.
- Fuseball random lateral direction changes cannot be known without reading
  future gameplay RNG. Prediction therefore remains deterministic and useful for
  the current scope, but is not an exact long-range future-state oracle.
- Pulsar targeting and avoidance are intentionally absent.
- The strategy is competent but not optimized and does not require zero deaths.

## Manual Acceptance

**MANUAL ACCEPTANCE: PENDING**

Use:

```powershell
dotnet run --project C:\Users\nrnob\source\repos\Tempest\src\Tempest.Game -- --visible-test-player
```

Watch for Level 1-3 offensive behavior, predictive Flipper movement, immediate
threat handling, projectile obstruction clearing, normal death/reconstruction,
natural progression, and the controlled stop after Level 3.

## Git Disposition

- No files staged.
- No commit created.
- No push performed.
- Unrelated starting worktree and untracked contents remain preserved.

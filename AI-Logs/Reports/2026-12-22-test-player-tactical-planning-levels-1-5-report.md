# Adaptive Test Player Tactical Planning: Levels 1-5

## Executive Summary

Implemented the visible adaptive Test Player candidate for complete offensive
maneuvers, decisive legal movement, projectile-aware firing, rim defense,
emergency-only Super Zapper use, configurable deterministic seeds, and natural
visible progression through Level 5.

The candidate remains development-only. Ordinary human gameplay, headless Test
Player behavior, recording formats, and production movement speed were not
changed.

## Starting State and Scope

- Branch: `master`, tracking `origin/master`.
- Starting HEAD: `04d7c2b3cd04d1a5fc4f775fc1c03288e49564c3`.
- The repository was materially dirty at task start. Existing tracked and
  untracked work was preserved.
- Scope: opt-in visible Test Player only.
- Frozen zone: ordinary production gameplay, previous accepted behavior,
  headless player behavior, and recorded-input compatibility.
- No commit, push, stash, reset, clean, worktree creation, MAME MCP change, ROM
  access, reference-asset change, or image/frame analysis was performed.

## Implementation

### Root cause of slow movement

The previous policy emitted ordinary left/right key actions. Each key action
adds only `0.05` normalized lane units, so crossing one lane could require many
simulation ticks. The policy was also describing routes as lane counts while
its execution did not provide one transition per tick.

The Test Player now uses the existing legal spinner `MouseDeltaX` action. It
calculates the exact current-lane boundary-crossing distance from production
lane-transition geometry and emits only enough movement to cross one adjacent
lane. This changes no production speed constant or human movement rule.

### Full-route maneuver planning

- Added explicit moving/firing maneuver state with target identity, destination,
  complete route, route index, interception, planned shots, and obstruction
  count.
- Evaluates open and closed-tube routes, including closed-tube wrapping.
- Projects enemy projectiles, rim Flippers, Spikes, movement arrival times, and
  firing-window safety over the route.
- Retains a valid maneuver across normal score changes.
- Replans on target loss, route invalidation, an interception-lane change,
  reconstruction, or a materially better urgent target.

### Projectile-aware shot planning and predictive targeting

- Preserved accepted Flipper production-state trajectory prediction.
- Predicted Flipper position includes Blaster movement and player-shot travel.
- Separates actual target health from clearing shots and one possible additional
  shot when the target is eligible to fire.
- Counts only enemy projectiles projected to interfere at interception time.
- Existing player shots reduce the remaining shot plan.
- Tanker health remains one successful hit; Spike protection remains a separate
  prerequisite.
- The practical Flipper/Tanker shot pattern is 2 shots for 0 or 1 projected
  obstruction and 3 for 2 projected obstructions.
- Spikers remain the lowest baseline offensive target.

### Defense

- An approaching rim Flipper can be shot before finishing a flip.
- A defensive move and a valid shot can be emitted in the same simulation tick.
- Escape candidates are evaluated at their actual arrival tick.
- Immediate enemy projectile defense uses the ordinary shot mechanism.
- Super Zapper activates only after no viable current shot or safe adjacent
  move remains.
- Spike-avoidance exit states select a no-Spike or lowest-Spike lane and use
  ordinary shots during `ExitZoom`.

### Seed and visible integration

- Added development-only `--test-player-seed <N>`.
- Accepted range: decimal integer `0` through `2147483647`.
- Missing, duplicate, negative, non-integer, out-of-range, and use outside
  `--visible-test-player` are rejected.
- Omitted seed remains deterministic seed `4225`.
- Effective seed is retained by the controller and printed at visible startup.
- Visible play starts Level 1 with 20 lives, normal damage, and no invincibility.
- Terminal boundary is Level 5. Natural progression stops in the completed
  Level 5 state and cannot initialize Level 6.
- Bounds remain 12,000 ticks per level and 60,000 total simulation ticks.

## Changed Files

- `src/Tempest.Game/Debug/AdaptiveOffensivePlayer.cs`
- `src/Tempest.Game/Debug/VisibleAdaptivePlayerController.cs`
- `src/Tempest.Game/Debug/DebugController.cs`
- `src/Tempest.Game/Gameplay/Player.cs`
- `src/Tempest.Game/Program.cs`
- `src/Tempest.Game/TempestGame.cs`
- `tests/Tempest.Game.Tests/VisibleAdaptivePlayerTests.cs`
- `README.md`
- `AI-Logs/Prompts/2026-12-22-test-player-tactical-planning-levels-1-5-prompt.md`
- `AI-Logs/Reports/2026-12-22-test-player-tactical-planning-levels-1-5-report.md`

## Validation

### Focused tests

`VisibleAdaptivePlayerTests`: **30 passed, 0 failed, 0 skipped**.

Coverage includes route safety, five- and seven-tick movement, target
persistence, material-threat replanning, open boundaries, closed wrapping,
future projectile positions, practical shot sequences, in-flight shots,
Flipper prediction, Tanker health and Spike protection, rim-Flipper
shooting/movement, emergency-only Super Zapper, Spike exits, seed validation,
same-seed repeatability, and the Level 5 terminal boundary.

### Bounded gameplay samples

All runs used the production controller without launching the interactive
window. The test process was bounded to the task's 240-second command limit;
the controller was independently bounded to 12,000 ticks per level and 60,000
total ticks.

| Seed | Outcome | Highest level | Lives | Score | Ticks | Target switches | Replans | Zappers | Defensive moves | Longest defense |
|---:|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 4225 | Completed Level 5 | 5 | 20 | 19,047 | 6,203 | 136 | 19 | 0 | 8 | 1 |
| 12345 | Completed Level 5 | 5 | 20 | 19,471 | 6,169 | 116 | 12 | 0 | 4 | 1 |
| 8675309 | Completed Level 5 | 5 | 20 | 19,383 | 5,997 | 140 | 16 | 0 | 4 | 1 |

Each seed repeated to the same outcome, ticks, remaining lives, and score.
No run entered Level 6, timed out, repeated target changes indefinitely, or
exhibited a prolonged rim-defense loop.

### Scoped regressions

Task-scoped movement, visible/headless Test Player, Level 7, Flipper, Tanker,
Super Zapper, playback, recording, and progression regressions:
**353 passed, 0 failed, 0 skipped**.

The pre-existing protected-CSV assertion
`HeadlessPlayerMilestone5Tests.CorrectedPilotCsvArtifactsPreserveSavedRowsAndStableSchemas`
was excluded because the baseline report identifies it as an unrelated
artifact-integrity failure. No protected artifact or test was modified.

### Build and repository checks

- Fresh non-incremental Release solution build: **PASS**
- Build warnings/errors: **0 / 0**
- Invalid seed process check: **PASS** (`-1` rejected with exit code 2)
- `--help` contains both visible-player and seed options: **PASS**
- `git diff --check`: **PASS**
- Interactive window launched during this task: **NO**
- Files staged: **NONE**
- Commit created: **NO**
- Push performed: **NO**

## Limitations

- Pulsar-specific strategy remains deferred as authorized.
- Fuseball prediction still cannot know future random lateral choices and retains
  the baseline deterministic no-future-RNG-read approximation.
- The Super Zapper fallback uses bounded conservative threat evaluation, not
  mathematical proof of unavoidable death.
- All three sampled seeds completed without deaths, but this does not guarantee
  every seed or visible timing condition.

## Manual Acceptance

**MANUAL ACCEPTANCE: PENDING**

Use the repository's actual project path:

```powershell
dotnet run --project C:\Users\nrnob\source\repos\Tempest\src\Tempest.Game -- --visible-test-player
dotnet run --project C:\Users\nrnob\source\repos\Tempest\src\Tempest.Game -- --visible-test-player --test-player-seed 4225
dotnet run --project C:\Users\nrnob\source\repos\Tempest\src\Tempest.Game -- --visible-test-player --test-player-seed 12345
dotnet run --project C:\Users\nrnob\source\repos\Tempest\src\Tempest.Game -- --visible-test-player --test-player-seed 8675309
```

Neal should evaluate rapid one-lane-per-tick movement, persistent complete
offensive maneuvers, accurate Flipper interception, obstructing-shot clearing,
rim defense, emergency-only Super Zapper use, natural Level 1-5 progression,
the stop after Level 5, and preservation of ordinary gameplay feel.

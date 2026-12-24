# Headless Full-Campaign Death Telemetry Report

## Executive Summary

Implemented development-only, opt-in death telemetry for the accepted adaptive
Test Player. The accepted controller policy was not changed and no production
gameplay, collision, movement, firing, RNG, progression, or damage behavior was
corrected.

The headless seed-4225 campaign completed Levels 1-99 in 150,407 simulation
updates (2,506.783 simulated seconds). The final validation run completed in
7.611 seconds wall clock with score 1,300,262 and 82 lives. It recorded three
deaths, all confirmed as Fuseball collisions. Repeating the same run produced
the same outcome, ticks, level, score, lives, death ticks, causes, locations,
and inputs.

**IMPLEMENTATION/INVESTIGATION PASS. No gameplay correction was implemented.**

## Starting State and Scope

- Branch/upstream: `master` / `origin/master`.
- Starting HEAD: `0c3ae7d1d18c26d3ed1b831c0e324fbf70b92ade`.
- The worktree was materially dirty before this milestone. Existing tracked and
  untracked controller, production, test, documentation, `.cursor`, AI-log,
  recording, and asset work was preserved.
- Baseline consulted:
  - `2026-12-22-global-offensive-rim-flipper-targeting-report.md`.
- No strategy refinement, production-mechanics correction, MAME work, image
  analysis, ROM inspection, interactive-game launch, staging, commit, or push
  occurred.

## Telemetry Design

- Death telemetry is opt-in. The visible adaptive Test Player retains its
  existing default path and does not collect it unless explicitly requested.
- `TempestGame` publishes the actual production lethal collision classification:
  EnemyProjectile, RimFlipper, Fuseball, Pulsar, Spike, other production
  collision, or UNKNOWN.
- Projectile deaths retain the production projectile and its source actor,
  lane, and height. The source map contains only currently relevant projectile
  references and is pruned during simulation.
- Existing player-shot-versus-enemy-projectile collision sites publish a
  read-only interception fact. Collision resolution and scoring are unchanged.
- `VisibleAdaptivePlayerController` maintains a fixed 160-decision rolling
  history. Each entry records global and level-relative tick, Blaster state,
  score/lives, Zapper and shot state, selected target, active plan/stage,
  intended input, actual gated input, relevant threats, and same-update
  projectile interceptions.
- A death event captures the production collision plus the pre-death decisions,
  then completes `lives before/after` when the normal 60-update life-loss point
  is reached.
- `HeadlessAdaptiveCampaignRunner` uses the accepted controller, preserves the
  12,000-update-per-level and total campaign bounds, and adds an explicit
  wall-clock timeout classification.
- `HeadlessAdaptivePlayerCli` adds the development command:

```powershell
dotnet run --project src\Tempest.Game -- `
  --headless-test-player --level 1 `
  --test-player-seed 4225 `
  --headless-timeout-seconds 300
```

## Files Changed

Task-owned additions and hunks:

- `src/Tempest.Game/Debug/AdaptivePlayerDeathTelemetry.cs`
- `src/Tempest.Game/Debug/HeadlessAdaptiveCampaignRunner.cs`
- `src/Tempest.Game/Debug/HeadlessAdaptivePlayerCli.cs`
- `src/Tempest.Game/Debug/VisibleAdaptivePlayerController.cs`
- `src/Tempest.Game/Debug/AdaptiveOffensivePlayer.cs`
- `src/Tempest.Game/Debug/DebugController.cs`
- `src/Tempest.Game/Program.cs`
- `src/Tempest.Game/TempestGame.cs`
- `tests/Tempest.Game.Tests/AdaptiveDeathTelemetryTests.cs`
- `AI-Logs/Prompts/2026-12-23-headless-full-campaign-death-telemetry-prompt.md`
- `AI-Logs/Reports/2026-12-23-headless-full-campaign-death-telemetry-report.md`

Pre-existing hunks in modified files were preserved.

## Full-Campaign Configuration and Result

- Starting level: 1.
- Terminal level: 99.
- Seed: 4225.
- Starting lives: 20.
- Damage: normal.
- Invincibility: disabled.
- Controller: existing accepted `AdaptiveOffensivePlayerPolicy`.
- Per-level bound: 12,000 simulation updates.
- Wall-clock bound: 300 seconds for the CLI run / 8 minutes per repeated test
  run.
- Outcome: completed through terminal Level 99.
- Total simulation updates: 150,407.
- Simulated gameplay duration: 2,506.783 seconds.
- Final wall-clock duration: 7.611 seconds for the measured repeated test's
  first run.
- Final score: 1,300,262.
- Final lives: 82, including normal campaign bonus lives.
- Death count: 3.

## Death Findings

### Level 79

- **Confirmed production cause:** Fuseball, original identity 23.
- Global tick / level tick: 113401 / 1277.
- Blaster and threat lane/depth: lane 4, depth 400.
- Lives: 68 to 67.
- Zappers available: 2.
- Active player shots: 4 / 10; reload remaining: 0.
- Selected target at the lethal decision: Spike; no active maneuver was
  reported in the final history.
- Immediate decisions: the Blaster was stationary with no fire or Zapper input
  during the final 12 captured decisions.
- Immediate threats included a rim Fuseball in lane 4, a deep Tanker in lane 4,
  an enemy projectile earlier in the window, and Spikes in nearby lanes.
- Tanker attack in the preceding 160 decisions: none.
- Classification:
  - Production fact: Fuseball caused the death.
  - Recorded controller fact: no movement/fire/Zapper command was issued in
    the final 12 decisions.
  - Unresolved: available history does not establish that an alternative was
    timing-safe or would have prevented the collision.

### Level 95

- **Confirmed production cause:** Fuseball, original identity 3.
- Global tick / level tick: 141971 / 949.
- Blaster and threat: lane 4, depth 400.
- Lives: 80 to 79.
- Zappers available: 2.
- Active player shots: 1 / 10; reload remaining: 0.
- Selected target: Pulsar; the final active maneuver was moving.
- Lethal update input used a `MouseDeltaX` spinner movement that moved the
  Blaster from lane 3 to lane 4, where the rim Fuseball was confirmed.
- Tanker attempt window: ticks 141906-141945, ending 26 updates before death.
- Tanker evidence:
  - 3 fire-command decisions.
  - 0 capacity-constrained updates.
  - 0 reload-constrained updates.
  - Tanker projectiles present on 2 of the attempt updates.
  - 0 player-shot projectile interceptions.
  - Last plan was 2 committed / 2 planned shots.
  - Observed Tanker height changed from 94 to 162.25.
- Classification:
  - Production fact: Fuseball caused the death.
  - Deterministic observation: the Tanker plan had completed its recorded
    2-shot commitment and ended before the controller selected/moved toward
    the Pulsar.
  - No evidence establishes that the Tanker attack caused or contributed to the
    Fuseball collision.

### Level 99

- **Confirmed production cause:** Fuseball, original identity 21.
- Global tick / level tick: 149790 / 1390.
- Blaster and threat lane/depth: lane 8, depth 400.
- Lives: 82 to 81.
- Zappers available: 2.
- Active player shots: 5 / 10; reload remaining: 0.
- Selected target at death: Tanker, although no Tanker maneuver remained active.
- Immediate decisions: the Blaster was stationary with no fire or Zapper input
  during the final 12 captured decisions.
- Tanker attempt window: ticks 149708-149775, ending 15 updates before death.
- Tanker evidence:
  - 4 fire-command decisions.
  - 0 capacity-constrained updates.
  - 4 reload-constrained updates.
  - Tanker projectiles were present on all 9 projectile-bearing attempt
    updates, with at most one in the relevant Tanker lane.
  - One production player-shot-versus-enemy-projectile interception occurred.
  - Last plan was 2 committed / 2 planned shots.
  - Observed Tanker height changed from 43.25 to 52.
- Classification:
  - Production fact: the Fuseball, not the projectile or Tanker, caused death.
  - Production fact: one player shot was intercepted by an enemy projectile
    during the prior Tanker attempt.
  - Recorded observation: reload was unavailable on four attempt updates and
    additional Tanker projectiles were present during the attempt.
  - The recorded 2/2 plan does not establish insufficient planned shots.
  - The attack ended 15 updates before death; the evidence does not establish
    premature release or that the attempt contributed to the later Fuseball
    collision.

## Controller-Limitation Assessment

No recorded death establishes a specific controller limitation:

- Level 79: a stationary rim collision, but no timing-safe alternative was
  established.
- Level 95: the controller moved into the confirmed Fuseball lane while
  pursuing a Pulsar, but the counterfactual has not been evaluated against the
  actual movement and collision timing.
- Level 99: a failed Tanker attempt context included reload pressure and one
  confirmed projectile interception, but the Tanker plan had reached 2/2
  committed shots and the final cause was a separate Fuseball.

These are deterministic observations, not avoidance claims.

## Determinism and Focused Validation

Focused telemetry contracts:

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Release --no-restore --filter "FullyQualifiedName~AdaptiveDeathTelemetryTests&Category!=AdaptiveFullCampaignTelemetry" --logger "console;verbosity=minimal" --blame-hang-timeout 3m
```

Result: **PASS - 7 passed, 0 failed.**

Covered:

- Actual production projectile cause and source actor.
- Explicit UNKNOWN for an unclassified development kill.
- Actual player-shot projectile interception.
- Global/level-relative ticks.
- 160-entry bounded rolling history.
- Telemetry-enabled and disabled adaptive state/policy equality.
- Explicit RNG-call-count equality with telemetry disabled and enabled.
- Explicit wall-clock timeout reporting.

Repeated full campaign:

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Release --no-restore --filter "Category=AdaptiveFullCampaignTelemetry" --logger "console;verbosity=detailed" --blame-hang-timeout 18m
```

Result: **PASS - repeated seed 4225 runs matched:**

- Completed-through-terminal outcome.
- 150,407 updates.
- Level 99.
- Score 1,300,262.
- 82 lives.
- Death levels/ticks 79/113401, 95/141971, 99/149790.
- Production Fuseball causes.
- Death identities, lanes/depths, lives, inputs, and Tanker summaries.

Focused frozen-strategy regressions:

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Release --no-restore --filter "FullyQualifiedName~VisibleAdaptivePlayerTests|FullyQualifiedName~PlayerDeathPresentationTests|FullyQualifiedName~AudioEventTests|FullyQualifiedName~Level1ProductionEnemyBulletRenderingTests|FullyQualifiedName~Level2CanFlipTests|FullyQualifiedName~RimPursuitTests|FullyQualifiedName~FuseballTerminalMovementTests|FullyQualifiedName~PulsarBehaviorProductionTests|FullyQualifiedName~Level4CandidateTests|FullyQualifiedName~ExitLaneControlTests|FullyQualifiedName~SuperZapperTests|FullyQualifiedName~LevelProgressionTests|FullyQualifiedName~DirectLevelStartupTests|FullyQualifiedName~Level81Through99ProductionTests" --logger "console;verbosity=minimal" --blame-hang-timeout 5m
```

Result: **PASS - 523 passed, 0 failed, 0 skipped.**

## Build and Diff Verification

Fresh non-incremental Release build:

```powershell
dotnet build TempestCSharp.slnx --configuration Release --no-incremental
```

Result: **PASS - 0 warnings, 0 errors.**

`git diff --check`: **PASS.** Only pre-existing line-ending warnings for
unrelated tracked documentation files were emitted.

## Remaining Uncertainties

- The report does not establish whether any death was avoidable.
- The 160-update window is a bounded diagnostic window, not a complete
  decision trace for the whole campaign.
- Tanker projectile presence and source are confirmed through production
  telemetry, but the reason a maneuver ended remains controller-policy state,
  not a root-cause conclusion.
- No additional seeds were run; seed 4225 produced the requested useful
  diagnostic examples and a deterministic repeat.
- The new telemetry is development-only. No durable behavior specification was
  changed because no gameplay behavior was accepted or modified.

## Git Disposition

- No staging, commit, push, stash, reset, clean, worktree creation, or
  interactive launch occurred.
- Existing unrelated tracked and untracked work remains preserved.
- Manual gameplay acceptance is not requested because this milestone changes no
  gameplay strategy or mechanics. Neal may review the telemetry and decide
  whether a later strategy-refinement milestone is warranted.

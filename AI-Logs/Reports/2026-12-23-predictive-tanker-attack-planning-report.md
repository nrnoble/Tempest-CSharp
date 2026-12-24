# Predictive Tanker Attack Planning Implementation Report

## Executive Summary

The adaptive Test Player now evaluates Tanker firing over the complete
planned shot interval rather than from a single current eligibility flag.
It combines exact firing-opportunity phase, Tanker holdoff, Tanker height and
movement, enemy-projectile capacity, existing obstructions, useful in-flight
Blaster shots, and planned reload spacing.

The candidate releases commitment after issuing the calculated sequence and
does not immediately repeat the same pursuit while useful Blaster shots are
still resolving. Target ranking, Tanker one-hit health, production firing, and
the accepted defensive/controller systems were not changed.

**MANUAL ACCEPTANCE: PENDING for predictive Tanker attack planning.**

## Starting State and Scope

- Branch/upstream: `master` / `origin/master`.
- Starting HEAD: `0c3ae7d1d18c26d3ed1b831c0e324fbf70b92ade`.
- Accepted baseline: Levels 1-99, with Level 99 terminal.
- The worktree was materially dirty before this task. Pre-existing tracked and
  untracked work was preserved.
- Scope: development-only adaptive controller, narrow read-only production
  firing-state exposure, focused tests, and this paired AI log.
- No staging, commit, push, interactive launch, MAME access, ROM/reference
  access, image analysis, or production gameplay modification occurred.

## Confirmed Limitation

The previous controller assigned a single safety shot when a Tanker was
currently firing-eligible. It did not project when a positive holdoff could
expire, whether the firing opportunity cadence crossed the shot-travel
interval, whether multiple eligible opportunities could occur, or whether
capacity could change. Existing obstructions and a possible current firing
event were also collapsed through a `Max(1, obstructionCount)` allowance.

This was the first incorrect planning assumption: current Tanker firing
eligibility did not represent possible fire over the full attack.

## Implementation

### Read-only production timing capture

- `EnemyFiringOpportunityScheduler` predicts exact future opportunity offsets
  from its fixed-point accumulator without advancing the scheduler.
- `TempestGame` exposes that prediction only to the debug snapshot.
- The adaptive snapshot now contains:
  - exact Tanker `ShotDelayTicks`;
  - future firing-opportunity offsets;
  - active-projectile capacity;
  - the level's Tanker/Flipper firing holdoff;
  - the level's enemy-projectile speed.
- No future RNG state or random outcome is inspected.

### Existing obstructions and in-flight shots

The existing lane/projectile interception geometry remains the source for
relevant current obstructions. Tanker planning now:

- counts each existing projectile once;
- ignores player shots already below the moving target because they cannot
  produce a useful hit;
- counts useful in-flight shots toward the initial commitment;
- includes projectile expiry and predicted player-shot clearing when
  evaluating future projectile capacity.

### Future Tanker-fire allowance

For each exact scheduled opportunity before the last predicted player-shot
impact:

1. The Tanker's post-update height and state must remain firing-eligible.
2. Positive holdoff is decremented only on eligible firing opportunities.
3. A ready actor can create a possible projectile if capacity is available.
4. A possible projectile is counted only if its predicted path can meet a
   planned or already-useful Blaster shot before that shot reaches the
   Tanker.
5. A counted possible firing event reloads the production holdoff for
   subsequent opportunities.

The random branch remains unknown. A possible firing event receives a
safety allowance; the planner does not claim that the event will occur.
Planning iterates to stability and is bounded by the existing ten-shot player
capacity. If the complete plan exceeds that capacity, the target is not
treated as practically attackable in that decision.

### Execution and release

The selected `AdaptiveOffensiveManeuver` keeps its original calculated
`PlannedShots` and `CommittedShots` even when later snapshots would produce a
different recommendation. Shots remain subordinate to normal reload,
capacity, route, and defensive safety checks.

After the final planned shot is issued:

- commitment is released immediately;
- the controller does not wait for impact;
- the same Tanker is temporarily excluded while useful Blaster shots from the
  completed plan remain in flight;
- it can become a normal target again once those shots resolve.

## Files Changed

- `src/Tempest.Game/Gameplay/EnemyFiringGovernor.cs`
- `src/Tempest.Game/TempestGame.cs`
- `src/Tempest.Game/Debug/AdaptiveOffensivePlayer.cs`
- `tests/Tempest.Game.Tests/EnemyFiringGovernorTests.cs`
- `tests/Tempest.Game.Tests/VisibleAdaptivePlayerTests.cs`
- `AI-Logs/Prompts/2026-12-23-predictive-tanker-attack-planning-prompt.md`
- this report

## Deterministic Tanker Evidence

The prior investigation's exact Tanker sequences are not an immutable
same-state baseline: the corrected planner changes gameplay before later
Tanker identities are encountered. The candidate was therefore compared at
the plan/encounter level rather than by requiring the same later RNG state.

Representative Level 65 candidate encounters from a bounded
session-observer run:

- Tanker `10005`: initial height 80, holdoff 10, two relevant existing
  lane projectiles, plan 4 = one Tanker hit + two obstructions + one future
  fire allowance. It was destroyed at tick 208 without an observed
  Tanker-source interception in the completed candidate sequence.
- Tanker `10012`: initial height 43.25, holdoff 7, one relevant existing lane
  projectile, plan 3 = one hit + one obstruction + one future allowance. It
  was destroyed at tick 548 without an observed Tanker-source interception.
- Tanker `10016`: initial height 20.5, holdoff 0, no existing lane
  obstruction, plan 3 from the future opportunity window. Its firing sequence
  was issued as one committed maneuver and it was destroyed at tick 703.

Focused execution tests establish that each planned shot is issued, the
committed count does not shrink when later planning state changes, the
sequence releases at completion, unresolved duplicate pursuit is suppressed,
and a surviving Tanker is reconsidered normally after impact resolution.

## Validation

### Focused Tanker and controller tests

Command:

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --filter "FullyQualifiedName~VisibleAdaptivePlayerTests|FullyQualifiedName~EnemyFiringGovernorTests" --no-restore --verbosity minimal
```

Result: **PASS** - 193 passed, 0 failed.

Covered:

- current/future holdoff expiry;
- conclusive non-expiry before impact;
- leaving the firing-eligible height region;
- exact scheduler prediction;
- full capacity and capacity reopening;
- one and multiple possible future projectiles;
- existing and future obstruction accounting;
- useful in-flight player shots;
- no double commitment;
- fixed commitment through target-state changes;
- release, unresolved-shot suppression, and later normal reconsideration;
- Tanker priority and one-hit required health.

### Focused regression protection

The selected Level 65-99, Tanker cargo/projectile, exit routing, direct
startup, and Super Zapper classes completed with:

**PASS** - 310 passed, 0 failed.

### Bounded Level 65-99 campaign

Configuration:

- Start: Level 65.
- Terminal: Level 99.
- Seed: 4225.
- Starting lives: 20.
- Normal damage; invincibility disabled.
- Per-level bound: 12,000 updates.
- Runner timeout: 300 seconds.
- Outer process bound: 360 seconds.

Command:

```powershell
dotnet run --project src\Tempest.Game -- `
  --headless-test-player --level 65 `
  --test-player-seed 4225 `
  --headless-timeout-seconds 300
```

Result: **PASS**

- Outcome: completed through terminal Level 99.
- Highest level: 99.
- Deaths: 0.
- Final score: 587088.
- Final lives: 49.
- Simulation updates: 62,850.
- Simulated gameplay: 1,047.5 seconds.
- Runner wall-clock: 5.082 seconds.
- Outer process wall-clock: 6.565 seconds.

The accepted baseline was 62,604 updates, score 545165, and 47 lives. The
candidate changes deterministic strategy and must not be judged by score
alone; its improved Tanker behavior is evidenced by the focused attack-plan
contracts and the representative single-maneuver destruction observations.

### Build and diff

- Fresh Release rebuild: **PASS** - 0 warnings, 0 errors.
- `git diff --check` on task paths: **PASS**.
- Full `git diff --check`: **PASS**, with only pre-existing LF/CRLF warnings
  in unrelated documentation.
- No staging, commit, or push occurred.

## Preserved Behavior

- Tanker targeting score and priority remain unchanged.
- Tankers still require one successful Blaster hit.
- Production enemy firing cadence, holdoff, RNG, capacity, projectile
  collision, and Tanker lifecycle are unchanged.
- Rim-Flipper offense/final-step safety, Fuseball prediction/safety, Spiker
  interception, Pulsar behavior, safe exit, cargo release, and Super Zapper
  regression tests remain passing.

## Remaining Limitations

- Future Tanker random outcomes remain intentionally unknown; the allowance
  is a bounded safety possibility, not a prediction of an actual fire.
- Representative campaign identities shifted after earlier planner decisions,
  so exact later-state before/after Tanker comparisons require a separately
  captured identical-state checkpoint.
- This report establishes mechanical and deterministic correctness only.
  Perceptual attack effectiveness and timing remain subject to Neal's manual
  acceptance.

## Manual Acceptance Commands

Level 65, seed 4225:

```powershell
dotnet run --project src\Tempest.Game -- --visible-test-player --level 65 --test-player-seed 4225
```

Level 65, half speed:

```powershell
dotnet run --project src\Tempest.Game -- --visible-test-player --level 65 --speed 0.5 --test-player-seed 4225
```

Lower-level production Tanker observation (Level 3):

```powershell
dotnet run --project src\Tempest.Game -- --visible-test-player --level 3 --test-player-seed 4225
```

The commands were not launched. **MANUAL ACCEPTANCE: PENDING for predictive
Tanker attack planning.**

## Disposition

Candidate implementation and focused validation are complete. No Git closeout
was performed. Next unsupported level remains Level 100+; Levels 1-99 stay the
accepted regression baseline outside this focused, unaccepted controller
correction.

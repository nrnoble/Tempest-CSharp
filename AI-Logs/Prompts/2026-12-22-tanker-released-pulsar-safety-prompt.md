# Tempest C#: Adaptive Test Player, Tanker-Released Pulsar Safety

## Objective

Correct the adaptive visible Test Player's safety weakness when destroying a
Tanker releases Pulsar cargo. Anticipate predictable releases, including
destruction by player shots already in flight, through the shared complete-route
maneuver planner.

This is a focused safety correction. Preserve the accepted Levels 1-48
controller baseline and every production gameplay mechanic.

## Required behavior

- Identify typed Tanker cargo from existing production state before destruction.
- Verify release capacity, source lanes, activation timing, pulse-clock sharing,
  movement state, and whether a grace interval exists.
- Use current production behavior as the Test Player authority.
- Predict release from a planned Tanker attack, existing player shots, and
  natural release where predictable.
- Include neighboring cargo lanes and the exact shared destructive-pulse phase
  in complete-route safety.
- Revalidate the active route immediately when released Pulsars appear.
- Keep the Tanker's original lane as a legitimate option when it is actually
  safe; do not treat it as universally safe.
- Preserve Tanker priority, established Pulsar offense/avoidance, Flipper,
  Fuseball, Spiker, movement, Super Zapper, and CLI behavior.
- Do not modify production cargo release, movement, timing, collision, supply,
  identity lifecycle, tube geometry, recording formats, MAME, or reference
  assets.
- Keep visible Test Player support at Levels 1-48; Level 49 remains unsupported.
- Do not launch the interactive game, inspect images, use future RNG, stage,
  commit, or push.

## Validation and reporting

Add focused cargo, pulse-timing, route-safety, in-flight-shot, immediate
revalidation, original-lane, and regression coverage. Run bounded deterministic
gameplay with explicit tick limits and report seed, level, cargo lanes, phase,
player lanes, route changes, collisions/lives, zap usage, and outcome.

Run the focused controller/production regression selection, a fresh
non-incremental Release build, and `git diff --check`. Preserve the materially
dirty starting worktree and all unrelated tracked/untracked work.

Provide a paired implementation report with production-code facts separated
from manual observations and hypotheses. Mark:

**MANUAL ACCEPTANCE: PENDING for the Tanker-released Pulsar safety correction.**

Provide these verified manual commands without launching them:

```powershell
dotnet run --project src\Tempest.Game -- --visible-test-player --level 33
dotnet run --project src\Tempest.Game -- --visible-test-player --level 33 --speed 0.5
dotnet run --project src\Tempest.Game -- --visible-test-player --level 40 --test-player-seed 12345
dotnet run --project src\Tempest.Game -- --visible-test-player --level 48
```

TEMPEST-END-TANKER-RELEASED-PULSAR-SAFETY

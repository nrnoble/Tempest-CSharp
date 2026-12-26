# ROM-Backed Arcade Transition Rendering Implementation

Status: **CANDIDATE IMPLEMENTATION - AUTOMATED PASS / MANUAL ACCEPTANCE PENDING**

## Executive summary

The placeholder 288-point screen-space field and smoothstep 181-update approach
were replaced by one transition model driven by ROM star-cloud state and the
ROM 54-update approach sequence. Ordinary gameplay rendering remains on the
existing projection path. No commit, push, staging, interactive launch, or
image/video capture occurred.

## Files changed

Production:

- `src/Tempest.Game/Levels/LevelApproach.cs`
- `src/Tempest.Game/Rendering/TransitionStarfield.cs`
- `src/Tempest.Game/Rendering/CyclePaletteResolver.cs`
- `src/Tempest.Game/Rendering/VectorRenderer.cs`
- `src/Tempest.Game/TempestGame.cs`

Focused contracts:

- `tests/Tempest.Game.Tests/TransitionPresentationTests.cs`
- `tests/Tempest.Game.Tests/LevelApproachTests.cs`
- `tests/Tempest.Game.Tests/LevelProgressionTests.cs`
- `tests/Tempest.Game.Tests/StartLevelTests.cs`
- `tests/Tempest.Game.Tests/DisplayConfigurationTests.cs`
- `tests/Tempest.Game.Tests/BlasterScaleRegressionTests.cs`

## ROM-backed behavior

- Implemented the exact four cumulative vector programs: 23, 20, 21, and 20
  commands at `$3628`, `$36DE`, `$3780`, and `$382A`.
- Implemented the eight-slot pattern `1,2,3,4,1,2,3,4`, with maximum 168
  submitted commands.
- Initial depths match `$03FE-$0405`: seven zero slots followed by `$F0`.
- Slots decrement by seven, recycle while active, propagate through the `$D5`
  threshold, stop recycling after logical approach update 12, and expire whole
  clouds below `$10`.
- Incoming-tube depth consumes `$500` of global ROM-equivalent distance in 54
  fixed `$18` increments. A shared deterministic clock preserves state across
  exit and approach.
- Star colors use the ROM role structure and the existing destination-level cycle
  palette translations. Exits 1-4 remain blue.
- The incoming tube reuses ordinary geometry and the existing projector; the
  Blaster remains on that rim and accepts spinner movement. Fire and Super Zapper
  restrictions are unchanged.

## Project translation decisions

- **Timebase:** 54 ROM logical approach updates are distributed deterministically
  over 157 C# presentation ticks. Together with ROM-threshold exit activation,
  the measured candidate first-star-to-arrival interval remains approximately
  four seconds at 60 Hz.
- **Host depth:** the ROM `$500` approach span maps to the accepted 960 distant
  depth offset. This is transition-only.
- **Star projection:** ROM `$FFE8` camera depth is represented as a positive
  24-unit distance and projected with a shared transition-specific scale of 70.
  Exact mathbox-to-host conversion remains a visual uncertainty; no per-level
  fitting constants were added.
- Host RGB values remain the project's existing palette-role translations;
  hardware color equivalence is not claimed.

## Validation

Focused command:

```powershell
dotnet test tests/Tempest.Game.Tests/Tempest.Game.Tests.csproj --no-restore --filter "FullyQualifiedName~TransitionPresentationTests|FullyQualifiedName~LevelApproachTests|FullyQualifiedName~StartLevelTests|FullyQualifiedName~LevelProgressionTests|FullyQualifiedName~BlasterPresentationTests|FullyQualifiedName~BlasterScaleRegressionTests|FullyQualifiedName~GameplayInputTests|FullyQualifiedName~ExitLaneControlTests|FullyQualifiedName~DisplayConfigurationTests|FullyQualifiedName~GameplayRecordingTests|FullyQualifiedName~GameplayPlaybackTests|FullyQualifiedName~Level81Through99ProductionTests"
```

Result: **PASS — 373 tests, 0 failed.**

Release command:

```powershell
dotnet build TempestCSharp.slnx --no-incremental -c Release
```

Result: **PASS — 0 warnings, 0 errors.**

`git diff --check`: **PASS.**

Coverage includes exact cloud data, slot lifecycle, deterministic projection,
roughly four-second composition, 54 logical updates, ordinary projection
preservation, Blaster attachment/input, all 16 canonical destination shapes,
cycle-boundary palettes, progression, playback/recording, and input/presentation
regressions. No broad suite, seed sweep, or death stress test was run.
The focused terminal campaign contracts also verify existing Level 99 behavior.

## Manual launch scenarios

Use the existing production campaign selectors and normal wave completion:

```powershell
# Level 1 -> 2; blue stars and enclosed approach
dotnet run --project src\Tempest.Game -- --start-level 1 --lives 10 --invincible

# Level 4 -> 5
dotnet run --project src\Tempest.Game -- --start-level 4 --lives 10 --invincible

# Level 5 -> 6; first multicolor transition
dotnet run --project src\Tempest.Game -- --start-level 5 --lives 10 --invincible

# Level 7 -> 8; representative open-tube approach
dotnet run --project src\Tempest.Game -- --start-level 7 --lives 10 --invincible

# Level 11 -> 12; representative enclosed-tube approach
dotnet run --project src\Tempest.Game -- --start-level 11 --lives 10 --invincible

# Level 16 -> 17; shape-cycle boundary and destination palette-cycle change
dotnet run --project src\Tempest.Game -- --start-level 16 --lives 10 --invincible
```

Each command requires completing the selected wave normally to observe its exit
and incoming approach. `--invincible` is the established development-only option
for manual visual inspection; it does not change enemy or transition timing.

## Remaining uncertainty and acceptance

The exact host interpretation of the ROM mathbox star scale, star distribution
after clipping, and host RGB translation remain visually unresolved. Automated
tests establish state and geometry contracts only; they do not claim arcade
visual equivalence.

Manual acceptance: **PENDING.**

## Repository disposition

- Starting HEAD and upstream matched
  `cd6add904f85806f5670e85c6a3895d024327581` / `origin/master`.
- Only the listed transition implementation/tests and this prompt/report pair
  were changed by this milestone.
- Index remained empty; no staging, commit, or push occurred.
- Pre-existing untracked `.cursor`, AI-Logs, MAME plan, and test-result material
  was preserved.

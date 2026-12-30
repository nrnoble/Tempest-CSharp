# Open-Tube Flipper Interior-Rotation Correction

**Disposition:** PARTIAL
**Task class:** Correction / candidate implementation
**Manual acceptance:** PENDING
**Completion token:** `TEMPEST-END-CSHARP-FLIPPER-INTERIOR-ROTATION`

## Executive summary

The confirmed Level 9 and Level 10 exterior-arc defect is corrected in the shared
directed-lane transition calculation. Open tubes now use the winding of their
implicit closed outline to choose the tube-interior arc; the closing chord remains
non-playable and is not added to tube geometry or rendering.

Focused geometry, continuity, rendered-body, turn-rate, affected-level, and
closed-tube regressions pass. The fresh Release build is clean. The bounded full
Debug suite was canceled after more than nine minutes because unrelated tests had
already failed, so the overall disposition remains **PARTIAL**, not PASS.

## Starting state and authority

- Repository: `C:\Users\nrnob\source\repos\Tempest`
- Branch/tracking: `master...origin/master`
- Starting HEAD: `37316e5e9fcaa3fd45b2ce79c0284202c9dcd149`
- Pre-existing tracked change preserved: `tests/Tempest.Game.Tests/AttractModeTests.cs`
- Pre-existing untracked material preserved, including `.cursor/`, AI logs, and
  `tests/Tempest.Game.Tests/TestResults/`.
- The separate M28C report was not present in this C# repository. The C++ repository
  was not accessed or modified.
- Evidence basis: the current production C# Level 9/10 geometry and confirmed manual defect.

## Root cause

`CalculateDirectedLaneTransition` used the closed-tube interior-angle formula for
continuous tubes but a separate legacy reference-angle heuristic for every open
tube. That heuristic selected the exterior complement for alternating and curved
open-tube hinges.

For Level 9 lane 5 → 4:

- Legacy sweep: 270°.
- Implicit-interior sweep: 90°.

For Level 10 lane 5 → 4:

- Legacy sweep: 200.740756°.
- Implicit-interior sweep: 159.259244°.

The shared error was not a camera, tube-geometry, Flipper program, or movement-speed
problem.

## Corrected formula and behavior

For open tubes, `ClockwiseLaneIndexDelta` supplies the winding established by the
implicit closing chord (with the existing horizontal Level 11 fallback). For
continuous tubes, the prior source-lane/lobe-aware winding remains in use, preserving
Level 16 self-touching lobe behavior.

Given incoming edge `I` and outgoing edge `O` at the hinge:

```text
signedTurn = atan2(cross(I, O), dot(I, O))
interiorSweep = 180 - windingSign * signedTurn
logicalSignedSweep = direction > 0 ? -interiorSweep : interiorSweep
spatialSweep = direction * windingSign * interiorSweep
```

The moving endpoint rotates by the selected spatial sweep while its radius
interpolates from the source-free endpoint to the destination-free endpoint.
Progress `0` and `1` remain exact lane endpoints. Progress `0.999` remains on the
independent curved path and does not snap early.

## Independent numerical expectations

| Level | Transition | Direction | Interior magnitude | Spatial signed sweep |
|---|---:|---:|---:|---:|
| 9 | 5 → 4 | +1 | 90° | -90° |
| 9 | 4 → 5 | -1 | 90° | +90° |
| 10 | 5 → 4 | +1 | 159.259244° | -159.259244° |
| 10 | 4 → 5 | -1 | 159.259244° | +159.259244° |

Representative shared-open checks:

- Level 8, 7 → 6: 110.556045°.
- Level 11, 5 → 4: 180° (unchanged).
- Level 14, 5 → 4: 144.782407°.
- Level 15, 6 → 5: 91.545066°.

Closed snapshots:

- Level 12, 5 → 4: 116.382211° (unchanged).
- Level 16, 7 → 8: 180° with the established ROM shared-center path (unchanged).

## Changed paths

- `src/Tempest.Game/Levels/Level.cs`
  - Uses implicit winding for open-tube interior angle and spatial sweep selection.
  - Removes the legacy open-tube reference-angle heuristic.
- `tests/Tempest.Game.Tests/OpenTubeFlipperInteriorRotationTests.cs`
  - Independent Level 9/10 sweeps and endpoints at 25%, 50%, 75%, and 99.9%.
  - Immediate-before-completion/no-snap checks.
  - All legal Level 9/10 endpoint and interior checks.
  - Complete six-line rendered Flipper geometry below and at the rim.
  - Below-rim and rim turn-rate protection in both directions.
  - Representative Levels 8/11/14/15 and closed Levels 12/16.
- This prompt/report pair.

No tube definition, rendering calibration, movement program, lane selection, firing,
Tanker, Spiker, Fuseball, scoring, Super Zapper, audio, or C++ path was changed.

## Automated validation

### Focused correction suite — PASS

Command:

```text
dotnet test .\tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Debug --filter "FullyQualifiedName~OpenTubeFlipperInteriorRotationTests|FullyQualifiedName~DirectedRotationInvestigationTests" --nologo
```

Result: 39/39 passed.

### Affected level and shared regressions — PASS

Command:

```text
dotnet test .\tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Debug --filter "FullyQualifiedName~Level8ProductionTests|FullyQualifiedName~Level9ProductionTests|FullyQualifiedName~DiagnosticLevel10Tests|FullyQualifiedName~Level11ProductionCorrectionTests|FullyQualifiedName~Level12ProductionTests|FullyQualifiedName~Level14ProductionTests|FullyQualifiedName~Level15TubeCandidateTests|FullyQualifiedName~Level16GeometryTests|FullyQualifiedName~Level16RomFlipperTransitionTests|FullyQualifiedName~RimPursuitTests|FullyQualifiedName~OpenTubeFlipperInteriorRotationTests|FullyQualifiedName~DirectedRotationInvestigationTests" --nologo
```

Result: 191/191 passed.

### Fresh Release build — PASS

Command:

```text
dotnet build .\TempestCSharp.slnx --configuration Release --no-restore --no-incremental --nologo
```

Result: succeeded with 0 warnings and 0 errors in 6.20 seconds.

### Diff hygiene — PASS

`git diff --check` produced no errors.

### Full Debug suite — CANCELED / PARTIAL

Command:

```text
dotnet test .\tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Debug --no-restore --nologo
```

The run exceeded nine minutes and was stopped. Before cancellation, unrelated
failures were reported in:

- `BonusLifeTests.BonusLivesComposesWithExistingStartupAndRecordingOptions`
- `Level4CandidateTests.SpikeExitShotsHitOnlyPersistentSpikesAndCanPreventExitCollision`
- `Level4CandidateTests.SpikeExitClearsShortSpikeBeforeContactWhileFireIsHeld`
- `SimulationTests.ExitDelayWaitsTwentyOneUpdatesAndIgnoresInput`
- `SimulationTests.ExitRendererSwitchesFromCircleToSquareAtTheProgressionCommit`
- `SimulationTests.ExitPhaseTwoAcceleratesKAfterOneHundred`
- `SimulationTests.ExitPhaseOneChangesOffsetAndDepthForExactlyTwentyThreeTicks`

These areas were outside this correction and the bounded affected suites passed.
The incomplete broad run is preserved as a validation limitation rather than being
retried without a concrete reason.

## Manual acceptance handoff

Run from the repository root:

Level 9 below-rim observation:

```text
dotnet run --project .\src\Tempest.Game\Tempest.Game.csproj --configuration Debug -- --level 9 --invincible --lives 9 --speed 0.5
```

Level 9 rim observation uses the same launch after Flippers reach the rim:

```text
dotnet run --project .\src\Tempest.Game\Tempest.Game.csproj --configuration Debug -- --level 9 --invincible --lives 9 --speed 0.5
```

Level 10 below-rim observation:

```text
dotnet run --project .\src\Tempest.Game\Tempest.Game.csproj --configuration Debug -- --level 10 --invincible --lives 9 --speed 0.5
```

Level 10 rim observation uses the same launch after Flippers reach the rim:

```text
dotnet run --project .\src\Tempest.Game\Tempest.Game.csproj --configuration Debug -- --level 10 --invincible --lives 9 --speed 0.5
```

Representative open regressions:

```text
dotnet run --project .\src\Tempest.Game\Tempest.Game.csproj --configuration Debug -- --level 8 --invincible --lives 9 --speed 0.5
dotnet run --project .\src\Tempest.Game\Tempest.Game.csproj --configuration Debug -- --level 11 --invincible --lives 9 --speed 0.5
dotnet run --project .\src\Tempest.Game\Tempest.Game.csproj --configuration Debug -- --level 14 --invincible --lives 9 --speed 0.5
dotnet run --project .\src\Tempest.Game\Tempest.Game.csproj --configuration Debug -- --level 15 --invincible --lives 9 --speed 0.5
```

Representative closed regressions:

```text
dotnet run --project .\src\Tempest.Game\Tempest.Game.csproj --configuration Debug -- --level 12 --invincible --lives 9 --speed 0.5
dotnet run --project .\src\Tempest.Game\Tempest.Game.csproj --configuration Debug -- --level 16 --invincible --lives 9 --speed 0.5
```

## Final Git disposition

Final `git status --short --branch`:

```text
## master...origin/master
 M src/Tempest.Game/Levels/Level.cs
 M tests/Tempest.Game.Tests/AttractModeTests.cs
?? AI-Logs/Prompts/2026-12-30-flipper-interior-rotation-correction-prompt.md
?? AI-Logs/Reports/2026-12-30-flipper-interior-rotation-correction-report.md
?? tests/Tempest.Game.Tests/OpenTubeFlipperInteriorRotationTests.cs
```

The status also retained the many pre-existing untracked `.cursor/`, AI-Log,
MAME-plan, and test-result artifacts shown at closeout. `AttractModeTests.cs` is
the pre-existing tracked modification and was not changed by this task. The index
is clean; nothing was staged, committed, or pushed.

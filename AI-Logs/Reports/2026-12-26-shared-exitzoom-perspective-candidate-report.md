# Shared ExitZoom Perspective Correction Candidate

Date: 2026-12-26

## Executive summary

**CANDIDATE IMPLEMENTATION PASS.** One shared ExitZoom presentation progression
was implemented. Gameplay simulation remains on the accepted travel schedule;
the rendered Blaster depth and camera K/ZOffset now consume one normalized,
accelerating progress source.

No per-level correction, viewport clamp, Blaster screen-space pin, ROM
projection emulator, durable behavior-document update, interactive launch,
stage, commit, or push occurred. Manual visual acceptance is pending.

## Starting state

- Branch: `master`
- Upstream: `origin/master`
- Starting HEAD: `af2168be5873dd71c050110f2239265119afe3df`
- Starting index/tracked worktree: clean.
- Large pre-existing untracked material was preserved under `.cursor/`,
  `AI-Logs/`, `TEMP/`, `UserData/`, test results, and other paths.
- Source authority: the active worktree and the completed
  `2026-12-26-all-16-tube-exit-perspective-investigation-report.md`.

## Shared progress model

The simulation still moves `Player.Depth` by the accepted 3.0 units for the
first 69 units, then 3.2 units, and completes below depth 10 after the same
124 updates. This physical depth remains authoritative for Spike collision,
shots, completion, movement input, and recording behavior.

Presentation progress is:

```text
p = clamp((400 - Player.Depth) / 390, 0, 1)
q = (p + 2.5 * p * p) / 3.5
presentedPlayerDepth = 400 - 390 * q
```

`q` is the normalized cumulative constant-acceleration translation of the ROM
principle. The ROM starts `zoomspd` at `$0200`, adds `$50` in the applicable
shared target range, and uses the same zoom value for player along-coordinate
and global depth. The ratio 2.5 is a C# **PROJECT TRANSLATION** that preserves the
ROM's accelerating shape without copying 6502 timing.

The existing C# camera sequence is divided at `q = 0.5`:

- `q = 0`: K 70, ZOffset 5.
- First half: K 70; ZOffset advances 5 to -41.
- Second half: ZOffset -41; K advances 70 to 442.
- `q = 1`: the legacy endpoint K 442, ZOffset -41.

The Blaster and both camera phases therefore consume the same deterministic
presentation sample. Focal compensation remains a registration layer after
projection and continues to latch the accepted closed/open opening landmark.

## Differences from the previous C# model

Previously:

- Blaster presentation used linear physical `Player.Depth`.
- ZOffset used a separate fixed 23-update decrement.
- K used a separate piecewise increment.
- The three schedules did not represent one coordinated accelerating depth
  state.

Now:

- Physical `Player.Depth` is unchanged.
- Rendered Blaster depth is accelerated independently of collision state.
- ZOffset and K are sampled from the same normalized progress.
- The onset and terminal camera states are preserved.
- The old early K/Z excursion is no longer reached while the Blaster has only
  completed a small portion of the coordinated presentation curve.

## Source and test changes

- Added shared presentation sample/progression:
  `src/Tempest.Game/Rendering/ExitZoomPresentationProgress.cs`
- Wired camera presentation into
  `src/Tempest.Game/TempestGame.cs`
- Wired presentation-only Blaster depth into
  `src/Tempest.Game/Rendering/VectorRenderer.cs`
- Added all-shape/candidate coverage:
  `tests/Tempest.Game.Tests/ExitZoomPresentationProgressTests.cs`
- Updated simulation, focal, and scale contracts:
  - `ExitLaneControlTests.cs`
  - `ExitZoomFocalCompensationTests.cs`
  - `BlasterScaleRegressionTests.cs`

## Deterministic all-shape results

**PASS:** Levels 1-16 each retained canonical geometry ownership and produced
finite tube and Blaster coordinates at candidate samples 400, 331, 250, 171,
50, and 11. The existing mapped-opening contract was extended to Level 16.

**PASS:** normalized and accelerated progress were monotonic; all samples were
finite; progress started at 0/70/5 and ended at 1/442/-41.

**PASS:** camera phase continuity was within 0.01 for a 0.002-depth window
around the transition.

**PASS:** ordinary Playing presentation continued to use the normal projected
rim depth and did not consume ExitZoom progress.

## Levels 12-14 candidate versus legacy

Values are logical screen-space Blaster-line measurements. Tick counts are
legacy host exit ticks; camera and depth values are deterministic presentation
samples. No visual improvement claim is made.

| Level | Tick | Legacy center | Candidate center | Center delta | Legacy K/Z | Candidate K/Z |
|---|---:|---:|---:|---:|---:|---:|
| 12 | 0 | (192.36, 373.00) | (192.36, 373.00) | 0.00 | 70 / 5 | 70 / 5 |
| 12 | 23 | (-245.42, -6.18) | (230.86, 428.26) | 644.65 | 70 / -41 | 70 / -1.708 |
| 12 | 63 | (-564.71, 1.28) | (235.57, 474.09) | 929.52 | 200 / -41 | 70 / -25.045 |
| 12 | 123 | (-837.34, 427.34) | (-835.69, 425.37) | 2.57 | 440 / -41 | 438.734 / -41 |
| 13 | 0 | (275.74, 650.87) | (275.74, 650.87) | 0.00 | 70 / 5 | 70 / 5 |
| 13 | 23 | (13.29, 1038.20) | (298.76, 622.47) | 504.31 | 70 / -41 | 70 / -1.708 |
| 13 | 63 | (-178.77, 1393.93) | (301.49, 629.06) | 903.15 | 200 / -41 | 70 / -25.045 |
| 13 | 123 | (-343.73, 1805.85) | (-342.74, 1803.52) | 2.54 | 440 / -41 | 438.734 / -41 |
| 14 | 0 | (400.00, 550.95) | (400.00, 550.95) | 0.00 | 70 / 5 | 70 / 5 |
| 14 | 23 | (400.00, 926.56) | (400.00, 485.31) | 441.25 | 70 / -41 | 70 / -1.708 |
| 14 | 63 | (400.00, 1158.19) | (400.00, 460.22) | 697.97 | 200 / -41 | 70 / -25.045 |
| 14 | 123 | (400.00, 1359.58) | (400.00, 1358.26) | 1.32 | 440 / -41 | 438.734 / -41 |

At the shared tick-23 and tick-63 samples, all three primary targets remain in
the portrait composition rather than following their previous large early
excursion. Both paths converge at the late endpoint; maximum late line deltas
were 2.80 (Level 12), 2.81 (Level 13), and 1.41 (Level 14).

## Accepted controls: Levels 5, 8, and 9

Fixed opening registration was retained at every candidate tick. Onset delta
was 0 for all three controls. At tick 123, center deltas were 0.11, 2.93, and
2.85 respectively.

Intermediate trajectories changed materially:

| Level | Tick 23 center delta | Tick 63 center delta |
|---|---:|---:|
| 5 | 5.61 | 126.08 |
| 8 | 845.57 | 1420.82 |
| 9 | 953.76 | 1508.65 |

For Levels 8 and 9, the accepted old exit moved far beyond the portrait during
the early K/Z path; the candidate stays near the tube before converging late.
This is a material composition change and requires Neal's regression comparison.
The focal rule itself remains unchanged: the mapped opening is fixed.

## Validation

- **PASS:** focused Debug run, 95 passed, 0 failed.
- **PASS:** bounded Release run covering shared progress, exit travel, focal
  compensation, Blaster scale, all 16 shapes, and transitions: 120 passed,
  0 failed, 0 skipped.
- **PASS:** `dotnet build .\TempestCSharp.slnx --configuration Release
  --no-incremental --no-restore --verbosity minimal`
  - 0 warnings, 0 errors, 2.65 seconds.
- **PASS:** source diffs remained localized to ExitZoom presentation and its
  focused tests.
- **NOT RUN / intentionally excluded:** broad headless campaigns, recordings,
  image/frame inspection, and interactive gameplay.

## Remaining uncertainties

- No automated or numerical result establishes visual arcade equivalence.
- The shared 2.5 acceleration and midpoint camera split are a project
  translation of ROM coordination, not a complete ROM projection model.
- Material intermediate changes on accepted Levels 5, 8, and 9 require manual
  control comparison.
- Exit visibility is not treated as a pass condition; late off-screen behavior
  remains possible and is not clamped.

## Manual acceptance handoff

Manual acceptance: **PENDING**.

```powershell
dotnet run --project .\src\Tempest.Game\Tempest.Game.csproj -- --start-level 12 --atari-presentation
dotnet run --project .\src\Tempest.Game\Tempest.Game.csproj -- --start-level 13 --atari-presentation
dotnet run --project .\src\Tempest.Game\Tempest.Game.csproj -- --start-level 14 --atari-presentation
```

Compare Blaster/tube registration, apparent camera movement, sudden changes,
and LevelApproach handoff against MAME. Regression controls are Levels 5, 8,
and 9; optional shared controls are Levels 7 or 16 and 11 or 15.

## Repository disposition

No staging, commit, or push. The candidate and paired AI-Logs remain in the
working tree. Pre-existing tracked/untracked state was preserved; no protected
image, recording, ROM, `TEMP/`, `UserData/`, or private scratchpad material was
modified.

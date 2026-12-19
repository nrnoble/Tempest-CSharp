# Full Arcade-Style Attract Mode Implementation Report

## Executive summary

**Disposition: PARTIAL - CANDIDATE IMPLEMENTED; FULL-SUITE VALIDATION NOT GREEN; MANUAL ACCEPTANCE PENDING.**

The authorized attract-mode candidate is implemented. No-argument application startup enters the specified fixed-tick sequence, all four supplied recordings restore and play through their natural endpoints, the accepted leaderboard is reused display-only, the supplied PNG is fitted without stretching, and R/P start interruption creates an isolated fresh Level 1 game. Accepted CLI workflows remain on the existing path.

Focused attract and integration tests pass, as does a fresh Release build. The full Release suite has 23 failures in unrelated existing Level 15/16/26/200, movement, firing-pilot, and headless-player tests; no attract-mode test failed. The starting worktree already contained substantial tracked changes in those areas, so no unrelated correction was attempted.

## Starting state and authority

- Branch: `master`.
- Configured upstream: `origin/master`.
- Starting HEAD: `82bad701937dcc160acc2fdadbe6044105e22ebf`.
- Task type: bounded candidate implementation and automated validation.
- Token verified: `TEMPEST-END-FULL-ARCADE-ATTRACT-MODE-IMPLEMENTATION`.
- Accepted production range retained: Levels 1-99; Level 99 terminal.
- Starting worktree/index: already dirty with tracked firing, telemetry, playback, documentation, and test changes plus unrelated untracked material. No files were staged initially.
- Accepted leaderboard, HUD, Game Over, 20-Hz cadence, Test Player, recording files, and recording format were treated as frozen.
- No commit or push was authorized.

Neal's explicit four-demo sequence superseded the earlier attract investigation's recommendation for demo selection, presentation order, and timing.

## Implementation

### Coordinator design

`AttractFlowCoordinator` owns:

- `BlackTransition`, `AttractDemo`, `AttractLeaderboard`, `AttractTitle`, `PlayerGame`, and `PlayerPostGame`.
- The current demo index and active demo session.
- Exact phase tick counters.
- Start interruption and clean real-game construction.
- Post-game return to the first attract cycle.

The four demonstrations are a single ordered catalog (`7, 1, 2, 5`) and are selected through an `IAttractDemonstration` factory. This keeps demonstration selection separate from black/leaderboard/title sequencing.

### Recording integration

The four required recordings are loaded and validated before the Raylib window opens. Validation establishes:

- Exact required filename and order.
- Starting displayed level.
- Recorded seed and startup configuration.
- 20-Hz enemy-firing cadence.
- Replay/startup identity compatibility.
- Natural duration: 1,789 / 1,006 / 1,117 / 2,334 ticks.

Each cycle constructs a fresh `GameplayPlaybackSession`-backed demonstration. On natural recording completion, no live-input handoff occurs; the active demo is released from coordinator ownership and the sequence enters the required 15-tick black transition. The recording JSON files were not modified.

### Sequence

The implemented repeating fixed-tick sequence is:

1. 15 black ticks.
2. Level 7 recording to its natural endpoint.
3. 15 black ticks.
4. Leaderboard for 700 ticks.
5. 15 black ticks.
6. Title for 500 ticks.
7. Repeat with Level 1, then Level 2, then Level 5, then Level 7.

Counter-boundary tests protect the exact 15/700/500 transition points.

### Leaderboard reuse

The accepted `LeaderboardVectorRenderer` and `LeaderboardPostGameController` remain unchanged. Attract leaderboard presentation uses a read-only `LeaderboardScreenModel` with:

- `LeaderboardScreenPhase.Display`.
- The controller's current persisted eight-entry leaderboard.
- No highlighted qualifying entry.
- No initials or entered-score state.

Demo completion never calls the human post-game qualification controller.

### Title PNG rendering

`IAttractTitleRenderer` is the presentation boundary. `PngAttractTitleRenderer`:

- Loads `AttractMode-Title.png` with Raylib.
- Fits it uniformly inside the accepted 960x1280 portrait viewport.
- Preserves aspect ratio.
- Clears to black and avoids clipping/stretching.
- Unloads the texture during application shutdown.

The PNG can later be replaced with an animated renderer without rewriting attract sequencing.

### Input interruption and isolation

During attract and permitted post-game display states:

- Existing R/P press edges start a fresh normal Level 1 session.
- The pressed key is consumed by front-end control.
- The first live frame receives no attract or Start input.
- Mouse delta is discarded before the new session.
- Other gameplay input is ignored.
- Escape/Enter behavior remains on the existing quit path.

Demo sessions never write recordings, save leaderboard data, enter initials, or share their seeded `Random` state with a live game. Real post-game qualification, initials timeout, save, and display behavior remains owned by the accepted controller. A completed post-game display returns to Cycle 1 after 700 inactive display ticks; active initials entry is not governed by the attract timer.

### Startup and assets

Only a no-argument launch selects attract mode. Explicit direct-level, headless, playback, recording, test, and diagnostic command-line workflows retain the existing live/playback behavior. The five required assets are copied to the application output through the production project.

## Files changed for this milestone

- `src/Tempest.Game/Program.cs`
- `src/Tempest.Game/Tempest.Game.csproj`
- `src/Tempest.Game/AttractMode/ApplicationFlowPhase.cs`
- `src/Tempest.Game/AttractMode/AttractDemonstrationCatalog.cs`
- `src/Tempest.Game/AttractMode/AttractFlowCoordinator.cs`
- `src/Tempest.Game/AttractMode/AttractPresentation.cs`
- `tests/Tempest.Game.Tests/AttractModeTests.cs`
- `AI-Logs/Prompts/2026-12-18-full-arcade-attract-mode-implementation-prompt.md`
- `AI-Logs/Reports/2026-12-18-full-arcade-attract-mode-implementation-report.md`

The supplied `level-7-1.json`, `level-1-1.json`, `level-2-1.json`, `level-5-1.json`, and `AttractMode-Title.png` were validated and integrated but not modified.

## Validation

### PASS - focused attract tests

Command:

```text
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj -c Release --filter FullyQualifiedName~AttractModeTests --nologo --blame-hang-timeout 2m
```

Result: **18 passed, 0 failed, 0 skipped**.

Coverage includes:

- Default-startup mode selection.
- Exact ordered recording metadata and natural playback endpoints.
- No recording-file mutation.
- 15/700/500 tick boundaries.
- Repeating 7/1/2/5 order.
- Start interruption in every attract phase.
- Input non-leakage and stale spinner isolation.
- Demo/leaderboard isolation.
- Post-game 700-tick return.
- Initials-entry timer protection.
- Exclusive presentation selection.
- PNG aspect fitting.
- Clear missing-recording failure.

### PASS - focused integration/regression

Command:

```text
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj -c Debug --filter "FullyQualifiedName~AttractModeTests|FullyQualifiedName~GameplayRecordingTests|FullyQualifiedName~GameplayPlaybackSessionTests|FullyQualifiedName~LeaderboardModelTests|FullyQualifiedName~LeaderboardRenderingTests|FullyQualifiedName~InputSystemTests|FullyQualifiedName~DirectLevelStartupTests" --nologo --blame-hang-timeout 3m
```

Result: **247 passed, 0 failed, 0 skipped**.

### FAIL - full Release suite

Command:

```text
dotnet test TempestCSharp.slnx -c Release --nologo --blame-hang-timeout 5m
```

Result: **2,902 passed, 23 failed, 0 skipped**.

The 23 failures are in existing Level 15, Level 16, Level 26, Level 200, movement, firing-pilot, and headless-player tests. No `AttractModeTests` failed. Representative failures include:

- `Level15FuseballPolicyTests.LevelFifteenBaselineSelectsFuseballAndKeepsItNonterminalWhileSupplyRemains`
- `Level16ProductionTests.TerminalLevelSixteenSpikerConvertsThroughTheProductionLedger`
- `CorrectedLevel7FiringTimingPilotTests.TwentyFourHzExtensionUsesImmutableAcceptedArtifactsAndTwentyNewRuns`
- `HeadlessPlayerMilestone5Tests.CapacityRejectedTankerAttemptDoesNotCreateEventOrReloadDelay`
- `SimulationTests.ProductionLifeResetClearsBulletsAndRearmsFreshFlipper`

Because unrelated tracked changes were already present in the corresponding firing/headless test areas and the task explicitly prohibits beginning another correction cycle, these failures were preserved and reported rather than changed.

### PASS - Release build

Command:

```text
dotnet build TempestCSharp.slnx -c Release --nologo
```

Result: **PASS, 0 warnings, 0 errors**.

### PASS - startup smoke

The focused `DefaultStartupSmokeSelectsAttractModeOnlyForNoArgumentLaunch` contract passed in Release and confirms no-argument launch selects attract mode while direct-level, headless playback, and diagnostic invocations remain excluded.

No interactive application was launched.

### PASS - diff integrity

`git diff --check` completed without whitespace errors. New milestone files were also checked for trailing whitespace. No staging, commit, or push occurred.

## Manual acceptance

**Status: PENDING.**

Exact default launch command:

```text
dotnet run --project src\Tempest.Game\Tempest.Game.csproj -c Release
```

Expected sequence:

1. 15-tick black.
2. Level 7 recording.
3. 15-tick black.
4. 700-tick leaderboard.
5. 15-tick black.
6. 500-tick PNG title.
7. Repeat for Level 1, Level 2, Level 5, then return to Level 7.

Remaining known presentation limitations:

- The title is the supplied static PNG, not an animated vector title.
- Full-suite validation is not green because of the 23 unrelated existing test failures listed above.
- Manual visual/timing acceptance has not been performed.

## Git closeout

- No files staged.
- No commit created.
- No push attempted.
- Pre-existing tracked/untracked work remains preserved.

# Attract-Mode Audio and Command-Line Startup Refinement Report

## Executive summary

**Disposition: CANDIDATE IMPLEMENTED; AUTOMATED VALIDATION PASS; MANUAL ACCEPTANCE PENDING.**

Attract audio now passes through a centralized session/output gate. It is muted
for attract presentations, pending output is stopped, Start clears and unmutes
before constructing the fresh player game, and returning to attract mutes and
clears again. Ordinary gameplay options no longer bypass attract mode.
Specialized execution and diagnostic modes remain on their immediate paths.

## Starting state and authority

- Branch: `master`.
- Configured upstream: `origin/master`.
- Starting HEAD: `82bad701937dcc160acc2fdadbe6044105e22ebf`.
- Task token verified:
  `TEMPEST-END-ATTRACT-AUDIO-AND-CLI-STARTUP-REFINEMENT`.
- Accepted production range retained: Levels 1-99; Level 99 terminal.
- The starting worktree/index already contained substantial unrelated tracked
  and untracked work. No pre-existing files were staged, reset, reverted, or
  cleaned.
- The accepted attract sequence, recordings, title, leaderboard, Start mapping,
  Game Over flow, and 20 Hz firing cadence remained frozen.
- No commit or push was authorized or attempted.

## Implementation

### Audio suppression and restoration

`AudioOutputSession` implements `IAudioEvents` plus an application-session
control seam. Its `Mute` operation suppresses future `Play` calls and invokes the
configured pending-output clear action. `AudioSystem.StopAllSounds` stops every
currently active loaded Raylib voice without changing volume, pitch, loading,
or SoundTouch processing.

`AttractFlowCoordinator` mutes during construction and return-to-attract
transitions. `StartPlayerGame` first releases the active demonstration, resets
post-game state, clears pending audio, unmutes, and only then invokes the
player-game factory. This ordering prevents attract-generated sound from
entering the fresh game.

### Command-line startup and player configuration

`ApplicationStartupPolicy` now permits attract mode for ordinary gameplay
configuration, including `--level 10 --lives 5`. `DebugController` owns the
immediate-execution distinction and reuses its established scenario selectors.
Headless analysis, file recording/playback, input/playback scenarios, isolated
tests, and specialized calibration/capture diagnostics continue to bypass
attract mode.

`Program` now defines one configured player-game construction lambda from the
existing parsed values and existing `TempestGame` constructor. Attract
demonstrations use their recording startup metadata independently; Start and
later post-game restarts invoke the same preserved configuration factory. The
Level 10/five-life case is therefore not overwritten by default Level 1
construction.

## Files changed for this milestone

- `src/Tempest.Game/Program.cs`
- `src/Tempest.Game/Debug/DebugController.cs`
- `src/Tempest.Game/Systems/AudioEvents.cs`
- `src/Tempest.Game/Systems/AudioSystem.cs`
- `src/Tempest.Game/AttractMode/ApplicationFlowPhase.cs`
- `src/Tempest.Game/AttractMode/AttractFlowCoordinator.cs`
- `tests/Tempest.Game.Tests/AttractModeTests.cs`
- `AI-Logs/Prompts/2026-12-18-attract-audio-cli-startup-refinement-prompt.md`
- `AI-Logs/Reports/2026-12-18-attract-audio-cli-startup-refinement-report.md`

## Validation

### PASS - focused attract tests

Command:

```text
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj -c Release --filter FullyQualifiedName~AttractModeTests --nologo --blame-hang-timeout 2m
```

Result: **27 passed, 0 failed, 0 skipped**.

Coverage includes:

- No-argument and ordinary-option attract startup.
- Specialized-mode bypass.
- Silent black, demo, leaderboard, and title phases.
- Pending audio clear and no attract event delivery.
- Start audio restoration.
- Return-to-attract mute and pending-output clear.
- Preserved Level 10/five-life player configuration.
- Existing order, timing, input isolation, leaderboard, and post-game contracts.

### PASS - neighboring regressions

Command:

```text
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj -c Release --filter "FullyQualifiedName~AttractModeTests|FullyQualifiedName~AudioEventTests|FullyQualifiedName~GameplayRecordingTests|FullyQualifiedName~GameplayPlaybackSessionTests|FullyQualifiedName~LeaderboardModelTests|FullyQualifiedName~LeaderboardRenderingTests|FullyQualifiedName~InputSystemTests|FullyQualifiedName~DirectLevelStartupTests" --nologo --blame-hang-timeout 3m
```

Result: **263 passed, 0 failed, 0 skipped**.

### PASS - representative command-line acceptance

The startup-policy contract accepts `--level 10 --lives 5` through attract
mode. The coordinator test starts the player game through the preserved factory
and verifies displayed Level 10, five lives, fresh score/state, and the original
Level 7 attract demonstration.

### PASS - Release build

Command:

```text
dotnet build TempestCSharp.slnx -c Release --no-incremental --nologo
```

Result: **0 warnings, 0 errors**.

### PASS - diff integrity

`git diff --check` completed successfully. Final diff and index review performed
after the paired report files were written showed no staging.

## Manual acceptance

**Status: PENDING.**

Exact launch command:

```text
dotnet run --project src\Tempest.Game\Tempest.Game.csproj -c Release -- --level 10 --lives 5
```

Expected behavior:

1. Attract mode starts immediately and remains silent.
2. The existing 7, 1, 2, 5 demonstration cycle and 15/700/500 tick phases are
   unchanged.
3. Pressing an existing Start key discards the demonstration without leaking
   its level, seed, score, lives, random state, or audio.
4. A fresh player-controlled Level 10 game starts with five lives and normal
   audio.
5. After the real game and accepted leaderboard flow, attract resumes silently
   with the original command-line configuration preserved for a later Start.

Remaining limitations:

- Manual sound and perceptual acceptance has not been performed.
- The full suite was intentionally not rerun because the task excludes
  reconfirming the previously reported 23 unrelated failures.
- Existing unrelated worktree and index changes remain present and preserved.

## Git closeout

- No staging.
- No commit.
- No push.
- No interactive application launch.

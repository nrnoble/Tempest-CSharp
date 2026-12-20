# Configurable Score-Based Bonus Lives - Candidate Implementation Report

## Executive summary

Implemented the candidate `--BonusLives` feature, immediate multi-threshold life
awards, and configuration-driven leaderboard wording. Manual acceptance is
**PENDING**. No staging, commit, or push was performed.

## Starting state and scope

- Branch: `master`
- Upstream: `origin/master`
- Starting HEAD: `384493ae14f82613afbb3135ea4130e9819c118a`
- The worktree and index were already materially dirty, including unrelated
  changes in source, tests, documentation, and untracked diagnostics/AI logs.
- Frozen compatibility scope: accepted Levels 1-99.
- Next unsupported boundary: Level 100+.
- Task class: candidate implementation.
- Production evidence classification: the immediate awards and configuration
  behavior are explicit `PROJECT DECISION` requirements from the current task.

## Design and implementation

- Added `BonusLifeConfiguration` as the canonical supported-value policy,
  production default, validation, and leaderboard text mapping.
- Added `--BonusLives` parsing with default `20000` and strict rejection of all
  unsupported/missing/duplicate/inline/fractional/non-numeric values.
- Integrated a synchronous callback into `ScoreSystem.Add`:
  - the initial score seeds the threshold baseline without retroactive awards;
  - 64-bit intermediate arithmetic avoids threshold-count multiplication
    overflow;
  - all newly crossed threshold counts are calculated together;
  - awards update `Player.Lives` immediately through the existing life field.
- Resetting the score for a new game resets the crossed-threshold baseline.
- Starting-level completion bonuses automatically use the same immediate score
  addition path.
- `StartingScore` retains existing diagnostic initialization and becomes only
  the baseline for later additions.
- Gameplay startup and recording metadata carry one effective interval.
  Recordings created before this feature omit the metadata and load with bonus
  lives disabled, preserving their prior deterministic behavior. Accepted
  attract demonstrations are explicitly validated on that isolated legacy path.
- The leaderboard screen model and post-game controller carry the active
  interval. Attract and post-game screens now render the corresponding cyan
  message at the established geometry.
- All supported intervals remain leaderboard-eligible; ranking and persistence
  logic were unchanged.
- Existing reserve-life rendering still caps displayed reserve symbols at 25,
  while all earned lives remain in `Player.Lives`.

## Changed paths

Production:

- `src/Tempest.Game/Systems/BonusLifeConfiguration.cs`
- `src/Tempest.Game/Systems/ScoreSystem.cs`
- `src/Tempest.Game/TempestGame.cs`
- `src/Tempest.Game/Debug/DebugController.cs`
- `src/Tempest.Game/Debug/GameplayStartupConfiguration.cs`
- `src/Tempest.Game/Debug/GameplayRecordingFile.cs`
- `src/Tempest.Game/AttractMode/AttractDemonstrationCatalog.cs`
- `src/Tempest.Game/AttractMode/AttractFlowCoordinator.cs`
- `src/Tempest.Game/Leaderboard/LeaderboardScreenModel.cs`
- `src/Tempest.Game/Leaderboard/LeaderboardPostGameController.cs`
- `src/Tempest.Game/Rendering/LeaderboardVectorRenderer.cs`
- `src/Tempest.Game/Program.cs`

Tests:

- `tests/Tempest.Game.Tests/BonusLifeTests.cs`
- `tests/Tempest.Game.Tests/GameplayRecordingTests.cs`

Continuity records:

- `AI-Logs/Prompts/2026-12-20-configurable-score-based-bonus-lives-prompt.md`
- `AI-Logs/Reports/2026-12-20-configurable-score-based-bonus-lives-report.md`

## Automated validation

Focused affected Release regression command selected the following contracts:

- bonus lives and threshold behavior
- CLI parsing
- score/life/death simulation
- starting-score and starting-level completion
- leaderboard model/rendering/persistence
- attract flow
- recording and playback
- direct-level startup
- headless playback compatibility

Result: **PASS** — 784 tests passed, 0 failed, 0 skipped.

Fresh non-incremental Release build:

```text
dotnet build TempestCSharp.slnx -c Release --no-incremental -v minimal
```

Result: **PASS** — 0 warnings, 0 errors.

`git diff --check`: **PASS** before and after implementation validation.

## Manual acceptance

Manual acceptance is **PENDING**. Copilot did not launch the interactive game.

Neal should evaluate:

1. Awards at configured thresholds.
2. Immediate availability before the next death.
3. Multiple awards from a large score increase.
4. Starting-level completion bonus interaction.
5. Leaderboard bonus-life wording.
6. No unexpected gameplay changes.

Suggested launch commands:

```text
dotnet run --project src\Tempest.Game -- --BonusLives 5000
dotnet run --project src\Tempest.Game -- --BonusLives 0
dotnet run --project src\Tempest.Game -- --level 9 --StartingScore 19000 --BonusLives 20000
```

## Git disposition and remaining issues

- No files were staged.
- No commit or push was performed.
- Pre-existing tracked, staged, and untracked work was preserved.
- No unresolved implementation limitation was found.
- The candidate does not establish manual arcade/perceptual acceptance.
- Next step: Neal manual gameplay and presentation acceptance, followed only by
  separately authorized final closeout/documentation and Git work.

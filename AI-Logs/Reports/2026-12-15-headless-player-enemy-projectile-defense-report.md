# 2026-12-15 Headless Player Enemy-Projectile Defense

## A. Executive disposition

**PARTIAL**

The development-only adaptive Level 7 policy now detects credible enemy
projectiles, uses ordinary Blaster shots for same-lane interception, evades
to a safe adjacent lane when shot interception is unavailable, and resumes
ordinary targeting after the threat clears. Focused policy tests, the bounded
five-seed scenario, recording generation/replay, Release build, and
`git diff --check` pass.

Neal's manual visual acceptance remains pending. The report therefore does not
claim that avoidable projectile deaths were measurably reduced in every seed;
the attribution available to automated runs is limited.

## B. Manually observed problem

Neal reported that Test Player-visible Level 7 play allowed avoidable Blaster
deaths from incoming enemy projectiles. The player observed projectiles but
did not consistently fire at a practical interception or move to a safer
adjacent lane.

## C. Threat model

The snapshot is read-only and production-derived. An enemy projectile is a
credible threat when it is:

- active in the snapshot;
- in the Blaster's current lane;
- moving toward the rim, represented by a positive production movement speed;
- within 48 depth units of the rim-depth 400 boundary.

This is a 48-unit Test Player distance threshold. The threshold is a bounded
conservative policy decision; the projectile and shot speeds, rim depth, lane,
and collision lane are production-derived.

Distant projectiles, adjacent-lane projectiles, and inactive or resolved
projectiles do not trigger the defense branch.

## D. Implementation

- Added `MovementSpeed` to the development-only adaptive bullet snapshot.
- Preserved accepted exit-state handling as the first branch.
- For a credible same-lane threat:
  - if `PlayerShotAvailable` and the shot/projectile relative closing
    calculation is practical, request one ordinary Fire without lane movement;
  - otherwise select a deterministic adjacent lane with no credible projectile
    threat and no existing rim-Flipper or dangerous-Spike lane threat;
  - retain the selected evasion lane until the threat clears, preventing
    repeated left/right oscillation;
  - clear defensive state and resume the existing completion-focused target
    logic after the threat clears.
- Retained the existing production shot cooldown, 10-shot capacity, shot
  creation, speed, and collision behavior.
- No firing enemy is specially targeted for retaliation.

The collision and movement speeds remain production-authoritative:

- enemy projectile: captured `EnemyBullet.MovementSpeed`;
- player shot: production 6 depth units per update;
- player-rim collision: production lane and 8-depth-unit threshold.

## E. Evidence classification

- **ARCADE-OBSERVED / Neal-reported:** incoming projectiles caused avoidable
  Level 7 Blaster deaths.
- **PRODUCTION SOURCE:** `EnemyBullet.Advance`, `Shot.Update`,
  `EnemyBullet.HitsPlayer`, `EnemyBullet.IsHitBy`, `CanPlayerFire`,
  `UpdatePlayerMovement`, and existing lane/Spike/Flipper checks.
- **PROJECT DECISION:** 48-depth-unit threat range and 16-tick bounded
  interception estimate for conservative policy behavior.
- **DEVELOPMENT-ONLY:** adaptive snapshot field, defensive counters, synthetic
  threat fixtures, and five-seed recording capture.
- **UNRESOLVED:** whether the observed automated run changes are a reliable
  manual-visual improvement; exact successful defensive interceptions require
  attribution that the current policy counters do not prove.

## F. Five-seed comparison

The accepted post-exit baseline and post-projectile-defense scenario outcomes:

| Seed | Accepted post-exit baseline | Post-projectile-defense |
|---|---|---|
| 1558015003 | 9556 ticks; GameOver; Level 8; 0 lives | 12000 ticks; Timeout harness outcome; Level 8; 0 lives; GameOverPresentation |
| 1950150346 | 9977 ticks; GameOver; Level 8; 0 lives | 11333 ticks; GameOver; Level 8; 0 lives |
| 1382399979 | 10025 ticks; GameOver; Level 8; 0 lives | 11121 ticks; GameOver; Level 8; 0 lives |
| 1491869523 | 10246 ticks; GameOver; Level 8; 0 lives | 12000 ticks; Timeout harness outcome; Level 8; 1 life |
| 961028781 | 12000 ticks; Timeout; Level 7; 19 lives | 12000 ticks; Timeout; Level 7; 19 lives |

Automated deaths in the current post-defense runs were 20, 20, 20, 19, and 1
respectively. The baseline recording report did not record a separate player
death counter, so the test report does not claim a verified death-count
baseline comparison beyond final-life and final-state evidence.

Defense decisions in the current five-seed run:

| Seed | Defensive Fire requests | Evasion moves |
|---|---:|---:|
| 1558015003 | 48 | 50 |
| 1950150346 | 12 | 10 |
| 1382399979 | 23 | 25 |
| 1491869523 | 53 | 50 |
| 961028781 | 0 | 0 |

These are policy decisions, not proof of successful projectile interception.

## G. Enemy-firing measurement impact

No enemy-firing opportunity, governor, RNG, projectile, or firing-frequency
behavior was changed. The policy reacts only to existing projectiles and
player input. Enemy-firing timing observations remain valid to the extent that
the policy's defensive movement changes actor lifetime and survival exposure;
no firing-pilot target or repeat-fire statistic was tuned or manufactured.

## H. Recordings

| Seed | Filename | Size | Playback command |
|---|---|---:|---|
| 1558015003 | `level7-seed-1558015003-20-lives-completion-focused-27.34375hz-post-projectile-defense.json` | 3161500 bytes | `dotnet run --project src\Tempest.Game -- --playback-file "C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\level7-seed-1558015003-20-lives-completion-focused-27.34375hz-post-projectile-defense.json"` |
| 1950150346 | `level7-seed-1950150346-20-lives-completion-focused-27.34375hz-post-projectile-defense.json` | 2986167 bytes | `dotnet run --project src\Tempest.Game -- --playback-file "C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\level7-seed-1950150346-20-lives-completion-focused-27.34375hz-post-projectile-defense.json"` |
| 1382399979 | `level7-seed-1382399979-20-lives-completion-focused-27.34375hz-post-projectile-defense.json` | 2929908 bytes | `dotnet run --project src\Tempest.Game -- --playback-file "C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\level7-seed-1382399979-20-lives-completion-focused-27.34375hz-post-projectile-defense.json"` |
| 1491869523 | `level7-seed-1491869523-20-lives-completion-focused-27.34375hz-post-projectile-defense.json` | 3161411 bytes | `dotnet run --project src\Tempest.Game -- --playback-file "C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\level7-seed-1491869523-20-lives-completion-focused-27.34375hz-post-projectile-defense.json"` |
| 961028781 | `level7-seed-961028781-20-lives-completion-focused-27.34375hz-post-projectile-defense.json` | 3157528 bytes | `dotnet run --project src\Tempest.Game -- --playback-file "C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\level7-seed-961028781-20-lives-completion-focused-27.34375hz-post-projectile-defense.json"` |

The recording creation/replay test used the actual policy `PlayerInput`,
production playback input gates, and `PlayerInputRecorder`. It validated final
state, lives, score, and displayed level for each live/replay pair.

## I. Validation

Exact commands:

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Debug --filter "FullyQualifiedName~HeadlessPlayerMilestone5Tests" --blame-hang-timeout 2min
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Debug --filter "FullyQualifiedName~FiveLevel7SeedsRunWithAnticipatoryExitPolicyWithinBounds" --logger "console;verbosity=detailed" --blame-hang-timeout 2min
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Debug --filter "FullyQualifiedName~FivePostProjectileDefenseLevel7RecordingsAreCreatedAndReplay" --blame-hang-timeout 3min
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Debug --filter "FullyQualifiedName~Headless|FullyQualifiedName~EnemyBullet|FullyQualifiedName~Projectile" --blame-hang-timeout 3min
dotnet build TempestCSharp.slnx --configuration Release --no-restore
git diff --check
```

Results:

- Projectile/Level 7 policy tests: **PASS**, 20/20.
- Exact five-seed scenario: **PASS**, 1/1.
- Five recording generation/replay: **PASS**, 1/1.
- Adaptive/player/projectile regression selection: **PASS**, 215/215.
- Release solution build: **PASS**, 0 warnings and 0 errors.
- `git diff --check`: **PASS**.

The full solution suite was not rerun. No canceled or timed-out validation is
reported as passed.

## J. Scope compliance

No production projectile, collision, shot capacity, enemy-firing, enemy-shot
speed, or player-shot speed source was changed. The accepted exit strategy,
exit firing, and rim-Flipper combat remain unchanged. Super Zapper behavior,
Pulsar/Fuseball strategy, additional-life tuning, and enemy-firing cadence
were not changed.

## K. Repository state

Changed:

- `tests/Tempest.Game.Tests/HeadlessLevel1PlayerTests.cs`
- `tests/Tempest.Game.Tests/HeadlessPlayerMilestone5Tests.cs`
- `AI-Logs/Prompts/2026-12-15-headless-player-enemy-projectile-defense-prompt.md`
- `AI-Logs/Reports/2026-12-15-headless-player-enemy-projectile-defense-report.md`
- five files under `UserData/GameplayRecordings/`

No production gameplay source was changed for this milestone. Existing tracked
modifications and unrelated untracked files were preserved. No stage, commit,
or push occurred.

## L. Remaining manual acceptance

Neal should visually review all five recordings and judge:

- whether incoming projectiles are intercepted or evaded convincingly;
- whether evasion does not oscillate or abandon ordinary targeting;
- whether exit behavior remains frozen;
- whether any defensive fire or movement is visibly unnecessary;
- whether avoidable projectile deaths are meaningfully reduced.

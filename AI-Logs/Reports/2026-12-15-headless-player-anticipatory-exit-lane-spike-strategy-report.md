# 2026-12-15 Headless Player Anticipatory Exit-Lane and Spike Strategy

## A. Executive disposition

**PARTIAL**

The development-only adaptive Level 7 policy now has explicit exit preparation,
lane ranking, descent commitment, firing, retry, and more-than-three-attempt
diagnostic state. Focused exit-policy and adaptive regressions pass, the
five-seed comparison is bounded and executed, Release build and
`git diff --check` pass.

The full solution suite is not a pass: 2808 tests passed and 8 existing
focused failures reproduced independently in Level 15 Fuseball identity,
Level 26 cargo reconstruction, and the accepted campaign-profile recording
gate. Those areas were not changed. Manual visual acceptance remains pending.

## B. Root cause addressed

Neal observed that the adaptive player could remain in or enter an exit lane
with a dangerous Spike, then be destroyed during descent. The existing
`CompletionFocusedLevel7Policy` remained an ordinary combat policy until
shared playback gates suppressed input after descent. It did not rank existing
Spikes or distinguish exit preparation from committed descent.

The policy now intercepts production exit states before ordinary target
pursuit.

## C. Implementation

- Added read-only `ExitMovementInputEnabled` and
  `ExitPreparationTicksRemaining` fields to the adaptive snapshot.
- Reused `LevelState.AvoidSpikes`, `ExitDelay`, `ExitZoom`, and
  `ReverseZoom` as production-authoritative exit phases.
- Added explicit exit preparation ranking in
  `CompletionFocusedLevel7Policy`.
- Lane ranking prefers:
  1. reachable Spike-free lanes;
  2. reachable Spikes at or below 50% of maximum height;
  3. reachable shorter spikes above 50%;
  4. deterministic lane-distance and lane-identity ties.
- Reachability uses a bounded estimate of 0.05 lane units per tick from the
  player rim-movement speed, remaining preparation ticks, and lane distance.
  It is labeled an approximation in implementation and does not use pixels or
  visual estimation.
- The selected preparation lane is retained; a materially safer reachable
  category can replace it.
- `ExitDelay` and `ExitZoom` lock the selected lane and send no lane-switch
  input.
- Committed descent requests Fire whenever `PlayerShotAvailable` is true.
  Existing shot cooldown and 10-shot capacity remain authoritative.
- Exit death/reconstruction reevaluates on the next exit state and clears stale
  lane choice.
- Attempt counting increments when entering a new exit attempt and resets on
  successful exit. More than three attempts sets an explicit diagnostic.

No production exit, Spike, firing, collision, or state-transition logic was
changed.

## D. Evidence classification

- **ARCADE-OBSERVED / Neal-reported:** repeated exit-lane Spike deaths and
  the approximate Level 7 pre-descent pause.
- **PROJECT DECISION:** bounded reachability approximation and deterministic
  stable lane tie-breaking.
- **PRODUCTION SOURCE:** `AvoidSpikes`, `ExitDelay`, `ExitZoom`,
  `ReverseZoom`, `ExitMovementInputEnabled`, rim movement, shot cooldown,
  shot capacity, and persistent Spike mechanics.
- **DEVELOPMENT-ONLY:** adaptive policy state, snapshot fields, telemetry
  counters, and focused synthetic lane-ranking tests.
- **UNRESOLVED:** exact reachability and exit attempts can only be observed
  accurately for each run when the policy reaches the Level 7/production exit
  state; successful-exit reset intentionally clears the attempt counter.

## E. Five-seed comparison

The original pre-correction outcomes come from the existing
`2026-12-15-level7-adaptive-player-five-recordings-report.md`. No original or
new recording was overwritten.

| Seed | Pre-correction | Post-correction |
|---|---|---|
| 1558015003 | GameOver, 7802 ticks, 0 lives, Level 7 | GameOver, 9556 ticks, 0 lives, Level 8 |
| 1950150346 | GameOver, 7867 ticks, 0 lives, Level 7 | GameOver, 9977 ticks, 0 lives, Level 8 |
| 1382399979 | GameOver, 10025 ticks, 0 lives, Level 8 | GameOver, 10025 ticks, 0 lives, Level 8 |
| 1491869523 | GameOver, 7249 ticks, 0 lives, Level 7 | GameOver, 10246 ticks, 0 lives, Level 8 |
| 961028781 | Timeout, 12000 ticks, 19 lives, Level 7 | Timeout, 12000 ticks, 19 lives, Level 7 |

The post-correction run progressed to Level 8 in four seeds. The timeout seed
did not enter an exit attempt. No run reported the more-than-three-attempt
diagnostic. Existing recordings were preserved and no new recording was created.

## F. Validation

Exact commands:

```powershell
dotnet test TempestCSharp.slnx --configuration Debug --filter "FullyQualifiedName~HeadlessPlayerMilestone5Tests" --blame-hang-timeout 2min
dotnet test TempestCSharp.slnx --configuration Debug --filter "FullyQualifiedName~FiveLevel7SeedsRunWithAnticipatoryExitPolicyWithinBounds" --logger "console;verbosity=detailed" --blame-hang-timeout 2min
dotnet test TempestCSharp.slnx --configuration Debug --filter "FullyQualifiedName~Headless|FullyQualifiedName~ExitLaneControlTests|FullyQualifiedName~PlayerDeathPresentationTests|FullyQualifiedName~AudioEventTests" --blame-hang-timeout 2min
dotnet build TempestCSharp.slnx --configuration Release --no-restore
git diff --check
dotnet test TempestCSharp.slnx --configuration Release --no-build --blame-hang-timeout 2min
```

Results:

- Focused milestone tests: **PASS**, 15/15.
- Exact five-seed scenario test: **PASS**, 1/1.
- Adaptive/exit/playback/death regressions: **PASS**, 149/149.
- Release build: **PASS**, zero warnings and errors.
- `git diff --check`: **PASS**.
- Full Release solution suite: **FAIL / PARTIAL**, 2808 passed, 8 failed.
  - 5 Level 15 Fuseball failures reproduced in isolation.
  - 2 Level 26 cargo reconstruction failures reproduced in isolation.
  - 1 accepted campaign-profile recording mismatch reproduced in isolation
    at Level 1 ExitZoom: frame 635 is missing.

No canceled or timed-out validation is reported as passed.

## G. Manual validation

Interactive play was not launched.

Existing visible playback command pattern:

```powershell
dotnet run --project src\Tempest.Game -- --playback-file "C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\level7-seed-1558015003-20-lives-completion-focused-27.34375hz.json"
```

Repeat the command with the other four existing Level 7 recording filenames.
The existing recordings predate this policy correction and remain valid
historical evidence; this policy is test-only and is not applied to playback.

## H. Scope compliance

Not implemented:

- enemy-projectile interception;
- enemy-projectile lane avoidance beyond existing behavior;
- timed rim-Flipper shooting;
- new rim-Flipper combat logic;
- Tanker or Spiker threat changes;
- invincibility or life tuning;
- Super Zapper behavior;
- Pulsar or Fuseball behavior;
- firing-frequency changes;
- production exit, Spike, player-shot, or enemy behavior changes.

## I. Repository state

Changed by this milestone:

- `src/Tempest.Game/TempestGame.cs`
- `tests/Tempest.Game.Tests/HeadlessLevel1PlayerTests.cs`
- `tests/Tempest.Game.Tests/HeadlessPlayerMilestone5Tests.cs`
- `AI-Logs/Prompts/2026-12-15-headless-player-anticipatory-exit-lane-spike-strategy-prompt.md`
- `AI-Logs/Reports/2026-12-15-headless-player-anticipatory-exit-lane-spike-strategy-report.md`

Pre-existing `.gitignore` changes, `.cursor/`, unrelated untracked prompts,
reports, screenshots, and test results were preserved. No source change outside
the development-only snapshot/policy seams was made. No stage, commit, or push
occurred.

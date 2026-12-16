# Headless Test Player Level 7 Rim-Flipper Combat Strategy Correction

## Executive disposition

**IMPLEMENTATION CANDIDATE — AUTOMATED VALIDATION PASS; MANUAL ACCEPTANCE PENDING**

The development-only Level 7 Test Player now requests a normal Blaster shot
against a rim Flipper pivoting onto the Blaster's lane when a shot is available.
It evades when a shot is unavailable, can fire while making a necessary Spike
evasion, and resumes ordinary targeting after the immediate threat clears.

The general correction resolves seed `961028781`'s prior Level 7 evasion loop:
the bounded run now reaches Level 10 instead of remaining at Level 7. It still
reaches the 12,000-tick harness bound, so this is not a claim that the run
completed the campaign.

No arcade-fidelity claim is made. Neal's manual visual acceptance remains
required.

## Starting state and authority

- Branch: `master`; HEAD: `d5862255263fde304945c4befa77b03ec864318a`;
  upstream: `origin/master`.
- The worktree was already dirty. In particular, `.gitignore`,
  `src/Tempest.Game/TempestGame.cs`, and both touched test files already
  contained user work for the accepted Level 7 exit and projectile-defense
  milestones. Those changes were inspected and preserved; the new policy and
  tests were integrated into the existing test-only implementation.
- Existing untracked AI logs, `.cursor/`, screenshots, test results, and other
  user material were left untouched. Only the five explicitly authorized new
  recordings were added under `UserData/GameplayRecordings/`.
- The task prompt and its valid `TEMPEST-END-...` token were saved together.
- No stage, commit, or push occurred.

## Root cause and implementation

The existing high-rim lane-threat branch treated a Flipper in the Blaster's
lane as an unconditional evasion threat and returned movement with
`fire: false`. This directly suppressed firing even when `PlayerShotAvailable`
was true. The adaptive snapshot also exposed only the Flipper's current lane,
not its production `DestinationEdge`, so a pivot from another lane into the
Blaster's lane could not be recognized from the policy's read-only state.

Changes are limited to development/test infrastructure:

- Added the Flipper destination lane to `AdaptiveFlipperSnapshot`, captured
  directly from the production Flipper. A high-rim Flipper is recognized when
  it occupies the Blaster's lane or is actively flipping into that lane.
- A newly observed rim-Flipper threat requests one normal Fire while a shot is
  available. The policy latches that request for the continuous threat, rather
  than repeatedly requesting shots merely because the Flipper remains at the
  rim.
- If no shot is available, the policy uses its existing safe-adjacent-lane
  evasion. When an immediate same-lane Spike also requires movement, the policy
  can request Fire and movement together.
- The production `PlayerInput`/shot/collision path is exercised: firing occurs
  before player movement, and a normal shot destroys a Flipper through the
  existing collision handling.
- The accepted projectile-defense branch and exit-state strategy were not
  redesigned. Ordinary tube-enemy targeting resumes after the immediate
  threat clears.

**Production gameplay boundary:** No production gameplay source, Flipper
behavior, shot/collision rule, projectile behavior, firing cadence, level
configuration, RNG, or completion rule changed.

## Acceptance status and evidence classification

- **NEAL-SPECIFIED TEST PLAYER BEHAVIOR:** shoot an attacking rim Flipper first
  when a normal shot is available; evade when it is unavailable; allow
  simultaneous movement and firing when appropriate; give immediate survival
  priority over ordinary targeting.
- **DEVELOPMENT-ONLY:** destination-lane snapshot data, adaptive policy logic,
  synthetic policy fixtures, and generated playback recordings.
- **EXISTING PRODUCTION MECHANICS:** normal `PlayerInput`, shot cooldown and
  capacity, shot launch, movement, Flipper collision, and score/accounting.
- **PROJECT DECISION:** one Fire request per continuous observed rim-Flipper
  threat; the existing 370-height threat boundary and safe-lane checks are
  retained.
- **AUTOMATED EVIDENCE:** policy outputs, ordinary production shot destruction,
  deterministic run outcomes, and recording/replay consistency.
- **NOT ESTABLISHED:** arcade fidelity or Neal's visual/gameplay acceptance.

The projectile-defense strategy had already been manually accepted before this
milestone and was not reopened for redesign. Its existing policy branch remains
unchanged. The exit strategy had already been manually accepted and was not
reopened; its implementation remains unchanged. Exit policy tests pass, though
none of the five bounded candidate runs entered an exit sequence.

## Five-seed comparison

Same scenario configuration was retained: Level 7, 20 starting lives, normal
mortality, Zapper disabled, requested 27.34375 Hz enemy-firing opportunities,
and a 12,000-tick maximum. The baseline is the immediately preceding
post-projectile-defense report. Rim-Flipper-specific decision counts and
move-plus-Fire counts are not measured by the existing run telemetry; no
counters were added just to fill those fields.

| Seed | Previous post-projectile-defense run | Candidate run | Candidate projectile Fire / evasion |
|---|---|---|---:|
| 1558015003 | Timeout, 12,000 ticks; Level 8, GameOver presentation; 0 lives | Timeout, 12,000 ticks; Level 11, Playing; 16 lives, 4 deaths | 63 / 62 |
| 1950150346 | GameOver, 11,333 ticks; Level 8; 0 lives | Timeout, 12,000 ticks; Level 10, Playing; 17 lives, 3 deaths | 88 / 130 |
| 1382399979 | GameOver, 11,121 ticks; Level 8; 0 lives | Timeout, 12,000 ticks; Level 10, Playing; 16 lives, 4 deaths | 63 / 99 |
| 1491869523 | Timeout, 12,000 ticks; Level 8; 1 life | Timeout, 12,000 ticks; Level 10, PlayerDying; 17 lives, 3 deaths | 73 / 73 |
| 961028781 | Timeout, 12,000 ticks; Level 7; 19 lives | Timeout, 12,000 ticks; Level 10, Playing; 17 lives, 3 deaths | 105 / 104 |

Seed `961028781` no longer exhibits the previous endless Level 7 rim-Flipper
evasion pattern in this run. It progressed to Level 10 with three deaths and
17 lives remaining. The overall run still timed out at the configured bound.
The projectile counts above are policy requests, not proof of successful
interceptions. Exact rim-Flipper Fire/evasion attribution and simultaneous
move-plus-Fire totals are unavailable.

## Recordings and replay

Fresh 12,000-frame recordings were created without overwriting prior files.
The recording test replayed every file through `GameplayPlaybackSession`, the
same production simulation session used by visible playback, and compared the
final state, lives, score, and displayed level with the live run. Each file was
also loaded and replayed to its full boundary using the production
`--headless-playback` CLI.

| Seed | Recording | Bytes | Replay result |
|---|---|---:|---|
| 1558015003 | `level7-seed-1558015003-20-lives-completion-focused-27.34375hz-post-rim-flipper-strategy.json` | 3,161,352 | 12000/12000; Level 11, Playing; 16 lives |
| 1950150346 | `level7-seed-1950150346-20-lives-completion-focused-27.34375hz-post-rim-flipper-strategy.json` | 3,160,218 | 12000/12000; Level 10, Playing; 17 lives |
| 1382399979 | `level7-seed-1382399979-20-lives-completion-focused-27.34375hz-post-rim-flipper-strategy.json` | 3,160,655 | 12000/12000; Level 10, Playing; 16 lives |
| 1491869523 | `level7-seed-1491869523-20-lives-completion-focused-27.34375hz-post-rim-flipper-strategy.json` | 3,160,840 | 12000/12000; Level 10, PlayerDying; 17 lives |
| 961028781 | `level7-seed-961028781-20-lives-completion-focused-27.34375hz-post-rim-flipper-strategy.json` | 3,160,140 | 12000/12000; Level 10, Playing; 17 lives |

## Validation

- Focused rim-Flipper policy and production-shot tests: **PASS**, 5/5.
- Rim-Flipper, projectile-defense, and accepted-exit regression selection:
  **PASS**, 13/13; the combined projectile/rim-Flipper fixture also passed
  after final review.
- Five deterministic Level 7 seeds: **PASS**, 1/1 test; each run stayed within
  12,000 ticks.
- Five recording generation and `GameplayPlaybackSession` replay: **PASS**, 1/1.
- Final neighboring headless/player/projectile selection: **PASS**, 220/220,
  with recording-generation tests excluded because their files already exist.
- Production headless playback CLI, each of five recordings through
  12000/12000: **PASS**.
- Release solution build (`dotnet build TempestCSharp.slnx --configuration
  Release --no-restore`, 180-second process bound): **PASS**, 0 warnings,
  0 errors.
- `git diff --check`: **PASS**.
- The full solution test suite was not run; this focused development-only
  policy change did not alter production gameplay.
- The interactive game was not launched.

## Changed paths and repository disposition

Touched or created for this milestone:

- `tests/Tempest.Game.Tests/HeadlessLevel1PlayerTests.cs`
- `tests/Tempest.Game.Tests/HeadlessPlayerMilestone5Tests.cs`
- `AI-Logs/Prompts/2026-12-16-headless-player-rim-flipper-combat-strategy-correction-prompt.md`
- `AI-Logs/Reports/2026-12-16-headless-player-rim-flipper-combat-strategy-correction-report.md`
- Five new recordings under `UserData/GameplayRecordings/`, listed above.

Pre-existing modifications to `src/Tempest.Game/TempestGame.cs` and
`.gitignore`, plus unrelated untracked work, were preserved. No production
source was changed. No files were staged, committed, or pushed.

## Remaining manual visual acceptance

Neal should review all five recordings for:

- whether the Blaster shoots a Flipper as it flips onto its lane instead of
  simply running away;
- whether it evades when a shot is unavailable;
- whether movement and firing are visibly simultaneous when a Spike makes
  evasion appropriate;
- whether projectile defense remains useful and non-oscillating;
- whether ordinary enemy targeting resumes after immediate danger clears;
- whether seed `961028781` avoids its former Level 7 evasion loop; and
- whether the accepted exit strategy remains correct when an exit occurs.

### Complete visible-playback commands

Run each line from `C:\Users\nrnob\source\repos\Tempest`.

**Seed 1558015003**

```powershell
dotnet run --project src\Tempest.Game -- --playback-file "C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\level7-seed-1558015003-20-lives-completion-focused-27.34375hz-post-rim-flipper-strategy.json"
```

**Seed 1950150346**

```powershell
dotnet run --project src\Tempest.Game -- --playback-file "C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\level7-seed-1950150346-20-lives-completion-focused-27.34375hz-post-rim-flipper-strategy.json"
```

**Seed 1382399979**

```powershell
dotnet run --project src\Tempest.Game -- --playback-file "C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\level7-seed-1382399979-20-lives-completion-focused-27.34375hz-post-rim-flipper-strategy.json"
```

**Seed 1491869523**

```powershell
dotnet run --project src\Tempest.Game -- --playback-file "C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\level7-seed-1491869523-20-lives-completion-focused-27.34375hz-post-rim-flipper-strategy.json"
```

**Seed 961028781**

```powershell
dotnet run --project src\Tempest.Game -- --playback-file "C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\level7-seed-961028781-20-lives-completion-focused-27.34375hz-post-rim-flipper-strategy.json"
```

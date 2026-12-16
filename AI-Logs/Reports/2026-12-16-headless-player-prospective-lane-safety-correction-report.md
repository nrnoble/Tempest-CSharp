# Headless Test Player Prospective-Lane Safety Correction

## 1. Executive disposition

**IMPLEMENTATION CANDIDATE — AUTOMATED VALIDATION PASS; MANUAL ACCEPTANCE PENDING**

The development-only Level 7 Test Player now has one shared prospective-lane
safety predicate. Ordinary targeting and adjacent defensive lane selection reject:

- lane-proximate incoming enemy projectiles at the established 48-depth-unit
  threat threshold; and
- high-rim Flippers whose observable destination lane is the proposed lane.

The change is confined to test/headless policy code. No production gameplay
source was changed by this milestone. Neal's manual visual acceptance remains
required.

## 2. Starting repository state

- Branch: `master`
- HEAD: `d5862255263fde304945c4befa77b03ec864318a`
- Upstream: `origin/master`
- Pre-existing tracked modifications: `.gitignore`,
  `src/Tempest.Game/TempestGame.cs`,
  `tests/Tempest.Game.Tests/HeadlessLevel1PlayerTests.cs`, and
  `tests/Tempest.Game.Tests/HeadlessPlayerMilestone5Tests.cs`.
- Pre-existing untracked work included `.cursor/`, earlier AI-Logs, screenshots,
  test results, and other user material.
- The existing dirty state and accepted Test Player candidate work were
  preserved.
- No files were staged, committed, or pushed.

## 3. Controlling evidence

The controlling handoff was
[`2026-12-16-headless-player-five-recording-death-attribution-investigation-report.md`](../Reports/2026-12-16-headless-player-five-recording-death-attribution-investigation-report.md).

It confirmed 18 death-lifecycle starts: 11 Flipper-initiated and 7
enemy-projectile-initiated. The addressed limitation is the policy entering or
re-entering a lane already hazardous by observable projectile or high-rim
Flipper destination state.

Accepted rim-Flipper combat, projectile interception/evasion, exit strategy,
ordinary targeting after immediate danger clears, and simultaneous movement-and-
Fire behavior remain frozen. The accepted rim-Flipper correction report remains
the controlling handoff for that strategy.

## 4. Root cause and implementation

Ordinary targeting moved directly toward an enemy lane without a shared
prospective-entry guard. Adjacent safe-lane logic checked projectile and
Flipper state inconsistently, and its Flipper check compared the candidate lane
to the Flipper's current lane instead of its destination lane.

The implementation adds
`CompletionFocusedLevel7Policy.IsProspectiveLaneUnsafe(...)` in the development-
only policy file. It rejects a proposed lane for:

- a projectile in that lane with movement speed greater than zero and remaining
  rim distance at or below 48 depth units; or
- a Flipper at height 370 or above that is in the lane or is actively flipping
  with that lane as `DestinationLane`.

The same predicate is used by adjacent lane selection and projectile evasion.
Ordinary targeting first computes the immediate adjacent prospective lane and
does not enter it when unsafe. It can choose a deterministic safer adjacent
lane; if no safe lane exists, it preserves position rather than manufacturing
movement.

Snapshot destination-lane data and the existing captured movement state were
already read-only snapshot fields; no snapshot schema addition was required.

## 5. Evidence classification

- **Neal-specified Test Player behavior:** prospective-lane rejection.
- **DEVELOPMENT-ONLY:** policy, snapshot fixture, synthetic policy tests,
  deterministic runs, and fresh recordings.
- **PRODUCTION-DERIVED READ-ONLY STATE:** lane, height, projectile movement,
  Flipper state, and destination lane.
- **PROJECT TRANSLATION:** the existing 48-depth-unit projectile threshold is
  reused for relevance, with no threshold or speed retuning.
- **AUTOMATED EVIDENCE:** focused policy tests, 29 policy/regression tests,
  neighboring headless selection, recording replay, CLI replay, build, and diff
  checks.
- **MANUAL ACCEPTANCE PENDING:** visual lane-entry, evasion, oscillation, firing,
  and exit behavior.

## 6. Focused validation

PASS:

- high-rim Flipper destination ordinary-target guard;
- ordinary target projectile-lane guard;
- known projectile-lane re-entry guard;
- normal lane movement;
- distant projectile non-paralysis;
- no-safe-alternative deterministic position fallback;
- adjacent lane destination rejection through the shared predicate;
- existing rim-Flipper combat and Fire/movement combinations;
- existing projectile defense and exit strategy tests.

The protected recording-generation tests in the complete milestone class were
excluded after they correctly refused to overwrite prior recordings. Policy,
strategy, and neighboring tests passed.

Additional validation:

- policy and strategy selection: **PASS**, 30/30;
- neighboring headless/player regression selection: **PASS**, 62/62;
- fresh five-recording `GameplayPlaybackSession` test: **PASS**, 1/1;
- five deterministic seed comparison test: **PASS**, 1/1;
- production headless CLI validation: **PASS**, 5/5 at 12000/12000;
- Release solution build: **PASS**, 0 warnings and 0 errors;
- `git diff --check`: **PASS**.

The full solution test suite was not run because this remained a bounded
development-only policy change and no broader production surface was affected.

## 7. Five-seed comparison

Both the baseline and candidate use Level 7, 20 lives, normal mortality,
Zapper disabled, 27.34375 Hz enemy-firing opportunities, and 12,000 ticks.

| Seed | Post-rim-Flipper baseline | Prospective-lane candidate |
|---|---|---|
| 1558015003 | Level 11, Playing, 16 lives, 4 deaths, timeout | Level 10, Playing, 19 lives, 1 death, timeout |
| 1950150346 | Level 10, Playing, 17 lives, 3 deaths, timeout | Level 9, Playing, 18 lives, 2 deaths, timeout |
| 1382399979 | Level 10, Playing, 16 lives, 4 deaths, timeout | Level 10, PlayerDying, 18 lives, 2 deaths, timeout |
| 1491869523 | Level 10, PlayerDying, 17 lives, 3 deaths, timeout | Level 9, Playing, 14 lives, 6 deaths, timeout |
| 961028781 | Level 10, Playing, 17 lives, 3 deaths, timeout | Level 9, ExitDelay, 18 lives, 2 deaths, timeout |

Candidate outcome counts are deterministic harness results. The run exceeded
the baseline in three seeds and differed unfavorably in seed 1491869523.

No exact prospective-lane rejection counter or new death-attribution pass was
added. Existing passive evidence cannot prove that every previously confirmed
destination or projectile entry pattern disappeared or changed. The candidate
did reduce completed deaths in four of five runs, but not all excluded latch,
multiple-projectile, Spike-obstruction, or late-interception causes can be
attributed from this bounded run.

Seed 961028781 continues beyond Level 7 and entered a normal ExitDelay state.

## 8. Recording/replay validation

Fresh recordings were created without overwriting prior recordings.

| Seed | File | Bytes | Frames | Final live state | Lives | Replay |
|---|---|---:|---:|---|---:|---|
| 1558015003 | `level7-seed-1558015003-20-lives-completion-focused-27.34375hz-post-prospective-lane-safety.json` | 3160753 | 12000 | Playing / Level 10 | 19 | PASS |
| 1950150346 | `level7-seed-1950150346-20-lives-completion-focused-27.34375hz-post-prospective-lane-safety.json` | 3160517 | 12000 | Playing / Level 9 | 18 | PASS |
| 1382399979 | `level7-seed-1382399979-20-lives-completion-focused-27.34375hz-post-prospective-lane-safety.json` | 3161100 | 12000 | PlayerDying / Level 10 | 18 | PASS |
| 1491869523 | `level7-seed-1491869523-20-lives-completion-focused-27.34375hz-post-prospective-lane-safety.json` | 3162199 | 12000 | Playing / Level 9 | 14 | PASS |
| 961028781 | `level7-seed-961028781-20-lives-completion-focused-27.34375hz-post-prospective-lane-safety.json` | 3161347 | 12000 | ExitDelay / Level 9 | 18 | PASS |

Every file replayed through `GameplayPlaybackSession` with final state, lives,
score, and displayed level equal to the live run. All five production headless
CLI runs reached 12000/12000 with `RecordingCompleted`.

## 9. Complete playback commands

Run each line from `C:\Users\nrnob\source\repos\Tempest`.

**Seed 1558015003**

```powershell
dotnet run --project src\Tempest.Game -- --playback-file "C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\level7-seed-1558015003-20-lives-completion-focused-27.34375hz-post-prospective-lane-safety.json"
```

**Seed 1950150346**

```powershell
dotnet run --project src\Tempest.Game -- --playback-file "C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\level7-seed-1950150346-20-lives-completion-focused-27.34375hz-post-prospective-lane-safety.json"
```

**Seed 1382399979**

```powershell
dotnet run --project src\Tempest.Game -- --playback-file "C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\level7-seed-1382399979-20-lives-completion-focused-27.34375hz-post-prospective-lane-safety.json"
```

**Seed 1491869523**

```powershell
dotnet run --project src\Tempest.Game -- --playback-file "C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\level7-seed-1491869523-20-lives-completion-focused-27.34375hz-post-prospective-lane-safety.json"
```

**Seed 961028781**

```powershell
dotnet run --project src\Tempest.Game -- --playback-file "C:\Users\nrnob\source\repos\Tempest\UserData\GameplayRecordings\level7-seed-961028781-20-lives-completion-focused-27.34375hz-post-prospective-lane-safety.json"
```

## 10. Scope compliance

No latch redesign, projectile threshold or timing retuning, Spike-interception
redesign, offensive target expansion, exit strategy redesign, or production
gameplay change was made.

## 11. Remaining manual acceptance

Neal should verify:

- the Blaster does not knowingly enter a high-rim Flipper destination lane;
- it does not knowingly enter or immediately return to a lane containing a
  relevant observable projectile;
- ordinary targeting remains active in genuinely safe lanes;
- the player does not freeze or oscillate;
- rim-Flipper shooting remains effective;
- projectile interception/evasion remains effective;
- movement and Fire still combine appropriately;
- all observed exits remain correct;
- seed 961028781 continues progressing normally; and
- the strategy remains useful for timing-data collection.

## 12. Repository disposition

Changed or created for this candidate milestone:

- `tests/Tempest.Game.Tests/HeadlessLevel1PlayerTests.cs`
- `tests/Tempest.Game.Tests/HeadlessPlayerMilestone5Tests.cs`
- `AI-Logs/Prompts/2026-12-16-headless-player-prospective-lane-safety-correction-prompt.md`
- `AI-Logs/Reports/2026-12-16-headless-player-prospective-lane-safety-correction-report.md`
- Five fresh recordings in `UserData/GameplayRecordings/` with the
  `post-prospective-lane-safety.json` suffix.

Pre-existing tracked and untracked work was preserved. No unrelated files were
normalized or removed. No stage, commit, or push occurred.

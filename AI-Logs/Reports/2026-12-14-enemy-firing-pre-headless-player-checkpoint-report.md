# Enemy-Firing Pre-Headless-Player Checkpoint Report

**STATUS: PROVISIONAL LOCAL CHECKPOINT — FIRING CALIBRATION NOT ACCEPTED**

## Executive summary

The current shared enemy-firing governor and firing-opportunity/timebase
candidate were preserved as a provisional local checkpoint. This is not final
firing acceptance or a firing-milestone closeout. No firing behavior was
changed in this checkpoint task, the final cadence remains unresolved, no
headless-player work was started, and no push was made.

The repository worktree contained unrelated and protected material. The index
was clean at entry. Candidate source/tests and directly relevant firing
continuity records were selectively staged; the unrelated `.gitignore` change,
other local records, screenshots, and test-result artifacts were left untouched.

## Starting state and authority

- Branch: `master`
- HEAD: `b513df6eddf85a5df3085ae9fda4f03277ac5b26`
  (`Record Git closeout verification evidence`)
- Upstream: `origin/master`
- Starting index: clean; no staged changes.
- Starting tracked worktree: 17 modified paths. These included the firing
  candidate and development-only Level 14 firing diagnostic, plus an unrelated
  `.gitignore` change that was not staged.
- Starting untracked state included firing implementation/tests and AI-Logs,
  unrelated AI-Logs, `.cursor/mcp.json`, screenshots, and `TestResults`
  outputs. These were preserved.
- The protected `TEMP/GameplayRecordings/lvl1-16.json` was not inspected,
  modified, staged, or committed.
- Authority was current source/Git state and the current 2026-12-14 firing
  governor, cadence investigation, and timebase-candidate records. The
  opt-in Level 14 diagnostic and its 2026-12-13 paired records are included
  only as directly related firing-development continuity; the diagnostic
  remains development-only and is not normal production gameplay.

## Neal's latest manual firing observations

The following are Neal's supplied manual observations, not measurements made
by this checkpoint task:

1. Neal manually tested the current enemy-firing/timebase candidate.
2. Overall gameplay is improved relative to the earlier excessive-firing
   candidate.
3. Production Spikers are firing.
4. The firing-opportunity/timebase architecture appears to improve enemy
   firing behavior.
5. The current default firing cadence is **27.34375 Hz**, which Neal considers
   somewhat faster than MAME.
6. Neal experimented with lower cadence values. **20 Hz** currently appears
   closer to his MAME observations, but he believes 20 Hz may overcompensate.
7. At approximately 27 Hz, Neal estimates a playthrough looks MAME-like in
   enemy repeat-fire behavior about **25% of the time**. This is a subjective
   manual estimate, not an instrumented measurement.
8. Repeat-fire behavior varies significantly between plays with enemy entry
   timing, destruction timing, enemy lifetime, and other gameplay
   circumstances.
9. Neal's current manual MAME observation is that an individual enemy fires
   more than once before reaching the rim only approximately **10%-15%** of
   the time. This is **ARCADE-OBSERVED/manual estimation**, not a measured
   MAME statistic or a production numeric requirement.
10. At 20 Hz, C# currently appears more consistent with the manually observed
    MAME pattern, with enemies only occasionally firing more than once before
    the rim.
11. Final enemy-firing cadence is **UNRESOLVED** and has **NOT** been manually
    accepted.
12. Neal observed no other new gameplay problems during this manual testing.

## Candidate state and scope

- Default candidate: **27.34375 Hz**.
- Manual comparison candidate: **20 Hz appears closer, but may
  overcompensate**.
- Final firing cadence: **UNRESOLVED**.
- Manual acceptance of final cadence: **PENDING**.
- No gameplay, firing scheduler, firing cadence/default, Tanker, Spiker,
  Flipper, tests, or recording behavior was changed by this checkpoint task.
- No headless-player functionality or architecture investigation was started.
- No interactive game was launched by the agent.
- `TEMP/GameplayRecordings/lvl1-16.json` was not modified or staged.

## Selected checkpoint files

The following 33 paths were selected for the provisional checkpoint:

### Production and diagnostic source

- `src/Tempest.Game/Debug/DebugController.cs`
- `src/Tempest.Game/Debug/GameplayRecordingFile.cs`
- `src/Tempest.Game/Debug/GameplayStartupConfiguration.cs`
- `src/Tempest.Game/Gameplay/EnemyFiringGovernor.cs`
- `src/Tempest.Game/Gameplay/Tanker.cs`
- `src/Tempest.Game/Program.cs`
- `src/Tempest.Game/Properties/AssemblyInfo.cs`
- `src/Tempest.Game/TempestGame.cs`

### Firing regression tests

- `tests/Tempest.Game.Tests/ArcadeFlipperFiringTests.cs`
- `tests/Tempest.Game.Tests/EnemyFiringGovernorTests.cs`
- `tests/Tempest.Game.Tests/Level14ProductionTests.cs`
- `tests/Tempest.Game.Tests/Level16ProductionTests.cs`
- `tests/Tempest.Game.Tests/Level18ProductionTests.cs`
- `tests/Tempest.Game.Tests/Level3MixedWaveTests.cs`
- `tests/Tempest.Game.Tests/Level3TestModeTests.cs`
- `tests/Tempest.Game.Tests/Level7SpikerFiringTests.cs`
- `tests/Tempest.Game.Tests/Level9ProductionTests.cs`
- `tests/Tempest.Game.Tests/Level9SpikerProjectileRelativeSpeedTests.cs`
- `tests/Tempest.Game.Tests/TankerProjectileLeadTests.cs`

### Firing prompt/report continuity

- `AI-Logs/Prompts/2026-12-13-level14-enemy-firing-governor-holdoff-ab-calibration-prompt.md`
- `AI-Logs/Reports/2026-12-13-level14-enemy-firing-governor-holdoff-ab-calibration-report.md`
- `AI-Logs/Prompts/2026-12-14-enemy-firing-core-timing-investigation-prompt.md`
- `AI-Logs/Reports/2026-12-14-enemy-firing-core-timing-investigation-report.md`
- `AI-Logs/Prompts/2026-12-14-rom-enemy-species-enm-shoot-investigation-prompt.md`
- `AI-Logs/Reports/2026-12-14-rom-enemy-species-enm-shoot-investigation-report.md`
- `AI-Logs/Prompts/2026-12-14-shared-enemy-firing-governor-implementation-prompt.md`
- `AI-Logs/Reports/2026-12-14-shared-enemy-firing-governor-implementation-report.md`
- `AI-Logs/Prompts/2026-12-14-firing-cadence-playback-divergence-investigation-prompt.md`
- `AI-Logs/Reports/2026-12-14-firing-cadence-playback-divergence-investigation-report.md`
- `AI-Logs/Prompts/2026-12-14-enemy-firing-timebase-candidate-prompt.md`
- `AI-Logs/Reports/2026-12-14-enemy-firing-timebase-candidate-report.md`
- `AI-Logs/Prompts/2026-12-14-enemy-firing-pre-headless-player-checkpoint-prompt.md`
- `AI-Logs/Reports/2026-12-14-enemy-firing-pre-headless-player-checkpoint-report.md`

The Level 14 tests and diagnostic paths above are opt-in/development-only
firing continuity already present in the worktree, not a change to ordinary
production firing behavior in this task.

## Intentionally not staged

### Tracked unrelated change

- `.gitignore` — the existing addition for
  `/Reference/arcade/MBUCOD.V05.txt` is unrelated to the firing checkpoint.

### Other AI-Logs

These local prompt/report records were left untracked because they are separate
historical investigations or other task records, not the current candidate's
direct paired continuity set:

- `AI-Logs/Prompts/2026-12-04-workspace-normalization-prompt.md`
- `AI-Logs/Reports/2026-12-04-workspace-normalization-continuation-report.md`
- `AI-Logs/Reports/2026-12-04-workspace-normalization-report.md`
- `AI-Logs/Prompts/2026-12-08-pulsar-audio-visual-destructive-boundary-waveform-duration-investigation-prompt.md`
- `AI-Logs/Reports/2026-12-08-level200-canonical-presentation-owner-runtime-correction-report.md`
- `AI-Logs/Reports/2026-12-08-level200-pulsar-only-death-reconstruction-correction-report.md`
- `AI-Logs/Prompts/2026-12-13-atari-csharp-core-timebase-enemy-shot-holdoff-investigation-prompt.md`
- `AI-Logs/Reports/2026-12-13-atari-csharp-core-timebase-enemy-shot-holdoff-investigation-report.md`
- `AI-Logs/Prompts/2026-12-13-atari-state04-cadence-runtime-reconciliation-prompt.md`
- `AI-Logs/Reports/2026-12-13-atari-state04-cadence-runtime-reconciliation-report.md`
- `AI-Logs/Prompts/2026-12-13-global-enemy-shot-firing-rom-investigation-prompt.md`
- `AI-Logs/Reports/2026-12-13-global-enemy-shot-firing-rom-investigation-report.md`

### Protected/editor/test-result material

- `.cursor/mcp.json` — left untouched; no editor configuration staged.
- `screenshot000.png`, `screenshot001.png`, `screenshot002.png`,
  `screenshot003.png`, `screenshot004.png` — protected screenshots, not
  inspected or staged.
- `tests/Tempest.Game.Tests/TestResults/39004776-c133-40cc-a6d4-ac870398c5bd/Sequence_ff0138d0a8b941c0a76dac8acd4cec54.xml`
- `tests/Tempest.Game.Tests/TestResults/39004776-c133-40cc-a6d4-ac870398c5bd/testhost_68192_20261206T000245_hangdump.dmp`
- `tests/Tempest.Game.Tests/TestResults/5d7ee889-ec55-4b98-ab7c-eecc47f0fe76/Sequence_aa85155142204dffa04fad2c1e2c4dd8.xml`
- `tests/Tempest.Game.Tests/TestResults/5d7ee889-ec55-4b98-ab7c-eecc47f0fe76/testhost_50060_20261214T023336_hangdump.dmp`
- `tests/Tempest.Game.Tests/TestResults/675774e1-acaf-40a5-a58a-d3f70e5470d3/Sequence_cdd8f074b9d94e7fb9d6616ff530e8a2.xml`
- `tests/Tempest.Game.Tests/TestResults/675774e1-acaf-40a5-a58a-d3f70e5470d3/testhost_98828_20261206T000509_hangdump.dmp`
- `tests/Tempest.Game.Tests/TestResults/811d6e8f-2977-43c4-bb79-c0311a5ddc8d/Sequence_a94425ade73a476fa6119cc4ef534f79.xml`
- `tests/Tempest.Game.Tests/TestResults/95d417dd-3b53-4fe1-acd3-576ef9e51ec8/Sequence_c888e69203714be887887dd03c847826.xml`
- `tests/Tempest.Game.Tests/TestResults/95d417dd-3b53-4fe1-acd3-576ef9e51ec8/testhost_60444_20261214T023432_hangdump.dmp`
- `tests/Tempest.Game.Tests/TestResults/e4ddd026-ee4b-46d3-b19c-2f3be853e633/Sequence_c15fe13518a24466a321b7cb5d6b62b4.xml`
- `tests/Tempest.Game.Tests/TestResults/e4ddd026-ee4b-46d3-b19c-2f3be853e633/testhost_75532_20261206T000404_hangdump.dmp`
- `tests/Tempest.Game.Tests/TestResults/e9a55e95-8d6c-4099-b0e3-b9851122fba0/Sequence_48a4c75430ae47fd9707ddc2d431822a.xml`
- `tests/Tempest.Game.Tests/TestResults/eda33b01-7a60-4934-8fab-dc0b022bebd3/Sequence_21a18c123029481f81d6119d40c381a1.xml`
- `tests/Tempest.Game.Tests/TestResults/eda33b01-7a60-4934-8fab-dc0b022bebd3/testhost_51800_20261206T000432_hangdump.dmp`

`TEMP/GameplayRecordings/lvl1-16.json` remains protected and unmodified.
Newer test output created by the bounded validation, if any, is also not staged.

## Validation

Fresh checkpoint validation completed:

| Validation | Result |
|---|---|
| Focused governor tests | **PASS** — 30 passed, 0 failed |
| Tanker/Spiker and related production regression filter | **PASS** — 497 passed, 0 failed |
| Level 14 development-only diagnostic regression tests | **PASS** — 20 passed, 0 failed |
| Fresh non-incremental Release solution build | **PASS** — 0 warnings, 0 errors |
| Pre-stage `git diff --check` | **PASS** |

Commands:

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --filter "FullyQualifiedName~EnemyFiringGovernorTests" --blame-hang-timeout 5m
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --filter "FullyQualifiedName~Tanker|FullyQualifiedName~Spiker|FullyQualifiedName~Level3MixedWaveTests|FullyQualifiedName~Level3TestModeTests|FullyQualifiedName~Level16ProductionTests|FullyQualifiedName~Level18ProductionTests" --blame-hang-timeout 5m
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --filter "FullyQualifiedName~Level14ProductionTests" --blame-hang-timeout 5m
dotnet build TempestCSharp.slnx --configuration Release --no-incremental
git diff --check
```

The complete test suite was not rerun. The latest candidate report records the
inherited non-green state as: campaign profile **1 failed, 4 passed**; the
previously failing nine-test subset **7 failed, 2 passed**; and full solution
**2740 passed, 10 failed, 0 skipped**. The reported failures include the
protected campaign-profile mismatch, Level 15 identity/Fuseball failures,
Level 26 cargo-reconstruction failures, and two Level 6 Flipper-firing tests.
The profile mismatch remains unresolved. This checkpoint does not claim that
any inherited failure was fixed.

## Pre-commit review and commit

Before commit, the staged path list and complete staged diff were reviewed.
Protected recordings, screenshots, ROM/reference assets, test-result files,
`.cursor/` content, and unrelated work were excluded. The candidate-related
source/test paths and the firing continuity records above are the only staged
paths. The required pre-stage `git diff --check` passed. A post-stage
`git diff --cached --check` reported only existing formatting in two included
historical reports: Markdown hard-break trailing spaces in
`2026-12-14-firing-cadence-playback-divergence-investigation-report.md`
(lines 3 and 333) and an extra blank line at EOF in
`2026-12-14-rom-enemy-species-enm-shoot-investigation-report.md` (line 298).
Those historical records were not rewritten; no source or checkpoint-report
whitespace issue was reported. All other staged paths passed
`git diff --cached --check` when those two historical reports were excluded.

Requested commit subject:

```text
Checkpoint enemy-firing candidate before headless-player work
```

This report is included in that commit. Because a commit cannot contain its own
resulting hash without changing that hash, the final hash and post-commit state
will be appended to this local report after commit. That append will remain
unstaged so the task still creates exactly one commit and does not amend it.

## Post-commit verification

- Full commit: `282992d4dee502192f92279a7fd30c0eb929cbd2`
- Subject: `Checkpoint enemy-firing candidate before headless-player work`
- Exact local commit command result: `33 files changed, 5397 insertions(+), 185 deletions(-)`.
- Current branch: `master`
- Configured upstream: `origin/master`
- Local comparison with the existing upstream-tracking ref: 0 behind, 1 ahead.
  No fetch was run.
- The protected recording path is absent from both the checkpoint commit's
  changed paths and the index. It was not modified by this task.
- No push command was issued; no remote branch was created.

The index is clean. The only tracked worktree changes are the pre-existing
unrelated `.gitignore` edit and this report's post-commit verification
append. The report append is intentionally unstaged: the report must record
the resulting hash, and including that hash in the same commit would change
the hash. Leaving this append local preserves the requirement for exactly one
commit and no amend. No firing source or test change remains unstaged.

Untracked local material remains unchanged: `.cursor/mcp.json`; the historical
AI-Logs paths listed under **Other AI-Logs**; `screenshot000.png` through
`screenshot004.png`; and the listed files under
`tests/Tempest.Game.Tests/TestResults/`. None is staged or committed.

**NO PUSH occurred.** Final disposition: **LOCAL CHECKPOINT ONLY — NOT
PUSHED**. Firing cadence remains unresolved and not manually accepted.

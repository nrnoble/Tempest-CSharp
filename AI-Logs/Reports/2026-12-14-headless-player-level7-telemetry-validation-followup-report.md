# Milestone 5 Follow-up — Level 7 Telemetry Validation

**Status: READY FOR MILESTONE 5 CANDIDATE CLOSEOUT**

**Executive classification: SAME INHERITED DIVERGENCE ESTABLISHED**

This follow-up established that the accepted campaign-profile failure is present
unchanged at provisional checkpoint
`282992d4dee502192f92279a7fd30c0eb929cbd2` and at the current Milestone 5
candidate. The candidate introduced no evidence of an additional gameplay
divergence in the bounded profile comparison or in the targeted known-failure
subset. This report does not accept the firing milestone, establish arcade
firing cadence, or make the protected campaign profile passing.

## 1. Starting Git state

- Branch: `master`
- HEAD: `282992d4dee502192f92279a7fd30c0eb929cbd2`
- Subject: `Checkpoint enemy-firing candidate before headless-player work`
- Upstream: `origin/master`
- Local tracking: 1 ahead, 0 behind
- Index: clean
- Pre-existing tracked modifications:
  - `.gitignore`
  - `AI-Logs/Reports/2026-12-14-enemy-firing-pre-headless-player-checkpoint-report.md`
  - `src/Tempest.Game/TempestGame.cs`
- Relevant untracked Milestone 2-5 source/tests/report files were present,
  including the Milestone 5 telemetry source, four headless-player test files,
  and Milestone 5 reports/prompts.
- No existing modification or untracked material was cleaned, reset, stashed,
  normalized, overwritten, or absorbed.

## 2. Comparison scope

- Provisional firing checkpoint:
  `282992d4dee502192f92279a7fd30c0eb929cbd2`
- Candidate: current main worktree with uncommitted Milestone 5 source and tests
- Telemetry candidate source: `src/Tempest.Game/Debug/EnemyActorTelemetry.cs`
  plus passive capture in `src/Tempest.Game/TempestGame.cs`
- Level 7 configuration and policy remained unchanged.
- Candidate and baseline were not committed or pushed.

## 3. Temporary worktree

A detached temporary worktree was created from the checkpoint at:
`C:\Users\nrnob\source\repos\Tempest-Baseline-M5`.

The protected recording
`TEMP/GameplayRecordings/lvl1-16.json` was copied as read-only comparison input
into the temporary worktree. It was not regenerated or modified in the normal
workspace.

The worktree was removed after the baseline run. Final worktree list contained
only the normal repository directory, and the temporary path no longer existed.

## 4. Campaign-profile checkpoint

Test command shape for both trees:

```text
dotnet test <test-project> --configuration Release
  --filter FullyQualifiedName=Tempest.Game.Tests.CampaignProfileTests.AcceptedRecordingMatchesEveryCheckpointAndFinalTelemetry
  --blame-hang-timeout 10m --nologo
```

Checkpoint result:

- Completion: Failed
- First failing checkpoint: Level 3 / ExitZoom
- Last passing checkpoint: Level 3 / Playing
- Missing expected frame: 2643
- Exact diagnostic: `recordingFrame = missing (expected 2643)`
- Final telemetry: unavailable beyond the test's first mismatch diagnostic

Candidate result:

- Same completion status: Failed
- Same first failing checkpoint: Level 3 / ExitZoom
- Same last passing checkpoint: Level 3 / Playing
- Same missing frame and exact diagnostic
- Final telemetry: unavailable beyond the test's first mismatch diagnostic

The two runs therefore agree on the first mismatch and the immediately
preceding checkpoint. This is stronger than a matching error message alone:
both bounded replay paths reproduce the same missing frame boundary and last
passing Level 3 / Playing state. No later candidate-versus-checkpoint
state difference was established by this comparison.

Earliest established candidate-versus-checkpoint divergence: none established.

## 5. Level 7 seed 4225

- Outcome: `GameOver`
- Ticks: `2329`
- Lives remaining: `0`
- Player deaths: `3`
- Score: `2594`
- Final game state: `GameOver`
- Final displayed level: not recorded by the existing test output
- Super Zapper: Disabled, not used
- Effective firing cadence: `27.34375 Hz`

Tanker observations:

- Physical instances: `12`
- Successful shots: `11`
- Distribution by successful shots per physical actor:
  `0:2, 1:9, 2:1, 3+:0`
- Confirmed repeat-fire physical actors: `1`
- Unknown-attribution events: `0`
- Termination categories in lifetime histories:
  destroyed by player shot `12`, NaturalCargoRelease `8`,
  PlayerDeathReconstructionInterrupted `8`, GameOver `5`,
  ReturnedToReserve lifetimes not applicable to Tankers

Spiker observations:

- Physical instances: `21`
- Successful shots: `36`
- Distribution by successful shots per physical actor:
  `0:3, 1:9, 2:4, 3+:5`
- Confirmed repeat-fire physical actors: `9`
- Unknown-attribution events: `0`
- Repeat-lifetime examples and inter-shot intervals were emitted by the
  representative test.

Lifetime quality:

- Complete lifetimes: `35`
- Interrupted lifetimes: `13`
- Termination categories overall:
  DestroyedByPlayerShot `12`, GameOver `5`, NaturalCargoRelease `8`,
  PlayerDeathReconstructionInterrupted `8`, ReturnedToReserve `15`
- No Super Zapper, rim-arrival, level-completion, scenario-timeout, or unknown
  termination category was observed in this run output.

## 6. Level 7 seed 1981

- Outcome: `GameOver`
- Ticks: `2501`
- Lives remaining: `0`
- Player deaths: `3`
- Score: `2228`
- Final game state: `GameOver`
- Final displayed level: not recorded by the existing test output
- Super Zapper: Disabled, not used
- Effective firing cadence: `27.34375 Hz`

Tanker observations:

- Physical instances: `14`
- Successful shots: `13`
- Distribution by successful shots per physical actor:
  `0:2, 1:11, 2:1, 3+:0`
- Confirmed repeat-fire physical actors: `1`
- Unknown-attribution events: `0`
- Tanker lifetime categories include NaturalCargoRelease `8`,
  PlayerDeathReconstructionInterrupted `10`, DestroyedByPlayerShot `14`,
  and GameOver `1`

Spiker observations:

- Physical instances: `22`
- Successful shots: `36`
- Distribution by successful shots per physical actor:
  `0:3, 1:8, 2:7, 3+:4`
- Confirmed repeat-fire physical actors: `11`
- Unknown-attribution events: `0`
- Repeat-lifetime examples and inter-shot intervals were emitted by the
  representative test.

Lifetime quality:

- Complete lifetimes: `37`
- Interrupted lifetimes: `11`
- Termination categories overall:
  DestroyedByPlayerShot `14`, GameOver `1`, NaturalCargoRelease `8`,
  PlayerDeathReconstructionInterrupted `10`, ReturnedToReserve `15`
- No Super Zapper, rim-arrival, level-completion, scenario-timeout, or unknown
  termination category was observed in this run output.

## 7. Historical successful-shot accounting

The telemetry captures `EnemyActorTelemetryEventKind.Fired` only from the
successful projectile-allocation path for Tankers and Spikers. The event records
the actual source actor object and bullet, and is converted by the observer
from that source into stable physical-actor and lifetime keys.

This count excludes:

- firing attempts;
- random-pressure rejection;
- full-capacity rejection;
- currently active projectile count;
- projectile removal or destruction after allocation.

The persistent history records successful allocation after the projectile
disappears. Focused capacity-rejection coverage passed. Unknown attribution
remained explicit and yielded zero unknown events in both Level 7 seeds.

## 8. Deterministic repeat

Two fresh runs of `BoundedAdaptiveLevel7RunsCaptureTankerAndSpikerFireHistories`
produced identical:

- seed outcomes;
- tick counts;
- final states;
- lives/deaths/scores;
- firing cadences;
- per-seed physical actor counts;
- per-seed firing distributions;
- successful firing-event counts;
- ordered repeat-lifetime output;
- lifetime/termination distributions.

The existing Level 1 `TwoFreshRunsProduceIdenticalOrderedEventSequences` test
also passed. No elapsed wall-clock timing was used as gameplay state.

## 9. Telemetry passivity

`EnablingActorTelemetryPreservesFixedSeedGameplayAndRandomConsumption` passed.
The 1,200-tick fixed-seed probe matched telemetry disabled/enabled:

- random-call counts;
- sampled gameplay frames;
- firing-event capture did not alter the gameplay frames.

No telemetry read is used by the player policy, and no gameplay hook in this
follow-up changed firing, movement, lifecycle, player input, collision, scoring,
death/reconstruction, completion, RNG, or projectile allocation.

## 10. Level 6/15/26 failure classification

The bounded subset containing Arcade Flipper, Level 15 Tube/Fuseball, and
Level 26 cargo reconstruction tests produced the following:

- Baseline: 9 failed, 48 passed
- Candidate: 9 failed, 48 passed

The failing names and diagnostics were the same in both trees, including:

- two Level 6 Flipper-firing diagnostics;
- five Level 15 identity/Fuseball assertions;
- two Level 26 cargo reconstruction parameter cases.

Classification:

- Level 6 failures: **present at the provisional firing checkpoint**
- Level 15 failures: **present at the provisional firing checkpoint**
- Level 26 failures: **present at the provisional firing checkpoint**

No Milestone 5-specific blocker was established in this subset. The candidate
did not create a new failing test not present at the checkpoint.

## 11. Focused validation

- Milestone 5 complete class: 8 passed, 0 failed
- Headless Milestone 3-5 combined filter: 34 passed, 0 failed
- Level 7 representative seed test: 1 passed, 0 failed
- Telemetry passivity test: 1 passed, 0 failed
- Deterministic repeat test:
  `TwoFreshRunsProduceIdenticalOrderedEventSequences`: passed
- Capacity-rejected and actor-attribution tests in the Milestone 5 class: passed

The earlier 188-test campaign subset remains historical; this follow-up reran
the bounded combined Milestone 3-5 subset with 34 exact passes.

## 12. Release build and diff

Fresh non-incremental Release build:

- Solution: `TempestCSharp.slnx`
- Result: succeeded
- Warnings: `0`
- Errors: `0`

`git diff --check`: passed.

`git diff --cached --check`: passed; no staged changes were present.

No files were staged.

## 13. Files changed by this follow-up

- [Headless level 7 telemetry test](../../tests/Tempest.Game.Tests/HeadlessPlayerMilestone5Tests.cs)
  added per-seed shot-distribution and repeat-physical-actor diagnostic output.
- [Follow-up prompt](../Prompts/2026-12-14-headless-player-level7-telemetry-validation-followup-prompt.md)
  preserved the substantive task.
- [This follow-up report](2026-12-14-headless-player-level7-telemetry-validation-followup-report.md)
  recorded the bounded validation outcome.

No production gameplay source, firing cadence, firing behavior, accepted profile,
accepted recording, protected asset, or private scratchpad was modified by this
follow-up.

## 14. Remaining unresolved issues

- The protected campaign profile remains failing at Level 3 / ExitZoom.
- Firing cadence 27.34375 Hz remains unresolved and unaccepted.
- The firing milestone itself remains pending later manual/closeout authority.
- Level 6, Level 15, and Level 26 failures remain inherited candidate
  limitations, not repaired in this follow-up.
- The existing test output does not expose a final displayed level for the
  4225/1981 seed runs; the run data instead establishes final game state.

## 15. Recommended next step

Proceed to Milestone 5 candidate closeout review using this report and the
Milestone 5 implementation report. Preserve the protected profile mismatch and
the pre-existing firing-cadence/Level 6/15/26 limitations as known unresolved
items. Do not claim gameplay acceptance or arcade-fidelity acceptance.

## 16. Explicit exclusions

- No interactive game was launched.
- No gameplay recording was modified.
- No firing behavior was changed.
- No firing default was changed.
- No commit was made.
- No push was made.

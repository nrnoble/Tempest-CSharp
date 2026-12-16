# Tempest: Create Five Post-Correction Adaptive Player Playback Files

## Mandatory preflight

Read this entire user-provided task before taking any action.

Before invoking tools, reading files, executing commands, or modifying the repository, locate exactly one complete standalone completion token beginning with `TEMPEST-END-`.

The token must contain only uppercase ASCII letters, digits, and hyphens and appear on its own line.

Automatically appended VS Code context, reminders, attachment metadata, and tagged-file information after the token must not invalidate it.

This check detects an incomplete or truncated user task, not appended agent context.

If exactly one valid completion token cannot be found, stop before any project or repository action and explain why.

Ignore incidental open editor tabs, selections, and files as task instructions unless explicitly identified here.

Deliberately inspect repository files required for this task.

Follow `.github/copilot-instructions.md`, including its repository protection, bounded execution, security, and failure-reporting requirements.

## 1. Objective

Create **five new deterministic visible-playback files** representing the current adaptive Test Player after implementation of the anticipatory exit-lane and Spike strategy.

Neal previously watched the pre-correction recordings and identified the repeated Spike-exit problem.

Those historical recordings must remain unchanged.

The new recordings are required so Neal can visually inspect the corrected policy.

### Primary deliverable

Exactly five new playback files corresponding to these gameplay seeds:

1. `1558015003`
2. `1950150346`
3. `1382399979`
4. `1491869523`
5. `961028781`

Do not report COMPLETE unless all five files physically exist and have been verified as loadable by the existing visible playback path.

A report without the five playback files is not completion.

## 2. Exact gameplay configuration

Every new recording must use:

- Production Level: **7**
- Adaptive policy: `CompletionFocusedLevel7Policy`
- Current anticipatory exit-lane and Spike correction: **enabled through the current policy implementation**
- Starting lives: **20**
- Enemy-firing opportunity frequency: **27.34375 Hz**
- Normal mortality: **enabled**
- Invincibility: **disabled**
- Super Zapper: **disabled**
- Maximum run bound: **12,000 simulation ticks**
- Gameplay seed: one of the five exact seeds above

Do not change any other scenario configuration.

The recordings must represent the adaptive player's actual generated `PlayerInput`.

Do not approximate or manually script the Test Player's decisions.

## 3. Preserve historical recordings

Existing pre-correction Level 7 recordings are historical evidence.

Do not:

- overwrite them,
- rename them,
- delete them,
- edit them,
- regenerate them in place, or
- use their filenames for the new recordings.

The previously identified recording includes:

`UserData\GameplayRecordings\level7-seed-1558015003-20-lives-completion-focused-27.34375hz.json`

Treat that and the other pre-correction recordings as immutable before-state evidence.

The new files must have clearly different filenames indicating that they are post-exit-strategy recordings.

## 4. Required output location

Place all five new files in the existing ignored recording directory:

`UserData\GameplayRecordings\`

Use deterministic descriptive filenames.

Recommended pattern:

`level7-seed-{SEED}-20-lives-completion-focused-27.34375hz-post-exit-strategy.json`

Use the same pattern for all five seeds.

If the existing recording subsystem imposes another filename convention, preserve compatibility while ensuring the five files are unmistakably distinguishable from the pre-correction recordings.

## 5. Capture the adaptive player's actual inputs

Inspect the existing adaptive-player harness and deterministic recording subsystem.

Feed the actual adaptive policy output into the existing recording path.

The recorded input sequence must include:

- rim movement,
- firing,
- periods of no input,
- ordinary Blaster deaths,
- reconstruction,
- exit preparation,
- pre-exit repositioning,
- exit descent,
- firing during exit,
- any exit retries,
- transition to Level 8 where reached, and
- continued gameplay until the bounded run terminates.

Do not generate only an action summary.

Do not create a video.

Do not create a parallel gameplay simulator.

Do not duplicate production gameplay.

Use the existing accepted gameplay recording/playback format.

## 6. Preserve deterministic scenario behavior

The anticipatory exit implementation report recorded these post-correction headless outcomes:

### Seed `1558015003`

- Post-correction: GameOver
- Tick: 9556
- Displayed level reached: Level 8
- Final lives: 0

### Seed `1950150346`

- Post-correction: GameOver
- Tick: 9977
- Displayed level reached: Level 8
- Final lives: 0

### Seed `1382399979`

- Post-correction: GameOver
- Tick: 10025
- Displayed level reached: Level 8
- Final lives: 0

### Seed `1491869523`

- Post-correction: GameOver
- Tick: 10246
- Displayed level reached: Level 8
- Final lives: 0

### Seed `961028781`

- Post-correction: Timeout
- Tick: 12000
- Displayed level: Level 7
- Final lives: 19

Use these as expected post-correction reference outcomes.

A newly recorded deterministic run should reproduce the applicable current scenario.

If it does not:

1. Do not silently accept the different trajectory.
2. Determine whether current source has legitimately changed since the reported run.
3. Determine whether recording itself changes simulation behavior.
4. Report the exact discrepancy.
5. Preserve both historical evidence and current results.

Do not modify gameplay to force the old outcome.

## 7. Validate recording passivity

Recording must not alter adaptive gameplay.

For each seed, where existing infrastructure permits, compare:

- unrecorded adaptive run,
- recording-enabled adaptive run.

Verify equality of relevant deterministic state:

- player input per tick,
- gameplay RNG calls/results,
- player lane/state,
- lives,
- deaths,
- level/state,
- score,
- enemy state,
- successful player-shot allocation,
- successful enemy-shot allocation,
- exit attempts,
- final outcome, and
- termination tick.

Use existing deterministic comparison infrastructure wherever possible.

Do not invent a weaker comparison if exact deterministic state is already available.

If recording changes adaptive gameplay, stop and report BLOCKED.

Do not deliver misleading playback files.

## 8. Validate visible playback compatibility

Each file must be loadable through the existing normal visible playback system.

For each recording:

1. Verify the parser accepts the file.
2. Verify the scenario metadata is recognized.
3. Verify the complete input stream is available.
4. Verify deterministic playback can advance through the recorded sequence.
5. Verify death/reconstruction states are represented.
6. Verify exit input is preserved.
7. Verify the expected final bounded outcome where automated evidence supports it.

Do not launch the interactive game for Neal's manual acceptance.

Use automated playback verification only.

If the current visible playback implementation cannot reproduce development-only starting-lives or firing-frequency metadata from the file, make only the smallest recording/playback integration necessary to faithfully reproduce the scenario.

Do not redesign playback.

If faithful reproduction cannot be achieved safely, report BLOCKED rather than creating files that appear valid but replay a different scenario.

## 9. Timeout recording behavior

Seed:

`961028781`

ends because the experiment reaches its 12,000-tick bound.

Record the complete adaptive input sequence through tick 12,000.

Do not fabricate:

- GameOver,
- level completion,
- player death, or
- additional inputs beyond the experimental bound.

Document what the existing playback system does when it reaches the end of this recording.

If control returns to Neal after the recording ends, state that.

If playback terminates or pauses instead, state the actual current behavior.

## 10. Do not change the policy

This milestone is for recording, not further Test Player development.

Do not modify:

- exit-lane ranking,
- reachability,
- exit firing,
- exit retry behavior,
- enemy-projectile defense,
- rim-Flipper combat,
- ordinary target selection,
- movement strategy,
- starting-life mechanics,
- firing-frequency behavior,
- enemy behavior,
- production gameplay, or
- statistical telemetry.

The current anticipatory exit implementation is the subject being observed.

Do not improve it while creating the recordings.

If a policy problem becomes obvious during automated verification, report it for Neal's manual review.

## 11. Repository protection

Before work, inspect:

- current branch and HEAD,
- upstream,
- Git status,
- staged changes,
- modified tracked files, and
- untracked material.

Preserve all existing user work.

Do not:

- reset,
- clean,
- restore,
- discard,
- stage,
- commit, or
- push.

Do not create an alternate Git worktree.

The authorized outputs are:

1. Five new playback files under `UserData\GameplayRecordings\`.
2. This paired saved prompt.
3. One dated report.
4. Only narrowly required recording/playback source or test changes if faithful capture cannot otherwise be achieved.

Do not stage or commit anything.

## 12. Focused validation

Run bounded validation covering:

1. Adaptive input capture.
2. Recording serialization.
3. Recording deserialization.
4. Recording passivity.
5. Playback determinism.
6. Twenty-life metadata.
7. Firing-frequency metadata.
8. Death/reconstruction.
9. Exit input.
10. Timeout input-stream termination.
11. Existing recording/playback regressions.
12. Relevant adaptive-player regressions.
13. Release build.
14. `git diff --check`.

Use explicit VSTest hang timeouts.

Do not run large statistical experiments.

Do not launch MAME.

Do not wait indefinitely for stalled processes.

No canceled, blocked, timed-out, or incomplete check may be reported as passed.

## 13. Required file verification

Before reporting completion, explicitly verify on disk that all five files exist.

List each exact absolute path.

Also verify:

- each file is nonempty,
- each parses successfully,
- five unique gameplay seeds are present,
- filenames are unique,
- no pre-correction recording was overwritten, and
- creation timestamps correspond to this milestone.

Do not infer file existence merely because serialization returned success.

Actually inspect the filesystem.

## 14. Manual playback commands

Provide Neal with one exact Windows playback command for each of the five files.

Use only current supported command-line syntax.

Example form only:

`dotnet run --project src\Tempest.Game -- --playback-file "FULL_PATH"`

Verify the actual current project path and argument before reporting it.

Do not invent arguments.

The commands must point to the newly created post-correction files, not the historical recordings.

## 15. Deliverable report

Preserve this prompt under:

`AI-Logs/Prompts/`

Create a dated report under:

`AI-Logs/Reports/`

The report must contain:

### A. Executive disposition

Use:

- COMPLETE
- PARTIAL
- BLOCKED

### B. Recording inventory

For all five:

- Seed
- Filename
- Absolute path
- File size
- Recorded tick count
- Scenario metadata
- Expected outcome

### C. Capture method

Explain how actual adaptive inputs were recorded.

### D. Recording passivity

Report deterministic recorded-versus-unrecorded comparison.

### E. Playback validation

Explain what was verified automatically.

### F. Outcome comparison

Compare current recorded outcomes with the post-correction reference outcomes.

### G. Manual playback commands

List all five exact commands.

### H. Changes

List every modified source/test file, if any.

### I. Limitations

Identify any playback, metadata, timeout, or determinism limitation.

### J. Repository status

Confirm no stage, commit, or push occurred.

## 16. Completion gate

**Do not declare COMPLETE unless all of the following are true:**

1. Five new playback files physically exist.
2. They use the five required seeds.
3. They use the current anticipatory exit strategy.
4. They represent actual adaptive-player input.
5. They use 20 starting lives.
6. They use requested 27.34375-Hz enemy firing.
7. Normal mortality is enabled.
8. Invincibility is disabled.
9. Super Zapper is disabled.
10. Recording is passive.
11. Each file parses.
12. Automated playback compatibility is verified.
13. Historical recordings remain unchanged.
14. Five exact manual playback commands are provided.
15. Release build passes.
16. `git diff --check` passes.

If even one playback file is missing or cannot be verified, report PARTIAL or BLOCKED.

A written report alone does not satisfy this milestone.

## 17. Final response

Provide a concise summary containing:

1. Disposition.
2. Confirmation that all five new files exist.
3. File paths.
4. Current outcomes.
5. Recording-passivity result.
6. Playback-validation result.
7. Five exact playback commands.
8. Any limitations.
9. Report location.
10. Confirmation that no policy/gameplay change, stage, commit, or push occurred.

Stop after automated validation.

Await Neal's manual visual review of the five new recordings.

TEMPEST-END-LEVEL7-POST-EXIT-STRATEGY-FIVE-PLAYBACKS
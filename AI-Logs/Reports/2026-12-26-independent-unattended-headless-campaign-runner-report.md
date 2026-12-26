# Independent Unattended Headless Campaign Runner

## Executive summary

Status: **CANDIDATE IMPLEMENTATION / FOCUSED VALIDATION PASS / FULL-SUITE
PARTIAL; MANUAL ACCEPTANCE PENDING**.

Implemented an independent Windows-terminal command that runs sequential fresh
adaptive campaigns, bounds both the session and each campaign, captures every
available death event, records exceptions, and incrementally writes durable
JSON Lines plus human-readable session summaries. The existing
`VisibleAdaptivePlayerController` and adaptive policy were not modified.
Deterministic recording/playback remains deferred.

The substantive prompt is
[2026-12-26-independent-unattended-headless-campaign-runner-prompt.md](../Prompts/2026-12-26-independent-unattended-headless-campaign-runner-prompt.md).

## Starting state

- Branch: `master`, tracking `origin/master`.
- HEAD: `4cb716ca4f8dc44095461c334626ee5d7197005d`.
- Tracked worktree and index were clean at task start.
- Numerous unrelated pre-existing untracked user/reference/AI-Log artifacts were
  preserved and are not part of this milestone.
- Existing single-seed `--headless-test-player` behavior was retained.

## Implementation

### New command

```powershell
dotnet run --project src\Tempest.Game\Tempest.Game.csproj --configuration Release --no-build -- --headless-campaign-runner --session-duration 1h --starting-seed 1235
```

Supported options:

- `--session-duration 5m|1h|4h|HH:MM:SS`
- `--starting-seed N`
- `--seed-count N` (omit for time-bounded continuation)
- `--level N`
- `--lives N`
- `--campaign-timeout-seconds N`
- `--output-directory <path>`

Defaults: seed 4225, Level 1, three lives, one-hour session, 300-second campaign
limit, and `UserData\HeadlessCampaigns`. No Level 96 cutoff was introduced;
campaigns retain the production terminal Level 99 boundary and existing tick
limits.

### Scheduling and interruption

- One seed is followed by the next sequential seed.
- Each campaign creates a new `HeadlessAdaptiveCampaignRunner` and new
  `VisibleAdaptivePlayerController`.
- No new campaign starts after the session deadline or when the seed-count
  limit is reached.
- An already-running campaign remains subject to its explicit campaign timeout.
- Ctrl+C sets cancellation; the active runner stops at the next tick boundary
  and persists an `Interrupted` result.
- Completed, Game Over, timeout, exception, and interrupted outcomes remain
  distinct.

### Persistence

Each invocation creates a unique `session-...` directory:

- `session-start.json`: start identity and gameplay configuration.
- `campaigns.jsonl`: incremental campaign records.
- `deaths.jsonl`: one record per death with seed, starting level, death level,
  global/relative ticks, score/lives, and available production cause telemetry.
- `failures.jsonl`: exception type, message, stack, level, and tick context.
- `summary.json` / `summary.txt`: attempts, completions, life exhaustion,
  deaths, timeouts, exceptions, interruption count, investigation seeds,
  elapsed/average time, and total ticks.

The writers auto-flush JSON Lines records. Existing result files are never
overwritten because every invocation uses a collision-free session directory
and `FileMode.CreateNew`.

## Source and documentation changes

- `src/Tempest.Game/Debug/HeadlessAdaptiveCampaignRunner.cs`
  - Added interruption-aware bounded execution.
  - Added an execution exception carrying available partial campaign context.
- `src/Tempest.Game/Debug/HeadlessCampaignSessionRunner.cs`
  - Added sequential session scheduling, deadline checks, cancellation, and
    summary accounting.
- `src/Tempest.Game/Debug/HeadlessCampaignSessionResultWriter.cs`
  - Added stable-schema incremental JSON Lines and summary persistence.
- `src/Tempest.Game/Debug/HeadlessCampaignSessionCli.cs`
  - Added standalone parsing, Ctrl+C handling, and progress output.
- `src/Tempest.Game/Program.cs`
  - Added dispatch before Raylib/audio initialization and help text.
- `tests/Tempest.Game.Tests/HeadlessCampaignSessionTests.cs`
  - Added focused scheduling, isolation, result, interruption, and persistence
    coverage.
- `README.md`
  - Added build-once/run-many quick start, commands, result review, Ctrl+C, and
    direct-high-level reproduction guidance.

## Validation

### PASS - focused automated tests

Command:

```powershell
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj --configuration Release --filter "FullyQualifiedName~HeadlessCampaignSessionTests|FullyQualifiedName~HeadlessRunnerReportsAnExplicitWallClockTimeout|FullyQualifiedName~HeadlessMode" --no-restore
```

Result: **20 passed, 0 failed**.

Coverage includes:

- Sequential seeds and seed-count limit.
- Fresh independent campaign/controller construction.
- Session deadline and no post-deadline scheduling.
- Successful and death-free campaign recording.
- Multiple deaths with correct seed/level/tick association.
- Timeout, exception, and interruption recording.
- Incremental JSON Lines visibility while the writer remains open.
- Existing result-file preservation.
- Existing single-seed parse/run behavior.

### PASS - Release build

```powershell
dotnet build TempestCSharp.slnx --configuration Release --no-incremental --no-restore
```

Result: **0 warnings, 0 errors**.

### PASS - bounded executable smoke checks

- The actual new CLI ran seed 1235 for two bounded seconds, advanced 4,118
  simulation ticks to Level 5, produced campaign/session records, and exited
  nonzero because the campaign was correctly classified as a wall-clock
  timeout rather than success.
- The legacy `--headless-test-player` command still ran with a one-second
  Level 99 bound and printed its established campaign summary.
- `--help` exposes `--headless-campaign-runner`.

### PARTIAL / CANCELED - full solution suite

The full Release suite was started. After ten minutes it had reported 11
failures in unrelated attract-mode, gameplay-option, Level 4 Spike, exit
animation, and visible-player-boundary tests while still executing long
campaign tests. The run was voluntarily stopped rather than allowed to continue
without useful progress.

No files in those failing gameplay/presentation surfaces were changed by this
milestone. The scoped headless tests and fresh build pass, but the full-suite
gate is not a PASS.

### PASS - diff hygiene

`git diff --check` completed successfully for tracked changes.

## Performance observations

No controller optimization was attempted. The bounded two-second CLI smoke run
advanced 4,118 ticks, so persistence did not initialize rendering or audio and
the existing per-tick controller workload remained intact. No multi-hour or
broad seed-sweep run was performed.

## Limitations and deferred work

- Full deterministic recording, checkpoints, visible fast-forward, and selected
  death reproduction are explicitly deferred to the next milestone.
- Direct high-level startup does not reproduce inherited full-campaign RNG,
  score, lives, controller, or simulation state.
- Manual multi-minute/hour unattended acceptance remains pending.
- The broad full-suite result is partial because unrelated failures were
  observed and the bounded run was canceled.

## Manual acceptance handoff

Run from the repository root:

```powershell
dotnet run --project src\Tempest.Game\Tempest.Game.csproj --configuration Release --no-build -- --headless-campaign-runner --session-duration 5m --starting-seed 1235
dotnet run --project src\Tempest.Game\Tempest.Game.csproj --configuration Release --no-build -- --headless-campaign-runner --session-duration 1h --starting-seed 1235
dotnet run --project src\Tempest.Game\Tempest.Game.csproj --configuration Release --no-build -- --headless-campaign-runner --session-duration 4h --starting-seed 1235
```

Results are under `UserData\HeadlessCampaigns\session-...`. Review
`summary.txt`, `deaths.jsonl`, and `failures.jsonl`. Press Ctrl+C to stop safely.

Manual acceptance status: **PENDING NEAL**.

## Repository disposition

No files were staged, no commit was created, and no push occurred. The new
runner, focused tests, README quick start, and paired AI-Logs prompt/report are
left in the active working tree for manual acceptance.

# Shared Enemy-Firing Flipper Integration

## A. Executive disposition

**PARTIAL** - The authorized shared-opportunity correction is implemented and
focused automated validation passes. The immutable accepted campaign recording
now diverges at Level 1 / ExitZoom, so the recording gate is not a pass and
Neal's manual gameplay acceptance remains pending.

## B. Starting state and authority

- Branch: `master`; upstream: `origin/master`.
- Starting HEAD: `12703b7be50d1aa5345f34aff44df5f944818a7e`
  (`Finalize headless player baseline report state`).
- Accepted measurement checkpoint
  `3d3149abaf10a1dd99a96366c3b33e259a473146` is an ancestor of HEAD.
- The task and the preceding ROM-investigation report each give
  `12703b7be50d1aa5345f44aff44df5f944818a7e`, which is not an available Git
  object. The actual HEAD differs by one character and is the current baseline
  commit described above; ancestry and current checkout were verified.
- The accepted telemetry files are present in the current tree and in the
  accepted checkpoint.
- The index was clean. A tracked `.gitignore` change and pre-existing
  untracked `.cursor/`, AI-Logs, screenshots, and `TestResults/` material were
  preserved.
- The accepted checkpoint report, firing telemetry report, ROM firing
  investigation, design plan, behavior spec, development notes, and repository
  instructions were reviewed. No additional ROM investigation was performed.

## C. Implementation

Changed production files:

- `src/Tempest.Game/TempestGame.cs`
  - Added one `UpdateSharedEnemyFiringPhase`, gated by the existing
    `enemyFiringOpportunityReady` signal.
  - Moved production Tanker firing out of `UpdateTankers` and into that shared
    phase, after Flipper, Tanker, Spiker, Fuseball, and Pulsar movement updates.
  - Routed Flippers through `EnemyFiringGovernor` and the existing shared
    projectile collection, capacity, random source, and telemetry.
  - Kept the Level 14 opt-in ROM-shaped Tanker diagnostic path separate and
    unchanged.
- `src/Tempest.Game/Gameplay/EnemyFiringGovernor.cs`
  - Added a post-delay state-eligibility input so Flippers retain their existing
    delay advancement during an active pivot while still suppressing firing
    before the random check.
- `src/Tempest.Game/Program.cs`
  - Updated `--enemy-firing-hz` help text to describe the shared species phase.
    Its default and parsing semantics are unchanged.

No firing thresholds, holdoffs, projectile speeds, level configuration,
movement, player behavior, cargo behavior, or RNG implementation were tuned.
Successful shots alone reload their actor delay; random rejection and full
capacity leave it ready. The shared governor still performs the random check
before capacity rejection.

## D. Actor ordering and evidence

The Atari ROM evidence establishes a shared `enm_shoot` phase and descending
ROM enemy-slot evaluation. It does not establish a mapping from the C# actor
collections to those ROM slots.

The C# phase therefore preserves the existing grouped host firing order:
Tankers, Flippers, then Spikers; each group retains its list iteration order.
This is a deterministic **PROJECT TRANSLATION**, not ROM-verified slot order.
No C# actor is assigned an invented ROM slot, and no global one-shot limit or
new species priority policy was added.

## E. Gameplay and telemetry effects

Ordinary Flipper delay advancement, probability checks, and projectile
allocation now occur only on the shared configured firing opportunities.
Consequently, Flipper opportunity timing and its consumption of the shared
gameplay RNG and projectile-pressure capacity change. Later Tanker, Spiker,
and other gameplay RNG results can also shift. No statistical firing-frequency
experiment or arcade-frequency conclusion was made.

Passive actor/lifetime identity, ordinary-versus-cargo classification,
eligible-decision and rejection events, successful-shot histories, exposure,
censoring, seed aggregation, and paired A/B support were not redefined.
Telemetry-enabled and telemetry-disabled Level 1 and Level 7 runs remain
identical in per-tick gameplay frames and RNG call counts.

Pulsar and Fuseball behavior was not changed. The interpretation of their ROM
`$40` flags remains deferred and unresolved.

## F. Validation

### Focused regressions

Command:

`dotnet test tests/Tempest.Game.Tests/Tempest.Game.Tests.csproj --filter "FullyQualifiedName~EnemyFiringGovernorTests|FullyQualifiedName~ArcadeFlipperFiringTests|FullyQualifiedName~Level3MixedWaveTests|FullyQualifiedName~Level7SpikerFiringTests|FullyQualifiedName~Level18ProductionTests|FullyQualifiedName~Level1ProductionEnemyBulletRenderingTests|FullyQualifiedName~Level2CanFlipTests|FullyQualifiedName~Level2FourFlipperCapTests|FullyQualifiedName~Level2SquareTests|FullyQualifiedName~LevelConfigurationTests.NaturalLevel2UsesTheArcadeFlipperFiringPhase|FullyQualifiedName~HeadlessPlayerMilestone3Tests|FullyQualifiedName~HeadlessPlayerMilestone4Tests|FullyQualifiedName~HeadlessPlayerMilestone5Tests|FullyQualifiedName~HeadlessLevel1PlayerTests|FullyQualifiedName~SimulationTests" --no-restore --blame-hang-timeout 2m --blame-hang-dump-type none`

**PASS** - 568 passed, 0 failed, 0 skipped.

Coverage includes the shared opportunity gate, deterministic mixed-species
order, shared capacity, random-before-capacity behavior, per-actor delay
reload, fixed-seed repeatability, cadence-sensitive Level 1 opportunities,
Level 1/7 telemetry passivity, Flipper/Tanker/Spiker firing, cargo/lifecycle,
and relevant headless and simulation regressions.

### Immutable accepted recording

`CampaignProfileTests.AcceptedRecordingMatchesEveryCheckpointAndFinalTelemetry`
**FAIL** - first mismatch: Level 1 / ExitZoom; `recordingFrame` missing
(expected 635); last passing checkpoint: Level 1 / Playing. The accepted
recording was not regenerated or modified. This is reported as an expected
candidate divergence from the explicitly authorized shared firing/RNG change,
not as a playback pass. Later checkpoints are not certified by this result.

### Full solution

Command:

`dotnet test TempestCSharp.slnx --no-restore --blame-hang-timeout 2m --blame-hang-dump-type none`

**PARTIAL** - 2,799 passed, 8 failed, 0 skipped, 2,807 total.

The failures are the Level 1 accepted-recording divergence above, five Level 15
Fuseball/identity failures, and two Level 26 cargo-reconstruction failures.
The latter seven are in the same pre-existing baseline categories documented
at the accepted checkpoint; this report does not claim their detailed
signatures are unchanged or exclude RNG-related interactions. The two
previously documented Level 6 firing failures did not recur.

### Release build and diff

- `dotnet build TempestCSharp.slnx -c Release --no-restore`:
  **PASS**, 0 warnings, 0 errors. A 180-second process bound was applied.
- `git diff --check`: **PASS**.
- No timeout, hang, security block, or incomplete validation occurred.

## G. Existing discrepancies and unresolved questions

- Expected but unaccepted: the Level 1 / ExitZoom recording mismatch described
  above; the immutable playback remains a failed gate.
- Baseline categories still failing: Level 15 Fuseball/identity and Level 26
  cargo reconstruction. They were not changed or tuned.
- The old Level 3 recording mismatch was not the first mismatch in this run;
  playback now first diverges at Level 1, so later comparison is inconclusive.
- Exact effective arcade firing cadence and ROM-slot-to-C# ordering remain
  unresolved. The default 27.34375 Hz remains a project translation.
- Pulsar/Fuseball flag meaning remains deferred; no investigation or behavior
  change was made.

## H. Manual validation

Neal's manual acceptance remains required. Suggested Level 1 comparison:

`dotnet run --project src/Tempest.Game/Tempest.Game.csproj -- --level 1 --enemy-firing-hz 27.34375`

Copilot did not launch the interactive game.

## I. Changed paths and repository state

Task changes:

- `AI-Logs/Prompts/2026-12-15-shared-enemy-firing-flipper-integration-prompt.md`
- `AI-Logs/Reports/2026-12-15-shared-enemy-firing-flipper-integration-report.md`
- `src/Tempest.Game/Gameplay/EnemyFiringGovernor.cs`
- `src/Tempest.Game/Program.cs`
- `src/Tempest.Game/TempestGame.cs`
- `tests/Tempest.Game.Tests/ArcadeFlipperFiringTests.cs`
- `tests/Tempest.Game.Tests/CampaignProfileTests.cs`
- `tests/Tempest.Game.Tests/EnemyFiringGovernorTests.cs`
- `tests/Tempest.Game.Tests/HeadlessPlayerMilestone3Tests.cs`
- `tests/Tempest.Game.Tests/HeadlessPlayerMilestone5Tests.cs`
- `tests/Tempest.Game.Tests/Level18ProductionTests.cs`
- `tests/Tempest.Game.Tests/Level1ProductionEnemyBulletRenderingTests.cs`
- `tests/Tempest.Game.Tests/Level2CanFlipTests.cs`
- `tests/Tempest.Game.Tests/Level2FourFlipperCapTests.cs`
- `tests/Tempest.Game.Tests/Level2SquareTests.cs`
- `tests/Tempest.Game.Tests/LevelConfigurationTests.cs`
- `tests/Tempest.Game.Tests/SimulationTests.cs`

The `.gitignore` modification and unrelated untracked files are pre-existing
and were not changed. The recording, protected TEMP/UserData material, ROM
references, and durable gameplay specifications were not modified. No files
were staged; no commit or push occurred.

## J. Next step

Neal should manually compare Level 1 firing cadence and pressure behavior using
the command above. Keep the candidate unaccepted until that review and any
separately authorized follow-up.

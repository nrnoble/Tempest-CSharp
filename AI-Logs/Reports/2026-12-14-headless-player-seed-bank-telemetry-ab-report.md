# 2026-12-14 Headless Player Seed Bank, Telemetry, and A/B

## 1. Executive status

**COMPLETE FOR MILESTONE 3**

Milestone 3 adds a fixed seed bank, independent run/actor telemetry, and
deterministic paired A/B execution around the existing adaptive Level 1
headless harness. The implementation remains test/development-owned, and the
existing Level 1 policy was not retuned.

## 2. Starting Git state

- Branch: `master`
- HEAD: `282992d4dee502192f92279a7fd30c0eb929cbd2`
- Subject: `Checkpoint enemy-firing candidate before headless-player work`
- Upstream: `origin/master`
- Local tracking: ahead `1`, behind `0`
- Important pre-existing tracked changes:
  - `.gitignore`
  - `AI-Logs/Reports/2026-12-14-enemy-firing-pre-headless-player-checkpoint-report.md`
- Pre-existing untracked items include `.cursor/`, AI-Logs, screenshots,
  `tests/Tempest.Game.Tests/TestResults/`, and the Milestone 2 headless test.

## 3. Gameplay and firing checkpoint

Explicit confirmation: checkpoint
`282992d4dee502192f92279a7fd30c0eb929cbd2`
remained the unchanged gameplay base.

No enemy-firing production source, `EnemyFiringGovernor`,
`EnemyFiringOpportunityScheduler`, firing default, firing cadence, Tanker
firing, Spiker firing, projectile capacity, RNG ordering, or firing CLI
semantics changed.

## 4. Architecture changes

- Added `AdaptiveSeedBankEntry` and `AdaptiveFixedSeedBank` for two fixed
  known fixtures.
- Added `AdaptiveFixedSeedBankRunner` for bounded execution with no retry or
  result filtering.
- Added `AdaptiveRunTelemetry` and compact run metadata for scenario, policy,
  seed, level, tick limit, mortality diagnostic, Zapper policy, firing
  opportunity Hz, outcome, and ticks.
- Added an independent `IAdaptiveRunObserver` and
  `AdaptiveActorEventObserver`.
- Added `AdaptiveActorEventKind` and `AdaptiveActorEvent` for actual
  appearance, state/lifecycle, rim-arrival, destruction, firing, player
  death/reconstruction, and run termination observations.
- Added `AdaptiveABVariant`, `AdaptiveABPair`, and
  `AdaptiveABExperimentRunner` for shared seed-bank pairing.
- Extended `AdaptiveLevelScenario` and `AdaptiveRunResult` with scenario
  identity, policy/profile metadata, invincibility metadata, effective
  firing cadence, variant identity, and effective variant configuration.

The harness calls observers before and after `TempestGame.RunOneStep`; policy
input generation remains unchanged and telemetry never enters
`IAdaptivePlayerPolicy.GetInput`.

## 5. Exact files changed

- Added:
  - `AI-Logs/Prompts/2026-12-14-headless-player-seed-bank-telemetry-ab-prompt.md`
  - `AI-Logs/Reports/2026-12-14-headless-player-seed-bank-telemetry-ab-report.md`
  - `tests/Tempest.Game.Tests/HeadlessPlayerMilestone3Tests.cs`
- Modified:
  - `tests/Tempest.Game.Tests/HeadlessLevel1PlayerTests.cs`

No production source file was changed. No protected recording or reference
asset was modified.

## 6. Milestone 2 policy reuse

`CompletionFocusedLevel1Policy` is unchanged. `AdaptiveHeadlessRunHarness`,
`AdaptiveLevelScenario`, `AdaptiveGameSnapshot`, ordinary `PlayerInput`, and
`TempestGame.RunOneStep` remain the Milestone 2 execution foundation.

No policy code changed for telemetry or A/B infrastructure.

## 7. Fixed seed bank

- Seed `4225`:
  - Milestone 2 completion fixture.
  - Expected contract: `Completed`.
  - Observed: `Completed`, 1,095 ticks, 2 lives, score 1,700, `Approach`,
    displayed Level 2.
- Seed `1981`:
  - Milestone 2 difficult/GameOver fixture.
  - Expected contract: `GameOver`.
  - Observed: `GameOver`; it was captured and not retried or filtered.
- No additional seeds were added.

The seed bank is fixed and reusable across A/B variants.

## 8. Run metadata

Run metadata includes scenario ID, policy ID/profile, behavior/method
identifier, Level, seed, tick limit, normal-mortality or existing
invincibility condition, Super Zapper policy, effective enemy-firing
cadence, outcome, ticks, lives, deaths, score, final state, final displayed
level, Zapper usage, elapsed time, approximate steps/second, and effective
variant configuration.

## 9. Scenario-method/play-style metadata

The scenario method is explicitly `CompletionFocusedLevel1`; the player
profile remains part of scenario/run metadata rather than inferred from
survival outcome. The data model has no assumptions that "better survival"
is required for Milestone 3 observability.

## 10. Invincibility metadata

The existing `ExistingInvincibilityDiagnostic` scenario field is preserved
and reported by run metadata. Ordinary Milestone 3 baseline runs leave it
false. The scenario-level test verifies metadata can state true without
changing production behavior or enabling a new experiment mode.

## 11. Super Zapper policy metadata

The only implemented policy remains `Disabled`. The harness rejects
`ZapPressed` input and run metadata records Zapper usage and effective
policy. No Emergency or Expert Zapper behavior was added.

## 12. Telemetry events implemented

Implemented events observe:

- actor appearance;
- actor state change;
- Flipper rim arrival;
- actor destruction;
- real bullet addition as enemy firing;
- player death;
- player reconstruction;
- run termination reason.

The event stream is generated from simulation state before/after each real
fixed step, not from player decisions.

## 13. Actor correlation

- Flipper, Egg, and EnemyBullet object references are assigned telemetry-only
  deterministic keys on first observation.
- Keys use `Flipper-N`, `Egg-N`, and `EnemyBullet-N`.
- Keys are not based on hidden gameplay ledgers and are unavailable to player
  policy snapshot/input.
- An EnemyBullet firing event correlates to the closest same-lane Flipper
  based on lane and height, or explicitly reports an unknown source if no
  matching actor exists.
- Fresh equivalent runs produce identical ordered keys because admission
  and object observation are simulation-deterministic.

## 14. Passive telemetry equivalence

The observer-enabled and observer-disabled seed 4225 runs had identical
outcome, tick count, final lives, score, final state, displayed level, and
input counts.

## 15. Deterministic event-sequence repeat

Two fresh fixed-seed 4225 runs produced:

- identical terminal outcome;
- identical tick count;
- identical event count;
- identical normalized ordered event sequence;
- identical deterministic correlation keys.

Normalized event keys include tick, kind, species, actor, lane, height,
state, termination reason, and projectile correlation.

## 16. Fixed seed-bank execution results

- `4225`: Completed.
- `1981`: GameOver.

Both runs execute once and directly report their result. Neither seed is
retried or automatically replaced.

## 17. A/B infrastructure

The A/B runner:

- uses the same seed entry, scenario type, player policy, startup base, and
  tick methodology;
- applies two explicitly named variants;
- executes each seed for both variants;
- pairs results by seed;
- retains independent event observers;
- records variant ID and effective changed configuration.

An experiment rejects a scenario where neither variant changes the base or
both variants remain identical.

## 18. A/B smoke run

Purpose: verify variant propagation and seed pairing only.

- Variant A: `Base27`, `27.34375 Hz`.
- Variant B: `Alternative20`, `20 Hz`.
- Seed count: two seeds in the full pairing test (`4225`, `1981`);
  a separate smoke test used one seed (`4225`).
- Results: 4225 remained paired under distinct variant IDs and effective
  cadence metadata.

This is infrastructure smoke validation only. It draws no arcade-fidelity
or statistical conclusion.

## 19. Existing Milestone 2 fixture regression

- Seed 4225: reproduced `Completed`, 1,095 ticks, 2 lives, score 1,700,
  `Approach`, displayed Level 2.
- Seed 1981: reproduced `GameOver` and was not retried or converted to a
  success.

## 20. Focused test results

- Milestone 2 + Milestone 3 headless classes: `25` passed, `0` failed.
- Exact relevant headless/playback/input/Level 1 class set: `99` passed,
  `0` failed.

The exact set included:

- `HeadlessLevel1PlayerTests`;
- `HeadlessPlayerMilestone3Tests`;
- `HeadlessGameplayPlaybackTests`;
- `GameplayPlaybackSessionTests`;
- `GameplayInputTests`;
- `Level1ProductionEnemyBulletRenderingTests`;
- `Level1ProductionFlipperCapTests`.

An accidentally broad filter that matched `Level15` because of the
`FullyQualifiedName~Level1` substring produced `378` passes and `5` Level 15
failures. It was not used as pass evidence for this milestone; the exact
class filter above was then used and passed.

## 21. Regression validation

No production gameplay source changed, so the blast radius of production
behavior is limited to test/development infrastructure. The relevant
playback, input, headless, and Level 1 contract set passed.

## 22. Release build and diff check

- Fresh non-incremental Release rebuild:
  `TempestCSharp.slnx`
- Result: succeeded.
- Warning count: `0`.
- Error count: `0`.
- `git diff --check`: passed.

## 23. Performance observations

The seed 4225 focused run measured incidentally at approximately
400,000-490,000 steps/second during repeat smoke execution. Wall-clock
timing is not an arcade or performance contract.

## 24. Known limitations

- The actor observer is currently strongest for Level 1 Flippers, Eggs,
  EnemyBullets, and player lifecycle state.
- Telemetry identity is deterministic per fresh run but is not a reusable
  cross-run gameplay ledger identity.
- Firing correlation supports direct matching to the active Flipper;
  species not present in Level 1 remain future observer coverage.
- No event or player-policy interface exposes hidden ledger/RNG state.
- No randomized or large-sample aggregation is implemented.

## 25. Explicit deferrals

Deferred:

- random seed generation;
- randomized sampling;
- large-sample aggregation;
- confidence intervals and histograms;
- PreserveEnemies policy;
- DeliberateDeath policy;
- invincibility experiments;
- additional Zapper strategies;
- harder-level policy work;
- visible adaptive play;
- actual enemy-firing calibration experiment;
- firing-cadence default changes;
- Neal's 10%-15% repeat-fire arcade observation encoding.

## 26. Recommended Milestone 4 next step

Use the fixed seed-bank and passive event infrastructure to run an explicitly
bounded enemy-firing study only after Neal authorizes the target values,
methodology, and seed count. Milestone 4 should aggregate already-paired
runs, not modify firing gameplay or policy strategy.

## 27. Explicit confirmations

- No interactive game was launched.
- No visible adaptive mode was implemented.
- No gameplay recording was modified.
- No firing behavior or cadence was changed.
- No firing-cadence statistical conclusion was drawn.
- No commit was created.
- No push was performed.

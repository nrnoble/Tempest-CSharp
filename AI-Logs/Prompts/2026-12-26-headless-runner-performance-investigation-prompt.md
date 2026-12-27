# Tempest: Read-Only Headless Campaign Runner Performance Investigation

## Objective

Perform one bounded, read-only investigation of the independent headless
campaign runner to determine whether unnecessary execution overhead can be
reduced. Do not implement optimizations. The accepted runner completes Levels
65-96 in approximately 38-42 seconds, which is acceptable. Verify that the
headless path is reasonably efficient without assuming optimization is needed.

## Frozen behavior and scope

- Do not modify or propose changes to `AdaptiveOffensivePlayerPolicy`,
  controller decisions, target selection, movement or offensive/defensive
  strategies, decision timing/frequency, gameplay behavior, enemy behavior,
  simulation timing, or fixed-step semantics.
- The controller workload may be measured to attribute execution time, but its
  algorithm and behavior are frozen.
- Investigate `HeadlessCampaignSessionRunner`,
  `HeadlessAdaptiveCampaignRunner`, `VisibleAdaptivePlayerController`,
  `TempestGame.RunOneStep`, progress reporting, console polling, result
  collection, death/failure telemetry, JSONL output, optional failure
  recording, and session initialization/cleanup.
- Inspect per-tick, per-transition, and per-campaign work.

## Investigation areas

1. Per-tick allocations: distinguish controller/game allocations from
   unnecessary runner allocations.
2. Telemetry/statistics: inspect redundant state capture, snapshots,
   aggregation, diagnostic formatting, and copying. Preserve required output.
3. Console/progress: measure or estimate output frequency, Q polling, and
   formatting/synchronization cost. Preserve graceful Q termination and
   cancellation.
4. Recording: verify disabled failure recording has no material per-tick cost;
   distinguish necessary enabled capture from avoidable copying/serialization.
   Do not redesign the recording format.
5. Initialization: inspect repeated setup between seeds. Every campaign must
   use a fresh independent game and controller.
6. Headless-specific execution: verify no unnecessary rendering/audio-device
   work occurs without changing production presentation behavior.

## Bounded measurement

Use Release and lightweight existing diagnostics or standard .NET facilities.
Use, where useful, this fixed configuration for all comparisons:

- Starting level: 65
- Ending level: 96
- Seed: 1235
- Starting lives: 5
- Failure recording disabled

Keep the run count small. Do not run multi-hour sweeps or the full test suite.
Do not modify source to add profiling instrumentation. If precise profiling
needs unavailable source changes or tooling, state that limitation.

Distinguish measured results from estimates. Where supported, report campaign
elapsed time, ticks, ticks/second, controller/game versus infrastructure cost,
and allocations/GC cost. Do not attribute time without supporting evidence.

## Decision and report requirements

For every credible opportunity, report the work, responsible path, evidence,
possible correction, expected benefit, regression risk, and whether exact
simulation/controller behavior can be preserved. Classify each as:

- `Worth implementing`
- `Optional`
- `Not recommended`
- `Already efficient`

Optimization is warranted only for a credible benefit relative to risk. Do not
manufacture opportunities or recommend parallel campaigns without compelling
deterministic evidence.

The report must answer:

A. Is the runner reasonably efficient?
B. What are the principal costs?
C. What credible opportunities exist?
D. Is no optimization, a small effort, or a larger future effort warranted?
E. What measured or qualified benefit is expected?
F. Is any follow-up implementation recommended before closeout?

## Preservation and completion

Preserve independent unattended execution, configurable level range, default
Levels 1-96, graceful Q stop after the current campaign, existing statistics,
optional failure recording, deterministic playback, Option C reconstruction,
visible adaptive Test Player, and three-life default/lives override.

Do not modify production code, tests, gameplay behavior, or durable
documentation. Do not inspect images/video frames. Do not stage, commit, or
push. Preserve unrelated tracked and untracked contents. Save one paired
investigation report and stop after the investigation.

TEMPEST-END-HEADLESS-RUNNER-PERFORMANCE-INVESTIGATION

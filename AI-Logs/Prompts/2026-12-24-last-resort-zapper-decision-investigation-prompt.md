# Tempest C#: Read-Only Last-Resort Super Zapper Decision Investigation

## Objective

Conduct a narrowly scoped, read-only investigation into why the predictive
last-resort Super Zapper candidate did not prevent the recorded deaths for
deterministic seeds 85 and 93. Determine:

1. whether the predictive evaluator recognized the fatal threat;
2. whether it found an ordinary movement or firing sequence that appeared
   survivable;
3. whether the ordinary controller selected and executed that sequence;
4. whether Super Zapper was rejected because an ordinary alternative existed;
5. whether rejection resulted from timing, target eligibility, or remaining
   threats; and
6. whether a specific integration discrepancy exists between survivability
   evaluation and actual controller action.

Do not assume an integration defect. The unchanged deaths may be correct under
the conservative policy.

## Accepted baseline and fixed cases

- The adaptive Test Player is manually accepted and remains frozen outside the
  optional Super Zapper refinement.
- Use current active source, including existing uncommitted work.
- Review `AI-Logs/Reports/2026-12-24-predictive-last-resort-super-zapper-defense-report.md`.
- Use the previous death report/JSON only for the selected cases.
- Seed 85: Level 66, global tick 91701, original rim Fuseball, lane 12,
  two charges, no Zapper activation on the fatal update.
- Seed 93: Level 73, global tick 102886, original Pulsar, lane 8,
  two charges, Zapper activation on the fatal update.
- Reproduce from Level 1 with three starting lives and normal damage.
- Do not direct-start at Levels 66 or 73, investigate other sampled deaths, or
  reopen accepted controller strategies.

## Required decision sequence

For each selected death establish:

1. when the fatal actor entered the relevant threat set;
2. whether it was classified as imminently lethal;
3. the prediction interval;
4. predicted collision update;
5. ordinary movement, firing, and combined survivability;
6. whether Super Zapper was evaluated;
7. why it was accepted or rejected; and
8. the actual controller input.

If a safe ordinary route exists, identify its starting lane, route, firing,
threat timing, and whether the ordinary controller selected and executed it.
Identify the first divergence. Do not conclude that Super Zapper should have
activated merely because a safe route was not followed.

If no ordinary route exists, evaluate charges, pending timers, production
eligibility, target order, destruction delay, projectiles, remaining threats,
Tanker cargo consequences, and the prediction horizon. Do not relax the
conservative policy.

## Prediction windows

Assess the 14-update near-term defensive lead, 60-update route/post-Zapper
interval, and actual production destruction timing. Distinguish observable
presence, predictable collision, earliest justified defense, and latest
effective Zapper activation. Do not invent timing thresholds.

## Offensive counter clarification

Determine exactly what the reported offensive Super Zapper counts represent:
activation events, controller requests, successful charge-consuming activations,
campaign cumulative values, level-transition replenishment, and whether they
include emergency or end-of-wave usage.

## Bounded diagnostic execution and protection

- Prefer existing deterministic telemetry and focused read-only inspection.
- If needed, use a temporary diagnostic harness or narrow instrumentation
  without modifying production behavior, controller decisions, RNG consumption,
  or protected recordings.
- Examine only seeds 85 and 93, from Level 1, stopping at the relevant fatal
  event or a bounded failure condition.
- Preserve per-level limits and use explicit tick/time bounds.
- Do not launch the interactive game or run a campaign sweep.
- Use the active source and preserve all unrelated tracked and untracked files.
- Do not reset, clean, stash, delete, create another worktree, stage, commit, or
  push.
- Do not modify production/controller behavior, tests, enemy collision/firing,
  RNG, recordings, MAME MCP, ROM/reference assets, or unrelated files.
- No image/frame analysis is authorized.

## Reporting and disposition

Create a paired investigation report with:

- A. investigation summary;
- B. seed 85 decision timeline;
- C. seed 93 decision timeline;
- D. offensive Zapper counter semantics;
- E. root-cause assessment using outcomes A-E;
- F. recommendation; and
- G. repository disposition.

Clearly separate directly observed execution, production-rule facts, inferred
explanations, and unresolved uncertainty. Stop after reporting; do not implement
a recommendation or perform Git closeout. Confirm no gameplay/controller
changes, unrelated work preserved, and no stage/commit/push.

TEMPEST-END-LAST-RESORT-ZAPPER-DECISION-INVESTIGATION

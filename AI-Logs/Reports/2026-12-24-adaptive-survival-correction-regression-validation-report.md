# Adaptive Survival Correction Regression Validation

## A. Validation summary

- Status: **PARTIAL PASS / focused regression found**.
- Active source: current working source, including pre-existing tracked changes;
  HEAD `74381e745c9011a3d39567b91a55125b62b3fa32` on `master`.
- Active-source content fingerprint: `B42D478F09EA6372E411F2BE3B2CC31DC646704E575747033BB2167E884AB67D`.
- Fresh non-incremental Release assembly SHA-256:
  `2C4AA7328DB1E6488BCB1566D3FDA5A33190600E93062212CCA12F4FB908D970`.
  The validation harness directly referenced this assembly; no stale or
  archived executable was used.
- Fresh Release build: **PASS**, 0 warnings/errors.
- Focused validation: **PASS 13/13** (predictive Zapper, validated ordinary
  survival action, deterministic telemetry, bounded death history, and
  headless timeout tests).
- Configuration: Levels 1-96, decimal seeds, three starting lives, normal
  damage and bonus lives, invincibility disabled, bounded campaign controller.
  Displayed Level 97 was observed as the zero-update terminal transition after
  completion of Level 96.
- Campaigns attempted/completed: **43/43**. Untested seeds: **0**.
- Simulation updates: **6,271,411**.
- Campaign wall-clock total: **592.184 seconds**.
- Total candidate deaths: **1**.
- Historical manual evidence: Neal observed that the previously reproduced
  deaths were eliminated, offense remained extremely effective, and any
  offensive differences were trivial. This remains manual evidence, not an
  automated claim.

Machine-readable records:
[2026-12-24-adaptive-survival-correction-regression-validation-results.json](./2026-12-24-adaptive-survival-correction-regression-validation-results.json).

## B. Previously fatal seeds

All 33 distinct historical seeds completed Level 96 with zero candidate deaths.
The candidate therefore produced no death at the formerly recorded locations.
Because trajectories diverge, this demonstrates changed trajectory with no
corresponding death, not direct counterfactual proof that a particular
correction consumed the historical fatal action. The current telemetry does
not contain a dedicated validated-ordinary-action intervention counter, so
per-event intervention attribution is **unresolved**.

| Seed | Historical deaths | Candidate deaths | Completion | New death location | Classification |
|---:|---:|---:|:---:|:---|:---|
| 0 | 1 | 0 | Level 96 | - | Changed trajectory; no corresponding death |
| 12 | 1 | 0 | Level 96 | - | Changed trajectory; no corresponding death |
| 15 | 1 | 0 | Level 96 | - | Changed trajectory; no corresponding death |
| 16 | 1 | 0 | Level 96 | - | Changed trajectory; no corresponding death |
| 27 | 1 | 0 | Level 96 | - | Changed trajectory; no corresponding death |
| 45 | 1 | 0 | Level 96 | - | Changed trajectory; no corresponding death |
| 48 | 1 | 0 | Level 96 | - | Changed trajectory; no corresponding death |
| 62 | 1 | 0 | Level 96 | - | Changed trajectory; no corresponding death |
| 72 | 2 | 0 | Level 96 | - | Changed trajectory; no corresponding deaths |
| 75 | 1 | 0 | Level 96 | - | Changed trajectory; no corresponding death |
| 78 | 1 | 0 | Level 96 | - | Changed trajectory; no corresponding death |
| 81 | 1 | 0 | Level 96 | - | Changed trajectory; no corresponding death |
| 85 | 1 | 0 | Level 96 | - | Changed trajectory; no corresponding death |
| 91 | 1 | 0 | Level 96 | - | Changed trajectory; no corresponding death |
| 93 | 1 | 0 | Level 96 | - | Changed trajectory; no corresponding death |
| 110 | 1 | 0 | Level 96 | - | Changed trajectory; no corresponding death |
| 117 | 1 | 0 | Level 96 | - | Changed trajectory; no corresponding death |
| 127 | 1 | 0 | Level 96 | - | Changed trajectory; no corresponding death |
| 129 | 1 | 0 | Level 96 | - | Changed trajectory; no corresponding death |
| 134 | 2 | 0 | Level 96 | - | Changed trajectory; no corresponding deaths |
| 137 | 1 | 0 | Level 96 | - | Changed trajectory; no corresponding death |
| 138 | 1 | 0 | Level 96 | - | Changed trajectory; no corresponding death |
| 139 | 1 | 0 | Level 96 | - | Changed trajectory; no corresponding death |
| 140 | 1 | 0 | Level 96 | - | Changed trajectory; no corresponding death |
| 145 | 1 | 0 | Level 96 | - | Changed trajectory; no corresponding death |
| 165 | 1 | 0 | Level 96 | - | Changed trajectory; no corresponding death |
| 177 | 1 | 0 | Level 96 | - | Changed trajectory; no corresponding death |
| 179 | 1 | 0 | Level 96 | - | Changed trajectory; no corresponding death |
| 183 | 1 | 0 | Level 96 | - | Changed trajectory; no corresponding death |
| 207 | 1 | 0 | Level 96 | - | Changed trajectory; no corresponding death |
| 210 | 1 | 0 | Level 96 | - | Changed trajectory; no corresponding death |
| 212 | 1 | 0 | Level 96 | - | Changed trajectory; no corresponding death |
| 216 | 1 | 0 | Level 96 | - | Changed trajectory; no corresponding death |

Group A totals: 35 historical deaths avoided; 4,813,830 candidate updates;
459.691 seconds; 3,113 offensive Zapper activations; 27 emergency Zapper
activations; 330,655 offensive fire decisions.

## C. Previously successful seeds

Selected actual successful records across the historical range: seeds 1, 25,
50, 73, 100, 120, 150, 175, 200, and 215.

Nine remained death-free and completed Level 96. Seed 1 completed Level 96 but
introduced one new death:

- Level 72, global tick 102089, level tick 1327.
- Cause: Pulsar `cargo-pulsar:60`, lane 0, depth 109.375; Blaster lane 0.
- Two Zapper charges remained. Intended and actual input pressed Zapper on the
  fatal update, too late for production delayed destruction.
- This is a **new death regression** for a previously successful seed, although
  it did not prevent campaign completion.

The five selected records with unchanged campaign update counts were seeds 25,
50, 73, 100, and 200. Other trajectories diverged in update count without
losses except seed 1.

## D. Offensive effectiveness

Across all 43 campaigns:

- 431,892 offensive fire decisions.
- 87,933 target switches.
- 1,298,635 completed lane transitions.
- 32,952 defensive-move decisions.
- Longest defensive streak observed: 40 updates.
- 4051 offensive Zapper activations.
- 7797 Exit Spike clearing fire decisions.

Group B produced 101,237 offensive fire decisions, 20,747 target switches, and
302,905 lane transitions while completing all campaigns. These available
metrics show decisive targeting, movement, and ordinary firing remained active,
not passive camping. Existing telemetry does not directly provide enemy
destruction totals or a defensible stationary-time metric for this controller;
raw `Left`/`Right` flags were not usable because movement can use the
controller axis. No unsupported metric was inferred.

## E. Super Zapper usage

- Group A: 3,113 offensive and 27 emergency activations.
- Group B: 938 offensive and 6 emergency activations.
- Across the sample, emergency activations occurred in 17 campaigns and ranged
  from 0 to 5; this pattern is consistent with last-resort rather than
  repeated default activation.
- The corrected candidate preserved two production charges through ordinary
  recharge boundaries; fatal seed 1 retained two charges and attempted Zap too
  late, so that event is a timing/prediction concern rather than demonstrated
  unnecessary charge exhaustion.
- Existing production delayed destruction and pending effects were exercised
  by the focused tests; no controller changes were made to those mechanics.

## F. Generalization assessment

The candidate improved survival across 33 diverse historical fatal seeds:
35 historical deaths became zero. It also preserved the complete Level 1-96
campaign and substantial offensive activity. This is evidence for a
general-purpose improvement, not seed-specific behavior. No production logic was
changed during validation, and existing focused tests cover the state-based
predictive and ordinary-action decisions rather than these seed identities.

The seed 1 cargo-Pulsar death shows the improvement is not universally
death-free. The available sample does not establish whether it is a changed
trajectory exposing an independent missed case or a correction-induced
regression. No universal correctness claim is made.

## G. Recommendations

**Focused investigation of the seed 1 new regression.**

Preserve the candidate and investigate the Level 72, tick 102089 cargo-Pulsar
decision in a bounded replay/decision trace. Do not broadly weaken offense or
increase emergency Zapper use in response to this single result.

Manual acceptance remains pending. No interactive game was launched.

## H. Repository disposition

- Active source and the freshly built current assembly were used.
- Existing tracked and untracked worktree contents were preserved.
- No production gameplay or adaptive strategy file was modified.
- No stage, commit, or push occurred.
- New validation artifacts are limited to the paired prompt/report and
  machine-readable results JSON under `AI-Logs`.
- Historical reports and JSON artifacts were not overwritten.
- The session-only harness remains outside the repository.

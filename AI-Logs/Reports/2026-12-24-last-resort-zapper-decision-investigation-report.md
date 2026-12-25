# Last-Resort Super Zapper Decision Investigation

Status: **READ-ONLY INVESTIGATION COMPLETE / NO CORRECTION IMPLEMENTED**

## A. Investigation summary

- Source baseline: current active worktree on `master` at
  `74381e745c9011a3d39567b91a55125b62b3fa32`, including existing uncommitted
  predictive-candidate changes.
- Frozen accepted zone: production Levels 1-99, with Level 99 terminal.
- Seeds examined: 85 and 93 only.
- Both campaigns began at Level 1 with three lives and normal damage.
- Both selected deaths reproduced exactly:
  - seed 85: Level 66, tick 91701, original Fuseball 17 in lane 12;
  - seed 93: Level 73, tick 102886, original Pulsar 27 in lane 8.
- Diagnostic execution: **PASS**. A session-local harness project-referenced
  the active game project, rebuilt from current source, and stopped each run
  immediately after its selected fatal event. No interactive game, broad
  campaign sweep, recording regeneration, or protected asset access occurred.
- The harness used reflection only as a DEVELOPMENT-ONLY read seam for the
  candidate's existing private evaluator helpers. It did not alter source,
  RNG, inputs, timing, or controller state.

## B. Seed 85 decision timeline

### Threat recognition

- The fatal identity was original Fuseball 30017, reported by production
  telemetry as `original-fuseball:17`.
- It first appeared in the Level 66 snapshot at tick 91396, 305 updates before
  death.
- It first entered the evaluator's relevant 14-update threat calculation at
  tick 91547, 154 updates before death. Its first projected lethal occupancy
  was lane 12 at relative tick 1, while its production Zapper destruction
  delay was 4. It therefore was not actionable by a new Zapper at that
  projected collision.
- The evaluator retained a safe 60-update ordinary route until the fatal
  boundary. The first 60-update unavoidable collision appeared only at tick
  91701, relative tick 1.

### Ordinary alternatives and actual action

- At tick 91700, the reconstructed evaluator route began with lane 10 and
  remained there. The actual ordinary controller instead issued a movement
  input that crossed from lane 11 into lane 12.
- At tick 91701 the evaluator reported:
  - lane 12: Fuseball threat, predicted current-lane ordinary shot can clear it;
  - lane 11: Pulsar threat, ordinary shot not sufficient;
  - lane 13: Pulsar threat, ordinary shot not sufficient.
- Thus at the fatal boundary the evaluator found a concrete ordinary firing
  sequence for the current lane: fire in lane 12 before the relative-tick-1
  collision.
- The ordinary controller selected no firing action. Both intended and actual
  fatal-update input were hold/no-fire/no-Zapper.

### Super Zapper evaluation

- Two charges were available.
- The fatal Fuseball's production delay was 4.
- The activation was rejected because `CanOrdinaryShotsClearThreats` returned
  true for lane 12. This rejection was required by the candidate's
  ordinary-action priority.
- No predictive or ordinary emergency Zapper was emitted on the fatal update.
- This was not a failure of the 14/60-update window. The threat was visible and
  present in the threat model; the problem was that the ordinary shot chosen
  by the evaluator was not selected and issued by the downstream controller.

### Fatal outcome and conclusion

The production Fuseball collision occurred in lane 12 at depth 400. The
evidence supports outcome **A. Survivable ordinary route found but not
executed**. The concrete discrepancy is evaluator-side shot viability versus
controller-side no-fire execution. The movement divergence at tick 91700 is a
second direct mismatch with the evaluator's surviving route.

## C. Seed 93 decision timeline

### Threat recognition

- The fatal identity was original Pulsar 100027, reported as
  `original-pulsar:27`.
- It first appeared in the Level 73 snapshot at tick 102813, 73 updates before
  death.
- It first entered the evaluator's relevant 14-update threat calculation at
  tick 102871, 15 updates before death:
  - predicted lethal/lane occupancy offset: 12;
  - production Zapper destruction delay: 8.
- At tick 102879, the fatal threat was still predicted eight updates away and
  the delay was eight, so a same-tick Zapper could meet the model's timing
  boundary. However, a complete ordinary 60-update route still existed and
  retained conservative priority.
- At tick 102881 the evaluator still found a 60-update ordinary route beginning
  `8 -> 7 -> 6...`.
- At tick 102882 the ordinary route set collapsed to an unavoidable collision
  five updates later.

### Ordinary alternatives and actual action

- At tick 102881, starting from lane 8, the evaluator's first required route
  action was movement to lane 7, followed by lane 6.
- The actual ordinary controller had no active maneuver and issued hold/no-fire.
  This is the first demonstrated action divergence.
- At ticks 102882-102885 the evaluator found no ordinary route or shot capable
  of clearing all candidates:
  - lane 8: fatal Pulsar 100027, delay 8;
  - lane 7: Pulsar 90052, delay 10;
  - lane 9: Pulsar 90053, delay 12.
- The collision interval shrank from five updates to two, then one on the fatal
  update.

### Super Zapper evaluation

- Two charges remained.
- At the first unavoidable-collision tick 102882, the fatal Pulsar collision
  was five updates away but its production destruction delay was eight.
- Therefore the near-term gate no longer found a critical threat whose
  production destruction could complete by its predicted collision, and the
  predictive last-resort block returned without Zapper.
- The ordinary emergency layer issued Zapper only on tick 102886. Intended and
  actual fatal input both contained Zapper, but activation could not destroy
  the delay-8 Pulsar before the relative-tick-1 collision.
- No pending-timer, ineligibility, projectile, or Tanker-cargo condition is
  needed to explain the late activation. The direct blocker was timing after
  the ordinary route had already been missed.

### Fatal outcome and conclusion

The production Pulsar collision occurred at depth 110.625 in lane 8. The
evidence supports outcome **A. Survivable ordinary route found but not
executed**. The candidate was not wrong to suppress Super Zapper while that
ordinary route existed. The discrepancy is that the route was used only as a
boolean existence test and was not carried into the ordinary controller's
action selection.

## D. Offensive Zapper counter semantics

`OffensiveZapperCount` is incremented inside
`TryGetOffensiveZapperInput` immediately before that branch returns a Zap input.
It means a controller decision selecting the **offensive** Zapper branch.

For these normal active-source campaign executions, each such request occurred
while:

- state was `Playing`;
- at least one charge remained in the snapshot;
- entry was complete; and
- at least two active enemies satisfied the offensive policy.

The controller then passes the same Zap input through a playback gate that does
not suppress normal active-play input. `TempestGame` calls
`SuperZapper.TryActivate` in the same active update. With a positive charge,
that method consumes a charge and returns `true`, even if an individual
one-charge activation selects no target. Consequently, for the reported
headless runs, the offensive count also corresponds to successful
charge-consuming offensive activations; it is not merely a counter of raw
target opportunities.

The counter:

- is cumulative across the entire campaign policy instance;
- persists while per-level charges are reset to two by production level reset;
- does not include emergency/predictive last-resort Zapper decisions, which
  have a separate `EmergencyZapperCount`;
- does not explicitly classify end-of-wave use. An activation shortly before
  level completion is still an offensive decision if the normal offensive
  branch's active-enemy criteria are met.

The prior candidate campaign totals of 98 for seed 85 and 96 for seed 93 are
therefore approximately 95-98 **offensive activation decisions**, cumulative
across levels, not repeated observations of one level and not evidence of
95-98 charges being available at once. Charges were replenished at normal
level transitions. Seed 93's one fatal-update emergency request is excluded
from its offensive total.

## E. Root-cause assessment

| Seed | Supported outcome | Assessment |
| --- | --- | --- |
| 85 | **A** | A survivable ordinary shot, plus an earlier safe movement route, existed but the ordinary controller did not execute either. Super Zapper was correctly suppressed by the candidate's own ordinary-survivability priority. |
| 93 | **A** | A 60-update route existed at tick 102881, beginning with movement to lane 7. The controller held. Once the route collapsed, the fatal actor's delay-8 destruction could not precede the five-update collision. The decisive discrepancy predates the late Zapper decision. |

No evidence required classifying either case as a production Super Zapper
mechanics defect. No evidence supported redesigning offensive Zapper policy.

## F. Recommendation

**A small ordinary-action integration correction is justified for investigation
in a separate authorized milestone.**

The candidate needs a mechanism that turns the evaluator's proven ordinary
choice into the action actually issued, rather than treating route/firing
existence only as a veto on Zapper. This is not a recommendation to activate
Zapper earlier or relax its conservative safeguards.

At minimum, future work should preserve:

- the movement plan selected by the route search;
- the firing decision that proves an unavoidable collision candidate clearable;
- the exact evaluation snapshot and first-action boundary; and
- the accepted/frozen level behavior.

No correction was implemented in this investigation.

## G. Repository disposition

- No gameplay, controller, production, or test source changed.
- Only this prompt/report pair was added under `AI-Logs`.
- Session-local diagnostic code/output remains outside the repository.
- Existing tracked and untracked work was preserved.
- No reset, clean, stash, alternate worktree, staging, commit, or push occurred.
- Interactive/manual acceptance was not performed or requested by this
  read-only milestone.

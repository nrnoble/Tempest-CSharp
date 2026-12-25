**Tempest Headless Test Player**

*Design Plan and Milestone Roadmap*

Development/test infrastructure for adaptive headless gameplay, deterministic regression, and statistical behavior measurement

<table>
<colgroup>
<col style="width: 100%" />
</colgroup>
<thead>
<tr>
<th><p><strong>Core principle</strong></p>
<p>The automated player should play and survive using game state, while tests independently choose seeds, Super Zapper policy, measurements, and success criteria. Telemetry observes behavior without steering the player toward a desired result.</p></th>
</tr>
</thead>
<tbody>
</tbody>
</table>

# 1. Purpose

Create a development-only headless Tempest player that can adapt to the current simulation state and attempt to complete levels without relying on a prerecorded input sequence. The player adds a testing layer between narrow mechanics tests and Neal’s manual arcade-fidelity acceptance.

- Automate repetitive gameplay needed for statistical comparisons, especially enemy firing frequency.

- Support deterministic A/B experiments with identical seeds and randomized sampling across many seeds.

- Remain useful when gameplay changes invalidate old deterministic recordings because the player reacts to the changed state.

- Preserve Neal’s manual MAME comparison as the final authority for perceptual and arcade-fidelity acceptance.

# 2. Non-goals and boundaries

- The headless player is not production game AI and must not change normal Tempest gameplay.

- It is not intended to prove that C# behavior matches the arcade by itself.

- It must not be designed to manufacture a target statistic such as a 10–15% repeat-fire rate.

- It should not depend on screen capture or visual recognition when exact simulation state is available.

- It should not replace recorded playback, unit/integration tests, or Neal’s manual play testing.

# 3. Architecture

## 3.1 Headless player policy

The player consumes a deliberately exposed read-only gameplay-state view and produces normal player inputs. Its strategy should be generic enough to play rather than being tailored to whichever behavior a test happens to measure.

- Choose Blaster movement/lane changes.

- Choose normal firing actions.

- Choose Super Zapper use according to the scenario policy.

- React to enemies and enemy projectiles.

- Attempt survival and level completion.

- Remain deterministic when given the same observable state, configuration, and seed conditions.

## 3.2 Scenario/test configuration

The test owns experimental conditions rather than embedding them in the player. A scenario should select:

- level and starting configuration;

- seed mode and specific seed/seed bank where applicable;

- firing-rate or other diagnostic overrides being compared;

- Super Zapper policy;

- maximum ticks/time/runs;

- completion requirements;

- telemetry to collect;

- whether death or failure to complete is a test failure or simply an observed outcome.

## 3.3 Telemetry observer

Telemetry should observe simulation outcomes without influencing player decisions merely to obtain a desired measurement. For enemy-firing studies, capture actor identity/species, level, seed, firing events, firing opportunities, actor lifetime, rim arrival, destruction cause, player death/reconstruction interference, level completion, and configured firing cadence.

# 4. Seed modes

| **Mode** | **Best use** | **Expected property** |
|----|----|----|
| Fixed single seed / seed bank | Regression, reproduction, A/B calibration | Same seed set and player policy permit direct comparison across candidate settings. |
| Random seeds | Statistical sampling and robustness | Many varied game states reveal distributions that a small fixed sample may miss. |
| Test-selected | Normal operation | The test type decides which seed mode answers its question; the player itself does not impose one mode. |

# 5. Super Zapper policy

Super Zapper use must be explicitly configurable because it can clear enemy populations and therefore truncate the very enemy lifetimes some tests are trying to observe.

| **Policy** | **Behavior** | **Typical use** |
|----|----|----|
| Disabled | Never activate Super Zapper. | Clean enemy-lifetime/firing measurements where Zapper destruction would bias results. |
| Emergency only | Use only when threat state indicates ordinary movement/fire is unlikely to avoid imminent loss. | Survival studies approximating expert defensive behavior. |
| Expert/normal | Emergency use when genuinely overwhelmed, plus reasonable late-level cleanup of remaining tube enemies. | General level-completion/regression play. |
| Test-directed | Scenario explicitly controls availability or activation conditions. | Tests of Super Zapper behavior itself or tightly controlled experiments. |

# 6. Expert-like play principle

The intended general player should resemble a capable Tempest player rather than an optimizer that burns resources immediately. Normal defense should be movement and ordinary firing. Super Zapper is primarily a survival tool when the player is genuinely overwhelmed, and an expert may also use it late in a level to clear remaining enemies. An expert player is normally able to avoid reaching the overwhelmed state most of the time.

# 7. Statistical enemy-firing use case

The first high-value application is the current firing-cadence calibration.
Neal’s earlier 10%–15% figure was a rough subjective perception of how often
enemies seemed to fire more than once, not a measured MAME statistic. It must
not become a hard-coded target or calibration threshold for the player.
Neal has manually compared 20 Hz and 27.34375 Hz and considers 20 Hz far more
correct in overall firing rate. Twenty-four Hz has not yet received a manual
MAME comparison. Automated measurements supplement but do not override these
manual MAME observations.

## 7.1 Suggested measurement

Multi-seed and multi-level firing aggregation must use complete composite
physical identities:
`cadence + seed + displayed level + species + origin + PhysicalActorId`.
Lifetime episodes must use `CompositePhysicalIdentity + LifetimeId`.
Raw `PhysicalActorId` or `LifetimeId` values alone must never be grouping keys.
Physical-actor 0/1/2/3+ distributions and lifetime-episode distributions are
separate statistics. Report and test these identities explicitly; raw actor-ID
collisions across independent seeds or levels are expected and must remain
distinct.

For an enemy actor that fires at least once below the rim, measure whether it fires again before its relevant below-rim lifetime ends. Track Tankers and Spikers separately as well as combined distributions when useful.

- number of eligible actors observed;

- 0, 1, 2, and 3+ shots by species;

- repeat-fire percentage among actors that fired at least once;

- firing-opportunity cadence used;

- enemy lifetime in ticks/opportunities;

- destruction/termination reason;

- overall projectile pressure;

- player deaths and level completion outcome.

## 7.2 Avoiding biased samples

For firing-frequency studies, begin with Super Zapper disabled or deliberately restricted. A Zapper-cleared enemy should not silently be treated as equivalent to an enemy that naturally traversed most of the tube and fired only once. Telemetry should preserve why the observable lifetime ended.

# 8. Failure and completion semantics

Whether failure to finish a level is a failed test depends on test purpose.

- For a deterministic regression contract such as “known seed X must complete Level 1,” failure to complete is a test failure.

- For statistical sampling, player death or non-completion is an outcome. Valid observations collected before termination remain useful, subject to explicit inclusion rules.

- Every run must be bounded by ticks/time/iterations so a stuck player cannot hang the suite.

# 9. Development milestones

**Milestone 1 — Read-only architecture investigation**
Map existing headless, direct-level, deterministic input, random-seed, gameplay-state and telemetry seams. Recommend the smallest development-only interface. Make no production behavior change.

**Milestone 2 — Level 1 proof of concept**
Implement a simple development-only adaptive player. Begin with Super Zapper disabled. Require bounded execution and demonstrate that fixed-seed runs can attempt and, for suitable known seeds, reliably complete Level 1.

**Milestone 3 — Deterministic seed-bank and telemetry**
Add reusable fixed-seed/seed-bank scenarios, run-result records, actor-lifetime/event telemetry, and reproducible A/B comparison support.

**Milestone 4 — Randomized statistical harness**
Run bounded multi-seed experiments, aggregate distributions, retain per-run seed/result provenance, and report unsuccessful runs rather than silently discarding them.

**Milestone 5 — Representative harder levels**
Progressively exercise Tankers, Spikers, Pulsars, Fuseballs, rim threats, and additional tube shapes. Improve the generic policy only when necessary; avoid level-specific hacks unless independently justified.

**Milestone 6 — Expert Super Zapper policy**
Add emergency-only and expert/normal policies with explicit, testable threat semantics. Preserve Disabled and Test-directed modes.

**Milestone 7 — Firing-cadence experiment**
Use identical seed banks for A/B cadence comparison plus random-seed sampling. Quantify C# repeat-fire distributions at candidate rates while keeping Neal’s MAME estimate external to the player logic.

# 10. Acceptance criteria for the player infrastructure

- Development/test-only: no ordinary production gameplay behavior changes.

- Deterministic when test configuration and seed are fixed.

- Random-seed mode retains each seed so any interesting run can be reproduced.

- Player policy is independent from the telemetry target.

- Super Zapper policy is scenario-configurable.

- All runs are bounded and cannot hang automated validation.

- Headless player can be used without rendering the interactive game.

- Telemetry can identify individual enemy firing histories and termination causes.

- Regression tests and statistical experiments have distinct pass/fail semantics.

- Manual MAME comparison remains the arcade-fidelity authority.

# 11. Design cautions

- Do not introduce per-level “winning scripts” merely to increase completion rate; prefer a shared state-based policy.

- Do not let the player read hidden future events or RNG state it would not need for a reasonable state-based controller unless a specific diagnostic mode explicitly authorizes it.

- Do not contaminate production classes with test-player decision logic. Expose narrowly scoped state through development/test seams.

- Do not interpret a high completion percentage as proof of arcade fidelity.

- Do not drop failed/dead runs from statistical summaries without an explicit sampling rule.

- Do not tune the player to force measured C# firing toward the manually estimated MAME percentage.

# 12. Immediate next step

Superseded by the implementation-status update below. Milestones 1-4 and the bounded Flipper telemetry follow-up have reports; the next step is a read-only experimental-methodology design, not a new Milestone 1 investigation.

Prepared as the durable design plan before beginning the headless-player milestone sequence.

# 13. Implementation status and design refinements (December 2026)

This section updates the original forward-looking plan without rewriting its historical milestone descriptions. Status is based on the supplied headless-player reports; it is not an independent inspection of the current repository.

## 13.1 Completed foundations

- Milestone 1: read-only architecture investigation completed.

- Milestone 2: a test-project-owned adaptive Level 1 controller completed a real production Level 1 with seed 4225 in 1,095 ticks; 2 lives remained, 1 death, score 1,700, no Super Zapper, and the run entered Level 2 Approach. Seed 1981 did not complete; failures remain legitimate evidence.

- Milestone 3: fixed seed-bank scenarios, passive actor/event telemetry, and deterministic paired A/B support were implemented and reported.

- Milestone 4: randomized sampling/aggregation has a separate implementation report. Verify the latest report and repository state before relying on its exact API or completion claims.

- Do not assume the original milestone numbering describes unfinished work. Preserve the implementation reports as historical evidence.

## 13.2 Flipper firing telemetry is a first-class measurement

- Capture Flipper shots by physical actor identity and lifetime, not just total shots per level. Record zero-shot actors as well as one-shot and repeat-fire actors; use explicit unknown-attribution and history-mismatch counters.

- Distinguish complete lifetimes from interrupted or censored lifetimes (for example, Blaster death, level termination, or actor removal). Do not interpret an interrupted zero-shot lifetime as equivalent to a full traversal with no shot.

- Validated Level 1 seed 4225 sample: 17 successful Flipper shots across 14 physical Flippers; zero-shot=2, one-shot=7, two-shot=5, three-or-more=0; unknown attribution=0; history mismatch=0; complete lifetimes=10, interrupted=4. This is a single run, not an arcade firing-rate estimate.

- Passive telemetry was checked against telemetry-off execution: 571 gameplay RNG calls/results and per-tick gameplay frames matched. Keep this noninterference invariant in subsequent changes.

- Level 7 is not a suitable ordinary-bottom-entry Flipper sample: arcade observations indicate its Flippers come from Tanker cargo higher in the tube. Compare cargo Flippers as their own cohort; do not treat zero Level 7 Flipper shots as proof of a defect.

## 13.3 Experimental design improvements

- Predeclare the question, eligible actors, exposure interval, censoring rules, seed selection, and primary metrics before running a firing-cadence comparison.

- Stratify by enemy type and origin: ordinary Flippers, Tanker-released Flippers, Tankers, and Spikers must not be pooled indiscriminately. For later levels, add Pulsars and Fuseballs only when the question requires them.

- Measure per-actor shot counts (0, 1, 2, 3+), repeat-fire fraction, time/opportunities to first and subsequent shots, actor exposure time, and capacity-blocked or ineligible opportunities where observable. Report denominators and censoring.

- Pair A/B variants on identical seeds, initial scenario, policy, run bounds, and collection rules. Keep per-seed results and report variance and failures, not only aggregate averages. A paired seed is not necessarily an identical gameplay trajectory after mechanics diverge.

- Use a stable observation policy that does not systematically kill enemies before they have an opportunity to fire. Scenario-driven options may intentionally preserve enemies, delay shots, allow death, or use --invincibility if explicitly justified and labeled. Never silently mix these with normal completion-oriented runs.

- Keep the adaptive policy, scenario controls, passive observer, run harness, and statistical aggregation separate. The observer must not affect RNG consumption, scheduling, collision, or player decisions.

- Do not recalibrate against an assumed MAME percentage. Neal’s manual MAME observations remain external reference evidence; the actual arcade firing-opportunity cadence has not been established by these headless runs.

- Protect the accepted Levels 1-16 playback: a core timing change may invalidate deterministic replay without itself proving a gameplay regression. Diagnose divergence before regenerating any baseline.

## 13.4 Future visible adaptive play

After the current headless-player work, reuse the same state-based controller with the normal visible game presentation so Neal can observe decisions. Avoid a second independent gameplay policy. This is distinct from deterministic recorded-input playback, which remains useful for regression and observational review. A machine-learning-driven self-playing attract mode is a separate post-game exploration, not part of current scope.

## 13.5 Accepted measurement-baseline status

The Headless Test Player infrastructure and firing-measurement implementation are accepted as a **measurement baseline**, with the following completed scope:

- Adaptive, test-owned Level 1 gameplay for fixed seeds and scenario-driven behavior.
- Existing Level 1 and Level 7 player scenarios and Super Zapper policy controls.
- Deterministic fixed seed banks, paired A/B execution, randomized seed sampling, and per-run provenance.
- Passive enemy-firing telemetry with physical actor and lifetime identity, cargo/origin classification, exposure and censoring records, eligible firing decisions, successful projectile allocation, and firing-stage outcomes.
- Firing-specific shot-distribution, repeat-fire, paired-seed, and deterministic bootstrap aggregation support.
- The first 20-pair 20 Hz versus 27.34375 Hz pilot completed for Level 1 and
  Level 7. A consistency audit identified unsorted bootstrap means and
  variant-direction reporting defects. The accepted correction sorts replicate
  means before percentile lookup and preserves an explicit
  `VariantB-Minus-VariantA` difference direction. It also supports arbitrary
  variant ordering without silently reversing results.
- Corrected descriptive 27.34375-Hz-minus-20-Hz seed-pair bootstrap intervals
  are Tankers `+9.2424044705` to `+18.0065566378` percentage points and
  Spikers `+3.4232825407` to `+24.5121210392` percentage points. The fixed
  pilot seed is `0x5EED`, 10,000 replicates, and each gameplay seed pair is
  the resampling unit.
- The original 247 successful Level 1 shots at each frequency do not establish
  that ordinary Flippers bypass or are independent of the shared firing
  scheduler. The 20-Hz run retained 2,284 eligible decisions and the
  27.34375-Hz run retained 2,729; opportunity scheduling, random checks,
  projectile allocation, trajectories, and distributions remain distinct
  measurements even when final successful-shot totals coincide.
- Focused passivity, identity, lifetime, cargo, Tanker, Spiker, and shared
  opportunity/telemetry passivity validation.
- The accepted 2026-12-15 shared enemy-firing integration, which evaluates
  ordinary Flippers, Tankers, and production Spikers under one
  firing-opportunity phase without changing telemetry definitions or
  gameplay-RNG passivity.

This baseline supports future firing-system investigations. It does not accept current C# firing as arcade-faithful and does not establish a firing-frequency target.

Accepted baseline validation evidence includes 81 focused headless/telemetry
tests, 55 relevant Tanker/Spiker firing tests, and a prior
zero-warning/zero-error Release build. The 2026-12-15 shared-firing correction
freshly passed 568 focused tests and a zero-warning/zero-error Release build.
The fresh full-suite result was 2799 passed and 8 failed.

Known baseline failures remain:

- Five Level 15 Fuseball/identity failures.
- Two Level 26 cargo reconstruction failures.

The retired `lvl1-16.json` recording and historical
`lvl1-16-profile.json` profile are preserved unchanged but are not active
automated regression baselines. Their former test
`CampaignProfileTests.AcceptedRecordingMatchesEveryCheckpointAndFinalTelemetry`
was removed; their historical mismatch must not block future milestones.
Other playback and gameplay tests remain in the suite.

## 13.6 Remaining limitations and deferred work

- Pulsar and Fuseball adaptive-player support remains deferred.
- Visible adaptive gameplay remains deferred; no second player policy should be used.
- Machine-learning attract-mode exploration remains deferred.
- The real firing-frequency experiment, 20 Hz versus 27.34375 Hz statistical comparison, and any arcade-fidelity conclusion remain deferred.
- The completed 20-pair pilot is descriptive C# infrastructure evidence, not
  proof of MAME cadence or arcade repeat-fire equivalence. The corrected
  intervals should not be used alone to change the default firing frequency.
- The separate Level 7 enemy-preservation sensitivity study, larger statistical
  sampling, exact MAME runtime timing, and other deferred work require later
  authorization and must not be pooled with this pilot.
- Cargo-specific statistical estimates require a real bounded Tanker-cargo replay and remain limited until that evidence exists.
- Exact MAME runtime firing-frequency comparison remains deferred; the default
  approximately 27.34375-Hz shared-opportunity cadence is a project timing
  translation, not a measured arcade frequency.
- Pulsar and Fuseball ROM firing-flag interpretation remains deferred.

## 13.7 Next authorized milestone

The shared enemy-firing integration and timing-data Test Player strategy are
accepted as infrastructure closeouts. Use the accepted player for planned
timing/firing measurements first. Remaining future milestones are exact MAME
runtime timing comparison, broader offensive enemy targeting, expert-like
general play, visible adaptive gameplay, and machine-learning attract-mode
exploration. They are not prerequisites for timing-data collection.

## 13.8 Timing-data strategy acceptance (December 16, 2026)

**CURRENT STATUS: MANUALLY ACCEPTED — TIMING-DATA INFRASTRUCTURE.** The
Test Player is development-only and consumes read-only production-derived
state while producing ordinary `PlayerInput`. It remains separate from
production gameplay behavior, telemetry, deterministic playback, visible
playback, mechanics tests, and Neal's manual arcade comparison.

The integrated accepted strategy includes anticipatory exit handling,
enemy-projectile defense, rim-Flipper combat with simultaneous movement and
Fire, and shared prospective-lane safety for observable projectile hazards and
high-rim Flipper destination lanes. No further defensive/survival refinement
is required before timing-data collection.

The controller is effective enough for useful timing data but not complete
expert play. It prominently targets Spikers, while Tankers and below-rim
Flippers/enemies are not aggressively targeted. Offensive expansion is
deferred, together with multi-Flipper latch refinement, multiple-projectile
strategy, Spike-obstructed and late interception, Pulsar/Fuseball support,
visible adaptive play, and machine-learning attract mode.

The final five-seed prospective-lane scenario used Level 7, 20 lives, normal
mortality, Zapper disabled, 27.34375-Hz enemy-firing opportunities, and a
12,000-tick bound. The five protected recordings and replay mechanism remain
local development evidence, not arcade-fidelity proof. The prior 18-death
attribution investigation remains the source for known causes and deferred
limitations; the prospective-lane correction was not a complete new
attribution pass.

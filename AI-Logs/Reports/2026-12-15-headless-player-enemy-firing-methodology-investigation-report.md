# 2026-12-15 Headless Test Player Enemy-Firing Methodology Investigation

## A. Executive conclusion

**READY WITH LIMITED CHANGES**

The current adaptive headless Test Player already supports deterministic
fixed-step runs, scenario-selected player policies, source-authoritative
successful-shot histories for Flippers/Tankers/Spikers, fixed-seed and paired
A/B runs, bounded randomized seeds, and telemetry passivity checks. It is
ready for bounded measurement development, but not yet for a statistically
meaningful 20 Hz versus approximately 27.34375 Hz firing comparison: the
current records do not preserve explicit firing eligibility/exposure
denominators or Flipper cargo provenance, and randomized aggregation covers
player-run outcomes rather than enemy-firing statistics or their uncertainty.

An important scope distinction is established by current C# source:
`EnemyFiringOpportunityHz` gates production Tanker and Spiker firing
opportunities, while `UpdateFlipperFiring` is called independently on the
simulation update and has no scheduler gate. Therefore Level 1 ordinary
Flippers (and Tanker-released Flippers using the same Flipper firing path) are
not the response population for this cadence comparison. Use Level 1 as a
telemetry/population control and Level 7 Tankers and Spikers as separate
cadence-response populations. Do not pool species or Flipper origins.

No firing cadence, gameplay, player policy, test, recording, or durable
specification was changed. No arcade-fidelity conclusion follows from this
investigation.

## Starting state, authority, and scope

- Branch: `master`
- HEAD: `282992d4dee502192f92279a7fd30c0eb929cbd2`
- Upstream: `origin/master`; branch was one commit ahead.
- Index: no staged changes.
- Starting tracked modifications: `.gitignore`,
  `AI-Logs/Reports/2026-12-14-enemy-firing-pre-headless-player-checkpoint-report.md`,
  and `src/Tempest.Game/TempestGame.cs`.
- Starting untracked state included the current headless-player source/tests
  and reports/prompts, `.cursor/`, screenshots, test-result artifacts, and
  unrelated AI-Logs. All pre-existing material was preserved.
- No production/test/configuration/recording/durable-spec files were changed.
  The only new files are this report and its paired prompt.
- No files were staged; no commit or push was made.

Authority was current worktree source plus the recent 2026-12-14 headless
telemetry/aggregation and enemy-firing candidate reports. The reports describe
unaccepted candidate work; they do not establish arcade correctness. The
current source was used to resolve material differences where older reports
describe earlier implementations.

The requested updated “Tempest Headless Test Player Design Plan” was not found
by filename or document-text search. This report does not substitute an older
plan; it uses the available architecture, implementation, and validation
reports as current worktree evidence. Targeted searches of the durable behavior
specification and development notes did not find an accepted 20 Hz or
27.34375 Hz firing target.

## B. Existing capabilities

### Headless execution and player policies

The test-owned `AdaptiveHeadlessRunHarness` drives the production
`TempestGame.RunOneStep` fixed-step simulation using a seeded
`GameplayStartupConfiguration`, explicit scenario tick limit, normal
`PlayerInput`, and the playback input gates. Level 1 and Level 7
completion-focused policies exist; Level 7 also has an enemy-preservation
policy. The policy sees current snapshots, not future RNG or spawn state.
Super Zapper is disabled by the supported scenario profile.

`ExistingInvincibilityDiagnostic` can be passed through the harness, but the
reviewed headless firing runs used normal mortality. Its use as an observation
method has not been validated in those reports.

### Actor firing and lifetime telemetry

The current opt-in production telemetry records `Fired` only after a real
`EnemyBullet` has been allocated and added. It receives the actual source actor
reference, so successful Flipper/Tanker/Spiker shots can be attributed without
lane/height guessing. Capacity-rejected attempts and random-pressure
rejections are not reported as fires. The observer retains ordered successful
shot ticks and inter-shot intervals, physical actor keys, lifetime
terminations, run boundaries, and projectile correlation.

Level 1 validation reported 17 confirmed successful Flipper allocations in
one seed-4225 run, including zero/one/two-shot actor counts, observed lifetime
termination classes, deterministic repetition, and telemetry-on/off equality
for 571 gameplay RNG calls/results and per-tick state/input. This is a bounded
mechanism validation, not an arcade rate estimate.

Level 7 reports demonstrate per-source Tanker and Spiker histories, repeat
shots, intervals, re-entry/lifecycle records, and reproducibility on seeds
4225 and 1981. One Level 7 preservation run recorded zero Flipper shots while
recording Tanker and Spiker shots; that result is not evidence of a Flipper
defect. Cargo Flippers enter from Tanker release rather than ordinary bottom
admission and may have much less exposure before reaching the rim.

The latest Level 7 validation report records a campaign-profile mismatch at
Level 3 / ExitZoom. Its follow-up reproduced the same mismatch at the
provisional checkpoint and the telemetry candidate, classifying it as
inherited rather than newly introduced by that candidate. This investigation
did not rerun the profile; future checks must preserve and report this
baseline rather than regenerate the accepted recording.

### Seed bank, A/B, and randomized execution

The fixed seed bank contains two known Level 1 fixtures (4225 completion and
1981 GameOver). These are useful deterministic smoke/reproduction cases, not a
representative statistical sample. The A/B runner pairs variants on identical
seeds and scenario/policy configuration. The randomized runner generates and
retains unique gameplay seeds, accounts for attempted, missing, timed-out, and
infrastructure-failed runs, and has per-run and overall bounds.

The existing randomized aggregate summarizes run outcomes (completion,
GameOver, timeout, score, lives, deaths, and ticks); it does not aggregate
enemy shot distributions or calculate confidence intervals. Its current
per-run wall timeout does not interrupt a synchronous simulation mid-call, so
an explicit simulation tick limit remains the reliable work bound.

### Cadence path and species boundary

`TempestGame` advances the fixed-point opportunity scheduler during active
simulation updates. `UpdateTankers` and `UpdateProductionSpikerFiring` consult
the resulting opportunity-ready flag. `UpdateFlipperFiring` instead advances
each eligible Flipper's delay and performs its random check in its own update
loop without consulting that flag. The same Flipper firing path is used by
ordinary and Tanker-released Flippers.

Consequences for the experiment:

- Level 7 Tanker and Spiker results can respond to the configured opportunity
  frequency and must be analyzed separately.
- Level 1 ordinary Flippers and Level 7 cargo Flippers are not directly gated
  by this scheduler-frequency parameter. Level 7 cargo Flipper results may
  still differ indirectly as Tanker/Spiker firing changes shared RNG
  consumption and the subsequent gameplay trajectory. A paired Level 1 run is
  a useful negative control: equal seeds, policy, and configuration should
  produce equal gameplay state, inputs, and actor/lifetime events across the
  cadence values, excluding the expected difference in cadence metadata.
- A mismatch in that Level 1 control would require investigation before
  interpreting the Level 7 comparison.
- Preserve both requested cadence and scheduler-effective cadence in reports;
  the fixed-point scheduler's reported effective rate can differ slightly
  from the requested value.

The 27.34375 Hz value remains a project candidate derived from a nominal
ROM/MAME gate calculation, not a runtime-measured MAME cadence or accepted
arcade target. Neal's reported 20 Hz comparison and manual repeat-fire
observations remain external arcade-fidelity evidence, not automated sample
targets.

## C. Experimental design

### Populations and scenarios

1. **Level 1 ordinary Flippers — telemetry/control population.** Use the
   existing completion-focused Level 1 policy with normal mortality and
   Super Zapper disabled. Keep ordinary Flippers separate; include zero-shot
   actors. Because Flippers do not consume the cadence scheduler, do not use
   this group to estimate the scheduler's 20-versus-27 Hz effect. Compare
   cadence variants here only as a deterministic negative control.
2. **Level 7 Tankers and Spikers — response populations.** Keep Tankers and
   Spikers separate in every table and estimate. Use a single predeclared
   policy and normal mortality for the primary integrated-play comparison.
   The existing Level 7 enemy-preservation policy is a useful diagnostic
   sensitivity scenario if player-shot destruction dominates the available
   lifetimes; label it as development-only behavior and do not pool it with
   completion-focused results.
3. **Tanker-released Flippers — separate diagnostic population.** The source
   actor is observable, but current event/history output does not reliably
   label cargo origin separately from ordinary identity; see Required changes.
   Do not treat a zero-shot result as a defect or combine cargo and ordinary
   Flippers.

Do not add controlled delayed engagement as a default strategy: a fixed,
documented existing policy plus the Level 7 preservation sensitivity case is
sufficient initially. Do not use invincibility in the primary runs. If normal
player death/reconstruction leaves too little observation, run an
invincibility-assisted sensitivity case only as a separately labeled,
development-only diagnostic; it must not be reported as normal play.

### Eligibility, denominators, and firing outcomes

For each run, species, and origin where known, retain:

- all physical actors observed;
- actors with at least one instrumented firing-decision opportunity;
- actors with no eligible opportunity (reported separately, not silently
  called zero-shot eligible enemies);
- physical-actor shot-count bins: 0, 1, 2, and 3+ successful allocations;
- the fraction with more than one successful shot, with its denominator;
- lifetime-level successful shot ticks and inter-shot intervals;
- lifetime start/end ticks, exposure, termination reason, and complete,
  interrupted, or run-boundary status;
- player deaths/reconstructions, player-caused destruction, rim arrivals,
  reserve return, natural Tanker cargo release, and run termination;
- per-run and per-seed outcome, policy, seed, requested/effective cadence,
  tick limit, and infrastructure status.

For repeat-fire percentages, group re-entering Spikers by physical identity
for the physical-enemy result, while also reporting each active lifetime
separately. Do not merge a cargo Flipper with the Tanker or with ordinary
Flippers. Report actor-level counts and per-seed rates; enemies within the same
seed are clustered observations, not independent samples.

The current histories provide successful shot ticks, inter-shot intervals,
termination labels, and a `FullyObserved` flag. They do not provide explicit
lifetime start/end ticks or a per-actor count of eligible firing decisions.
Event ticks may help reconstruct some terminations, but do not establish all
start times (especially actors already present at observation start). Do not
derive a count of firing opportunities from elapsed lifetime alone.

An actual opportunity/attempt denominator must be recorded at the species'
real firing decision point. For Tankers/Spikers, count only the scheduler and
actor gates actually passed; for Flippers, the firing path is checked on
simulation updates rather than by that scheduler. Keep separate the concepts
of scheduler pulse, actor eligible/ready check, random roll, capacity
rejection, and successful projectile allocation. Existing telemetry
establishes only the last of these as a firing event. Capacity-rejection
diagnostics are optional for the first output comparison but necessary if
explaining apparent firing-rate differences as eligibility, probability, or
projectile saturation effects.

### Stage A — deterministic comparison

First use the existing two seeds only as smoke/reproduction cases; they were
selected as known completion/GameOver fixtures and are not representative.
Then use a fixed, documented ordered seed set generated once with the existing
seed generator and retained verbatim. Start with 20 seed pairs as an
operational pilot, not a statistically proven sample size.

For each seed pair, hold level, player policy, mortality, Zapper setting,
starting lives, run limit, and all other configuration constant; change only
the requested firing frequency. Retain every per-seed result, including
GameOver, timeout, incomplete lifetimes, and infrastructure failures. Do not
retry or replace adverse seeds. Use Level 1 as the cadence-insensitive
negative control and Level 7 Tanker/Spiker histories as separate response
groups.

Identical initial seeds do not preserve identical random streams or gameplay
trajectories after the firing schedules diverge. Treat A/B as paired by
initial seed and scenario, not as a claim that later actors or RNG draws are
matched one-to-one.

### Stage B — bounded statistical sampling

Use a documented sampling seed, unique gameplay seeds, and the existing
shared-seed A/B runner. Retain the generated seed list and complete accounting
for all requested/attempted/missing/infrastructure-failed runs.

Recommended descriptive outputs:

- per-species/origin per-run physical actor counts and 0/1/2/3+ shot bins;
- per-run repeat proportion with its eligible-actor denominator;
- per-lifetime inter-shot interval median and IQR;
- lifetime exposure and termination/censoring/competing-event counts;
- paired per-seed differences between cadence variants;
- median/IQR and mean/SD of per-seed results.

Use the seed pair as the resampling unit for uncertainty (for example, a
paired cluster bootstrap confidence interval over seed-level differences),
not each enemy as an independent replicate. Report a 95% interval and the
number of seed pairs. Do not claim a statistical conclusion from the
existing two-seed fixtures or the prior 20-run player-outcome demonstration.

Expansion can be prebounded at 20, 40, then 80 seed pairs. These are execution
limits, not power guarantees. Before the experiment, define the acceptable
confidence-interval half-width for the primary repeat-rate difference. Use a
sequentially valid interval or predeclared alpha-spending at the fixed looks;
stop when the precision target is met, or at 80 pairs and report “inconclusive”
if it is not. Do not stop merely because an interim interval first excludes
zero. If no precision target is agreed, treat the 20-pair run as a pilot only
and make no cadence decision.

## D. Bias, uncertainty, and censoring

- **Short lives/player kills:** Record the player-shot destruction as a
  competing termination, retain the actor and its exposure, and report it.
  Do not remove zero-shot actors. Actors with zero verified opportunities are
  a separate zero-exposure population rather than part of the firing
  propensity denominator.
- **Rim arrival and lifecycle transitions:** Record rim arrival, natural
  Tanker cargo release, and Spiker return-to-reserve distinctly. A returned
  Spiker may have later lifetimes; report both lifetime episodes and aggregate
  physical identity.
- **Player death/reconstruction and run end:** Mark affected active lifetimes
  as interrupted/right-censored at the known boundary. Keep GameOver, timeout,
  and infrastructure failures in the accounting; do not silently discard or
  retry them.
- **Entry timing and enemy populations:** Record appearance/start ticks and
  origin. Tankers, Spikers, ordinary Flippers, and cargo Flippers have
  different lifecycles/opportunities; stratify rather than pool.
- **Projectile capacity:** A successful allocation event does not reveal
  rejected attempts. Record capacity blocks if interpreting why a cadence
  produced fewer shots; otherwise treat successful shots as the net gameplay
  outcome and avoid claims about attempted-fire probability.
- **Randomness and A/B divergence:** Use the same initial seed, retain all
  seeds, and never manipulate gameplay RNG. Different cadence can change
  firing decisions, RNG consumption, player choices, and later populations;
  this is an expected treatment effect, not a paired-state match.
- **Policy effects:** Freeze and identify the policy. Completion-oriented
  play estimates that policy's integrated scenario; preservation is a
  sensitivity diagnostic, not a substitute for normal-play results.
- **Measurement boundaries:** Distinguish a confirmed allocated projectile
  from a fire attempt, random-pressure rejection, capacity rejection, and an
  opportunity inferred only from elapsed time. Only the first is currently
  captured as a firing event.

Neal's manual MAME observations remain the external reference. The reported
10–15% repeat estimate is a manual observation, not an accepted numeric
threshold or a substitute for a defined C# denominator.

## E. Required changes versus optional enhancements

### Essential before the statistical comparison

1. Add an explicit Flipper origin classification to event/history output.
   `AdaptiveActorEvent` has a `CargoIdentity` property, but current observer
   assignments populate only `GameplayIdentity`; the observer maps cargo
   `CargoUnitId` and ordinary `OriginalSlotId` into the same untyped identity
   field. Those IDs belong to separate namespaces, so the existing output
   cannot reliably separate the populations.
2. Preserve actor-lifetime start/end ticks and a measured eligible-decision
   denominator. Count checks at the actual species firing path; do not infer
   opportunities from `Hz * lifetime` or from elapsed ticks. Keep successful
   allocations distinct from rejected/blocked decisions.
3. Add a firing-specific, per-run/per-seed summary and paired comparison
   output, with explicit denominators, incomplete/run-boundary accounting,
   species/origin stratification, and seed-level uncertainty intervals. The
   existing randomized aggregator is for player-run outcomes only.

### Optional / defer unless the pilot demonstrates need

- Detailed random-roll values and capacity-rejection reason events, beyond
  the minimum eligible-decision and capacity-block counters needed to explain
  saturation.
- A new Level 1 enemy-preservation policy. Start with the existing
  completion-focused policy and competing-event accounting; add preservation
  only if player destruction makes the required Level 1 observation
  impractical.
- Controlled delayed engagement and invincibility-assisted sampling. Neither
  is needed for the initial design; invincibility is a diagnostic sensitivity
  only if normal-mortality truncation makes the data inadequate.
- A MAME-MCP install/configuration or runtime experiment. This is a separate
  optional evidence task, not part of C# headless readiness.

## F. Recommended next milestone

Authorize one bounded **firing-measurement telemetry and aggregation** milestone
for the test/development harness, with only narrowly scoped passive capture
changes at existing production firing-decision boundaries if required. Reuse
the current policies, fixed-step runner, source firing hook, seed-bank/A-B
runner, and randomized seed generator. Do not change gameplay firing, cadence
defaults, player controls, or accepted recordings. Add only
origin/lifetime/eligible-decision measurement fields and the bounded per-seed
firing summaries/uncertainty output described above.

Validation should include:

- zero/one/two/three-plus shot bins, repeat percentages, and inter-shot
  intervals with explicit denominators;
- ordinary versus cargo Flipper identity output;
- Spiker physical identity across reserve re-entry and separate lifetime
  episodes;
- censored/reconstructed/run-boundary lifetimes retained and categorized;
- successful allocation versus capacity/rejection event semantics;
- deterministic fixed-seed and paired-seed reproduction;
- Level 1 20-versus-27 negative-control equality;
- telemetry-enabled/disabled equality of gameplay RNG sequence, per-tick
  gameplay state, and player inputs on bounded Level 1 and Level 7 cases;
- existing relevant firing/headless/playback regressions and campaign-profile
  gate, with any inherited mismatch reported rather than regenerated or
  suppressed.

Before any frequency comparison, review the final field definitions,
denominators, censoring rules, fixed seed list, policy/scenario metadata,
requested and effective cadence, telemetry passivity results, and CI/stopping
rule. Then run the predeclared bounded comparison; no implementation or arcade
acceptance is implied by this investigation.

### MAME-MCP question (separate follow-up)

[`comprofix/mame-mcp`](https://github.com/comprofix/mame-mcp) appears
potentially useful for a separately scoped MAME runtime-timing probe. Its
public README describes a local MCP server with
bounded breakpoint/watchpoint captures, memory/register reads, and
disassembly; it launches an isolated configured MAME and writes capture
events to JSONL. It is described as a proof of concept developed/tested with
MAME 0.289 on Windows. The README says it deliberately exposes no arbitrary
Lua, shell, or debugger-command tool.

That could help test whether a bounded capture at the established Tempest
`:maincpu` `$970B` (`state_04`) boundary can provide enough hit and emulated
time information to estimate runtime cadence. The README alone does not prove
the Tempest machine, that exact breakpoint, or suitable timestamp fields have
been tested through this MCP server. Its real-MAME checks name other games.
The host still needs a compatible MAME 0.289 installation, Tempest ROMs in a
configured ROM path, and an MCP client able to start a stdio server. Some
available controls can drive inputs or write RAM, so a timing probe should use
only the minimum read/capture tools and explicitly avoid state-writing tools.

Conclusion: **yes, it is a plausible tool for the external MAME timing
question, but it does not replace this headless C# comparison and should not
delay the current milestone.** Do not install, configure, launch, or trust it
without a separate bounded feasibility/security review and explicit approval.
No MAME executable, ROM, MCP server, or MAME session was used here.

## G. Validation status

- **Evidence inspected:** current headless harness, Level 1 policy and
  telemetry, Level 7 policy/telemetry, seed bank, A/B runner, randomized
  sampler/aggregator, firing telemetry source, Flipper firing path, Tanker and
  Spiker firing paths, and recent firing-timebase/headless reports.
- **Prior validation relied on as historical report evidence:** Level 1
  telemetry-on/off and deterministic checks; Level 7 fixed-seed source
  attribution/passivity checks; randomized runner smoke and repeat checks.
  These were not rerun by this investigation.
- **Updated design plan:** not found; limitation recorded above.
- **MAME-MCP:** public README/repository metadata reviewed; no installation,
  source execution, Tempest-specific test, or runtime capture performed.
- **Tests/build/diff checks:** not run; this was a read-only investigation and
  only the required AI-Logs prompt/report were added.
- **Gameplay/statistical experiment:** not run.
- **Interactive game:** not launched.
- **Recordings and protected assets:** not opened or modified.

## H. Unresolved questions

- Whether the current MAME MCP capture output exposes a sufficiently precise
  emulated-time stamp for measuring intervals between `$970B` hits.
- Whether a bounded Tempest capture through the MCP server works with Neal's
  installed MAME/ROM configuration; neither was tested here.
- Which repeat-rate precision target Neal considers decision-useful; without
  it, the proposed 20-pair first stage is only a pilot and the 80-pair cap
  cannot guarantee a conclusion.
- Whether normal-mortality Level 7 runs provide enough eligible Tanker and
  Spiker lifetimes under each policy; only small existing deterministic
  samples were reviewed.
- Whether current production telemetry can count eligible firing decisions
  for all observed species without changing RNG order or gameplay state. This
  must be implemented and passivity-tested before use.
- Cargo Flipper history currently does not expose a typed ordinary/cargo
  origin, despite the underlying actor carrying that distinction.

## Changed paths and disposition

- Added `AI-Logs/Prompts/2026-12-15-headless-player-enemy-firing-methodology-investigation-prompt.md`.
- Added `AI-Logs/Reports/2026-12-15-headless-player-enemy-firing-methodology-investigation-report.md`.
- All pre-existing staged/worktree/untracked files remain untouched.
- No stage, commit, or push.

**Disposition: READY WITH LIMITED CHANGES for a bounded telemetry/aggregation
milestone; firing-frequency comparison and manual arcade acceptance remain
pending.**

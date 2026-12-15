# 2026-12-15 Headless Player Firing-Measurement Telemetry and Aggregation

## A. Executive result

**COMPLETE**

The bounded measurement milestone was implemented without changing enemy firing
probabilities, holdoffs, scheduler behavior, RNG consumption, cargo behavior,
player controls, or accepted recordings. Passive firing-outcome telemetry now
exposes eligibility and allocation stages, lifetime exposure is retained, ordinary
and Tanker-cargo Flippers use separate identity namespaces, and test/development
aggregation now reports shot distributions, repeat-fire denominators, timing,
termination counts, paired seed differences, and reproducible bootstrap support.

No 20 Hz versus 27.34375 Hz statistical firing experiment was launched.

## B. Starting state and scope

Starting authority was the supplied prompt, the current worktree, the design plan,
current development notes and behavior specification, the latest Headless Test
Player implementation reports, and
`AI-Logs/Reports/2026-12-15-headless-player-enemy-firing-methodology-investigation-report.md`.

The starting worktree had the same unrelated `.gitignore`, source, report,
untracked AI-Log, screenshot, cursor, and test-result changes described by the
prompt. Those unrelated changes were preserved. No commit or push was created.

## C. Implementation

Changed implementation paths:

- [EnemyActorTelemetry.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Debug/EnemyActorTelemetry.cs)
  - Added passive event kinds for ineligible opportunities, eligible decisions,
    rejected random checks, allocation rejection, and successful firing.
- [EnemyFiringGovernor.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Gameplay/EnemyFiringGovernor.cs)
  - Added a detailed firing-attempt outcome while preserving the existing
    `TryFire` call surface for existing tests and callers.
- [TempestGame.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/TempestGame.cs)
  - Recorded firing outcome stages at existing Tanker, Spiker, and Flipper
    firing boundaries.
  - Added no second firing system and did not reorder existing decisions.
- [HeadlessPlayerMilestone3Tests.cs](/C:/Users/nrnob/source/repos/Tempest/tests/Tempest.Game.Tests/HeadlessPlayerMilestone3Tests.cs)
  - Preserved physical actor and lifetime identity.
  - Added lifetime first-observed tick, end tick, observed exposure, eligible
    opportunity counts, run-boundary and reconstruction censoring fields.
  - Added separate ordinary and Tanker-cargo Flipper origin and identity fields.
  - Added the 20 Hz versus 27.34375 Hz Level 1 cadence-insensitive control test.
  - Added explicit successful-shot versus eligibility accounting coverage.
- [HeadlessPlayerMilestone4Tests.cs](/C:/Users/nrnob/source/repos/Tempest/tests/Tempest.Game.Tests/HeadlessPlayerMilestone4Tests.cs)
  - Added per-run firing summary records:
    0/1/2/3+ shot distribution, repeat-fire statistics, timing lists,
    termination accounting, and physical/eligible actor denominators.
  - Added paired per-seed difference and a deterministic 10,000-resample
    percentile bootstrap summary for repeat-fire percentages.

## D. Measurement definitions

- **Physical actor identity:** one stable reference identity per enemy actor,
  independent of lifetime episode.
- **Lifetime identity:** `{physical actor}-Lifetime-{episode index}`. Spiker
  reserve re-entry creates a new episode for the same physical identity.
- **Ordinary Flipper:** `Flipper-Ordinary-{slot}-{instance}` namespace.
- **Tanker-cargo Flipper:** `Flipper-Cargo-{cargoUnitId}-{instance}` namespace.
- **Eligible firing decision:** the real species firing path passed lifecycle,
  height/depth, holdoff/delay, and state conditions. For Tankers and Spikers
  this occurs only on the shared opportunity pulse and actor check. For
  Flippers this occurs at the independent `UpdateFlipperFiring` path.
- **Successful shot:** exactly one real `EnemyBullet` allocation and insertion.
- **Repeat-fire numerator:** physical actors with at least two successful shots.
- **Fired-then-repeated numerator:** actors with at least one successful shot
  whose physical-actor successful-shot total subsequently exceeds one.
- **Denominators:** explicit physical-actor, eligible-actor, and
  fired-at-least-once counts. Actors with zero verified opportunities are
  retained separately from actors that had eligible opportunities but fired zero.
- **Exposure:** `LifetimeEndTick - FirstObservedTick`, in simulation ticks.
  Actors already present when observation begins use the observation boundary,
  not an invented prior start.
- **Censoring:** player death/reconstruction, run completion, timeout, GameOver,
  and unknown or unsupported termination reasons remain explicit.
- **Statistical unit:** seed. Enemy actors within a seed are clustered
  observations, not independent resamples.
- **Timebase:** ticks are the authoritative unit. The simulation fixed step is
  60 updates per second; no firing-frequency inference was made by multiplying
  elapsed ticks by Hz.

## E. Validation

### Newly executed focused validation

Command:

`dotnet test tests/Tempest.Game.Tests/Tempest.Game.Tests.csproj --filter "FullyQualifiedName~EnemyFiringGovernorTests|FullyQualifiedName~HeadlessPlayerMilestone3Tests|FullyQualifiedName~HeadlessPlayerMilestone4Tests|FullyQualifiedName~HeadlessPlayerMilestone5Tests" --no-restore`

Result: **69 passed, 0 failed, 0 skipped**.

Coverage includes existing firing governors and headless telemetry, the new
shot-distribution/repeat denominator test, lifetime/identity accounting, Level 1
successful-shot totals, and the bounded 20 Hz versus 27.34375 Hz Level 1
cadence-insensitive control.

### Release build

Command:

`dotnet build TempestCSharp.slnx -c Release --no-restore`

Result: **PASS**; 0 warnings, 0 errors.

### Whitespace and diff checks

- `git diff --check`: **PASS**
- No staged changes were created.
- No commit or push was created.

### Full solution suite

Command: `dotnet test TempestCSharp.slnx --no-restore`

Result: **2791 passed, 10 failed, 0 skipped**.

The failures were:

- The known accepted-recording mismatch at Level 3 / ExitZoom:
  first failing checkpoint, Level 3 / ExitZoom; last passing checkpoint,
  Level 3 / Playing.
- 3 Level 15 identity/Fuseball baseline candidates.
- 2 ArcadeFlipper Level 6 admission/firing candidates.
- 2 Level 26 released-cargo reconstruction candidates.
- 1 Level 15 direct fuseball identity/shot candidate.
- 1 Level 15 direct fuseball reconstruction candidate.

The latest prior methodology report already identified the Level 3 / ExitZoom
campaign mismatch as inherited. The Level 6, Level 15, and Level 26 failures
remain candidate/unverified discrepancies rather than newly inferred telemetry
regressions. They were not used to rewrite production behavior or accepted tests.

## F. Telemetry passivity

The existing telemetry-enabled and telemetry-disabled Level 1 and Level 7 passivity
checks in the Headless Player milestone suite remain in the 69-test focused
selection and passed. The production detailed-outcome overload also preserves
the existing Governor call behavior and no existing RNG-consuming branch was
reordered.

## G. Gameplay preservation

No firing probability, holdoff, opportunity scheduler, cargo admission/release,
actor movement, player policy, recording, or accepted Level 1-16 behavior was
changed. The added calls occur after the existing firing decisions or record the
existing return stage without changing bullet allocation.

## H. Remaining limitations

- The cargo-origin implementation is present, but a real bounded Tanker cargo
  replay was not added to the new focused tests and should be validated before
  cargo-specific statistical estimates are accepted.
- The Level 6, Level 15, and Level 26 full-suite failures require separate
  baseline/evidence review before classification as inherited or candidate
  regressions.
- The bootstrap is descriptive and seeded by a fixed resampling seed; it does
  not establish arcade significance and does not replace a paired seed-level
  confidence interval based on a predeclared sufficient sample.
- No firing-frequency recommendation or arcade-fidelity claim follows from the
  bounded validation runs.

## I. Next recommended milestone

Run only a bounded, explicitly predeclared firing-frequency pilot after Neal
reviews this implementation. The Level 1 ordinary-Flipper control and the
Tanker/Spiker response populations should remain separate, with Tanker-released
Flippers reported as a separate cargo cohort.

No statistical experiment was launched in this milestone.

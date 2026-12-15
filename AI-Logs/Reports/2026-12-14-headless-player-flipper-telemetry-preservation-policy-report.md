# Headless Player — Flipper Telemetry and Enemy-Preservation Policy

## 1. Executive status

**COMPLETE FOR CANDIDATE REVIEW**

This candidate adds authoritative Flipper firing-event capture and a
scenario-selected development enemy-preservation policy. It preserves the
existing completion-focused policies and leaves the firing cadence and firing
algorithms unchanged.

## 2. Starting Git state

- Branch: `master`
- HEAD: `282992d4dee502192f92279a7fd30c0eb929cbd2`
- Subject: `Checkpoint enemy-firing candidate before headless-player work`
- Upstream: `origin/master`
- Local tracking: 1 ahead, 0 behind
- Pre-existing tracked edits: `.gitignore`,
  `AI-Logs/Reports/2026-12-14-enemy-firing-pre-headless-player-checkpoint-report.md`,
  and `src/Tempest.Game/TempestGame.cs`
- Pre-existing untracked test, report, prompt, `.cursor/`, screenshot, and
  `TestResults/` material was preserved.

## 3. Firing checkpoint

The gameplay base remains checkpoint
`282992d4dee502192f92279a7fd30c0eb929cbd2`.

The default enemy-firing cadence remains `27.34375 Hz`. No firing probability,
holdoff, capacity, projectile movement, or random-threshold behavior was
changed.

## 4. Exact files changed

- [TempestGame.cs](../../src/Tempest.Game/TempestGame.cs)
  - Added passive Flipper firing-event recording at actual projectile allocation.
  - Added Flipper lifetime-end recording for player shots, Super Zapper,
    rim arrival, player-death/reconstruction interruption, and GameOver.
- [HeadlessLevel1PlayerTests.cs](../../tests/Tempest.Game.Tests/HeadlessLevel1PlayerTests.cs)
  - Added `EnemyPreservationLevel7` scenario selection.
  - Added `EnemyPreservationLevel7Policy`.
  - Added `AdaptivePlayerPolicyFactory`.
- [HeadlessPlayerMilestone3Tests.cs](../../tests/Tempest.Game.Tests/HeadlessPlayerMilestone3Tests.cs)
  - Extended observer run completion and physical identity handling for Flippers.
  - Added Flipper cargo/original identity mapping where the Flipper is active.
- [HeadlessPlayerMilestone5Tests.cs](../../tests/Tempest.Game.Tests/HeadlessPlayerMilestone5Tests.cs)
  - Added preservation-policy, deterministic Level 7 observation, species
    accounting, repeat-fire, and unknown-attribution output coverage.
- [Prompt](../Prompts/2026-12-14-headless-player-flipper-telemetry-preservation-policy-prompt.md)

## 5. Current production Flipper firing path

`UpdateFlipperFiring` is the production Flipper firing path. It:

1. Skips Flippers above height 343.
2. Advances `ShotDelayTicks`.
3. Skips active pivot state.
4. Rolls the shared pressure threshold with `random.Next(0, 256)`.
5. Checks projectile capacity.
6. Allocates `EnemyBullet`.
7. Reloads the Flipper shot delay.
8. Records/plays the fire event/audio.

The existing hook is placed after allocation and reload in this path, so
successful allocation is the only firing-event source. Eligibility, random
consumption, capacity, and reload behavior are untouched.

## 6. Ordinary versus cargo Flipper path

Ordinary and Tanker-released cargo Flippers share `UpdateFlipperFiring`.
The only representation distinction is `Flipper.IsTankerCargo`,
`CargoUnitId`, and `OriginalSlotId`. Cargo Flippers are independently
identified as CargoUnitId where applicable; ordinary Flippers retain their
OriginalSlotId where present.

There is no persistent projectile-ownership field. Historical successful-shot
attribution uses the actual source `Flipper` object at allocation plus the
existing projectile correlation key.

## 7. Authoritative Flipper hook design

`RecordEnemyFired(flipper, bullet)` is called immediately after successful
`EnemyBullet` allocation. The source event retains:

- authoritative source actor object;
- species;
- physical actor instance handled by `AdaptiveActorEventObserver`;
- gameplay/original/cargo identity where available;
- lifetime generation;
- simulation tick;
- lane and height;
- projectile object/key;
- configured firing cadence.

## 8. Behavioral non-change confirmation

Flipper firing behavior was not changed. No firing probability, holdoff,
capacity, speed, movement, pivot, cargo release, lifecycle, collision, or
scoring logic was altered.

## 9. Actor identity and lifetime correlation

The existing `AdaptiveActorEventObserver` physical-instance and lifetime
architecture is reused. Flipper objects receive stable `Flipper-N` physical
actor keys; repeated actor representations receive lifetime generations.
Tanker cargo Flipper identity uses CargoUnitId where applicable, and ordinary
original Flippers use OriginalSlotId where available.

The observer also records Flipper appearances, state changes, rim arrival,
destruction, and run-completion lifetime boundaries.

## 10. Historical successful-shot counting

Only allocation-success events increment shot history. A projectile can later
disappear or be destroyed without removing the historical successful-shot
event. Rejections, capacity failures, pressure rolls, and active projectile
counts do not increment history.

## 11. Unknown attribution

Unknown attribution remains explicit. It is not inferred from proximity, lane,
or height. The preservation run recorded zero unknown-attribution firing events.

## 12. Tanker/Spiker preservation

Existing source-authoritative Tanker and Spiker firing/lifetime telemetry
remains intact. The preservation run separately counted 12 Tanker shots and
27 Spiker shots. No species telemetry was merged or converted into an arcade
percentage.

## 13. Enemy-preservation policy

`EnemyPreservationLevel7Policy` is development/test infrastructure that emits
only ordinary `PlayerInput`. It deliberately leaves climbing below-rim Flippers,
Tankers, and Spikers unengaged.

It does not read telemetry or RNG ledgers, and it cannot access hidden enemy
spawn or future-RNG state. It may move away from immediate enemy bullets or
rim threats and may defensively fire when a rim-level enemy is in the Blaster's
lane.

## 14. Scenario selection

`AdaptiveBehaviorProfile.EnemyPreservationLevel7` is selected in the scenario.
`AdaptivePlayerPolicyFactory` maps it to
`EnemyPreservationLevel7Policy`; the existing Level 1 and Level 7 completion
profiles map to their unchanged policy classes.

## 15. Rim threat and defensive shooting

The policy uses snapshot state to detect bullets at height 300 or higher and
Flipper/Tanker/Spiker rim threats at height 370 or higher. It moves toward a
safe adjacent lane for immediate threats and fires normally only for a
same-lane defensive rim threat when `PlayerShotAvailable` permits.

## 16. Zapper and invincibility conditions

Super Zapper remains Disabled in the primary scenario and the policy never
returns `ZapPressed`. Invincibility was false. No invincibility-assisted run
was used.

## 17. Level 7 observation run

- Seed: `4225`
- Level: `7`
- Tick limit: `12,000`
- Policy/method: `EnemyPreservationLevel7`
- Mortality: normal
- Super Zapper: disabled
- Invincibility: false
- Firing cadence: `27.34375 Hz`
- Outcome: `GameOver`
- Ticks executed: `2061`
- Lives: `0`
- Player deaths: `3`
- Score: `901`
- Flipper physical actors observed: `11`
- Tanker physical actors observed: `11`
- Spiker physical actors observed: `12`
- Successful Flipper shots: `0`
- Successful Tanker shots: `12`
- Successful Spiker shots: `27`
- Repeat-Fire: `0` Flippers, `1` Tanker lifetime, `10` Spiker lifetimes
- Unknown-attribution shots: `0`
- Termination categories: `DestroyedByPlayerShot:6`,
  `GameOver:7`, `NaturalCargoRelease:7`,
  `PlayerDeathReconstructionInterrupted:14`,
  `ReturnedToReserve:10`

The zero-Flipper-shot result is a small-sample observation, not a firing-defect
classification.

## 18. Deterministic repeat

Two fresh seed-4225 runs matched outcome, tick count, lives, deaths, score,
ordered firing events, actor keys, per-species counts, and lifetime output.

## 19. Telemetry passivity

The existing passivity probe passed. Telemetry-enabled and telemetry-disabled
runs matched random-call counts and sampled gameplay frames. No narrow Flipper
hook added a random call or changed allocation, holdoff, movement, collision,
score, or completion/death state.

## 20. Focused Flipper firing-attribution tests

Passing focused coverage includes existing Flipper successful-fire correlation,
repeatable actor identity, projectile disappearance, and deterministic
Level 1 firing. The preservation scenario also ran repeatably and recorded
Tanker/Spiker/Flipper actor histories.

## 21. Tanker/Spiker regressions

Existing Tanker/Spiker attribution and capacity-rejection tests remain in the
Milestone 5 test suite. The final Milestone 2-5 filter passed 48 tests.

## 22. Milestone 2-5 regressions

**PASS**: 48 tests covering `HeadlessPlayerMilestone3Tests`,
`HeadlessPlayerMilestone4Tests`, `HeadlessPlayerMilestone5Tests`, and
`HeadlessLevel1PlayerTests`.

## 23. Relevant production firing regressions

A bounded combined run covering `ArcadeFlipperFiringTests` passed 54 of 56 tests
and retained two pre-existing Level 6 failures:

- `DirectLevel6DiagnosticUsesLevel6AdmissionAndReplaysLevel6`
- `NaturalLevel6UsesLevelSixAdmissionAndFiringConfiguration`

Those failures were not investigated or modified in this milestone. The
protected campaign profile was not run or modified.

## 24. Release build

**PASS**: non-incremental Release build of `TempestCSharp.slnx` completed with
0 warnings and 0 errors.

## 25. git diff --check

**PASS**: no whitespace errors.

## 26. Known limitations

- This seed did not produce an observed Flipper shot.
- The run is not an authoritative arcade repeat-fire percentage.
- No large randomized firing sample was run.
- Cargo identity mapping is source-backed but the shared test record remains
  workload-oriented rather than a complete enemy ledger redesign.
- No campaign-profile pass was established.

## 27. Explicitly deferred

- Firing-cadence calibration
- 20 Hz versus 27.34375 Hz experiment
- Large randomized firing study
- Deliberate-death policy
- Expert/Emergency Zapper
- Pulsar/Fuseball strategies
- Whole-campaign player
- Visible adaptive play
- Machine learning

## 28. Recommended next milestone

Create a fixed-seed longer Level 1 or mixed Level 7 observation sample that
naturalistically captures Flipper repeat-fire behavior and compares production
actor histories, but do not tune firing probabilities or cadence. Resolve the
known Level 6 and campaign-profile divergences only through separately
authorized milestones.

## 29. Explicit confirmations

- No interactive game launched.
- No gameplay recording modified.
- No firing behavior changed.
- No firing default changed.
- No commit made.
- No push made.

Completion token: `TEMPEST-END-HEADLESS-PLAYER-FLIPPER-TELEMETRY-PRESERVATION-POLICY`

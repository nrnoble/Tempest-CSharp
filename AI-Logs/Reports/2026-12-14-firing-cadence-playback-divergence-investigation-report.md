# Firing Cadence and Playback-Divergence Investigation

Date: 2026-12-14  
Disposition: **INVESTIGATION COMPLETE — NO PRODUCTION CORRECTION MADE**

## Executive conclusion

The first observable deterministic divergence is established at **recording
boundary 1989, Level 3 / Playing**. The current candidate creates a Tanker
projectile on its first eligible post-movement update (original slot 0, lane 1,
height 11.75). The committed baseline has no enemy bullet at that boundary.
All captured playback-summary fields match through boundary 1988; at boundary
1989, `EnemyBulletCount` first differs (candidate 1, baseline 0).

This same firing path explains why three Tanker shots are structurally
possible. A production Tanker is tested every active 60-Hz simulation update;
after a successful shot, its configured holdoff counts down in host updates.
Once ready, a pressure rejection does not reload the delay, so an eligible
actor retries on each later host update. In the Level 3 replay, Tanker slot 0
fires at boundaries 1989, 2069, and 2144. The shared capacity limits
simultaneous projectiles, not an actor's lifetime shot count.

The first shot also consumes the game's shared random stream. The next
observable state changes follow soon after: at boundary 2015 the candidate has
more active Eggs and Flippers, and fewer player shots, than baseline; at 2018
score differs. This is a credible causal path from the new firing decision
into later deterministic wave selection and outcomes. By boundary 2643,
baseline is at the accepted Level 3 `ExitZoom` checkpoint; candidate is still
`Playing` with live enemies/projectiles.
The user's observation that visible playback is very broken by Level 4 is
consistent with this earlier Level 3 divergence; Level 4 Spikers are not the
first cause.

The current host firing opportunity cadence is **60 simulation updates per
nominal second**, whereas ROM firing is evaluated once per `state_04` pass.
The ROM main-loop gate gives a nominal target of at most about 27.34 passes/s,
not a runtime-measured rate. Thus the current C# evaluates eligible ready
actors more often than the nominal ROM cadence, and maps raw holdoff counts
directly to host ticks. The exact MAME `state_04` elapsed cadence and the
correct numeric conversion remain **UNRESOLVED**. The evidence supports
investigating the opportunity/timebase translation, not adding a Tanker shot
limit or tuning projectile speed.

The complete 9-test non-profile failure subset passes at committed HEAD and
fails in the current worktree. Most failures are candidate-sensitive seeded
scenarios or firing expectations; the exact lethal event in the Level 200
soak remains untraced. No test expectation was edited.

## Starting state, authority, and scope

- Branch `master`, HEAD `b513df6eddf85a5df3085ae9fda4f03277ac5b26`,
  upstream `origin/master`; index was clean.
- The worktree was already substantially modified and contained untracked
  implementation, test, AI-Log, `.cursor/`, screenshot, and test-result
  material. These were preserved. The initial status is recorded in the
  conversation and was not normalized or cleaned.
- Investigation-only. No production or permanent test edits, no test
  expectation changes, no recording/profile edits, and no stage, commit, or
  push.
- Authority used: current worktree, the two 2026-12-14 firing reports, prior
  cadence reconciliation, current campaign-profile contract, and the local
  disassembly at [`Tempest Rom Source code.md`](../../Reference/arcade/Tempest%20Rom%20Source%20code.md).
  No Internet disassembly or ROM binary was used.
- Neal's supplied observations are classified **ARCADE-OBSERVED**. They are
  not used to invent hidden arcade probabilities.

## A. First deterministic playback divergence

The accepted contract is
[`CampaignProfileTests`](../../tests/Tempest.Game.Tests/CampaignProfileTests.cs);
its Level 3 checkpoints are boundary 1949 (`Playing`) and boundary 2643
(`ExitZoom`). The accepted profile data remains
[`lvl1-16-profile.json`](../../tests/Tempest.Game.Tests/TestData/lvl1-16-profile.json).

To find an earlier difference, the same accepted input recording was replayed
in the current candidate and in a temporary isolated worktree at the committed
HEAD. Compact `GameplayStateSummary` values were compared for boundaries
0-2643. The first mismatch was:

| Boundary | Candidate | Committed baseline |
|---:|---|---|
| 1988 | summaries match | summaries match |
| 1989 | `EnemyBulletCount = 1` | `EnemyBulletCount = 0` |

At candidate boundary 1989, the new projectile matches Tanker original slot 0:
lane 1, height 11.75, active count 1 after allocation. At this zero-shot
pressure, threshold `$00` accepts every 8-bit draw, although the candidate
still consumes a `Random.Next(0, 256)` value.

Baseline's first observed Tanker projectile is at boundary 2081 (slot 3).
Candidate slot 0 fires again at 2069 and 2144, giving that one candidate
Tanker three shots. Actor IDs after the first random-stream difference are not
a same-actor A/B comparison.

Subsequent summary divergence:

- Boundary 2015: candidate has more active Eggs and Flippers, and fewer player
  shots, than baseline.
- Boundary 2018: candidate score is 25 higher. A candidate bullet recorded
  earlier is absent by then; the score change is consistent with a player-shot
  interception, but the temporary trace did not instrument the exact collision
  callback.
- Boundary 2023: candidate and baseline differ in Tanker/cargo representation.
- Boundary 2224: candidate enters `PlayerDying`; at 2284 it resumes with 19
  lives while baseline retains 20. The trace does not establish which
  collision caused this death.
- Boundary 2643: candidate is still `Playing` with live enemies/projectiles.
  Baseline is in `ExitZoom`.

The new shot is the first changed public gameplay state. The candidate also
consumes the shared deterministic RNG for this zero-pressure firing decision;
the corresponding baseline path created no projectile at that point. Current
Egg/type selection also uses that shared RNG, so the extra draw plausibly
changes later hatching/type/lane choices as well as creating a projectile.
The boundary-2015 state confirms the replay is already following a different
branch. The downstream life loss is observed, but its immediate collision
source is **UNRESOLVED** and is not attributed solely to an enemy bullet.

**Classification:** first projectile and subsequent state divergence are
**CURRENT C# FACT**; the firing semantics and pressure table are **ROM-BACKED**;
the host-height and host-tick mappings are **PROJECT TRANSLATION**. The
recording mismatch is a deterministic consequence of changed firing behavior,
not evidence that the accepted recording should be rewritten.

## B. Current Tanker firing path and opportunity count

Current code is in
[`EnemyFiringGovernor`](../../src/Tempest.Game/Gameplay/EnemyFiringGovernor.cs)
and [`TempestGame.UpdateTankers`](../../src/Tempest.Game/TempestGame.cs:3637).
During the active gameplay branch, each Tanker is moved and then the production
path calls the governor once in that same `RunOneStep`. A Tanker is lifecycle
eligible while `Climbing` and below its legacy 380 ceiling; the governor
further requires positive height and height at most 343. This cutoff is the
current **PROJECT TRANSLATION** of ROM along `$30`.

The old production `BulletTimer`/ammunition values are still initialized, but
the production path calls `UpdateForDevelopment(null, ...)`, so its legacy
firing branch returns before decrementing the legacy timer. Production firing
instead uses `Tanker.ShotDelayTicks`. On successful allocation the governor
reloads it from `FlipperShotHoldoffTicks`; it does not decrement the legacy
timer or consume legacy ammunition.

`AdvanceShotDelay` is invoked once per eligible governor call. A reload of 74
means 74 eligible calls decrement 74 to 0 and the next call is ready (75
updates from success); raw Level 14 holdoff 41 similarly allows the next
attempt on the 42nd subsequent eligible call. The values are integer C# host
simulation updates, not measured milliseconds or Atari passes. Example current
values: Level 3 holdoff 74/capacity 2; Level 14 holdoff 41/capacity 2.

For each ready call, current threshold acceptance is:

| Active enemy bullets | Threshold | Accepted values / chance |
|---:|---:|---:|
| 0 | `$00` | 256/256 = 100% |
| 1 | `$E0` | 32/256 = 12.5% |
| 2 | `$F0` | 16/256 = 6.25% |
| 3 | `$FA` | 6/256 = 2.34375% |
| 4+ | `$FF` | 1/256 = 0.390625% |

`Random.Next(0, 256)` supplies values 0-255 and the candidate accepts values
at least the threshold. A pressure rejection does not reload `ShotDelayTicks`;
the actor is ready to try again next eligible host update. Capacity is checked
before the random draw in the current governor. At full capacity, the actor
stays ready and consumes no random value; once a slot opens it can roll on the
next call.

With one active bullet and capacity available, the current independent-roll
model gives an expected 8 ready evaluations per success; 8 evaluations have
`1 - (7/8)^8 = 65.6%` chance of at least one success. The candidate makes
those evaluations at nominal 60 Hz, about 0.133 s per 8 evaluations. At the
ROM's nominal gate target, 8 passes would be about 0.293 s. This is a bounded
current-code calculation, not an arcade probability measurement; active count,
capacity, and RNG sequence change during a real wave.

A Tanker climbing from height 10 at 1.75 units/update reaches the 343 firing
cutoff after about 190 host updates. A 74-tick holdoff permits first/second/
third ready points within that window; the playback trace observes all three
for slot 0 at boundaries 1989, 2069, and 2144. With holdoff 41, as many as
five nominal cooldown-ready points fit before the cutoff, although shared
capacity and pressure can defer or reject some. Default-speed projectiles move
3 units/update through a 400-depth level and remain active for about 130
updates unless destroyed. Capacity limits simultaneous shots (2 at Levels 3
and 14), not total shots over a Tanker's life.

**Conclusion:** the observed three-shot Tanker is an understandable result of
the current no-ammunition-limit governor plus its host tick opportunities. It
does not establish an arcade three-shot behavior; Neal's observation that
individual arcade enemies were not seen firing more than twice is
**ARCADE-OBSERVED**. The ROM has no traced per-Tanker ammunition limit, so
adding one is not supported by the current ROM evidence.

## C. Current Spiker firing path

`RunOneStep` updates Spikers, then Flipper firing, then production Spiker
firing. The production hook is
[`UpdateProductionSpikerFiring`](../../src/Tempest.Game/TempestGame.cs:502)
and returns unless the level uses the production ledger and mixed
Flipper/Tanker/Spiker composition. Each active Spiker is offered once per
active simulation update after movement. It is eligible in `Building` or
`Retreating` state when height is positive and at most 343. `Initializing` and
`ReturnedToReserve` are not eligible.

The legacy growth/retreat transition shot is disabled for production-ledger
Spikers. The new shared path does not require `Growth > 100` or a retreat
transition; an eligible Spiker can fire, reload its own `ShotDelayTicks`, and
retry after pressure rejection on subsequent updates. The per-Spiker holdoff
currently equals that configuration's Flipper holdoff. It shares the same
enemy-bullet list, pressure count, capacity, movement speed, and random source
as Tanker/Flipper shots. The focused production test proves repeated firing
without the growth/retreat transition; the candidate's new observed Spiker
firing is therefore expected from this change.

ROM `$9b05` gives Spikers the common `$40` shooter flag and `enm_shoot`
processes them through the same recharge/pressure/slot path. However, the ROM
also checks `$0283 & $80`; the current C# Build/Retreating predicate does not
model that bit explicitly. Exact Spiker lifecycle suppression mapping remains
**UNRESOLVED**, so the host predicate is a **PROJECT TRANSLATION**, not a
ROM-exact eligibility claim.

## D. C# versus Atari cadence and pressure semantics

**ROM-BACKED:** normal `state_04` calls enemy movement, `move_shots`, then
`enm_shoot` once per state pass at `$9717-$971d`. `enm_shoot` tests occupied
depth and `$40`, decrements the per-slot `shot_delay`, rejects a nonnegative
decrement, restores an expired delay to zero, checks `$0283 & $80`, consumes
the random threshold, then searches the shared shot slots. Successful
allocation reloads `shot_delay` from `shot_holdoff`; random rejection or no
free slot does not reload it. ROM source locations: `$a2a6-$a303`, threshold
table `$a304-$a308`.

The ROM main loop polls `$53 >= 9`, clears `$53`, and dispatches one game-state
pass. The IRQ handler increments `$53`. MAME-source reconciliation records
246.09375 serviced IRQ/s and a nominal `246.09375 / 9 = 27.34375` pass/s
(36.57 ms/pass). Counter clearing, CPU work, and IRQ deferral mean the actual
effective `state_04` rate is **not runtime-verified** and may be lower. The
60-Hz vector refresh is not the gameplay scheduler. No MAME runtime or
debugger was used in this task.

**CURRENT C# FACT:** the simulation step is `1/60` second; Tanker and Spiker
governors are called once in the active gameplay `RunOneStep` path. Once an
actor is ready, current random checks can occur on every eligible host update.
The pressure thresholds match the ROM's accepted 8-bit values per check, but
the random source is .NET `Random`, not the POKEY stream.

**PROJECT TRANSLATION / TIMING RESULT:** raw holdoff values count host updates.
For raw Level 14 value 41, the next C# opportunity is on the 42nd subsequent
eligible host update (nominally 0.7 s); the same ROM countdown is on the 42nd
subsequent `state_04` pass (about 1.54 s only at the nominal 27.34-Hz gate
target). The static cadence comparison is materially different; the exact
arcade wall-time ratio is still **UNRESOLVED**. This does not justify changing
the global 60-Hz simulation.

One additional ROM-order discrepancy is established: the ROM performs its
random threshold test before searching for a free projectile slot; the current
governor checks capacity before drawing randomness. Both leave the actor
unreloaded when no slot exists, but they consume different random streams
under saturation. This can affect deterministic replay and downstream random
selection; it does not itself permit a projectile through full capacity.

## E. Projectile population and playback relationship

The first Tanker shot is simultaneously the first captured projectile-count
divergence and a new draw from the shared game RNG. The temporary trace then
shows a candidate projectile disappearing between boundaries 2015 and 2018
while score increases by 25 and player-shot count drops by one. At expected
frame 2643, baseline has entered `ExitZoom` while the candidate is still
`Playing` with live enemies/projectiles.

Thus increased projectile opportunities and playback breakage share the
**firing decision/RNG stream** as a causal origin. The exact cause of the
boundary-2224 player death and every later score/identity difference is not
fully isolated. Simultaneous projectile count remains capped by the active
level configuration; more lifetime firing events do not imply an unlimited
simultaneous population. Neal's observed four projectiles from a Tanker and
Spiker in one lane is not, by itself, evidence that either individual fired
four times.

## F. Other nine reported test failures

The exact nine-test subset was rerun in the candidate and then against
committed HEAD in the isolated comparison worktree: **candidate FAIL 9/9;
baseline PASS 9/9**. This establishes dependence on the aggregate current
worktree delta, not a clean isolation from every pre-existing modification.
The source paths and deterministic failing assertions support these
classifications:

| Test(s) | Current failure | Classification |
|---|---|---|
| `Level15TubeCandidateTests.DirectFuseballShotResolvesItsOriginalIdentity` | Fixed-seed Fuseball setup/state assertion fails | **A/B, likely candidate-dependent.** The test couples Level 15's exact seeded actor setup to the shared random stream. New Tanker/Spiker firing changes that stream; the exact per-test draw causing the failure was not isolated. |
| `Level15FuseballPolicyTests.LevelFifteenBaselineSelectsFuseballAndKeepsItNonterminalWhileSupplyRemains` | Fixed-seed Fuseball selection/checkpoint fails | **A/B, likely candidate-dependent.** The fixture asserts a particular seed-to-type/admission outcome. Candidate firing changes random draws before the checkpoint; do not infer an identity-ledger defect from this assertion alone. |
| `Level15TubeCandidateTests.DirectFuseballReconstructsAsTheSameGenericOriginalAfterDeath` | Fixed-seed Fuseball identity/setup assertion fails | **A/B, likely candidate-dependent.** The exact selected actor state differs before the explicit reconstruction assertions. |
| `Level15TubeCandidateTests.SeededDirectStartCandidateWaveConservesEveryIdentityBeyondStartup` | Fixed-seed Egg identity checkpoint fails after 126 updates | **A/B, likely candidate-dependent.** This is the same seeded setup sensitivity; the test does not reach its later conservation loop. |
| `Level15TubeCandidateTests.DirectFuseballZapResolvesItsOriginalIdentity` | Fixed-seed Fuseball identity/setup assertion fails | **A/B, likely candidate-dependent.** Same fixed-seed identity-selection sensitivity. |
| `Level200PulsarDiagnosticTests.RepeatedPlayerDeathReconstructionKeepsMixedLevel17IdentityThroughProductionAdmission` | `game.State == Playing` is false after the 600-update soak | **A, probable firing consequence; exact event unresolved.** The diagnostic uses mixed Level 17 composition and permits Tankers. The assertion is a survival/state expectation, not the identity assertion; the exact lethal event was not traced. |
| `Level26ProductionTests.ReleasedCargoReconstructsAsGenericObligationsAfterProductionPlayerDeath(false/true)` | Tanker original is `Egg`, not expected `Escaped`, before the test's planned death | **A, probable firing consequence; exact hit unresolved.** The production Tanker now receives the shared firing path during the 1000-update escape interval; an earlier projectile/death/reconstruction is consistent with the state. Both parameter cases fail at the same assertion. |
| `Level7ProductionTests.DirectLevel7DiagnosticUsesProductionConfigurationFiringAndFreshReplay` | Expected empty enemy bullets; candidate contains a bullet at lane 0, height 11.75 | **B, directly explained.** The test's scripted random accepts governor checks, while the requested candidate behavior intentionally enables production Tanker/Spiker firing. Preserve the test for later disposition; do not weaken it here. |

Here, **A** means a likely deterministic consequence of the current firing
candidate; **B** means a test's fixed-seed/no-projectile assumption requires
later disposition. A/B marks that both apply: firing plausibly changes the
fixture, and the fixture may need a more isolated random source or explicit
firing setup while retaining its real invariant assertions. No separate
unrelated production regression is established by this bounded review. The
Level 200 and Level 26 immediate causes remain unresolved; do not modify their
tests or production identity/lifecycle behavior as part of this firing
investigation.

## G. Recommended smallest production correction (not implemented)

The evidence points first to the **firing opportunity/timebase layer**, not to
projectile speed, movement speed, a global simulation-rate change, or a
Tanker-only lifetime cap. Keep the shared pressure/slot model, but a follow-up
should ensure that a ready actor is evaluated at an explicit
arcade-pass-equivalent cadence and that `shot_delay` advances only on those
opportunities. Do not choose a numeric conversion from this report alone:
actual MAME `$53`/`state_04` counts remain unavailable, and Neal's manual
acceptance is required for timing changes.

Separately, align random-versus-capacity evaluation order with the ROM if
confirmed during implementation planning; this is supported by disassembly
and affects deterministic random-stream compatibility, but is not by itself
the excessive-shot-rate fix. Do not add a per-Tanker shot limit: none was
found in the traced ROM path.

## H. Validation, manual testing, and protected recording

- **FAIL, current candidate:** focused
  `CampaignProfileTests.AcceptedRecordingMatchesEveryCheckpointAndFinalTelemetry`
  — Level 3 / `ExitZoom`, missing expected frame 2643; last passing checkpoint
  Level 3 / `Playing`.
- **PASS, diagnostic:** current and committed-baseline traces each replayed
  boundaries 0-2643; first summary difference was boundary 1989 as described.
- **FAIL, current candidate:** exact nine-test subset, 9 failed.  
  **PASS, committed baseline:** same nine-test subset, 9 passed.
- **PASS:** `EnemyFiringGovernorTests`, 16 passed, 0 failed.
- The temporary diagnostic probe initially failed to compile because of
  probe-only namespace/API references; after correction, the bounded candidate
  and baseline traces completed. No production source was changed to support
  the probe.
- The previously reported full-suite result (2727 passed / 10 failed) was not
  rerun; this investigation intentionally did not repeat an unbounded
  campaign/full-suite validation.
- `TEMP/GameplayRecordings/lvl1-16.json` was read for deterministic playback
  and **was not regenerated, edited, copied, or overwritten**.
- No interactive game or manual testing was performed by the agent; manual
  gameplay acceptance remains pending.

## I. Files, temporary artifacts, and Git disposition

Only the required paired AI-Log records remain task-created:

- Prompt: [`2026-12-14-firing-cadence-playback-divergence-investigation-prompt.md`](../Prompts/2026-12-14-firing-cadence-playback-divergence-investigation-prompt.md)
- Report: this file.

A temporary test probe, two bounded JSONL traces in session storage, and an
isolated committed-HEAD worktree were created for the comparison. The probe,
trace files, and worktree were removed after use. The baseline worktree was
clean before removal. No temporary source instrumentation remains in the
project.

Final `git status --short --branch` remains `## master...origin/master`.
Branch/HEAD/upstream are `master` /
`b513df6eddf85a5df3085ae9fda4f03277ac5b26` / `origin/master`. The 15 tracked
paths already modified at entry and all pre-existing untracked project/user
material remain preserved. The only task-added repository paths are this
prompt and report; no source or permanent test change remains. Index is clean,
no commit or push occurred, and `git worktree list` contains only the original
repository worktree.

## Established versus unresolved

**Established:** first public playback divergence at boundary 1989; Tanker
slot 0 fired three times during the Level 3 candidate replay; per-tick C#
governor invocation and no-reload retry behavior; shared projectile capacity
and threshold calculations; ROM `state_04`/`enm_shoot` ordering and countdown;
nominal ROM gate arithmetic; nine-test baseline comparison.

**Unresolved:** actual MAME `state_04` runtime rate; exact numeric ROM-to-host
holdoff conversion; exact `$0283/$80` Spiker suppression mapping; direct cause
of the boundary-2224 death; precise causal sub-event for the Level 200/26
failures; whether every downstream Level 3 playback change is due to the
projectile itself or to the shared random-stream shift. No correction was
implemented.

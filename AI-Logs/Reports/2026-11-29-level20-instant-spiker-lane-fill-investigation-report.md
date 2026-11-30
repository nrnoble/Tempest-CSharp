# Level 20 Instant-Spiker Lane-Fill Read-Only Investigation

Date: 2026-11-29

Status: **READY FOR BOUNDED LEVEL 20 INSTANT-SPIKER CORRECTION**

## 1. Executive summary

The alternate authorized recording
`TEMP\GameplayRecordings\Tests\lvl-20-instantSpikers.json` loads and deterministically
reaches ticks 340-400. It is a direct Level 20, seed `328327373`, recording with
1,529 frames.

The defect begins at tick 356. Slot 1, a Building Spiker in lane 13 at tick 355,
clamps at the Level 20 `$F2` near-rim height and enters the lane-hop path: it
moves to lane 3, resets to the `$F0` return height `396.190491`, and lane 13's
persistent Spike tip is recorded at `396.000000`.

The actor does not jump outside the configured `1.5f` movement increment. The
defect instead comes from Level 20's repeated near-rim lane-hop and persistent
Spike-tip growth: slot 1 selects a sequence of shortest lanes and leaves several
lanes near height `396.000000` within this window.

The bounded window ends when slot 1 disappears after the lane-10 hop: no slot 1
actor exists at tick 378 through tick 383. A replacement slot 10 starts Building
normally in lane 4 at tick 384. This is a **SIMULATION-STATE DEFECT**. No
rendering defect is indicated by the reproduced state.

## 2. Prompt preflight

- The complete substantive prompt was read before project or repository action.
- Exactly one valid standalone completion token was found:
  `TEMPEST-END-LEVEL20-INSTANT-SPIKER-LANE-FILL-INVESTIGATION-COMPLETE`.
- This task is read-only.
- Level 20 is the only candidate scope.
- Levels 1-19 remain frozen.
- Level 21+ remains unsupported.
- The original prompt named `llvl-20-instantSpikers.json`; Neal then explicitly
  authorized trying the discovered single-`l` recording
  `lvl-20-instantSpikers.json`.
- Only the alternate named recording was inspected for this follow-up.
- Primary window 356-384 and bounded context 340-400 were preserved.
- No commit or push is authorized.
- Rejected global lifecycle work remains rejected.

## 3. Starting Git/worktree state

- Branch: `master`
- Tracking: `origin/master`
- Ahead/behind: `0/0`
- Existing tracked modifications were present across campaign, presentation,
  Level 20, and test files.
- Existing untracked prompts, reports, Level 20 source/tests, and protected
  reference material were present.
- Protected TEMP recordings, UserData, Videos, screenshots, ROM/reference
  material, and private scratchpad material were preserved.

## 4. Current checkpoint

The current Level 20 narrow implementation remains:
- `SpikerLifecyclePolicy.RomNearRim`
- named `$20/$F0/$F1/$F2` mapping
- deterministic shortest-lane selection
- host Spiker speed `1.5f`
- host enemy projectile speed `3.0f`
- earlier-level `ExistingAccepted` policy.

## 5. Manual defect evidence

Neal reports:
- normal before tick 356;
- Spikers appear to fill their lanes to the rim from ticks 356-384;
- normal behavior after tick 384.

MAME/arcade equivalence for this event remains unclaimed. The reproduced C#
defect is deterministic in `lvl-20-instantSpikers.json`.

## 6. Recording metadata/startup

From `TEMP\GameplayRecordings\Tests\lvl-20-instantSpikers.json`:
- Format: `tempest-gameplay-input`
- Version: 2
- Scenario: `production`
- Starting displayed level: 20
- Starting lives: 3
- Rim-speed multiplier: 1
- Random seed: `328327373`
- Duration: 1,529 ticks
- Level 7 override: none
- Level 9 override: none
- Diagnostic override: no active override identified.

## 7. Deterministic reproduction

PASS:
- headless boundary 340: `RequestedBoundaryReached`, tick 340
- headless boundary 400: `RequestedBoundaryReached`, tick 400
- external bounded observer reconstructed the same session and reproduced the
  tick 356 transition and tick 378/384 replacement sequence.
- recording parse and startup remained deterministic.

## 8. Authorized tick window

Observed sequence:
- tick 355: slot 1 remains lane 13, height `399.000000`, Building
- tick 356: first lane-hop transition, lane 13 -> lane 3
- tick 356-377: slot 1 repeatedly reaches near-rim and visits lanes
- tick 378: slot 1 no longer exists
- ticks 379-383: no slot 1 actor; slot inventory is empty
- tick 384: slot 10 begins lane 4 at height `0.000000`
- tick 385+: slot 10 climbs normally.

## 9. Active Spiker inventory

### Relevant observed actors

| Tick | Slot | Lane | Height | State | Growth |
|---|---:|---:|---:|---|---:|
| 355 | 1 | 13 | 399.000000 | Building | 370.500000 |
| 356 | 1 | 3 | 396.190491 | Building | 0 |
| 359 | 1 | 5 | 396.190491 | Building | 0 |
| 362 | 1 | 6 | 396.190491 | Building | 0 |
| 365 | 1 | 11 | 396.190491 | Building | 0 |
| 368 | 1 | 2 | 396.190491 | Building | 0 |
| 371 | 1 | 8 | 396.190491 | Building | 0 |
| 374 | 1 | 9 | 396.190491 | Building | 0 |
| 377 | 1 | 10 | 396.190491 | Building | 0 |
| 378-383 | none | - | - | - | - |
| 384 | 10 | 4 | 0 | Building | 0 |
| 385 | 10 | 4 | 1.500000 | Building | 0 |

## 10. Actor versus lane-state distinction

Actor state:
- `Spiker.Height` remains separate from persistent `Spike.Height`.
- slot 1 rises and falls only by its configured `1.5f` movement plus the
  mapping's hop-return assignment.
- no unexplained per-tick actor displacement was observed.

Lane state:
- persistent tips change as the actor crosses lanes.
- lane 13 tip reaches `396.000000` at tick 356.
- lanes 3,5,6,11,2,8,9 become persistent near-rim tips over the next cycles.

## 11. Last correct state

The last sampled correct state is tick 355:
- slot 1 in lane 13
- height `399.000000`
- Building
- normal `1.5f` increase
- lane 13 tip `395.000000`.

## 12. First incorrect tick

**Tick 356** is the first measured divergence.

At that tick:
- slot 1 changes lane 13 -> lane 3;
- height becomes `396.190491`;
- `Growth` becomes `0`;
- lane 13's persistent Spike tip becomes `396.000000`.

This is earlier than any later lane-select sequence and is the first
near-rim/lane-hop transition in the authorized window.

## 13. First incorrect transition

The responsible source path is `Spiker.Update` in
`SpikerLifecyclePolicy.RomNearRim`:
1. actor height reaches or exceeds the `$F2`/400 clamp;
2. current lane Spike is assigned `Height - 4`, producing `396`;
3. `SelectShortestAcceptableLane` selects a destination lane;
4. actor is moved to the selected lane;
5. actor height is assigned `ReturnHeight`, `396.190491`;
6. `Growth` is reset.

In source:
- [Spiker.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Gameplay/Spiker.cs):60-96
- [Level20RomEnvelopeMapper.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Levels/Level20RomEnvelopeMapper.cs):40-55

## 14. Actor-height analysis

PASS, bounded:
- tick 353: 396
- tick 354: 397.5
- tick 355: 399
- tick 356: 396.190491 after lane-hop assignment
- subsequent near-rim ticks: 397.690491, 399.190491, then return 396.190491.

The actor's normal active climb remains `+1.5f`; actor resets occur in the
lifecycle transition, not by an actor speed overflow or a `4`-unit data jump.
Actor movement is therefore **not independently responsible**.

## 15. Persistent Spike-tip analysis

Persistent lane tips trace as follows:
- lane 13: 392 at tick353; 393.5 tick354; 395 tick355; 396 tick356.
- lane 3: 393.690491 tick357; 395.190491 tick358; 396 tick359.
- lane 5: reaches 396 at tick362.
- lane 6: reaches 396 at tick365.
- lane 11: reaches 396 at tick368.
- lane 2: reaches 396 at tick371.
- lane 8: reaches 396 at tick374.
- lane 9: reaches 396 at tick377.

The lane state is therefore wrong in the sense that it receives repeated
near-rim tip assignments through the Level 20 hop path. A large actor-position
value is not copied directly into every destination Spike at one tick; however,
the persistent tips reach 396 through the repeated same-tick near-rim lifecycle.

## 16. Lane-selection analysis

Observed selected destinations:
- 13 -> 3
- 3 -> 5
- 5 -> 6
- 6 -> 11
- 11 -> 2
- 2 -> 8
- 8 -> 9
- 9 -> 10

The selection helper uses persistent lane tips and returns a deterministic
shortest lane. Missing lanes seed from a host fallback. The exact defect window
shows repeated valid selection calls changing actor lanes about every three ticks.

## 17. One/two-Spiker interaction

The reproduced window shows only slot 1 during the abnormal cycle. No two-Spiker
same-window write was observed. It is not responsible for this named defect.

## 18. Coordinate-domain audit

Verified mapping:
- `$20` deep/reversal = `0`
- `$F0` hop/return = `396.190476f` (observed `396.190491f` after float evaluation)
- `$F1` zero-lane seed = `398.095245f`
- `$F2` near-rim = `400`
- Level depth = `400`.

Trace:
`ROM $F2 -> NearRimHeight(400) -> clamp 400 -> current Spike Height = 396 ->
lane selection -> ROM $F0 -> ReturnHeight(396.190476)`

The mapper supplies bounded valid values, but the lifecycle repeats the return
and tip-growth sequence. The next narrow correction should test whether a
destination lane should seed/grow differently and whether repeated hop cadence
is accepted.

## 19. Simulation/rendering classification

## SIMULATION-STATE DEFECT

The stored persistent Spike heights and actor lane transitions become incorrect
or defect-causing in the reproduced window. Actor and Spike-tip state remain
separate in source, and the renderer directly projects the stored Spike tip and
stored actor height:
- [VectorRenderer.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Rendering/VectorRenderer.cs):1269-1293

No reproduction evidence indicates a projection or submitted-geometry error.

## 20. Defect-duration explanation

Ticks 356-377:
- slot 1 crosses near-rim repeatedly and cycles to successive shortest lanes.

Tick 378:
- slot 1 disappears. A lane shot/reconstruction sequence has ended its abnormal
  active lifecycle; no actor remains through tick 383.

Tick 384:
- slot 10 begins normally in lane 4 at height zero.

Ticks 385+:
- slot 10 climbs in one lane by `1.5f` without near-rim hopping, matching normal
  behavior.

This proven actor-lifecycle replacement explains the bounded defect interval.

## 21. Frozen-level assessment

- Level 20: `RomNearRim`, candidate and implicated.
- Levels 1-19: `ExistingAccepted`, default and not implicated.
- Level 21+: unsupported and untouched.

## 22. Previous-fix preservation

Preserved:
- Level 20 speed `1.5f`
- enemy projectile `3.0f`
- ordinary Flipper selection correction
- narrow opt-in lifecycle
- Levels 1-19 behavior
- rejected global lifecycle rollback.

## 23. Current test gap

The tests verify near-rim reach and lane selection but do not prove:
- per-tick maximum Spike-tip increase;
- exact persistent lane-tip state after each hop;
- bounded hop cadence;
- exact actor destruction/re-entry window;
- recording ticks 340-400;
- no sequential lane fill in this scenario.

## 24. Proposed regression oracle

A permanent future test should assert:
1. actor displacement never exceeds `1.5f` except named lifecycle return assignment;
2. persistent Spike-tip increase per update is bounded;
3. near-rim hop does not set destination tips directly to near-rim;
4. `$F1` is used only as a zero-lane seed;
5. lane 13 -> 3, 3 -> 5, and subsequent deterministic transitions remain exact
   only if arcade evidence establishes them;
6. slot 1 destruction and slot 10 re-entry are exact;
7. no new every-tick lane fill occurs across ticks 356-384.

The smallest exact oracle is the named 1,529-tick recording replay with sampled
state 340-400.

## 25. Smallest correction seam

## LEVEL 20 LIFECYCLE-TRANSITION DEFECT

The smallest future seam is the Level 20 `RomNearRim` lane-hop/return transition
and destination lane persistent-tip growth. It may require distinguishing actor
hop-return state from persistent lane-tip assignment. The correction must remain
opt-in and preserve Levels 1-19.

## 26. Confidence table

| Assessment | Confidence | Evidence |
|---|---|---|
| Deterministic reproduction | HIGH | Exact recording loaded; seed/startup and both boundaries reproduced |
| First incorrect tick | HIGH | Tick355 normal, tick356 first lane-hop and 396 lane-tip state |
| Actor-height result | HIGH | Every sampled actor change separated and bounded |
| Spike-tip result | HIGH | Per-lane persistent values sampled every transition |
| Lane-selection result | HIGH | Exact destination lane sequence reproduced |
| Coordinate mapping | HIGH | Source mapping and observed host values agree |
| Simulation/rendering classification | HIGH | State values are wrong/defect-causing; projection is direct and unexceptional |
| Temporary-duration explanation | HIGH | Slot 1 disappears tick378 and slot 10 re-enters tick384 |
| Correction seam | MEDIUM-HIGH | Lifecycle transition is proven; exact replacement semantics remain to be manually/correctively specified |

## 27. Readiness result

## READY FOR BOUNDED LEVEL 20 INSTANT-SPIKER CORRECTION

## 28. Exact blockers

None for bounded correction readiness. Manual Level 20 acceptance remains a
future requirement, not an investigation blocker.

## 29. Files/resources inspected

- `AI-Logs/Reports/2026-11-29-level20-narrow-spiker-envelope-implementation-report.md`
- `AI-Logs/Reports/2026-11-29-level20-ordinary-flipper-selection-correction-report.md`
- `AI-Logs/Reports/2026-11-29-level20-spiker-envelope-frozen-controls-investigation-report.md`
- `AI-Logs/Reports/2026-11-29-level20-rejected-spiker-lifecycle-rollback-report.md`
- `AI-Logs/Reports/2026-11-28-level20-generic-spiker-maximum-height-correction-report.md`
- [Spiker.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Gameplay/Spiker.cs)
- [Spike.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Gameplay/Spike.cs)
- [Level20RomEnvelopeMapper.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Levels/Level20RomEnvelopeMapper.cs)
- [LevelConfiguration.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Levels/LevelConfiguration.cs)
- [TempestGame.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/TempestGame.cs)
- [VectorRenderer.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Rendering/VectorRenderer.cs)
- [GameplayPlaybackSession.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Debug/GameplayPlaybackSession.cs)
- [HeadlessGameplayPlaybackCli.cs](/C:/Users/nrnob/source/repos/Tempest/src/Tempest.Game/Debug/HeadlessGameplayPlaybackCli.cs)
- `TEMP\GameplayRecordings\Tests\lvl-20-instantSpikers.json`

## 30. Commands/calculations

- `dotnet run --project src\Tempest.Game -- --headless-playback .\TEMP\GameplayRecordings\Tests\lvl-20-instantSpikers.json --boundary 340 --json`
- `dotnet run --project src\Tempest.Game -- --headless-playback .\TEMP\GameplayRecordings\Tests\lvl-20-instantSpikers.json --boundary 400 --json`
- temporary external observer run at ticks 340-400
- exact lane and actor state calculations from reproduced session
- `NearRimHeight = 400`, `ReturnHeight = 396.190476f`

## 31. Temporary diagnostics created/removed

A temporary external observer was created in the Copilot session files directory
to expose public actor, Spike, and shot state. It was removed after the
bounded capture. No repository source, test, or production diagnostic was created.

## 32. Production changed

No.

## 33. Tests changed

No.

## 34. Docs changed

No project documentation changed. This AI report and the prompt record are the
required AI-Log artifacts.

## 35. Recording/profile changed

No. The recording was not modified or regenerated.

## 36. Stage/commit/push

- Staging: none
- Commit: none
- Push: none

## 37. Level 20 acceptance status

Pending. The defect is mechanically established, but no arcade/manual acceptance
claim is made.

## 38. Level 21+ untouched

Yes.

## 39. Recommended next step

Authorize a bounded Level 20 correction focused on the near-rim lane-hop/
persistent Spike-tip transition, with a permanent exact-recording regression
oracle and no change to Levels 1-19.

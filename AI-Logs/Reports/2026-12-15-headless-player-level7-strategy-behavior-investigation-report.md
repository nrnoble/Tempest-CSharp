# 2026-12-15 Headless Player Level 7 Strategy and Behavior Investigation

## A. Executive conclusion

**YES, WITH IMPORTANT LIMITATIONS.** `CompletionFocusedLevel7Policy` is a
recognizable state-based strategy: it evades several immediate lane threats,
otherwise moves toward the closest Flipper, Tanker, or Spiker, fires only when
the target is in the Blaster lane, and falls back to Eggs. It is therefore
purposeful and designed for the original Level 7 firing-pilot objective, which
was to observe Tanker and Spiker firing under normal, completion-oriented
play with the Zapper disabled.

The result is not the same as effective expert play. The policy ignores several
parts of the available snapshot, does not react explicitly to rim Tankers or
rim Spikers as separate threats, and can generate sustained alternating movement
in a run. The 80-run pilot also produced 19 GameOvers and one timeout at
27.34375 Hz, and only timeout in that variant for seed `961028781`. These facts
support a **PURPOSEFUL BUT LIMITED** assessment, not an objective-alignment
failure or implementation defect.

No arcade-fidelity conclusion follows.

## B. Policy design

### Completion-focused Level 7 policy

For `LevelState.Playing` or `LevelState.Approach`, the policy first recognizes
a lane threat when:

- an enemy bullet is in the Blaster lane at height at least 300;
- a Flipper is in the Blaster lane at height at least 370; or
- a Spike is in the Blaster lane at height at least 300.

For that threat, it selects the adjacent lane reported by
`GetAdjacentSafeLane`, moves toward it, and does not fire. `GetAdjacentSafeLane`
checks same-lane enemy bullets, rim-level Flippers, and spikes, but not
Tanker or Spiker rim threats.

Otherwise, it builds targets from every current Flipper, Tanker, and Spiker.
Targets are ordered first by shortest lane distance and then by greatest
height. If no enemy is present, it falls back to an approaching or ready Egg
with the same lane-distance/height ordering.

It requests a normal shot only when `PlayerShotAvailable` and the target lane
equals the Blaster lane. If moving toward a target, it may hold Fire while
moving. The policy never presses Super Zapper.

### Tactical interpretation

The primary objective is ordinary Level 7 completion-oriented engagement:
choose the nearest lane threat or enemy, evade immediate lane hazards, and
destroy targets encountered in the lane. It does not deliberately preserve
enemy lifetimes and does not wait for firing opportunities.

## C. Observable game state

The snapshot and policy usage are:

| Information | Status | Policy use |
|---|---|---|
| Blaster lane | AVAILABLE AND USED | Lane threat checks, target selection, shortest-direction movement |
| Blaster lives | AVAILABLE BUT NOT USED | No life-risk or reconstruction response |
| Blaster lane position/depth | AVAILABLE BUT NOT USED | Movement uses edge/lane identity, not exact position or depth |
| `LevelState` | AVAILABLE AND USED | Policy acts only in Playing or Approach |
| Remaining enemies | AVAILABLE BUT NOT USED | No population or completion pacing logic |
| Flippers | AVAILABLE AND USED | Immediate rim threat, nearest target, same-lane firing |
| Tankers | AVAILABLE AND USED | Nearest target and same-lane firing |
| Tanker cargo/release identity | NOT AVAILABLE as cargo state in this policy snapshot | Policy only sees Tankers and generic Flippers |
| Spikers | AVAILABLE AND USED | Nearest target and same-lane firing |
| Enemy bullets | AVAILABLE AND USED | Only same-lane bullets at height >= 300 are immediate threats |
| Spikes | AVAILABLE AND USED | Only same-lane spikes at height >= 300 are immediate threats |
| Eggs | AVAILABLE AND USED | Fallback targets only in Approaching or ReadyToHatch state |
| Rim enemies | PARTIAL | Flippers are rim threats; Tankers and Spikers are targets, not explicit separate lane-threat types |
| Incoming projectiles outside the Blaster lane | AVAILABLE BUT NOT USED for avoidance | The policy does not predict adjacent-lane bullet danger |
| Flippers released from Tankers | Flippers appear as generic Flipper snapshots | No cargo-origin awareness |
| Super Zapper availability | NOT AVAILABLE to the policy | Scenario disables Zapper and the policy never presses it |
| `PlayerShotAvailable` | AVAILABLE AND USED | Gates Fire requests |
| Enemy firing histories/telemetry | NOT AVAILABLE to policy | Telemetry is observational and cannot influence decisions |

The policy does not read RNG, future enemy positions, hidden spawn state,
lifetime history, projectile ownership, or Tanker cargo. This observation
matches the development-plan boundary that the policy use ordinary game state
and does not steer itself toward a telemetry result.

## D. Representative gameplay

No 80-run pilot was rerun. Three exact pilot seeds were replayed once at the
27.34375-Hz completion-focused configuration, with a 12,000-tick bound. This
is separate bounded evidence; it was not used to replace or regenerate pilot
statistics.

| Seed | Outcome | Ticks | Start lane | Lane changes | Stationary / moving ticks | Longest stationary | Direction changes | Normal-fire requested | Shots created | At-target fire | Deaths |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 1558015003 | GameOver | 2441 | 7 | 290 | 1631 / 810 | 414 | 254 | 263 | 236 | 263 | 3 |
| 1382399979 | GameOver | 1766 | 7 | 39 | 1413 / 353 | 408 | 22 | 167 | 159 | 167 | 3 |
| 961028781 | Timeout | 12000 | 7 | 6542 | 475 / 11525 | 89 | 6297 | 92 | 81 | 92 | 1 |

Visited lanes were broad in the first two runs but concentrated in lanes 1-12
for the short seed. The timeout seed showed 6,542 lane changes and 6,297
direction reversals, demonstrating a sustained repetitive movement pattern
rather than deliberate positioning.

Across all three replayed seeds, every recorded gated Fire request was in a
lane containing at least one Flipper, Tanker, Spiker, or Egg; no request was
observed into an empty lane. Fire requests were mostly converted into player
shots: 236/263, 159/167, and 81/92 respectively. This is meaningful targeting
behavior, with 27, 8, and 11 requested shots not created because simulation
timing/cooldown/capacity state prevented allocation.

The policy is not stationary by default: the first two runs spent substantial
time stationary, but also made hundreds or dozens of lane changes. The timeout
seed spent 96% of bounded ticks under movement input. The stationary intervals
in the first runs are consistent with target pursuit or threat avoidance,
although the available replay data does not prove every stationary interval
was tactical.

## E. Death analysis

The replay can establish preceding policy decisions and nearby threats, but
not the exact collision source for every death.

| Seed | Tick | Lane | Nearby snapshot threats at preceding step | Policy action | Classification |
|---|---:|---:|---|---|---|
| 1558015003 | 998 | 7 | 1 Spiker, 1 Spike | No fire, no movement input | INCONCLUSIVE actual source; policy recognized the Spike threat and requested no firing |
| 1558015003 | 1241 | 7 | 1 Spiker, 1 Spike | No fire, no movement input | INCONCLUSIVE actual source; policy recognized the Spike threat and requested no firing |
| 1558015003 | 2086 | 14 | 1 Flipper, 1 Spike | No fire, no movement input | INCONCLUSIVE actual source; policy recognized both Flipper-rim and Spike-lane threat |
| 1382399979 | 360 | 7 | 1 Flipper, 1 Spike | No fire, no movement input | INCONCLUSIVE actual source; policy recognized both threat classes |
| 1382399979 | 1041 | 7 | 1 Flipper | No fire, no movement input | INCONCLUSIVE actual source; policy recognized rim Flipper threat |
| 1382399979 | 1417 | 9 | 1 Flipper | No fire, no movement input | INCONCLUSIVE actual source; policy recognized rim Flipper threat |
| 961028781 | 692 | 7 | 1 Flipper, 1 Spike | No fire, no movement input | INCONCLUSIVE actual source; policy recognized both threat classes |

The policy did not hold Fire before these deaths. It was in a lane-threat
branch and attempted no offensive shot. That is internally consistent with the
policy, but the collision source telemetry is insufficient to prove a specific
enemy bullet, Spiker, Flipper, or Spike caused each loss.

No confirmed policy defect caused a listed death. A policy-related
classification would require evidence that the selected movement command was
not executed or that the policy ignored an observable high-priority threat.
Those conditions were not established.

## F. Completion versus preservation

### Completion-focused policy

- Pursues nearest enemies and Eggs.
- Fires when a target is in the Blaster lane.
- Evades same-lane bullets, rim Flippers, and rim-height Spikes.
- Prioritizes ordinary level progress and enemy destruction.
- Produces a fixed, player-controlled integrated gameplay trajectory.
- Is suitable for the original firing pilot's completion-oriented objective,
  because it can expose Tankers and Spikers in normal play while permitting
  deaths and timeouts.

### Enemy-preservation policy

- Deliberately leaves below-rim Flippers, Tankers, and Spikers unengaged.
- Moves only for immediate enemy bullets or rim threats.
- Can defensively fire at a same-lane rim-level enemy.
- Is designed to leave enemy lifetimes longer and preserve firing
  observations.
- Avoids using the nearest-target/offensive behavior of the completion policy.
- Can be a future firing-observation sensitivity scenario, but it is not
  automatically better: it may change trajectories, deaths, and exposure
  denominators and must remain separately labeled.

The existing Level 7 preserved seed-4225 report observed a GameOver at 2061
ticks, 3 deaths, 12 Tanker shots, and 27 Spiker shots. It recorded no
successful Flipper shots. That run is a small, development-only sensitivity
sample, not proof that preservation generates representative arcade exposure.

## G. Strategy assessment

### Purposeful and objective-aligned

- A completion-oriented policy exists and is recognizable.
- It uses Blaster lane, enemy lane/height, bullets, and shots-available state.
- It generally shoots only at a target lane and does not fire into empty lanes.
- It evades observable immediate lane threats rather than firing through them.
- Zapper remains disabled and the policy never introduces Zapper behavior.

### Purposeful but limited

- It lacks a true survival ranking: it does not inspect lives or depth.
- It does not explicitly respond to Tanker or Spiker rim threats in the same
  threat branch as enemy bullets, rim Flippers, and high Spikes.
- It does not compare or avoid approaching bullets in adjacent lanes.
- Shortest-direction target pursuit can alternate with moving targets and
  produce repetitive lane changes.
- The timeout replay was a 12,000-tick, one-death, high-movement run rather
  than a stable completion-oriented trajectory.

### Objective misalignment

No misalignment is established. The policy does destroy enemies and accept
deaths, but that is compatible with a completion-oriented pilot; the task
explicitly allows non-completion and normal mortality.

### Implementation defect

No implementation defect is confirmed. The replayed input was gated and
executed by `RunOneStep`, player shots were created in the same lane as a
target, and the policy's state transitions matched source rules.

## H. Confirmed limitations

**Design limitations**

1. No defensive logic specifically ranks rim Tankers or rim Spikers.
2. Enemy bullets outside the Blaster lane are not used for lane prediction.
3. Lives, exact lane position, Blaster depth, remaining enemies, and cargo
   identity do not influence decisions.
4. Target pursuit can repeatedly reverse direction and become movement-heavy.
5. The first two replayed seeds had large stationary intervals, but stationary
   positioning is not inherently defective for the firing-measurement objective.

**Implementation defects**

No current defect is established by the source or replay evidence.

## I. Recommended next step

No policy correction is needed for the existing firing pilot. The smallest
appropriate follow-up is a separately scoped enemy-preservation sensitivity
diagnostic, predeclared with normal mortality, Zapper disabled, and an explicit
12,000-tick bound. It should include better action/lane telemetry, not a policy
redesign, and must not be pooled with the completion-focused 20-pair pilot.

A narrow action-telemetry improvement would be the next useful infrastructure
step if Neal wants to confirm whether timeout and death movement is tactical:
record Blaster lane, movement input, enemy-bullet lanes/heights, rim Flippers,
Tankers, Spikers, and spikes per tick. It should remain passive and not alter
policy decisions or gameplay.

## J. Validation and repository status

### Sources inspected

- `.github/copilot-instructions.md`
- `Tempest Headless Test Player Design Plan.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- `HeadlessLevel1PlayerTests.cs`, including snapshot, both Level 7 policies,
  and the adaptive harness
- The accepted measurement baseline
- The original and corrected statistical pilot reports
- The pilot consistency audit
- The statistical reporting correction report
- The Flipper telemetry and enemy-preservation policy report

### Seeds examined

- Exact pilot seed `1558015003`: typical 20-Hz/27.34375-Hz GameOver trajectory
  at 27.34375 Hz
- Exact pilot seed `1382399979`: comparatively short 27.34375-Hz run
- Exact pilot seed `961028781`: only 27.34375-Hz pilot timeout

The existing 4225 enemy-preservation run was also used as source/report evidence.

### Replays performed

- Three bounded deterministic Level 7 replays
- Frequency: 27.34375 Hz requested
- Tick limit: 12,000 ticks
- Normal mortality
- Zapper disabled
- Invincibility false
- No 80-run pilot or statistical rerun
- No interactive game, MAME, or recording use

Temporary replay code remained outside the repository in the session-state
folder.

### Execution bounds

- Dotnet process: `dotnet run --configuration Release`
- Replay process completed synchronously
- Simulation bound: 12,000 ticks per seed
- Maximum replay count: three

### Repository status

- Prompt added:
  `AI-Logs/Prompts/2026-12-15-headless-player-level7-strategy-behavior-investigation-prompt.md`
- Report added:
  `AI-Logs/Reports/2026-12-15-headless-player-level7-strategy-behavior-investigation-report.md`
- No production gameplay, policy, test, telemetry, recording, or durable
  specification was modified.
- Existing `.gitignore`, `.cursor/`, screenshots, TestResults, and unrelated
  AI-Logs remained untouched.
- No staging, commit, or push occurred.

Completion token: `TEMPEST-END-LEVEL7-HEADLESS-PLAYER-STRATEGY-BEHAVIOR-INVESTIGATION`

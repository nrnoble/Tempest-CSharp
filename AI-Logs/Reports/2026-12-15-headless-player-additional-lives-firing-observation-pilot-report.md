# 2026-12-15 Headless Test Player Additional-Lives Firing Observation Pilot

## A. Executive conclusion

**MIXED RESULTS**

The 20-life Level 7 runs produced substantially more Tanker observations and substantially
more successful Spiker shots than the reused five-run three-life baseline. The increase came
from normal deaths and reconstruction, not a gameplay change. Tanker eligible decisions,
successful shots, repeat-firing actors, and valid intervals all improved per 1,000 ticks.
Spiker successful shots improved per tick, while Spiker eligible decisions and valid intervals
per tick declined because the 20-life trajectories ran much longer. The five seeds are
diagnostic only, so 20 lives is promising for additional-life timing samples but not proven
superior for every metric.

## B. Experimental configuration

- Starting Git HEAD: `d5862255263fde304945c4befa77b03ec864318a`
- Subject: `Finalize enemy-firing statistical closeout report`
- Branch/upstream: `master` / `origin/master`
- Level: 7
- Policy: `CompletionFocusedLevel7Policy`
- Firing: requested `27.34375 Hz`
- Scheduler effective frequency: `27.343769073486328 Hz`
- Super Zapper: disabled
- Mortality: normal
- Invincibility: disabled
- Tick limit: 12,000 per run
- Seeds: `1558015003, 1950150346, 1382399979, 1491869523, 961028781`
- Configuration A: 3 lives
- Configuration B: 20 lives
- Baseline runs: reused from the original five corresponding Level 7 entries in
  `headless-enemy-firing-pilot.json`
- New runs: five session-only 20-life executions
- Completed runs: 10 paired runs, 5 baseline plus 5 new

Compatibility was established by source comparison: the production gameplay and
enemy-firing telemetry source at the original pilot HEAD
`f4dd07dd33c25ab7dff388e3f096753389a9b709` and current HEAD differ only through
later reports and the statistical aggregation test; no gameplay or telemetry source
diff is present. The baseline retained its original three-life configuration.

Machine-readable 20-life results:
`C:\Users\nrnob\.copilot\session-state\654be5d4-f0a8-4e99-ad6c-a95f869a9d9d\files\headless-additional-lives-pilot.json`

Original baseline JSON:
`C:\Users\nrnob\.copilot\session-state\8b7fc702-0248-4edc-9e51-4b005e60d216\files\headless-enemy-firing-pilot.json`

## C. Tanker results

Across the five seeds:

| Metric | 3 lives | 20 lives |
|---|---:|---:|
| Physical actors | 49 | 173 |
| Lifetime episodes | 49 | 173 |
| Eligible firing decisions | 1,251 | 3,602 |
| Successful shots | 47 | 182 |
| Repeat-firing physical actors | 5 | 33 |
| Valid inter-shot intervals | 5 | 33 |
| Observed lifetime ticks | 27,168 | 317,991 |
| Complete lifetime episodes | 36 | 117 |
| Interrupted lifetime episodes | 13 | 56 |

Per-seed Tanker `eligible decisions / shots / repeat lifetimes / valid intervals`
for 3 lives versus 20 lives:

- `1558015003`: `396/15/2/2` versus `984/46/6/6`
- `1950150346`: `247/9/1/1` versus `731/38/7/7`
- `1382399979`: `301/10/1/1` versus `1120/61/13/13`
- `1491869523`: `127/7/0/0` versus `587/31/6/6`
- `961028781`: `180/6/1/1` versus `180/6/1/1`

The unchanged final seed had no additional death/reconstruction exposure. The other
four seeds produced increased Tanker exposure and repeat firing.

## D. Spiker results

Across the five seeds:

| Metric | 3 lives | 20 lives |
|---|---:|---:|
| Physical actors | 83 | 283 |
| Lifetime episodes | 223 | 450 |
| Eligible firing decisions | 5,113 | 9,063 |
| Successful shots | 123 | 623 |
| Repeat-firing physical actors | 33 | 89 |
| Valid inter-shot intervals | 180 | 242 |
| Observed lifetime ticks | 96,275 | 653,087 |
| Complete lifetime episodes | 175 | 314 |
| Interrupted lifetime episodes | 48 | 136 |

Per-seed Spiker `eligible decisions / shots / repeat lifetimes / valid intervals`
for 3 lives versus 20 lives:

- `1558015003`: `681/34/7/9` versus `1398/82/15/19`
- `1950150346`: `522/30/9/10` versus `1399/86/19/22`
- `1382399979`: `584/25/5/5` versus `2124/122/27/31`
- `1491869523`: `537/22/3/4` versus `1353/73/12/18`
- `961028781`: `2789/260/97/152` versus `2789/260/97/152`

Again, the one seed that ended with most lives remaining supplied no additional
Spiker reconstruction episodes. The four death-producing seeds supplied the added
measurements.

## E. Death and reconstruction

Three-life totals:

- 13 player deaths
- 4 GameOver runs
- 1 timeout run
- 59 Tanker/Spiker lifetime episodes interrupted by player-death reconstruction

Twenty-life totals:

- 81 player deaths
- 4 GameOver runs
- 1 timeout run
- 308 Tanker/Spiker lifetime episodes interrupted by player-death reconstruction

The 20-life runs retained normal mortality and ordinary reconstruction. The
four GameOver runs consumed all 20 lives. The timeout run consumed only one life
and remained at 19 lives at tick 12,000. Reconstruction therefore increased
successful Tanker and Spiker episodes, but the added episodes remain clustered
within the five gameplay seeds and are not independent seed-level samples.

Lifetime terminations in the combined pilot:

| Termination | 3 lives | 20 lives |
|---|---:|---:|
| Destroyed by player shot | 76 | 209 |
| Player-death reconstruction interrupted | 59 | 308 |
| Returned to reserve | 143 | 218 |
| Natural cargo release | 18 | 68 |
| Reached rim | unavailable baseline; 0 directly recorded | 8 |
| Run/level boundary | 30 | 13 |

## F. Exposure and censoring

The existing telemetry supported complete/interrupted lifetime counts and
run-boundary censoring. The 20-life increase was accompanied by:

- 117 complete and 56 interrupted Tanker episodes versus 36 complete and 13
  interrupted in the baseline.
- 314 complete and 136 interrupted Spiker episodes versus 175 complete and 48
  interrupted in the baseline.
- 308 reconstruction interruptions across Tanker/Spiker episodes.
- Seven timeout-censored Tanker/Spiker lifetime records in each five-seed
  variant. Three-life timeout-censoring came from one run; 20-life
  timeout-censoring came from one run.

Rim-related termination was directly recorded for eight 20-life episodes. Exact
rim occupancy and admission-stall duration were unavailable, so no stall duration
is claimed.

## G. Observation efficiency

Useful observations per 1,000 simulation ticks:

| Species / metric | 3 lives | 20 lives |
|---|---:|---:|
| Tanker eligible decisions | 61.85 | 80.14 |
| Tanker successful shots | 2.32 | 4.05 |
| Tanker valid inter-shot intervals | 0.25 | 0.73 |
| Spiker eligible decisions | 252.70 | 201.67 |
| Spiker successful shots | 6.08 | 13.86 |
| Spiker valid inter-shot intervals | 8.90 | 5.38 |

The total 20-life run length was 44,943 ticks versus 20,225 baseline ticks.
Twenty lives more than doubled Tanker shot efficiency and more than doubled
Spiker shot efficiency. It did not improve every Spiker timing denominator per
tick.

## H. Rim and admission behavior

- Four 20-life runs reached GameOver before the tick limit.
- One 20-life run reached the tick limit with 19 lives.
- New enemies continued entering in the four death/reconstruction trajectories.
- The test player continued destroying enemies: 209 Tanker/Spiker player-shot
  terminations across the 20-life sample.
- No 20-life run reached Level 7 completion.
- Exact enemy admission stalls and rim occupancy were not directly available.
- Eight enemy lifetimes recorded reached-rim termination.

The results do not establish a persistent population stall. They do establish
longer normal trajectories and more reconstruction episodes.

## I. Measurement integrity

Integrity checks:

- Level 7, `CompletionFocusedLevel7Policy`, 27.34375 Hz, 12,000 ticks, and
  Disabled Zapper were applied consistently.
- Normal mortality and invincibility disabled were preserved.
- Starting-life override was verified by run outcomes and final lives.
- Seed pairing was complete for all five selected seeds.
- All ten runs completed within their outcome and tick bounds.
- Unknown successful-shot attribution was zero in the 20-life runs.
- Reconstruction appearances were represented as lifetime episodes and not
  counted as additional gameplay seeds.
- The 20-life JSON retained separate physical actors, lifetime episodes,
  eligible decisions, shots, intervals, and termination reasons.
- The original pilot JSON was not overwritten or modified.
- No omitted or unfavorable seed was replaced.

The telemetry did not provide exact admission-stall duration or rim occupancy.

## J. Interpretation

Twenty lives is preferable for obtaining additional Tanker repeat-firing and
inter-shot evidence in this normal-mortality Level 7 policy. It is also useful
for additional successful Spiker shots and physical/lifetime reconstruction
episodes. It is not a universal improvement: the 20-life runs lowered eligible
Spiker decisions and valid intervals per 1,000 ticks even though they increased
their total successful-shot observations.

This is a five-seed diagnostic, not a statistical significance claim. Actor
and reconstruction episode counts remain clustered by gameplay seed.

## K. Recommended next step

Use 20 lives for a separately predeclared, bounded Tanker and Spiker timing
pilot if normal-mortality reconstruction is desired. Retain three-life runs as
the normal-baseline reference and do not pool the configurations. Do not expand
life count or sample size until the next pilot specifically defines the desired
Tanker-versus-Spiker denominator and rim/admission limitation.

Possible follow-up: five new seeds or a revised exact rim/admission telemetry
pilot, but not automatically both. The next experiment should keep 3 versus 20
lives paired and add only the measurement limitations needed to distinguish
Tanker repeat exposure from Spiker interval efficiency.

## L. Repository status

- No production gameplay or policy source changed.
- No shared firing scheduler or firing probability source changed.
- No telemetry source or statistical aggregation source changed.
- No accepted recording or durable specification changed.
- No test, source, or dependency manifest file was modified.
- No commit or push occurred.
- No staging occurred.
- The only repository additions are this report and the paired prompt under
  `AI-Logs`.
- Pre-existing tracked and untracked user work was preserved.

Paired prompt:
[2026-12-15-headless-player-additional-lives-firing-observation-pilot-prompt.md](../Prompts/2026-12-15-headless-player-additional-lives-firing-observation-pilot-prompt.md)

# 2026-12-15 Headless Test Player Enemy-Firing Statistical Pilot

## A. Executive conclusion

**PILOT COMPLETE**

All 20 paired gameplay seeds completed for both the Level 1 and Level 7
primary scenarios, for 80 simulation runs total. There were no infrastructure
failures or omitted seeds.

In this C# pilot:

- Ordinary Level 1 Flippers were unchanged: 247 successful shots and zero
  repeat-fire actors at both frequencies.
- Level 7 Tankers showed repeat-fire in 22 of 188 physical actors at
  27.34375 Hz, versus none in 208 actors at 20 Hz.
- Level 7 Spikers showed repeat-fire in 139 of 367 physical actors at
  27.34375 Hz, versus 103 of 402 at 20 Hz.

This is a 20-pair C# pilot, not an arcade-fidelity result.

## B. Starting state and authority

- Starting branch: `master`
- Starting HEAD: `f4dd07dd33c25ab7dff388e3f096753389a9b709`
- Subject: `Record shared enemy-firing integration closeout verification`
- Upstream: `origin/master`
- The accepted shared-firing implementation commit
  `f92714e153ec325d0fe03655554cff52148a84b5` is an ancestor of the starting
  HEAD.
- Pre-existing tracked modification: `.gitignore`
- Pre-existing untracked material was preserved, including `.cursor/`,
  dated AI-Logs, screenshots, and test-result output.

Authority used the current source, `.github/copilot-instructions.md`, the
headless-player design plan, durable development notes, and the accepted
shared-firing closeout. No MAME execution or MAME MCP investigation was
performed.

## C. Experimental configuration

- Player policy: `CompletionFocusedLevel1Policy` for Level 1 and
  `CompletionFocusedLevel7Policy` for Level 7.
- Super Zapper: disabled.
- Mortality: normal.
- Existing invincibility diagnostic: disabled.
- Level 1 tick limit: 30,000 ticks.
- Level 7 tick limit: 12,000 ticks.
- Sampling seed: `20261215`.
- Pair count: 20 seeds.
- Duplicate policy: reject and regenerate.
- Overall execution bound: 30 minutes.
- Statistical bootstrap: 10,000 resamples with sampling seed `0x5EED`.
- Paired unit: initial gameplay seed.
- Run-level fixed-point effective frequencies:
  - Requested 20.000000 Hz: effective 19.999980926513672 Hz.
  - Requested 27.343750 Hz: effective 27.343769073486328 Hz.

Exact ordered seed manifest:

`1558015003, 1950150346, 1382399979, 1491869523, 961028781, 1418732256,
770927996, 6483646, 1535045193, 1934359438, 940377515, 1364764279,
192531361, 476266727, 869579617, 1118572423, 1151771166, 544457030,
1439938383, 135739664`

The machine-readable result is preserved outside the repository at:

`C:\Users\nrnob\.copilot\session-state\8b7fc702-0248-4edc-9e51-4b005e60d216\files\headless-enemy-firing-pilot.json`

## D. Level 1 ordinary Flipper control

Both frequencies used 20 seeds and 280 physical Flipper lifetimes.

| Frequency | Runs | Completed | GameOver | Physical actors | Eligible actors | 0/1/2/3+ shots | Repeat physical actors | Fired-then-repeated | Successful shots |
|---|---:|---:|---:|---:|---:|---|---:|---:|---:|
| 20.000 Hz | 20 | 15 | 5 | 280 | 280 | 33/247/0/0 | 0/280 (0%) | 0/247 (0%) | 247 |
| 27.34375 Hz | 20 | 18 | 2 | 280 | 280 | 33/247/0/0 | 0/280 (0%) | 0/247 (0%) | 247 |

The repeat-fire and shot-count distributions were identical. Mean time to
first shot was 19.12 ticks at 20 Hz and 16.63 ticks at 27.34375 Hz; median
time was 8 ticks and 6 ticks. Mean observed lifetime was 136.47 ticks at 20 Hz
and 133.22 ticks at 27.34375 Hz.

Player deaths: 30 at 20 Hz and 24 at 27.34375 Hz. Unknown successful-shot
attribution was zero at both frequencies.

## E. Level 7 Tankers

| Frequency | Physical actors | Eligible actors | 0/1/2/3+ shots | Repeat actors | Fired-then-repeated | Successful shots |
|---|---:|---:|---|---:|---:|---:|
| 20.000 Hz | 208 | 208 | 32/176/0/0 | 0/208 (0%) | 0/176 (0%) | 176 |
| 27.34375 Hz | 188 | 188 | 27/139/22/0 | 22/188 (11.70%) | 22/161 (13.66%) | 183 |

The 27.34375 Hz result had repeat firing in 22 Tankers. At 20 Hz no Tanker
fired more than once.

For 27.34375 Hz, Tanker inter-shot intervals had mean 153.64 ticks and median
148.5 ticks, across 22 intervals. The 20 Hz Tanker population had no
inter-shot intervals.

Mean time to first Tanker shot was 539.85 ticks at 20 Hz and 430.47 ticks at
27.34375 Hz; median was 301.5 ticks and 133 ticks.

## F. Level 7 Spikers

| Frequency | Physical actors | Eligible actors | Actors with no eligible opportunity | 0/1/2/3+ shots | Repeat actors | Fired-then-repeated | Successful shots |
|---|---:|---:|---:|---|---:|---:|---:|
| 20.000 Hz | 402 | 400 | 2 | 66/233/72/31 | 103/402 (25.62%) | 103/336 (30.65%) | 480 |
| 27.34375 Hz | 367 | 367 | 0 | 52/176/83/56 | 139/367 (37.87%) | 139/315 (44.13%) | 772 |

Spiker inter-shot intervals:

- 20 Hz: 45 intervals, mean 230.07 ticks, median 222 ticks, range 189-354 ticks.
- 27.34375 Hz: 256 intervals, mean 181.60 ticks, median 164.5 ticks,
  range 138-329 ticks.

Mean time to first Spiker shot was 416.62 ticks at 20 Hz and 243.29 ticks at
27.34375 Hz; median was 128 ticks and 80.5 ticks.

## G. Cargo Flipper observations

Level 7 histories were validated as `TankerCargo` with cargo identity:

- 20 Hz: 210 cargo Flippers, 73 eligible actors.
- 27.34375 Hz: 204 cargo Flippers, 69 eligible actors.

Shot distributions were 206 zero/4 one at 20 Hz and 200 zero/4 one at
27.34375 Hz. No cargo Flipper repeated at either frequency. There were no
observed cargo inter-shot intervals.

This cohort remains diagnostic: cargo Flippers were observed, but only four
fired at least once across the entire pilot, and cargo repeat-fire uncertainty
is too sparse for frequency selection.

## H. Paired comparison

The existing paired aggregation uses seed-level resampling and reports
27.34375 Hz minus 20 Hz differences.

| Population | Paired seeds | Mean difference | Median difference | Standard deviation | IQR | 95% seed bootstrap |
|---|---:|---:|---:|---:|---:|---:|
| Level 1 ordinary Flippers | 20 | 0.00 pp | 0.00 pp | 0.00 pp | 0.00 pp | 0.00 to 0.00 pp |
| Level 7 Tankers | 20 | +13.62 pp | +13.39 pp | 10.28 pp | 13.18 pp | +13.95 to +18.45 pp |
| Level 7 Spikers | 20 | +14.26 pp | +17.65 pp | 24.68 pp | 23.79 pp | approximately +15.37 to +18.07 pp |

The 27.34375 Hz minus 20 Hz direction follows from the paired records. For
Tankers, every nonzero seed difference favored 27.34375 Hz. For Spikers,
individual seed differences varied, including several positive and negative
values, despite the aggregate direction.

The bootstrap is descriptive. It does not establish arcade significance or
MAME equivalence.

## I. Gameplay outcomes and censoring

Level 1:

- 20 Hz: 15 Completed, 5 GameOver, 30 player deaths.
- 27.34375 Hz: 18 Completed, 2 GameOver, 24 player deaths.

Level 7:

- 20 Hz: 20 GameOver, 60 player deaths.
- 27.34375 Hz: 19 GameOver, 1 Timeout, 58 player deaths.

Lifetime accounting:

- Level 1 Flipper episodes: 280 at both frequencies; 195 and 198 complete
  lifetimes, 80 player-death-interrupted lifetimes, and 5 versus 2 run-boundary
  censored lifetimes.
- Level 7 Tanker episodes: 208 at 20 Hz and 188 at 27.34375 Hz.
- Level 7 Spiker episodes: 596 at 20 Hz and 662 at 27.34375 Hz.
- No successful shot lacked confirmed source attribution.

## J. Measurement validation

Fresh focused validation passed:

- 74 firing/headless tests passed, 0 failed.
- Telemetry passivity coverage remained in the focused selection.
- Seed pairing was complete for both scenarios.
- No seed or unsuccessful run was silently omitted.
- Successful-shot histories agree with the observed successful allocations;
  unknown attribution was zero.
- All 20 paired seeds were reproduced in both variants.

The campaign-profile mismatch at Level 1 / ExitZoom was not rerun. No
accepted recording or durable specification was changed.

## K. Interpretation

The pilot establishes that, under the existing Level 7 completion policy,
27.34375 Hz produces materially higher repeat-fire percentages for Tankers and
Spikers in C# than 20 Hz. It also establishes that ordinary Level 1 Flippers
are insensitive to this scheduler setting in the measured fixed-seed
trajectory, as expected from the existing firing path.

The result does not establish exact MAME cadence, and it does not demonstrate
arcade repeat-fire equivalence. Level 7 player destruction and low completion
limited exposure, so the measured enemy populations are pilot observations,
not arcade targets.

## L. Recommended next step

Do not increase the sample or change the firing frequency from this report
alone. The next bounded follow-up should be a separately justified Level 7
enemy-preservation diagnostic if longer lifetime exposure is needed. It must
remain labeled separately from the normal completion-oriented population and
must not be pooled with this pilot.

## M. Repository status

- Production gameplay unchanged.
- Firing scheduler, probabilities, delays, projectile capacity, RNG ordering,
  cargo behavior, player policy, and recordings unchanged.
- No test or source file was modified.
- No staged files, commit, or push occurred.
- Existing `.gitignore` modification and unrelated untracked material remain
  untouched.

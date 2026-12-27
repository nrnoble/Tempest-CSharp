# Headless Multi-Campaign Memory Stability Investigation

## A. Executive conclusion

**Stable.**

Ten consecutive Levels 65-96 campaigns completed in one application process
without a persistent managed-heap or working-set growth trend. The approximately
147 GB allocation observation remains comparable per campaign: it is cumulative
allocation activity, while post-campaign live managed memory dropped below
1 MiB after the separate diagnostic full GC.

No memory-retention problem was found, and no changes are recommended.

## Starting state and method

- Branch / HEAD: `master` / `3c90bd92999990469ae0d0cc3aed6de561cfa0c6`,
  tracking `origin/master`.
- The worktree was already dirty in the headless-runner source, tests, README,
  and unrelated AI logs. Pre-existing changes and untracked/protected paths
  were preserved. The Release build therefore tested the current worktree,
  not a clean reconstruction of HEAD.
- Current worktree Release build: **PASS**, 0 warnings and 0 errors.
- Configuration: Levels 65-96, seeds 1235-1244 sequentially, 5 lives, failure
  recording disabled, 10 seed count, 15-minute session bound, 5-minute
  individual-campaign timeout.
- The test used the existing production `HeadlessCampaignSessionRunner` and
  `HeadlessAdaptiveCampaignRunner` in one process. A temporary external
  harness injected an executor that made the same production campaign-runner
  call used by the session runner, adding only before/after boundary
  measurements.
- Instrumentation sampled standard process and GC APIs at the baseline and
  campaign boundaries. It retained only 13 small numeric measurement records
  and no completed campaign objects.
- No per-tick instrumentation and no forced GC occurred during the 10
  campaigns. After session completion, a separate explicitly requested
  blocking/compacting full GC provided a diagnostic post-GC retained-memory
  measurement.
- Raw measurements were written outside the repository. The session persisted
  only its normal campaign JSONL and summary files under the system temporary
  directory.
- The process completed all campaigns in 5 minutes 24.794 seconds, within the
  15-minute bound. The external parent termination guard was 15 minutes
  5 seconds and was not invoked.

## B. Measurements

`Allocated` is cumulative managed allocation performed during that campaign,
not resident memory. `Managed` is `GC.GetTotalMemory(false)`, `GC heap` and
`Committed` come from `GCMemoryInfo`, and `Working set` is process resident
working set. Memory columns use MiB except allocation, which uses decimal GB
to remain directly comparable with the earlier approximately 147 GB result.

| Seed | Time (s) | Allocated (GB) | Managed (MiB) | GC heap (MiB) | Committed (MiB) | Working set (MiB) | GC gen0/gen1/gen2 |
|---:|---:|---:|---:|---:|---:|---:|---:|
| 1235 | 33.318 | 147.172 | 14.244 | 1.326 | 18.336 | 62.105 | 8,798 / 49 / 2 |
| 1236 | 31.825 | 153.308 | 10.156 | 2.134 | 18.336 | 64.059 | 9,165 / 4 / 0 |
| 1237 | 32.410 | 153.858 | 3.372 | 2.111 | 18.398 | 64.191 | 9,198 / 3 / 0 |
| 1238 | 31.985 | 154.290 | 9.108 | 2.147 | 18.398 | 64.234 | 9,223 / 3 / 0 |
| 1239 | 31.183 | 153.678 | 5.294 | 1.148 | 18.379 | 64.191 | 9,187 / 365 / 2 |
| 1240 | 32.051 | 154.357 | 12.649 | 2.106 | 18.379 | 64.234 | 9,227 / 6 / 0 |
| 1241 | 32.858 | 154.784 | 5.067 | 2.144 | 18.379 | 62.801 | 9,254 / 5 / 0 |
| 1242 | 31.403 | 154.101 | 5.910 | 1.431 | 18.504 | 63.508 | 9,212 / 202 / 1 |
| 1243 | 32.612 | 149.622 | 12.335 | 2.189 | 18.566 | 63.055 | 8,944 / 11 / 0 |
| 1244 | 34.774 | 153.101 | 17.838 | 2.197 | 18.566 | 66.762 | 9,152 / 5 / 0 |

Baseline before the first campaign:

- Working set: 24.949 MiB.
- Current managed memory: 0.684 MiB.
- GC heap / committed heap: 0 / 0 MiB (no heap collected yet).
- Cumulative allocated bytes: 0.707 MB decimal.

Normal session end:

- Working set: 67.293 MiB.
- Current managed memory: 18.078 MiB.
- GC heap: 2.197 MiB.
- Committed heap: 18.566 MiB.

Separate post-session full-GC diagnostic:

- Working set: 67.023 MiB.
- Current managed memory: 0.775 MiB.
- GC heap: 0.760 MiB.
- Committed heap: 18.270 MiB.

The full-GC reduction is diagnostic evidence about retained live managed
objects, not normal operating behavior. The forced collection itself occurred
only after all campaigns and normal result persistence completed.

## C. Analysis

### Cumulative allocation

- Each campaign allocated 147.172-154.784 GB decimal, averaging 152.827 GB.
- The range had a 1.52% population coefficient of variation.
- The ten campaigns allocated 1.52827 TB decimal in total.
- Allocation normalized to simulation work was tightly grouped at
  2.559-2.660 MiB per tick, averaging 2.606 MiB per tick.
- The first campaign matched the prior approximately 147 GB result. Later
  seeds completed with more simulation ticks and allocated proportionately
  more. The observed allocation rate remained comparable to the earlier
  measurement and does not indicate retained memory.

### Retained managed memory

There is no persistent upward trend in the managed live-memory evidence:

- The post-campaign GC heap remained between 1.148 and 2.197 MiB.
- Committed managed heap remained between 18.336 and 18.566 MiB.
- `GC.GetTotalMemory(false)` fluctuated between 3.372 and 17.838 MiB according
  to when normal collections occurred; it did not increase campaign by
  campaign.
- At normal session end, current managed memory was 18.078 MiB, but the
  separate full GC reduced it to 0.775 MiB. Thus the non-collected amount was
  reclaimable garbage rather than a demonstrated rooted retention chain.
- A small committed-heap increase of 0.230 MiB from the first to last
  campaign is within the stable 18.3-18.6 MiB band and is not a credible
  linear retention signal.

### Process memory

Working set rose from 24.949 MiB at process baseline to 62.105 MiB after the
first campaign as the JIT, runtime, libraries, simulation types, and GC warmed
up. After that:

- Campaign working set stayed between 62.105 and 66.762 MiB.
- The first-five and last-five campaign averages were 63.756 MiB and
  64.072 MiB, respectively.
- Working set at normal session end was 67.293 MiB; the diagnostic full GC
  reduced it only to 67.023 MiB.

This is a stable resident/runtime footprint, not continuous growth. The fact
that working set remained resident after full GC shows ordinary runtime/GC
page retention and is not evidence that managed objects remain referenced.

### Garbage collection

Collections occurred normally:

- Gen0: 8,798-9,254 collections per campaign; 91,360 total.
- Gen1: usually 3-11 per campaign after the cold-start 49-collection first
  campaign, with isolated bursts of 365 and 202.
- Gen2: five total collections across the ten campaigns; seven campaigns had
  none.

The isolated Gen1 bursts did not create a lasting committed-heap, live-memory,
or working-set increase. No campaign-by-campaign increase in GC pressure was
observed. Standard GC APIs used here do not provide collection pause duration,
so an unusually expensive-collection claim cannot be made from this run.

### Execution performance

Campaign time averaged 32.442 seconds and ranged from 31.183 to 34.774 seconds
with a 3.05% coefficient of variation. First-five and last-five averages were
32.144 and 32.739 seconds, respectively. The last campaign was slowest, but the
sequence does not show a continuous slowdown.

The positive sample correlation between campaign time and measured current
managed memory was dominated by varying GC state at the boundary and is not a
causal retention finding.

## D. Six-hour estimate

At the measured 32.442-second mean:

- Approximately 666 campaigns could complete in six hours.
- The observed 31.183-34.774-second campaign range implies roughly 621-693
  campaigns, depending on run-to-run and machine-load conditions.

No credible retained-memory growth rate exists in these measurements. A
six-hour retained-memory projection is therefore not warranted. In particular,
extrapolating the 1.528 TB cumulative allocation total as retained memory
would be invalid. The measurements support an expected approximately stable
18.3-18.6 MiB committed managed heap and roughly 63-67 MiB post-warmup
working-set band, with ordinary GC fluctuations.

This projection is limited to the ten sequential seeds tested and the current
worktree/machine. It does not prove behavior for all seeds, machine states, or
unobserved external load.

## E. Recommendation

**No changes are necessary.**

The independent headless runner does not show significant retained-memory
growth across consecutive campaigns. There is no evidence supporting an
optimization or a targeted memory-retention investigation from this run.
Additional observation is unnecessary for the stated closeout question,
unless a future longer unattended run on production hardware independently
shows sustained growth.

## Changed paths and disposition

- Added this report:
  `AI-Logs/Reports/2026-12-26-headless-multi-campaign-memory-stability-report.md`.
- Added the paired prompt:
  `AI-Logs/Prompts/2026-12-26-headless-multi-campaign-memory-stability-prompt.md`.
- No production source, tests, durable documentation, or historical reports
  were modified.
- No staging, commit, or push was performed.
- Temporary harness and raw diagnostic files remain outside the repository.

Manual gameplay acceptance is not requested because this was a read-only
diagnostic investigation and no behavior changed.

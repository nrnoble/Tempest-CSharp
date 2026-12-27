# Tempest: Read-Only Multi-Campaign Memory Stability Investigation

## Objective

Determine whether memory usage remains reasonably stable across consecutive campaigns in the independent headless runner.

The previous performance investigation measured approximately 147 GB of cumulative managed allocations during one Levels 65–96 campaign.

That figure represents total allocation activity, not simultaneously retained memory.

The current runner completes Levels 65–96 in approximately 38–42 seconds per campaign.

Neal expects memory usage to remain relatively stable and wants to verify that assumption before closeout.

**This is a read-only diagnostic investigation. Do not implement optimizations or modify production code.**

## 1. Test configuration

Run 10 consecutive campaigns in one application process.

Use:

- Headless campaign runner.
- Starting level: 65.
- Ending level: 96.
- Starting seed: 1235.
- Starting lives: 5.
- Sequential fresh seeds.
- Failure recording disabled.
- Release configuration.

Use the existing campaign runner rather than constructing a materially different simulation.

Do not restart the application between campaigns.

The test should represent normal unattended operation.

Use an explicit maximum execution duration of 15 minutes, plus appropriate bounded command termination.

If execution stalls or exceeds the bound, stop and report the incomplete result.

Do not run a six-hour test.

## 2. Memory measurements

Collect memory measurements at campaign boundaries.

Prefer standard .NET diagnostic facilities already available in the environment.

Measure, where practical:

1. Process working set.
2. Managed heap size.
3. Total managed memory.
4. GC heap committed size.
5. Cumulative allocated bytes.
6. Gen0, Gen1, and Gen2 garbage-collection counts.
7. Campaign execution time.
8. Campaign seed and outcome.

Record a baseline before the first campaign and measurements after each completed campaign.

Clearly distinguish:

- Cumulative allocations.
- Currently retained managed memory.
- Committed managed heap.
- Process working set.

Do not interpret cumulative allocations as a memory leak.

Do not assume that an increase in working set necessarily means objects remain permanently referenced.

## 3. Measurement integrity

Prefer observing the actual runner process without changing its production implementation.

A temporary external diagnostic harness or supported .NET diagnostics may be used if necessary.

Any temporary instrumentation must:

- Remain outside the repository.
- Preserve the same production controller and simulation behavior.
- Avoid retaining references to completed campaigns.
- Avoid accumulating measurement objects in a way that distorts results.
- Avoid unnecessary per-tick instrumentation.
- Avoid forcing garbage collection during normal campaign execution.

If useful, perform a separate post-campaign retained-memory measurement after an explicitly requested full GC.

Clearly label such measurements as diagnostic rather than normal operating behavior.

Do not install new profilers or external dependencies.

If a measurement cannot be obtained reliably, state that limitation.

## 4. Determine whether memory grows

Analyze the measurements across all completed campaigns.

Determine:

### A. Cumulative allocation behavior

Does each campaign allocate approximately the same amount of memory?

Report allocation per campaign rather than only the cumulative total.

### B. Retained-memory behavior

Does the managed heap stabilize after campaigns complete?

Is there evidence of a persistent upward trend?

### C. Process memory

Does the process working set stabilize, fluctuate, or increase continuously?

Distinguish ordinary garbage-collector heap retention from evidence of an application-level retention problem.

### D. Garbage collection

Are collections occurring normally?

Is there evidence of increasing memory pressure or unusually expensive collections across successive campaigns?

### E. Execution performance

Does campaign execution time increase as the session progresses?

Report any correlation between memory growth and execution time without assuming causation.

## 5. Six-hour projection

Neal's intended unattended sessions may run for approximately six hours.

Using the measured campaign duration, estimate how many campaigns could complete during six hours.

If a credible retained-memory growth trend exists:

1. Estimate growth per campaign.
2. Estimate growth per hour.
3. Project additional retained memory over six hours.
4. State the assumptions and uncertainty.

Do not extrapolate cumulative allocation totals as retained memory.

Do not manufacture a linear growth rate when the measurements show normal fluctuations or stabilization.

If the measurements are insufficient to support a meaningful six-hour projection, explain why.

A conclusion that memory usage is stable and no growth projection is warranted is acceptable.

## 6. Preserve accepted behavior

Do not modify:

- Adaptive Test Player strategy or controller.
- Simulation timing.
- Gameplay mechanics.
- Enemy behavior.
- Level configurations.
- Headless runner functionality.
- Graceful Q termination.
- Failure recording or playback.
- Option C reconstruction.
- Existing production telemetry.

Do not modify repository source, tests, or durable documentation.

Ignore unrelated open editor files and repository artifacts.

Do not inspect screenshots, images, or video frames.

Do not stage, commit, or push.

## 7. Required report

Provide a concise report containing:

### A. Executive conclusion

Is memory usage stable across consecutive campaigns?

Answer directly:

- Stable.
- Increasing.
- Inconclusive.

### B. Measurements

Provide a per-campaign table showing:

- Seed.
- Execution time.
- Allocated memory during campaign.
- Managed heap after campaign.
- Process working set.
- Relevant GC measurements.

### C. Analysis

Explain whether the approximately 147 GB of cumulative allocations remains comparable per campaign.

Identify any retained-memory growth.

### D. Six-hour estimate

Provide a qualified estimate of potential memory growth over six hours, if supported.

### E. Recommendation

State whether:

1. No changes are necessary.
2. Additional observation is warranted.
3. A specific memory-retention problem requires investigation.

Do not recommend changes without evidence of a meaningful problem.

## 8. Completion

Save the substantive prompt under `AI-Logs/Prompts/` and a paired report under `AI-Logs/Reports/`, using descriptive date-prefixed filenames.

Do not modify historical reports.

Do not implement corrections or optimizations.

Do not stage, commit, or push.

Stop after the bounded investigation.

**Success criterion:** Establish whether the independent headless runner exhibits significant retained-memory growth across consecutive campaigns and whether that growth, if present, could become problematic during a six-hour unattended session.

TEMPEST-END-HEADLESS-MULTICAMPAIGN-MEMORY-STABILITY

# Headless Campaign Runner Performance Investigation

## A. Executive conclusion

**The current independent headless campaign runner is reasonably efficient.
No optimization is warranted before closeout.**

The measured 65-96 campaign remained at the stated acceptable upper boundary.
The surrounding session infrastructure was small, recording-disabled behavior
introduced no per-tick recording work, and headless execution bypassed window
and audio-device initialization. The dominant cost is the frozen adaptive
controller plus simulation work.

## Starting state and method

- Starting branch/HEAD: `master` / `3c90bd92999990469ae0d0cc3aed6de561cfa0c6`,
  tracking `origin/master`.
- The worktree was already dirty in the headless-runner milestone and contained
  numerous unrelated untracked AI logs and protected/local paths. They were
  preserved.
- Release build: **PASS**, 0 warnings and 0 errors.
- Fixed campaign configuration: Levels 65-96, seed 1235, 5 lives, failure
  recording disabled.
- A repository-native runner campaign measured the accepted path.
- A temporary external .NET harness in the Copilot session folder then ran the
  same `VisibleAdaptivePlayerController` campaign with detailed death telemetry
  enabled and disabled. It did not modify repository source.
- `dotnet-trace` and `dotnet-counters` were unavailable, so no per-method CPU
  sampling was claimed. Measured controller/game allocation used
  `GC.GetAllocatedBytesForCurrentThread`; GC counts used `GC.CollectionCount`.

## B. Performance findings

### Repository-native campaign

| Metric | Measured |
|---|---:|
| Campaign wall clock | 42.215 s |
| Session wall clock | 42.264 s |
| Session-minus-campaign setup/finalization | 0.049 s |
| Simulation ticks | 54,106 |
| Effective throughput | 1,281.7 ticks/s |
| Simulated gameplay | 901.767 s |
| Outcome | Completed through Level 96 |
| Score / lives | 512,308 / 30 |
| Deaths | 0 |
| Failure recording | disabled; recording file `null` |

The 0.049-second difference includes session writer creation, start metadata,
campaign persistence, summary generation, and disposal. It does not isolate
the Q/deadline checks inside the campaign stopwatch, but shows that session
boundary work is immaterial.

### Controlled telemetry comparison

Both external-harness runs produced identical outcome, ticks, score, and lives.

| Detailed death telemetry | Elapsed | Current-thread allocations | Gen0 / Gen1 / Gen2 collections |
|---|---:|---:|---:|
| enabled | 42.558 s | 147,169,791,832 bytes | 8,798 / 461 / 90 |
| disabled | 41.752 s | 147,026,576,488 bytes | 8,789 / 395 / 3 |
| difference | 0.806 s | 143,215,344 bytes | 9 / 66 / 87 |

This is one comparison, not a robust microbenchmark. The measured 0.806-second
difference is about 1.9% of the enabled run and may include normal run-to-run
variance. Most importantly, approximately 99.9% of measured allocation
remained with death telemetry disabled. That allocation belongs to the frozen
controller/game path, including `AdaptiveOffensiveSnapshot` creation and the
policy's prediction work; it is not removable session infrastructure.

The direct controller elapsed (42.558 seconds) is actually slightly longer
than the repository runner's campaign elapsed (42.215 seconds). Consequently,
there is no measured positive runner-infrastructure margin to attribute; the
small reverse difference is run variance, not evidence of a runner benefit.

### Execution-path findings

- **Already efficient - headless bypass:** `Program` dispatches the campaign CLI
  before `Raylib.InitWindow` and `InitAudioDevice`. The campaign uses
  `SilentAudioEvents.Instance`; no rendering or audio device exists.
- **Already efficient - recording disabled:** a `PlayerInputRecorder` is
  allocated only when `recordFailureInputs` is true, and `Step` receives
  `null` otherwise. No per-tick frame recording or serialization occurs in
  the measured path.
- **Already efficient - progress and JSONL:** progress is emitted only at
  session start, campaign start, campaign finish, and summary. JSONL writes
  occur at campaign/death/failure boundaries. `AutoFlush` therefore does not
  flush on every simulation tick.
- **Q/cancellation:** the campaign checks the cancellation flag, invokes
  `stopRequest.Poll`, and reads `Stopwatch.Elapsed` each tick. This is the
  only recurring runner-level work identified. `Console.KeyAvailable` errors
  disable console polling once in redirected environments; in a real terminal,
  polling preserves immediate observation while completion remains a
  campaign boundary. CPU-sampling evidence was unavailable, and no measurable
  campaign overhead could justify changing it.
- **Game cleanup:** `TempestGame.RunOneStep` performs a LINQ/filter/array
  cleanup for death-projectile source tracking because death telemetry is
  enabled. Disabling detailed telemetry removed this condition's work, but
  it was included in the small 0.806-second comparison.
- **Fresh state is required:** each campaign constructs a new
  `VisibleAdaptivePlayerController`, `Random`, game, and policy. Reusing
  mutable state would conflict with independent deterministic campaigns and
  is not recommended.

## C. Optimization opportunities

### Optional: avoid full telemetry-history reconstruction per tick

- **Unnecessary work:** when detailed death telemetry is enabled,
  `RecordDecision` captures per-tick diagnostics, and
  `CompleteCurrentDecisionTelemetry` copies the complete queue to an array,
  replaces its last element, clears the queue, and re-enqueues every item on
  every tick.
- **Responsible path:** `VisibleAdaptivePlayerController.Step` after
  `TempestGame.RunOneStep`.
- **Evidence:** 143,215,344 measured additional allocated bytes and 87
  additional Gen2 collections in the enabled run; the elapsed delta was 0.806
  seconds in one paired comparison.
- **Possible correction:** use a ring/circular buffer or another updateable
  last-slot representation so post-step interception telemetry updates one
  item without copying up to 160 decisions.
- **Expected benefit:** at most the measured 0.806 seconds in this one
  sample, with run-to-run variance unresolved; allocation savings would be
  about 143 MB for this campaign.
- **Regression risk:** moderate. Historical decision/death diagnostics must
  remain byte-for-byte/field-for-field equivalent, including capacity and
  ordering.
- **Behavior preservation:** exact simulation and policy behavior can
  theoretically be preserved because the change concerns telemetry storage
  only, but tests for the full death-diagnostic shape would be required.
- **Classification:** **Optional**. The acceptable 38-42-second budget, small
  single-run time difference, and regression risk do not justify implementation
  before closeout.

### Not recommended: optimize runner-boundary reporting or serialization

- JSON serializers and options are cached. There is no uncached
  `new JsonSerializerOptions` hot-path.
- Source revision lookup, `campaigns.jsonl`, `deaths.jsonl`, `failures.jsonl`,
  and summaries are campaign/session-boundary work.
- Failure-event list construction occurs once per campaign even when recording
  is disabled, but it is empty for a clean campaign and was included in the
  measured 0.049-second session delta.
- Reducing formatting, AutoFlush, reflection, LINQ, or copying here could save
  only an unmeasured fraction of 0.049 seconds and risks telemetry/result
  regressions.
- **Classification:** **Not recommended**.

### Not recommended: throttle Q polling or deadline checks

- Throttling could delay observation and alter cancellation behavior.
- The runner's 54,106 tick checks did not produce a separable positive cost
  relative to the direct controller loop, and a timing claim would require
  terminal-specific microprofiling.
- **Classification:** **Not recommended**.

### Already efficient: preserve fresh campaign initialization

Fresh controller/game construction is necessary for independent deterministic
seeds. One 32-level campaign start has no plausible material repeated setup
that can be removed safely.

## Performance scan checklist

Files scanned: the five headless runner/controller/result/stop-request files.

- Critical anti-patterns: 0 sync-over-async, 0 repeated `ValueTask`, 0
  `new HttpClient`, 0 `Substring`, 0 uncached `new JsonSerializerOptions`
  expressions, 0 static regular-expression construction sites.
- Memory/string recipes: 0 `ToLower`/`ToUpper`, 0 `Replace`, 0 `params`, 0
  chained `Replace` sites.
- Collections/LINQ: 5 Select/Where/OrderBy/GroupBy hits, 2 Any/All hits,
  10 `ToArray` hits, 5 `Array.AsReadOnly` hits, 0 `new List<>`, 0
  `new Dictionary<>`.
- The hot `ToArray`/read-only hits are dominated by frozen controller snapshot
  construction and telemetry-history capture; campaign-boundary LINQ is not a
  meaningful hot path.
- Structural check: 8 sealed class declarations and 0 unsealed class
  declarations in the selected runner files.
- JSON: 2 `JsonSerializer` calls and 2 static cached options; no per-tick JSON.
- Additional I/O: only session/campaign/death/failure files use JSONL; disabled
  recording bypasses replay directory, input-frame conversion, and replay save.

## D. Recommendation

**No optimization is warranted.** Leave the current runner unchanged for
closeout. If future multihour throughput becomes materially important, the
single viable low-risk investigation target is the detailed telemetry history
storage, but it would still need a benchmark and diagnostic-equivalence tests.

## E. Expected benefit

- Session/campaign infrastructure: not practically separable from run variance.
- A perfect elimination of all measured detailed death-telemetry work would
  save only 0.806 seconds in one 42.558-second paired run (about 1.9%, qualified
  because run-to-run variance was not established).
- Approximately 147 GB of current-thread allocation remains even with that
  telemetry disabled. Reworking it would mean changing the frozen controller's
  computational implementation or gameplay/snapshot design and is outside this
  investigation.

No percentages are projected for unmeasured console, JSONL, or session changes.

## F. Implementation decision

**No follow-up implementation is recommended before closeout.**

No production source, tests, durable documentation, or historical reports were
changed. Manual acceptance is not requested because no behavior changed.

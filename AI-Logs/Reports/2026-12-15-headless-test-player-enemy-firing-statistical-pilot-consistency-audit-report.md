# 2026-12-15 Headless Test Player Enemy-Firing Statistical Pilot Consistency Audit

## A. Executive conclusion

**PILOT RESULTS VERIFIED WITH REPORTING CORRECTIONS**

The original machine-readable pilot result is present and complete. The 20 paired
seeds, 80 simulation runs, frequencies, and seed manifest agree with the pilot
report. The Level 1 and Level 7 aggregate observations are internally consistent
with the retained run and lifetime histories.

The pilot report has a reporting/statistical defect:

- The 27.34375 Hz minus 20 Hz paired direction was corrected in the reported
  narrative, but the preserved paired JSON records were produced with the variant
  order reversed.
- The Tanker and Spiker bootstrap intervals in the report do not match a direct
  10,000-resample percentile bootstrap of the 20 unweighted paired seed
  differences with seed `0x5EED`.
- The existing JSON's Tanker and Spiker paired intervals do not match that
  same bootstrap calculation either.

No gameplay, telemetry, statistical implementation, test, or reporting change is
made by this audit.

## B. Data provenance

The exact original JSON is present at:

`C:\Users\nrnob\.copilot\session-state\8b7fc702-0248-4edc-9e51-4b005e60d216\files\headless-enemy-firing-pilot.json`

Verified:

- 20 unique gameplay seeds.
- 20 Level 1 runs at 20 Hz and 20 at 27.34375 Hz.
- 20 Level 7 runs at 20 Hz and 20 at 27.34375 Hz.
- 80 total gameplay runs.
- Complete seed pairing for the 20-seed manifest.
- No pilot failures or missing runs.
- `samplingSeed`: `20261215`.
- `bootstrapResamples`: `10000`.
- `bootstrapSamplingSeed`: `24301`, equivalent to `0x5EED`.
- Requested/effective frequencies:
  - 20 Hz requested, 19.999980926513672 Hz effective.
  - 27.34375 Hz requested, 27.343769073486328 Hz effective.

The retained JSON includes per-run summaries and lifetime histories, including
successful-shot ticks, inter-shot intervals, physical identity, lifetime identity,
eligible-firing-decision counts, and termination reasons.

Git provenance:

- Pilot starting HEAD: `f4dd07dd33c25ab7dff388e3f096753389a9b709`.
- Accepted shared-firing implementation: `f92714e153ec325d0fe03655554cff52148a84b5`.
- `f92714e` is a verified ancestor of `f4dd07d`.
- The pilot HEAD is the same as the current starting HEAD and `origin/master`.

An independent execution log or executable binary hash was not preserved in the
available evidence. Therefore exact binary provenance beyond the reported HEAD,
commit ancestry, original JSON, source, and report is **INCONCLUSIVE**, although
the JSON demonstrates the expected accepted implementation-era configuration.

## C. Flipper scheduling

The current source establishes that ordinary Flippers use the shared firing
opportunity phase. `UpdateSharedEnemyFiringPhase` advances only when
`enemyFiringOpportunityReady` is true, and then calls `UpdateFlipperFiring`
between Tankers and production Spikers. The governor first advances actor delay,
then performs the random check and projectile-allocation checks.

Therefore the pilot report's claim that Level 1 ordinary Flippers are unchanged
because they use the "existing firing path" is obsolete as an architectural
explanation. The identical 247 successful-shot totals are not evidence that
Flipper firing opportunities were identical.

Recalculation from retained Level 1 histories:

| Frequency | Successful shots | Recorded post-delay eligible decisions |
|---|---:|---:|
| 20 Hz | 247 | 2,284 |
| 27.34375 Hz | 247 | 2,729 |

The higher-frequency run admitted 445 additional recorded post-delay eligible
decisions. The successful-allocation totals nevertheless matched. This is
consistent with a timing/RNG/capacity interaction: the opportunity schedule,
random checks, and gameplay trajectories differ even though the final aggregate
successful-shot count happened to match.

The explanation is not that ordinary Flippers bypass the scheduler.

## D. Statistical verification

The per-seed repeat-fire statistic is the denominator
`FiredThenRepeatedNumerator / FiredThenRepeatedDenominator`, which is actors
with at least one shot that subsequently shot again. The physical actors are
clustered within each gameplay seed, and the 20 paired seed differences are
27.34375 Hz minus 20 Hz.

### Tanker

The 20 recalculated paired differences were:

`15.384615, 12.5, 11.111111, 0, 20, 0, 12.5, 12.5, 0, 30,
22.222222, 20, 0, 16.666667, 0, 9.090909, 33.333333,
14.285714, 14.285714, 28.571429`

- Mean: `+13.6225857476 pp` — **VERIFIED**
- Median: `+13.3928571429 pp` — **VERIFIED**
- Sample standard deviation: `10.2783543764 pp` — **VERIFIED**
- IQR: `13.1818181818 pp` — **VERIFIED**
- Reported bootstrap `+13.95 to +18.45 pp` — **INCORRECT**

Using the implemented intended statistic, unit, resampling count, and seed
`0x5EED`, the direct C#-Random percentile bootstrap is
`+9.2424044705 to +18.0065566378 pp`.

The report's narrow interval is not the direct percentile result of the 20
seed differences.

### Spiker

The 20 recalculated paired differences were:

`20.123839, 16.742081, 37.5, 31.746032, 46.060606, 20,
11.004785, 17.647059, 31.111111, 15, 31.25, 29.411765,
-3.589744, -35.603715, 17.647059, 53.968254, -34.444444,
15.073529, -15.873016, -19.607843`

- Mean: `+14.2583678791 pp` — **VERIFIED**
- Median: `+17.6470588235 pp` — **VERIFIED**
- Sample standard deviation: `24.6837659939 pp` — **VERIFIED**
- IQR: `23.7896807140 pp` — **VERIFIED**
- Reported bootstrap `approximately +15.37 to +18.07 pp` — **INCORRECT**

Using the implemented intended statistic, unit, resampling count, and seed
`0x5EED`, the direct C#-Random percentile bootstrap is
`+3.4232825407 to +24.5121210392 pp`.

The report's narrow interval is not the direct percentile result of the 20
seed differences.

### JSON interval defects

The preserved JSON records each paired summary in variant-A/variant-B orientation
27.34375 Hz as A and 20 Hz as B. Consequently their Tanker and Spiker
`Difference` fields are 20 Hz minus 27.34375 Hz.

The JSON Tanker interval is also not the direct paired bootstrap result. It
records `-18.4487914863 to -13.9472683566 pp`, corresponding to a sign-reversed
but differently centered interval instead of the direct negative bootstrap result.

The JSON Spiker `Lower95PercentileBootstrap` and
`Upper95PercentileBootstrap` fields are reversed:
`-15.3655194591` and `-18.0668471858`. They also do not match the direct
bootstrap distribution for the preserved seed differences.

The pair resampling unit was the gameplay seed. Individual Tanker/Spiker actors
within a seed were not used as independent bootstrap samples.

The report does not mix weighted aggregate repeat-fire rates into the paired mean,
median, standard deviation, or IQR: those are unweighted per-seed percentages.
However, the reported bootstrap intervals appear to have been calculated or
transcribed from an aggregation that differs from the stated method.

## E. Spiker accounting

Physical-actor and lifetime-episode accounting reconciles fully from the original
lifetime histories.

| Frequency | Physical Spikers | Lifetime episodes | Successful shots | Repeat physical actors | Repeat lifetimes | Inter-shot intervals |
|---|---:|---:|---:|---:|---:|---:|
| 20 Hz | 402 | 596 | 480 | 103 | 45 | 45 |
| 27.34375 Hz | 367 | 662 | 772 | 139 | 191 | 256 |

The physical counts are summed over 20 seeds. The lifetime count is the number
of `Spiker-...-Lifetime-...` records, and a reserve return/re-entry creates a
new lifetime record for the same physical identity.

Successful-shot totals accumulate across a physical identity's lifetimes. For
repeat classification, two shots in separate lifetimes do count toward physical
repeat-fire.

Inter-shot intervals are calculated only within each individual lifetime.
Consequently:

- At 20 Hz, 103 physical Spikers repeated, but only 45 lifetime histories had
  more than one shot and 45 within-lifetime intervals. The remaining 61 repeat
  physical identities did not have an interval in a lifetime because their shots
  occurred across different episodes.
- At 27.34375 Hz, 139 physical Spikers repeated, while 191 lifetime histories
  had more than one shot and 256 within-lifetime intervals. The remaining 47
  repeat physical identities had no within-lifetime repeat episode but accumulated
  repeat shots across separate episodes.

This is valid distinct-denominator accounting, not missing telemetry:

- Physical repeat numerator/denominator: stable physical actor identity.
- Lifetime repeat numerator/denominator: active lifetime episodes.
- Inter-shot interval denominator: adjacent successful shots within one episode.

The pilot report's four Spiker figures reconcile. No successful Spiker shot
lacked a confirmed source attribution in the original run summaries.

## F. Confirmed discrepancies

**Reporting discrepancy**

- The pilot report's Level 1 Flipper interpretation incorrectly calls the
  scheduler-insensitive behavior "expected" for the existing firing path. It is
  not an expected property of the current implementation.

**Statistical aggregation discrepancies**

- The Tanker report bootstrap interval is incorrect for the stated seed
  resampling method.
- The Spiker report bootstrap interval is incorrect for the stated seed
  resampling method.
- The pilot preserves paired JSON with the 27.34375/20 variant direction
  reversed.
- The JSON Tanker and Spiker interval fields do not reproduce the direct
  10,000-resample C# percentile bootstrap.
- The JSON Spiker lower/upper fields are reversed.

**No confirmed telemetry discrepancy**

- The successful-shot totals agree with retained successful allocations.
- Physical, episode, and interval counts reconcile.
- Seed manifests and 80-run coverage match.
- No run omission or missing successful-shot attribution was found.

## G. Impact on pilot conclusions

Reliable from the pilot:

- Tankers and production Spikers respond materially to the cadence setting under
  the completion-focused pilot policy.
- The Level 1 ordinary-Flipper successful-shot aggregate happened to equal 247
  shots at both frequencies.
- 27.34375 Hz has materially higher raw repeat-fire counts for Tankers and
  Spikers in this pilot, subject to the post hoc and descriptive nature of the
  experiment.
- The per-seed Tanker and Spiker mean, median, standard deviation, and IQR values
  are mechanically correct.
- Spiker accounting is valid when physical, lifetime, and interval units are
  kept separate.

Withdraw or qualify:

- The pilot report's bootstrap interval claims.
- The claim that identical Level 1 successful-shot totals imply a
  scheduler-insensitive ordinary-Flipper firing path.
- Exact arcade significance, MAME equivalence, and frequency-selection conclusions
  remain unsupported regardless of bootstrap correction.

The paired C# repeat-fire difference remains descriptively positive for both
species, but the uncertainty interval must not cite the reported narrow intervals.

## H. Recommended next step

The smallest follow-up is a bounded correction of the statistical reporting only:

1. Recalculate and publish the bootstrap from the 20 original seed differences
   using the documented C# `Random(0x5EED)` method.
2. Publish intervals in the explicit 27.34375 Hz minus 20 Hz direction.
3. Add the Level 1 eligible-decision counts and timing distributions to prevent
   successful-shot totals from being interpreted as scheduler invariance.
4. Do not rerun the 80-simulation pilot and do not tune gameplay or cadence.

No additional sampling is recommended before this reporting correction is
reviewed.

## I. Repository status

- Branch: `master`.
- HEAD: `f4dd07dd33c25ab7dff388e3f096753389a9b709`.
- Upstream: `origin/master`.
- No production gameplay, firing frequency, scheduler, telemetry, test,
  recording, or durable specification was modified.
- The original JSON and protected recordings were not modified.
- No 80-run experiment was rerun.
- No interactive game or MAME process was launched.
- The supplied audit prompt is preserved under [AI-Logs/Prompts/2026-12-15-headless-test-player-enemy-firing-statistical-pilot-consistency-audit-prompt.md](./../Prompts/2026-12-15-headless-test-player-enemy-firing-statistical-pilot-consistency-audit-prompt.md).
- No files were staged, committed, or pushed.
